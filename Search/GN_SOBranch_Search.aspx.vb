Imports System.Data
Partial Class Search_GN_SOBranch_Search
    Inherits System.Web.UI.Page
    Dim strCurrentMode As String = "ICURRENT_AMD='X'"
    Dim ds As New DataSet
    Dim strData As String
    Dim dbac As New DBAccess.DBAccess
    Dim arCdata As New ArrayList
    Dim arCsql As New ArrayList
    Dim arCTName As New ArrayList
    Dim strVoucherID As String
    Dim strStockPointID As String
    Dim strDate As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        strVoucherID = Request.QueryString("VoucherID")
        strStockPointID = Request.QueryString("StockPointID")
        strDate = Request.QueryString("Dt")
        AddHandler GRID.SelectData, AddressOf Me.fnSelectData
    End Sub
    Sub fnSelectData()
        Try
            Dim srfn As New SearchFns()
            Dim strSessDtNm As String = "SessSOB" ' Request.QueryString("DtNm")
            Dim strDetailFieldNm As String = "StockOutBDetailID" 'Request.QueryString("DetailFieldNm")
            Dim strModIndex As String = "2" 'Request.QueryString("ModIndex")
            Dim Qty As Double = 0
            Dim txt As New HtmlInputText
            Dim row As GridViewRow
            Dim dt As New DataTable
            dt = CType(Session(strSessDtNm), DataTable)
            Dim GVItems As New GridView
            GVItems = Me.GRID.FindControl("GVitems")
            Dim intPartNumber, intItem, intItemid, intStockRate, intQty, intUOM, intUOMid, intuomscale As Int16
            intPartNumber = srfn.GetGridViewColumnIndex(GVItems.Columns, "Code")
            intItemid = srfn.GetGridViewColumnIndex(GVItems.Columns, "itemid")
            intItem = srfn.GetGridViewColumnIndex(GVItems.Columns, "Name")
            intStockRate = srfn.GetGridViewColumnIndex(GVItems.Columns, "stockrate")
            intQty = srfn.GetGridViewColumnIndex(GVItems.Columns, "Qty")
            intUOM = srfn.GetGridViewColumnIndex(GVItems.Columns, "UOM")
            intUOMid = srfn.GetGridViewColumnIndex(GVItems.Columns, "uomid")
            intuomscale = srfn.GetGridViewColumnIndex(GVItems.Columns, "scale")

            For Each row In GVItems.Rows
                '  If (Not CType(row.FindControl("txtQty"), HtmlInputText).Value Is Nothing) Then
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
                        dr("StockOutBDetailID") = 0
                        Dim strCoRateCost As String = fnRateCalculat(row.Cells(intItemid).Text, CType(row.FindControl("txtQty"), HtmlInputText).Value)
                        Dim strCoRateCostSplit() As String = strCoRateCost.Split(",")
                        dr("SaleRate") = strCoRateCostSplit(1)
                        dr("Rate") = strCoRateCostSplit(0)

                        'If ds.Tables("CostRate").Rows.Count > 0 Then
                        '    If CDbl(ds.Tables("CostRate").Rows(0)("CostPrice")) > 0 Then
                        '        dr("Rate") = ds.Tables("CostRate").Rows(0)("CostPrice")
                        '    Else
                        '        dr("Rate") = "0" 'row.Cells(intStockRate).Text
                        '    End If
                        'Else
                        '    dr("Rate") = "0" 'row.Cells(intStockRate).Text
                        'End If

                        dr("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                        dr("UOM") = row.Cells(intUOM).Text
                        dr("UOMId") = row.Cells(intUOMid).Text
                        dr("amount") = dr("Rate") * dr("Qty")
                        dr("uomscale") = row.Cells(intuomscale).Text
                        dr("AllowDeletion") = "0"
                        dr("ICURRENT_AMD") = "I"
                        dt.Rows.Add(dr)
                    End If
                End If
                If (drUpdate.Length >= 1) Then
                    drUpdate(0)("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value

                    Dim strCoRateCost As String = fnRateCalculat(drUpdate(0)("ItemId"), drUpdate(0)("qty"))
                    Dim strCoRateCostSplit() As String = strCoRateCost.Split(",")
                    drUpdate(0)("Rate") = strCoRateCostSplit(0)
                    drUpdate(0)("SaleRate") = strCoRateCostSplit(1)
                    drUpdate(0)("Amount") = drUpdate(0)("Rate") * drUpdate(0)("qty")
                    If (drUpdate(0)("ICURRENT_AMD") = "N") Then
                        drUpdate(0)("ICURRENT_AMD") = "U"
                    End If
                End If

            Next
            dt.AcceptChanges()
            'srfn.sb_DataTblFilter(dt, "Qty")
            srfn.sb_DataTblDelete(dt, "Qty", "SessSOBID", "StockOutBDetailID", "AllowDeletion")
            dt.AcceptChanges()
            Session(strSessDtNm) = dt
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >window.opener.postBackHiddenField('" & ConfigurationManager.AppSettings("TransactionId") & "_" & ConfigurationManager.AppSettings("ContentId") & "_hidGridFill');self.close();</script>")
        Catch ex As Exception
            Dim lblerr As Label
            lblerr = CType(GRID.FindControl("lblerrmsg"), Label)
            lblerr.Text = ex.Message
        End Try
    End Sub
    Function fnRateCalculat(ByVal strItemID As String, ByVal strQty As String) As String
        Dim strReturnRate As String = "0"
        strData = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
        strData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 1)
        strData &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strDate, 1) 'dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
        strData &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
        strData &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        strData &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strItemID, 1)
        strData &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strVoucherID, 1)
        strData &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.STOCKOUTBRANCH, 0)
        arCdata.Add(strData)
        arCsql.Add("sp_00841_S_Stock")
        arCTName.Add("stock")
        ds = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)

        arCdata.Clear()
        arCsql.Clear()
        arCTName.Clear()

        strData = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
        strData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 1)
        strData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strItemID, 1)
        strData &= dbac.fn_concat("SalQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, strQty, 1)
        If ds.Tables("stock").Rows.Count > 0 Then
            strData &= dbac.fn_concat("StockQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ds.Tables("stock").Rows(0)("Stock"), 0)
        Else
            strData &= dbac.fn_concat("StockQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 0)
        End If

        arCdata.Add(strData)
        arCsql.Add("SP_10262_S_CostPriceValue")
        arCTName.Add("CostRate")

        strData = dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strItemID, 1)
        strData &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strDate, 1)
        strData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 0)
        arCdata.Add(strData)
        arCsql.Add("sp_02201_s_CommanSaleRate")
        arCTName.Add("CommanSaleRate")


        ds = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)

        If ds.Tables("CommanSaleRate").Rows.Count > 0 Then
            If ds.Tables("CostRate").Rows.Count > 0 Then
                If CDbl(ds.Tables("CommanSaleRate").Rows(0)("SaleRate")) < CDbl(ds.Tables("CostRate").Rows(0)("CostPrice")) Then
                    'dr("Rate") = "0"
                    strReturnRate = "0" & "," & ds.Tables("CommanSaleRate").Rows(0)("SaleRate")
                Else
                    Dim strRate As Double = (CDbl(ds.Tables("CommanSaleRate").Rows(0)("SaleRate")) / 100) * 85
                    If strRate < CDbl(ds.Tables("CostRate").Rows(0)("CostPrice")) Then
                        'dr("Rate") = (strRate + CDbl(ds.Tables("CostRate").Rows(0)("CostPrice"))) / 2
                        'strReturnRate = (strRate + CDbl(ds.Tables("CostRate").Rows(0)("CostPrice"))) / 2
                        strReturnRate = (CDbl(ds.Tables("CommanSaleRate").Rows(0)("SaleRate")) + CDbl(ds.Tables("CostRate").Rows(0)("CostPrice"))) / 2 & ", " & ds.Tables("CommanSaleRate").Rows(0)("SaleRate")
                    Else
                        'dr("Rate") = strRate
                        strReturnRate = strRate & "," & ds.Tables("CommanSaleRate").Rows(0)("SaleRate")
                    End If
                End If
            Else
                Dim strRate As Double = (CDbl(ds.Tables("CommanSaleRate").Rows(0)("SaleRate")) / 100) * 85
                'dr("Rate") = strRate
                strReturnRate = strRate & "," & ds.Tables("CommanSaleRate").Rows(0)("SaleRate")
            End If
        Else
            'dr("Rate") = "0"
            strReturnRate = "0" & "," & ds.Tables("CommanSaleRate").Rows(0)("SaleRate")
        End If
        Return strReturnRate
    End Function

End Class

