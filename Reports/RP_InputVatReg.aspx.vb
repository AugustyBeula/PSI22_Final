Imports System.Data.SqlClient
Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine

Partial Class Reports_RP_InputVatReg
    Inherits System.Web.UI.Page
    Dim crReportDocument As New ReportDocument()
    Dim ds As New System.Data.DataSet
    Dim DSInputVat As New DSInputVatReg
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim alstrSQL As String
    Dim strsql As String
    Dim ReportFileName As String
    Dim strdatime As String
    Dim strfinyear As String
    Dim strvat As String
    Dim strTitle As String
    Dim rpCurDate As String
    Dim modRights As New ModuleRights
    Dim dtFinDS As DataTable
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        strdatime = dbac.fn_LocalDt(Session("offset"))
        strfinyear = Session("Finyear")

        'hidCurrDt.Value = strdatime

        Me.ClientScript.RegisterStartupScript(Me.GetType, "test", "<script language='javascript'>RequestHandlerload();</script>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")

        Me.btnSearch.Attributes.Add("OnClick", "return fnFromToDateCompare();")

        Me.lblErrMsg.Text = ""
        strdatime = dbac.fn_LocalDt(Session("offset"))
        If Request.QueryString("flag") = 1 Then
            strTitle = " Tax Report (Input)"
            lbltitle.Text = " Tax Report (Input)"
        Else
            strTitle = " Tax Report (Output)"
            lbltitle.Text = " Tax Report (Output)"
        End If
        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        sb_ModuleDet()

      

        If Not Page.IsPostBack Then
            db_loaddropdown()
            'Dhanam
            If Not Session("FinYear") Is Nothing Then
                hidFinStartDate.Value = Format(DateSerial(Session("FinYear"), 4, 1), "dd-MMM-yyyy")
                hidFinEndDate.Value = Format(DateSerial(Session("FinYear") + 1, 3, 31), "dd-MMM-yyyy")
                txtDateFrom.Value = Format(DateSerial(Session("FinYear"), 4, 1), "dd-MMM-yyyy")
            End If
            hidCurrDt.Value = dbac.fn_LocalDt(Session("offset"))
            setDefaultDate()
            'Dhanam

            'If Year(strdatime) = Session("finyear") Then
            '    txtDateFrom.Value = "1-Apr-" & Session("FinYear")
            '    txtDateTo.Value = strdatime
            'Else
            '    txtDateFrom.Value = "1-Apr-" & Session("FinYear")
            '    txtDateTo.Value = "31-Mar-" & Session("FinYear")
            'End If
            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            sb_Rights()

        Else
            'Me.sb_SetParamValues()
            'sb_FillDataSets()
            'sb_LoadReport()
        End If


    End Sub

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Try
            crReportDocument.Close()
            crReportDocument.Dispose()
            Me.InputVat = Nothing
            GC.Collect()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub


    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try

            DSInputVat.Clear()

            Me.sb_SetParamValues()
            sb_FillDataSets()
            'sb_LoadReport()

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click

        Try
            cboVat.SelectedIndex = 0
            Me.txtDateFrom.Value = hidFinStartDate.Value
            Me.txtDateTo.Value = hidCurrDt.Value
            'If Year(strdatime) = Session("finyear") Then
            '    txtDateFrom.Value = "1-Apr-" & Session("FinYear")
            '    txtDateTo.Value = strdatime
            'Else
            '    txtDateFrom.Value = "1-Apr-" & Session("FinYear")
            '    txtDateTo.Value = "31-Mar-" & Session("FinYear")
            'End If

            Session("InputVatStatus") = Nothing
            InputVat.ReportSource = Nothing
            DSInputVat.Clear()

        Catch ex As Exception

        End Try


    End Sub
    Private Sub sb_FillDataSets()

        Try

            'If Request.QueryString("flag") = 1 Then
            '    alstrSQL = "RP_00183_S_InputVatStatus"
            'Else
            '    alstrSQL = "RP_00184_S_OutputVatStatus"
            'End If


            strparam = ""
            If cboVat.SelectedIndex = 0 Then
                strparam &= dbac.fn_concat("VatID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            ElseIf cboVat.SelectedIndex = 1 Then
                strparam &= dbac.fn_concat("VatID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            Else
                strparam &= dbac.fn_concat("VatID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboVat.SelectedItem.Value, 1)
            End If
            If IsDate(txtDateFrom.Value) Then
                strparam &= dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtDateFrom.Value, 1)
            Else
                strparam &= dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
            End If
            If IsDate(txtDateTo.Value) Then
                strparam &= dbac.fn_concat("DateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtDateTo.Value, 1)
            Else
                strparam &= dbac.fn_concat("DateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
            End If
            If cboVat.SelectedIndex = 0 Then
                strparam &= dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 1)
            ElseIf cboVat.SelectedIndex = 1 Then
                strparam &= dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 2, 1)
            Else
                strparam &= dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
            End If

            strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
            strparam &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("Finyear"), 0)
            DSInputVat.Clear()
            If Request.QueryString("flag") = 1 Then
                'Dhanam-07-Mar-2011
                Dim dsIT As New DataSet
                dsIT = dbac.fn_sp_DataSetTblNm("RP_00183_S_InputVatStatus", strparam, "InputVatStatus")
                dtFinDS = dsIT.Tables("InputVatStatus")
                dtFinDS.Columns.Remove("ODate")
                dtFinDS.AcceptChanges()
                'dsIT.Tables("InputVatStatus").Rows(Visible)("ODate") = False
                Session("InputVatStatus") = dtFinDS 'dsIT.Tables("InputVatStatus")

                'dbac.fn_ReportDataSet(alstrSQL, strparam, DSInputVat, "InputVatStatus")
                'Session("InputVatStatus") = DSInputVat.Tables("InputVatStatus")
            Else
                'Dhanam-07-Mar-2011
                Dim dsOT As New DataSet
                dsOT = dbac.fn_sp_DataSetTblNm("RP_00184_S_OutputVatStatus", strparam, "OutputVatStatus")
                Session("OutputVatStatus") = dsOT.Tables("OutputVatStatus")
                'dbac.fn_ReportDataSet(alstrSQL, strparam, DSInputVat, "OutputVatStatus")
                'Session("OutputVatStatus") = DSInputVat.Tables("OutputVatStatus")
            End If

            If Request.QueryString("flag") = 1 Then
                If (Not Session("InputVatStatus") Is Nothing) Then
                    Response.Redirect("../Reports/RP_ConvertToExcel.aspx?flag=1")
                End If
            Else
                If (Not Session("OutputVatStatus") Is Nothing) Then
                    Response.Redirect("../Reports/RP_ConvertToExcel.aspx?flag=2")
                End If
            End If


        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub
    Private Sub sb_SetParamValues()
        If Me.cboVat.SelectedItem.Value = 0 Then
            strvat = "Tax : All"
        Else
            strvat = "Tax : " & Me.cboVat.SelectedItem.Text
        End If

        If IsDate(Me.txtDateFrom.Value) And IsDate(Me.txtDateTo.Value) Then
            rpCurDate = "Date: " & CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")) & " to " & CStr(Format(CDate(txtDateTo.Value), "dd-MMM-yyyy"))
        ElseIf IsDate(txtDateFrom.Value) Then
            rpCurDate = "Date From:" & CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")) & ", " & WeekdayName(CDate(txtDateFrom.Value).DayOfWeek + 1)
        ElseIf IsDate(txtDateTo.Value) Then
            rpCurDate = "Date upto: " & CStr(Format(CDate(txtDateTo.Value), "dd-MMM-yyyy"))
        Else
            rpCurDate = ""
        End If
    End Sub
    Private Sub sb_LoadReport()
        Try

            ReportFileName = Server.MapPath(".") & "\InputVatReg.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(Session("InputVatStatus"))
            crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("RepDateTime", strdatime)
            crReportDocument.SetParameterValue("VatName", strvat)
            crReportDocument.SetParameterValue("Title", strTitle)
            crReportDocument.SetParameterValue("Date", rpCurDate)
            Me.InputVat.DataBind()
            Me.InputVat.ReportSource = crReportDocument
           
        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub
    Private Sub db_loaddropdown()
        Try
            Dim ds As New DataSet
            Dim stringparam = ""
            ds = dbac.fn_sp_DataSet("RP_00185_S_VAT", stringparam)
            If Not ds Is Nothing Then
                dbac.sb_SelectInAssign(cboVat, "Name", "TaxID", ds.Tables(0))
                cboVat.Items(0).Text = "All Vat Tax"
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Sub sb_Rights()

        Try
            If (ds.Tables("ModulesUserRights").Rows.Count > 0) Then
                dbac.ModuleName = ds.Tables("ModulesUserRights").Rows(0)("Name")
                'Me.Title = ds.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If
            If (Session("isSupervisor") = False) Then
                If (ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                Else
                    Dim HidRights As String

                    HidRights = dbac.fn_Get2DTString(ds.Tables("ModulesUserRights"), ds.Tables("ModulesUserRights1"), ds.Tables("ModulesUserRights2"), Session("isSupervisor"))
                    Dim strRights As String = HidRights
                    Dim arRights = strRights.Split("_")
                    If arRights(4) = "Y" Then
                    Else
                        Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                    End If
                End If
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        If Request.QueryString("flag") = 1 Then
            dbac.ModuleId = ModuleRights.ModuleEnumtype.VATINPUT
        Else
            dbac.ModuleId = ModuleRights.ModuleEnumtype.VATOUTPUT
        End If

        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub

    Private Sub setDefaultDate()
        Try
            Dim dtTodayDate As Date
            dtTodayDate = dbac.fn_LocalDt(Session("offset"))

            If dtTodayDate >= hidFinStartDate.Value And dtTodayDate <= hidFinEndDate.Value Then
                txtDateTo.Value = Format(dtTodayDate, "dd-MMM-yyyy")
                hidDefaultEndDate.Value = Format(dtTodayDate, "dd-MMM-yyyy")
            Else
                txtDateFrom.Value = hidFinEndDate.Value
                hidDefaultEndDate.Value = hidFinEndDate.Value
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
End Class
