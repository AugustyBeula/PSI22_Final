Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine
Partial Class FA_Reports_RP_FA_ComparitiveProfitnLossAccount
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim strparam As String
    Dim crReportDocument As New ReportDocument()
    Dim ReportFileName As String
    Dim dsProfitnLoss As New DataSet
    Dim dtProfitnLoss_Compartive As New Ds_FA_ComparitiveProfitandLoss
    Dim strfinyear As String
    Dim strCompAddress As String = ""
    Dim strPhone1 As String = ""
    Dim strFax As String = ""
    Dim strEmail As String = ""
    Dim strTIN As String = ""
    Dim strCST As String = ""
    Dim strPhone2 As String = ""
    Dim ds As New DataSet
    Dim strSQL As String
    Dim ostrdateTime As String
    Dim odteFrom As Date
    Dim odteTo As Date
    Dim dsBL As New DSBooksAndLedgers
    Dim Month As String


    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not IsPostBack Then
            'Fresh open of the page - drop any report left in Session from an earlier visit
            If Session("CPL_Report") IsNot Nothing Then
                CType(Session("CPL_Report"), ReportDocument).Close()
                CType(Session("CPL_Report"), ReportDocument).Dispose()
            End If
            Session("CPL_Report") = Nothing
        ElseIf Session("CPL_Report") IsNot Nothing Then
            'Re-attach the same report kept in Session so the viewer keeps its current page while paging
            crvProfitnLoss.ReportSource = Session("CPL_Report")
        End If
    End Sub

    'Keep the just-built report in Session for paging; close the previous one first
    Private Sub KeepReportInSession()
        If Session("CPL_Report") IsNot Nothing AndAlso Not Session("CPL_Report") Is crReportDocument Then
            CType(Session("CPL_Report"), ReportDocument).Close()
            CType(Session("CPL_Report"), ReportDocument).Dispose()
        End If
        Session("CPL_Report") = crReportDocument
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
            hidCurrDt.Value = dbac.fn_LocalDt(Session("timeoffset"))
            If Not Session("FinYear") Is Nothing Then
                hidFinStartDate.Value = Format(DateSerial(Session("FinYear"), 4, 1), "dd-MMM-yyyy")
                hidFinEndDate.Value = Format(DateSerial(Session("FinYear") + 1, 3, 31), "dd-MMM-yyyy")
            End If
            Me.btnSearch.Attributes.Add("OnClick", "return btnSearchBLFinYear_Click();")
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "test", "<script language='javascript'>RequestHandlerload();</script>")
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            If Not Page.IsPostBack Then
                txtDateFrom.Value = hidFinStartDate.Value
                txtDateTo.Value = hidFinEndDate.Value
                sb_ModuleDet()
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
            Else
                'Report is re-attached in Page_Init - do not rebuild here (rebuilding reset paging to page 1)
                'If chkDetailed.Checked = True Then
                '    sb_LoadReport_Detail()
                'Else
                '    sb_LoadReportMaster()
                'End If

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
        dbac.ModuleId = ModuleRights.ModuleEnumtype.ComparitiveProfitLoss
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
            alSQL.Add("SP_FA_01042_S_LedgerGroup")
            alParam.Add("")
            alTblNm.Add("LedgerGroup")
            dsCombos = dbac.fn_sp_DataSetTblNm(alSQL, alParam, alTblNm)
            If Not dsCombos Is Nothing Then
                dbac.sb_SelectInAssign(cboBranch, "Name", "FA_BranchID", dsCombos.Tables("Branches"))
                Dim lstBrItem As ListItem = cboBranch.Items.FindByValue("-1")
                If Not lstBrItem Is Nothing Then
                    cboBranch.Items.Remove(lstBrItem)
                    lstBrItem.Text = "All"
                    cboBranch.Items.Insert(0, lstBrItem)
                End If
                dbac.sb_SelectInAssign(cboLedgerGroup, "Name", "FA_LedgerID", dsCombos.Tables("LedgerGroup"))
                Dim lstLedgergrpItem As ListItem = cboLedgerGroup.Items.FindByValue("-1")
                If Not lstLedgergrpItem Is Nothing Then
                    cboLedgerGroup.Items.Remove(lstLedgergrpItem)
                    lstLedgergrpItem.Text = "All"
                    cboLedgerGroup.Items.Insert(0, lstLedgergrpItem)
                End If
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_LoadReportMaster()
        Try
            Dim StrMonth As String = ""
            Dim dsPL As New Ds_FA_ComparitiveProfitandLoss
            If Session("dsPL") Is Nothing Then Exit Sub
            dsPL = Session("dsPL")
            Dim strFromDate, strToDate As String
            strFromDate = txtDateFrom.Value
            strToDate = txtDateTo.Value
            If strFromDate = "" Then strFromDate = hidFinStartDate.Value
            If strToDate = "" Then strToDate = hidFinEndDate.Value
            If chkHideZeroValues.Checked = True Then
                ReportFileName = Server.MapPath(".") & "\rptFA_ComparitiveProfitnLossAcc_YearWise.rpt"
            Else
                ReportFileName = Server.MapPath(".") & "\rptFA_ComparitiveProfitnLossAcc_YearWise_New.rpt"
            End If
            strCompAddress = IIf(Session("strCompAddress") Is Nothing, "", Session("strCompAddress"))
            strPhone1 = IIf(Session("strPhone1") Is Nothing, "", Session("strPhone1"))
            strPhone2 = IIf(Session("strPhone2") Is Nothing, "", Session("strPhone2"))
            strFax = IIf(Session("strFax") Is Nothing, "", Session("strFax"))
            strTIN = IIf(Session("strTIN") Is Nothing, "", Session("strTIN"))
            strCST = IIf(Session("strCST") Is Nothing, "", Session("strCST"))
            crReportDocument = New ReportDocument
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(dsPL.Tables("dtPnLBr"))
            crReportDocument.SetParameterValue("compname", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
            crReportDocument.SetParameterValue("rpCompPhone", strPhone1)
            crReportDocument.SetParameterValue("rpCompPhone1", strPhone2)
            crReportDocument.SetParameterValue("rpCompFax", strFax)
            crReportDocument.SetParameterValue("rpCompTIN", strTIN)
            crReportDocument.SetParameterValue("rpCompCST", strCST)
            SetParamValue("rpFromDateddMMMyyyy", txtDateFrom.Value, CDate(strFromDate))
            SetParamValue("rpToDateddMMMyyyy", txtDateTo.Value, CDate(strToDate))
            crReportDocument.SetParameterValue("rpBranchID", IIf(cboBranch.SelectedValue = -1, "", cboBranch.SelectedValue))
            crReportDocument.SetParameterValue("rpHideZeroValues", chkHideZeroValues.Checked)
            crReportDocument.SetParameterValue("rpIsOpening", 0)
            crReportDocument.SetParameterValue("rpBranchName", cboBranch.SelectedItem.Text)
            crReportDocument.SetParameterValue("rpBranch", cboBranch.SelectedItem.Text)
            crReportDocument.SetParameterValue("rpDate", Format(CDate(strFromDate), "dd/MM/yyyy") & IIf(CDate(strFromDate) <> CDate(strToDate), " to " & Format(CDate(strToDate), "dd/MM/yyyy"), ""))
            If CDate(txtDateFrom.Value) = CDate(txtDateTo.Value) Then
                crReportDocument.SetParameterValue("rpRepTitle", "Comparitive Profit and Loss Account On " & Format(CDate(txtDateFrom.Value), "dd/MM/yyyy"))
            Else
                crReportDocument.SetParameterValue("rpRepTitle", "Comparitive Profit and Loss Account For The Period " & Format(CDate(txtDateFrom.Value), "dd/MM/yyyy") & " - " & Format(CDate(txtDateTo.Value), "dd/MM/yyyy"))
            End If
            crvProfitnLoss.ReportSource = crReportDocument
            crvProfitnLoss.DataBind()
            KeepReportInSession()
            'crvProfitnLoss.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
            'crvProfitnLoss.SeparatePages = False
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub PrepareCompInfo()
        'Company Info
        Dim dsCompanyInfo As New DataSet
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
        If chkDetailed.Checked Then
            sb_LoadReport_Detail()
        Else
            sb_LoadReportMaster()
        End If

    End Sub


    Private Sub FillDataSet_Master()
        Dim alParam As New ArrayList
        Dim alTblNm As New ArrayList
        Dim dsCompanyInfo As New DataSet
        Dim dtPnLBr As New Ds_FA_ComparitiveProfitandLoss

        Dim IntFrYear As Integer
        Dim intfromFinYear As Integer = CDate(txtDateFrom.Value).Year
        Dim inttoFinYear As Integer = CDate(txtDateTo.Value).Year
        Dim intFromDateMon As Integer = CDate(txtDateFrom.Value).Month
        Dim IntFromDay As Integer = CDate(txtDateFrom.Value).Day
        Dim intTODateMon As Integer = CDate(txtDateTo.Value).Month
        Dim IntToDay As Integer = CDate(txtDateTo.Value).Day
        Dim sFromDate As String = ""
        Dim sToDate As String = ""
        Dim DateFrom As String = ""
        Dim DateTo As String = ""


        If intFromDateMon <= 3 Then
            'intfromFinYear = intfromFinYear - 1
        End If
        If intTODateMon <= 3 Then
            inttoFinYear = inttoFinYear - 1
        End If
        Dim intYearDiff As Integer = inttoFinYear - intfromFinYear
        Dim intIndex As Integer
        Dim intFromNoofdays As Integer = CDate(txtDateFrom.Value).Day
        Dim intToNoofDays As Integer = CDate(txtDateTo.Value).Day
        Dim NoofDay As Integer = Date.DaysInMonth(intfromFinYear + 1, 3)

        sFromDate = Format(DateSerial(intfromFinYear, intFromDateMon, CDate(txtDateFrom.Value).Day), "dd-MMM-yyyy")

        If intTODateMon <= 3 Then
            inttoFinYear = inttoFinYear + 1
        End If
        sToDate = Format(DateSerial(inttoFinYear, intTODateMon, intToNoofDays), "dd-MMM-yyyy")


        For intIndex = 0 To intYearDiff
            IntFrYear = intfromFinYear + intIndex
            strparam = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
            strparam &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(cboBranch.SelectedValue = -1, "", cboBranch.SelectedValue), 1)
            strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IntFrYear, 1)
            strparam &= dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDate, sFromDate, 1)
            If intYearDiff <> intIndex Then
                sToDate = Format(DateSerial(intfromFinYear + (intIndex + 1), 3, NoofDay), "dd-MMM-yyyy")
            End If
            strparam &= dbac.fn_concat("DateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDate, sToDate, 1)
            strparam &= dbac.fn_concat("HideZeroValues", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, "", 1)
            strparam &= dbac.fn_concat("IsOpening", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
            strparam &= dbac.fn_concat("LedgerGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(cboLedgerGroup.SelectedValue = -1, "", cboLedgerGroup.SelectedValue), 0)
            dbac.fn_ReportDataSet("RP_FA_10064_ComparitiveProfitAndLossYearWise", strparam, dtPnLBr, "dtPnLBr", 120)
            sFromDate = Format(DateSerial(intfromFinYear + (intIndex + 1), intFromDateMon, 1), "dd-MMM-yyyy")
            sToDate = Format(DateSerial(intfromFinYear + (intIndex + 2), intTODateMon, intToNoofDays), "dd-MMM-yyyy")

        Next
        Session("dsPL") = dtPnLBr
    End Sub
    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            If chkDetailed.Checked = True Then
                FillDataSet_Detail()
            Else
                FillDataSet_Master()
            End If

            PrepareCompInfo()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Try
            'Report is kept in Session("CPL_Report") for paging - do not dispose it here
            'crReportDocument.Close()
            'crReportDocument.Dispose()
            GC.Collect()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub SetDefaultDate()
        odteFrom = "01-Apr-" & Session("FinYear")
        ''If Year(CDate(ostrdateTime)) <> Session("FinYear") Then
        'odteTo = "31-Mar-" & Session("FinYear") + 1
        ''Else
        ''odteTo = ostrdateTime
        ''End If
        'txtDateFrom.Value = odteFrom.ToString("dd-MMM-yyyy")
        'txtDateTo.Value = odteTo.ToString("dd-MMM-yyyy")

        Dim dtTodayDate As Date
        dtTodayDate = dbac.fn_LocalDt(Session("offset"))

        If dtTodayDate >= hidFinStartDate.Value And dtTodayDate <= hidFinEndDate.Value Then
            txtDateTo.Value = Format(dtTodayDate, "dd-MMM-yyyy")
            hidDefaultEndDate.Value = Format(dtTodayDate, "dd-MMM-yyyy")
        Else
            txtDateTo.Value = hidFinEndDate.Value
            hidDefaultEndDate.Value = hidFinEndDate.Value
        End If
    End Sub
    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        txtDateFrom.Value = hidFinStartDate.Value
        txtDateTo.Value = hidFinEndDate.Value
        cboBranch.SelectedValue = Session("BranchID")
        cboBranch.Enabled = True
        chkHideZeroValues.Checked = True
        chkDetailed.Checked = False
        SetDefaultDate()
        Session("DS_ProfitnLoss") = Nothing
        Session("CPL_Report") = Nothing
        crReportDocument = Nothing
        crvProfitnLoss.ReportSource = Nothing
        Session("dsPL_Comparitive") = Nothing
        lblerrmsg.Text = ""
        cboLedgerGroup.SelectedValue = "-1"
    End Sub
    Private Sub FillDataSet_Detail()
        Dim alParam As New ArrayList
        Dim alTblNm As New ArrayList
        Dim dsCompanyInfo As New DataSet
        Dim dtProfitnLoss_Compartive As New Ds_FA_ComparitiveProfitandLoss
        Dim IntFrYear As Integer
        Dim intfromFinYear As Integer = CDate(txtDateFrom.Value).Year
        Dim inttoFinYear As Integer = CDate(txtDateTo.Value).Year
        Dim intFromDateMon As Integer = CDate(txtDateFrom.Value).Month
        Dim intTODateMon As Integer = CDate(txtDateTo.Value).Month
        Dim NoofDay As Integer = Date.DaysInMonth(intfromFinYear + 1, 3)
        Dim intFromNoofdays As Integer = CDate(txtDateFrom.Value).Day
        Dim intToNoofDays As Integer = CDate(txtDateTo.Value).Day

        Dim sFromDate As String = ""
        Dim sToDate As String = ""
        If intFromDateMon <= 3 Then
            'intfromFinYear = intfromFinYear - 1
        End If
        If intTODateMon <= 3 Then
            inttoFinYear = inttoFinYear - 1
        End If
        Dim intYearDiff As Integer = inttoFinYear - intfromFinYear
        Dim intIndex As Integer

        sFromDate = Format(DateSerial(intfromFinYear, intFromDateMon, CDate(txtDateFrom.Value).Day), "dd-MMM-yyyy")

        If intTODateMon <= 3 Then
            inttoFinYear = inttoFinYear + 1
        End If
        sToDate = Format(DateSerial(inttoFinYear, intTODateMon, intToNoofDays), "dd-MMM-yyyy")

        For intIndex = 0 To intYearDiff
            IntFrYear = intfromFinYear + intIndex
            If intFromDateMon <= 3 Then
                IntFrYear = IntFrYear - 1
            End If
            strparam = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
            strparam &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(cboBranch.SelectedValue = -1, "", cboBranch.SelectedValue), 1)
            strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IntFrYear, 1)
            strparam &= dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDate, sFromDate, 1)
            If intYearDiff <> intIndex Then
                sToDate = Format(DateSerial(intfromFinYear + (intIndex + 1), 3, NoofDay), "dd-MMM-yyyy")
            End If
            strparam &= dbac.fn_concat("DateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDate, sToDate, 1)
            strparam &= dbac.fn_concat("HideZeroValues", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, "", 1)
            strparam &= dbac.fn_concat("IsOpening", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)
            If cboLedgerGroup.SelectedValue = -1 Then
                dbac.fn_ReportDataSet("RP_FA_10065_ComparitiveProfitAndLossYearWiseDetail", strparam, dtProfitnLoss_Compartive, "dtProfitnLoss_Compartive", 120)
            End If
            'dbac.fn_ReportDataSet("RP_FA_10065_ComparitiveProfitAndLossYearWiseDetail", strparam, dtProfitnLoss_Compartive, "dtProfitnLoss_Compartive", 120)
            sFromDate = Format(DateSerial(intfromFinYear + (intIndex + 1), intFromDateMon, 1), "dd-MMM-yyyy")
            sToDate = Format(DateSerial(intfromFinYear + (intIndex + 2), intTODateMon, intToNoofDays), "dd-MMM-yyyy")
        Next
        Session("dsPL_Comparitive") = dtProfitnLoss_Compartive
        If cboLedgerGroup.SelectedValue <> -1 Then
            sb_FillDataSetDetailLedgerGroup()
        End If
    End Sub
    Private Sub sb_LoadReport_Detail()
        Dim StrMonth As String = ""
        Dim dtProfitnLoss_Compartive As New Ds_FA_ComparitiveProfitandLoss

        Try
            If Session("dsPL_Comparitive") Is Nothing Then Exit Sub
            dtProfitnLoss_Compartive = Session("dsPL_Comparitive")

            If chkHideZeroValues.Checked = True Then
                ReportFileName = Server.MapPath(".") & "\rptFA_ComparitiveProfitnLossAccountYearwise_Detail_New.rpt"
                If cboLedgerGroup.SelectedValue <> -1 Then
                    ReportFileName = Server.MapPath(".") & "\rptFA_ComparitiveProfitnLossAccountYearwise_Detail_NewLG.rpt"
                End If
            Else
                ReportFileName = Server.MapPath(".") & "\rptFA_ComparitiveProfitnLossAccountYearwise_Detail.rpt"
                ReportFileName = Server.MapPath(".") & "\rptFA_ComparitiveProfitnLossAccountYearwise_Detail_NewLG.rpt"
            End If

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



            crReportDocument = New ReportDocument
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Compartive"))

            crReportDocument.SetParameterValue("compname", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
            crReportDocument.SetParameterValue("rpCompPhone", strPhone1)
            crReportDocument.SetParameterValue("rpCompPhone1", strPhone2)
            crReportDocument.SetParameterValue("rpCompFax", strFax)
            crReportDocument.SetParameterValue("rpCompTIN", strTIN)
            crReportDocument.SetParameterValue("rpCompCST", strCST)
            SetParamValue("rpFromDateddMMMyyyy", txtDateFrom.Value, CDate(strFromDate))
            SetParamValue("rpToDateddMMMyyyy", txtDateTo.Value, CDate(strToDate))
            crReportDocument.SetParameterValue("rpBranchID", IIf(cboBranch.SelectedValue = -1, "", cboBranch.SelectedValue))
            crReportDocument.SetParameterValue("rpHideZeroValues", chkHideZeroValues.Checked)
            crReportDocument.SetParameterValue("rpBranchName", "")
            crReportDocument.SetParameterValue("rpIsOpening", 0)
            crReportDocument.SetParameterValue("rpBranch", cboBranch.SelectedItem.Text)
            crReportDocument.SetParameterValue("rpDate", Format(CDate(strFromDate), "dd/MM/yyyy") & IIf(CDate(strFromDate) <> CDate(strToDate), " to " & Format(CDate(strToDate), "dd/MM/yyyy"), ""))


            If CDate(txtDateFrom.Value) = CDate(txtDateTo.Value) Then
                crReportDocument.SetParameterValue("rpRepTitle", "Profit and Loss Account On " & Format(CDate(txtDateFrom.Value), "dd/MM/yyyy"))
            Else
                crReportDocument.SetParameterValue("rpRepTitle", "Profit and Loss Account For The Period " & Format(CDate(txtDateFrom.Value), "dd/MM/yyyy") & " - " & Format(CDate(txtDateTo.Value), "dd/MM/yyyy"))
            End If
            crReportDocument.SetParameterValue("rpLedgergroup", cboLedgerGroup.SelectedValue)

            crvProfitnLoss.ReportSource = crReportDocument

            crvProfitnLoss.DataBind()
            KeepReportInSession()
            'crvProfitnLoss.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
            'crvProfitnLoss.SeparatePages = False
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_FillDataSetDetailLedgerGroup()
        Try
            Dim alParam As New ArrayList
            Dim alTblNm As New ArrayList
            Dim dsCompanyInfo As New DataSet
            Dim dtProfitnLoss_Compartive As New Ds_FA_ComparitiveProfitandLoss
            Dim IntFrYear As Integer
            Dim intfromFinYear As Integer = CDate(txtDateFrom.Value).Year
            Dim inttoFinYear As Integer = CDate(txtDateTo.Value).Year
            Dim intFromDateMon As Integer = CDate(txtDateFrom.Value).Month
            Dim intTODateMon As Integer = CDate(txtDateTo.Value).Month
            Dim NoofDay As Integer = Date.DaysInMonth(intfromFinYear + 1, 3)
            Dim intFromNoofdays As Integer = CDate(txtDateFrom.Value).Day
            Dim intToNoofDays As Integer = CDate(txtDateTo.Value).Day
            Dim dsTemp As New Ds_FA_ComparitiveProfitandLoss
            Dim dtTemp As New DataTable


            Dim sFromDate As String = ""
            Dim sToDate As String = ""
            If intFromDateMon <= 3 Then
                'intfromFinYear = intfromFinYear - 1
            End If
            If intTODateMon <= 3 Then
                inttoFinYear = inttoFinYear - 1
            End If
            Dim intYearDiff As Integer = inttoFinYear - intfromFinYear
            Dim intIndex As Integer

            sFromDate = Format(DateSerial(intfromFinYear, intFromDateMon, CDate(txtDateFrom.Value).Day), "dd-MMM-yyyy")

            If intTODateMon <= 3 Then
                inttoFinYear = inttoFinYear + 1
            End If
            sToDate = Format(DateSerial(inttoFinYear, intTODateMon, intToNoofDays), "dd-MMM-yyyy")
            dtTemp.Columns.Add("Sno")
            dtTemp.Columns.Add("FA_LedgerID")
            dtTemp.Columns.Add("LedgerName_Expenses")
            dtTemp.Columns.Add("Amount_Expenses")
            dtTemp.Columns.Add("Basic_FA_LedgerTypeID_Expenses")
            dtTemp.Columns.Add("IsGroup_Expenses")
            dtTemp.Columns.Add("Year")
            dtTemp.Columns.Add("CompanyID")
            dtTemp.Columns.Add("Sort")
            dtTemp.Columns.Add("Heading")
            dtTemp.Columns.Add("SerialNo")
            Dim ledgergroup As Integer = cboLedgerGroup.SelectedValue
            Dim R As DataRow = dtTemp.NewRow
            Dim cnt As Integer = 0
            For intIndex = 0 To intYearDiff
                IntFrYear = intfromFinYear + intIndex
                If intFromDateMon <= 3 Then
                    IntFrYear = IntFrYear - 1
                End If
                If intYearDiff <> intIndex Then
                    sToDate = Format(DateSerial(intfromFinYear + (intIndex + 1), 3, NoofDay), "dd-MMM-yyyy")
                End If
l:
                strparam = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
                strparam &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(cboBranch.SelectedValue = -1, "", cboBranch.SelectedValue), 1)
                strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IntFrYear, 1)
                strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, sToDate, 1)
                strparam &= dbac.fn_concat("FA_LedgerGroupID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ledgergroup, 1)
                strparam &= dbac.fn_concat("HideZeroValues", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1)
                strparam &= dbac.fn_concat("IsOpening", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                strparam &= dbac.fn_concat("IsTrialBalance", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 0, 0)
                dbac.fn_ReportDataSet("RP_FA_00021_LedgerBalances_Yearwise", strparam, dtProfitnLoss_Compartive, "dtProfitnLoss_Compartive")

                If Not dtProfitnLoss_Compartive Is Nothing Then
                    If dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Compartive").Rows.Count > 0 Then

                        For i As Integer = cnt To dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Compartive").Rows.Count - 1

                            If dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Compartive").Rows(i)("IsGroup_Expenses") = 1 Then


                                ledgergroup = dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Compartive").Rows(i)("FA_LedgerID")
                                cnt = i + 1
                                GoTo l
                            Else
                                ledgergroup = cboLedgerGroup.SelectedValue
                            End If
                        Next



                    End If

                End If
                sFromDate = Format(DateSerial(intfromFinYear + (intIndex + 1), intFromDateMon, 1), "dd-MMM-yyyy")
                sToDate = Format(DateSerial(intfromFinYear + (intIndex + 2), intTODateMon, intToNoofDays), "dd-MMM-yyyy")
            Next
            'Dim parent As Integer = ds.Tables(0).Rows(0)("Sort")
            Dim sum As Decimal = 0
            For inti = 0 To dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Compartive").Rows.Count - 1
                If dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Compartive").Rows(inti)("Sort") = cboLedgerGroup.SelectedValue Then
                    'sum = sum + dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Compartive").Rows(inti)("Amount_Expenses")
                    R = dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Compartive").NewRow

                    R("Sno") = 0
                    R("FA_LedgerID") = cboLedgerGroup.SelectedValue
                    R("LedgerName_Expenses") = cboLedgerGroup.SelectedItem.Text
                    R("Amount_Expenses") = dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Compartive").Rows(inti)("Amount_Expenses")
                    R("Basic_FA_LedgerTypeID_Expenses") = 0
                    R("IsGroup_Expenses") = 1
                    R("Year") = dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Compartive").Rows(inti)("Year")
                    R("CompanyID") = Session("companyid")
                    R("Sort") = cboLedgerGroup.SelectedValue
                    R("Heading") = "Expenses"
                    R("SerialNo") = 0
                    dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Compartive").Rows.Add(R)
                    dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Compartive").AcceptChanges()
                End If
            Next
           
            'For inti As Integer = 1 To ds.Tables(0).Rows.Count - 1
            '    If parent = ds.Tables(0).Rows(inti)("Sort") Then
            '        R = dtTemp.NewRow
            '        R("Sno") = ds.Tables(0).Rows(inti)("Sno")
            '        R("FA_LedgerID") = ds.Tables(0).Rows(inti)("FA_LedgerID")
            '        R("LedgerName_Expenses") = ds.Tables(0).Rows(inti)("LedgerName_Expenses")
            '        R("Amount_Expenses") = ds.Tables(0).Rows(inti)("Amount_Expenses")
            '        R("Basic_FA_LedgerTypeID_Expenses") = ds.Tables(0).Rows(inti)("Basic_FA_LedgerTypeID_Expenses")
            '        R("IsGroup_Expenses") = ds.Tables(0).Rows(inti)("IsGroup_Expenses")
            '        R("Year") = ds.Tables(0).Rows(inti)("Year")
            '        R("CompanyID") = ds.Tables(0).Rows(inti)("CompanyID")
            '        R("Sort") = ds.Tables(0).Rows(inti)("Sort")
            '        R("Heading") = ds.Tables(0).Rows(inti)("Heading")
            '        dtTemp.Rows.Add(R)
            '    End If
            'Next

            Dim dt As DataTable = dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Compartive")
            For intLoop = 0 To dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Compartive").Rows.Count - 2
                If dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Compartive").Rows(intLoop)("IsGroup_Expenses") = 1 Then

                    dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Compartive").Rows(intLoop)("Sno") = 0
                End If
                Dim drRow() As DataRow
                drRow = dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Compartive").Select("Sort = " & dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Compartive").Rows(intLoop)("FA_LedgerID") & " AND  IsGroup_Expenses =0")
                If drRow.Length > 0 Then
                    For intdr As Integer = 0 To drRow.Length - 1
                        drRow(intdr)("Sno") = 0
                        drRow(intdr)("LedgerName_Expenses") = drRow(intdr)("LedgerName_Expenses")
                        dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Compartive").AcceptChanges()
                    Next

                End If
            Next
            Dim dv As DataView
            dv = dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Compartive").DefaultView
            dv.Sort = "Sno,Fa_LedgerID ASC"


            For inti As Integer = 0 To dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Compartive").Rows.Count - 1
                dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Compartive").Rows(inti)("SerialNo") = inti + 1
            Next

            dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Compartive").AcceptChanges()
            Session("dsPL_Comparitive") = dtProfitnLoss_Compartive

        Catch ex As Exception

        End Try
    End Sub
End Class
