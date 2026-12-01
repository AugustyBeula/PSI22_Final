Imports System.Data
Imports DevExpress.XtraPrinting
Imports DevExpress.Web
Imports System.Globalization
Imports DB
Imports System.Web.Script.Serialization

Partial Class FA_Reports_RP_ComparativeProfitAndLossYearly_DevExp
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim strparam As String

    Dim ReportFileName As String
    Dim dsProfitnLoss As New DataSet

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
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            hidCurrDt.Value = dbac.fn_LocalDt(Session("timeoffset"))
            If Not Session("FinYear") Is Nothing Then
                Dim fyDates = GetFinancialYearDates(DateTime.Now)

                Dim startDate As Date = fyDates.Item1
                Dim endDate As Date = fyDates.Item2
                hidFinStartDate.Value = Format(DateSerial(Session("FinYear"), 4, 1), "dd-MMM-yyyy")
                hidFinEndDate.Value = Format(endDate, "dd-MMM-yyyy")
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
                Session("dsPLYearWiseDetail") = Nothing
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

                sb_LoadReport_Detail()


            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Function GetFinancialYearDates(ByVal inputDate As Date) As Tuple(Of Date, Date)

        Dim startDate As Date
        Dim endDate As Date

        If inputDate.Month >= 4 Then
            startDate = New Date(inputDate.Year, 4, 1)
            endDate = New Date(inputDate.Year + 1, 3, 31)
        Else
            startDate = New Date(inputDate.Year - 1, 4, 1)
            endDate = New Date(inputDate.Year, 3, 31)
        End If

        Return Tuple.Create(startDate, endDate)

    End Function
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


    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            lblerrmsg.Text = ""
            PnlMaster.Visible = True
            grd_year.AutoGenerateColumns = True
            grd_year.Columns.Clear()


            grd_year.ClearSort()
            grd_year.FilterExpression = ""
            grd_year.FilterExpression = String.Empty
            grd_year.DetailRows.CollapseAllRows()
            grd_year.PageIndex = 0

            For i = 0 To grd_year.Columns.Count - 1
                grd_year.Columns(i).Visible = True
                grd_year.FilterExpression = ""
                grd_year.Columns(i).VisibleIndex = i
            Next

            grd_year.DataSource = Nothing
            grd_year.DataBind()
            FillDataSet_Detail()
            sb_LoadReport_Detail()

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
        lblerrmsg.Text = ""
        txtDateFrom.Value = hidFinStartDate.Value
        txtDateTo.Value = hidFinEndDate.Value
        cboBranch.SelectedValue = Session("BranchID")
        cboBranch.Enabled = True
        chkHideZeroValues.Checked = True
        PnlMaster.Visible = False
        grd_year.AutoGenerateColumns = True
        grd_year.Columns.Clear()


        grd_year.ClearSort()
        grd_year.FilterExpression = ""
        grd_year.FilterExpression = String.Empty
        grd_year.DetailRows.CollapseAllRows()
        grd_year.PageIndex = 0

        For i = 0 To grd_year.Columns.Count - 1
            grd_year.Columns(i).Visible = True
            grd_year.FilterExpression = ""
            grd_year.Columns(i).VisibleIndex = i
        Next

        grd_year.DataSource = Nothing
        grd_year.DataBind()


        SetDefaultDate()
        Session("dsPLYearWiseDetail") = Nothing


        Session("dsPLYearWiseDetail") = Nothing
        lblerrmsg.Text = ""
        cboLedgerGroup.SelectedValue = "-1"
    End Sub
    Private Sub FillDataSet_Detail()
        Dim alParam As New ArrayList
        Dim alTblNm As New ArrayList
        Dim dsCompanyInfo As New DataSet
        Dim dtProfitnLoss_Compartive As New DataSet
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
        Session("dsPLYearWiseDetail") = Nothing
        If intFromDateMon <= 3 Then
            intfromFinYear = intfromFinYear - 1
        End If
        If intTODateMon <= 3 Then
            inttoFinYear = inttoFinYear - 1
        End If
        Dim intYearDiff As Integer = inttoFinYear - intfromFinYear
        Dim intIndex As Integer

        sFromDate = Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")
        If intTODateMon <= 3 Then
            inttoFinYear = inttoFinYear + 1
        End If
        sToDate = Format(DateSerial(inttoFinYear, intTODateMon, intToNoofDays), "dd-MMM-yyyy")

        For intIndex = 0 To intYearDiff
            IntFrYear = intfromFinYear + intIndex

            strparam = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
            strparam &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(cboBranch.SelectedValue = -1, "", cboBranch.SelectedValue), 1)
            strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IntFrYear, 1)


            If intYearDiff = 0 Then
                If IsDate(txtDateFrom.Value) Then
                    strparam &= dbac.fn_concat("FromDate", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDateFrom.Value), 1)
                Else
                    strparam &= dbac.fn_concat("FromDate", EnumDbtype.DbTypeDBDate, Date.Today.ToString("dd-MMM-yyyy"), 1)
                End If
            ElseIf intIndex = 0 Then
                If IsDate(txtDateFrom.Value) Then
                    strparam &= dbac.fn_concat("FromDate", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDateFrom.Value), 1)
                Else
                    strparam &= dbac.fn_concat("FromDate", EnumDbtype.DbTypeDBDate, Date.Today.ToString("dd-MMM-yyyy"), 1)
                End If
            ElseIf intIndex <> 0 And intYearDiff <> 0 Then
                sFromDate = "01-Apr-" & intfromFinYear + intIndex
                strparam &= dbac.fn_concat("FromDate", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", sFromDate), 1)
            End If


            If intIndex = intYearDiff Then
                If IsDate(txtDateTo.Value) Then
                    strparam &= dbac.fn_concat("ToDate", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDateTo.Value), 1)
                Else
                    strparam &= dbac.fn_concat("ToDate", EnumDbtype.DbTypeDBDate, Date.Today.ToString("dd-MMM-yyyy"), 1)
                End If
            Else
                sToDate = "31-Mar-" & intfromFinYear + intIndex + 1
                strparam &= dbac.fn_concat("ToDate", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", sToDate), 1)
            End If
            If chkHideZeroValues.Checked = True Then

                strparam &= dbac.fn_concat("HideZeroValues", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1)

            Else
                strparam &= dbac.fn_concat("HideZeroValues", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 0, 1)

            End If
            '  strparam &= dbac.fn_concat("HideZeroValues", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 0, 1)


            strparam &= dbac.fn_concat("IsOpening", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)
            If cboLedgerGroup.SelectedValue = -1 Then

                dbac.fn_ReportDataSet("RP_FA_10065_ComparitiveProfitAndLossYearWiseDetail_New", strparam, dtProfitnLoss_Compartive, "dtProfitnLoss_Yearly", 120)
            End If

        Next
        Session("dsPLYearWiseDetail") = dtProfitnLoss_Compartive
        If cboLedgerGroup.SelectedValue <> -1 Then
            sb_FillDataSetDetailLedgerGroup()
        End If
        createpivot()
    End Sub
    Private Sub sb_FillDataSetDetailLedgerGroup()
        Try
            Dim alParam As New ArrayList
            Dim alTblNm As New ArrayList
            Dim dsCompanyInfo As New DataSet
            Dim dtProfitnLoss_Compartive As New DataSet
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
                strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, sFromDate, 1)
                strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, sToDate, 1)
                strparam &= dbac.fn_concat("FA_LedgerGroupID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ledgergroup, 1)
                strparam &= dbac.fn_concat("HideZeroValues", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, "", 1)
                strparam &= dbac.fn_concat("IsOpening", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                strparam &= dbac.fn_concat("IsTrialBalance", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 0, 0)
                '     dbac.fn_ReportDataSet("RP_FA_00021_LedgerBalances_Yearwise", strparam, dtProfitnLoss_Compartive, "dtProfitnLoss_Yearly")
                dbac.fn_ReportDataSet("RP_FA_00021_LedgerBalances_Yearwise_DexExp", strparam, dtProfitnLoss_Compartive, "dtProfitnLoss_Yearly")

                'If Not dtProfitnLoss_Compartive Is Nothing Then
                '    If dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Yearly").Rows.Count > 0 Then

                '        For i As Integer = cnt To dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Yearly").Rows.Count - 1

                '            If dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Yearly").Rows(i)("IsGroup_Expenses") = 1 Then


                '                ledgergroup = dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Yearly").Rows(i)("FA_LedgerID")
                '                cnt = i + 1
                '                GoTo l
                '            Else
                '                ledgergroup = cboLedgerGroup.SelectedValue
                '            End If
                '        Next



                '    End If

                'End If
                sFromDate = Format(DateSerial(intfromFinYear + (intIndex + 1), intFromDateMon, 1), "dd-MMM-yyyy")
                sToDate = Format(DateSerial(intfromFinYear + (intIndex + 2), intTODateMon, intToNoofDays), "dd-MMM-yyyy")
            Next
            'Dim parent As Integer = ds.Tables(0).Rows(0)("Sort")
            Dim sum As Decimal = 0
            For inti = 0 To dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Yearly").Rows.Count - 1
                If dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Yearly").Rows(inti)("Sort") = cboLedgerGroup.SelectedValue Then
                    'sum = sum + dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Compartive").Rows(inti)("Amount_Expenses")
                    R = dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Yearly").NewRow

                    R("Sno") = 0
                    R("FA_LedgerID") = cboLedgerGroup.SelectedValue
                    R("LedgerName_Expenses") = cboLedgerGroup.SelectedItem.Text
                    R("Amount_Expenses") = dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Yearly").Rows(inti)("Amount_Expenses")
                    R("Basic_FA_LedgerTypeID_Expenses") = 0
                    R("IsGroup_Expenses") = 1
                    R("Year") = dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Yearly").Rows(inti)("Year")
                    R("CompanyID") = Session("companyid")
                    R("Sort") = cboLedgerGroup.SelectedValue
                    R("Heading") = "Expenses"
                    R("SerialNo") = 0
                    dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Yearly").Rows.Add(R)
                    dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Yearly").AcceptChanges()
                End If
            Next



            Dim dt As DataTable = dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Yearly")
            For intLoop = 0 To dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Yearly").Rows.Count - 2
                If dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Yearly").Rows(intLoop)("IsGroup_Expenses") = 1 Then

                    dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Yearly").Rows(intLoop)("Sno") = 0
                End If
                Dim drRow() As DataRow
                drRow = dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Yearly").Select("Sort = " & dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Yearly").Rows(intLoop)("FA_LedgerID") & " AND  IsGroup_Expenses =0")
                If drRow.Length > 0 Then
                    For intdr As Integer = 0 To drRow.Length - 1
                        drRow(intdr)("Sno") = 0
                        drRow(intdr)("LedgerName_Expenses") = drRow(intdr)("LedgerName_Expenses")
                        dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Yearly").AcceptChanges()
                    Next

                End If
            Next
            Dim dv As DataView
            dv = dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Yearly").DefaultView
            dv.Sort = "Sno,Fa_LedgerID ASC"


            For inti As Integer = 0 To dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Yearly").Rows.Count - 1
                dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Yearly").Rows(inti)("SerialNo") = inti + 1
            Next

            dtProfitnLoss_Compartive.Tables("dtProfitnLoss_Yearly").AcceptChanges()
            Session("dsPLYearWiseDetail") = dtProfitnLoss_Compartive

        Catch ex As Exception

        End Try
    End Sub

    Private Sub sb_LoadReport_Detail()
        grd_year.AutoGenerateColumns = True
        grd_year.Columns.Clear()


        If Not Session("dsPLYearWiseDetail") Is Nothing Then
            grd_year.DataSource = Session("dsPLYearWiseDetail")
            grd_year.DataBind()
            grd_year.Columns("IsGroup_Expenses").Visible = False
            grd_year.Columns("Sno").Visible = False
            If grd_year.VisibleRowCount < 1 Then
                lblerrmsg.Text = "No data Found"
                grd_year.Visible = False
                Exit Sub
            Else
                grd_year.Visible = True
            End If
        End If

    End Sub

    Protected Sub grd_year_CustomColumnDisplayText(sender As Object, e As ASPxGridViewColumnDisplayTextEventArgs) Handles grd_year.CustomColumnDisplayText
        Dim excludedLedgers = New String() {"FA_LedgerID", "Basic_FA_LedgerTyperID_Expenses", "IsGroup_Expenses", "Year", "ComapnyID", "Sort", "Heading", "SerialNo", "Order", "GroupLevel", "Level", "Group", "GroupSno"}
        If excludedLedgers.Contains(e.Column.FieldName.ToString()) Then
            e.Column.Visible = False
        End If
        Dim HiIn As CultureInfo = New CultureInfo("Hi-In")
        If e.Column.FieldName = "Ledger" Or e.Column.FieldName = "IsGroup_Expenses" Or e.Column.FieldName = "LedgerName_Expenses" Or e.Column.FieldName = "Heading" Or e.Column.FieldName = "Group" Or e.Column.FieldName = "Level" Or e.Column.FieldName = "GroupLevel" Or e.Column.FieldName = "GroupSno" Then
        Else
            If e.Value = 0 And Not IsDBNull(e.Value) Then
                e.DisplayText = " "
            Else
                Dim Price As Decimal = Convert.ToDecimal(e.Value)
                Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
                If e.Value.ToString.Substring(Pre) = "00" Or Pre = 0 Then
                    e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                Else
                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                End If

            End If

        End If


    End Sub

    Protected Sub grd_year_HtmlDataCellPrepared(sender As Object, e As ASPxGridViewTableDataCellEventArgs) Handles grd_year.HtmlDataCellPrepared
        If e.DataColumn.FieldName = "Ledger" Or e.DataColumn.FieldName = "IsGroup_Expenses" Or e.DataColumn.FieldName = "Group" Or e.DataColumn.FieldName = "Level" Or e.DataColumn.FieldName = "GroupLevel" Or e.DataColumn.FieldName = "GroupSno" Then
        Else
            If e.CellValue < 0 Then
                e.Cell.ForeColor = System.Drawing.Color.Red
            End If
        End If




        Dim ledgerValue As String = grd_year.GetRowValues(e.VisibleIndex, "Ledger").ToString().Trim()

        ' Target only non-Ledger columns
        If e.DataColumn.FieldName <> "Ledger" Then
            If ledgerValue = "Gross P/L" OrElse ledgerValue = "Nett P/L" Then
                Dim cellVal As Decimal
                Decimal.TryParse(e.CellValue.ToString(), cellVal)

                If cellVal < 0 Then
                    e.Cell.ForeColor = System.Drawing.Color.Red
                Else
                    e.Cell.ForeColor = System.Drawing.Color.Green
                End If
            End If
        End If

    End Sub
    Protected Sub grd_month_HtmlRowPrepared(sender As Object, e As ASPxGridViewTableRowEventArgs) Handles grd_year.HtmlRowPrepared

        '  ---Sabari-11-jul-2025--
        If e.RowType <> GridViewRowType.Data Then Exit Sub
        '      Dim dt As DataTable = CType(HttpContext.Current.Session("dsPLYearWiseDetail"), DataTable)

        Dim isGroup As Integer = Convert.ToInt32(e.GetValue("IsGroup_Expenses"))
        Dim Group As String = Convert.ToString(e.GetValue("Group"))
        Dim GroupLevel As Integer = Convert.ToInt32(e.GetValue("GroupLevel"))
        Dim Level As Integer = Convert.ToInt32(e.GetValue("Level"))
        Dim csslevel As String = Convert.ToString(Level)
        Dim sno As Double = Convert.ToDouble(e.GetValue("Sno"))
        Dim cssSno As String = Convert.ToString(sno)
        Dim groupsno As String = Convert.ToString(e.GetValue("GroupSno"))


        '   Dim isGroup As Integer = Convert.ToInt32(e.GetValue("IsGroup_Expenses"))
        Dim visibleIndex As Integer = e.VisibleIndex
        '   Set unique ID for JavaScript
        e.Row.Attributes("id") = "DXDataRow" & e.VisibleIndex
        Dim rowId As String = "row-" & visibleIndex.ToString()
        '   If e.DataColumn.FieldName = "Ledger" Then
        Dim ledgerValue As String = e.GetValue("Ledger").ToString()


        Dim excludedLedgers = New String() {"Opening Stock", "Direct Expenses", "InDirect Incomes", "Gross P/L", "Nett P/L", "InDirect Expenses", "Closing Stock", "Direct Incomes"}

        If isGroup = 0 AndAlso GroupLevel = 1 Then
            e.Row.CssClass = "sub-row"
            e.Row.Style.Add("display", "none") '  Start visible
            '  e.Row.Attributes("data-groupsno") = groupsno
        ElseIf Not excludedLedgers.Contains(ledgerValue.ToString()) AndAlso Group = "H" Then
            e.Row.CssClass = "Child-row" + csslevel
            e.Row.Style.Add("display", "none")
            e.Row.Attributes("data-groupsno") = groupsno
            e.Row.Font.Bold = True

        ElseIf Group = "S" Then
            e.Row.CssClass = "GChild-row" + csslevel
            e.Row.Style.Add("display", "none")
            e.Row.Attributes("data-groupsno") = groupsno

            '
        Else
            ' e.Row.Attributes("data-groupsno") = groupsno
            e.Row.Font.Bold = True '  Master rows are bold
        End If


        '   Find Ledger column index
        Dim ledgerColumnIndex As Integer = -1
        For i As Integer = 0 To grd_year.Columns.Count - 1
            Dim dataColumn As GridViewDataColumn = TryCast(grd_year.Columns(i), GridViewDataColumn)
            If dataColumn IsNot Nothing AndAlso dataColumn.FieldName = "Ledger" Then
                ledgerColumnIndex = i
                Exit For
            End If
        Next



        If cboLedgerGroup.SelectedValue <> -1 Then
            If isGroup = 1 And ledgerColumnIndex >= 0 Then

                Dim allowedLedgers As String() = {"InDirect Incomes"}

                Dim allowedLedgersExp As String() = {"Direct Expenses", "InDirect Expenses"}
                Dim allowedLedgersDI As String() = {"Direct Incomes"}
                If allowedLedgers.Contains(ledgerValue.Trim()) Then
                    Dim buttonHtml As String = "<button type='button' class='expand-btn' onclick='toggleExpand(this, " & visibleIndex & ")'>" &
                             "<img src='../images/IncomeExpand.png' alt='Expand' style='height:16px;width:16px;' />" &
                             "</button> " & ledgerValue
                    e.Row.Cells(ledgerColumnIndex).Text = buttonHtml
                ElseIf allowedLedgersExp.Contains(ledgerValue.Trim()) Then
                    Dim buttonHtml As String = "<button type='button' class='expand-btn' onclick='toggleExpandExp(this, " & visibleIndex & ")'>" &
                             "<img src='../images/ExpenseExpand.png' alt='Expand' style='height:16px;width:16px;' />" &
                             "</button> " & ledgerValue
                    e.Row.Cells(ledgerColumnIndex).Text = buttonHtml
                ElseIf allowedLedgersDI.Contains(ledgerValue.Trim()) Then
                    Dim buttonHtml As String = "<button type='button' class='expand-btn' onclick='toggleExpandDI(this, " & visibleIndex & ")'>" &
                             "<img src='../images/IncomeExpand.png' alt='Expand' style='height:16px;width:16px;' />" &
                             "</button> " & ledgerValue
                    e.Row.Cells(ledgerColumnIndex).Text = buttonHtml
                Else
                    Dim buttonHtml As String = "<button type='button' class='expand-btn' onclick='toggleExpand_others(this, " & visibleIndex & ")'>" &
                                "<img src='../images/Expand.png' alt='Expand' style='height:16px;width:16px;' />" &
                                "</button> " & ledgerValue
                    e.Row.Cells(ledgerColumnIndex).Text = buttonHtml
                End If
            End If
        Else
            If isGroup = 1 And ledgerColumnIndex >= 0 Or Group = "H" Then
                Dim allowedLedgers As String() = {"InDirect Incomes"}
                Dim allowedLedgersDI As String() = {"Direct Incomes"}
                Dim allowedLedgersExp As String() = {"Direct Expenses", "InDirect Expenses"}
                Dim allowedLedgerstax As String() = {"Tax Sales"}
                If allowedLedgers.Contains(ledgerValue.Trim()) Then
                    Dim buttonHtml As String = "<button type='button' class='expand-btn' onclick='toggleExpand(this, " & visibleIndex & ")'>" &
                             "<img src='../images/IncomeExpand.png' alt='Expand' style='height:16px;width:16px;' />" &
                             "</button> " & ledgerValue
                    e.Row.Cells(ledgerColumnIndex).Text = buttonHtml

                ElseIf allowedLedgersExp.Contains(ledgerValue.Trim()) Then
                    Dim buttonHtml As String = "<button type='button' class='expand-btn' onclick='toggleExpandExp(this, " & visibleIndex & ")'>" &
                             "<img src='../images/ExpenseExpand.png' alt='Expand' style='height:16px;width:16px;' />" &
                             "</button> " & ledgerValue
                    e.Row.Cells(ledgerColumnIndex).Text = buttonHtml

                ElseIf Not excludedLedgers.Contains(ledgerValue.Trim()) AndAlso Group = "H" AndAlso isGroup = 1 Then
                    Dim buttonHtml As String = "<button type='button' class='expand-btn' onclick='toggleExpand_others(this)'>" &
                                "<img src='../images/Expand.png' alt='Expand' style='height:16px;width:16px;' />" &
                                "</button> " & ledgerValue
                    e.Row.Cells(ledgerColumnIndex).Text = "&nbsp;&nbsp;&nbsp" & buttonHtml
                ElseIf allowedLedgersDI.Contains(ledgerValue.Trim()) Then
                    Dim buttonHtml As String = "<button type='button' class='expand-btn' onclick='toggleExpandDI(this, " & visibleIndex & ")'>" &
                             "<img src='../images/IncomeExpand.png' alt='Expand' style='height:16px;width:16px;' />" &
                             "</button> " & ledgerValue
                    e.Row.Cells(ledgerColumnIndex).Text = buttonHtml
                Else
                    e.Row.Cells(ledgerColumnIndex).Text = "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" & ledgerValue
                End If
            End If
        End If

    End Sub

    Protected Sub createpivot_1()
        Try
            '  ---Sabari-11-jul-2025--
            Dim pivotTable As New DataTable()
            Dim pvt As New DataTable()
            Dim dt As DataSet = CType(HttpContext.Current.Session("dsPLYearWiseDetail"), DataSet)
            ' Add the Ledger column
            pivotTable.Columns.Add("Ledger", GetType(String))
            pivotTable.Columns.Add("IsGroup_Expenses", GetType(Integer))
            ' Get unique months
            Dim years As List(Of Integer) = dt.Tables("dtProfitnLoss_Yearly").AsEnumerable().
              Select(Function(row) row.Field(Of Integer)("Year")).Distinct().
              OrderBy(Function(y) y).ToList()

            ' Add Month columns
            For Each year As String In years
                pivotTable.Columns.Add(year, GetType(Decimal))
            Next
            Dim dtTable = dt.Tables("dtProfitnLoss_Yearly")
            Dim groupLedgers As New Dictionary(Of String, List(Of String))(StringComparer.OrdinalIgnoreCase)
            Dim i As Integer = 0
            Dim currentGroup As String = ""



            If cboLedgerGroup.SelectedValue <> -1 Then
                Dim seenLedgers As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
                Dim totalSerialNos As New HashSet(Of String)()

                Dim orderedRows = dt.Tables("dtProfitnLoss_Yearly").AsEnumerable().
              Where(Function(row) Not row.IsNull("LedgerName_Expenses") AndAlso
                                  Not row.IsNull("Sort") AndAlso
                                  Not row.IsNull("SerialNo")).
              OrderBy(Function(row) Convert.ToInt32(row("Sort"))).
              ThenBy(Function(row) Convert.ToInt32(row("FA_LedgerID"))).
              ThenBy(Function(row) Convert.ToInt32(row("SerialNo"))).
              Where(Function(row)
                        Dim ledger = row.Field(Of String)("LedgerName_Expenses").Trim()
                        Dim serialNo = row("SerialNo").ToString()

                        If ledger.Equals(cboLedgerGroup.SelectedItem.Text, StringComparison.OrdinalIgnoreCase) Then
                            If Not totalSerialNos.Contains(ledger) Then
                                totalSerialNos.Add(ledger)
                                Return True
                            Else
                                Return False
                            End If
                        ElseIf Not seenLedgers.Contains(ledger) Then
                            seenLedgers.Add(ledger)
                            Return True
                        Else
                            Return False
                        End If
                    End Function).
              ToList()


                For Each row In orderedRows
                    Dim ledger As String = row.Field(Of String)("LedgerName_Expenses").Trim()
                    Dim isGroup As Integer = If(Not row.IsNull("IsGroup_Expenses"), Convert.ToInt32(row("IsGroup_Expenses")), 0)

                    Dim parentID As String = row("Basic_FA_LedgerTypeID_Expenses").ToString()
                    Dim LedgerID As String = row("FA_LedgerID").ToString()

                    Dim newRow As DataRow = pivotTable.NewRow()
                    newRow("Ledger") = ledger
                    newRow("IsGroup_Expenses") = isGroup


                    Dim amountsPerYear As New Dictionary(Of Integer, Decimal)()
                    Dim serialNo = row("SerialNo").ToString()

                    Dim addedGroups As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
                    Dim isGroupRow As Boolean = (ledger = cboLedgerGroup.SelectedItem.Text)

                    If ledger = cboLedgerGroup.SelectedItem.Text Then
                        If isGroupRow Then
                            If Not addedGroups.Contains(ledger) Then
                                addedGroups.Add(ledger)

                                For Each year As Integer In years

                                    Dim totalAmount As Decimal = 0
                                    For j = 0 To dt.Tables("dtProfitnLoss_Yearly").Rows.Count - 1
                                        If dt.Tables("dtProfitnLoss_Yearly").Rows(j)("LedgerName_Expenses") = cboLedgerGroup.SelectedItem.Text And dt.Tables("dtProfitnLoss_Yearly").Rows(j)("Year") = year Then
                                            totalAmount += dt.Tables("dtProfitnLoss_Yearly").Rows(j)("Amount_Expenses")
                                        End If
                                    Next

                                    amountsPerYear(year) = totalAmount

                                Next
                            End If


                        End If


                    Else
                        'For Each year As Integer In years
                        '    Dim amount As Decimal = dt.Tables("dtProfitnLoss_Yearly").AsEnumerable().
                        '        Where(Function(r) Not r.IsNull("Year") AndAlso
                        '                          Not r.IsNull("Amount_Expenses") AndAlso
                        '                          r("Basic_FA_LedgerTypeID_Expenses").ToString() = parentID AndAlso
                        '                          r("SerialNo").ToString() = serialNo AndAlso
                        '                          r.Field(Of Integer)("Year") = year).
                        '        Sum(Function(r) r.Field(Of Decimal)("Amount_Expenses"))

                        '    amountsPerYear(year) = amount
                        'Next

                        For Each year As Integer In years
                            Dim amount As Decimal = dt.Tables("dtProfitnLoss_Yearly").AsEnumerable().
                                Where(Function(r) Not r.IsNull("Year") AndAlso
                                                  Not r.IsNull("Amount_Expenses") AndAlso
                                                  Convert.ToInt32(r("FA_LedgerID")) = Convert.ToInt32(LedgerID) AndAlso
                                                  Convert.ToInt32(r("Year")) = year).
                                Sum(Function(r) Convert.ToDecimal(r("Amount_Expenses")))

                            amountsPerYear(year) = amount
                        Next


                    End If


                    ' amountsPerYear(Year) = amount
                    '   Next
                    If chkHideZeroValues.Checked = True Then
                        ' Check if all values are 0
                        If amountsPerYear.Values.Any(Function(x) x <> 0) Then
                            ' Add row only if there's at least one non-zero amount
                            Dim nRow As DataRow = pivotTable.NewRow()
                            If ledger = "Tax Sales" Then

                                nRow("Ledger") = ledger
                                nRow("IsGroup_Expenses") = 1.1
                            Else
                                nRow("Ledger") = ledger
                                nRow("IsGroup_Expenses") = isGroup
                            End If
                            For Each year As Integer In years
                                nRow(year.ToString()) = amountsPerYear(year)
                            Next

                            pivotTable.Rows.Add(nRow)
                        End If
                    Else

                        ' If amountsPerYear.Values.Any(Function(x) x = 0) Then
                        ' Add row only if there's at least one non-zero amount
                        Dim nRow As DataRow = pivotTable.NewRow()
                        If ledger = "Tax Sales" Then

                            nRow("Ledger") = ledger
                            nRow("IsGroup_Expenses") = 1.1
                        Else
                            nRow("Ledger") = ledger
                            nRow("IsGroup_Expenses") = isGroup
                        End If
                        For Each year As Integer In years
                            nRow(year.ToString()) = amountsPerYear(year)
                        Next

                        pivotTable.Rows.Add(nRow)
                        'End If
                    End If
                Next




            Else

                Dim seenLedgers As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
                Dim totalSerialNos As New HashSet(Of String)()

                Dim orderedRows = dt.Tables("dtProfitnLoss_Yearly").AsEnumerable().
                    Where(Function(row) Not row.IsNull("LedgerName_Expenses") AndAlso
                                        Not row.IsNull("Sort") AndAlso
                                        Not row.IsNull("SerialNo")).
                    OrderBy(Function(row) Convert.ToInt32(row("Sort"))).
                    ThenBy(Function(row) Convert.ToInt32(row("SerialNo"))).
                    Where(Function(row)
                              Dim ledger = row.Field(Of String)("LedgerName_Expenses").Trim()
                              Dim serialNo = row("SerialNo").ToString()

                              If ledger.Equals("Total", StringComparison.OrdinalIgnoreCase) Then
                                  If Not totalSerialNos.Contains(serialNo) Then
                                      totalSerialNos.Add(serialNo)
                                      Return True
                                  Else
                                      Return False
                                  End If
                              ElseIf Not seenLedgers.Contains(ledger) Then
                                  seenLedgers.Add(ledger)
                                  Return True
                              Else
                                  Return False
                              End If
                          End Function).
                    ToList()



                For Each row In orderedRows
                    Dim ledger As String = row.Field(Of String)("LedgerName_Expenses").Trim()
                    Dim isGroup As Integer = If(Not row.IsNull("IsGroup_Expenses"), Convert.ToInt32(row("IsGroup_Expenses")), 0)

                    Dim parentID As String = row("Basic_FA_LedgerTypeID_Expenses").ToString()

                    Dim newRow As DataRow = pivotTable.NewRow()
                    newRow("Ledger") = ledger
                    newRow("IsGroup_Expenses") = isGroup


                    Dim amountsPerYear As New Dictionary(Of Integer, Decimal)()
                    Dim serialNo = row("SerialNo").ToString()
                    ' First, collect all amounts for this ledger
                    For Each year As Integer In years
                        Dim amount As Decimal = dt.Tables("dtProfitnLoss_Yearly").AsEnumerable().
                            Where(Function(r) Not r.IsNull("LedgerName_Expenses") AndAlso
                                              Not r.IsNull("Year") AndAlso
                                              Not r.IsNull("Amount_Expenses") AndAlso
                                              r.Field(Of String)("LedgerName_Expenses").Trim() = ledger AndAlso
                                              r("Basic_FA_LedgerTypeID_Expenses").ToString() = parentID AndAlso
                                              r.Field(Of Integer)("Year") = year).
                            Select(Function(r) r.Field(Of Decimal)("Amount_Expenses")).
                            FirstOrDefault()

                        amountsPerYear(year) = amount
                    Next
                    If chkHideZeroValues.Checked = True Then
                        ' Check if all values are 0
                        If amountsPerYear.Values.Any(Function(x) x <> 0) Then
                            ' Add row only if there's at least one non-zero amount
                            Dim nRow As DataRow = pivotTable.NewRow()
                            If ledger = "Tax Sales" Then

                                nRow("Ledger") = ledger
                                nRow("IsGroup_Expenses") = 1.1
                            Else
                                nRow("Ledger") = ledger
                                nRow("IsGroup_Expenses") = isGroup
                            End If
                            For Each year As Integer In years
                                nRow(year.ToString()) = amountsPerYear(year)
                            Next

                            pivotTable.Rows.Add(nRow)
                        End If
                    Else

                        ' If amountsPerYear.Values.Any(Function(x) x = 0) Then
                        ' Add row only if there's at least one non-zero amount
                        Dim nRow As DataRow = pivotTable.NewRow()
                        If ledger = "Tax Sales" Then

                            nRow("Ledger") = ledger
                            nRow("IsGroup_Expenses") = 1.1
                        Else
                            nRow("Ledger") = ledger
                            nRow("IsGroup_Expenses") = isGroup
                        End If

                        For Each year As Integer In years
                            nRow(year.ToString()) = amountsPerYear(year)
                        Next

                        pivotTable.Rows.Add(nRow)
                        'End If
                    End If
                Next
            End If

            ' 

            '   Session("dsPLYearWiseDetail") = pivotTable

            '   sb_roworder()

            pvt = pivotTable
            pivotTable.Columns.Add("Sno", GetType(Decimal))




            '    Dim grossbroughtProfitRow = pivotTable.AsEnumerable().FirstOrDefault(Function(r) r.Field(Of String)("Ledger").Equals("Gross Profit b/f", StringComparison.OrdinalIgnoreCase))
            Dim grossBroughtProfitRow = pivotTable.AsEnumerable().FirstOrDefault(Function(r) String.Equals(r.Field(Of String)("Ledger"), "Gross Profit b/f", StringComparison.OrdinalIgnoreCase) OrElse
    String.Equals(r.Field(Of String)("Ledger"), "Gross Profit c/o", StringComparison.OrdinalIgnoreCase)
)
            '   Dim grossbroughtLossRow = pivotTable.AsEnumerable().FirstOrDefault(Function(r) r.Field(Of String)("Ledger").Equals("Gross Loss b/f", StringComparison.OrdinalIgnoreCase))

            Dim grossbroughtLossRow = pivotTable.AsEnumerable().FirstOrDefault(Function(r) String.Equals(r.Field(Of String)("Ledger"), "Gross Loss b/f", StringComparison.OrdinalIgnoreCase) OrElse
  String.Equals(r.Field(Of String)("Ledger"), "Gross Loss c/o", StringComparison.OrdinalIgnoreCase)
)

            ' Proceed if at least one row exists
            If grossBroughtProfitRow IsNot Nothing OrElse grossbroughtLossRow IsNot Nothing Then
                Dim newRow As DataRow = pivotTable.NewRow()
                newRow("Ledger") = "Gross P/L"
                newRow("IsGroup_Expenses") = 1

                For Each col As DataColumn In pivotTable.Columns
                    If col.ColumnName <> "Ledger" AndAlso col.ColumnName <> "IsGroup_Expenses" AndAlso col.ColumnName <> "Sno" Then
                        Dim profitVal As Decimal = 0
                        Dim lossVal As Decimal = 0

                        If grossBroughtProfitRow IsNot Nothing Then
                            profitVal = Convert.ToDecimal(grossBroughtProfitRow(col.ColumnName))
                        End If
                        If grossbroughtLossRow IsNot Nothing Then
                            lossVal = Convert.ToDecimal(grossbroughtLossRow(col.ColumnName))
                        End If

                        ' Net: profit - loss
                        newRow(col.ColumnName) = profitVal - lossVal
                    End If
                Next

                ' Add new combined row
                pivotTable.Rows.Add(newRow)

                ' Optionally: remove old rows
                If grossBroughtProfitRow IsNot Nothing Then pivotTable.Rows.Remove(grossBroughtProfitRow)
                If grossbroughtLossRow IsNot Nothing Then pivotTable.Rows.Remove(grossbroughtLossRow)
            End If


            Dim NetProfitRow = pivotTable.AsEnumerable().FirstOrDefault(Function(r) r.Field(Of String)("Ledger").Equals("Nett Profit", StringComparison.OrdinalIgnoreCase))
            Dim NetLossRow = pivotTable.AsEnumerable().FirstOrDefault(Function(r) r.Field(Of String)("Ledger").Equals("Nett Loss", StringComparison.OrdinalIgnoreCase))

            ' Proceed if at least one row exists
            If NetProfitRow IsNot Nothing OrElse NetLossRow IsNot Nothing Then
                Dim newRow As DataRow = pivotTable.NewRow()
                newRow("Ledger") = "Nett P/L"
                newRow("IsGroup_Expenses") = 1

                For Each col As DataColumn In pivotTable.Columns
                    If col.ColumnName <> "Ledger" AndAlso col.ColumnName <> "IsGroup_Expenses" AndAlso col.ColumnName <> "Sno" Then
                        Dim profitVal As Decimal = 0
                        Dim lossVal As Decimal = 0

                        If NetProfitRow IsNot Nothing Then
                            profitVal = Convert.ToDecimal(NetProfitRow(col.ColumnName))
                        End If
                        If NetLossRow IsNot Nothing Then
                            lossVal = Convert.ToDecimal(NetLossRow(col.ColumnName))
                        End If

                        ' Net: profit - loss
                        newRow(col.ColumnName) = profitVal - lossVal
                    End If
                Next

                ' Add new combined row
                pivotTable.Rows.Add(newRow)

                ' Optionally: remove old rows
                If NetProfitRow IsNot Nothing Then pivotTable.Rows.Remove(NetProfitRow)
                If NetLossRow IsNot Nothing Then pivotTable.Rows.Remove(NetLossRow)
            End If


            For k As Integer = 0 To pivotTable.Rows.Count - 1

                If pivotTable.Rows(k)("Ledger") = "Opening Stock" Then
                    pivotTable.Rows(k)("Sno") = 0
                End If



                If pivotTable.Rows(k)("Ledger") = "Direct Incomes" Then
                    pivotTable.Rows(k)("Sno") = 1
                    For j = k + 1 To pivotTable.Rows.Count - 1
                        If cboLedgerGroup.SelectedValue = "-1" Then
                            If pivotTable.Rows(j)("Ledger") = "Tax Sales" Then
                                pivotTable.Rows(j)("Sno") = 2
                                ' For m = j + 1 To pivotTable.Rows.Count - 1
                            ElseIf pivotTable.Rows(j)("IsGroup_Expenses") = 2 Then
                                pivotTable.Rows(j)("Sno") = 2
                                '   pivotTable.Rows(m)("IsGroup_Expenses") = 2
                                'Else
                                '    k = m - 1
                                '    j = k
                                '    Exit For
                                'End If

                                'Next
                            ElseIf pivotTable.Rows(j)("IsGroup_Expenses") = 0 Then
                                pivotTable.Rows(j)("Sno") = 3
                                ' pivotTable.Rows(j)("IsGroup_Expenses") = 2
                            Else
                                Exit For

                            End If
                        Else

                            If pivotTable.Rows(j)("Ledger") = "Tax Sales" Then
                                pivotTable.Rows(j)("Sno") = 2
                                ' For m = j + 1 To pivotTable.Rows.Count - 1
                            ElseIf pivotTable.Rows(j)("IsGroup_Expenses") = 2 Then
                                pivotTable.Rows(j)("Sno") = 2
                                '   pivotTable.Rows(m)("IsGroup_Expenses") = 2

                                'End If

                                '  Next
                            ElseIf pivotTable.Rows(j)("IsGroup_Expenses") = 0 Then
                                pivotTable.Rows(j)("Sno") = 3
                                ' pivotTable.Rows(j)("IsGroup_Expenses") = 2

                            End If
                        End If
                    Next
                End If


                If pivotTable.Rows(k)("Ledger") = "Direct Expenses" Then
                    pivotTable.Rows(k)("Sno") = 4
                    For j = k + 1 To pivotTable.Rows.Count - 1
                        If cboLedgerGroup.SelectedValue = "-1" Then
                            If pivotTable.Rows(j)("IsGroup_Expenses") = 0 Then
                                pivotTable.Rows(j)("Sno") = 4
                            Else
                                Exit For
                            End If
                        Else

                            pivotTable.Rows(j)("Sno") = 4

                        End If
                    Next
                End If


                If pivotTable.Rows(k)("Ledger") = "Closing Stock" Then
                    pivotTable.Rows(k)("Sno") = 5
                End If

                If pivotTable.Rows(k)("Ledger") = "Gross P/L" Then
                    pivotTable.Rows(k)("Sno") = 6
                End If


                If pivotTable.Rows(k)("Ledger") = "InDirect Incomes" Then
                    pivotTable.Rows(k)("Sno") = 7
                    For j = k + 1 To pivotTable.Rows.Count - 1
                        If cboLedgerGroup.SelectedValue = "-1" Then
                            If pivotTable.Rows(j)("IsGroup_Expenses") = 0 Then
                                pivotTable.Rows(j)("Sno") = 7
                            Else
                                Exit For
                            End If

                        Else

                            pivotTable.Rows(j)("Sno") = 7

                        End If
                    Next
                End If


                If pivotTable.Rows(k)("Ledger") = "InDirect Expenses" Then
                    pivotTable.Rows(k)("Sno") = 8
                    For j = k + 1 To pivotTable.Rows.Count - 1
                        If cboLedgerGroup.SelectedValue = "-1" Then
                            If pivotTable.Rows(j)("IsGroup_Expenses") = 0 Then
                                pivotTable.Rows(j)("Sno") = 8
                            Else
                                Exit For
                            End If
                        Else

                            pivotTable.Rows(j)("Sno") = 8

                        End If

                    Next
                End If

                If pivotTable.Rows(k)("Ledger") = "Nett P/L" Then
                    pivotTable.Rows(k)("Sno") = 9
                End If



            Next
            For b As Integer = pivotTable.Rows.Count - 1 To 0 Step -1
                If pivotTable.Rows(b)("Ledger").ToString().Trim().Equals("Total", StringComparison.OrdinalIgnoreCase) Or pivotTable.Rows(b)("Ledger").ToString().Trim().Equals("Gross Loss c/o", StringComparison.OrdinalIgnoreCase) Or pivotTable.Rows(b)("Ledger").ToString().Trim().Equals("Gross Profit c/o", StringComparison.OrdinalIgnoreCase) Then
                    pivotTable.Rows(b).Delete()
                End If
            Next


            pivotTable.AcceptChanges()

            'Dim sortedTable As DataTable = pivotTable.AsEnumerable().
            'OrderBy(Function(row) Convert.ToInt32(row("Sno"))).
            'CopyToDataTable()
            If pivotTable.Rows.Count > 0 Then

                '             Dim sortedTable As DataTable = pivotTable.AsEnumerable().
                'Where(Function(row) Not row.IsNull("Sno") AndAlso Not String.IsNullOrWhiteSpace(row("Sno").ToString())).
                'OrderBy(Function(row) Convert.ToInt32(row("Sno"))).
                'CopyToDataTable()

                ' Step 1: Replace null or empty Sno with increasing numbers starting from 11
                Dim nextSno As Integer = 11
                For Each row As DataRow In pivotTable.Rows
                    If row.IsNull("Sno") OrElse String.IsNullOrWhiteSpace(row("Sno").ToString()) Then
                        row("Sno") = nextSno
                        row("IsGroup_Expenses") = nextSno
                        nextSno += 1
                    End If
                Next

                ' Step 2: Sort by Sno
                Dim sortedTable As DataTable = pivotTable.AsEnumerable().
                    OrderBy(Function(row) Convert.ToInt32(row("Sno"))).
                    CopyToDataTable()

                Session("dsPLYearWiseDetail") = sortedTable
            Else
                Session("dsPLYearWiseDetail") = pivotTable
            End If






        Catch ex As Exception
        End Try
    End Sub
    Protected Sub btn_Export_Click(sender As Object, e As EventArgs) Handles btn_Export.Click

        Try

            If grd_year.VisibleRowCount < 1 Then
                lblerrmsg.Text = "No data to export"
                Exit Sub


            End If

            gvExport_DCPurchase.GridViewID = "grd_year"
            gvExport_DCPurchase.FileName = "Comparitive Profit and Loss Account Year Wise"

            If cboExport.SelectedItem.Value = "1" Then
                grd_year.Columns("IsGroup_Expenses").Visible = False
                gvExport_DCPurchase.Landscape = True
                gvExport_DCPurchase.PageHeader.Right = String.Format("{0}  {1}", DateTime.Now.ToString("dd-MMM-yyyy"), DateTime.Now.ToString(" h:mm tt"))
                gvExport_DCPurchase.PageFooter.Right = "[Page # of Pages #]"

                gvExport_DCPurchase.WritePdfToResponse()
            ElseIf cboExport.SelectedItem.Value = "2" Then
                grd_year.Columns("IsGroup_Expenses").Visible = False
                gvExport_DCPurchase.Landscape = True
                Dim options As New DevExpress.XtraPrinting.XlsxExportOptionsEx
                options.ExportType = DevExpress.Export.ExportType.WYSIWYG
                options.SuppressMaxColumnsWarning = True
                options.TextExportMode = TextExportMode.Text
                gvExport_DCPurchase.WriteXlsxToResponse(options)
            End If

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btn_Export_Load(sender As Object, e As EventArgs) Handles btn_Export.Load
        Try

            Dim dsPrincipalAddr As New DataSet
            Dim Address As String = ""
            Dim PrincipalAddress As String = ""
            Dim Strheading As String = ""
            Dim str As String = ""
            Dim strName As String = ""
            Dim strReportName As String = ""
            Dim strSubscriber As String = ""
            Dim strparam As String = ""
            strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchId"), 0)

            dsPrincipalAddr = dbac.fn_sp_DataSet("USP_S_10067_S_CompanyaddressExport", strparam)

            If dsPrincipalAddr.Tables(0).Rows().Count > 0 Then
                If dsPrincipalAddr.Tables(0).Rows(0)("ComanyName") <> "" Then
                    strSubscriber &= dsPrincipalAddr.Tables(0).Rows(0)("ComanyName")
                End If
                If dsPrincipalAddr.Tables(0).Rows(0)("Address1") <> "" And dsPrincipalAddr.Tables(0).Rows(0)("Address2") <> "" Then
                    Strheading = dsPrincipalAddr.Tables(0).Rows(0)("Address1") & "," & dsPrincipalAddr.Tables(0).Rows(0)("Address2")
                ElseIf dsPrincipalAddr.Tables(0).Rows(0)("Address1") = "" And dsPrincipalAddr.Tables(0).Rows(0)("Address2") <> "" Then
                    Strheading = dsPrincipalAddr.Tables(0).Rows(0)("Address2")
                ElseIf dsPrincipalAddr.Tables(0).Rows(0)("Address1") <> "" And dsPrincipalAddr.Tables(0).Rows(0)("Address2") = "" Then
                    Strheading = dsPrincipalAddr.Tables(0).Rows(0)("Address1")
                End If
                If dsPrincipalAddr.Tables(0).Rows(0)("City") <> "" And dsPrincipalAddr.Tables(0).Rows(0)("Pincode") <> "" Then
                    Strheading &= "\par " & dsPrincipalAddr.Tables(0).Rows(0)("City") & "-" & dsPrincipalAddr.Tables(0).Rows(0)("Pincode")
                ElseIf dsPrincipalAddr.Tables(0).Rows(0)("City") = "" And dsPrincipalAddr.Tables(0).Rows(0)("Pincode") <> "" Then
                    Strheading &= "\par " & dsPrincipalAddr.Tables(0).Rows(0)("Pincode")
                ElseIf dsPrincipalAddr.Tables(0).Rows(0)("City") <> "" And dsPrincipalAddr.Tables(0).Rows(0)("Pincode") = "" Then
                    Strheading &= "\par " & dsPrincipalAddr.Tables(0).Rows(0)("City")
                End If
            End If

            strReportName = "Comparitive Profit and Loss Account Year Wise"
            Dim expVno As String
            expVno = ""


            expVno &= " Branch : " + cboBranch.SelectedItem.Text + ", "
            If txtDateFrom.Value <> "" And txtDateTo.Value <> "" Then
                expVno &= " Date From : " + txtDateFrom.Value + " and Date To : " + txtDateTo.Value + ", "
            ElseIf txtDateFrom.Value <> "" Then
                expVno &= " Date From : " + txtDateFrom.Value + ", "
            ElseIf txtDateTo.Value <> "" Then
                expVno &= " Date To : " + txtDateTo.Value + ", "
            End If

            expVno &= " Ledger Group : " + cboLedgerGroup.SelectedItem.Text

            Dim ReportHeader As String
            ReportHeader = "{\rtf1\ansi\ansicpg1252\deff0\deflang1033{\fonttbl{\f0\fnil\fcharset0 Times New Roman;}}\viewkind4\uc1\pard\qc\b\fs28 " & strSubscriber & "\fs32\par\b0\fs22 " & Strheading & "\par\fs10\par\b\fs24 " & strReportName & "\par\b0\fs20\par " & expVno & " \par\par}"
            gvExport_DCPurchase.ReportHeader = ReportHeader

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub createpivot()
        Try

            '   ---Sabari-11-jul-2025--
            Dim pivotTable As New DataTable()
            Dim pvt As New DataTable()
            Dim dt As DataSet = CType(HttpContext.Current.Session("dsPLYearWiseDetail"), DataSet)
            ' Add the Ledger column
            pivotTable.Columns.Add("Ledger", GetType(String))
            pivotTable.Columns.Add("IsGroup_Expenses", GetType(Integer))
            pivotTable.Columns.Add("GroupLevel", GetType(Integer))
            pivotTable.Columns.Add("Level", GetType(Integer))
            pivotTable.Columns.Add("GroupSno", GetType(String))

            ' Get unique months
            Dim years As List(Of Integer) = dt.Tables("dtProfitnLoss_Yearly").AsEnumerable().
              Select(Function(row) row.Field(Of Integer)("Year")).Distinct().
              OrderBy(Function(y) y).ToList()

            ' Add Month columns
            For Each year As String In years
                pivotTable.Columns.Add(year, GetType(Decimal))
            Next
            Dim dtTable = dt.Tables("dtProfitnLoss_Yearly")
            Dim groupLedgers As New Dictionary(Of String, List(Of String))(StringComparer.OrdinalIgnoreCase)
            Dim i As Integer = 0
            Dim currentGroup As String = ""

            If cboLedgerGroup.SelectedValue <> -1 Then
                Dim seenLedgers As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
                Dim totalSerialNos As New HashSet(Of String)()

                Dim orderedRows = dt.Tables("dtProfitnLoss_Yearly").AsEnumerable().
              Where(Function(row) Not row.IsNull("LedgerName_Expenses") AndAlso
                                  Not row.IsNull("Sort") AndAlso
                                  Not row.IsNull("SerialNo")).
              OrderBy(Function(row) Convert.ToInt32(row("Sort"))).
              ThenBy(Function(row) Convert.ToInt32(row("FA_LedgerID"))).
              ThenBy(Function(row) Convert.ToInt32(row("SerialNo"))).
              Where(Function(row)
                        Dim ledger = row.Field(Of String)("LedgerName_Expenses").Trim()
                        Dim serialNo = row("SerialNo").ToString()

                        If ledger.Equals(cboLedgerGroup.SelectedItem.Text, StringComparison.OrdinalIgnoreCase) Then
                            If Not totalSerialNos.Contains(ledger) Then
                                totalSerialNos.Add(ledger)
                                Return True
                            Else
                                Return False
                            End If
                        ElseIf Not seenLedgers.Contains(ledger) Then
                            seenLedgers.Add(ledger)
                            Return True
                        Else
                            Return False
                        End If
                    End Function).
              ToList()




                For Each row In orderedRows
                    Dim ledger As String = row.Field(Of String)("LedgerName_Expenses").Trim()
                    Dim isGroup As Integer = If(Not row.IsNull("IsGroup_Expenses"), Convert.ToInt32(row("IsGroup_Expenses")), 0)
                    Dim GroupLevel As Integer = If(Not row.IsNull("GroupLevel"), Convert.ToInt32(row("GroupLevel")), 0)
                    Dim GroupSno As String
                    If ledger = cboLedgerGroup.SelectedItem.Text Then
                        GroupSno = 0
                    Else
                        GroupSno = row.Field(Of String)("GroupSno")
                    End If



                    Dim parentID As String = row("Basic_FA_LedgerTypeID_Expenses").ToString()
                    Dim LedgerID As String = row("FA_LedgerID").ToString()


                    Dim newRow As DataRow = pivotTable.NewRow()
                    newRow("Ledger") = ledger
                    newRow("IsGroup_Expenses") = isGroup
                    newRow("GroupLevel") = GroupLevel
                    newRow("GroupSno") = GroupSno
                    Dim amountsPerYear As New Dictionary(Of Integer, Decimal)()
                    Dim serialNo = row("SerialNo").ToString()
                    Dim addedGroups As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
                    Dim isGroupRow As Boolean = (ledger = cboLedgerGroup.SelectedItem.Text)
                    If ledger = cboLedgerGroup.SelectedItem.Text Then
                        If isGroupRow Then
                            If Not addedGroups.Contains(ledger) Then
                                addedGroups.Add(ledger)
                                For Each year As Integer In years
                                    Dim totalAmount As Decimal = 0
                                    For j = 0 To dt.Tables("dtProfitnLoss_Yearly").Rows.Count - 1
                                        If dt.Tables("dtProfitnLoss_Yearly").Rows(j)("LedgerName_Expenses") = cboLedgerGroup.SelectedItem.Text And dt.Tables("dtProfitnLoss_Yearly").Rows(j)("Year") = year Then
                                            totalAmount += dt.Tables("dtProfitnLoss_Yearly").Rows(j)("Amount_Expenses")
                                        End If
                                    Next
                                    amountsPerYear(year) = totalAmount
                                Next
                            End If
                        End If
                    Else
                        For Each year As Integer In years
                            Dim amount As Decimal = dt.Tables("dtProfitnLoss_Yearly").AsEnumerable().
                                Where(Function(r) Not r.IsNull("Year") AndAlso
                                                  Not r.IsNull("Amount_Expenses") AndAlso
                                                  Convert.ToInt32(r("FA_LedgerID")) = Convert.ToInt32(LedgerID) AndAlso
                                                  Convert.ToInt32(r("Year")) = year).
                                Sum(Function(r) Convert.ToDecimal(r("Amount_Expenses")))

                            amountsPerYear(year) = amount
                        Next
                    End If


                    '    ' amountsPerYear(Year) = amount
                    '    '   Next
                    '    If chkHideZeroValues.Checked = True Then
                    '        ' Check if all values are 0
                    '        If amountsPerYear.Values.Any(Function(x) x <> 0) Then
                    '            ' Add row only if there's at least one non-zero amount
                    '            Dim nRow As DataRow = pivotTable.NewRow()
                    '            If ledger = "Tax Sales" Then

                    '                nRow("Ledger") = ledger
                    '                nRow("IsGroup_Expenses") = 1.1
                    '                nRow("GroupLevel") = GroupLevel
                    '            Else
                    '                nRow("Ledger") = ledger
                    '                nRow("IsGroup_Expenses") = isGroup
                    '                nRow("GroupLevel") = GroupLevel
                    '            End If
                    '            For Each year As Integer In years
                    '                nRow(year.ToString()) = amountsPerYear(year)
                    '            Next

                    '            pivotTable.Rows.Add(nRow)
                    '        End If
                    '    Else

                    '        ' If amountsPerYear.Values.Any(Function(x) x = 0) Then
                    '        ' Add row only if there's at least one non-zero amount
                    '        Dim nRow As DataRow = pivotTable.NewRow()
                    '        If ledger = "Tax Sales" Then

                    '            nRow("Ledger") = ledger
                    '            nRow("IsGroup_Expenses") = 1.1
                    '            nRow("GroupLevel") = GroupLevel
                    '        Else
                    '            nRow("Ledger") = ledger
                    '            nRow("IsGroup_Expenses") = isGroup
                    '            nRow("GroupLevel") = GroupLevel
                    '        End If
                    '        For Each year As Integer In years
                    '            nRow(year.ToString()) = amountsPerYear(year)
                    '        Next

                    '        pivotTable.Rows.Add(nRow)
                    '        'End If
                    '    End If
                    ''Next
                    'For Each row In orderedRows
                    '    Dim ledger As String = row.Field(Of String)("LedgerName_Expenses").Trim()
                    '    Dim isGroup As Integer = If(Not row.IsNull("IsGroup_Expenses"), Convert.ToInt32(row("IsGroup_Expenses")), 0)
                    '    Dim GroupLevel As Integer = If(Not row.IsNull("GroupLevel"), Convert.ToInt32(row("GroupLevel")), 0)
                    '    Dim GroupSno As String = If(Not row.IsNull("GroupSno"), row.Field(Of String)("GroupSno").Trim(), "0")

                    '    Dim parentID As String = row("Basic_FA_LedgerTypeID_Expenses").ToString()
                    '    Dim newRow As DataRow = pivotTable.NewRow()
                    '    newRow("Ledger") = ledger
                    '    newRow("IsGroup_Expenses") = isGroup
                    '    newRow("GroupLevel") = GroupLevel
                    '    newRow("GroupSno") = GroupSno
                    '    Dim amountsPerYear As New Dictionary(Of Integer, Decimal)()
                    '    Dim serialNo = row("SerialNo").ToString()
                    '    ' First, collect all amounts for this ledger
                    '    If ledger = cboLedgerGroup.SelectedItem.Text Then
                    '        If isGroupRow Then
                    '            If Not addedGroups.Contains(ledger) Then
                    '                addedGroups.Add(ledger)

                    '                For Each year As Integer In years

                    '                    Dim totalAmount As Decimal = 0
                    '                    For j = 0 To dt.Tables("dtProfitnLoss_Yearly").Rows.Count - 1
                    '                        If dt.Tables("dtProfitnLoss_Yearly").Rows(j)("LedgerName_Expenses") = cboLedgerGroup.SelectedItem.Text And dt.Tables("dtProfitnLoss_Yearly").Rows(j)("Year") = year Then
                    '                            totalAmount += dt.Tables("dtProfitnLoss_Yearly").Rows(j)("Amount_Expenses")
                    '                        End If
                    '                    Next

                    '                    amountsPerYear(year) = totalAmount

                    '                Next
                    '            End If


                    '        End If


                    '    Else
                    '        'For Each year As Integer In years
                    '        '    Dim amount As Decimal = dt.Tables("dtProfitnLoss_Yearly").AsEnumerable().
                    '        '        Where(Function(r) Not r.IsNull("Year") AndAlso
                    '        '                          Not r.IsNull("Amount_Expenses") AndAlso
                    '        '                          r("Basic_FA_LedgerTypeID_Expenses").ToString() = parentID AndAlso
                    '        '                          r("SerialNo").ToString() = serialNo AndAlso
                    '        '                          r.Field(Of Integer)("Year") = year).
                    '        '        Sum(Function(r) r.Field(Of Decimal)("Amount_Expenses"))

                    '        '    amountsPerYear(year) = amount
                    '        'Next

                    '        For Each year As Integer In years
                    '            Dim amount As Decimal = dt.Tables("dtProfitnLoss_Yearly").AsEnumerable().
                    '                Where(Function(r) Not r.IsNull("Year") AndAlso
                    '                                  Not r.IsNull("Amount_Expenses") AndAlso
                    '                                  Convert.ToInt32(r("FA_LedgerID")) = Convert.ToInt32(LedgerID) AndAlso
                    '                                  Convert.ToInt32(r("Year")) = year).
                    '                Sum(Function(r) Convert.ToDecimal(r("Amount_Expenses")))

                    '            amountsPerYear(year) = amount
                    '        Next


                    '    End If

                    If chkHideZeroValues.Checked = True Then
                        If amountsPerYear.Values.Any(Function(x) x <> 0) Then
                            Dim nRow As DataRow = pivotTable.NewRow()

                            nRow("Ledger") = ledger
                            nRow("IsGroup_Expenses") = isGroup
                            nRow("GroupLevel") = GroupLevel
                            nRow("GroupSno") = GroupSno

                            For Each year As Integer In years
                                nRow(year.ToString()) = amountsPerYear(year)
                            Next
                            pivotTable.Rows.Add(nRow)
                        End If
                    Else

                        Dim nRow As DataRow = pivotTable.NewRow()

                        nRow("Ledger") = ledger
                        nRow("IsGroup_Expenses") = isGroup
                        nRow("GroupLevel") = GroupLevel
                        nRow("GroupSno") = GroupSno
                        For Each year As Integer In years
                            nRow(year.ToString()) = amountsPerYear(year)
                        Next

                        pivotTable.Rows.Add(nRow)
                        'End If
                    End If
                Next


            Else

                Dim seenLedgers As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
                Dim totalSerialNos As New HashSet(Of String)()

                'Dim orderedRows = dt.Tables("dtProfitnLoss_Yearly").AsEnumerable().
                '    Where(Function(row) Not row.IsNull("LedgerName_Expenses") AndAlso
                '                        Not row.IsNull("Sort") AndAlso
                '                        Not row.IsNull("SerialNo")).
                '    OrderBy(Function(row) Convert.ToInt32(row("Sort"))).
                '    ThenBy(Function(row) Convert.ToInt32(row("SerialNo"))).
                'Where(Function(row)
                '          Dim ledger = row.Field(Of String)("LedgerName_Expenses").Trim()
                '          Dim serialNo = row("SerialNo").ToString()

                '          If ledger.Equals("Total", StringComparison.OrdinalIgnoreCase) Then
                '              If Not totalSerialNos.Contains(serialNo) Then
                '                  totalSerialNos.Add(serialNo)
                '                  Return True
                '              Else
                '                  Return False
                '              End If
                '          ElseIf Not seenLedgers.Contains(ledger) Then
                '              seenLedgers.Add(ledger)
                '              Return True
                '          Else
                '              Return False
                '          End If
                '      End Function).
                'ToList()

                Dim orderedRows = dt.Tables("dtProfitnLoss_Yearly").AsEnumerable().
        Where(Function(row) Not row.IsNull("LedgerName_Expenses") AndAlso
                            Not row.IsNull("Sort") AndAlso
                            Not row.IsNull("SerialNo")).
        GroupBy(Function(row) row.Field(Of String)("LedgerName_Expenses").Trim()).
        Select(Function(g)
                   ' Among rows of the same ledger, pick the one with highest SerialNo
                   Return g.OrderByDescending(Function(r) Convert.ToInt32(r("SerialNo"))).First()
               End Function).
         Where(Function(row) Not row.IsNull("GroupSno") AndAlso Not String.IsNullOrWhiteSpace(row("GroupSno").ToString())).
              OrderBy(Function(row) Convert.ToString(row("GroupSno"))).
    ToList()

                '  Dim sortedTable As DataTable = pivotTable.AsEnumerable().
                'Where(Function(row) Not row.IsNull("GroupSno") AndAlso Not String.IsNullOrWhiteSpace(row("GroupSno").ToString())).
                'OrderBy(Function(row) Convert.ToString(row("GroupSno"))).
                '        CopyToDataTable()

                For Each row In orderedRows
                    Dim ledger As String = row.Field(Of String)("LedgerName_Expenses").Trim()
                    Dim isGroup As Integer = If(Not row.IsNull("IsGroup_Expenses"), Convert.ToInt32(row("IsGroup_Expenses")), 0)
                    Dim GroupLevel As Integer = If(Not row.IsNull("GroupLevel"), Convert.ToInt32(row("GroupLevel")), 0)
                    Dim GroupSno As String = row.Field(Of String)("GroupSno").Trim()



                    Dim parentID As String = row("Basic_FA_LedgerTypeID_Expenses").ToString()
                    Dim newRow As DataRow = pivotTable.NewRow()
                    newRow("Ledger") = ledger
                    newRow("IsGroup_Expenses") = isGroup
                    newRow("GroupLevel") = GroupLevel
                    newRow("GroupSno") = GroupSno
                    Dim amountsPerYear As New Dictionary(Of Integer, Decimal)()
                    Dim serialNo = row("SerialNo").ToString()
                    ' First, collect all amounts for this ledger
                    For Each year As Integer In years
                        Dim amount As Decimal = dt.Tables("dtProfitnLoss_Yearly").AsEnumerable().
                            Where(Function(r) Not r.IsNull("LedgerName_Expenses") AndAlso
                                              Not r.IsNull("Year") AndAlso
                                              Not r.IsNull("Amount_Expenses") AndAlso
                                              r.Field(Of String)("LedgerName_Expenses").Trim() = ledger AndAlso
                                              r("Basic_FA_LedgerTypeID_Expenses").ToString() = parentID AndAlso
                                              r.Field(Of Integer)("Year") = year).
                            Select(Function(r) r.Field(Of Decimal)("Amount_Expenses")).
                            FirstOrDefault()
                        amountsPerYear(year) = amount
                    Next
                    If chkHideZeroValues.Checked = True Then
                        If amountsPerYear.Values.Any(Function(x) x <> 0) Then
                            Dim nRow As DataRow = pivotTable.NewRow()

                            nRow("Ledger") = ledger
                            nRow("IsGroup_Expenses") = isGroup
                            nRow("GroupLevel") = GroupLevel
                            nRow("GroupSno") = GroupSno

                            For Each year As Integer In years
                                nRow(year.ToString()) = amountsPerYear(year)
                            Next
                            pivotTable.Rows.Add(nRow)
                        End If
                    Else

                        Dim nRow As DataRow = pivotTable.NewRow()

                        nRow("Ledger") = ledger
                        nRow("IsGroup_Expenses") = isGroup
                        nRow("GroupLevel") = GroupLevel
                        nRow("GroupSno") = GroupSno
                        For Each year As Integer In years
                            nRow(year.ToString()) = amountsPerYear(year)
                        Next

                        pivotTable.Rows.Add(nRow)
                        'End If
                    End If
                Next
            End If

            pvt = pivotTable
            pivotTable.Columns.Add("Sno", GetType(Double))
            pivotTable.Columns.Add("Group", GetType(String))


            '    Dim grossbroughtProfitRow = pivotTable.AsEnumerable().FirstOrDefault(Function(r) r.Field(Of String)("Ledger").Equals("Gross Profit b/f", StringComparison.OrdinalIgnoreCase))
            Dim grossBroughtProfitRow = pivotTable.AsEnumerable().FirstOrDefault(Function(r) String.Equals(r.Field(Of String)("Ledger"), "Gross Profit b/f", StringComparison.OrdinalIgnoreCase) OrElse
    String.Equals(r.Field(Of String)("Ledger"), "Gross Profit c/o", StringComparison.OrdinalIgnoreCase)
)
            '   Dim grossbroughtLossRow = pivotTable.AsEnumerable().FirstOrDefault(Function(r) r.Field(Of String)("Ledger").Equals("Gross Loss b/f", StringComparison.OrdinalIgnoreCase))

            Dim grossbroughtLossRow = pivotTable.AsEnumerable().FirstOrDefault(Function(r) String.Equals(r.Field(Of String)("Ledger"), "Gross Loss b/f", StringComparison.OrdinalIgnoreCase) OrElse
  String.Equals(r.Field(Of String)("Ledger"), "Gross Loss c/o", StringComparison.OrdinalIgnoreCase)
)

            ' Proceed if at least one row exists
            If grossBroughtProfitRow IsNot Nothing OrElse grossbroughtLossRow IsNot Nothing Then
                Dim newRow As DataRow = pivotTable.NewRow()
                newRow("Ledger") = "Gross P/L"
                newRow("IsGroup_Expenses") = 1
                newRow("GroupLevel") = 1
                For Each col As DataColumn In pivotTable.Columns
                    If col.ColumnName <> "Ledger" AndAlso col.ColumnName <> "IsGroup_Expenses" AndAlso col.ColumnName <> "Sno" AndAlso col.ColumnName <> "GroupLevel" AndAlso col.ColumnName <> "Level" AndAlso col.ColumnName <> "Group" AndAlso col.ColumnName <> "GroupSno" Then
                        Dim profitVal As Decimal = 0
                        Dim lossVal As Decimal = 0
                        If grossBroughtProfitRow IsNot Nothing Then
                            profitVal = Convert.ToDecimal(grossBroughtProfitRow(col.ColumnName))
                        End If
                        If grossbroughtLossRow IsNot Nothing Then
                            lossVal = Convert.ToDecimal(grossbroughtLossRow(col.ColumnName))
                        End If
                        ' Net: profit - loss
                        newRow(col.ColumnName) = profitVal - lossVal
                    End If
                Next
                pivotTable.Rows.Add(newRow)
                If grossBroughtProfitRow IsNot Nothing Then pivotTable.Rows.Remove(grossBroughtProfitRow)
                If grossbroughtLossRow IsNot Nothing Then pivotTable.Rows.Remove(grossbroughtLossRow)
            End If


            Dim NetProfitRow = pivotTable.AsEnumerable().FirstOrDefault(Function(r) r.Field(Of String)("Ledger").Equals("Nett Profit", StringComparison.OrdinalIgnoreCase))
            Dim NetLossRow = pivotTable.AsEnumerable().FirstOrDefault(Function(r) r.Field(Of String)("Ledger").Equals("Nett Loss", StringComparison.OrdinalIgnoreCase))


            If NetProfitRow IsNot Nothing OrElse NetLossRow IsNot Nothing Then
                Dim newRow As DataRow = pivotTable.NewRow()
                newRow("Ledger") = "Nett P/L"
                newRow("IsGroup_Expenses") = 1
                newRow("GroupLevel") = 1
                For Each col As DataColumn In pivotTable.Columns
                    If col.ColumnName <> "Ledger" AndAlso col.ColumnName <> "IsGroup_Expenses" AndAlso col.ColumnName <> "Sno" AndAlso col.ColumnName <> "GroupLevel" AndAlso col.ColumnName <> "Level" AndAlso col.ColumnName <> "Group" AndAlso col.ColumnName <> "GroupSno" Then
                        Dim profitVal As Decimal = 0
                        Dim lossVal As Decimal = 0
                        If NetProfitRow IsNot Nothing Then
                            profitVal = Convert.ToDecimal(NetProfitRow(col.ColumnName))
                        End If
                        If NetLossRow IsNot Nothing Then
                            lossVal = Convert.ToDecimal(NetLossRow(col.ColumnName))
                        End If
                        ' Net: profit - loss
                        newRow(col.ColumnName) = profitVal - lossVal
                    End If
                Next

                pivotTable.Rows.Add(newRow)

                If NetProfitRow IsNot Nothing Then pivotTable.Rows.Remove(NetProfitRow)
                If NetLossRow IsNot Nothing Then pivotTable.Rows.Remove(NetLossRow)
            End If

            For b As Integer = pivotTable.Rows.Count - 1 To 0 Step -1
                If pivotTable.Rows(b)("Ledger").ToString().Trim().Equals("Total", StringComparison.OrdinalIgnoreCase) Or pivotTable.Rows(b)("Ledger").ToString().Trim().Equals("Gross Loss c/o", StringComparison.OrdinalIgnoreCase) Or pivotTable.Rows(b)("Ledger").ToString().Trim().Equals("Gross Profit c/o", StringComparison.OrdinalIgnoreCase) Or pivotTable.Rows(b)("Ledger").ToString().Trim().Equals("Gross Loss b/f", StringComparison.OrdinalIgnoreCase) Or pivotTable.Rows(b)("Ledger").ToString().Trim().Equals("Gross Profit b/f", StringComparison.OrdinalIgnoreCase) Then
                    pivotTable.Rows(b).Delete()
                End If
            Next


            pivotTable.AcceptChanges()
            pvt = pivotTable

            Dim intsno As Integer
            Dim leg As String = ""
            If cboLedgerGroup.SelectedValue = "-1" Then
                For k As Integer = 0 To pivotTable.Rows.Count - 1

                    If pivotTable.Rows(k)("Ledger") = "Opening Stock" Then
                        pivotTable.Rows(k)("Sno") = 0
                        pivotTable.Rows(k)("Level") = 1
                        pivotTable.Rows(k)("Group") = "H"
                    End If

                    Dim excludedLedgersDI = New String() {"Opening Stock", "Direct Expenses", "InDirect Incomes", "Gross P/L", "Nett P/L", "InDirect Expenses", "Closing Stock"}

                    If pivotTable.Rows(k)("Ledger") = "Direct Incomes" Then
                        pivotTable.Rows(k)("Sno") = 1
                        pivotTable.Rows(k)("Level") = 1
                        pivotTable.Rows(k)("Group") = "H"
                        intsno = 4
                        For j = k + 1 To pivotTable.Rows.Count - 1

                            If pivotTable.Rows(j)("IsGroup_Expenses") = 0 And pivotTable.Rows(j)("GroupLevel") = 1 Then

                                pivotTable.Rows(j)("Level") = 2
                                pivotTable.Rows(j)("Sno") = 1 & "." & pivotTable.Rows(j)("Level")
                                pivotTable.Rows(j)("Group") = "H"
                            ElseIf pivotTable.Rows(j)("IsGroup_Expenses") = 1 AndAlso pivotTable.Rows(j)("GroupLevel") = 1 AndAlso Not excludedLedgersDI.Contains(pivotTable.Rows(j)("Ledger").ToString()) Then
                                '  intsno = intsno + 1
                                pivotTable.Rows(j)("Level") = 2
                                pivotTable.Rows(j)("Group") = "H"
                                pivotTable.Rows(j)("Sno") = 1 & "." & (1 + CInt(pivotTable.Rows(j)("Level")))
