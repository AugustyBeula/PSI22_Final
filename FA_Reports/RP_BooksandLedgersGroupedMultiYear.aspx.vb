Imports System.Data.SqlClient
Imports CrystalDecisions.CrystalReports.Engine
Imports System.Data
Imports System.Data.OleDb
Imports DBAccess.DBAccess

Partial Class RP_BooksandLedgersGroupedMultiYear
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
    Dim dt_tbl As New DataTable
    Dim dr As DataRow
    Dim Month As String

    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        'Re-attach the same report kept in Session so the viewer keeps its current page while paging
        If Not IsPostBack Then
            'Fresh open of the page - drop any report left in Session from an earlier visit
            If Session("BLG_Report") IsNot Nothing Then
                CType(Session("BLG_Report"), ReportDocument).Close()
                CType(Session("BLG_Report"), ReportDocument).Dispose()
            End If
            Session("BLG_Report") = Nothing
        ElseIf Session("BLG_Report") IsNot Nothing Then
            BooksAndLedgersGrouped.ReportSource = Session("BLG_Report")
        End If
    End Sub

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

            If Not Page.IsPostBack Then
                Session("RepType") = Request.QueryString("RepType")
                'Session("RptFlag") = Request.QueryString("pathflag")
                Session("RptFlag") = 2
            End If
            ostrdateTime = dbac.fn_LocalDt(Session("offset"))
            ostrTitle = "Books & Ledgers Report"


            'usrctrlAgainstLedger.UsrCtrlText = hidAgainstLedger.Value
            'usrctrlAgainstLedger.UsrCtrlValue = hidAgainstLedgerID.Value

            If Session("RptFlag") = 2 Then
                'usrctrlAgainstLedger.UsrCtrlEnabled = False
            End If
            If cboAmount.SelectedItem.Value = "-1" Then
                txtAmount.Enabled = False
            Else
                txtAmount.Enabled = True
            End If

            If Session("RptFlag") = 1 Then
                lblHeader.Text = "Books and Ledgers Report(Grouped) "
            ElseIf Session("RptFlag") = 2 Then
                lblHeader.Text = "Books and Ledgers Report(Grouped) MultiYear"
            End If
            usrctrlLedger.UsrCtrlText = hidLedger.Value
            usrctrlLedger.UsrCtrlValue = hidLedgerID.Value
            usrctrlCustomer.UsrCtrlText = hidCusGroupLedger.Value
            usrctrlCustomer.UsrCtrlValue = hidCusGroupLedgerID.Value


            If Not Page.IsPostBack Then
                'lblTitle.Text = ostrTitle
                sb_ModuleDet()
                sb_Rights()
                tbl_Create()


                cboBranch.SelectedValue = Session("BranchID")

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

                'If (Session("isSupervisor") = False) Then cboBranch.Enabled = False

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
                If Not (Request.QueryString("PropertyGroup")) Is Nothing Then
                    hidCusGroupLedger.Value = Request.QueryString("PropertyGroup")
                    hidCusGroupLedgerID.Value = Request.QueryString("PropertyGroup")
                    usrctrlCustomer.UsrCtrlText = hidCusGroupLedger.Value
                    usrctrlCustomer.UsrCtrlValue = hidCusGroupLedgerID.Value
                    usrctrlCustomer.UsrCtrl_AcceptChanges()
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
            Else

                'Report is re-attached in Page_Init - do not rebuild here (rebuilding reset paging to page 1)
                'If Val(hidButtunStatus.Value) = 0 Then
                '    hidButtunStatus.Value = 0
                '    If lstbox_ledger.Items.Count > 1 Then
                '        sb_LoadReport()
                '    End If
                'End If
                'sb_LoadReport()
                hidButtunStatus.Value = 0
            End If
            'udplCry.Update()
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

            'stringparam = ""
            'ds = dbac.fn_sp_DataSet("RP_FA_00015_LedgerGroups", stringparam)
            'If Not ds Is Nothing Then
            '    dbac.sb_SelectInAssign_SI(cboLedgerGroup, "Name", "FA_LedgerID", ds.Tables(0))
            '    lstBrItem = cboLedgerGroup.Items.FindByValue("-1")
            '    lstBrItem.Text = "All"
            'End If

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
        If Session("DS_BL") Is Nothing Then Exit Sub
        dsBL = Session("DS_BL")
        Dim ReportFileName As String
        Dim bolSuppressOpBal As Boolean = False
        Dim strParamBranch As String
        Dim strParamBook As String
        Dim strParamLedger As String
        'Dim strParamLedgerGroup As String
        'Dim strParamAgainstLedger As String
        Dim strParamVoucherType As String
        Dim strParamTotalsBy As String
        Dim strParamAmount As String
        Dim strParamCusGroup As String
        Dim strParamListLedger As String

        Dim strCompAddress As String = ""
        Dim strPhone1 As String = ""
        Dim strPhone2 As String = ""
        Dim strFax As String = ""
        Dim strTIN As String = ""
        Dim strCST As String = ""
        Dim StrMonth As String = ""

        Try
            strCompAddress = IIf(Session("strCompAddress") Is Nothing, "", Session("strCompAddress"))
            'If Session("RptFlag") = 1 Then
            '    ReportFileName = Server.MapPath(".") & "\BooksAndLedgers_new.rpt"
            'ElseIf Session("RptFlag") = 2 Then
            '    ReportFileName = Server.MapPath(".") & "\BooksAndLedgers_CusGroupMultiYear.rpt"
            'End If


            If chkCombinedLedger.Checked = True Then
                ReportFileName = Server.MapPath(".") & "\BooksAndLedgers_CusGroup.rpt"
            ElseIf Session("RptFlag") = 2 Then
                ReportFileName = Server.MapPath(".") & "\BooksAndLedgers_CusGroupMultiYear.rpt"
            End If



            'If (hidAgainstLedgerID.Value = "" Or hidAgainstLedgerID.Value = "0") And IscboSelected(cboVoucherType) = False And _
            '   txtAmount.Text = "" And IscboSelected(cboAmount) = False Then
            '    bolSuppressOpBal = False
            'End If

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
            If hidLedger.Value <> "" Then
                strParamLedger = hidLedger.Value
            End If

            strParamCusGroup = ""
            If hidCusGroupLedger.Value <> "" Then
                strParamCusGroup = hidCusGroupLedger.Value
            End If

            strParamListLedger = ""
            Dim inti As Integer
            For inti = 0 To lstbox_ledger.Items.Count - 1
                If strParamListLedger = "" Then
                    strParamListLedger = lstbox_ledger.Items.Item(inti).Text
                Else
                    strParamListLedger = strParamListLedger & " " & "," & " " & lstbox_ledger.Items.Item(inti).Text
                End If
            Next

            'strParamLedgerGroup = "All"
            'If cboLedgerGroup.Items.Count > 0 Then
            '    strParamLedgerGroup = cboLedgerGroup.SelectedItem.Text
            'End If

            'strParamAgainstLedger = "All"
            'If hidAgainstLedger.Value > "" Then
            '    strParamAgainstLedger = hidAgainstLedger.Value
            'End If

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
                If Val(cboAmount.SelectedItem.Value) >= 1 And IsNumeric(txtAmount.Text) Then
                    strParamAmount = cboAmount.SelectedItem.Text + txtAmount.Text
                End If
            End If
            If ddlmonth.SelectedValue = "-1" Then
                StrMonth = "All"
            Else
                StrMonth = ddlmonth.SelectedItem.Text
            End If

            Dim strNarration As String = ""

            strNarration = ""
            strNarration = txtNarration.Text

            dsBL = Session("dsBL")
            crReportDocument.SetDataSource(dsBL.Tables("BAndL"))
            crReportDocument.SetParameterValue("CompName", Session("companynm"))
            'Date parameters passed as real Date values (text values fail Crystal's re-validation on paging -> "Enter Values" prompt)
            crReportDocument.SetParameterValue("RepDateTime", CDate(ostrdateTime))
            crReportDocument.SetParameterValue("RepTitle", ostrTitle)
            crReportDocument.SetParameterValue("FromDate", CDate(txtDateFrom.Value))
            crReportDocument.SetParameterValue("ToDate", CDate(txtDateTo.Value))
            crReportDocument.SetParameterValue("Branch", strParamBranch)
            crReportDocument.SetParameterValue("Book", strParamBook)
            crReportDocument.SetParameterValue("Ledger", strParamLedger)
            crReportDocument.SetParameterValue("CustomerGroup", strParamCusGroup)
            crReportDocument.SetParameterValue("ListLedger", strParamListLedger)
            'crReportDocument.SetParameterValue("LedgerGroup", strParamLedgerGroup)
            'crReportDocument.SetParameterValue("AgainstLedger", strParamAgainstLedger)
            crReportDocument.SetParameterValue("VoucherType", strParamVoucherType)
            crReportDocument.SetParameterValue("TotalsBy", strParamTotalsBy)
            crReportDocument.SetParameterValue("Amount", strParamAmount)
            crReportDocument.SetParameterValue("TotalBy", cboTotalsBy.SelectedItem.Value)
            crReportDocument.SetParameterValue("SuppressOpBal", bolSuppressOpBal)
            'crReportDocument.SetParameterValue("OnNewPage", chkOnNewPage.Checked)
            crReportDocument.SetParameterValue("RequiredNarration", chkNarrationRequired.Checked)
            crReportDocument.SetParameterValue("CompAddress", strCompAddress)
            crReportDocument.SetParameterValue("rpFinYear", Session("FinYear"))
            crReportDocument.SetParameterValue("rpReqAsPerDetailsBreakup", chkAsPerDetailsRequired.Checked)
            crReportDocument.SetParameterValue("Narration", strNarration)
            crReportDocument.SetParameterValue("Month", StrMonth)
            crReportDocument.SetParameterValue("chkRefNo", chkRefNo.Checked)
            BooksAndLedgersGrouped.ReportSource = crReportDocument
            BooksAndLedgersGrouped.DataBind()
            BooksAndLedgersGrouped.HyperlinkTarget = "_Blank"
            'Keep this report in Session for paging; close the previous one first
            If Session("BLG_Report") IsNot Nothing AndAlso Not Session("BLG_Report") Is crReportDocument Then
                CType(Session("BLG_Report"), ReportDocument).Close()
                CType(Session("BLG_Report"), ReportDocument).Dispose()
            End If
            Session("BLG_Report") = crReportDocument
            'BooksAndLedgersGrouped.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
            'BooksAndLedgersGrouped.SeparatePages = False
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Private Sub sb_HiddeReport()
        BooksAndLedgersGrouped.Visible = False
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

            'Dim intfromFinYear As Integer = CDate(txtDateFrom.Value).Year
            'Dim inttoFinYear As Integer = CDate(txtDateTo.Value).Year
            Dim intfromFinYear As Integer = CDate(txtDateFrom.Value).Year
            Dim inttoFinYear As Integer = CDate(txtDateTo.Value).Year
            Dim intFromDateMon As Integer = CDate(txtDateFrom.Value).Month
            Dim intTODateMon As Integer = CDate(txtDateTo.Value).Month
            If intFromDateMon <= 3 Then
                intfromFinYear = intfromFinYear - 1
            End If
            If intTODateMon <= 3 Then
                inttoFinYear = inttoFinYear - 1
            End If
            Dim intYearDiff As Integer = inttoFinYear - intfromFinYear

            dsBL = New DSBooksAndLedgers
            dsBL.Clear()

            Dim intIndex As Integer
            For intIndex = 0 To intYearDiff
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
                strparam &= dbac.fn_concat("FinYear", EnumDbtype.DbTypeInteger, intfromFinYear + intIndex, 1)
                strparam &= dbac.fn_concat("FromDate", EnumDbtype.DbTypeDBDate, txtDateFrom.Value, 1)
                strparam &= dbac.fn_concat("ToDate", EnumDbtype.DbTypeDBDate, txtDateTo.Value, 1)

                'If Val(hidLedgerID.Value) > 0 Then
                '    strparam &= dbac.fn_concat("FA_LedgerID", EnumDbtype.DbTypeInteger, hidLedgerID.Value, 1)
                'Else
                strparam &= dbac.fn_concat("FA_LedgerID", EnumDbtype.DbTypeInteger, "", 1)
                'End If

                'If Val(hidAgainstLedgerID.Value) > 0 Then
                '    strparam &= dbac.fn_concat("FA_AgainstLedgerID", EnumDbtype.DbTypeInteger, hidAgainstLedgerID.Value, 1)
                'Else
                strparam &= dbac.fn_concat("FA_AgainstLedgerID", EnumDbtype.DbTypeInteger, "", 1)
                'End If

                'If cboLedgerGroup.Items.Count > 0 Then
                '    If cboLedgerGroup.SelectedItem.Value <> -1 Then
                '        strparam &= dbac.fn_concat("FA_LedgerGroupID", EnumDbtype.DbTypeInteger, cboLedgerGroup.SelectedItem.Value, 1)
                '    Else
                '        strparam &= dbac.fn_concat("FA_LedgerGroupID", EnumDbtype.DbTypeInteger, "", 1)
                '    End If
                'Else
                strparam &= dbac.fn_concat("FA_LedgerGroupID", EnumDbtype.DbTypeInteger, "", 1)
                'End If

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
                ElseIf Session("RptFlag") = 2 Then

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

                End If

                Dim strFA_LedgerIDs As String = ""
                Dim inti As Integer
                For inti = 0 To lstbox_ledger.Items.Count - 1
                    If strFA_LedgerIDs = "" Then
                        strFA_LedgerIDs = lstbox_ledger.Items.Item(inti).Value
                    Else
                        strFA_LedgerIDs = strFA_LedgerIDs & "," & lstbox_ledger.Items.Item(inti).Value
                    End If
                Next


                If strFA_LedgerIDs = "" Then
                    strparam &= dbac.fn_concat("FA_LedgerIDs", EnumDbtype.DbTypeVarChar, "", 1)
                Else
                    strparam &= dbac.fn_concat("FA_LedgerIDs", EnumDbtype.DbTypeVarChar, strFA_LedgerIDs, 1)
                End If

                If Session("RptFlag") = 2 Then
                    strparam &= dbac.fn_concat("IntIndex", EnumDbtype.DbTypeInteger, intIndex, 0)
                End If



                If Session("RptFlag") = 1 Then
                    strSQL = "RP_FA_00014_FABooksAndLedgers"
                ElseIf Session("RptFlag") = 2 Then
                    strSQL = "RP_FA_00014_FABooksAndLedgers_Grouped_MultiYear"
                End If

                dbac.fn_ReportDataSet(strSQL, strparam, dsBL, "BAndL", 500)

                'If ((intfromFinYear + intIndex) = CInt(Session("FinYear"))) Then
                '    Exit For
                'End If
            Next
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
            chkCombinedLedger.Checked = True
            chkSeparateLedger.Checked = False
            'chkCombinedLedger.Checked = True
            chkNarrationRequired.Checked = False
            chkAsPerDetailsRequired.Checked = False
            chkRefNo.Checked = False
            'chkOnNewPage.Checked = False
            Session("dsBL") = ""
            hidCusGroupLedger.Value = ""
            hidCusGroupLedgerID.Value = ""
            usrctrlLedger.UsrCtrlText = ""
            usrctrlLedger.UsrCtrlValue = ""
            usrctrlCustomer.UsrCtrlText = ""
            usrctrlCustomer.UsrCtrlValue = ""
            lstbox_ledger.Items.Clear()
            hidLedger.Value = ""
            hidLedgerID.Value = ""
            usrctrlLedger.UsrCtrl_AcceptChanges()
            usrctrlCustomer.UsrCtrl_AcceptChanges()
            dt_tbl.Clear()

            'usrctrlAgainstLedger.UsrCtrlText = ""
            'usrctrlAgainstLedger.UsrCtrlValue = ""
            'hidAgainstLedger.Value = ""
            'hidAgainstLedgerID.Value = ""
            'usrctrlAgainstLedger.UsrCtrl_AcceptChanges()
            'cboLedgerGroup.SelectedValue = "-1"

            cboBook.SelectedValue = "-1"
            cboVoucherType.SelectedValue = "-1"
            cboTotalsBy.SelectedValue = "1"
            cboAmount.SelectedValue = "-1"
            txtAmount.Text = ""
            txtAmount.Enabled = False
            SetDefaultDate()
            ddlmonth.SelectedValue = -1
            Session("DS_BL") = Nothing
            cboBranch.SelectedValue = "1"
            Session("BLG_Report") = Nothing
            BooksAndLedgersGrouped.ReportSource = Nothing
            BooksAndLedgersGrouped.DataBind()
            'udplFilters.Update()

            txtNarration.Text = ""

            'udplCry.Update()

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            AddressInfo()
            Session("DS_BL") = dsBL
            Call FillDataSet()
            If lstbox_ledger.Items.Count > 1 Then
                sb_LoadReport()
            Else
                'No report built - drop the old one re-attached in Page_Init
                Session("BLG_Report") = Nothing
                BooksAndLedgersGrouped.ReportSource = Nothing
            End If
            BooksAndLedgersGrouped.ShowFirstPage()
            hidLedger.Value = ""
            hidLedgerID.Value = ""
            usrctrlLedger.UsrCtrlText = ""
            usrctrlLedger.UsrCtrlValue = ""
            usrctrlLedger.UsrCtrl_AcceptChanges()
            'udplCtrlBut.Update()
            'udplCry.Update()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Try
            'Report is kept in Session("BLG_Report") for paging - do not dispose it here
            'crReportDocument.Close()
            'crReportDocument.Dispose()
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
        dbac.ModuleId = ModuleRights.ModuleEnumtype.BooksAndLedgersGroupedMultiYearReport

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


    Public Sub btnAdd_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAdd.Click

        Try
            'usrctrlCustomer.UsrCtrlText = ""
            'usrctrlCustomer.UsrCtrlValue = ""
            'usrctrlCustomer.UsrCtrl_AcceptChanges()
            Dim lstFA_Ledgers As New ListItem
            lblErrMsg.Text = ""
            If lstFA_Ledgers.Value = "" And lstbox_ledger.Items.Count = 0 Then
                lstFA_Ledgers = New ListItem(hidLedger.Value, hidLedgerID.Value)
                lstbox_ledger.Items.Add(lstFA_Ledgers)
            Else
                Dim bolcomp As Boolean

                For inti As Integer = 0 To lstbox_ledger.Items.Count - 1
                    If (hidLedger.Value <> lstbox_ledger.Items(inti).Text) Then
                        bolcomp = True
                    Else
                        bolcomp = False
                        If hidLedger.Value <> "" Then
                          
                        End If
                        Exit For
                        End If
                Next
                If bolcomp = True Then
                    lstFA_Ledgers = New ListItem(hidLedger.Value, hidLedgerID.Value)
                    lstbox_ledger.Items.Add(lstFA_Ledgers)
                End If
            End If
            usrctrlLedger.UsrCtrlText = ""
            usrctrlLedger.UsrCtrlValue = ""
            usrctrlLedger.UsrCtrl_AcceptChanges()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Public Sub tbl_Create()
        dt_tbl.Columns.Add(New DataColumn("Name", GetType(String)))
        dt_tbl.Columns.Add(New DataColumn("FA_LedgerID", GetType(Integer)))
        dt_tbl.TableName = "Ledger"
        Session("Ledger") = dt_tbl
    End Sub

    Protected Sub btnRemove_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnRemove.Click
        Try
            lstbox_ledger.Items.Remove(lstbox_ledger.SelectedItem)
            'usrctrlCustomer.UsrCtrlText = ""
            'usrctrlCustomer.UsrCtrlValue = ""
            'usrctrlCustomer.UsrCtrl_AcceptChanges()
            usrctrlLedger.UsrCtrlText = ""
            usrctrlLedger.UsrCtrlValue = ""
            usrctrlLedger.UsrCtrl_AcceptChanges()
            Session("BLG_Report") = Nothing
            BooksAndLedgersGrouped.ReportSource = Nothing
            BooksAndLedgersGrouped.DataBind()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try

    End Sub

    Protected Sub btnAdd_Custom_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAdd_Custom.Click
        Try
            'usrctrlCustomer.UsrCtrlText = ""
            'usrctrlCustomer.UsrCtrlValue = ""
            hidLedger.Value = ""
            hidLedgerID.Value = ""
            usrctrlLedger.UsrCtrlValue = ""
            usrctrlLedger.UsrCtrlText = ""
            usrctrlLedger.UsrCtrl_AcceptChanges()

            Dim str As String
            Dim str1 As String
            Dim dsPropertyGroup As New DataSet
            Dim ArSQL As New ArrayList
            Dim ArData As New ArrayList
            Dim ArTblNM As New ArrayList
            Dim strParam As String = ""
            Dim strReturn As String = ""
            Dim ds As New DataSet
            str = hidCusGroupLedger.Value
            str1 = dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, str, 1)
            If cboBranch.Items.Count > 0 Then
                If cboBranch.SelectedItem.Value <> -1 Then
                    str1 &= dbac.fn_concat("FA_BranchID", EnumDbtype.DbTypeInteger, cboBranch.SelectedItem.Value, 0)
                Else
                    str1 &= dbac.fn_concat("FA_BranchID", EnumDbtype.DbTypeInteger, "", 0)
                End If
            Else
                str1 &= dbac.fn_concat("FA_BranchID", EnumDbtype.DbTypeInteger, "", 0)
            End If
            dsPropertyGroup = dbac.fn_sp_DataSet("SP_10937_S_LedgerGroup", str1)

            lstbox_ledger.DataSource = dsPropertyGroup
            lstbox_ledger.DataTextField = "Name"
            lstbox_ledger.DataValueField = "FA_LedgerID"
            lstbox_ledger.DataBind()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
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
            Session("BLG_Report") = Nothing
            BooksAndLedgersGrouped.ReportSource = Nothing
            BooksAndLedgersGrouped.DataBind()

        Catch ex As Exception

        End Try
    End Sub

End Class