Imports System.IO
Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine
Partial Class RP_ReceivablesBillwiseExecutivesFinance
    Inherits System.Web.UI.Page
    Dim crReportDocument As New ReportDocument()
    Dim ds As New System.Data.DataSet
    Dim DSRecd As New DSReceivablebillwisewithFinanceExecutives
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim alstrSQL As String
    Dim alstrSQLMaster As String
    Dim alstrSQLOther As String
    Dim ostrdateTime As String
    Dim rpDANo As String
    Dim rpDate As String
    Dim rpfinyeardisp As String
    Dim strCurdate As String
    Dim rpCurDate As String
    Dim strasondate As String
    Dim rpfinyear As String
    Dim rpCustName As String
    Dim strfinyear As String
    Dim strparamothers As String
    Dim rptrans As String
    Dim rporderdisp As String
    Dim ds1 As New DataSet
    Dim rporderby As String
    Dim ReportFileNameMain As String
    Dim ReportFileNameMainMaster As String
    Dim ArSQL As New ArrayList
    Dim ArParam As New ArrayList
    Dim ArTblNm As New ArrayList
    Dim strWEFDATE As String
    Dim dsUR As New DataSet
    Dim modRights As New ModuleRights
    'Nathan
    Dim rporderbyDate As String
    Dim rporderbyYear As String
    Dim rporderbyVno As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        ostrdateTime = dbac.fn_LocalDt(Session("offset"))
        strfinyear = Session("Finyear")

        rpfinyeardisp = ""
        hidCurrDt.Value = ostrdateTime

        usrctrlExecutive.UsrCtrlText = hidExecutive.Value
        usrctrlExecutive.UsrCtrlValue = hidExecutiveID.Value

        usrctrlCustomer.UsrCtrlText = hidCustomer.Value
        usrctrlCustomer.UsrCtrlValue = hidCustomerID.Value

        Me.ClientScript.RegisterStartupScript(Me.GetType, "test", "<script language='javascript'>RequestHandlerload();</script>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
        Me.lblErrMsg.Text = ""

        If Not Page.IsPostBack Then
            'sb_ModuleDet()
            'sb_Rights()

            hid_validatereturn.Value = 0
            'txtDateFrom.Value = ostrdateTime
            SetDefaultDate()

            strparam = ""
            ArSQL.Add("RP_00147_S_Receivableaoptions")
            ArParam.Add(strparam)
            ArTblNm.Add("aoptions")
            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            If Not ds Is Nothing Then
                If ds.Tables("aoptions").Rows.Count > 0 Then
                    strWEFDATE = ds.Tables("aoptions").Rows(0)("value")
                    hid_WEFDate.Value = strWEFDATE
                End If
            End If

            Loaddropdown()
            'cboExecutiveBranch.SelectedValue = Session("branchid")
            'strparam = dbac.fn_concat("BranchID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboExecutiveBranch.SelectedValue, 0)
            'ds = dbac.fn_sp_DataSetTblNm("RP_00206_S_ExecutivesByBranch", strparam, "BRExec")
            'If Not ds Is Nothing Then
            '    If ds.Tables("BRExec").Rows.Count = 1 Then
            '        usrctrlExecutive.UsrCtrlText = ds.Tables("BRExec").Rows(0)("Name")
            '        hidExecutive.Value = ds.Tables("BRExec").Rows(0)("Name")
            '        usrctrlExecutive.UsrCtrlValue = ds.Tables("BRExec").Rows(0)("ExecutiveID")
            '        hidExecutiveID.Value = ds.Tables("BRExec").Rows(0)("ExecutiveID")
            '    End If
            'End If

            SetCtrlFocus()
        End If
        If hid_validatereturn.Value = 1 Then
            BeforeFillDS()
            sb_SetParamValues()
            sb_LoadReport()
        End If

        If Request.QueryString("RptFlag") = 1 Then
            Page.Title = "Customer - Receivable Billwise With Finance(Executive)"
            lblHead.Text = "Customer - Receivable Billwise With Finance(Executive)"
        Else
            Page.Title = "Receivable Billwise With Finance Report(Executives)"
            lblHead.Text = "Receivable Billwise With Finance Report(Executives)"
        End If
    End Sub

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Try
            crReportDocument.Close()
            crReportDocument.Dispose()
            Me.ReceivableBillwise = Nothing
            GC.Collect()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            DSRecd.Clear()

            If hid_validatereturn.Value = 1 Then
                DSRecd.Clear()
                BeforeFillDS()
                sb_FillDataSets()
                sb_SetParamValues()
                sb_LoadReport()
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click

        DSRecd.Clear()
        Session("Recd") = DSRecd.Tables("ReceivableBillwise")
        hidExecutive.Value = ""
        hidExecutiveID.Value = ""
        hidCustomer.Value = ""
        hidCustomerID.Value = ""
        hid_validatereturn.Value = 0
        usrctrlExecutive.UsrCtrlText = ""
        usrctrlExecutive.UsrCtrlValue = ""
        usrctrlExecutive.UsrCtrl_AcceptChanges()
        usrctrlCustomer.UsrCtrlText = ""
        usrctrlCustomer.UsrCtrlValue = ""
        usrctrlCustomer.UsrCtrl_AcceptChanges()
        cboBranch.SelectedValue = Session("branchid")
        'cboExecutiveBranch.SelectedValue = "-1"

        cboCustomerOrder.SelectedValue = "1"
        cboExecutiveOrder.SelectedValue = "1"
        'cboBalance.SelectedValue = "1"

        Me.txtDateFrom.Value = ""
        'txtDateFrom.Value = ostrdateTime
        SetDefaultDate()
        'Me.cboOrderBy.SelectedItem.Value = 1
        hidCustomer.Value = ""
        usrctrlCustomer.UsrCtrlText = hidCustomer.Value
        usrctrlCustomer.UsrCtrl_AcceptChanges()
        'BeforeFillDS()
        'sb_FillDataSets()
        'sb_SetParamValues()

        Me.ReceivableBillwise.ReportSource = Nothing
        Me.ReceivableBillwise.DataBind()

        SetCtrlFocus()
    End Sub

    Private Sub BeforeFillDS()
        strasondate = ""
        If IsDate(txtDateFrom.Value) Then
            strasondate = txtDateFrom.Value
        Else
            strasondate = ostrdateTime
        End If
        rpCustName = ""
        If usrctrlCustomer.UsrCtrlText = "" Then
            rpCustName = ""
        Else
            rpCustName = "Customer Name : " & usrctrlCustomer.UsrCtrlText
        End If
    End Sub

    Private Sub sb_FillDataSets()

        Try

            rpCurDate = "As On Date : " & strasondate
            'alstrSQL = "RP_00205_S_ReceivableBillwise"
            alstrSQL = "RP_10530_S_ReceivableBillwisewithFinance_New"
            strparam = ""
            strparam = dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strasondate, 1)
            strparam &= dbac.fn_concat("WEFDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, hid_WEFDate.Value, 1)
            strparam &= dbac.fn_concat("CustID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.hidCustomerID.Value, 1)
            strparam &= dbac.fn_concat("Finyear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strfinyear, 1)
            strparam &= dbac.fn_concat("BranchId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(cboBranch.SelectedValue = "-1", "", cboBranch.SelectedValue), 1)
            strparam &= dbac.fn_concat("ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidExecutiveID.Value, 1)
            'strparam &= dbac.fn_concat("ExecutiveBranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(cboExecutiveBranch.SelectedValue = "-1", "", cboExecutiveBranch.SelectedValue), 1)
            strparam &= dbac.fn_concat("LoginExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("empid"), 0)
            DSRecd.Clear()
            dbac.fn_ReportDataSet(alstrSQL, strparam, DSRecd, "ReceivableBillwise")
            Session("Recd") = DSRecd.Tables("ReceivableBillwise")
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Private Sub sb_LoadReport()
        Try
            If Request.QueryString("RptFlag") = 1 Then
                ReportFileNameMainMaster = Server.MapPath(".") & "\ReceivableBillWiseExecutiveFinanceCustomer.rpt"
            Else
                ReportFileNameMainMaster = Server.MapPath(".") & "\ReceivableBillWiseExecutiveFinance.rpt"
            End If

            Dim StrExec As String = ""
            If usrctrlExecutive.UsrCtrlText <> "" Then
                StrExec = "Executive: " & usrctrlExecutive.UsrCtrlText
            Else
                StrExec = ""
            End If


            crReportDocument.Load(ReportFileNameMainMaster)
            crReportDocument.SetDataSource(Session("Recd"))
            crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("ReportDateTime", ostrdateTime)
            crReportDocument.SetParameterValue("rpCurDate", rpCurDate)
            crReportDocument.SetParameterValue("CustName", rpCustName)
            'crReportDocument.SetParameterValue("rporderdisp", rporderdisp)
            crReportDocument.SetParameterValue("Executive", StrExec)
            'crReportDocument.SetParameterValue("ExecutiveBranch", "Executive Branch: " & cboExecutiveBranch.SelectedItem.Text)
            crReportDocument.SetParameterValue("Branch", "Branch: " & cboBranch.SelectedItem.Text)
            crReportDocument.DataDefinition.FormulaFields("Year").Text = rporderbyYear
            crReportDocument.DataDefinition.FormulaFields("Date").Text = rporderbyDate
            crReportDocument.DataDefinition.FormulaFields("VNo").Text = rporderbyVno


            'crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = rporderby
            'If Me.cboOrderBy.SelectedItem.Value = 3 Then
            '    crReportDocument.DataDefinition.SortFields(0).SortDirection = CrystalDecisions.Shared.SortDirection.DescendingOrder
            'Else
            '    crReportDocument.DataDefinition.SortFields(0).SortDirection = CrystalDecisions.Shared.SortDirection.AscendingOrder
            'End If
            If Request.QueryString("RptFlag") = 1 Then
                If cboExecutiveOrder.SelectedItem.Value = 1 Then
                    crReportDocument.DataDefinition.SortFields(1).SortDirection = CrystalDecisions.Shared.SortDirection.AscendingOrder
                Else
                    crReportDocument.DataDefinition.SortFields(1).SortDirection = CrystalDecisions.Shared.SortDirection.DescendingOrder
                End If

                If cboCustomerOrder.SelectedItem.Value = 1 Then
                    crReportDocument.DataDefinition.SortFields(0).SortDirection = CrystalDecisions.Shared.SortDirection.AscendingOrder
                Else
                    crReportDocument.DataDefinition.SortFields(0).SortDirection = CrystalDecisions.Shared.SortDirection.DescendingOrder
                End If
            Else
                If cboExecutiveOrder.SelectedItem.Value = 1 Then
                    crReportDocument.DataDefinition.SortFields(0).SortDirection = CrystalDecisions.Shared.SortDirection.AscendingOrder
                Else
                    crReportDocument.DataDefinition.SortFields(0).SortDirection = CrystalDecisions.Shared.SortDirection.DescendingOrder
                End If

                If cboCustomerOrder.SelectedItem.Value = 1 Then
                    crReportDocument.DataDefinition.SortFields(1).SortDirection = CrystalDecisions.Shared.SortDirection.AscendingOrder
                Else
                    crReportDocument.DataDefinition.SortFields(1).SortDirection = CrystalDecisions.Shared.SortDirection.DescendingOrder
                End If
            End If



         

            'If cboBalance.SelectedItem.Value = 1 Then
            '    crReportDocument.DataDefinition.SortFields(2).SortDirection = CrystalDecisions.Shared.SortDirection.AscendingOrder
            'Else
            '    crReportDocument.DataDefinition.SortFields(2).SortDirection = CrystalDecisions.Shared.SortDirection.DescendingOrder
            'End If

            Me.ReceivableBillwise.DataBind()
            Me.ReceivableBillwise.ReportSource = crReportDocument
            'ReceivableBillwise.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
            'ReceivableBillwise.SeparatePages = False
            usrctrlCustomer.UsrCtrlText = hidCustomer.Value
            usrctrlCustomer.UsrCtrl_AcceptChanges()

        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub

    Private Sub sb_SetParamValues()

        rpCurDate = "As On Date : " & strasondate

        rporderbyYear = "({ReceivableBillwise.Year})"
        rporderbyDate = "CDate({ReceivableBillwise.Date})"
        rporderbyVno = "({ReceivableBillwise.VNo})"
        'If Me.cboOrderBy.SelectedItem.Value = 1 Then
        '    rporderby = "{ReceivableBillwise.CustomerName}"
        '    rporderdisp = "Order By : Customer "
        'ElseIf Me.cboOrderBy.SelectedItem.Value = 2 Then
        '    rporderby = "{ReceivableBillwise.NetBalance}"
        '    rporderdisp = "Order By : Balance Asc"
        'Else
        '    rporderby = "{ReceivableBillwise.NetBalance}"
        '    rporderdisp = "Order By : Balance Desc"
        'End If
    End Sub

    Private Sub Loaddropdown()
        Try
            'Dim ds As DataSet
            'Dim stringparam = ""

            'ds = dbac.fn_sp_DataSet("USP_50042_S_AllBranch", stringparam)
            'If Not ds Is Nothing Then
            '    dbac.sb_SelectInAssign_SI(cboExecutiveBranch, "Name", "BranchID", ds.Tables(0))
            '    cboExecutiveBranch.Items(0).Text = "All"
            'End If

            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim strparam As String = ""
            strparam = ""
            'strparam = dbac.fn_concat("ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("empid"), 0)
            ArSQL.Add("SP_00050_S_Branches")
            ArTblNm.Add("ExeBranches")
            ArParam.Add(strparam)
            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            Session("DS") = ds
            If ds.Tables("ExeBranches").Rows.Count > 0 Then
                dbac.sb_SelectInAssign_SI(cboBranch, "Name", "BranchID", ds.Tables("ExeBranches"))
                cboBranch.Items(0).Text = "ALL"
                cboBranch.SelectedValue = Session("BranchID")

                If ds.Tables("ExeBranches").Rows.Count = 1 Then
                    cboBranch.Enabled = False
                End If
            End If
            If ds.Tables("ExeBranches").Rows.Count = 1 Then
                cboBranch.Enabled = False
            End If


        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Private Sub SetCtrlFocus()
        Dim SCMR As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
        SCMR.SetFocus(cboBranch)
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
        dbac.ModuleId = ModuleRights.ModuleEnumtype.RPRECEIVABLEBILLWISEWITHFINANCE_EXECUTIVE
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)

        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Dim strparam As String = ""
        modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
        dsUR = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
    End Sub

    Private Sub SetDefaultDate()
        Dim dteTo As Date
        Dim dteFrom As Date
        Dim dtTodayDate As Date

        dteFrom = "1-Apr-" & Session("FinYear")
        dteTo = "31-Mar-" & Session("FinYear") + 1
        dtTodayDate = ostrdateTime

        If dtTodayDate >= dteFrom And dtTodayDate <= dteTo Then
            dteTo = dtTodayDate
        Else
            dteTo = "31-Mar-" & Session("FinYear") + 1
        End If

        txtDateFrom.Value = dteTo.ToString("dd-MMM-yyyy")
    End Sub


End Class