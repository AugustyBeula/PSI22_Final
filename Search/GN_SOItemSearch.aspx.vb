Imports System.Data
Partial Class Search_GN_SOItemSearch
    Inherits System.Web.UI.Page
    Dim strCurrentMode = ConfigurationManager.AppSettings("ModeFlagNm")
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        Session("sessionPopUpQuery") = " mCustomers.CustomerID =" & Request.QueryString("customerid") & " and  branchid=" & Session("branchid")
        AddHandler GRID.SelectData, AddressOf Me.fnSelectData
    End Sub

    Sub fnSelectData()
        Dim srfn As New SearchFns()

        'Dim strCurrentMode As String = "ICURRENT_AMD='X'"
        Try
            Dim strSessDtNm As String = "SessSO" ' Request.QueryString("DtNm")
            Dim strSessDtNmID As String = ""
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
            intPurchaseRate = GetGridViewColumnIndex(GVItems.Columns, " PurchaseRate")
            intSaleRate = GetGridViewColumnIndex(GVItems.Columns, "SaleRate")
            intStockRate = GetGridViewColumnIndex(GVItems.Columns, "StockRate")
            intQty = GetGridViewColumnIndex(GVItems.Columns, "Qty")
            intUOM = GetGridViewColumnIndex(GVItems.Columns, "UOM")
            intUOMid = GetGridViewColumnIndex(GVItems.Columns, "uomid")
            intuomscale = GetGridViewColumnIndex(GVItems.Columns, "scale")
            intRateType = GetGridViewColumnIndex(GVItems.Columns, "SaleRateType")
            intIDis = GetGridViewColumnIndex(GVItems.Columns, "disPer")
            intCDis = GetGridViewColumnIndex(GVItems.Columns, "CustDis")
            inttaxid = GetGridViewColumnIndex(GVItems.Columns, "taxid")
            inttaxper = GetGridViewColumnIndex(GVItems.Columns, "taxper")

            For Each row In GVItems.Rows
                'If (Not CType(row.FindControl("txtQty"), HtmlInputText).Value Is Nothing) Then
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
                        dr("SODetailId") = 0
                        dr("Rate") = row.Cells(intSaleRate).Text
                        dr("RateType") = row.Cells(intRateType).Text
                        dr("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                        dr("UOM") = row.Cells(intUOM).Text
                        dr("UOMId") = row.Cells(intUOMid).Text
                        dr("amount") = dr("Rate") * dr("Qty")
                        'dr("QtyReceived") = "0"
                        dr("UOMScale") = row.Cells(intuomscale).Text
                        dr("allowdeletion") = "0"
                        dr(strCurrentMode) = "I"
                        dt.Rows.Add(dr)
                        'Else
                        '    If (drUpdate.Length >= 1) Then
                        '        drUpdate(0)("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                        '        drUpdate(0)("amount") = drUpdate(0)("Rate") * drUpdate(0)("Qty")
                        '        drUpdate(0)(strCurrentMode) = "U"
                    End If
                End If
                'Else
                If (drUpdate.Length >= 1) Then
                    drUpdate(0)("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                    drUpdate(0)("amount") = drUpdate(0)("Rate") * drUpdate(0)("Qty")
                    If (drUpdate(0)(strCurrentMode).ToString.ToLower = "n") Then
                        drUpdate(0)(strCurrentMode) = "U"
                    End If
                    If CInt(drUpdate(0)("Qty")) <= 0 Then
                        strSessDtNmID += drUpdate(0)("SODetailId") & ","
                    End If
                End If
                'End If

            Next
            HttpContext.Current.Session("SessSOID") = strSessDtNmID
            dt.AcceptChanges()
            'srfn.sb_DataTblFilters(dt, "Qty", "itemid")
            dt.AcceptChanges()
            srfn.sb_DataTblDelete(dt, "Qty", "SessSO", "SODetailId", "allowdeletion")
            dt.AcceptChanges()
            Session(strSessDtNm) = dt
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >window.opener.postBackHiddenField('" & ConfigurationManager.AppSettings("TransactionId") & "_" & ConfigurationManager.AppSettings("ContentId") & "_hidGridFill');self.close();</script>")
        Catch ex As Exception
            Dim lblerr As Label
            lblerr = CType(GRID.FindControl("lblerrmsg"), Label)
            lblerr.Text = ex.Message
        End Try
    End Sub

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
