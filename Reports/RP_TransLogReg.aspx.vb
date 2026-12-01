Imports System.Data.SqlClient
Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine
Partial Class Reports_RP_TransLogReg
    Inherits System.Web.UI.Page
    Dim DSTransLog As New DSTransLogs
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim alstrSQL As String
    Dim strdatime As String
    Dim strCurDate As String
    Dim rpPRDate As String
    Dim rpPRNo As String
    Dim rpExecutive As String
    Dim rpBranch As String
    Dim rpForm As String
    Dim rpActivity As String
    Dim crReportDocument As New ReportDocument()
    Dim ReportFileName As String
    Private Sub sb_FillDatasets()
        Dim alstroffno As Array
        Dim strVNoF As String
        Dim strfinyear As String
        Dim strVnoFrom As String
        Dim strVnoTo As String
        Dim strVnoT As String
        strVnoFrom = ""
        strVNoF = ""
        strfinyear = ""
        strVnoTo = ""
        strVnoT = ""
        strVnoFrom = Me.txtVoucherFrom.Text
        strVnoTo = txtVoucherTo.Text
        If strVnoFrom <> "" Then
            If InStr(strVnoFrom, "/") Then
                alstroffno = Split(strVnoFrom, "/")
                strVNoF = alstroffno(0)
                strfinyear = alstroffno(1)
            Else

                strVNoF = Me.txtVoucherFrom.Text
                strfinyear = Session("finyear")
            End If
        Else
            strVNoF = ""
            strfinyear = ""

        End If
        If strVnoTo <> "" Then
            If InStr(strVnoTo, "/") Then
                alstroffno = Split(strVnoTo, "/")
                strVnoT = alstroffno(0)
                If strVnoFrom = "" Then
                    strfinyear = alstroffno(1)
                End If

            Else
                strVnoT = Me.txtVoucherTo.Text
                If strVnoFrom = "" Then
                    strfinyear = Session("finyear")
                End If
            End If
        Else
            strVnoT = ""
            If strVnoFrom = "" Then
                strfinyear = ""
            End If
        End If

        alstrSQL = "RP_00169_S_TransactionLog"
        strparam = ""
        strparam = dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtDateFrom.Value, 1)
        strparam &= dbac.fn_concat("DateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtDateTo.Value, 1)
        strparam &= dbac.fn_concat("VNoFrom", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strVNoF, 1)
        strparam &= dbac.fn_concat("VNoTo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strVnoT, 1)

        If hidFormID.Value = "" Or hidFormID.Value = "0" Then
            strparam &= dbac.fn_concat("Form", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
        Else
            strparam &= dbac.fn_concat("Form", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidFormID.Value, 1)
        End If

        If cboBranch.SelectedIndex = 0 Then
            strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        Else
            strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.cboBranch.SelectedItem.Value, 1)
        End If
        If hidExec.Value = "" Or hidExec.Value = "0" Then
            strparam &= dbac.fn_concat("ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
        Else
            strparam &= dbac.fn_concat("ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidExec.Value, 1)
        End If
        If cboActivity.SelectedIndex = 0 Then
            strparam &= dbac.fn_concat("Activity", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        Else
            strparam &= dbac.fn_concat("Activity", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.cboActivity.SelectedItem.Value, 1)
        End If

        strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strfinyear, 0)
        DSTransLog.Clear()
        dbac.fn_ReportDataSet(alstrSQL, strparam, DSTransLog, "PurchaseReg")

        Session("DSTransLog") = DSTransLog.Tables("PurchaseReg")
    End Sub

    Private Sub sb_LoadReport()
        Try

            ReportFileName = Server.MapPath(".") & "\TransLogs.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(Session("DSTransLog"))
            crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("Activity", rpActivity)
            crReportDocument.SetParameterValue("Branch", rpBranch)
            crReportDocument.SetParameterValue("Form", rpForm)
            crReportDocument.SetParameterValue("Executive", rpExecutive)
            crReportDocument.SetParameterValue("Date", rpPRDate)
            crReportDocument.SetParameterValue("DateTime", strdatime)
            crReportDocument.SetParameterValue("VNo", rpPRNo)
            TransLog.DataBind()
            TransLog.ReportSource = crReportDocument
            'TransLog.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
            'TransLog.SeparatePages = False
            usrctrlExec.UsrCtrlText = hidExecName.Value
            usrctrlExec.UsrCtrl_AcceptChanges()
            usrctrlForm.UsrCtrlText = hidForm.Value
            usrctrlForm.UsrCtrl_AcceptChanges()
        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            If (Session("isSupervisor") = False) Then
                Response.Redirect("../General/GN_Rights.aspx")
            End If

            strdatime = dbac.fn_LocalDt(Session("offset"))
            hidCurrDt.Value = strdatime

            Me.ClientScript.RegisterStartupScript(Me.GetType(), "test", "<script language='javascript'>RequestHandlerload();</script>")
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            Me.btnSearch.Attributes.Add("OnClick", "return fnTransValidate();")
            

            If Not Page.IsPostBack Then
                db_loaddropdown()
                sb_SetParamValues()
                strCurDate = strdatime
                rpPRDate = "Date From: " & CStr(Format(CDate(strCurDate), "dd-MMM-yyyy"))
                txtDateFrom.Value = "1-Apr-" & Session("FinYear")
                txtDateTo.Value = strCurDate

            Else
                sb_SetParamValues()
                sb_FillDatasets()
                sb_LoadReport()
            End If

            usrctrlExec.UsrCtrlText = hidExecName.Value
            usrctrlExec.UsrCtrl_AcceptChanges()
            usrctrlForm.UsrCtrlText = hidForm.Value
            usrctrlForm.UsrCtrl_AcceptChanges()
           


        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Try
            DSTransLog.Clear()
            txtDateFrom.Value = ""
            txtDateTo.Value = ""
            hidExec.Value = ""
            Me.hidExecname.Value = ""
            hidFormID.Value = ""
            hidForm.Value = ""
            txtVoucherFrom.Text = ""
            txtVoucherTo.Text = ""
            usrctrlExec.UsrCtrlText = ""
            usrctrlExec.UsrCtrl_AcceptChanges()
            usrctrlForm.UsrCtrlText = ""
            usrctrlForm.UsrCtrl_AcceptChanges()
            cboBranch.SelectedValue = Session("BranchID")
            cboActivity.SelectedIndex = 0
            txtDateFrom.Value = "1-Apr-" & Session("FinYear")
            txtDateTo.Value = strdatime
            crReportDocument = Nothing
            TransLog.ReportSource = crReportDocument
            'Me.sb_SetParamValues()
            'sb_FillDatasets()
            'sb_LoadReport()
        Catch ex As Exception
            Me.lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Private Sub db_loaddropdown()
        Try
            Dim ds As DataSet
            Dim stringparam = ""
            ds = dbac.fn_sp_DataSet("RP_00170_S_Branches", stringparam)
            If Not ds Is Nothing Then
                dbac.sb_SelectInAssign(cboBranch, "Branch", "BranchID", ds.Tables(0))
                cboBranch.Items(0).Text = "All"
                cboBranch.SelectedValue = Session("BranchID")
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            sb_SetParamValues()
            sb_FillDatasets()
            sb_LoadReport()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

   
    Private Sub sb_SetParamValues()

        If IsDate(Me.txtDateFrom.Value) And IsDate(Me.txtDateTo.Value) Then
            rpPRDate = "Date From " & CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")) & " to " & CStr(Format(CDate(txtDateTo.Value), "dd-MMM-yyyy"))
        ElseIf IsDate(txtDateFrom.Value) Then
            rpPRDate = "Date From " & CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")) & ", " & WeekdayName(CDate(txtDateFrom.Value).DayOfWeek + 1)
        ElseIf IsDate(txtDateTo.Value) Then
        Else
            rpPRDate = ""
        End If
        If Me.txtVoucherFrom.Text <> "" And Me.txtVoucherTo.Text <> "" Then
            rpPRNo = "V.No  " & Me.txtVoucherFrom.Text & " to " & Me.txtVoucherTo.Text
        ElseIf Me.txtVoucherFrom.Text <> "" Then
            rpPRNo = "V.No From " & Me.txtVoucherFrom.Text
        ElseIf Me.txtVoucherTo.Text <> "" Then
            rpPRNo = "V.No upto " & Me.txtVoucherTo.Text
        Else
            rpPRNo = ""
        End If
        If hidExecname.Value = "" Then
            rpExecutive = ""
        Else
            rpExecutive = "Executive : " & hidExecname.Value
        End If
        If hidForm.Value = "" Then
            rpForm = "Transaction : All"
        Else
            rpForm = "Transaction : " & hidForm.Value
        End If
        If cboBranch.SelectedIndex = 0 Then
            rpBranch = "Branch : All"
        Else
            rpbranch = "Branch : " & cboBranch.SelectedItem.Text
        End If
        If cboActivity.SelectedIndex = 0 Then
            rpActivity = "Activity : All"
        Else
            rpactivity = "Activity : " & cboActivity.SelectedItem.Text
        End If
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
End Class
