Imports System.Xml
Imports System.Data

Partial Class Usr_Ctrl_IdeaGRID_Sale_PurVer11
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
    Public Sub sb_ctrlEnable()
        Dim gvbtnAdd As Button = CType(SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
        Dim gvbtnUpdate As Button = CType(SECONDLEVEL.FindControl("GridView_btnUpdate"), Button)
        Dim gvbtnClear As Button = CType(SECONDLEVEL.FindControl("btnClear"), Button)
        gvbtnAdd.Visible = True
        gvbtnUpdate.Visible = False
        gvbtnClear.Visible = True
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Dim intIndex As Int16
        For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
            GVIdeaGrid.Rows(intIndex).Cells(GVIdeaGrid.Columns.Count - 1).CssClass = "viscol"
            GVIdeaGrid.Rows(intIndex).Cells(GVIdeaGrid.Columns.Count - 2).CssClass = "viscol"
        Next
        GVIdeaGrid.HeaderRow.Cells(GVIdeaGrid.Columns.Count - 1).CssClass = "viscol"
        GVIdeaGrid.FooterRow.Cells(GVIdeaGrid.Columns.Count - 1).CssClass = "viscol"
        GVIdeaGrid.HeaderRow.Cells(GVIdeaGrid.Columns.Count - 2).CssClass = "viscol"
        GVIdeaGrid.FooterRow.Cells(GVIdeaGrid.Columns.Count - 2).CssClass = "viscol"
        gvbtnAdd.CssClass = "btn"
        gvbtnUpdate.CssClass = "btn"
        gvbtnClear.CssClass = "btn"
    End Sub
    Protected Sub GRID1_Load(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim IntPurchaseIndex As Int16

            'Purchase System
            IntPurchaseIndex = Session("PurchaseIndex")
            Select Case IntPurchaseIndex
                Case 1
                    Dim sm As ScriptManager = Me.Parent.FindControl("ScriptManager1")
                    '    sm.Services.Add("path", "")
                    Session("tagNm") = "GD_PurchaseOrder"
                    Page.RegisterStartupScript("Purchase Order", "  <script language='JavaScript' src='../js/Grid_POVer8.js' type='text/javascript' ></script>")
                    Session("TabIndex") = "9"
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




            'Sales System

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
                    Session("tagNm") = "GD_SalesInvoice"
                    Page.RegisterStartupScript("Sales Invoice", "  <script language='JavaScript' src='../js/Grid_SalesInvoice.js' type='text/javascript' ></script>")
                Case 5
                    Session("tagNm") = "GD_SalesReturn"
                    Page.RegisterStartupScript("Sale Return", "  <script language='JavaScript' src='../js/Grid_SalesReturn.js' type='text/javascript' ></script>")
                Case 7
                    Session("tagNm") = "GD_Sales_ProformaInvoice"
                    Page.RegisterStartupScript("Sale Proforma Invoice", "  <script language='JavaScript' src='../js/Grid_SaleProformaInvoice.js' type='text/javascript' ></script>")
                Case 8
                    Session("tagNm") = "GD_Quotation"
                    Page.RegisterStartupScript("Quotation", "  <script language='JavaScript' src='../js/Grid_Quotation.js' type='text/javascript' ></script>")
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
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)

            '   Dim hfocus As HiddenField = CType(Me.SECONDLEVEL.FindControl("hidfocus"), HiddenField)

            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            If (GVIdeaGrid.Rows.Count >= 1) Then
                Me.SECONDLEVEL.GridHeader()
            End If

            DBAC = New DBAccess.DBAccess()
            Dim lbl As Label = Me.SECONDLEVEL.FindControl("lblerrmsg")


            Dim intPurchaseIndex As Int16
            intPurchaseIndex = Session("PurchaseIndex")
            Select Case intPurchaseIndex
                Case 1 ' Purchase order
                    'If (Session("PurchaseIndexPopup") = True) Then
                    '    Dim gv As GridView
                    '    gv = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
                    '    gv.DataSource = CType(Session("SessPO"), DataTable)
                    '    gv.DataBind()
                    '    Session("PurchaseIndexPopup") = False
                    '    Exit Sub
                    'End If
                    txtChangeIndex.Text = "-1"
                    Dim gridPurchaseorder As Grid_PurchaseOrder = New Grid_PurchaseOrder
                    '                    gridPurchaseorder.sb_LoadItems(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Me.Parent.FindControl("AMDVC"))
                    'Dim txt_Qty As TextBox
                    'txt_Qty = CType(headerRow.FindControl("txt_Qty"), TextBox)
                    'Dim scr As ScriptManager = Me.Parent.FindControl("scriptmanager1")
                    'scr.SetFocus(txt_Qty)
                    sb_FocusTxt("txt_Qty")
                    'sb_Focus("scriptmanager1", txt_Qty)
                    '   hfocus.Value = "5"
                Case 2 ' DC Purchase
                    Dim Grid_DCPurchase As New Grid_DCPurchase
                    Grid_DCPurchase.GetParentObj(Me.Parent)
                    Grid_DCPurchase.sb_LoadItems(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), txtChangeIndex)
                Case 3 ' Purchase Bill        
                    Dim Grid_PurchaseBill As New Grid_PurchaseBill
                    Grid_PurchaseBill.GetParentObj(Me.Parent)
                    Grid_PurchaseBill.sb_LoadItems(GVIdeaGrid, lbl, txtChangeIndex)
                Case 4 ' Purchase Receipt
                    Dim cboAgainst As DropDownList = CType(Me.Parent.FindControl("cboAgainst"), DropDownList)
                    Dim txtDate As TextBox = CType(Me.Parent.FindControl("txtDate"), TextBox)
                    Dim hid_id As HtmlInputHidden = CType(Me.Parent.FindControl("Hidid"), HtmlInputHidden)
                    Dim hid_SupplierID As HtmlInputHidden = CType(Me.Parent.FindControl("hidSid"), HtmlInputHidden)
                    Dim gridPurReceipt As PurchaseReceipt = New PurchaseReceipt
                    gridPurReceipt.GetParentObj(Me.Parent)
                    gridPurReceipt.sb_LoadItems(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), hid_SupplierID, txtChangeIndex, hid_id, cboAgainst, Me.Parent.FindControl("AMDVC"), txtDate)
                Case 5
                    Dim usrAMDVC As UserControl
                    Dim hidRightsRate As HiddenField
                    Dim hidRightsQty As HiddenField
                    usrAMDVC = Me.Parent.FindControl("AMDVC")
                    hidRightsRate = usrAMDVC.FindControl("hid_Rate")
                    hidRightsQty = usrAMDVC.FindControl("hid_Qty")

                    Dim cbo_against As DropDownList = CType(Me.Parent.FindControl("cboAgainst"), DropDownList)
                    Dim hid_pr As HiddenField = CType(Me.Parent.FindControl("hidpr"), HiddenField)
                    Dim hid_Supplier As HtmlInputHidden = CType(Me.Parent.FindControl("hidSupplierID"), HtmlInputHidden)
                    Dim gridPurchasereturn As Grid_PurchaseReturn = New Grid_PurchaseReturn
                    ' gridPurchasereturn.sb_LoadItems(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), txtChangeIndex, cbo_against.Text, hid_Supplier.Value, hid_pr.Value, Me.Parent.FindControl("AMDVC")) 'hidRightsRate.Value, hidRightsQty.Value)
                Case 7
                    Dim hid_id As HtmlInputHidden = CType(Me.Parent.FindControl("Hidid"), HtmlInputHidden)
                    Dim hid_SupplierID As HtmlInputHidden = CType(Me.Parent.FindControl("hidSid"), HtmlInputHidden)
                    Dim gridDcPurReturn As DCPurchaseReturn = New DCPurchaseReturn
                    gridDcPurReturn.GetParentObj(Me.Parent)
                    gridDcPurReturn.sb_LoadItems(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), hid_SupplierID, txtChangeIndex, hid_id, Me.Parent.FindControl("AMDVC"))
            End Select



            Dim intSaleIndex As Int16
            intSaleIndex = Session("SalesIndex")
            Dim txtUOMScale As HiddenField
            Select Case intSaleIndex
                Case 1
                    txtChangeIndex.Text = "-1"
                    Dim gridSalesorder As Grid_SalesOrder = New Grid_SalesOrder
                    '                    gridSalesorder.sb_LoadItems(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Me.Parent.FindControl("AMDVC"))
                Case 2

                    Dim cboAgainst As DropDownList = CType(Me.Parent.FindControl("cboAgains"), DropDownList)
                    Dim hid_Cid As HtmlInputHidden = CType(Me.Parent.FindControl("hidcid"), HtmlInputHidden)
                    Dim gridSalesDelivery As SalesDelivery = New SalesDelivery
                    gridSalesDelivery.GetParentObj(Me.Parent)
                    gridSalesDelivery.sb_LoadItems(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), txtChangeIndex, hid_Cid, cboAgainst)

                Case 3
                    Dim hid_Cid As HtmlInputHidden = CType(Me.Parent.FindControl("hidcid"), HtmlInputHidden)
                    Dim gridDeliveryretuen As Deliveryreturn = New Deliveryreturn
                    gridDeliveryretuen.GetParentObj(Me.Parent)
                    gridDeliveryretuen.sb_LoadItems(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), txtChangeIndex, hid_Cid)
                Case 4
                    Dim gridSalesInvoice As Grid_SalesInvoice = New Grid_SalesInvoice
                    gridSalesInvoice.GetParentObj(Me.Parent)
                    gridSalesInvoice.sb_LoadItems(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), txtChangeIndex)
                Case 5
                    Dim usrAMDVC As UserControl
                    Dim hidRightsRate As HiddenField
                    Dim hidRightsQty As HiddenField
                    usrAMDVC = Me.Parent.FindControl("AMDVC")
                    hidRightsRate = usrAMDVC.FindControl("hid_Rate")
                    hidRightsQty = usrAMDVC.FindControl("hid_Qty")

                    Dim cbo_against As DropDownList = CType(Me.Parent.FindControl("cboAgainst"), DropDownList)
                    Dim hid_sr As HiddenField = CType(Me.Parent.FindControl("hidsr"), HiddenField)
                    Dim hid_Customer As HtmlInputHidden = CType(Me.Parent.FindControl("hidCustomerID"), HtmlInputHidden)
                    Dim gridSalesreturn As Grid_SalesReturn = New Grid_SalesReturn
                    '                    gridSalesreturn.sb_LoadItems(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), txtChangeIndex, hid_Customer.Value, hid_sr.Value, Me.Parent.FindControl("AMDVC"), hidRightsRate.Value, hidRightsQty.Value)
                Case 7
                    Dim grdpro As New Grid_Proforma
                    grdpro.GetParentObj(Me.Parent)
                    grdpro.sb_LoadItems(GVIdeaGrid, lbl, txtChangeIndex)
                Case 8
                    Dim grdquot As New Grid_Quotation
                    grdquot.GetParentObj(Me.Parent)
                    '                    grdquot.sb_LoadItems(GVIdeaGrid, lbl, txtChangeIndex)
                    sb_FocusDDL("txt_PartNumber")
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
            'Dim GridViewbtnAdd As Button = CType(Me.SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
            'GridViewbtnAdd.Attributes.Add("onclick", "return fnGridValidate()")


            Dim lbl As Label = Me.SECONDLEVEL.FindControl("lblerrmsg")
            Dim intPurchaseindex As Int16
            intPurchaseindex = Session("Purchaseindex")
            Select Case intPurchaseindex
                Case 1 ' Purchase Order 
                    Dim gridPurchaseorder As Grid_PurchaseOrder = New Grid_PurchaseOrder
                    gridPurchaseorder.GetParentObj(Me.Parent)
                    '       gridPurchaseorder.sb_AferGridLoad(GVIdeaGrid, Request.QueryString("id"), Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    '
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        SECONDLEVEL.GridViewDataBind("SessPO")
                    End If
                    sbSelectMaxUomScale("SessPO")
                    'Dim txt_Qty As TextBox
                    'txt_Qty = CType(headerRow.FindControl("txt_Qty"), TextBox)
                    'txt_Qty.Focus()

                    'Dim usramdvc As UserControl = Me.Parent.FindControl("AMDVC")
                    'Dim hidRightsRate As HiddenField
                    'hidRightsRate = usramdvc.FindControl("hid_Rate")
                    'Dim txt_Rate As TextBox
                    'txt_Rate = CType(headerRow.FindControl("txt_Rate"), TextBox)
                    'If (hidRightsRate.Value.ToLower = "y") Then
                    '    txt_Rate.Attributes.Remove("disabled")
                    'Else
                    '    txt_Rate.Attributes.Add("disabled", True)
                    'End If


                Case 2 ' DC Purchase
                    Dim Grid_DCPurchase As New Grid_DCPurchase
                    Grid_DCPurchase.GetParentObj(Me.Parent)
                    '  Grid_DCPurchase.sb_AferGridLoad(GVIdeaGrid, Request.QueryString("id"), Me.SECONDLEVEL.FindControl("lblerrmsg"), Me.SECONDLEVEL)

                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                    sbSelectMaxUomScale("SessDC")

                Case 3 ' Purchase Bill
                    Dim Grid_PurchaseBill As New Grid_PurchaseBill
                    Grid_PurchaseBill.GetParentObj(Me.Parent)
                    Grid_PurchaseBill.sb_AferGridLoad(GVIdeaGrid, Request.QueryString("id"), Me.SECONDLEVEL.FindControl("lblerrmsg"), Me.SECONDLEVEL)
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()

                    End If
                    sbSelectMaxUomScale("SessPurBill")

                Case 4 ' Purchase Receipt
                    Dim hidid As HtmlInputHidden = CType(Me.Parent.FindControl("hidid"), HtmlInputHidden)
                    Dim cboAgainst As DropDownList = CType(Me.Parent.FindControl("cboAgainst"), DropDownList)
                    Dim gridPurReceipt As PurchaseReceipt = New PurchaseReceipt
                    gridPurReceipt.GetParentObj(Me.Parent)
                    '       gridPurReceipt.sb_AferGridLoad(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), hidid, cboAgainst)
                    'If (GVIdeaGrid.Rows.Count >= 1) Then
                    '    Me.SECONDLEVEL.GridHeader()
                    'End If
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        SECONDLEVEL.GridViewDataBind("SessPurReceipt")
                    End If
                    sbSelectMaxUomScale("SessPurReceipt")
                    LoadTaxGrid()
                    'Dim cbo_against As DropDownList = CType(Me.Parent.FindControl("cboAgainst"), DropDownList)
                    'If (cbo_against.SelectedItem.Value = "1") Then
                    Dim purchasehidcoll As New PurchaseReceipt
                    purchasehidcoll.sb_hidcoll(GVIdeaGrid, cboAgainst)
                    '    End If
                Case 5
                    Dim cbo_against As DropDownList = CType(Me.Parent.FindControl("cboAgainst"), DropDownList)
                    Dim gridPurchaseReturn As Grid_PurchaseReturn = New Grid_PurchaseReturn
                    '    gridPurchaseReturn.sb_AferGridLoad(GVIdeaGrid, Request.QueryString("id"), Me.SECONDLEVEL.FindControl("lblerrmsg"), cbo_against.Text)
                    'If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                    '    SECONDLEVEL.GridViewDataBind("SessPurRet")
                    'End If
                    'sbSelectMaxUomScale("SessPurRet")
                    'LoadTaxGrid()
                Case 7
                    Dim hidid As HtmlInputHidden = CType(Me.Parent.FindControl("hidid"), HtmlInputHidden)
                    Dim gridDcPurReturn As DCPurchaseReturn = New DCPurchaseReturn
                    '      gridDcPurReturn.sb_AferGridLoad(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), hidid)
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        SECONDLEVEL.GridViewDataBind("SessPurReturn")
                    End If
                    sbSelectMaxUomScale("SessPurReturn")
            End Select

            Dim intSalesIndex As Int16
            intSalesIndex = Session("SalesIndex")
            Select Case intSalesIndex

                Case 1 ' Sales Order 
                    Dim gridSalesorder As Grid_SalesOrder = New Grid_SalesOrder
                    gridSalesorder.GetParentObj(Me.Parent)
                    '                    gridSalesorder.sb_AferGridLoad(GVIdeaGrid, Request.QueryString("id"), Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        SECONDLEVEL.GridViewDataBind("SessSO")
                    End If
                    sbSelectMaxUomScale("SessSO")
                Case 2
                    Dim hid_id As HtmlInputHidden = CType(Me.Parent.FindControl("hidid"), HtmlInputHidden)
                    Dim gridSalesDelivery As SalesDelivery = New SalesDelivery
                    gridSalesDelivery.GetParentObj(Me.Parent)
                    '                    gridSalesDelivery.sb_AferGridLoad(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), hid_id)
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        SECONDLEVEL.GridViewDataBind("SessDCSales")
                    End If
                    sbSelectMaxUomScale("SessDCSales")

                Case 3 'Sales  Delivery return
                    Dim hid_id As HtmlInputHidden = CType(Me.Parent.FindControl("hidid"), HtmlInputHidden)
                    Dim gridDeliveryretuen As Deliveryreturn = New Deliveryreturn
                    gridDeliveryretuen.GetParentObj(Me.Parent)
                    gridDeliveryretuen.sb_AferGridLoad(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), hid_id)
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        SECONDLEVEL.GridViewDataBind("SessDCSalesRet")
                    End If
                    sbSelectMaxUomScale("SessDCSalesRet")
                Case 4 'Invoice
                    Dim gridSalesInvoice As Grid_SalesInvoice = New Grid_SalesInvoice
                    gridSalesInvoice.GetParentObj(Me.Parent)
                    gridSalesInvoice.sb_AferGridLoad(GVIdeaGrid, Request.QueryString("id"), lbl, Me.SECONDLEVEL)
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                    sbSelectMaxUomScale("SessSI")
                Case 5 'Sales Return
                    Dim gridSalesReturn As Grid_SalesReturn = New Grid_SalesReturn
                    '                    gridSalesReturn.sb_AferGridLoad(GVIdeaGrid, Request.QueryString("id"), Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        SECONDLEVEL.GridViewDataBind("SessSalesRet")
                    End If
                    'If (GVIdeaGrid.Rows.Count >= 1) Then
                    '    Me.SECONDLEVEL.GridHeader()
                    'End If
                    sbSelectMaxUomScale("SessSalesRet")
                    Dim cbo_InvoiceNO As DropDownList
                    cbo_InvoiceNO = CType(Me.Parent.FindControl("cboInvoiceNO"), DropDownList)
                    'If (cbo_InvoiceNO.Items.Count = 2) Then
                    '    sb_LoadInvoiceDet(cbo_InvoiceNO.SelectedItem.Value)
                    'End If
                    ' LoadTaxGrid()
                Case 7
                    Dim grdpro As New Grid_Proforma
                    grdpro.GetParentObj(Me.Parent)
                    '    grdpro.sb_AferGridLoad(GVIdeaGrid, Request.QueryString("id"), lbl, Me.SECONDLEVEL)
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                    sbSelectMaxUomScale("SessPI")
                Case 8
                    Dim grdquot As New Grid_Quotation
                    grdquot.GetParentObj(Me.Parent)
                    '                    grdquot.sb_AferGridLoad(GVIdeaGrid, Request.QueryString("id"), lbl, Me.SECONDLEVEL)
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                    sbSelectMaxUomScale("SessQT")
            End Select
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try

    End Sub
    Sub AfterRowAdd(ByVal intRowIndex As Int16)
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim lbl As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            Dim intPurchaseIndex As Int16
            intPurchaseIndex = Session("PurchaseIndex")
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Select Case intPurchaseIndex
                Case 1 ' Purchase Order
                    sbSelectMaxUomScale("SessPO")
                    Dim txtPartnumber As TextBox
                    txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
                    txtPartnumber.CssClass = "txtbox"
                    sb_FocusTxt("txt_PartNumber")
                Case 2 ' DC Purchase
                    Dim Grid_DCPurchase As New Grid_DCPurchase
                    Grid_DCPurchase.GetParentObj(Me.Parent)
                    '   Grid_DCPurchase.AfterRowAdd(GVIdeaGrid, intRowIndex, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                    sbSelectMaxUomScale("SessDC")
                Case 3 'Purchase Bill
                    Dim Grid_PurchaseBill As New Grid_PurchaseBill
                    Grid_PurchaseBill.GetParentObj(Me.Parent)
                    Grid_PurchaseBill.LoadTaxGrid()
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                    sbSelectMaxUomScale("SessPurBill")
                Case 4 'Purchase Receipt
                    Dim cboAgainst As DropDownList = CType(Me.Parent.FindControl("cboAgainst"), DropDownList)
                    Dim gridPurReceipt As PurchaseReceipt = New PurchaseReceipt
                    gridPurReceipt.GetParentObj(Me.Parent)
                    gridPurReceipt.sb_AferRowAdd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), cboAgainst)
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                    sbSelectMaxUomScale("SessPurReceipt")
                    LoadTaxGrid()
                Case 5
                    LoadTaxGrid()
                    sbSelectMaxUomScale("SessPurRet")
            End Select

            Dim intSalesIndex As Int16
            intSalesIndex = Session("SalesIndex")
            Select Case intSalesIndex
                Case 1
                    sbSelectMaxUomScale("SessSO")
                Case 2
                    sbSelectMaxUomScale("SessDCSales")
                Case 3
                    sbSelectMaxUomScale("SessDCSalesRet")
                Case 4 'Sales Invoice
                    Dim gridSalesInvoice As Grid_SalesInvoice = New Grid_SalesInvoice
                    gridSalesInvoice.GetParentObj(Me.Parent)
                    gridSalesInvoice.LoadTaxGrid()
                    gridSalesInvoice.HideCol(GVIdeaGrid)
                    sbSelectMaxUomScale("SessSI")

                Case 5
                    sbSelectMaxUomScale("SessSalesRet")
                    LoadTaxGrid()
                Case 7
                    Dim grdpro As New Grid_Proforma
                    grdpro.GetParentObj(Me.Parent)
                    grdpro.CalculateTotals()
                    sbSelectMaxUomScale("SessPI")
                Case 8
                    Dim grdquot As New Grid_Quotation
                    grdquot.GetParentObj(Me.Parent)
                    grdquot.CalculateTotals()
                    sbSelectMaxUomScale("SessQT")
                    sb_FocusDDL("txt_PartNumber")
            End Select

        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub

    Sub BeforeRowAdd(ByVal intRow As Int16, ByRef Cancel As Boolean)
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim lbl As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            Cancel = True


            Dim intPurchaseIndex As Int16
            intPurchaseIndex = Session("PurchaseIndex")

            Select Case intPurchaseIndex
                Case 1 'Purchase Order
                    Dim gridpurchaseorder As Grid_PurchaseOrder = New Grid_PurchaseOrder
                    '                    gridpurchaseorder.sb_beforerowadd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
                Case 2 ' DC Purchase
                    Dim Grid_DCPurchase As New Grid_DCPurchase
                    Grid_DCPurchase.GetParentObj(Me.Parent)
                    '    Grid_DCPurchase.BeforeRowAdd(intRow, Cancel, GVIdeaGrid, lbl)
                Case 3 ' Purchase Bill
                    Dim Grid_PurchaseBill As New Grid_PurchaseBill
                    Grid_PurchaseBill.GetParentObj(Me.Parent)
                    Grid_PurchaseBill.BeforeRowAdd(intRow, Cancel, GVIdeaGrid, lbl)
                Case 4
                    Dim gridPurReceipt As PurchaseReceipt = New PurchaseReceipt
                    gridPurReceipt.GetParentObj(Me.Parent)
                    ' gridPurReceipt.sb_beforerowadd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                    If Cancel = False Then
                        lbl.Text = "Item - Duplication"
                    End If
                Case 5
                    Dim gridpurchaseReturn As Grid_PurchaseReturn = New Grid_PurchaseReturn
                    '        gridpurchaseReturn.sb_beforerowadd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
                Case 7
                    Dim gridDcPurReturn As DCPurchaseReturn = New DCPurchaseReturn
                    gridDcPurReturn.GetParentObj(Me.Parent)
                    '   gridDcPurReturn.sb_beforerowadd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                    If Cancel = False Then
                        lbl.Text = "Item - Duplication"
                    End If
            End Select




            Dim intSalesIndex As Int16
            intSalesIndex = Session("SalesIndex")
            Select Case intSalesIndex
                Case 1
                    Dim gridsalesorder As Grid_SalesOrder = New Grid_SalesOrder
                    '                    gridsalesorder.sb_beforerowadd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
                Case 2
                    Dim gridSalesDelivery As SalesDelivery = New SalesDelivery
                    gridSalesDelivery.GetParentObj(Me.Parent)
                    '     gridSalesDelivery.sb_beforerowadd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                    If Cancel = False Then
                        lbl.Text = "Item - Duplication"
                    End If
                Case 3  ' Sales DeliveryReturn
                    Dim gridDeliveryretuen As Deliveryreturn = New Deliveryreturn
                    gridDeliveryretuen.sb_beforerowadd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                    If Cancel = False Then
                        lbl.Text = "Item - Duplication"
                    End If
                Case 4 'Sales Invoice
                    Dim gridSalesInvoice As Grid_SalesInvoice = New Grid_SalesInvoice
                    gridSalesInvoice.GetParentObj(Me.Parent)
                    gridSalesInvoice.BeforeRowAdd(intRow, Cancel, GVIdeaGrid, lbl)
                Case 5
                    Dim gridsalesReturn As Grid_SalesReturn = New Grid_SalesReturn
                    '                    gridsalesReturn.sb_beforerowadd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
                    sbSelectMaxUomScale("SessSalesRet")
                Case 7
                    Dim grdpro As New Grid_Proforma
                    grdpro.GetParentObj(Me.Parent)
                    '       grdpro.BeforeRowAdd(intRow, Cancel, GVIdeaGrid, lbl)
                Case 8
                    Dim grdquot As New Grid_Quotation
                    grdquot.GetParentObj(Me.Parent)
                    '                    grdquot.BeforeRowAdd(intRow, Cancel, GVIdeaGrid, lbl)
            End Select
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
                Case 1 ' Purchase Order
                    Dim gridpurchaseorder As Grid_PurchaseOrder = New Grid_PurchaseOrder
                    gridpurchaseorder.GetParentObj(Me.Parent)
                    '                    gridpurchaseorder.BeforeRowEdit(intRow, Cancel, Me.SECONDLEVEL.FindControl("lblerrmsg"), GVIdeaGrid)
                    'Dim txt_Qty As TextBox
                    'txt_Qty = CType(headerRow.FindControl("txt_Qty"), TextBox)
                    'txt_Qty.Focus()
                    sb_FocusTxt("txt_Qty")
                Case 2 ' DC Purchase
                    Dim Grid_DCPurchase As New Grid_DCPurchase
                    Grid_DCPurchase.GetParentObj(Me.Parent)
                    'Grid_DCPurchase.sb_BeforeRowEdit(intRow, Cancel, GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                Case 3 ' Purchase Bill
                    Dim Grid_PurchaseBill As New Grid_PurchaseBill
                    Grid_PurchaseBill.GetParentObj(Me.Parent)
                    Grid_PurchaseBill.sb_BeforeRowEdit(intRow, Cancel, GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                Case 4 ' Purchase Receipt
                    Dim gridPurReceipt As PurchaseReceipt = New PurchaseReceipt
                    gridPurReceipt.GetParentObj(Me.Parent)
                    Dim usrAMDVC As UserControl
                    Dim hidRightsRate As HiddenField
                    Dim hidRightsQty As HiddenField
                    usrAMDVC = Parent.FindControl("AMDVC")
                    hidRightsRate = usrAMDVC.FindControl("hid_Rate")
                    hidRightsQty = usrAMDVC.FindControl("hid_Qty")
                    '    gridPurReceipt.sb_BeforeRowEdit(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), intRow, hidRightsRate, hidRightsQty)
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                Case 5
                    Dim cbo_against As DropDownList = CType(Me.Parent.FindControl("cboAgainst"), DropDownList)
                    Dim hid_Supplier As HtmlInputHidden = CType(Me.Parent.FindControl("hidSupplierID"), HtmlInputHidden)
                    Dim hid_pr As HiddenField = CType(Me.Parent.FindControl("hidpr"), HiddenField)
                    Dim gridpurchasereturn As Grid_PurchaseReturn = New Grid_PurchaseReturn
                    Dim usrAMDVC As UserControl
                    Dim hidRightsRate As HiddenField
                    Dim hidRightsQty As HiddenField
                    usrAMDVC = Me.Parent.FindControl("AMDVC")
                    hidRightsRate = usrAMDVC.FindControl("hid_Rate")
                    hidRightsQty = usrAMDVC.FindControl("hid_Qty")
                    '   gridpurchasereturn.sb_BeforeRowEdit(intRow, Cancel, GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), cbo_against.Text, hid_Supplier.Value, hid_pr.Value, hidRightsRate.Value, hidRightsQty.Value, txtChangeIndex)
                Case 7
                    Dim hidid As HtmlInputHidden = CType(Me.Parent.FindControl("hidid"), HtmlInputHidden)
                    Dim hid_SupplierID As HtmlInputHidden = CType(Me.Parent.FindControl("hidSid"), HtmlInputHidden)
                    Dim gridDcPurReturn As DCPurchaseReturn = New DCPurchaseReturn
                    gridDcPurReturn.GetParentObj(Me.Parent)
                    Dim usrAMDVC As UserControl
                    Dim hidRightsRate As HiddenField
                    Dim hidRightsQty As HiddenField
                    usrAMDVC = Parent.FindControl("AMDVC")
                    hidRightsRate = usrAMDVC.FindControl("hid_Rate")
                    hidRightsQty = usrAMDVC.FindControl("hid_Qty")
                    '        gridDcPurReturn.sb_BeforeRowEdit(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), intRow, hidid, hid_SupplierID, hidRightsRate, hidRightsQty)
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
            End Select



            Dim intSalesIndex As Int16
            intSalesIndex = Session("salesindex")
            Dim intSaleIndex As Int16
            intSaleIndex = Session("SalesIndex")
            Dim txtUOMScale As HiddenField
            Select Case intSaleIndex
                Case 1
                    Dim gridsalesorder As Grid_SalesOrder = New Grid_SalesOrder
                    gridsalesorder.GetParentObj(Me.Parent)
                    '                    gridsalesorder.BeforeRowEdit(intRow, Cancel, Me.SECONDLEVEL.FindControl("lblerrmsg"), GVIdeaGrid)
                Case 2
                    Dim gridSalesDelivery As SalesDelivery = New SalesDelivery
                    gridSalesDelivery.GetParentObj(Me.Parent)
                    '      gridSalesDelivery.sb_BeforeRowEdit(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), intRow)
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If

                Case 3 ' Sales Delivery Return
                    Dim gridDeliveryretuen As Deliveryreturn = New Deliveryreturn
                    gridDeliveryretuen.GetParentObj(Me.Parent)
                    gridDeliveryretuen.sb_BeforeRowEdit(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), intRow)
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                Case 4
                    Dim gridSalesInvoice As Grid_SalesInvoice = New Grid_SalesInvoice
                    gridSalesInvoice.GetParentObj(Me.Parent)
                    gridSalesInvoice.sb_BeforeRowEdit(intRow, Cancel, GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"))

                Case 5 ' Sales Return
                    Dim hid_Customer As HtmlInputHidden = CType(Me.Parent.FindControl("hidCustomerID"), HtmlInputHidden)
                    Dim hid_sr As HiddenField = CType(Me.Parent.FindControl("hidsr"), HiddenField)
                    Dim gridSalesreturn As Grid_SalesReturn = New Grid_SalesReturn
                    Dim usrAMDVC As UserControl
                    Dim hidRightsRate As HiddenField
                    Dim hidRightsQty As HiddenField
                    usrAMDVC = Me.Parent.FindControl("AMDVC")
                    hidRightsRate = usrAMDVC.FindControl("hid_Rate")
                    hidRightsQty = usrAMDVC.FindControl("hid_Qty")
                    '                    gridSalesreturn.sb_BeforeRowEdit(intRow, Cancel, GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), hid_Customer.Value, hid_sr.Value, hidRightsRate.Value, hidRightsQty.Value, txtChangeIndex)
                Case 7
                    Dim grdpro As New Grid_Proforma
                    grdpro.GetParentObj(Me.Parent)
                Case 8
                    Dim grdquot As New Grid_Quotation
                    grdquot.GetParentObj(Me.Parent)
                    '                    grdquot.sb_BeforeRowEdit(intRow, Cancel, Me.SECONDLEVEL.FindControl("lblerrmsg"), GVIdeaGrid)
                    sb_FocusTxt("txt_Qty")
                    Dim txt_Rate As TextBox
                    txt_Rate = CType(headerRow.FindControl("txt_Rate"), TextBox)
                    txt_Rate.Attributes.Remove("disabled")
                    txt_Rate.Attributes.Add("disabled", True)
                    txt_Rate.CssClass = "txtbox_bold"
                    '  sb_FocusDDL("txt_PartNumber")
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
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

        Dim intPurchaseIndex As Int16
        intPurchaseIndex = Session("PurchaseIndex")

        Select Case intPurchaseIndex
            Case 1
                Dim txtPartnumber As TextBox
                txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
                txtPartnumber.CssClass = "txtbox"
                sb_FocusTxt("txt_PartNumber")
            Case 2 ' DC Purchase
                Dim Grid_DCPurchase As New Grid_DCPurchase
                Grid_DCPurchase.GetParentObj(Me.Parent)
                'Grid_DCPurchase.HideCol(GVIdeaGrid)
            Case 3 ' Purchase Bill
                Dim Grid_PurchaseBill As New Grid_PurchaseBill
                Grid_PurchaseBill.GetParentObj(Me.Parent)
                Grid_PurchaseBill.LoadTaxGrid()
            Case 4
                LoadTaxGrid()
            Case 5
                LoadTaxGrid()
        End Select
        Dim intSaleIndex As Int16
        intSaleIndex = Session("SalesIndex")

        Select Case intSaleIndex
            Case 4
                Dim gridSalesInvoice As Grid_SalesInvoice = New Grid_SalesInvoice
                gridSalesInvoice.GetParentObj(Me.Parent)
                gridSalesInvoice.LoadTaxGrid()
                gridSalesInvoice.HideCol(GVIdeaGrid)
            Case 5
                LoadTaxGrid()
            Case 7
                Dim grdpro As New Grid_Proforma
                grdpro.GetParentObj(Me.Parent)
                grdpro.CalculateTotals()
            Case 8
                Dim grdquot As New Grid_Quotation
                grdquot.GetParentObj(Me.Parent)
                grdquot.CalculateTotals()
                sb_FocusDDL("txt_PartNumber")
        End Select
    End Sub
    Sub AfterRowEdit(ByVal intRow As Int16)
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)

        Dim intPurchaseIndex As Int16
        intPurchaseIndex = Session("PurchaseIndex")
        Select Case intPurchaseIndex
            Case 2 ' DC Purchase
                Dim Grid_DCPurchase As New Grid_DCPurchase
                Grid_DCPurchase.GetParentObj(Me.Parent)
                'Grid_DCPurchase.HideCol(GVIdeaGrid)
        End Select
        Dim intSaleIndex As Int16
        intSaleIndex = Session("SalesIndex")

        Select Case intSaleIndex
            Case 4
                Dim gridSalesInvoice As Grid_SalesInvoice = New Grid_SalesInvoice
                gridSalesInvoice.GetParentObj(Me.Parent)
                gridSalesInvoice.HideCol(GVIdeaGrid)
        End Select

    End Sub
    Sub BeforeRowDelete(ByVal intRow As Int16, ByRef Cancel As Boolean)

        Try
            Cancel = True
            Dim intPurchaseIndex As Int16
            intPurchaseIndex = Session("PurchaseIndex")
            Select Case intPurchaseIndex
                Case 1 ' Purchase Order
                    Dim dt As DataTable = CType(HttpContext.Current.Session("SessPO"), DataTable)
                    If dt.Rows(intRow)("AllowDeletion") = 0 Then
                        Cancel = True
                    Else
                        Cancel = False
                    End If
                Case 2 ' DC Purchase
                    Dim Grid_DCPurchase As New Grid_DCPurchase
                    Grid_DCPurchase.GetParentObj(Me.Parent)
                    Grid_DCPurchase.BeforeRowDelete(intRow, Cancel)
                Case 3 'Purchase Bill
                    Dim Grid_PurchaseBill As New Grid_PurchaseBill
                    Grid_PurchaseBill.GetParentObj(Me.Parent)
                    Grid_PurchaseBill.BeforeRowDelete(intRow, Cancel)
                Case 4 'Purchase Receipt
                    Dim dt As DataTable = CType(HttpContext.Current.Session("SessPurReceipt"), DataTable)
                    Dim PurchaseReceipt As New PurchaseReceipt
                    PurchaseReceipt.GetParentObj(Me.Parent)
                    PurchaseReceipt.BeforeRowDelete(intRow, Cancel)
                    LoadTaxGrid()
                Case 7
                    Dim dt As DataTable = CType(HttpContext.Current.Session("SessPurReceipt"), DataTable)
                    Dim gridDCPurReturn As New DCPurchaseReturn
                    gridDCPurReturn.GetParentObj(Me.Parent)
                    gridDCPurReturn.BeforeRowDelete(intRow, Cancel)
            End Select


            Dim intSaleIndex As Int16
            intSaleIndex = Session("SalesIndex")

            Select Case intSaleIndex
                Case 1
                    Dim dt As DataTable = CType(Session("SessSO"), DataTable)
                    If dt.Rows(intRow)("AllowDeletion") = 0 Then
                        Cancel = True
                    Else
                        Cancel = False
                    End If
                Case 2
                    Dim dt As DataTable = CType(HttpContext.Current.Session("SessDCSales"), DataTable)
                    Dim gridDCSales As New SalesDelivery
                    gridDCSales.GetParentObj(Me.Parent)
                    gridDCSales.BeforeRowDelete(intRow, Cancel)
                Case 3
                    Dim dt As DataTable = CType(HttpContext.Current.Session("SessDCSalesRet"), DataTable)
                    Dim gridDCSalesreturn As New Deliveryreturn
                    gridDCSalesreturn.GetParentObj(Me.Parent)
                    gridDCSalesreturn.BeforeRowDelete(intRow, Cancel)
                Case 4
                    Dim gridSalesInvoice As Grid_SalesInvoice = New Grid_SalesInvoice
                    gridSalesInvoice.GetParentObj(Me.Parent)
                    gridSalesInvoice.BeforeRowDelete(intRow, Cancel)
                Case 5
                    Dim dt As DataTable = CType(HttpContext.Current.Session("SessPurRtn"), DataTable)
                    Dim salesReturn As New Grid_SalesReturn
                    salesReturn.GetParentObj(Me.Parent)
                    salesReturn.BeforeRowDelete(intRow, Cancel)
                    '                    LoadTaxGrid()
            End Select


        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try


    End Sub
    Sub AfterRowDelete(ByVal RowIndex As Short)
        LoadTaxGrid()
        Dim intPurchaseIndex As Int16
        intPurchaseIndex = Session("PurchaseIndex")
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Select Case intPurchaseIndex
            Case 1 'Purchase Order
                sbSelectMaxUomScale("SessPO")
                Dim txtPartnumber As TextBox
                txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
                txtPartnumber.CssClass = "txtbox"
                sb_FocusTxt("txt_PartNumber")
            Case 2 ' DC Purchase
                Dim Grid_DCPurchase As New Grid_DCPurchase
                Grid_DCPurchase.GetParentObj(Me.Parent)
                'Grid_DCPurchase.HideCol(GVIdeaGrid)
                sbSelectMaxUomScale("SessDC")
            Case 3 'Purchase Bill
                Dim Grid_PurchaseBill As New Grid_PurchaseBill
                Grid_PurchaseBill.GetParentObj(Me.Parent)
                Grid_PurchaseBill.LoadTaxGrid()
                sbSelectMaxUomScale("SessPurBill")
            Case 4 'Purchase Receipt
                Dim gridPurReceipt As PurchaseReceipt = New PurchaseReceipt
                gridPurReceipt.GetParentObj(Me.Parent)
                LoadTaxGrid()
                sbSelectMaxUomScale("SessPurReceipt")
            Case 5
                LoadTaxGrid()
                sbSelectMaxUomScale("SessPurRet")
            Case 7
                LoadTaxGrid()
                sbSelectMaxUomScale("SessPurReturn")
        End Select
        Dim intSaleIndex As Int16
        intSaleIndex = Session("SalesIndex")

        Select Case intSaleIndex
            Case 1
                sbSelectMaxUomScale("SessSO")
            Case 2
                sbSelectMaxUomScale("SessDCSales")
            Case 3
                sbSelectMaxUomScale("SessDCSalesRet")
            Case 4 ' Sales Invoice
                Dim gridSalesInvoice As Grid_SalesInvoice = New Grid_SalesInvoice
                gridSalesInvoice.GetParentObj(Me.Parent)
                gridSalesInvoice.LoadTaxGrid()
                gridSalesInvoice.HideCol(GVIdeaGrid)
                sbSelectMaxUomScale("SessSI")
            Case 5
                LoadTaxGrid()
                sbSelectMaxUomScale("SessSalesRet")
            Case 7
                Dim grdpro As New Grid_Proforma
                grdpro.GetParentObj(Me.Parent)
                grdpro.CalculateTotals()
                sbSelectMaxUomScale("SessPI")
            Case 8
                Dim grdquot As New Grid_Quotation
                grdquot.GetParentObj(Me.Parent)
                grdquot.CalculateTotals()
                sbSelectMaxUomScale("SessQT")
                sb_FocusDDL("txt_PartNumber")
        End Select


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


        Dim intPurchaseIndex As Int16 = Session("purchaseindex")
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Select Case intPurchaseIndex
            Case 2 ' DC Purchase
                Dim Grid_DCPurchase As New Grid_DCPurchase
                Grid_DCPurchase.GetParentObj(Me.Parent)
                'Grid_DCPurchase.HideCol(GVIdeaGrid)
        End Select
        Dim intSaleIndex As Int16
        intSaleIndex = Session("SalesIndex")
        Select Case intSaleIndex
            Case 4
                Dim gridSalesInvoice As Grid_SalesInvoice = New Grid_SalesInvoice
                gridSalesInvoice.GetParentObj(Me.Parent)
                gridSalesInvoice.HideCol(GVIdeaGrid)
        End Select
    End Sub
    Sub ControlClear(ByRef Cancel As Boolean)
        Cancel = True
        Dim intPurchaseIndex As Int16 = Session("purchaseindex")
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        ' Dim hfocus As HiddenField = CType(Me.SECONDLEVEL.FindControl("hidfocus"), HiddenField)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Select Case intPurchaseIndex
            Case 1 ' Purchase Order
                Dim txtPartnumber As TextBox
                txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
                txtPartnumber.CssClass = "txtbox"
                sb_FocusTxt("txt_PartNumber")
                '  hfocus.Value = "6"
        End Select
        Dim intSaleIndex As Int16
        intSaleIndex = Session("SalesIndex")
        Select Case intSaleIndex
            Case 8
                sb_FocusDDL("txt_PartNumber")
        End Select
    End Sub
    Public Sub gridFill()

        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerrow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim dt As DataTable
            Dim intPurchaseIndex As Int16
            intPurchaseIndex = Session("purchaseindex")
            Select Case intPurchaseIndex
                Case 1 ' Purchase Order 
                    dt = CType(Session("SessPO"), DataTable)
                    If (dt.Rows.Count = 0 Or dt Is Nothing) Then
                        Me.SECONDLEVEL.bolHeaderFlag = False
                        Me.SECONDLEVEL.GridView_DataBind()
                        Me.SECONDLEVEL.GridHeader()
                        GVIdeaGrid.FooterRow.Visible = False
                        GVIdeaGrid.Rows(0).Visible = False
                    Else
                        GVIdeaGrid.DataSource = dt
                        GVIdeaGrid.DataBind()
                        If (GVIdeaGrid.Rows.Count >= 1) Then
                            Me.SECONDLEVEL.GridHeader()
                        End If
                    End If
                    sbSelectMaxUomScale("SessPO")
                Case 2

                    dt = CType(Session("SessDC"), DataTable)
                    If (dt.Rows.Count = 0 Or dt Is Nothing) Then
                        Me.SECONDLEVEL.bolHeaderFlag = False
                        Me.SECONDLEVEL.GridView_DataBind()
                        Me.SECONDLEVEL.GridHeader()
                        GVIdeaGrid.FooterRow.Visible = False
                        GVIdeaGrid.Rows(0).Visible = False
                    Else
                        GVIdeaGrid.DataSource = dt
                        GVIdeaGrid.DataBind()
                        If (GVIdeaGrid.Rows.Count >= 1) Then
                            Me.SECONDLEVEL.GridHeader()
                        End If
                    End If
                    Dim Grid_dcPurchase As New Grid_DCPurchase
                    Grid_dcPurchase.GetParentObj(Me.Parent)
                    'Grid_dcPurchase.HideCol(GVIdeaGrid)

                    sbSelectMaxUomScale("SessDC")

                Case 3

                    dt = CType(Session("SessPurBill"), DataTable)
                    If (dt.Rows.Count = 0 Or dt Is Nothing) Then
                        Me.SECONDLEVEL.bolHeaderFlag = False
                        Me.SECONDLEVEL.GridView_DataBind()
                        Me.SECONDLEVEL.GridHeader()
                        GVIdeaGrid.FooterRow.Visible = False
                        GVIdeaGrid.Rows(0).Visible = False
                    Else
                        GVIdeaGrid.DataSource = dt
                        GVIdeaGrid.DataBind()
                        If (GVIdeaGrid.Rows.Count >= 1) Then
                            Me.SECONDLEVEL.GridHeader()
                        End If
                    End If
                    Dim Grid_PurchaseBill As New Grid_PurchaseBill
                    Grid_PurchaseBill.GetParentObj(Me.Parent)
                    Grid_PurchaseBill.LoadTaxGrid()
                    sbSelectMaxUomScale("SessPurBill")

                Case 4
                    dt = CType(Session("SessPurReceipt"), DataTable)
                    If (dt.Rows.Count = 0 Or dt Is Nothing) Then
                        Me.SECONDLEVEL.bolHeaderFlag = False
                        Me.SECONDLEVEL.GridView_DataBind()
                        Me.SECONDLEVEL.GridHeader()
                        GVIdeaGrid.FooterRow.Visible = False
                        GVIdeaGrid.Rows(0).Visible = False
                    Else
                        GVIdeaGrid.DataSource = dt
                        GVIdeaGrid.DataBind()
                        If (GVIdeaGrid.Rows.Count >= 1) Then
                            Me.SECONDLEVEL.GridHeader()
                        End If
                    End If
                    LoadTaxGrid()
                Case 5
                    dt = CType(Session("SessPurRet"), DataTable)
                    If (dt.Rows.Count = 0 Or dt Is Nothing) Then
                        Me.SECONDLEVEL.bolHeaderFlag = False
                        Me.SECONDLEVEL.GridView_DataBind()
                        Me.SECONDLEVEL.GridHeader()
                        GVIdeaGrid.FooterRow.Visible = False
                        GVIdeaGrid.Rows(0).Visible = False
                    Else
                        GVIdeaGrid.DataSource = dt
                        GVIdeaGrid.DataBind()
                        If (GVIdeaGrid.Rows.Count >= 1) Then
                            Me.SECONDLEVEL.GridHeader()
                        End If
                    End If
                    Dim chkvat As CheckBox = CType(Me.Parent.FindControl("chkVat"), CheckBox)
                    Dim cbovat As DropDownList = CType(Me.Parent.FindControl("cboTax"), DropDownList)
                    Dim dtPurBill As DataTable = CType(Session("SessPurRet"), DataTable)
                    Dim gvtax As GridView = CType(Me.Parent.FindControl("gvtax"), GridView)
                    Dim pnltax As UpdatePanel = CType(Me.Parent.FindControl("pnltax"), UpdatePanel)
                    Dim hidpr As HiddenField = CType(Me.Parent.FindControl("hidpr"), HiddenField)
                    Dim gridPurchasereturn As New Grid_PurchaseReturn
                    'gridPurchasereturn.GetParentObj(Me.Parent)
                    'gridPurchasereturn.LoadTaxGrid(gvtax, chkvat, cbovat, hidpr.Value, pnltax)
                    'gridPurchasereturn.CalculateTotals()
                Case 7
                    dt = CType(Session("SessPurReturn"), DataTable)
                    If (dt.Rows.Count = 0 Or dt Is Nothing) Then
                        Me.SECONDLEVEL.bolHeaderFlag = False
                        Me.SECONDLEVEL.GridView_DataBind()
                        Me.SECONDLEVEL.GridHeader()
                        GVIdeaGrid.FooterRow.Visible = False
                        GVIdeaGrid.Rows(0).Visible = False
                    Else
                        GVIdeaGrid.DataSource = dt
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
                    dt = CType(Session("SessSO"), DataTable)
                    If (dt.Rows.Count = 0 Or dt Is Nothing) Then
                        Me.SECONDLEVEL.bolHeaderFlag = False
                        Me.SECONDLEVEL.GridView_DataBind()
                        Me.SECONDLEVEL.GridHeader()
                        GVIdeaGrid.FooterRow.Visible = False
                        GVIdeaGrid.Rows(0).Visible = False
                    Else
                        GVIdeaGrid.DataSource = dt
                        GVIdeaGrid.DataBind()
                        If (GVIdeaGrid.Rows.Count >= 1) Then
                            Me.SECONDLEVEL.GridHeader()
                        End If
                    End If
                Case 2
                    dt = CType(Session("SessDCSales"), DataTable)
                    If (dt.Rows.Count = 0 Or dt Is Nothing) Then
                        Me.SECONDLEVEL.bolHeaderFlag = False
                        Me.SECONDLEVEL.GridView_DataBind()
                        Me.SECONDLEVEL.GridHeader()
                        GVIdeaGrid.FooterRow.Visible = False
                        GVIdeaGrid.Rows(0).Visible = False
                    Else
                        GVIdeaGrid.DataSource = dt
                        GVIdeaGrid.DataBind()
                        If (GVIdeaGrid.Rows.Count >= 1) Then
                            Me.SECONDLEVEL.GridHeader()
                        End If
                    End If
                    Dim cboAgainst As DropDownList = CType(Me.Parent.FindControl("cboAgains"), DropDownList)
                    Dim btn_PartNumber As Button = CType(headerrow.FindControl("btn_PNO"), Button)
                    Dim ddSOItems As DropDownList = CType(headerrow.FindControl("dd_SOItem_SODetailId"), DropDownList)

                    If cboAgainst.SelectedItem.Value = "1" Then
                        GVIdeaGrid.Columns(0).HeaderStyle.CssClass = "hiddencol"
                        GVIdeaGrid.Columns(0).ItemStyle.CssClass = "hiddencol"
                        GVIdeaGrid.Columns(0).FooterStyle.CssClass = "hiddencol"
                        GVIdeaGrid.Columns(2).HeaderStyle.CssClass = "hiddencol"
                        GVIdeaGrid.Columns(2).ItemStyle.CssClass = "hiddencol"
                        GVIdeaGrid.Columns(2).FooterStyle.CssClass = "hiddencol"
                        GVIdeaGrid.Columns(4).HeaderStyle.CssClass = "viscol"
                        GVIdeaGrid.Columns(4).ItemStyle.CssClass = "viscol"
                        GVIdeaGrid.Columns(4).FooterStyle.CssClass = "viscol"
                        btn_PartNumber.CssClass = "viscol"
                        ddSOItems.Attributes.Add("disabled", True)
                    Else
                        GVIdeaGrid.Columns(0).HeaderStyle.CssClass = "viscol"
                        GVIdeaGrid.Columns(0).ItemStyle.CssClass = "viscol"
                        GVIdeaGrid.Columns(0).FooterStyle.CssClass = "viscol"
                        GVIdeaGrid.Columns(2).HeaderStyle.CssClass = "viscol"
                        GVIdeaGrid.Columns(2).ItemStyle.CssClass = "viscol"
                        GVIdeaGrid.Columns(2).FooterStyle.CssClass = "viscol"
                        GVIdeaGrid.Columns(4).HeaderStyle.CssClass = "hiddencol"
                        GVIdeaGrid.Columns(4).ItemStyle.CssClass = "hiddencol"
                        GVIdeaGrid.Columns(4).FooterStyle.CssClass = "hiddencol"
                        btn_PartNumber.CssClass = "hiddencol"
                        ddSOItems.Attributes.Remove("disabled")
                    End If
                    'If cboAgainst.SelectedItem.Value = "1" Then
                    '    GVIdeaGrid.Columns(0).HeaderStyle.CssClass = "hiddencol"
                    '    GVIdeaGrid.Columns(0).ItemStyle.CssClass = "hiddencol"
                    '    GVIdeaGrid.Columns(0).FooterStyle.CssClass = "hiddencol"
                    '    btn_PartNumber.CssClass = "viscol"
                    'Else
                    '    GVIdeaGrid.Columns(0).HeaderStyle.CssClass = "viscol"
                    '    GVIdeaGrid.Columns(0).ItemStyle.CssClass = "viscol"
                    '    GVIdeaGrid.Columns(0).FooterStyle.CssClass = "viscol"
                    '    btn_PartNumber.CssClass = "hiddencol"
                    'End If
                Case 3

                    dt = CType(Session("SessDCSalesRet"), DataTable)
                    If (dt.Rows.Count = 0 Or dt Is Nothing) Then
                        Me.SECONDLEVEL.bolHeaderFlag = False
                        Me.SECONDLEVEL.GridView_DataBind()
                        Me.SECONDLEVEL.GridHeader()
                        GVIdeaGrid.FooterRow.Visible = False
                        GVIdeaGrid.Rows(0).Visible = False
                    Else
                        GVIdeaGrid.DataSource = dt
                        GVIdeaGrid.DataBind()
                        If (GVIdeaGrid.Rows.Count >= 1) Then
                            Me.SECONDLEVEL.GridHeader()
                        End If
                    End If
                Case 4
                    dt = CType(Session("SessSI"), DataTable)
                    If (dt.Rows.Count = 0 Or dt Is Nothing) Then
                        Me.SECONDLEVEL.bolHeaderFlag = False
                        Me.SECONDLEVEL.GridView_DataBind()
                        Me.SECONDLEVEL.GridHeader()
                        GVIdeaGrid.FooterRow.Visible = False
                        GVIdeaGrid.Rows(0).Visible = False
                    Else
                        GVIdeaGrid.DataSource = dt
                        GVIdeaGrid.DataBind()
                        If (GVIdeaGrid.Rows.Count >= 1) Then
                            Me.SECONDLEVEL.GridHeader()
                        End If
                    End If
                    Dim inv As New Grid_SalesInvoice
                    inv.GetParentObj(Me.Parent)
                    inv.FillLaborCharge()
                    inv.HideCol(GVIdeaGrid)
                    inv.LoadTaxGrid()
                Case 5
                    dt = CType(Session("SessSalesRet"), DataTable)
                    If (dt.Rows.Count = 0 Or dt Is Nothing) Then
                        Me.SECONDLEVEL.bolHeaderFlag = False
                        Me.SECONDLEVEL.GridView_DataBind()
                        Me.SECONDLEVEL.GridHeader()
                        GVIdeaGrid.FooterRow.Visible = False
                        GVIdeaGrid.Rows(0).Visible = False
                    Else
                        GVIdeaGrid.DataSource = dt
                        GVIdeaGrid.DataBind()
                        If (GVIdeaGrid.Rows.Count >= 1) Then
                            Me.SECONDLEVEL.GridHeader()

                        End If
                    End If
                    LoadTaxGrid()
                    Dim isvat As CheckBox = CType(Me.Parent.FindControl("chkvat"), CheckBox)
                    Dim Taxid As DropDownList = CType(Me.Parent.FindControl("cboTax"), DropDownList)
                    Dim dtPurBill As DataTable = CType(Session("SessPurRet"), DataTable)
                    Dim gvtax As GridView = CType(Me.Parent.FindControl("gvtax"), GridView)
                    Dim pnltax As UpdatePanel = CType(Me.Parent.FindControl("pnltax"), UpdatePanel)
                    Dim hidsr As HiddenField = CType(Me.Parent.FindControl("hidsr"), HiddenField)
                    Dim GridSalesReturn As New Grid_SalesReturn
                    GridSalesReturn.GetParentObj(Me.Parent)
                    '                    GridSalesReturn.LoadTaxGrid(gvtax, isvat.Checked, Taxid.Text, hidsr.Value, pnltax)
                    GridSalesReturn.CalculateTotals()
                Case 7
                    dt = CType(Session("SessPI"), DataTable)
                    If (dt.Rows.Count = 0 Or dt Is Nothing) Then
                        Me.SECONDLEVEL.bolHeaderFlag = False
                        Me.SECONDLEVEL.GridView_DataBind()
                        Me.SECONDLEVEL.GridHeader()
                        GVIdeaGrid.FooterRow.Visible = False
                        GVIdeaGrid.Rows(0).Visible = False
                    Else
                        GVIdeaGrid.DataSource = dt
                        GVIdeaGrid.DataBind()
                        If (GVIdeaGrid.Rows.Count >= 1) Then
                            Me.SECONDLEVEL.GridHeader()
                        End If
                    End If
                    Dim grdpro As New Grid_Proforma
                    grdpro.GetParentObj(Me.Parent)
                    grdpro.CalculateTotals()
                Case 8
                    dt = CType(Session("SessQT"), DataTable)
                    If (dt.Rows.Count = 0 Or dt Is Nothing) Then
                        Me.SECONDLEVEL.bolHeaderFlag = False
                        Me.SECONDLEVEL.GridView_DataBind()
                        Me.SECONDLEVEL.GridHeader()
                        GVIdeaGrid.FooterRow.Visible = False
                        GVIdeaGrid.Rows(0).Visible = False
                    Else
                        GVIdeaGrid.DataSource = dt
                        GVIdeaGrid.DataBind()
                        If (GVIdeaGrid.Rows.Count >= 1) Then
                            Me.SECONDLEVEL.GridHeader()
                        End If
                    End If
                    Dim grdquot As New Grid_Quotation
                    grdquot.GetParentObj(Me.Parent)
                    grdquot.CalculateTotals()
            End Select
          
            Select Case intSalesIndex
                Case 8
                    sb_FocusDDL("txt_PartNumber")
            End Select
            'changed 
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Public Sub LoadTaxGrid()
        Try
            Dim intPurchaseIndex As Int16
            intPurchaseIndex = Session("purchaseindex")
            Select Case intPurchaseIndex
                Case 3
                    Dim Grid_PurchaseBill As New Grid_PurchaseBill
                    Grid_PurchaseBill.GetParentObj(Me.Parent)
                    Grid_PurchaseBill.LoadTaxGrid()
                Case 4
                    Dim gridPURReceipt As PurchaseReceipt = New PurchaseReceipt
                    gridPURReceipt.GetParentObj(Me.Parent)
                    Dim chkvat As CheckBox = CType(Me.Parent.FindControl("chkVat"), CheckBox)
                    Dim cbovat As DropDownList = CType(Me.Parent.FindControl("cboTax"), DropDownList)
                    Dim dtSaleRet As DataTable = CType(Session("SessPurReceipt"), DataTable)
                    Dim gvtax As GridView = CType(Me.Parent.FindControl("gvtax"), GridView)
                    Dim pnltax As UpdatePanel = CType(Me.Parent.FindControl("pnltax"), UpdatePanel)
                    Dim hidid As HtmlInputHidden = CType(Me.Parent.FindControl("hidid"), HtmlInputHidden)
                    '  gridPURReceipt.LoadTaxGrid(gvtax, chkvat, cbovat, hidid, pnltax)
                Case 5
                    Dim gridPurchasereturn As Grid_PurchaseReturn = New Grid_PurchaseReturn
                    Dim chkvat As CheckBox = CType(Me.Parent.FindControl("chkVat"), CheckBox)
                    Dim cbovat As DropDownList = CType(Me.Parent.FindControl("cboTax"), DropDownList)
                    Dim dtPurBill As DataTable = CType(Session("SessPurRet"), DataTable)
                    Dim gvtax As GridView = CType(Me.Parent.FindControl("gvtax"), GridView)
                    Dim pnltax As UpdatePanel = CType(Me.Parent.FindControl("pnltax"), UpdatePanel)
                    Dim hidpr As HiddenField = CType(Me.Parent.FindControl("hidpr"), HiddenField)
                    gridPurchasereturn.GetParentObj(Me.Parent)
                    '  gridPurchasereturn.LoadTaxGrid(gvtax, chkvat, cbovat, hidpr.Value, pnltax)
                    gridPurchasereturn.CalculateTotals()
            End Select
            Dim intSaleIndex As Int16
            intSaleIndex = Session("SalesIndex")
            Select Case intSaleIndex
                Case 5
                    Dim gridSalesreturn As Grid_SalesReturn = New Grid_SalesReturn
                    Dim chkvat As CheckBox = CType(Me.Parent.FindControl("chkVat"), CheckBox)
                    Dim cbovat As DropDownList = CType(Me.Parent.FindControl("cboTax"), DropDownList)
                    Dim dtSaleRet As DataTable = CType(Session("SessSalesRet"), DataTable)
                    Dim gvtax As GridView = CType(Me.Parent.FindControl("gvtax"), GridView)
                    Dim pnltax As UpdatePanel = CType(Me.Parent.FindControl("pnltax"), UpdatePanel)
                    Dim hidsr As HiddenField = CType(Me.Parent.FindControl("hidsr"), HiddenField)
                    gridSalesreturn.GetParentObj(Me.Parent)
                    '                    gridSalesreturn.LoadTaxGrid(gvtax, chkvat.Checked, cbovat.Text, hidsr.Value, pnltax)
                    gridSalesreturn.CalculateTotals()
                Case 4
                    Dim salesinv As Grid_SalesInvoice = New Grid_SalesInvoice
                    salesinv.GetParentObj(Me.Parent)
                    salesinv.LoadTaxGrid()
                Case 7
                    Dim grdpro As New Grid_Proforma
                    grdpro.GetParentObj(Me.Parent)
                    grdpro.CalculateTotals()
                Case 8
                    Dim grdquot As New Grid_Quotation
                    grdquot.GetParentObj(Me.Parent)
                    grdquot.CalculateTotals()
            End Select
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    'Sub sbSelectMaxUomScale(ByVal SessDtNm As String)
    '    Try

    '        Dim dtuom As New DataTable
    '        If (Not Session(SessDtNm) Is Nothing) Then
    '            dtuom = CType(Session(SessDtNm), DataTable)
    '            If (dtuom.Rows.Count > 0) Then
    '                Dim aruom(dtuom.Rows.Count) As Int16
    '                Dim lindex As Int16
    '                For lindex = 0 To dtuom.Rows.Count - 1
    '                    If (Not IsDBNull(dtuom.Rows(lindex)("uomscale"))) Then
    '                        aruom(lindex) = dtuom.Rows(lindex)("uomscale")
    '                    Else
    '                        aruom(lindex) = 0
    '                    End If
    '                Next
    '                Array.Sort(aruom)
    '                Array.Reverse(aruom)
    '                hidMaxUomScale.Value = aruom(0)
    '            Else
    '                hidMaxUomScale.Value = "0"
    '            End If
    '            'Dim dv = dtuom.DefaultView
    '            'dv.Sort = "UomScale desc"
    '            'If (Not IsDBNull(dv(0)("UomScale"))) Then
    '            '    hidMaxUomScale.Value = dv(0)("UomScale")

    '        Else
    '            hidMaxUomScale.Value = "0"
    '            'End If
    '        End If

    '    Catch ex As Exception
    '        Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
    '        lbex.Text = ex.Message
    '    End Try
    'End Sub
    Sub sbSelectMaxUomScale(ByVal SessDtNm As String)
        Try

            Dim dtuom As New DataTable
            If (Not Session(SessDtNm) Is Nothing) Then
                dtuom = CType(Session(SessDtNm), DataTable)
                If (dtuom.Rows.Count > 0) Then
                    Dim aruom(dtuom.Rows.Count) As Int16
                    Dim lindex As Int16
                    For lindex = 0 To dtuom.Rows.Count - 1

                        If IsColumnExists(dtuom, "uomscale") Then
                            If (Not IsDBNull(dtuom.Rows(lindex)("uomscale"))) Then
                                aruom(lindex) = dtuom.Rows(lindex)("uomscale")
                            Else
                                aruom(lindex) = 0
                            End If
                        Else
                            If (Not IsDBNull(dtuom.Rows(lindex)("scale"))) Then
                                aruom(lindex) = dtuom.Rows(lindex)("scale")
                            Else
                                aruom(lindex) = 0
                            End If
                        End If
                    Next
                    Array.Sort(aruom)
                    Array.Reverse(aruom)
                    hidMaxUomScale.Value = aruom(0)
                Else
                    hidMaxUomScale.Value = "0"
                End If
                'Dim dv = dtuom.DefaultView
                'dv.Sort = "UomScale desc"
                'If (Not IsDBNull(dv(0)("UomScale"))) Then
                '    hidMaxUomScale.Value = dv(0)("UomScale")

            Else
                hidMaxUomScale.Value = "0"
                'End If
            End If

        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try


    End Sub

    Function IsColumnExists(ByVal Dt As DataTable, ByVal ColumnName As String) As Boolean
        Try

            Dim strName As String
            strName = Dt.Columns(ColumnName).ColumnName
            Return True
        Catch ex As Exception
            Return False
        End Try

    End Function
    Public Sub sb_LoadInvoiceDet(ByVal saleid As Integer)
        Try
            Dim strparam As String = ""
            Dim ds As New DataSet
            Dim dt As New DataTable
            Dim dtother As New DataTable
            Dim dttax As New DataTable

            strparam = DBAC.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, saleid, 0)
            ds = DBAC.fn_sp_DataSet("sp_00479_S_SaleItemsDet", strparam)

            If Not ds Is Nothing Then
                If (ds.Tables(0).Rows.Count > 0) Then
                    dt = ds.Tables(0)
                    Session("SessSalesRet") = dt
                    dt = CType(Session("SessSalesRet"), System.Data.DataTable)
                    Session("SessSalesRet") = dt
                    ' gridFill()
                    Me.SECONDLEVEL.GridViewDataBind("SessSalesRet")

                    dtother = ds.Tables(1)
                    dttax = ds.Tables(2)
                    Session("DT_OthCharge") = dtother
                    Session("SalReturnTax") = dttax

                    'If dtother.Rows.Count > 0 Then
                    '    grdOthercharge.DataSource = dtother
                    '    grdOthercharge.DataBind()
                    'End If
                    'If dttax.Rows.Count > 0 Then
                    '    gvTax.DataSource = dttax
                    '    gvTax.DataBind()
                    'End If
                End If
            End If


        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Sub sb_FocusTxt(ByVal StrctrlNm As String)
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim txt_Ctrl As TextBox = CType(headerRow.FindControl(StrctrlNm), TextBox)
        Dim scr As ScriptManager = Me.Parent.FindControl("scriptmanager1")
        scr.SetFocus(txt_Ctrl)
    End Sub
    Sub sb_FocusDDL(ByVal StrctrlNm As String)
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim usrSL As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl(StrctrlNm), Usr_Ctrl_SearchListVer2)
        Dim pn As TextBox = CType(usrSL.FindControl("txtsearch"), TextBox)
        Dim scr As ScriptManager = Me.Parent.FindControl("scriptmanager1")
        scr.SetFocus(pn)
    End Sub
    Sub sb_CssDDL(ByVal StrctrlNm As String)
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim usrSL As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl(StrctrlNm), Usr_Ctrl_SearchListVer2)
        Dim pn As TextBox = CType(usrSL.FindControl("txtsearch"), TextBox)
        pn.CssClass = "txtbox_bold"
    End Sub
    Sub sb_CssDDLClear(ByVal StrctrlNm As String)
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim usrSL As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl(StrctrlNm), Usr_Ctrl_SearchListVer2)
        Dim pn As TextBox = CType(usrSL.FindControl("txtsearch"), TextBox)
        pn.CssClass = "txtbox"
    End Sub
    Sub sb_FocusBtn(ByVal StrctrlNm As String)
        Dim btn_Ctrl As Button = CType(Me.SECONDLEVEL.FindControl(StrctrlNm), Button)
        Dim scrScriptManger As ScriptManager = Me.Parent.FindControl("scriptmanager1")
        scrScriptManger.SetFocus(btn_Ctrl)
    End Sub
End Class
