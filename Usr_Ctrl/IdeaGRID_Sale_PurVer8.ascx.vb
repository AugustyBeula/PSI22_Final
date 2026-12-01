Imports System.Xml
Imports System.Data
Partial Class usrctrl_IdeaGRID_Sale_PurVer8
    Inherits System.Web.UI.UserControl
    Dim DBAC As New DBAccess.DBAccess
    Dim ddPOItemSecondLevel As DropDownList
    Dim txtPOId As TextBox
    Dim txtPartnumber As TextBox
    Dim ddPOItems As DropDownList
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

        Dim IntPurchaseIndex As Int16

        'Purchase
        IntPurchaseIndex = Session("PurchaseIndex")
        Select Case IntPurchaseIndex
            Case 1
                Dim sm As ScriptManager = Me.Parent.FindControl("ScriptManager1")
                '    sm.Services.Add("path", "")
                Session("tagNm") = "GD_PurchaseOrder"
                Page.RegisterStartupScript("Purchase Order", "  <script language='JavaScript' src='../js/Grid_POTest.js' type='text/javascript' ></script>")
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
            Case 8
                Session("tagNm") = "GD_SalesOrder"
                Page.RegisterStartupScript("Sales Order", "  <script language='JavaScript' src='../js/Grid_SalesOrder.js' type='text/javascript' ></script>")
        End Select




        'Sales 

        IntPurchaseIndex = Session("SalesIndex")
        Select Case IntPurchaseIndex
            Case 1
                Session("tagNm") = "GD_SalesOrder"
                Page.RegisterStartupScript("Sales Order", "  <script language='JavaScript' src='../js/Grid_SalesOrder.js' type='text/javascript' ></script>")
            Case 2
                Session("tagNm") = "GD_DCSales"
                Page.RegisterStartupScript("Sales Order", "  <script language='JavaScript' src='../js/Grid_DCSales.js' type='text/javascript' ></script>")
            Case 3
                Session("tagNm") = "GD_DCSaleBill"
                Page.RegisterStartupScript("DC Sale Bill", "  <script language='JavaScript' src='jsVer8/Grid_DCSaleBill.js' type='text/javascript' ></script>")
            Case 4
                Session("tagNm") = "GD_SaleInvoice"
                Page.RegisterStartupScript("Sale Invoice", "  <script language='JavaScript' src='jsVer8/Grid_SaleInvoice.js' type='text/javascript' ></script>")
            Case 5
                Session("tagNm") = "GD_SalesReturn_Invoice"
                Page.RegisterStartupScript("Sale Return Invoice", "  <script language='JavaScript' src='jsVer8/Grid_SalesReturnInvoice.js' type='text/javascript' ></script>")
            Case 6
                Session("tagNm") = "GD_SalesReturn_DCBill"
                Page.RegisterStartupScript("Sale Return Bill", "  <script language='JavaScript' src='jsVer8/Grid_SalesReturnBill.js' type='text/javascript' ></script>")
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
 
            DBAC = New DBAccess.DBAccess()
            If (Session("PurchaseIndex") = "1") Then

                If (Session("PurchaseIndexPopup") = True) Then
                    Dim gv As GridView
                    gv = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
                    gv.DataSource = CType(Session("SessPO"), DataTable)
                    gv.DataBind()
                    Session("PurchaseIndexPopup") = False
                    Exit Sub
                End If
                 Dim ds As DataSet = New DataSet()
                ds = DBAC.fn_sp_DataSet("sp_00136_S_ItemsDet", DBAC.fn_concat("itemcode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtPartnumber.Text, 0))
                txtChangeIndex.Text = "-1"
                If Not ds Is Nothing Then
                    If (ds.Tables(0).Rows.Count > 0) Then
                        txtItem.Text = ds.Tables(0).Rows(0)("itemname")
                        txt_Itemid.Value = ds.Tables(0).Rows(0)("itemid")
                        txt_Rate.Text = ds.Tables(0).Rows(0)("rate")
                        txt_uom.Text = ds.Tables(0).Rows(0)("uomname")
                        txt_uomid.Value = ds.Tables(0).Rows(0)("uomid")
                        txt_Qty.Text = 0 'ds.Tables(0).Rows(0)("quantity")
                    End If
                End If
            End If
            If (Session("PurchaseIndex") = "2") Then
                txtPOId = CType(headerRow.FindControl("txt_POID"), TextBox)

                ddPOItems = CType(headerRow.FindControl("dd_POItem_PODetailId"), DropDownList)
                   If (txtChangeIndex.Text = "1") Then
                    Dim dt As New DataTable
                    dt = fn_GetItems("sp_00371_S_PurOrderItems", "@PurchaseOrderID", txtPOId.Text)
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



                 


            End If
            If (Session("PurchaseIndex") = "3") Then ' Purchase Bill
                'Dim txtDCPurchaseID As TextBox
                'Dim ddDCPurItems As DropDownList


                'txtDCPurchaseID = CType(headerRow.FindControl("txt_DCPurchaseID"), TextBox)
                'ddDCPurItems = CType(headerRow.FindControl("dd_DCPurItem_PurDetailId"), DropDownList)
                'If (txtChangeIndex.Text = "1") Then
                '    Dim dt As New DataTable
                '    dt = fn_GetItems("sp_00134_S_DCPurItems", "@sp_00134_S_DCPurItems", txtDCPurchaseID.Text)
                '    txtChangeIndex.Text = "-1"
                '    If Not dt Is Nothing Then
                '        ddDCPurItems.Items.Clear()
                '        DBAC.sb_SelectInAssign(ddDCPurItems, "Name", "DCPurchaseDetailID", dt)
                '        ddDCPurItems.Attributes.Remove("disabled")
                '    End If
                'End If
                'If (txtChangeIndex.Text = "2") Then
                '    Dim ds As DataSet = New DataSet()
                '    ds = DBAC.fn_sp_DataSet("sp_00135_S_DCPurItemsDet", DBAC.fn_concat("@DCPurchaseDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddDCPurItems.SelectedItem.Value, 0))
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
                '        End If
                '    End If
                'End If
                If (Session("PurchaseIndex") = "3") Then ' Purchase Bill
                    Dim txtDCPurchaseID As TextBox
                    Dim ddDCPurItems As DropDownList


                    txtDCPurchaseID = CType(headerRow.FindControl("txt_DCPurchaseID"), TextBox)
                    ddDCPurItems = CType(headerRow.FindControl("dd_DCPurItem_PurDetailId"), DropDownList)
                    If (txtChangeIndex.Text = "1") Then
                        Dim dt As New DataTable
                        dt = fn_GetItems("sp_00390_S_DCPurItems", "@sp_00134_S_DCPurItems", txtDCPurchaseID.Text)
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

                  
                End If
            End If

            If (Session("PurchaseIndex") = "4") Then 'Purchase Receipt
                'txtPOId = CType(headerRow.FindControl("txt_POID"), TextBox)
                'ddPOItems = CType(headerRow.FindControl("dd_POItem_PODetailId"), DropDownList)
                'If (txtChangeIndex.Text = "1") Then
                '    Dim dt As New DataTable
                '    dt = fn_GetItems("sp_00131_S_PurOrderItems", "@PurchaseOrderID", txtPOId.Text)
                '    txtChangeIndex.Text = "-1"
                '    If Not dt Is Nothing Then
                '        txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
                '        DBAC.sb_SelectInAssign(ddPOItems, "Name", "PurchaseOrderDetailID", dt)
                '        If (dt.Rows.Count > 0) Then
                '            ddPOItems.Attributes.Remove("disabled")
                '            txtPartnumber.Attributes.Add("disabled", True)
                '        End If
                '    End If
                'End If
                'If (txtChangeIndex.Text = "2") Then
                '    Dim ds As DataSet = New DataSet()
                '    ds = DBAC.fn_sp_DataSet("sp_00132_S_POItemsDet", DBAC.fn_concat("PurchaseOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddPOItems.SelectedItem.Value, 0))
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
                '        End If

                '    End If
                'End If
                txtPOId = CType(headerRow.FindControl("txt_PONo"), TextBox)
                ddPOItems = CType(headerRow.FindControl("dd_POItem_PODetailId"), DropDownList)
                If (txtChangeIndex.Text = "1") Then
                    Dim ds As New DataSet
                    Dim strparam As String = ""
                    Dim ArSQL As ArrayList = New ArrayList()
                    Dim ArParam As ArrayList = New ArrayList()
                    Dim AlTabname As ArrayList = New ArrayList
                    '     Session("BranchID") = 1
                    '        Session("FinYear") = 2008
                    strparam = DBAC.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, txtPOId.Text, 1)
                    strparam &= DBAC.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
                    strparam &= DBAC.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
                    strparam &= DBAC.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 7, 0)
                    'strparam &= DBAC.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("Supplierid"), 0)
                    ArSQL.Add("sp_00394_S_PurOrderItems")
                    AlTabname.Add("txPurchaseOrders")
                    ArParam.Add(strparam)
                    ds = DBAC.fn_sp_DataSetTblNm(ArSQL, ArParam, AlTabname)
                    If Not ds Is Nothing Then
                        If (ds.Tables(0).Rows.Count > 0) Then
                            txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
                            Dim hidPoID As HiddenField = CType(headerRow.FindControl("txt_POID"), HiddenField)
                            hidPoID.Value = ds.Tables(0).Rows(0)("PurchaseOrderID")
                            Dim hidTaxID As HiddenField = CType(headerRow.FindControl("txt_TaxPre"), HiddenField)
                            hidTaxID.Value = ds.Tables(0).Rows(0)("Tax")
                            DBAC.sb_SelectInAssign(ddPOItems, "Name", "PurchaseOrderDetailID", ds.Tables(0))
                            If (ds.Tables(0).Rows.Count > 0) Then
                                ddPOItems.Attributes.Remove("disabled")
                                txtPartnumber.Attributes.Add("disabled", True)
                            End If
                        End If
                    End If
                End If
                If (txtChangeIndex.Text = "2") Then
                    Dim ds As DataSet = New DataSet()
                    ds = DBAC.fn_sp_DataSet("sp_00395_S_POItemsDet", DBAC.fn_concat("PurchaseOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddPOItems.SelectedItem.Value, 0))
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
            End If
            If (Session("PurchaseIndex") = "7") Then 'DC  Purchase Return
                'Dim txtDCPurchaseID As TextBox
                'Dim ddDCPurItemPurDetailId As DropDownList

                'txtDCPurchaseID = CType(headerRow.FindControl("txt_DCPurchaseID"), TextBox)
                'ddDCPurItemPurDetailId = CType(headerRow.FindControl("dd_DCPurItem_PurDetailId"), DropDownList)
                'If (txtChangeIndex.Text = "1") Then
                '    Dim dt As New DataTable
                '    dt = fn_GetItems("sp_00134_S_DCPurItems", "@DCPurchaseID ", txtDCPurchaseID.Text)
                '    txtChangeIndex.Text = "-1"
                '    If Not dt Is Nothing Then
                '        txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
                '        DBAC.sb_SelectInAssign(ddDCPurItemPurDetailId, "Name", "DCPurchaseDetailID", dt)
                '        If (dt.Rows.Count > 0) Then
                '            ddDCPurItemPurDetailId.Attributes.Remove("disabled")
                '            txtPartnumber.Attributes.Add("disabled", True)
                '        End If
                '    End If
                'End If
                'If (txtChangeIndex.Text = "2") Then
                '    Dim ds As DataSet = New DataSet()
                '    ds = DBAC.fn_sp_DataSet("sp_00135_S_DCPurItemsDet", DBAC.fn_concat("DCPurchaseDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddDCPurItemPurDetailId.SelectedItem.Value, 0))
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

                '        End If
                '    End If
                'End If
                Dim txtDCPurchaseNo As TextBox
                Dim ddDCPurItemPurDetailId As DropDownList
                txtDCPurchaseNo = CType(headerRow.FindControl("txt_DCPurchaseNo"), TextBox)
                ddDCPurItemPurDetailId = CType(headerRow.FindControl("dd_DCPurItem_PurDetailId"), DropDownList)
                If (txtChangeIndex.Text = "1") Then
                    Dim ds As New DataSet
                    Dim arsql, ardata As New ArrayList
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
                    Dim ds As DataSet = New DataSet()
                    ds = DBAC.fn_sp_DataSet("sp_00377_S_DCPurRetReableItemsDet", DBAC.fn_concat("DCPurchaseDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddDCPurItemPurDetailId.SelectedItem.Value, 0))
                    txtChangeIndex.Text = "-1"
                    If Not ds Is Nothing Then
                        If (ds.Tables(0).Rows.Count > 0) Then
                            Dim hid_Returnableqty As HiddenField = CType(headerRow.FindControl("txt_returnableqty"), HiddenField)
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
            End If

            If (Session("PurchaseIndex") = "5") Then ' Purchase Return  

                Dim txtNO As TextBox
                Dim txtID As TextBox
                Dim ddItems As DropDownList
                txtNO = CType(headerRow.FindControl("txt_NO"), TextBox)
                ddItems = CType(headerRow.FindControl("dd_Item_DetailId"), DropDownList)
                If (txtChangeIndex.Text = "1") Then
                    Dim dt As New DataTable
                    Dim ds As New DataSet

                    Dim strparam As String = ""


                    strparam = DBAC.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, txtNO.Text, 1)
                    strparam &= DBAC.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 2, 1)
                    strparam &= DBAC.fn_concat("year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 2008, 1)
                    strparam &= DBAC.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)

                    ds = DBAC.fn_sp_DataSetTblNm("sp_00413_S_PurReceiptItems", strparam, "Items")

                    txtChangeIndex.Text = "-1"
                    If Not ds Is Nothing Then
                        If (ds.Tables("items").Rows.Count > 0) Then
                            DBAC.sb_SelectInAssign(ddItems, "Name", "PurchaseReceiptDetailID", ds.Tables(0))
                            ddItems.Attributes.Remove("disabled")
                            'assign it"
                        End If
                    End If
                End If
                If (txtChangeIndex.Text = "2") Then
                    Dim txt_taxpercent As HiddenField
                    Dim txt_taxid As HiddenField
                    Dim txt_returnableqty As HiddenField
                    Dim txtDetailId As HiddenField

                    txtDetailId = CType(headerRow.FindControl("txt_DetailId"), HiddenField)
                    txt_taxpercent = CType(headerRow.FindControl("txt_taxpercent"), HiddenField)
                    txt_taxid = CType(headerRow.FindControl("txt_taxid"), HiddenField)
                    txt_returnableqty = CType(headerRow.FindControl("txt_returnableqty"), HiddenField)

                    txtDetailId.Value = ddItems.SelectedItem.Value


                    Dim ds As DataSet = New DataSet()
                    ds = DBAC.fn_sp_DataSet("sp_00416_S_PurReceiptItemsDet", DBAC.fn_concat("@PurchaseReceiptDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddItems.SelectedItem.Value, 0))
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
                            '    txt_taxid.Value = ds.Tables(0).Rows(0)("TaxID")
                            txt_returnableqty.Value = ds.Tables(0).Rows(0)("returnableQty")
                        End If
                    End If



                End If
            End If

            'If (Session("PurchaseIndex") = "6") Then ' Purchase Return Against Purchase Bill
            '    Dim txtPurchaseBillID As TextBox
            '    Dim ddPurItems As DropDownList
            '    txtPurchaseBillID = CType(headerRow.FindControl("txt_PurchaseBillID"), TextBox)
            '    ddPurItems = CType(headerRow.FindControl("dd_PurBillItem_PurBillDetailId"), DropDownList)
            '    If (txtChangeIndex.Text = "1") Then
            '        Dim dt As New DataTable
            '        dt = fn_GetItems("sp_00139_S_DCPurBillItems", "@DCPurchaseBillID", txtPurchaseBillID.Text)
            '        txtChangeIndex.Text = "-1"
            '        If Not dt Is Nothing Then
            '            DBAC.sb_SelectInAssign(ddPurItems, "Name", "DCPurchaseBillDetailID", dt)
            '            ddPurItems.Attributes.Remove("disabled")
            '        End If
            '    End If
            '    If (txtChangeIndex.Text = "2") Then
            '        Dim ds As DataSet = New DataSet()
            '        ds = DBAC.fn_sp_DataSet("sp_00140_S_DCPurBillItemsDet", DBAC.fn_concat("@DCPurchaseBillDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddPurItems.SelectedItem.Value, 0))
            '        txtChangeIndex.Text = "-1"
            '        If Not ds Is Nothing Then
            '            If (ds.Tables(0).Rows.Count > 0) Then
            '                txtPartnumber.Text = ds.Tables(0).Rows(0)("partnumber")
            '                txt_Itemid.Value = ds.Tables(0).Rows(0)("itemid")
            '                txt_Rate.Text = ds.Tables(0).Rows(0)("rate")
            '                txt_uom.Text = ds.Tables(0).Rows(0)("uomname")
            '                txt_uomid.Value = ds.Tables(0).Rows(0)("uomid")
            '                txt_Qty.Text = ds.Tables(0).Rows(0)("quantity")
            '                txt_Amount.Text = ds.Tables(0).Rows(0)("amount")
            '            End If
            '        End If
            '    End If
            'End If




            ' Sales Grid 
            If (Session("SalesIndex") = "1") Then
                'If (Session("SalesIndexPopup") = True) Then
                '    Dim gv As GridView
                '    gv = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
                '    gv.DataSource = CType(Session("SessSO"), DataTable)
                '    gv.DataBind()
                '    Session("SalesIndexPopup") = False
                '    Exit Sub
                'End If
                txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
                Dim ds As DataSet = New DataSet()
                ds = DBAC.fn_sp_DataSet("sp_00136_S_ItemsDet", DBAC.fn_concat("itemcode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtPartnumber.Text, 0))
                txtChangeIndex.Text = "-1"
                If Not ds Is Nothing Then
                    If (ds.Tables(0).Rows.Count > 0) Then
                        txtItem.Text = ds.Tables(0).Rows(0)("itemname")
                        txt_Itemid.Value = ds.Tables(0).Rows(0)("itemid")
                        txt_Rate.Text = ds.Tables(0).Rows(0)("rate")
                        txt_uom.Text = ds.Tables(0).Rows(0)("uomname")
                        txt_uomid.Value = ds.Tables(0).Rows(0)("uomid")
                        txt_Qty.Text = ds.Tables(0).Rows(0)("quantity")
                    End If
                End If
            End If
            If (Session("SalesIndex") = "2") Then
                Dim txtSOId As TextBox
                Dim ddSOItems As DropDownList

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
            End If
            If (Session("SalesIndex") = "3") Then
                If (Session("SalesIndexPopup") = True) Then
                    Dim gv As GridView
                    gv = CType(headerRow.FindControl("GV_IdeaGrid"), GridView)
                    gv.DataSource = CType(Session("SessSO"), DataTable)
                    gv.DataBind()
                    Session("SalesIndexPopup") = False
                    Exit Sub
                End If
                txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
                Dim ds As DataSet = New DataSet()
                ds = DBAC.fn_sp_DataSet("sp_00136_S_ItemsDet", DBAC.fn_concat("itemcode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtPartnumber.Text, 0))
                txtChangeIndex.Text = "-1"
                If Not ds Is Nothing Then
                    If (ds.Tables(0).Rows.Count > 0) Then
                        txtItem.Text = ds.Tables(0).Rows(0)("itemname")
                        txt_Itemid.Value = ds.Tables(0).Rows(0)("itemid")
                        txt_Rate.Text = ds.Tables(0).Rows(0)("rate")
                        txt_uom.Text = ds.Tables(0).Rows(0)("uomname")
                        txt_uomid.Value = ds.Tables(0).Rows(0)("uomid")
                        txt_Qty.Text = ds.Tables(0).Rows(0)("quantity")
                    End If
                End If
            End If
            If (Session("SalesIndex") = "4") Then
                Dim txtSOId As TextBox
                Dim ddSOItems As DropDownList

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
            End If
            If (Session("SalesIndex") = "5") Then
                Dim txtInvoiceId As TextBox
                Dim ddInvoiceItems As DropDownList

                txtInvoiceId = CType(headerRow.FindControl("txt_InvoiceID"), TextBox)
                ddInvoiceItems = CType(headerRow.FindControl("dd_InvoiceItem_InvoiceDetailId"), DropDownList)

                If (txtChangeIndex.Text = "1") Then
                    Dim dt As New DataTable
                    dt = fn_GetItems("sp_00173_S_SaleItems", "@SaleID", txtInvoiceId.Text)
                    txtChangeIndex.Text = "-1"
                    If Not dt Is Nothing Then
                        txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
                        DBAC.sb_SelectInAssign(ddInvoiceItems, "Name", "SaleDetailID", dt)
                        If (dt.Rows.Count > 0) Then
                            ddInvoiceItems.Attributes.Remove("disabled")
                            txtPartnumber.Attributes.Add("disabled", True)
                        End If
                    End If
                End If

                If (txtChangeIndex.Text = "2") Then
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
            End If
            If (Session("SalesIndex") = "6") Then
                Dim txtDCSaleBillID As TextBox
                Dim ddDCSaleBillItemDCSaleBillDetailId As DropDownList

                txtDCSaleBillID = CType(headerRow.FindControl("txt_DCSaleBillID"), TextBox)
                ddDCSaleBillItemDCSaleBillDetailId = CType(headerRow.FindControl("dd_DCSaleBillItem_DCSaleBillDetailId"), DropDownList)

                If (txtChangeIndex.Text = "1") Then
                    Dim dt As New DataTable
                    dt = fn_GetItems("sp_00175_S_DCSaleBillItems", "@DCSaleBillID", txtDCSaleBillID.Text)
                    txtChangeIndex.Text = "-1"
                    If Not dt Is Nothing Then
                        txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
                        DBAC.sb_SelectInAssign(ddDCSaleBillItemDCSaleBillDetailId, "Name", "DCSaleBillDetailID", dt)
                        If (dt.Rows.Count > 0) Then
                            ddDCSaleBillItemDCSaleBillDetailId.Attributes.Remove("disabled")
                            txtPartnumber.Attributes.Add("disabled", True)
                        End If
                    End If
                End If

                If (txtChangeIndex.Text = "2") Then
                    Dim ds As DataSet = New DataSet()
                    ds = DBAC.fn_sp_DataSet("sp_00176_S_DCSaleBillItemsDet", DBAC.fn_concat("DCSaleBillDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddDCSaleBillItemDCSaleBillDetailId.SelectedItem.Value, 0))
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
            End If
            'Dim updt As UpdatePanel = CType(Me.Parent.FindControl("UpdatePanelSecond"), UpdatePanel)
            'updt.Update()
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
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim GridViewbtnAdd As Button = CType(Me.SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
        GridViewbtnAdd.Attributes.Add("onclick", "return fnGridValidate()")

        SECONDLEVEL.bolAfterGridLoadCancel = True
        Dim dt As DataTable

        If (Session("PurchaseIndex") = "1") Then

            Dim btn_Item As Button = CType(headerRow.FindControl("btn_Item"), Button)
            btn_Item.Attributes.Add("onclick", "fnOpenPopUp()")
            Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
            txtqty.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
            txt_Rate.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")

            If (Request.QueryString("id") <> "0") Then
                Dim ds As DataSet
                ds = DBAC.fn_sp_DataSet("SP_00165_S_tmPurchaseOrder", DBAC.fn_concat("PurchaseOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("id"), 0))
                dt = ds.Tables(1)
                Session("SessPO") = dt
                GVIdeaGrid.DataSource = Session("SessPO")
                GVIdeaGrid.DataBind()
                If (GVIdeaGrid.Rows.Count >= 1) Then
                    Me.SECONDLEVEL.GridHeader()
                End If
            End If
        End If
        If (Session("PurchaseIndex") = "2") Then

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
        End If
        If (Session("PurchaseIndex") = "3") Then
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
        End If
        'If (Session("PurchaseIndex") = "1") Then
        '    'Dim btn_Item As Button = CType(Me.SECONDLEVEL.FindControl("btn_Item"), Button)
        '    'btn_Item.Attributes.Add("onclick", "fnOpenPopUp()")

        '    'Dim txtbh As TextBox = CType(Me.SECONDLEVEL.FindControl("txt_Partnumber"), TextBox)
        '    'txtbh.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event)")
        'End If
        If (Session("SalesIndex") = "1") Then
            'Dim btn_Item As Button = CType(Me.SECONDLEVEL.FindControl("btn_Item"), Button)
            'btn_Item.Attributes.Add("onclick", "fnOpenPopUp()")
        End If
        If (Session("PurchaseIndex") = "4") Then
            Dim btn_Item As Button = CType(headerRow.FindControl("btn_Item"), Button)
            btn_Item.Attributes.Add("onclick", "fnOpenPopUp()")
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
        End If
        If (Session("PurchaseIndex") = "7") Then
            'Dim btn_Item As Button = CType(Me.SECONDLEVEL.FindControl("btn_Item"), Button)
            'btn_Item.Attributes.Add("onclick", "fnOpenPopUp()")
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
        End If
    End Sub
    Sub AfterRowAdd(ByVal intRowIndex As Int16)
    End Sub
    Sub BeforeRowAdd(ByVal intRow As Int16, ByRef Cancel As Boolean)
        Cancel = True
        Dim lbl As Label = CType(SECONDLEVEL.FindControl("lblerrmsg"), Label)
        lbl.Text = ""
        'If (Session("PurchaseIndex") = "1") Then
        '    Dim txtitemid As HiddenField = CType(Me.SECONDLEVEL.FindControl("txt_Itemid"), HiddenField)
        '    Dim dt As DataTable = CType(Session("sesspo"), DataTable)
        '    Dim dr() As DataRow
        '    dr = dt.Select("ItemId=" & txtitemid.Value)
        '    If (dr.Length >= 1) Then
        '        Cancel = False
        '        lbl.Text = "Item - Duplication"
        '        If (dt.Rows.Count >= 1) Then
        '            Me.SECONDLEVEL.GridHeader()
        '        End If
        '    End If
        'End If
    End Sub
    Sub BeforeRowEdit(ByVal intRow As Int16, ByRef Cancel As Boolean)
        Cancel = True
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

        'If (Session("PurchaseIndex") = "2") Then
        '    Dim dtDC As DataTable = CType(Session("SessDC"), DataTable)
        '    Dim dt As New DataTable
        '    ddPOItems = CType(headerRow.FindControl("dd_POItem_PODetailId"), DropDownList)
        '    If (dtDC.Rows(intRow)(0) <> "0") Then
        '        dt = fn_GetItems("sp_00131_S_PurOrderItems", "@PurchaseOrderID", dtDC.Rows(intRow)("POID"))
        '        ddPOItems.Items.Clear()
        '        DBAC.sb_SelectInAssign(ddPOItems, "Name", "PurchaseOrderDetailID", dt)
        '    Else
        '        ddPOItems.Items.Clear()
        '        Dim lst As New ListItem(dtDC.Rows(intRow)("POItem_PODetailId"), dtDC.Rows(intRow)("POItem_PODetailId_id"))
        '        ddPOItems.Items.Insert(0, lst)
        '    End If
        'End If
        If (Session("PurchaseIndex") = "2") Then
            Dim dtDC As DataTable = CType(Session("SessDC"), DataTable)
            Dim dt As New DataTable
            ddPOItems = CType(headerRow.FindControl("dd_POItem_PODetailId"), DropDownList)
            If (dtDC.Rows(intRow)(0) <> "0") Then
                dt = fn_GetItems("sp_00371_S_PurOrderItems", "@PurchaseOrderID", dtDC.Rows(intRow)("POID"))
                ddPOItems.Items.Clear()
                DBAC.sb_SelectInAssign(ddPOItems, "Name", "PurchaseOrderDetailID", dt)
            Else
                ddPOItems.Items.Clear()
                Dim lst As New ListItem(dtDC.Rows(intRow)("POItem_PODetailId"), dtDC.Rows(intRow)("POItem_PODetailId_Id"))
                ddPOItems.Items.Insert(0, lst)
            End If
        End If
        If (Session("PurchaseIndex") = "3") Then
            'Dim ddDCPurItemPurDetailId As DropDownList
            'Dim dtPurBill As DataTable = CType(Session("SessPurBill"), DataTable)
            'Dim dt As New DataTable
            'ddDCPurItemPurDetailId = CType(headerRow.FindControl("dd_DCPurItem_PurDetailId"), DropDownList)
            'dt = fn_GetItems("sp_00134_S_DCPurItems", "@DCPurchaseID", dtPurBill.Rows(intRow)("DCPurchaseID"))
            'DBAC.sb_SelectInAssign(ddDCPurItemPurDetailId, "Name", "DCPurchaseDetailID", dt)

            Dim ddDCPurItemPurDetailId As DropDownList
            Dim dtPurBill As DataTable = CType(Session("SessPurBill"), DataTable)
            Dim dt As New DataTable
            ddDCPurItemPurDetailId = CType(headerRow.FindControl("dd_DCPurItem_PurDetailId"), DropDownList)
            dt = fn_GetItems("sp_00390_S_DCPurItems", "@DCPurchaseID", dtPurBill.Rows(intRow)("DCPurchaseID"))
            DBAC.sb_SelectInAssign(ddDCPurItemPurDetailId, "Name", "DCPurchaseDetailID", dt)

         
        End If
        If (Session("PurchaseIndex") = "4") Then
            'Dim dtDC As DataTable = CType(Session("SessPurReceipt"), DataTable)

            'ddPOItems = CType(headerRow.FindControl("dd_POItem_PODetailId"), DropDownList)
            'If (dtDC.Rows(intRow)(0) <> "0") Then
            '    ' dt = fn_GetPoItems(dtDC.Rows(intRow)("POID"))
            '    dt = fn_GetItems("sp_00131_S_PurOrderItems", "@PurchaseOrderID", dtDC.Rows(intRow)("POID"))
            '    ddPOItems.Items.Clear()
            '    DBAC.sb_SelectInAssign(ddPOItems, "Name", "PurchaseOrderDetailID", dt)
            'End If
            Dim dtDC As DataTable = CType(Session("SessPurReceipt"), DataTable)
            Dim dt As New DataTable
            ddPOItems = CType(headerRow.FindControl("dd_POItem_PODetailId"), DropDownList)
            If (dtDC.Rows(intRow)(0) <> "0") Then
                Dim ds As New DataSet
                Dim strparam As String = ""
                strparam = DBAC.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtDC.Rows(0)("POno"), 1)
                strparam &= DBAC.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
                strparam &= DBAC.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
                Dim hid_Supplier As HtmlInputHidden = CType(Me.Parent.FindControl("hidSid"), HtmlInputHidden)
                strparam &= DBAC.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_Supplier.Value, 0)
                ds = DBAC.fn_sp_DataSetTblNm("sp_00394_S_PurOrderItems", strparam, "POItems")

                DBAC.sb_SelectInAssign(ddPOItems, "Name", "PurchaseOrderDetailID", ds.Tables("POItems"))
            End If
        End If
        If (Session("PurchaseIndex") = "5") Then
            'Dim PurReceiptItemPurReceiptDetailId As DropDownList
            'Dim dtPurRet As DataTable = CType(Session("SessPurRet"), DataTable)
            'Dim dt As New DataTable
            'PurReceiptItemPurReceiptDetailId = CType(headerRow.FindControl("dd_PurReceiptItem_PurReceiptDetailId"), DropDownList)
            'PurReceiptItemPurReceiptDetailId.Items.Clear()
            'dt = fn_GetItems("sp_00137_S_PurReceiptItems", "@PurchaseReceiptID", dtPurRet.Rows(intRow)("PurchaseReceiptID"))
            'DBAC.sb_SelectInAssign(PurReceiptItemPurReceiptDetailId, "Name", "PurchaseReceiptDetailID", dt)

            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()


            Dim ddItemDetailId As DropDownList
            Dim strparam As String = ""

            Dim ds As DataSet = New DataSet
            Dim dtPurRet As DataTable = CType(Session("SessPurRet"), DataTable)
            Dim dt As New DataTable

            Dim cbo_against As DropDownList = CType(Me.Parent.FindControl("cboAgainst"), DropDownList)
            ddItemDetailId = CType(headerRow.FindControl("dd_Item_DetailId"), DropDownList)

            strparam = DBAC.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtPurRet.Rows(intRow)("NO"), 1)
            strparam &= DBAC.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 2, 1)
            strparam &= DBAC.fn_concat("year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 2008, 1)
            strparam &= DBAC.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)
            ArParam.Add(strparam)
            ' If cbo_against.SelectedValue = "1" Then
            ArSQL.Add("sp_00413_S_PurReceiptItems")

            ds = DBAC.fn_sp_DataSet("sp_00413_S_PurReceiptItems", strparam)
            DBAC.sb_SelectInAssign(ddItemDetailId, "Name", "PurchaseReceiptDetailID", ds.Tables(0))


            'If (dtDC.Rows(intRow)(0) <> "0") Then
            '    'dt = fn_GetPoItems(dtDC.Rows(intRow)("POID"))
            '    dt = fn_GetItems("sp_00131_S_PurOrderItems", "@PurchaseOrderID", dtDC.Rows(intRow)("POID"))
            '    ddPOItems.Items.Clear()
            '    DBAC.sb_SelectInAssign(ddPOItems, "Name", "PurchaseOrderDetailID", dt)
            'Else
            '    ddPOItems.Items.Clear()
            '    Dim lst As New ListItem(dtDC.Rows(intRow)("POItem_PODetailId"), dtDC.Rows(intRow)("POItem_PODetailId_id"))
            '    ddPOItems.Items.Insert(0, lst)
            'End If


            'ElseIf cbo_against.SelectedValue = "2" Then
            '    ArSQL.Add("sp_00403_S_PurReceiptItems")
            '    ds = DBAC.fn_sp_DataSet(ArSQL, ArParam)
            '    DBAC.sb_SelectInAssign(ddItemDetailId, "Name", "PurchaseReceiptDetailID", ds.Tables(0))
            'End If
        End If
        If (Session("PurchaseIndex") = "6") Then
            Dim ddPurBillItemPurBillDetailId As DropDownList
            Dim dtPurRet As DataTable = CType(Session("SessPurRet"), DataTable)
            Dim dt As New DataTable
            ddPurBillItemPurBillDetailId = CType(headerRow.FindControl("dd_PurBillItem_PurBillDetailId"), DropDownList)
            ddPurBillItemPurBillDetailId.Items.Clear()
            dt = fn_GetItems("sp_00139_S_DCPurBillItems", "@DCPurchaseBillID", dtPurRet.Rows(intRow)("DCPurchaseBillID"))
            DBAC.sb_SelectInAssign(ddPurBillItemPurBillDetailId, "Name", "DCPurchaseBillDetailID", dt)
        End If
        If (Session("PurchaseIndex") = "7") Then
            'Dim ddDCPurItemPurDetailId1 As DropDownList
            'Dim dtPurRet As DataTable = CType(Session("SessPurReturn"), DataTable)
            'Dim dt As New DataTable
            'ddDCPurItemPurDetailId1 = CType(headerRow.FindControl("dd_DCPurItem_PurDetailId"), DropDownList)
            'ddDCPurItemPurDetailId1.Items.Clear()
            'dt = fn_GetItems("sp_00134_S_DCPurItems", "@DCPurchaseID", dtPurRet.Rows(intRow)("DCPurchaseID"))
            'DBAC.sb_SelectInAssign(ddDCPurItemPurDetailId1, "Name", "DCPurchaseDetailID", dt)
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
        End If
    End Sub

    Sub BeforeRowUpdate(ByVal intRow As Int16, ByRef Cancel As Boolean)
        Cancel = True
    End Sub
    Sub AfterRowUpdate(ByVal intRow As Int16)
    End Sub
    Sub AfterRowEdit(ByVal intRow As Int16)
    End Sub
    Sub BeforeRowDelete(ByVal intDeleteRowIndex As Int16, ByRef Cancel As Boolean)
        Cancel = True
    End Sub
    Sub BeforeColumnEdit(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String)
    End Sub
    Sub BeforeColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String)
    End Sub
    Sub AfterColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByVal Value As String)
    End Sub
    Sub ControlClear(ByRef Cancel As Boolean)
        Cancel = True
    End Sub

End Class
