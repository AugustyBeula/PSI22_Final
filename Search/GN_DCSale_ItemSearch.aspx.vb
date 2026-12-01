Imports System.Data
Partial Class Search_GN_DCSale_ItemSearch
    Inherits System.Web.UI.Page
    Dim strCurrentMode As String = "ICURRENT_AMD='X'"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        AddHandler GRID.SelectData, AddressOf Me.fnSelectData
    End Sub
    Sub fnSelectData()

        Dim strCurrentMode = ConfigurationManager.AppSettings("ModeFlagNm")
        Try
            Dim srfn As New SearchFns()
            Dim strSessDtNm As String = "SessDCSales" ' Request.QueryString("DtNm")
            Dim strSessDtId As String = ""
            strSessDtId = "SessDCSalesID"
            Dim strDetailFieldNm As String = "DCSalesDetailId" 'Request.QueryString("DetailFieldNm")
            Dim strModIndex As String = "1" 'Request.QueryString("ModIndex")
            Dim Qty As Double = 0
            Dim txt As New HtmlInputText
            Dim row As GridViewRow
            Dim dt As New DataTable
            dt = CType(Session(strSessDtNm), DataTable)
            Dim GVItems As New GridView
            GVItems = Me.GRID.FindControl("GVItems")
            Dim intPartNumber, intItem, intItemid, intSaleRate, intPurchaseRate, intStockRate, intQty, intUOM, intUOMid, intuomscale, intRatetype As Int16
            Dim inttaxid, inttaxper As Int16
            Dim dblIDis, dblCDis As Double
            intPartNumber = srfn.GetGridViewColumnIndex(GVItems.Columns, "Code")
            intItemid = srfn.GetGridViewColumnIndex(GVItems.Columns, "itemid")
            dblIDis = srfn.GetGridViewColumnIndex(GVItems.Columns, "disPer")
            dblCDis = srfn.GetGridViewColumnIndex(GVItems.Columns, "CustDis")
            intItem = srfn.GetGridViewColumnIndex(GVItems.Columns, "Name")
            intPurchaseRate = srfn.GetGridViewColumnIndex(GVItems.Columns, "purchaserate")
            intSaleRate = srfn.GetGridViewColumnIndex(GVItems.Columns, "salerate")
            intStockRate = srfn.GetGridViewColumnIndex(GVItems.Columns, "stockrate")
            intQty = srfn.GetGridViewColumnIndex(GVItems.Columns, "Qty")
            intUOM = srfn.GetGridViewColumnIndex(GVItems.Columns, "UOM")
            intUOMid = srfn.GetGridViewColumnIndex(GVItems.Columns, "uomid")
            intuomscale = srfn.GetGridViewColumnIndex(GVItems.Columns, "scale")
            intRatetype = srfn.GetGridViewColumnIndex(GVItems.Columns, "Saleratetype")
            'intRatetype = srfn.GetGridViewColumnIndex(GVItems.Columns, "RateType")
            inttaxid = srfn.GetGridViewColumnIndex(GVItems.Columns, "taxid")
            inttaxper = srfn.GetGridViewColumnIndex(GVItems.Columns, "taxper")
            Dim dblsalrate As Double


            For Each row In GVItems.Rows
                '  Qty = CType(row.FindControl("txtQty"), HtmlInputText).Value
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
                        dr("SONo") = 0
                        dr("SOID") = 0
                        'dr("TaxID") = 1 'row.Cells(inttaxid).Text
                        'dr("EnterableQty") = 0
                        'dr("CurrentQty") = 0
                        'dr("TaxPre") = 1 'row.Cells(inttaxper).Text
                        dr("SOItem_SODetailId") = row.Cells(intPartNumber).Text
                        dr("SOItem_SODetailId_id") = "-1" 'row.Cells(intItemid).Text
                        dr("PartNumber") = row.Cells(intPartNumber).Text
                        dr("ItemName") = row.Cells(intItem).Text
                        dr("ItemId") = row.Cells(intItemid).Text
                        dr("DCSalesDetailId") = 0
                        Select Case strModIndex
                            Case 1 ' Sales Module - Sale Rate
                                dr("Rate") = row.Cells(intSaleRate).Text
                            Case 2 ' Purchase Module - Purchase Rate
                                dr("Rate") = row.Cells(intPurchaseRate).Text
                            Case 3 ' Stock Module - Stock Rate
                                dr("Rate") = row.Cells(intStockRate).Text
                        End Select

                        dr("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                        dr("UOM") = row.Cells(intUOM).Text
                        dr("UOMId") = row.Cells(intUOMid).Text
                        dr("RateType") = row.Cells(intRatetype).Text
                        If CInt(dr("RateType")) = 1 Then
                            dr("IDisPer") = "0"
                            dr("CDisPer") = "0"
                        Else
                            dr("IDisPer") = row.Cells(dblIDis).Text
                            dr("CDisPer") = row.Cells(dblCDis).Text
                        End If
                        dblsalrate = Val(dr("Rate")) - ((Val(dr("Rate")) * Val(dr("IDisPer"))) / 100)
                        dr("SaleRate") = dblsalrate - (dblsalrate * Val(dr("CDisPer")) / 100)
                        dr("amount") = dr("SaleRate") * dr("Qty")
                        'dr("QtyReceived") = "0"
                        dr("UOMScale") = row.Cells(intuomscale).Text

                        dr("allowdeletion") = "0"
                        dr("ICURRENT_AMD") = "I"
                        dt.Rows.Add(dr)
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
            'srfn.sb_DataTblFilter(dt, "Qty")
            srfn.sb_DataTblDeleteNODEL(dt, "Qty", strSessDtId, "DCSalesDetailId")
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