startDI:
                                For m = j + 1 To pivotTable.Rows.Count - 1
                                    If pivotTable.Rows(m)("IsGroup_Expenses") = 0 Then

                                        Dim level As Integer = 0
                                        level = pivotTable.Rows(m)("GroupLevel") + 1
                                        pivotTable.Rows(m)("Level") = level
                                        pivotTable.Rows(m)("Sno") = 1 & "." & (1 + CInt(level))
                                        pivotTable.Rows(m)("Group") = "S"
                                    ElseIf pivotTable.Rows(m)("IsGroup_Expenses") = 1 And pivotTable.Rows(m)("GroupLevel") > 1 Then
                                        '     pivotTable.Rows(m)("Sno") = 3
                                        Dim level As Integer = 0
                                        level = pivotTable.Rows(m)("GroupLevel") + 1
                                        If level < pivotTable.Rows(m - 1)("GroupLevel") Then
                                            pivotTable.Rows(m)("Level") = level
                                            pivotTable.Rows(m)("Group") = "H"
                                            pivotTable.Rows(m)("Sno") = 1 & "." & (1 + CInt(level))
                                            j = m
                                            GoTo startDI
                                            'Exit For
                                        Else
                                            pivotTable.Rows(m)("Level") = level
                                            pivotTable.Rows(m)("Group") = "H"
                                            pivotTable.Rows(m)("Sno") = 1 & "." & (1 + CInt(level))
                                        End If
                                    Else
                                        k = m - 1
                                        j = k
                                        Exit For
                                    End If
                                Next
                            Else
                                Exit For
                            End If

                        Next
                    End If

                    Dim excludedLedgersDIEXP = New String() {"Opening Stock", "Direct Incomes", "InDirect Incomes", "Gross P/L", "Nett P/L", "InDirect Expenses", "Closing Stock"}

                    If pivotTable.Rows(k)("Ledger") = "Direct Expenses" Then
                        pivotTable.Rows(k)("Sno") = 2
                        pivotTable.Rows(k)("Level") = 1
                        pivotTable.Rows(k)("Group") = "H"
                        intsno = 4
                        For j = k + 1 To pivotTable.Rows.Count - 1
                            '   If cboLedgerGroup.SelectedValue = "-1" Then
                            If pivotTable.Rows(j)("IsGroup_Expenses") = 0 And pivotTable.Rows(j)("GroupLevel") = 1 Then

                                pivotTable.Rows(j)("Level") = 2
                                pivotTable.Rows(j)("Group") = "H"
                                pivotTable.Rows(j)("Sno") = 2 & "." & pivotTable.Rows(j)("Level")
                            ElseIf pivotTable.Rows(j)("IsGroup_Expenses") = 1 AndAlso pivotTable.Rows(j)("GroupLevel") = 1 AndAlso Not excludedLedgersDIEXP.Contains(pivotTable.Rows(j)("Ledger").ToString()) Then
                                '  intsno = intsno + 1
                                pivotTable.Rows(j)("Level") = 2
                                pivotTable.Rows(j)("Group") = "H"
                                Dim Slevel As Double = pivotTable.Rows(j - 1)("Sno")
                                '   pivotTable.Rows(j)("Sno") = (0.1 + Slevel)
                                pivotTable.Rows(j)("Sno") = 2 & "." & (1 + CInt(pivotTable.Rows(j)("Level")))
