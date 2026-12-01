Imports System.Data.SqlClient
Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine
Imports System.IO
Partial Class Reports_RP_ProformaInvoiceRegNew
    Inherits System.Web.UI.Page
    Dim crReportDocumentMain As New ReportDocument()
    Dim crReportDocumentMainMaster As New ReportDocument()
    Dim Dsproformainvoicereg_new As New DsProformaInvoiceNew
    Dim DsProfrmInvRegTax As New DSProformaInvoiceTax_new
    Dim DsProfrmInvRegOC As New DsProformaInvoiceOC_new
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim strparamSubTax As String
    Dim strparamSubOthers As String
    Dim alstrSQL As String
    Dim alstrSQLMaster As String
    Dim alstrSQLSubTax As String
    Dim alstrSQLSubOthers As String
    Dim strdatime As String
    Dim strPBillCurDate As String
    Dim rpPBillDate As String
    Dim rpPBillNo As String
    Dim rpCustomer As String
    Dim rpSuppRefNo As String
    Dim rpStockpint As String
    Dim rpItem As String
    Dim rporderby As String
    Dim rporderdisp As String
    Dim ReportFileNameMain As String
    Dim strPartNumber As String
    Dim strInvType As String
    Dim strTax As String
    Dim strBillAgainst As String
    Dim strpath As String = ""
    Dim strLocation As String
    Dim rporderfirst As String
    Dim strSalesExecutive As String
    Dim strChargeType As String
    Dim strSaleType As String
    Dim modRights As New ModuleRights
    Dim ds As New DataSet
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            Me.ClientScript.RegisterStartupScript(Me.GetType, "test", "<script language='javascript'>RequestHandlerload();</script>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "testtype", "<script language='javascript'>fnchkchange(1);</script>")
            strdatime = dbac.fn_LocalDt(Session("offset"))
            hidCurrDt.Value = strdatime
            'Me.btnSearch.Attributes.Add("OnClick", "return fnproformainvvoucherdate();")
            ' Me.btnSearch.Attributes.Add("OnClick", "return fnVouchernoSelected();")
            'Me.btnSearch.Attributes.Add("OnClick", "return fnFromToDateCompareValidate();")
            Me.lblErrMsg.Text = ""
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()

            sb_ModuleDet()

            If Not Page.IsPostBack Then
                modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
                ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
                sb_Rights()
                db_loaddropdown()
                chkReportType.Checked = False
                hidoption.Value = 0
            Else
                Me.sb_SetParamValues()
                sb_FillDataSets()
                sb_LoadReport()
            End If
            If chkReportType.Checked = True Then
                Me.usrctrlPartNumber.UsrCtrlEnabled = True
                Me.usrctrlPartNumber.UsrCtrl_AcceptChanges()
                Me.usrctrlItem.UsrCtrlEnabled = True
                Me.usrctrlItem.UsrCtrl_AcceptChanges()
            Else
                usrctrlPartNumber.UsrCtrlText = ""
                usrctrlItem.UsrCtrlText = ""
                hiditem.Value = ""
                hidPartNumber.Value = ""
                Me.usrctrlPartNumber.UsrCtrlEnabled = False
                Me.usrctrlPartNumber.UsrCtrl_AcceptChanges()
                Me.usrctrlItem.UsrCtrlEnabled = False
                Me.usrctrlItem.UsrCtrl_AcceptChanges()
            End If
            If chkReportType.Checked = True Then
                If usrctrlPartNumber.UsrCtrlText <> "" Then
                    usrctrlItem.UsrCtrlEnabled = False
                Else
                    usrctrlItem.UsrCtrlEnabled = True
                End If
            End If
            If hidoption.Value <> 0 Then
                cbochargetype.SelectedValue = hidoption.Value
                cbochargetype.Enabled = False
            Else
                cbochargetype.Enabled = True
            End If
            'Shajdheen.S
            sb_Assignvalues() ' To Enable Customer Property Search must add default scripts USP_G_10102_S_CustProperties,USP_G_10101_S_CustPropertyGroup
        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub
    Private Sub sb_LoadReport()
        Try
            If chkReportType.Checked = True Then
                ReportFileNameMain = Server.MapPath(".") & "\ProformaInvoiceReg_new.rpt"
                crReportDocumentMain.Load(ReportFileNameMain)
                crReportDocumentMain.SetDataSource(Session("Dsproformainvoicereg_new"))
                ' crReportDocumentMain.Subreports("ProformaInvoiceRegTax").SetDataSource("ProformaInvoiceRegTax")
                crReportDocumentMain.Subreports("ProformaInvoiceRegTax").SetDataSource(Session("DsProfrmInvRegTax"))
                crReportDocumentMain.Subreports("ProformaInvoiceRegOC").SetDataSource(Session("DsProfrmInvRegOC"))
                crReportDocumentMain.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                crReportDocumentMain.SetParameterValue("ReportDateTime", strdatime)
                crReportDocumentMain.SetParameterValue("strBillDate", rpPBillDate)
                crReportDocumentMain.SetParameterValue("strBillNo", rpPBillNo)
                crReportDocumentMain.SetParameterValue("strCustomer", rpCustomer)
                'crReportDocumentMain.SetParameterValue("strStockpoint", rpStockpint)
                crReportDocumentMain.SetParameterValue("strItem", rpItem)
                crReportDocumentMain.SetParameterValue("strPartNumber", strPartNumber)
                'crReportDocumentMain.SetParameterValue("strInvType", strInvType)
                crReportDocumentMain.SetParameterValue("strTax", strTax)
                crReportDocumentMain.SetParameterValue("strBillAgainst", strBillAgainst)
                crReportDocumentMain.SetParameterValue("strSalesExecutive", strSalesExecutive)
                crReportDocumentMain.SetParameterValue("rporderdisp", rporderdisp)
                crReportDocumentMain.SetParameterValue("rppath", strpath)
                crReportDocumentMain.SetParameterValue("rpCharge", strChargeType)
                ' crReportDocumentMain.SetParameterValue("strSaleType", strSaleType)
                crReportDocumentMain.DataDefinition.FormulaFields("GrpSort").Text = rporderby
                CRVSalesInvoiceReg.DataBind()
                CRVSalesInvoiceReg.ReportSource = crReportDocumentMain
                'CRVSalesInvoiceReg.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                'CRVSalesInvoiceReg.SeparatePages = False
            Else
                ReportFileNameMain = Server.MapPath(".") & "\ProformaInvoiceRegMaster_new.rpt"
                crReportDocumentMain.Load(ReportFileNameMain)
                crReportDocumentMain.SetDataSource(Session("InvMaster"))
                crReportDocumentMain.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                crReportDocumentMain.SetParameterValue("ReportDateTime", strdatime)
                crReportDocumentMain.SetParameterValue("strBillDate", rpPBillDate)
                crReportDocumentMain.SetParameterValue("strBillNo", rpPBillNo)
                crReportDocumentMain.SetParameterValue("strCustomer", rpCustomer)
                'crReportDocumentMain.SetParameterValue("strStockpoint", rpStockpint)
                crReportDocumentMain.SetParameterValue("strItem", rpItem)
                crReportDocumentMain.SetParameterValue("strPartNumber", strPartNumber)
                'crReportDocumentMain.SetParameterValue("strInvType", strInvType)
                crReportDocumentMain.SetParameterValue("strTax", strTax)
                crReportDocumentMain.SetParameterValue("strBillAgainst", strBillAgainst)
                crReportDocumentMain.SetParameterValue("strSalesExecutive", strSalesExecutive)
                crReportDocumentMain.SetParameterValue("rporderdisp", rporderdisp)
                crReportDocumentMain.SetParameterValue("rpCharge", strChargeType)
                crReportDocumentMain.DataDefinition.FormulaFields("GrpSort").Text = rporderby
                crReportDocumentMain.DataDefinition.FormulaFields("GrpSort1").Text = rporderfirst
                ' crReportDocumentMain.SetParameterValue("strSaleType", strSaleType)
                CRVSalesInvoiceReg.DataBind()
                CRVSalesInvoiceReg.ReportSource = crReportDocumentMain
                'CRVSalesInvoiceReg.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                'CRVSalesInvoiceReg.SeparatePages = False
            End If
            If hidPartNumber.Value = "" Then
                hidItemID.Value = ""
            End If
            usrctrlCustomer.UsrCtrlText = hidCustomer.Value
            usrctrlCustomer.UsrCtrl_AcceptChanges()
            usrctrlItem.UsrCtrlText = hiditem.Value
            usrctrlItem.UsrCtrl_AcceptChanges()
            usrctrlPartNumber.UsrCtrlText = hidPartNumber.Value
            usrctrlPartNumber.UsrCtrl_AcceptChanges()
            usrctrlExec.UsrCtrlText = hidExecname.Value
            usrctrlExec.UsrCtrl_AcceptChanges()

        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub
    Private Sub sb_FillDataSets()
        If chkReportType.Checked = True Then
            alstrSQL = "RP_10523_S_ProformaInvoice"
        Else
            alstrSQL = "RP_10524_S_ProformaInvoiceMaster"
        End If

        alstrSQLSubTax = "RP_10525_S_ProformaInvoiceRegTax"
        alstrSQLSubOthers = "RP_10526_S_ProformaInvoiceRegOC"
        strparam = ""
        strparamSubTax = ""
        strparamSubOthers = ""

        If IsDate(strPBillCurDate) Then
            strparam = dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Format(CDate(strPBillCurDate), "dd-MMM-yyyy"), 1)
        Else
            strparam = dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
        End If
        If IsDate(txtDateTo.Value) Then
            strparam &= dbac.fn_concat("DateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Format(CDate(txtDateTo.Value), "dd-MMM-yyyy"), 1)
        Else
            strparam &= dbac.fn_concat("DateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
        End If
        strparam &= dbac.fn_concat("VNoFrom", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtVoucherFrom.Text, 1)
        strparam &= dbac.fn_concat("VNoTo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtVoucherTo.Text, 1)
        strparam &= dbac.fn_concat("Item", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hiditem.Value, 1)
        strparam &= dbac.fn_concat("Customer", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidCustomer.Value, 1)
        'If (cboStockPoint.SelectedItem.Value = -1) Then
        '    strparam &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        'Else
        '    strparam &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboStockPoint.SelectedValue, 1)
        'End If

        strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)

        'If Me.cboInvoiceType.SelectedIndex = 0 Then
        '    strparam &= dbac.fn_concat("SaleType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        'Else
        '    strparam &= dbac.fn_concat("SaleType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboInvoiceType.SelectedIndex, 1)
        'End If
        If Me.cboBillAgainst.SelectedIndex = 0 Then
            strparam &= dbac.fn_concat("Against", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        Else
            strparam &= dbac.fn_concat("Against", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboBillAgainst.SelectedIndex, 1)
        End If
        'If cboSaleVoucherType.SelectedIndex = 0 Then
        '    strparam &= dbac.fn_concat("SaleVoucherType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        'Else
        '    strparam &= dbac.fn_concat("SaleVoucherType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboSaleVoucherType.SelectedValue, 1)
        'End If
        If CboTax.SelectedValue = 0 Then
            strparam &= dbac.fn_concat("IsVat", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 1)
        Else
            strparam &= dbac.fn_concat("IsVat", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        End If
        If CboTax.SelectedIndex = -1 Or CboTax.SelectedIndex = 0 Then
            strparam &= dbac.fn_concat("TaxType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        Else
            If CboTax.SelectedValue = 0 Then
                strparam &= dbac.fn_concat("TaxType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            Else
                strparam &= dbac.fn_concat("TaxType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CboTax.SelectedValue, 1)
            End If
        End If
        If chkReportType.Checked = True Then
            If cbochargetype.SelectedValue = 0 Then
                strparam &= dbac.fn_concat("ChargeType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            Else
                strparam &= dbac.fn_concat("ChargeType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbochargetype.SelectedValue, 1)
            End If
        Else
            strparam &= dbac.fn_concat("ChargeType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        End If

        If hidItemID.Value = "" Or hidItemID.Value = "0" Then
            strparam &= dbac.fn_concat("PartNumber", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
        Else
            strparam &= dbac.fn_concat("PartNumber", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidPartNumber.Value, 1)
        End If

        strparam &= dbac.fn_concat("ExecutiveName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidExecname.Value, 1)
        strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("finyear"), 1)


        ''------------Shajudheen
        Dim gvCustIndex As Integer
        Dim GVCustProperties As DataList
        Dim strCustPropSQL As String = ""

        GVCustProperties = CType(Me.CustomerPropertyGRID.FindControl("GVProperties"), DataList)

        Dim txt_Cust As Usr_Ctrl_SearchListVer2 = CType(Me.CustomerPropertyGRID.FindControl("usrctrlCustName"), Usr_Ctrl_SearchListVer2)
        Dim txt_CustName As TextBox = CType(txt_Cust.FindControl("txtsearch"), TextBox)
        Dim hidCusName As HiddenField = CType(Me.CustomerPropertyGRID.FindControl("hid_usrctrlCustName"), HiddenField)
        Dim hid_CustId As HiddenField = CType(Me.CustomerPropertyGRID.FindControl("hidCustomerID"), HiddenField)
        txt_Cust.UsrCtrlText = hidCusName.Value
        txt_Cust.UsrCtrlValue = hid_CustId.Value
        txt_Cust.UsrCtrl_AcceptChanges()

        For gvCustIndex = 0 To GVCustProperties.Items.Count - 1
            Dim propertyvaluetxt As HiddenField = CType(GVCustProperties.Items(gvCustIndex).FindControl("propertyvaluetxt"), HiddenField)
            Dim txt_Propertyusrctrl As Usr_Ctrl_SearchListVer2 = CType(GVCustProperties.Items(gvCustIndex).FindControl("propertyvalue"), Usr_Ctrl_SearchListVer2)
            Dim txt_Propertyusrctrltxt As TextBox = CType(txt_Propertyusrctrl.FindControl("txtsearch"), TextBox)
            txt_Propertyusrctrl.UsrCtrlText = propertyvaluetxt.Value
            txt_Propertyusrctrl.UsrCtrl_AcceptChanges()
        Next


        For gvCustIndex = 0 To GVCustProperties.Items.Count - 1
            Dim propertyvaluetxt As HiddenField = CType(GVCustProperties.Items(gvCustIndex).FindControl("propertyvaluetxt"), HiddenField)
            Dim lbl_Propertyid As HtmlGenericControl = CType(GVCustProperties.Items(gvCustIndex).FindControl("lblpropertyid"), HtmlGenericControl)
            Dim lbl_name As HtmlGenericControl = CType(GVCustProperties.Items(gvCustIndex).FindControl("lblname"), HtmlGenericControl)
            Dim PropID As String = CStr(lbl_Propertyid.InnerText.Replace(" ", ""))

            If (propertyvaluetxt.Value.Trim <> "") Then
                If strCustPropSQL.Trim <> "" Then
                    strCustPropSQL = strCustPropSQL & " And "
                End If
                Dim CustProp As String = " mxCP.property" & PropID.Trim
                strCustPropSQL &= CustProp & " like '" & propertyvaluetxt.Value & "%' "
            End If
        Next

        Dim strTemp As String = ""
        Dim cbo_PropertyGroup As DropDownList
        cbo_PropertyGroup = CType(Me.CustomerPropertyGRID.FindControl("cboPropertyGroup"), DropDownList)
        If Not cbo_PropertyGroup.SelectedItem Is Nothing Then
            If cbo_PropertyGroup.SelectedItem.Text <> "Select" Then
                strTemp = cbo_PropertyGroup.SelectedItem.Text
            End If
        End If

        strparam &= dbac.fn_concat("CustPropertyGroup", CType(DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, String), strTemp, 1)

        If strCustPropSQL.Trim <> "" Then
            strparam &= dbac.fn_concat("CustPropertyValue", CType(DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, String), strCustPropSQL, 1)
        Else
            strparam &= dbac.fn_concat("CustPropertyValue", CType(DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, String), "", 1)
        End If

        strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_CustId.Value, 0) '
        ''------------Shajudheen

        strparamSubTax = dbac.fn_concat("ProformaInvoiceID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        strparamSubTax &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
        strparamSubTax &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("finyear"), 0)

        strparamSubOthers = dbac.fn_concat("ProformaInvoiceID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        strparamSubOthers &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
        strparamSubOthers &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("finyear"), 0)

        Dsproformainvoicereg_new.Clear()
        DsProfrmInvRegTax.Clear()
        DsProfrmInvRegOC.Clear()
        If chkReportType.Checked = True Then
            dbac.fn_ReportDataSet(alstrSQL, strparam, Dsproformainvoicereg_new, "invoiceReg")
            dbac.fn_ReportDataSet(alstrSQLSubTax, strparamSubTax, DsProfrmInvRegTax, "ProformaInvoiceRegTax")
            dbac.fn_ReportDataSet(alstrSQLSubOthers, strparamSubOthers, DsProfrmInvRegOC, "ProformaInvoiceRegOC")
            Session("Dsproformainvoicereg_new") = Dsproformainvoicereg_new.Tables("invoiceReg")
            Session("DsProfrmInvRegTax") = DsProfrmInvRegTax.Tables("ProformaInvoiceRegTax")
            Session("DsProfrmInvRegOC") = DsProfrmInvRegOC.Tables("ProformaInvoiceRegOC")
        Else
            dbac.fn_ReportDataSet(alstrSQL, strparam, Dsproformainvoicereg_new, "InvoiceRegMaster", 6000)
            Session("InvMaster") = Dsproformainvoicereg_new.Tables("InvoiceRegMaster")
        End If

        strpath = ""
    End Sub

    Sub sb_Assignvalues()

        Dim gvCustIndex As Integer
        Dim GVCustProperties As DataList

        ''Shajudheen

        Dim txt_Cust As Usr_Ctrl_SearchListVer2 = CType(Me.CustomerPropertyGRID.FindControl("usrctrlCustName"), Usr_Ctrl_SearchListVer2)
        Dim txt_CustName As TextBox = CType(txt_Cust.FindControl("txtsearch"), TextBox)
        Dim hidCusName As HiddenField = CType(Me.CustomerPropertyGRID.FindControl("hid_usrctrlCustName"), HiddenField)
        Dim hid_CustId As HiddenField = CType(Me.CustomerPropertyGRID.FindControl("hidCustomerID"), HiddenField)
        txt_Cust.UsrCtrlText = hidCusName.Value
        txt_Cust.UsrCtrlValue = hid_CustId.Value
        txt_Cust.UsrCtrl_AcceptChanges()

        hidCustName.Value = txt_CustName.Text

        GVCustProperties = CType(Me.CustomerPropertyGRID.FindControl("GVProperties"), DataList)
        For gvCustIndex = 0 To GVCustProperties.Items.Count - 1
            Dim propertyvaluetxt As HiddenField = CType(GVCustProperties.Items(gvCustIndex).FindControl("propertyvaluetxt"), HiddenField)
            Dim txt_Propertyusrctrl As Usr_Ctrl_SearchListVer2 = CType(GVCustProperties.Items(gvCustIndex).FindControl("propertyvalue"), Usr_Ctrl_SearchListVer2)
            Dim txt_Propertyusrctrltxt As TextBox = CType(txt_Propertyusrctrl.FindControl("txtsearch"), TextBox)
            txt_Propertyusrctrl.UsrCtrlText = propertyvaluetxt.Value
            txt_Propertyusrctrl.UsrCtrl_AcceptChanges()
        Next
        ''Shajudheen
    End Sub
    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Try
            Dsproformainvoicereg_new.Clear()
            DsProfrmInvRegTax.Clear()
            DsProfrmInvRegOC.Clear()
            txtDateFrom.Value = ""
            txtDateTo.Value = ""
            txtVoucherFrom.Text = ""
            txtVoucherTo.Text = ""
            cboOrderBy.SelectedValue = 1
            Me.cboBillAgainst.SelectedIndex = 0
            'Me.cboInvoiceType.SelectedIndex = 0
            'Me.cboStockPoint.SelectedIndex = 0
            Me.CboTax.SelectedIndex = 0
            'cboStockPoint.SelectedIndex = -1
            chkReportType.Checked = False
            hiditem.Value = ""
            hidPartNumber.Value = ""
            hidCustomer.Value = ""
            hidExecname.Value = ""
            hidItemID.Value = ""
            Me.usrctrlCustomer.UsrCtrlText = ""
            usrctrlCustomer.UsrCtrl_AcceptChanges()
            usrctrlItem.UsrCtrlText = ""
            usrctrlItem.UsrCtrl_AcceptChanges()
            usrctrlPartNumber.UsrCtrlText = ""
            usrctrlPartNumber.UsrCtrl_AcceptChanges()
            usrctrlExec.UsrCtrlText = ""
            usrctrlExec.UsrCtrl_AcceptChanges()
            usrctrlItem.UsrCtrlEnabled = True
            Me.sb_SetParamValues()
            sb_FillDataSets()
            sb_LoadReport()

            usrctrlCustomer.UsrCtrlValue = ""
            hidCustID.Value = ""
            usrctrlCustomer.UsrCtrlText = ""
            hidCustName.Value = ""

            Dim GVCustProperties As DataList
            GVCustProperties = CType(Me.CustomerPropertyGRID.FindControl("GVProperties"), DataList)
            GVCustProperties.DataSource = Nothing
            GVCustProperties.DataBind()

            Dim txt_Cust As Usr_Ctrl_SearchListVer2 = CType(Me.CustomerPropertyGRID.FindControl("usrctrlCustName"), Usr_Ctrl_SearchListVer2)
            Dim txt_CustName As TextBox = CType(txt_Cust.FindControl("txtsearch"), TextBox)
            Dim hidCusName As HiddenField = CType(Me.CustomerPropertyGRID.FindControl("hid_usrctrlCustName"), HiddenField)
            Dim hid_CustId As HiddenField = CType(Me.CustomerPropertyGRID.FindControl("hidCustomerID"), HiddenField)
            hidCusName.Value = ""
            hid_CustId.Value = ""
            txt_Cust.UsrCtrlText = hidCusName.Value
            txt_Cust.UsrCtrlValue = hid_CustId.Value
            txt_Cust.UsrCtrl_AcceptChanges()

            Dim cboCustPropertyGroup As DropDownList
            cboCustPropertyGroup = CType(Me.CustomerPropertyGRID.FindControl("cboPropertyGroup"), DropDownList)
            cboCustPropertyGroup.SelectedValue = "-1"



            If chkReportType.Checked = True Then
                chkReportType.Checked = True
            Else
                chkReportType.Checked = False
            End If

            If chkReportType.Checked = True Then
                Me.usrctrlPartNumber.UsrCtrlEnabled = True
                Me.usrctrlPartNumber.UsrCtrl_AcceptChanges()
                Me.usrctrlItem.UsrCtrlEnabled = True
                Me.usrctrlItem.UsrCtrl_AcceptChanges()
            Else
                Me.usrctrlPartNumber.UsrCtrlEnabled = False
                Me.usrctrlPartNumber.UsrCtrl_AcceptChanges()
                Me.usrctrlItem.UsrCtrlEnabled = False
                Me.usrctrlItem.UsrCtrl_AcceptChanges()
            End If

            CRVSalesInvoiceReg.ReportSource = ""
            CRVSalesInvoiceReg.DataBind()
        Catch ex As Exception
            Me.lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Private Sub db_loaddropdown()
        Try
            Dim ds As DataSet
            Dim DsTax As DataSet
            Dim stringparam = ""
            Dim strsp As String
            strsp = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)

            ds = dbac.fn_sp_DataSet("RP_00033_S_StockPoint", strsp)
            'If Not ds Is Nothing Then
            '    dbac.sb_SelectInAssign(cboStockPoint, "Name", "StockPointID", ds.Tables(0))
            '    dbac.sb_SelectInList(cboStockPoint, -1)
            'End If
            DsTax = dbac.fn_sp_DataSet("RP_00075_S_InvoiceRegTaxTypes", stringparam)
            If Not DsTax Is Nothing Then
                dbac.sb_SelectInAssign(Me.CboTax, "TaxName", "TaxID", DsTax.Tables(0))
                dbac.sb_SelectInList(CboTax, -1)
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            Dsproformainvoicereg_new.Clear()
            DsProfrmInvRegTax.Clear()
            DsProfrmInvRegOC.Clear()
            If chkReportType.Checked = True Then
                Me.usrctrlPartNumber.UsrCtrlEnabled = True
                Me.usrctrlPartNumber.UsrCtrl_AcceptChanges()
                Me.usrctrlItem.UsrCtrlEnabled = True
                Me.usrctrlItem.UsrCtrl_AcceptChanges()
            Else
                Me.usrctrlPartNumber.UsrCtrlEnabled = False
                Me.usrctrlPartNumber.UsrCtrl_AcceptChanges()
                Me.usrctrlItem.UsrCtrlEnabled = False
                Me.usrctrlItem.UsrCtrl_AcceptChanges()
            End If
            If chkReportType.Checked = True Then
                If usrctrlPartNumber.UsrCtrlText <> "" Then
                    usrctrlItem.UsrCtrlEnabled = False
                Else
                    usrctrlItem.UsrCtrlEnabled = True
                End If
            End If

            Me.sb_SetParamValues()
            sb_FillDataSets()
            sb_LoadReport()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    'Protected Sub chkReportType_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkReportType.CheckedChanged
    '    Try
    '        'If chkReportType.Checked Then
    '        '    txtItem.Enabled = True
    '        'Else
    '        '    txtItem.Text = ""
    '        '    txtItem.Enabled = False
    '        'End If
    '    Catch ex As Exception

    '    End Try
    'End Sub
    Private Sub sb_SetParamValues()

        If IsDate(Me.txtDateFrom.Value) And IsDate(Me.txtDateTo.Value) Then
            rpPBillDate = "V.Date: " & CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")) & " to " & CStr(Format(CDate(txtDateTo.Value), "dd-MMM-yyyy"))
        ElseIf IsDate(txtDateFrom.Value) Then
            rpPBillDate = "V.Date: " & CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")) & ", " & WeekdayName(CDate(txtDateFrom.Value).DayOfWeek + 1)
        ElseIf IsDate(txtDateTo.Value) Then
            rpPBillDate = "V.Date: " & CStr(Format(CDate(txtDateTo.Value), "dd-MMM-yyyy"))
        Else
            rpPBillDate = ""
        End If
        If IsNumeric(Me.txtVoucherFrom.Text) And IsNumeric(Me.txtVoucherTo.Text) Then
            rpPBillNo = "V.No: " & Me.txtVoucherFrom.Text & " to " & Me.txtVoucherTo.Text
        ElseIf IsNumeric(Me.txtVoucherFrom.Text) Then
            rpPBillNo = "V.No: From " & Me.txtVoucherFrom.Text
        ElseIf IsNumeric(Me.txtVoucherTo.Text) Then
            rpPBillNo = "V.No: upto " & Me.txtVoucherTo.Text
        Else
            rpPBillNo = ""
        End If
        If Me.usrctrlCustomer.UsrCtrlText.Trim.Length > 0 Then
            rpCustomer = "Customer: " & Me.usrctrlCustomer.UsrCtrlText.Trim & "*"
        Else
            rpCustomer = ""
        End If
        If Me.usrctrlItem.UsrCtrlText.Trim.Length > 0 Then
            rpItem = "Item: " & usrctrlItem.UsrCtrlText.Trim & "*"
        Else
            rpItem = ""
        End If
        'rpStatus = "Status: " & cboStatus.SelectedItem.Text
        If IsDate(Me.txtDateFrom.Value) Then
            strPBillCurDate = Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")
        Else
            'rpPBillDate = ""
            strPBillCurDate = ""
        End If
        If chkReportType.Checked = True Then
            If Me.cboOrderBy.SelectedItem.Value = 1 Then
                rporderby = "{invoicereg.No}"
                rporderdisp = "Order By : No "
            ElseIf Me.cboOrderBy.SelectedItem.Value = 2 Then
                rporderby = "{invoicereg.Date}"
                rporderdisp = "Order By : Date"
            Else
                rporderby = "{invoicereg.Customer}"
                rporderdisp = "Order By : Customer"
            End If
        Else
            If Me.cboOrderBy.SelectedItem.Value = 1 Then
                rporderby = "{InvoiceRegMaster.No}"
                rporderdisp = "Order By : No "
                rporderfirst = "{InvoiceRegMaster.Year}"
            ElseIf Me.cboOrderBy.SelectedItem.Value = 2 Then
                rporderby = "{InvoiceRegMaster.Date}"
                rporderdisp = "Order By : Date"
                rporderfirst = "{InvoiceRegMaster.Date}"
            Else
                rporderby = "{InvoiceRegMaster.Customer}"
                rporderdisp = "Order By : Customer"
                rporderfirst = "{InvoiceRegMaster.Customer}"
            End If
        End If

        If Me.usrctrlPartNumber.UsrCtrlText <> "" Then
            strPartNumber = "Part Number : " + Me.usrctrlPartNumber.UsrCtrlText
        Else
            strPartNumber = ""
        End If
        'If Me.cboInvoiceType.SelectedIndex <> 0 Then
        '    strInvType = "Invoice Type : " + Me.cboInvoiceType.SelectedItem.Text
        'Else
        '    strInvType = ""
        'End If
        If Me.CboTax.SelectedIndex <> 0 Then
            strTax = "Tax : " + Me.CboTax.SelectedItem.Text
        Else
            strTax = ""
        End If
        If Me.cboBillAgainst.SelectedIndex <> 0 Then
            strBillAgainst = "Bill Against : " + Me.cboBillAgainst.SelectedItem.Text
        Else
            strBillAgainst = ""
        End If
        If Me.usrctrlExec.UsrCtrlText <> "" Then
            strSalesExecutive = "Sales Executive : " + Me.usrctrlExec.UsrCtrlText
        Else
            strSalesExecutive = ""
        End If
        If chkReportType.Checked = True Then
            If cbochargetype.SelectedIndex <> 0 Then
                If cboBillAgainst.SelectedItem.Value <> 2 Or cboBillAgainst.SelectedItem.Value <> 3 Then
                    strChargeType = "Option : " + cbochargetype.SelectedItem.Text
                Else
                    strChargeType = ""
                End If
            Else
                strChargeType = ""
            End If
        Else
            strChargeType = ""
        End If

        'strSaleType = "SaleType:" + cboSaleVoucherType.SelectedItem.Text


    End Sub
    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Me.crReportDocumentMain.Close()
        Me.crReportDocumentMain.Dispose()
        Me.crReportDocumentMainMaster.Close()
        Me.crReportDocumentMainMaster.Dispose()
    End Sub
    Sub sb_Rights()
        Try
            If (ds.Tables("ModulesUserRights").Rows.Count > 0) Then
                dbac.ModuleName = ds.Tables("ModulesUserRights").Rows(0)("Name")
                'Me.Title = ds.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If
            If (Session("isSupervisor") = False) Then
                If (ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                Else
                    Dim HidRights As String
                    HidRights = dbac.fn_Get2DTString(ds.Tables("ModulesUserRights"), ds.Tables("ModulesUserRights1"), ds.Tables("ModulesUserRights2"), Session("isSupervisor"))
                    Dim strRights As String = HidRights
                    Dim arRights = strRights.Split("_")
                    If arRights(4) = "Y" Then
                    Else
                        Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                    End If
                End If
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.INVOICE
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub
End Class
