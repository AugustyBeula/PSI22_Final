Imports System.Data.SqlClient
Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine

Partial Class Reports_RP_AdhocOutStatus
    Inherits System.Web.UI.Page
    Dim crReportDocument As New ReportDocument()
    Dim ds As New System.Data.DataSet
    Dim DSAdhocOutStatus As New DSAdhocOutStatus
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim alstrSQL As String
    Dim strsql As String
    Dim ReportFileName As String
    Dim strdatime As String
    Dim strfinyear As String
    Dim strFromDate As String
    Dim strToDate As String
    Dim strCurdate As String
    Dim strStatus As String
    Dim strDuedate As String
    Dim strCustName As String
    Dim strcurrdate As String
    Dim strOrder As String
    Dim strDatefrom As String
    Dim strdateto As String
    Dim strOfferNo As String
    Dim strOffNo As String
    Dim rporder As String
    Dim rporderfirst As String
    Dim strPONo As String
    Dim strPOTo As String
    Dim strDueFrom As String
    Dim strDueto As String
    Dim sono As String
    Dim strpartNumber As String
    Dim stritem As String
    Dim strdate As String
    Dim strsortby As String
    Dim rporderdisp As String
    Dim rpReceivedFrom As String
    Dim rpName As String
    Dim strdat As String
    Dim strduedateto As String
    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not IsPostBack Then
            'Fresh open of the page - drop any report left in Session from an earlier visit
            If Session("AOUT_Report") IsNot Nothing Then
                CType(Session("AOUT_Report"), ReportDocument).Close()
                CType(Session("AOUT_Report"), ReportDocument).Dispose()
            End If
            Session("AOUT_Report") = Nothing
        ElseIf Session("AOUT_Report") IsNot Nothing Then
            'Re-attach the same report kept in Session so the viewer keeps its current page while paging
            AdhocOutStatus.ReportSource = Session("AOUT_Report")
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
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        strdatime = dbac.fn_LocalDt(Session("offset"))
        strfinyear = Session("Finyear")
        strcurrdate = CDate(strdatime)
        hidCurrDt.Value = strdatime
        btnname.Style.Add("display", "none")
        Me.ClientScript.RegisterStartupScript(Me.GetType(), "test", "<script language='javascript'>RequestHandlerload();</script>")
        Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btndtto',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDueFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDueFrom',ifFormat:'dd-M-y',button:'btnDueFrom',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDueTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDueTo',ifFormat:'dd-M-y',button:'btnDueTo',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType(), "GInwardchange", "<script language='javascript'>Receivedchange();</script>")
        Me.lblErrMsg.Text = ""
        strdatime = dbac.fn_LocalDt(Session("offset"))

        usrctrlSupplier.UsrCtrlText = hidSupplier.Value
        usrctrlSupplier.UsrCtrl_AcceptChanges()
        usrctrlPartNumber.UsrCtrlText = hidPartNumber.Value
        usrctrlPartNumber.UsrCtrl_AcceptChanges()
        usrctrlItem.UsrCtrlText = hidItem.Value
        usrctrlItem.UsrCtrl_AcceptChanges()
        If hidPartNumber.Value <> "" Then
            Me.usrctrlItem.UsrCtrlEnabled = False
            Me.usrctrlItem.UsrCtrl_AcceptChanges()
        Else
            usrctrlItem.UsrCtrlEnabled = True
            Me.usrctrlItem.UsrCtrl_AcceptChanges()
        End If
        sb_ModuleDet()
        If Not Page.IsPostBack Then
            sb_Rights()
            Me.cboBalQty.SelectedIndex = 1
            sb_SetParamValues()
        Else
            Me.sb_SetParamValues()
            'Report is re-attached in Page_Init - do not re-query / rebuild here (rebuilding reset paging to page 1)
            'sb_FillDataSets()
            'sb_LoadReport()
        End If




        If Not IsPostBack Then
            If cboReceivedFrom.SelectedValue = "4" Then
                ScriptManager1.SetFocus(txtName)
            Else
                ScriptManager1.SetFocus("usrctrlSupplier")
            End If
        End If

        ScriptManager1.SetFocus(cboReceivedFrom)

        'cboReceivedFrom.Focus()
        'If cboReceivedFrom.SelectedValue = 0 Or cboReceivedFrom.SelectedValue = 4 Then
        '    btnname.Style.Add("display", "none")
        'Else
        '    btnname.Style.Add("display", "table-cell")
        'End If

    End Sub

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Try
            'Report is kept in Session("AOUT_Report") for paging - do not dispose it here
            'crReportDocument.Close()
            'crReportDocument.Dispose()
            Me.AdhocOutStatus = Nothing
            GC.Collect()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub


    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            DSAdhocOutStatus.Clear()

            Me.sb_SetParamValues()
            sb_FillDataSets()
            sb_LoadReport()
            'If cboReceivedFrom.SelectedValue = 0 Or cboReceivedFrom.SelectedValue = 4 Then
            '    btnname.Style.Add("display", "none")
            'Else
            '    btnname.Style.Add("display", "table-cell")
            'End If
            If cboReceivedFrom.SelectedValue = 2 Then
                btnname.Style.Add("display", "table-cell")
            Else
                btnname.Style.Add("display", "none")
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Me.txtDateFrom.Value = ""
        Me.txtDateTo.Value = ""
        txtDueFrom.Value = ""
        txtDueTo.Value = ""
        strFromDate = ""
        strToDate = ""
        Me.usrctrlSupplier.UsrCtrlText = ""

        Me.txtNoFrom.Text = ""
        Me.txtTo.Text = ""
        Me.cboBalQty.SelectedIndex = 1
        cboOrderBy.SelectedIndex = 0
        cboReceivedFrom.SelectedIndex = 0
        DSAdhocOutStatus.Clear()
        Session("AdhocOutStatus") = Nothing
        Session("AOUT_Report") = Nothing
        hidSupplier.Value = ""
        hidItem.Value = ""
        hidPartNumber.Value = ""
        hidItemId.Value = ""
        usrctrlSupplier.UsrCtrlText = hidSupplier.Value
        usrctrlSupplier.UsrCtrl_AcceptChanges()
        usrctrlPartNumber.UsrCtrlText = hidPartNumber.Value
        usrctrlPartNumber.UsrCtrl_AcceptChanges()
        usrctrlItem.UsrCtrlText = hidItem.Value
        usrctrlItem.UsrCtrlEnabled = True
        usrctrlItem.UsrCtrl_AcceptChanges()
        'If cboReceivedFrom.SelectedValue = 0 Or cboReceivedFrom.SelectedValue = 4 Then
        '    btnname.Style.Add("display", "none")
        'Else
        '    btnname.Style.Add("display", "table-cell")
        'End If
        If cboReceivedFrom.SelectedValue = 2 Then
            btnname.Style.Add("display", "table-cell")
        Else
            btnname.Style.Add("display", "none")
        End If

        AdhocOutStatus.ReportSource = Nothing

        ScriptManager1.SetFocus(cboReceivedFrom)
        'cboReceivedFrom.Focus()
    End Sub
    Private Sub sb_FillDataSets()

        Try


            alstrSQL = "RP_00182_S_AdhocOutStatus"

            strparam = ""
            strparam &= dbac.fn_concat("NoFrom", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtNoFrom.Text, 1)
            strparam &= dbac.fn_concat("NoTo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtTo.Text, 1)
            strparam &= dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Me.txtDateFrom.Value, 1)
            strparam &= dbac.fn_concat("DateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Me.txtDateTo.Value, 1)
            If cboReceivedFrom.SelectedIndex = 0 Then
                strparam &= dbac.fn_concat("ReceivedFrom", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            Else
                strparam &= dbac.fn_concat("ReceivedFrom", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboReceivedFrom.SelectedItem.Value, 1)
            End If
            If cboReceivedFrom.SelectedItem.Value = 4 Then
                strparam &= dbac.fn_concat("ReceiverName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtName.Text, 1)
            Else
                strparam &= dbac.fn_concat("ReceiverName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidSupplier.Value, 1)
            End If
            strparam &= dbac.fn_concat("PartNumber", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidItemId.Value, 1)
            strparam &= dbac.fn_concat("Item", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidItem.Value, 1)
            strparam &= dbac.fn_concat("BalQty", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.cboBalQty.SelectedItem.Value, 1)
            strparam &= dbac.fn_concat("DueDateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Me.txtDueFrom.Value, 1)
            strparam &= dbac.fn_concat("DueDateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Me.txtDueTo.Value, 1)

            'If cboReceivedFrom.SelectedItem.Value <> 2 Then
            '    'strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
            '    'Else
            '    strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
            'End If
            strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
            strparam &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("Finyear"), 0)
            DSAdhocOutStatus.Clear()
            dbac.fn_ReportDataSet(alstrSQL, strparam, DSAdhocOutStatus, "AdhocOutStatus")
            Session("AdhocOutStatus") = DSAdhocOutStatus.Tables("AdhocOutStatus")


        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub
    Private Sub sb_SetParamValues()


        If Me.usrctrlSupplier.UsrCtrlText = "" Then
            strCustName = ""
        Else
            strCustName = " Supplier : " & usrctrlSupplier.UsrCtrlText
        End If

        If Me.cboBalQty.SelectedItem.Value = 0 Then
            strOrder = "All"
        Else
            strOrder = Me.cboBalQty.SelectedItem.Text
        End If
        strDatefrom = Me.txtDateFrom.Value
        strdateto = Me.txtDateTo.Value
        If cboOrderBy.SelectedItem.Value = 1 Then
            rporder = "{AdhocOutStatus.AdNo}"
            rporderfirst = "{AdhocOutStatus.Year}"
            rporderdisp = "No"
        ElseIf cboOrderBy.SelectedItem.Value = 2 Then
            rporder = "{AdhocOutStatus.Date}"
            rporderfirst = "{AdhocOutStatus.Year}"
            rporderdisp = "Date"

        End If



        'If IsDate(Me.txtDateFrom.Value) And IsDate(Me.txtDateTo.Value) Then
        '    strdate = " Date From: " & CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")) & " to " & CStr(Format(CDate(txtDateTo.Value), "dd-MMM-yyyy"))
        If IsDate(txtDateFrom.Value) Then
            strdate = CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")) '& ", " & WeekdayName(CDate(txtDateFrom.Value).DayOfWeek + 1)
            'ElseIf IsDate(txtDateTo.Value) Then
            '    strdate = " Date To: " & CStr(Format(CDate(txtDateTo.Value), "dd-MMM-yyyy")) & ", " & WeekdayName(CDate(txtDateTo.Value).DayOfWeek + 1)
        Else
            strdate = ""
        End If
        If IsDate(txtDateTo.Value) Then
            strdat = CStr(Format(CDate(txtDateTo.Value), "dd-MMM-yyyy")) '& ", " & WeekdayName(CDate(txtDateTo.Value).DayOfWeek + 1)
        Else
            strdat = ""
        End If
        If Me.hidPartNumber.Value <> "" Then
            strpartNumber = hidPartNumber.Value
        Else
            strpartNumber = ""
        End If
        If Me.hidItem.Value <> "" Then
            stritem = hidItem.Value
        Else
            stritem = ""
        End If

        If txtNoFrom.Text <> "" Then
            strPONo = txtNoFrom.Text
        Else
            strPONo = ""

        End If
        If Me.txtTo.Text <> "" Then
            strPOTo = txtTo.Text
        Else
            strPOTo = ""
        End If
        If cboReceivedFrom.SelectedItem.Value = 4 Then
            If Me.txtName.Text.Trim.Length > 0 Then
                rpName = Me.txtName.Text.Trim
            Else
                rpName = ""
            End If
        Else
            If usrctrlSupplier.UsrCtrlText <> "" Then
                rpName = usrctrlSupplier.UsrCtrlText
            Else
                rpName = ""
            End If
        End If
        If Me.cboReceivedFrom.SelectedIndex = 0 Then
            rpReceivedFrom = ""
        Else
            rpReceivedFrom = Me.cboReceivedFrom.SelectedItem.Text
        End If
        'If IsDate(Me.txtDueFrom.Value) And IsDate(Me.txtDueTo.Value) Then
        '    strDuedate = " Due Date From: " & CStr(Format(CDate(txtDueFrom.Value), "dd-MMM-yyyy")) & " to " & CStr(Format(CDate(txtDueTo.Value), "dd-MMM-yyyy"))
        If IsDate(txtDueFrom.Value) Then
            strDuedate = CStr(Format(CDate(txtDueFrom.Value), "dd-MMM-yyyy")) '& ", " & WeekdayName(CDate(txtDueFrom.Value).DayOfWeek + 1)
            'ElseIf IsDate(txtDueTo.Value) Then
            '    strDuedate = " Due Date To: " & CStr(Format(CDate(txtDueTo.Value), "dd-MMM-yyyy")) & ", " & WeekdayName(CDate(txtDueTo.Value).DayOfWeek + 1)
        Else
            strDuedate = ""
        End If
        If IsDate(txtDueTo.Value) Then
            strduedateto = CStr(Format(CDate(txtDueTo.Value), "dd-MMM-yyyy")) '& ", " & WeekdayName(CDate(txtDueTo.Value).DayOfWeek + 1)
        Else
            strduedateto = ""
        End If

    End Sub
    Private Sub sb_LoadReport()
        Try

            ReportFileName = Server.MapPath(".") & "\AdhocOutStatus.rpt"
            crReportDocument = New ReportDocument
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(Session("AdhocOutStatus"))
            crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            SetParamValue("RepDateTime", strdatime)
            crReportDocument.SetParameterValue("SuppName", rpName)
            crReportDocument.SetParameterValue("Order", strOrder)
            crReportDocument.SetParameterValue("Date", strdate)
            crReportDocument.SetParameterValue("Dateto", strdat)
            crReportDocument.SetParameterValue("Item", stritem)
            crReportDocument.SetParameterValue("PartNumber", strpartNumber)
            crReportDocument.SetParameterValue("PONoFrom", strPONo)
            crReportDocument.SetParameterValue("PONoTo", strPOTo)
            crReportDocument.SetParameterValue("Received", rpReceivedFrom)
            crReportDocument.SetParameterValue("OrderDisp", rporderdisp)
            crReportDocument.SetParameterValue("DueDate", strDuedate)
            crReportDocument.SetParameterValue("DueDateto", strduedateto)
            crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = rporder
            crReportDocument.DataDefinition.FormulaFields("GrpSort1").Text = rporderfirst
            Me.AdhocOutStatus.DataBind()
            Me.AdhocOutStatus.ReportSource = crReportDocument
            'Keep this report in Session for paging; close the previous one first
            If Session("AOUT_Report") IsNot Nothing AndAlso Not Session("AOUT_Report") Is crReportDocument Then
                CType(Session("AOUT_Report"), ReportDocument).Close()
                CType(Session("AOUT_Report"), ReportDocument).Dispose()
            End If
            Session("AOUT_Report") = crReportDocument
            'AdhocOutStatus.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
            'AdhocOutStatus.SeparatePages = False
            usrctrlSupplier.UsrCtrlText = hidSupplier.Value
            usrctrlSupplier.UsrCtrl_AcceptChanges()
        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub
    Sub sb_Rights()

        Try
            Dim modRights As New ModuleRights
            Dim ds As New DataSet
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            If (ds.Tables("ModulesUserRights").Rows.Count > 0) Then
                dbac.ModuleName = ds.Tables("ModulesUserRights").Rows(0)("Name")
                'Me.Title = ds.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If
            If (Session("isSupervisor") = False) Then
                If (ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                End If
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.ADHOCOUTSTATUS
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub
End Class
