Imports System.Data.SqlClient
Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine
Partial Class Reports_RP_JobCompletionReg
    Inherits System.Web.UI.Page
    Dim crReportDocument As New ReportDocument()
    Dim ds As New System.Data.DataSet
    Dim DSJobComp As New DSJobCompletion
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Dim strparam As String
    Dim alstrSQL As String
    Dim strsql As String
    Dim ReportFileName As String
    Dim strdatime As String
    Dim strfinyear As String
    Dim strFromDate As String
    Dim strToDate As String
    Dim strCurdate As String
    Dim strStatus As String
    Dim strJobNo As String
    Dim strCustName As String

   
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        strdatime = dbac.fn_LocalDt(Session("offset"))
        strfinyear = Session("Finyear")

        hidCurrDt.Value = strdatime

        Me.ClientScript.RegisterStartupScript(Me.GetType(), "test", "<script language='javascript'>RequestHandlerload();</script>")
        Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btndtto',singleClick:false});</SCRIPT>")
        Me.btnSearch.Attributes.Add("OnClick", "return fnFromToDateCompare();")
        Me.lblErrMsg.Text = ""
        strdatime = dbac.fn_LocalDt(Session("offset"))
        If Not Page.IsPostBack Then
            txtDateFrom.Value = "1-Apr-" & Session("FinYear")
            txtDateTo.Value = strdatime
        End If
        If Not Page.IsPostBack Then
            sb_ModuleDet()
            sb_Rights()
            sb_SetParamValues()
        Else
            Me.sb_SetParamValues()
            sb_FillDataSets()
            sb_LoadReport()
        End If
    End Sub
    'Govind
#Region "Rights"
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.JOBCOMPLETION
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
    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Try
            crReportDocument.Close()
            crReportDocument.Dispose()
            Me.CRVJobCompletionReg = Nothing
            GC.Collect()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub


    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            DSJobComp.Clear()

            Me.sb_SetParamValues()
            sb_FillDataSets()
            sb_LoadReport()

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Me.txtDateFrom.Value = ""
        Me.txtDateTo.Value = ""
        strFromDate = ""
        strToDate = ""
        Me.usrctrlCustomer.UsrCtrlText = ""
        txtDateFrom.Value = "1-Apr-" & Session("FinYear")
        txtDateTo.Value = strdatime
        txtJNo.Text = ""
        cboStatus.SelectedIndex = 0
        DSJobComp.Clear()
        Session("JobCompletionReg") = Nothing
        hidCustomer.Value = ""
        usrctrlCustomer.UsrCtrlText = hidCustomer.Value
        usrctrlCustomer.UsrCtrl_AcceptChanges()
        Me.sb_SetParamValues()
        sb_FillDataSets()
        sb_LoadReport()
    End Sub
    Private Sub sb_FillDataSets()

        Try
            Dim alstroffno As Array
            Dim strJNo As String
            Dim strfinyear As String
            Dim stroffno As String
            strOffNo = ""
            strJNo = ""
            strfinyear = ""

            stroffno = Me.txtJNo.Text
            If strOffNo <> "" Then
                If InStr(strOffNo, "/") Then
                    alstroffno = Split(strOffNo, "/")
                    strJNo = alstroffno(0)
                    strfinyear = alstroffno(1)
                Else

                    strJNo = Me.txtJNo.Text
                    strfinyear = Session("finyear")
                End If


            Else
                strJNo = ""
                strfinyear = ""

            End If
            alstrSQL = "RP_00141_S_JobCompletionReg"

            strparam = ""
            strparam &= dbac.fn_concat("Customer", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidCustomer.Value, 1)
            strparam &= dbac.fn_concat("JNo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strJNo, 1)
            strparam &= dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CDate(txtDateFrom.Value), 1)
            strparam &= dbac.fn_concat("DateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CDate(txtDateTo.Value), 1)
            If cboStatus.SelectedItem.Value = -1 Then
                strparam &= dbac.fn_concat("JobStatus", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            Else
                strparam &= dbac.fn_concat("JobStatus", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.cboStatus.SelectedItem.Value, 1)
            End If

            strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
            strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strfinyear, 0)
            DSJobComp.Clear()
            dbac.fn_ReportDataSet(alstrSQL, strparam, DSJobComp, "JobCompletionReg")
            Session("JobCompletionReg") = DSJobComp.Tables("JobCompletionReg")


        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub
    Private Sub sb_SetParamValues()
        strFromDate = txtDateFrom.Value
        strToDate = txtDateTo.Value
        If Me.usrctrlCustomer.UsrCtrlText = "" Then
            strCustName = "All"
        Else
            strCustName = usrctrlCustomer.UsrCtrlText
        End If
        If txtJNo.Text = "" Then
            strJobNo = "All"
        Else
            strJobNo = txtJNo.Text
        End If

        If cboStatus.SelectedItem.Value = -1 Then
            strStatus = "All"
        Else
            strStatus = cboStatus.SelectedItem.Text
        End If

    End Sub
    Private Sub sb_LoadReport()
        Try

            ReportFileName = Server.MapPath(".") & "\JobCompletionReg.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(Session("JobCompletionReg"))

            crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("ReportDateTime", strdatime)
            crReportDocument.SetParameterValue("CustName", strCustName)
            crReportDocument.SetParameterValue("Status", strStatus)
            crReportDocument.SetParameterValue("Jno", strJobNo)
            crReportDocument.SetParameterValue("DateFrom", strFromDate)
            crReportDocument.SetParameterValue("DateTo", strToDate)
            Me.CRVJobCompletionReg.DataBind()
            Me.CRVJobCompletionReg.ReportSource = crReportDocument
            'CRVJobCompletionReg.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
            'CRVJobCompletionReg.SeparatePages = False
            usrctrlCustomer.UsrCtrlText = hidCustomer.Value
            usrctrlCustomer.UsrCtrl_AcceptChanges()
        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub

End Class
