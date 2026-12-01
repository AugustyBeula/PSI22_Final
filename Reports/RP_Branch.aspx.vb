Imports System.Data.SqlClient
Partial Class Reports_RP_Branch
    Inherits System.Web.UI.Page
    Dim Dsbr As New DSBranch
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim dsUR As New Data.DataSet
    Dim strparam As String
    Dim strSQL As String
    Dim strdatime As String
    Dim Active As String
    Dim BrName As String
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()
    Private Sub sb_LoadReport()
        Try
            strSQL = "RP_00003_s_Branch"
            strparam = dbac.fn_concat("compname", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Session("companynm"), 1)
            strparam &= dbac.fn_concat("repdatetime", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strdatime, 1)
            strparam &= dbac.fn_concat("BranchName", CType(DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, String), txtBranchName.Text.Trim, 1)

            If (cboStatus.SelectedItem.Value = -1) Then
                strparam &= dbac.fn_concat("IsActive", CType(DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, String), "", 0)
            Else
                strparam &= dbac.fn_concat("IsActive", CType(DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, String), cboStatus.SelectedItem.Value, 0)
            End If

            Dim ds As New System.Data.DataSet
            Dim ReportFileName As String

            dbac.fn_ReportDataSet(strSQL, strparam, Dsbr, "mBranches")
            ReportFileName = Server.MapPath(".") & "\BranchReport.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(Dsbr)
            crReportDocument.SetParameterValue("Status", Active)
            crReportDocument.SetParameterValue("BrName", BrName)
            BranchReportViewer.DataBind()
            BranchReportViewer.ReportSource = crReportDocument
            'BranchReportViewer.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
            'BranchReportViewer.SeparatePages = False
           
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

                dbac.sb_SelectInList(cboStatus, 1)
                btnClear_Click(sender, e)
                sb_SetParamValue()
            Else
                sb_SetParamValue()
                sb_LoadReport()
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    'Govind
#Region "Rights"
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.BRANCH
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
        Try
            Dsbr.Clear()
            txtBranchName.Text = ""
            dbac.sb_SelectInList(cboStatus, 1)
            sb_SetParamValue()
            sb_LoadReport()
            lblerrmsg.Text = ""
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            Dsbr.Clear()
            sb_SetParamValue()
            sb_LoadReport()
            lblerrmsg.Text = ""
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub cboStatus_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboStatus.SelectedIndexChanged
        Try
            Dsbr.Clear()
            sb_SetParamValue()
            sb_LoadReport()
            lblerrmsg.Text = ""
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Try
            crReportDocument.Close()
            crReportDocument.Dispose()
            GC.Collect()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub BranchReportViewer_ViewZoom(ByVal source As Object, ByVal e As CrystalDecisions.Web.ZoomEventArgs) Handles BranchReportViewer.ViewZoom
        Me.BranchReportViewer.PageZoomFactor = e.NewZoomFactor
        sb_SetParamValue()
        'Reload the report
        sb_LoadReport()
    End Sub
    Sub sb_SetParamValue()
        If Me.txtBranchName.Text = "" Then
            BrName = "All"
        Else
            BrName = txtBranchName.Text
        End If

        If Me.cboStatus.SelectedItem.Value = -1 Then

            Active = "All"
        Else
            Active = cboStatus.SelectedItem.Text
        End If
    End Sub

End Class
