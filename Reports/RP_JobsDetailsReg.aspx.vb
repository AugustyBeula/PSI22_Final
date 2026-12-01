Imports System.Data.SqlClient
Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine

Partial Class Reports_RP_JobsDetailsReg
    Inherits System.Web.UI.Page
    Dim crReportDocument As New ReportDocument()
    Dim dsJobDetailReg As New DSJobDetailsReg
    Dim dsJobRegSpares As New DSJobDetailsRegSpares
    Dim dsJobRegComplaints As New DSJobDetailsRegComplaints
    'Dim dsJobDetailRegComplaints As New dsJobDetailRegComplaints
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Dim strparam As String
    Dim alstrSQL As String
    Dim alstrSQLMaster As String
    Dim strdatime As String
    Dim strMRDate As String
    Dim strCustomer As String
    Dim strMachine As String
    Dim strVNo As String
    Dim strDate As String
    Dim strDueDate As String
    Dim strAssessor As String
    Dim strJobType As String
    Dim ReportFileNameMain As String
    Dim ReportFileNameMainMaster As String
    Dim rpOrderBy As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If

        strdatime = dbac.fn_LocalDt(Session("offset"))
        hidCurrDt.Value = strdatime

        Me.ClientScript.RegisterStartupScript(Me.GetType(), "test", "<script language='javascript'>RequestHandlerload();</script>")
        Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btndtto',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDueDate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDueDate',ifFormat:'dd-M-y',button:'btnDueDate',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDueDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDueDateTo',ifFormat:'dd-M-y',button:'btnDueDateTo',singleClick:false});</SCRIPT>")

        strdatime = dbac.fn_LocalDt(Session("offset"))
        Me.btnSearch.Attributes.Add("OnClick", "return fnFromToDateCompare();")
        'Me.btnSearch.Attributes.Add("OnClick", "return fnDueDateCompare();")
        Me.lblErrMsg.Text = ""
        If Not Page.IsPostBack Then
            sb_ModuleDet()
            sb_Rights()
            hidCustomer.Value = ""
            hidMachine.Value = ""
            hidAssessor.Value = ""
            'Me.sb_loaddropdown()
            SetDefaultDate()
            Me.sb_SetParamValues()
            sb_FillDataSets()
        End If
        Me.sb_SetParamValues()
        sb_LoadReport()
    End Sub
    Private Sub SetDefaultDate()
        Dim CurFindt As Date
        Dim CurFinDtTo As Date
        CurFindt = "1-Apr-" & Session("FinYear")
        'If Year(CDate(ostrdateTime)) <> Session("FinYear") Then
        CurFinDtTo = "31-Mar-" & Session("FinYear") + 1
        'Else
        'odteTo = ostrdateTime
        'End If

        hidDtFrom.Value = CurFindt.ToString("dd-MMM-yyyy")
        hidDtTo.Value = Date.Now.ToString("dd-MMM-yyyy")
        txtDateFrom.Value = hidDtFrom.Value
        txtDateTo.Value = hidDtTo.Value

    End Sub
    'Govind