StartDE:
                                For m = j + 1 To pivotTable.Rows.Count - 1
                                    If pivotTable.Rows(m)("IsGroup_Expenses") = 0 Then
                                        '  pivotTable.Rows(m)("Sno") = 5
                                        Dim level As Integer = 0
                                        level = pivotTable.Rows(m)("GroupLevel") + 1
                                        pivotTable.Rows(m)("Level") = level
                                        pivotTable.Rows(m)("Group") = "S"
                                        pivotTable.Rows(m)("Sno") = (0.1 + CDbl(pivotTable.Rows(j)("Sno")))
                                    ElseIf pivotTable.Rows(m)("IsGroup_Expenses") = 1 And pivotTable.Rows(m)("GroupLevel") > 1 Then
                                        '   pivotTable.Rows(m)("Sno") = 6
                                        Dim level As Integer = 0
                                        level = pivotTable.Rows(m)("GroupLevel") + 1
                                        If level < pivotTable.Rows(m - 1)("GroupLevel") Then
                                            pivotTable.Rows(m)("Level") = level
                                            pivotTable.Rows(m)("Group") = "H"
                                            pivotTable.Rows(m)("Sno") = 6 & "." & (1 + CInt(level))
                                            j = m
                                            GoTo StartDE
                                            'Exit For
                                        Else
                                            pivotTable.Rows(m)("Level") = level
                                            pivotTable.Rows(m)("Group") = "H"
                                            pivotTable.Rows(m)("Sno") = 6 & "." & (1 + CInt(level))
                                        End If
                                    Else
                                        k = m - 1
                                        j = k
                                        Exit For
                                    End If
                                Next
                            Else
                                Exit For
                            End If
                            ' Else
                            ' pivotTable.Rows(j)("Sno") = 2
                            ' End If
                        Next
                    End If


                    If pivotTable.Rows(k)("Ledger") = "Closing Stock" Then
                        pivotTable.Rows(k)("Sno") = 3
                        pivotTable.Rows(k)("Level") = 1
                        pivotTable.Rows(k)("Group") = "H"
                        pivotTable.Rows(k)("GroupSno") = "003"
                    End If

                    If pivotTable.Rows(k)("Ledger") = "Gross P/L" Then
                        pivotTable.Rows(k)("Sno") = 4
                        pivotTable.Rows(k)("Level") = 1
                        pivotTable.Rows(k)("Group") = "H"
                        pivotTable.Rows(k)("GroupSno") = "004"

                    End If


                    Dim excludedLedgersINDI = New String() {"Opening Stock", "Direct Incomes", "InDirect Expenses", "Gross P/L", "Nett P/L", "Direct Expenses", "Closing Stock"}

                    If pivotTable.Rows(k)("Ledger") = "InDirect Incomes" Then
                        pivotTable.Rows(k)("Sno") = 5
                        pivotTable.Rows(k)("Level") = 1
                        pivotTable.Rows(k)("Group") = "H"
                        intsno = 4
                        For j = k + 1 To pivotTable.Rows.Count - 1
                            '   If cboLedgerGroup.SelectedValue = "-1" Then
                            If pivotTable.Rows(j)("IsGroup_Expenses") = 0 And pivotTable.Rows(j)("GroupLevel") = 1 Then

                                pivotTable.Rows(j)("Level") = 2
                                pivotTable.Rows(j)("Group") = "H"
                                pivotTable.Rows(j)("Sno") = 5 & "." & pivotTable.Rows(j)("Level")
                            ElseIf pivotTable.Rows(j)("IsGroup_Expenses") = 1 AndAlso pivotTable.Rows(j)("GroupLevel") = 1 AndAlso Not excludedLedgersINDI.Contains(pivotTable.Rows(j)("Ledger").ToString()) Then
                                '  intsno = intsno + 1
                                pivotTable.Rows(j)("Level") = 2
                                pivotTable.Rows(j)("Group") = "H"
                                pivotTable.Rows(j)("Sno") = 5 & "." & (1 + CInt(pivotTable.Rows(j)("Level")))
