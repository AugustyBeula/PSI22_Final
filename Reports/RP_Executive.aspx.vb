Imports System.Data.SqlClient
Imports System.Data
Partial Class Reports_RP_Executive
    Inherits System.Web.UI.Page
    Dim Dsexe As New DSExecutive
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Dim strparam As String
    Dim strSQL As String
    Dim strdatime As String
    Dim strExecName As String
    Dim strActive As String
    Dim strDeptName As String
    Dim strBranch As String
    Dim strType As String
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()
    Private Sub sb_LoadReport()
        Try
            strSQL = "RP_00007_s_Executive"
            strparam = dbac.fn_concat("compname", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Session("companynm"), 1)
            strparam &= dbac.fn_concat("repdatetime", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strdatime, 1)
            strparam &= dbac.fn_concat("ExecutiveName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtExecutiveName.Text.Trim, 1)
            If (cboDepartment.SelectedIndex = -1) Then
                strparam &= dbac.fn_concat("Department", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            Else
                If cboDepartment.SelectedIndex = 0 Then
                    strparam &= dbac.fn_concat("Department", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                Else
                    strparam &= dbac.fn_concat("Department", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, cboDepartment.SelectedItem.Value, 1)
                End If
            End If

            If (cboBranch.SelectedIndex = -1) Then
                strparam &= dbac.fn_concat("Branch", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            Else
                If cboBranch.SelectedIndex = 0 Then
                    strparam &= dbac.fn_concat("Branch", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                Else
                    strparam &= dbac.fn_concat("Branch", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, cboBranch.SelectedItem.Value, 1)
                End If

            End If

            If (cboType.SelectedItem.Value = -1) Then
                strparam &= dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 3, 1)
            ElseIf (cboType.SelectedItem.Value = 0) Then
                strparam &= dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 2, 1)
            Else
                strparam &= dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 1)
            End If

            If (cboStatus.SelectedItem.Value = -1) Then
                strparam &= dbac.fn_concat("IsActive", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 0)
            Else
                strparam &= dbac.fn_concat("IsActive", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, cboStatus.SelectedItem.Value, 0)
            End If
            Dim ds As New System.Data.DataSet
            Dim ReportFileName As String
            Dsexe.Clear()
            dbac.fn_ReportDataSet(strSQL, strparam, Dsexe, "mExecutives")

            ReportFileName = Server.MapPath(".") & "\Executive.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(Dsexe)
            crReportDocument.SetParameterValue("ExecutiveName", strExecName)
            crReportDocument.SetParameterValue("DeptName", strDeptName)
            crReportDocument.SetParameterValue("Branch", strBranch)
            crReportDocument.SetParameterValue("Type", strType)
            crReportDocument.SetParameterValue("Status", strActive)
            ExecutiveReportViewer.DataBind()
            ExecutiveReportViewer.ReportSource = crReportDocument
            'ExecutiveReportViewer.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
            'ExecutiveReportViewer.SeparatePages = False
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub loaddropdown()
        Try
            Dim ds As New DataSet
            Dim stringparam = ""
            ds = dbac.fn_sp_DataSet("SP_00008_s_Executive", stringparam)
            If Not ds Is Nothing Then
                dbac.sb_SelectInAssign(cboDepartment, "Name", "DepartmentID", ds.Tables(0))
                dbac.sb_SelectInList(cboDepartment, 0)
                dbac.sb_SelectInAssign(cboBranch, "Name", "BranchID", ds.Tables(1))
                dbac.sb_SelectInList(cboBranch, 0)
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            strdatime = dbac.fn_LocalDt(Session("offset"))
            If Not Page.IsPostBack Then
                sb_ModuleDet()
                sb_Rights()

                loaddropdown()
                dbac.sb_SelectInList(cboStatus, 1)
                dbac.sb_SelectInList(cboBranch, 0)
                dbac.sb_SelectInList(cboDepartment, 0)
                dbac.sb_SelectInList(cboType, -1)
                btnClear_Click(sender, e)
                sb_SetParameterValue()
            End If
            sb_SetParameterValue()
            sb_LoadReport()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    'Govind
#Region "Rights"
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.EXECUTIVE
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
    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            Dsexe.Clear()
            sb_SetParameterValue()
            sb_LoadReport()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Try
            Dsexe.Clear()
            txtExecutiveName.Text = ""
            dbac.sb_SelectInList(cboStatus, 1)
            dbac.sb_SelectInList(cboBranch, 0)
            dbac.sb_SelectInList(cboDepartment, 0)
            dbac.sb_SelectInList(cboType, -1)
            sb_SetParameterValue()

            sb_LoadReport()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub sb_SetParameterValue()
        If Me.cboBranch.SelectedItem.Value = -1 Then
            strBranch = "All"
        Else
            strBranch = cboBranch.SelectedItem.Text
        End If

        If Me.cboStatus.SelectedItem.Value = -1 Then

            strActive = "All"
        Else
            strActive = cboStatus.SelectedItem.Text
        End If
        If Me.txtExecutiveName.Text = "" Then
            strExecName = "All"
        Else
            strExecName = Me.txtExecutiveName.Text
        End If
        If Me.cboDepartment.SelectedItem.Value = -1 Then
            strDeptName = "All"
        Else
            strDeptName = cboDepartment.SelectedItem.Text
        End If
        If Me.cboType.SelectedItem.Value = -1 Then
            strType = "All"
        Else
            strType = Me.cboType.SelectedItem.Text
        End If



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
End Class
