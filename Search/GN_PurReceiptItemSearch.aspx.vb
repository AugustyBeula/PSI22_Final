Imports System.Data
Partial Class Search_GN_PurReceiptItemSearch
    Inherits System.Web.UI.Page
    Dim strCurrentMode As String = "ICURRENT_AMD='X'"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        AddHandler GRID.SelectData, AddressOf Me.fnSelectData
        'Session("sessionPopUpQuery") = " mCustomers.CustomerID =" & Request.QueryString("customerid") & " and  branchid=" & Session("branchid")
        Session("sessionPopUpQuery") = " mSuppliers.SupplierID =" & Request.QueryString("supplierid") & " and  branchid=" & Session("branchid")
    End Sub

    Sub fnSelectData()

        Dim strCurrentMode = ConfigurationManager.AppSettings("ModeFlagNm")
        Try
            Dim srfn As New SearchFns()
            Dim strSessDtNm As String = "SessPurReceipt"
            Dim Qty As Double = 0
            Dim txt As New HtmlInputText
            Dim row As GridViewRow
            Dim dt As New DataTable

            dt = CType(Session(strSessDtNm), DataTable)
            Dim GVItems As New GridView
            GVItems = Me.GRID.FindControl("GVItems")
            Dim intPartNumber, intItem, intItemid, intSaleRate, intPurchaseRate, intStockRate, intQty, intUOM, intUOMid, intuomscale, intratetype As Int16
            Dim inttaxid, inttaxper As Int16
            intPartNumber = srfn.GetGridViewColumnIndex(GVItems.Columns, "Code")
            intItemid = srfn.GetGridViewColumnIndex(GVItems.Columns, "itemid")
            intItem = srfn.GetGridViewColumnIndex(GVItems.Columns, "Name")
            intPurchaseRate = srfn.GetGridViewColumnIndex(GVItems.Columns, "purchaserate")
            intSaleRate = srfn.GetGridViewColumnIndex(GVItems.Columns, "salerate")
            intStockRate = srfn.GetGridViewColumnIndex(GVItems.Columns, "stockrate")
            intQty = srfn.GetGridViewColumnIndex(GVItems.Columns, "Qty")
            intUOM = srfn.GetGridViewColumnIndex(GVItems.Columns, "UOM")
            intUOMid = srfn.GetGridViewColumnIndex(GVItems.Columns, "uomid")
            intuomscale = srfn.GetGridViewColumnIndex(GVItems.Columns, "scale")
            inttaxid = srfn.GetGridViewColumnIndex(GVItems.Columns, "taxid")
            inttaxper = srfn.GetGridViewColumnIndex(GVItems.Columns, "taxper")
            intratetype = srfn.GetGridViewColumnIndex(GVItems.Columns, "Purchaseratetype")

 
         
            For Each row In GVItems.Rows
                ' Qty = CType(row.FindControl("txtQty"), HtmlInputText).Value
                If (Not CType(row.FindControl("txtQty"), HtmlInputText).Value.Trim = "") Then
                    'If (Not CType(row.FindControl("txtQty"), HtmlInputText).Value Is Nothing) Then
                    Qty = CType(row.FindControl("txtQty"), HtmlInputText).Value
                Else
                    Qty = 0
                End If

                Dim drUpdate() As DataRow
                drUpdate = dt.Select("ItemId=" & row.Cells(intItemid).Text)
                If (Qty > 0) Then
                    If (drUpdate.Length <= 0) Then
                        Dim dr As DataRow = dt.NewRow()

                        dr("PONo") = 0
                        dr("POID") = 0
                        dr("TaxID") = row.Cells(inttaxid).Text
                        dr("EnterableQty") = 0
                        dr("CurrentQty") = 0
                        dr("TaxPercent") = row.Cells(inttaxper).Text
                        dr("PartNumber") = row.Cells(intPartNumber).Text.Replace("&quot;", """")
                        dr("POItem_PODetailId") = row.Cells(intPartNumber).Text.Replace("&quot;", """")
                        dr("Item") = row.Cells(intItem).Text.Replace("&quot;", """")
                        dr("POItem_PODetailId_Id") = 0
                        dr("ItemId") = row.Cells(intItemid).Text
                        dr("PurReceiptDetailId") = 0
                        dr("Rate") = row.Cells(intPurchaseRate).Text
                        dr("BaseRate") = row.Cells(intPurchaseRate).Text
                        dr("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                        dr("BaseQty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                        dr("UOM") = row.Cells(intUOM).Text
                        dr("UOMId") = row.Cells(intUOMid).Text
                        dr("BaseUOM") = row.Cells(intUOM).Text
                        dr("BaseUOMID") = row.Cells(intUOMid).Text
                        dr("amount") = dr("Rate") * dr("Qty")
                        'dr("QtyReceived") = "0"
                        dr("UOMScale") = row.Cells(intuomscale).Text
                        dr("Trans_Scale") = row.Cells(intuomscale).Text
                        dr("allowdeletion") = "0"
                        dr("RateType") = row.Cells(intratetype).Text
                        dr("ICURRENT_AMD") = "I"
                        dt.Rows.Add(dr)
                        'Trans_Scale,
                        'BaseUOM,
                        'BaseUOMID,
                        'BaseQty,
                        'BaseRate
                    End If
                End If
                If (drUpdate.Length >= 1) Then
                    drUpdate(0)("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                    drUpdate(0)("Amount") = drUpdate(0)("rate") * drUpdate(0)("qty")
                    If (drUpdate(0)("ICURRENT_AMD") = "N") Then
                        drUpdate(0)("ICURRENT_AMD") = "U"
                    End If
                End If
            Next
            dt.AcceptChanges()
            srfn.sb_DataTblDelete(dt, "Qty", "SessPurReceiptID", "PurReceiptDetailId", "allowdeletion")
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