startIDI:
                                For m = j + 1 To pivotTable.Rows.Count - 1
                                    If pivotTable.Rows(m)("IsGroup_Expenses") = 0 Then
                                        '   pivotTable.Rows(m)("Sno") = 9
                                        Dim level As Integer = 0
                                        level = pivotTable.Rows(m)("GroupLevel") + 1
                                        pivotTable.Rows(m)("Level") = level
                                        pivotTable.Rows(m)("Group") = "S"
                                        pivotTable.Rows(m)("Sno") = 5 & "." & (1 + CInt(level))
                                    ElseIf pivotTable.Rows(m)("IsGroup_Expenses") = 1 And pivotTable.Rows(m)("GroupLevel") > 1 Then
                                        ' pivotTable.Rows(m)("Sno") = 10
                                        Dim level As Integer = 0
                                        level = pivotTable.Rows(m)("GroupLevel") + 1
                                        If level < pivotTable.Rows(m - 1)("GroupLevel") Then
                                            pivotTable.Rows(m)("Level") = level
                                            pivotTable.Rows(m)("Group") = "H"
                                            pivotTable.Rows(m)("Sno") = 6 & "." & (1 + CInt(level))
                                            j = m
                                            GoTo startIDI
                                            'Exit For
                                        Else
                                            pivotTable.Rows(m)("Level") = level
                                            pivotTable.Rows(m)("Group") = "H"
                                            pivotTable.Rows(m)("Sno") = 6 & "." & (1 + CInt(level))
                                        End If
                                    Else
                                        k = m - 1
                                        j = k
                                        Exit For
                                    End If
                                Next
                            Else
                                Exit For
                            End If
                            '  Else
                            '   pivotTable.Rows(j)("Sno") = 5
                            '  End If
                        Next
                    End If

                    Dim excludedLedgersINDIEXP = New String() {"Opening Stock", "Direct Incomes", "InDirect Incomes", "Gross P/L", "Nett P/L", "Direct Expenses", "Closing Stock"}

                    If pivotTable.Rows(k)("Ledger") = "InDirect Expenses" Then
                        pivotTable.Rows(k)("Sno") = 6
                        pivotTable.Rows(k)("Level") = 1
                        pivotTable.Rows(k)("Group") = "H"
                        For j = k + 1 To pivotTable.Rows.Count - 1
                            '     If cboLedgerGroup.SelectedValue = "-1" Then
                            If pivotTable.Rows(j)("IsGroup_Expenses") = 0 And pivotTable.Rows(j)("GroupLevel") = 1 Then

                                pivotTable.Rows(j)("Level") = 2
                                pivotTable.Rows(j)("Group") = "H"
                                pivotTable.Rows(j)("Sno") = 6 & "." & pivotTable.Rows(j)("Level")
                            ElseIf pivotTable.Rows(j)("IsGroup_Expenses") = 1 AndAlso pivotTable.Rows(j)("GroupLevel") = 1 AndAlso Not excludedLedgersINDIEXP.Contains(pivotTable.Rows(j)("Ledger").ToString()) Then
                                '  intsno = intsno + 1
                                pivotTable.Rows(j)("Level") = 2
                                pivotTable.Rows(j)("Group") = "H"
                                pivotTable.Rows(j)("Sno") = 6 & "." & (1 + CInt(pivotTable.Rows(j)("Level")))
