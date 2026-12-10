Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Configuration
Imports System.Web
Imports System.Text.RegularExpressions

''' <summary>One PO line with the item chosen for it (or not).</summary>
Public Class SOUploadLine
    Public PO As POItemLine
    Public Item As MatchItem          ' Nothing = not matched; the user adds it by hand
    Public Score As Double
    Public How As String = ""          ' "Customer item map" / "Matched 82%"
    Public Suggestions As New List(Of MatchResult)
End Class

''' <summary>Everything read from an uploaded customer PO for the Sales Order page.</summary>
Public Class SOUploadResult
    Public FileID As Integer
    Public FileName As String = ""
    Public Method As String = ""
    Public Text As String = ""
    Public Header As POHeader
    Public CustomerID As Integer
    Public CustomerName As String = ""
    Public CustomerMatches As Integer          ' customers having the GSTIN; > 1 means none was picked
    Public ExecutiveID As Integer
    Public ExecutiveName As String = ""
    Public Lines As New List(Of SOUploadLine)
    Public ErrorMessage As String = ""
End Class

''' <summary>
''' Sales Order from an uploaded file (Bill Vouching upload, Form = Sales Order, ModuleID 130):
'''  - Read: file text, header fields, customer by GSTIN, item rows matched to the Item Master.
'''  - AfterSave: attach the file to the new Sales Order, mark the upload used, remember item links.
''' Nothing here writes until the Sales Order itself has been saved.
''' </summary>
Public Class SOUploadAutoFill
    Public Const SALES_ORDER_MODULE As Integer = 130
    Public Const AUTO_MATCH As Double = 0.6
    Public Const SUGGEST_MATCH As Double = 0.35

    Private Shared ReadOnly Property ConnStr As String
        Get
            Return ConfigurationManager.AppSettings("sqlConnection")
        End Get
    End Property

    ''' <summary>
    ''' Our own GSTINs, never taken as the customer's: mCompanies.GSTNo and mBranches.GSTNo,
    ''' plus any in the Web.config appSetting OwnGSTINs (comma separated). Cached for 10 minutes.
    ''' </summary>
    Public Shared Function OwnGstins() As String()
        Dim cached As String() = TryCast(HttpRuntime.Cache("SOUpload_OwnGSTINs"), String())
        If cached IsNot Nothing Then Return cached
        Dim list As New List(Of String)
        Dim s As String = ConfigurationManager.AppSettings("OwnGSTINs")
        If Not String.IsNullOrEmpty(s) Then list.AddRange(s.Split(","c))
        Try
            Using con As New SqlConnection(ConnStr)
                Using cmd As New SqlCommand("SELECT GSTNo FROM mCompanies WHERE ISNULL(GSTNo,'')<>'' UNION SELECT GSTNo FROM mBranches WHERE ISNULL(GSTNo,'')<>''", con)
                    con.Open()
                    Using rd As SqlDataReader = cmd.ExecuteReader()
                        While rd.Read()
                            list.Add(Convert.ToString(rd(0)))
                        End While
                    End Using
                End Using
            End Using
        Catch
        End Try
        Dim result As New List(Of String)
        For Each g As String In list
            Dim v As String = g.Replace(" ", "").Trim().ToUpperInvariant()
            If v.Length = 15 AndAlso Not result.Contains(v) Then result.Add(v)
        Next
        Dim arr As String() = result.ToArray()
        HttpRuntime.Cache.Insert("SOUpload_OwnGSTINs", arr, Nothing, DateTime.Now.AddMinutes(10), System.Web.Caching.Cache.NoSlidingExpiration)
        Return arr
    End Function

    ' ------------------------------------------------------------------ read
    Public Shared Function Read(ByVal fileID As Integer, ByVal branchID As Integer, ByVal docDate As DateTime) As SOUploadResult
        Dim r As New SOUploadResult()
        r.FileID = fileID
        Try
            Dim bytes As Byte() = Nothing
            Using con As New SqlConnection(ConnStr)
                Using cmd As New SqlCommand("SELECT FileName, FileContent FROM UploadedFiles WHERE FileID=@id AND BranchID=@b AND ModuleID=@m AND ISNULL(isRemoved,0)=0", con)
                    cmd.Parameters.AddWithValue("@id", fileID)
                    cmd.Parameters.AddWithValue("@b", branchID)
                    cmd.Parameters.AddWithValue("@m", SALES_ORDER_MODULE)
                    con.Open()
                    Using rd As SqlDataReader = cmd.ExecuteReader()
                        If rd.Read() Then
                            r.FileName = rd.GetString(0)
                            If Not rd.IsDBNull(1) Then bytes = CType(rd(1), Byte())
                        End If
                    End Using
                End Using
            End Using
            If bytes Is Nothing Then
                r.ErrorMessage = "Uploaded file not found for this branch."
                Return r
            End If
            ReadBytes(bytes, r, branchID)
        Catch ex As Exception
            r.ErrorMessage = ex.Message
        End Try
        Return r
    End Function

    ''' <summary>Reads the file content into r: text, header, customer, executive and item lines.</summary>
    Public Shared Sub ReadBytes(ByVal bytes As Byte(), ByVal r As SOUploadResult, ByVal branchID As Integer)
        Try
            r.Text = UploadedDocText.Read(bytes, r.FileName, r.Method)
            r.Header = New POHeaderExtractor(OwnGstins()).Extract(r.Text)

            If r.Header.CustomerGSTIN <> "" Then FindCustomer(r.Header.CustomerGSTIN, branchID, r)
            If r.Header.SalesExecutive <> "" Then FindExecutive(r.Header.SalesExecutive, r)

            Dim items As List(Of MatchItem) = LoadItems()
            Dim matcher As New POItemMatcher(items)
            Dim map As Dictionary(Of String, Integer) = LoadItemMap(r.CustomerID)
            For Each po As POItemLine In POItemReader.ReadRows(r.Text)
                Dim l As New SOUploadLine With {.PO = po}
                Dim key As String = POItemMatcher.TextKey(po.Description)
                If map.ContainsKey(key) Then
                    l.Item = items.Find(Function(x) x.ItemID = map(key))
                    If l.Item IsNot Nothing Then l.Score = 1 : l.How = "Customer item map"
                End If
                If l.Item Is Nothing Then
                    l.Suggestions = matcher.Rank(po, 3)
                    If l.Suggestions.Count > 0 AndAlso l.Suggestions(0).Score >= AUTO_MATCH Then
                        l.Item = l.Suggestions(0).Item
                        l.Score = l.Suggestions(0).Score
                        l.How = "Matched " & Math.Round(l.Score * 100) & "%"
                    End If
                    l.Suggestions.RemoveAll(Function(x) x.Score < SUGGEST_MATCH)
                End If
                r.Lines.Add(l)
            Next
        Catch ex As Exception
            r.ErrorMessage = ex.Message
        End Try
    End Sub

    Private Shared Sub FindCustomer(ByVal gstin As String, ByVal branchID As Integer, ByVal r As SOUploadResult)
        Using con As New SqlConnection(ConnStr)
            ' Pick the customer only when the GSTIN points to exactly one (in this branch, else overall);
            ' when several customers share it, pick none: the user chooses.
            Using cmd As New SqlCommand("SELECT CustomerID, Name, BranchID FROM mCustomers WHERE REPLACE(UPPER(ISNULL(GSTNo,'')),' ','')=@g", con)
                cmd.Parameters.AddWithValue("@g", gstin.ToUpperInvariant())
                con.Open()
                Dim all As New List(Of Object()), inBranch As New List(Of Object())
                Using rd As SqlDataReader = cmd.ExecuteReader()
                    While rd.Read()
                        Dim row As Object() = {rd.GetInt32(0), Convert.ToString(rd(1)).Trim()}
                        all.Add(row)
                        If Not rd.IsDBNull(2) AndAlso CInt(rd(2)) = branchID Then inBranch.Add(row)
                    End While
                End Using
                Dim pick As List(Of Object()) = If(inBranch.Count = 1, inBranch, all)
                r.CustomerMatches = If(inBranch.Count = 1, 1, all.Count)
                If pick.Count = 1 Then
                    r.CustomerID = CInt(pick(0)(0))
                    r.CustomerName = CStr(pick(0)(1))
                End If
            End Using
        End Using
    End Sub

    Private Shared Sub FindExecutive(ByVal name As String, ByVal r As SOUploadResult)
        Dim first As String = name.Trim().Split(" "c)(0)
        If first.Length < 3 Then Return
        Using con As New SqlConnection(ConnStr)
            Using cmd As New SqlCommand("SELECT TOP 2 ExecutiveID, Name FROM mExecutives WHERE Name LIKE @n", con)
                cmd.Parameters.AddWithValue("@n", first & "%")
                con.Open()
                Dim found As New List(Of Object())
                Using rd As SqlDataReader = cmd.ExecuteReader()
                    While rd.Read()
                        found.Add(New Object() {rd(0), rd(1)})
                    End While
                End Using
                If found.Count = 1 Then   ' only when the name is unambiguous
                    r.ExecutiveID = CInt(found(0)(0))
                    r.ExecutiveName = Convert.ToString(found(0)(1)).Trim()
                End If
            End Using
        End Using
    End Sub

    ''' <summary>Active items, cached for 10 minutes.</summary>
    Public Shared Function LoadItems() As List(Of MatchItem)
        Dim cached As List(Of MatchItem) = TryCast(HttpRuntime.Cache("SOUpload_Items"), List(Of MatchItem))
        If cached IsNot Nothing Then Return cached
        Dim list As New List(Of MatchItem)
        Using con As New SqlConnection(ConnStr)
            Using cmd As New SqlCommand("SELECT ItemID, ISNULL(ItemCode,''), ISNULL(Name,''), ISNULL([Description],'') FROM mItems WHERE ISNULL(IsActive,1)=1", con)
                con.Open()
                Using rd As SqlDataReader = cmd.ExecuteReader()
                    While rd.Read()
                        list.Add(New MatchItem With {.ItemID = rd.GetInt32(0), .ItemCode = rd.GetString(1).Trim(), .Name = rd.GetString(2).Trim(), .Description = rd.GetString(3).Trim()})
                    End While
                End Using
            End Using
        End Using
        HttpRuntime.Cache.Insert("SOUpload_Items", list, Nothing, DateTime.Now.AddMinutes(10), System.Web.Caching.Cache.NoSlidingExpiration)
        Return list
    End Function

    ''' <summary>Customer item map (table tCustomerItemMap, see DBScripts). Empty if the table is not there yet.</summary>
    Private Shared Function LoadItemMap(ByVal customerID As Integer) As Dictionary(Of String, Integer)
        Dim map As New Dictionary(Of String, Integer)
        If customerID = 0 Then Return map
        Try
            Using con As New SqlConnection(ConnStr)
                Using cmd As New SqlCommand("SELECT POTextKey, ItemID FROM tCustomerItemMap WHERE CustomerID=@c", con)
                    cmd.Parameters.AddWithValue("@c", customerID)
                    con.Open()
                    Using rd As SqlDataReader = cmd.ExecuteReader()
                        While rd.Read()
                            map(rd.GetString(0)) = rd.GetInt32(1)
                        End While
                    End Using
                End Using
            End Using
        Catch
            ' table not created yet: matching still works without it
        End Try
        Return map
    End Function

    ''' <summary>
    ''' Builds Sales Order grid rows (same columns as SP_00424_S_tmSalesOrder's item result, plus POText)
    ''' for the matched lines, using sp_00421_S_ItemsDet like picking the item by hand does.
    ''' Qty and rate come from the PO; UOM and tax from the Item Master.
    ''' </summary>
    Public Shared Function BuildGridTable(ByVal r As SOUploadResult, ByVal customerID As Integer, ByVal branchID As Integer, ByVal docDate As DateTime) As DataTable
        Dim dt As DataTable = EmptyGridTable()
        If Not dt.Columns.Contains("POText") Then dt.Columns.Add("POText", GetType(String))
        Using con As New SqlConnection(ConnStr)
            con.Open()
            For Each l As SOUploadLine In r.Lines
                If l.Item Is Nothing OrElse l.Item.ItemCode = "" Then Continue For
                Dim det As New DataTable()
                Using cmd As New SqlCommand("sp_00421_S_ItemsDet", con)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@itemcode", l.Item.ItemCode)
                    cmd.Parameters.AddWithValue("@currentdt", docDate)
                    cmd.Parameters.AddWithValue("@CustomerID", customerID)
                    cmd.Parameters.AddWithValue("@Branchid", branchID)
                    Using da As New SqlDataAdapter(cmd)
                        da.Fill(det)
                    End Using
                End Using
                If det.Rows.Count = 0 Then Continue For
                Dim d As DataRow = det.Rows(0)
                Dim taxPct As Decimal = CDec(If(IsDBNull(d("TaxPercent")), 0, d("TaxPercent")))
                Dim amt As Decimal = Math.Round(l.PO.Qty * l.PO.Rate, 2)
                Dim row As DataRow = dt.NewRow()
                SetCol(row, "PartNumber", d("PartNumber"))
                SetCol(row, "Item", d("itemname"))
                SetCol(row, "ItemId", d("itemid"))
                SetCol(row, "SODetailId", 0)
                SetCol(row, "FixedRate", l.PO.Rate)
                SetCol(row, "Rate", l.PO.Rate)
                SetCol(row, "Qty", l.PO.Qty)
                SetCol(row, "UOM", d("uomname"))
                SetCol(row, "UOMId", d("uomid"))
                SetCol(row, "UOMScale", d("Uomsacle"))
                SetCol(row, "Amount", amt)
                SetCol(row, "QtyDelivered", 0)
                SetCol(row, "EnterableQty", l.PO.Qty)
                SetCol(row, "CurrentQty", l.PO.Qty)
                SetCol(row, "ICURRENT_AMD", "I")
                SetCol(row, "RateType", d("RateType"))
                SetCol(row, "AllowDeletion", 0)
                SetCol(row, "isService", d("IsService"))
                SetCol(row, "IDisPer", 0)
                SetCol(row, "CDisPer", 0)
                SetCol(row, "ItemDescription", d("ItemDescription"))
                SetCol(row, "NO", "")
                SetCol(row, "ID", 0)
                SetCol(row, "Item_DetailId", "")
                SetCol(row, "Item_DetailId_id", 0)
                SetCol(row, "PIQty", 0)
                SetCol(row, "ConsolidateButton", If(CInt(d("isConsolidatedItem")) = 0, "No", "Yes"))
                SetCol(row, "Consolidate", d("isConsolidatedItem"))
                SetCol(row, "Amount_Tax", Math.Round(amt * taxPct / 100D, 2))
                SetCol(row, "TaxID", d("TaxID"))
                SetCol(row, "TaxPercent", taxPct)
                SetCol(row, "POText", l.PO.Description)
                dt.Rows.Add(row)
            Next
        End Using
        dt.AcceptChanges()
        Return dt
    End Function

    ''' <summary>Empty item table with the columns the Sales Order grid uses in edit mode.</summary>
    Private Shared Function EmptyGridTable() As DataTable
        Dim ds As New DataSet()
        Using con As New SqlConnection(ConnStr)
            Using cmd As New SqlCommand("SP_00424_S_tmSalesOrder", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@SaleOrderID", 0)
                cmd.Parameters.AddWithValue("@FinYear", 0)
                Using da As New SqlDataAdapter(cmd)
                    da.FillSchema(ds, SchemaType.Source)
                    da.Fill(ds)
                End Using
            End Using
        End Using
        Dim dt As DataTable = ds.Tables(1).Clone()
        For Each c As DataColumn In dt.Columns
            c.ReadOnly = False
            c.AllowDBNull = True
            c.AutoIncrement = False
        Next
        dt.PrimaryKey = Nothing
        Return dt
    End Function

    Private Shared Sub SetCol(ByVal row As DataRow, ByVal col As String, ByVal value As Object)
        If Not row.Table.Columns.Contains(col) Then Return
        If value Is Nothing OrElse IsDBNull(value) Then
            row(col) = DBNull.Value
            Return
        End If
        Dim t As Type = row.Table.Columns(col).DataType
        Try
            If t Is GetType(String) Then
                row(col) = Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture)
            Else
                row(col) = Convert.ChangeType(value, t, System.Globalization.CultureInfo.InvariantCulture)
            End If
        Catch
            row(col) = DBNull.Value
        End Try
    End Sub

    ' ------------------------------------------------------------------ after the Sales Order is saved
    ''' <summary>
    ''' Called by SalesOrderService.fnAdd after the commit. Attaches the uploaded file to the new
    ''' Sales Order (Manage Image, TransModID 130), marks the upload as used, and remembers the
    ''' PO text -> item links of this order for the customer. Never throws: the order is already saved.
    ''' </summary>
    Public Shared Function AfterSave(ByVal gid As String, ByVal saleOrderID As Integer, ByVal customerID As Integer) As String
        Dim ctx As HttpContext = HttpContext.Current
        Dim fileObj As Object = ctx.Session("SOUploadFileID_" & gid)
        If fileObj Is Nothing OrElse saleOrderID <= 0 Then Return ""
        Dim fileID As Integer = CInt(fileObj)
        Dim msg As String = ""
        Try
            Using con As New SqlConnection(ConnStr)
                con.Open()
                Dim name As String = "", bytes As Byte() = Nothing
                Using cmd As New SqlCommand("SELECT FileName, FileContent FROM UploadedFiles WHERE FileID=@id AND ModuleID=@m", con)
                    cmd.Parameters.AddWithValue("@id", fileID)
                    cmd.Parameters.AddWithValue("@m", SALES_ORDER_MODULE)
                    Using rd As SqlDataReader = cmd.ExecuteReader()
                        If rd.Read() Then
                            name = rd.GetString(0)
                            If Not rd.IsDBNull(1) Then bytes = CType(rd(1), Byte())
                        End If
                    End Using
                End Using
                If bytes IsNot Nothing Then
                    Using cmd As New SqlCommand("USP_IU_ImageManagerHandling", con)
                        cmd.CommandType = CommandType.StoredProcedure
                        cmd.Parameters.AddWithValue("@ImgID", 0)
                        cmd.Parameters.AddWithValue("@TransRefID", saleOrderID)
                        cmd.Parameters.AddWithValue("@TransModID", SALES_ORDER_MODULE)
                        cmd.Parameters.AddWithValue("@ImgName", If(name.Length > 100, name.Substring(0, 100), name))
                        cmd.Parameters.AddWithValue("@PrimaryImg", 1)
                        cmd.Parameters.Add("@OrgImgData", SqlDbType.Image).Value = bytes
                        cmd.Parameters.Add("@ThmbImgData", SqlDbType.Image).Value = bytes
                        cmd.Parameters.AddWithValue("@OrgImageht", "")
                        cmd.Parameters.AddWithValue("@OrgImageWidth", "")
                        cmd.Parameters.AddWithValue("@CreatedOn", DateTime.Now)
                        cmd.Parameters.AddWithValue("@Created_ExecutiveID", CInt(ctx.Session("empid")))
                        cmd.Parameters.AddWithValue("@UpdatedOn", DBNull.Value)
                        cmd.Parameters.AddWithValue("@Updated_ExecutiveID", DBNull.Value)
                        cmd.Parameters.AddWithValue("@FileType", If(name.ToLowerInvariant().EndsWith(".pdf"), "application/pdf", ""))
                        cmd.Parameters.Add("@PDFData", SqlDbType.VarBinary, -1).Value = bytes
                        cmd.ExecuteScalar()
                    End Using
                End If
                Using cmd As New SqlCommand("UPDATE UploadedFiles SET Isused=1 WHERE FileID=@id", con)
                    cmd.Parameters.AddWithValue("@id", fileID)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            msg = "Sales Order saved, but the uploaded file could not be attached: " & ex.Message
        End Try
        Try
            SaveItemMap(gid, customerID)
        Catch
            ' table not created yet: nothing to remember
        End Try
        ctx.Session("SOUploadFileID_" & gid) = Nothing
        Return msg
    End Function

    Private Shared Sub SaveItemMap(ByVal gid As String, ByVal customerID As Integer)
        If customerID = 0 Then Return
        Dim dt As DataTable = TryCast(HttpContext.Current.Session("SessSO_" & gid), DataTable)
        If dt Is Nothing OrElse Not dt.Columns.Contains("POText") Then Return
        Using con As New SqlConnection(ConnStr)
            con.Open()
            For Each row As DataRow In dt.Rows
                If row.RowState = DataRowState.Deleted Then Continue For
                If Convert.ToString(row("ICURRENT_AMD")) = "D" Then Continue For
                Dim poText As String = Convert.ToString(row("POText"))
                If poText = "" OrElse IsDBNull(row("ItemId")) Then Continue For
                Dim key As String = POItemMatcher.TextKey(poText)
                If key = "" Then Continue For
                Using cmd As New SqlCommand(
                    "IF EXISTS (SELECT 1 FROM tCustomerItemMap WHERE CustomerID=@c AND POTextKey=@k) " &
                    "UPDATE tCustomerItemMap SET ItemID=@i, POText=@t, UseCount=UseCount+1, LastUsedOn=GETDATE() WHERE CustomerID=@c AND POTextKey=@k " &
                    "ELSE INSERT INTO tCustomerItemMap (CustomerID, POTextKey, POText, ItemID, UseCount, LastUsedOn, CreatedBy) VALUES (@c,@k,@t,@i,1,GETDATE(),@e)", con)
                    cmd.Parameters.AddWithValue("@c", customerID)
                    cmd.Parameters.AddWithValue("@k", key)
                    cmd.Parameters.AddWithValue("@t", If(poText.Length > 400, poText.Substring(0, 400), poText))
                    cmd.Parameters.AddWithValue("@i", CInt(row("ItemId")))
                    cmd.Parameters.AddWithValue("@e", CInt(HttpContext.Current.Session("empid")))
                    cmd.ExecuteNonQuery()
                End Using
            Next
        End Using
    End Sub
End Class
