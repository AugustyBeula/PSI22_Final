Imports System.Data.SqlClient
Imports System.Data
Partial Class Reports_RP_MachineModel
    Inherits System.Web.UI.Page
    Dim Dsmm As New DSMachineModel
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Dim strparam As String
    Dim strSQL As String
    Dim strdatime As String
    Dim MachineModel As String = ""
    Dim machinegroup As String = ""
    Dim status As String = ""
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()

    Private Sub sb_LoadReport()
        Try
            strSQL = "RP_00002_s_MachineModel"
            strparam = dbac.fn_concat("compname", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Session("companynm"), 1)
            strparam &= dbac.fn_concat("repdatetime", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strdatime, 1)
            If (cboMachineGroup.SelectedIndex = -1 Or cboMachineGroup.SelectedIndex = 0) Then
                strparam &= dbac.fn_concat("MachineGroupID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            Else
                strparam &= dbac.fn_concat("MachineGroupID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboMachineGroup.SelectedItem.Value, 1)

            End If

            strparam &= dbac.fn_concat("MachineName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtMachineModel.Text.Trim, 1)
            If (cboStatus.SelectedItem.Value = -1) Then
                strparam &= dbac.fn_concat("IsActive", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 0)
            Else
                strparam &= dbac.fn_concat("IsActive", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, cboStatus.SelectedItem.Value, 0)
            End If
            Dim ds As New System.Data.DataSet
            Dim ReportFileName As String

            dbac.fn_ReportDataSet(strSQL, strparam, Dsmm, "mMachines")

            ReportFileName = Server.MapPath(".") & "\MachineModel.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(Dsmm)
            crReportDocument.SetParameterValue("MachineModel", MachineModel)
            crReportDocument.SetParameterValue("MachineGroup", machinegroup)
            crReportDocument.SetParameterValue("Status", status)
            MachineModelViewer.DataBind()
            MachineModelViewer.ReportSource = crReportDocument
            'MachineModelViewer.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
            'MachineModelViewer.SeparatePages = False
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
                loaddrpdown()
                sb_SetParamValues()
            End If
            sb_SetParamValues()
            sb_LoadReport()

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    'Govind
#Region "Rights"
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.MACHINEMODEL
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
    Public Sub loaddrpdown()

        Try
            dbac = New DBAccess.DBAccess()
            Dim ds As DataSet = New DataSet()
            Dim strSQL As ArrayList = New ArrayList()
            strSQL.Add("SP_00032_s_MachineGroup")
            Dim strparam As String
            strparam &= dbac.fn_concat("MachineGroupID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)
            ds = dbac.fn_sp_DataSet("SP_00032_s_MachineGroup", strparam)
            If Not ds Is Nothing Then

                dbac.sb_SelectInAssign(cboMachineGroup, "Name", "MachineGroupID", ds.Tables(0))
                dbac.sb_SelectInList(cboMachineGroup, 0)
            End If
            dbac.sb_SelectInList(cboMachineGroup, 0)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Try
            txtMachineModel.Text = ""

            cboMachineGroup.SelectedIndex = 0
            dbac.sb_SelectInList(cboMachineGroup, 0)
            dbac.sb_SelectInList(cboStatus, 1)
            sb_SetParamValues()
            sb_LoadReport()


        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            Dsmm.Clear()
            sb_SetParamValues()
            sb_LoadReport()

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub cboStatus_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboStatus.SelectedIndexChanged
        Try
            Dsmm.Clear()
            sb_SetParamValues()
            sb_LoadReport()

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub cboMachineGroup_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboMachineGroup.SelectedIndexChanged
        Try
            Dsmm.Clear()
            sb_SetParamValues()
            sb_LoadReport()

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub sb_SetParamValues()
        If Me.cboMachineGroup.SelectedItem.Value = -1 Then
            machinegroup = "All"
        Else
            machinegroup = Me.cboMachineGroup.SelectedItem.Text
        End If

        If txtMachineModel.Text = "" Then
            MachineModel = "All"
        Else
            MachineModel = txtMachineModel.Text
        End If
        If Me.cboStatus.SelectedItem.Value = -1 Then
            status = "All"
        Else
            status = cboStatus.SelectedItem.Text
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
