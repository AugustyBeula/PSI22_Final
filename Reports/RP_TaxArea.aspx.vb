Imports System.Data.SqlClient
Imports System.Data
Imports DBAccess.DBAccess

Partial Class Reports_RP_TaxArea
    Inherits System.Web.UI.Page
    Dim DSTA As New DSTaxArea
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Dim ostrdatime As String
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()

    Private Sub sb_LoadReport()
        Dim strparam As String = ""
        Dim alstrSQL As String
        Dim ds As New System.Data.DataSet
        Dim ReportFileName As String
        Try
            alstrSQL = "RP_00157_S_TaxArea"
            strparam &= dbac.fn_concat("TaxArea", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, hidTaxArea.Value, 0)

            DSTA.Clear()
            dbac.fn_ReportDataSet(alstrSQL, strparam, DSTA, "mTaxArea")
            ReportFileName = Server.MapPath(".") & "\TaxArea.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(DSTA)
            crReportDocument.SetParameterValue("DateTime", ostrdatime)
            crReportDocument.SetParameterValue("TaxArea", hidTaxArea.Value)
            crReportDocument.SetParameterValue("CompName", Session("companynm"))
            usrctrlTaxArea.UsrCtrlText = hidTaxArea.Value
            usrctrlTaxArea.UsrCtrlValue = hidTaxAreaID.Value
            usrctrlTaxArea.UsrCtrl_AcceptChanges()
            TaxArea.ReportSource = crReportDocument
            TaxArea.DataBind()
            'TaxArea.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
            'TaxArea.SeparatePages = False
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            ' usrctrlTaxArea.UsrCtrlText = hidTaxArea.Value

            ostrdatime = dbac.fn_LocalDt(Session("offset"))

            If Not Page.IsPostBack Then
                sb_ModuleDet()
                sb_Rights()
                btnClear_Click(sender, e)
            Else
                sb_LoadReport()

            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    'Govind
#Region "Rights"
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.TAXAREA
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
            DSTA.Clear()
            usrctrlTaxArea.UsrCtrlText = ""
            usrctrlTaxArea.UsrCtrlValue = ""
            hidTaxArea.Value = ""
            usrctrlTaxArea.UsrCtrl_AcceptChanges()
            sb_FocusDDL()

            sb_LoadReport()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            DSTA.Clear()
            sb_LoadReport()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        crReportDocument.Close()
        crReportDocument.Dispose()
        TaxArea.Dispose()
    End Sub

    Private Sub sb_FocusDDL()
        Try
            Dim usrSL As Usr_Ctrl_SearchListVer2 = CType(Me.usrctrlTaxArea, Usr_Ctrl_SearchListVer2)
            Dim pn As TextBox = CType(usrSL.FindControl("txtsearch"), TextBox)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(pn)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
End Class