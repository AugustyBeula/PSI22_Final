Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine
Partial Class FA_Reports_RP_FA_ConsolidatedSummary
    Inherits System.Web.UI.Page

    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim strparam As String
    Dim crReportDocument As New ReportDocument()
    Dim ReportFileName As String
    Dim dsConsolidated As New DS_FA_ConsolidatedSummary
    Dim strfinyear As String
    Dim strCompAddress As String = ""
    Dim strPhone1 As String = ""
    Dim strFax As String = ""
    Dim strEmail As String = ""
    Dim strTIN As String = ""
    Dim strSQL As String
    Dim ostrdateTime As String
    Dim odteFrom As Date
    Dim odteTo As Date
    Dim dsBL As New DSBooksAndLedgers
    Dim strCST As String = ""
    Dim strPhone2 As String = ""
    Dim ds As New DataSet
    Dim Month As String

    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not IsPostBack Then
            'Fresh open of the page - drop any report left in Session from an earlier visit
            If Session("CS_Report") IsNot Nothing Then
                CType(Session("CS_Report"), ReportDocument).Close()
                CType(Session("CS_Report"), ReportDocument).Dispose()
            End If
            Session("CS_Report") = Nothing
        ElseIf Session("CS_Report") IsNot Nothing Then
            'Re-attach the same report kept in Session so the viewer keeps its current page while paging
            crvConsolidatedSummary.ReportSource = Session("CS_Report")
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

            Me.ClientScript.RegisterStartupScript(Me.GetType(), "test", "<script language='javascript'>RequestHandlerload();</script>")
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            Me.btnSearch.Attributes.Add("OnClick", "return fnValidate();")

            If Not Page.IsPostBack Then
                txtDateFrom.Value = hidFinStartDate.Value
                txtDateTo.Value = hidFinEndDate.Value

                sb_ModuleDet()
                ddlmonth.SelectedIndex = 0
                SetDefaultDate()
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
                ddlmonth.Focus()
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
        dbac.ModuleId = ModuleRights.ModuleEnumtype.FA_CONSOLIDATEDSUMMARY
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub

    Private Sub sb_FillCombo()
        Dim dsCombos As DataSet
        Dim alSQL As New ArrayList
        Dim alParam As New ArrayList
        Dim alTblNm As New ArrayList
        Try
            alSQL.Add("RP_FA_00006_S_LedgerTypes")
            alParam.Add("")
            alTblNm.Add("LedgerTypes")

            alSQL.Add("SP_FA_01041_S_Branch")
            alParam.Add("")
            alTblNm.Add("Branches")
            dsCombos = dbac.fn_sp_DataSetTblNm(alSQL, alParam, alTblNm)
            If Not dsCombos Is Nothing Then
                dbac.sb_SelectInAssign(cboLedgerTypes, "Name", "FA_LedgerTypeID", dsCombos.Tables("LedgerTypes"))
                dbac.sb_SelectInAssign(cboBranch, "Name", "FA_BranchID", dsCombos.Tables("Branches"))
                Dim lstLTItem As ListItem = cboLedgerTypes.Items.FindByValue("-1")
                Dim lstBrItem As ListItem = cboBranch.Items.FindByValue("-1")

                If Not lstLTItem Is Nothing Then
                    cboLedgerTypes.Items.Remove(lstLTItem)
                    lstLTItem.Text = "All"
                    cboLedgerTypes.Items.Insert(0, lstLTItem)
                End If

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
        Try
            Dim StrMonth As String = ""
            If Session("DS_Consolidated") Is Nothing Then Exit Sub

            dsConsolidated = Session("DS_Consolidated")

            If Not dsConsolidated Is Nothing Then

                ReportFileName = Server.MapPath(".") & "\rptFA_ConsolidatedSummary.rpt"
                strCompAddress = IIf(Session("strCompAddress") Is Nothing, "", Session("strCompAddress"))
                strPhone1 = IIf(Session("strPhone1") Is Nothing, "", Session("strPhone1"))
                strPhone2 = IIf(Session("strPhone2") Is Nothing, "", Session("strPhone2"))
                strFax = IIf(Session("strFax") Is Nothing, "", Session("strFax"))
                strTIN = IIf(Session("strTIN") Is Nothing, "", Session("strTIN"))
                strCST = IIf(Session("strCST") Is Nothing, "", Session("strCST"))

                Dim strFromDate, strToDate As String
                strFromDate = txtDateFrom.Value
                strToDate = txtDateTo.Value
                If strFromDate = "" Then strFromDate = hidFinStartDate.Value
                If strToDate = "" Then strToDate = hidFinEndDate.Value

                If ddlmonth.SelectedValue = "-1" Then
                    StrMonth = "All"
                Else
                    StrMonth = ddlmonth.SelectedItem.Text
                End If

                crReportDocument = New ReportDocument
                crReportDocument.Load(ReportFileName)
                crReportDocument.SetDataSource(dsConsolidated.Tables("dtConsolidatedSummary"))
                crReportDocument.SetParameterValue("compname", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
                crReportDocument.SetParameterValue("rpCompPhone", strPhone1)
                crReportDocument.SetParameterValue("rpCompPhone1", strPhone2)
                crReportDocument.SetParameterValue("rpCompFax", strFax)
                crReportDocument.SetParameterValue("rpCompTIN", strTIN)
                crReportDocument.SetParameterValue("rpCompCST", strCST)
                crReportDocument.SetParameterValue("rpDate", Format(CDate(strFromDate), "dd/MM/yyyy") & IIf(CDate(strFromDate) <> CDate(strToDate), " to " & Format(CDate(strToDate), "dd/MM/yyyy"), ""))
                crReportDocument.SetParameterValue("rpLedgerType", cboLedgerTypes.SelectedItem.Text)
                crReportDocument.SetParameterValue("rpBranch", cboBranch.SelectedItem.Text)
                crReportDocument.SetParameterValue("rpBranchID", IIf(cboBranch.SelectedValue = -1, "", cboBranch.SelectedValue))
                crReportDocument.SetParameterValue("Month", StrMonth)
                crvConsolidatedSummary.ReportSource = crReportDocument

                crvConsolidatedSummary.DataBind()
                'Keep this report in Session for paging; close the previous one first
                If Session("CS_Report") IsNot Nothing AndAlso Not Session("CS_Report") Is crReportDocument Then
                    CType(Session("CS_Report"), ReportDocument).Close()
                    CType(Session("CS_Report"), ReportDocument).Dispose()
                End If
                Session("CS_Report") = crReportDocument
                'crvConsolidatedSummary.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                'crvConsolidatedSummary.SeparatePages = False
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            Dim dsCompanyInfo As New DataSet
            strparam = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
            strparam &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(cboBranch.SelectedValue = -1, "", cboBranch.SelectedValue), 1)
            strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
            strparam &= dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDate, IIf(txtDateFrom.Value = "", hidFinStartDate.Value, txtDateFrom.Value), 1)
            strparam &= dbac.fn_concat("DateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDate, IIf(txtDateTo.Value = "", hidFinEndDate.Value, txtDateTo.Value), 1)
            strparam &= dbac.fn_concat("FA_LedgerTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(cboLedgerTypes.SelectedValue = -1, "", cboLedgerTypes.SelectedValue), 1)
            strparam &= dbac.fn_concat("HideZeroValues", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, chkHideZeroValues.Checked, 0)

            If Not dsConsolidated Is Nothing Then If dsConsolidated.Tables.Count > 0 Then dsConsolidated.Tables("dtConsolidatedSummary").Rows.Clear()
            dbac.fn_ReportDataSet("RP_FA_00005_ConsolidatedSummary", strparam, dsConsolidated, "dtConsolidatedSummary")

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

                            'If Not IsDBNull(.Rows(0)("Phone1")) Then Session("strPhone1") = .Rows(0)("Phone1")
                            'If Not IsDBNull(.Rows(0)("Phone2")) Then Session("strPhone2") = .Rows(0)("Phone2")
                            'If Not IsDBNull(.Rows(0)("Fax")) Then Session("strFax") = .Rows(0)("Fax")
                            'If Not IsDBNull(.Rows(0)("TIN")) Then Session("strTIN") = .Rows(0)("TIN")
                            'If Not IsDBNull(.Rows(0)("CST")) Then Session("strCST") = .Rows(0)("CST")

                        End With
                    End If
                End If
            End If

            Session("DS_Consolidated") = dsConsolidated
            sb_LoadReport()

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub


    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Try
            'Report is kept in Session("CS_Report") for paging - do not dispose it here
            'crReportDocument.Close()
            'crReportDocument.Dispose()

            GC.Collect()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub SetDefaultDate()
        odteFrom = "01-Apr-" & Session("FinYear")
        'If Year(CDate(ostrdateTime)) <> Session("FinYear") Then
        odteTo = "31-Mar-" & Session("FinYear") + 1
        'Else
        'odteTo = ostrdateTime
        'End If
        txtDateFrom.Value = odteFrom.ToString("dd-MMM-yyyy")
        txtDateTo.Value = odteTo.ToString("dd-MMM-yyyy")
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        txtDateFrom.Value = hidFinStartDate.Value
        txtDateTo.Value = hidFinEndDate.Value
        cboLedgerTypes.SelectedValue = -1
        cboBranch.SelectedValue = Session("BranchID")
        chkHideZeroValues.Checked = True
        ddlmonth.SelectedValue = "-1"
        Session("DS_Consolidated") = Nothing
        Session("CS_Report") = Nothing
        crReportDocument = Nothing
        crvConsolidatedSummary.ReportSource = Nothing
    End Sub

    Protected Sub ddlmonth_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlmonth.SelectedIndexChanged
        Try
            Dim strparam = ""
            Dim dsDate As New DataSet
            If UCase(ddlmonth.SelectedItem.Text) = UCase("Select") Then
                SetDefaultDate()
            Else
                Dim strdate As String = "01-" + ddlmonth.SelectedItem.Text + "-" + Session("FinYear").ToString
                strparam &= dbac.fn_concat("Ason", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strdate, 0)
                strSQL = "SP_20367_S_StartEndMonth"
                dsDate = dbac.fn_sp_DataSet(strSQL, strparam)
                txtDateFrom.Value = dsDate.Tables(0).Rows(0)("StartDate")
                txtDateTo.Value = dsDate.Tables(0).Rows(0)("EndDate")
            End If
            Session("CS_Report") = Nothing
            crvConsolidatedSummary.ReportSource = Nothing
            crvConsolidatedSummary.DataBind()
            ddlmonth.Focus()
        Catch ex As Exception

        End Try
    End Sub
End Class