startIDE:
                                For m = j + 1 To pivotTable.Rows.Count - 1
                                    If pivotTable.Rows(m)("IsGroup_Expenses") = 0 Then

                                        Dim level As Integer = 0
                                        level = pivotTable.Rows(m)("GroupLevel") + 1
                                        pivotTable.Rows(m)("Level") = level
                                        pivotTable.Rows(m)("Group") = "S"
                                        pivotTable.Rows(m)("Sno") = 6 & "." & (1 + CInt(level))
                                    ElseIf pivotTable.Rows(m)("IsGroup_Expenses") = 1 And pivotTable.Rows(m)("GroupLevel") > 1 Then
                                        '   pivotTable.Rows(m)("Sno") = 13
                                        Dim level As Integer = 0
                                        level = pivotTable.Rows(m)("GroupLevel") + 1
                                        If level < pivotTable.Rows(m - 1)("GroupLevel") Then
                                            pivotTable.Rows(m)("Level") = level
                                            pivotTable.Rows(m)("Group") = "H"
                                            pivotTable.Rows(m)("Sno") = 6 & "." & (1 + CInt(level))
                                            j = m
                                            GoTo startIDE
                                            'Exit For
                                        Else
                                            pivotTable.Rows(m)("Level") = level
                                            pivotTable.Rows(m)("Group") = "H"
                                            pivotTable.Rows(m)("Sno") = 6 & "." & (1 + CInt(level))
                                        End If

                                    Else
                                        k = m - 1
                                        j = k
                                        Exit For
                                    End If
                                Next
                            Else
                                Exit For
                            End If
                            '  Else
                            'pivotTable.Rows(j)("Sno") = 6
                            '  End If
                        Next
                    End If

                    If pivotTable.Rows(k)("Ledger") = "Nett P/L" Then
                        pivotTable.Rows(k)("Sno") = 7
                        pivotTable.Rows(k)("Level") = 1
                        pivotTable.Rows(k)("Group") = "H"
                        pivotTable.Rows(k)("GroupSno") = "007"

                    End If
                Next
            Else
                Dim ledgername As String = cboLedgerGroup.SelectedItem.Text
                Select Case ledgername
                    Case "Direct Incomes"
                        For j As Integer = 0 To pivotTable.Rows.Count - 1
                            '   If cboLedgerGroup.SelectedValue = "-1" Then
                            If pivotTable.Rows(j)("IsGroup_Expenses") = 0 And pivotTable.Rows(j)("GroupLevel") = 1 Then

                                pivotTable.Rows(j)("Level") = 2
                                pivotTable.Rows(j)("Group") = "H"
                                pivotTable.Rows(j)("Sno") = 2 & "." & pivotTable.Rows(j)("Level")
                            ElseIf pivotTable.Rows(j)("Ledger").ToString() = "Direct Incomes" Then

                                pivotTable.Rows(j)("Level") = 1
                                pivotTable.Rows(j)("Group") = "H"
                                pivotTable.Rows(j)("Sno") = 2 & "." & pivotTable.Rows(j)("Level")

                            ElseIf pivotTable.Rows(j)("IsGroup_Expenses") = 1 AndAlso pivotTable.Rows(j)("GroupLevel") = 1 AndAlso Not pivotTable.Rows(j)("Ledger").ToString() = "Direct Incomes" Then
                                '  intsno = intsno + 1
                                pivotTable.Rows(j)("Level") = 2
                                pivotTable.Rows(j)("Group") = "H"
                                '  Dim Slevel As Double = pivotTable.Rows(j - 1)("Sno")
                                '   pivotTable.Rows(j)("Sno") = (0.1 + Slevel)
                                pivotTable.Rows(j)("Sno") = 2 & "." & (1 + CInt(pivotTable.Rows(j)("Level")))
