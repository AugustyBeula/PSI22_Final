Imports System.Data
Partial Class Search_GN_SpareIssueItem
    Inherits System.Web.UI.Page
    Dim HidGuid As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        HidGuid = Request.QueryString("GUID")
        AddHandler GRID.SelectData, AddressOf Me.fnSelectData
    End Sub

    Sub fnSelectData()
 
        Dim srfn As New SearchFns()
        Dim strCurrentMode = ConfigurationManager.AppSettings("ModeFlagNm")
        Try
            HidGuid = Request.QueryString("GUID")
            Dim strSessDtNm As String = "SessSpareIss" + "_" + HidGuid ' Request.QueryString("DtNm")
            Dim strDetailFieldNm As String = "SessSpareIssId" + "_" + HidGuid 'Request.QueryString("DetailFieldNm")
            Dim strModIndex As String = "1" 'Request.QueryString("ModIndex")
            Dim Qty As Double = 0
            Dim txt As New HtmlInputText
            Dim row As GridViewRow
            Dim dt As New DataTable
            dt = CType(Session(strSessDtNm), DataTable)
            Dim GVItems As New GridView
            GVItems = Me.GRID.FindControl("GVitems")
            Dim intPartNumber, intItem, intItemid, intSaleRate, intPurchaseRate, intStockRate, intQty, intUOM, intUOMid, intuomscale As Int16
            intPartNumber = srfn.GetGridViewColumnIndex(GVItems.Columns, "Code")
            intItemid = srfn.GetGridViewColumnIndex(GVItems.Columns, "itemid")
            intItem = srfn.GetGridViewColumnIndex(GVItems.Columns, "Name")
            intPurchaseRate = srfn.GetGridViewColumnIndex(GVItems.Columns, "purchaserate")
            intSaleRate = srfn.GetGridViewColumnIndex(GVItems.Columns, "salerate")
            intStockRate = srfn.GetGridViewColumnIndex(GVItems.Columns, "stockrate")
            intQty = srfn.GetGridViewColumnIndex(GVItems.Columns, "QtyIssued")
            intUOM = srfn.GetGridViewColumnIndex(GVItems.Columns, "UOM")
            intUOMid = srfn.GetGridViewColumnIndex(GVItems.Columns, "uomid")
            intuomscale = srfn.GetGridViewColumnIndex(GVItems.Columns, "scale")

            For Each row In GVItems.Rows
                '   If (Not CType(row.FindControl("txtQty"), HtmlInputText).Value Is Nothing) Then
                If (Not CType(row.FindControl("txtQty"), HtmlInputText).Value.Trim = "") Then
                    Qty = CType(row.FindControl("txtQty"), HtmlInputText).Value
                Else
                    Qty = 0
                End If
                Dim drUpdate() As DataRow
                drUpdate = dt.Select("ItemId=" & row.Cells(intItemid).Text)
                If (Qty > 0) Then
                    If (drUpdate.Length <= 0) Then
                        Dim dr As DataRow = dt.NewRow()
                        dr("PartNumber") = row.Cells(intPartNumber).Text
                        dr("Item") = row.Cells(intItem).Text
                        dr("ItemId") = row.Cells(intItemid).Text
                        dr("SIssDetailID") = 0
                        ' dr("Rate") = row.Cells(intPurchaseRate).Text
                        dr("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                        dr("UOM") = row.Cells(intUOM).Text
                        dr("UOMId") = row.Cells(intUOMid).Text
                        '   dr("amount") = dr("Rate") * dr("Qty")
                        '   dr("QtyIssued") = "0"
                        dr("UOMScale") = row.Cells(intuomscale).Text
                        dr("allowdeletion") = "0"
                        dr(strCurrentMode) = "I"
                        dt.Rows.Add(dr)
                    End If
                End If
                If (drUpdate.Length >= 1) Then
                    drUpdate(0)("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                    ' drUpdate(0)("Amount") = drUpdate(0)("rate") * drUpdate(0)("qty")
                    If (drUpdate(0)(strCurrentMode).ToString.ToLower = "n") Then
                        drUpdate(0)(strCurrentMode) = "U"
                    End If
                End If
            Next
            dt.AcceptChanges()
            'srfn.sb_DataTblFilter(dt, "Qty")

            srfn.sb_DataTblDelete(dt, "Qty", "SessSpareIssId", "SIssDetailID", "allowdeletion")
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

'    Dim srfn As New SearchFns()
'    Dim strCurrentMode = ConfigurationManager.AppSettings("ModeFlagNm")
'    Try
'        Dim strSessDtNm As String = "SessSpareIss" ' Request.QueryString("DtNm")
'        Dim strDetailFieldNm As String = "SessSpareIssId" 'Request.QueryString("DetailFieldNm")
'        Dim strModIndex As String = "1" 'Request.QueryString("ModIndex")
'        Dim Qty As Double = 0
'        Dim txt As New HtmlInputText
'        Dim row As GridViewRow
'        Dim dt As New DataTable
'        dt = CType(Session(strSessDtNm), DataTable)
'        Dim GVItems As New GridView
'        GVItems = Me.GRID.FindControl("GVitems")
'        Dim intPartNumber, intItem, intItemid, intSaleRate, intPurchaseRate, intStockRate, intQty, intUOM, intUOMid, intuomscale As Int16
'        intPartNumber = srfn.GetGridViewColumnIndex(GVItems.Columns, "Code")
'        intItemid = srfn.GetGridViewColumnIndex(GVItems.Columns, "itemid")
'        intItem = srfn.GetGridViewColumnIndex(GVItems.Columns, "Name")
'        intPurchaseRate = srfn.GetGridViewColumnIndex(GVItems.Columns, "purchaserate")
'        intSaleRate = srfn.GetGridViewColumnIndex(GVItems.Columns, "salerate")
'        intStockRate = srfn.GetGridViewColumnIndex(GVItems.Columns, "stockrate")
'        intQty = srfn.GetGridViewColumnIndex(GVItems.Columns, "QtyIssued")
'        intUOM = srfn.GetGridViewColumnIndex(GVItems.Columns, "UOM")
'        intUOMid = srfn.GetGridViewColumnIndex(GVItems.Columns, "uomid")
'        intuomscale = srfn.GetGridViewColumnIndex(GVItems.Columns, "scale")

'        For Each row In GVItems.Rows
'            If (Not CType(row.FindControl("txtQty"), HtmlInputText).Value Is Nothing) Then
'                Qty = CType(row.FindControl("txtQty"), HtmlInputText).Value
'            Else
'                Qty = 0
'            End If
'            Dim drUpdate() As DataRow
'            drUpdate = dt.Select("ItemId=" & row.Cells(intItemid).Text)
'            If (Qty > 0) Then
'                If (drUpdate.Length <= 0) Then
'                    Dim dr As DataRow = dt.NewRow()
'                    dr("PartNumber") = row.Cells(intPartNumber).Text
'                    dr("Item") = row.Cells(intItem).Text
'                    dr("ItemId") = row.Cells(intItemid).Text
'                    dr("SIssDetailID") = 0
'                    'Select Case strModIndex
'                    '    Case 1 ' Sales Module - Sale Rate
'                    '        dr("Rate") = row.Cells(intSaleRate).Text
'                    '    Case 2 ' Purchase Module - Purchase Rate
'                    'dr("Rate") = row.Cells(intPurchaseRate).Text
'                    '    Case 3 ' Stock Module - Stock Rate
'                    'dr("Rate") = row.Cells(intStockRate).Text
'                    'End Select

'                    dr("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
'                    dr("UOM") = row.Cells(intUOM).Text
'                    dr("UOMId") = row.Cells(intUOMid).Text
'                    ' dr("amount") = dr("Rate") * dr("Qty")

'                    dr("UOMScale") = row.Cells(intuomscale).Text
'                    dr("allowdeletion") = "0"
'                    dr(strCurrentMode) = "I"
'                    dt.Rows.Add(dr)
'                Else
'                    If (drUpdate.Length >= 1) Then
'                        drUpdate(0)("QtyIssued") = CType(row.FindControl("txtQty"), HtmlInputText).Value
'                        '  drUpdate(0)("amount") = drUpdate(0)("Rate") * drUpdate(0)("Qty")
'                        drUpdate(0)(strCurrentMode) = "U"
'                    End If
'                End If
'            Else
'                If (drUpdate.Length >= 1) Then
'                    drUpdate(0)("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
'                    '  drUpdate(0)("amount") = drUpdate(0)("Rate") * drUpdate(0)("Qty")
'                    drUpdate(0)(strCurrentMode) = "U"
'                End If
'            End If
'        Next
'        dt.AcceptChanges()

'        '    Dim i As Int16
'        'If (dt.Rows.Count > 1) Then
'        '    Dim drDel() As DataRow
'        '    drDel = dt.Select(strCurrentMode)
'        '    If (drDel.Length >= 1) Then
'        '        For i = 0 To drDel.Length - 1
'        '            Dim delIndex As Int16 = dt.Rows.IndexOf(drDel(i))
'        '            dt.Rows(delIndex).Delete()
'        '        Next

'        '    End If
'        'End If
'        srfn.sb_DataTblFilter(dt, "QtyIssued")
'        dt.AcceptChanges()
'        Session(strSessDtNm) = dt
'        Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >window.opener.postBackHiddenField('" & ConfigurationManager.AppSettings("TransactionId") & "_" & ConfigurationManager.AppSettings("ContentId") & "_hidGridFill');self.close();</script>")
'    Catch ex As Exception
'        Dim lblerr As Label
'        lblerr = CType(GRID.FindControl("lblerrmsg"), Label)
'        lblerr.Text = ex.Message
'    End Try
'End Sub
'End Class
