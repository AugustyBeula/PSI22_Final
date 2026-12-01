Imports System.Data
Imports System.Globalization
Imports DevExpress.Web
Imports DevExpress.XtraPrinting
Imports DevExpress.XtraExport
Imports DevExpress.XtraPrinting.PrintableComponentLink
Imports DBAccess.DBAccess
Imports DevExpress.Data
Imports System.Web.UI.WebControls
Imports System.Web.UI
Imports System.Data.OleDb
Imports DevExpress.Export

Partial Class Reports_RP_EventLogReport
    Inherits System.Web.UI.Page
    Dim DSEventLog As New DataSet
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
    Dim ReportFileName As String
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet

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

        alstrSQL = "USP_S_50077_EventLogReport"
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
        DSEventLog.Clear()
        dbac.fn_ReportDataSet(alstrSQL, strparam, DSEventLog, "PurchaseReg")

        'Session("DSEventLog") = DSEventLog.Tables("PurchaseReg")

        If Not DSEventLog Is Nothing Then
            If DSEventLog.Tables.Count > 0 Then
                Session("DSEventLog") = DSEventLog
            End If
        End If

    End Sub

    Private Sub sb_LoadReport()
        Try

            If Not Session("DSEventLog") Is Nothing Then
                gv_EventLogReportDetails.DataSource = Session("DSEventLog")
                gv_EventLogReportDetails.DataBind()
            End If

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
            'Me.btnSearch.Attributes.Add("OnClick", "return fnTransValidate();")

            Me.Title = "Event Log report"

            If Not Page.IsPostBack Then
                db_loaddropdown()
                strCurDate = strdatime
                rpPRDate = "Date From: " & CStr(Format(CDate(strCurDate), "dd-MMM-yyyy"))
                txtDateFrom.Value = "1-Apr-" & Session("FinYear")
                hidFinStartDate.Value = txtDateFrom.Value
                txtDateTo.Value = strCurDate
                hidFinEndDate.Value = txtDateTo.Value
                hidBranchID.Value = Session("BranchID")
                Session("DSEventLog") = Nothing
            Else
                If Not Session("DSEventLog") Is Nothing Then
                    sb_FillDatasets()
                    sb_LoadReport()
                End If
            End If

            usrctrlExec.UsrCtrlText = hidExecname.Value
            usrctrlExec.UsrCtrl_AcceptChanges()
            usrctrlForm.UsrCtrlText = hidForm.Value
            usrctrlForm.UsrCtrl_AcceptChanges()



        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Try
            DSEventLog.Clear()
            cboBranch.SelectedValue = Session("BranchID")
            gv_EventLogReportDetails.DataSource = Nothing
            gv_EventLogReportDetails.DataBind()
            gv_EventLogReportDetails.FilterExpression = String.Empty
            gv_EventLogReportDetails.ExpandAll()
            gv_EventLogReportDetails.CollapseAll()
            gv_EventLogReportDetails.ClearSort()
            gv_EventLogReportDetails.PageIndex = 0
            gv_EventLogReportDetails.DetailRows.CollapseAllRows()
            gv_EventLogReportDetails.FilterEnabled = False
            For i = 0 To gv_EventLogReportDetails.Columns.Count - 1
                gv_EventLogReportDetails.Columns(i).Visible = True
                gv_EventLogReportDetails.Columns(i).VisibleIndex = i
            Next
            Session("DSEventLog") = Nothing
            udppnlgrdEventLogctrl.Update()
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
            sb_FillDatasets()
            sb_LoadReport()
            udppnlgrdEventLogctrl.Update()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub btn_export_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_export.Click
        Try

            Dim strSubscriber As String = ""
            Dim Strheading As String = ""
            Dim strReportName As String = ""
            Dim expDate As String = ""
            Dim ds As New System.Data.DataSet

            strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchId"), 0)

            ds = dbac.fn_sp_DataSet("USP_S_10067_S_CompanyaddressExport", strparam)

            If ds.Tables(0).Rows().Count > 0 Then
                If ds.Tables(0).Rows(0)("ComanyName") <> "" Then
                    strSubscriber &= ds.Tables(0).Rows(0)("ComanyName")
                End If
                If ds.Tables(0).Rows(0)("Address1") <> "" And ds.Tables(0).Rows(0)("Address2") <> "" Then
                    Strheading = ds.Tables(0).Rows(0)("Address1") & "," & ds.Tables(0).Rows(0)("Address2")
                ElseIf ds.Tables(0).Rows(0)("Address1") = "" And ds.Tables(0).Rows(0)("Address2") <> "" Then
                    Strheading = ds.Tables(0).Rows(0)("Address2")
                ElseIf ds.Tables(0).Rows(0)("Address1") <> "" And ds.Tables(0).Rows(0)("Address2") = "" Then
                    Strheading = ds.Tables(0).Rows(0)("Address1")
                End If
                If ds.Tables(0).Rows(0)("City") <> "" And ds.Tables(0).Rows(0)("Pincode") <> "" Then
                    Strheading &= "\par " & ds.Tables(0).Rows(0)("City") & "-" & ds.Tables(0).Rows(0)("Pincode")
                ElseIf ds.Tables(0).Rows(0)("City") = "" And ds.Tables(0).Rows(0)("Pincode") <> "" Then
                    Strheading &= "\par " & ds.Tables(0).Rows(0)("Pincode")
                ElseIf ds.Tables(0).Rows(0)("City") <> "" And ds.Tables(0).Rows(0)("Pincode") = "" Then
                    Strheading &= "\par " & ds.Tables(0).Rows(0)("City")
                End If
            End If

            strReportName = "Event Log Report"

            If txtDateFrom.Value <> "" And txtDateTo.Value <> "" Then
                expDate &= " Date From : " + txtDateFrom.Value + " and Date To : " + txtDateTo.Value + ", "
            ElseIf txtDateFrom.Value <> "" Then
                expDate &= " Date From : " + txtDateFrom.Value + ", "
            ElseIf txtDateTo.Value <> "" Then
                expDate &= " Date To : " + txtDateTo.Value + ", "
            End If

            If txtVoucherFrom.Text <> "" And txtVoucherTo.Text <> "" Then
                expDate &= " V.No From : " + txtVoucherFrom.Text + " and To : " + txtVoucherTo.Text + ", "
            ElseIf txtVoucherFrom.Text <> "" Then
                expDate &= " V.No From : " + txtVoucherFrom.Text + ", "
            ElseIf txtVoucherTo.Text <> "" Then
                expDate &= " To : " + txtVoucherTo.Text + ", "
            End If

            If usrctrlForm.UsrCtrlText <> "" Then
                expDate &= "Transaction : " & usrctrlForm.UsrCtrlText + ", "
            End If

            expDate &= "Activity : " & cboActivity.SelectedItem.Text + ", "

            If usrctrlExec.UsrCtrlText <> "" Then
                expDate &= "Executive : " & usrctrlExec.UsrCtrlText + ", "
            End If

            expDate &= "Branch : " & cboBranch.SelectedItem.Text + "."

            Dim ReportHeader As String

            ReportHeader = "{\rtf1\ansi\ansicpg1252\deff0\deflang1033{\fonttbl{\f0\fnil\fcharset0 Times New Roman;}}\viewkind4\uc1\pard\qc\b\fs28 " & strSubscriber & "\fs32\par\b0\fs22 " & Strheading & "\par\fs10\par\b\fs24 " & strReportName & "\par\b0\fs20\par " & expDate & " \par\par}"

            gvexp_EventLog.ReportHeader = ReportHeader

            If cboExport.SelectedValue = 1 Then
                gvexp_EventLog.Landscape = True
                gvexp_EventLog.PageHeader.Right = String.Format("{0} {1}", DateTime.Now.ToString("dd-MMM-yyyy"), DateTime.Now.ToString(" h:mm tt"))
                gvexp_EventLog.PageFooter.Right = "[Page # of Pages #]"
                gvexp_EventLog.WritePdfToResponse()
            ElseIf cboExport.SelectedValue = 2 Then
                gvexp_EventLog.WriteXlsToResponse(New DevExpress.XtraPrinting.XlsExportOptionsEx() With {.ExportType = ExportType.WYSIWYG, .Suppress256ColumnsWarning = True})
            End If

        Catch ex As Exception

        End Try
    End Sub
End Class
