Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine
Partial Class FA_Reports_RP_FA_AgeingOutstandings_Billwise
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim strparam As String
    Dim crReportDocument As New ReportDocument()
    Dim ReportFileName As String
    Dim dsOutstanding As New DS_FA_AgeingOutStanding
    Dim strfinyear As String
    Dim strCompAddress As String = ""
    Dim ds As New DataSet

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            If Not Session("FinYear") Is Nothing Then
                hidFinStartDate.Value = Format(DateSerial(Session("FinYear"), 4, 1), "dd-MMM-yyyy")
                hidFinEndDate.Value = Format(DateSerial(Session("FinYear") + 1, 3, 31), "dd-MMM-yyyy")
            End If

            'usrctrlLedger.UsrCtrlText = hidLedger.Value
            'usrctrlLedger.UsrCtrlValue = hidLedgerID.Value

            Me.ClientScript.RegisterStartupScript(Me.GetType(), "test", "<script language='javascript'>RequestHandlerload();</script>")
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDate',ifFormat:'dd-M-y',button:'btndate',singleClick:false});</SCRIPT>")
            'Me.RegisterStartupScript("txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            Me.btnSearch.Attributes.Add("OnClick", "return fnValidate();")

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
                sbFillLedgerGroups()

                cboBranch.SelectedValue = Session("BranchID")
                If (Session("isSupervisor") = False) Then cboBranch.Enabled = False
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
        dbac.ModuleId = ModuleRights.ModuleEnumtype.FA_AGEINGOUTSTANDINGS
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

    Private Sub sbFillLedgerGroups()
        Dim dsCombos As DataSet
        Dim alSQL As New ArrayList
        Dim alParam As New ArrayList
        Dim alTblNm As New ArrayList
        Dim strParams As String = ""
        Try
            strParams = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
            strParams &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
            strParams &= dbac.fn_concat("LedgerGroupID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(cboShow.SelectedValue = -1, "", IIf(cboShow.SelectedValue = ModuleEnum.EnumBasicLedgerTypes.bltPayableParty, 5, 8)), 0)
            alSQL.Add("RP_FA_00024_OutstandingLedgerGroups")
            alParam.Add(strParams)
            alTblNm.Add("LedgerGroup")

            dsCombos = dbac.fn_sp_DataSetTblNm(alSQL, alParam, alTblNm)

            If Not dsCombos Is Nothing Then
                dbac.sb_SelectInAssign(cboLedgerGroup, "Name", "FA_LedgerID", dsCombos.Tables("LedgerGroup"))
                Dim lstLG As ListItem = cboLedgerGroup.Items.FindByValue("-1")

                If Not lstLG Is Nothing Then
                    cboLedgerGroup.Items.Remove(lstLG)

                    lstLG.Text = "All"
                    cboLedgerGroup.Items.Insert(0, lstLG)
                End If
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Private Sub sb_LoadReport()
        Try
            'Dim strParamShow As String = ""
            'Dim strParamBranch As String = ""
            'Dim strParamOutStanding As String = ""
            'Dim strParamLedgerGroup As String = ""
            'Dim strParamLedger As String = ""


            If Session("DS_AgeingOutStandings_New") Is Nothing Then Exit Sub

            dsOutstanding = Session("DS_AgeingOutStandings_New")

            If Not dsOutstanding Is Nothing Then

                If cboOrderBy.SelectedValue = 1 Then
                    ReportFileName = Server.MapPath(".") & "\rptFA_AgeingOutstandings_New.rpt"
                ElseIf cboOrderBy.SelectedValue = 2 Then
                    ReportFileName = Server.MapPath(".") & "\rptFA_AgeingOutstandings_AmtASC_New.rpt"
                Else
                    ReportFileName = Server.MapPath(".") & "\rptFA_AgeingOutstandings_AmtDesc_New.rpt"
                End If

                strCompAddress = IIf(Session("strCompAddress") Is Nothing, "", Session("strCompAddress"))

                Dim strDate As String = txtDate.Value
                If strDate = "" Then strDate = hidFinEndDate.Value

                crReportDocument.Load(ReportFileName)
                crReportDocument.SetDataSource(dsOutstanding.Tables("dtOutstandings"))
                crReportDocument.SetParameterValue("compname", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
                crReportDocument.SetParameterValue("rpDate", Format(CDate(strDate), "dd-MMM-yyyy"))
                crReportDocument.SetParameterValue("rpBranchID", IIf(cboBranch.SelectedValue = -1, "", cboBranch.SelectedValue))
                crReportDocument.SetParameterValue("rpBranchName", cboBranch.SelectedItem.Text)
                crReportDocument.SetParameterValue("rpShow", IIf(cboShow.SelectedValue = -1, "", cboShow.SelectedItem.Text))
                crReportDocument.SetParameterValue("rpLedgerGroup", IIf(cboLedgerGroup.SelectedValue = -1, "", cboLedgerGroup.SelectedItem.Text))
                crReportDocument.SetParameterValue("rpOutstandings", cboOutstandings.SelectedItem.Text)
                crReportDocument.SetParameterValue("rpPrintDateTime", dbac.fn_LocalDtTime(Session("Offset")))
                crvOutstandingsNew.ReportSource = crReportDocument
                crvOutstandingsNew.DataBind()
                'crvOutstandingsNew.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                'crvOutstandingsNew.SeparatePages = False
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Dim dsCompanyInfo As New DataSet
        Try
            strparam = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
            strparam &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(cboBranch.SelectedValue = -1, "", cboBranch.SelectedValue), 1)
            strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, IIf(txtDate.Value = "", hidFinEndDate.Value, txtDate.Value), 1)
            strparam &= dbac.fn_concat("Basic_FA_LedgerTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, IIf(cboShow.SelectedValue = -1, "", cboShow.SelectedValue), 1)
            strparam &= dbac.fn_concat("FA_LedgerGroupID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(cboLedgerGroup.SelectedValue = -1, "", cboLedgerGroup.SelectedValue), 1)
            strparam &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            strparam &= dbac.fn_concat("FA_LedgerName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtLedgerName.Text.Trim, 1)
            strparam &= dbac.fn_concat("Outstandings", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboOutstandings.SelectedValue, 0)

            dsOutstanding.Tables("dtOutstandings").Rows.Clear()
            'dbac.fn_ReportDataSet("RP_FA_00027_AgeingOutstanding_Nathan", strparam, dsOutstanding, "dtOutstandings")
            dbac.fn_ReportDataSet("RP_FA_00027_AgeingOutstanding_BRS_Nathan", strparam, dsOutstanding, "dtOutstandings")

            strparam = dbac.fn_concat("ID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("companyid"), 1)
            strparam &= dbac.fn_concat("IsBranch", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, IIf(cboBranch.SelectedValue = -1, 0, cboBranch.SelectedValue), 0)
            dsCompanyInfo = dbac.fn_sp_DataSet("RP_FA_00003_S_Companies", strparam)

            Session("strCompAddress") = Nothing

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

            Session("DS_AgeingOutStandings_New") = dsOutstanding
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
        cboLedgerGroup.SelectedValue = -1
        cboOutstandings.SelectedValue = 1
        cboShow.SelectedValue = -1
        cboOrderBy.SelectedValue = 1

        'usrctrlLedger.UsrCtrlText = ""
        'usrctrlLedger.UsrCtrlValue = ""

        txtLedgerName.Text = ""

        hidLedger.Value = ""
        hidLedgerID.Value = ""
        'usrctrlLedger.UsrCtrl_AcceptChanges()

        Session("DS_AgeingOutStandings_New") = Nothing
        crReportDocument = Nothing
        crvOutstandingsNew.ReportSource = Nothing
        lblerrmsg.Text = ""
    End Sub

    Protected Sub cboShow_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboShow.SelectedIndexChanged
        'usrctrlLedger.UsrCtrlText = ""
        'usrctrlLedger.UsrCtrlValue = ""
        txtLedgerName.Text = ""
        hidLedger.Value = ""
        hidLedgerID.Value = ""
        'usrctrlLedger.UsrCtrl_AcceptChanges()

        sbFillLedgerGroups()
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
