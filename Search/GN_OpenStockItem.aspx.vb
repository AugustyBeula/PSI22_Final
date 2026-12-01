Imports System.Data
Partial Class Search_GN_OpenStockItem
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        AddHandler GRID.SelectData, AddressOf Me.fnSelectData
        AddHandler GRID.SelectGroupData, AddressOf Me.fnSelectGroupData
    End Sub
    Sub fnSelectData()
        Dim srfn As New SearchFns()
        Dim strCurrentMode = ConfigurationManager.AppSettings("ModeFlagNm")
        '& "='X'"
        Try
            Dim strSessDtNm As String = "SessOS" ' Request.QueryString("DtNm")
            Dim strDetailFieldNm As String = "SessOSID" 'Request.QueryString("DetailFieldNm")
            Dim strModIndex As String = "1" 'Request.QueryString("ModIndex")
            Dim Qty As Double = 0
            Dim txt As New HtmlInputText
            Dim row As GridViewRow
            Dim dt As New DataTable
            Dim i As Integer
            dt = CType(Session(strSessDtNm), DataTable)

            Dim GVItems As New GridView

            GVItems = Me.GRID.FindControl("GVitems")

            Dim intItemOpenStockId, intbranchid, intStockpointid, intQuantity, intBranchName, intStockPoint, intItemName, intPartNumber, intItemid, intUOM, intuomid, intUOMScale As Int16
            intItemOpenStockId = srfn.GetGridViewColumnIndex(GVItems.Columns, "ItemOpenStockId")
            intbranchid = srfn.GetGridViewColumnIndex(GVItems.Columns, "branchid")
            intStockpointid = srfn.GetGridViewColumnIndex(GVItems.Columns, "Stockpointid")
  
            intQuantity = srfn.GetGridViewColumnIndex(GVItems.Columns, "Quantity")
            '  intBranchName = srfn.GetGridViewColumnIndex(GVItems.Columns, "BranchName")
            ' intStockPoint = srfn.GetGridViewColumnIndex(GVItems.Columns, "StockPoint")
            intPartNumber = srfn.GetGridViewColumnIndex(GVItems.Columns, "Code")
            intItemName = srfn.GetGridViewColumnIndex(GVItems.Columns, "Name")
            intItemid = srfn.GetGridViewColumnIndex(GVItems.Columns, "itemid")
            intUOM = srfn.GetGridViewColumnIndex(GVItems.Columns, "UOM")
            intuomid = srfn.GetGridViewColumnIndex(GVItems.Columns, "uomid")
            intUOMScale = srfn.GetGridViewColumnIndex(GVItems.Columns, "scale")


            ' For Each row In GVItems.Rows
            'If (Not CType(row.FindControl("txtQty"), HtmlInputText).Value.Trim = "") Then
            '    'If (Not CType(row.FindControl("txtQty"), HtmlInputText).Value Is Nothing) Then
            '    Qty = CType(row.FindControl("txtQty"), HtmlInputText).Value
            'Else
            '    Qty = 0
            'End If
            For Each row In GVItems.Rows
                Dim drUpdate() As DataRow
                drUpdate = dt.Select("ItemId='" & row.Cells(intItemid).Text & "'")
                If (CType(row.FindControl("chkSelect"), HtmlInputCheckBox).Checked) Then
                    If (drUpdate.Length <= 0) Then
 
                        Dim dr As DataRow = dt.NewRow()
                        dr("PartNumber") = row.Cells(intPartNumber).Text
                        dr("Item") = row.Cells(intItemName).Text
                        dr("ItemId") = row.Cells(intItemid).Text
                        dr("ItemOpenStockID") = row.Cells(intItemOpenStockId).Text
                        dr("OpeningStock") = row.Cells(intQuantity).Text
                        ' dr("OpeningStock") = CType(row.FindControl("Quantity"), HtmlInputText).Value
                        dr("BranchID") = Request.QueryString("branchid")  'row.Cells(intbranchid).Text
                        dr("StockPointID") = Request.QueryString("SPid") 'row.Cells(intStockpointid).Text
                        dr("UOMScale") = row.Cells(intUOMScale).Text
                        dr("UOM") = row.Cells(intUOM).Text
                        dr("AllowDeletion") = 0
                        'If dr("ItemOpenStockID") = 0 Then
                        dr(strCurrentMode) = "I"
                        'Else
                        ' dr(strCurrentMode) = "U"
                        'End If
                        dt.Rows.Add(dr)
                    End If
                End If
                If (CType(row.FindControl("chkSelect"), HtmlInputCheckBox).Checked = False) Then
                    If (drUpdate.Length >= 1) Then
                        drUpdate(0)("OpeningStock") = 0
                        If (drUpdate(0)(strCurrentMode).ToString.ToLower = "n") Then
                            drUpdate(0)(strCurrentMode) = "U"
                        End If
                    End If
                End If
            Next

            dt.AcceptChanges()
            'If (dt.Rows.Count >= 1) Then
            '    Dim drDel() As DataRow
            '    drDel = dt.Select(strCurrentMode & "='X'")
            '    ' drDel = dt.Select("X")
            '    If (drDel.Length >= 1) Then
            '        For i = 0 To drDel.Length - 1
            '            Dim delIndex As Int16 = dt.Rows.IndexOf(drDel(i))
            '            dt.Rows(delIndex).Delete()
            '        Next
            '    End If
            '    dt.AcceptChanges()
            'End If

            For Each row In GVItems.Rows
                Dim drUpdate() As DataRow
                drUpdate = dt.Select("ItemId='" & row.Cells(intItemid).Text & "'")
                If (CType(row.FindControl("chkSelect"), HtmlInputCheckBox).Checked = False) Then
                    If (drUpdate.Length >= 1) Then
                        drUpdate(0).Delete()
                        dt.AcceptChanges()
                    End If
                End If
            Next
            dt.AcceptChanges()
            If (dt.Rows.Count >= 1) Then
                Dim drDel() As DataRow
                drDel = dt.Select(strCurrentMode & "='X'")
                If (drDel.Length >= 1) Then
                    drDel(0).Delete()
                End If
            End If

            dt.AcceptChanges()
            Session(strSessDtNm) = dt
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >window.opener.postBackHiddenField('" & ConfigurationManager.AppSettings("TransactionId") & "_" & ConfigurationManager.AppSettings("ContentId") & "_hidGridFill');self.close();</script>")
        Catch ex As Exception
            Dim lblerr As Label
            lblerr = CType(GRID.FindControl("lblerrmsg"), Label)
            lblerr.Text = ex.Message
        End Try
    End Sub
    Sub fnSelectGroupData(ByVal productgroup As String)
        Dim srfn As New SearchFns()
        Dim strCurrentMode = ConfigurationManager.AppSettings("ModeFlagNm")
        Try
            Dim strSessDtNm As String = "SessOS" ' Request.QueryString("DtNm")
            Dim strDetailFieldNm As String = "SessOSID"
            Dim strModIndex As String = "1" 'Request.QueryString("ModIndex")
            Dim Qty As Double = 0
            Dim txt As New HtmlInputText

            Dim GVItems As New GridView

            GVItems = Me.GRID.FindControl("GVitems")

            Dim intItemOpenStockId, intbranchid, intStockpointid, intQuantity, intBranchName, intStockPoint, intItemName, intPartNumber, intItemid, intUOM, intuomid, intUOMScale As Int16
            intItemOpenStockId = srfn.GetGridViewColumnIndex(GVItems.Columns, "ItemOpenStockId")
            intbranchid = srfn.GetGridViewColumnIndex(GVItems.Columns, "branchid")
            intStockpointid = srfn.GetGridViewColumnIndex(GVItems.Columns, "Stockpointid")

            intQuantity = srfn.GetGridViewColumnIndex(GVItems.Columns, "Quantity")
            '  intBranchName = srfn.GetGridViewColumnIndex(GVItems.Columns, "BranchName")
            ' intStockPoint = srfn.GetGridViewColumnIndex(GVItems.Columns, "StockPoint")
            intPartNumber = srfn.GetGridViewColumnIndex(GVItems.Columns, "Code")
            intItemName = srfn.GetGridViewColumnIndex(GVItems.Columns, "Name")
            intItemid = srfn.GetGridViewColumnIndex(GVItems.Columns, "itemid")
            intUOM = srfn.GetGridViewColumnIndex(GVItems.Columns, "UOM")
            intuomid = srfn.GetGridViewColumnIndex(GVItems.Columns, "uomid")
            intUOMScale = srfn.GetGridViewColumnIndex(GVItems.Columns, "scale")

            Dim hidQuery As New HiddenField
            hidQuery = CType(Me.GRID.FindControl("hidQuery"), HiddenField)

            Dim row As GridViewRow
            Dim dt As New DataTable
            dt = CType(Session(strSessDtNm), DataTable)
        

            Dim dsItem As New DataSet
            Dim dbac As DBAccess.DBAccess = New DBAccess.DBAccess
            Dim strparam As String = ""
            'strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("branchid"), 1)
            'strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Request.QueryString("dt"), 1)
            'strparam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, productgroup, 0)
            'dsItem = dbac.fn_sp_DataSet("SP_00158_itemPricGroup", strparam)

            dsItem = dbac.fn_SQL_DataSet(hidQuery.Value)


            dt.Rows.Clear()
            Dim i As Int16
            If (Not dsItem Is Nothing) Then
                For i = 0 To dsItem.Tables(0).Rows.Count - 1
                    Dim drUpdate() As DataRow
                    drUpdate = dt.Select("ItemId='" & dsItem.Tables(0).Rows(i)("ItemId") & "'")
                    If (drUpdate.Length <= 0) Then
                        Dim dr As DataRow = dt.NewRow()
                        dr("PartNumber") = dsItem.Tables(0).Rows(i)("code")
                        dr("Item") = dsItem.Tables(0).Rows(i)("Name")
                        dr("ItemId") = dsItem.Tables(0).Rows(i)("itemid")
                        If (Not IsDBNull(dsItem.Tables(0).Rows(i)("ItemOpenStockID"))) Then
                            dr("ItemOpenStockID") = dsItem.Tables(0).Rows(i)("ItemOpenStockID")
                        Else
                            dr("ItemOpenStockID") = 0
                        End If
                        dr("OpeningStock") = dsItem.Tables(0).Rows(i)("ItemOpenStockID")
                        ' dr("OpeningStock") = CType(row.FindControl("Quantity"), HtmlInputText).Value
                        dr("BranchID") = Request.QueryString("branchid")  'row.Cells(intbranchid).Text
                        dr("StockPointID") = Request.QueryString("SPid") 'row.Cells(intStockpointid).Text
                        dr("UOMScale") = dsItem.Tables(0).Rows(i)("ItemOpenStockID")
                        dr("UOM") = dsItem.Tables(0).Rows(i)("ItemOpenStockID")
                        'If dr("ItemOpenStockID") = 0 Then
                        dr(strCurrentMode) = "I"
                        'Else
                        dr(strCurrentMode) = "I"
                        dt.Rows.Add(dr)
                    End If
                Next
            End If
            dt.AcceptChanges()
            If (dt.Rows.Count >= 1) Then
                Dim drDel() As DataRow
                drDel = dt.Select(strCurrentMode & "='X'")
                If (drDel.Length >= 1) Then
                    drDel(0).Delete()
                End If
            End If
            dt.AcceptChanges()
            Session(strSessDtNm) = dt
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >window.opener.postBackHiddenField('" & ConfigurationManager.AppSettings("TransactionId") & "_" & ConfigurationManager.AppSettings("ContentId") & "_hidGridFill');self.close();</script>")
        Catch ex As Exception
            Dim lblerr As Label
            lblerr = CType(GRID.FindControl("lblerrmsg"), Label)
            lblerr.Text = ex.Message
        End Try
    End Sub

End Class
