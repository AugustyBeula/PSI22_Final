Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine

Partial Class Reports_RP_ExecutiveTarget_Report
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim crReportDocument As New ReportDocument()
    Dim ReportFileName As String
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            If Not Page.IsPostBack Then
                sb_clear()
                sb_ModuleDet()
                sb_Rights()
                sbFillCombo()
            End If
            sbLoadReport()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sbFillCombo()
        Dim dsCombos As DataSet
        Dim alSQL As New ArrayList
        Dim alParam As New ArrayList
        Dim alTblNm As New ArrayList
        Dim strparam As String
        Try
            strparam = dbac.fn_concat("CompanyId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("companyid"), 0)

            alSQL.Add("RP_10453_S_FinYears")
            alParam.Add(strparam)
            alTblNm.Add("FYears")

            alSQL.Add("RP_10454_S_Branches")
            alParam.Add("")
            alTblNm.Add("Branches")
            dsCombos = dbac.fn_sp_DataSetTblNm(alSQL, alParam, alTblNm)
            If Not dsCombos Is Nothing Then
                cboBranch.Items.Add(New ListItem("Select", -1))
                cboBranch.Items.Add(New ListItem("ALL", 0))
                For intLoop As Integer = 0 To dsCombos.Tables("Branches").Rows.Count - 1
                    cboBranch.Items.Add(New ListItem(dsCombos.Tables("Branches").Rows(intLoop)("BranchName"), dsCombos.Tables("Branches").Rows(intLoop)("BranchID")))
                Next
                If cboBranch.Items.Count > 0 Then
                    cboBranch.SelectedValue = Session("BranchID")
                    cboBranch.Enabled = False
                End If

                If dsCombos.Tables("FYears").Rows.Count > 0 Then
                    dbac.sb_SelectInAssign(cboFyear, "FYear", "Year", dsCombos.Tables("FYears"))
                    cboFyear.SelectedValue = Session("Finyear")
                    'cboFyear.Enabled = False
                    cboFyear.Visible = False
                End If
            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub


    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.EXECUTIVESTARGETREPORT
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
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            sbFillDataset()
            'uplCryReport.Update()
            usrctrlExecutive.UsrCtrlText = hidExecutiveName.Value
            usrctrlExecutive.UsrCtrlValue = hidExecutiveID.Value
            usrctrlExecutive.UsrCtrl_AcceptChanges()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sbFillDataset()
        Dim dsExecutivesTargets As New DS_ExecutivesTarget
        Dim strParam As String = ""
        Try
            strParam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(cboBranch.SelectedValue = -1, "", cboBranch.SelectedValue), 1)
            strParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("Finyear"), 1)
            'strParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 2010, 1)
            strParam &= dbac.fn_concat("ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidExecutiveID.Value, 1)
            strParam &= dbac.fn_concat("TrgDiv", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(cboRptIn.SelectedValue = -1, "", cboRptIn.SelectedValue), 0)

            dbac.fn_ReportDataSet("RP_10455_S_ExecutiveTargetDetails", strParam, dsExecutivesTargets, "DT_TargetDetail")

            If dsExecutivesTargets.Tables("DT_TargetDetail").Rows.Count > 0 Then
                Session("DS_ExecutivesTargets") = dsExecutivesTargets
            End If

            sbLoadReport()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Private Sub sbLoadReport()
        Dim dsExecutiveTarget As New DS_ExecutivesTarget
        Try
            dsExecutiveTarget = Session("DS_ExecutivesTargets")
            If Not dsExecutiveTarget Is Nothing Then
                ReportFileName = Server.MapPath(".") & "\ExecutivesTarget.rpt"
                crReportDocument.Load(ReportFileName)
                crReportDocument.SetDataSource(dsExecutiveTarget.Tables("DT_TargetDetail"))

                crReportDocument.SetParameterValue("Executive", IIf(hidExecutiveName.Value = "", "ALL", hidExecutiveName.Value))
                crReportDocument.SetParameterValue("Branch", IIf(cboBranch.SelectedValue = "-1", "ALL", cboBranch.SelectedItem.Text))
                crReportDocument.SetParameterValue("RptIn", IIf(cboRptIn.SelectedValue = "-1", "", cboRptIn.SelectedItem.Text))
                crReportDocument.SetParameterValue("CompanyName", IIf(Session("companynm") Is Nothing, "", Session("companynm")))
                crReportDocument.SetParameterValue("RepTitle", "Executives Target Report")

                crvExecTarget.ReportSource = crReportDocument
                crvExecTarget.DataBind()
                'crvExecTarget.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                'crvExecTarget.SeparatePages = False
                usrctrlExecutive.UsrCtrlText = hidExecutiveName.Value
                usrctrlExecutive.UsrCtrlValue = hidExecutiveID.Value
                usrctrlExecutive.UsrCtrl_AcceptChanges()

            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Try
            sb_clear()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub sb_clear()
        Dim dsClear As New DataSet
        Dim dtClear As New DataTable
        Try
            hidExecutiveName.Value = ""
            hidExecutiveID.Value = ""
            cboRptIn.SelectedValue = -1
            usrctrlExecutive.UsrCtrlText = ""
            usrctrlExecutive.UsrCtrlValue = ""
            usrctrlExecutive.UsrCtrl_AcceptChanges()
            dsClear = CType(Session("DS_ExecutivesTargets"), DataSet)
            If Not dsClear Is Nothing Then
                dsClear = Nothing
                Session("DS_ExecutivesTargets") = dsClear
            End If
            crvExecTarget.ReportSource = Nothing
            crvExecTarget.DataBind()
            'uplCryReport.Update()
            'uplCtrlReport.Update()

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Try
            'Dim dsClear As New DataSet
            'dsClear = CType(Session("DS_ExecutivesTargets"), DataSet)
            'If Not dsClear Is Nothing Then
            '    dsClear = Nothing
            '    Session("DS_ExecutivesTargets") = dsClear
            'End If
            crReportDocument.Close()
            crReportDocument.Dispose()
            GC.Collect()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

End Class
