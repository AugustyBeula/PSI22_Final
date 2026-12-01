Imports System.Data.SqlClient
Imports CrystalDecisions.CrystalReports.Engine
Imports System.Data
Imports DevExpress.Web
Imports System.Data.OleDb
Imports DBAccess.DBAccess
Partial Class FA_Reports_RP_DailyBalanceLedgerReport
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim ostrdateTime As String
    Dim odteFrom As Date
    Dim odteTo As Date
    Dim ostrTitle As String
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim bolDrillDown As Boolean = True
        Try

            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            lblErrMsg.Text = ""

            Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btnDtFrom',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnDtTo',singleClick:false});</SCRIPT>")

            ostrdateTime = dbac.fn_LocalDt(Session("offset"))
            ostrTitle = "Daily Ledger Balance Report"

            usrctrlLedger.UsrCtrlText = hidLedger.Value
            usrctrlLedger.UsrCtrlValue = hidLedgerID.Value

            lblHeader.Text = "Ledger Daily Balance"

         

            If Not Page.IsPostBack Then
                sb_ModuleDet()
                sb_Rights()
                cboBranch.SelectedValue = Session("BranchID")
                Dim alSQL As ArrayList = New ArrayList()
                Dim alParam As ArrayList = New ArrayList()
                Dim alTblNm As ArrayList = New ArrayList()
                Dim dsCombos As DataSet
                Dim stlparam As String = ""

                stlparam = dbac.fn_concat("@ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("empid"), 0)
                alSQL.Add("SP_10923_S_ExeBranch")
                alParam.Add(stlparam)
                alTblNm.Add("BranchRights")
                dsCombos = dbac.fn_sp_DataSetTblNm(alSQL, alParam, alTblNm)

                If Not dsCombos Is Nothing Then
                    If Not dsCombos.Tables("BranchRights") Is Nothing Then
                        If dsCombos.Tables("BranchRights").Rows.Count > 0 Then
                            cboBranch.Enabled = False
                        Else
                            cboBranch.Enabled = True
                        End If
                    Else
                        cboBranch.Enabled = True
                    End If
                Else
                    cboBranch.Enabled = True
                End If
                Call db_loaddropdown()
                SetDefaultDate()
                sb_LoadReport()
            End If
            If chkfilter.Checked = True Then
                pnlFilter.Style.Add("display", "table-cell")
                chkfilter.Checked = True
            Else
                pnlFilter.Style.Add("display", "none")
            End If
            sb_LoadReport()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Private Sub SetDefaultDate()
        odteFrom = "1-Apr-" & Session("FinYear")
        'If Year(CDate(ostrdateTime)) <> Session("FinYear") Then
        odteTo = "31-Mar-" & Session("FinYear") + 1
        'Else
        'odteTo = ostrdateTime
        'End If
        txtDateFrom.Value = odteFrom.ToString("dd-MMM-yyyy")
        txtDateTo.Value = odteTo.ToString("dd-MMM-yyyy")
    End Sub
    Private Sub db_loaddropdown()
        Try
            Dim ds As DataSet
            Dim stringparam = ""
            Dim lstBrItem As ListItem

            stringparam = ""
            ds = dbac.fn_sp_DataSet("RP_FA_00025_LedgerGroups", stringparam)
            If Not ds Is Nothing Then
                dbac.sb_SelectInAssign_SI(cboLedgerGroup, "Name", "FA_LedgerID", ds.Tables(0))
                lstBrItem = cboLedgerGroup.Items.FindByValue("-1")
                lstBrItem.Text = "All"
            End If

            stringparam = ""
            ds = dbac.fn_sp_DataSet("SP_FA_01041_S_Branch", stringparam)
            If Not ds Is Nothing Then
                dbac.sb_SelectInAssign_SI(cboBranch, "Name", "FA_BranchID", ds.Tables(0))
                lstBrItem = cboBranch.Items.FindByValue("-1")
                lstBrItem.Text = "All"
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Private Sub sb_LoadReport()
        Try
            DSrcDailyLedgerBalance.SelectParameters("CompanyID").DefaultValue = 1
            DSrcDailyLedgerBalance.SelectParameters("FA_BranchID").DefaultValue = cboBranch.SelectedValue
            DSrcDailyLedgerBalance.SelectParameters("FinYear").DefaultValue = Session("FinYear")
            DSrcDailyLedgerBalance.SelectParameters("FDate").DefaultValue = IIf(hidFromDate.Value = "", "", hidFromDate.Value)
            DSrcDailyLedgerBalance.SelectParameters("TDate").DefaultValue = IIf(hidToDate.Value = "", "", hidToDate.Value)
            DSrcDailyLedgerBalance.SelectParameters("FA_LedgerID").DefaultValue = hidLedgerID.Value
            gvwDailyLedgerBalance.DataSource = DSrcDailyLedgerBalance
            gvwDailyLedgerBalance.DataBind()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_HiddeReport()

    End Sub

    Private Function IscboSelected(ByVal cbo As DropDownList) As Boolean
        Dim bolSelected As Boolean = False
        If Not cbo.SelectedItem Is Nothing Then
            If cbo.SelectedItem.Value <> "" And cbo.SelectedItem.Value <> "-1" Then
                bolSelected = True
            End If
        End If
        Return bolSelected
    End Function
    Sub fnSelectData()
        Try
            ' Call FillDataSet()
            sb_LoadReport()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Try

            usrctrlLedger.UsrCtrlText = ""
            usrctrlLedger.UsrCtrlValue = ""
            hidLedger.Value = ""
            hidLedgerID.Value = ""
            hidFromDate.Value = ""
            hidToDate.Value = ""
            usrctrlLedger.UsrCtrl_AcceptChanges()
            cboLedgerGroup.SelectedValue = "-1"
            'cboEMode.SelectedValue = "0"
            cboExport.SelectedValue = "-1"
            SetDefaultDate()
            gvwDailyLedgerBalance.DetailRows.CollapseAllRows()
            gvwDailyLedgerBalance.FilterEnabled = False
            gvwDailyLedgerBalance.FilterExpression = ""
            Dim i As Integer
            For i = 0 To gvwDailyLedgerBalance.Columns.Count - 1
                gvwDailyLedgerBalance.UnGroup(gvwDailyLedgerBalance.Columns(i))
            Next
            gvwDailyLedgerBalance.PageIndex = 0
            sb_LoadReport()
            uplGrid.Update()

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            gvwDailyLedgerBalance.DetailRows.CollapseAllRows()
            gvwDailyLedgerBalance.FilterEnabled = False
            gvwDailyLedgerBalance.FilterExpression = ""
            gvwDailyLedgerBalance.PageIndex = 0
            uplGrid.Update()
            sb_LoadReport()
            chkfilter.Checked = False

            For Each column As GridViewColumn In gvwDailyLedgerBalance.Columns
                Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                If col IsNot Nothing Then
                    For inti As Integer = 0 To gvwDailyLedgerBalance.VisibleRowCount - 1
                        Dim value As Object = gvwDailyLedgerBalance.GetRowValues(inti, col.FieldName)
                        If value IsNot Nothing Then
                            If Not TypeOf value Is DBNull Then
                                If TypeOf value Is String Then
                                    col.Settings.AutoFilterCondition = AutoFilterCondition.Contains
                                    Exit For
                                Else
                                    Exit For
                                End If
                            End If
                        Else
                            Exit For
                        End If
                    Next
                End If
            Next

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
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
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.DailyBalanceLedgerReport
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)

        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Dim strparam As String = ""
        modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
        dsUR = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
    End Sub
    Protected Sub btn_Export_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_Export.Click
        Try
            If gvwDailyLedgerBalance.VisibleRowCount > 0 Then
                'If cboEMode.SelectedValue = 0 Then
                '    gvwDailyLedgerBalance.SettingsDetail.ExportMode = DevExpress.Web.GridViewDetailExportMode.None
                'ElseIf cboEMode.SelectedValue = 1 Then
                '    gvwDailyLedgerBalance.SettingsDetail.ExportMode = DevExpress.Web.GridViewDetailExportMode.All
                'End If

                If cboExport.SelectedItem.Value = "1" Then
                    gveDailyLedgerBalance.WriteCsvToResponse()
                ElseIf cboExport.SelectedItem.Value = "2" Then
                    gveDailyLedgerBalance.Landscape = True
                    gveDailyLedgerBalance.WritePdfToResponse()
                ElseIf cboExport.SelectedItem.Value = "3" Then
                    gveDailyLedgerBalance.WriteXlsToResponse()
                ElseIf cboExport.SelectedItem.Value = "4" Then
                    gveDailyLedgerBalance.Landscape = True
                    gveDailyLedgerBalance.WriteRtfToResponse()
                End If
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    'Protected Sub btnPrint_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPrint.Click
    '    If gvwDailyLedgerBalance.VisibleRowCount > 0 Then
    '        gvwDailyLedgerBalance.SettingsDetail.ExportMode = DevExpress.Web.GridViewDetailExportMode.None
    '        gveDailyLedgerBalance.WritePdfToResponse()
    '    End If
    'End Sub
End Class
