Imports System.Data
Partial Class Search_GN_ProInvItemSearch_OLD
    Inherits System.Web.UI.Page
    Dim strCurrentMode As String = "ICURRENT_AMD='X'"
    Dim dbac As New DBAccess.DBAccess
    Dim HidGuid As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        HidGuid = Request.QueryString("GUID")
        AddHandler GRID.SelectData, AddressOf Me.fnSelectData
        Session("sessionPopUpQuery") = " mCustomers.CustomerID =" & Request.QueryString("customerid") & " and  branchid=" & Session("branchid")
    End Sub

    Sub fnSelectData()
        Try

            Dim srfn As New SearchFns()
            Dim strSessDtNm As String = "SessPI" + "_" + HidGuid ' Request.QueryString("DtNm")
            Dim strDetailFieldNm As String = "PIDetailId" 'Request.QueryString("DetailFieldNm")
            Dim strModIndex As String = "1" 'Request.QueryString("ModIndex")
            Dim Qty As Double = 0
            Dim txt As New HtmlInputText
            Dim row As GridViewRow
            Dim dt As New DataTable
            dt = CType(Session(strSessDtNm), DataTable)
            Dim GVItems As New GridView
            GVItems = Me.GRID.FindControl("GVitems")
            Dim intPartNumber, intItem, intItemid, intSaleRate, intPurchaseRate, intStockRate, intQty, intUOM, intUOMid, intuomscale, intRateType, intIDis, intCDis, inttaxid, inttaxper As Int16
            intPartNumber = GetGridViewColumnIndex(GVItems.Columns, "Code")
            intItemid = GetGridViewColumnIndex(GVItems.Columns, "itemid")
            intItem = GetGridViewColumnIndex(GVItems.Columns, "Name")
            intPurchaseRate = GetGridViewColumnIndex(GVItems.Columns, "PurchaseRate")
            intSaleRate = GetGridViewColumnIndex(GVItems.Columns, "SaleRate")
            intStockRate = GetGridViewColumnIndex(GVItems.Columns, "StockRate")
            intQty = GetGridViewColumnIndex(GVItems.Columns, "Qty")
            intUOM = GetGridViewColumnIndex(GVItems.Columns, "UOM")
            intUOMid = GetGridViewColumnIndex(GVItems.Columns, "uomid")
            intuomscale = GetGridViewColumnIndex(GVItems.Columns, "scale")
            intRateType = GetGridViewColumnIndex(GVItems.Columns, "SaleRateType")
            intIDis = GetGridViewColumnIndex(GVItems.Columns, "disPer")
            intCDis = GetGridViewColumnIndex(GVItems.Columns, "CustDis")
            inttaxid = srfn.GetGridViewColumnIndex(GVItems.Columns, "taxid")
            inttaxper = srfn.GetGridViewColumnIndex(GVItems.Columns, "taxper")


            For Each row In GVItems.Rows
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

                        dr("PartNumber") = row.Cells(intPartNumber).Text
                        dr("Item") = row.Cells(intItem).Text
                        dr("ItemId") = row.Cells(intItemid).Text
                        dr("PIDetailId") = 0
                        dr("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                        dr("salerate") = row.Cells(intSaleRate).Text
                        dr("Rate") = row.Cells(intSaleRate).Text
                        'dr("TaxPercent") = row.Cells(inttaxper).Text
                        'dr("TaxID") = row.Cells(inttaxid).Text
                        dr("RateType") = row.Cells(intRateType).Text
                        ' dr("Rate") = CDec(dr("salerate") / CDbl((1 + (row.Cells(inttaxper).Text / 100))))
                        If dr("RateType") = 1 Then
                            dr("SaleRate") = dr("Rate")
                            dr("IDisPer") = 0
                            dr("CDisPer") = 0
                        Else
                            dr("IDisPer") = row.Cells(intIDis).Text
                            dr("CDisPer") = row.Cells(intCDis).Text
                            dr("SaleRate") = CDec(dr("SaleRate") - ((dr("SaleRate") / 100) * dr("IDisPer")) - ((dr("SaleRate") / 100) * dr("CDisPer")))
                        End If
                        dr("Amount") = CDec(dr("SaleRate") * dr("Qty"))
                        dr("UOM") = row.Cells(intUOM).Text
                        dr("UOMId") = row.Cells(intUOMid).Text
                        dr("UOMScale") = row.Cells(intuomscale).Text
                        dr("ICURRENT_AMD") = "I"
                        dr("AllowDeletion") = 0
                        dt.Rows.Add(dr)
                    End If
                End If
                If (drUpdate.Length >= 1) Then
                    drUpdate(0)("Qty") = Qty 'CType(row.FindControl("txtQty"), HtmlInputText).Value
                    drUpdate(0)("Amount") = drUpdate(0)("SaleRate") * drUpdate(0)("qty")
                    If (drUpdate(0)("ICURRENT_AMD") = "N") Then
                        drUpdate(0)("ICURRENT_AMD") = "U"
                    End If

                End If
            Next
            dt.AcceptChanges()
            srfn.sb_DataTblDelete(dt, "Qty", "SessPI" + "_" + HidGuid, "PIDetailId", "AllowDeletion")
            dt.AcceptChanges()
            Session(strSessDtNm) = dt
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >window.opener.postBackHiddenField('" & ConfigurationManager.AppSettings("TransactionId") & "_" & ConfigurationManager.AppSettings("ContentId") & "_hidGridFill');self.close();</script>")
        Catch ex As Exception
            Dim lblerr As Label
            lblerr = CType(GRID.FindControl("lblerrmsg"), Label)
            lblerr.Text = ex.Message
        End Try
    End Sub

    'Sub fnSelectData()
    '    Try
    '        Dim srfn As New SearchFns()
    '        Dim strSessDtNm As String = "SessPI" ' Request.QueryString("DtNm")
    '        Dim strDetailFieldNm As String = "PIDetailId" 'Request.QueryString("DetailFieldNm")
    '        Dim strModIndex As String = "1" 'Request.QueryString("ModIndex")
    '        Dim Qty As Double = 0
    '        Dim txt As New HtmlInputText
    '        Dim row As GridViewRow
    '        Dim dt As New DataTable
    '        dt = CType(Session(strSessDtNm), DataTable)
    '        Dim GVItems As New GridView
    '        GVItems = Me.GRID.FindControl("GVitems")
    '        Dim intPartNumber, intItem, intItemid, intSaleRate, intPurchaseRate, intStockRate, intQty, intUOM, intUOMid, intuomscale As Int16
    '        intPartNumber = GetGridViewColumnIndex(GVItems.Columns, "Code")
    '        intItemid = GetGridViewColumnIndex(GVItems.Columns, "itemid")
    '        intItem = GetGridViewColumnIndex(GVItems.Columns, "Name")
    '        intPurchaseRate = GetGridViewColumnIndex(GVItems.Columns, "purchaserate")
    '        intSaleRate = GetGridViewColumnIndex(GVItems.Columns, "salerate")
    '        intStockRate = GetGridViewColumnIndex(GVItems.Columns, "stockrate")
    '        intQty = GetGridViewColumnIndex(GVItems.Columns, "Qty")
    '        intUOM = GetGridViewColumnIndex(GVItems.Columns, "UOM")
    '        intUOMid = GetGridViewColumnIndex(GVItems.Columns, "uomid")
    '        intuomscale = GetGridViewColumnIndex(GVItems.Columns, "scale")


    '        For Each row In GVItems.Rows
    '            'If (Not CType(row.FindControl("txtQty"), HtmlInputText).Value Is Nothing) Then
    '            If (Not CType(row.FindControl("txtQty"), HtmlInputText).Value.Trim = "") Then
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
    '                    dr("PIDetailId") = 0
    '                    Select Case strModIndex
    '                        Case 1 ' Sales Module - Sale Rate
    '                            dr("Rate") = row.Cells(intSaleRate).Text
    '                        Case 2 ' Purchase Module - Purchase Rate
    '                            dr("Rate") = row.Cells(intPurchaseRate).Text
    '                        Case 3 ' Stock Module - Stock Rate
    '                            dr("Rate") = row.Cells(intStockRate).Text
    '                    End Select

    '                    dr("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
    '                    dr("UOM") = row.Cells(intUOM).Text
    '                    dr("UOMId") = row.Cells(intUOMid).Text
    '                    dr("UOMScale") = row.Cells(intuomscale).Text
    '                    dr("ICURRENT_AMD") = "I"

    '                    Dim strparam As String

    '                    strparam = dbac.fn_concat("itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, row.Cells(intItemid).Text, 1)
    '                    strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("customerid"), 1)
    '                    strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
    '                    Dim ds As DataSet
    '                    Dim salerate As Decimal
    '                    ds = dbac.fn_sp_DataSet("sp_00449_S_IDisCdis", strparam)

    '                    If Not ds Is Nothing Then
    '                        If ds.Tables(0).Rows.Count > 0 Then
    '                            dr("IDisPer") = ds.Tables(0).Rows(0)("DiscountPercent")
    '                            dr("SaleRate") = CDec(row.Cells(intSaleRate).Text) - ((CDec(row.Cells(intSaleRate).Text) / 100) * ds.Tables(0).Rows(0)("DiscountPercent"))
    '                            salerate = CDec(row.Cells(intSaleRate).Text) - ((CDec(row.Cells(intSaleRate).Text) / 100) * ds.Tables(0).Rows(0)("DiscountPercent"))
    '                        Else
    '                            dr("IDisPer") = 0
    '                            dr("SaleRate") = CDec(row.Cells(intSaleRate).Text)
    '                            salerate = CDec(row.Cells(intSaleRate).Text)
    '                        End If
    '                        If ds.Tables(1).Rows.Count > 0 Then
    '                            dr("CDisPer") = ds.Tables(1).Rows(0)("CDisPer")
    '                            dr("amount") = (salerate - (salerate / 100 * (ds.Tables(1).Rows(0)("CDisPer")))) * CDec(CType(row.FindControl("txtQty"), HtmlInputText).Value)
    '                        Else
    '                            dr("CDisPer") = 0
    '                            dr("amount") = salerate * CDec(CType(row.FindControl("txtQty"), HtmlInputText).Value)
    '                        End If

    '                    End If
    '                    dt.Rows.Add(dr)
    '                Else
    '                    If (drUpdate.Length >= 1) Then
    '                        drUpdate(0)("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
    '                        drUpdate(0)("Amount") = drUpdate(0)("rate") * drUpdate(0)("qty")
    '                        If (drUpdate(0)("ICURRENT_AMD") = "N") Then
    '                            drUpdate(0)("ICURRENT_AMD") = "U"
    '                        End If
    '                    End If
    '                End If
    '            Else
    '                If (drUpdate.Length >= 1) Then
    '                    drUpdate(0)("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
    '                    drUpdate(0)("Amount") = drUpdate(0)("rate") * drUpdate(0)("qty")
    '                    If (drUpdate(0)("ICURRENT_AMD") = "N") Then
    '                        drUpdate(0)("ICURRENT_AMD") = "U"
    '                    End If
    '                End If
    '            End If
    '        Next
    '        dt.AcceptChanges()
    '        'srfn.sb_DataTblFilter(dt, "Qty")
    '        srfn.sb_DataTblDelete(dt, "Qty", "SessPI", "PIDetailId", 0)
    '        dt.AcceptChanges()
    '        Session(strSessDtNm) = dt
    '        Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >window.opener.postBackHiddenField('" & ConfigurationManager.AppSettings("TransactionId") & "_" & ConfigurationManager.AppSettings("ContentId") & "_hidGridFill');self.close();</script>")
    '    Catch ex As Exception
    '        Dim lblerr As Label
    '        lblerr = CType(GRID.FindControl("lblerrmsg"), Label)
    '        lblerr.Text = ex.Message
    '    End Try
    'End Sub
    Function GetGridViewColumnIndex(ByVal Columns As DataControlFieldCollection, ByVal DataColumnName As String) As Integer
        Dim columnIndex As Integer = -1
        For Each field As DataControlField In Columns
            If TypeOf field Is System.Web.UI.WebControls.BoundField Then
                If CType(field, BoundField).DataField = DataColumnName Then
                    columnIndex = Columns.IndexOf(field)
                End If
            End If
        Next
        Return columnIndex
    End Function


End Class
