Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine
Partial Class FA_Reports_RP_FA_Outstandings
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim strparam As String
    Dim strBranch As String
    Dim strledger As String
    Dim strcusGrpLed As String
    Dim strOrderBy As String
    Dim crReportDocument As New ReportDocument()
    Dim ReportFileName As String
    Dim dsOutstanding As New DS_FA_Outstandings
    Dim strfinyear As String
    Dim strCompAddress As String = ""
    Dim ds As New DataSet

    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not IsPostBack Then
            'Fresh open of the page - drop any report left in Session from an earlier visit
            If Session("OS_Report") IsNot Nothing Then
                CType(Session("OS_Report"), ReportDocument).Close()
                CType(Session("OS_Report"), ReportDocument).Dispose()
            End If
            Session("OS_Report") = Nothing
        ElseIf Session("OS_Report") IsNot Nothing Then
            'Re-attach the same report kept in Session so the viewer keeps its current page while paging
            crvOutstandings.ReportSource = Session("OS_Report")
        End If
    End Sub

    'Date / DateTime parameters must get a real Date value, otherwise Crystal re-prompts ("Enter Values") on paging
    Private Sub SetParamValue(ByVal strName As String, ByVal oValue As Object)
        Dim kind As CrystalDecisions.Shared.ParameterValueKind = crReportDocument.DataDefinition.ParameterFields(strName).ParameterValueKind
        If (kind = CrystalDecisions.Shared.ParameterValueKind.DateParameter Or kind = CrystalDecisions.Shared.ParameterValueKind.DateTimeParameter) AndAlso IsDate(oValue) Then
            crReportDocument.SetParameterValue(strName, CDate(oValue))
        Else
            crReportDocument.SetParameterValue(strName, oValue)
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
            'Me.RegisterStartupScript("txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            Me.btnSearch.Attributes.Add("OnClick", "return fnValidate();")

            'usrctrlCustomer.UsrCtrlValue = hidCusGroupLedgerID.Value
            usrctrlCustomer.UsrCtrlText = hidCusGroupLedger.Value
            usrctrlCustomer.UsrCtrl_AcceptChanges()
            If Not Page.IsPostBack Then
                'txtDateFrom.Value = hidFinEndDate.Value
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
        dbac.ModuleId = ModuleRights.ModuleEnumtype.FA_OUTSTANDINGS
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
            If Session("DS_OutStandings") Is Nothing Then Exit Sub

            dsOutstanding = Session("DS_OutStandings")

            If Not dsOutstanding Is Nothing Then

                ReportFileName = Server.MapPath(".") & "\rptFA_Outstandings.rpt"
                strCompAddress = IIf(Session("strCompAddress") Is Nothing, "", Session("strCompAddress"))

                Dim strDate As String = txtDateFrom.Value
                If strDate = "" Then strDate = hidFinEndDate.Value
                strBranch = "Branch: " & cboBranch.SelectedItem.Text
                If txtLedger.Text = "" Then
                    strledger = ""
                ElseIf txtLedger.Text <> "" Then
                    strledger = "Ledger: " & txtLedger.Text
                End If
                If hidCusGroupLedger.Value = "" Then
                    strcusGrpLed = ""
                ElseIf hidCusGroupLedger.Value <> "" Then
                    strcusGrpLed = "Customer Group: " & hidCusGroupLedger.Value
                End If
                If cboOrderBy.SelectedItem.Text <> "" Then
                    strOrderBy = "Order By: " & cboOrderBy.SelectedItem.Text
                End If
                crReportDocument = New ReportDocument
                crReportDocument.Load(ReportFileName)
                crReportDocument.SetDataSource(dsOutstanding.Tables("dtOutstandings"))
                crReportDocument.SetParameterValue("compname", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
                SetParamValue("rpDate", Format(CDate(strDate), "dd-MMM-yyyy"))
                crReportDocument.SetParameterValue("rpBranchID", IIf(cboBranch.SelectedValue = -1, "", cboBranch.SelectedValue))
                crReportDocument.SetParameterValue("rpBranchName", strBranch)
                crReportDocument.SetParameterValue("rpShow", IIf(cboShow.SelectedValue = -1, "", cboShow.SelectedItem.Text))
                crReportDocument.SetParameterValue("rpLedgerGroup", IIf(cboLedgerGroup.SelectedValue = -1, "", cboLedgerGroup.SelectedItem.Text))
                crReportDocument.SetParameterValue("rpOutstandings", cboOutstandings.SelectedItem.Text)
                SetParamValue("rpPrintDateTime", dbac.fn_LocalDtTime(Session("Offset")))
                crReportDocument.SetParameterValue("rpCustomergroup", strcusGrpLed)
                crReportDocument.SetParameterValue("rpledger", strledger)
                crReportDocument.SetParameterValue("rpOrderBy", strOrderBy)
                crvOutstandings.ReportSource = crReportDocument
                crvOutstandings.DataBind()
                'Keep this report in Session for paging; close the previous one first
                If Session("OS_Report") IsNot Nothing AndAlso Not Session("OS_Report") Is crReportDocument Then
                    CType(Session("OS_Report"), ReportDocument).Close()
                    CType(Session("OS_Report"), ReportDocument).Dispose()
                End If
                Session("OS_Report") = crReportDocument
                'crvOutstandings.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                'crvOutstandings.SeparatePages = False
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
            strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
            strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, IIf(txtDateFrom.Value = "", hidFinEndDate.Value, txtDateFrom.Value), 1)
            strparam &= dbac.fn_concat("Basic_FA_LedgerTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, IIf(cboShow.SelectedValue = -1, "", cboShow.SelectedValue), 1)
            strparam &= dbac.fn_concat("Outstandings", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, cboOutstandings.SelectedValue, 1)
            strparam &= dbac.fn_concat("FA_LedgerGroupID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(cboLedgerGroup.SelectedValue = -1, "", cboLedgerGroup.SelectedValue), 1)
            strparam &= dbac.fn_concat("OrderBy", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, cboOrderBy.SelectedValue, 1)
            strparam &= dbac.fn_concat("IsOpening", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
            strparam &= dbac.fn_concat("ResultInTempTble", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, "", 1)
            strparam &= dbac.fn_concat("Ledger", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtLedger.Text.Trim, 1)
            strparam &= dbac.fn_concat("CustGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, hidCusGroupLedger.Value, 0)
            'strparam &= dbac.fn_concat("CustGroupID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidCusGroupLedgerID.Value, 0)
            dsOutstanding.Tables("dtOutstandings").Rows.Clear()
            dbac.fn_ReportDataSet("RP_FA_00023_Outstandings", strparam, dsOutstanding, "dtOutstandings")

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

            Session("DS_Outstandings") = dsOutstanding
            sb_LoadReport()

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Try
            'Report is kept in Session("OS_Report") for paging - do not dispose it here
            'crReportDocument.Close()
            'crReportDocument.Dispose()

            GC.Collect()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        'txtDateFrom.Value = hidFinEndDate.Value
        SetDefaultDate()
        cboBranch.SelectedValue = Session("BranchID")
        cboLedgerGroup.SelectedValue = -1
        cboOutstandings.SelectedValue = ">"
        cboShow.SelectedValue = -1
        cboOrderBy.SelectedValue = 1
        txtLedger.Text = ""
        'usrctrlCustomer.UsrCtrlValue = ""
        usrctrlCustomer.UsrCtrlText = ""
        usrctrlCustomer.UsrCtrl_AcceptChanges()
        Session("DS_Outstandings") = Nothing
        Session("OS_Report") = Nothing
        crReportDocument = Nothing
        crvOutstandings.ReportSource = Nothing
        lblerrmsg.Text = ""
    End Sub

    Protected Sub cboShow_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboShow.SelectedIndexChanged
        sbFillLedgerGroups()
    End Sub

    Private Sub SetDefaultDate()
        Dim dtTodayDate As Date
        dtTodayDate = dbac.fn_LocalDt(Session("offset"))


        If dtTodayDate >= hidFinStartDate.Value And dtTodayDate <= hidFinEndDate.Value Then
            txtDateFrom.Value = Format(dtTodayDate, "dd-MMM-yyyy")
        Else
            txtDateFrom.Value = hidFinEndDate.Value
        End If
    End Sub
End Class
