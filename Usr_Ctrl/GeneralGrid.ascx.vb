Imports System.Xml
Imports System.Data

Partial Class Usr_Ctrl_GeneralGrid
    Inherits System.Web.UI.UserControl
    Dim DBAC As New DBAccess.DBAccess
    Dim strCurrentMode As String = "ICURRENT_AMD='X'"
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        GRID1_Load(sender, e)
    End Sub
    Public Sub sb_ctrlEnable()
        Dim gvbtnAdd As Button = CType(SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
        Dim gvbtnUpdate As Button = CType(SECONDLEVEL.FindControl("GridView_btnUpdate"), Button)
        gvbtnAdd.Visible = True
        gvbtnUpdate.Visible = False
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
    Public Sub EmptyGridload()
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
            Dim IntGeneralIndex As Int16
            IntGeneralIndex = Session("GeneralIndex")
            Select Case IntGeneralIndex
                Case 1
                    Dim sm As ScriptManager = Me.Parent.FindControl("ScriptManager1")
                    Session("tagNm") = "GD_Customer"
                    '    Page.RegisterStartupScript("Customer", "  <script language='JavaScript' src='../js/Grid_Customer.js' type='text/javascript' ></script>")
                Case 2
                    Session("tagNm") = "GD_Supplier"
                Case 3
                    Session("tagNm") = "GD_StockOutSP"
                    Page.RegisterStartupScript("StockOutSP", "  <script language='JavaScript' src='../js/Grid_StockOSP.js' type='text/javascript' ></script>")
                Case 4
                    Session("tagNm") = "GD_StockInSP"
                    Page.RegisterStartupScript("StockInward", "  <script language='JavaScript' src='../js/Grid_StockInward.js' type='text/javascript' ></script>")
                Case 5
                    Session("tagNm") = "GD_StockOutB"
                    Page.RegisterStartupScript("StockOutB", "  <script language='JavaScript' src='../js/Grid_StockOutB.js' type='text/javascript' ></script>")
                Case 6
                    Session("tagNm") = "GD_StockInBranch"
                    Page.RegisterStartupScript("StockInBranch", "  <script language='JavaScript' src='../js/Grid_StockInBranch.js' type='text/javascript' ></script>")
                Case 7
                    Session("tagNm") = "GD_MRN"
                    Page.RegisterStartupScript("MachineRec_Note", "  <script language='JavaScript' src='../js/Grid_MRN.js' type='text/javascript' ></script>")
                Case 9
                    Session("tagNm") = "GD_SpareIssue"
                    Page.RegisterStartupScript("SpareIssue", "  <script language='JavaScript' src='../js/Grid_SpareIssue.js' type='text/javascript' ></script>")
                Case 10
                    Session("tagNm") = "GD_SpareReturn"
                    Page.RegisterStartupScript("SpareIssue", "  <script language='JavaScript' src='../js/Grid_SpareReturn.js' type='text/javascript' ></script>")
                Case 11 ' Job Completion
                    Session("tagNm") = "GD_JC_Spares"
                    Page.RegisterStartupScript("JobCompletion_Spares", "  <script language='JavaScript' src='../js/Grid_JC_Spares.js' type='text/javascript' ></script>")
                Case 12
                    Session("tagNm") = "GD_Jobcard"
                    Page.RegisterStartupScript("Jod Details", "  <script language='JavaScript' src='../js/Grid_JobDetail.js' type='text/javascript' ></script>")
                Case 13
                    Session("tagNm") = "GD_MachineDelivery"
                    Page.RegisterStartupScript("MachineDelivery", "  <script language='JavaScript' src='../js/Grid_MachineDelivery.js' type='text/javascript' ></script>")
                Case 14
                    Session("tagNm") = "GD_OpeningLedger"
                    Page.RegisterStartupScript("OpeningLedger", "  <script language='JavaScript' src='../js/Grid_OpeningLedger.js' type='text/javascript' ></script>")
                Case 15
                    Session("tagNm") = "GD_Voucher"
                    Page.RegisterStartupScript("Voucher Types", "  <script language='JavaScript' src='../js/Grid_Voucher.js' type='text/javascript' ></script>")
                Case 16 'Opening Stock
                    Session("tagNm") = "GD_Openingstock"
                    Page.RegisterStartupScript("OpeningStock", "  <script language='JavaScript' src='../js/OpeningStock_Final.js' type='text/javascript' ></script>")
                Case 17 'Item Pricing
                    Session("tagNm") = "GD_Itempricing"
                    Page.RegisterStartupScript("Itempricing", "  <script language='JavaScript' src='../js/itemPricing_Final.js' type='text/javascript' ></script>")
                Case 18 'Physical Stock
                    Session("tagNm") = "GD_Physicalstock"
                    Page.RegisterStartupScript("Physicalstock", "  <script language='JavaScript' src='../js/Physicalstock_Final.js?v=1' type='text/javascript' ></script>")
                Case 19
                    Session("tagNm") = "GD_Receipts"
                    Page.RegisterStartupScript("Receipts", "  <script language='JavaScript' src='../js/Grid_Receipts.js' type='text/javascript' ></script>")
                Case 20
                    Session("tagNm") = "GD_Payment"
                    Page.RegisterStartupScript("Payment", "  <script language='JavaScript' src='../js/Grid_Payment.js' type='text/javascript' ></script>")
                Case 21
                    Session("tagNM") = "GD_GDelivery"
                    Page.RegisterStartupScript("GeneralDelivery", "  <script language='JavaScript' src='../js/Grid_GDelivery.js' type='text/javascript' ></script>")
                Case 22
                    Session("tagNM") = "GD_GInward"
                    Page.RegisterStartupScript("GeneralInward", "  <script language='JavaScript' src='../js/Grid_GInward.js' type='text/javascript' ></script>")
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
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            If (GVIdeaGrid.Rows.Count >= 1) Then
                Me.SECONDLEVEL.GridHeader()
            End If
            DBAC = New DBAccess.DBAccess()
            Dim lbl As Label = Me.SECONDLEVEL.FindControl("lblerrmsg")
            Dim IntGeneralIndex As Int16
            IntGeneralIndex = Session("GeneralIndex")
            Select Case IntGeneralIndex
                Case 1 ' Customers

                    Dim gv As GridView
                    gv = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
                    gv.DataSource = CType(Session("Sesscustomer"), DataTable)
                    gv.DataBind()

                    Dim gridcustomer As Grid_Customer = New Grid_Customer
                    gridcustomer.GetParentObj(Me.Parent)
                    '   gridcustomer.sb_LoadItems(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                Case 2 'supplier
                    Dim gridSupplier As Grid_Supplier = New Grid_Supplier
                    gridSupplier.GetParentObj(Me.Parent)
                    '  gridSupplier.sb_LoadItems(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                Case 3 'Stock out Stockpoint
                    Dim gridStockoutsp As Grid_StockOutSP = New Grid_StockOutSP
                    gridStockoutsp.GetParentObj(Me.Parent)
                    gridStockoutsp.sb_LoadItems(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), txtChangeIndex)
                Case 4
                    Dim GridStockIn As Grid_StockIn = New Grid_StockIn
                    GridStockIn.GetParentObj(Me.Parent)
                    '    GridStockIn.sb_LoadItems(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                Case 5
                    Dim gridStockoutB As Grid_StockOutB = New Grid_StockOutB
                    gridStockoutB.GetParentObj(Me.Parent)
                    gridStockoutB.sb_LoadItems(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), txtChangeIndex)
                Case 6
                    Dim GridStockInBranch As Grid_StockInBranch = New Grid_StockInBranch
                    GridStockInBranch.GetParentObj(Me.Parent)
                    GridStockInBranch.sb_LoadItems(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                Case 7
                    Dim gridMRN As Grid_MRN = New Grid_MRN
                    gridMRN.GetParentObj(Me.Parent)
                    gridMRN.sb_LoadItems(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), txtChangeIndex)
                Case 9
                    Dim GridSpareIssues As Grid_SpareIssues = New Grid_SpareIssues
                    GridSpareIssues.GetParentObj(Me.Parent)
                    GridSpareIssues.sb_LoadItems(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                Case 10
                    Dim GridSpareReturn As Grid_SpareReturn = New Grid_SpareReturn
                    GridSpareReturn.GetParentObj(Me.Parent)
                    GridSpareReturn.sb_LoadItems(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                Case 12
                    Dim gridJobDetail As Grid_JobDetail = New Grid_JobDetail
                    gridJobDetail.GetParentObj(Me.Parent)
                    gridJobDetail.sb_LoadItems(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), txtChangeIndex)
                Case 13
                    Dim GridMachineDelivery As Grid_MachineDelivery = New Grid_MachineDelivery
                    GridMachineDelivery.GetParentObj(Me.Parent)
                    Dim cbo_DelvType As DropDownList = CType(Me.Parent.FindControl("cboDelvType"), DropDownList)
                    Dim hid_customerid As HtmlInputHidden = CType(Me.Parent.FindControl("hidcustomerid"), HtmlInputHidden)
                    GridMachineDelivery.sb_LoadItems(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), hid_customerid.Value, cbo_DelvType.Text)
                Case 14
                    Dim GridOpeningLedger As Grid_OpeningLedger = New Grid_OpeningLedger
                    GridOpeningLedger.GetParentObj(Me.Parent)
                    Dim hid_id As HtmlInputHidden = CType(Me.Parent.FindControl("hidid"), HtmlInputHidden)
                    GridOpeningLedger.sb_LoadItems(GVIdeaGrid, hid_id.Value, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                Case 15
                    Dim GridVoucher As Grid_Voucher = New Grid_Voucher
                    GridVoucher.GetParentObj(Me.Parent)
                    Dim cbo_DelvType As DropDownList = CType(Me.Parent.FindControl("cboDelvType"), DropDownList)
                    '                    GridVoucher.sb_LoadItems(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), txtChangeIndex)
                Case 16
                    Dim GridOpeningStock As Grid_OpeningStock = New Grid_OpeningStock
                    GridOpeningStock.GetParentObj(Me.Parent)
                    Dim dd_OpenStock As DropDownList = CType(Me.Parent.FindControl("ddOpenStock"), DropDownList)
                    Dim dd_Branch As DropDownList = CType(Me.Parent.FindControl("ddBranch"), DropDownList)
                    Dim hid_id As HtmlInputHidden = CType(Me.Parent.FindControl("hidid"), HtmlInputHidden)
                    ' GridOpeningStock.sb_LoadItems(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), dd_OpenStock.Text, dd_Branch.Text)
                Case 17
                    Dim GridItemPricing As Grid_ItemPricing = New Grid_ItemPricing
                    GridItemPricing.GetParentObj(Me.Parent)
                    Dim itemdate As TextBox = CType(Me.Parent.FindControl("txtreqdt"), TextBox)
                    GridItemPricing.sb_LoadItems(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), itemdate.Text)
                Case 18
                    Dim GridphysicalStock As Grid_physicalStock = New Grid_physicalStock
                    GridphysicalStock.GetParentObj(Me.Parent)
                    Dim dd_PhysicalStock As DropDownList = CType(Me.Parent.FindControl("ddpPhyStock"), DropDownList)
                    Dim dd_Branch As DropDownList = CType(Me.Parent.FindControl("ddpBranch"), DropDownList)
                    '                    GridphysicalStock.sb_LoadItems(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), dd_PhysicalStock.Text, dd_Branch.Text)
                Case 19
                    Dim GridReceipts As Grid_Receipts = New Grid_Receipts
                    GridReceipts.GetParentObj(Me.Parent)
                    Dim customerid As HiddenField = CType(Me.Parent.FindControl("hidCustomerid"), HiddenField)
                    Dim hidReceiptid As HtmlInputHidden = CType(Me.Parent.FindControl("hidReceiptid"), HtmlInputHidden)
                    GridReceipts.sb_LoadItems(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), customerid.Value)
                Case 20
                    Dim GridPayments As Grid_Payments = New Grid_Payments
                    GridPayments.GetParentObj(Me.Parent)
                    '                    GridPayments.sb_LoadItems(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                Case 21
                    Dim GridGDelivery As Grid_GDelivery = New Grid_GDelivery
                    GridGDelivery.GetParentObj(Me.Parent)
                    '        GridGDelivery.sb_LoadItems(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                Case 22
                    Dim GridGInward As Grid_Inward = New Grid_Inward
                    GridGInward.GetParentObj(Me.Parent)
                    ' GridGInward.sb_LoadItems(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"))
            End Select
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
   
    Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean)
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            SECONDLEVEL.bolAfterGridLoadCancel = True
            Dim GVbtnAdd As Button = CType(Me.SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
            GVbtnAdd.Attributes.Add("onclick", "return fnGridValidate();")
            Dim lbl As Label = Me.SECONDLEVEL.FindControl("lblerrmsg")
            Dim IntGeneralIndex As Int16
            IntGeneralIndex = Session("GeneralIndex")
            Select Case IntGeneralIndex
                'Case 1 ' Customer
                '    Dim gridCustomer As Grid_Customer = New Grid_Customer
                '    gridCustomer.GetParentObj(Me.Parent)
                '    gridCustomer.sb_AferGridLoad(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), GVbtnAdd)
                '    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                '        SECONDLEVEL.GridViewDataBind("Sesscustomer")
                '    End If

                Case 1 ' Customer
                    Dim gridCustomer As Grid_Customer = New Grid_Customer
                    Dim dtsess As New DataTable
                    gridCustomer.GetParentObj(Me.Parent)
                    '    gridCustomer.sb_AferGridLoad(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), GVbtnAdd)
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        dtsess = Session("Sesscustomer")
                        If dtsess.Rows.Count > 0 Then
                            SECONDLEVEL.GridViewDataBind("Sesscustomer")
                        End If
                    End If
                    'Case 2 'Supplier
                    '    Dim gridSupplier As Grid_Supplier = New Grid_Supplier
                    '    gridSupplier.GetParentObj(Me.Parent)
                    '    gridSupplier.sb_AferGridLoad(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), GVbtnAdd)
                    '    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                    '        SECONDLEVEL.GridViewDataBind("Sesssupplier")
                    '    End If
                Case 2 'Supplier
                    Dim gridSupplier As Grid_Supplier = New Grid_Supplier
                    Dim dtsess As New DataTable
                    gridSupplier.GetParentObj(Me.Parent)
                    '  gridSupplier.sb_AferGridLoad(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), GVbtnAdd)
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        dtsess = Session("Sesssupplier")
                        If dtsess.Rows.Count > 0 Then
                            SECONDLEVEL.GridViewDataBind("Sesssupplier")
                        End If
                    End If
                Case 3
                    Dim gridStockoutsp As Grid_StockOutSP = New Grid_StockOutSP
                    gridStockoutsp.GetParentObj(Me.Parent)
                    Dim usrAMDVC As UserControl
                    usrAMDVC = Me.Parent.FindControl("AMDVC")
                    '     gridStockoutsp.sb_AferGridLoad(GVIdeaGrid, Request.QueryString("id"), Me.SECONDLEVEL.FindControl("lblerrmsg"), usrAMDVC)
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        SECONDLEVEL.GridViewDataBind("SessSOSP")
                    End If
                    sbSelectMaxUomScale("SessSOSP")
                Case 4
                    Dim GridStockIn As Grid_StockIn = New Grid_StockIn
                    Dim hid_sisp As HtmlInputHidden = CType(Me.Parent.FindControl("hidsisp"), HtmlInputHidden)
                    Dim hid_sosp As HtmlInputHidden = CType(Me.Parent.FindControl("hidsosp"), HtmlInputHidden)
                    GridStockIn.GetParentObj(Me.Parent)

                    '       GridStockIn.sb_AferGridLoad(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), GVbtnAdd, hid_sisp, hid_sosp)
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        SECONDLEVEL.GridViewDataBind("SessSPST")
                    End If
                    If (Request.QueryString("inid") <> "0" And Request.QueryString("inid") <> Nothing) Then
                        SECONDLEVEL.GridViewDataBind("SessSPST")
                    End If
                    Dim btnGridAdd As Button = CType(SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
                    btnGridAdd.CssClass = "hiddencol"
                    'Bharathi 16-Jul-2008
                    sbSelectMaxUomScale("SessSPST")
                    'Bharathi 16-Jul-2008
                Case 5
                    Dim gridStockoutb As Grid_StockOutB = New Grid_StockOutB
                    gridStockoutb.GetParentObj(Me.Parent)
                    Dim usrAMDVC As UserControl
                    usrAMDVC = Me.Parent.FindControl("AMDVC")
                    '      gridStockoutb.sb_AferGridLoad(GVIdeaGrid, Request.QueryString("id"), Me.SECONDLEVEL.FindControl("lblerrmsg"), usrAMDVC)
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        SECONDLEVEL.GridViewDataBind("SessSOB")
                    End If
                    sbSelectMaxUomScale("SessSOB")
                Case 6
                    Dim GridStockInBranch As Grid_StockInBranch = New Grid_StockInBranch
                    Dim hid_sib As HtmlInputHidden = CType(Me.Parent.FindControl("hidsib"), HtmlInputHidden)
                    Dim hid_sob As HtmlInputHidden = CType(Me.Parent.FindControl("hidsob"), HtmlInputHidden)
                    GridStockInBranch.GetParentObj(Me.Parent)

                    '   GridStockInBranch.sb_AferGridLoad(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), GVbtnAdd, hid_sib, hid_sob)
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        SECONDLEVEL.GridViewDataBind("SessSTB")
                    End If
                    If (Request.QueryString("inid") <> "0" And Request.QueryString("inid") <> Nothing) Then
                        SECONDLEVEL.GridViewDataBind("SessSTB")
                    End If
                    Dim btnGridAdd As Button = CType(SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
                    btnGridAdd.CssClass = "hiddencol"
                Case 7
                    Dim gridMRN As Grid_MRN = New Grid_MRN
                    gridMRN.GetParentObj(Me.Parent)
                    Dim usrAMDVC As UserControl
                    Dim dtsess As New DataTable
                    usrAMDVC = Me.Parent.FindControl("AMDVC")
                    '       gridMRN.sb_AferGridLoad(GVIdeaGrid, Request.QueryString("id"), Me.SECONDLEVEL.FindControl("lblerrmsg"), usrAMDVC)
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        dtsess = Session("SessMRN")
                        If dtsess.Rows.Count > 0 Then
                            SECONDLEVEL.GridViewDataBind("SessMRN")
                        End If
                    End If
                    loadDropdown(GVIdeaGrid)
                Case 9
                    Dim GridSpareIssues As Grid_SpareIssues = New Grid_SpareIssues
                    GridSpareIssues.GetParentObj(Me.Parent)
                    Dim hid_spiss As HtmlInputHidden = CType(Me.Parent.FindControl("hidspiss"), HtmlInputHidden)
                    '   GridSpareIssues.sb_AferGridLoad(GVIdeaGrid, hid_spiss.Value, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    'If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                    '    SECONDLEVEL.GridViewDataBind("SessSpareIss")
                    'End If
                Case 10
                    Dim GridSpareReturn As Grid_SpareReturn = New Grid_SpareReturn
                    GridSpareReturn.GetParentObj(Me.Parent)
                    Dim hid_sprtn As HtmlInputHidden = CType(Me.Parent.FindControl("hidsprtn"), HtmlInputHidden)
                    ' GridSpareReturn.sb_AferGridLoad(GVIdeaGrid, hid_sprtn.Value, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        SECONDLEVEL.GridViewDataBind("SessSpareRtn")
                    End If
                Case 11 ' Job Completion

           
                    Dim grdjc As New Grid_JC_Spares
                    grdjc.GetParentObj(Me.Parent)
                    '                    grdjc.sb_AferGridLoad(GVIdeaGrid, Request.QueryString("id"), Me.SECONDLEVEL.FindControl("lblerrmsg"), Me.SECONDLEVEL)
                    Dim btnGridAdd As Button = CType(SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
                    btnGridAdd.Style.Add("display", "none")
                Case 12
                    Dim gridJobDetail As Grid_JobDetail = New Grid_JobDetail
                    gridJobDetail.GetParentObj(Me.Parent)
                    Dim usrAMDVC As UserControl
                    Dim dtsess As New DataTable
                    usrAMDVC = Me.Parent.FindControl("AMDVC")
                    '            gridJobDetail.sb_AferGridLoad(GVIdeaGrid, Request.QueryString("id"), Me.SECONDLEVEL.FindControl("lblerrmsg"), usrAMDVC)
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        dtsess = Session("SessJobDetail")
                        If dtsess.Rows.Count > 0 Then
                            SECONDLEVEL.GridViewDataBind("SessJobDetail")
                        End If
                    End If
                    loaddropdown(GVIdeaGrid)
                Case 13
                    Dim GridMachineDelivery As Grid_MachineDelivery = New Grid_MachineDelivery
                    GridMachineDelivery.GetParentObj(Me.Parent)
                    Dim hid_mdid As HtmlInputHidden = CType(Me.Parent.FindControl("hidmdid"), HtmlInputHidden)
                    Dim hid_customerid As HtmlInputHidden = CType(Me.Parent.FindControl("hidcustomerid"), HtmlInputHidden)
                    '     GridMachineDelivery.sb_AferGridLoad(GVIdeaGrid, hid_mdid.Value, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        SECONDLEVEL.GridViewDataBind("SessMacDel")
                    End If
                Case 14
                    Dim GridOpeningLedger As Grid_OpeningLedger = New Grid_OpeningLedger
                    GridOpeningLedger.GetParentObj(Me.Parent)
                    Dim hid_id As HtmlInputHidden = CType(Me.Parent.FindControl("hidid"), HtmlInputHidden)

                    GridOpeningLedger.sb_AferGridLoad(GVIdeaGrid, hid_id.Value, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        SECONDLEVEL.GridViewDataBind("SessOpenLed")
                    End If
                Case 15
                    Dim GridVoucher As Grid_Voucher = New Grid_Voucher
                    GridVoucher.GetParentObj(Me.Parent)
                    Dim hid_id As HtmlInputHidden = CType(Me.Parent.FindControl("hidid"), HtmlInputHidden)
                    '                    GridVoucher.sb_AferGridLoad(GVIdeaGrid, hid_id.Value, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        SECONDLEVEL.GridViewDataBind("SessVOCType")
                    End If
                    loaddropdown(GVIdeaGrid)
                Case 16
                    Dim GridOpeningStock As Grid_OpeningStock = New Grid_OpeningStock
                    GridOpeningStock.GetParentObj(Me.Parent)

                    Dim branchid As HtmlInputHidden = CType(Me.Parent.FindControl("hidbranchid"), HtmlInputHidden)
                    'GridOpeningStock.sb_AferGridLoad(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        SECONDLEVEL.GridViewDataBind("SessOS")
                    End If
                Case 17
                    Dim GridItemPricing As Grid_ItemPricing = New Grid_ItemPricing
                    GridItemPricing.GetParentObj(Me.Parent)

                    Dim branchid As HtmlInputHidden = CType(Me.Parent.FindControl("hidbranchid"), HtmlInputHidden)
                    GridItemPricing.sb_AferGridLoad(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        SECONDLEVEL.GridViewDataBind("SessItem")
                    End If

                Case 18
                    Dim GridphysicalStock As Grid_physicalStock = New Grid_physicalStock
                    GridphysicalStock.GetParentObj(Me.Parent)

                    Dim branchid As HtmlInputHidden = CType(Me.Parent.FindControl("hidbranchid"), HtmlInputHidden)
                    '                    GridphysicalStock.sb_AferGridLoad(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        SECONDLEVEL.GridViewDataBind("SessPS")
                    End If
                Case 19
                    Dim GridReceipts As Grid_Receipts = New Grid_Receipts
                    GridReceipts.GetParentObj(Me.Parent)
                    Dim usrAMDVC As UserControl
                    Dim dtrep As New DataTable
                    usrAMDVC = Me.Parent.FindControl("AMDVC")
                    Dim hid_Receiptid As HtmlInputHidden = CType(Me.Parent.FindControl("hidReceiptid"), HtmlInputHidden)
                    Dim cbo_Against As DropDownList = CType(Me.Parent.FindControl("cboAgainst"), DropDownList)
                    '  GridReceipts.sb_AferGridLoad(GVIdeaGrid, hid_Receiptid.Value, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        If cbo_Against.SelectedValue = 1 Then
                            SECONDLEVEL.GridViewDataBind("SessReceipt")
                        Else
                            EmptyGridload()
                        End If
                    End If
                Case 20
                    Dim GridPayments As Grid_Payments = New Grid_Payments
                    GridPayments.GetParentObj(Me.Parent)
                    Dim dtPay As New DataTable
                    Dim branchid As HtmlInputHidden = CType(Me.Parent.FindControl("hidbranchid"), HtmlInputHidden)
                    Dim cbo_Against As DropDownList = CType(Me.Parent.FindControl("cboAgainst"), DropDownList)
                    '                    GridPayments.sb_AferGridLoad(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        If cbo_Against.SelectedValue = 1 Then
                            SECONDLEVEL.GridViewDataBind("SessPayment")
                        Else
                            EmptyGridload()
                        End If
                        loaddropdown(GVIdeaGrid)
                    End If
                Case 21
                    Dim GridGDelivery As Grid_GDelivery = New Grid_GDelivery
                    GridGDelivery.GetParentObj(Me.Parent)
                    Dim dtPay As New DataTable
                    'Dim branchid As HtmlInputHidden = CType(Me.Parent.FindControl("hidbranchid"), HtmlInputHidden)
                    'Dim cbo_Against As DropDownList = CType(Me.Parent.FindControl("cboAgainst"), DropDownList)
                    ' GridGDelivery.sb_AferGridLoad(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    Dim cbotype As DropDownList = CType(Parent.FindControl("cboType"), DropDownList)
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        SECONDLEVEL.GridViewDataBind("SessGDelivery")
                    End If
                    Dim btnGridAdd As Button = CType(SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
                    If cbotype.SelectedValue = 2 Then
                        GVIdeaGrid.Columns(3).HeaderStyle.CssClass = "viscol"
                        GVIdeaGrid.Columns(3).ItemStyle.CssClass = "viscol"
                        GVIdeaGrid.Columns(3).FooterStyle.CssClass = "viscol"
                    Else
                        GVIdeaGrid.Columns(3).HeaderStyle.CssClass = "hiddencol"
                        GVIdeaGrid.Columns(3).ItemStyle.CssClass = "hiddencol"
                        GVIdeaGrid.Columns(3).FooterStyle.CssClass = "hiddencol"
                    End If
                    If cbotype.SelectedValue = 1 Then
                        btnGridAdd.Style.Add("display", "none")
                    Else
                        btnGridAdd.Style.Add("display", "table-cell")
                    End If
                Case 22
                    Dim GridGInward As Grid_Inward = New Grid_Inward
                    GridGInward.GetParentObj(Me.Parent)
                    Dim dtPay As New DataTable
                    '    GridGInward.sb_AferGridLoad(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    Dim cbotype As DropDownList = CType(Parent.FindControl("cboType"), DropDownList)
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        SECONDLEVEL.GridViewDataBind("SessGInward")
                    End If

                    Dim btnGridAdd As Button = CType(SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
                    If cbotype.SelectedValue = 2 Then
                        GVIdeaGrid.Columns(3).HeaderStyle.CssClass = "viscol"
                        GVIdeaGrid.Columns(3).ItemStyle.CssClass = "viscol"
                        GVIdeaGrid.Columns(3).FooterStyle.CssClass = "viscol"
                    Else
                        GVIdeaGrid.Columns(3).HeaderStyle.CssClass = "hiddencol"
                        GVIdeaGrid.Columns(3).ItemStyle.CssClass = "hiddencol"
                        GVIdeaGrid.Columns(3).FooterStyle.CssClass = "hiddencol"
                    End If
                    If cbotype.SelectedValue = 1 Then
                        btnGridAdd.Style.Add("display", "none")
                    Else
                        btnGridAdd.Style.Add("display", "table-cell")
                    End If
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
            Dim IntGeneralIndex As Int16
            IntGeneralIndex = Session("GeneralIndex")
            Select Case IntGeneralIndex
                Case 1 'Customer
                    Dim GridCustomer As New Grid_Customer
                    GridCustomer.GetParentObj(Me.Parent)
                    '   GridCustomer.sb_AferRowAdd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                Case 2 ' Supplier
                    Dim gridSupplier As Grid_Supplier = New Grid_Supplier
                    gridSupplier.GetParentObj(Me.Parent)
                    '  gridSupplier.sb_AferRowAdd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                Case 3
                    Dim gridStockOutSP As Grid_StockOutSP = New Grid_StockOutSP
                    gridStockOutSP.GetParentObj(Me.Parent)
                    '          gridStockOutSP.sb_AferRowAdd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                    sbSelectMaxUomScale("SessSOSP")
                Case 4
                    'Bharathi 16-Jul-2008
                    sbSelectMaxUomScale("SessSPST")
                    'Bharathi 16-Jul-2008
                Case 5
                    Dim gridStockOutB As Grid_StockOutB = New Grid_StockOutB
                    gridStockOutB.GetParentObj(Me.Parent)
                    '       gridStockOutB.sb_AferRowAdd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                    sbSelectMaxUomScale("SessSOB")
                Case 7
                    Dim gridMRN As Grid_MRN = New Grid_MRN
                    gridMRN.GetParentObj(Me.Parent)
                    '      gridMRN.sb_AferRowAdd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                Case 11 ' Job Completion
                    Dim grdlc As New Grid_JC_Labour
                    grdlc.GetParentObj(Me.Parent)
                    grdlc.CalculateTotals()

                Case 12
                    Dim gridJobDetail As Grid_JobDetail = New Grid_JobDetail
                    gridJobDetail.GetParentObj(Me.Parent)
                    '      gridJobDetail.sb_AferRowAdd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                Case 14
                    Dim GridOpeningLedger As Grid_OpeningLedger = New Grid_OpeningLedger
                    GridOpeningLedger.GetParentObj(Me.Parent)
                    ' GridOpeningLedger.sb_AferRowAdd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                Case 15
                    Dim GridVoucher As Grid_Voucher = New Grid_Voucher
                    GridVoucher.GetParentObj(Me.Parent)
                    ' Dim hiddiv As HtmlInputHidden = CType(Me.Parent.FindControl("hiddiv"), HtmlInputHidden)
                    '                    GridVoucher.sb_AferRowAdd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), intRowIndex) ', hiddiv)
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                Case 19
                    Dim GridReceipts As Grid_Receipts = New Grid_Receipts
                    GridReceipts.GetParentObj(Me.Parent)
                    Dim hid_total As HiddenField = CType(Me.Parent.FindControl("hidtotal"), HiddenField)
                    'GridReceipts.chktotalamt(GVIdeaGrid, hid_total)
                Case 20
                    Dim GridPayments As Grid_Payments = New Grid_Payments
                    GridPayments.GetParentObj(Me.Parent)
                    '                    GridPayments.chktotalamt(GVIdeaGrid)
                Case 21
                    Dim GridGDelivery As Grid_GDelivery = New Grid_GDelivery
                    GridGDelivery.GetParentObj(Me.Parent)
                    ' GridGDelivery.sb_AferRowAdd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), intRowIndex)
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                    Dim cbotype As DropDownList = CType(Me.Parent.FindControl("cboType"), DropDownList)
                    Dim btnGridAdd As Button = CType(SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
                    If cbotype.SelectedValue = 2 Then
                        GVIdeaGrid.Columns(3).HeaderStyle.CssClass = "viscol"
                        GVIdeaGrid.Columns(3).ItemStyle.CssClass = "viscol"
                        GVIdeaGrid.Columns(3).FooterStyle.CssClass = "viscol"
                    Else
                        GVIdeaGrid.Columns(3).HeaderStyle.CssClass = "hiddencol"
                        GVIdeaGrid.Columns(3).ItemStyle.CssClass = "hiddencol"
                        GVIdeaGrid.Columns(3).FooterStyle.CssClass = "hiddencol"
                    End If
                    If cbotype.SelectedValue = 1 Then
                        btnGridAdd.Style.Add("display", "none")
                    Else
                        btnGridAdd.Style.Add("display", "table-cell")
                    End If

                Case 22
                    Dim GridGInward As Grid_Inward = New Grid_Inward
                    GridGInward.GetParentObj(Me.Parent)
                    '        GridGInward.sb_AferRowAdd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), intRowIndex)
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                    Dim cbotype As DropDownList = CType(Me.Parent.FindControl("cboType"), DropDownList)
                    Dim btnGridAdd As Button = CType(SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
                    If cbotype.SelectedValue = 2 Then
                        GVIdeaGrid.Columns(3).HeaderStyle.CssClass = "viscol"
                        GVIdeaGrid.Columns(3).ItemStyle.CssClass = "viscol"
                        GVIdeaGrid.Columns(3).FooterStyle.CssClass = "viscol"
                    Else
                        GVIdeaGrid.Columns(3).HeaderStyle.CssClass = "hiddencol"
                        GVIdeaGrid.Columns(3).ItemStyle.CssClass = "hiddencol"
                        GVIdeaGrid.Columns(3).FooterStyle.CssClass = "hiddencol"
                    End If
                    If cbotype.SelectedValue = 1 Then
                        btnGridAdd.Style.Add("display", "none")
                    Else
                        btnGridAdd.Style.Add("display", "table-cell")
                    End If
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
            Dim IntGeneralIndex As Int16
            IntGeneralIndex = Session("GeneralIndex")
            Select Case IntGeneralIndex
                Case 1 'Customer
                    Dim gridCustomer As Grid_Customer = New Grid_Customer
                    ' gridCustomer.sb_beforerowadd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
                Case 2 'Supplier
                    Dim gridSupplier As Grid_Supplier = New Grid_Supplier
                    gridSupplier.GetParentObj(Me.Parent)
                    '   gridSupplier.sb_beforerowadd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
                Case 3
                    Dim gridStockOutSP As Grid_StockOutSP = New Grid_StockOutSP
                    gridStockOutSP.GetParentObj(Me.Parent)
                    '     gridStockOutSP.sb_beforerowadd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                    If Cancel = False Then
                        lbl.Text = "Item - Duplication"
                    End If
                    sbSelectMaxUomScale("SessSOSP")
                Case 4
                    Dim GridStockIn As Grid_StockIn = New Grid_StockIn
                    GridStockIn.GetParentObj(Me.Parent)
                    '       GridStockIn.sb_beforerowadd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
                Case 5
                    Dim gridStockOutB As Grid_StockOutB = New Grid_StockOutB
                    gridStockOutB.GetParentObj(Me.Parent)
                    '    gridStockOutB.sb_beforerowadd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                    If Cancel = False Then
                        lbl.Text = "Item - Duplication"
                    End If
                    sbSelectMaxUomScale("SessSOB")
                Case 6
                    Dim GridStockInBranch As Grid_StockInBranch = New Grid_StockInBranch
                    GridStockInBranch.GetParentObj(Me.Parent)
                    '    GridStockInBranch.sb_beforerowadd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
                Case 7
                    Dim gridMRN As Grid_MRN = New Grid_MRN
                    gridMRN.GetParentObj(Me.Parent)
                    '         gridMRN.sb_beforerowadd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                    If Cancel = False Then
                        lbl.Text = "Item - Duplication"
                    End If
                Case 9
                    Dim GridSpareIssues As Grid_SpareIssues = New Grid_SpareIssues
                    GridSpareIssues.GetParentObj(Me.Parent)
                    '  GridSpareIssues.sb_beforerowadd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
                Case 10
                    Dim GridSpareReturn As Grid_SpareReturn = New Grid_SpareReturn
                    '   GridSpareReturn.GetParentObj(Me.Parent)
                    '  GridSpareReturn.sb_beforerowadd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
                Case 12
                    Dim gridJobDetail As Grid_JobDetail = New Grid_JobDetail
                    gridJobDetail.GetParentObj(Me.Parent)
                    '      gridJobDetail.sb_beforerowadd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                    If Cancel = False Then
                        lbl.Text = "Item - Duplication"
                    End If
                Case 13
                    Dim GridMachineDelivery As Grid_MachineDelivery = New Grid_MachineDelivery
                    GridMachineDelivery.GetParentObj(Me.Parent)
                    '  GridMachineDelivery.sb_beforerowadd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
                Case 14
                    Dim GridOpeningLedger As Grid_OpeningLedger = New Grid_OpeningLedger
                    GridOpeningLedger.GetParentObj(Me.Parent)
                    GridOpeningLedger.sb_beforerowadd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
                Case 15
                    Dim GridVoucher As Grid_Voucher = New Grid_Voucher
                    GridVoucher.GetParentObj(Me.Parent)
                    '                    GridVoucher.sb_beforerowadd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
                Case 16
                    Dim GridOpeningStock As Grid_OpeningStock = New Grid_OpeningStock
                    GridOpeningStock.GetParentObj(Me.Parent)
                    'GridOpeningStock.sb_beforerowadd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
                Case 18
                    Dim GridphysicalStock As Grid_physicalStock = New Grid_physicalStock
                    GridphysicalStock.GetParentObj(Me.Parent)
                    '                    GridphysicalStock.sb_beforerowadd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
                Case 17
                    Dim GridItemPricing As Grid_ItemPricing = New Grid_ItemPricing
                    GridItemPricing.GetParentObj(Me.Parent)

                    GridItemPricing.sb_beforerowadd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
                Case 19
                    Dim GridReceipts As Grid_Receipts = New Grid_Receipts
                    GridReceipts.GetParentObj(Me.Parent)
                    Dim hid_total As HiddenField = CType(Me.Parent.FindControl("hidtotal"), HiddenField)
                    ' GridReceipts.sb_beforerowadd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel, hid_total.Value)
                Case 20
                    Dim GridPayments As Grid_Payments = New Grid_Payments
                    GridPayments.GetParentObj(Me.Parent)
                    '                    GridPayments.sb_beforerowadd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
                Case 21
                    Dim GridGDelivery As Grid_GDelivery = New Grid_GDelivery
                    GridGDelivery.GetParentObj(Me.Parent)
                    '  GridGDelivery.sb_beforerowadd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
                Case 22
                    Dim GridGInward As Grid_Inward = New Grid_Inward
                    GridGInward.GetParentObj(Me.Parent)
                    '   GridGInward.sb_beforerowadd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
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

            Dim IntGeneralIndex As Int16
            IntGeneralIndex = Session("GeneralIndex")
            Select Case IntGeneralIndex
                Case 1 ' Customer
                    Dim GridCustomer As New Grid_Customer
                    '          GridCustomer.BeforeRowEdit(intRow, Cancel, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                Case 2 'Supplier
                    Dim gridSupplier As Grid_Supplier = New Grid_Supplier
                    gridSupplier.GetParentObj(Me.Parent)
                    '  gridSupplier.BeforeRowEdit(intRow, Cancel, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                Case 3
                    Dim gridStockOutSP As Grid_StockOutSP = New Grid_StockOutSP
                    gridStockOutSP.GetParentObj(Me.Parent)
                    '     gridStockOutSP.sb_BeforeRowEdit(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), intRow, Cancel)
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                    sbSelectMaxUomScale("SessSOSP")
                Case 4
                    Dim GridStockIn As Grid_StockIn = New Grid_StockIn
                    GridStockIn.GetParentObj(Me.Parent)
                    '                    GridStockIn.BeforeRowEdit(intRow, Cancel, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                Case 5
                    Dim gridStockOutSP As Grid_StockOutSP = New Grid_StockOutSP
                    gridStockOutSP.GetParentObj(Me.Parent)
                    '        gridStockOutSP.sb_BeforeRowEdit(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), intRow, Cancel)
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                    sbSelectMaxUomScale("SessSOB")
                Case 6
                    Dim GridStockInBranch As Grid_StockInBranch = New Grid_StockInBranch
                    GridStockInBranch.GetParentObj(Me.Parent)
                    '     GridStockInBranch.BeforeRowEdit(intRow, Cancel, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                Case 7
                    Dim gridMRN As Grid_MRN = New Grid_MRN
                    gridMRN.GetParentObj(Me.Parent)
                    '        gridMRN.sb_BeforeRowEdit(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), intRow, Cancel)
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                    Dim dt As DataTable = CType(HttpContext.Current.Session("SessMRN"), DataTable)
                    If dt.Rows(intRow)("AllowSelection") = 0 Then
                        Cancel = True
                    Else
                        Cancel = False
                    End If
                Case 9
                    Dim GridSpareIssues As Grid_SpareIssues = New Grid_SpareIssues
                    GridSpareIssues.GetParentObj(Me.Parent)
                    '    GridSpareIssues.BeforeRowEdit(intRow, Cancel, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                Case 10
                    Dim GridSpareReturn As Grid_SpareReturn = New Grid_SpareReturn
                    GridSpareReturn.GetParentObj(Me.Parent)
                    '  GridSpareReturn.BeforeRowEdit(intRow, Cancel, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                Case 12
                    Dim gridJobDetail As Grid_JobDetail = New Grid_JobDetail
                    gridJobDetail.GetParentObj(Me.Parent)
                    '        gridJobDetail.sb_BeforeRowEdit(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), intRow, Cancel)
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                Case 13
                    Dim GridMachineDelivery As Grid_MachineDelivery = New Grid_MachineDelivery
                    GridMachineDelivery.GetParentObj(Me.Parent)
                    '      GridMachineDelivery.BeforeRowEdit(intRow, Cancel, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                Case 14
                    Dim GridOpeningLedger As Grid_OpeningLedger = New Grid_OpeningLedger
                    GridOpeningLedger.GetParentObj(Me.Parent)
                    GridOpeningLedger.BeforeRowEdit(intRow, Cancel, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                Case 15
                    Dim GridVoucher As Grid_Voucher = New Grid_Voucher
                    GridVoucher.GetParentObj(Me.Parent)
                    '                    GridVoucher.sb_BeforeRowEdit(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), intRow, Cancel)
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
            End Select

        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub

    Sub BeforeRowUpdate(ByVal intRow As Int16, ByRef Cancel As Boolean)
        Cancel = True
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Cancel = True
        Dim IntGeneralIndex As Int16
        IntGeneralIndex = Session("GeneralIndex")
        Select Case IntGeneralIndex
            Case 19
                Dim GridReceipts As Grid_Receipts = New Grid_Receipts
                GridReceipts.GetParentObj(Me.Parent)
                Dim hid_total As HiddenField = CType(Me.Parent.FindControl("hidtotal"), HiddenField)
                '  GridReceipts.chktotalamt(GVIdeaGrid, hid_total)
            Case 20
                Dim GridPayments As Grid_Payments = New Grid_Payments
                GridPayments.GetParentObj(Me.Parent)
                '                GridPayments.chktotalamt(GVIdeaGrid)
        End Select
    End Sub
    Sub AfterRowUpdate(ByVal intRow As Int16)
        Dim IntGeneralIndex As Int16
        IntGeneralIndex = Session("GeneralIndex")
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Select Case IntGeneralIndex
            Case 11 ' Job Completion
                Dim grdlc As New Grid_JC_Labour
                grdlc.GetParentObj(Me.Parent)
                grdlc.CalculateTotals()
            Case 19
                Dim GridReceipts As Grid_Receipts = New Grid_Receipts
                GridReceipts.GetParentObj(Me.Parent)
                Dim hid_total As HiddenField = CType(Me.Parent.FindControl("hidtotal"), HiddenField)
                ' GridReceipts.chktotalamt(GVIdeaGrid, hid_total)
            Case 20
                Dim GridPayments As Grid_Payments = New Grid_Payments
                GridPayments.GetParentObj(Me.Parent)
                '                GridPayments.chktotalamt(GVIdeaGrid)
        End Select
    End Sub
    Sub AfterRowEdit(ByVal intRow As Int16)
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)

            Dim IntGeneralIndex As Int16
            IntGeneralIndex = Session("GeneralIndex")
            Select Case IntGeneralIndex
                Case 15
                    Dim GridVoucher As Grid_Voucher = New Grid_Voucher
                    GridVoucher.GetParentObj(Me.Parent)
                    '                    GridVoucher.sb_AferRowEdit(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), intRow)
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
            End Select
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Sub BeforeRowDelete(ByVal intRow As Int16, ByRef Cancel As Boolean)
        Try
            Cancel = True
            Dim IntGeneralIndex As Int16
            IntGeneralIndex = Session("GeneralIndex")
            Select Case IntGeneralIndex
                Case 3 ' Stock Out StockPoint
                    Dim dt As DataTable = CType(HttpContext.Current.Session("SessSOSP"), DataTable)
                    If dt.Rows(intRow)("AllowDeletion") = 0 Then
                        Cancel = True
                    Else
                        Cancel = False
                    End If
                    sbSelectMaxUomScale("SessSOSP")
                Case 5
                    Dim dt As DataTable = CType(HttpContext.Current.Session("SessSOB"), DataTable)
                    If dt.Rows(intRow)("AllowDeletion") = 0 Then
                        Cancel = True
                    Else
                        Cancel = False
                    End If
                    sbSelectMaxUomScale("SessSOB")
                Case 7
                    Dim dt As DataTable = CType(HttpContext.Current.Session("SessMRN"), DataTable)
                    If dt.Rows(intRow)("AllowDeletion") = 0 Then
                        Cancel = True
                    Else
                        Cancel = False
                    End If
                Case 11
                    Dim gdj As New Grid_JC_Spares
                    gdj.GetParentObj(Me.Parent)
                    gdj.BeforeRowDelete(intRow, Cancel)
                Case 15
                    Dim dt As DataTable = CType(HttpContext.Current.Session("SessVOCType"), DataTable)
                    If dt.Rows(intRow)("AllowDeletion") = 0 Then
                        Cancel = True
                    Else
                        Cancel = False
                    End If
                Case 20
                    Dim dt As DataTable = CType(HttpContext.Current.Session("SessPayment"), DataTable)
                    If dt.Rows(intRow)("AllowDeletion") = 0 Then
                        Cancel = True
                    Else
                        Cancel = False
                    End If
                Case 21
                    Dim dt As DataTable = CType(HttpContext.Current.Session("SessGDelivery"), DataTable)
                    If dt.Rows(intRow)("AllowDeletion") = 0 Then
                        Cancel = True
                    Else
                        Cancel = False
                    End If
                Case 22
                    Dim dt As DataTable = CType(HttpContext.Current.Session("SessGInward"), DataTable)
                    If dt.Rows(intRow)("AllowDeletion") = 0 Then
                        Cancel = True
                    Else
                        Cancel = False
                    End If
            End Select
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Sub AfterRowDelete(ByVal RowIndex As Short)
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)

            Dim IntGeneralIndex As Int16
            IntGeneralIndex = Session("GeneralIndex")
            Select Case IntGeneralIndex
                Case 3 ' Stock Out StockPoint
                    sbSelectMaxUomScale("SessSOSP")
                Case 4
                    'Bharathi 16-Jul-2008
                    sbSelectMaxUomScale("SessSPST")
                    'Bharathi 16-Jul-2008
                Case 5
                    sbSelectMaxUomScale("SessSOB")
                Case 11 ' Job Completion                    
                    Dim grdlc As New Grid_JC_Labour
                    grdlc.GetParentObj(Me.Parent)
                    grdlc.CalculateTotals()
                    sbSelectMaxUomScale("gd_jc_spares")
                Case 15
                    Dim GridVoucher As Grid_Voucher = New Grid_Voucher
                    GridVoucher.GetParentObj(Me.Parent)
                    '                    GridVoucher.sb_AferRowDelete(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), RowIndex)
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                Case 19
                    Dim GridReceipts As Grid_Receipts = New Grid_Receipts
                    GridReceipts.GetParentObj(Me.Parent)
                    Dim hid_total As HiddenField = CType(Me.Parent.FindControl("hidtotal"), HiddenField)
                    ' GridReceipts.chktotalamt(GVIdeaGrid, hid_total)
                Case 20
                    Dim GridPayments As Grid_Payments = New Grid_Payments
                    GridPayments.GetParentObj(Me.Parent)
                    '                    GridPayments.chktotalamt(GVIdeaGrid)
            End Select
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Sub BeforeColumnEdit(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String)

    End Sub
    Sub BeforeColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String)
       
    End Sub
    Sub AfterColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByVal Value As String)

    End Sub
    Sub ControlClear(ByRef Cancel As Boolean)
        Cancel = True
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Try
            Dim IntGeneralIndex As Int16
            IntGeneralIndex = Session("GeneralIndex")
            Select Case IntGeneralIndex
                Case 7
                    Cancel = False
                    Dim gridMRN As Grid_MRN = New Grid_MRN
                    gridMRN.GetParentObj(Me.Parent)
                    '     gridMRN.sb_ControlClear(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
                    loadDropdown(GVIdeaGrid)
                Case 12
                    Cancel = False
                    loaddropdown(GVIdeaGrid)
                Case 15
                    Cancel = False
                    loaddropdown(GVIdeaGrid)
                Case 20
                    Cancel = False
                    Dim GridPayments As Grid_Payments = New Grid_Payments
                    GridPayments.GetParentObj(Me.Parent)
                    '                    GridPayments.sb_ControlClear(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
                    loaddropdown(GVIdeaGrid)
            End Select
        Catch ex As Exception

        End Try
    End Sub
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
    Public Sub gridFill()

        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerrow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim dt As DataTable
            dt = Nothing
            Dim IntGeneralIndex As Int16
            IntGeneralIndex = Session("GeneralIndex")
            Select Case IntGeneralIndex
                Case 1 ' Customer
                    dt = CType(Session("Sesscustomer"), DataTable)
                Case 2 'Supplier
                    dt = CType(Session("Sesssupplier"), DataTable)
                Case 3
                    dt = CType(Session("SessSOSP"), DataTable)
                Case 4
                    dt = CType(Session("SessSPST"), DataTable)
                Case 5
                    dt = CType(Session("SessSOB"), DataTable)
                Case 6
                    dt = CType(Session("SessSTB"), DataTable)
                Case 7
                    dt = CType(Session("SessMRN"), DataTable)
                Case 9
                    dt = CType(Session("SessSpareIss"), DataTable)
                Case 10
                    dt = CType(Session("SessSpareRtn"), DataTable)
                Case 11 ' Job Completion
                    dt = CType(Session("gd_jc_spares"), DataTable)
                    Dim grdlc As New Grid_JC_Labour
                    grdlc.GetParentObj(Me.Parent)
                    grdlc.CalculateTotals()
                Case 12
                    Dim GV_btnAdd As Button = CType(Me.SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
                    Dim GV_btnClear As Button = CType(Me.SECONDLEVEL.FindControl("btnClear"), Button)
                    GVIdeaGrid.Enabled = True
                    GV_btnAdd.Enabled = True
                    GV_btnClear.Enabled = True
                    dt = CType(Session("SessJobDetail"), DataTable)
                Case 13
                    dt = CType(Session("SessMacDel"), DataTable)
                Case 14
                    dt = CType(Session("SessOpenLed"), DataTable)
                Case 15
                    dt = CType(Session("SessVOCType"), DataTable)
                Case 16
                    dt = CType(Session("SessOS"), DataTable)
                Case 17
                    dt = CType(Session("SessItem"), DataTable)
                Case 18
                    dt = CType(Session("SessPS"), DataTable)
                Case 19
                    dt = CType(Session("SessReceipt"), DataTable)
                    Dim GridReceipts As Grid_Receipts = New Grid_Receipts
                    GridReceipts.GetParentObj(Me.Parent)
                    Dim hid_total As HiddenField = CType(Me.Parent.FindControl("hidtotal"), HiddenField)
                    ' GridReceipts.chktotalamt(GVIdeaGrid, hid_total)
                Case 20
                    dt = CType(Session("SessPayment"), DataTable)
                    Dim GridPayments As Grid_Payments = New Grid_Payments
                    GridPayments.GetParentObj(Me.Parent)
                    '                    GridPayments.chktotalamt(GVIdeaGrid)
                Case 21
                    dt = CType(Session("SessGDelivery"), DataTable)
                Case 22
                    dt = CType(Session("SessGInward"), DataTable)
            End Select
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
            Select Case IntGeneralIndex
                Case 12
                    loaddropdown(GVIdeaGrid)
                Case 15
                    loaddropdown(GVIdeaGrid)
                Case 20
                    loaddropdown(GVIdeaGrid)
            End Select
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Public Sub DisabledGrid()
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        SECONDLEVEL.bolAfterGridLoadCancel = True
        Dim GVbtnAdd As Button = CType(Me.SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
        Dim GVbtnClear As Button = CType(Me.SECONDLEVEL.FindControl("btnClear"), Button)
        Dim gridJobDetail As Grid_JobDetail = New Grid_JobDetail
        gridJobDetail.GetParentObj(Me.Parent)
        gridJobDetail.sb_disabledGrid(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), GVbtnAdd, GVbtnClear)
    End Sub
    Public Sub DisabledGridAdd()
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Dim btnGridAdd As Button = CType(Me.SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
        Dim cbotype As DropDownList = CType(Parent.FindControl("cboType"), DropDownList)
        If cbotype.SelectedValue = 2 Then
            GVIdeaGrid.Columns(3).HeaderStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(3).ItemStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(3).FooterStyle.CssClass = "viscol"
        Else
            GVIdeaGrid.Columns(3).HeaderStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(3).ItemStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(3).FooterStyle.CssClass = "hiddencol"
        End If
        If cbotype.SelectedValue = 1 Then
            btnGridAdd.Style.Add("display", "none")
        Else
            btnGridAdd.Style.Add("display", "table-cell")
        End If
    End Sub

    Public Sub loaddropdown(ByVal GVIdeaGrid As GridView)
        Dim ds As New DataSet
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim strparam As String
        Dim IntGeneralIndex As Int16
        IntGeneralIndex = Session("GeneralIndex")
        Select Case IntGeneralIndex
            Case 7
                Dim dd_Machine As DropDownList = CType(headerRow.FindControl("dd_MachineId"), DropDownList)
                Dim txt_Serialno As TextBox = CType(headerRow.FindControl("txt_Serialno"), TextBox)
                strparam = ""
                txt_Serialno.Attributes.Remove("disabled")
                dd_Machine.Enabled = True
                ds = DBAC.fn_sp_DataSetTblNm("SP_00912_s_Machine", strparam, "Machine")
                If Not ds Is Nothing Then
                    DBAC.sb_SelectInAssign_SI(dd_Machine, "Name", "MachineID", ds.Tables("Machine"))
                    If ds.Tables("Machine").Rows.Count = 1 Then
                        DBAC.sb_SelectInList(dd_Machine, ds.Tables("Machine").Rows(0)("MachineID"))
                    End If
                End If
            Case 12
                Dim dd_Complaint As DropDownList = CType(headerRow.FindControl("dd_ComplaintId"), DropDownList)
                Dim txtJobComplaintID As TextBox = CType(headerRow.FindControl("txt_JobComplaintID"), TextBox)
                strparam = ""
                txtJobComplaintID.Text = "0"
                ds = DBAC.fn_sp_DataSetTblNm("SP_00984_s_Complaint", strparam, "Complaints")
                If Not ds Is Nothing Then
                    DBAC.sb_SelectInAssign_SI(dd_Complaint, "Name", "ComplaintID", ds.Tables("Complaints"))
                    If ds.Tables("Complaints").Rows.Count = 1 Then
                        DBAC.sb_SelectInList(dd_Complaint, ds.Tables("Complaints").Rows(0)("ComplaintID"))
                    End If
                End If

            Case 15
                Dim dt As DataTable
                Dim ddACType As DropDownList = CType(headerRow.FindControl("dd_ACTypeId"), DropDownList)
                Dim ddACType_ID As HiddenField = CType(headerRow.FindControl("dd_ACType_Id"), HiddenField)
                Dim hid_Debit As HtmlInputHidden = CType(Me.Parent.FindControl("hidDebit"), HtmlInputHidden)
                Dim hid_Credit As HtmlInputHidden = CType(Me.Parent.FindControl("hidCredit"), HtmlInputHidden)
                Dim uplhid As UpdatePanel = CType(Me.Parent.FindControl("UpdatePanelHidden"), UpdatePanel)
                Dim txtDebit As TextBox = CType(headerRow.FindControl("txt_Debit"), TextBox)
                Dim txtCredit As TextBox = CType(headerRow.FindControl("txt_Credit"), TextBox)
                Dim inti As Int16
                Dim intACType As Int16 = 0
                Dim intAmount As Double = 0
                Dim intCRAmt, intDRAmt As Double
                Dim lstACT As New ListItem
                lstACT = New ListItem("CR", 1)
                ddACType.Items.Add(lstACT)
                lstACT = New ListItem("DB", 2)
                ddACType.Items.Add(lstACT)
                dt = CType(Session("SessVOCType"), DataTable)
                If dt.Rows.Count >= 1 Then
                    If Not IsDBNull(dt.Rows(dt.Rows.Count - 1).Item("ACType_id")) Then
                        intACType = CInt(dt.Rows(dt.Rows.Count - 1).Item("ACType_id"))
                    End If
                    For inti = 0 To dt.Rows.Count - 1
                        If Not IsDBNull(dt.Rows(inti).Item("Credit")) Then
                            intCRAmt += CDbl(dt.Rows(inti).Item("Credit"))
                        End If
                        If Not IsDBNull(dt.Rows(inti).Item("Debit")) Then
                            intDRAmt += CDbl(dt.Rows(inti).Item("Debit"))
                        End If
                    Next
                    hid_Debit.Value = intDRAmt
                    hid_Credit.Value = intCRAmt
                    uplhid.Update()
                    intAmount = intCRAmt - intDRAmt
                    If intACType = 1 Then
                        If hid_Credit.Value >= hid_Debit.Value Then
                            ddACType.SelectedIndex = 1
                            ddACType_ID.Value = 2
                            If intAmount < 0 Then
                                txtDebit.Text = intAmount * -1
                            Else
                                txtDebit.Text = intAmount
                            End If
                        Else
                            ddACType.SelectedIndex = 0
                            ddACType_ID.Value = 1
                            If intAmount < 0 Then
                                txtCredit.Text = intAmount * -1
                            Else
                                txtCredit.Text = intAmount
                            End If
                        End If
                    Else
                        If hid_Debit.Value >= hid_Credit.Value Then
                            ddACType.SelectedIndex = 0
                            ddACType_ID.Value = 1
                            If intAmount < 0 Then
                                txtCredit.Text = intAmount * -1
                            Else
                                txtCredit.Text = intAmount
                            End If
                        Else
                            ddACType.SelectedIndex = 1
                            ddACType_ID.Value = 2
                            If intAmount < 0 Then
                                txtDebit.Text = intAmount * -1
                            Else
                                txtDebit.Text = intAmount
                            End If
                        End If
                    End If
                End If

            Case 20
                Dim dt As DataTable
                Dim ddVType As DropDownList = CType(headerRow.FindControl("dd_VTypeId"), DropDownList)
                Dim ddVType_ID As HiddenField = CType(headerRow.FindControl("dd_VType_Id"), HiddenField)
                Dim lstACT As New ListItem
                dt = CType(Session("SessPayment"), DataTable)
                lstACT = New ListItem("PurBill", 1)
                ddVType.Items.Add(lstACT)
                lstACT = New ListItem("PurReceipt", 2)
                ddVType.Items.Add(lstACT)
                ddVType_ID.Value = 1
        End Select
    End Sub
End Class
