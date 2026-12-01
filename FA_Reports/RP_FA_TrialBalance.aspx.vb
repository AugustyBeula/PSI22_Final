Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine

Partial Class RP_FA_TrialBalance
    Inherits System.Web.UI.Page

    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim strparam As String
    Dim crReportDocument As New ReportDocument()
    Dim ReportFileName As String
    Dim dsTrialBalance As New DS_FA_TrialBalance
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

    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not IsPostBack Then
            'Fresh open of the page - drop any report left in Session from an earlier visit
            If Session("TB_Report") IsNot Nothing Then
                CType(Session("TB_Report"), ReportDocument).Close()
                CType(Session("TB_Report"), ReportDocument).Dispose()
            End If
            Session("TB_Report") = Nothing
        ElseIf Session("TB_Report") IsNot Nothing Then
            'Re-attach the same report kept in Session so the viewer keeps its current page while paging
            crvBalanceSheet.ReportSource = Session("TB_Report")
        End If
    End Sub

    'Date / DateTime parameters must get a real Date value, otherwise Crystal re-prompts ("Enter Values") on paging
    Private Sub SetParamValue(ByVal strName As String, ByVal oTextValue As Object, ByVal dtValue As Date)
        Dim kind As CrystalDecisions.Shared.ParameterValueKind = crReportDocument.DataDefinition.ParameterFields(strName).ParameterValueKind
        If kind = CrystalDecisions.Shared.ParameterValueKind.DateParameter Or kind = CrystalDecisions.Shared.ParameterValueKind.DateTimeParameter Then
            crReportDocument.SetParameterValue(strName, dtValue)
        Else
            crReportDocument.SetParameterValue(strName, oTextValue)
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            If Not Session("FinYear") Is Nothing Then
                hidFinStartDate.Value = Format(DateSerial(Session("FinYear"), 4, 1), "dd-MMM-yyyy")
                hidFinEndDate.Value = Format(DateSerial(Session("FinYear") + 1, 3, 31), "dd-MMM-yyyy")
            End If

            If chkBranchWise.Checked Then
                cboBranch.Enabled = False
                cboBranch.SelectedValue = -1
            Else
                cboBranch.Enabled = True
            End If

            If chkBranchWise.Checked Then
                If chkDetailed.Checked Then
                    ostrTable = "DTTBDetailed_BR"
                Else
                    ostrTable = "DTTrialBal_BR"
                End If
            Else
                If chkDetailed.Checked Then
                    ostrTable = "DTTBDetailed"
                Else
                    ostrTable = "DTTrialBal"
                End If
            End If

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
                'Report is re-attached in Page_Init - do not rebuild here (rebuilding reset paging to page 1)
                'sb_LoadReport()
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
        dbac.ModuleId = ModuleRights.ModuleEnumtype.TRIALBALANCE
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
            If Session("DS_TrialBal") Is Nothing Then Exit Sub

            dsTrialBalance = Session("DS_TrialBal")

            'If Not dsTrialBalance Is Nothing Then
            '    If dsTrialBalance.Tables.Count > 0 Then

            If chkBranchWise.Checked Then
                If chkDetailed.Checked Then
                    ReportFileName = Server.MapPath(".") & "\TrialBalances_Detailed_Branchwise.rpt"
                Else
                    ReportFileName = Server.MapPath(".") & "\TrialBalances_Branchwise.rpt"
                End If
            Else
                If chkDetailed.Checked Then
                    ReportFileName = Server.MapPath(".") & "\TrialBalances_Detailed.rpt"
                Else
                    ReportFileName = Server.MapPath(".") & "\TrialBalances.rpt"
                End If
            End If

            strCompAddress = IIf(Session("strCompAddress") Is Nothing, "", Session("strCompAddress"))
            strPhone1 = IIf(Session("strPhone1") Is Nothing, "", Session("strPhone1"))
            strPhone2 = IIf(Session("strPhone2") Is Nothing, "", Session("strPhone2"))
            strFax = IIf(Session("strFax") Is Nothing, "", Session("strFax"))
            strTIN = IIf(Session("strTIN") Is Nothing, "", Session("strTIN"))
            strCST = IIf(Session("strCST") Is Nothing, "", Session("strCST"))

            Dim strDate As String = txtDate.Value
            If strDate = "" Then strDate = hidFinEndDate.Value

            If chkRepOpBalance.Checked = True Then
                strTitle = "Trial Balance(Openings)"
            Else
                strTitle = "Trial Balance As On " & odteDate.ToString("dd/MM/yyyy")
            End If

            crReportDocument = New ReportDocument
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(dsTrialBalance.Tables(ostrTable))
            crReportDocument.SetParameterValue("compname", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
            crReportDocument.SetParameterValue("rpCompPhone", strPhone1)
            crReportDocument.SetParameterValue("rpCompPhone1", strPhone2)
            crReportDocument.SetParameterValue("rpCompFax", strFax)
            crReportDocument.SetParameterValue("rpCompTIN", strTIN)
            crReportDocument.SetParameterValue("rpCompCST", strCST)
            SetParamValue("rpDate", Format(CDate(strDate), "dd/MM/yyyy"), CDate(strDate))
            SetParamValue("rpDateddMMMyyyy", strDate, CDate(strDate))
            crReportDocument.SetParameterValue("rpBranchID", IIf(cboBranch.SelectedValue = -1, "", cboBranch.SelectedValue))
            crReportDocument.SetParameterValue("rpHideZeroValues", chkHideZeroValues.Checked)
            crReportDocument.SetParameterValue("rpIsOpening", IIf(chkRepOpBalance.Checked, "1", "0"))
            crReportDocument.SetParameterValue("rpBranchName", cboBranch.SelectedItem.Text)
            crReportDocument.SetParameterValue("RepTitle", strTitle)
            crvBalanceSheet.ReportSource = crReportDocument
            'Keep this report in Session for paging; close the previous one first
            If Session("TB_Report") IsNot Nothing AndAlso Not Session("TB_Report") Is crReportDocument Then
                CType(Session("TB_Report"), ReportDocument).Close()
                CType(Session("TB_Report"), ReportDocument).Dispose()
            End If
            Session("TB_Report") = crReportDocument
            'crvBalanceSheet.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
            'crvBalanceSheet.SeparatePages = False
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
            If chkBranchWise.Checked = False Then
                strparam &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(cboBranch.SelectedValue = -1, "", cboBranch.SelectedValue), 1)
            End If
            strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
            strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, odteDate.ToString("dd-MMM-yyyy"), 1)
            strparam &= dbac.fn_concat("FA_LedgerGroupID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
            strparam &= dbac.fn_concat("HideZeroValues", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, chkHideZeroValues.Checked, 1)
            strparam &= dbac.fn_concat("IsOpening", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(chkRepOpBalance.Checked, 1, 0), 1)
            strparam &= dbac.fn_concat("IsTrialBalance", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 1)
            strparam &= dbac.fn_concat("IsDetailed", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(chkDetailed.Checked, 1, 0), 0)

            dsTrialBalance.Tables(ostrTable).Rows.Clear()

            'If Not dsTrialBalance.Tables("DtOpDiff") Is Nothing Then
            '    dsTrialBalance.Tables("DtOpDiff").Rows.Clear()
            'End If

            If chkBranchWise.Checked Then
                dbac.fn_ReportDataSet("RP_FA_00020_TrialBalanceBranchwise", strparam, dsTrialBalance, ostrTable, 60)
            Else
                dbac.fn_ReportDataSet("RP_FA_00022_TrialBalance", strparam, dsTrialBalance, ostrTable)
            End If

            'strparam = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
            'strparam &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(cboBranch.SelectedValue = -1, "", cboBranch.SelectedValue), 1)
            'strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
            'strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, hidFinStartDate.Value, 0)

            'dbac.fn_ReportDataSet("RP_FA_00010_DiffInOpening", strparam, dsTrialBalance, "DtOpDiff")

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
            ' ''If dsTrialBalance.Tables.Count > 2 Then
            ' ''    If dsTrialBalance.Tables("DtOpDiff").Rows.Count > 0 Then
            ' ''        If Not IsDBNull(dsTrialBalance.Tables("DtOpDiff").Rows(0)("DiffAmount")) Then
            ' ''            If FormatNumber(dsTrialBalance.Tables("DtOpDiff").Rows(0)("DiffAmount"), 2) > 0 Then
            ' ''                drRow = dsTrialBalance.Tables(ostrTable).NewRow
            ' ''                drRow("LedgerName") = "Diff. in Openings"
            ' ''                drRow("Credit") = Math.Abs(dsTrialBalance.Tables("DtOpDiff").Rows(0)("DiffAmount"))
            ' ''                drRow("Sorter") = 32767
            ' ''                If chkDetailed.Checked Then
            ' ''                    drRow("GroupLevel") = -1
            ' ''                    drRow("IsGroup") = 0
            ' ''                    drRow("LAIE") = Asc("O")
            ' ''                End If
            ' ''                dsTrialBalance.Tables(ostrTable).Rows.Add(drRow)
            ' ''                dsTrialBalance.Tables(ostrTable).AcceptChanges()
            ' ''            ElseIf FormatNumber(dsTrialBalance.Tables("DtOpDiff").Rows(0)("DiffAmount"), 2) < 0 Then
            ' ''                drRow = dsTrialBalance.Tables(ostrTable).NewRow
            ' ''                drRow("LedgerName") = "Diff. in Openings"
            ' ''                drRow("Debit") = Math.Abs(dsTrialBalance.Tables("DtOpDiff").Rows(0)("DiffAmount"))
            ' ''                drRow("Sorter") = 32767
            ' ''                If chkDetailed.Checked Then
            ' ''                    drRow("GroupLevel") = -1
            ' ''                    drRow("IsGroup") = 0
            ' ''                    drRow("LAIE") = Asc("O")
            ' ''                End If
            ' ''                dsTrialBalance.Tables(ostrTable).Rows.Add(drRow)
            ' ''                dsTrialBalance.Tables(ostrTable).AcceptChanges()
            ' ''            End If
            ' ''        End If
            ' ''    End If
            ' ''End If

            Session("DS_TrialBal") = dsTrialBalance
            sb_LoadReport()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Try
            'Report is kept in Session("TB_Report") for paging - do not dispose it here
            'crReportDocument.Close()
            'crReportDocument.Dispose()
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
        chkBranchWise.Checked = False
        chkHideZeroValues.Checked = True
        chkDetailed.Checked = False
        Session("DS_TrialBal") = Nothing
        Session("TB_Report") = Nothing
        crReportDocument = Nothing
        chkRepOpBalance.Checked = False
        chkDetailed.Checked = False
        crvBalanceSheet.ReportSource = Nothing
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
End Class