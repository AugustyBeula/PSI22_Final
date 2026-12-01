Imports System.Data.SqlClient
Imports System.Data
Partial Class Reports_RP_StockPoint
    Inherits System.Web.UI.Page
    Dim Dssp As New DSStockpoint
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Dim strparam As String
    Dim strSQL As String
    Dim strdatime As String
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()
    Private Sub sb_LoadReport()
        Try
            strSQL = "RP_000010_s_Stockpoint"
            strparam = dbac.fn_concat("compname", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Session("companynm"), 1)
            strparam &= dbac.fn_concat("repdatetime", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strdatime, 1)
            strparam &= dbac.fn_concat("StockpointName", CType(DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, String), txtStockPoint.Text.Trim, 1)
            If (cboBranch.SelectedIndex = -1) Then
                strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            Else
                If cboBranch.SelectedItem.Value = -1 Then
                    strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                Else
                    strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, cboBranch.SelectedItem.Value, 1)
                End If
            End If

            If (cboStatus.SelectedItem.Value = -1) Then
                strparam &= dbac.fn_concat("IsActive", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 0)
            Else
                strparam &= dbac.fn_concat("IsActive", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, cboStatus.SelectedItem.Value, 0)
            End If

            Dim ds As New System.Data.DataSet
            Dim ReportFileName As String

            dbac.fn_ReportDataSet(strSQL, strparam, Dssp, "mStockPoints")

            ReportFileName = Server.MapPath(".") & "\Stockpoint.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(Dssp)
            StockPointReportViewer.ReportSource = crReportDocument
            crReportDocument.VerifyDatabase()
            StockPointReportViewer.DataBind()
            StockPointReportViewer.RefreshReport()
            'StockPointReportViewer.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
            'StockPointReportViewer.SeparatePages = False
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

                sb_loaddropdown()
                dbac.sb_SelectInList(cboBranch, 0)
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
        dbac.ModuleId = ModuleRights.ModuleEnumtype.STOCKPOINT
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
            Dssp.Clear()
            txtStockPoint.Text = ""
            dbac.sb_SelectInList(cboStatus, 1)
            cboBranch.SelectedIndex = 0
            sb_LoadReport()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            Dssp.Clear()
            sb_LoadReport()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub sb_loaddropdown()
        Try
            Dim ds As New DataSet
            Dim stringparam = ""
            ds = dbac.fn_sp_DataSet("SP_00050_S_Branches", stringparam)
            If Not ds Is Nothing Then
                dbac.sb_SelectInAssign(cboBranch, "Name", "BranchID", ds.Tables(0))
                dbac.sb_SelectInList(cboBranch, 0)
            End If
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
