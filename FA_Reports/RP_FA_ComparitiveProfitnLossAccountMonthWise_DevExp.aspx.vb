Imports System
Imports System.Data
Imports DevExpress.Web.ASPxGridView
Imports DevExpress.Web.ASPxGridView.Export
Imports System.Globalization
Imports System.Drawing.Color
Imports DevExpress.XtraReports.UI
Imports DevExpress.Web.ASPxEditors
Imports DevExpress.XtraExport.ExportCacheCellStyle
Imports DevExpress.Web.ASPxTabControl
Imports DevExpress.XtraExport.XlsCell
Imports DBAccess.DBAccess
Imports DevExpress.XtraPrinting
Imports DevExpress.Web

Imports DevExpress.XtraGrid.View
Partial Class FA_Reports_RP_FA_ComparitiveProfitnLossAccountMonthWise_DevExp
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim dsUr As New DataSet
    Dim FGR As DataTable
    Dim modRights As New ModuleRights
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
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "test", "<script language='javascript'>RequestHandlerload();</script>")
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            If Not Page.IsPostBack Then
                If Not Session("FinYear") Is Nothing Then
                    hidFinStartDate.Value = Format(DateSerial(Session("FinYear"), 4, 1), "dd-MMM-yyyy")
                    hidFinEndDate.Value = Format(DateSerial(Session("FinYear") + 1, 3, 31), "dd-MMM-yyyy")
                    hidCurrDt.Value = dbac.fn_LocalDt(Session("timeoffset"))
                    txtDateFrom.Value = hidFinStartDate.Value
                    SetDefaultDate()
                End If
            End If
            'hidCurrDt.Value = dbac.fn_LocalDt(Session("timeoffset"))

            If Not Page.IsPostBack Then
                'txtDateFrom.Value = hidFinStartDate.Value
                'txtDateTo.Value = hidFinEndDate.Value
                sb_ModuleDet()
                'SetDefaultDate()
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
                If ChkDetailed.Checked = True Then
                    sb_LoadReportDetail()
                Else
                    sb_LoadReport()
                End If

            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub SetDefaultDate()
        Dim dtTodayDate As Date
        dtTodayDate = dbac.fn_LocalDt(Session("offset"))

        'If dtTodayDate >= hidFinStartDate.Value And dtTodayDate <= hidFinEndDate.Value Then
        '    txtDateTo.Value = Format(dtTodayDate, "dd-MMM-yyyy")
        'Else
        txtDateTo.Value = hidFinEndDate.Value
        'End If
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
        dbac.ModuleId = ModuleRights.ModuleEnumtype.MonthWiseProfitLoss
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

    End Sub

    Private Sub sb_LoadReportDetail()

    End Sub



    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            If ChkDetailed.Checked = True Then
                FillDataSet_Detailed()
            Else
                FillDataSet()

            End If

            PrepareCompInfo()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Private Sub FillDataSet_Detailed()
        Dim alParam As New ArrayList
        Dim alTblNm As New ArrayList
        Dim dsCompanyInfo As New DataSet
        Dim dsPLMonthWiseDetail As New DS_FA_ComparitveProfitandLossMonthWisedetail

        Dim dtFromDate As Date = CDate(txtDateFrom.Value)
        Dim dtToDate As Date = CDate(txtDateTo.Value)
        Dim FinYear As Integer
        Dim intfromFinYear As Integer = CDate(txtDateFrom.Value).Year
        Dim intFromDateMon As Integer = CDate(txtDateFrom.Value).Month
        Dim intFromNoofdays As Integer = Date.DaysInMonth(intfromFinYear, intFromDateMon)
        Dim dtFromLastDate As Date = New Date(intfromFinYear, intFromDateMon, intFromNoofdays)
        dtToDate = dtFromLastDate

        Dim inttoFinYear As Integer = CDate(txtDateTo.Value).Year
        Dim intTODateMon As Integer = CDate(txtDateTo.Value).Month
        Dim intToNoofdays As Integer = Date.DaysInMonth(inttoFinYear, intTODateMon)
        Dim dtToLastDate As Date = New Date(inttoFinYear, intTODateMon, intToNoofdays)

        Dim strparam As String
        Dim intMonthsbetween As Integer = intTODateMon - intFromDateMon
        If intTODateMon >= 1 And intfromFinYear <> inttoFinYear Then
            intMonthsbetween = (12 - intFromDateMon) + intTODateMon

        End If



        If intFromDateMon <= 3 And (Session("FinYear") = intfromFinYear) Then
            intfromFinYear = intfromFinYear - 1
        End If
        If intTODateMon <= 3 Then
            ' inttoFinYear = inttoFinYear - 1
        End If
        Dim intYearDiff As Integer = inttoFinYear - intfromFinYear
        FinYear = intfromFinYear
        Dim intIndex As Integer
        Dim sFromDate As String = ""
        Dim sToDate As String = ""
        Dim fromMonth As Integer
        sFromDate = Format(DateSerial(intfromFinYear, intFromDateMon, CDate(txtDateFrom.Value).Day), "dd-MMM-yyyy")
        sToDate = Format(DateSerial(intfromFinYear, intFromDateMon, intFromNoofdays), "dd-MMM-yyyy")
        fromMonth = intFromDateMon
        For intIndex = 0 To intMonthsbetween
            strparam = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
            If cboBranch.SelectedValue = "-1" Then
                strparam &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            Else
                strparam &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboBranch.SelectedValue, 1)
            End If
            '  strparam &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboBranch.SelectedValue, 1)
            strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, FinYear, 1)
            strparam &= dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDate, CDate(sFromDate), 1)
            If intIndex = intMonthsbetween Then
                sToDate = Format(CDate(txtDateTo.Value), "dd-MMM-yyyy")

            End If
            strparam &= dbac.fn_concat("DateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDate, CDate(sToDate), 1)
            strparam &= dbac.fn_concat("HideZeroValues", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, "", 1)
            strparam &= dbac.fn_concat("IsOpening", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
            strparam &= dbac.fn_concat("Order", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intIndex + 1, 0)
            intFromDateMon = CDate(sFromDate).Month + 1
            fromMonth = fromMonth + 1
            If fromMonth > 12 Then
                intFromDateMon = (fromMonth - 12)
                If fromMonth = 13 Then
                    intfromFinYear = intfromFinYear + 1
                End If

                'inttoFinYear()
            End If


            intFromNoofdays = Date.DaysInMonth(intfromFinYear, intFromDateMon)
            dtFromDate = New Date(intfromFinYear, intFromDateMon, 1)
            dtFromDate = Format(DateSerial(intfromFinYear, intFromDateMon, 1), "dd-MMM-yyyy")
            intToNoofdays = Date.DaysInMonth(inttoFinYear, intFromDateMon)
            dtToDate = New Date(inttoFinYear, intFromDateMon, intToNoofdays)
            dtToDate = Format(DateSerial(inttoFinYear, intFromDateMon, intToNoofdays), "dd-MMM-yyyy")
            If intMonthsbetween = (intFromDateMon - 1) Then
                dtToDate = Format(DateSerial(inttoFinYear, intFromDateMon, CDate(txtDateTo.Value).Day), "dd-MMM-yyyy")

            End If
            sFromDate = Format(DateSerial(intfromFinYear, intFromDateMon, 1), "dd-MMM-yyyy")
            sToDate = Format(DateSerial(intfromFinYear, intFromDateMon, intFromNoofdays), "dd-MMM-yyyy")
            If intIndex = intMonthsbetween Then
                dtToDate = CDate(txtDateTo.Value)

            End If
            ''RP_FA_10064_ComparitiveProfitAndLossMonthWiseDetailSampleee
            ''dsPL.Tables("dtPnLBr").Clear()
            dbac.fn_ReportDataSet("RP_FA_10064_ComparitiveProfitAndLossMonthWiseDetail", strparam, dsPLMonthWiseDetail, "dtProfitnLoss_CompartiveMonthWiseDetail", 120)
        Next


        Session("dsPLMonthWiseDetail") = dsPLMonthWiseDetail

        grdmonth.DataSource = Session("dsPLMonthWiseDetail")
        grdmonth.DataBind()


    End Sub

    Private Sub FillDataSet()
        '  Throw New NotImplementedException
    End Sub

    Private Sub PrepareCompInfo()
        ' Throw New NotImplementedException
    End Sub

End Class