startDI1:
                                For m = j + 1 To pivotTable.Rows.Count - 1
                                    If pivotTable.Rows(m)("IsGroup_Expenses") = 0 Then
                                        '  pivotTable.Rows(m)("Sno") = 5
                                        Dim level As Integer = 0
                                        level = pivotTable.Rows(m)("GroupLevel") + 1
                                        pivotTable.Rows(m)("Level") = level
                                        pivotTable.Rows(m)("Group") = "S"
                                        pivotTable.Rows(m)("Sno") = (0.1 + CDbl(pivotTable.Rows(j)("Sno")))
                                    ElseIf pivotTable.Rows(m)("IsGroup_Expenses") = 1 And pivotTable.Rows(m)("GroupLevel") > 1 Then
                                        '   pivotTable.Rows(m)("Sno") = 6
                                        Dim level As Integer = 0
                                        level = pivotTable.Rows(m)("GroupLevel") + 1
                                        If level < pivotTable.Rows(m - 1)("GroupLevel") Then
                                            pivotTable.Rows(m)("Level") = level
                                            pivotTable.Rows(m)("Group") = "H"
                                            pivotTable.Rows(m)("Sno") = 6 & "." & (1 + CInt(level))
                                            j = m
                                            GoTo startDI1
                                            'Exit For
                                        Else
                                            pivotTable.Rows(m)("Level") = level
                                            pivotTable.Rows(m)("Group") = "H"
                                            pivotTable.Rows(m)("Sno") = 6 & "." & (1 + CInt(level))
                                        End If
                                    Else
                                        j = m - 1
                                        Exit For
                                    End If
                                Next
                            Else
                                Exit For
                            End If
                        Next


                    Case "Direct Expenses"
                        For j As Integer = 0 To pivotTable.Rows.Count - 1
                            '   If cboLedgerGroup.SelectedValue = "-1" Then
                            If pivotTable.Rows(j)("IsGroup_Expenses") = 0 And pivotTable.Rows(j)("GroupLevel") = 1 Then

                                pivotTable.Rows(j)("Level") = 2
                                pivotTable.Rows(j)("Group") = "H"
                                pivotTable.Rows(j)("Sno") = 2 & "." & pivotTable.Rows(j)("Level")
                            ElseIf pivotTable.Rows(j)("Ledger").ToString() = "Direct Expenses" Then

                                pivotTable.Rows(j)("Level") = 1
                                pivotTable.Rows(j)("Group") = "H"
                                pivotTable.Rows(j)("Sno") = 2 & "." & pivotTable.Rows(j)("Level")

                            ElseIf pivotTable.Rows(j)("IsGroup_Expenses") = 1 AndAlso pivotTable.Rows(j)("GroupLevel") = 1 AndAlso Not pivotTable.Rows(j)("Ledger").ToString() = "Direct Expenses" Then
                                '  intsno = intsno + 1
                                pivotTable.Rows(j)("Level") = 2
                                pivotTable.Rows(j)("Group") = "H"
                                '  Dim Slevel As Double = pivotTable.Rows(j - 1)("Sno")
                                '   pivotTable.Rows(j)("Sno") = (0.1 + Slevel)
                                pivotTable.Rows(j)("Sno") = 2 & "." & (1 + CInt(pivotTable.Rows(j)("Level")))