#Region "Rights"
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.JobCard
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)

        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Dim strparam As String = ""
        modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
        dsUR = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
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
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
#End Region
    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        dsJobDetailReg.Clear()
        dsJobRegSpares.Clear()
        dsJobRegComplaints.Clear()
        Me.txtDateFrom.Value = ""
        Me.txtDateTo.Value = ""
        Me.txtDueDate.Value = ""
        Me.txtDueDateTo.Value = ""
        Me.txtVNoFrom.Text = ""
        Me.txtVNoTo.Text = ""
        hidMachine.Value = ""
        hidCustomer.Value = ""
        hidAssessor.Value = ""
        usrctrlCustomer.UsrCtrlText = ""
        usrctrlCustomer.UsrCtrl_AcceptChanges()
        usrctrlMachine.UsrCtrlText = ""
        usrctrlMachine.UsrCtrl_AcceptChanges()
        usrctrlAssessor.UsrCtrlText = ""
        usrctrlAssessor.UsrCtrl_AcceptChanges()
        cboJobType.SelectedValue = "-1"
        cboOrderBy.SelectedValue = "0"
        chkReportType.Checked = False
        SetDefaultDate()
        Me.sb_SetParamValues()
        sb_FillDataSets()
        sb_LoadReport()
    End Sub
    Private Sub sb_LoadReport()
        Try
            'dbac.fn_ReportDataSet(alstrSQLMaster, strparam, DsPRRegMaster, "RP_00034_S_PurchaseReceiptRegMaster")

            'Selva-25-Nov-2011
            '' ''If Not Session("dsJobDetailReg") Is Nothing Then
            '' ''    dsJobDetailReg = CType(Session("dsJobDetailReg"), DataSet)
            '' ''End If
            '' ''If Not Session("dsJobRegSpares") Is Nothing Then
            '' ''    dsJobRegSpares = CType(Session("dsJobRegSpares"), DataSet)
            '' ''End If
            '' ''If Not Session("dsJobRegComplaints") Is Nothing Then
            '' ''    dsJobRegComplaints = CType(Session("dsJobRegComplaints"), DataSet)
            '' ''End If

            
            If Me.chkReportType.Checked Then
                
                ReportFileNameMain = Server.MapPath(".") & "\JobDetailsReg.rpt"
                crReportDocument = New ReportDocument
                crReportDocument.Load(ReportFileNameMain)
                crReportDocument.SetDataSource(Session("dsJobDetailReg"))
                crReportDocument.Subreports("JobSpares").SetDataSource(Session("dsJobRegSpares"))
                crReportDocument.Subreports("JobComplaints").SetDataSource(Session("dsJobRegComplaints"))

                If cboOrderBy.SelectedIndex = 0 Then
                    crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = "{JobDetailsReg.JobNo}"
                ElseIf cboOrderBy.SelectedIndex = 1 Then
                    crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = "{JobDetailsReg.Date}"
                Else
                    crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = "{JobDetailsReg.Customer}"
                End If
                crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                crReportDocument.SetParameterValue("ReportDateTime", strdatime)
                crReportDocument.SetParameterValue("rpCustomer", strCustomer)
                crReportDocument.SetParameterValue("rpMachine", strMachine)
                crReportDocument.SetParameterValue("rpVNo", strVNo)
                crReportDocument.SetParameterValue("rpDate", strDate)
                crReportDocument.SetParameterValue("rpAssessor", strAssessor)
                crReportDocument.SetParameterValue("rpJobType", strJobType)
                crReportDocument.SetParameterValue("rpDueDate", strDueDate)
                crReportDocument.SetParameterValue("rpOrderBy", rpOrderBy)

                CRVJobDetailsReg.ReportSource = crReportDocument
                CRVJobDetailsReg.DataBind()
                'CRVJobDetailsReg.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                'CRVJobDetailsReg.SeparatePages = False
            Else
                ReportFileNameMainMaster = Server.MapPath(".") & "\JobDetailsRegMaster.rpt"
                crReportDocument = New ReportDocument
                crReportDocument.Load(ReportFileNameMainMaster)
                crReportDocument.SetDataSource(Session("dsJobDetailReg"))
                If cboOrderBy.SelectedIndex = 0 Then
                    crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = "{JobDetailsReg.JobNo}"
                ElseIf cboOrderBy.SelectedIndex = 1 Then
                    crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = "{JobDetailsReg.Date}"
                Else
                    crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = "{JobDetailsReg.Customer}"
                End If
                crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                crReportDocument.SetParameterValue("ReportDateTime", strdatime)
                crReportDocument.SetParameterValue("rpCustomer", strCustomer)
                crReportDocument.SetParameterValue("rpMachine", strMachine)
                crReportDocument.SetParameterValue("rpVNo", strVNo)
                crReportDocument.SetParameterValue("rpDate", strDate)
                crReportDocument.SetParameterValue("rpAssessor", strAssessor)
                crReportDocument.SetParameterValue("rpJobType", strJobType)
                crReportDocument.SetParameterValue("rpDueDate", strDueDate)
                crReportDocument.SetParameterValue("rpOrderBy", rpOrderBy)

                CRVJobDetailsReg.ReportSource = crReportDocument
                CRVJobDetailsReg.DataBind()
                'CRVJobDetailsReg.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                'CRVJobDetailsReg.SeparatePages = False
            End If
            usrctrlCustomer.UsrCtrlText = hidCustomer.Value
            usrctrlCustomer.UsrCtrl_AcceptChanges()
            usrctrlMachine.UsrCtrlText = hidMachine.Value
            usrctrlMachine.UsrCtrl_AcceptChanges()
            usrctrlAssessor.UsrCtrlText = hidAssessor.Value
            usrctrlAssessor.UsrCtrl_AcceptChanges()
        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub
    Private Sub sb_FillDataSets()
        alstrSQL = "RP_00092_S_JobDetailsReg"
        'Session("companynm") = "MEHALA SALES CORPORATION"
        strparam = ""


        strparam &= dbac.fn_concat("Customer", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, hidCustomer.Value, 1)
        'If (cboMachine.SelectedValue = -1) Then
        '    strparam &= dbac.fn_concat("Machine", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
        'Else
        '    strparam &= dbac.fn_concat("Machine", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.cboMachine.SelectedItem.Text, 1)
        'End If
        strparam &= dbac.fn_concat("Machine", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, hidMachine.Value, 1)
        strparam &= dbac.fn_concat("VNoFrom", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtVNoFrom.Text, 1)
        strparam &= dbac.fn_concat("VNoTo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtVNoTo.Text, 1)
        If IsDate(strMRDate) Then
            strparam &= dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CStr(Format(CDate(strMRDate), "dd-MMM-yyyy")), 1)
        Else
            strparam &= dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
        End If
        If IsDate(txtDateTo.Value) Then
            strparam &= dbac.fn_concat("DateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CStr(Format(CDate(txtDateTo.Value), "dd-MMM-yyyy")), 1)
        Else
            strparam &= dbac.fn_concat("DateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
        End If

        If IsDate(Me.txtDueDate.Value) Then
            strparam &= dbac.fn_concat("DueDateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CStr(Format(CDate(txtDueDate.Value), "dd-MMM-yyyy")), 1)
        Else
            strparam &= dbac.fn_concat("DueDateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
        End If
        If IsDate(txtDueDateTo.Value) Then
            strparam &= dbac.fn_concat("DueDateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CStr(Format(CDate(txtDueDateTo.Value), "dd-MMM-yyyy")), 1)
        Else
            strparam &= dbac.fn_concat("DueDateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
        End If

        'If (cboAssessor.SelectedValue = -1) Then
        '    strparam &= dbac.fn_concat("Assessor", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
        'Else
        '    strparam &= dbac.fn_concat("Assessor", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.cboAssessor.SelectedItem.Text, 1)
        'End If
        strparam &= dbac.fn_concat("Assessor", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, hidAssessor.Value, 1)

        If cboJobType.SelectedIndex = -1 Then
            strparam &= dbac.fn_concat("JobType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        Else
            strparam &= dbac.fn_concat("JobType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(cboJobType.SelectedValue = "-1", DBNull.Value.ToString(), cboJobType.SelectedValue), 1)
        End If
        strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 0)

        dsJobDetailReg.Clear()
        dsJobRegSpares.Clear()
        dsJobRegComplaints.Clear()
        dbac.fn_ReportDataSet(alstrSQL, strparam, dsJobDetailReg, "JobDetailsReg")

        ''Selva-26-Nov-2011
        Dim strJobID As String = ""
        If Not dsJobDetailReg Is Nothing Then
            If dsJobDetailReg.Tables.Count > 0 Then
                If dsJobDetailReg.Tables("JobDetailsReg").Rows.Count > 0 Then
                    For introw As Integer = 0 To dsJobDetailReg.Tables("JobDetailsReg").Rows.Count - 1
                        If strJobID = "" Then
                            strJobID = dsJobDetailReg.Tables("JobDetailsReg").Rows(introw)("JobID")
                        Else
                            strJobID &= "," & dsJobDetailReg.Tables("JobDetailsReg").Rows(introw)("JobID")
                        End If
                    Next
                End If
            End If
        End If

        strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1) 'Selva-26-nov-2011
        strparam &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strJobID, 0)
        dbac.fn_ReportDataSet("RP_00093_S_JobDetailsRegSpares", strparam, dsJobRegSpares, "JobDetailsRegSpares")

        strparam = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strJobID, 0)
        dbac.fn_ReportDataSet("RP_00094_S_JobDetailsRegComplaints", strparam, dsJobRegComplaints, "JobDetailsRegComplaints")
        ''Selva-26-Nov-2011
        Session("dsJobDetailReg") = Me.dsJobDetailReg
        Session("dsJobRegSpares") = Me.dsJobRegSpares
        Session("dsJobRegComplaints") = Me.dsJobRegComplaints
    End Sub
    Private Sub sb_SetParamValues()

        If IsDate(Me.txtDateFrom.Value) And IsDate(Me.txtDateTo.Value) Then
            strDate = "Job Date: " & CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")) & " to " & CStr(Format(CDate(txtDateTo.Value), "dd-MMM-yyyy"))
        ElseIf IsDate(txtDateFrom.Value) Then
            strDate = "Job Date From:" & CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")) & ", " & WeekdayName(CDate(txtDateFrom.Value).DayOfWeek + 1)
        ElseIf IsDate(txtDateTo.Value) Then
            strDate = "Job Date upto: " & CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy"))
        Else
            strDate = ""
        End If

        If IsDate(Me.txtDueDate.Value) And IsDate(Me.txtDueDateTo.Value) Then
            strDueDate = "Due Date: " & CStr(Format(CDate(txtDueDate.Value), "dd-MMM-yyyy")) & " to " & CStr(Format(CDate(txtDueDateTo.Value), "dd-MMM-yyyy"))
        ElseIf IsDate(txtDueDate.Value) Then
            strDueDate = "Due Date From:" & CStr(Format(CDate(txtDueDate.Value), "dd-MMM-yyyy")) & ", " & WeekdayName(CDate(txtDueDate.Value).DayOfWeek + 1)
        ElseIf IsDate(Me.txtDueDateTo.Value) Then
            strDueDate = "Due Date upto: " & CStr(Format(CDate(txtDueDateTo.Value), "dd-MMM-yyyy"))
        Else
            strDueDate = ""
        End If

        If IsNumeric(Me.txtVNoFrom.Text) And IsNumeric(Me.txtVNoTo.Text) Then
            strVNo = "V No: " & Me.txtVNoFrom.Text & " to " & Me.txtVNoTo.Text
        ElseIf IsNumeric(Me.txtVNoFrom.Text) Then
            strVNo = "V No: From " & Me.txtVNoFrom.Text
        ElseIf IsNumeric(Me.txtVNoTo.Text) Then
            strVNo = "V No: upto " & Me.txtVNoTo.Text
        Else
            strVNo = ""
        End If

        If Me.hidCustomer.Value.Trim.Length > 0 Then
            strCustomer = "Customer: " & hidCustomer.Value.Trim & "*"
        Else
            strCustomer = ""
        End If

        If Me.hidMachine.Value.Trim.Length > 0 Then
            strMachine = "Machine: " & hidMachine.Value
        Else
            strMachine = ""
        End If
        'strMachine = "Machine: " & hidMachine.Value

        If Me.hidAssessor.Value.Trim.Length > 0 Then
            strAssessor = "Assessor: " & hidAssessor.Value
        Else
            strAssessor = ""
        End If
        'strAssessor = "Assessor: " & hidAssessor.Value

        If cboJobType.SelectedValue <> -1 Then
            strJobType = "Job type: " & cboJobType.SelectedItem.Text
        Else
            strJobType = ""
        End If
        If IsDate(Me.txtDateFrom.Value) Then
            strMRDate = Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")
        Else
            strDate = ""
            strMRDate = ""
        End If
        If Me.cboOrderBy.SelectedIndex < 0 Then
            rpOrderBy = ""
        Else
            rpOrderBy = "  Order By: " & Me.cboOrderBy.SelectedItem.Text & "*"
        End If
    End Sub
    'Private Sub sb_loaddropdown()
    '    Try
    '        Dim dsMachines As DataSet
    '        Dim dsAssessor As DataSet

    '        Dim stringparam = ""
    '        dsMachines = dbac.fn_sp_DataSet("RP_00090_S_Machines", stringparam)
    '        dsAssessor = dbac.fn_sp_DataSet("RP_00091_S_Assessor", stringparam)
    '        If Not dsMachines Is Nothing Then
    '            dbac.sb_SelectInAssign(cboMachine, "Name", "MachineID", dsMachines.Tables(0))
    '            dbac.sb_SelectInList(cboMachine, -1)
    '        End If
    '        If Not dsAssessor Is Nothing Then
    '            dbac.sb_SelectInAssign(cboAssessor, "Name", "ExecutiveID", dsAssessor.Tables(0))
    '            dbac.sb_SelectInList(cboAssessor, -1)
    '        End If

    '    Catch ex As Exception
    '        lblErrMsg.Text = ex.Message
    '    End Try
    'End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            sb_SetParamValues()
            sb_FillDataSets()
            sb_LoadReport()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Me.crReportDocument.Close()
        Me.crReportDocument.Dispose()
        GC.Collect()
        'Me.CRVJobDetailsReg.Dispose()
    End Sub

End Class
