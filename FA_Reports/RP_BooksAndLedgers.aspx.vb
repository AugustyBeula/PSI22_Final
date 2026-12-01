Imports System.Data.SqlClient
Imports CrystalDecisions.CrystalReports.Engine
Imports System.Data
Imports System.Data.OleDb
Imports DBAccess.DBAccess
Imports CrystalDecisions.Shared

Partial Class RP_BooksAndLedgers
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim strSQL As String
    Dim ostrdateTime As String
    Dim odteFrom As Date
    Dim odteTo As Date
    Dim dsBL As New DSBooksAndLedgers
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()
    Dim strItemName As String
    Dim strPGroup As String
    Dim strPartNo As String
    Dim strBranch As String
    Dim strStockPoint As String
    Dim ostrTitle As String
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Dim dsCompname As New DataSet
    Dim StrMonth As String
    Dim StrCustGroup As String


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim bolDrillDown As Boolean = True
        Try

            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If


            Session("purreceipttflag") = 1
            Session("PurchaseBillflag") = 1
            Session("PurchaseReturnflag") = 1
            Session("Paymentflag") = 1
            Session("invoiceflag") = 1
            Session("SalesReturnflag") = 1
            Session("Receiptflag") = 1
            Session("StockInBflag") = 1
            Session("SOBranchflag") = 1
            Session("Voucherflag") = 1

            lblErrMsg.Text = ""

            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btnDtFrom',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnDtTo',singleClick:false});</SCRIPT>")
            'Me.RegisterStartupScript("txtReferenceDate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtReferenceDate',ifFormat:'dd-M-y',button:'btnRefDt',singleClick:false});</SCRIPT>")

            If Not Page.IsPostBack Then
                Session("RepType") = Request.QueryString("RepType")
                Session("RptFlag") = Request.QueryString("pathflag")
            End If
            ostrdateTime = dbac.fn_LocalDt(Session("offset"))
            ostrTitle = "Books & Ledgers Report"

            usrctrlLedger.UsrCtrlText = hidLedger.Value
            usrctrlLedger.UsrCtrlValue = hidLedgerID.Value
            usrctrlAgainstLedger.UsrCtrlText = hidAgainstLedger.Value
            usrctrlAgainstLedger.UsrCtrlValue = hidAgainstLedgerID.Value

            usrctrlCustomerGroup.UsrCtrlText = hidCusGroupLedger.Value
            usrctrlCustomerGroup.UsrCtrlValue = hidCusGroupLedgerID.Value

            If Session("RptFlag") = 2 Or Request.QueryString("Vpathflag") = 3 Then
                usrctrlAgainstLedger.UsrCtrlEnabled = False
            End If

            If cboAmount.SelectedItem.Value = "-1" Then
                txtAmount.Enabled = False
            Else
                txtAmount.Enabled = True
            End If

            If Session("RptFlag") = 1 Then
                lblHeader.Text = "Books and Ledgers"
            ElseIf Session("RptFlag") = 2 Or Request.QueryString("Vpathflag") = 3 Then
                lblHeader.Text = "Books and Ledgers"
            End If

            If Not Page.IsPostBack Then
                'lblTitle.Text = ostrTitle
                sb_ModuleDet()
                sb_Rights()
                'btn_Print.Style.Add("display", "none")

                cboBranch.SelectedValue = Session("BranchID")
                'If (Session("isSupervisor") = False) Then cboBranch.Enabled = False

                Dim alSQL As ArrayList = New ArrayList()
                Dim alParam As ArrayList = New ArrayList()
                Dim alTblNm As ArrayList = New ArrayList()
                Dim dsCombos As DataSet
                Dim stlparam As String = ""

                stlparam = dbac.fn_concat("@ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("empid"), 0)
                alSQL.Add("SP_10923_S_ExeBranch")
                alParam.Add(stlparam)
                alTblNm.Add("BranchRights")
                dsCombos = dbac.fn_sp_DataSetTblNm(alSQL, alParam, alTblNm)

                If Not dsCombos Is Nothing Then
                    If Not dsCombos.Tables("BranchRights") Is Nothing Then
                        If dsCombos.Tables("BranchRights").Rows.Count > 0 Then
                            cboBranch.Enabled = False
                        Else
                            cboBranch.Enabled = True
                        End If
                    Else
                        cboBranch.Enabled = True
                    End If
                Else
                    cboBranch.Enabled = True
                End If


                hidButtunStatus.Value = 0
                Call db_loaddropdown()
                SetDefaultDate()

                If Not (Request.QueryString("FA_LedgerID")) Is Nothing Then
                    hidLedger.Value = Request.QueryString("LedgerName")
                    hidLedgerID.Value = Request.QueryString("FA_LedgerID")
                    usrctrlLedger.UsrCtrlText = hidLedger.Value
                    usrctrlLedger.UsrCtrlValue = hidLedgerID.Value
                    usrctrlLedger.UsrCtrl_AcceptChanges()
                Else
                    bolDrillDown = False
                End If

                If Not (Request.QueryString("BranchID")) Is Nothing Then
                    If IsNumeric(Request.QueryString("BranchID")) Then
                        cboBranch.SelectedValue = CInt(Request.QueryString("BranchID"))
                    Else
                        cboBranch.SelectedValue = "-1"
                    End If
                End If

                If Request.QueryString("FromDate") Is Nothing Then
                    bolDrillDown = False
                ElseIf Not IsDate(Request.QueryString("FromDate")) Then
                    bolDrillDown = False
                Else
                    txtDateFrom.Value = Request.QueryString("FromDate")
                End If

                If Request.QueryString("ToDate") Is Nothing Then
                    bolDrillDown = False
                ElseIf Not IsDate(Request.QueryString("ToDate")) Then
                    bolDrillDown = False
                Else
                    txtDateTo.Value = Request.QueryString("ToDate")
                End If

                If bolDrillDown Then
                    FillDataSet()
                    sb_LoadReport()
                End If

                If Request.QueryString("Vpathflag") = 3 Then
                    cboVoucherType.SelectedValue = Request.QueryString("VID")
                    cboBranch.SelectedValue = Request.QueryString("BID")
                    txtDateFrom.Value = Request.QueryString("FDate")
                    txtDateTo.Value = Request.QueryString("TDate")
                    FillDataSet()
                    sb_LoadReport()
                End If

            Else
                If Val(hidButtunStatus.Value) = 0 Then
                    hidButtunStatus.Value = 0
                    sb_LoadReport()
                End If
                hidButtunStatus.Value = 0
            End If

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Private Sub SetDefaultDate()
        odteFrom = "1-Apr-" & Session("FinYear")
        'If Year(CDate(ostrdateTime)) <> Session("FinYear") Then
        odteTo = "31-Mar-" & Session("FinYear") + 1
        'Else
        'odteTo = ostrdateTime
        'End If
        txtDateFrom.Value = odteFrom.ToString("dd-MMM-yyyy")
        txtDateTo.Value = odteTo.ToString("dd-MMM-yyyy")
    End Sub
    Private Sub db_loaddropdown()
        Try
            Dim ds As DataSet
            Dim stringparam = ""
            Dim lstBrItem As ListItem

            ds = dbac.fn_sp_DataSet("RP_FA_00006_S_LedgerTypes", stringparam)
            If Not ds Is Nothing Then
                dbac.sb_SelectInAssign_SI(cboBook, "Name", "FA_LedgerTypeID", ds.Tables(0))
                lstBrItem = cboBook.Items.FindByValue("-1")
                lstBrItem.Text = "All"
            End If

            stringparam = ""
            ds = dbac.fn_sp_DataSet("RP_FA_00002_S_VoucherTypes", stringparam)
            If Not ds Is Nothing Then
                dbac.sb_SelectInAssign_SI(cboVoucherType, "Name", "FA_VoucherTypeID", ds.Tables(0))
                lstBrItem = cboVoucherType.Items.FindByValue("-1")
                lstBrItem.Text = "All"
            End If

            stringparam = ""
            ds = dbac.fn_sp_DataSet("RP_FA_00015_LedgerGroups", stringparam)
            If Not ds Is Nothing Then
                dbac.sb_SelectInAssign_SI(cboLedgerGroup, "Name", "FA_LedgerID", ds.Tables(0))
                lstBrItem = cboLedgerGroup.Items.FindByValue("-1")
                lstBrItem.Text = "All"
            End If

            stringparam = ""
            ds = dbac.fn_sp_DataSet("SP_FA_01041_S_Branch", stringparam)
            If Not ds Is Nothing Then
                dbac.sb_SelectInAssign_SI(cboBranch, "Name", "FA_BranchID", ds.Tables(0))
                lstBrItem = cboBranch.Items.FindByValue("-1")
                lstBrItem.Text = "All"
            End If

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Private Sub sb_LoadReport()
        'If Session("DS_BL") Is Nothing Then Exit Sub
        'dsBL = Session("DS_BL")
        Dim ReportFileName As String
        Dim bolSuppressOpBal As Boolean = True
        Dim strParamBranch As String
        Dim strParamBook As String
        Dim strParamLedger As String
        Dim strParamLedgerGroup As String
        Dim strParamAgainstLedger As String
        Dim strParamVoucherType As String
        Dim strParamTotalsBy As String
        Dim strParamAmount As String


        Dim strCompAddress As String = ""
        Dim strPhone1 As String = ""
        Dim strPhone2 As String = ""
        Dim strFax As String = ""
        Dim strTIN As String = ""
        Dim strCST As String = ""
        Dim strNarration As String = ""
        Dim strReferenceNo As String = ""
        Dim StrMonth As String = ""
        Try
            strCompAddress = IIf(Session("strCompAddress") Is Nothing, "", Session("strCompAddress"))
            If Session("RptFlag") = 1 Then
                ReportFileName = Server.MapPath(".") & "\BooksAndLedgers_new.rpt"
            ElseIf Session("RptFlag") = 2 Or Request.QueryString("Vpathflag") = 3 Then
                ReportFileName = Server.MapPath(".") & "\BooksAndLedgers_new1.rpt"
            End If


            If (hidAgainstLedgerID.Value = "" Or hidAgainstLedgerID.Value = "0") And IscboSelected(cboLedgerGroup) = False And IscboSelected(cboVoucherType) = False And _
               txtAmount.Text = "" And IscboSelected(cboAmount) = False Then
                bolSuppressOpBal = False
            End If

            crReportDocument = New ReportDocument
            crReportDocument.Load(ReportFileName)

            strParamBranch = "All"
            If cboBranch.Items.Count > 0 Then
                strParamBranch = cboBranch.SelectedItem.Text
            End If

            strParamBook = "All"
            If cboBook.Items.Count > 0 Then
                strParamBook = cboBook.SelectedItem.Text
            End If

            strParamLedger = "All"
            If hidLedger.Value > "" Then
                strParamLedger = hidLedger.Value
            End If

            strParamLedgerGroup = "All"
            If cboLedgerGroup.Items.Count > 0 Then
                strParamLedgerGroup = cboLedgerGroup.SelectedItem.Text
            End If

            strParamAgainstLedger = "All"
            If hidAgainstLedger.Value > "" Then
                strParamAgainstLedger = hidAgainstLedger.Value
            End If

            strParamVoucherType = "All"
            If cboVoucherType.Items.Count > 0 Then
                strParamVoucherType = cboVoucherType.SelectedItem.Text
            End If

            strParamTotalsBy = "No Totals"
            If cboTotalsBy.Items.Count > 0 Then
                strParamTotalsBy = cboTotalsBy.SelectedItem.Text
            End If

            strParamAmount = "All"
            If cboAmount.Items.Count > 0 Then
                If Val(cboAmount.SelectedItem.Value) > 1 And IsNumeric(txtAmount.Text) Then
                    strParamAmount = cboAmount.SelectedItem.Text + txtAmount.Text
                End If
            End If

            If ddlmonth.SelectedValue = "-1" Then
                StrMonth = "All"
            Else
                StrMonth = ddlmonth.SelectedItem.Text
            End If

            StrCustGroup = ""
            If hidCusGroupLedger.Value > "" Then
                StrCustGroup = hidCusGroupLedger.Value
            End If

            strNarration = ""
            'If chkNarrationRequired.Checked = True Then
            strNarration = txtNarration.Text
            'End If

            strReferenceNo = txtReferenceNo.Text

            dsBL = Session("DSBL")
            crReportDocument.SetDataSource(dsBL.Tables("BAndL"))
            crReportDocument.SetParameterValue("CompName", Session("companynm"))
            crReportDocument.SetParameterValue("RepDateTime", ostrdateTime)
            crReportDocument.SetParameterValue("RepTitle", ostrTitle)
            crReportDocument.SetParameterValue("FromDate", txtDateFrom.Value)
            crReportDocument.SetParameterValue("ToDate", txtDateTo.Value)
            crReportDocument.SetParameterValue("Branch", strParamBranch)
            crReportDocument.SetParameterValue("Book", strParamBook)
            crReportDocument.SetParameterValue("Ledger", strParamLedger)
            crReportDocument.SetParameterValue("LedgerGroup", strParamLedgerGroup)
            crReportDocument.SetParameterValue("AgainstLedger", strParamAgainstLedger)
            crReportDocument.SetParameterValue("VoucherType", strParamVoucherType)
            crReportDocument.SetParameterValue("TotalsBy", strParamTotalsBy)
            crReportDocument.SetParameterValue("Amount", strParamAmount)
            crReportDocument.SetParameterValue("TotalBy", cboTotalsBy.SelectedItem.Value)
            crReportDocument.SetParameterValue("SuppressOpBal", bolSuppressOpBal)
            crReportDocument.SetParameterValue("OnNewPage", chkOnNewPage.Checked)
            crReportDocument.SetParameterValue("RequiredNarration", chkNarrationRequired.Checked)
            crReportDocument.SetParameterValue("CompAddress", strCompAddress)
            crReportDocument.SetParameterValue("rpFinYear", Session("FinYear"))
            crReportDocument.SetParameterValue("rpReqAsPerDetailsBreakup", chkAsPerDetailsRequired.Checked)
            crReportDocument.SetParameterValue("Narration", strNarration)
            crReportDocument.SetParameterValue("ReferenceNo", strReferenceNo)
            crReportDocument.SetParameterValue("Month", StrMonth)
            crReportDocument.SetParameterValue("CustomerGroup1", StrCustGroup)
            BooksAndLedgers.ReportSource = crReportDocument
            BooksAndLedgers.DataBind()
            BooksAndLedgers.HyperlinkTarget = "_Blank"
            'BooksAndLedgers.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX            'BooksAndLedgers.SeparatePages = False
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Private Sub sb_HiddeReport()
        BooksAndLedgers.Visible = False
    End Sub

    Private Function IscboSelected(ByVal cbo As DropDownList) As Boolean
        Dim bolSelected As Boolean = False
        If Not cbo.SelectedItem Is Nothing Then
            If cbo.SelectedItem.Value <> "" And cbo.SelectedItem.Value <> "-1" Then
                bolSelected = True
            End If
        End If
        Return bolSelected
    End Function

    Private Sub FillDataSet()


        Try
            strparam = ""
            strparam &= dbac.fn_concat("CompanyID", EnumDbtype.DbTypeInteger, 1, 1)

            If cboBranch.Items.Count > 0 Then
                If cboBranch.SelectedItem.Value <> -1 Then
                    strparam &= dbac.fn_concat("FA_BranchID", EnumDbtype.DbTypeInteger, cboBranch.SelectedItem.Value, 1)
                Else
                    strparam &= dbac.fn_concat("FA_BranchID", EnumDbtype.DbTypeInteger, "", 1)
                End If
            Else
                strparam &= dbac.fn_concat("FA_BranchID", EnumDbtype.DbTypeInteger, "", 1)
            End If

            strparam &= dbac.fn_concat("FinYear", EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
            strparam &= dbac.fn_concat("FromDate", EnumDbtype.DbTypeDBDate, txtDateFrom.Value, 1)
            strparam &= dbac.fn_concat("ToDate", EnumDbtype.DbTypeDBDate, txtDateTo.Value, 1)

            If Val(hidLedgerID.Value) > 0 Then
                strparam &= dbac.fn_concat("FA_LedgerID", EnumDbtype.DbTypeInteger, hidLedgerID.Value, 1)
            Else
                strparam &= dbac.fn_concat("FA_LedgerID", EnumDbtype.DbTypeInteger, "", 1)
            End If

            If Val(hidAgainstLedgerID.Value) > 0 Then
                strparam &= dbac.fn_concat("FA_AgainstLedgerID", EnumDbtype.DbTypeInteger, hidAgainstLedgerID.Value, 1)
            Else
                strparam &= dbac.fn_concat("FA_AgainstLedgerID", EnumDbtype.DbTypeInteger, "", 1)
            End If

            If cboLedgerGroup.Items.Count > 0 Then
                If cboLedgerGroup.SelectedItem.Value <> -1 Then
                    strparam &= dbac.fn_concat("FA_LedgerGroupID", EnumDbtype.DbTypeInteger, cboLedgerGroup.SelectedItem.Value, 1)
                Else
                    strparam &= dbac.fn_concat("FA_LedgerGroupID", EnumDbtype.DbTypeInteger, "", 1)
                End If
            Else
                strparam &= dbac.fn_concat("FA_LedgerGroupID", EnumDbtype.DbTypeInteger, "", 1)
            End If

            If cboBook.Items.Count > 0 Then
                If cboBook.SelectedItem.Value <> -1 Then
                    strparam &= dbac.fn_concat("FA_LedgerTypeID", EnumDbtype.DbTypeInteger, cboBook.SelectedItem.Value, 1)
                Else
                    strparam &= dbac.fn_concat("FA_LedgerTypeID", EnumDbtype.DbTypeInteger, "", 1)
                End If
            Else
                strparam &= dbac.fn_concat("FA_LedgerTypeID", EnumDbtype.DbTypeInteger, "", 1)
            End If

            If cboVoucherType.Items.Count > 0 Then
                If cboVoucherType.SelectedItem.Value <> -1 Then
                    strparam &= dbac.fn_concat("FA_VoucherTypeID", EnumDbtype.DbTypeInteger, cboVoucherType.SelectedItem.Value, 1)
                Else
                    strparam &= dbac.fn_concat("FA_VoucherTypeID", EnumDbtype.DbTypeInteger, "", 1)
                End If
            Else
                strparam &= dbac.fn_concat("FA_VoucherTypeID", EnumDbtype.DbTypeInteger, "", 1)
            End If


            If Session("RptFlag") = 1 Then
                If IsNumeric(txtAmount.Text) And cboAmount.SelectedItem.Value <> -1 Then
                    strparam &= dbac.fn_concat("WhereAmtIs ", EnumDbtype.DbTypeVarChar, IIf(cboAmount.SelectedItem.Value = "-1", "", cboAmount.SelectedItem.Text), 1)
                    strparam &= dbac.fn_concat("Amount", EnumDbtype.DbTypeCurrency, Val(txtAmount.Text), 0)
                Else
                    strparam &= dbac.fn_concat("WhereAmtIs ", EnumDbtype.DbTypeVarChar, "", 1)
                    strparam &= dbac.fn_concat("Amount", EnumDbtype.DbTypeCurrency, "", 0)
                End If
            ElseIf Session("RptFlag") = 2 Or Request.QueryString("Vpathflag") = 3 Then

                If IsNumeric(txtAmount.Text) And cboAmount.SelectedItem.Value <> -1 Then
                    strparam &= dbac.fn_concat("WhereAmtIs ", EnumDbtype.DbTypeVarChar, IIf(cboAmount.SelectedItem.Value = "-1", "", cboAmount.SelectedItem.Text), 1)
                    strparam &= dbac.fn_concat("Amount", EnumDbtype.DbTypeCurrency, Val(txtAmount.Text), 1)
                Else
                    strparam &= dbac.fn_concat("WhereAmtIs ", EnumDbtype.DbTypeVarChar, "", 1)
                    strparam &= dbac.fn_concat("Amount", EnumDbtype.DbTypeCurrency, "", 1)
                End If
                If chkAsPerDetailsRequired.Checked = True Then
                    strparam &= dbac.fn_concat("ViewType", EnumDbtype.DbTypeInteger, 1, 1)
                Else
                    strparam &= dbac.fn_concat("ViewType", EnumDbtype.DbTypeInteger, 0, 1)

                End If
                strparam &= dbac.fn_concat("Narration", EnumDbtype.DbTypeVarChar, Trim(Replace(txtNarration.Text, vbCrLf, " ")), 1)
                strparam &= dbac.fn_concat("ReferenceNo", EnumDbtype.DbTypeVarChar, txtReferenceNo.Text, 1)

                'strparam &= dbac.fn_concat("ReferenceDate", EnumDbtype.DbTypeDBDate, txtReferenceDate.Value, 0)
                strparam &= dbac.fn_concat("CustGroupID", EnumDbtype.DbTypeVarChar, hidCusGroupLedger.Value, 0)
            End If


            dsBL = New DSBooksAndLedgers
            dsBL.Clear()
            If Session("RptFlag") = 1 Then
                strSQL = "RP_FA_00014_FABooksAndLedgers"
            ElseIf Session("RptFlag") = 2 Or Request.QueryString("Vpathflag") = 3 Then
                strSQL = "RP_FA_00014_FABooksAndLedgers_New"
            End If

            dbac.fn_ReportDataSet(strSQL, strparam, dsBL, "BAndL", 500)
            Session("dsBL") = dsBL
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Sub fnSelectData()
        Try
            Call FillDataSet()
            sb_LoadReport()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Try

            chkNarrationRequired.Checked = False
            chkAsPerDetailsRequired.Checked = False
            chkOnNewPage.Checked = False
            txtNarration.Text = ""
            txtReferenceNo.Text = ""

            usrctrlLedger.UsrCtrlText = ""
            usrctrlLedger.UsrCtrlValue = ""
            hidLedger.Value = ""
            hidLedgerID.Value = ""
            usrctrlLedger.UsrCtrl_AcceptChanges()

            usrctrlAgainstLedger.UsrCtrlText = ""
            usrctrlAgainstLedger.UsrCtrlValue = ""
            hidAgainstLedger.Value = ""
            hidAgainstLedgerID.Value = ""
            usrctrlAgainstLedger.UsrCtrl_AcceptChanges()

            usrctrlCustomerGroup.UsrCtrlText = ""
            usrctrlCustomerGroup.UsrCtrlValue = ""
            hidCusGroupLedger.Value = ""
            hidCusGroupLedgerID.Value = ""
            usrctrlCustomerGroup.UsrCtrl_AcceptChanges()


            cboLedgerGroup.SelectedValue = "-1"
            cboBook.SelectedValue = "-1"
            cboVoucherType.SelectedValue = "-1"
            cboTotalsBy.SelectedValue = "1"
            cboAmount.SelectedValue = "-1"
            txtAmount.Text = ""
            txtAmount.Enabled = False
            SetDefaultDate()
            cboBranch.SelectedIndex = "1"
            BooksAndLedgers.ReportSource = Nothing
            BooksAndLedgers.DataBind()
            'btn_Print.Style.Add("display", "none")
            ddlmonth.SelectedValue = -1
            Session("DS_BL") = Nothing
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            AddressInfo()
            Session("DS_BL") = dsBL
            Call FillDataSet()
            sb_LoadReport()
            BooksAndLedgers.ShowFirstPage()

            'If hidLedgerID.Value <> "" Then
            '    btn_Print.Style.Add("display", "table-cell")
            'Else
            '    btn_Print.Style.Add("display", "none")
            'End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Try
            crReportDocument.Close()
            crReportDocument.Dispose()

            GC.Collect()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Private Sub sb_Rights()
        Try
            If (dsUR.Tables("ModulesUserRights").Rows.Count > 0) Then
                dbac.ModuleName = dsUR.Tables("ModulesUserRights").Rows(0)("Name")
                Me.Title = dsUR.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If
            If (Session("isSupervisor") = False) Then
                If (dsUR.Tables("ModulesUserRights1").Rows.Count = 0 And dsUR.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                End If
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.BOOKSANDLEDGERS
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)

        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Dim strparam As String = ""
        modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
        dsUR = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
    End Sub


    Private Sub AddressInfo()
        Dim dsCompanyInfo As New DataSet

        strparam = dbac.fn_concat("ID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(cboBranch.SelectedValue = -1, Session("companyid"), cboBranch.SelectedValue), 1)
        strparam &= dbac.fn_concat("IsBranch", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, IIf(cboBranch.SelectedValue = -1, "0", 1), 0)
        dsCompanyInfo = dbac.fn_sp_DataSet("RP_FA_00003_S_Companies", strparam)

        Session("strCompAddress") = Nothing
        Session("strPhone1") = Nothing
        Session("strFax") = Nothing
        Session("strTIN") = Nothing
        Session("strCST") = Nothing
        Session("strPhone2") = Nothing

        If Not dsCompanyInfo Is Nothing Then
            If dsCompanyInfo.Tables.Count > 0 Then
                If dsCompanyInfo.Tables(0).Rows.Count > 0 Then
                    With dsCompanyInfo.Tables(0)
                        If Not IsDBNull(.Rows(0)("Address1")) And Not IsDBNull(.Rows(0)("Address2")) Then
                            Session("strCompAddress") = .Rows(0)("Address1") & ", " & .Rows(0)("Address2")
                        ElseIf Not IsDBNull(.Rows(0)("Address1")) Then
                            Session("strCompAddress") = .Rows(0)("Address1")
                        ElseIf Not IsDBNull(.Rows(0)("Address1")) Then
                            Session("strCompAddress") = .Rows(0)("Address2")
                        End If

                        If Not IsDBNull(.Rows(0)("City")) Then
                            Session("strCompAddress") &= IIf(Not Session("strCompAddress") Is Nothing, ", ", "") & .Rows(0)("City")
                        End If

                        If Not IsDBNull(.Rows(0)("PinCode")) Then
                            Session("strCompAddress") &= IIf(Not Session("strCompAddress") Is Nothing, " - ", "") & .Rows(0)("PinCode")
                        End If

                        If Not IsDBNull(.Rows(0)("Phone1")) Then Session("strPhone1") = .Rows(0)("Phone1")
                        If Not IsDBNull(.Rows(0)("Phone2")) Then Session("strPhone2") = .Rows(0)("Phone2")
                        If Not IsDBNull(.Rows(0)("Fax")) Then Session("strFax") = .Rows(0)("Fax")
                        If Not IsDBNull(.Rows(0)("TIN")) Then Session("strTIN") = .Rows(0)("TIN")
                        If Not IsDBNull(.Rows(0)("CST")) Then Session("strCST") = .Rows(0)("CST")

                    End With
                End If
            End If
        End If
    End Sub
    'Protected Sub btn_Print_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_Print.Click
    '    Try
    '        AddressInfo()
    '        Call FillDataSetPrint()
    '        Sb_CompanyFill()
    '        sb_LoadReportPrint()
    '        BooksAndLedgers.ShowFirstPage()
    '    Catch ex As Exception

    '    End Try
    'End Sub
    'Private Sub FillDataSetPrint()

    '    Try
    '        strparam = ""
    '        strparam &= dbac.fn_concat("CompanyID", EnumDbtype.DbTypeInteger, 1, 1)

    '        If cboBranch.Items.Count > 0 Then
    '            If cboBranch.SelectedItem.Value <> -1 Then
    '                strparam &= dbac.fn_concat("FA_BranchID", EnumDbtype.DbTypeInteger, cboBranch.SelectedItem.Value, 1)
    '            Else
    '                strparam &= dbac.fn_concat("FA_BranchID", EnumDbtype.DbTypeInteger, "", 1)
    '            End If
    '        Else
    '            strparam &= dbac.fn_concat("FA_BranchID", EnumDbtype.DbTypeInteger, "", 1)
    '        End If

    '        strparam &= dbac.fn_concat("FinYear", EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
    '        strparam &= dbac.fn_concat("FromDate", EnumDbtype.DbTypeDBDate, txtDateFrom.Value, 1)
    '        strparam &= dbac.fn_concat("ToDate", EnumDbtype.DbTypeDBDate, txtDateTo.Value, 1)

    '        If Val(hidLedgerID.Value) > 0 Then
    '            strparam &= dbac.fn_concat("FA_LedgerID", EnumDbtype.DbTypeInteger, hidLedgerID.Value, 1)
    '        Else
    '            strparam &= dbac.fn_concat("FA_LedgerID", EnumDbtype.DbTypeInteger, "", 1)
    '        End If

    '        If Val(hidAgainstLedgerID.Value) > 0 Then
    '            strparam &= dbac.fn_concat("FA_AgainstLedgerID", EnumDbtype.DbTypeInteger, hidAgainstLedgerID.Value, 1)
    '        Else
    '            strparam &= dbac.fn_concat("FA_AgainstLedgerID", EnumDbtype.DbTypeInteger, "", 1)
    '        End If

    '        If cboLedgerGroup.Items.Count > 0 Then
    '            If cboLedgerGroup.SelectedItem.Value <> -1 Then
    '                strparam &= dbac.fn_concat("FA_LedgerGroupID", EnumDbtype.DbTypeInteger, cboLedgerGroup.SelectedItem.Value, 1)
    '            Else
    '                strparam &= dbac.fn_concat("FA_LedgerGroupID", EnumDbtype.DbTypeInteger, "", 1)
    '            End If
    '        Else
    '            strparam &= dbac.fn_concat("FA_LedgerGroupID", EnumDbtype.DbTypeInteger, "", 1)
    '        End If

    '        If cboBook.Items.Count > 0 Then
    '            If cboBook.SelectedItem.Value <> -1 Then
    '                strparam &= dbac.fn_concat("FA_LedgerTypeID", EnumDbtype.DbTypeInteger, cboBook.SelectedItem.Value, 1)
    '            Else
    '                strparam &= dbac.fn_concat("FA_LedgerTypeID", EnumDbtype.DbTypeInteger, "", 1)
    '            End If
    '        Else
    '            strparam &= dbac.fn_concat("FA_LedgerTypeID", EnumDbtype.DbTypeInteger, "", 1)
    '        End If

    '        If cboVoucherType.Items.Count > 0 Then
    '            If cboVoucherType.SelectedItem.Value <> -1 Then
    '                strparam &= dbac.fn_concat("FA_VoucherTypeID", EnumDbtype.DbTypeInteger, cboVoucherType.SelectedItem.Value, 1)
    '            Else
    '                strparam &= dbac.fn_concat("FA_VoucherTypeID", EnumDbtype.DbTypeInteger, "", 1)
    '            End If
    '        Else
    '            strparam &= dbac.fn_concat("FA_VoucherTypeID", EnumDbtype.DbTypeInteger, "", 1)
    '        End If


    '        If Session("RptFlag") = 1 Then
    '            If IsNumeric(txtAmount.Text) And cboAmount.SelectedItem.Value <> -1 Then
    '                strparam &= dbac.fn_concat("WhereAmtIs ", EnumDbtype.DbTypeVarChar, IIf(cboAmount.SelectedItem.Value = "-1", "", cboAmount.SelectedItem.Text), 1)
    '                strparam &= dbac.fn_concat("Amount", EnumDbtype.DbTypeCurrency, Val(txtAmount.Text), 0)
    '            Else
    '                strparam &= dbac.fn_concat("WhereAmtIs ", EnumDbtype.DbTypeVarChar, "", 1)
    '                strparam &= dbac.fn_concat("Amount", EnumDbtype.DbTypeCurrency, "", 0)
    '            End If
    '        ElseIf Session("RptFlag") = 2 Then

    '            If IsNumeric(txtAmount.Text) And cboAmount.SelectedItem.Value <> -1 Then
    '                strparam &= dbac.fn_concat("WhereAmtIs ", EnumDbtype.DbTypeVarChar, IIf(cboAmount.SelectedItem.Value = "-1", "", cboAmount.SelectedItem.Text), 1)
    '                strparam &= dbac.fn_concat("Amount", EnumDbtype.DbTypeCurrency, Val(txtAmount.Text), 1)
    '            Else
    '                strparam &= dbac.fn_concat("WhereAmtIs ", EnumDbtype.DbTypeVarChar, "", 1)
    '                strparam &= dbac.fn_concat("Amount", EnumDbtype.DbTypeCurrency, "", 1)
    '            End If
    '            If chkAsPerDetailsRequired.Checked = True Then
    '                strparam &= dbac.fn_concat("ViewType", EnumDbtype.DbTypeInteger, 1, 0)
    '            Else
    '                strparam &= dbac.fn_concat("ViewType", EnumDbtype.DbTypeInteger, 0, 0)
    '            End If
    '        End If


    '        dsBL = New DSBooksAndLedgers
    '        dsBL.Clear()
    '        If Session("RptFlag") = 1 Then
    '            strSQL = "RP_FA_00014_FABooksAndLedgers"
    '        ElseIf Session("RptFlag") = 2 Then
    '            'strSQL = "RP_FA_00014_FABooksAndLedgers_New"
    '            strSQL = "RP_FA_00014_FABooksAndLedgers_NewReport"
    '        End If

    '        dbac.fn_ReportDataSet(strSQL, strparam, dsBL, "BAndL", 500)
    '        'dbac.fn_ReportDataSet(strSQL, strparam, dsBL, "CreditAndDebit", 500)
    '        Session("dsBL") = dsBL

    '    Catch ex As Exception
    '        lblErrMsg.Text = ex.Message
    '    End Try
    'End Sub

    Private Sub Sb_CompanyFill()

        strparam = ""
        strparam = dbac.fn_concat("BranchId", EnumDbtype.DbTypeInteger, IIf(cboBranch.SelectedItem.Value = "", "", cboBranch.SelectedItem.Value), 1)
        strparam &= dbac.fn_concat("Fa_LedgerId", EnumDbtype.DbTypeInteger, IIf(hidLedgerID.Value = "", "", hidLedgerID.Value), 0)
        dbac.fn_ReportDataSet("Stp_S_CompAddr", strparam, dsCompname, "CompName")
    End Sub


    Protected Sub sb_LoadReportPrint()
        Try
            Dim DebitCount As Int32
            Dim CreditCount As Int32
            Dim StrFromdate As String
            Dim StrTodate As String
            Dim StrBranchId As String
            Dim ReportFileName As String = ""
            StrFromdate = txtDateFrom.Value
            StrTodate = txtDateTo.Value
            StrBranchId = cboBranch.SelectedItem.Value
            crReportDocument = New ReportDocument()
            If hidLedgerID.Value <> "" Then
                If Session("RptFlag") = 1 Then
                    ReportFileName = Server.MapPath(".") & "\BooksAndLedgers_new.rpt"
                ElseIf Session("RptFlag") = 2 Then
                    ReportFileName = Server.MapPath(".") & "\ConfirmationOfAccount.rpt" '& "\CrystalReport.rpt"
                    'ReportFileName = Server.MapPath(".") & "\CrystalReport.rpt"
                End If
                crReportDocument.Load(ReportFileName)
                'DebitCount = dsBL.Tables(0).Rows.Count
                'CreditCount = dsBL.Tables(1).Rows.Count
                'Dim dr As DataRow
                ''dr = dsBL.Tables(1).NewRow
                ''dr("Serial_No") = 0
                'Dim drdebit As DataRow
                'drdebit = dsBL.Tables(0).NewRow
                'drdebit("Serial_No") = 0
                'If DebitCount > CreditCount Then
                '    For inti As Integer = 1 To DebitCount - CreditCount
                '        dr = dsBL.Tables(1).NewRow
                '        dr("Serial_No") = dsBL.Tables(1).Rows(dsBL.Tables(1).Rows.Count - 1)("Serial_No") + 1
                '        dsBL.Tables(1).Rows.Add(dr)
                '    Next
                'Else
                '    For inti As Integer = 1 To CreditCount - DebitCount
                '        drdebit = dsBL.Tables(0).NewRow
                '        drdebit("Serial_No") = dsBL.Tables(0).Rows(dsBL.Tables(0).Rows.Count - 1)("Serial_No") + 1
                '        dsBL.Tables(0).Rows.Add(drdebit)
                '    Next
                'End If
                crReportDocument.Database.Tables(0).SetDataSource(dsBL.Tables(0))
                crReportDocument.Database.Tables(1).SetDataSource(dsBL.Tables(1))
                crReportDocument.SetParameterValue("rptFromdate", StrFromdate)
                crReportDocument.SetParameterValue("rptTodate", StrTodate)
                crReportDocument.SetParameterValue("rptCmpName", IIf(IsDBNull(dsCompname.Tables("CompName").Rows(0)("CmpName")), "", dsCompname.Tables("CompName").Rows(0)("CmpName")))
                crReportDocument.SetParameterValue("rptAddress1", IIf(IsDBNull(dsCompname.Tables("CompName").Rows(0)("Address1")), "", dsCompname.Tables("CompName").Rows(0)("Address1")))
                crReportDocument.SetParameterValue("rptCity", IIf(IsDBNull(dsCompname.Tables("CompName").Rows(0)("City")), "", dsCompname.Tables("CompName").Rows(0)("City")))
                crReportDocument.SetParameterValue("rptPincode", IIf(IsDBNull(dsCompname.Tables("CompName").Rows(0)("Pincode")), "", dsCompname.Tables("CompName").Rows(0)("Pincode")))
                If dsCompname.Tables("CompName1").Rows.Count > 0 Then
                    crReportDocument.SetParameterValue("rptToName", IIf(IsDBNull(dsCompname.Tables("CompName1").Rows(0)("Name")), "", dsCompname.Tables("CompName1").Rows(0)("Name")))
                    crReportDocument.SetParameterValue("rptToAddress1", IIf(IsDBNull(dsCompname.Tables("CompName1").Rows(0)("Address1")), "", dsCompname.Tables("CompName1").Rows(0)("Address1")))
                    crReportDocument.SetParameterValue("rptToCity", IIf(IsDBNull(dsCompname.Tables("CompName1").Rows(0)("City")), "", dsCompname.Tables("CompName1").Rows(0)("City")))
                    crReportDocument.SetParameterValue("rptToPin", IIf(IsDBNull(dsCompname.Tables("CompName1").Rows(0)("Pin")), "", dsCompname.Tables("CompName1").Rows(0)("Pin")))
                Else
                    crReportDocument.SetParameterValue("rptToName", "")
                    crReportDocument.SetParameterValue("rptToAddress1", "")
                    crReportDocument.SetParameterValue("rptToCity", "")
                    crReportDocument.SetParameterValue("rptToPin", "")
                End If

                'crReportDocument.SetParameterValue("rptBranchId", StrBranchId)
                'crReportDocument.SetDataSource(dsBL.Tables(0))
                'crReportDocument.Subreports("Sb_Debit").SetDataSource(dsBL.Tables(0))
                'crReportDocument.Subreports("Sb_Crebit").SetDataSource(dsBL.Tables("BAndL"))

                'crReportDocument.Database.Tables(0).SetDataSource(dsBL.Tables(0))
                'crReportDocument.Subreports(0).SetDataSource(dsBL.Tables(1))
                BooksAndLedgers.ReportSource = crReportDocument
                BooksAndLedgers.DataBind()
                crReportDocument.ExportToHttpResponse(ExportFormatType.PortableDocFormat, Response, True, "Books And Ledgers")

            End If
        Catch ex As Exception

        End Try

    End Sub
    Protected Sub ddlmonth_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlmonth.SelectedIndexChanged
        Try
            Dim strparam = ""
            Dim dsDate As New DataSet
            If UCase(ddlmonth.SelectedItem.Text) = UCase("Select") Then
                SetDefaultDate()
            Else
                Dim strdate As String = "01-" + ddlmonth.SelectedItem.Text + "-" + Session("FinYear").ToString
                strparam &= dbac.fn_concat("Ason", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strdate, 0)
                strSQL = "SP_20367_S_StartEndMonth"
                dsDate = dbac.fn_sp_DataSet(strSQL, strparam)
                txtDateFrom.Value = dsDate.Tables(0).Rows(0)("StartDate")
                txtDateTo.Value = dsDate.Tables(0).Rows(0)("EndDate")
            End If
            BooksAndLedgers.ReportSource = Nothing
            BooksAndLedgers.DataBind()

        Catch ex As Exception

        End Try
    End Sub
End Class