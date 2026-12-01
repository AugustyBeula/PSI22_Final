Imports System.Xml
Imports System.Data

Partial Class Usr_Ctrl_IdeaGRID_Sale_PurVer9
    Inherits System.Web.UI.UserControl
    Dim DBAC As New DBAccess.DBAccess
    Dim ddPOItemSecondLevel As DropDownList
    Dim txtPartnumber As TextBox
    Dim ddPOItems As DropDownList
    Dim txtPOId As TextBox
    Dim strCurrentMode As String = "ICURRENT_AMD='X'"
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        GRID1_Load(sender, e)
    End Sub
    Public Sub test()
        Me.SECONDLEVEL.bolHeaderFlag = False
        Me.SECONDLEVEL.GridView_DataBind()
        Me.SECONDLEVEL.GridHeader()
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        GVIdeaGrid.FooterRow.Visible = False
        GVIdeaGrid.Rows(0).Visible = False
    End Sub
    Protected Sub GRID1_Load(ByVal sender As Object, ByVal e As System.EventArgs)
        Try

      
            Dim IntPurchaseIndex As Int16

            'Purchase
            IntPurchaseIndex = Session("PurchaseIndex")
            Select Case IntPurchaseIndex
                Case 1
                    Dim sm As ScriptManager = Me.Parent.FindControl("ScriptManager1")
                    '    sm.Services.Add("path", "")
                    Session("tagNm") = "GD_PurchaseOrder"
                    Page.RegisterStartupScript("Purchase Order", "  <script language='JavaScript' src='../js/Grid_POVer8.js' type='text/javascript' ></script>")
                Case 2
                    Session("tagNm") = "GD_DCPurchase"
                    Page.RegisterStartupScript("DC Purchase", "  <script language='JavaScript' src='../js/Grid_DCPurchase.js' type='text/javascript' ></script>")
                Case 3
                    Session("tagNm") = "GD_PurchaseBill"
                    Page.RegisterStartupScript("Purchase Bill", "  <script language='JavaScript' src='../js/Grid_PurchaseBill.js' type='text/javascript' ></script>")
                Case 4
                    Session("tagNm") = "GD_PurchaseReceipt"
                    Page.RegisterStartupScript("Purchase Receipt", "  <script language='JavaScript' src='../js/Grid_PurchaseReceipt.js' type='text/javascript' ></script>")
                Case 5
                    Session("tagNm") = "GD_PurchaseReturn"
                    Page.RegisterStartupScript("Purchase Return", "  <script language='JavaScript' src='../js/Grid_PurchaseReturn.js' type='text/javascript' ></script>")
                Case 6
                    Session("tagNm") = "GD_PurchaseReturnPurBill"
                    Page.RegisterStartupScript("Purchase Return Againt Purchase Bill", "  <script language='JavaScript' src='../js/Grid_PurchaseReturn_PurBill.js' type='text/javascript' ></script>")
                Case 7
                    Session("tagNm") = "GD_DCPurchaseReturn"
                    Page.RegisterStartupScript("DC Purchase Return", "  <script language='JavaScript' src='../js/Grid_DCPurchaseReturn.js' type='text/javascript' ></script>")
            End Select




            'Sales 

            IntPurchaseIndex = Session("SalesIndex")
            Select Case IntPurchaseIndex
                Case 1
                    Session("tagNm") = "GD_SalesOrder"
                    Page.RegisterStartupScript("Sales Order", "  <script language='JavaScript' src='../js/Grid_SalesOrder.js' type='text/javascript' ></script>")
                Case 2
                    Session("tagNm") = "GD_DCSales"
                    Page.RegisterStartupScript("DC Sales", "  <script language='JavaScript' src='../js/Grid_DCSales.js' type='text/javascript' ></script>")
                Case 3
                    Session("tagNm") = "GD_DCSalesReturn"
                    Page.RegisterStartupScript("DC Sales Return", "  <script language='JavaScript' src='../js/Grid_DCSalesReturn.js' type='text/javascript' ></script>")
                Case 4
                    Session("tagNm") = "GD_SaleInvoice"
                    Page.RegisterStartupScript("Sale Invoice", "  <script language='JavaScript' src='../js/Grid_SaleInvoice.js' type='text/javascript' ></script>")
                Case 5
                    Session("tagNm") = "GD_SalesReturn"
                    Page.RegisterStartupScript("Sale Return", "  <script language='JavaScript' src='../js/Grid_SalesReturn.js' type='text/javascript' ></script>")
                Case 7
                    Session("tagNm") = "GD_Sales_ProformaInvoice"
                    Page.RegisterStartupScript("Sale Proforma Invoice", "  <script language='JavaScript' src='../js/Grid_SaleProformaInvoice.js' type='text/javascript' ></script>")
            End Select



            SECONDLEVEL.bolAfterGridLoadCancel = True

            AddHandler SECONDLEVEL.AfterGridStaticRowLoad, AddressOf Me.AfterGridLoad

            AddHandler SECONDLEVEL.AfterRowAdd, AddressOf Me.AfterRowAdd
            AddHandler SECONDLEVEL.BeforeRowAdd, AddressOf Me.BeforeRowAdd

            AddHandler SECONDLEVEL.AfterRowUpdate, AddressOf Me.AfterRowUpdate

            AddHandler SECONDLEVEL.BeforeRowUpdate, AddressOf Me.BeforeRowUpdate


            AddHandler SECONDLEVEL.BeforeRowEdit, AddressOf Me.BeforeRowEdit
            AddHandler SECONDLEVEL.AfterRowEdit, AddressOf Me.AfterRowEdit

            AddHandler SECONDLEVEL.BeforeRowDelete, AddressOf Me.BeforeRowDelete
            AddHandler SECONDLEVEL.BeforeColumnUpdate, AddressOf Me.BeforeColumnUpdate
            AddHandler SECONDLEVEL.AfterColumnUpdate, AddressOf Me.AfterColumnUpdate
            AddHandler SECONDLEVEL.ControlClear, AddressOf Me.ControlClear
            AddHandler SECONDLEVEL.BeforeColumnEdit, AddressOf Me.BeforeColumnEdit
            AddHandler SECONDLEVEL.AfterRowDelete, AddressOf Me.AfterRowDelete
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub

    Sub sb_LoadItems(ByVal sender As Object, ByVal e As EventArgs) Handles HiddenSecondLevel.ValueChanged
        Try
            Dim txtItem As TextBox
            Dim txt_Itemid As HiddenField
            Dim txt_Rate As TextBox
            Dim txt_uom As TextBox

            Dim txt_uomid As HiddenField
            Dim txt_Amount As TextBox
            Dim txt_Qty As TextBox
            Dim txtPartnumber As TextBox
            Dim txtUOMScale As HiddenField


            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            If (GVIdeaGrid.Rows.Count >= 1) Then
                Me.SECONDLEVEL.GridHeader()
            End If



            txtItem = CType(headerRow.FindControl("txt_Item"), TextBox)
            txt_Itemid = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
            txt_Rate = CType(headerRow.FindControl("txt_Rate"), TextBox)
            txt_uom = CType(headerRow.FindControl("txt_uom"), TextBox)
            txt_uomid = CType(headerRow.FindControl("txt_uomid"), HiddenField)
            txt_Qty = CType(headerRow.FindControl("txt_Qty"), TextBox)
            txt_Amount = CType(headerRow.FindControl("txt_amount"), TextBox)
            txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
            txtUOMScale = CType(headerRow.FindControl("txt_UOMScale"), HiddenField)
            DBAC = New DBAccess.DBAccess()
            Dim IntPurchaseIndex As Int16
            IntPurchaseIndex = Session("PurchaseIndex")
            Select Case IntPurchaseIndex
                Case 1
                    If (Session("PurchaseIndexPopup") = True) Then
                        Dim gv As GridView
                        gv = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
                        gv.DataSource = CType(Session("SessPO"), DataTable)
                        gv.DataBind()
                        Session("PurchaseIndexPopup") = False
                        Exit Sub
                    End If
                    Dim ds As DataSet = New DataSet()
                    Dim strparam As String = ""
                    strparam = DBAC.fn_concat("itemcode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtPartnumber.Text, 1)
                    strparam &= DBAC.fn_concat("branchid", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Session("branchid"), 1)
                    strparam &= DBAC.fn_concat("currentdt", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, DBAC.fn_LocalDt(Session("offset")), 0)
                    ds = DBAC.fn_sp_DataSet("sp_00169_S_ItemsDet", strparam)
                    '    sp_00169_S_ItemsDet()
                    txtChangeIndex.Text = "-1"
                    If Not ds Is Nothing Then
                        If (ds.Tables(0).Rows.Count > 0) Then
                            txtItem.Text = ds.Tables(0).Rows(0)("itemname")
                            txt_Itemid.Value = ds.Tables(0).Rows(0)("itemid")
                            Dim hidRightsRate As HiddenField
                            Dim usrAMDVC As UserControl
                            usrAMDVC = Me.Parent.FindControl("AMDVC")
                            hidRightsRate = usrAMDVC.FindControl("hid_Rate")

                            Dim hidRightsQty As HiddenField
                            hidRightsQty = usrAMDVC.FindControl("hid_Qty")

                            If (hidRightsRate.Value.ToLower = "y") Then
                                txt_Rate.Attributes.Remove("disabled")
                            Else
                                txt_Rate.Attributes.Add("disabled", True)
                            End If
                            If (hidRightsQty.Value.ToLower = "y") Then
                                txt_Qty.Attributes.Remove("disabled")
                            Else
                                txt_Qty.Attributes.Add("disabled", True)
                            End If

                            If (Not IsDBNull(ds.Tables(0).Rows(0)("purchaserate"))) Then
                                txt_Rate.Text = ds.Tables(0).Rows(0)("purchaserate")
                            Else
                                txt_Rate.Text = "0"
                            End If
                            If (hidRightsQty.Value.ToLower = "y") Then
                                txt_Qty.Focus()
                            End If
                            If (hidRightsRate.Value.ToLower = "y") Then
                                txt_Rate.Focus()
                            End If
                           
                            txt_uom.Text = ds.Tables(0).Rows(0)("uomname")
                            txt_uomid.Value = ds.Tables(0).Rows(0)("uomid")
                            txtUOMScale = CType(headerRow.FindControl("txt_UOMScale"), HiddenField)
                            txtUOMScale.Value = ds.Tables(0).Rows(0)("uomscale")
                            txt_Qty.Text = 0
                        End If
                    End If
                Case 2 ' DC Purchase 

                    txtPOId = CType(headerRow.FindControl("txt_POID"), TextBox)
                    Dim txtPONO As TextBox = CType(headerRow.FindControl("txt_PONO"), TextBox)
                    ddPOItems = CType(headerRow.FindControl("dd_POItem_PODetailId"), DropDownList)
                    If (txtChangeIndex.Text = "1") Then
                        Dim dt As New DataTable

                        Dim ds As New DataSet
                        Dim arsql, ardata As New ArrayList
                        Dim strparam As String
                        Dim hid_SupplierID As HiddenField = CType(Me.Parent.FindControl("hidsupplier"), HiddenField)
                        strparam = DBAC.fn_concat("NO", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, txtPONO.Text, 1)
                        strparam &= DBAC.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
                        strparam &= DBAC.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
                        strparam &= DBAC.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_SupplierID.Value, 0)
                        ds = DBAC.fn_sp_DataSetTblNm("sp_00371_S_PurOrderItems", strparam, "DCP")

                        dt = ds.Tables("DCP")

                        txtPOId.Text = dt.Rows(0)("PurchaseOrderID")

                        txtChangeIndex.Text = "-1"
                        If Not dt Is Nothing Then
                            txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
                            DBAC.sb_SelectInAssign(ddPOItems, "Name", "PurchaseOrderDetailID", dt)
                            If (dt.Rows.Count > 0) Then
                                ddPOItems.Attributes.Remove("disabled")
                                txtPartnumber.Attributes.Add("disabled", True)
                            End If
                        End If
                    End If
                    If (txtChangeIndex.Text = "2") Then
                        Dim txtPOItem_PODetailId As HiddenField
                        txtPOItem_PODetailId = CType(headerRow.FindControl("txt_POItem_PODetailId"), HiddenField)


                        Dim ds As DataSet = New DataSet()
                        ds = DBAC.fn_sp_DataSet("sp_00392_S_POItemsDet", DBAC.fn_concat("PurchaseOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddPOItems.SelectedItem.Value, 0))
                        txtChangeIndex.Text = "-1"
                        If Not ds Is Nothing Then
                            If (ds.Tables(0).Rows.Count > 0) Then
                                txtPOItem_PODetailId.Value = ddPOItems.SelectedItem.Value
                                txtPartnumber.Text = ds.Tables(0).Rows(0)("partnumber")
                                txt_Itemid.Value = ds.Tables(0).Rows(0)("itemid")
                                txt_Rate.Text = ds.Tables(0).Rows(0)("rate")
                                txt_uom.Text = ds.Tables(0).Rows(0)("uomname")
                                txt_uomid.Value = ds.Tables(0).Rows(0)("uomid")
                                txt_Qty.Text = ds.Tables(0).Rows(0)("EnterableQty")
                                txt_Amount.Text = ds.Tables(0).Rows(0)("amount")

                                Dim txt_EnterableQty As HiddenField = CType(headerRow.FindControl("txt_EnterableQty"), HiddenField)
                                txt_EnterableQty.Value = ds.Tables(0).Rows(0)("enterableqty")

                                Dim txt_Scale As HiddenField = CType(headerRow.FindControl("txt_Scale"), HiddenField)
                                txt_Scale.Value = ds.Tables(0).Rows(0)("Scale")

                                Dim txt_CurrentQty As HiddenField = CType(headerRow.FindControl("txt_CurrentQty"), HiddenField)
                                txt_CurrentQty.Value = ds.Tables(0).Rows(0)("CurrrentQty")

                                Dim txt_DelFlg As HiddenField = CType(headerRow.FindControl("txt_DelFlg"), HiddenField)
                                txt_EnterableQty.Value = ds.Tables(0).Rows(0)("DelFlg")

                            End If
                        End If

                    End If


                    If (txtChangeIndex.Text = "3") Then
                        txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
                        Dim ds As DataSet = New DataSet()
                        ds = DBAC.fn_sp_DataSet("sp_00370_S_ItemsDet", DBAC.fn_concat("itemcode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtPartnumber.Text, 0))
                        txtChangeIndex.Text = "-1"
                        If Not ds Is Nothing Then
                            If (ds.Tables(0).Rows.Count > 0) Then
                                txtPOId = CType(headerRow.FindControl("txt_POID"), TextBox)
                                ddPOItems = CType(headerRow.FindControl("dd_POItem_PODetailId"), DropDownList)
                                Dim lst As New ListItem(ds.Tables(0).Rows(0)("itemdesc"), "0")
                                ddPOItems.Items.Clear()
                                ddPOItems.Items.Add(lst)
                                ddPOItems.Attributes.Add("disabled", True)
                                txtPOId.Attributes.Add("disabled", True)

                                ddPOItems.SelectedItem.Value = ds.Tables(0).Rows(0)("itemid")
                                txtPOId.Text = "0"
                                txt_Itemid.Value = ds.Tables(0).Rows(0)("itemid")
                                txt_Rate.Text = ds.Tables(0).Rows(0)("rate")
                                txt_uom.Text = ds.Tables(0).Rows(0)("uomname")
                                txt_uomid.Value = ds.Tables(0).Rows(0)("uomid")


                            End If

                        End If
                    End If
                Case 3 'Purchase Bill
                    Dim txtDCPurchaseID As TextBox
                    Dim ddDCPurItems As DropDownList
                    Dim strparam As String
                    Dim txtDCNO As TextBox = CType(headerRow.FindControl("txt_DCNO"), TextBox)
                    Dim hid_SupplierID As HiddenField = CType(Me.Parent.FindControl("hidsupplier"), HiddenField)
                    strparam = DBAC.fn_concat("NO", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, txtDCNO.Text, 1)
                    strparam &= DBAC.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
                    strparam &= DBAC.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
                    strparam &= DBAC.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_SupplierID.Value, 0)

                    txtDCPurchaseID = CType(headerRow.FindControl("txt_DCPurchaseID"), TextBox)
                    ddDCPurItems = CType(headerRow.FindControl("dd_DCPurItem_PurDetailId"), DropDownList)
                    If (txtChangeIndex.Text = "1") Then
                        Dim dt As New DataTable
                        Dim ds As DataSet
                        ds = DBAC.fn_sp_DataSetTblNm("sp_00390_S_DCPurItems", strparam, "DCP")
                        dt = ds.Tables("DCP")
                        If dt.Rows.Count > 0 Then
                            txtDCPurchaseID.Text = dt.Rows(0)("DCPurchaseID")
                        End If
                        '  dt = fn_GetItems("sp_00390_S_DCPurItems", "@sp_00134_S_DCPurItems", txtDCPurchaseID.Text)
                        txtChangeIndex.Text = "-1"
                        If Not dt Is Nothing Then
                            DBAC.sb_SelectInAssign(ddDCPurItems, "Name", "DCPurchaseDetailID", dt)
                            ddDCPurItems.Attributes.Remove("disabled")
                        End If
                    End If
                    If (txtChangeIndex.Text = "2") Then
                        Dim ds As DataSet = New DataSet()
                        ds = DBAC.fn_sp_DataSet("sp_00391_S_DCPurItemsDet", DBAC.fn_concat("@DCPurchaseDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddDCPurItems.SelectedItem.Value, 0))
                        txtChangeIndex.Text = "-1"
                        If Not ds Is Nothing Then
                            If (ds.Tables(0).Rows.Count > 0) Then
                                Dim txtDCPurItem_PurDetailId_id As HiddenField
                                txtDCPurItem_PurDetailId_id = CType(headerRow.FindControl("txt_DCPurItem_PurDetailId"), HiddenField)
                                txtDCPurItem_PurDetailId_id.Value = ddDCPurItems.SelectedItem.Value
                                txtPartnumber.Text = ds.Tables(0).Rows(0)("partnumber")
                                txt_Itemid.Value = ds.Tables(0).Rows(0)("itemid")
                                txt_Rate.Text = ds.Tables(0).Rows(0)("rate")
                                txt_uom.Text = ds.Tables(0).Rows(0)("uomname")
                                txt_uomid.Value = ds.Tables(0).Rows(0)("uomid")
                                txt_Qty.Text = ds.Tables(0).Rows(0)("quantity")
                                txt_Amount.Text = ds.Tables(0).Rows(0)("amount")
                                Dim txt_EnterableQty As HiddenField = CType(headerRow.FindControl("txt_EnterableQty"), HiddenField)
                                txt_EnterableQty.Value = ds.Tables(0).Rows(0)("enterableqty")
                                Dim txt_taxpercent As HiddenField = CType(headerRow.FindControl("txt_TaxPercent"), HiddenField)
                                txt_taxpercent.Value = ds.Tables(0).Rows(0)("TaxPercent")
                                Dim txt_taxid As HiddenField = CType(headerRow.FindControl("txt_TaxID"), HiddenField)
                                txt_taxid.Value = ds.Tables(0).Rows(0)("TaxID")
                            End If

                        End If

                    End If
                Case 4

                    txtPOId = CType(headerRow.FindControl("txt_PONo"), TextBox)
                    ddPOItems = CType(headerRow.FindControl("dd_POItem_PODetailId"), DropDownList)
                    txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)

                    If (txtChangeIndex.Text = "1") Then
                        Dim ds As New DataSet
                        Dim strparam As String = ""
                        Dim hid_SupplierID As HtmlInputHidden = CType(Me.Parent.FindControl("hidSid"), HtmlInputHidden)
                        strparam = DBAC.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, txtPOId.Text, 1)
                        strparam &= DBAC.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
                        strparam &= DBAC.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
                        strparam &= DBAC.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_SupplierID.Value, 0)
                        ds = DBAC.fn_sp_DataSetTblNm("sp_00394_S_PurOrderItems", strparam, "POITDetail")
                        If Not ds Is Nothing Then
                            If ds.Tables(0).Rows.Count > 0 Then
                                Dim hidPoID As HiddenField = CType(headerRow.FindControl("txt_POID"), HiddenField)
                                Dim hidTaxpre As HiddenField = CType(headerRow.FindControl("txt_TaxPre"), HiddenField)
                                Dim hidTaxID As HiddenField = CType(headerRow.FindControl("txt_TaxID"), HiddenField)

                                hidPoID.Value = ds.Tables(0).Rows(0)("PurchaseOrderID")
                                hidTaxpre.Value = ds.Tables(0).Rows(0)("Tax")
                                hidTaxID.Value = ds.Tables(0).Rows(0)("TaxID")
                                DBAC.sb_SelectInAssign(ddPOItems, "Name", "PurchaseOrderDetailID", ds.Tables("POITDetail"))
                                ddPOItems.Attributes.Remove("disabled")
                                txtPartnumber.Attributes.Add("disabled", True)
                            End If
                        End If
                    End If
                    If (txtChangeIndex.Text = "2") Then

                        Dim ds As DataSet = New DataSet()
                        ds = DBAC.fn_sp_DataSet("sp_00395_S_POItemsDet", DBAC.fn_concat("PurchaseOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddPOItems.SelectedItem.Value, 0))
                        txtChangeIndex.Text = "-1"
                        If Not ds Is Nothing Then
                            If (ds.Tables(0).Rows.Count > 0) Then
                                Dim txtPODetailId As HiddenField
                                txtPODetailId = CType(headerRow.FindControl("txt_PODetailId"), HiddenField)
                                txtPODetailId.Value = ddPOItems.SelectedItem.Value
                                txtPartnumber.Text = ds.Tables(0).Rows(0)("partnumber")
                                txt_Itemid.Value = ds.Tables(0).Rows(0)("itemid")
                                txt_Rate.Text = ds.Tables(0).Rows(0)("rate")
                                txt_uom.Text = ds.Tables(0).Rows(0)("uomname")
                                txt_uomid.Value = ds.Tables(0).Rows(0)("uomid")
                                txt_Qty.Text = ds.Tables(0).Rows(0)("quantity")
                                txt_Amount.Text = ds.Tables(0).Rows(0)("amount")
                            End If
                        End If
                    End If
                    If (txtChangeIndex.Text = "3") Then
                        Dim ds As DataSet = New DataSet()
                        ds = DBAC.fn_sp_DataSet("sp_00402_S_POItemsDetPart", DBAC.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtPartnumber.Text, 0))
                        txtChangeIndex.Text = "-1"
                        If Not ds Is Nothing Then
                            If (ds.Tables(0).Rows.Count > 0) Then
                                txt_Itemid.Value = ds.Tables(0).Rows(0)("itemid")
                                txt_Rate.Text = ds.Tables(0).Rows(0)("rate")
                                txt_uom.Text = ds.Tables(0).Rows(0)("uomname")
                                txt_uomid.Value = ds.Tables(0).Rows(0)("uomid")
                                txt_Qty.Text = ds.Tables(0).Rows(0)("quantity")
                                txt_Amount.Text = ds.Tables(0).Rows(0)("amount")
                            End If
                        End If
                    End If

                Case 5
                    Dim txtNO As TextBox

                    Dim ddItems As DropDownList
                    txtNO = CType(headerRow.FindControl("txt_NO"), TextBox)
                    ddItems = CType(headerRow.FindControl("dd_Item_DetailId"), DropDownList)
                    Dim cbo_against As DropDownList = CType(Me.Parent.FindControl("cboAgainst"), DropDownList)

                    If (txtChangeIndex.Text = "1") Then
                        Dim dt As New DataTable
                        Dim ds As New DataSet
                        Dim strparam As String = ""
                        strparam = DBAC.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, txtNO.Text, 1)
                        strparam &= DBAC.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchId"), 1)
                        strparam &= DBAC.fn_concat("year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("Finyear"), 1)
                        Dim hid_Supplier As HtmlInputHidden = CType(Me.Parent.FindControl("hidSupplierID"), HtmlInputHidden)
                        strparam &= DBAC.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_Supplier.Value, 0)

                        If cbo_against.SelectedValue = 2 Then
                            ds = DBAC.fn_sp_DataSetTblNm("sp_00413_S_PurReceiptItems", strparam, "Items")
                            If Not ds Is Nothing Then
                                If (ds.Tables("items").Rows.Count > 0) Then
                                    DBAC.sb_SelectInAssign(ddItems, "Name", "PurchaseReceiptDetailID", ds.Tables(0))
                                    ddItems.Attributes.Remove("disabled")
                                    'assign it"
                                End If
                            End If

                        ElseIf cbo_against.SelectedValue = 1 Then
                            ds = DBAC.fn_sp_DataSetTblNm("sp_00418_S_PurBillItems", strparam, "ItemsPB")

                            txtChangeIndex.Text = "-1"
                            If Not ds Is Nothing Then
                                If (ds.Tables("itemsPB").Rows.Count > 0) Then
                                    DBAC.sb_SelectInAssign(ddItems, "Name", "DCPurchaseBillDetailID", ds.Tables(0))
                                    ddItems.Attributes.Remove("disabled")
                                    'assign it"
                                End If
                            End If
                        End If
                    End If
                    If (txtChangeIndex.Text = "2") Then
                        Dim txt_taxpercent As HiddenField
                        Dim txt_taxid As HiddenField
                        Dim txt_returnableqty As HiddenField
                        Dim txtDetailId As HiddenField
                        Dim txt_ID As HiddenField
                        txtDetailId = CType(headerRow.FindControl("txt_DetailId"), HiddenField)
                        txt_taxpercent = CType(headerRow.FindControl("txt_taxpercent"), HiddenField)
                        txt_taxid = CType(headerRow.FindControl("txt_taxid"), HiddenField)
                        txt_returnableqty = CType(headerRow.FindControl("txt_returnableqty"), HiddenField)
                        txt_ID = CType(headerRow.FindControl("txt_ID"), HiddenField)
                        txtDetailId.Value = ddItems.SelectedItem.Value


                        Dim ds As DataSet = New DataSet()
                        If cbo_against.SelectedValue = 2 Then
                            ds = DBAC.fn_sp_DataSet("sp_00416_S_PurReceiptItemsDet", DBAC.fn_concat("@PurchaseReceiptDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddItems.SelectedItem.Value, 0))

                        ElseIf cbo_against.SelectedValue = 1 Then
                            ds = DBAC.fn_sp_DataSet("sp_00419_S_PurBillItemsDet", DBAC.fn_concat("@DCPurchaseBillDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddItems.SelectedItem.Value, 0))
                        End If
                        txtChangeIndex.Text = "-1"

                        If Not ds Is Nothing Then
                            If (ds.Tables(0).Rows.Count > 0) Then
                                txtPartnumber.Text = ds.Tables(0).Rows(0)("partnumber")
                                txt_Itemid.Value = ds.Tables(0).Rows(0)("itemid")
                                txt_Rate.Text = ds.Tables(0).Rows(0)("rate")
                                txt_uom.Text = ds.Tables(0).Rows(0)("uomname")
                                txt_uomid.Value = ds.Tables(0).Rows(0)("uomid")
                                txt_Qty.Text = ds.Tables(0).Rows(0)("quantity")
                                txt_Amount.Text = ds.Tables(0).Rows(0)("amount")
                                txt_taxpercent.Value = ds.Tables(0).Rows(0)("TaxPercent")
                                txt_taxid.Value = ds.Tables(0).Rows(0)("TaxId")
                                txt_ID.Value = ds.Tables(0).Rows(0)("ReceiptID")
                                txt_returnableqty.Value = ds.Tables(0).Rows(0)("returnableQty")
                            End If
                        End If
                    End If
                Case 7
                    'Dim txtDCPurchaseNo As TextBox
                    'Dim txtDCPurDetailId As HiddenField
                    'Dim ddDCPurItemPurDetailId As DropDownList

                    'txtDCPurchaseNo = CType(headerRow.FindControl("txt_DCPurchaseNo"), TextBox)
                    'ddDCPurItemPurDetailId = CType(headerRow.FindControl("dd_DCPurItem_PurDetailId"), DropDownList)
                    'txtDCPurDetailId = CType(headerRow.FindControl("txt_DetailId"), HiddenField)

                    'If (txtChangeIndex.Text = "1") Then
                    '    Dim ds As New DataSet
                    '    Dim strparam As String
                    '    Dim hid_SupplierID As HtmlInputHidden = CType(Me.Parent.FindControl("hidSid"), HtmlInputHidden)


                    '    strparam = DBAC.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, txtDCPurchaseNo.Text, 1)
                    '    strparam &= DBAC.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
                    '    strparam &= DBAC.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
                    '    strparam &= DBAC.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_SupplierID.Value, 0)
                    '    ds = DBAC.fn_sp_DataSetTblNm("sp_00376_S_DCPurReturnableItems", strparam, "DCPRetItems")
                    '    txtChangeIndex.Text = "-1"


                    '    If Not ds Is Nothing Then
                    '        If (ds.Tables(0).Rows.Count > 0) Then
                    '            Dim hidDcPurID As HiddenField = CType(headerRow.FindControl("txt_DCPurchaseID"), HiddenField)
                    '            hidDcPurID.Value = ds.Tables(0).Rows(0)("DCPurchaseID")

                    '            DBAC.sb_SelectInAssign(ddDCPurItemPurDetailId, "Name", "DCPurchaseDetailID", ds.Tables("DCPRetItems"))
                    '            ddDCPurItemPurDetailId.Attributes.Remove("disabled")
                    '            txtPartnumber.Attributes.Add("disabled", True)
                    '        End If
                    '    End If
                    'End If
                    'If (txtChangeIndex.Text = "2") Then
                    '    Dim hid_Returnableqty As HiddenField
                    '    hid_Returnableqty = CType(headerRow.FindControl("txt_returnableqty"), HiddenField)
                    '    txtDCPurDetailId.Value = ddDCPurItemPurDetailId.SelectedItem.Value
                    '    Dim ds As DataSet = New DataSet()
                    '    ds = DBAC.fn_sp_DataSet("sp_00377_S_DCPurRetReableItemsDet", DBAC.fn_concat("DCPurchaseDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddDCPurItemPurDetailId.SelectedItem.Value, 0))
                    '    txtChangeIndex.Text = "-1"
                    '    If Not ds Is Nothing Then
                    '        If (ds.Tables(0).Rows.Count > 0) Then
                    '            txtPartnumber.Text = ds.Tables(0).Rows(0)("partnumber")
                    '            txt_Itemid.Value = ds.Tables(0).Rows(0)("itemid")
                    '            txt_Rate.Text = ds.Tables(0).Rows(0)("rate")
                    '            txt_uom.Text = ds.Tables(0).Rows(0)("uomname")
                    '            txt_uomid.Value = ds.Tables(0).Rows(0)("uomid")
                    '            txt_Qty.Text = ds.Tables(0).Rows(0)("quantity")
                    '            txt_Amount.Text = ds.Tables(0).Rows(0)("amount")
                    '            hid_Returnableqty.Value = ds.Tables(0).Rows(0)("returnableqty")
                    '        End If
                    '    End If
                    'End If
                    Dim txtDCPurchaseNo As TextBox
                    Dim txtDCPurDetailId As HiddenField
                    Dim ddDCPurItemPurDetailId As DropDownList

                    txtDCPurchaseNo = CType(headerRow.FindControl("txt_DCPurchaseNo"), TextBox)
                    ddDCPurItemPurDetailId = CType(headerRow.FindControl("dd_DCPurItem_PurDetailId"), DropDownList)
                    txtDCPurDetailId = CType(headerRow.FindControl("txt_DetailId"), HiddenField)

                    If (txtChangeIndex.Text = "1") Then
                        Dim ds As New DataSet
                        Dim strparam As String
                        Dim hid_SupplierID As HtmlInputHidden = CType(Me.Parent.FindControl("hidSid"), HtmlInputHidden)


                        strparam = DBAC.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, txtDCPurchaseNo.Text, 1)
                        strparam &= DBAC.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
                        strparam &= DBAC.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
                        strparam &= DBAC.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_SupplierID.Value, 0)
                        ds = DBAC.fn_sp_DataSetTblNm("sp_00376_S_DCPurReturnableItems", strparam, "DCPRetItems")
                        txtChangeIndex.Text = "-1"


                        If Not ds Is Nothing Then
                            If (ds.Tables(0).Rows.Count > 0) Then
                                Dim hidDcPurID As HiddenField = CType(headerRow.FindControl("txt_DCPurchaseID"), HiddenField)
                                hidDcPurID.Value = ds.Tables(0).Rows(0)("DCPurchaseID")

                                DBAC.sb_SelectInAssign(ddDCPurItemPurDetailId, "Name", "DCPurchaseDetailID", ds.Tables("DCPRetItems"))
                                ddDCPurItemPurDetailId.Attributes.Remove("disabled")
                                txtPartnumber.Attributes.Add("disabled", True)
                            End If
                        End If
                    End If
                    If (txtChangeIndex.Text = "2") Then
                        Dim hid_Returnableqty As HiddenField
                        hid_Returnableqty = CType(headerRow.FindControl("txt_returnableqty"), HiddenField)
                        txtDCPurDetailId.Value = ddDCPurItemPurDetailId.SelectedItem.Value
                        Dim ds As DataSet = New DataSet()
                        ds = DBAC.fn_sp_DataSet("sp_00377_S_DCPurRetReableItemsDet", DBAC.fn_concat("DCPurchaseDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddDCPurItemPurDetailId.SelectedItem.Value, 0))
                        txtChangeIndex.Text = "-1"
                        If Not ds Is Nothing Then
                            If (ds.Tables(0).Rows.Count > 0) Then
                                txtPartnumber.Text = ds.Tables(0).Rows(0)("partnumber")
                                txt_Itemid.Value = ds.Tables(0).Rows(0)("itemid")
                                txt_Rate.Text = ds.Tables(0).Rows(0)("rate")
                                txt_uom.Text = ds.Tables(0).Rows(0)("uomname")
                                txt_uomid.Value = ds.Tables(0).Rows(0)("uomid")
                                txt_Qty.Text = ds.Tables(0).Rows(0)("quantity")
                                txt_Amount.Text = ds.Tables(0).Rows(0)("amount")
                                hid_Returnableqty.Value = ds.Tables(0).Rows(0)("returnableqty")
                            End If
                        End If
                    End If
            End Select
          
            Dim intSaleIndex As Int16
            intSaleIndex = Session("SalesIndex")

            Select Case intSaleIndex
                Case 1
                    txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
                    txtUOMScale = CType(headerRow.FindControl("txt_UOMScale"), HiddenField)
                    Dim ds As DataSet = New DataSet()
                    Dim strparam As String = ""

                    strparam = DBAC.fn_concat("itemcode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtPartnumber.Text, 1)
                    strparam &= DBAC.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
                    ds = DBAC.fn_sp_DataSetTblNm("sp_00421_S_ItemsDet", strparam, "SO")

                    txtChangeIndex.Text = "-1"
                    If Not ds Is Nothing Then
                        If (ds.Tables(0).Rows.Count > 0) Then
                            txtItem.Text = ds.Tables("SO").Rows(0)("itemname")
                            txt_Itemid.Value = ds.Tables("SO").Rows(0)("itemid")
                            txt_Rate.Text = ds.Tables("SO").Rows(0)("rate")
                            txt_uom.Text = ds.Tables("SO").Rows(0)("uomname")
                            txt_uomid.Value = ds.Tables("SO").Rows(0)("uomid")
                            txtUOMScale.Value = ds.Tables("SO").Rows(0)("Uomsacle")
                            txt_Qty.Text = 0
                        End If
                    End If
                Case 2
                    Dim txtSOId As TextBox
                    Dim txtSONo As TextBox
                    Dim ddSOItems As DropDownList
                    Dim txtSOItem_SODetailId_Id As HiddenField
                    Dim txt_IDis As TextBox
                    Dim txt_CDis As TextBox
                    Dim txt_SalRate As TextBox
                    txt_SalRate = CType(headerRow.FindControl("txt_SalRate"), TextBox)
                    txt_IDis = CType(headerRow.FindControl("txt_IDisPer"), TextBox)
                    txt_CDis = CType(headerRow.FindControl("txt_CDisPer"), TextBox)

                    Dim hid_Cid As HtmlInputHidden = CType(Me.Parent.FindControl("hidcid"), HtmlInputHidden)
                    Dim strparam As String
                    txtSOId = CType(headerRow.FindControl("txt_SOID"), TextBox)
                    txtSONo = CType(headerRow.FindControl("txt_SONo"), TextBox)
                    ddSOItems = CType(headerRow.FindControl("dd_SOItem_SODetailId"), DropDownList)
                    If (txtChangeIndex.Text = "1") Then
                        Dim ds As New DataSet
                        strparam = DBAC.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, txtSONo.Text, 1)
                        strparam &= DBAC.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
                        strparam &= DBAC.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
                        strparam &= DBAC.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_Cid.Value, 0)
                        ds = DBAC.fn_sp_DataSetTblNm("sp_00440_S_SalesOrderItems", strparam, "DCSalItems")
                        txtChangeIndex.Text = "-1"
                        If Not ds Is Nothing Then
                            txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
                            DBAC.sb_SelectInAssign(ddSOItems, "Name", "SaleOrderDetailID", ds.Tables("DCSalItems"))
                            If (ds.Tables("DCSalItems").Rows.Count > 0) Then
                                txtSOId.Text = ds.Tables("DCSalItems").Rows(0)("saleorderid")
                                ddSOItems.Attributes.Remove("disabled")
                                txtPartnumber.Attributes.Add("disabled", True)
                            End If
                        End If
                    End If

                    If (txtChangeIndex.Text = "2") Then
                        txtSOItem_SODetailId_Id = CType(headerRow.FindControl("txt_SOItem_SODetailId_Id"), HiddenField)
                        txtSOItem_SODetailId_Id.Value = ddSOItems.SelectedItem.Value
                        Dim ds As DataSet = New DataSet()
                        strparam = DBAC.fn_concat("SaleOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddSOItems.SelectedItem.Value, 1)
                        strparam &= DBAC.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
                        strparam &= DBAC.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_Cid.Value, 0)
                        ds = DBAC.fn_sp_DataSet("sp_00438_S_SOItemsDet", strparam)
                        txtChangeIndex.Text = "-1"
                   
                        If Not ds Is Nothing Then
                            If (ds.Tables(0).Rows.Count > 0) Then
                                txtPartnumber.Text = ds.Tables(0).Rows(0)("partnumber")
                                txt_Itemid.Value = ds.Tables(0).Rows(0)("itemid")
                                txt_Rate.Text = ds.Tables(0).Rows(0)("rate")
                                txt_IDis.Text = ds.Tables(0).Rows(0)("IDisPer")
                                txt_SalRate.Text = ds.Tables(0).Rows(0)("SaleRate")
                                txt_uom.Text = ds.Tables(0).Rows(0)("uomname")
                                txt_uomid.Value = ds.Tables(0).Rows(0)("uomid")
                                txt_Qty.Text = ds.Tables(0).Rows(0)("quantity")
                                txt_Amount.Text = ds.Tables(0).Rows(0)("amount")
                                txt_CDis.Text = ds.Tables(1).Rows(0)("CDisPer")
                            End If
                        End If
                    End If
                    If (txtChangeIndex.Text = "3") Then
                        txtSOItem_SODetailId_Id = CType(headerRow.FindControl("txt_SOItem_SODetailId_Id"), HiddenField)
                        txtSOItem_SODetailId_Id.Value = -1
                        DBAC.sb_SelectInAssign(ddSOItems, "Name", "SaleOrderDetailID", Nothing)
                        Dim ds As DataSet = New DataSet()
                        strparam = DBAC.fn_concat("itemcode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtPartnumber.Text, 1)
                        strparam &= DBAC.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_Cid.Value, 0)
                        ds = DBAC.fn_sp_DataSet("sp_00439_S_ItemsDet", strparam)
                        txtChangeIndex.Text = "-1"
                        If Not ds Is Nothing Then
                            If (ds.Tables(0).Rows.Count > 0) Then
                                txt_Itemid.Value = ds.Tables(0).Rows(0)("itemid")
                                txt_Rate.Text = ds.Tables(0).Rows(0)("rate")
                                txt_IDis.Text = ds.Tables(0).Rows(0)("IDisPer")
                                txt_CDis.Text = ds.Tables(1).Rows(0)("CDisPer")
                                txt_SalRate.Text = ds.Tables(0).Rows(0)("SaleRate")
                                txt_uom.Text = ds.Tables(0).Rows(0)("uomname")
                                txt_uomid.Value = ds.Tables(0).Rows(0)("uomid")
                                txt_Qty.Text = 0
                                txt_Amount.Text = 0
                            End If
                        End If
                    End If
                Case 3 ' DC Sales  Return
                    Dim txtDCSalesId As HiddenField
                    Dim txtDCSalesNo As TextBox
                    Dim ddDCSaleItems As DropDownList
                    Dim txtDCSItemDetailIdId As HiddenField
                    txtDCSalesId = CType(headerRow.FindControl("txt_DCSID"), HiddenField)
                    txtDCSalesNo = CType(headerRow.FindControl("txt_DCSNO"), TextBox)
                    ddDCSaleItems = CType(headerRow.FindControl("dd_DCSItem_DetailId"), DropDownList)
                    If (txtChangeIndex.Text = "1") Then
                        Dim dt As New DataTable
                        dt = fn_GetItems("sp_00178_S_SalesOrderItems", "@no", txtDCSalesNo.Text)
                        txtChangeIndex.Text = "-1"
                        If Not dt Is Nothing Then
                            txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
                            DBAC.sb_SelectInAssign(ddDCSaleItems, "Name", "DCsaleDetailID", dt)
                            If (dt.Rows.Count > 0) Then
                                txtDCSalesId.Value = dt.Rows(0)("DCsaleid")
                                ddDCSaleItems.Attributes.Remove("disabled")
                                txtPartnumber.Attributes.Add("disabled", True)
                            End If
                        End If
                    End If

                    If (txtChangeIndex.Text = "2") Then
                        txtDCSItemDetailIdId = CType(headerRow.FindControl("txt_DCSItem_DetailId_Id"), HiddenField)
                        txtDCSItemDetailIdId.Value = ddDCSaleItems.SelectedItem.Value
                        Dim ds As DataSet = New DataSet()
                        ds = DBAC.fn_sp_DataSet("sp_00179_S_SOItemsDet", DBAC.fn_concat("DCSaleDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddDCSaleItems.SelectedItem.Value, 0))
                        txtChangeIndex.Text = "-1"
                        If Not ds Is Nothing Then
                            If (ds.Tables(0).Rows.Count > 0) Then
                                txtPartnumber.Text = ds.Tables(0).Rows(0)("partnumber")
                                txt_Itemid.Value = ds.Tables(0).Rows(0)("itemid")
                                txt_Rate.Text = ds.Tables(0).Rows(0)("rate")
                                txt_uom.Text = ds.Tables(0).Rows(0)("uomname")
                                txt_uomid.Value = ds.Tables(0).Rows(0)("uomid")
                                txt_Qty.Text = ds.Tables(0).Rows(0)("quantity")
                                txt_Amount.Text = ds.Tables(0).Rows(0)("amount")
                            End If
                        End If
                    End If
                Case 4 ' Sales Invoice
                    Dim txtSOId As TextBox
                    Dim ddSOItems As DropDownList
                    Dim txtSOItem_SODetailId_Id As HiddenField

                    txtSOId = CType(headerRow.FindControl("txt_SOID"), TextBox)
                    ddSOItems = CType(headerRow.FindControl("dd_SOItem_SODetailId"), DropDownList)

                    If (txtChangeIndex.Text = "1") Then
                        Dim dt As New DataTable
                        dt = fn_GetItems("sp_00171_S_SalesOrderItems", "@SaleOrderID", txtSOId.Text)
                        txtChangeIndex.Text = "-1"
                        If Not dt Is Nothing Then
                            txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
                            DBAC.sb_SelectInAssign(ddSOItems, "Name", "SaleOrderDetailID", dt)
                            If (dt.Rows.Count > 0) Then
                                ddSOItems.Attributes.Remove("disabled")
                                txtPartnumber.Attributes.Add("disabled", True)
                            End If
                        End If
                    End If

                    If (txtChangeIndex.Text = "2") Then
                        txtSOItem_SODetailId_Id = CType(headerRow.FindControl("txt_SOItem_SODetailId_Id"), HiddenField)
                        txtSOItem_SODetailId_Id.Value = ddSOItems.SelectedItem.Value
                        Dim ds As DataSet = New DataSet()
                        ds = DBAC.fn_sp_DataSet("sp_00172_S_SOItemsDet", DBAC.fn_concat("SaleOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddSOItems.SelectedItem.Value, 0))
                        txtChangeIndex.Text = "-1"
                        If Not ds Is Nothing Then
                            If (ds.Tables(0).Rows.Count > 0) Then
                                txtPartnumber.Text = ds.Tables(0).Rows(0)("partnumber")
                                txt_Itemid.Value = ds.Tables(0).Rows(0)("itemid")
                                txt_Rate.Text = ds.Tables(0).Rows(0)("rate")
                                txt_uom.Text = ds.Tables(0).Rows(0)("uomname")
                                txt_uomid.Value = ds.Tables(0).Rows(0)("uomid")
                                txt_Qty.Text = ds.Tables(0).Rows(0)("quantity")
                                txt_Amount.Text = ds.Tables(0).Rows(0)("amount")
                            End If
                        End If
                    End If
                Case 5
                    Dim txtInvoiceId As HiddenField
                    Dim txtInvoiceNo As TextBox
                    Dim ddInvoiceItems As DropDownList
                    Dim txtInvItemDetailIdId As HiddenField

                    txtInvoiceNo = CType(headerRow.FindControl("txt_InvNo"), TextBox)
                    txtInvoiceId = CType(headerRow.FindControl("txt_InvId"), HiddenField)
                    ddInvoiceItems = CType(headerRow.FindControl("dd_InvItem_DetailId"), DropDownList)

                    If (txtChangeIndex.Text = "1") Then
                        Dim dt As New DataTable
                        dt = fn_GetItems("sp_00177_S_InvItems", "@no", txtInvoiceNo.Text)
                        txtChangeIndex.Text = "-1"
                        If Not dt Is Nothing Then
                            txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
                            DBAC.sb_SelectInAssign(ddInvoiceItems, "Name", "saleDetailID", dt)
                            If (dt.Rows.Count > 0) Then
                                txtInvoiceId.Value = dt.Rows(0)("saleid")
                                ddInvoiceItems.Attributes.Remove("disabled")
                                txtPartnumber.Attributes.Add("disabled", True)
                            End If
                        End If
                    End If

                    If (txtChangeIndex.Text = "2") Then
                        txtInvItemDetailIdId = CType(headerRow.FindControl("txt_InvItem_DetailId_Id"), HiddenField)
                        txtInvItemDetailIdId.Value = ddInvoiceItems.SelectedItem.Value

                        Dim ds As DataSet = New DataSet()
                        ds = DBAC.fn_sp_DataSet("sp_00174_S_SaleItemsDet", DBAC.fn_concat("SaleDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddInvoiceItems.SelectedItem.Value, 0))
                        txtChangeIndex.Text = "-1"
                        If Not ds Is Nothing Then
                            If (ds.Tables(0).Rows.Count > 0) Then
                                txtPartnumber.Text = ds.Tables(0).Rows(0)("partnumber")
                                txt_Itemid.Value = ds.Tables(0).Rows(0)("itemid")
                                txt_Rate.Text = ds.Tables(0).Rows(0)("rate")
                                txt_uom.Text = ds.Tables(0).Rows(0)("uomname")
                                txt_uomid.Value = ds.Tables(0).Rows(0)("uomid")
                                txt_Qty.Text = ds.Tables(0).Rows(0)("quantity")
                                txt_Amount.Text = ds.Tables(0).Rows(0)("amount")
                            End If
                        End If
                    End If
                Case 6
                    Dim txtDCSaleBillID As TextBox
                    Dim ddItems As DropDownList
                    Dim txtItem_DetailId_id As HiddenField
                    txtDCSaleBillID = CType(headerRow.FindControl("txt_DCSaleBillID"), TextBox)
                    ddItems = CType(headerRow.FindControl("dd_Item_DetailId"), DropDownList)

                    If (txtChangeIndex.Text = "1") Then
                        Dim dt As New DataTable
                        dt = fn_GetItems("sp_00175_S_DCSaleBillItems", "@DCSaleBillID", txtDCSaleBillID.Text)
                        txtChangeIndex.Text = "-1"
                        If Not dt Is Nothing Then
                            txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
                            DBAC.sb_SelectInAssign(ddItems, "Name", "DCSaleBillDetailID", dt)
                            If (dt.Rows.Count > 0) Then
                                ddItems.Attributes.Remove("disabled")
                                txtPartnumber.Attributes.Add("disabled", True)
                            End If
                        End If
                    End If

                    If (txtChangeIndex.Text = "2") Then
                        txtItem_DetailId_id = CType(headerRow.FindControl("txt_Item_DetailId_id"), HiddenField)
                        txtItem_DetailId_id.Value = ddItems.SelectedItem.Value

                        Dim ds As DataSet = New DataSet()
                        ds = DBAC.fn_sp_DataSet("sp_00176_S_DCSaleBillItemsDet", DBAC.fn_concat("DCSaleBillDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddItems.SelectedItem.Value, 0))
                        txtChangeIndex.Text = "-1"
                        If Not ds Is Nothing Then
                            If (ds.Tables(0).Rows.Count > 0) Then
                                txtPartnumber.Text = ds.Tables(0).Rows(0)("partnumber")
                                txt_Itemid.Value = ds.Tables(0).Rows(0)("itemid")
                                txt_Rate.Text = ds.Tables(0).Rows(0)("rate")
                                txt_uom.Text = ds.Tables(0).Rows(0)("uomname")
                                txt_uomid.Value = ds.Tables(0).Rows(0)("uomid")
                                txt_Qty.Text = ds.Tables(0).Rows(0)("quantity")
                                txt_Amount.Text = ds.Tables(0).Rows(0)("amount")
                            End If
                        End If
                    End If
                Case 7 ' Proforma Invoice
                    Dim txtIDisPer As TextBox = CType(headerRow.FindControl("txt_IDisPer"), TextBox)
                    Dim txtSaleRate As TextBox = CType(headerRow.FindControl("txt_SaleRate"), TextBox)
                    txtUOMScale = CType(headerRow.FindControl("txt_UOMScale"), HiddenField)
                    Dim txtCDisPer As TextBox = CType(headerRow.FindControl("txt_CDisPer"), TextBox)
                    Dim txtcustomerid As HiddenField = CType(Me.Parent.FindControl("hidcustomerid"), HiddenField)
                    Dim txtdate As TextBox = CType(Me.Parent.FindControl("txtDate"), TextBox)

                    Dim ds As DataSet = New DataSet()
                    Dim strparam As String
                    strparam = DBAC.fn_concat("itemcode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtPartnumber.Text, 1) & _
                                                DBAC.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1) & _
                                                DBAC.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, txtcustomerid.Value, 1) & _
                                                DBAC.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtdate.Text, 0)

                    ds = DBAC.fn_sp_DataSetTblNm("sp_00448_S_ItemsDet", strparam, "ItD")
                    txtChangeIndex.Text = "-1"
                    If Not ds Is Nothing Then
                        If (ds.Tables("itd").Rows.Count > 0) Then
                            txtItem.Text = ds.Tables("itd").Rows(0)("itemname")
                            txt_Itemid.Value = ds.Tables("itd").Rows(0)("itemid")
                            txt_Rate.Text = ds.Tables("itd").Rows(0)("rate")
                            txtSaleRate.Text = ds.Tables("itd").Rows(0)("salerate")
                            txtIDisPer.Text = ds.Tables("itd").Rows(0)("IDisPer")
                            txtCDisPer.Text = ds.Tables("itd1").Rows(0)("CDisPer")
                            txt_uom.Text = ds.Tables("itd").Rows(0)("uomname")
                            txt_uomid.Value = ds.Tables("itd").Rows(0)("uomid")
                            txt_Qty.Text = 0
                        End If
                    End If
            End Select
          Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Function fn_GetItems(ByVal strSQL As String, ByVal strParamNm As String, ByVal strParamVal As String) As DataTable
        Try
            Dim ds As DataSet = New DataSet()
            ds = DBAC.fn_sp_DataSet(strSQL, DBAC.fn_concat(strParamNm, DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strParamVal, 0))
            If Not ds Is Nothing Then
                Return ds.Tables(0)
            Else
                Return Nothing
            End If
        Catch ex As Exception
            Return Nothing
        End Try

    End Function
    Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean)
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            SECONDLEVEL.bolAfterGridLoadCancel = True
            Dim dt As DataTable
            Dim intPurchaseIndex As Int16
            intPurchaseIndex = Session("PurchaseIndex")
            Dim GridViewbtnAdd As Button = CType(Me.SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
            GridViewbtnAdd.Attributes.Add("onclick", "return fnGridValidate()")

            Select Case intPurchaseIndex
                Case 1 ' Purchase Order 
                    Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
                    txtqty.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
                    Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
                    txt_Rate.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")

                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        Dim ds As DataSet
                        ds = DBAC.fn_sp_DataSet("SP_00165_S_tmPurchaseOrder", DBAC.fn_concat("PurchaseOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("id"), 0))
                        dt = ds.Tables(1)
                        Session("SessPO") = dt
                        Me.SECONDLEVEL.GridViewDataBind("SessPO")
                        'If (dt.Rows.Count >= 1) Then
                        '    Me.SECONDLEVEL.GridHeader()
                        'End If
                    End If
                Case 2 ' DC Purchase 

                    Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
                    txtqty.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")

                    Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
                    txt_Rate.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
                    If (Request.QueryString("id") <> "0") Then
                        Dim ds As DataSet
                        Dim strparam As String = DBAC.fn_concat("DCPurchaseID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("id"), 0)
                        ds = DBAC.fn_sp_DataSet("SP_00367_S_DCPurchase", strparam)


                        dt = ds.Tables(1)
                        Session("SessDC") = dt
                        GVIdeaGrid.DataSource = Session("SessDC")
                        GVIdeaGrid.DataBind()
                        If (GVIdeaGrid.Rows.Count >= 1) Then
                            Me.SECONDLEVEL.GridHeader()
                        End If
                    End If
                Case 3 ' Purchase Bill
                    Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
                    txtqty.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
                    Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
                    txt_Rate.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
                    If (Request.QueryString("id") <> "0") Then
                        Dim ds As DataSet
                        ds = DBAC.fn_sp_DataSet("SP_00389_S_DCPurchaseBills", DBAC.fn_concat("DCPurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("id"), 0))
                        dt = ds.Tables(1)
                        Session("SessPurBill") = dt
                        GVIdeaGrid.DataSource = Session("SessPurBill")
                        GVIdeaGrid.DataBind()
                        If (GVIdeaGrid.Rows.Count >= 1) Then
                            Me.SECONDLEVEL.GridHeader()
                        End If
                    End If
                Case 4
                    Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
                    txtqty.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
                    Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
                    txt_Rate.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        Dim ds As DataSet
                        Dim strparam As String = DBAC.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("id"), 0)
                        ds = DBAC.fn_sp_DataSet("SP_00396_S_MTPurReceipt", strparam)
                        dt = ds.Tables(1)
                        Session("SessPurReceipt") = dt
                        GVIdeaGrid.DataSource = Session("SessPurReceipt")
                        GVIdeaGrid.DataBind()
                        If (GVIdeaGrid.Rows.Count >= 1) Then
                            Me.SECONDLEVEL.GridHeader()
                        End If
                    End If
                Case 5
                    Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
                    txtqty.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
                    Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
                    txt_Rate.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
                    Dim ds As DataSet
                    Dim strparam As String
                    If (Request.QueryString("id") <> "0") Then
                        strparam = ""
                        strparam = DBAC.fn_concat("PurchaseReturnid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("id"), 0)
                        Dim cbo_against As DropDownList = CType(Me.Parent.FindControl("cboAgainst"), DropDownList)
                        ds = DBAC.fn_sp_DataSetTblNm("SP_00415_S_PurRetItemDet", strparam, "PurRet")
                        If cbo_against.SelectedValue = 2 Then
                            dt = ds.Tables(1)
                        ElseIf cbo_against.SelectedValue = 1 Then
                            dt = ds.Tables(2)
                        End If

                        If dt.Rows.Count > 0 Then
                            Session("SessPurRet") = dt
                            GVIdeaGrid.DataSource = Session("SessPurRet")
                            GVIdeaGrid.DataBind()
                            If (GVIdeaGrid.Rows.Count >= 1) Then
                                Me.SECONDLEVEL.GridHeader()
                            End If
                        End If
                    End If
                Case 7
                    'Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
                    'txtqty.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
                    'Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
                    'txt_Rate.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
                    'If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                    '    Dim ds As DataSet
                    '    Dim strparam As String = DBAC.fn_concat("DCPurchaseReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("id"), 0)
                    '    ds = DBAC.fn_sp_DataSet("SP_00373_S_MTPurret", strparam)
                    '    dt = ds.Tables(1)
                    '    If dt.Rows.Count > 0 Then
                    '        Session("SessPurReturn") = dt
                    '        GVIdeaGrid.DataSource = Session("SessPurReturn")
                    '        GVIdeaGrid.DataBind()
                    '        If (GVIdeaGrid.Rows.Count >= 1) Then
                    '            Me.SECONDLEVEL.GridHeader()
                    '        End If
                    '    End If
                    'End If
                    Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
                    txtqty.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
                    Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
                    txt_Rate.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        Dim ds As DataSet
                        Dim strparam As String = DBAC.fn_concat("DCPurchaseReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("id"), 0)
                        ds = DBAC.fn_sp_DataSet("SP_00373_S_MTPurret", strparam)
                        dt = ds.Tables(1)
                        If dt.Rows.Count > 0 Then
                            Session("SessPurReturn") = dt
                            GVIdeaGrid.DataSource = Session("SessPurReturn")
                            GVIdeaGrid.DataBind()
                            If (GVIdeaGrid.Rows.Count >= 1) Then
                                Me.SECONDLEVEL.GridHeader()
                            End If
                        End If
                    End If

            End Select
            Dim intSalesIndex As Int16
            intSalesIndex = Session("SalesIndex")
            Select Case intSalesIndex
                Case 1 ' Sales Order 

                    Dim btn_Item As Button = CType(headerRow.FindControl("btn_Item"), Button)
                    btn_Item.Attributes.Add("onclick", "fnOpenPopUp()")
                    Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
                    txtqty.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
                    Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
                    txt_Rate.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
                    Dim dt1 As New DataTable
                    dt1 = CType(Session("SessSO"), DataTable)
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        If (Session("SalesOrderflag") <> Nothing) Then
                            Session("SalesOrderflag") = Nothing
                            Dim ds As DataSet
                            ds = DBAC.fn_sp_DataSet("SP_00424_S_tmSalesOrder", DBAC.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("id"), 0))

                            dt = ds.Tables(1)
                            Session("SessSO") = dt
                            GVIdeaGrid.DataSource = Session("SessSO")
                            GVIdeaGrid.DataBind()
                            If (GVIdeaGrid.Rows.Count >= 1) Then
                                Me.SECONDLEVEL.GridHeader()
                            End If
                        Else
                            GVIdeaGrid.DataSource = Session("SessSO")
                            GVIdeaGrid.DataBind()
                            If (GVIdeaGrid.Rows.Count >= 1) Then
                                Me.SECONDLEVEL.GridHeader()
                            End If
                        End If
                    End If

                Case 2
                    Dim hidid As HtmlInputHidden = CType(Me.Parent.FindControl("hidid"), HtmlInputHidden)
                    Dim btn_Item As Button = CType(headerRow.FindControl("btn_Item"), Button)
                    btn_Item.Attributes.Add("onclick", "fnOpenPopUp()")
                    Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
                    txtqty.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
                    Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
                    txt_Rate.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")

                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        Dim ds As DataSet
                        Dim strparam As String = DBAC.fn_concat("DCSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidid.Value, 0)
                        ds = DBAC.fn_sp_DataSetTblNm("SP_00434_S_tmSalesDelivery", strparam, "TMDCSales")
                        dt = ds.Tables("TMDCSales1")
                        Session("SessDCSales") = dt
                        GVIdeaGrid.DataSource = Session("SessDCSales")
                        GVIdeaGrid.DataBind()
                        If (GVIdeaGrid.Rows.Count >= 1) Then
                            Me.SECONDLEVEL.GridHeader()
                        End If
                    End If
                Case 7
                    Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
                    txtqty.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
                    Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
                    txt_Rate.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")

                    Dim txt_IDisPer As TextBox = CType(headerRow.FindControl("txt_IDisPer"), TextBox)
                    txt_IDisPer.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
                    Dim txt_SaleRate As TextBox = CType(headerRow.FindControl("txt_SaleRate"), TextBox)
                    txt_SaleRate.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
                    Dim txt_CDisPer As TextBox = CType(headerRow.FindControl("txt_CDisPer"), TextBox)
                    txt_CDisPer.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")

                    If Not Request.QueryString("id") Is Nothing Then
                        If (Request.QueryString("id") <> "0") Then
                            Dim ds As DataSet
                            Dim astrData As New ArrayList
                            Dim astrSql As New ArrayList
                            Dim astrNme As New ArrayList


                            astrData.Add(DBAC.fn_concat("ProformaInvoiceID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("id"), 0))
                            astrSql.Add("SP_00444_S_ProformaInvoices")
                            astrNme.Add("SelPI")


                            ds = DBAC.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)


                            dt = ds.Tables("SelPI1")
                            Session("SessPI") = dt
                            GVIdeaGrid.DataSource = Session("SessPI")
                            GVIdeaGrid.DataBind()
                            If (GVIdeaGrid.Rows.Count >= 1) Then
                                Me.SECONDLEVEL.GridHeader()
                            End If
                        End If
                    End If
            End Select
            LoadTaxGrid()
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try

    End Sub
    Sub AfterRowAdd(ByVal intRowIndex As Int16)
        LoadTaxGrid()
    End Sub
    Sub BeforeRowAdd(ByVal intRow As Int16, ByRef Cancel As Boolean)


        Try

            Cancel = True

            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim lbl As Label = CType(SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbl.Text = ""
            If (Session("PurchaseIndex") = "1") Then
                Dim txtitemid As HiddenField = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
                Dim dt As DataTable = CType(Session("sesspo"), DataTable)
                Dim dr() As DataRow
                dr = dt.Select("ItemId=" & txtitemid.Value)
                If (dr.Length >= 1) Then
                    Cancel = False
                    lbl.Text = "Item - Duplication"
                    'If (dt.Rows.Count >= 1) Then
                    '    Me.SECONDLEVEL.GridHeader()
                    'End If
                End If
            ElseIf (Session("SalesIndex") = "1") Then
                Dim txtitemid As HiddenField = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
                Dim dt As DataTable = CType(Session("sessso"), DataTable)
                Dim dr() As DataRow
                dr = dt.Select("ItemId=" & txtitemid.Value)
                If (dr.Length >= 1) Then
                    Cancel = False
                    lbl.Text = "Item - Duplication"
                    'If (dt.Rows.Count >= 1) Then
                    '    Me.SECONDLEVEL.GridHeader()
                    'End If
                End If
            End If
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    
    Sub BeforeRowEdit(ByVal intRow As Int16, ByRef Cancel As Boolean)
        Try
            Cancel = True
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim intPurchaseIndex As Int16
            intPurchaseIndex = Session("PurchaseIndex")
            Select Case intPurchaseIndex
                Case 1
                    Dim usrAMDVC As UserControl
                    Dim hidRightsRate As HiddenField
                    Dim hidRightsQty As HiddenField

                    Dim txt_Rate As TextBox
                    Dim txt_Qty As TextBox



                    usrAMDVC = Me.Parent.FindControl("AMDVC")
                    hidRightsRate = usrAMDVC.FindControl("hid_Rate")
                    hidRightsQty = usrAMDVC.FindControl("hid_Qty")
                    txt_Rate = CType(headerRow.FindControl("txt_Rate"), TextBox)
                    txt_Qty = CType(headerRow.FindControl("txt_Qty"), TextBox)


                    If (hidRightsRate.Value.ToLower = "y") Then
                        txt_Rate.Attributes.Remove("disabled")
                    Else
                        txt_Rate.Attributes.Add("disabled", True)
                    End If
                    If (hidRightsQty.Value.ToLower = "y") Then
                        txt_Qty.Attributes.Remove("disabled")
                    Else
                        txt_Qty.Attributes.Add("disabled", True)
                    End If
                Case 2 ' DC Purchase
                    Dim dtDC As DataTable = CType(Session("SessDC"), DataTable)
                    Dim dt As New DataTable
                    ddPOItems = CType(headerRow.FindControl("dd_POItem_PODetailId"), DropDownList)
                    If (dtDC.Rows(intRow)(0) <> "0") Then

                        ddPOItems.Items.Clear()

                        Dim ds As New DataSet
                        Dim arsql, ardata As New ArrayList
                        Dim strparam As String
                        Dim hid_SupplierID As HiddenField = CType(Me.Parent.FindControl("hidsupplier"), HiddenField)
                        strparam = DBAC.fn_concat("NO", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtDC.Rows(intRow)("PONo"), 1)
                        strparam &= DBAC.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
                        strparam &= DBAC.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
                        strparam &= DBAC.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_SupplierID.Value, 0)
                        ds = DBAC.fn_sp_DataSetTblNm("sp_00371_S_PurOrderItems", strparam, "DCP")

                        dt = ds.Tables("DCP")

                        DBAC.sb_SelectInAssign(ddPOItems, "Name", "PurchaseOrderDetailID", dt)
                    Else
                        ddPOItems.Items.Clear()
                        Dim lst As New ListItem(dtDC.Rows(intRow)("POItem_PODetailId"), dtDC.Rows(intRow)("POItem_PODetailId_Id"))
                        ddPOItems.Items.Insert(0, lst)
                    End If
                Case 3
                    Dim ddDCPurItemPurDetailId As DropDownList
                    Dim dtPurBill As DataTable = CType(Session("SessPurBill"), DataTable)
                    Dim dt As New DataTable
                    ddDCPurItemPurDetailId = CType(headerRow.FindControl("dd_DCPurItem_PurDetailId"), DropDownList)

                    Dim ds As New DataSet
                    Dim arsql, ardata As New ArrayList
                    Dim strparam As String
                    Dim hid_SupplierID As HiddenField = CType(Me.Parent.FindControl("hidsupplier"), HiddenField)
                    strparam = DBAC.fn_concat("NO", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtPurBill.Rows(intRow)("DCNO"), 1)
                    strparam &= DBAC.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
                    strparam &= DBAC.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
                    strparam &= DBAC.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_SupplierID.Value, 0)
                    ds = DBAC.fn_sp_DataSetTblNm("sp_00390_S_DCPurItems", strparam, "DCP")
                    dt = ds.Tables("DCP")
                    DBAC.sb_SelectInAssign(ddDCPurItemPurDetailId, "Name", "DCPurchaseDetailID", dt)
                Case 4
                    Dim dtDC As DataTable = CType(Session("SessPurReceipt"), DataTable)
                    Dim dt As New DataTable
                    ddPOItems = CType(headerRow.FindControl("dd_POItem_PODetailId"), DropDownList)
                    If (dtDC.Rows(intRow)(0) <> "0") Then
                        Dim ds As New DataSet
                        Dim strparam As String = ""
                        strparam = DBAC.fn_concat("PurchaseOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtDC.Rows(intRow)("POID"), 0)
                        ds = DBAC.fn_sp_DataSetTblNm("sp_00400_S_PurOrderItemsup", strparam, "POITDetail")
                        If ds.Tables(0).Rows.Count > 0 Then
                            DBAC.sb_SelectInAssign(ddPOItems, "Name", "PurchaseOrderDetailID", ds.Tables("POITDetail"))
                        End If
                    End If
                Case 5
                    Dim ddItemDetailId As DropDownList
                    Dim strparam As String = ""
                    Dim ds As DataSet = New DataSet
                    Dim dtPurRet As DataTable = CType(Session("SessPurRet"), DataTable)
                    Dim dt As New DataTable

                    Dim cbo_against As DropDownList = CType(Me.Parent.FindControl("cboAgainst"), DropDownList)
                    ddItemDetailId = CType(headerRow.FindControl("dd_Item_DetailId"), DropDownList)

                    strparam = DBAC.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtPurRet.Rows(intRow)("NO"), 1)
                    strparam &= DBAC.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("Branchid"), 1)
                    strparam &= DBAC.fn_concat("year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("Finyear"), 1)
                    Dim hid_Supplier As HtmlInputHidden = CType(Me.Parent.FindControl("hidSupplierID"), HtmlInputHidden)
                    strparam &= DBAC.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_Supplier.Value, 0)

                    If cbo_against.SelectedValue = "2" Then
                        ds = DBAC.fn_sp_DataSetTblNm("sp_00413_S_PurReceiptItems", strparam, "PurRet")
                        DBAC.sb_SelectInAssign(ddItemDetailId, "Name", "PurchaseReceiptDetailID", ds.Tables("PurRet"))
                    ElseIf cbo_against.SelectedValue = "1" Then
                        ds = DBAC.fn_sp_DataSetTblNm("sp_00418_S_PurBillItems", strparam, "PurRetPB")
                        DBAC.sb_SelectInAssign(ddItemDetailId, "Name", "PurchaseReceiptDetailID", ds.Tables("PurRetPB"))
                    End If
                Case 7
                    'Dim ddDCPurItemPurDetailId1 As DropDownList
                    'Dim dtPurRet As DataTable = CType(Session("SessPurReturn"), DataTable)
                    'Dim dt As New DataTable
                    'ddDCPurItemPurDetailId1 = CType(headerRow.FindControl("dd_DCPurItem_PurDetailId"), DropDownList)
                    'ddDCPurItemPurDetailId1.Items.Clear()
                    'If (dtPurRet.Rows(intRow)(0) <> "0") Then
                    '    Dim ds As New DataSet
                    '    Dim arsql, ardata As New ArrayList
                    '    Dim strparam As String
                    '    strparam = DBAC.fn_concat("dcpurchaseid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtPurRet.Rows(intRow)("DCPurchaseID"), 0)
                    '    ds = DBAC.fn_sp_DataSetTblNm("sp_00379_S_DCPurReturnableItemsup", strparam, "DCPRetItems")
                    '    If ds.Tables(0).Rows.Count > 0 Then
                    '        DBAC.sb_SelectInAssign(ddDCPurItemPurDetailId1, "Name", "DCPurchaseDetailID", ds.Tables(0))
                    '    End If
                    'End If


                    Dim ddDCPurItemPurDetailId1 As DropDownList
                    Dim dtPurRet As DataTable = CType(Session("SessPurReturn"), DataTable)
                    Dim dt As New DataTable
                    ddDCPurItemPurDetailId1 = CType(headerRow.FindControl("dd_DCPurItem_PurDetailId"), DropDownList)
                    ddDCPurItemPurDetailId1.Items.Clear()
                    If (dtPurRet.Rows(intRow)(0) <> "0") Then
                        Dim ds As New DataSet
                        Dim arsql, ardata As New ArrayList
                        Dim strparam As String
                        strparam = DBAC.fn_concat("dcpurchaseid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtPurRet.Rows(intRow)("DCPurchaseID"), 0)
                        ds = DBAC.fn_sp_DataSetTblNm("sp_00379_S_DCPurReturnableItemsup", strparam, "DCPRetItems")
                        If ds.Tables(0).Rows.Count > 0 Then
                            DBAC.sb_SelectInAssign(ddDCPurItemPurDetailId1, "Name", "DCPurchaseDetailID", ds.Tables(0))
                        End If
                    End If



            End Select
            Dim intSaleIndex As Int16
            intSaleIndex = Session("SalesIndex")
            Select Case intSaleIndex
                Case 2
                    Dim ddItems As DropDownList
                    Dim dtDCSales As DataTable = CType(Session("SessDCSales"), DataTable)
                    Dim dt As New DataTable
                    ddItems = CType(headerRow.FindControl("dd_SOItem_SODetailId"), DropDownList)
                    ddItems.Items.Clear()
                    dt = fn_GetItems("sp_00171_S_SalesOrderItems", "@no", dtDCSales.Rows(intRow)("SONO"))
                    DBAC.sb_SelectInAssign(ddItems, "Name", "SaleOrderDetailID", dt)
                Case 3
                    Dim ddItems As DropDownList
                    Dim dtDCSales As DataTable = CType(Session("SessDCSalesRet"), DataTable)
                    Dim dt As New DataTable
                    ddItems = CType(headerRow.FindControl("dd_DCSItem_DetailId"), DropDownList)
                    ddItems.Items.Clear()
                    dt = fn_GetItems("sp_00178_S_SalesOrderItems", "@no", dtDCSales.Rows(intRow)("DCSaleNo"))
                    DBAC.sb_SelectInAssign(ddItems, "Name", "DCSaleDetailID", dt)
                Case 4
                    Dim ddItems As DropDownList
                    Dim dtSaleInvoice As DataTable = CType(Session("SessSaleInvoice"), DataTable)
                    Dim dt As New DataTable
                    ddItems = CType(headerRow.FindControl("dd_SOItem_SODetailId"), DropDownList)
                    ddItems.Items.Clear()
                    dt = fn_GetItems("sp_00171_S_SalesOrderItems", "@SaleOrderID", dtSaleInvoice.Rows(intRow)("SOID"))
                    DBAC.sb_SelectInAssign(ddItems, "Name", "SaleOrderDetailID", dt)
                Case 5
                    Dim ddItems As DropDownList
                    Dim dtSaleRet As DataTable = CType(Session("SessSalesRet"), DataTable)
                    Dim dt As New DataTable
                    ddItems = CType(headerRow.FindControl("dd_InvItem_DetailId"), DropDownList)
                    ddItems.Items.Clear()
                    dt = fn_GetItems("sp_00173_S_SaleItems", "@SaleID", dtSaleRet.Rows(intRow)("InvID"))
                    DBAC.sb_SelectInAssign(ddItems, "Name", "SaleDetailID", dt)
                Case 6
                    Dim ddItems As DropDownList
                    Dim dtSaleRet As DataTable = CType(Session("SessSalesReturn"), DataTable)
                    Dim dt As New DataTable
                    ddItems = CType(headerRow.FindControl("dd_Item_DetailId"), DropDownList)
                    ddItems.Items.Clear()
                    dt = fn_GetItems("sp_00175_S_DCSaleBillItems", "@DCSaleBillID", dtSaleRet.Rows(intRow)("DCSaleBillID"))
                    DBAC.sb_SelectInAssign(ddItems, "Name", "DCSaleBillDetailID", dt)
            End Select
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub

    Sub BeforeRowUpdate(ByVal intRow As Int16, ByRef Cancel As Boolean)
        Cancel = True
    End Sub
    Sub AfterRowUpdate(ByVal intRow As Int16)
        LoadTaxGrid()
    End Sub
    Sub AfterRowEdit(ByVal intRow As Int16)
        LoadTaxGrid()
    End Sub
    Sub BeforeRowDelete(ByVal intRow As Int16, ByRef Cancel As Boolean)

        Try
            Cancel = True

            If (Session("PurchaseIndex") = "2") Then
                Dim dtDC As DataTable = CType(Session("SessDC"), DataTable)
                If dtDC.Rows(intRow)("Delflg") = 0 Then
                    Cancel = True
                Else

                    Cancel = False
                End If
            End If

            If (Session("SalesIndex") = "1") Then
                Dim dt As DataTable = CType(Session("SessSO"), DataTable)
                If dt.Rows(intRow)("AllowDeletion") = 0 Then
                    Cancel = True
                Else
                    Cancel = False
                End If
            End If
            '  LoadTaxGrid()
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try


    End Sub
    Sub BeforeColumnEdit(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String)
        Dim intSaleIndex As Int16
        intSaleIndex = Session("SalesIndex")
        Select Case intSaleIndex
            Case 2
                If (intCol = 3 And Value.Trim = "-1") Then
                    Value = "-1"
                End If
        End Select
    End Sub
    Sub BeforeColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String)
        Dim intSaleIndex As Int16
        intSaleIndex = Session("SalesIndex")
        Select Case intSaleIndex
            Case 2
                If (intCol = 2 And (Value = "-1" Or Value.ToUpper = "SELECT")) Then
                    Value = ""
                End If
        End Select
    End Sub
    Sub AfterColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByVal Value As String)
    End Sub
    Sub ControlClear(ByRef Cancel As Boolean)
        Cancel = True
    End Sub
    Sub AfterRowDelete(ByVal RowIndex As Short)
        LoadTaxGrid()
    End Sub
    Public Sub LoadTaxGrid()
        Try
            If (Session("PurchaseIndex") = "3") Then

                Dim chkvat As CheckBox = CType(Me.Parent.FindControl("chkIsVat"), CheckBox)
                Dim cbovat As DropDownList = CType(Me.Parent.FindControl("cboTax"), DropDownList)
                Dim dtPurBill As DataTable = CType(Session("SessPurBill"), DataTable)
                Dim gvtax As GridView = CType(Me.Parent.FindControl("gvtax"), GridView)
                Dim pnltax As UpdatePanel = CType(Me.Parent.FindControl("pnltax"), UpdatePanel)
                Dim hidpb As HiddenField = CType(Me.Parent.FindControl("hidpb"), HiddenField)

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
                dt.Columns.Add("DCPurchaseBillTaxID", GetType(Integer))
                dt.Columns.Add("ICURRENT_AMD", GetType(Char))

                If hidpb.Value <> "0" Then

                    If chkvat.Checked = True Then

                        Dim Dv As New Data.DataView
                        Dv = dtPurBill.DefaultView
                        Dv.RowFilter = "ICURRENT_AMD<>'D'"
                        For intcnt = 0 To Dv.Count - 1
                            If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
                                If Col.Contains(CStr(Dv(intcnt)("TaxID"))) = False Then
                                    Col.Add(Dv(intcnt)("Amount") & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                                Else
                                    Dim strItem As String = Col.Item(CStr(Dv(intcnt)("TaxID")))
                                    Dim strSplit As String() = strItem.Split("~")
                                    decAmt = Dv(intcnt)("Amount") + CDec(strItem(0).ToString)
                                    Col.Remove(CStr(Dv(intcnt)("TaxID")))
                                    Col.Add(decAmt & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                                End If
                            End If
                        Next

                        Dim dtPurBillTax As DataTable = CType(Session("PurBillTax"), DataTable)
                        Dim intj As Integer

                        For intj = 0 To dtPurBillTax.Rows.Count - 1
                            If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
                                dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                dtPurBillTax.AcceptChanges()
                            Else
                                Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                                Dim strSplit As String() = strItem.Split("~")
                                dtPurBillTax.Rows(intj)("Ass.Value") = CDec(strSplit(0).ToString)
                                dtPurBillTax.Rows(intj)("Amount") = CDec(strSplit(0).ToString) + ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString))
                                dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                                dtPurBillTax.AcceptChanges()
                            End If

                        Next

                        For intcnt = 1 To Col.Count

                            Dim strItem As String = Col.Item(intcnt).ToString
                            Dim strSplit As String() = strItem.Split("~")
                            Dim DvTaxAdd As New Data.DataView

                            DvTaxAdd = dtPurBillTax.DefaultView
                            DvTaxAdd.RowFilter = "TaxID=" & CInt(strSplit(2).ToString)

                            If DvTaxAdd.Count = 0 Then
                                dr = dtPurBillTax.NewRow
                                dr("%") = CDec(strSplit(1).ToString)
                                dr("Ass.Value") = CDec(strSplit(0).ToString)
                                dr("Amount") = CDec(strSplit(0).ToString) + ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString))
                                dr("TaxID") = CInt(strSplit(2).ToString)
                                dr("DCPurchaseBillTaxID") = 0
                                dr("ICURRENT_AMD") = "I"
                                dtPurBillTax.Rows.Add(dr)
                                dtPurBillTax.AcceptChanges()
                            End If

                        Next

                        dt = dtPurBillTax
                        Session("PurBillTax") = dtPurBillTax


                    Else

                        If cbovat.SelectedValue <> "-1" Then

                            Dim dtPurBillTax As DataTable = CType(Session("PurBillTax"), DataTable)
                            Dim intj As Integer

                            For intj = 0 To dtPurBillTax.Rows.Count - 1
                                dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                dtPurBillTax.AcceptChanges()
                            Next

                            Dim Dv As New Data.DataView
                            Dv = dtPurBill.DefaultView

                            Dv.RowFilter = "ICURRENT_AMD<>'D'"

                            For intcnt = 0 To Dv.Count - 1
                                decAmt = decAmt + Dv(intcnt)("Amount")
                            Next


                            dr = dtPurBillTax.NewRow
                            Dim ds As New DataSet
                            Dim strparam As String = DBAC.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
                            ds = DBAC.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

                            dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                            dr("Ass.Value") = decAmt
                            dr("Amount") = decAmt + ((decAmt / 100) * dr("%"))
                            dr("TaxID") = cbovat.SelectedValue
                            dr("DCPurchaseBillTaxID") = 0
                            dr("ICURRENT_AMD") = "I"
                            dtPurBillTax.Rows.Add(dr)
                            dtPurBillTax.AcceptChanges()
                            Session("PurBillTax") = dtPurBillTax
                            dt = dtPurBillTax

                        End If
                    End If

                Else

                    If chkvat.Checked = True Then

                        For intcnt = 0 To dtPurBill.Rows.Count - 1
                            If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
                                If Col.Contains(CStr(dtPurBill.Rows(intcnt)("TaxID"))) = False Then
                                    Col.Add(dtPurBill.Rows(intcnt)("Amount") & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                Else
                                    Dim strItem As String = Col.Item(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                    Dim strSplit As String() = strItem.Split("~")
                                    decAmt = dtPurBill.Rows(intcnt)("Amount") + CDec(strSplit(0).ToString)
                                    Col.Remove(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                    Col.Add(decAmt & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                End If
                            End If
                        Next

                        dt.Rows.Clear()
                        For intcnt = 1 To Col.Count
                            dr = dt.NewRow
                            Dim strItem As String = Col.Item(intcnt).ToString
                            Dim strSplit As String() = strItem.Split("~")
                            dr("%") = CDec(strSplit(1).ToString)
                            dr("Ass.Value") = CDec(strSplit(0).ToString)
                            dr("Amount") = CDec(strSplit(0).ToString) + ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString))
                            dr("TaxID") = CInt(strSplit(2).ToString)
                            dr("DCPurchaseBillTaxID") = 0
                            dr("ICURRENT_AMD") = "I"
                            dt.Rows.Add(dr)
                            dt.AcceptChanges()
                        Next

                        Session("PurBillTax") = dt

                    Else

                        If cbovat.SelectedValue <> "-1" Then

                            For intcnt = 0 To dtPurBill.Rows.Count - 1
                                If Not IsDBNull(dtPurBill.Rows(intcnt)("Amount")) Then
                                    decAmt = decAmt + dtPurBill.Rows(intcnt)("Amount")
                                End If
                            Next

                            dt.Rows.Clear()
                            dr = dt.NewRow
                            Dim ds As New DataSet
                            Dim strparam As String = DBAC.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
                            ds = DBAC.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

                            dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                            dr("Ass.Value") = decAmt
                            dr("Amount") = decAmt + ((decAmt / 100) * dr("%"))
                            dr("TaxID") = cbovat.SelectedValue
                            dr("DCPurchaseBillTaxID") = 0
                            dr("ICURRENT_AMD") = "I"
                            dt.Rows.Add(dr)
                            dt.AcceptChanges()
                            Session("PurBillTax") = dt

                        End If
                    End If
                End If

                Dim DVFin As New DataView
                DVFin = dt.DefaultView
                DVFin.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U'"
                gvtax.DataSource = DVFin
                gvtax.DataBind()
                pnltax.Update()

            End If
            If (Session("PurchaseIndex") = "5") Then
                Dim chkvat As CheckBox = CType(Me.Parent.FindControl("chkVat"), CheckBox)
                Dim cbovat As DropDownList = CType(Me.Parent.FindControl("cboTax"), DropDownList)
                Dim dtPurBill As DataTable = CType(Session("SessPurRet"), DataTable)
                Dim gvtax As GridView = CType(Me.Parent.FindControl("gvtax"), GridView)
                Dim pnltax As UpdatePanel = CType(Me.Parent.FindControl("pnltax"), UpdatePanel)
                Dim hidpr As HiddenField = CType(Me.Parent.FindControl("hidpr"), HiddenField)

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
                dt.Columns.Add("PurchaseReturnTaxID", GetType(Integer))
                dt.Columns.Add("ICURRENT_AMD", GetType(Char))

                If hidpr.Value <> "0" Then

                    If chkvat.Checked = True Then

                        Dim Dv As New Data.DataView

                        Dv = dtPurBill.DefaultView

                        Dv.RowFilter = "ICURRENT_AMD<>'D' and ICURRENT_AMD<>'X' "
                        For intcnt = 0 To Dv.Count - 1
                            If Col.Contains(CStr(Dv(intcnt)("TaxID"))) = False Then
                                Col.Add(Dv(intcnt)("Amount") & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                            Else
                                Dim strItem As String = Col.Item(CStr(Dv(intcnt)("TaxID")))
                                Dim strSplit As String() = strItem.Split("~")
                                decAmt = Dv(intcnt)("Amount") + CDec(strItem(0).ToString)
                                Col.Remove(CStr(Dv(intcnt)("TaxID")))
                                Col.Add(decAmt & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                            End If
                        Next

                        Dim dtPurBillTax As DataTable = CType(Session("SessPurRet"), DataTable)
                        Dim intj As Integer

                        For intj = 0 To dtPurBillTax.Rows.Count - 1
                            If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
                                dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                dtPurBillTax.AcceptChanges()
                            Else
                                Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                                Dim strSplit As String() = strItem.Split("~")
                                dtPurBillTax.Rows(intj)("Ass.Value") = CDec(strSplit(0).ToString)
                                dtPurBillTax.Rows(intj)("Amount") = CDec(strSplit(0).ToString) + ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString))
                                dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                                dtPurBillTax.AcceptChanges()
                            End If

                        Next

                        For intcnt = 1 To Col.Count

                            Dim strItem As String = Col.Item(intcnt).ToString
                            Dim strSplit As String() = strItem.Split("~")
                            Dim DvTaxAdd As New Data.DataView

                            DvTaxAdd = dtPurBillTax.DefaultView
                            DvTaxAdd.RowFilter = "TaxID=" & CInt(strSplit(2).ToString)

                            If DvTaxAdd.Count = 0 Then
                                dr = dtPurBillTax.NewRow
                                dr("%") = CDec(strSplit(1).ToString)
                                dr("Ass.Value") = CDec(strSplit(0).ToString)
                                dr("Amount") = CDec(strSplit(0).ToString) + ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString))
                                dr("TaxID") = CInt(strSplit(2).ToString)
                                dr("PurchaseReturnTaxID") = 0
                                dr("ICURRENT_AMD") = "I"
                                dtPurBillTax.Rows.Add(dr)
                                dtPurBillTax.AcceptChanges()
                            End If

                        Next

                        dt = dtPurBillTax
                        Session("PurBillTax") = dtPurBillTax


                    Else

                        If cbovat.SelectedValue <> "-1" Then

                            Dim dtPurBillTax As DataTable = CType(Session("SessPurRet"), DataTable)
                            Dim intj As Integer

                            For intj = 0 To dtPurBillTax.Rows.Count - 1
                                dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                dtPurBillTax.AcceptChanges()
                            Next

                            Dim Dv As New Data.DataView
                            Dv = dtPurBill.DefaultView

                            Dv.RowFilter = "ICURRENT_AMD<>'D'"

                            For intcnt = 0 To Dv.Count - 1
                                decAmt = decAmt + Dv(intcnt)("Amount")
                            Next


                            dr = dtPurBillTax.NewRow
                            Dim ds As New DataSet
                            Dim strparam As String = DBAC.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
                            ds = DBAC.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

                            dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                            dr("Ass.Value") = decAmt
                            dr("Amount") = decAmt + ((decAmt / 100) * dr("%"))
                            dr("TaxID") = cbovat.SelectedValue
                            dr("PurchaseReturnTaxID") = 0
                            dr("ICURRENT_AMD") = "I"
                            dtPurBillTax.Rows.Add(dr)
                            dtPurBillTax.AcceptChanges()
                            Session("PurReturnTax") = dtPurBillTax
                            dt = dtPurBillTax

                        End If
                    End If

                Else

                    If chkvat.Checked = True Then

                        For intcnt = 0 To dtPurBill.Rows.Count - 1
                            If Col.Contains(CStr(dtPurBill.Rows(intcnt)("TaxID"))) = False Then
                                Col.Add(dtPurBill.Rows(intcnt)("Amount") & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                            Else
                                Dim strItem As String = Col.Item(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                Dim strSplit As String() = strItem.Split("~")
                                decAmt = dtPurBill.Rows(intcnt)("Amount") + CDec(strItem(0).ToString)
                                Col.Remove(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                Col.Add(decAmt & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                            End If
                        Next

                        dt.Rows.Clear()
                        For intcnt = 1 To Col.Count
                            dr = dt.NewRow
                            Dim strItem As String = Col.Item(intcnt).ToString
                            Dim strSplit As String() = strItem.Split("~")
                            dr("%") = CDec(strSplit(1).ToString)
                            dr("Ass.Value") = CDec(strSplit(0).ToString)
                            dr("Amount") = CDec(strSplit(0).ToString) + ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString))
                            dr("TaxID") = CInt(strSplit(2).ToString)
                            dr("PurchaseReturnTaxID") = 0
                            dr("ICURRENT_AMD") = "I"
                            dt.Rows.Add(dr)
                            dt.AcceptChanges()
                        Next

                        Session("PurReturnTax") = dt

                    Else

                        If cbovat.SelectedValue <> "-1" Then

                            For intcnt = 0 To dtPurBill.Rows.Count - 1
                                decAmt = decAmt + dtPurBill.Rows(intcnt)("Amount")
                            Next

                            dt.Rows.Clear()
                            dr = dt.NewRow
                            Dim ds As New DataSet
                            Dim strparam As String = DBAC.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
                            ds = DBAC.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

                            dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                            dr("Ass.Value") = decAmt
                            dr("Amount") = decAmt + ((decAmt / 100) * dr("%"))
                            dr("TaxID") = cbovat.SelectedValue
                            dr("PurchaseReturnTaxID") = 0
                            dr("ICURRENT_AMD") = "I"
                            dt.Rows.Add(dr)
                            dt.AcceptChanges()
                            Session("PurReturnTax") = dt

                        End If
                    End If
                End If

                Dim DVFin As New DataView
                DVFin = dt.DefaultView
                DVFin.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U'"
                gvtax.DataSource = DVFin
                gvtax.DataBind()
                pnltax.Update()
            End If
            If (Session("PurchaseIndex") = "4") Then

                Dim chkvat As CheckBox = CType(Me.Parent.FindControl("chkVat"), CheckBox)
                Dim cbovat As DropDownList = CType(Me.Parent.FindControl("cboTax"), DropDownList)
                Dim dtPurBill As DataTable = CType(Session("SessPurReceipt"), DataTable)
                Dim gvtax As GridView = CType(Me.Parent.FindControl("gvTax"), GridView)
                Dim pnltax As UpdatePanel = CType(Me.Parent.FindControl("pnltax"), UpdatePanel)
                Dim hidpb As HtmlInputHidden = CType(Me.Parent.FindControl("Hidid"), HtmlInputHidden)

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
                dt.Columns.Add("ICURRENT_AMD", GetType(Char))

                If hidpb.Value <> "0" Then

                    If chkvat.Checked = True Then

                        Dim Dv As New Data.DataView
                        Dv = dtPurBill.DefaultView
                        Dv.RowFilter = "ICURRENT_AMD<>'D'"
                        For intcnt = 0 To Dv.Count - 1
                            If Col.Contains(CStr(Dv(intcnt)("TaxID"))) = False Then
                                Col.Add(Dv(intcnt)("Amount") & "~" & Dv(intcnt)("TaxPre") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                            Else
                                Dim strItem As String = Col.Item(CStr(Dv(intcnt)("TaxID")))
                                Dim strSplit As String() = strItem.Split("~")
                                decAmt = Dv(intcnt)("Amount") + CDec(strItem(0).ToString)
                                Col.Remove(CStr(Dv(intcnt)("TaxID")))
                                Col.Add(decAmt & "~" & Dv(intcnt)("TaxPre") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                            End If
                        Next

                        Dim dtPurBillTax As DataTable = CType(Session("purRectax"), DataTable)
                        Dim intj As Integer

                        For intj = 0 To dtPurBillTax.Rows.Count - 1
                            If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
                                dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                dtPurBillTax.AcceptChanges()
                            Else
                                Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                                Dim strSplit As String() = strItem.Split("~")
                                dtPurBillTax.Rows(intj)("Ass.Value") = CDec(strSplit(0).ToString)
                                dtPurBillTax.Rows(intj)("Amount") = CDec(strSplit(0).ToString) + ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString))
                                dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                                dtPurBillTax.AcceptChanges()
                            End If

                        Next

                        For intcnt = 1 To Col.Count

                            Dim strItem As String = Col.Item(intcnt).ToString
                            Dim strSplit As String() = strItem.Split("~")
                            Dim DvTaxAdd As New Data.DataView

                            DvTaxAdd = dtPurBillTax.DefaultView
                            DvTaxAdd.RowFilter = "TaxID=" & CInt(strSplit(2).ToString)

                            If DvTaxAdd.Count = 0 Then
                                dr = dtPurBillTax.NewRow
                                dr("%") = CDec(strSplit(1).ToString)
                                dr("Ass.Value") = CDec(strSplit(0).ToString)
                                dr("Amount") = CDec(strSplit(0).ToString) + ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString))
                                dr("TaxID") = CInt(strSplit(2).ToString)
                                dr("PurchaseReceiptTaxID") = 0
                                dr("ICURRENT_AMD") = "I"
                                dtPurBillTax.Rows.Add(dr)
                                dtPurBillTax.AcceptChanges()
                            End If

                        Next

                        dt = dtPurBillTax
                        Session("purRectax") = dtPurBillTax


                    Else

                        If cbovat.SelectedValue <> "-1" Then

                            Dim dtPurBillTax As DataTable = CType(Session("purRectax"), DataTable)
                            Dim intj As Integer

                            For intj = 0 To dtPurBillTax.Rows.Count - 1
                                dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                dtPurBillTax.AcceptChanges()
                            Next

                            Dim Dv As New Data.DataView
                            Dv = dtPurBill.DefaultView

                            Dv.RowFilter = "ICURRENT_AMD<>'D'"

                            For intcnt = 0 To Dv.Count - 1
                                decAmt = decAmt + Dv(intcnt)("Amount")
                            Next


                            dr = dtPurBillTax.NewRow
                            Dim ds As New DataSet
                            Dim strparam As String = DBAC.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
                            ds = DBAC.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

                            dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                            dr("Ass.Value") = decAmt
                            dr("Amount") = decAmt + ((decAmt / 100) * dr("%"))
                            dr("TaxID") = cbovat.SelectedValue
                            dr("PurchaseReceiptTaxID") = 0
                            dr("ICURRENT_AMD") = "I"
                            dtPurBillTax.Rows.Add(dr)
                            dtPurBillTax.AcceptChanges()
                            Session("purRectax") = dtPurBillTax
                            dt = dtPurBillTax

                        End If
                    End If

                Else

                    If chkvat.Checked = True Then

                        For intcnt = 0 To dtPurBill.Rows.Count - 1
                            If Col.Contains(CStr(dtPurBill.Rows(intcnt)("TaxID"))) = False Then
                                Col.Add(dtPurBill.Rows(intcnt)("Amount") & "~" & dtPurBill.Rows(intcnt)("TaxPre") & "~" & dtPurBill.Rows(intcnt)("TaxID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                            Else
                                Dim strItem As String = Col.Item(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                Dim strSplit As String() = strItem.Split("~")
                                decAmt = dtPurBill.Rows(intcnt)("Amount") + CDec(strItem(0).ToString)
                                Col.Remove(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                Col.Add(decAmt & "~" & dtPurBill.Rows(intcnt)("TaxPre") & "~" & dtPurBill.Rows(intcnt)("TaxID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                            End If
                        Next

                        dt.Rows.Clear()
                        For intcnt = 1 To Col.Count
                            dr = dt.NewRow
                            Dim strItem As String = Col.Item(intcnt).ToString
                            Dim strSplit As String() = strItem.Split("~")
                            dr("%") = CDec(strSplit(1).ToString)
                            dr("Ass.Value") = CDec(strSplit(0).ToString)
                            dr("Amount") = CDec(strSplit(0).ToString) + ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString))
                            dr("TaxID") = CInt(strSplit(2).ToString)
                            dr("PurchaseReceiptTaxID") = 0
                            dr("ICURRENT_AMD") = "I"
                            dt.Rows.Add(dr)
                            dt.AcceptChanges()
                        Next

                        Session("purRectax") = dt

                    Else

                        If cbovat.SelectedValue <> "-1" Then

                            For intcnt = 0 To dtPurBill.Rows.Count - 1
                                decAmt = decAmt + dtPurBill.Rows(intcnt)("Amount")
                            Next

                            dt.Rows.Clear()
                            dr = dt.NewRow
                            Dim ds As New DataSet
                            Dim strparam As String = DBAC.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
                            ds = DBAC.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

                            dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                            dr("Ass.Value") = decAmt
                            dr("Amount") = decAmt + ((decAmt / 100) * dr("%"))
                            dr("TaxID") = cbovat.SelectedValue
                            dr("PurchaseReceiptTaxID") = 0
                            dr("ICURRENT_AMD") = "I"
                            dt.Rows.Add(dr)
                            dt.AcceptChanges()
                            Session("purRectax") = dt

                        End If
                    End If
                End If


                Dim DVFin As New DataView
                DVFin = dt.DefaultView
                DVFin.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U'"
                gvtax.DataSource = DVFin
                gvtax.DataBind()
                pnltax.Update()

            End If

        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try

    End Sub
    Public Sub gridFill()

        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)

            Dim intPurchaseIndex As Int16
            intPurchaseIndex = Session("purchaseindex")
            Select Case intPurchaseIndex
                Case 1 ' Purchase Order 
                    Dim dt As DataTable = CType(Session("SessPO"), DataTable)
                    Dim dr() As DataRow
                    dr = dt.Select(strCurrentMode)
                    If (dr.Length = 1) Then
                        Me.SECONDLEVEL.bolHeaderFlag = False
                        Me.SECONDLEVEL.GridView_DataBind()
                        Me.SECONDLEVEL.GridHeader()
                        GVIdeaGrid.FooterRow.Visible = False
                        GVIdeaGrid.Rows(0).Visible = False
                    Else
                        GVIdeaGrid.DataSource = Session("SessPO")
                        GVIdeaGrid.DataBind()
                        If (GVIdeaGrid.Rows.Count >= 1) Then
                            Me.SECONDLEVEL.GridHeader()
                        End If

                    End If
                Case 2 ' DC Purchase
                    Dim dt As DataTable = CType(Session("SessDC"), DataTable)
                    Dim dr() As DataRow
                    dr = dt.Select(strCurrentMode)
                    If (dr.Length = 1) Then
                        Me.SECONDLEVEL.bolHeaderFlag = False
                        Me.SECONDLEVEL.GridView_DataBind()
                        Me.SECONDLEVEL.GridHeader()
                        GVIdeaGrid.FooterRow.Visible = False
                        GVIdeaGrid.Rows(0).Visible = False
                    Else
                        GVIdeaGrid.DataSource = Session("SessDC")
                        GVIdeaGrid.DataBind()
                        If (GVIdeaGrid.Rows.Count >= 1) Then
                            Me.SECONDLEVEL.GridHeader()
                        End If

                    End If

            End Select

            Dim intSalesIndex As Int16
            intSalesIndex = Session("Salesindex")
            Select Case intSalesIndex
                Case 1 ' Sales Order 
                    Dim dt As DataTable = CType(Session("SessSO"), DataTable)
                    Dim dr() As DataRow
                    dr = dt.Select(strCurrentMode)
                    If (dr.Length = 1) Then
                        Me.SECONDLEVEL.bolHeaderFlag = False
                        Me.SECONDLEVEL.GridView_DataBind()
                        Me.SECONDLEVEL.GridHeader()
                        GVIdeaGrid.FooterRow.Visible = False
                        GVIdeaGrid.Rows(0).Visible = False
                    Else
                        GVIdeaGrid.DataSource = Session("SessSO")
                        GVIdeaGrid.DataBind()
                        If (GVIdeaGrid.Rows.Count >= 1) Then
                            Me.SECONDLEVEL.GridHeader()
                        End If

                    End If

            End Select
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
End Class
