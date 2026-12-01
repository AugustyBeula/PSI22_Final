Imports Microsoft.VisualBasic
Imports System.Data
Imports ModuleEnum

Public Class PurchaseReceipt
    Implements ITIdeaGRIDEvents

    Dim dbac As New DBAccess.DBAccess
    Dim ParentObj As System.Web.UI.Control
    Dim ds As DataSet = New DataSet()
    Dim ArSQL As ArrayList = New ArrayList()
    Dim ArParam As ArrayList = New ArrayList()
    Dim ArTblNm As ArrayList = New ArrayList()
    Dim strparam As String = ""
    Dim intRow As Int16
    Dim lblerrmsg As New Label
    Dim objSL As Object
    Dim lblerrmsg1 As Label
    Dim usrctrThirdLevel As New UserControl
    Dim usrctrlSecondLevel As New usrctrl_IdeaGridVer21

    Dim objGridGen As New GridGen

    'Sub sb_LoadItems(ByVal sender As Object, ByVal e As EventArgs) Handles HiddenSecondLevel.ValueChanged

    Public Sub sb_LoadItems(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label, ByVal hid_SupplierID As HtmlInputHidden, ByVal txtChangeIndex As TextBox, ByVal hidid As HtmlInputHidden, ByVal cboAgainst As DropDownList, ByVal AMDVC As UserControl, ByVal txtDate As TextBox)
        Try
            ''Dim dt As New DataTable
            ''Dim txt_PONO As Usr_Ctrl_SearchListVer2
            ''Dim txt_Itemid As HiddenField
            ''Dim txtItem As TextBox
            ''Dim txt_Rate As TextBox
            ''Dim txt_uom As TextBox
            ''Dim txt_uomid As HiddenField
            ''Dim txt_Amount As TextBox
            ''Dim txt_Qty As TextBox
            ''Dim txtPartnumber As TextBox
            ''Dim btn_pop As Button
            ''Dim txtUOMScale As HiddenField
            ''Dim btn_item As Button
            ''Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            ''btn_pop = CType(headerRow.FindControl("btn_PNO"), Button)
            ''txt_PONO = CType(headerRow.FindControl("txt_PONo"), Usr_Ctrl_SearchListVer2)
            ''txtItem = CType(headerRow.FindControl("txt_Item"), TextBox)
            ''txt_Itemid = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
            ''txt_Rate = CType(headerRow.FindControl("txt_Rate"), TextBox)
            ''txt_uom = CType(headerRow.FindControl("txt_uom"), TextBox)
            ''txt_uomid = CType(headerRow.FindControl("txt_uomid"), HiddenField)
            ''txt_Qty = CType(headerRow.FindControl("txt_Qty"), TextBox)
            ''txt_Amount = CType(headerRow.FindControl("txt_amount"), TextBox)
            ' ''  txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
            ''txtUOMScale = CType(headerRow.FindControl("txt_UOMScale"), HiddenField)
            ''btn_item = CType(headerRow.FindControl("btn_PNO"), Button)
            ''Dim txtPOId As Usr_Ctrl_SearchListVer2
            ''Dim ddPOItems As DropDownList

            ''txtPOId = CType(headerRow.FindControl("txt_PONo"), Usr_Ctrl_SearchListVer2)
            ' ''shan ddPOItems = CType(headerRow.FindControl("dd_POItem_PODetailId"), DropDownList)
            ' '' txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
            ''Dim hidPoID As HiddenField = CType(headerRow.FindControl("txt_POID"), HiddenField)
            ''Dim hidTaxpre As HiddenField = CType(headerRow.FindControl("txt_TaxPre"), HiddenField)
            ''Dim hidTaxID As HiddenField = CType(headerRow.FindControl("txt_TaxID"), HiddenField)

            ''Dim txtPODetailId As HiddenField
            ''txtPODetailId = CType(headerRow.FindControl("txt_PODetailId"), HiddenField)
            ' ''  If (txtChangeIndex.Text = "1") Then
            ''Dim ds As New DataSet
            ''Dim strparam As String = ""
            ''Dim strdata As String
            ''Dim strsplit() As String
            ''strdata = txtPOId.UsrCtrlText
            ''strsplit = strdata.Split("/")
            ''strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(0), 1)
            ''strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            ''If InStr(txtPOId.UsrCtrlText, "/") Then
            ''    strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(1), 1)
            ''Else
            ''    strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
            ''End If
            ''strparam &= dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_SupplierID.Value, 1)
            ''strparam &= dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidid.Value, 0)
            ''ds = dbac.fn_sp_DataSetTblNm("sp_00394_S_PurOrderItems", strparam, "POITDetail")

            ''If Not ds Is Nothing Then
            ''    ' dbac.sb_SelectInAssign(ddPOItems, "ItemCode", "PurchaseOrderDetailID", ds.Tables("POITDetail"))
            ''    If ds.Tables("POITDetail").Rows.Count = 1 Then
            ''        dbac.sb_SelectInList(ddPOItems, ds.Tables("POITDetail").Rows(0)("PurchaseOrderDetailID"))
            ''        txtPODetailId.Value = ddPOItems.SelectedItem.Value
            ''        ddPOItems.SelectedValue = ddPOItems.SelectedItem.Value

            ''        '  txtPODetailId.Attributes.Add("onclick", "fnOpenPopUp(1)")
            ''        ' txtChangeIndex.Text = "2"
            ''        ' ddPOItems.Attributes.Add("onclick", "fnSelectItem(2)")
            ''    End If
            ''    objGridGen.sb_FocusDDL("txt_PONo", ParentObj, usrctrlSecondLevel)
            ''    If ds.Tables(0).Rows.Count > 0 Then
            ''        ddPOItems.Attributes.Remove("disabled")
            ''        txtItem.Attributes.Add("disabled", True)
            ''    End If
            ''End If
            '' ''End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    End Sub

    Sub sb_hidcoll(ByVal GVIdeaGrid As GridView, ByVal cboAgainst As DropDownList)
        Dim btn_itempo As Button
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        btn_itempo = CType(headerRow.FindControl("btn_itemPNo"), Button)
        Dim ddPOItems As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("dd_POItem_PODetailId"), Usr_Ctrl_SearchListVer2)
        If cboAgainst.SelectedItem.Value = "1" Then
            GVIdeaGrid.Columns(1).HeaderStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(1).ItemStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(1).FooterStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(2).HeaderStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(2).ItemStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(2).FooterStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(3).HeaderStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(3).ItemStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(3).FooterStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(4).HeaderStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(4).ItemStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(4).FooterStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(6).HeaderStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(6).ItemStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(6).FooterStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(5).HeaderStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(5).ItemStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(5).FooterStyle.CssClass = "viscol"
            If Not ddPOItems Is Nothing Then
                ddPOItems.Attributes.Add("disabled", True)
            End If

            ' btn_itempo.CssClass = "hiddencol"
            If Not btn_itempo Is Nothing Then
                btn_itempo.Attributes.Add("display", "none")
            End If

        Else
            GVIdeaGrid.Columns(1).HeaderStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(1).ItemStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(1).FooterStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(3).HeaderStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(3).ItemStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(3).FooterStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(6).HeaderStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(6).ItemStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(6).FooterStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(5).HeaderStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(5).ItemStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(5).FooterStyle.CssClass = "hiddencol"
            'btn_itempo.CssClass = "viscol"
            If Not btn_itempo Is Nothing Then
                btn_itempo.Attributes.Add("display", "bolck")
            End If

        End If

        Dim cboVoucherType As DropDownList = CType(Me.ParentObj.FindControl("cboPurchaseType"), DropDownList)
        Dim btn_PO As Button = CType(headerRow.FindControl("btn_itemPNo"), Button)
        Dim btn_Item As Button = CType(headerRow.FindControl("btn_item"), Button)
        Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
        Dim btnGridClear As Button = CType(usrctrlSecondLevel.FindControl("btnClear"), Button)
        Dim Hidid As HtmlInputHidden = CType(Me.ParentObj.FindControl("Hidid"), HtmlInputHidden)
        If cboVoucherType.SelectedValue = 2 Then
            If Hidid.Value <> 0 Then
                If Not btn_Item Is Nothing Then
                    btn_Item.Attributes.Add("display", "none")
                End If
                If Not btn_PO Is Nothing Then
                    btn_PO.Attributes.Add("display", "none")
                End If

                btnGridAdd.Style.Add("display", "none")
                btnGridClear.Style.Add("display", "none")
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).FooterStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 3).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 3).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 3).FooterStyle.CssClass = "hiddencol"
            Else
                If Not btn_Item Is Nothing Then
                    btn_Item.Attributes.Add("display", "table-cell")
                End If
                If Not btn_PO Is Nothing Then
                    btn_PO.Attributes.Add("display", "table-cell")
                End If

                btnGridAdd.Style.Add("display", "table-cell")
                btnGridClear.Style.Add("display", "table-cell")
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).HeaderStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).ItemStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).FooterStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 3).HeaderStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 3).ItemStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 3).FooterStyle.CssClass = "viscol"
            End If
        Else
            If Not btn_Item Is Nothing Then
                btn_Item.Attributes.Add("display", "table-cell")
            End If

            If Not btn_PO Is Nothing Then
                btn_PO.Attributes.Add("display", "table-cell")
            End If

            btnGridAdd.Style.Add("display", "table-cell")
            btnGridClear.Style.Add("display", "table-cell")
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).HeaderStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).ItemStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).FooterStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 3).HeaderStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 3).ItemStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 3).FooterStyle.CssClass = "viscol"
        End If
    End Sub
    Sub sb_AferRowAdd(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label, ByVal cboAgainst As DropDownList)

    End Sub
    ' Sub sb_AferGridLoad(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label, ByVal hidid As HtmlInputHidden, ByVal cboAgainst As DropDownList)
    Sub sb_AferGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Try

            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim dbac As New DBAccess.DBAccess
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim inti As Int16
            Dim intIndex As Integer
            Dim hidid As String = HttpContext.Current.Request.QueryString("ID")
            Dim cbostock As DropDownList = CType(Me.ParentObj.Parent.FindControl("cboStockPoint"), DropDownList)
            Dim prdate As TextBox = CType(ParentObj.Parent.FindControl("txtDate"), TextBox)
            Dim hiddate As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidDate"), HtmlInputHidden)
            Dim ddPOItems As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("dd_POItem_PODetailId"), Usr_Ctrl_SearchListVer2)
            Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
            txtqty.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
            txt_Rate.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            Dim hidreateoverride As HiddenField = CType(ParentObj.Parent.FindControl("hidreateoverride"), HiddenField)
            If hidreateoverride.Value = "0" Then txt_Rate.Attributes.Add("disabled", True)
            Dim btn_PO As Button = CType(headerRow.FindControl("btn_itemPNo"), Button)
            Dim btn_Item As Button = CType(headerRow.FindControl("btn_item"), Button)
            If Not btn_PO Is Nothing Then
                btn_PO.Attributes.Add("onclick", "fnOpenPopUp(1)")
            End If

            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim strparam As String = ""
            If Not btn_Item Is Nothing Then
                btn_Item.Attributes.Add("onclick", "fnOpenPopUp(2);")
            End If
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim dt As DataTable
            Dim dtE1SaleGrid As DataTable
            Dim dtTax, dtPurBillTax As DataTable
            Dim cboAgainst As DropDownList = CType(Me.ParentObj.FindControl("cboAgainst"), DropDownList)
            Dim cboVoucherType As DropDownList = CType(Me.ParentObj.FindControl("cboPurchaseType"), DropDownList)
            dt = CType(HttpContext.Current.Session("SessPurReceipt" & "_" & GID), DataTable)
            dtE1SaleGrid = CType(HttpContext.Current.Session("E1Sales" & "_" & GID), DataTable)
            Dim pnlE1SalGrid As UpdatePanel = CType(Me.ParentObj.FindControl("pnlE1SalGrid"), UpdatePanel)
            Dim gvwE1Sales As GridView = CType(Me.ParentObj.FindControl("gvwE1Sales"), GridView)
            Dim txtUOMScale As HiddenField = CType(headerRow.FindControl("txt_UOMScale"), HiddenField)
            Dim dtPurReceiptSNo As DataTable
            'Dim txt_uomid As TextBox
            'Dim txt_Transuomid As TextBox
            'Dim txt_TransQty As TextBox
            'Dim txt_TransRate As TextBox
            'txt_uomid = CType(headerRow.FindControl("txt_uomid"), TextBox)
            'txt_Transuomid = CType(headerRow.FindControl("txt_Transuomid"), TextBox)
            'txt_TransQty = CType(headerRow.FindControl("txt_TransQty"), TextBox)
            'txt_TransRate = CType(headerRow.FindControl("txt_TransRate"), TextBox)
            'txt_TransQty.Attributes.Add("disabled", True)
            'txt_TransRate.Attributes.Add("disabled", True)

            If (hidid <> "0" And hidid <> Nothing) Then
                If (HttpContext.Current.Session("purreceipttflag") <> Nothing) Then
                    'Dim ds As DataSet
                    strparam = dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidid, 1)
                    strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 0)
                    ArParam.Add(strparam)
                    If (cboAgainst.SelectedItem.Value = "1") Then
                        ArSQL.Add("SP_00399_S_MTPurReceipt")
                        ArTblNm.Add("PurReceipt")
                        ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
                        dt = ds.Tables("PurReceipt")
                        dtTax = ds.Tables("PurReceipt1")
                        dtPurBillTax = ds.Tables("PurReceipt1")
                        dtE1SaleGrid = ds.Tables("PurReceipt3")
                        dtPurReceiptSNo = ds.Tables("PurReceipt4")
                    Else
                        ArSQL.Add("SP_00396_S_MTPurReceipt")
                        ArTblNm.Add("PurReceipt")
                        ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
                        dt = ds.Tables("PurReceipt1")
                        dtTax = ds.Tables("PurReceipt3")
                        dtPurBillTax = ds.Tables("PurReceipt1")
                        dtE1SaleGrid = ds.Tables("PurReceipt6")
                        dtPurReceiptSNo = ds.Tables("PurReceipt8")
                    End If

                    HttpContext.Current.Session("SessPurReceipt" & "_" & GID) = dt
                    usrctrlSecondLevel.GridViewDataBind("SessPurReceipt" & "_" & GID)
                    objGridGen.sbSelectMaxUomScale("SessPurReceipt" & "_" & GID, usrctrThirdLevel)
                    objGridGen.sbSelectMaxBaseUomScale("SessPurReceipt" & "_" & GID, usrctrThirdLevel)
                    HttpContext.Current.Session("purRectax" & "_" & GID) = dtTax
                    HttpContext.Current.Session("E1Sales" & "_" & GID) = dtE1SaleGrid

                    If cboVoucherType.SelectedValue = 2 Then
                        objGridGen.sbSelectMaxUomScale("E1Sales" & "_" & GID, usrctrThirdLevel)
                        Dim hidMaxUomScale As HiddenField = CType(usrctrThirdLevel.FindControl("hidMaxUomScale"), HiddenField)


                        Dim strTotalQty As Double = "0"
                        Dim strTotalAmount As Double = "0"
                        For intIndex = 0 To dtE1SaleGrid.Rows.Count - 1
                            strTotalQty = strTotalQty + CDbl(dtE1SaleGrid.Rows(intIndex)("Qty"))
                            strTotalAmount = strTotalAmount + CDbl(dtE1SaleGrid.Rows(intIndex)("Amount"))
                            dtE1SaleGrid.Rows(intIndex)("Qty") = FormatNumber(CDbl(dtE1SaleGrid.Rows(intIndex)("Qty")), hidMaxUomScale.Value)
                        Next
                        HttpContext.Current.Session("E1Sales" & "_" & GID) = dtE1SaleGrid
                        gvwE1Sales.DataSource = dtE1SaleGrid
                        gvwE1Sales.DataBind()
                        If dtE1SaleGrid.Rows.Count = 0 Then
                            gvwE1Sales.FooterRow.Visible = False
                        Else
                            gvwE1Sales.FooterRow.Visible = True
                            gvwE1Sales.Columns(1).FooterText = "Total"
                            gvwE1Sales.Columns(5).FooterText = FormatNumber(strTotalQty, hidMaxUomScale.Value)
                            gvwE1Sales.Columns(6).FooterText = Format(strTotalAmount, "F")
                        End If

                        gvwE1Sales.DataBind()
                        For inti = 0 To dtE1SaleGrid.Rows.Count - 1
                            Dim txtRate As TextBox = CType(gvwE1Sales.Rows(inti).FindControl("txtRate"), TextBox)
                            txtRate.Text = Format(CDbl(dtE1SaleGrid.Rows(inti)("Rate")), "F")
                        Next
                        pnlE1SalGrid.Update()
                    End If

                    If Not dtPurReceiptSNo Is Nothing Then
                        If dtPurReceiptSNo.Rows.Count > 0 Then
                            HttpContext.Current.Session("DT_PurReceiptSNoSummary" & "_" & GID) = dtPurReceiptSNo
                            sb_SerialAfterGridLoad()
                        End If
                    End If
                End If

                'Stock Checking While Row Deletion
                If cboVoucherType.SelectedValue = 1 Then

                    If dt.Rows.Count > 0 Then
                        Dim dsAllowDel As DataSet
                        Dim astrData As New ArrayList
                        Dim astrSql As New ArrayList
                        Dim astrNme As New ArrayList

                        For intIndex = 0 To dt.Rows.Count - 1
                            strparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                            strparam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbostock.SelectedItem.Value, 1)
                            strparam &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, prdate.Text, 1)
                            strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                            strparam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                            strparam &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(intIndex)("itemID"), 1)
                            strparam &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                            strparam &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.PURCHASERECEIPT, 1)
                            strparam &= dbac.fn_concat("Optional_Voucher", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)

                            astrData.Add(strparam)
                            astrSql.Add("sp_00841_S_Stock")
                            astrNme.Add("Stock" & CInt(intIndex))
                        Next
                        dsAllowDel = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                        For intIndex = 0 To dt.Rows.Count - 1
                            If dt.Rows(intIndex)("isService") = 0 Then
                                If dt.Rows(intIndex)("BaseQty") > dsAllowDel.Tables("stock" & CInt(intIndex)).Rows(0)("Stock") Then
                                    dt.Rows(intIndex)("AllowDeletion") = "1"
                                End If
                            End If
                        Next
                        dt.AcceptChanges()
                    End If
                    If HttpContext.Current.Session("IsOnlineSales" & "_" & GID) <> 0 Then
                        fnNegativeStock_WithOLSOPendingQty(dbac.fn_LocalDtTime(HttpContext.Current.Session("offset")), hidid)
                    End If

                End If
                'Stock Checking While Row Deletion


                ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
                Dim i, j As Integer, bolAllowDelete As Boolean


                'SerialNo Delete Button Locked handling
                For i = 0 To dt.Rows.Count - 1
                    If Not dtPurReceiptSNo Is Nothing Then
                        For j = 0 To dtPurReceiptSNo.Rows.Count - 1
                            If dtPurReceiptSNo.Rows(j)("VoucherLineID") = dt.Rows(i)("PurReceiptDetailId") Then
                                If dtPurReceiptSNo.Rows(j)("AllowDeletion") = 1 Then
                                    dt.Rows(i)("AllowDeletion") = 1
                                End If
                            End If
                        Next
                    End If
                Next
                'SerialNo Delete Button Locked handling

                For i = 0 To dt.Rows.Count - 1
                    If dt.Rows(i)("AllowDeletion") = 1 Then
                        bolAllowDelete = False
                        Exit For
                    Else
                        bolAllowDelete = True
                    End If
                    If dt.Rows(i)("ParentAllowDeletion") = 1 Then
                        bolAllowDelete = False
                        Exit For
                    Else
                        bolAllowDelete = True
                    End If
                Next

                If Not bolAllowDelete Then
                    Dim amdvc As Object, btnDelete As HtmlInputButton
                    amdvc = ParentObj.Parent.FindControl("AMDVC")
                    btnDelete = CType(amdvc.findcontrol("btnDel"), HtmlInputButton)
                    btnDelete.Disabled = True
                End If
            End If

            sb_hidcoll(GVIdeaGrid, cboAgainst)

            If (HttpContext.Current.Request.QueryString("id") <> "0" And HttpContext.Current.Request.QueryString("id") <> "" And HttpContext.Current.Session("purreceipttflag") <> Nothing) Then
                If cboAgainst.SelectedItem.Value = "1" Then
                    objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
                Else
                    objGridGen.sb_FocusDDL("txt_PONo", ParentObj, usrctrlSecondLevel)
                End If
            End If
            HideCol()
            LoadTaxGrid()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    'Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control)
    '    ParentObj = varParentObj
    'End Sub

    '  Sub sb_BeforeRowEdit(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label, ByVal introw As Int16, ByVal hidRightsRate As HiddenField, ByVal hidRightsQty As HiddenField)
    Public Sub BeforeRowEdit(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim dbac As New DBAccess.DBAccess
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim dtDCret As DataTable = CType(HttpContext.Current.Session("SessPurReceipt" & "_" & GID), DataTable)
            Dim hidid As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidid"), HtmlInputHidden)
            '   Dim hidRightsRate As HiddenField = CType(ParentObj.Parent.FindControl("hidRightsRate"), HtmlInputHidden)
            Dim hid_SupplierID As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidSid"), HtmlInputHidden)
            Dim ddDCPurItemPurDetailId1 As Usr_Ctrl_SearchListVer2
            ddDCPurItemPurDetailId1 = CType(headerRow.FindControl("dd_POItem_PODetailId"), Usr_Ctrl_SearchListVer2)
            'shan   ddDCPurItemPurDetailId1.Items.Clear()
            Dim txtPOno As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_PONo"), Usr_Ctrl_SearchListVer2)
            Dim txtQty As TextBox
            txtQty = CType(headerRow.FindControl("txt_Qty"), TextBox)

            Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
            Dim hidreateoverride As HiddenField = CType(ParentObj.Parent.FindControl("hidreateoverride"), HiddenField)
            If hidreateoverride.Value = "0" Then txt_Rate.Attributes.Add("disabled", True)


            If (Not IsDBNull(dtDCret.Rows(intRow)("PONo"))) Then
                If (dtDCret.Rows(intRow)("PONo") <> "0") Then
                    strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtDCret.Rows(intRow)("PONo"), 1)
                    strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                    strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                    strparam &= dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_SupplierID.Value, 1)
                    strparam &= dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidid.Value, 0)
                    ds = dbac.fn_sp_DataSetTblNm("sp_00394_S_PurOrderItems", strparam, "POITDetail")
                End If
            End If
            If Not ds Is Nothing Then
                If ds.Tables.Count > 0 Then
                    If ds.Tables(0).Rows.Count > 0 Then
                        'ddDCPurItemPurDetailId1.Items.Clear()
                        'dbac.sb_SelectInAssign(ddDCPurItemPurDetailId1, "Name", "PurchaseOrderDetailID", ds.Tables("POITDetail"))
                        'dbac.sb_SelectInList(ddDCPurItemPurDetailId1, dtDCret.Rows(introw)("dd_POItem_PODetailId_ID"))
                        'Dim txt_Rate As TextBox
                        'Dim txt_Qty As TextBox
                        'txt_Rate = CType(headerRow.FindControl("txt_Rate"), TextBox)
                        'txt_Qty = CType(headerRow.FindControl("txt_Qty"), TextBox)
                        'shan   dbac.sb_SelectInAssign(ddDCPurItemPurDetailId1, "Name", "PurchaseOrderDetailID", ds.Tables("POITDetail"))
                        'dbac.sb_SelectInList(ddDCPurItemPurDetailId1, ds.Tables("POITDetail").Rows(introw)("PurchaseOrderDetailID"))
                        'shan  dbac.sb_SelectIn_AddList(ddDCPurItemPurDetailId1, dtDCret.Rows(intRow)("POItem_PODetailId"), dtDCret.Rows(intRow)("POItem_PODetailId_ID"))


                        txtQty = CType(headerRow.FindControl("txt_Qty"), TextBox)

                        'If (hidRightsRate.Value.ToLower = "y") Then
                        '    txt_Rate.Attributes.Remove("disabled")
                        'Else
                        '    txt_Rate.Attributes.Add("disabled", True)
                        'End If
                    Else
                        'shan dbac.sb_SelectIn_AddList(ddDCPurItemPurDetailId1, dtDCret.Rows(intRow)("POItem_PODetailId"), dtDCret.Rows(intRow)("POItem_PODetailId_ID"))
                    End If
                Else
                    'shan dbac.sb_SelectIn_AddList(ddDCPurItemPurDetailId1, dtDCret.Rows(intRow)("POItem_PODetailId"), dtDCret.Rows(intRow)("POItem_PODetailId_ID"))
                End If
            Else
                'shan dbac.sb_SelectIn_AddList(ddDCPurItemPurDetailId1, dtDCret.Rows(intRow)("POItem_PODetailId"), dtDCret.Rows(intRow)("POItem_PODetailId_ID"))
            End If

            'Dim txt_uomid As TextBox
            'Dim txt_Transuomid As TextBox
            'Dim txt_TransQty As TextBox
            'Dim txt_TransRate As TextBox
            'txt_uomid = CType(headerRow.FindControl("txt_uomid"), TextBox)
            'txt_Transuomid = CType(headerRow.FindControl("txt_Transuomid"), TextBox)
            'txt_TransQty = CType(headerRow.FindControl("txt_TransQty"), TextBox)
            'txt_TransRate = CType(headerRow.FindControl("txt_TransRate"), TextBox)
            'If txt_uomid.Text <> txt_Transuomid.Text Then
            '    txt_TransQty.Attributes.Remove("disabled")
            '    txt_TransRate.Attributes.Remove("disabled")

            'End If

            If CInt(dtDCret.Rows(intRow)("SerialNoType")) <> 0 Then
                sb_SerialBeforeRowEdit(intRow)
            End If




            If dtDCret.Rows(intRow)("isService") = 1 Then
                'txtQty.Attributes.Add("disabled", True)
            Else
                txtQty.Attributes.Add("disabled", False)
                txtQty.Attributes.Remove("disabled")
            End If

            objGridGen.sb_FocusTxt("txt_Qty", ParentObj, usrctrlSecondLevel)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    'Sub sb_beforerowadd(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label, ByRef Cancel As Boolean)
    Sub BeforeRowAdd(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd
        Try
            Dim dsE1 As New DataSet
            Dim intIndex As Integer

            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)

            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)

            Dim lblerrmsg1 As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim cboAgainst As DropDownList = CType(ParentObj.Parent.FindControl("cboAgainst"), DropDownList)
            Dim txtitemid As HiddenField = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
            Dim txtQty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
            Dim txtPurRate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
            Dim txtPno As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_PONo"), Usr_Ctrl_SearchListVer2)
            Dim txtPOID As HiddenField = CType(headerRow.FindControl("txt_POID"), HiddenField)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim dt As DataTable = CType(HttpContext.Current.Session("SessPurReceipt" & "_" & GID), DataTable)
            Dim dr() As DataRow
            Dim ddPOItems As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("dd_POItem_PODetailId"), Usr_Ctrl_SearchListVer2)

            Dim txtUOMScale As HiddenField = CType(headerRow.FindControl("txt_UOMScale"), HiddenField)

            Dim txt_PODetailId As HiddenField = CType(headerRow.FindControl("txt_PODetailId"), HiddenField)

            'VoucherType - DropDown 'E1 Sales Nathan - 23-Dec-2009
            Dim cboVoucherType As DropDownList = CType(Me.ParentObj.FindControl("cboPurchaseType"), DropDownList)
            Dim hid_CustomerID As HiddenField = CType(Me.ParentObj.FindControl("hid_CustomerID"), HiddenField)
            Dim txtDate As TextBox = CType(Me.ParentObj.FindControl("txtDate"), TextBox)
            Dim pnlE1SalGrid As UpdatePanel = CType(Me.ParentObj.FindControl("pnlE1SalGrid"), UpdatePanel)
            Dim gvwE1Sales As GridView = CType(Me.ParentObj.FindControl("gvwE1Sales"), GridView)
            'E1 Sales Nathan - 23-Dec-2009

            If cboAgainst.SelectedValue = 1 Then
                'shan ddPOItems.Items.Clear()
                Dim ds As DataSet = New DataSet()
                Dim lblemsg As New Label
                Dim lstitem As New ListItem
                txtPno.UsrCtrlValue = 0 'shan
                txtPno.UsrCtrlText = 0 'shan
                txtPno.UsrCtrl_AcceptChanges()
                lstitem = New ListItem("Select", "-1")
                'shan  ddPOItems.Items.Add(lstitem)
                ddPOItems.DataBind()

            End If

            'Umai 27-Oct-2014
            Dim intIndexValue As Integer
            For intIndexValue = 0 To GVIdeaGrid.Rows.Count - 1
                If cboAgainst.SelectedValue = "1" Then
                    If GVIdeaGrid.Rows(intIndexValue).Cells(7).Text = txtitemid.Value Then
                        Cancel = False
                        lblerrmsg1.Text = "Item - Duplication"
                        Exit For
                    Else
                        If cboVoucherType.SelectedValue = 2 Then
                            Dim dtE1Sale As DataTable = CType(HttpContext.Current.Session("E1Sales" & "_" & GID), DataTable)
                            Dim drE1 As DataRow
                            strparam = dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, txtitemid.Value, 1)
                            strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_CustomerID.Value, 1)
                            strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                            strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtDate.Text, 1)
                            strparam &= dbac.fn_concat("Form17", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 0, 0)
                            dsE1 = dbac.fn_sp_DataSetTblNm("sp_02213_S_ItemsDetE1Sales", strparam, "E1Sales")

                            If Not dsE1 Is Nothing Then
                                If dsE1.Tables("E1Sales").Rows.Count > 0 Then



                                    drE1 = dtE1Sale.NewRow
                                    drE1("PartNumber") = dsE1.Tables("E1Sales").Rows(0)("PartNumber")
                                    drE1("ItemName") = dsE1.Tables("E1Sales").Rows(0)("itemname")
                                    drE1("ItemID") = dsE1.Tables("E1Sales").Rows(0)("ITEMID")
                                    drE1("Rate") = Format(dsE1.Tables("E1Sales").Rows(0)("FixedRate"), "F")
                                    drE1("Qty") = FormatNumber(CDbl(txtQty.Text), txtUOMScale.Value)
                                    drE1("Amount") = Format(CDbl(drE1("Rate")) * CDbl(drE1("Qty")), "F")
                                    drE1("TaxID") = dsE1.Tables("E1Sales").Rows(0)("taxid")
                                    drE1("RateType") = dsE1.Tables("E1Sales").Rows(0)("RateType")
                                    drE1("CostPrice") = txtPurRate.Text
                                    drE1("PurchaseReceiptID") = 0
                                    drE1("PurchaseReceiptDetailID") = 0
                                    drE1("SalesDetailID") = 0
                                    drE1("scale") = txtUOMScale.Value
                                    drE1("ICURRENT_AMD") = "N"
                                    dtE1Sale.Rows.Add(drE1)
                                    dtE1Sale.AcceptChanges()
                                End If

                                HttpContext.Current.Session("E1Sales" & "_" & GID) = dtE1Sale
                                objGridGen.sbSelectMaxUomScale("E1Sales" & "_" & GID, usrctrThirdLevel)
                                Dim hidMaxUomScale As HiddenField = CType(usrctrl.FindControl("hidMaxUomScale"), HiddenField)
                                Dim strTotalQty As Double = "0"
                                Dim strTotalAmount As Double = "0"
                                For intIndex = 0 To dtE1Sale.Rows.Count - 1
                                    strTotalQty = strTotalQty + CDbl(dtE1Sale.Rows(intIndex)("Qty"))
                                    strTotalAmount = strTotalAmount + CDbl(dtE1Sale.Rows(intIndex)("Amount"))
                                    dtE1Sale.Rows(intIndex)("Qty") = FormatNumber(CDbl(dtE1Sale.Rows(intIndex)("Qty")), hidMaxUomScale.Value)
                                Next

                                HttpContext.Current.Session("E1Sales" & "_" & GID) = dtE1Sale
                                gvwE1Sales.DataSource = dtE1Sale
                                gvwE1Sales.DataBind()

                                If dtE1Sale.Rows.Count = 0 Then
                                    gvwE1Sales.FooterRow.Visible = False
                                Else
                                    gvwE1Sales.FooterRow.Visible = True
                                    gvwE1Sales.Columns(1).FooterText = "Total"
                                    gvwE1Sales.Columns(5).FooterText = FormatNumber(strTotalQty, hidMaxUomScale.Value)
                                    gvwE1Sales.Columns(6).FooterText = Format(strTotalAmount, "F")
                                End If
                                gvwE1Sales.DataBind()
                                For intIndex = 0 To dtE1Sale.Rows.Count - 1
                                    Dim txtRate As TextBox = CType(gvwE1Sales.Rows(intIndex).FindControl("txtRate"), TextBox)
                                    txtRate.Text = Format(CDbl(dtE1Sale.Rows(intIndex)("Rate")), "F")

                                Next
                                pnlE1SalGrid.Update()
                            End If
                        End If
                        'E1 Sales Nathan - 23-Dec-2009

                        Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
                        If txt_SerialNoType.Value <> 0 Then
                            sb_SerialBeforeRowAdd(intRow)
                        End If
                    End If
                Else
                    If GVIdeaGrid.Rows(intIndexValue).Cells(4).Text = txt_PODetailId.Value Then
                        Cancel = False
                        lblerrmsg1.Text = "Item - Duplication"
                        Exit For
                    Else
                        If cboVoucherType.SelectedValue = 2 Then
                            Dim dtE1Sale As DataTable = CType(HttpContext.Current.Session("E1Sales" & "_" & GID), DataTable)
                            Dim drE1 As DataRow
                            strparam = dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, txtitemid.Value, 1)
                            strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_CustomerID.Value, 1)
                            strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                            strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtDate.Text, 1)
                            strparam &= dbac.fn_concat("Form17", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 0, 0)
                            dsE1 = dbac.fn_sp_DataSetTblNm("sp_02213_S_ItemsDetE1Sales", strparam, "E1Sales")

                            If Not dsE1 Is Nothing Then
                                If dsE1.Tables("E1Sales").Rows.Count > 0 Then



                                    drE1 = dtE1Sale.NewRow
                                    drE1("PartNumber") = dsE1.Tables("E1Sales").Rows(0)("PartNumber")
                                    drE1("ItemName") = dsE1.Tables("E1Sales").Rows(0)("itemname")
                                    drE1("ItemID") = dsE1.Tables("E1Sales").Rows(0)("ITEMID")
                                    drE1("Rate") = Format(dsE1.Tables("E1Sales").Rows(0)("FixedRate"), "F")
                                    drE1("Qty") = FormatNumber(CDbl(txtQty.Text), txtUOMScale.Value)
                                    drE1("Amount") = Format(CDbl(drE1("Rate")) * CDbl(drE1("Qty")), "F")
                                    drE1("TaxID") = dsE1.Tables("E1Sales").Rows(0)("taxid")
                                    drE1("RateType") = dsE1.Tables("E1Sales").Rows(0)("RateType")
                                    drE1("CostPrice") = txtPurRate.Text
                                    drE1("PurchaseReceiptID") = 0
                                    drE1("PurchaseReceiptDetailID") = 0
                                    drE1("SalesDetailID") = 0
                                    drE1("scale") = txtUOMScale.Value
                                    drE1("ICURRENT_AMD") = "N"
                                    dtE1Sale.Rows.Add(drE1)
                                    dtE1Sale.AcceptChanges()
                                End If

                                HttpContext.Current.Session("E1Sales" & "_" & GID) = dtE1Sale
                                objGridGen.sbSelectMaxUomScale("E1Sales" & "_" & GID, usrctrThirdLevel)
                                Dim hidMaxUomScale As HiddenField = CType(usrctrl.FindControl("hidMaxUomScale"), HiddenField)
                                Dim strTotalQty As Double = "0"
                                Dim strTotalAmount As Double = "0"
                                For intIndex = 0 To dtE1Sale.Rows.Count - 1
                                    strTotalQty = strTotalQty + CDbl(dtE1Sale.Rows(intIndex)("Qty"))
                                    strTotalAmount = strTotalAmount + CDbl(dtE1Sale.Rows(intIndex)("Amount"))
                                    dtE1Sale.Rows(intIndex)("Qty") = FormatNumber(CDbl(dtE1Sale.Rows(intIndex)("Qty")), hidMaxUomScale.Value)
                                Next

                                HttpContext.Current.Session("E1Sales" & "_" & GID) = dtE1Sale
                                gvwE1Sales.DataSource = dtE1Sale
                                gvwE1Sales.DataBind()

                                If dtE1Sale.Rows.Count = 0 Then
                                    gvwE1Sales.FooterRow.Visible = False
                                Else
                                    gvwE1Sales.FooterRow.Visible = True
                                    gvwE1Sales.Columns(1).FooterText = "Total"
                                    gvwE1Sales.Columns(5).FooterText = FormatNumber(strTotalQty, hidMaxUomScale.Value)
                                    gvwE1Sales.Columns(6).FooterText = Format(strTotalAmount, "F")
                                End If
                                gvwE1Sales.DataBind()
                                For intIndex = 0 To dtE1Sale.Rows.Count - 1
                                    Dim txtRate As TextBox = CType(gvwE1Sales.Rows(intIndex).FindControl("txtRate"), TextBox)
                                    txtRate.Text = Format(CDbl(dtE1Sale.Rows(intIndex)("Rate")), "F")

                                Next
                                pnlE1SalGrid.Update()
                            End If
                        End If
                        'E1 Sales Nathan - 23-Dec-2009

                        Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
                        If txt_SerialNoType.Value <> 0 Then
                            sb_SerialBeforeRowAdd(intRow)
                        End If
                    End If
                End If
            Next



            'If cboAgainst.SelectedValue = 1 Then
            '    dr = dt.Select("ItemId=" & txtitemid.Value)
            'Else
            '    dr = dt.Select("ItemId=" & txtitemid.Value & " AND POID=" & txtPOID.Value)
            'End If
            'If (dr.Length >= 1) Then
            '    Cancel = False
            '    lblerrmsg1.Text = "Item - Duplication"
            'Else
            '    'E1 Sales Nathan - 23-Dec-2009
            '    If cboVoucherType.SelectedValue = 2 Then
            '        Dim dtE1Sale As DataTable = CType(HttpContext.Current.Session("E1Sales"), DataTable)
            '        Dim drE1 As DataRow
            '        strparam = dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, txtitemid.Value, 1)
            '        strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_CustomerID.Value, 1)
            '        strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            '        strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtDate.Text, 1)
            '        strparam &= dbac.fn_concat("Form17", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 0, 0)
            '        dsE1 = dbac.fn_sp_DataSetTblNm("sp_02213_S_ItemsDetE1Sales", strparam, "E1Sales")

            '        If Not dsE1 Is Nothing Then
            '            If dsE1.Tables("E1Sales").Rows.Count > 0 Then



            '                drE1 = dtE1Sale.NewRow
            '                drE1("PartNumber") = dsE1.Tables("E1Sales").Rows(0)("PartNumber")
            '                drE1("ItemName") = dsE1.Tables("E1Sales").Rows(0)("itemname")
            '                drE1("ItemID") = dsE1.Tables("E1Sales").Rows(0)("ITEMID")
            '                drE1("Rate") = Format(dsE1.Tables("E1Sales").Rows(0)("FixedRate"), "F")
            '                drE1("Qty") = FormatNumber(CDbl(txtQty.Text), txtUOMScale.Value)
            '                drE1("Amount") = Format(CDbl(drE1("Rate")) * CDbl(drE1("Qty")), "F")
            '                drE1("TaxID") = dsE1.Tables("E1Sales").Rows(0)("taxid")
            '                drE1("RateType") = dsE1.Tables("E1Sales").Rows(0)("RateType")
            '                drE1("CostPrice") = txtPurRate.Text
            '                drE1("PurchaseReceiptID") = 0
            '                drE1("PurchaseReceiptDetailID") = 0
            '                drE1("SalesDetailID") = 0
            '                drE1("scale") = txtUOMScale.Value
            '                drE1("ICURRENT_AMD") = "N"
            '                dtE1Sale.Rows.Add(drE1)
            '                dtE1Sale.AcceptChanges()
            '            End If

            '            HttpContext.Current.Session("E1Sales") = dtE1Sale
            '            objGridGen.sbSelectMaxUomScale("E1Sales", usrctrThirdLevel)
            '            Dim hidMaxUomScale As HiddenField = CType(usrctrl.FindControl("hidMaxUomScale"), HiddenField)
            '            Dim strTotalQty As Double = "0"
            '            Dim strTotalAmount As Double = "0"
            '            For intIndex = 0 To dtE1Sale.Rows.Count - 1
            '                strTotalQty = strTotalQty + CDbl(dtE1Sale.Rows(intIndex)("Qty"))
            '                strTotalAmount = strTotalAmount + CDbl(dtE1Sale.Rows(intIndex)("Amount"))
            '                dtE1Sale.Rows(intIndex)("Qty") = FormatNumber(CDbl(dtE1Sale.Rows(intIndex)("Qty")), hidMaxUomScale.Value)
            '            Next

            '            HttpContext.Current.Session("E1Sales") = dtE1Sale
            '            gvwE1Sales.DataSource = dtE1Sale
            '            gvwE1Sales.DataBind()

            '            If dtE1Sale.Rows.Count = 0 Then
            '                gvwE1Sales.FooterRow.Visible = False
            '            Else
            '                gvwE1Sales.FooterRow.Visible = True
            '                gvwE1Sales.Columns(1).FooterText = "Total"
            '                gvwE1Sales.Columns(5).FooterText = FormatNumber(strTotalQty, hidMaxUomScale.Value)
            '                gvwE1Sales.Columns(6).FooterText = Format(strTotalAmount, "F")
            '            End If
            '            gvwE1Sales.DataBind()
            '            For intIndex = 0 To dtE1Sale.Rows.Count - 1
            '                Dim txtRate As TextBox = CType(gvwE1Sales.Rows(intIndex).FindControl("txtRate"), TextBox)
            '                txtRate.Text = Format(CDbl(dtE1Sale.Rows(intIndex)("Rate")), "F")

            '            Next
            '            pnlE1SalGrid.Update()
            '        End If
            '    End If
            '    'E1 Sales Nathan - 23-Dec-2009

            '    Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
            '    If txt_SerialNoType.Value <> 0 Then
            '        sb_SerialBeforeRowAdd(intRow)
            '    End If

            'End If
            LoadTaxGrid()
            If cboAgainst.SelectedItem.Value = "1" Then
                objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
            Else
                objGridGen.sb_FocusDDL("txt_PONo", ParentObj, usrctrlSecondLevel)
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub LoadTaxGrid()
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim dtPurBill As DataTable = CType(HttpContext.Current.Session("SessPurReceipt" & "_" & GID), DataTable)
            Dim dtOtherChgTax As DataTable = CType(HttpContext.Current.Session("PurRep_OthCharge" & "_" & GID), DataTable)
            Dim chkExcTax As CheckBox = CType(ParentObj.Parent.FindControl("chkExcTax"), CheckBox)
            Dim chkvat As CheckBox = CType(ParentObj.Parent.FindControl("chkvat"), CheckBox)
            Dim cbovat As DropDownList = CType(ParentObj.Parent.FindControl("cboTax"), DropDownList)
            Dim gvtax As GridView = CType(ParentObj.Parent.FindControl("gvtax"), GridView)
            Dim pnltax As UpdatePanel = CType(ParentObj.Parent.FindControl("pnltax"), UpdatePanel)
            Dim hidpb As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidid"), HtmlInputHidden)
            Dim chkGST As CheckBox = CType(ParentObj.Parent.FindControl("chkGST"), CheckBox)
            Dim hidSupplierID As HiddenField = CType(ParentObj.Parent.FindControl("hidSupplierID"), HiddenField)
            Dim hidSupplierStateID As HiddenField = CType(ParentObj.Parent.FindControl("hidSupplierStateID"), HiddenField)
            Dim cboGSTScheme As DropDownList = CType(ParentObj.Parent.FindControl("cboGSTScheme"), DropDownList)
            Dim intSameState As Integer


            If cboGSTScheme.SelectedValue = 1 Or cboGSTScheme.SelectedValue = 5 Then
                Dim dblAssValue As Double = "0.00"
                Dim drPRecOther() As DataRow
                If Not HttpContext.Current.Session("PurRep_OthCharge" & "_" & GID) Is Nothing Then
                    drPRecOther = dbac.fn_UpdateDetail_Dt_X(dtOtherChgTax)
                End If

                Dim strCurrentMode As String = "ICURRENT_AMD='X'"

                Dim i As Int16
                If (dtPurBill.Rows.Count >= 1) Then
                    Dim drDel() As DataRow
                    drDel = dtPurBill.Select(strCurrentMode)
                    If (drDel.Length >= 1) Then
                        For i = 0 To drDel.Length - 1
                            Dim delIndex As Int16 = dtPurBill.Rows.IndexOf(drDel(i))
                            dtPurBill.Rows(delIndex).Delete()
                        Next
                    End If
                End If
                dtPurBill.AcceptChanges()


                Dim dt As New DataTable
                Dim dtSess As New DataTable
                Dim dr As DataRow
                Dim intcnt As Int16 = 0
                Dim decAmt As Decimal
                Dim Col As New Collection

                dt.Columns.Add("%", GetType(Decimal))
                dt.Columns.Add("Ass.Value", GetType(Decimal))
                dt.Columns.Add("Amount", GetType(Decimal))
                dt.Columns.Add("TaxID", GetType(Integer))
                dt.Columns.Add("TaxTypeID", GetType(Integer))
                dt.Columns.Add("TaxType", GetType(String))
                dt.Columns.Add("PurchaseReceiptTaxID", GetType(Integer))
                dt.Columns.Add("ClassificationID", GetType(Integer))
                dt.Columns.Add("ICURRENT_AMD", GetType(Char))


                If hidpb.Value <> "0" Then
                    If chkGST.Checked = True Then
                        If cboGSTScheme.SelectedValue <> "5" Then
                            If (HttpContext.Current.Session("BranchStateID") <> hidSupplierStateID.Value) Then
                                intSameState = 1
                            Else
                                intSameState = 2
                            End If
                        Else
                            intSameState = 1
                        End If

                        Dim Dv() As Data.DataRow
                        Dv = dtPurBill.Select("ICURRENT_AMD<>'D' ")
                        'and ICURRENT_AMD<>'X'
                        'Dv.RowFilter = "ICURRENT_AMD<>'D'"
                        'Dv.RowFilter = "ICURRENT_AMD<>'X'"
                        If chkExcTax.Checked = True Then
                            For intcnt = 0 To Dv.Length - 1
                                If Col.Contains(CStr(Dv(intcnt)("TaxID"))) = False Then
                                    Col.Add(Dv(intcnt)("Amount") & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID") & "~" & Dv(intcnt)("ClassificationID"), CStr(Dv(intcnt)("TaxID")))
                                Else
                                    Dim strItem As String = Col.Item(CStr(Dv(intcnt)("TaxID")))
                                    Dim strSplit As String() = strItem.Split("~")
                                    decAmt = Dv(intcnt)("Amount") + CDec(strSplit(0).ToString)
                                    Col.Remove(CStr(Dv(intcnt)("TaxID")))
                                    Col.Add(decAmt & "~" & Dv(intcnt)("TaxPre") & "~" & Dv(intcnt)("TaxID") & "~" & Dv(intcnt)("ClassificationID"), CStr(Dv(intcnt)("TaxID")))
                                End If
                            Next
                        Else
                            For intcnt = 0 To Dv.Length - 1
                                If Col.Contains(CStr(Dv(intcnt)("TaxID"))) = False Then
                                    'Col.Add(Dv(intcnt)("Amount") & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                                    Col.Add((Dv(intcnt)("Amount") / (1 + Dv(intcnt)("TaxPercent") / 100)) & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID") & "~" & Dv(intcnt)("ClassificationID"), CStr(Dv(intcnt)("TaxID")))
                                Else
                                    Dim strItem As String = Col.Item(CStr(Dv(intcnt)("TaxID")))
                                    Dim strSplit As String() = strItem.Split("~")
                                    'decAmt = Dv(intcnt)("Amount") + CDec(strSplit(0).ToString)
                                    decAmt = (Dv(intcnt)("Amount") / (1 + (CDec(strSplit(1).ToString) / 100))) + CDec(strSplit(0).ToString)
                                    Col.Remove(CStr(Dv(intcnt)("TaxID")))
                                    Col.Add(decAmt & "~" & Dv(intcnt)("TaxPre") & "~" & Dv(intcnt)("TaxID") & "~" & Dv(intcnt)("ClassificationID"), CStr(Dv(intcnt)("TaxID")))
                                End If
                            Next
                        End If

                        If Not dtOtherChgTax Is Nothing Then
                            Dim DvOther() As Data.DataRow
                            DvOther = dbac.fn_UpdateDetail_Dt_DX(dtOtherChgTax)
                            For intcnt = 0 To DvOther.Length - 1
                                Dim strTaxID() As String = DvOther(intcnt)("Tax_Id").ToString.Split("/")

                                If strTaxID(0) <> "-1" Then
                                    If strTaxID(0) <> "" Then
                                        If Col.Contains(CStr(strTaxID(0))) = False Then
                                            Col.Add(DvOther(intcnt)("OtherAmount") & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0) & "~" & 1, CStr(strTaxID(0)))
                                        Else
                                            Dim strItem As String = Col.Item(CStr(strTaxID(0)))
                                            Dim strSplit As String() = strItem.Split("~")
                                            decAmt = DvOther(intcnt)("OtherAmount") + CDec(strSplit(0).ToString)
                                            Col.Remove(CStr(strTaxID(0)))
                                            Col.Add(decAmt & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0) & "~" & 1, CStr(strTaxID(0)))
                                        End If
                                    End If
                                End If
                            Next
                        End If

                        Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("purRectax" & "_" & GID), DataTable)
                        Dim intj As Integer

                        'If chkExcTax.Checked = True Then

                        For intj = 0 To dtPurBillTax.Rows.Count - 1
                            If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
                                dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                dtPurBillTax.AcceptChanges()
                            Else
                                Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                                Dim strSplit As String() = strItem.Split("~")
                                dblAssValue = Format(Math.Round((CDec(strSplit(0).ToString)), 2), "F")

                                dtPurBillTax.Rows(intj)("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                If intSameState = 1 Then
                                    dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString)) / 100), 2), "F")
                                Else
                                    dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString / 2)) / 100), 2), "F")
                                End If
                                dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                                dtPurBillTax.AcceptChanges()
                            End If

                        Next

                        For intcnt = 1 To Col.Count

                            Dim strItem As String = Col.Item(intcnt).ToString
                            Dim strSplit As String() = strItem.Split("~")
                            Dim DvTaxAdd() As Data.DataRow

                            DvTaxAdd = dtPurBillTax.Select("TaxID=" & CInt(strSplit(2).ToString))

                            If strSplit(3) = 1 Then
                                For intcnt1 = 1 To intSameState
                                    If DvTaxAdd.Length = 0 Then
                                        dr = dtPurBillTax.NewRow

                                        dblAssValue = Format(Math.Round((CDec(strSplit(0).ToString)), 2), "F")
                                        If intSameState = 1 Then
                                            dr("%") = CDec(strSplit(1).ToString)
                                            dr("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString)) / 100), 2), "F")
                                            dr("TaxTypeID") = ModuleEnum.GSTEnum.IGST
                                            dr("TaxType") = ModuleEnum.GSTEnum.IGST.ToString
                                        Else
                                            dr("%") = CDec(strSplit(1).ToString / 2)
                                            dr("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString / 2)) / 100), 2), "F")
                                            If intcnt1 = 1 Then
                                                dr("TaxTypeID") = ModuleEnum.GSTEnum.CGST
                                                dr("TaxType") = ModuleEnum.GSTEnum.CGST.ToString
                                            Else
                                                dr("TaxTypeID") = ModuleEnum.GSTEnum.SGST
                                                dr("TaxType") = ModuleEnum.GSTEnum.SGST.ToString
                                            End If
                                        End If

                                        dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                        dr("TaxID") = CInt(strSplit(2).ToString)
                                        dr("PurchaseReceiptTaxID") = 0
                                        dr("ClassificationID") = CInt(strSplit(3).ToString)
                                        dr("ICURRENT_AMD") = "I"
                                        dtPurBillTax.Rows.Add(dr)
                                        dtPurBillTax.AcceptChanges()

                                    End If
                                Next
                            Else
                                If DvTaxAdd.Length = 0 Then
                                    dr = dtPurBillTax.NewRow

                                    dblAssValue = Format(Math.Round((CDec(strSplit(0).ToString)), 2), "F")

                                    dr("%") = CDec(strSplit(1).ToString)
                                    dr("Amount") = "0.00"
                                    If strSplit(3).ToString = "2" Then
                                        dr("TaxTypeID") = ModuleEnum.GSTEnum.NonGST
                                        dr("TaxType") = ModuleEnum.GSTEnum.NonGST.ToString
                                    Else
                                        dr("TaxTypeID") = ModuleEnum.GSTEnum.GSTExempted
                                        dr("TaxType") = ModuleEnum.GSTEnum.GSTExempted.ToString
                                    End If
                                    dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                    dr("TaxID") = CInt(strSplit(2).ToString)
                                    dr("PurchaseReceiptTaxID") = 0
                                    dr("ClassificationID") = CInt(strSplit(3).ToString)
                                    dr("ICURRENT_AMD") = "I"
                                    dtPurBillTax.Rows.Add(dr)
                                    dtPurBillTax.AcceptChanges()

                                End If
                            End If
                        Next

                        dt = dtPurBillTax
                        'HttpContext.Current.Session("purRectax") = dtPurBillTax

                        'Else
                        '    For intj = 0 To dtPurBillTax.Rows.Count - 1
                        '        If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
                        '            dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                        '            dtPurBillTax.AcceptChanges()
                        '        Else
                        '            Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                        '            Dim strSplit As String() = strItem.Split("~")
                        '            dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")

                        '            If intSameState = 1 Then
                        '                dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((dblAssValue / 100) * CDec(strSplit(1).ToString)), 2), "F")
                        '            Else
                        '                dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((dblAssValue / 100) * CDec(strSplit(1).ToString / 2)), 2), "F")
                        '            End If
                        '            dtPurBillTax.Rows(intj)("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F") 'Format(CDec(strSplit(0).ToString), "F")
                        '            'dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((dblAssValue / 100) * CDec(strSplit(1).ToString)), 2), "F")
                        '            dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                        '            dtPurBillTax.AcceptChanges()
                        '        End If

                        '    Next

                        '    For intcnt = 1 To Col.Count

                        '        Dim strItem As String = Col.Item(intcnt).ToString
                        '        Dim strSplit As String() = strItem.Split("~")
                        '        Dim DvTaxAdd() As Data.DataRow

                        '        DvTaxAdd = dtPurBillTax.Select("TaxID=" & CInt(strSplit(2).ToString))

                        '        For intcnt1 = 1 To intSameState
                        '            If DvTaxAdd.Length = 0 Then
                        '                dr = dtPurBillTax.NewRow
                        '                dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")
                        '                If intSameState = 1 Then
                        '                    dr("%") = CDec(strSplit(1).ToString)
                        '                    dr("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString)) / 100), 2), "F")
                        '                    dr("TaxTypeID") = ModuleEnum.GSTEnum.IGST
                        '                    dr("TaxType") = ModuleEnum.GSTEnum.IGST.ToString
                        '                Else
                        '                    dr("%") = CDec(strSplit(1).ToString / 2)
                        '                    dr("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString / 2)) / 100), 2), "F")
                        '                    If intcnt1 = 1 Then
                        '                        dr("TaxTypeID") = ModuleEnum.GSTEnum.CGST
                        '                        dr("TaxType") = ModuleEnum.GSTEnum.CGST.ToString
                        '                    Else
                        '                        dr("TaxTypeID") = ModuleEnum.GSTEnum.SGST
                        '                        dr("TaxType") = ModuleEnum.GSTEnum.SGST.ToString
                        '                    End If
                        '                End If
                        '                'dr("Ass.Value") = Format(CDec(strSplit(0).ToString) - ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")

                        '                dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                        '                'dr("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                        '                dr("TaxID") = CInt(strSplit(2).ToString)
                        '                dr("PurchaseReceiptTaxID") = 0
                        '                dr("ICURRENT_AMD") = "I"
                        '                dtPurBillTax.Rows.Add(dr)
                        '                dtPurBillTax.AcceptChanges()
                        '            End If
                        '        Next
                        '    Next

                        '    dt = dtPurBillTax
                        '    'HttpContext.Current.Session("purRectax") = dtPurBillTax
                        'End If
                        HttpContext.Current.Session("purRectax" & "_" & GID) = dtPurBillTax

                    Else
                        If chkvat.Checked = True Then
                            Dim Dv() As Data.DataRow
                            Dv = dtPurBill.Select("ICURRENT_AMD<>'D' ")
                            'and ICURRENT_AMD<>'X'
                            'Dv.RowFilter = "ICURRENT_AMD<>'D'"
                            'Dv.RowFilter = "ICURRENT_AMD<>'X'"
                            If chkExcTax.Checked = True Then
                                For intcnt = 0 To Dv.Length - 1
                                    If Col.Contains(CStr(Dv(intcnt)("TaxID"))) = False Then
                                        Col.Add(Dv(intcnt)("Amount") & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                                    Else
                                        Dim strItem As String = Col.Item(CStr(Dv(intcnt)("TaxID")))
                                        Dim strSplit As String() = strItem.Split("~")
                                        decAmt = Dv(intcnt)("Amount") + CDec(strSplit(0).ToString)
                                        Col.Remove(CStr(Dv(intcnt)("TaxID")))
                                        Col.Add(decAmt & "~" & Dv(intcnt)("TaxPre") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                                    End If
                                Next
                            Else
                                For intcnt = 0 To Dv.Length - 1
                                    If Col.Contains(CStr(Dv(intcnt)("TaxID"))) = False Then
                                        Col.Add(Dv(intcnt)("Amount") & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                                    Else
                                        Dim strItem As String = Col.Item(CStr(Dv(intcnt)("TaxID")))
                                        Dim strSplit As String() = strItem.Split("~")
                                        'decAmt = Dv(intcnt)("Amount") + CDec(strSplit(0).ToString)
                                        decAmt = (Dv(intcnt)("Amount") / (1 + (CDec(strSplit(1).ToString) / 100))) + CDec(strSplit(0).ToString)
                                        Col.Remove(CStr(Dv(intcnt)("TaxID")))
                                        Col.Add(decAmt & "~" & Dv(intcnt)("TaxPre") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                                    End If
                                Next
                            End If

                            If Not dtOtherChgTax Is Nothing Then
                                Dim DvOther() As Data.DataRow
                                DvOther = dbac.fn_UpdateDetail_Dt_DX(dtOtherChgTax)
                                For intcnt = 0 To DvOther.Length - 1
                                    Dim strTaxID() As String = DvOther(intcnt)("Tax_Id").ToString.Split("/")

                                    If strTaxID(0) <> "-1" Then
                                        If strTaxID(0) <> "" Then
                                            If Col.Contains(CStr(strTaxID(0))) = False Then
                                                Col.Add(DvOther(intcnt)("OtherAmount") & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0), CStr(strTaxID(0)))
                                            Else
                                                Dim strItem As String = Col.Item(CStr(strTaxID(0)))
                                                Dim strSplit As String() = strItem.Split("~")
                                                decAmt = DvOther(intcnt)("OtherAmount") + CDec(strSplit(0).ToString)
                                                Col.Remove(CStr(strTaxID(0)))
                                                Col.Add(decAmt & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0), CStr(strTaxID(0)))
                                            End If
                                        End If
                                    End If
                                Next
                            End If

                            Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("purRectax" & "_" & GID), DataTable)
                            Dim intj As Integer

                            'If chkExcTax.Checked = True Then

                            For intj = 0 To dtPurBillTax.Rows.Count - 1
                                If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
                                    dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                    dtPurBillTax.AcceptChanges()
                                Else
                                    Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                                    Dim strSplit As String() = strItem.Split("~")
                                    dblAssValue = Format(Math.Round((CDec(strSplit(0).ToString)), 2), "F")

                                    dtPurBillTax.Rows(intj)("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                    dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString)) / 100), 2), "F")
                                    dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                                    dtPurBillTax.AcceptChanges()
                                End If

                            Next

                            For intcnt = 1 To Col.Count

                                Dim strItem As String = Col.Item(intcnt).ToString
                                Dim strSplit As String() = strItem.Split("~")
                                Dim DvTaxAdd() As Data.DataRow

                                DvTaxAdd = dtPurBillTax.Select("TaxID=" & CInt(strSplit(2).ToString))

                                If DvTaxAdd.Length = 0 Then
                                    dr = dtPurBillTax.NewRow
                                    dr("%") = CDec(strSplit(1).ToString)
                                    'dr("Ass.Value") = Format(CDec(strSplit(0).ToString) - ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                                    'dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")
                                    'dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                    ''dr("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                                    'dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString), 2), "F")

                                    dblAssValue = Format(Math.Round((CDec(strSplit(0).ToString)), 2), "F")
                                    dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                    dr("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString)) / 100), 2), "F")
                                    dr("TaxID") = CInt(strSplit(2).ToString)
                                    dr("TaxTypeID") = ModuleEnum.GSTEnum.IsVat
                                    dr("TaxType") = ModuleEnum.GSTEnum.IsVat.ToString
                                    dr("PurchaseReceiptTaxID") = 0
                                    dr("ClassificationID") = 0
                                    dr("ICURRENT_AMD") = "I"
                                    dtPurBillTax.Rows.Add(dr)
                                    dtPurBillTax.AcceptChanges()

                                End If

                            Next

                            dt = dtPurBillTax
                            'HttpContext.Current.Session("purRectax") = dtPurBillTax

                            'Else
                            '    For intj = 0 To dtPurBillTax.Rows.Count - 1
                            '        If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
                            '            dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                            '            dtPurBillTax.AcceptChanges()
                            '        Else
                            '            Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                            '            Dim strSplit As String() = strItem.Split("~")
                            '            dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")

                            '            dtPurBillTax.Rows(intj)("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F") 'Format(CDec(strSplit(0).ToString), "F")
                            '            dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((dblAssValue / 100) * CDec(strSplit(1).ToString)), 2), "F")
                            '            dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                            '            dtPurBillTax.AcceptChanges()
                            '        End If

                            '    Next

                            '    For intcnt = 1 To Col.Count

                            '        Dim strItem As String = Col.Item(intcnt).ToString
                            '        Dim strSplit As String() = strItem.Split("~")
                            '        Dim DvTaxAdd() As Data.DataRow

                            '        DvTaxAdd = dtPurBillTax.Select("TaxID=" & CInt(strSplit(2).ToString))

                            '        If DvTaxAdd.Length = 0 Then
                            '            dr = dtPurBillTax.NewRow
                            '            dr("%") = CDec(strSplit(1).ToString)
                            '            'dr("Ass.Value") = Format(CDec(strSplit(0).ToString) - ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                            '            dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")
                            '            dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                            '            'dr("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                            '            dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString), 2), "F")
                            '            dr("TaxID") = CInt(strSplit(2).ToString)
                            '            dr("TaxTypeID") = ModuleEnum.GSTEnum.IsVat
                            '            dr("TaxType") = ModuleEnum.GSTEnum.IsVat.ToString
                            '            dr("PurchaseReceiptTaxID") = 0
                            '            dr("ICURRENT_AMD") = "I"
                            '            dtPurBillTax.Rows.Add(dr)
                            '            dtPurBillTax.AcceptChanges()
                            '        End If

                            '    Next

                            '    dt = dtPurBillTax
                            '    'HttpContext.Current.Session("purRectax") = dtPurBillTax
                            'End If
                            HttpContext.Current.Session("purRectax" & "_" & GID) = dtPurBillTax
                        Else

                            If cbovat.SelectedValue <> "-1" Then


                                Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("purRectax" & "_" & GID), DataTable)
                                Dim intj As Integer

                                dr = dtPurBillTax.NewRow
                                Dim ds As New DataSet
                                Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
                                ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

                                For intj = 0 To dtPurBillTax.Rows.Count - 1
                                    dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                    dtPurBillTax.AcceptChanges()
                                Next

                                Dim Dv() As Data.DataRow
                                Dv = dtPurBill.Select("ICURRENT_AMD<>'D'AND ICURRENT_AMD<>'X'")

                                If chkExcTax.Checked = True Then
                                    For intcnt = 0 To Dv.Length - 1
                                        dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                                        decAmt = decAmt + Dv(intcnt)("Amount")
                                    Next
                                Else
                                    For intcnt = 0 To Dv.Length - 1
                                        dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                                        decAmt = decAmt + (Dv(intcnt)("Amount") / (1 + (dr("%") / 100)))
                                    Next
                                End If

                                If drPRecOther.Length >= 1 Then
                                    For intcnt = 0 To drPRecOther.Length - 1
                                        If CDbl(drPRecOther(intcnt)("TaxPercent")) <> "0" Or CDbl(drPRecOther(intcnt)("TaxPercent")) <> "0.00" Then
                                            decAmt = decAmt + CDbl(drPRecOther(intcnt)("OtherAmount"))
                                        End If
                                    Next
                                End If



                                'If chkExcTax.Checked = True Then
                                '    dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                                '    dblAssValue = Format(Math.Round(decAmt, 2), "F")
                                'Else
                                '    dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                                '    dblAssValue = Format(Math.Round(decAmt / (1 + (dr("%") / 100)), 2), "F")
                                'End If
                                dblAssValue = Format(Math.Round(decAmt, 2), "F")
                                dr("Ass.Value") = dblAssValue
                                dr("Amount") = Format(Math.Round(((dblAssValue / 100) * dr("%")), 2), "F")
                                dr("TaxID") = cbovat.SelectedValue
                                dr("TaxTypeID") = ModuleEnum.GSTEnum.NonVat
                                dr("TaxType") = ModuleEnum.GSTEnum.NonVat.ToString
                                dr("PurchaseReceiptTaxID") = 0
                                dr("ClassificationID") = 0
                                dr("ICURRENT_AMD") = "I"
                                dtPurBillTax.Rows.Add(dr)
                                dtPurBillTax.AcceptChanges()
                                HttpContext.Current.Session("purRectax" & "_" & GID) = dtPurBillTax
                                dt = dtPurBillTax

                            End If
                        End If
                    End If

                Else
                    If chkGST.Checked = True Then
                        If cboGSTScheme.SelectedValue <> "5" Then
                            If (HttpContext.Current.Session("BranchStateID") <> hidSupplierStateID.Value) Then
                                intSameState = 1
                            Else
                                intSameState = 2
                            End If
                        Else
                            intSameState = 1
                        End If

                        If chkExcTax.Checked = True Then
                            For intcnt = 0 To dtPurBill.Rows.Count - 1
                                If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
                                    If Col.Contains(CStr(dtPurBill.Rows(intcnt)("TaxID"))) = False Then
                                        Col.Add(dtPurBill.Rows(intcnt)("Amount") & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID") & "~" & dtPurBill.Rows(intcnt)("Rate") & "~" & dtPurBill.Rows(intcnt)("Qty") & "~" & dtPurBill.Rows(intcnt)("ClassificationID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                    Else
                                        Dim strItem As String = Col.Item(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                        Dim strSplit As String() = strItem.Split("~")
                                        decAmt = dtPurBill.Rows(intcnt)("Amount") + CDec(strSplit(0).ToString)
                                        Col.Remove(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                        Col.Add(decAmt & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID") & "~" & dtPurBill.Rows(intcnt)("Rate") & "~" & dtPurBill.Rows(intcnt)("Qty") & "~" & dtPurBill.Rows(intcnt)("ClassificationID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                    End If
                                End If
                            Next
                        Else
                            For intcnt = 0 To dtPurBill.Rows.Count - 1
                                If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
                                    If Col.Contains(CStr(dtPurBill.Rows(intcnt)("TaxID"))) = False Then
                                        Col.Add((dtPurBill.Rows(intcnt)("Amount") / (1 + dtPurBill.Rows(intcnt)("TaxPercent") / 100)) & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID") & "~" & dtPurBill.Rows(intcnt)("Rate") & "~" & dtPurBill.Rows(intcnt)("Qty") & "~" & dtPurBill.Rows(intcnt)("ClassificationID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                        'Col.Add(dtPurBill.Rows(intcnt)("Amount") & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID") & "~" & dtPurBill.Rows(intcnt)("Rate") & "~" & dtPurBill.Rows(intcnt)("Qty"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                    Else
                                        Dim strItem As String = Col.Item(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                        Dim strSplit As String() = strItem.Split("~")
                                        'decAmt = dtPurBill.Rows(intcnt)("Amount") + CDec(strSplit(0).ToString)
                                        decAmt = (dtPurBill.Rows(intcnt)("Amount") / (1 + (CDec(strSplit(1).ToString) / 100))) + CDec(strSplit(0).ToString)
                                        Col.Remove(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                        Col.Add(decAmt & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID") & "~" & dtPurBill.Rows(intcnt)("Rate") & "~" & dtPurBill.Rows(intcnt)("Qty") & "~" & dtPurBill.Rows(intcnt)("ClassificationID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                    End If
                                End If
                            Next
                        End If

                        If Not dtOtherChgTax Is Nothing Then
                            Dim DvOther() As Data.DataRow
                            DvOther = dtOtherChgTax.Select("ICURRENT_AMD<>'X'")

                            For intcnt = 0 To DvOther.Length - 1
                                Dim strTaxID() As String = DvOther(intcnt)("Tax_Id").ToString.Split("/")

                                If strTaxID(0) <> "-1" Then
                                    If strTaxID(0) <> "" Then
                                        If Col.Contains(CStr(strTaxID(0))) = False Then
                                            Col.Add(DvOther(intcnt)("OtherAmount") & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0) & "~" & 0 & "~" & 0 & "~" & 1, CStr(strTaxID(0)))
                                        Else
                                            Dim strItem As String = Col.Item(CStr(strTaxID(0)))
                                            Dim strSplit As String() = strItem.Split("~")
                                            decAmt = DvOther(intcnt)("OtherAmount") + CDec(strSplit(0).ToString)
                                            Col.Remove(CStr(strTaxID(0)))
                                            Col.Add(decAmt & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0) & "~" & 0 & "~" & 0 & "~" & 1, CStr(strTaxID(0)))
                                        End If
                                    End If
                                End If
                            Next
                        End If

                        dt.Rows.Clear()

                        'If chkExcTax.Checked = True Then
                        For intcnt = 1 To Col.Count
                            For intcnt1 = 1 To intSameState

                                dr = dt.NewRow
                                Dim strItem As String = Col.Item(intcnt).ToString
                                Dim strSplit As String() = strItem.Split("~")
                                dblAssValue = Format(Math.Round((CDec(strSplit(0).ToString)), 2), "F")

                                If strSplit(5) = "1" Then
                                    If intSameState = 1 Then
                                        '            dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
                                        '            dr("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString)) / 100), 2), "F")
                                        '            dr("TaxTypeID") = ModuleEnum.GSTEnum.IGST
                                        '            dr("TaxType") = ModuleEnum.GSTEnum.IGST.ToString
                                        '        Else
                                        '            dr("%") = Format(Math.Round(CDec(strSplit(1).ToString / 2), 2), "F")
                                        '            dr("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString / 2)) / 100), 2), "F")
                                        '            If intcnt1 = 1 Then
                                        '                dr("TaxTypeID") = ModuleEnum.GSTEnum.CGST
                                        '                dr("TaxType") = ModuleEnum.GSTEnum.CGST.ToString
                                        '            Else
                                        '                dr("TaxTypeID") = ModuleEnum.GSTEnum.SGST
                                        '                dr("TaxType") = ModuleEnum.GSTEnum.SGST.ToString
                                        '            End If
                                        '        End If
                                        '        dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                        '        'dr("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString)) / 100), 2), "F")
                                        '        dr("TaxID") = CInt(strSplit(2).ToString)
                                        '        dr("PurchaseReceiptTaxID") = 0
                                        '        dr("ICURRENT_AMD") = "I"
                                        '        dt.Rows.Add(dr)
                                        '        dt.AcceptChanges()
                                        'Next
                                        dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
                                        'If strSplit(5) = "1" Then
                                        dr("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString)) / 100), 2), "F")
                                        dr("TaxTypeID") = ModuleEnum.GSTEnum.IGST
                                        dr("TaxType") = ModuleEnum.GSTEnum.IGST.ToString

                                    Else
                                        dr("%") = Format(Math.Round(CDec(strSplit(1).ToString / 2), 2), "F")
                                        'If strSplit(5) = "1" Then
                                        dr("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString / 2)) / 100), 2), "F")
                                        If intcnt1 = 1 Then
                                            dr("TaxTypeID") = ModuleEnum.GSTEnum.CGST
                                            dr("TaxType") = ModuleEnum.GSTEnum.CGST.ToString
                                        Else
                                            dr("TaxTypeID") = ModuleEnum.GSTEnum.SGST
                                            dr("TaxType") = ModuleEnum.GSTEnum.SGST.ToString
                                        End If

                                    End If
                                    dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                    'dr("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString)) / 100), 2), "F")
                                    dr("TaxID") = CInt(strSplit(2).ToString)
                                    dr("PurchaseReceiptTaxID") = 0
                                    dr("ClassificationID") = CInt(strSplit(5).ToString)
                                    dr("ICURRENT_AMD") = "I"
                                    dt.Rows.Add(dr)
                                    dt.AcceptChanges()
                                Else
                                    If intSameState = 1 Then
                                        dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
                                        If strSplit(5).ToString = "2" Then
                                            dr("Amount") = 0
                                            dr("TaxTypeID") = ModuleEnum.GSTEnum.NonGST
                                            dr("TaxType") = ModuleEnum.GSTEnum.NonGST.ToString
                                        Else
                                            dr("Amount") = 0
                                            dr("TaxTypeID") = ModuleEnum.GSTEnum.GSTExempted
                                            dr("TaxType") = ModuleEnum.GSTEnum.GSTExempted.ToString
                                        End If
                                        dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                        'dr("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString)) / 100), 2), "F")
                                        dr("TaxID") = CInt(strSplit(2).ToString)
                                        dr("PurchaseReceiptTaxID") = 0
                                        dr("ClassificationID") = CInt(strSplit(5).ToString)
                                        dr("ICURRENT_AMD") = "I"
                                        dt.Rows.Add(dr)
                                        dt.AcceptChanges()
                                    Else
                                        'dr("%") = Format(Math.Round(CDec(strSplit(1).ToString / 2), 2), "F")
                                        If strSplit(5).ToString = "2" And intcnt1 = 1 Then
                                            dr("%") = Format(Math.Round(CDec(strSplit(1).ToString / 2), 2), "F")
                                            dr("Amount") = 0.0
                                            dr("TaxTypeID") = ModuleEnum.GSTEnum.NonGST
                                            dr("TaxType") = ModuleEnum.GSTEnum.NonGST.ToString
                                            dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                            'dr("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString)) / 100), 2), "F")
                                            dr("TaxID") = CInt(strSplit(2).ToString)
                                            dr("PurchaseReceiptTaxID") = 0
                                            dr("ClassificationID") = CInt(strSplit(5).ToString)
                                            dr("ICURRENT_AMD") = "I"
                                            dt.Rows.Add(dr)
                                            dt.AcceptChanges()
                                        ElseIf strSplit(5).ToString = "3" And intcnt1 = 1 Then
                                            dr("%") = Format(Math.Round(CDec(strSplit(1).ToString / 2), 2), "F")
                                            dr("Amount") = 0.0
                                            dr("TaxTypeID") = ModuleEnum.GSTEnum.GSTExempted
                                            dr("TaxType") = ModuleEnum.GSTEnum.GSTExempted.ToString
                                            dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                            'dr("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString)) / 100), 2), "F")
                                            dr("TaxID") = CInt(strSplit(2).ToString)
                                            dr("PurchaseReceiptTaxID") = 0
                                            dr("ClassificationID") = CInt(strSplit(5).ToString)
                                            dr("ICURRENT_AMD") = "I"
                                            dt.Rows.Add(dr)
                                            dt.AcceptChanges()
                                        End If
                                    End If

                                End If
                            Next
                        Next

                        HttpContext.Current.Session("purRectax" & "_" & GID) = dt
                    Else
                        If chkvat.Checked = True Then

                            If chkExcTax.Checked = True Then
                                For intcnt = 0 To dtPurBill.Rows.Count - 1
                                    If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
                                        If Col.Contains(CStr(dtPurBill.Rows(intcnt)("TaxID"))) = False Then
                                            Col.Add(dtPurBill.Rows(intcnt)("Amount") & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID") & "~" & dtPurBill.Rows(intcnt)("Rate") & "~" & dtPurBill.Rows(intcnt)("Qty"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                        Else
                                            Dim strItem As String = Col.Item(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                            Dim strSplit As String() = strItem.Split("~")
                                            decAmt = dtPurBill.Rows(intcnt)("Amount") + CDec(strSplit(0).ToString)
                                            Col.Remove(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                            Col.Add(decAmt & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID") & "~" & dtPurBill.Rows(intcnt)("Rate") & "~" & dtPurBill.Rows(intcnt)("Qty"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                        End If
                                    End If
                                Next
                            Else
                                For intcnt = 0 To dtPurBill.Rows.Count - 1
                                    If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
                                        If Col.Contains(CStr(dtPurBill.Rows(intcnt)("TaxID"))) = False Then
                                            Col.Add((dtPurBill.Rows(intcnt)("Amount") / (1 + dtPurBill.Rows(intcnt)("TaxPercent") / 100)) & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID") & "~" & dtPurBill.Rows(intcnt)("Rate") & "~" & dtPurBill.Rows(intcnt)("Qty"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                            'Col.Add(dtPurBill.Rows(intcnt)("Amount") & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID") & "~" & dtPurBill.Rows(intcnt)("Rate") & "~" & dtPurBill.Rows(intcnt)("Qty"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                        Else
                                            Dim strItem As String = Col.Item(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                            Dim strSplit As String() = strItem.Split("~")
                                            decAmt = (dtPurBill.Rows(intcnt)("Amount") / (1 + (CDec(strSplit(1).ToString) / 100))) + CDec(strSplit(0).ToString)
                                            'decAmt = dtPurBill.Rows(intcnt)("Amount") + CDec(strSplit(0).ToString)
                                            Col.Remove(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                            Col.Add(decAmt & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID") & "~" & dtPurBill.Rows(intcnt)("Rate") & "~" & dtPurBill.Rows(intcnt)("Qty"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                        End If
                                    End If
                                Next
                            End If

                            If Not dtOtherChgTax Is Nothing Then
                                Dim DvOther() As Data.DataRow
                                DvOther = dtOtherChgTax.Select("ICURRENT_AMD<>'X'")

                                For intcnt = 0 To DvOther.Length - 1
                                    Dim strTaxID() As String = DvOther(intcnt)("Tax_Id").ToString.Split("/")

                                    If strTaxID(0) <> "-1" Then
                                        If strTaxID(0) <> "" Then
                                            If Col.Contains(CStr(strTaxID(0))) = False Then
                                                Col.Add(DvOther(intcnt)("OtherAmount") & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0), CStr(strTaxID(0)))
                                            Else
                                                Dim strItem As String = Col.Item(CStr(strTaxID(0)))
                                                Dim strSplit As String() = strItem.Split("~")
                                                decAmt = DvOther(intcnt)("OtherAmount") + CDec(strSplit(0).ToString)
                                                Col.Remove(CStr(strTaxID(0)))
                                                Col.Add(decAmt & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0), CStr(strTaxID(0)))
                                            End If
                                        End If
                                    End If
                                Next
                            End If

                            dt.Rows.Clear()

                            'If chkExcTax.Checked = True Then
                            For intcnt = 1 To Col.Count
                                'For intcnt1 = 1 To intSameState
                                'dr = dt.NewRow
                                'Dim strItem As String = Col.Item(intcnt).ToString
                                'Dim strSplit As String() = strItem.Split("~")
                                'dr("%") = CDec(strSplit(1).ToString)
                                'dr("Ass.Value") = Format(CDec(strSplit(0).ToString), "F")
                                'dr("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                                'dr("TaxID") = CInt(strSplit(2).ToString)
                                dr = dt.NewRow
                                Dim strItem As String = Col.Item(intcnt).ToString
                                Dim strSplit As String() = strItem.Split("~")
                                dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
                                dblAssValue = Format(Math.Round((CDec(strSplit(0).ToString)), 2), "F")
                                dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                dr("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString)) / 100), 2), "F")
                                dr("TaxID") = CInt(strSplit(2).ToString)
                                dr("TaxTypeID") = ModuleEnum.GSTEnum.IsVat
                                dr("TaxType") = ModuleEnum.GSTEnum.IsVat.ToString
                                dr("PurchaseReceiptTaxID") = 0
                                dr("ClassificationID") = CInt(strSplit(5).ToString)
                                dr("ICURRENT_AMD") = "I"
                                dt.Rows.Add(dr)
                                dt.AcceptChanges()
                                'Next
                            Next
                            'Else
                            '    For intcnt = 1 To Col.Count
                            '        'dr = dt.NewRow
                            '        'Dim strItem As String = Col.Item(intcnt).ToString
                            '        'Dim strSplit As String() = strItem.Split("~")
                            '        'dr("%") = CDec(strSplit(1).ToString)
                            '        'dr("Ass.Value") = Format(CDec(strSplit(0).ToString), "F")
                            '        'dr("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                            '        'dr("TaxID") = CInt(strSplit(2).ToString)
                            '        dr = dt.NewRow
                            '        Dim strItem As String = Col.Item(intcnt).ToString
                            '        Dim strSplit As String() = strItem.Split("~")
                            '        dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
                            '        dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")
                            '        dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                            '        dr("Amount") = Format(Math.Round(((dblAssValue / 100) * CDec(strSplit(1).ToString)), 2), "F")
                            '        dr("TaxID") = CInt(strSplit(2).ToString)
                            '        dr("TaxTypeID") = ModuleEnum.GSTEnum.IsVat
                            '        dr("TaxType") = ModuleEnum.GSTEnum.IsVat.ToString
                            '        dr("PurchaseReceiptTaxID") = 0
                            '        dr("ICURRENT_AMD") = "I"
                            '        dt.Rows.Add(dr)
                            '        dt.AcceptChanges()
                            '    Next
                            'End If
                            HttpContext.Current.Session("purRectax" & "_" & GID) = dt
                        Else

                            If cbovat.SelectedValue <> "-1" Then
                                dr = dt.NewRow
                                Dim ds As New DataSet
                                Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
                                ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")
                                dr("%") = ds.Tables("Tax").Rows(0)("Tax")

                                If chkExcTax.Checked = True Then
                                    For intcnt = 0 To dtPurBill.Rows.Count - 1
                                        If (Not IsDBNull(dtPurBill.Rows(intcnt)("Amount"))) Then
                                            decAmt = decAmt + dtPurBill.Rows(intcnt)("Amount")
                                        End If
                                    Next
                                Else
                                    For intcnt = 0 To dtPurBill.Rows.Count - 1
                                        If (Not IsDBNull(dtPurBill.Rows(intcnt)("Amount"))) Then
                                            decAmt = decAmt + (dtPurBill.Rows(intcnt)("Amount") / (1 + (dr("%") / 100)))
                                        End If
                                    Next
                                End If

                                If drPRecOther.Length >= 1 Then
                                    For intcnt = 0 To drPRecOther.Length - 1
                                        If CDbl(drPRecOther(intcnt)("TaxPercent")) <> "0" Or CDbl(drPRecOther(intcnt)("TaxPercent")) <> "0.00" Then
                                            decAmt = decAmt + CDbl(drPRecOther(intcnt)("OtherAmount"))
                                        End If
                                    Next
                                End If

                                dt.Rows.Clear()

                                If chkExcTax.Checked = True Then
                                    dblAssValue = Format(Math.Round(decAmt, 2), "F")
                                Else
                                    dblAssValue = Format(Math.Round(decAmt / (1 + (dr("%") / 100)), 2), "F")
                                End If

                                dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                dr("Amount") = Format(Math.Round(((dblAssValue / 100) * dr("%")), 2), "F")
                                dr("TaxID") = cbovat.SelectedValue
                                dr("TaxTypeID") = ModuleEnum.GSTEnum.NonVat
                                dr("TaxType") = ModuleEnum.GSTEnum.NonVat.ToString
                                dr("PurchaseReceiptTaxID") = 0
                                dr("ClassificationID") = 0
                                dr("ICURRENT_AMD") = "I"
                                dt.Rows.Add(dr)
                                dt.AcceptChanges()
                                HttpContext.Current.Session("purRectax" & "_" & GID) = dt

                            End If
                        End If
                    End If
                End If

                'Dim DVFin As New DataView
                'DVFin = dt.DefaultView
                'DVFin.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U'"
                'gvtax.DataSource = DVFin
                'gvtax.DataBind()
                'pnltax.Update()
                'CalculateTotals()
                Dim DVFin As New DataView
                DVFin = dt.DefaultView
                DVFin.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U'"
                Dim lblTax As Label = CType(ParentObj.Parent.FindControl("lblTax"), Label)
                Dim upnlTax As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlTax"), UpdatePanel)
                If DVFin.Count > 0 Then
                    lblTax.Style.Add("display", "table-cell")
                    upnlTax.Update()
                Else
                    lblTax.Style.Add("display", "none")
                    upnlTax.Update()
                End If

                gvtax.DataSource = DVFin
                gvtax.DataBind()
                pnltax.Update()
                'CalculateTotals()
                'Else
                '    CalculateTotals()
            End If
            CalculateTotals()

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    'Public Sub LoadTaxGrid(ByVal gvtax As GridView, ByVal chkvat As CheckBox, ByVal cbovat As DropDownList, ByVal hidpb As HtmlInputHidden, ByVal pnltax As UpdatePanel)
    Sub LoadTaxGrid_Old()
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim dtPurBill As DataTable = CType(HttpContext.Current.Session("SessPurReceipt" & "_" & GID), DataTable)
            Dim chkExcTax As CheckBox = CType(ParentObj.Parent.FindControl("chkExcTax"), CheckBox)
            Dim chkvat As CheckBox = CType(ParentObj.Parent.FindControl("chkvat"), CheckBox)
            Dim cbovat As DropDownList = CType(ParentObj.Parent.FindControl("cboTax"), DropDownList)
            Dim gvtax As GridView = CType(ParentObj.Parent.FindControl("gvtax"), GridView)
            Dim pnltax As UpdatePanel = CType(ParentObj.Parent.FindControl("pnltax"), UpdatePanel)
            Dim hidpb As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidid"), HtmlInputHidden)
            Dim chkGST As CheckBox = CType(ParentObj.Parent.FindControl("chkGST"), CheckBox)
            Dim hidSupplierID As HiddenField = CType(ParentObj.Parent.FindControl("hidSupplierID"), HiddenField)
            Dim hidSupplierStateID As HiddenField = CType(ParentObj.Parent.FindControl("hidSupplierStateID"), HiddenField)

            'strparam = dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidSupplierID.Value, 0)
            'ArParam.Add(strparam)
            'ArSQL.Add("SP_20358_S_SupplierState")
            'ArTblNm.Add("State")

            'ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            'If Not ds Is Nothing Then
            '    If ds.Tables("State").Rows.Count > 0 Then
            '        hidSupplierStateID.Value = ds.Tables("State").Rows(0)("StateID")
            '    End If
            'End If

            Dim dblAssValue As Double = "0.00"

            Dim strCurrentMode As String = "ICURRENT_AMD='X'"

            Dim i As Int16
            If (dtPurBill.Rows.Count >= 1) Then
                Dim drDel() As DataRow
                drDel = dtPurBill.Select(strCurrentMode)
                If (drDel.Length >= 1) Then
                    For i = 0 To drDel.Length - 1
                        Dim delIndex As Int16 = dtPurBill.Rows.IndexOf(drDel(i))
                        dtPurBill.Rows(delIndex).Delete()
                    Next
                End If
            End If
            dtPurBill.AcceptChanges()


            Dim dt As New DataTable
            Dim dtSess As New DataTable
            Dim dr As DataRow
            Dim intcnt As Int16 = 0
            Dim decAmt As Decimal
            Dim Col As New Collection

            dt.Columns.Add("%", GetType(Decimal))
            dt.Columns.Add("Ass.Value", GetType(Decimal))
            dt.Columns.Add("Amount", GetType(Decimal))
            dt.Columns.Add("TaxID", GetType(Integer))
            dt.Columns.Add("PurchaseReceiptTaxID", GetType(Integer))
            dt.Columns.Add("TaxTypeID", GetType(Integer))
            dt.Columns.Add("TaxType", GetType(String))
            dt.Columns.Add("ICURRENT_AMD", GetType(Char))


            If hidpb.Value <> "0" Then

                If chkGST.Checked = True Then
                    If (HttpContext.Current.Session("StateID") <> hidSupplierStateID.Value) Then
                        Dim Dv() As Data.DataRow
                        Dv = dtPurBill.Select("ICURRENT_AMD<>'D' ")
                        'and ICURRENT_AMD<>'X'
                        'Dv.RowFilter = "ICURRENT_AMD<>'D'"
                        'Dv.RowFilter = "ICURRENT_AMD<>'X'"
                        For intcnt = 0 To Dv.Length - 1
                            If Col.Contains(CStr(Dv(intcnt)("TaxID"))) = False Then
                                Col.Add(Dv(intcnt)("Amount") & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                            Else
                                Dim strItem As String = Col.Item(CStr(Dv(intcnt)("TaxID")))
                                Dim strSplit As String() = strItem.Split("~")
                                decAmt = Dv(intcnt)("Amount") + CDec(strSplit(0).ToString)
                                Col.Remove(CStr(Dv(intcnt)("TaxID")))
                                Col.Add(decAmt & "~" & Dv(intcnt)("TaxPre") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                            End If
                        Next

                        Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("purRectax" & "_" & GID), DataTable)
                        Dim intj As Integer

                        If chkExcTax.Checked = True Then

                            For intj = 0 To dtPurBillTax.Rows.Count - 1
                                If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
                                    dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                    dtPurBillTax.AcceptChanges()
                                Else
                                    Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                                    Dim strSplit As String() = strItem.Split("~")
                                    dblAssValue = Format(Math.Round((CDec(strSplit(0).ToString)), 2), "F")

                                    dtPurBillTax.Rows(intj)("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                    dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString)) / 100), 2), "F")
                                    dtPurBillTax.Rows(intj)("TaxType") = ModuleEnum.GSTEnum.IGST.ToString
                                    dtPurBillTax.Rows(intj)("TaxTypeID") = ModuleEnum.GSTEnum.IGST
                                    dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                                    dtPurBillTax.AcceptChanges()
                                End If

                            Next

                            For intcnt = 1 To Col.Count

                                Dim strItem As String = Col.Item(intcnt).ToString
                                Dim strSplit As String() = strItem.Split("~")
                                Dim DvTaxAdd() As Data.DataRow

                                DvTaxAdd = dtPurBillTax.Select("TaxID=" & CInt(strSplit(2).ToString))

                                If DvTaxAdd.Length = 0 Then
                                    dr = dtPurBillTax.NewRow
                                    dr("%") = CDec(strSplit(1).ToString)

                                    'dr("Ass.Value") = Format(CDec(strSplit(0).ToString) - ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                                    'dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")
                                    'dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                    ''dr("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                                    'dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString), 2), "F")

                                    dblAssValue = Format(Math.Round((CDec(strSplit(0).ToString)), 2), "F")
                                    dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                    dr("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString)) / 100), 2), "F")
                                    dr("TaxID") = CInt(strSplit(2).ToString)
                                    dr("PurchaseReceiptTaxID") = 0
                                    dr("TaxTypeID") = ModuleEnum.GSTEnum.IGST
                                    dr("TaxType") = ModuleEnum.GSTEnum.IGST.ToString
                                    dr("ICURRENT_AMD") = "I"
                                    dtPurBillTax.Rows.Add(dr)
                                    dtPurBillTax.AcceptChanges()
                                End If

                            Next

                            dt = dtPurBillTax
                            'HttpContext.Current.Session("purRectax") = dtPurBillTax

                        Else
                            For intj = 0 To dtPurBillTax.Rows.Count - 1
                                If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
                                    dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                    dtPurBillTax.AcceptChanges()
                                Else
                                    Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                                    Dim strSplit As String() = strItem.Split("~")
                                    If dtPurBillTax.Rows(intj)("TaxTypeID") = 1 Then
                                        dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")

                                        dtPurBillTax.Rows(intj)("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F") 'Format(CDec(strSplit(0).ToString), "F")
                                        dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((dblAssValue / 100) * CDec(strSplit(1).ToString)), 2), "F")
                                        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                                        dtPurBillTax.Rows(intj)("TaxType") = ModuleEnum.GSTEnum.IGST.ToString
                                        dtPurBillTax.Rows(intj)("TaxTypeID") = ModuleEnum.GSTEnum.IGST
                                        dtPurBillTax.AcceptChanges()
                                    Else
                                        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                        dtPurBillTax.AcceptChanges()
                                    End If
                                    'Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                                    'Dim strSplit As String() = strItem.Split("~")
                                    'dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")

                                    'dtPurBillTax.Rows(intj)("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F") 'Format(CDec(strSplit(0).ToString), "F")
                                    'dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((dblAssValue / 100) * CDec(strSplit(1).ToString)), 2), "F")
                                    'dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                                    'dtPurBillTax.Rows(intj)("TaxType") = ModuleEnum.GSTEnum.IGST.ToString
                                    'dtPurBillTax.Rows(intj)("TaxTypeID") = ModuleEnum.GSTEnum.IGST
                                    'dtPurBillTax.AcceptChanges()
                                End If

                            Next

                            For intcnt = 1 To Col.Count

                                Dim strItem As String = Col.Item(intcnt).ToString
                                Dim strSplit As String() = strItem.Split("~")
                                Dim DvTaxAdd() As Data.DataRow

                                DvTaxAdd = dtPurBillTax.Select("TaxID=" & CInt(strSplit(2).ToString) & "AND TaxTypeId=1")

                                If DvTaxAdd.Length = 0 Then
                                    dr = dtPurBillTax.NewRow
                                    dr("%") = CDec(strSplit(1).ToString)
                                    'dr("Ass.Value") = Format(CDec(strSplit(0).ToString) - ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                                    dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")
                                    dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                    'dr("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                                    dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString), 2), "F")
                                    dr("TaxID") = CInt(strSplit(2).ToString)
                                    dr("PurchaseReceiptTaxID") = 0
                                    dr("TaxTypeID") = ModuleEnum.GSTEnum.IGST
                                    dr("TaxType") = ModuleEnum.GSTEnum.IGST.ToString
                                    dr("ICURRENT_AMD") = "I"
                                    dtPurBillTax.Rows.Add(dr)
                                    dtPurBillTax.AcceptChanges()
                                End If

                            Next

                            dt = dtPurBillTax
                            'HttpContext.Current.Session("purRectax") = dtPurBillTax
                        End If
                        HttpContext.Current.Session("purRectax" & "_" & GID) = dtPurBillTax
                    Else
                        Dim Dv() As Data.DataRow

                        Dim dttype As New DataTable()
                        Dim drtype As DataRow
                        Dim Type As New DataColumn("Type")
                        dttype.Rows.Clear()
                        dttype.Columns.Add(Type)

                        drtype = dttype.NewRow
                        drtype("Type") = 2
                        dttype.Rows.Add(drtype)
                        drtype = dttype.NewRow
                        drtype("Type") = 3
                        dttype.Rows.Add(drtype)
                        drtype.AcceptChanges()


                        Dv = dtPurBill.Select("ICURRENT_AMD<>'D' ")
                        'and ICURRENT_AMD<>'X'
                        'Dv.RowFilter = "ICURRENT_AMD<>'D'"
                        'Dv.RowFilter = "ICURRENT_AMD<>'X'"
                        For intcnt = 0 To Dv.Length - 1
                            If Col.Contains(CStr(Dv(intcnt)("TaxID"))) = False Then
                                Col.Add(Dv(intcnt)("Amount") & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                            Else
                                Dim strItem As String = Col.Item(CStr(Dv(intcnt)("TaxID")))
                                Dim strSplit As String() = strItem.Split("~")
                                decAmt = Dv(intcnt)("Amount") + CDec(strSplit(0).ToString)
                                Col.Remove(CStr(Dv(intcnt)("TaxID")))
                                Col.Add(decAmt & "~" & Dv(intcnt)("TaxPre") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                            End If
                        Next

                        Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("purRectax" & "_" & GID), DataTable)
                        Dim intj As Integer

                        If chkExcTax.Checked = True Then

                            For intj = 0 To dtPurBillTax.Rows.Count - 1
                                If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
                                    dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                    dtPurBillTax.AcceptChanges()
                                Else
                                    Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                                    Dim strSplit As String() = strItem.Split("~")
                                    dblAssValue = Format(Math.Round((CDec(strSplit(0).ToString)), 2), "F")

                                    'If dtPurBillTax.Rows(intj)("TaxTypeID") = 1 Or dtPurBillTax.Rows(intj)("TaxTypeID") = 2 Then
                                    dtPurBillTax.Rows(intj)("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                    'End If
                                    dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1) / 2.ToString)) / 100), 2), "F")
                                    dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                                    dtPurBillTax.AcceptChanges()
                                End If

                            Next

                            For intcnt = 1 To Col.Count

                                Dim strItem As String = Col.Item(intcnt).ToString
                                Dim strSplit As String() = strItem.Split("~")
                                Dim DvTaxAdd() As Data.DataRow

                                DvTaxAdd = dtPurBillTax.Select("TaxID=" & CInt(strSplit(2).ToString))

                                If DvTaxAdd.Length = 0 Then
                                    For intcount = 0 To dttype.Rows.Count - 1
                                        dr = dtPurBillTax.NewRow
                                        dr("%") = CDec(strSplit(1) / 2.ToString)

                                        'dr("Ass.Value") = Format(CDec(strSplit(0).ToString) - ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                                        'dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")
                                        'dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                        ''dr("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                                        'dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString), 2), "F")

                                        dblAssValue = Format(Math.Round((CDec(strSplit(0).ToString)), 2), "F")

                                        dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                        dr("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1) / 2.ToString)) / 100), 2), "F")
                                        dr("TaxID") = CInt(strSplit(2).ToString)
                                        dr("PurchaseReceiptTaxID") = 0
                                        dr("TaxTypeID") = dttype.Rows(intcount)("Type")
                                        If dttype.Rows(intcount)("Type") = 2 Then
                                            dr("TaxType") = "CGST"
                                        Else
                                            dr("TaxType") = "SGST"
                                        End If
                                        dr("ICURRENT_AMD") = "I"
                                        dtPurBillTax.Rows.Add(dr)
                                        dtPurBillTax.AcceptChanges()
                                    Next
                                End If

                            Next

                            dt = dtPurBillTax
                            'HttpContext.Current.Session("purRectax") = dtPurBillTax

                        Else
                            For intj = 0 To dtPurBillTax.Rows.Count - 1
                                If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
                                    dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                    dtPurBillTax.AcceptChanges()
                                Else
                                    Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                                    Dim strSplit As String() = strItem.Split("~")
                                    If (dtPurBillTax.Rows(intj)("TaxTypeID") = 2 Or dtPurBillTax.Rows(intj)("TaxTypeID") = 3) Then
                                        dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")

                                        'If dtPurBillTax.Rows(intj)("TaxTypeID") = 1 Or dtPurBillTax.Rows(intj)("TaxTypeID") = 2 Then
                                        dtPurBillTax.Rows(intj)("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F") 'Format(CDec(strSplit(0).ToString), "F")
                                        'End If
                                        dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((dblAssValue / 100) * CDec(strSplit(1) / 2.ToString)), 2), "F")
                                        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                                        dtPurBillTax.AcceptChanges()
                                    Else
                                        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                        dtPurBillTax.AcceptChanges()
                                    End If
                                    'dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")

                                    ''If dtPurBillTax.Rows(intj)("TaxTypeID") = 1 Or dtPurBillTax.Rows(intj)("TaxTypeID") = 2 Then
                                    'dtPurBillTax.Rows(intj)("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F") 'Format(CDec(strSplit(0).ToString), "F")
                                    ''End If
                                    'dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((dblAssValue / 100) * CDec(strSplit(1) / 2.ToString)), 2), "F")
                                    'dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                                    'dtPurBillTax.AcceptChanges()
                                End If

                            Next

                            For intcnt = 1 To Col.Count

                                Dim strItem As String = Col.Item(intcnt).ToString
                                Dim strSplit As String() = strItem.Split("~")
                                Dim DvTaxAdd() As Data.DataRow

                                DvTaxAdd = dtPurBillTax.Select("TaxID=" & CInt(strSplit(2).ToString) & "AND Taxtypeid=2 or Taxtypeid =3")

                                If DvTaxAdd.Length = 0 Then
                                    For intcount = 0 To dttype.Rows.Count - 1
                                        dr = dtPurBillTax.NewRow
                                        dr("%") = CDec(strSplit(1) / 2.ToString)
                                        'dr("Ass.Value") = Format(CDec(strSplit(0).ToString) - ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                                        dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1) / 2.ToString) / 100)), 2), "F")
                                        dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                        'dr("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                                        dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1) / 2.ToString), 2), "F")
                                        dr("TaxID") = CInt(strSplit(2).ToString)
                                        dr("PurchaseReceiptTaxID") = 0
                                        dr("TaxTypeID") = dttype.Rows(intcount)("Type")
                                        If dttype.Rows(intcount)("Type") = 2 Then
                                            dr("TaxType") = "CGST"
                                        Else
                                            dr("TaxType") = "SGST"
                                        End If
                                        dr("ICURRENT_AMD") = "I"
                                        dtPurBillTax.Rows.Add(dr)
                                        dtPurBillTax.AcceptChanges()
                                    Next
                                End If

                            Next

                            dt = dtPurBillTax
                            'HttpContext.Current.Session("purRectax") = dtPurBillTax
                        End If
                        HttpContext.Current.Session("purRectax" & "_" & GID) = dtPurBillTax
                    End If

                Else
                    If chkvat.Checked = True Then

                        Dim Dv() As Data.DataRow
                        Dv = dtPurBill.Select("ICURRENT_AMD<>'D' ")
                        'and ICURRENT_AMD<>'X'
                        'Dv.RowFilter = "ICURRENT_AMD<>'D'"
                        'Dv.RowFilter = "ICURRENT_AMD<>'X'"
                        For intcnt = 0 To Dv.Length - 1
                            If Col.Contains(CStr(Dv(intcnt)("TaxID"))) = False Then
                                Col.Add(Dv(intcnt)("Amount") & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                            Else
                                Dim strItem As String = Col.Item(CStr(Dv(intcnt)("TaxID")))
                                Dim strSplit As String() = strItem.Split("~")
                                decAmt = Dv(intcnt)("Amount") + CDec(strSplit(0).ToString)
                                Col.Remove(CStr(Dv(intcnt)("TaxID")))
                                Col.Add(decAmt & "~" & Dv(intcnt)("TaxPre") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                            End If
                        Next

                        Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("purRectax" & "_" & GID), DataTable)
                        Dim intj As Integer

                        If chkExcTax.Checked = True Then

                            For intj = 0 To dtPurBillTax.Rows.Count - 1
                                If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
                                    dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                    dtPurBillTax.AcceptChanges()
                                Else
                                    Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                                    Dim strSplit As String() = strItem.Split("~")
                                    dblAssValue = Format(Math.Round((CDec(strSplit(0).ToString)), 2), "F")

                                    dtPurBillTax.Rows(intj)("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                    dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString)) / 100), 2), "F")
                                    dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                                    dtPurBillTax.AcceptChanges()
                                End If

                            Next

                            For intcnt = 1 To Col.Count

                                Dim strItem As String = Col.Item(intcnt).ToString
                                Dim strSplit As String() = strItem.Split("~")
                                Dim DvTaxAdd() As Data.DataRow

                                DvTaxAdd = dtPurBillTax.Select("TaxID=" & CInt(strSplit(2).ToString))

                                If DvTaxAdd.Length = 0 Then
                                    dr = dtPurBillTax.NewRow
                                    dr("%") = CDec(strSplit(1).ToString)

                                    'dr("Ass.Value") = Format(CDec(strSplit(0).ToString) - ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                                    'dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")
                                    'dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                    ''dr("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                                    'dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString), 2), "F")

                                    dblAssValue = Format(Math.Round((CDec(strSplit(0).ToString)), 2), "F")
                                    dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                    dr("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString)) / 100), 2), "F")
                                    dr("TaxID") = CInt(strSplit(2).ToString)
                                    dr("PurchaseReceiptTaxID") = 0
                                    dr("TaxTypeID") = ModuleEnum.GSTEnum.IsVat
                                    dr("TaxType") = ModuleEnum.GSTEnum.IsVat.ToString
                                    dr("ICURRENT_AMD") = "I"
                                    dtPurBillTax.Rows.Add(dr)
                                    dtPurBillTax.AcceptChanges()
                                End If

                            Next

                            dt = dtPurBillTax
                            'HttpContext.Current.Session("purRectax") = dtPurBillTax

                        Else
                            For intj = 0 To dtPurBillTax.Rows.Count - 1
                                If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
                                    dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                    dtPurBillTax.AcceptChanges()
                                Else
                                    Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                                    Dim strSplit As String() = strItem.Split("~")
                                    dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")

                                    dtPurBillTax.Rows(intj)("%") = CDec(strSplit(1).ToString)
                                    dtPurBillTax.Rows(intj)("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F") 'Format(CDec(strSplit(0).ToString), "F")
                                    dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((dblAssValue / 100) * CDec(strSplit(1).ToString)), 2), "F")
                                    dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                                    dtPurBillTax.Rows(intj)("TaxType") = ModuleEnum.GSTEnum.IsVat.ToString
                                    dtPurBillTax.Rows(intj)("TaxTypeID") = ModuleEnum.GSTEnum.IsVat
                                    dtPurBillTax.AcceptChanges()
                                End If
                            Next

                            For intcnt = 1 To Col.Count

                                Dim strItem As String = Col.Item(intcnt).ToString
                                Dim strSplit As String() = strItem.Split("~")
                                Dim DvTaxAdd() As Data.DataRow

                                DvTaxAdd = dtPurBillTax.Select("TaxID=" & CInt(strSplit(2).ToString))

                                If DvTaxAdd.Length = 0 Then
                                    dr = dtPurBillTax.NewRow
                                    dr("%") = CDec(strSplit(1).ToString)
                                    'dr("Ass.Value") = Format(CDec(strSplit(0).ToString) - ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                                    dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")
                                    dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                    'dr("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                                    dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString), 2), "F")
                                    dr("TaxID") = CInt(strSplit(2).ToString)
                                    dr("PurchaseReceiptTaxID") = 0
                                    dr("TaxTypeID") = ModuleEnum.GSTEnum.IsVat
                                    dr("TaxType") = ModuleEnum.GSTEnum.IsVat.ToString
                                    dr("ICURRENT_AMD") = "I"
                                    dtPurBillTax.Rows.Add(dr)
                                    dtPurBillTax.AcceptChanges()
                                End If

                            Next

                            dt = dtPurBillTax
                            'HttpContext.Current.Session("purRectax") = dtPurBillTax
                        End If
                        HttpContext.Current.Session("purRectax" & "_" & GID) = dtPurBillTax
                    Else

                        If cbovat.SelectedValue <> "-1" Then


                            Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("purRectax" & "_" & GID), DataTable)
                            Dim intj As Integer

                            For intj = 0 To dtPurBillTax.Rows.Count - 1
                                dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                dtPurBillTax.AcceptChanges()
                            Next

                            Dim Dv() As Data.DataRow
                            Dv = dtPurBill.Select("ICURRENT_AMD<>'D'AND ICURRENT_AMD<>'X'")

                            For intcnt = 0 To Dv.Length - 1
                                decAmt = decAmt + Dv(intcnt)("Amount")
                            Next


                            dr = dtPurBillTax.NewRow
                            Dim ds As New DataSet
                            Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
                            ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

                            If chkExcTax.Checked = True Then
                                dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                                dblAssValue = Format(Math.Round(decAmt, 2), "F")
                            Else
                                dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                                dblAssValue = Format(Math.Round(decAmt / (1 + (dr("%") / 100)), 2), "F")
                            End If
                            dr("Ass.Value") = dblAssValue
                            dr("Amount") = Format(Math.Round(((dblAssValue / 100) * dr("%")), 2), "F")
                            dr("TaxID") = cbovat.SelectedValue
                            dr("PurchaseReceiptTaxID") = 0
                            dr("TaxTypeID") = ModuleEnum.GSTEnum.NonVat
                            dr("TaxType") = ModuleEnum.GSTEnum.NonVat.ToString
                            dr("ICURRENT_AMD") = "I"
                            dtPurBillTax.Rows.Add(dr)
                            dtPurBillTax.AcceptChanges()
                            HttpContext.Current.Session("purRectax" & "_" & GID) = dtPurBillTax
                            dt = dtPurBillTax

                        End If
                    End If

                End If
            Else
                If chkGST.Checked = True Then
                    If (HttpContext.Current.Session("StateID") <> hidSupplierStateID.Value) Then
                        For intcnt = 0 To dtPurBill.Rows.Count - 1
                            If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
                                If Col.Contains(CStr(dtPurBill.Rows(intcnt)("TaxID"))) = False Then
                                    Col.Add(dtPurBill.Rows(intcnt)("Amount") & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID") & "~" & dtPurBill.Rows(intcnt)("Rate") & "~" & dtPurBill.Rows(intcnt)("Qty"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                Else
                                    Dim strItem As String = Col.Item(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                    Dim strSplit As String() = strItem.Split("~")
                                    decAmt = dtPurBill.Rows(intcnt)("Amount") + CDec(strSplit(0).ToString)
                                    Col.Remove(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                    Col.Add(decAmt & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID") & "~" & dtPurBill.Rows(intcnt)("Rate") & "~" & dtPurBill.Rows(intcnt)("Qty"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                End If
                            End If
                        Next
                        dt.Rows.Clear()

                        If chkExcTax.Checked = True Then
                            For intcnt = 1 To Col.Count
                                'dr = dt.NewRow
                                'Dim strItem As String = Col.Item(intcnt).ToString
                                'Dim strSplit As String() = strItem.Split("~")
                                'dr("%") = CDec(strSplit(1).ToString)
                                'dr("Ass.Value") = Format(CDec(strSplit(0).ToString), "F")
                                'dr("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                                'dr("TaxID") = CInt(strSplit(2).ToString)
                                dr = dt.NewRow
                                Dim strItem As String = Col.Item(intcnt).ToString
                                Dim strSplit As String() = strItem.Split("~")
                                dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
                                dblAssValue = Format(Math.Round((CDec(strSplit(0).ToString)), 2), "F")
                                dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                dr("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString)) / 100), 2), "F")
                                dr("TaxID") = CInt(strSplit(2).ToString)
                                dr("PurchaseReceiptTaxID") = 0
                                dr("TaxTypeID") = ModuleEnum.GSTEnum.IGST
                                dr("TaxType") = ModuleEnum.GSTEnum.IGST.ToString
                                dr("ICURRENT_AMD") = "I"
                                dt.Rows.Add(dr)
                                dt.AcceptChanges()
                            Next
                        Else
                            For intcnt = 1 To Col.Count
                                'dr = dt.NewRow
                                'Dim strItem As String = Col.Item(intcnt).ToString
                                'Dim strSplit As String() = strItem.Split("~")
                                'dr("%") = CDec(strSplit(1).ToString)
                                'dr("Ass.Value") = Format(CDec(strSplit(0).ToString), "F")
                                'dr("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                                'dr("TaxID") = CInt(strSplit(2).ToString)
                                dr = dt.NewRow
                                Dim strItem As String = Col.Item(intcnt).ToString
                                Dim strSplit As String() = strItem.Split("~")
                                dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
                                dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")
                                dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                dr("Amount") = Format(Math.Round(((dblAssValue / 100) * CDec(strSplit(1).ToString)), 2), "F")
                                dr("TaxID") = CInt(strSplit(2).ToString)
                                dr("PurchaseReceiptTaxID") = 0
                                dr("TaxTypeID") = ModuleEnum.GSTEnum.IGST
                                dr("TaxType") = ModuleEnum.GSTEnum.IGST.ToString
                                dr("ICURRENT_AMD") = "I"
                                dt.Rows.Add(dr)
                                dt.AcceptChanges()
                            Next
                        End If
                        HttpContext.Current.Session("purRectax" & "_" & GID) = dt
                    Else
                        Dim dttype As New DataTable()
                        Dim drtype As DataRow
                        Dim Type As New DataColumn("Type")
                        dttype.Rows.Clear()
                        dttype.Columns.Add(Type)

                        drtype = dttype.NewRow
                        drtype("Type") = 2
                        dttype.Rows.Add(drtype)
                        drtype = dttype.NewRow
                        drtype("Type") = 3
                        dttype.Rows.Add(drtype)
                        drtype.AcceptChanges()


                        For intcnt = 0 To dtPurBill.Rows.Count - 1
                            If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
                                If Col.Contains(CStr(dtPurBill.Rows(intcnt)("TaxID"))) = False Then
                                    Col.Add(dtPurBill.Rows(intcnt)("Amount") & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID") & "~" & dtPurBill.Rows(intcnt)("Rate") & "~" & dtPurBill.Rows(intcnt)("Qty"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                Else
                                    Dim strItem As String = Col.Item(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                    Dim strSplit As String() = strItem.Split("~")
                                    decAmt = dtPurBill.Rows(intcnt)("Amount") + CDec(strSplit(0).ToString)
                                    Col.Remove(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                    Col.Add(decAmt & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID") & "~" & dtPurBill.Rows(intcnt)("Rate") & "~" & dtPurBill.Rows(intcnt)("Qty"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                End If
                            End If
                        Next
                        dt.Rows.Clear()

                        If chkExcTax.Checked = True Then
                            For intcnt = 1 To Col.Count
                                'dr = dt.NewRow
                                'Dim strItem As String = Col.Item(intcnt).ToString
                                'Dim strSplit As String() = strItem.Split("~")
                                'dr("%") = CDec(strSplit(1).ToString)
                                'dr("Ass.Value") = Format(CDec(strSplit(0).ToString), "F")
                                'dr("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                                'dr("TaxID") = CInt(strSplit(2).ToString)
                                For intcount = 0 To dttype.Rows.Count - 1
                                    dr = dt.NewRow
                                    Dim strItem As String = Col.Item(intcnt).ToString
                                    Dim strSplit As String() = strItem.Split("~")
                                    dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
                                    dblAssValue = Format(Math.Round((CDec(strSplit(0).ToString)), 2), "F")
                                    dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                    dr("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString)) / 100), 2), "F")
                                    dr("TaxID") = CInt(strSplit(2).ToString)
                                    dr("PurchaseReceiptTaxID") = 0
                                    dr("TaxTypeID") = dttype.Rows(intcount)("Type")
                                    If dttype.Rows(intcount)("Type") = 2 Then
                                        dr("TaxType") = "CGST"
                                    Else
                                        dr("TaxType") = "SGST"
                                    End If
                                    dr("ICURRENT_AMD") = "I"
                                    dt.Rows.Add(dr)
                                    dt.AcceptChanges()
                                Next
                            Next
                        Else


                            For intcnt = 1 To Col.Count
                                'dr = dt.NewRow
                                'Dim strItem As String = Col.Item(intcnt).ToString
                                'Dim strSplit As String() = strItem.Split("~")
                                'dr("%") = CDec(strSplit(1).ToString)
                                'dr("Ass.Value") = Format(CDec(strSplit(0).ToString), "F")
                                'dr("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                                'dr("TaxID") = CInt(strSplit(2).ToString)
                                'dr = dt.NewRow
                                Dim strItem As String = Col.Item(intcnt).ToString
                                Dim strSplit As String() = strItem.Split("~")
                                'dr("%") = Format(Math.Round(CDec(strSplit(1) / 2.ToString), 2), "F")
                                'dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")
                                'dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                'dr("Amount") = Format(Math.Round(((dblAssValue / 100) * CDec(strSplit(1) / 2.ToString)), 2), "F")
                                'dr("TaxID") = CInt(strSplit(2).ToString)
                                'dr("PurchaseReceiptTaxID") = 0
                                'dr("TaxTypeID") = 2
                                'dr("ICURRENT_AMD") = "I"
                                'dt.Rows.Add(dr)
                                'dt.AcceptChanges()
                                For intcount = 0 To dttype.Rows.Count - 1
                                    dr = dt.NewRow
                                    'Dim strItem1 As String = Col.Item(intcnt).ToString
                                    'Dim strSplit1 As String() = strItem.Split("~")
                                    dr("%") = Format(Math.Round(CDec(strSplit(1) / 2.ToString), 2), "F")
                                    dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")
                                    dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                    dr("Amount") = Format(Math.Round(((dblAssValue / 100) * CDec(strSplit(1) / 2.ToString)), 2), "F")
                                    dr("TaxID") = CInt(strSplit(2).ToString)
                                    dr("PurchaseReceiptTaxID") = 0
                                    dr("TaxTypeID") = dttype.Rows(intcount)("Type")
                                    If dttype.Rows(intcount)("Type") = 2 Then
                                        dr("TaxType") = "CGST"
                                    Else
                                        dr("TaxType") = "SGST"
                                    End If
                                    dr("ICURRENT_AMD") = "I"
                                    dt.Rows.Add(dr)
                                    dt.AcceptChanges()
                                Next
                            Next
                        End If
                        HttpContext.Current.Session("purRectax" & "_" & GID) = dt
                    End If
                Else
                    If chkvat.Checked = True Then

                        For intcnt = 0 To dtPurBill.Rows.Count - 1
                            If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
                                If Col.Contains(CStr(dtPurBill.Rows(intcnt)("TaxID"))) = False Then
                                    Col.Add(dtPurBill.Rows(intcnt)("Amount") & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID") & "~" & dtPurBill.Rows(intcnt)("Rate") & "~" & dtPurBill.Rows(intcnt)("Qty"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                Else
                                    Dim strItem As String = Col.Item(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                    Dim strSplit As String() = strItem.Split("~")
                                    decAmt = dtPurBill.Rows(intcnt)("Amount") + CDec(strSplit(0).ToString)
                                    Col.Remove(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                    Col.Add(decAmt & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID") & "~" & dtPurBill.Rows(intcnt)("Rate") & "~" & dtPurBill.Rows(intcnt)("Qty"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                End If
                            End If
                        Next
                        dt.Rows.Clear()

                        If chkExcTax.Checked = True Then
                            For intcnt = 1 To Col.Count
                                'dr = dt.NewRow
                                'Dim strItem As String = Col.Item(intcnt).ToString
                                'Dim strSplit As String() = strItem.Split("~")
                                'dr("%") = CDec(strSplit(1).ToString)
                                'dr("Ass.Value") = Format(CDec(strSplit(0).ToString), "F")
                                'dr("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                                'dr("TaxID") = CInt(strSplit(2).ToString)
                                dr = dt.NewRow
                                Dim strItem As String = Col.Item(intcnt).ToString
                                Dim strSplit As String() = strItem.Split("~")
                                dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
                                dblAssValue = Format(Math.Round((CDec(strSplit(0).ToString)), 2), "F")
                                dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                dr("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString)) / 100), 2), "F")
                                dr("TaxID") = CInt(strSplit(2).ToString)
                                dr("PurchaseReceiptTaxID") = 0
                                dr("TaxTypeID") = ModuleEnum.GSTEnum.IsVat
                                dr("TaxType") = ModuleEnum.GSTEnum.IsVat.ToString
                                dr("ICURRENT_AMD") = "I"
                                dt.Rows.Add(dr)
                                dt.AcceptChanges()
                            Next
                        Else
                            For intcnt = 1 To Col.Count
                                'dr = dt.NewRow
                                'Dim strItem As String = Col.Item(intcnt).ToString
                                'Dim strSplit As String() = strItem.Split("~")
                                'dr("%") = CDec(strSplit(1).ToString)
                                'dr("Ass.Value") = Format(CDec(strSplit(0).ToString), "F")
                                'dr("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                                'dr("TaxID") = CInt(strSplit(2).ToString)
                                dr = dt.NewRow
                                Dim strItem As String = Col.Item(intcnt).ToString
                                Dim strSplit As String() = strItem.Split("~")
                                dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
                                dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")
                                dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                dr("Amount") = Format(Math.Round(((dblAssValue / 100) * CDec(strSplit(1).ToString)), 2), "F")
                                dr("TaxID") = CInt(strSplit(2).ToString)
                                dr("PurchaseReceiptTaxID") = 0
                                dr("TaxTypeID") = ModuleEnum.GSTEnum.IsVat
                                dr("TaxType") = ModuleEnum.GSTEnum.IsVat.ToString
                                dr("ICURRENT_AMD") = "I"
                                dt.Rows.Add(dr)
                                dt.AcceptChanges()
                            Next
                        End If
                        HttpContext.Current.Session("purRectax" & "_" & GID) = dt
                    Else

                        If cbovat.SelectedValue <> "-1" Then

                            For intcnt = 0 To dtPurBill.Rows.Count - 1
                                If (Not IsDBNull(dtPurBill.Rows(intcnt)("Amount"))) Then
                                    decAmt = decAmt + dtPurBill.Rows(intcnt)("Amount")
                                End If
                            Next

                            dt.Rows.Clear()
                            dr = dt.NewRow
                            Dim ds As New DataSet
                            Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
                            ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")
                            dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                            If chkExcTax.Checked = True Then
                                dblAssValue = Format(Math.Round(decAmt, 2), "F")
                            Else
                                dblAssValue = Format(Math.Round(decAmt / (1 + (dr("%") / 100)), 2), "F")
                            End If

                            dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                            dr("Amount") = Format(Math.Round(((dblAssValue / 100) * dr("%")), 2), "F")
                            dr("TaxID") = cbovat.SelectedValue
                            dr("PurchaseReceiptTaxID") = 0
                            dr("TaxTypeID") = ModuleEnum.GSTEnum.NonVat
                            dr("TaxType") = ModuleEnum.GSTEnum.NonVat.ToString
                            dr("ICURRENT_AMD") = "I"
                            dt.Rows.Add(dr)
                            dt.AcceptChanges()
                            HttpContext.Current.Session("purRectax" & "_" & GID) = dt

                        End If
                    End If
                End If
            End If


            Dim DVFin As New DataView
            DVFin = dt.DefaultView
            DVFin.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U'"
            gvtax.DataSource = DVFin
            gvtax.DataBind()
            pnltax.Update()
            CalculateTotals()

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub


    'Sub LoadTaxGrid()
    '    Try
    '        Dim dtPurBill As DataTable = CType(HttpContext.Current.Session("SessPurReceipt"), DataTable)
    '        Dim chkvat As CheckBox = CType(ParentObj.Parent.FindControl("chkvat"), CheckBox)
    '        Dim cbovat As DropDownList = CType(ParentObj.Parent.FindControl("cboTax"), DropDownList)
    '        Dim gvtax As GridView = CType(ParentObj.Parent.FindControl("gvtax"), GridView)
    '        Dim pnltax As UpdatePanel = CType(ParentObj.Parent.FindControl("pnltax"), UpdatePanel)
    '        Dim hidpb As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidid"), HtmlInputHidden)

    '        Dim dblAssValue As Double = "0.00"

    '        Dim strCurrentMode As String = "ICURRENT_AMD='X'"

    '        Dim i As Int16
    '        If (dtPurBill.Rows.Count >= 1) Then
    '            Dim drDel() As DataRow
    '            drDel = dtPurBill.Select(strCurrentMode)
    '            If (drDel.Length >= 1) Then
    '                For i = 0 To drDel.Length - 1
    '                    Dim delIndex As Int16 = dtPurBill.Rows.IndexOf(drDel(i))
    '                    dtPurBill.Rows(delIndex).Delete()
    '                Next
    '            End If
    '        End If
    '        dtPurBill.AcceptChanges()


    '        Dim dt As New DataTable
    '        Dim dtSess As New DataTable
    '        Dim dr As DataRow
    '        Dim intcnt As Int16 = 0
    '        Dim decAmt As Decimal
    '        Dim Col As New Collection

    '        dt.Columns.Add("%", GetType(Decimal))
    '        dt.Columns.Add("Ass.Value", GetType(Decimal))
    '        dt.Columns.Add("Amount", GetType(Decimal))
    '        dt.Columns.Add("TaxID", GetType(Integer))
    '        dt.Columns.Add("PurchaseReceiptTaxID", GetType(Integer))
    '        dt.Columns.Add("ICURRENT_AMD", GetType(Char))


    '        If hidpb.Value <> "0" Then

    '            If chkvat.Checked = True Then

    '                Dim Dv() As Data.DataRow
    '                Dv = dtPurBill.Select("ICURRENT_AMD<>'D' ")
    '                'and ICURRENT_AMD<>'X'
    '                'Dv.RowFilter = "ICURRENT_AMD<>'D'"
    '                'Dv.RowFilter = "ICURRENT_AMD<>'X'"
    '                For intcnt = 0 To Dv.Length - 1
    '                    If Col.Contains(CStr(Dv(intcnt)("TaxID"))) = False Then
    '                        Col.Add(Dv(intcnt)("Amount") & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
    '                    Else
    '                        Dim strItem As String = Col.Item(CStr(Dv(intcnt)("TaxID")))
    '                        Dim strSplit As String() = strItem.Split("~")
    '                        decAmt = Dv(intcnt)("Amount") + CDec(strSplit(0).ToString)
    '                        Col.Remove(CStr(Dv(intcnt)("TaxID")))
    '                        Col.Add(decAmt & "~" & Dv(intcnt)("TaxPre") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
    '                    End If
    '                Next

    '                Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("purRectax"), DataTable)
    '                Dim intj As Integer

    '                For intj = 0 To dtPurBillTax.Rows.Count - 1
    '                    If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
    '                        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
    '                        dtPurBillTax.AcceptChanges()
    '                    Else
    '                        Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
    '                        Dim strSplit As String() = strItem.Split("~")
    '                        dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")

    '                        dtPurBillTax.Rows(intj)("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F") 'Format(CDec(strSplit(0).ToString), "F")
    '                        dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((dblAssValue / 100) * CDec(strSplit(1).ToString)), 2), "F")
    '                        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
    '                        dtPurBillTax.AcceptChanges()
    '                    End If

    '                Next

    '                For intcnt = 1 To Col.Count

    '                    Dim strItem As String = Col.Item(intcnt).ToString
    '                    Dim strSplit As String() = strItem.Split("~")
    '                    Dim DvTaxAdd() As Data.DataRow

    '                    DvTaxAdd = dtPurBillTax.Select("TaxID=" & CInt(strSplit(2).ToString))

    '                    If DvTaxAdd.Length = 0 Then
    '                        dr = dtPurBillTax.NewRow
    '                        dr("%") = CDec(strSplit(1).ToString)
    '                        'dr("Ass.Value") = Format(CDec(strSplit(0).ToString) - ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
    '                        dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")
    '                        dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
    '                        'dr("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
    '                        dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString), 2), "F")
    '                        dr("TaxID") = CInt(strSplit(2).ToString)
    '                        dr("PurchaseReceiptTaxID") = 0
    '                        dr("ICURRENT_AMD") = "I"
    '                        dtPurBillTax.Rows.Add(dr)
    '                        dtPurBillTax.AcceptChanges()
    '                    End If

    '                Next

    '                dt = dtPurBillTax
    '                HttpContext.Current.Session("purRectax") = dtPurBillTax


    '            Else

    '                If cbovat.SelectedValue <> "-1" Then

    '                    Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("purRectax"), DataTable)
    '                    Dim intj As Integer

    '                    For intj = 0 To dtPurBillTax.Rows.Count - 1
    '                        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
    '                        dtPurBillTax.AcceptChanges()
    '                    Next

    '                    Dim Dv() As Data.DataRow
    '                    Dv = dtPurBill.Select("ICURRENT_AMD<>'D'AND ICURRENT_AMD<>'X'")

    '                    For intcnt = 0 To Dv.Length - 1
    '                        decAmt = decAmt + Dv(intcnt)("Amount")
    '                    Next


    '                    dr = dtPurBillTax.NewRow
    '                    Dim ds As New DataSet
    '                    Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
    '                    ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

    '                    dr("%") = ds.Tables("Tax").Rows(0)("Tax")
    '                    dblAssValue = Format(Math.Round(decAmt / (1 + (dr("%") / 100)), 2), "F")
    '                    dr("Ass.Value") = dblAssValue
    '                    dr("Amount") = Format(Math.Round(((dblAssValue / 100) * dr("%")), 2), "F")
    '                    dr("TaxID") = cbovat.SelectedValue
    '                    dr("PurchaseReceiptTaxID") = 0
    '                    dr("ICURRENT_AMD") = "I"
    '                    dtPurBillTax.Rows.Add(dr)
    '                    dtPurBillTax.AcceptChanges()
    '                    HttpContext.Current.Session("purRectax") = dtPurBillTax
    '                    dt = dtPurBillTax

    '                End If
    '            End If

    '        Else

    '            If chkvat.Checked = True Then

    '                For intcnt = 0 To dtPurBill.Rows.Count - 1
    '                    If Col.Contains(CStr(dtPurBill.Rows(intcnt)("TaxID"))) = False Then
    '                        If (Not IsDBNull(dtPurBill.Rows(intcnt)("Amount"))) Then
    '                            Col.Add(dtPurBill.Rows(intcnt)("Amount") & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))

    '                        End If
    '                    Else
    '                        Dim strItem As String = Col.Item(CStr(dtPurBill.Rows(intcnt)("TaxID")))
    '                        Dim strSplit As String() = strItem.Split("~")
    '                        If (Not IsDBNull(dtPurBill.Rows(intcnt)("Amount"))) Then
    '                            decAmt = dtPurBill.Rows(intcnt)("Amount") + CDec(strSplit(0).ToString)
    '                        End If
    '                        Col.Remove(CStr(dtPurBill.Rows(intcnt)("TaxID")))
    '                        Col.Add(decAmt & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
    '                    End If
    '                Next

    '                dt.Rows.Clear()
    '                For intcnt = 1 To Col.Count
    '                    dr = dt.NewRow
    '                    Dim strItem As String = Col.Item(intcnt).ToString
    '                    Dim strSplit As String() = strItem.Split("~")
    '                    dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
    '                    dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")
    '                    dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
    '                    dr("Amount") = Format(Math.Round(((dblAssValue / 100) * CDec(strSplit(1).ToString)), 2), "F")
    '                    dr("TaxID") = CInt(strSplit(2).ToString)
    '                    dr("PurchaseReceiptTaxID") = 0
    '                    dr("ICURRENT_AMD") = "I"
    '                    dt.Rows.Add(dr)
    '                    dt.AcceptChanges()
    '                Next

    '                HttpContext.Current.Session("purRectax") = dt

    '            Else

    '                If cbovat.SelectedValue <> "-1" Then

    '                    For intcnt = 0 To dtPurBill.Rows.Count - 1
    '                        If (Not IsDBNull(dtPurBill.Rows(intcnt)("Amount"))) Then
    '                            decAmt = decAmt + dtPurBill.Rows(intcnt)("Amount")
    '                        End If
    '                    Next

    '                    dt.Rows.Clear()
    '                    dr = dt.NewRow
    '                    Dim ds As New DataSet
    '                    Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
    '                    ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

    '                    dr("%") = ds.Tables("Tax").Rows(0)("Tax")
    '                    dblAssValue = Format(Math.Round(decAmt / (1 + (dr("%") / 100)), 2), "F")
    '                    dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
    '                    dr("Amount") = Format(Math.Round(((dblAssValue / 100) * dr("%")), 2), "F")
    '                    dr("TaxID") = cbovat.SelectedValue
    '                    dr("PurchaseReceiptTaxID") = 0
    '                    dr("ICURRENT_AMD") = "I"
    '                    dt.Rows.Add(dr)
    '                    dt.AcceptChanges()
    '                    HttpContext.Current.Session("purRectax") = dt

    '                End If
    '            End If
    '        End If


    '        Dim DVFin As New DataView
    '        DVFin = dt.DefaultView
    '        DVFin.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U'"
    '        gvtax.DataSource = DVFin
    '        gvtax.DataBind()
    '        pnltax.Update()
    '        CalculateTotals()

    '        ''If hidpb.Value <> "0" Then

    '        ''    If chkvat.Checked = True Then

    '        ''        Dim Dv() As Data.DataRow
    '        ''        'Dv = dtPurBill.DefaultView

    '        ''        Dv = dtPurBill.Select("ICURRENT_AMD<>'D' and ICURRENT_AMD <>'X'")
    '        ''        For intcnt = 0 To Dv.Length - 1
    '        ''            If Col.Contains(CStr(Dv(intcnt)("TaxID"))) = False Then
    '        ''                Col.Add(Dv(intcnt)("Amount") & "~" & Dv(intcnt)("TaxPre") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
    '        ''            Else
    '        ''                Dim strItem As String = Col.Item(CStr(Dv(intcnt)("TaxID")))
    '        ''                Dim strSplit As String() = strItem.Split("~")
    '        ''                decAmt = Dv(intcnt)("Amount") + CDec(strSplit(0).ToString)
    '        ''                Col.Remove(CStr(Dv(intcnt)("TaxID")))
    '        ''                Col.Add(decAmt & "~" & Dv(intcnt)("TaxPre") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
    '        ''            End If
    '        ''        Next

    '        ''        Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("purRectax"), DataTable)
    '        ''        Dim intj As Integer

    '        ''        For intj = 0 To dtPurBillTax.Rows.Count - 1
    '        ''            If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
    '        ''                dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
    '        ''                dtPurBillTax.AcceptChanges()
    '        ''            Else
    '        ''                Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
    '        ''                Dim strSplit As String() = strItem.Split("~")
    '        ''                dtPurBillTax.Rows(intj)("Ass.Value") = CDec(strSplit(0).ToString)
    '        ''                dtPurBillTax.Rows(intj)("Amount") = Format((CDec(strSplit(0).ToString) + ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)) - dtPurBillTax.Rows(intj)("Ass.Value")), "F")
    '        ''                dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
    '        ''                dtPurBillTax.AcceptChanges()
    '        ''            End If

    '        ''        Next

    '        ''        For intcnt = 1 To Col.Count

    '        ''            Dim strItem As String = Col.Item(intcnt).ToString
    '        ''            Dim strSplit As String() = strItem.Split("~")
    '        ''            Dim DvTaxAdd() As Data.DataRow

    '        ''            'DvTaxAdd = dtPurBillTax.DefaultView

    '        ''            DvTaxAdd = dtPurBillTax.Select("TaxID=" & CInt(strSplit(2).ToString))

    '        ''            If DvTaxAdd.Length = 0 Then
    '        ''                dr = dtPurBillTax.NewRow
    '        ''                dr("%") = CDec(strSplit(1).ToString)
    '        ''                dr("Ass.Value") = CDec(strSplit(0).ToString)
    '        ''                dr("Amount") = Format((CDec(strSplit(0).ToString) + ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)) - dr("Ass.Value")), "F")
    '        ''                dr("TaxID") = CInt(strSplit(2).ToString)
    '        ''                dr("PurchaseReceiptTaxID") = 0
    '        ''                dr("ICURRENT_AMD") = "I"
    '        ''                dtPurBillTax.Rows.Add(dr)
    '        ''                dtPurBillTax.AcceptChanges()
    '        ''            End If

    '        ''        Next

    '        ''        dt = dtPurBillTax
    '        ''        HttpContext.Current.Session("purRectax") = dtPurBillTax


    '        ''    Else

    '        ''        If cbovat.SelectedValue <> "-1" Then

    '        ''            Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("purRectax"), DataTable)
    '        ''            Dim intj As Integer

    '        ''            For intj = 0 To dtPurBillTax.Rows.Count - 1
    '        ''                dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
    '        ''                dtPurBillTax.AcceptChanges()
    '        ''            Next

    '        ''            Dim Dv() As Data.DataRow
    '        ''            'Dv = dtPurBill.DefaultView

    '        ''            Dv = dtPurBill.Select("ICURRENT_AMD<>'D'")

    '        ''            For intcnt = 0 To Dv.Length - 1
    '        ''                decAmt = decAmt + Dv(intcnt)("Amount")
    '        ''            Next


    '        ''            dr = dtPurBillTax.NewRow
    '        ''            Dim ds As New DataSet
    '        ''            Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
    '        ''            ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

    '        ''            dr("%") = ds.Tables("Tax").Rows(0)("Tax")
    '        ''            dr("Ass.Value") = decAmt
    '        ''            dr("Amount") = Format((decAmt + ((decAmt / 100) * dr("%")) - dr("Ass.Value")), "F")
    '        ''            dr("TaxID") = cbovat.SelectedValue
    '        ''            dr("PurchaseReceiptTaxID") = 0
    '        ''            dr("ICURRENT_AMD") = "I"
    '        ''            dtPurBillTax.Rows.Add(dr)
    '        ''            dtPurBillTax.AcceptChanges()
    '        ''            HttpContext.Current.Session("purRectax") = dtPurBillTax
    '        ''            dt = dtPurBillTax

    '        ''        End If
    '        ''    End If

    '        ''Else

    '        ''    If chkvat.Checked = True Then

    '        ''        For intcnt = 0 To dtPurBill.Rows.Count - 1
    '        ''            If Col.Contains(CStr(dtPurBill.Rows(intcnt)("TaxID"))) = False Then
    '        ''                Col.Add(dtPurBill.Rows(intcnt)("Amount") & "~" & dtPurBill.Rows(intcnt)("TaxPre") & "~" & dtPurBill.Rows(intcnt)("TaxID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
    '        ''            Else
    '        ''                Dim strItem As String = Col.Item(CStr(dtPurBill.Rows(intcnt)("TaxID")))
    '        ''                Dim strSplit As String() = strItem.Split("~")
    '        ''                decAmt = dtPurBill.Rows(intcnt)("Amount") + CDec(strSplit(0).ToString)
    '        ''                Col.Remove(CStr(dtPurBill.Rows(intcnt)("TaxID")))
    '        ''                Col.Add(decAmt & "~" & dtPurBill.Rows(intcnt)("TaxPre") & "~" & dtPurBill.Rows(intcnt)("TaxID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
    '        ''            End If
    '        ''        Next

    '        ''        dt.Rows.Clear()
    '        ''        For intcnt = 1 To Col.Count
    '        ''            dr = dt.NewRow
    '        ''            Dim strItem As String = Col.Item(intcnt).ToString
    '        ''            Dim strSplit As String() = strItem.Split("~")
    '        ''            dr("%") = CDec(strSplit(1).ToString)
    '        ''            dr("Ass.Value") = CDec(strSplit(0).ToString)
    '        ''            dr("Amount") = Format(CDec(strSplit(0).ToString) + ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)) - dr("Ass.Value"), "F")
    '        ''            dr("TaxID") = CInt(strSplit(2).ToString)
    '        ''            dr("PurchaseReceiptTaxID") = 0
    '        ''            dr("ICURRENT_AMD") = "I"
    '        ''            dt.Rows.Add(dr)
    '        ''            dt.AcceptChanges()
    '        ''        Next

    '        ''        HttpContext.Current.Session("purRectax") = dt

    '        ''    Else

    '        ''        If cbovat.SelectedValue <> "-1" Then

    '        ''            For intcnt = 0 To dtPurBill.Rows.Count - 1
    '        ''                decAmt = decAmt + dtPurBill.Rows(intcnt)("Amount")
    '        ''            Next

    '        ''            dt.Rows.Clear()
    '        ''            dr = dt.NewRow
    '        ''            Dim ds As New DataSet
    '        ''            Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
    '        ''            ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

    '        ''            dr("%") = ds.Tables("Tax").Rows(0)("Tax")
    '        ''            dr("Ass.Value") = decAmt
    '        ''            dr("Amount") = Format((decAmt + ((decAmt / 100) * dr("%")) - dr("Ass.Value")), "F")
    '        ''            dr("TaxID") = cbovat.SelectedValue
    '        ''            dr("PurchaseReceiptTaxID") = 0
    '        ''            dr("ICURRENT_AMD") = "I"
    '        ''            dt.Rows.Add(dr)
    '        ''            dt.AcceptChanges()
    '        ''            HttpContext.Current.Session("purRectax") = dt

    '        ''        End If
    '        ''    End If
    '        ''End If


    '        ''Dim DVFin As New DataView
    '        ''DVFin = dt.DefaultView
    '        ''DVFin.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U'"
    '        ''gvtax.DataSource = DVFin
    '        ''gvtax.DataBind()
    '        ''pnltax.Update()
    '        ''CalculateTotals()
    '    Catch ex As Exception
    '        lblerrmsg.Text = ex.Message
    '    End Try
    'End Sub

    Public Sub CalculateTotals()
        Try
            Dim dbltotothamt As Double, totalamt As Double, totaltaxamt As Double, j As Integer
            Dim dblTaxabletotothamt As Double
            Dim dblnonTaxabletotothamt As Double
            Dim Dvaq() As DataRow
            Dim DvaqAssval() As DataRow
            Dim DvItemGrid() As DataRow
            Dim DvaqOther() As DataRow
            Dim chkExcTax As CheckBox = CType(ParentObj.Parent.FindControl("chkExcTax"), CheckBox)
            Dim dbltotalAmt As Double
            Dim cboGSTScheme As DropDownList = CType(ParentObj.Parent.FindControl("cboGSTScheme"), DropDownList)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            'If Not HttpContext.Current.Session("SessPurReceipt") Is Nothing Then
            '    Dim dt As DataTable
            '    dt = CType(HttpContext.Current.Session("SessPurReceipt"), DataTable)
            '    If Not dt Is Nothing Then
            '        If dt.Rows.Count > 0 Then
            '            DvItemGrid = dbac.fn_UpdateDetail_Dt_DX(dt) 'dt.DefaultView
            '            'Dvaq.RowFilter = "ICURRENT_AMD<>'D'" ' AND ICURRENT_AMD<>'X'"
            '            For j = 0 To DvItemGrid.Length - 1
            '                If Not IsDBNull(DvItemGrid(j)("Amount")) Then
            '                    totalamt += DvItemGrid(j)("Amount")
            '                End If
            '            Next
            '        End If
            '    End If
            'End If

            'Dim dttax As DataTable = CType(HttpContext.Current.Session("purRectax"), System.Data.DataTable)

            'If Not HttpContext.Current.Session("purRectax") Is Nothing Then
            '    Dvaq = dbac.fn_UpdateDetail_Dt_DX(dttax)

            '    'Dvaq.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U' OR ICURRENT_AMD='N'"
            '    For j = 0 To Dvaq.Length - 1
            '        totaltaxamt += Dvaq(j)("Amount") '(Dvaq(j)("Ass.Value") / 100) * Dvaq(j)("%")
            '        If Dvaq(j)("TaxTypeID") <> 3 Then
            '            totalamt += Dvaq(j)("Ass.Value")
            '        End If
            '    Next
            'End If
            If cboGSTScheme.SelectedValue = 2 Or cboGSTScheme.SelectedValue = 3 Or cboGSTScheme.SelectedValue = 4 Then
                If Not HttpContext.Current.Session("SessPurReceipt" & "_" & GID) Is Nothing Then
                    Dim dt As DataTable
                    dt = CType(HttpContext.Current.Session("SessPurReceipt" & "_" & GID), DataTable)
                    If Not dt Is Nothing Then
                        If dt.Rows.Count > 0 Then
                            DvItemGrid = dbac.fn_UpdateDetail_Dt_DX(dt) 'dt.DefaultView
                            'Dvaq.RowFilter = "ICURRENT_AMD<>'D'" ' AND ICURRENT_AMD<>'X'"
                            For j = 0 To DvItemGrid.Length - 1
                                If Not IsDBNull(DvItemGrid(j)("Amount")) Then
                                    totalamt += DvItemGrid(j)("Amount")
                                End If
                            Next
                        End If
                    End If
                End If
            Else
                Dim dttax As DataTable = CType(HttpContext.Current.Session("purRectax" & "_" & GID), System.Data.DataTable)

                If Not HttpContext.Current.Session("purRectax" & "_" & GID) Is Nothing Then
                    Dvaq = dbac.fn_UpdateDetail_Dt_DX(dttax)

                    'Dvaq.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U' OR ICURRENT_AMD='N'"
                    For j = 0 To Dvaq.Length - 1
                        totaltaxamt += Dvaq(j)("Amount") '(Dvaq(j)("Ass.Value") / 100) * Dvaq(j)("%")
                        If Dvaq(j)("TaxTypeID") <> 3 Then
                            totalamt += Dvaq(j)("Ass.Value")
                        End If
                    Next
                End If
            End If


            Dim dtother As System.Data.DataTable

            dtother = CType(HttpContext.Current.Session("PurRep_OthCharge" & "_" & GID), System.Data.DataTable)

            Dim intj As Integer
            If (Not HttpContext.Current.Session("PurRep_OthCharge" & "_" & GID) Is Nothing) Then
                DvaqOther = dbac.fn_UpdateDetail_Dt_DX(dtother)
                For intj = 0 To DvaqOther.Length - 1
                    If Not IsDBNull(DvaqOther(intj)("OtherAmount")) Then
                        If CDbl(DvaqOther(intj)("TaxPercent")) <> "0" Or CDbl(DvaqOther(intj)("TaxPercent")) <> "0.00" Then
                            dblTaxabletotothamt += CDbl(DvaqOther(intj)("OtherAmount"))
                        Else
                            dblnonTaxabletotothamt += CDbl(DvaqOther(intj)("OtherAmount"))
                        End If
                    End If
                Next
            End If
            'If (Not HttpContext.Current.Session("PurRep_OthCharge") Is Nothing) Then
            '    DvaqOther = dbac.fn_UpdateDetail_Dt_DX(dtother)
            '    For intj = 0 To DvaqOther.Length - 1
            '        If Not IsDBNull(DvaqOther(intj)("OtherAmount")) Then
            '            dbltotothamt += CDbl(DvaqOther(intj)("OtherAmount"))
            '        End If
            '    Next
            'End If




            Dim pnlGridTotal As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlGridTotal"), UpdatePanel)
            Dim gvtotal As GridView = CType(ParentObj.Parent.FindControl("gvtotal"), GridView)
            Dim chkvat As CheckBox = CType(ParentObj.Parent.FindControl("chkvat"), CheckBox)
            Dim chkGST As CheckBox = CType(ParentObj.Parent.FindControl("chkGST"), CheckBox)

            Dim dttot As New DataTable()
            Dim drtot As DataRow
            Dim Description As New DataColumn("Description")
            Dim Amount As New DataColumn("Amount")

            dttot.Columns.Add(Description)
            dttot.Columns.Add(Amount)

            drtot = dttot.NewRow
            drtot("Description") = "Total Amount"
            'drtot("Amount") = Format(totalamt, "F")
            'If chkExcTax.Checked = True Then
            '    drtot("Amount") = Format(totalamt, "F")
            '    dbltotalAmt = Format(totalamt, "F")
            'Else

            If cboGSTScheme.SelectedValue = 2 Or cboGSTScheme.SelectedValue = 3 Or cboGSTScheme.SelectedValue = 4 Then
                drtot("Amount") = Format(totalamt, "F")
                dbltotalAmt = Format(totalamt, "F")
            Else
                drtot("Amount") = Format(totalamt - dblTaxabletotothamt, "F")
                dbltotalAmt = Format(totalamt - dblTaxabletotothamt, "F")
            End If

            'drtot("Amount") = Format(Math.Round(CDec((CDec(totalamt) - CDec(dblTaxabletotothamt))), 2), "F")
            'dbltotalAmt = Format(Math.Round(CDec((CDec(totalamt) - CDec(dblTaxabletotothamt))), 2), "F")
            'End If
            dttot.Rows.Add(drtot)
            'drtot = dttot.NewRow
            'drtot("Description") = "Total Tax Amount"
            'drtot("Amount") = Format(totaltaxamt, "F")
            'dttot.Rows.Add(drtot)

            drtot = dttot.NewRow
            drtot("Description") = "Total Taxable Other Amount"
            drtot("Amount") = Format(dblTaxabletotothamt, "F")
            dttot.Rows.Add(drtot)

            drtot = dttot.NewRow
            'If chkGST.Checked = True Then
            '    drtot("Description") = "GST"
            'ElseIf chkvat.Checked = True Then
            '    drtot("Description") = "VAT"
            'Else
            '    drtot("Description") = "CST"
            'End If
            drtot("Description") = "Total Tax Amount"
            drtot("Amount") = Format(totaltaxamt, "F")
            dttot.Rows.Add(drtot)

            drtot = dttot.NewRow
            drtot("Description") = "Total NonTaxable Other Amount"
            drtot("Amount") = Format(dblnonTaxabletotothamt, "F")
            dttot.Rows.Add(drtot)

            'Dim dbltamt As Double = 0
            'dbltamt = Math.Round(dbltotothamt, 2) + Math.Round(totaltaxamt, 2) + Math.Round(totalamt, 2)
            'drtot = dttot.NewRow
            'drtot("Description") = "Sub Total Amount"
            'drtot("Amount") = Format(dbltamt, "F")
            'dttot.Rows.Add(drtot)
            'Dim tot As Decimal = Format(dbltamt, "F")
            'drtot = dttot.NewRow
            'drtot("Description") = "Round Off"
            'Dim strTot As String = CStr(tot)
            'Dim strTotSplit() As String = strTot.Split(".")
            'If strTotSplit.Length > 1 Then
            '    If CDbl(strTotSplit(1)) > 50 Then
            '        drtot("Amount") = Format(Math.Ceiling(tot) - (tot), "F")
            '    Else
            '        drtot("Amount") = Format(Math.Floor(tot) - (tot), "F")
            '    End If
            'Else
            '    drtot("Amount") = 0
            'End If
            'dttot.Rows.Add(drtot)

            drtot = dttot.NewRow
            drtot("Description") = "Grand Total Amount"
            drtot("Amount") = Format(dblnonTaxabletotothamt + dblTaxabletotothamt + totaltaxamt + dbltotalAmt, "F")
            'If strTotSplit.Length > 1 Then
            '    If CDbl(strTotSplit(1)) > 50 Then
            '        drtot("Amount") = Format(Math.Ceiling(tot), "F")
            '    Else
            '        drtot("Amount") = Format(Math.Floor(tot), "F")
            '    End If
            'Else
            '    drtot("Amount") = Format(tot, "F")
            'End If
            dttot.Rows.Add(drtot)
            dttot.AcceptChanges()

            gvtotal.DataSource = dttot
            gvtotal.DataBind()

            pnlGridTotal.Update()

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub AfterColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate

    End Sub



    Public Sub AfterRowAdd(ByVal intRowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowAdd

        Dim cboAgainst As DropDownList = CType(Me.ParentObj.FindControl("cboAgainst"), DropDownList)
        If cboAgainst.SelectedItem.Value = "1" Then
            objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        Else
            objGridGen.sb_FocusDDL("txt_PONo", ParentObj, usrctrlSecondLevel)
        End If
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        'objGridGen.sbSelectMaxUomTransScale("SessPurReceipt", usrctrThirdLevel)
        objGridGen.sbSelectMaxUomScale("SessPurReceipt" & "_" & GID, usrctrThirdLevel)
        objGridGen.sbSelectMaxBaseUomScale("SessPurReceipt" & "_" & GID, usrctrThirdLevel)
        LoadTaxGrid()
        CalculateTotals()
        HideCol()
    End Sub

    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        '  objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        'objGridGen.sbSelectMaxUomTransScale("SessPurReceipt", usrctrThirdLevel)
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        objGridGen.sbSelectMaxUomScale("SessPurReceipt" & "_" & GID, usrctrThirdLevel)
        objGridGen.sbSelectMaxBaseUomScale("SessPurReceipt" & "_" & GID, usrctrThirdLevel)
        Dim cboAgainst As DropDownList = CType(Me.ParentObj.FindControl("cboAgainst"), DropDownList)

        If cboAgainst.SelectedItem.Value = "1" Then
            objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        Else
            objGridGen.sb_FocusDDL("txt_PONo", ParentObj, usrctrlSecondLevel)
        End If
        LoadTaxGrid()
        CalculateTotals()
        HideCol()
    End Sub

    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit
        Try
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_uomid As HiddenField = CType(headerRow.FindControl("txt_uomid"), HiddenField)
            Dim txt_Baseuomid As HiddenField = CType(headerRow.FindControl("txt_Baseuomid"), HiddenField)
            Dim hidreateoverride As HiddenField = CType(ParentObj.Parent.FindControl("hidreateoverride"), HiddenField)
            Dim txtBaseQty As TextBox = CType(headerRow.FindControl("txt_BaseQty"), TextBox)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim inti As Integer
            If hidreateoverride.Value = "0" Then
                objGridGen.sb_FocusTxt("txt_Qty", ParentObj, usrctrlSecondLevel)
            Else
                objGridGen.sb_FocusTxt("txt_Rate", ParentObj, usrctrlSecondLevel)
            End If
            HideCol()
            'Dim hidid As String = HttpContext.Current.Request.QueryString("ID")
            'If (hidid <> "0" And hidid <> Nothing) Then
            '    If (HttpContext.Current.Session("purreceipttflag") <> Nothing) Then

            '        headerRow.Cells(headerRow.Cells.Count - 14).Enabled = False
            '        GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 14).Enabled = False

            '        For inti = 0 To GVIdeaGrid.Rows.Count - 1
            '            GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 14).Enabled = False
            '            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 14).Enabled = False
            '        Next
            '    End If
            'End If
            headerRow.Cells(headerRow.Cells.Count - 29).Enabled = False
            If txt_uomid.Value = txt_Baseuomid.Value Then
                txtBaseQty.Enabled = False
                'headerRow.Cells(headerRow.Cells.Count - 14).Enabled = False
                'GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 14).Enabled = False
                'For inti = 0 To GVIdeaGrid.Rows.Count - 1
                '    headerRow.Cells(headerRow.Cells.Count - 14).Enabled = False
                '    GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 14).Enabled = False
                'Next
            Else
                txtBaseQty.Enabled = True
                'headerRow.Cells(headerRow.Cells.Count - 14).Enabled = True
                'GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 14).Enabled = True
                'For inti = 0 To GVIdeaGrid.Rows.Count - 1
                '    headerRow.Cells(headerRow.Cells.Count - 14).Enabled = True
                '    GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 14).Enabled = True
                'Next
            End If

            Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)

            If txt_SerialNoType.Value <> 0 Then
                sb_SerialAfterRowEdit(intRow)
            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate

        '   objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        'objGridGen.sbSelectMaxUomTransScale("SessPurReceipt", usrctrThirdLevel)
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        objGridGen.sbSelectMaxUomScale("SessPurReceipt" & "_" & GID, usrctrThirdLevel)
        objGridGen.sbSelectMaxBaseUomScale("SessPurReceipt" & "_" & GID, usrctrThirdLevel)
        Dim cboAgainst As DropDownList = CType(Me.ParentObj.FindControl("cboAgainst"), DropDownList)

        If cboAgainst.SelectedItem.Value = "1" Then
            objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        Else
            objGridGen.sb_FocusDDL("txt_PONo", ParentObj, usrctrlSecondLevel)
        End If
        LoadTaxGrid()
        CalculateTotals()
        HideCol()
    End Sub

    Public Sub BeforeColumnEdit(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit

    End Sub

    Public Sub BeforeColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate

    End Sub

    Public Sub BeforeRowDelete(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Try
            Dim intIndex As Integer

            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg1 As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim lbex As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim dtDC As DataTable = CType(HttpContext.Current.Session("SessPurReceipt" & "_" & GID), DataTable)
            Dim cbostock As DropDownList = CType(ParentObj.Parent.FindControl("cboStockPoint"), DropDownList)
            Dim hiddate As HtmlInputHidden = CType(ParentObj.Parent.FindControl("HidDate"), HtmlInputHidden)

            Dim txtUOMScale As HiddenField = CType(headerRow.FindControl("txt_UOMScale"), HiddenField)

            'VoucherType - DropDown
            Dim cboVoucherType As DropDownList = CType(Me.ParentObj.FindControl("cboPurchaseType"), DropDownList)
            Dim pnlE1SalGrid As UpdatePanel = CType(Me.ParentObj.FindControl("pnlE1SalGrid"), UpdatePanel)
            Dim gvwE1Sales As GridView = CType(Me.ParentObj.FindControl("gvwE1Sales"), GridView)
            Dim dtE1Sale As DataTable
            Dim strDeleteDetailID As String = CType(HttpContext.Current.Session("SessE1SalDetailID" & "_" & GID), String)
            If Not IsDBNull(dtDC.Rows(intRow)("AllowDeletion")) Then
                If dtDC.Rows(intRow)("AllowDeletion") = 0 Then
                    Cancel = True


                    If CInt(dtDC.Rows(intRow)("SerialNoType")) <> 0 Then
                        sb_SerialBeforeRowDelete(intRow)
                    End If


                    'E1 Sales Nathan - 24-Dec-2009
                    If cboVoucherType.SelectedValue = 2 Then
                        dtE1Sale = CType(HttpContext.Current.Session("E1Sales" & "_" & GID), DataTable)
                        If dtE1Sale.Rows(intRow)("PurchaseReceiptDetailID") <> "0" Then
                            If strDeleteDetailID = "" Then
                                strDeleteDetailID = dtE1Sale.Rows(intRow)("PurchaseReceiptDetailID")
                            Else
                                strDeleteDetailID = strDeleteDetailID & ", " & dtE1Sale.Rows(intRow)("PurchaseReceiptDetailID")
                            End If
                            dtE1Sale.Rows(intRow).Delete()
                            dtE1Sale.AcceptChanges()
                        Else
                            dtE1Sale.Rows(intRow).Delete()
                            dtE1Sale.AcceptChanges()
                        End If
                        HttpContext.Current.Session("SessE1SalDetailID" & "_" & GID) = strDeleteDetailID
                        HttpContext.Current.Session("E1Sales" & "_" & GID) = dtE1Sale
                        objGridGen.sbSelectMaxUomScale("E1Sales" & "_" & GID, usrctrThirdLevel)
                        Dim hidMaxUomScale As HiddenField = CType(usrctrl.FindControl("hidMaxUomScale"), HiddenField)
                        Dim strTotalQty As Double = "0"
                        Dim strTotalAmount As Double = "0"
                        For intIndex = 0 To dtE1Sale.Rows.Count - 1
                            strTotalQty = strTotalQty + CDbl(dtE1Sale.Rows(intIndex)("Qty"))
                            strTotalAmount = strTotalAmount + CDbl(dtE1Sale.Rows(intIndex)("Amount"))
                            dtE1Sale.Rows(intIndex)("Qty") = FormatNumber(CDbl(dtE1Sale.Rows(intIndex)("Qty")), hidMaxUomScale.Value)
                        Next
                        HttpContext.Current.Session("E1Sales" & "_" & GID) = dtE1Sale
                        gvwE1Sales.DataSource = dtE1Sale

                        If dtE1Sale.Rows.Count = 0 Then
                            gvwE1Sales.FooterRow.Visible = False
                        Else
                            gvwE1Sales.FooterRow.Visible = True
                            gvwE1Sales.Columns(1).FooterText = "Total"
                            gvwE1Sales.Columns(5).FooterText = FormatNumber(strTotalQty, hidMaxUomScale.Value)
                            gvwE1Sales.Columns(6).FooterText = Format(strTotalAmount, "F")
                        End If
                        gvwE1Sales.DataBind()

                        For intIndex = 0 To dtE1Sale.Rows.Count - 1
                            Dim txtRate As TextBox = CType(gvwE1Sales.Rows(intIndex).FindControl("txtRate"), TextBox)
                            txtRate.Text = Format(CDbl(dtE1Sale.Rows(intIndex)("Rate")), "F")
                        Next
                        pnlE1SalGrid.Update()
                    End If
                    'E1 Sales Nathan - 24-Dec-2009
                Else
                    Cancel = False
                    Dim inti As Int16
                    For inti = 0 To dtDC.Rows.Count - 1
                        If dtDC.Rows(intRow)("AllowDeletion") = 1 Then
                            lbex.Text = dtDC.Rows(intRow)("PartNumber") & " :  " & "cannot be removed, already referred " ' in Purchase Return"
                        End If
                    Next
                    'lbex.Text = "This Item is already referred"
                End If
            End If
            LoadTaxGrid()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub



    Public Sub BeforeRowUpdate(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate
        Dim intIndex As Integer
        Dim usrctrl As New UserControl
        usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        Dim usrctrl1 As New UserControl
        usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
        Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

        'E1 Sales Nathan - 24-Dec-2009
        'VoucherType - DropDown 
        Dim txtQty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
        Dim txtPurRate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
        Dim txtUOMScale As HiddenField = CType(headerRow.FindControl("txt_UOMScale"), HiddenField)
        Dim cboVoucherType As DropDownList = CType(Me.ParentObj.FindControl("cboPurchaseType"), DropDownList)
        Dim pnlE1SalGrid As UpdatePanel = CType(Me.ParentObj.FindControl("pnlE1SalGrid"), UpdatePanel)
        Dim gvwE1Sales As GridView = CType(Me.ParentObj.FindControl("gvwE1Sales"), GridView)
        Dim dtE1Sale As DataTable
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)

        Dim GID As String = hidGID.Value
        If cboVoucherType.SelectedValue = 2 Then
            dtE1Sale = CType(HttpContext.Current.Session("E1Sales" & "_" & GID), DataTable)
            dtE1Sale.Rows(intRow)("Qty") = CDbl(txtQty.Text)
            dtE1Sale.Rows(intRow)("CostPrice") = Format(CDbl(txtPurRate.Text), "F")
            dtE1Sale.Rows(intRow)("Amount") = Format(CDbl(txtQty.Text) * CDbl(dtE1Sale.Rows(intRow)("Rate")), "F")
            dtE1Sale.Rows(intRow)("ICURRENT_AMD") = "U"
            dtE1Sale.AcceptChanges()

            HttpContext.Current.Session("E1Sales" & "_" & GID) = dtE1Sale

            objGridGen.sbSelectMaxUomScale("E1Sales", usrctrThirdLevel)
            Dim hidMaxUomScale As HiddenField = CType(usrctrl.FindControl("hidMaxUomScale"), HiddenField)
            Dim strTotalQty As Double = "0"
            Dim strTotalAmount As Double = "0"
            For intIndex = 0 To dtE1Sale.Rows.Count - 1
                strTotalQty = strTotalQty + CDbl(dtE1Sale.Rows(intIndex)("Qty"))
                strTotalAmount = strTotalAmount + CDbl(dtE1Sale.Rows(intIndex)("Amount"))
                dtE1Sale.Rows(intIndex)("Qty") = FormatNumber(CDbl(dtE1Sale.Rows(intIndex)("Qty")), hidMaxUomScale.Value)
            Next
            HttpContext.Current.Session("E1Sales" & "_" & GID) = dtE1Sale
            gvwE1Sales.DataSource = dtE1Sale

            If dtE1Sale.Rows.Count = 0 Then
                gvwE1Sales.FooterRow.Visible = False
            Else
                gvwE1Sales.FooterRow.Visible = True
                gvwE1Sales.Columns(1).FooterText = "Total"
                gvwE1Sales.Columns(5).FooterText = FormatNumber(strTotalQty, hidMaxUomScale.Value)
                gvwE1Sales.Columns(6).FooterText = Format(strTotalAmount, "F")
            End If

            gvwE1Sales.DataBind()
            For intIndex = 0 To dtE1Sale.Rows.Count - 1
                Dim txtRate As TextBox = CType(gvwE1Sales.Rows(intIndex).FindControl("txtRate"), TextBox)
                txtRate.Text = Format(CDbl(dtE1Sale.Rows(intIndex)("Rate")), "F")
            Next
            pnlE1SalGrid.Update()
        End If
        'E1 Sales Nathan - 24-Dec-2009
        LoadTaxGrid()

        Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
        If txt_SerialNoType.Value <> 0 Then
            sb_SerialBeforeRowUpdate(intRow)
        End If


    End Sub

    Public Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear
        sb_SerialControlClear()
        Dim cboAgainst As DropDownList = CType(Me.ParentObj.FindControl("cboAgainst"), DropDownList)
        If cboAgainst.SelectedItem.Value = "1" Then
            objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        Else
            objGridGen.sb_FocusDDL("txt_PONo", ParentObj, usrctrlSecondLevel)
        End If
    End Sub

    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        Return "SessPurReceipt" & "_" & GID
    End Function

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj

        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)

    End Sub
    Public Sub GridFill() Implements ITIdeaGRIDEvents.GridFill
        Dim cboAgainst As DropDownList = CType(Me.ParentObj.FindControl("cboAgainst"), DropDownList)
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        sb_hidcoll(GVIdeaGrid, cboAgainst)
        LoadTaxGrid()
        HideCol()
        CalculateTotals()
        If cboAgainst.SelectedItem.Value = "1" Then
            objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        Else
            objGridGen.sb_FocusDDL("txt_PONo", ParentObj, usrctrlSecondLevel)
        End If
        'objGridGen.sbSelectMaxUomTransScale("SessPurReceipt", usrctrThirdLevel)
        objGridGen.sbSelectMaxUomScale("SessPurReceipt" & "_" & GID, usrctrThirdLevel)
        objGridGen.sbSelectMaxBaseUomScale("SessPurReceipt" & "_" & GID, usrctrThirdLevel)
    End Sub

    Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown
        loadDropdown()
    End Sub

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol
        Dim inti As Integer
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

        Dim Chk_Status As CheckBox = CType(Me.ParentObj.FindControl("chkVat"), CheckBox)
        Dim Chk_GST As CheckBox = CType(Me.ParentObj.FindControl("chkGST"), CheckBox)
        Dim cboVoucherType As DropDownList = CType(Me.ParentObj.FindControl("cboPurchaseType"), DropDownList)
        Dim btn_PO As Button = CType(headerRow.FindControl("btn_itemPNo"), Button)
        Dim btn_Item As Button = CType(headerRow.FindControl("btn_item"), Button)
        Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
        Dim btnGridClear As Button = CType(usrctrlSecondLevel.FindControl("btnClear"), Button)
        Dim hidUomConversion As HiddenField = CType(Me.ParentObj.FindControl("hidUomConversion"), HiddenField)
        Dim cboAgainst As DropDownList = CType(Me.ParentObj.FindControl("cboAgainst"), DropDownList)

        If Chk_Status.Checked = False And Chk_GST.Checked = False Then

            'headerRow.Cells(headerRow.Cells.Count - 16).Style.Add("display", "none")
            headerRow.Cells(headerRow.Cells.Count - 16).Enabled = False
            'GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 16).Style.Add("display", "none")
            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 16).Enabled = False
            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                'GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 16).Style.Add("display", "none")
                GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 16).Enabled = False
            Next
        Else
            'headerRow.Cells(headerRow.Cells.Count - 16).Style.Add("display", "table-cell")
            headerRow.Cells(headerRow.Cells.Count - 16).Enabled = True
            'GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 16).Style.Add("display", "table-cell")
            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 16).Enabled = True
            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                'GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 16).Style.Add("display", "table-cell")
                GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 16).Enabled = True
            Next
        End If

        'If Chk_GST.Checked = True Then
        '    For inti = 0 To GVIdeaGrid.Rows.Count - 1
        '        GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 12).Enabled = False
        '    Next
        'Else
        '    For inti = 0 To GVIdeaGrid.Rows.Count - 1
        '        GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 12).Enabled = True
        '    Next
        'End If

        If hidUomConversion.Value = "0" Then
            'headerRow.Cells(headerRow.Cells.Count - 17).Style.Add("display", "none")
            'GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 17).Style.Add("display", "none")
            'headerRow.Cells(headerRow.Cells.Count - 18).Style.Add("display", "none")
            'GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 18).Style.Add("display", "none")
            'headerRow.Cells(headerRow.Cells.Count - 21).Style.Add("display", "none")
            'GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 21).Style.Add("display", "none")


            headerRow.Cells(headerRow.Cells.Count - 17).Enabled = False
            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 17).Enabled = False
            headerRow.Cells(headerRow.Cells.Count - 18).Enabled = False
            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 18).Enabled = False
            headerRow.Cells(headerRow.Cells.Count - 21).Enabled = False
            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 21).Enabled = False


            headerRow.Cells(headerRow.Cells.Count - 30).Enabled = False
            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 30).Enabled = False

            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                'GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 17).Style.Add("display", "none")
                'GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 18).Style.Add("display", "none")
                'GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 21).Style.Add("display", "none")

                GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 17).Enabled = False
                GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 18).Enabled = False
                GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 21).Enabled = False

                GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 30).Enabled = False
            Next
        Else
            'headerRow.Cells(headerRow.Cells.Count - 17).Style.Add("display", "table-cell")
            'GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 17).Style.Add("display", "table-cell")
            'headerRow.Cells(headerRow.Cells.Count - 18).Style.Add("display", "table-cell")
            'GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 18).Style.Add("display", "table-cell")
            'headerRow.Cells(headerRow.Cells.Count - 21).Style.Add("display", "table-cell")
            'GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 21).Style.Add("display", "table-cell")


            headerRow.Cells(headerRow.Cells.Count - 17).Enabled = True
            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 17).Enabled = True
            headerRow.Cells(headerRow.Cells.Count - 18).Enabled = True
            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 18).Enabled = True
            headerRow.Cells(headerRow.Cells.Count - 21).Enabled = True
            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 21).Enabled = True


            headerRow.Cells(headerRow.Cells.Count - 30).Enabled = True
            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 30).Enabled = True
            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                'GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 17).Style.Add("display", "table-cell")
                'GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 18).Style.Add("display", "table-cell")
                'GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 21).Style.Add("display", "table-cell")


                GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 17).Enabled = True
                GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 18).Enabled = True
                GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 21).Enabled = True

                GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 30).Enabled = True
            Next
        End If

        If cboAgainst.SelectedItem.Value = 2 Then
            headerRow.Cells(headerRow.Cells.Count - 30).Enabled = False
            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 30).Enabled = False

            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                headerRow.Cells(headerRow.Cells.Count - 30).Enabled = False
                GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 30).Enabled = False
            Next
        End If

    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub

    Public Sub fnNegativeStock_WithOLSOPendingQty(ByVal strAsOnDate As String, ByVal strVoucherID As String)
        Dim strParams As String
        Dim strErrMsg As String = ""

        Dim dt As DataTable
        Dim dsStock As DataSet

        Dim arData As New ArrayList
        Dim arSQL As New ArrayList
        Dim arTblNm As New ArrayList
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        dt = CType(HttpContext.Current.Session("SessPurReceipt" & "_" & GID), DataTable)

        If dt.Rows.Count > 0 Then
            For intI As Integer = 0 To dt.Rows.Count - 1
                strParams = dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strAsOnDate, 1)
                strParams &= dbac.fn_concat("FYear ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                strParams &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dt.Rows(intI)("ItemID"), 1)
                strParams &= dbac.fn_concat("IsBook", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1) 'IsBook = 1 -->Not To consider Re OrderLevel
                strParams &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                strParams &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.PURCHASERECEIPT, 0)

                arData.Add(strParams)
                arSQL.Add("SP_OL_00002_S_CheckStockAvail")
                arTblNm.Add("Stock" & CStr(intI))
            Next
            dsStock = dbac.fn_sp_DataSetTblNm(arSQL, arData, arTblNm)
            If Not dsStock Is Nothing Then
                For intLoop As Integer = 0 To dt.Rows.Count - 1
                    If dsStock.Tables("Stock" & CStr(intLoop)).Rows.Count > 0 Then
                        If CDbl(dsStock.Tables("Stock" & CStr(intLoop)).Rows(0)("Stock")) < 0 Then
                            dt.Rows(intLoop)("AllowDeletion") = 1
                        End If
                    End If
                Next
                dt.AcceptChanges()
            End If
        End If
    End Sub
    REM SerialNo Handle  --- Start
    Public Sub sb_SerialAfterGridLoad()
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)
        Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
        Dim dtSerialNO As DataTable = CType(HttpContext.Current.Session("DT_PurReceiptSNoSummary" & "_" & GID), DataTable)
        grdSNOSummary.DataSource = dtSerialNO
        grdSNOSummary.DataBind()
        upnlSNOSummary.Update()

    End Sub

    Public Sub sb_SerialAfterRowEdit(ByVal intRow As Short)
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim HidSerialType As HiddenField = CType(ParentObj.Parent.FindControl("HidSerialType"), HiddenField)
        ''Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)

        Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
        Dim pnlHidden As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlHidden"), UpdatePanel)
        ''HidSerialType.Value = txt_SerialNoType.Value
        HidSerialType.Value = txt_SerialNoType.Value
        pnlHidden.Update()
    End Sub

    Public Sub sb_SerialBeforeRowAdd(ByVal intRow As Short)
        Dim intIndex As Integer
        Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
        Dim dtSnoSummary As New DataTable
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        dtSnoSummary = CType(HttpContext.Current.Session("DT_PurReceiptSNoSummary" & "_" & GID), DataTable)
        Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
        Dim dtSerialNo As New DataTable
        dtSerialNo = CType(HttpContext.Current.Session("DT_PurReceiptSerialNo" & "_" & GID), DataTable)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)

        If dtSerialNo.Rows.Count > 0 Then
            For intIndex = 0 To dtSerialNo.Rows.Count - 1
                If Val(dtSerialNo.Rows(intIndex)("Quantity")) > 0 And dtSerialNo.Rows(intIndex)("SerialNo") <> "" Then
                    dtSnoSummary.ImportRow(dtSerialNo.Rows(intIndex))
                End If
            Next
            dtSnoSummary.AcceptChanges()
        End If

        dtSerialNo.Rows.Clear()
        dtSerialNo.AcceptChanges()
        'Serial No Row Item
        HttpContext.Current.Session("DT_PurReceiptSerialNo" & "_" & GID) = dtSerialNo
        grdSerialNo.DataSource = dtSerialNo
        grdSerialNo.DataBind()
        upnlSerialNo.Update()
        'Serial No Summary
        HttpContext.Current.Session("DT_PurReceiptSNoSummary" & "_" & GID) = dtSnoSummary
        grdSNOSummary.DataSource = dtSnoSummary
        grdSNOSummary.DataBind()
        upnlSNOSummary.Update()
    End Sub

    Public Sub sb_SerialBeforeRowDelete(ByVal intRow As Short)
        Dim intIndex As Integer
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        Dim dtDC As DataTable = CType(HttpContext.Current.Session("SessPurReceipt" & "_" & GID), DataTable)
        Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
        Dim dtSnoSummary As New DataTable
        dtSnoSummary = CType(HttpContext.Current.Session("DT_PurReceiptSNoSummary" & "_" & GID), DataTable)
        Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
        Dim dtSerialNo As New DataTable
        dtSerialNo = CType(HttpContext.Current.Session("DT_PurReceiptSerialNo" & "_" & GID), DataTable)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)
        Dim cboAgainst As DropDownList = CType(ParentObj.Parent.FindControl("cboAgainst"), DropDownList)

        For intIndex = dtSnoSummary.Rows.Count - 1 To 0 Step -1
            If cboAgainst.SelectedValue = 1 Then
                If dtSnoSummary.Rows(intIndex)("ItemID") = dtDC.Rows(intRow)("ItemID") Then
                    If dtSnoSummary.Rows(intIndex)("VoucherSerialID") = 0 Then
                        dtSnoSummary.Rows(intIndex).Delete()
                        dtSnoSummary.AcceptChanges()
                    Else
                        dtSnoSummary.Rows(intIndex)("ICURRENT_AMD") = "D"
                        dtSnoSummary.AcceptChanges()
                    End If
                End If
            ElseIf cboAgainst.SelectedValue = 2 Then
                If dtSnoSummary.Rows(intIndex)("VoucherDetailID") = dtDC.Rows(intRow)("PurReceiptDetailId") And dtSnoSummary.Rows(intIndex)("ItemID") = dtDC.Rows(intRow)("ItemID") Then
                    If dtSnoSummary.Rows(intIndex)("VoucherSerialID") = 0 Then
                        dtSnoSummary.Rows(intIndex).Delete()
                        dtSnoSummary.AcceptChanges()
                    Else
                        dtSnoSummary.Rows(intIndex)("ICURRENT_AMD") = "D"
                        dtSnoSummary.AcceptChanges()
                    End If
                End If
            End If

        Next
        'Serial No Summary
        HttpContext.Current.Session("DT_PurReceiptSNoSummary" & "_" & GID) = dtSnoSummary
        grdSNOSummary.DataSource = dtSnoSummary
        grdSNOSummary.DataBind()
        upnlSNOSummary.Update()
    End Sub

    Public Sub sb_SerialBeforeRowEdit(ByVal intRow As Short)
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        Dim dtPurRecpt As DataTable = CType(HttpContext.Current.Session("SessPurReceipt" & "_" & GID), DataTable)
        Dim hidid As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidid"), HtmlInputHidden)
        Dim HidSerialType As HiddenField = CType(ParentObj.Parent.FindControl("HidSerialType"), HiddenField)
        Dim intIndex As Integer
        Dim dtSerialNo As DataTable = CType(HttpContext.Current.Session("DT_PurReceiptSerialNo" & "_" & GID), DataTable)
        dtSerialNo.Rows.Clear()
        dtSerialNo.AcceptChanges()
        Dim dtSNoSummary As DataTable = CType(HttpContext.Current.Session("DT_PurReceiptSNoSummary" & "_" & GID), DataTable)
        Dim HidAllowedPOQty As HiddenField = CType(ParentObj.Parent.FindControl("HidAllowedPOQty"), HiddenField)
        Dim HidSerialFlag As HiddenField = CType(ParentObj.Parent.FindControl("HidSerialFlag"), HiddenField)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim pnlHidden As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlHidden"), UpdatePanel)
        Dim hid_RowEdit As HiddenField = CType(ParentObj.Parent.FindControl("hid_RowEdit"), HiddenField)
        Dim hid_RowStatus As HiddenField = CType(ParentObj.Parent.FindControl("hid_RowStatus"), HiddenField)
        Dim HidPOPack As HiddenField = CType(ParentObj.Parent.FindControl("HidPOPack"), HiddenField)
        Dim cboAgainst As DropDownList = CType(Me.ParentObj.FindControl("cboAgainst"), DropDownList)
        Dim dblQuantity As Double

        If (cboAgainst.SelectedItem.Value = "1") Then
            For intIndex = 0 To dtSNoSummary.Rows.Count - 1
                If dtSNoSummary.Rows(intIndex)("ItemID") = dtPurRecpt.Rows(intRow)("ItemId") Then
                    dtSerialNo.ImportRow(dtSNoSummary.Rows(intIndex))
                End If
            Next
        Else
            For intIndex = 0 To dtSNoSummary.Rows.Count - 1
                If dtSNoSummary.Rows(intIndex)("VoucherDetailID") = dtPurRecpt.Rows(intRow)("POItem_PODetailId_id") And dtSNoSummary.Rows(intIndex)("ItemID") = dtPurRecpt.Rows(intRow)("ItemId") Then
                    dtSerialNo.ImportRow(dtSNoSummary.Rows(intIndex))
                End If
            Next
        End If

        dtSerialNo.AcceptChanges()
        For intIndex = 0 To dtSerialNo.Rows.Count - 1
            If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") <> "D" Then
                dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = "U"
                dblQuantity = dblQuantity + dtSerialNo.Rows(intIndex)("Quantity")
            End If
        Next

        dtSerialNo.AcceptChanges()
        HttpContext.Current.Session("DT_PurReceiptSerialNo" & "_" & GID) = dtSerialNo
        HidAllowedPOQty.Value = dblQuantity
        HidPOPack.Value = dtSerialNo.Rows.Count

        'HidPOPack.Value = "3"
        HidSerialFlag.Value = "1"
        hid_RowEdit.Value = "1"
        hid_RowStatus.Value = "1"
        pnlHidden.Update()
        upnlSerialNo.Update()

    End Sub

    Public Sub sb_SerialBeforeRowUpdate(ByVal intRow As Short)
        Dim intIndex As Integer
        Dim intIndexJ As Integer
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
        Dim dtPurRecpt As DataTable = CType(HttpContext.Current.Session("SessPurReceipt" & "_" & GID), DataTable)
        Dim dtSnoSummary As DataTable
        dtSnoSummary = CType(HttpContext.Current.Session("DT_PurReceiptSNoSummary" & "_" & GID), DataTable)
        Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
        Dim dtSerialNo As New DataTable
        dtSerialNo = CType(HttpContext.Current.Session("DT_PurReceiptSerialNo" & "_" & GID), DataTable)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)

        If dtSerialNo.Rows.Count > 0 Then

            For intIndexJ = 0 To dtSnoSummary.Rows.Count - 1
                For intIndex = 0 To dtSerialNo.Rows.Count - 1
                    If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") <> "I" Then
                        If dtSnoSummary.Rows(intIndexJ)("VoucherSerialID") > 0 Then
                            If dtSnoSummary.Rows(intIndexJ)("VoucherSerialID") = dtSerialNo.Rows(intIndex)("VoucherSerialID") Then
                                dtSnoSummary.Rows(intIndexJ)("VoucherDetailID") = dtSerialNo.Rows(intIndex)("VoucherDetailID")
                                dtSnoSummary.Rows(intIndexJ)("SerialNo") = dtSerialNo.Rows(intIndex)("SerialNo")
                                dtSnoSummary.Rows(intIndexJ)("Quantity") = dtSerialNo.Rows(intIndex)("Quantity")
                                dtSnoSummary.Rows(intIndexJ)("ICURRENT_AMD") = dtSerialNo.Rows(intIndex)("ICURRENT_AMD")
                            End If
                        Else
                            If dtSnoSummary.Rows(intIndexJ)("VoucherDetailID") = dtSerialNo.Rows(intIndex)("VoucherDetailID") And dtSnoSummary.Rows(intIndexJ)("SerialNo") = dtSerialNo.Rows(intIndex)("SerialNo") And dtSnoSummary.Rows(intIndexJ)("ItemID") = dtSerialNo.Rows(intIndex)("ItemID") Then
                                dtSnoSummary.Rows(intIndexJ)("SerialNo") = dtSerialNo.Rows(intIndex)("SerialNo")
                                dtSnoSummary.Rows(intIndexJ)("Quantity") = dtSerialNo.Rows(intIndex)("Quantity")
                                dtSnoSummary.Rows(intIndexJ)("ICURRENT_AMD") = dtSerialNo.Rows(intIndex)("ICURRENT_AMD")
                            End If
                        End If
                    End If
                Next
            Next

            For intIndex = 0 To dtSerialNo.Rows.Count - 1
                ' ''If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = "I" Then
                ' ''    dtSnoSummary.ImportRow(dtSerialNo.Rows(intIndex))
                ' ''End If
                If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = "I" Then
                    If Val(dtSerialNo.Rows(intIndex)("Quantity")) > 0 And dtSerialNo.Rows(intIndex)("SerialNo") <> "" Then
                        dtSnoSummary.ImportRow(dtSerialNo.Rows(intIndex))
                        dtSnoSummary.AcceptChanges()
                    End If
                End If
            Next
            dtSnoSummary.AcceptChanges()
        End If
        dtSerialNo.Rows.Clear()
        dtSerialNo.AcceptChanges()
        'Serial No Row Item
        HttpContext.Current.Session("DT_PurReceiptSerialNo" & "_" & GID) = dtSerialNo
        grdSerialNo.DataSource = dtSerialNo
        grdSerialNo.DataBind()
        upnlSerialNo.Update()
        'Serial No Summary
        If Not HttpContext.Current.Session("PurserialSummaryDelFlag" & "_" & GID) Is Nothing Then
            Dim strDelID As String
            If Not HttpContext.Current.Session("DT_PurReceiptSerialNoID" & "_" & GID) Is Nothing Then
                strDelID = HttpContext.Current.Session("DT_PurReceiptSerialNoID" & "_" & GID)
            End If

            Dim strDel As String = HttpContext.Current.Session("PurserialSummaryDelFlag" & "_" & GID)
            Dim strDelSummaryFlag() As String = strDel.Split(",")

            Dim inti, intJ, intk As Integer
            intk = dtSnoSummary.Rows.Count - 1
            For inti = intk To 0 Step -1
                For intJ = 0 To strDelSummaryFlag.Length - 1
                    ' ''If Trim(dtSnoSummary.Rows(inti)("SerialNo")) = Trim(strDelSummaryFlag(intJ)) Then
                    If Trim(dtSnoSummary.Rows(inti)("SerialNo")) = Trim(strDelSummaryFlag(intJ)) And dtSnoSummary.Rows(inti)("ItemID") = dtPurRecpt.Rows(intRow)("ItemId") Then
                        If dtSnoSummary.Rows(inti)("VoucherSerialID") <> 0 Then
                            If strDelID = "" Then
                                strDelID = CType(dtSnoSummary.Rows(inti)("HSerialID"), String)
                            Else
                                strDelID &= "," & CType(dtSnoSummary.Rows(inti)("HSerialID"), String)
                            End If
                            HttpContext.Current.Session("DT_PurReceiptSerialNoID" & "_" & GID) = strDelID
                        End If

                        dtSnoSummary.Rows(inti).Delete()
                        Exit For
                    End If
                Next
            Next
            dtSnoSummary.AcceptChanges()
        End If

        HttpContext.Current.Session("PurserialSummaryDelFlag" & "_" & GID) = Nothing
        HttpContext.Current.Session("DT_PurReceiptSNoSummary" & "_" & GID) = dtSnoSummary
        grdSNOSummary.DataSource = dtSnoSummary
        grdSNOSummary.DataBind()
        upnlSNOSummary.Update()
    End Sub

    Public Sub sb_SerialControlClear()
        Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
        Dim dtSerialNo As New DataTable
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        dtSerialNo = CType(HttpContext.Current.Session("DT_PurReceiptSerialNo" & "_" & GID), DataTable)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim pnlSerialNo As Panel = CType(ParentObj.Parent.FindControl("pnlSerialNo"), Panel)

        If Not dtSerialNo Is Nothing Then
            dtSerialNo.Rows.Clear()
            dtSerialNo.AcceptChanges()
            HttpContext.Current.Session("DT_PurReceiptSerialNo" & "_" & GID) = dtSerialNo
            grdSerialNo.DataSource = dtSerialNo
            grdSerialNo.DataBind()
            pnlSerialNo.Style.Add("display", "none")
            upnlSerialNo.Update()
        End If

    End Sub
    REM SerialNo Handle  --- End

End Class
