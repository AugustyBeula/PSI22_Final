Imports System.Data.SqlClient
Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Partial Class Reports_RP_JobCompletionReg_MIS
    Inherits System.Web.UI.Page
    Dim crReportDocument As New ReportDocument()
    Dim ds As New System.Data.DataSet
    Dim DSJobComp1 As New DS_Job_Completed11
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim alstrSQL As String
    Dim alstrSQL1 As String
    Dim strsql As String
    Dim ReportFileName As String
    Dim strdatime As String
    Dim strfinyear As String
    Dim DateFrom As String
    Dim DateTo As String
    Dim strCurdate As String
    Dim MechanicName As String
    Dim rpPRDate As String
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        strdatime = dbac.fn_LocalDt(Session("offset"))
        strfinyear = Session("Finyear")

        hidCurrDt.Value = strdatime

        Me.ClientScript.RegisterStartupScript(Me.GetType(), "test", "<script language='javascript'>RequestHandlerload();</script>")
        Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
        Me.btnSearch.Attributes.Add("OnClick", "return fnFromToDateCompare();")
        Me.lblErrMsg.Text = ""
        strdatime = dbac.fn_LocalDt(Session("offset"))

        If Not Page.IsPostBack Then
            sb_ModuleDet()
            sb_Rights()
        End If

        If Not Page.IsPostBack Then
            'sb_SetParamValues()
        Else
            sb_SetParamValues()
            sb_FillDataSets()
            sb_LoadReport()

        End If
    End Sub

    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.WorkAllocationCompletion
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

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Try
            crReportDocument.Close()
            crReportDocument.Dispose()
            Me.CRVJobCompletionReg1 = Nothing
            GC.Collect()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub


    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            Me.sb_SetParamValues()
            sb_FillDataSets()
            sb_LoadReport()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Me.txtDateFrom.Value = ""
        DateFrom = ""
        DateTo = ""
        Me.usrctrlCustomer.UsrCtrlText = ""
        DSJobComp1.Clear()
        Session("JobCompletionReg1").clear()
        Session("Complaints").clear()
        hidMechanic.Value = ""
        usrctrlCustomer.UsrCtrlText = ""
        usrctrlCustomer.UsrCtrl_AcceptChanges()
        CRVJobCompletionReg1.ReportSource = ""
        CRVJobCompletionReg1.DataBind()
    End Sub
    Private Sub sb_FillDataSets()
        Try
            alstrSQL = "RP_10401_S_JobCompletionReg"
            alstrSQL1 = "RP_10405_S_JobCompletionRegComplaints"
            strparam = ""
            strparam &= dbac.fn_concat("MechanicName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, MechanicName, 1)
            strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
            strparam &= dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtDateFrom.Value, 0)
            DSJobComp1.Clear()
            dbac.fn_ReportDataSet(alstrSQL, strparam, DSJobComp1, "DT_JobCompleted11")
            dbac.fn_ReportDataSet(alstrSQL1, strparam, DSJobComp1, "DT_Complaints")
            Session("JobCompletionReg1") = DSJobComp1.Tables("DT_JobCompleted11")
            Session("Complaints") = DSJobComp1.Tables("DT_Complaints")
        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub
    Private Sub sb_SetParamValues()
        If IsDate(Me.txtDateFrom.Value) Then
            rpPRDate = CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy"))
        Else
            rpPRDate = ""
        End If
        If Me.usrctrlCustomer.UsrCtrlText = "" Then
            MechanicName = ""
        Else
            MechanicName = usrctrlCustomer.UsrCtrlText
        End If
    End Sub
    Private Sub sb_LoadReport()
        Try
            ReportFileName = Server.MapPath(".") & "\job_Completion1.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(Session("JobCompletionReg1"))
            crReportDocument.Subreports("Complaints").SetDataSource(Session("Complaints"))
            crReportDocument.SetParameterValue("MechanicName", MechanicName)
            crReportDocument.SetParameterValue("rpPRDate", rpPRDate)

            Me.CRVJobCompletionReg1.DataBind()
            Me.CRVJobCompletionReg1.ReportSource = crReportDocument
            'CRVJobCompletionReg1.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
            'CRVJobCompletionReg1.SeparatePages = False
            usrctrlCustomer.UsrCtrlText = MechanicName
            usrctrlCustomer.UsrCtrl_AcceptChanges()
        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub
End Class
