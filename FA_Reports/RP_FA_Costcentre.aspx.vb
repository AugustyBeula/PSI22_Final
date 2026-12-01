Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine
Partial Class FA_Reports_RP_FA_Costcentre
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim strparam As String
    Dim crReportDocument As New ReportDocument()
    Dim ReportFileName As String
    Dim dsCostCentre As New DS_FA_CostCentre
    Dim strfinyear As String
    Dim strCompAddress As String = ""
    Dim strPhone1 As String = ""
    Dim strFax As String = ""
    Dim strEmail As String = ""
    Dim strTIN As String = ""
    Dim strCST As String = ""
    Dim strPhone2 As String = ""
    Dim ds As New DataSet
    Dim odteDate As Date
    Dim ostrTable As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            If Not Session("FinYear") Is Nothing Then
                hidFinStartDate.Value = Format(DateSerial(Session("FinYear"), 4, 1), "dd-MMM-yyyy")
                hidFinEndDate.Value = Format(DateSerial(Session("FinYear") + 1, 3, 31), "dd-MMM-yyyy")
            End If

            ' ''If chkBranchWise.Checked Then
            ' ''    cboBranch.Enabled = False
            ' ''    cboBranch.SelectedValue = -1
            ' ''Else
            ' ''    cboBranch.Enabled = True
            ' ''End If

            'If chkBranchWise.Checked Then
            '    If chkDetailed.Checked Then
            '        ostrTable = "DTTBDetailed_BR"
            '    Else
            '        ostrTable = "DTTrialBal_BR"
            '    End If
            'Else
            If chkDetailed.Checked Then
                ostrTable = "DTCostBDetailed"
            Else
                ostrTable = "DTCostCentre"
            End If
            'End If

            Me.ClientScript.RegisterStartupScript(Me.GetType(), "test", "<script language='javascript'>RequestHandlerload();</script>")
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDate',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
            'Me.RegisterStartupScript("txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            Me.btnSearch.Attributes.Add("OnClick", "return fnValidate();")

            If chkRepOpBalance.Checked Then
                odteDate = hidFinStartDate.Value
            ElseIf txtDate.Value = "" Then
                odteDate = hidFinEndDate.Value
            Else
                odteDate = txtDate.Value
            End If

            If Not Page.IsPostBack Then
                'txtDate.Value = hidFinEndDate.Value
                SetDefaultDate()

                sb_ModuleDet()

                Dim ArSQL As ArrayList = New ArrayList()
                Dim ArParam As ArrayList = New ArrayList()
                Dim ArTblNm As ArrayList = New ArrayList()
                Dim strparam As String = ""
                modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
                ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
                sb_Rights()

                sb_FillCombo()

                cboBranch.SelectedValue = Session("BranchID")
                If (Session("isSupervisor") = False) Then cboBranch.Enabled = False
                chkHideZeroValues.Checked = True
            Else
                sb_LoadReport()
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Sub sb_Rights()
        Try
            If (ds.Tables("ModulesUserRights").Rows.Count > 0) Then
                dbac.ModuleName = ds.Tables("ModulesUserRights").Rows(0)("Name")
                Me.Title = ds.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If
            If (Session("isSupervisor") = False) Then
                If (ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                End If
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.CostCentreReport
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub

    Private Sub sb_FillCombo()
        Dim dsCombos As DataSet
        Dim alSQL As New ArrayList
        Dim alParam As New ArrayList
        Dim alTblNm As New ArrayList
        Try
            alSQL.Add("SP_FA_01041_S_Branch")
            alParam.Add("")
            alTblNm.Add("Branches")
            dsCombos = dbac.fn_sp_DataSetTblNm(alSQL, alParam, alTblNm)
            If Not dsCombos Is Nothing Then
                dbac.sb_SelectInAssign(cboBranch, "Name", "FA_BranchID", dsCombos.Tables("Branches"))
                Dim lstBrItem As ListItem = cboBranch.Items.FindByValue("-1")

                If Not lstBrItem Is Nothing Then
                    cboBranch.Items.Remove(lstBrItem)

                    lstBrItem.Text = "All"
                    cboBranch.Items.Insert(0, lstBrItem)
                End If
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Private Sub sb_LoadReport()
        Dim strTitle As String = ""

        Try
            If Session("DS_CostCentre") Is Nothing Then Exit Sub

            dsCostCentre = Session("DS_CostCentre")

            'If Not dsCostCentre Is Nothing Then
            '    If dsCostCentre.Tables.Count > 0 Then

            ' ''If chkBranchWise.Checked Then
            ' ''    If chkDetailed.Checked Then
            ' ''        ReportFileName = Server.MapPath(".") & "\TrialBalances_Detailed_Branchwise.rpt"
            ' ''    Else
            ' ''        ReportFileName = Server.MapPath(".") & "\TrialBalances_Branchwise.rpt"
            ' ''    End If
            ' ''Else
            If chkDetailed.Checked Then
                ReportFileName = Server.MapPath(".") & "\CostCentre_Detailed.rpt"
            Else
                ReportFileName = Server.MapPath(".") & "\CostCentre.rpt"
            End If
            ' ''End If

            strCompAddress = IIf(Session("strCompAddress") Is Nothing, "", Session("strCompAddress"))
            strPhone1 = IIf(Session("strPhone1") Is Nothing, "", Session("strPhone1"))
            strPhone2 = IIf(Session("strPhone2") Is Nothing, "", Session("strPhone2"))
            strFax = IIf(Session("strFax") Is Nothing, "", Session("strFax"))
            strTIN = IIf(Session("strTIN") Is Nothing, "", Session("strTIN"))
            strCST = IIf(Session("strCST") Is Nothing, "", Session("strCST"))

            Dim strDate As String = txtDate.Value
            If strDate = "" Then strDate = hidFinEndDate.Value

            If chkRepOpBalance.Checked = True Then
                strTitle = "CostCentre(Openings)"
            Else
                strTitle = "CostCentre As On " & odteDate.ToString("dd/MM/yyyy")
            End If

            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(dsCostCentre.Tables(ostrTable))
            crReportDocument.SetParameterValue("compname", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
            crReportDocument.SetParameterValue("rpCompPhone", strPhone1)
            crReportDocument.SetParameterValue("rpCompPhone1", strPhone2)
            crReportDocument.SetParameterValue("rpCompFax", strFax)
            crReportDocument.SetParameterValue("rpCompTIN", strTIN)
            crReportDocument.SetParameterValue("rpCompCST", strCST)
            crReportDocument.SetParameterValue("rpDate", Format(CDate(strDate), "dd/MM/yyyy"))
            crReportDocument.SetParameterValue("rpDateddMMMyyyy", strDate)
            crReportDocument.SetParameterValue("rpBranchID", IIf(cboBranch.SelectedValue = -1, "", cboBranch.SelectedValue))
            crReportDocument.SetParameterValue("rpHideZeroValues", chkHideZeroValues.Checked)
            crReportDocument.SetParameterValue("rpIsOpening", IIf(chkRepOpBalance.Checked, "1", "0"))
            crReportDocument.SetParameterValue("rpBranchName", cboBranch.SelectedItem.Text)
            crReportDocument.SetParameterValue("RepTitle", strTitle)
            crvBalanceSheet.ReportSource = crReportDocument

            If hidCostCentreID.Value <> "" Then
                UsrCtrlCostCentre.UsrCtrlValue = hidCostCentreID.Value
                UsrCtrlCostCentre.UsrCtrlText = hidCostCentre.Value
                UsrCtrlCostCentre.UsrCtrl_AcceptChanges()
            Else
                UsrCtrlCostCentre.UsrCtrlValue = ""
                UsrCtrlCostCentre.UsrCtrlText = ""
                UsrCtrlCostCentre.UsrCtrl_AcceptChanges()
            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Dim alSQL As New ArrayList
        Dim alParam As New ArrayList
        Dim dsCompanyInfo As New DataSet
        Dim strTable As String = ""
        Try

            strparam = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
            '' 'If chkBranchWise.Checked = False Then
            strparam &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(cboBranch.SelectedValue = -1, "", cboBranch.SelectedValue), 1)
            ' ''End If
            strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
            strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, odteDate.ToString("dd-MMM-yyyy"), 1)
            strparam &= dbac.fn_concat("FA_LedgerGroupID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
            'strparam &= dbac.fn_concat("HideZeroValues", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, chkHideZeroValues.Checked, 1)
            strparam &= dbac.fn_concat("HideZeroValues", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, IIf(chkHideZeroValues.Checked, 1, 0), 1)
            strparam &= dbac.fn_concat("IsOpening", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(chkRepOpBalance.Checked, 1, 0), 1)
            strparam &= dbac.fn_concat("IsTrialBalance", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1)
            strparam &= dbac.fn_concat("IsDetailed", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, IIf(chkDetailed.Checked, 1, 0), 1)
            strparam &= dbac.fn_concat("FA_CostCentreID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidCostCentreID.Value, 0)

            dsCostCentre.Tables(ostrTable).Rows.Clear()

            'If Not dsCostCentre.Tables("DtOpDiff") Is Nothing Then
            '    dsCostCentre.Tables("DtOpDiff").Rows.Clear()
            'End If

            ' ''If chkBranchWise.Checked Then
            ' ''    dbac.fn_ReportDataSet("RP_FA_00020_TrialBalanceBranchwise", strparam, dsCostCentre, ostrTable, 60)
            ' ''Else
            dbac.fn_ReportDataSet("RP_FA_00035_S_CostCentre", strparam, dsCostCentre, ostrTable)
            ' ''End If

            'strparam = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
            'strparam &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(cboBranch.SelectedValue = -1, "", cboBranch.SelectedValue), 1)
            'strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
            'strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, hidFinStartDate.Value, 0)

            'dbac.fn_ReportDataSet("RP_FA_00010_DiffInOpening", strparam, dsCostCentre, "DtOpDiff")

            strparam = dbac.fn_concat("ID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("companyid"), 1)
            strparam &= dbac.fn_concat("IsBranch", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, IIf(cboBranch.SelectedValue = -1, 0, cboBranch.SelectedValue), 0)
            dsCompanyInfo = dbac.fn_sp_DataSet("RP_FA_00003_S_Companies", strparam)

            Session("strCompAddress") = Nothing
            Session("strPhone1") = Nothing
            Session("strFax") = Nothing
            Session("strTIN") = Nothing
            Session("strCST") = Nothing
            Session("strPhone2") = Nothing

            If Not dsCompanyInfo Is Nothing Then
                If dsCompanyInfo.Tables.Count > 0 Then
                    If dsCompanyInfo.Tables(0).Rows.Count > 0 Then
                        With dsCompanyInfo.Tables(0)
                            If Not IsDBNull(.Rows(0)("Address1")) And Not IsDBNull(.Rows(0)("Address2")) Then
                                Session("strCompAddress") = .Rows(0)("Address1") & ", " & .Rows(0)("Address2")
                            ElseIf Not IsDBNull(.Rows(0)("Address1")) Then
                                Session("strCompAddress") = .Rows(0)("Address1")
                            ElseIf Not IsDBNull(.Rows(0)("Address1")) Then
                                Session("strCompAddress") = .Rows(0)("Address2")
                            End If

                            If Not IsDBNull(.Rows(0)("City")) Then
                                Session("strCompAddress") &= IIf(Not Session("strCompAddress") Is Nothing, ", ", "") & .Rows(0)("City")
                            End If

                            If Not IsDBNull(.Rows(0)("PinCode")) Then
                                Session("strCompAddress") &= IIf(Not Session("strCompAddress") Is Nothing, " - ", "") & .Rows(0)("PinCode")
                            End If
                        End With
                    End If
                End If
            End If

            ' ''Dim drRow As DataRow
            ' ''If dsCostCentre.Tables.Count > 2 Then
            ' ''    If dsCostCentre.Tables("DtOpDiff").Rows.Count > 0 Then
            ' ''        If Not IsDBNull(dsCostCentre.Tables("DtOpDiff").Rows(0)("DiffAmount")) Then
            ' ''            If FormatNumber(dsCostCentre.Tables("DtOpDiff").Rows(0)("DiffAmount"), 2) > 0 Then
            ' ''                drRow = dsCostCentre.Tables(ostrTable).NewRow
            ' ''                drRow("LedgerName") = "Diff. in Openings"
            ' ''                drRow("Credit") = Math.Abs(dsCostCentre.Tables("DtOpDiff").Rows(0)("DiffAmount"))
            ' ''                drRow("Sorter") = 32767
            ' ''                If chkDetailed.Checked Then
            ' ''                    drRow("GroupLevel") = -1
            ' ''                    drRow("IsGroup") = 0
            ' ''                    drRow("LAIE") = Asc("O")
            ' ''                End If
            ' ''                dsCostCentre.Tables(ostrTable).Rows.Add(drRow)
            ' ''                dsCostCentre.Tables(ostrTable).AcceptChanges()
            ' ''            ElseIf FormatNumber(dsCostCentre.Tables("DtOpDiff").Rows(0)("DiffAmount"), 2) < 0 Then
            ' ''                drRow = dsCostCentre.Tables(ostrTable).NewRow
            ' ''                drRow("LedgerName") = "Diff. in Openings"
            ' ''                drRow("Debit") = Math.Abs(dsCostCentre.Tables("DtOpDiff").Rows(0)("DiffAmount"))
            ' ''                drRow("Sorter") = 32767
            ' ''                If chkDetailed.Checked Then
            ' ''                    drRow("GroupLevel") = -1
            ' ''                    drRow("IsGroup") = 0
            ' ''                    drRow("LAIE") = Asc("O")
            ' ''                End If
            ' ''                dsCostCentre.Tables(ostrTable).Rows.Add(drRow)
            ' ''                dsCostCentre.Tables(ostrTable).AcceptChanges()
            ' ''            End If
            ' ''        End If
            ' ''    End If
            ' ''End If

            Session("DS_CostCentre") = dsCostCentre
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

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        'txtDate.Value = hidFinEndDate.Value
        SetDefaultDate()
        cboBranch.SelectedValue = Session("BranchID")
        cboBranch.Enabled = True
        chkHideZeroValues.Checked = True

        Session("DS_CostCentre") = Nothing
        crReportDocument = Nothing
        crvBalanceSheet.ReportSource = Nothing
        UsrCtrlCostCentre.UsrCtrlValue = ""
        UsrCtrlCostCentre.UsrCtrlText = ""
        UsrCtrlCostCentre.UsrCtrl_AcceptChanges()
        hidCostCentreID.Value = ""
        hidCostCentre.Value = ""
    End Sub

    Private Sub SetDefaultDate()
        Dim dtTodayDate As Date
        dtTodayDate = dbac.fn_LocalDt(Session("offset"))

        If dtTodayDate >= hidFinStartDate.Value And dtTodayDate <= hidFinEndDate.Value Then
            txtDate.Value = Format(dtTodayDate, "dd-MMM-yyyy")
        Else
            txtDate.Value = hidFinEndDate.Value
        End If
    End Sub

    Private Function RepNull(ByVal DtField As Object)
        Try
            If IsDBNull(DtField) Then
                DtField = ""
                Return DtField
            Else
                Return DtField
            End If
        Catch ex As Exception
            Return DtField = 0
        End Try
    End Function
End Class
