Imports System.Data.SqlClient
Partial Class Reports_RP_Bank
    Inherits System.Web.UI.Page
    Dim Dsb As New DSBank
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim dsUR As New Data.DataSet
    Dim strparam As String
    Dim strSQL As String
    Dim strdatime As String
    Dim strActive As String
    Dim strBankName As String
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()
    Private Sub sb_LoadReport()
        Try
            strSQL = "RP_00015_s_Bank"

            strparam = dbac.fn_concat("compname", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Session("companynm"), 1)
            strparam &= dbac.fn_concat("repdatetime", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strdatime, 1)
            strparam &= dbac.fn_concat("BankName", CType(DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, String), txtBankname.Text.Trim, 1)
            If (cboStatus.SelectedItem.Value = -1) Then
                strparam &= dbac.fn_concat("IsActive", CType(DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, String), "", 0)
            Else
                strparam &= dbac.fn_concat("IsActive", CType(DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, String), cboStatus.SelectedItem.Value, 0)
            End If
            Dim ds As New System.Data.DataSet
            Dim ReportFileName As String
            Dsb.Clear()
            dbac.fn_ReportDataSet(strSQL, strparam, Dsb, "mBanks")
            ReportFileName = Server.MapPath(".") & "\Bank.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(Dsb)
            crReportDocument.SetParameterValue("Status", strActive)
            crReportDocument.SetParameterValue("BankName", strBankName)
            BankReportViewer.DataBind()
            BankReportViewer.ReportSource = crReportDocument
            'BankReportViewer.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
            'BankReportViewer.SeparatePages = False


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
        dbac.ModuleId = ModuleRights.ModuleEnumtype.BANK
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
            Dsb.Clear()
            sb_SetParamValues()
            sb_LoadReport()
            lblerrmsg.Text = ""
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Try
            Dsb.Clear()
            dbac.sb_SelectInList(cboStatus, 1)
            txtBankname.Text = ""
            sb_SetParamValues()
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
    Sub sb_SetParamValues()
        If Me.txtBankname.Text = "" Then
            strBankName = "All"
        Else
            strBankName = txtBankname.Text
        End If

        If Me.cboStatus.SelectedItem.Value = -1 Then

            strActive = "All"
        Else
            strActive = cboStatus.SelectedItem.Text
        End If
    End Sub
End Class
