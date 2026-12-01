Imports System.Data
Partial Class Search_GN_PhysicalStockItem
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        AddHandler GRID.SelectData, AddressOf Me.fnSelectData
    End Sub
    Sub fnSelectData()
        Dim srfn As New SearchFns()
        Dim strCurrentMode = ConfigurationManager.AppSettings("ModeFlagNm")
        '& "='X'"
        Try
            Dim strSessDtNm As String = "SessPS" ' Request.QueryString("DtNm")
            Dim strDetailFieldNm As String = "SessPSID" 'Request.QueryString("DetailFieldNm")
            Dim strModIndex As String = "1" 'Request.QueryString("ModIndex")
            Dim Qty As Double = 0
            Dim txt As New HtmlInputText
            Dim row As GridViewRow
            Dim dt As New DataTable
            Dim i As Integer
            dt = CType(Session(strSessDtNm), DataTable)

            Dim GVItems As New GridView

            GVItems = Me.GRID.FindControl("GVitems")

            Dim intItemPhysicalStockId, intbranchid, intStockpointid, intQuantity, intBranchName, intStockPoint, intItemName, intPartNumber, intItemid, intUOM, intuomid, intUOMScale As Int16
            intItemPhysicalStockId = srfn.GetGridViewColumnIndex(GVItems.Columns, "ItemPhysicalStockId")
            intbranchid = srfn.GetGridViewColumnIndex(GVItems.Columns, "branchid")
            intStockpointid = srfn.GetGridViewColumnIndex(GVItems.Columns, "Stockpointid")

            intQuantity = srfn.GetGridViewColumnIndex(GVItems.Columns, "Quantity")
            intBranchName = srfn.GetGridViewColumnIndex(GVItems.Columns, "BranchName")
            intStockPoint = srfn.GetGridViewColumnIndex(GVItems.Columns, "StockPoint")
            intPartNumber = srfn.GetGridViewColumnIndex(GVItems.Columns, "Code")
            intItemName = srfn.GetGridViewColumnIndex(GVItems.Columns, "Name")
            intItemid = srfn.GetGridViewColumnIndex(GVItems.Columns, "Itemid")
            intUOM = srfn.GetGridViewColumnIndex(GVItems.Columns, "UOM")
            intuomid = srfn.GetGridViewColumnIndex(GVItems.Columns, "uomid")
            intUOMScale = srfn.GetGridViewColumnIndex(GVItems.Columns, "scale")

            For Each row In GVItems.Rows
                If (Not CType(row.FindControl("txtQty"), HtmlInputText).Value Is Nothing) Then
                    Qty = CType(row.FindControl("txtQty"), HtmlInputText).Value
                Else
                    Qty = 0
                End If
                Dim drUpdate() As DataRow
                drUpdate = dt.Select("ItemId='" & row.Cells(intItemid).Text & "'")
                If (Qty > 0) Then
                    If (drUpdate.Length <= 0) Then
                        Dim dr As DataRow = dt.NewRow()
                        dr("PartNumber") = row.Cells(intPartNumber).Text
                        dr("Item") = row.Cells(intItemName).Text
                        dr("ItemId") = row.Cells(intItemid).Text
                        dr("ItemPhysicalStockID") = row.Cells(intItemPhysicalStockId).Text
                        '  dr("PhysicalStock") = row.Cells(intQuantity).Text
                        dr("PhysicalStock") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                        dr("BranchID") = row.Cells(intbranchid).Text
                        dr("StockPointID") = row.Cells(intStockpointid).Text
                        dr("UOM") = row.Cells(intUOM).Text
                        dr("UOMScale") = row.Cells(intUOMScale).Text
                        dr(strCurrentMode) = "I"
                        dt.Rows.Add(dr)
                    End If
                End If

                If (drUpdate.Length >= 1) Then
                    drUpdate(0)("PhysicalStock") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                    If (drUpdate(0)(strCurrentMode).ToString.ToLower = "n") Then
                        drUpdate(0)(strCurrentMode) = "U"
                    End If
                End If
               
            Next
            dt.AcceptChanges()
            If (dt.Rows.Count >= 1) Then
                Dim drDel() As DataRow
                drDel = dt.Select(strCurrentMode & "='X'")

                If (drDel.Length >= 1) Then
                    For i = 0 To drDel.Length - 1
                        Dim delIndex As Int16 = dt.Rows.IndexOf(drDel(i))
                        dt.Rows(delIndex).Delete()
                    Next
                End If
                dt.AcceptChanges()
            End If

            Session(strSessDtNm) = dt
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >window.opener.postBackHiddenField('" & ConfigurationManager.AppSettings("TransactionId") & "_" & ConfigurationManager.AppSettings("ContentId") & "_hidGridFill');self.close();</script>")
        Catch ex As Exception
            Dim lblerr As Label
            lblerr = CType(GRID.FindControl("lblerrmsg"), Label)
            lblerr.Text = ex.Message
        End Try
    End Sub

End Class
