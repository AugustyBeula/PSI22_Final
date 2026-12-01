Imports System.Data
Partial Class Search_StockModificationItemSearch
    Inherits System.Web.UI.Page
    Dim strCurrentMode As String = "ICURRENT_AMD='X'"
    Dim dbac As New DBAccess.DBAccess
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        AddHandler GRID.SelectData, AddressOf Me.fnSelectData
        Session("sessionPopUpQuery") = " branchid=" & Session("branchid")
    End Sub
    Sub fnSelectData()
        Try
            Dim srfn As New SearchFns()
            Dim strSessDtNm As String = "SessStkMod" ' Request.QueryString("DtNm")
            Dim strDetailFieldNm As String = "SMDetailId" 'Request.QueryString("DetailFieldNm")
            Dim strModIndex As String = "1" 'Request.QueryString("ModIndex")
            Dim StockPointID As Integer = Request.QueryString("StockPointID")
            Dim AsOnDate As Date = Request.QueryString("AsOnDate")
            Dim itemid As Integer = Request.QueryString("itemid")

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
            intQty = srfn.GetGridViewColumnIndex(GVItems.Columns, "Qty")
            intUOM = srfn.GetGridViewColumnIndex(GVItems.Columns, "UOM")
            intUOMid = srfn.GetGridViewColumnIndex(GVItems.Columns, "uomid")
            intuomscale = srfn.GetGridViewColumnIndex(GVItems.Columns, "scale")


            For Each row In GVItems.Rows
                'If (Not CType(row.FindControl("txtQty"), HtmlInputText).Value.Trim = "") Then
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
                        dr("SMDetailId") = 0
                        dr("CurrentStock") = row.Cells(intItemid).Text
                        'dr("ModifyTo") = row.Cells(intItemid).Text
                        dr("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                        dr("UOM") = row.Cells(intUOM).Text
                        dr("UOMId") = row.Cells(intUOMid).Text
                        dr("UOMScale") = row.Cells(intuomscale).Text
                        dr("ICURRENT_AMD") = "I"

                        Dim strparam As String
                        strparam = ""
                        strparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                        strparam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, StockPointID, 1)
                        strparam &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, AsOnDate, 1)
                        strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                        strparam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                        strparam &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, row.Cells(intItemid).Text, 0)
                        Dim ds As DataSet
                        ds = dbac.fn_sp_DataSet("sp_00841_S_Stock", strparam)
                        If Not ds Is Nothing Then
                            If ds.Tables(0).Rows.Count > 0 Then
                                dr("CurrentStock") = ds.Tables(0).Rows(0)("Stock")
                            End If
                            dr("ModQty") = dr("CurrentStock") - dr("Qty")
                        End If
                        If CDbl(dr("CurrentStock")) > CDbl(dr("Qty")) Then
                            dr("ModQty") = "-" & dr("ModQty")
                        End If
                        dt.Rows.Add(dr)
                        'Else
                        '    If (drUpdate.Length >= 1) Then
                        '        drUpdate(0)("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                        '        If (drUpdate(0)("ICURRENT_AMD") = "N") Then
                        '            drUpdate(0)("ICURRENT_AMD") = "U"
                        '        End If
                        '    End If
                        'End If


                    End If
                End If
                If (drUpdate.Length >= 1) Then
                    drUpdate(0)("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                    If (drUpdate(0)("ICURRENT_AMD") = "N") Then
                        drUpdate(0)("ICURRENT_AMD") = "U"
                    End If
                End If

            Next
            dt.AcceptChanges()
            srfn.sb_DataTblDelete(dt, "Qty", "SessStkMod", "SMDetailId", 0)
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
