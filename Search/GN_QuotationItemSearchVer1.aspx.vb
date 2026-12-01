Imports System.Data
Partial Class Search_GN_QuotationItemSearchVer1
    Inherits System.Web.UI.Page
    Dim strCurrentMode As String = "ICURRENT_AMD='X'"
    Dim dbac As New DBAccess.DBAccess
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        Session("sessionPopUpQuery") = " mCustomers.CustomerID =" & Request.QueryString("customerid") & " and  branchid=" & Session("branchid")
        AddHandler GRID.SelectData, AddressOf Me.fnSelectData
    End Sub
    Sub fnSelectData()
        Try
            Dim srfn As New SearchFns()
            Dim strSessDtNm As String = "SessQT" ' Request.QueryString("DtNm")
            Dim strDetailFieldNm As String = "QDetailId" 'Request.QueryString("DetailFieldNm")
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
            intPurchaseRate = GetGridViewColumnIndex(GVItems.Columns, "purchaserate")
            intSaleRate = GetGridViewColumnIndex(GVItems.Columns, "salerate")
            intStockRate = GetGridViewColumnIndex(GVItems.Columns, "stockrate")
            intQty = GetGridViewColumnIndex(GVItems.Columns, "Qty")
            intUOM = GetGridViewColumnIndex(GVItems.Columns, "UOM")
            intUOMid = GetGridViewColumnIndex(GVItems.Columns, "uomid")
            intuomscale = GetGridViewColumnIndex(GVItems.Columns, "scale")
            intRateType = GetGridViewColumnIndex(GVItems.Columns, "RateType")
            intIDis = GetGridViewColumnIndex(GVItems.Columns, "Itemdis")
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
                        dr("QDetailId") = 0
                        dr("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                        dr("salerate") = row.Cells(intSaleRate).Text
                        'dr("TaxPercent") = row.Cells(inttaxper).Text
                        'dr("TaxID") = row.Cells(inttaxid).Text
                        dr("RateType") = row.Cells(intRateType).Text
                        dr("Rate") = CDec(dr("salerate")) ' / CDbl((1 + (row.Cells(inttaxper).Text / 100))))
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

                    Else
                        If (drUpdate.Length >= 1) Then
                            drUpdate(0)("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                            drUpdate(0)("Amount") = drUpdate(0)("SaleRate") * drUpdate(0)("qty")
                            If (drUpdate(0)("ICURRENT_AMD") = "N") Then
                                drUpdate(0)("ICURRENT_AMD") = "U"
                            End If
                        End If
                    End If
                End If
            Next
            dt.AcceptChanges()
            'srfn.sb_DataTblFilter(dt, "Qty")
            srfn.sb_DataTblDelete(dt, "Qty", "SessQT", "QDetailId", "AllowDeletion")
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
