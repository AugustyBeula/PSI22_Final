Imports System.Data.SqlClient
Partial Class Reports_RP_Ports
    Inherits System.Web.UI.Page
    Dim Dspo As New DSPorts
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim dsUR As New Data.DataSet
    Dim strparam As String
    Dim strSQL As String
    Dim strdatime As String
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()
    Private Sub sb_LoadReport()
        Try
            strSQL = "RP_000012_s_Ports"
            strparam = dbac.fn_concat("compname", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Session("companynm"), 1)
            strparam &= dbac.fn_concat("repdatetime", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strdatime, 1)
            strparam &= dbac.fn_concat("PortName", CType(DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, String), txtPortName.Text.Trim, 1)

            If (cboCountry.SelectedItem.Value = -1) Then
                strparam &= dbac.fn_concat("CountryName", CType(DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, String), "", 1)
            Else
                strparam &= dbac.fn_concat("CountryName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, cboCountry.SelectedItem.Text.Trim, 1)
            End If



            If (cboStatus.SelectedItem.Value = -1) Then
                strparam &= dbac.fn_concat("IsActive", CType(DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, String), "", 0)
            Else
                strparam &= dbac.fn_concat("IsActive", CType(DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, String), cboStatus.SelectedItem.Value, 0)
            End If

            Dim ds As New System.Data.DataSet
            Dim ReportFileName As String

            dbac.fn_ReportDataSet(strSQL, strparam, Dspo, "mPorts")

            ReportFileName = Server.MapPath(".") & "\Ports.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(Dspo)
            PortReportViewer.ReportSource = crReportDocument
            crReportDocument.VerifyDatabase()
            PortReportViewer.DataBind()
            PortReportViewer.RefreshReport()
            'PortReportViewer.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
            'PortReportViewer.SeparatePages = False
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

                loadcountry()
                dbac.sb_SelectInList(cboStatus, 1)
            End If
            sb_LoadReport()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    'Govind
#Region "Rights"
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.PORTS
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
            Dspo.Clear()
            sb_LoadReport()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Try
            Dspo.Clear()
            txtPortName.Text = ""
            dbac.sb_SelectInList(cboStatus, 1)
            cboCountry.SelectedValue = "-1"
            sb_LoadReport()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub cboStatus_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboStatus.SelectedIndexChanged
        Try
            Dspo.Clear()
            sb_LoadReport()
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

    Private Sub loadcountry()
        Dim ds As New Data.DataSet
        Dim StrSQL As String
        Dim strParam As String
        StrSQL = "SP_00091_s_Country"
        strParam = ""
        ds = dbac.fn_sp_DataSetTblNm(StrSQL, strParam, "Country")
        If (Not ds Is Nothing) Then
            dbac.sb_SelectInAssign_SI(cboCountry, "Name", "CountryID", ds.Tables("Country"))
        End If
 
    End Sub
End Class