startDE1:
                                For m = j + 1 To pivotTable.Rows.Count - 1
                                    If pivotTable.Rows(m)("IsGroup_Expenses") = 0 Then
                                        '  pivotTable.Rows(m)("Sno") = 5
                                        Dim level As Integer = 0
                                        level = pivotTable.Rows(m)("GroupLevel") + 1
                                        pivotTable.Rows(m)("Level") = level
                                        pivotTable.Rows(m)("Group") = "S"
                                        pivotTable.Rows(m)("Sno") = (0.1 + CDbl(pivotTable.Rows(j)("Sno")))
                                    ElseIf pivotTable.Rows(m)("IsGroup_Expenses") = 1 And pivotTable.Rows(m)("GroupLevel") > 1 Then
                                        '   pivotTable.Rows(m)("Sno") = 6
                                        Dim level As Integer = 0
                                        level = pivotTable.Rows(m)("GroupLevel") + 1
                                        If level < pivotTable.Rows(m - 1)("GroupLevel") Then
                                            pivotTable.Rows(m)("Level") = level
                                            pivotTable.Rows(m)("Group") = "H"
                                            pivotTable.Rows(m)("Sno") = 6 & "." & (1 + CInt(level))
                                            j = m
                                            GoTo startDE1
                                            'Exit For
                                        Else
                                            pivotTable.Rows(m)("Level") = level
                                            pivotTable.Rows(m)("Group") = "H"
                                            pivotTable.Rows(m)("Sno") = 6 & "." & (1 + CInt(level))
                                        End If
                                    Else
                                        j = m - 1
                                        Exit For
                                    End If
                                Next
                            Else
                                Exit For
                            End If
                        Next


                    Case "InDirect Incomes"
                        For j As Integer = 0 To pivotTable.Rows.Count - 1
                            '   If cboLedgerGroup.SelectedValue = "-1" Then
                            If pivotTable.Rows(j)("IsGroup_Expenses") = 0 And pivotTable.Rows(j)("GroupLevel") = 1 Then

                                pivotTable.Rows(j)("Level") = 2
                                pivotTable.Rows(j)("Group") = "H"
                                pivotTable.Rows(j)("Sno") = 2 & "." & pivotTable.Rows(j)("Level")
                            ElseIf pivotTable.Rows(j)("Ledger").ToString() = "InDirect Incomes" Then

                                pivotTable.Rows(j)("Level") = 1
                                pivotTable.Rows(j)("Group") = "H"
                                pivotTable.Rows(j)("Sno") = 2 & "." & pivotTable.Rows(j)("Level")

                            ElseIf pivotTable.Rows(j)("IsGroup_Expenses") = 1 AndAlso pivotTable.Rows(j)("GroupLevel") = 1 AndAlso Not pivotTable.Rows(j)("Ledger").ToString() = "InDirect Incomes" Then
                                '  intsno = intsno + 1
                                pivotTable.Rows(j)("Level") = 2
                                pivotTable.Rows(j)("Group") = "H"
                                '  Dim Slevel As Double = pivotTable.Rows(j - 1)("Sno")
                                '   pivotTable.Rows(j)("Sno") = (0.1 + Slevel)
                                pivotTable.Rows(j)("Sno") = 2 & "." & (1 + CInt(pivotTable.Rows(j)("Level")))
