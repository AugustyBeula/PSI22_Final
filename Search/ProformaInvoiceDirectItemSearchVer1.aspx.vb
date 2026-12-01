Imports System.Data
Partial Class Search_ProformaInvoiceDirectItemSearchVer1
    Inherits System.Web.UI.Page
    Dim strCurrentMode = ConfigurationManager.AppSettings("ModeFlagNm")
    Dim dbac As New DBAccess.DBAccess
    Sub fnSelectData()
        Try
            Dim srfn As New SearchFns()
            Dim strSessDtNm As String = "SessProfInv" ' Request.QueryString("DtNm")
            Dim strDetailFieldNm As String = "ProInvDetailID" 'Request.QueryString("DetailFieldNm")
            Dim strModIndex As String = "1" 'Request.QueryString("ModIndex")
            Dim Qty As Double = 0
            Dim txt As New HtmlInputText
            Dim row As GridViewRow
            Dim dt As New DataTable
            dt = CType(Session(strSessDtNm), DataTable)
            Dim GVItems As New GridView
            GVItems = Me.GRID.FindControl("GVitems")
            Dim intPartNumber, intItem, intItemid, intSaleRate, intPurchaseRate, intStockRate, intQty, intUOM, intUOMid, intuomscale As Int16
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


            For Each row In GVItems.Rows
                If (Not CType(row.FindControl("txtQty"), HtmlInputText).Value.Trim = "") Then
                    Qty = CType(row.FindControl("txtQty"), HtmlInputText).Value
                Else
                    Qty = 0
                End If
                Dim drUpdate() As DataRow
                drUpdate = dt.Select("ItemId='" & row.Cells(intItemid).Text & "'")
                If (Qty > 0) Then
                    If (drUpdate.Length <= 0) Then
                        Dim dr As DataRow = dt.NewRow()

                        dr("PartNumber") = row.Cells(intPartNumber).Text.Replace("&quot;", """")
                        'dr("Item_DetailID") = row.Cells(intPartNumber).Text
                        dr("ItemName") = row.Cells(intItem).Text.Replace("&quot;", """")
                        dr("ItemId") = row.Cells(intItemid).Text
                        dr("ProInvDetailID") = 0
                        dr("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value

                        Dim strparam As String, ds As New DataSet

                        strparam = dbac.fn_concat("itemcode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, row.Cells(intPartNumber).Text, 1)
                        strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("customerid"), 1)
                        strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                        strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Request.QueryString("Date"), 0)

                        ds = dbac.fn_sp_DataSet("sp_00494_S_ItemsDet", strparam)


                        If Not ds Is Nothing Then

                            If ds.Tables(0).Rows.Count > 0 Then
                                dr("TaxPercent") = ds.Tables(0).Rows(0)("TaxPercent")
                                dr("TaxID") = ds.Tables(0).Rows(0)("TaxID")
                                If Request.QueryString("IsVat") = "1" Then
                                    dr("Rate") = CDec(ds.Tables(0).Rows(0)("fixedrate") / CDbl((1 + (ds.Tables(0).Rows(0)("TaxPercent") / 100))))
                                Else
                                    Dim ds2 As New DataSet
                                    Dim strparam2 As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("taxid"), 0)
                                    ds2 = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam2, "Tax")
                                    If Not ds2 Is Nothing Then
                                        If ds2.Tables("Tax").Rows.Count > 0 Then
                                            dr("Rate") = CDec(ds.Tables(0).Rows(0)("fixedrate") / CDbl((1 + (ds2.Tables("Tax").Rows(0)("Tax") / 100))))
                                        End If
                                    End If
                                End If
                                If ds.Tables(0).Rows(0)("RateType") = 1 Then

                                    dr("SaleRate") = dr("Rate")
                                    dr("IDisPer") = 0
                                    dr("CDisPer") = 0
                                Else

                                    dr("SaleRate") = CDec(dr("Rate") - ((dr("Rate") / 100) * ds.Tables(0).Rows(0)("idisper")) - ((dr("Rate") / 100) * ds.Tables(0).Rows(0)("cdisper")))
                                    dr("IDisPer") = ds.Tables(0).Rows(0)("idisper")
                                    dr("CDisPer") = ds.Tables(0).Rows(0)("cdisper")
                                End If

                                dr("FixedRate") = ds.Tables(0).Rows(0)("fixedrate")
                                dr("Amount") = CDec(dr("SaleRate") * dr("Qty"))
                            End If
                        End If

                        If Not IsDBNull(ds.Tables(0).Rows(0)("RateType")) Then
                            dr("RateType") = ds.Tables(0).Rows(0)("RateType")
                        End If


                        dr("UOM") = row.Cells(intUOM).Text
                        dr("UOMId") = row.Cells(intUOMid).Text
                        dr("UOMScale") = row.Cells(intuomscale).Text
                        dr("ICURRENT_AMD") = "I"
                        dr("NO") = 0
                        dr("ID") = 0
                        dr("Item_DetailId") = 0
                        dr("Item_DetailId_id") = 0
                        dr("AllowDeletion") = 0
                        'dr("Item_DetailID_ID") = row.Cells(intItemid).Text & ",0"
                        dt.Rows.Add(dr)

                        'Else
                        '    If (drUpdate.Length >= 1) Then
                        '        drUpdate(0)("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                        '        drUpdate(0)("Amount") = Format(drUpdate(0)("SaleRate") * drUpdate(0)("Qty"), "F")
                        '        drUpdate(0)("ICURRENT_AMD") = "U"
                        '    End If
                        'End If
                        'Else
                        '    If (drUpdate.Length >= 1) Then
                        '        drUpdate(0)("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                        '        drUpdate(0)("Amount") = Format(drUpdate(0)("SaleRate") * drUpdate(0)("Qty"), "F")
                        '        drUpdate(0)("ICURRENT_AMD") = "U"
                    End If
                End If
                If (drUpdate.Length >= 1) Then
                    drUpdate(0)("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                    drUpdate(0)("Amount") = CDec(drUpdate(0)("SaleRate") * drUpdate(0)("qty"))
                    If (drUpdate(0)(strCurrentMode).ToString.ToLower = "n") Then
                        drUpdate(0)("ICURRENT_AMD") = "U"
                    End If
                End If
            Next
            dt.AcceptChanges()
            'srfn.sb_DataTblFilter(dt, "Qty")
            srfn.sb_DataTblDelete(dt, "Qty", "SessProInvID", "ProInvDetailID", "allowdeletion")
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
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        AddHandler GRID.SelectData, AddressOf Me.fnSelectData
    End Sub

End Class
