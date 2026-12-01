Imports System.Data
Partial Class GN_ItemSearch
    Inherits System.Web.UI.Page
    Dim strFCheck As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        strFCheck = Request.QueryString("FormId")
        If (Not Page.IsPostBack) Then
            Try
                Dim dbac As New DBAccess.DBAccess
                Dim ds As DataSet = New DataSet()
                ds = dbac.fn_sp_DataSet("sp_00141_S_ItemsDet", "")
                If Not ds Is Nothing Then
                    GV_ItemList.DataSource = ds.Tables(0)
                    GV_ItemList.DataBind()
                Else
                    GV_ItemList.DataSource = Nothing
                    GV_ItemList.DataBind()
                End If
            Catch ex As Exception
                lblerrmsg.Text = ex.Message
            End Try
        End If
    End Sub
    Protected Sub btnItemSelect_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnItemSelect.Click
        Try
            Dim dbac As New DBAccess.DBAccess
            Dim ds As DataSet = New DataSet()
            Dim dt As DataTable
            Dim chkItem As CheckBox
            Dim ItemCode As String
            Dim strparam As String
            Select Case strFCheck
                Case "ItemP"
                    dt = CType(Session("SessItem"), DataTable)
                Case "PhyStock"
                    dt = CType(Session("SessPs"), DataTable)
                Case "OpenStock"
                    dt = CType(Session("SessOS"), DataTable)
            End Select

            Dim Dv As New DataView
            Dv = dt.DefaultView
            Dim i, j As Int16
            Dim txtpart(Dv.Count - 1) As String
            For i = 0 To Dv.Count - 1
                txtpart(i) = Dv.Table.Rows(i).Item(0)
            Next
            Dim strpart(GV_ItemList.Rows.Count - 1) As String
            Dim dr As DataRow
            Dim intIndex As Int16
            ' Dim gvitem As DataRow
            For intIndex = 0 To GV_ItemList.Rows.Count - 1
                chkItem = GV_ItemList.Rows(intIndex).FindControl("chk_SelectItem")
                ItemCode = GV_ItemList.Rows(intIndex).Cells(0).Text
                If (chkItem.Checked) Then
                    strpart(intIndex) = ItemCode
                End If
            Next
            For i = 0 To Dv.Count - 1
                For j = 0 To GV_ItemList.Rows.Count - 1
                    If strpart(j) = txtpart(i) Then
                        strpart(j) = Nothing
                    End If
                Next
            Next

            Select Case strFCheck
                Case "ItemP"
                    Dim dateitemprice As DateTime = CType(Request.QueryString("datItem"), DateTime)
                    For i = 0 To GV_ItemList.Rows.Count - 1
                        If strpart(i) <> Nothing Then
                            strparam = dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strpart(i), 1)
                            strparam &= dbac.fn_concat("CurrentDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Format(dateitemprice, "dd-MMM-yy"), 0)
                            ds = dbac.fn_sp_DataSet("SP_00153_s_tmItemRates", strparam)
                            If Not ds Is Nothing Then
                                If (ds.Tables(0).Rows.Count > 0) Then
                                    dr = dt.NewRow
                                    dr("PartNumber") = strpart(i)
                                    dr("ItemName") = ds.Tables(0).Rows(0)("Name")
                                    dr("ItemId") = ds.Tables(0).Rows(0)("ItemId")
                                    dr("ItemRateID") = "0"
                                    dr("LastPurchaseRate") = ds.Tables(0).Rows(0)("PurRate")
                                    dr("purSetON") = Format(dateitemprice, "dd-MMM-yy")
                                    dr("PurNewRate") = "0"
                                    dr("LastSalesRate") = ds.Tables(0).Rows(0)("SaleRate")
                                    dr("salSetON") = Format(dateitemprice, "dd-MMM-yy")
                                    dr("SalNewRate") = "0"
                                    dr("LastStockRate") = ds.Tables(0).Rows(0)("StockRate")
                                    dr("StockSetON") = Format(dateitemprice, "dd-MMM-yy")
                                    dr("StockNewRate") = "0"
                                    dt.Rows.Add(dr)
                                    dt.AcceptChanges()
                                End If
                            End If
                        End If
                    Next
                    Session("SessItem") = dt
                Case "PhyStock"
                    Session("PhysicalIndexPopup") = True
                    For i = 0 To GV_ItemList.Rows.Count - 1
                        If strpart(i) <> Nothing Then
                            ds = dbac.fn_sp_DataSet("sp_s_00193_Stock", dbac.fn_concat("itemcode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strpart(i), 0))
                            If Not ds Is Nothing Then
                                If (ds.Tables(0).Rows.Count > 0) Then
                                    dr = dt.NewRow
                                    dr("PartNumber") = strpart(i)
                                    dr("Item") = ds.Tables(0).Rows(0)("itemname")
                                    dr("ItemId") = ds.Tables(0).Rows(0)("itemid")
                                    dr("itemphysicalstockid") = "0"
                                    dr("PhysicalStock") = "0"
                                    dr("UOM") = ds.Tables(0).Rows(0)("uomnm")
                                    dr("BranchID") = Request.QueryString("bid")
                                    dr("StockpointID") = Request.QueryString("sid")
                                    dt.Rows.Add(dr)
                                    dt.AcceptChanges()
                                End If
                            End If
                        End If
                    Next
                    Session("SessPs") = dt
                Case "OpenStock"
                    For i = 0 To GV_ItemList.Rows.Count - 1
                        If strpart(i) <> Nothing Then
                            ds = dbac.fn_sp_DataSet("sp_s_00203_Stock", dbac.fn_concat("ItemOpenStockID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strpart(i), 0))
                            If Not ds Is Nothing Then
                                If (ds.Tables(0).Rows.Count > 0) Then
                                    dr = dt.NewRow
                                    dr("PartNumber") = strpart(i)
                                    dr("Item") = ds.Tables(0).Rows(0)("itemname")
                                    dr("ItemId") = ds.Tables(0).Rows(0)("itemid")
                                    If Not IsDBNull(ds.Tables(0).Rows(0)("openstockid")) Then
                                        dr("ItemOpenStockID") = ds.Tables(0).Rows(0)("openstockid")
                                    Else
                                        dr("ItemOpenStockID") = 0
                                    End If
                                    If Not IsDBNull(ds.Tables(0).Rows(0)("Quantity")) Then
                                        If ds.Tables(0).Rows(0)("Quantity") > 0 Then
                                            dr("OpeningStock") = ds.Tables(0).Rows(0)("Quantity")
                                        End If
                                    Else
                                        dr("OpeningStock") = 0
                                    End If
                                    dr("UOM") = ds.Tables(0).Rows(0)("uomnm")
                                    dr("BranchID") = Request.QueryString("bid")
                                    dr("StockpointID") = Request.QueryString("sid")
                                    dt.Rows.Add(dr)
                                    dt.AcceptChanges()
                                End If
                            End If
                        End If
                    Next
                    Session("SessOS") = dt
            End Select
            Session("PhysicalIndexPopup") = True
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >window.opener.postBackHiddenField('IdeatecTransaction$Content$HiddenSecondLevel');self.close();</script>")
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
       
    End Sub
End Class