startIDI1:
                                For m = j + 1 To pivotTable.Rows.Count - 1
                                    If pivotTable.Rows(m)("IsGroup_Expenses") = 0 Then
                                        '  pivotTable.Rows(m)("Sno") = 5
                                        Dim level As Integer = 0
                                        level = pivotTable.Rows(m)("GroupLevel") + 1
                                        pivotTable.Rows(m)("Level") = level
                                        pivotTable.Rows(m)("Group") = "S"
                                        pivotTable.Rows(m)("Sno") = (0.1 + CDbl(pivotTable.Rows(j)("Sno")))
                                    ElseIf pivotTable.Rows(m)("IsGroup_Expenses") = 1 And pivotTable.Rows(m)("GroupLevel") > 1 Then
                                        '   pivotTable.Rows(m)("Sno") = 6
                                        Dim level As Integer = 0
                                        level = pivotTable.Rows(m)("GroupLevel") + 1
                                        If level < pivotTable.Rows(m - 1)("GroupLevel") Then
                                            pivotTable.Rows(m)("Level") = level
                                            pivotTable.Rows(m)("Group") = "H"
                                            pivotTable.Rows(m)("Sno") = 6 & "." & (1 + CInt(level))
                                            j = m
                                            GoTo startIDI1
                                            'Exit For
                                        Else
                                            pivotTable.Rows(m)("Level") = level
                                            pivotTable.Rows(m)("Group") = "H"
                                            pivotTable.Rows(m)("Sno") = 6 & "." & (1 + CInt(level))
                                        End If
                                    Else
                                        j = m - 1
                                        Exit For
                                    End If
                                Next
                            Else
                                Exit For
                            End If
                        Next

                    Case "InDirect Expenses"
                        For j As Integer = 0 To pivotTable.Rows.Count - 1
                            '   If cboLedgerGroup.SelectedValue = "-1" Then
                            If pivotTable.Rows(j)("IsGroup_Expenses") = 0 And pivotTable.Rows(j)("GroupLevel") = 1 Then

                                pivotTable.Rows(j)("Level") = 2
                                pivotTable.Rows(j)("Group") = "H"
                                pivotTable.Rows(j)("Sno") = 2 & "." & pivotTable.Rows(j)("Level")
                            ElseIf pivotTable.Rows(j)("Ledger").ToString() = "InDirect Expenses" Then

                                pivotTable.Rows(j)("Level") = 1
                                pivotTable.Rows(j)("Group") = "H"
                                pivotTable.Rows(j)("Sno") = 2 & "." & pivotTable.Rows(j)("Level")

                            ElseIf pivotTable.Rows(j)("IsGroup_Expenses") = 1 AndAlso pivotTable.Rows(j)("GroupLevel") = 1 AndAlso Not pivotTable.Rows(j)("Ledger").ToString() = "InDirect Expenses" Then
                                '  intsno = intsno + 1
                                pivotTable.Rows(j)("Level") = 2
                                pivotTable.Rows(j)("Group") = "H"
                                '  Dim Slevel As Double = pivotTable.Rows(j - 1)("Sno")
                                '   pivotTable.Rows(j)("Sno") = (0.1 + Slevel)
                                pivotTable.Rows(j)("Sno") = 2 & "." & (1 + CInt(pivotTable.Rows(j)("Level")))
startIDE1:
                                For m = j + 1 To pivotTable.Rows.Count - 1
                                    If pivotTable.Rows(m)("IsGroup_Expenses") = 0 Then
                                        '  pivotTable.Rows(m)("Sno") = 5
                                        Dim level As Integer = 0
                                        level = pivotTable.Rows(m)("GroupLevel") + 1
                                        pivotTable.Rows(m)("Level") = level
                                        pivotTable.Rows(m)("Group") = "S"
                                        pivotTable.Rows(m)("Sno") = (0.1 + CDbl(pivotTable.Rows(j)("Sno")))
                                    ElseIf pivotTable.Rows(m)("IsGroup_Expenses") = 1 And pivotTable.Rows(m)("GroupLevel") > 1 Then
                                        '   pivotTable.Rows(m)("Sno") = 6
                                        Dim level As Integer = 0
                                        level = pivotTable.Rows(m)("GroupLevel") + 1
                                        pivotTable.Rows(m)("Level") = level
                                        If level < pivotTable.Rows(m - 1)("GroupLevel") Then
                                            pivotTable.Rows(m)("Level") = level
                                            pivotTable.Rows(m)("Group") = "H"
                                            pivotTable.Rows(m)("Sno") = 6 & "." & (1 + CInt(level))
                                            j = m
                                            GoTo startIDE1
                                            'Exit For
                                        Else
                                            pivotTable.Rows(m)("Level") = level
                                            pivotTable.Rows(m)("Group") = "H"
                                            pivotTable.Rows(m)("Sno") = 6 & "." & (1 + CInt(level))
                                        End If
                                    Else
                                        j = m - 1
                                        Exit For
                                    End If
                                Next
                            Else
                                Exit For
                            End If
                        Next
                End Select




            End If
            For b As Integer = pivotTable.Rows.Count - 1 To 0 Step -1
                If pivotTable.Rows(b)("Ledger").ToString().Trim().Equals("Total", StringComparison.OrdinalIgnoreCase) Or pivotTable.Rows(b)("Ledger").ToString().Trim().Equals("Gross Loss c/o", StringComparison.OrdinalIgnoreCase) Or pivotTable.Rows(b)("Ledger").ToString().Trim().Equals("Gross Profit c/o", StringComparison.OrdinalIgnoreCase) Then
                    pivotTable.Rows(b).Delete()
                End If
            Next
            pivotTable.AcceptChanges()
            If pivotTable.Rows.Count > 0 Then
                '             Dim sortedTable As DataTable = pivotTable.AsEnumerable().
                'Where(Function(row) Not row.IsNull("Sno") AndAlso Not String.IsNullOrWhiteSpace(row("Sno").ToString())).
                'OrderBy(Function(row) Convert.ToDecimal(row("Sno"))).
                Dim sortedTable As DataTable = pivotTable.AsEnumerable().
             Where(Function(row) Not row.IsNull("GroupSno") AndAlso Not String.IsNullOrWhiteSpace(row("GroupSno").ToString())).
             OrderBy(Function(row) Convert.ToString(row("GroupSno"))).
                     CopyToDataTable()
                Session("dsPLYearWiseDetail") = sortedTable
            Else
                Session("dsPLYearWiseDetail") = pivotTable
            End If

        Catch ex As Exception
        End Try
    End Sub
   
End Class
