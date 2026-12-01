Imports System.Data.SqlClient
Imports System.Data
Partial Class Reports_RP_Tax
    Inherits System.Web.UI.Page
    Dim Dst As New DSTax
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Dim strparam As String
    Dim strSQL As String
    Dim strdatime As String
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()
    Private Sub sb_LoadReport()
        Try
            strSQL = "RP_00005_s_Tax"
            strparam = dbac.fn_concat("compname", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Session("companynm"), 1)
            strparam &= dbac.fn_concat("repdatetime", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strdatime, 1)
            strparam &= dbac.fn_concat("TaxName", CType(DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, String), txtTaxName.Text.Trim, 1)
            If (cboType.SelectedItem.Value = -1) Then
                strparam &= dbac.fn_concat("VAT", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            Else
                strparam &= dbac.fn_concat("VAT", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, cboType.SelectedItem.Value, 1)
            End If

            If (cboStatus.SelectedItem.Value = -1) Then
                strparam &= dbac.fn_concat("IsActive", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 0)
            Else
                strparam &= dbac.fn_concat("IsActive", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, cboStatus.SelectedItem.Value, 0)
            End If
            Dim ds As New System.Data.DataSet
            Dim ReportFileName As String

            dbac.fn_ReportDataSet(strSQL, strparam, Dst, "mTaxes")
            ReportFileName = Server.MapPath(".") & "\Tax.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(Dst)
            TaxReportViewer.ReportSource = crReportDocument
            crReportDocument.VerifyDatabase()
            TaxReportViewer.DataBind()
            TaxReportViewer.RefreshReport()
            'TaxReportViewer.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
            'TaxReportViewer.SeparatePages = False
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
                dbac.sb_SelectInList(cboType, -1)
            End If
            sb_LoadReport()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    'Govind
#Region "Rights"
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.TAX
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
            Dst.Clear()
            txtTaxName.Text = ""
            dbac.sb_SelectInList(cboStatus, -1)
            cboType.SelectedIndex = 0
            sb_LoadReport()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            Dst.Clear()
            sb_LoadReport()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub cboStatus_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboStatus.SelectedIndexChanged
        Try
            Dst.Clear()
            sb_LoadReport()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub cboType_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboType.SelectedIndexChanged
        Try
            Dst.Clear()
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
End Class
