Imports System.Data
Imports System.Globalization
Imports DevExpress.Web.ASPxGridView
Imports DevExpress.XtraPrinting
Imports DevExpress.XtraExport
Imports DevExpress.XtraPrinting.PrintableComponentLink
Imports DBAccess.DBAccess
Imports DevExpress.Web.ASPxEditors
Imports DevExpress.Utils
Imports DevExpress.Web

Partial Class Reports_RP_SalesInvoiceRegisterNew
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim ArSQL As ArrayList = New ArrayList()
    Dim ArParam As ArrayList = New ArrayList()
    Dim ArTblNm As ArrayList = New ArrayList()
    Dim dsRights As New DataSet
    Dim SaleID As Integer
    Dim strdatime As String
    Dim strPBillCurDate As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")

            Page.ClientScript.RegisterStartupScript(Type.GetType("System.String"), "addScript", "scrResolution()", True)
            strdatime = dbac.fn_LocalDt(Session("offset"))
            hidCurrDt.Value = strdatime
            Me.btn_Search.Attributes.Add("OnClick", "return fninvoiceDateno();")
            Me.lblErrMsg.Text = ""
            If Not Page.IsPostBack Then
                sb_ModuleDet()
                modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
                dsRights = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
                sb_Rights()
                db_loaddropdown()
                chkFilters.Checked = True
                hidoption.Value = 0
            End If

            If Request.QueryString("ChatFrom") <> "" Then
                txtDateFrom.Value = Request.QueryString("ChatFrom")

            End If
            If Request.QueryString("ChatTo") <> "" Then
                txtDateTo.Value = Request.QueryString("ChatTo")

            End If
            If chkFilters.Checked = True Then
                PnlDateFilter.Style.Add("display", "block")
                chkFilters.Checked = True
            End If
            usrctrlCustomer.UsrCtrlText = hidcustomer.Value
            usrctrlCustomer.UsrCtrlValue = hidcustomerid.Value
            usrctrlCustomer.UsrCtrl_AcceptChanges()

            usrctrlPartNumber.UsrCtrlText = hidPartNumber.Value
            usrctrlPartNumber.UsrCtrl_AcceptChanges()
            'usrctrlItem.UsrCtrlValue = hidItemID.Value
            'usrctrlItem.UsrCtrlText = hiditem.Value
            'usrctrlItem.UsrCtrl_AcceptChanges()
            usrctrlExec.UsrCtrlText = hidExecname.Value
            usrctrlExec.UsrCtrl_AcceptChanges()
            If hidoption.Value <> 0 Then
                cbochargetype.SelectedValue = hidoption.Value
                cbochargetype.Enabled = False
            Else
                cbochargetype.Enabled = True
            End If

            lblChargeType.Style.Add("display", "none")
            cbochargetype.Style.Add("display", "none")
            sb_Assignvalues()
        Catch ex As Exception
        End Try

    End Sub
    Sub sb_ModuleDet()
        Try
            dbac.ModuleId = ModuleRights.ModuleEnumtype.SalesInvoiceRegisterNew
            Dim strpath As String = Request.CurrentExecutionFilePath.ToString
            dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Sub sb_Rights()
        Try
            If (dsRights.Tables("ModulesUserRights").Rows.Count > 0) Then
                dbac.ModuleName = dsRights.Tables("ModulesUserRights").Rows(0)("Name")
                Me.Title = dsRights.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If
            If (Session("isSupervisor") = False) Then
                If (dsRights.Tables("ModulesUserRights1").Rows.Count = 0 And dsRights.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                End If
            End If

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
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
            If Not ds Is Nothing Then
                dbac.sb_SelectInAssign(cboStockPoint, "Name", "StockPointID", ds.Tables(0))
                dbac.sb_SelectInList(cboStockPoint, -1)
            End If
            DsTax = dbac.fn_sp_DataSet("RP_00075_S_InvoiceRegTaxTypes", stringparam)
            If Not DsTax Is Nothing Then
                dbac.sb_SelectInAssign(Me.CboTax, "TaxName", "TaxID", DsTax.Tables(0))
                dbac.sb_SelectInList(CboTax, -1)
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub sb_IndentinvItem(ByVal sender As Object, ByVal e As System.EventArgs)

        Try
            Dim gvIndentMaster As ASPxGridView
            gvIndentMaster = CType(sender, ASPxGridView)
            SaleID = gvIndentMaster.GetMasterRowKeyValue
            SqlDS_IndentinvItem.SelectParameters("SaleID").DefaultValue = SaleID
            If Request.QueryString("ChatFY") IsNot Nothing Then
                SqlDS_IndentinvItem.SelectParameters("FinYear").DefaultValue = Request.QueryString("ChatFY")
            Else
                SqlDS_IndentinvItem.SelectParameters("FinYear").DefaultValue = Session("finyear")
            End If
        Catch ex As Exception

        End Try
    End Sub
    Protected Sub sb_Indentinvtax(ByVal sender As Object, ByVal e As System.EventArgs)

        Try
            Dim gvIndentMaster As ASPxGridView
            gvIndentMaster = CType(sender, ASPxGridView)
            SaleID = gvIndentMaster.GetMasterRowKeyValue
            SqlDS_Indentinvtax.SelectParameters("SaleID").DefaultValue = SaleID
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub sb_Colplan(ByVal sender As Object, ByVal e As System.EventArgs)

        Try
            Dim gvIndentMaster As ASPxGridView
            gvIndentMaster = CType(sender, ASPxGridView)
            SaleID = gvIndentMaster.GetMasterRowKeyValue
            sqlDS_colplan.SelectParameters("SaleID").DefaultValue = SaleID
        Catch ex As Exception

        End Try
    End Sub
    Protected Sub sb_IndentinvOc(ByVal sender As Object, ByVal e As System.EventArgs)

        Try
            Dim gvIndentMaster As ASPxGridView
            gvIndentMaster = CType(sender, ASPxGridView)
            SaleID = gvIndentMaster.GetMasterRowKeyValue
            SqlDS_Indentinvoc.SelectParameters("SaleID").DefaultValue = SaleID
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub gv_IndentInvoice_CustomColumnDisplayText(ByVal sender As Object, ByVal e As ASPxGridViewColumnDisplayTextEventArgs) Handles gv_IndentInvoice.CustomColumnDisplayText
        If e.Column.Caption = "S.No" Then
            e.DisplayText = e.VisibleRowIndex.ToString + 1
        End If

        Dim HiIn As CultureInfo = New CultureInfo("HI-In")
        If e.Column.FieldName = "GrandTotalAmount" Then
            If e.Value Is DBNull.Value Then
                e.DisplayText = "0.00"

            Else
                If e.Column.FieldName = "GrandTotalAmount" Then
                    Dim price As Decimal = Convert.ToDecimal(e.Value)
                    Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                    If e.Value = "0" Then
                        e.DisplayText = "0.00"

                    Else
                        If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                            e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)

                        Else
                            If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                            Else
                                e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                            End If
                        End If
                    End If
                End If
            End If
        End If


    End Sub
    Protected Sub gv_IndentInvoiceItem_CustomColumnDisplayText(ByVal sender As Object, ByVal e As ASPxGridViewColumnDisplayTextEventArgs) Handles gv_IndentInvoice.CustomColumnDisplayText
        If e.Column.Caption = "S.No" Then
            e.DisplayText = e.VisibleRowIndex.ToString + 1
        End If
    End Sub
    Protected Sub gv_IndentInvoicetax_CustomColumnDisplayText(ByVal sender As Object, ByVal e As ASPxGridViewColumnDisplayTextEventArgs) Handles gv_IndentInvoice.CustomColumnDisplayText
        If e.Column.Caption = "S.No" Then
            e.DisplayText = e.VisibleRowIndex.ToString + 1
        End If
    End Sub
    Protected Sub gv_Colplan_CustomColumnDisplayText(ByVal sender As Object, ByVal e As ASPxGridViewColumnDisplayTextEventArgs) Handles gv_IndentInvoice.CustomColumnDisplayText
        If e.Column.Caption = "S.No" Then
            e.DisplayText = e.VisibleRowIndex.ToString + 1
        End If
    End Sub
    Protected Sub gv_IndentInvoiceOc_CustomColumnDisplayText(ByVal sender As Object, ByVal e As ASPxGridViewColumnDisplayTextEventArgs) Handles gv_IndentInvoice.CustomColumnDisplayText
        If e.Column.Caption = "S.No" Then
            e.DisplayText = e.VisibleRowIndex.ToString + 1
        End If
    End Sub
    Protected Sub btn_export_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_export.Click
        Try
            If Not SqlDS_IndentinvMaster Is Nothing Then
                'gvExp_Indent.PageHeader.Center = "<b>"Str &"</b>" & Environment.NewLine & Environment.NewLine & expVno & Environment.NewLine & Environment.NewLine & expDate & Environment.NewLine & Environment.NewLine & expsuppDate & Environment.NewLine & Environment.NewLine & expIocdate & Environment.NewLine & Environment.NewLine & expcusVno & Environment.NewLine & Environment.NewLine & Customer & Environment.NewLine & Environment.NewLine & Supplier & Environment.NewLine & Environment.NewLine & SupplierPino & Environment.NewLine & Environment.NewLine & expCusorderdate & Environment.NewLine
                'Dim strSubscriber As String = ""
                'Dim Strheading As String = ""
                'Dim strReportName As String = ""
                'Dim expDate As String = ""
                'Dim ds As New System.Data.DataSet
                'Dim strParam As String = ""
                'strParam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchId"), 0)

                'ds = dbac.fn_sp_DataSet("USP_S_10067_S_CompanyaddressExport", strParam)

                'If ds.Tables(0).Rows().Count > 0 Then
                '    If ds.Tables(0).Rows(0)("ComanyName") <> "" Then
                '        strSubscriber &= ds.Tables(0).Rows(0)("ComanyName")
                '    End If
                '    If ds.Tables(0).Rows(0)("Address1") <> "" And ds.Tables(0).Rows(0)("Address2") <> "" Then
                '        Strheading = ds.Tables(0).Rows(0)("Address1") & "," & ds.Tables(0).Rows(0)("Address2")
                '    ElseIf ds.Tables(0).Rows(0)("Address1") = "" And ds.Tables(0).Rows(0)("Address2") <> "" Then
                '        Strheading = ds.Tables(0).Rows(0)("Address2")
                '    ElseIf ds.Tables(0).Rows(0)("Address1") <> "" And ds.Tables(0).Rows(0)("Address2") = "" Then
                '        Strheading = ds.Tables(0).Rows(0)("Address1")
                '    End If
                '    If ds.Tables(0).Rows(0)("City") <> "" And ds.Tables(0).Rows(0)("Pincode") <> "" Then
                '        Strheading &= "\par " & ds.Tables(0).Rows(0)("City") & "-" & ds.Tables(0).Rows(0)("Pincode")
                '    ElseIf ds.Tables(0).Rows(0)("City") = "" And ds.Tables(0).Rows(0)("Pincode") <> "" Then
                '        Strheading &= "\par " & ds.Tables(0).Rows(0)("Pincode")
                '    ElseIf ds.Tables(0).Rows(0)("City") <> "" And ds.Tables(0).Rows(0)("Pincode") = "" Then
                '        Strheading &= "\par " & ds.Tables(0).Rows(0)("City")
                '    End If
                '    strReportName = "Sales Invice Register New"
                '    'expDate &= " Date From: " + txtDateFrom.Value + " and Date To " + txtDateTo.Value

                '    If txtDateFrom.Value <> "" And txtDateTo.Value <> "" Then
                '        expDate &= " V.Date From : " + txtDateFrom.Value + " and To : " + txtDateTo.Value
                '    ElseIf txtDateFrom.Value <> "" Then
                '        expDate &= " V.Date From : " + txtDateFrom.Value
                '    ElseIf txtDateTo.Value <> "" Then
                '        expDate &= " Date To : " + txtDateTo.Value
                '    End If

                '    If txtVoucherFrom.Text <> "" And txtVoucherTo.Text <> "" Then
                '        expDate &= " V.No From : " + txtVoucherFrom.Text + " and V.No To " + txtVoucherTo.Text
                '    ElseIf txtVoucherFrom.Text <> "" Then
                '        expDate &= " V.No From : " + txtVoucherFrom.Text
                '    ElseIf txtVoucherTo.Text <> "" Then
                '        expDate &= " V.No Upto : " + txtVoucherTo.Text
                '    End If

                '    If usrctrlCustomer.UsrCtrlText <> "" Then
                '        expDate &= " Customer : " & usrctrlCustomer.UsrCtrlText
                '    End If

                '    If cboStockPoint.SelectedValue <> "-1" Then
                '        expDate &= " Stock point : " & cboStockPoint.SelectedItem.Text
                '    End If

                '    If usrctrlPartNumber.UsrCtrlText <> "" Then
                '        expDate &= " Part Number : " & usrctrlPartNumber.UsrCtrlText
                '    End If

                '    If usrctrlItem.UsrCtrlText <> "" Then
                '        expDate &= " Item : " & usrctrlItem.UsrCtrlText
                '    End If

                '    If usrctrlExec.UsrCtrlText <> "" Then
                '        expDate &= " S.Executive : " & usrctrlExec.UsrCtrlText
                '    End If


                '    If CboTax.SelectedValue <> "-1" Then
                '        expDate &= " Tax : " & CboTax.SelectedItem.Text
                '    End If

                '    'If cboBillAgainst.SelectedValue <> 0 Then
                '    expDate &= " Against : " & cboBillAgainst.SelectedItem.Text
                '    'End If

                '    If cbochargetype.SelectedValue <> 0 Then
                '        expDate &= " Charge Type : " & cbochargetype.SelectedItem.Text
                '    End If


                '    expDate &= " Collection Planned : " & ddlcolplan.SelectedItem.Text

                '    expDate &= " Collection Plan Approved : " & ddlcolApproved.SelectedItem.Text


                '    'If cboInvoiceType.SelectedValue <> 0 Then
                '    expDate &= " Type : " & cboInvoiceType.SelectedItem.Text
                '    'End If

                '    'If cboSaleVoucherType.SelectedValue <> 0 Then
                '    expDate &= " Sale Type : " & cboSaleVoucherType.SelectedItem.Text
                '    'End If

                'End If
                'Dim ReportHeader As String

                'ReportHeader = "{\rtf1\ansi\ansicpg1252\deff0\deflang1033{\fonttbl{\f0\fnil\fcharset0 Times New Roman;}}\viewkind4\uc1\pard\qc\b\fs28 " & strSubscriber & "\fs32\par\b0\fs22 " & Strheading & "\par\fs10\par\b\fs24 " & strReportName & "\par\b0\fs20\par " & expDate & " \par\par}"
                'gvExp_Indent.ReportHeader = ReportHeader
                gvExp_Indent.FileName = "Sales Invoice Register New"

                If cboEMode.SelectedValue = 1 Then
                    gv_IndentInvoice.SettingsDetail.ExportMode = GridViewDetailExportMode.None
                ElseIf cboEMode.SelectedValue = 2 Then
                    gv_IndentInvoice.SettingsDetail.ExportMode = GridViewDetailExportMode.All
                End If


                If cboExport.SelectedValue = 1 Then
                    gvExp_Indent.Landscape = True
                    gvExp_Indent.WriteCsvToResponse()
                ElseIf cboExport.SelectedValue = 2 Then
                    gvExp_Indent.Landscape = True
                    'gvExp_Indent.PageHeader.Right = String.Format("{0} {1}", DateTime.Now.ToString("dd-MMM-yyyy"), DateTime.Now.ToString(" h:mm tt"))
                    'gvExp_Indent.PageFooter.Right = "[Page # of Pages #]"
                    gvExp_Indent.WritePdfToResponse()
                ElseIf cboExport.SelectedValue = 3 Then
                    'Dim opts As XlsExportOptions = New XlsExportOptions()
                    'opts.Suppress256ColumnsWarning = True
                    'gvExp_Indent.WriteXlsToResponse(opts)
                    gvExp_Indent.Landscape = True
                    Dim options As New DevExpress.XtraPrinting.XlsxExportOptionsEx
                    options.ExportType = DevExpress.Export.ExportType.WYSIWYG
                    options.SuppressMaxColumnsWarning = True
                    options.TextExportMode = TextExportMode.Text
                    gvExp_Indent.WriteXlsxToResponse(options)
                ElseIf cboExport.SelectedValue = 4 Then
                    gvExp_Indent.Landscape = True
                    gvExp_Indent.WriteRtfToResponse()
                End If
            End If

        Catch ex As Exception

        End Try
    End Sub
    Sub sb_Assignvalues()

        Dim gvCustIndex As Integer
        Dim GVCustProperties As DataList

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
        upnlCustomerPropertyGRID.Update()
    End Sub
    Protected Sub sb_Load()
        Try
            'Grd_PurchaseOrderStatus.DataSourceID = "Sql_DSPurchaseOrderStatus"
            'Grd_PurchaseOrderStatus.AutoGenerateColumns = True

            If IsDate(Me.txtDateFrom.Value) Then
                strPBillCurDate = Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")
            Else

                strPBillCurDate = ""
            End If

            If IsDate(strPBillCurDate) Then
                SqlDS_IndentinvMaster.SelectParameters("DateFrom").DefaultValue = CDate(strPBillCurDate)
            Else
                SqlDS_IndentinvMaster.SelectParameters("DateFrom").DefaultValue = ""
            End If
            If IsDate(txtDateTo.Value) Then
                SqlDS_IndentinvMaster.SelectParameters("DateTo").DefaultValue = CDate(txtDateTo.Value)
            Else
                SqlDS_IndentinvMaster.SelectParameters("DateTo").DefaultValue = ""
            End If

            SqlDS_IndentinvMaster.SelectParameters("VNoFrom").DefaultValue = Me.txtVoucherFrom.Text
            SqlDS_IndentinvMaster.SelectParameters("VNoTo").DefaultValue = Me.txtVoucherTo.Text
            SqlDS_IndentinvMaster.SelectParameters("Item").DefaultValue = Me.hiditem.Value
            SqlDS_IndentinvMaster.SelectParameters("Customer").DefaultValue = Me.hidcustomer.Value
            If (cboStockPoint.SelectedItem.Value = -1) Then
                SqlDS_IndentinvMaster.SelectParameters("StockPoint").DefaultValue = ""
            Else
                SqlDS_IndentinvMaster.SelectParameters("StockPoint").DefaultValue = cboStockPoint.SelectedValue
            End If

            SqlDS_IndentinvMaster.SelectParameters("BranchID").DefaultValue = Session("BranchID")

            If Me.cboInvoiceType.SelectedIndex = 0 Then
                SqlDS_IndentinvMaster.SelectParameters("SaleType").DefaultValue = ""
            Else
                SqlDS_IndentinvMaster.SelectParameters("SaleType").DefaultValue = cboInvoiceType.SelectedIndex
            End If
            If Me.cboBillAgainst.SelectedIndex = 0 Then
                SqlDS_IndentinvMaster.SelectParameters("Against").DefaultValue = ""
            Else
                SqlDS_IndentinvMaster.SelectParameters("Against").DefaultValue = cboBillAgainst.SelectedIndex
            End If
            If cboSaleVoucherType.SelectedIndex = 0 Then
                SqlDS_IndentinvMaster.SelectParameters("SaleVoucherType").DefaultValue = ""
            Else
                SqlDS_IndentinvMaster.SelectParameters("SaleVoucherType").DefaultValue = cboSaleVoucherType.SelectedValue
            End If
            If CboTax.SelectedValue = 0 Then
                SqlDS_IndentinvMaster.SelectParameters("IsVat").DefaultValue = 1
            Else
                SqlDS_IndentinvMaster.SelectParameters("IsVat").DefaultValue = ""
            End If
            If CboTax.SelectedIndex = -1 Or CboTax.SelectedIndex = 0 Then
                SqlDS_IndentinvMaster.SelectParameters("TaxType").DefaultValue = ""
            Else
                If CboTax.SelectedValue = 0 Then
                    SqlDS_IndentinvMaster.SelectParameters("TaxType").DefaultValue = ""
                Else
                    SqlDS_IndentinvMaster.SelectParameters("TaxType").DefaultValue = CboTax.SelectedValue
                End If
            End If
            'If chkReportType.Checked = True Then
            If cbochargetype.SelectedValue = 0 Then
                SqlDS_IndentinvMaster.SelectParameters("ChargeType").DefaultValue = ""
            Else
                SqlDS_IndentinvMaster.SelectParameters("ChargeType").DefaultValue = cbochargetype.SelectedValue
            End If
            'Else
            'strparam &= dbac.fn_concat("ChargeType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            'End If

            If hiditem.Value = "" Or hidItemID.Value = "0" Then
                SqlDS_IndentinvMaster.SelectParameters("PartNumber").DefaultValue = ""
            Else
                SqlDS_IndentinvMaster.SelectParameters("PartNumber").DefaultValue = Me.hidPartNumberID.Value
            End If
            SqlDS_IndentinvMaster.SelectParameters("ExecutiveID").DefaultValue = Me.hidExec.Value

            ' Use the chat link's financial year (?ChatFY=) when present; else the working FY.
            ' Do NOT write ChatFY back into Session("finyear").
            If Request.QueryString("ChatFY") IsNot Nothing Then
                SqlDS_IndentinvMaster.SelectParameters("FinYear").DefaultValue = Request.QueryString("ChatFY")
            Else
                SqlDS_IndentinvMaster.SelectParameters("FinYear").DefaultValue = Session("finyear")
            End If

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
            SqlDS_IndentinvMaster.SelectParameters("CustPropertyGroup").DefaultValue = strTemp

            If strCustPropSQL.Trim <> "" Then
                SqlDS_IndentinvMaster.SelectParameters("CustPropertyValue").DefaultValue = strCustPropSQL
            Else
                SqlDS_IndentinvMaster.SelectParameters("CustPropertyValue").DefaultValue = ""
            End If

            SqlDS_IndentinvMaster.SelectParameters("CustomerID").DefaultValue = hid_CustId.Value


            If (ddlcolplan.SelectedValue <> "-1") Then
                SqlDS_IndentinvMaster.SelectParameters("IsCollectionPlanned").DefaultValue = ddlcolplan.SelectedValue
            Else
                SqlDS_IndentinvMaster.SelectParameters("IsCollectionPlanned").DefaultValue = ""
            End If

            If (ddlcolApproved.SelectedValue <> "-1") Then
                SqlDS_IndentinvMaster.SelectParameters("ISApproved").DefaultValue = ddlcolApproved.SelectedValue
            Else
                SqlDS_IndentinvMaster.SelectParameters("ISApproved").DefaultValue = ""
            End If

            gv_IndentInvoice.DataBind()
        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try


    End Sub

    Protected Sub btn_Search_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_Search.Click
        Try
            'gv_IndentInvoice.ClientVisible = True
            'btShowCustomizationWindow.ClientVisible = True
            uplFilter.Update()
            pnlIndentInvoice.Style.Add("width", hdnScreenwid.Value + "px")
            udppnlgrdctrl.Update()
            gv_IndentInvoice.FilterExpression = String.Empty
            gv_IndentInvoice.ExpandAll()
            gv_IndentInvoice.CollapseAll()
            gv_IndentInvoice.ClearSort()
            gv_IndentInvoice.DetailRows.CollapseAllRows()
            gv_IndentInvoice.FilterEnabled = False
            gv_IndentInvoice.PageIndex = 0
            sb_Load()
            gv_IndentInvoice.DataSourceID = "SqlDS_IndentinvMaster"
            gv_IndentInvoice.DataBind()
            cboEMode.SelectedValue = 1
            cboExport.SelectedValue = 2
            usrctrlCustomer.UsrCtrlText = hidcustomer.Value
            usrctrlCustomer.UsrCtrlValue = hidcustomerid.Value
            usrctrlCustomer.UsrCtrl_AcceptChanges()
            'usrctrlItem.UsrCtrlText = hiditem.Value
            'usrctrlItem.UsrCtrl_AcceptChanges()
            usrctrlPartNumber.UsrCtrlText = hidPartNumber.Value
            usrctrlPartNumber.UsrCtrl_AcceptChanges()
            usrctrlExec.UsrCtrlText = hidExecname.Value
            usrctrlExec.UsrCtrlValue = hidExec.Value
            usrctrlExec.UsrCtrl_AcceptChanges()

            For i = 0 To gv_IndentInvoice.Columns.Count - 1
                gv_IndentInvoice.Columns(i).Visible = True
            Next
            For i = 0 To gv_IndentInvoice.Columns.Count - 1
                gv_IndentInvoice.Columns(i).Visible = True
                gv_IndentInvoice.Columns(i).VisibleIndex = i
            Next

            'For Each column As GridViewColumn In gv_IndentInvoice.Columns
            '    Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)

            '    If col IsNot Nothing Then
            '        Dim value As Object = gv_IndentInvoice.GetRowValues(0, col.FieldName)

            '        If TypeOf value Is String Or TypeOf value Is DBNull Then
            '            col.Settings.AutoFilterCondition = AutoFilterCondition.Contains
            '        End If
            '    End If
            'Next

            For Each column As GridViewColumn In gv_IndentInvoice.Columns
                Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                If col IsNot Nothing Then
                    For inti As Integer = 0 To gv_IndentInvoice.VisibleRowCount - 1
                        Dim value As Object = gv_IndentInvoice.GetRowValues(inti, col.FieldName)
                        If value IsNot Nothing Then
                            If Not TypeOf value Is DBNull Then
                                If TypeOf value Is String Then
                                    col.Settings.AutoFilterCondition = AutoFilterCondition.Contains
                                    Exit For
                                Else
                                    Exit For
                                End If
                            End If
                        Else
                            Exit For
                        End If
                    Next
                End If
            Next

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Try

            txtVoucherFrom.Text = ""
            txtVoucherTo.Text = ""
            txtDateFrom.Value = ""
            txtDateTo.Value = ""
            txtDateFrom.Value = ""
            txtDateTo.Value = ""
            txtVoucherFrom.Text = ""
            txtVoucherTo.Text = ""
            'cboOrderBy.SelectedValue = 1
            Me.cboBillAgainst.SelectedIndex = 0
            Me.cboInvoiceType.SelectedIndex = 0
            Me.cboStockPoint.SelectedIndex = 0
            Me.CboTax.SelectedIndex = 0
            cboStockPoint.SelectedIndex = -1
            'chkReportType.Checked = False
            hiditem.Value = ""
            hidPartNumber.Value = ""
            hidcustomer.Value = ""
            hidExecname.Value = ""
            hidItemID.Value = ""
            ddlcolplan.SelectedValue = "-1"
            ddlcolApproved.SelectedValue = "-1"
            cboSaleVoucherType.SelectedValue = 0
            Me.usrctrlCustomer.UsrCtrlText = ""
            usrctrlCustomer.UsrCtrl_AcceptChanges()
            txtItem.Text = ""
            'usrctrlItem.UsrCtrlText = ""
            'usrctrlItem.UsrCtrl_AcceptChanges()
            usrctrlPartNumber.UsrCtrlText = ""
            usrctrlPartNumber.UsrCtrl_AcceptChanges()
            usrctrlExec.UsrCtrlText = ""
            usrctrlExec.UsrCtrl_AcceptChanges()
            'usrctrlItem.UsrCtrlEnabled = True

            usrctrlCustomer.UsrCtrlValue = ""
            hidCustID.Value = ""
            usrctrlCustomer.UsrCtrlText = ""
            hidCustName.Value = ""

            Dim GVCustProperties As DataList
            GVCustProperties = CType(Me.CustomerPropertyGRID.FindControl("GVProperties"), DataList)

            Dim txt_Cust As Usr_Ctrl_SearchListVer2 = CType(Me.CustomerPropertyGRID.FindControl("usrctrlCustName"), Usr_Ctrl_SearchListVer2)
            Dim txt_CustName As TextBox = CType(txt_Cust.FindControl("txtsearch"), TextBox)
            Dim hidCusName As HiddenField = CType(Me.CustomerPropertyGRID.FindControl("hid_usrctrlCustName"), HiddenField)
            Dim hid_CustId As HiddenField = CType(Me.CustomerPropertyGRID.FindControl("hidCustomerID"), HiddenField)
            txt_Cust.UsrCtrlText = ""
            hidCusName.Value = ""
            txt_Cust.UsrCtrlValue = ""
            hid_CustId.Value = ""
            txt_Cust.UsrCtrl_AcceptChanges()

            For gvCustIndex = 0 To GVCustProperties.Items.Count - 1
                Dim propertyvaluetxt As HiddenField = CType(GVCustProperties.Items(gvCustIndex).FindControl("propertyvaluetxt"), HiddenField)
                Dim txt_Propertyusrctrl As Usr_Ctrl_SearchListVer2 = CType(GVCustProperties.Items(gvCustIndex).FindControl("propertyvalue"), Usr_Ctrl_SearchListVer2)
                Dim txt_Propertyusrctrltxt As TextBox = CType(txt_Propertyusrctrl.FindControl("txtsearch"), TextBox)
                txt_Propertyusrctrl.UsrCtrlText = ""
                txt_Propertyusrctrl.UsrCtrl_AcceptChanges()
            Next

            GVCustProperties.DataSource = Nothing
            GVCustProperties.DataBind()

            Dim cboCustPropertyGroup As DropDownList
            cboCustPropertyGroup = CType(Me.CustomerPropertyGRID.FindControl("cboPropertyGroup"), DropDownList)
            cboCustPropertyGroup.SelectedValue = "-1"

            upnlCustomerPropertyGRID.Update()

            'If chkReportType.Checked = True Then
            '    chkReportType.Checked = True
            'Else
            '    chkReportType.Checked = False
            'End If

            'If chkReportType.Checked = True Then
            '    Me.usrctrlPartNumber.UsrCtrlEnabled = True
            '    Me.usrctrlPartNumber.UsrCtrl_AcceptChanges()
            '    Me.usrctrlItem.UsrCtrlEnabled = True
            '    Me.usrctrlItem.UsrCtrl_AcceptChanges()
            'Else
            '    Me.usrctrlPartNumber.UsrCtrlEnabled = False
            '    Me.usrctrlPartNumber.UsrCtrl_AcceptChanges()
            '    Me.usrctrlItem.UsrCtrlEnabled = False
            '    Me.usrctrlItem.UsrCtrl_AcceptChanges()
            'End If

            gv_IndentInvoice.DataSourceID = ""
            'gv_IndentInvoice.ClientVisible = False
            'btShowCustomizationWindow.ClientVisible = False
            'sb_Load()
            'hidSupProf.Value = ""
            'usrctrlSupProfInv.UsrCtrlText = ""
            'usrctrlSupProfInv.UsrCtrl_AcceptChanges()

            'txtSupplierPINo.Text = ""
            hidcustomer.Value = ""
            usrctrlCustomer.UsrCtrlValue = ""
            usrctrlCustomer.UsrCtrlText = ""
            usrctrlCustomer.UsrCtrl_AcceptChanges()
            hidSupplier.Value = ""
            'usrctrlSupplier.UsrCtrlValue = ""
            'usrctrlSupplier.UsrCtrlText = ""
            'usrctrlSupplier.UsrCtrl_AcceptChanges()
            cboEMode.SelectedValue = 1
            cboExport.SelectedValue = 2
            gv_IndentInvoice.FilterExpression = String.Empty
            gv_IndentInvoice.ExpandAll()
            gv_IndentInvoice.CollapseAll()
            gv_IndentInvoice.ClearSort()
            gv_IndentInvoice.PageIndex = 0
            gv_IndentInvoice.DetailRows.CollapseAllRows()
            gv_IndentInvoice.FilterEnabled = False
            'chkFilters.Checked = False
            'If chkFilters.Checked = False Then
            '    PnlDateFilter.Visible = False
            'Else
            '    PnlDateFilter.Visible = True
            'End If
            'gv_IndentInvoice.SettingsBehavior.ColumnResizeMode = ColumnResizeMode.Control
            For i = 0 To gv_IndentInvoice.Columns.Count - 1
                gv_IndentInvoice.Columns(i).Visible = True
            Next
            For i = 0 To gv_IndentInvoice.Columns.Count - 1
                gv_IndentInvoice.Columns(i).Visible = True
                gv_IndentInvoice.Columns(i).VisibleIndex = i
            Next

            'udpdateto.Update()
            'udpdtfrom.Update()
            udppnlgrdctrl.Update()
            'udpsupppinnopnl.Update()
            'udptxtcusorNofrom.Update()
            'udptxtCusOrNoTo.Update()
            uplFilter.Update()
            'udptxtcusorNofrom.Update()
            'udptxtCustomerOrdDtfrom.Update()
            'udptxtCustomerOrdDtTo.Update()
            'udptxtIocDtfrom.Update()
            'udptxtIocDtTo.Update()
            'udptxtSuppindateTo.Update()
            'udptxtsupppindatefrom.Update()
            udpusrctrlcuspnl.Update()
            'udpusrctrlsupplierpnl.Update()
            udpVouFrom.Update()
            udpVouTo.Update()
            pnlIndentInvoice.Style.Add("width", hdnScreenwid.Value + "px")
        Catch ex As Exception

        End Try
    End Sub
    'Protected Sub gv_IndentInvoice_HtmlRowCreated(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridView.ASPxGridViewTableRowEventArgs) Handles gv_IndentInvoice.HtmlRowCreated
    '    Try

    '        If e.RowType = GridViewRowType.Data Then
    '            Dim collectionplanlink As HyperLink = gv_IndentInvoice.FindRowCellTemplateControl(e.VisibleIndex, gv_IndentInvoice.Columns("Collection planned"), "collectionplanlink")
    '            If e.GetValue("IscollectionPlan") = "No Plan" Then

    '                collectionplanlink.Enabled = False
    '            Else
    '                collectionplanlink.NavigateUrl = "../Sales/TN_InvoiceV1.aspx?id=" & e.GetValue("SaleID") & " &invflag=1"
    '            End If
    '        End If
    '    Catch ex As Exception
    '        lblErrMsg.Text = ex.Message
    '    End Try
    'End Sub

    Protected Sub btn_export_Load(sender As Object, e As EventArgs) Handles btn_export.Load
        Try

            Dim dsPrincipalAddr As New DataSet
            Dim Address As String = ""
            Dim PrincipalAddress As String = ""
            Dim Strheading As String = ""
            Dim str As String = ""
            Dim strName As String = ""
            Dim strReportName As String = ""
            Dim strSubscriber As String = ""
            Dim strparam As String = ""
            strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchId"), 0)

            dsPrincipalAddr = dbac.fn_sp_DataSet("USP_S_10067_S_CompanyaddressExport", strparam)

            If dsPrincipalAddr.Tables(0).Rows().Count > 0 Then
                If dsPrincipalAddr.Tables(0).Rows(0)("ComanyName") <> "" Then
                    strSubscriber &= dsPrincipalAddr.Tables(0).Rows(0)("ComanyName")
                End If
                If dsPrincipalAddr.Tables(0).Rows(0)("Address1") <> "" And dsPrincipalAddr.Tables(0).Rows(0)("Address2") <> "" Then
                    Strheading = dsPrincipalAddr.Tables(0).Rows(0)("Address1") & "," & dsPrincipalAddr.Tables(0).Rows(0)("Address2")
                ElseIf dsPrincipalAddr.Tables(0).Rows(0)("Address1") = "" And dsPrincipalAddr.Tables(0).Rows(0)("Address2") <> "" Then
                    Strheading = dsPrincipalAddr.Tables(0).Rows(0)("Address2")
                ElseIf dsPrincipalAddr.Tables(0).Rows(0)("Address1") <> "" And dsPrincipalAddr.Tables(0).Rows(0)("Address2") = "" Then
                    Strheading = dsPrincipalAddr.Tables(0).Rows(0)("Address1")
                End If
                If dsPrincipalAddr.Tables(0).Rows(0)("City") <> "" And dsPrincipalAddr.Tables(0).Rows(0)("Pincode") <> "" Then
                    Strheading &= "\par " & dsPrincipalAddr.Tables(0).Rows(0)("City") & "-" & dsPrincipalAddr.Tables(0).Rows(0)("Pincode")
                ElseIf dsPrincipalAddr.Tables(0).Rows(0)("City") = "" And dsPrincipalAddr.Tables(0).Rows(0)("Pincode") <> "" Then
                    Strheading &= "\par " & dsPrincipalAddr.Tables(0).Rows(0)("Pincode")
                ElseIf dsPrincipalAddr.Tables(0).Rows(0)("City") <> "" And dsPrincipalAddr.Tables(0).Rows(0)("Pincode") = "" Then
                    Strheading &= "\par " & dsPrincipalAddr.Tables(0).Rows(0)("City")
                End If
            End If

            strReportName = "Sales Invoice Register New"
            Dim expVno As String
            expVno = ""

            If txtDateFrom.Value <> "" And txtDateTo.Value <> "" Then
                expVno &= "Voucher Date From : " + txtDateFrom.Value + " and Voucher Date To : " + txtDateTo.Value + ", "
            ElseIf txtDateFrom.Value <> "" Then
                expVno &= " Voucher Date From : " + txtDateFrom.Value + ", "
            ElseIf txtDateTo.Value <> "" Then
                expVno &= " Voucher Date To : " + txtDateTo.Value + ", "
            End If

            If txtVoucherFrom.Text <> "" And txtVoucherTo.Text <> "" Then
                expVno &= " V.No From: " + txtVoucherFrom.Text + " and V.No To " + txtVoucherTo.Text + ", "
            ElseIf txtVoucherFrom.Text <> "" Then
                expVno &= " V.No From : " + txtVoucherFrom.Text + ", "
            ElseIf txtVoucherTo.Text <> "" Then
                expVno &= " V.No To : " + txtVoucherTo.Text + ", "
            End If

            If usrctrlCustomer.UsrCtrlText <> "" Then
                expVno &= " Customer : " + usrctrlCustomer.UsrCtrlText + ", "
            End If

            If usrctrlPartNumber.UsrCtrlText <> "" Then
                expVno &= " PartNumber : " + usrctrlPartNumber.UsrCtrlText + ", "
            End If

            If txtItem.Text <> "" Then
                expVno &= " CItem : " + txtItem.Text + ", "
            End If

            If usrctrlExec.UsrCtrlText <> "" Then
                expVno &= " Executive : " + usrctrlExec.UsrCtrlText + ", "
            End If

            If cboBillAgainst.SelectedValue <> "" Then
                expVno &= "Against : " + cboBillAgainst.SelectedItem.Text + ", "
            End If

            If ddlcolplan.SelectedValue <> "" Then
                expVno &= "Collection Planned : " + ddlcolplan.SelectedItem.Text + ", "
            End If
            If ddlcolApproved.SelectedValue <> "" Then
                expVno &= " Collection Plan Approved : " + ddlcolApproved.SelectedItem.Text + ", "
            End If

            If cboStockPoint.SelectedValue <> "-1" Then
                expVno &= " StockPoint : " + cboStockPoint.SelectedItem.Text + ", "
            End If

            If CboTax.SelectedValue <> "-1" Then
                expVno &= " Tax : " + CboTax.SelectedItem.Text + ", "
            End If

            If cboInvoiceType.SelectedValue <> "" Then
                expVno &= " Type : " + cboInvoiceType.SelectedItem.Text + ", "
            End If

            If cboSaleVoucherType.SelectedValue <> "" Then
                expVno &= " Sale Type : " + cboSaleVoucherType.SelectedItem.Text + ". "
            End If

            Dim ReportHeader As String
            ReportHeader = "{\rtf1\ansi\ansicpg1252\deff0\deflang1033{\fonttbl{\f0\fnil\fcharset0 Times New Roman;}}\viewkind4\uc1\pard\qc\b\fs28 " & strSubscriber & "\fs32\par\b0\fs22 " & Strheading & "\par\fs10\par\b\fs24 " & strReportName & "\par\b0\fs20\par " & expVno & " \par\par}"
            gvExp_Indent.ReportHeader = ReportHeader

        Catch ex As Exception
        End Try
    End Sub
End Class
