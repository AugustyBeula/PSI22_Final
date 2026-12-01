
Imports System.Data
Imports System.Configuration
Imports System.Collections
Imports System.Collections.Generic
Imports System.Web
Imports System.Web.Security
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.Web.UI.WebControls.WebParts
Imports System.Web.UI.HtmlControls
Imports DevExpress.Web.ASPxGridView
Imports System.IO
Imports Microsoft.Office.Core
Imports System.Reflection
Imports System.Diagnostics
Imports System.Xml
Imports System.Xml.Xsl
Imports DevExpress.XtraGrid
Imports DevExpress.Web
Imports DevExpress.XtraPrinting
Partial Class Admin_AM_AuditingFacility
    Inherits System.Web.UI.Page

    Dim dbac As New DBAccess.DBAccess
    Dim ds As New DataSet
    Dim modRights As New ModuleRights
    Dim ClearValue As Integer = 0
    Dim dsRights As New DataSet
    Dim dv As New DataView
    Dim flag As Integer = 0
    Dim f As Integer = 0
    Dim s As Integer = 0
    Dim status As String = "0"
    ' Dim listRow() As Integer
    Public Shared cnt As Integer = 0
    Dim gSno As Integer
    Dim intUserRightCHK As Integer

    Public Shared rows() As Integer = {0}
    Public Shared checked() As Integer = {0}
    Public Shared VoucherID() As Integer = {0}
    Public Shared remarks() As String = {""}
    Public Shared rowValues(,) As String
    'Public Shared SaveFlag() As Integer = {0}
    Dim lngSearchList As New SearchList

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If

        Me.ClientScript.RegisterStartupScript(Me.GetType, "test", "<script language='javascript'>RequestHandlerload();</script>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btndtto',singleClick:false});</SCRIPT>")

        Try
            Dim strparam As String = ""
            Dim d As Integer = s

            If Not IsPostBack Then

                hidfromvoucher.Value = "0"

                sb_ModuleDet()

                If IsNothing(Session("fromvoucher")) Then
                    db_loaddropdown()
                    cboBranch.SelectedValue = Session("branchid")
                    cboVType.SelectedValue = "-1"
                End If

                If cboStatus.SelectedValue = 0 Then
                    grd_AuditingFacility.Columns("AuditedOn").Visible = False
                    grd_AuditingFacility.Columns("AuditedBy").Visible = False
                Else
                    grd_AuditingFacility.Columns("AuditedOn").Visible = True
                    grd_AuditingFacility.Columns("AuditedBy").Visible = True
                End If

                Dim ArSQL As ArrayList = New ArrayList()
                Dim ArParam As ArrayList = New ArrayList()
                Dim ArTblNm As ArrayList = New ArrayList()

                modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
                dsRights = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

                sb_Rights()



                If Not Session("FinYear") Is Nothing Then
                    If IsNothing(Session("fromvoucher")) Then
                        hidFinStartDate.Value = Format(DateSerial(Session("FinYear"), 4, 1), "dd-MMM-yyyy")
                        hidFinEndDate.Value = Format(DateSerial(Session("FinYear") + 1, 3, 31), "dd-MMM-yyyy")
                        Dim dt As DateTime = DateTime.Now
                        hidCurrDt.Value = dt.ToString("dd-MMM-yyyy HH:mm:ss")
                        hidCurrDt1.Value = dt.ToString("dd-MMM-yyyy")
                        'dbac.fn_LocalDt(Session("timeoffset"))

                        txtDateFrom.Value = hidFinStartDate.Value
                        SetDefaultDate()
                        'sb_FillDataset()
                    Else
                        If Session("fromvoucher") = 1 Then
                            txtDateFrom.Value = Session("AuditFromDate")
                            txtDateTo.Value = Session("AuditToDate")
                            cboBranch.SelectedValue = Session("AuditBranch")
                            cboVType.SelectedValue = Session("AuditVType")
                            cboStatus.SelectedValue = Session("AuditStatus")
                            'sb_FillDataset()
                            Session("fromvoucher") = Nothing

                        End If
                    End If

                End If

            End If

            lblmsg.Text = ""
            lblmsgup.Text = ""
            hidBranchID.Value = Session("BranchID")

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Private Sub sb_loadGrid()
        Try
            Dim intfromFinYear As Integer = CDate(txtDateFrom.Value).Year
            Dim inttoFinYear As Integer = CDate(txtDateTo.Value).Year
            Dim intYearDiff As Integer = inttoFinYear - intfromFinYear
            Dim strparam As String = ""
            Dim strFDate As String = ""
            Dim strTDate As String = ""
            Dim intIndex As Integer
            If cboVType.SelectedItem.Value > "-1" Then
                For intIndex = 0 To intYearDiff
                    strparam = dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intfromFinYear + intIndex, 1)
                    If intYearDiff = 0 Then
                        If IsDate(txtDateFrom.Value) Then
                            strparam &= dbac.fn_concat("FromDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDateFrom.Value), 1)
                        Else
                            strparam &= dbac.fn_concat("FromDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Date.Today.ToString("dd-MMM-yyyy"), 1)
                        End If
                    ElseIf intIndex = 0 Then
                        If IsDate(txtDateFrom.Value) Then
                            strparam &= dbac.fn_concat("FromDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDateFrom.Value), 1)
                        Else
                            strparam &= dbac.fn_concat("FromDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Date.Today.ToString("dd-MMM-yyyy"), 1)
                        End If
                    ElseIf intIndex <> 0 And intYearDiff <> 0 Then
                        strFDate = "01-Apr-" & intfromFinYear + intIndex
                        strparam &= dbac.fn_concat("FromDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", strFDate), 1)
                    End If


                    If intIndex = intYearDiff Then
                        If IsDate(txtDateTo.Value) Then
                            strparam &= dbac.fn_concat("ToDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDateTo.Value), 1)
                        Else
                            strparam &= dbac.fn_concat("ToDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Date.Today.ToString("dd-MMM-yyyy"), 1)
                        End If
                    Else
                        strTDate = "31-Mar-" & intfromFinYear + intIndex + 1
                        strparam &= dbac.fn_concat("ToDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", strTDate), 1)
                    End If

                    'SqlDS_AuditingFacility.SelectParameters("FinYear").DefaultValue = Session("FinYear")
                    SqlDS_AuditingFacility.SelectParameters("FromDate").DefaultValue = IIf(txtDateFrom.Value = "", "", txtDateFrom.Value)
                    SqlDS_AuditingFacility.SelectParameters("ToDate").DefaultValue = IIf(txtDateTo.Value = "", "", txtDateTo.Value)
                    'If ClearValue = 1 Then
                    'SqlDS_AuditingFacility.SelectParameters("BranchId").DefaultValue = 0
                    'Else
                    If cboBranch.SelectedItem.Value <> -1 Then
                        SqlDS_AuditingFacility.SelectParameters("BranchId").DefaultValue = cboBranch.SelectedItem.Value
                    Else
                        SqlDS_AuditingFacility.SelectParameters("BranchId").DefaultValue = ""
                    End If
                    'End If

                    'If ClearValue = 1 Then
                    'SqlDS_AuditingFacility.SelectParameters("FA_VoucherTypeID").DefaultValue = 0
                    'Else
                    If cboVType.SelectedItem.Value <> -1 Then
                        SqlDS_AuditingFacility.SelectParameters("FA_VoucherTypeID").DefaultValue = cboVType.SelectedItem.Value
                    Else
                        SqlDS_AuditingFacility.SelectParameters("FA_VoucherTypeID").DefaultValue = ""
                    End If
                    'End If

                    If cboStatus.SelectedItem.Value <> -1 Then
                        SqlDS_AuditingFacility.SelectParameters("Status").DefaultValue = cboStatus.SelectedItem.Value
                    Else
                        SqlDS_AuditingFacility.SelectParameters("Status").DefaultValue = ""
                    End If
                    'SqlDS_AuditingFacility.SelectParameters("Status").DefaultValue = Int32.Parse(status)

                    grd_AuditingFacility.DataSourceID = "SqlDS_AuditingFacility"

                    dv = CType(Me.SqlDS_AuditingFacility.Select(DataSourceSelectArguments.Empty), DataView)
                    'If dv.Table.Rows.Count > 0 Then
                    '    pnlExport.Style.Add("display", "block")
                    'Else
                    '    pnlExport.Style.Add("display", "none")
                    'End If
                    If ((intfromFinYear + intIndex) = CInt(Session("FinYear"))) Then
                        Exit For
                    End If
                Next
            Else
                grd_AuditingFacility.DataSourceID = Nothing
            End If


        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Private Sub db_loaddropdown()
        Try
            Dim ds As DataSet
            Dim stringparam = ""
            ds = dbac.fn_sp_DataSet("SP_00050_S_Branches", stringparam)
            If Not ds Is Nothing Then
                dbac.sb_SelectInAssign_SI(cboBranch, "name", "BranchID", ds.Tables(0))
                cboBranch.Items(0).Text = "All"
            End If
            Dim ds1 As DataSet
            ds1 = dbac.fn_sp_DataSet("SP_20383_voucher", stringparam)
            If Not ds1 Is Nothing Then
                dbac.sb_SelectInAssign_SI(cboVType, "name", "FA_VoucherTypeID", ds1.Tables(0))
                'cboVType.Items(0).Text = "All"
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            lblmsg.Text = ""
            lblmsgup.Text = ""
            Dim i As Integer
            'Dim j As Integer
            Dim col As GridViewDataColumn = grd_AuditingFacility.Columns("Audited")
            Dim col1 As GridViewDataColumn = grd_AuditingFacility.Columns("AuditedRemarks")
            Dim colReview As GridViewDataColumn = grd_AuditingFacility.Columns("IsReview")

            Dim colReviewRemarks As GridViewDataColumn = grd_AuditingFacility.Columns("ReviewRemarks")
            Dim colRewviewBy As GridViewDataColumn = grd_AuditingFacility.Columns("ReviewBy")
            Dim colReviewOn As GridViewDataColumn = grd_AuditingFacility.Columns("ReviewOn")

            Dim strparam As String = ""
            ds = Session("DS_AuditFacility")

            Dim Selectedrows As New ArrayList

            For inti As Integer = 0 To grd_AuditingFacility.VisibleRowCount - 1
                'Dim txtAuditSaveFlag As ASPxTextBox = TryCast(grd_AuditingFacility.FindRowCellTemplateControl(inti, grd_AuditingFacility.Columns("AuditSaveFlag"), "txtAuditSaveFlag" & inti), ASPxTextBox)
                'Dim txtReviewSaveFlag As ASPxTextBox = TryCast(grd_AuditingFacility.FindRowCellTemplateControl(inti, grd_AuditingFacility.Columns("ReviewSaveFlag"), "txtReviewSaveFlag" & inti), ASPxTextBox)
                Dim txtSaveFlag As ASPxTextBox = TryCast(grd_AuditingFacility.FindRowCellTemplateControl(inti, grd_AuditingFacility.Columns("SaveFlag"), "txtSaveFlag" & inti), ASPxTextBox)
                If txtSaveFlag.Text = 1 Then
                    Selectedrows.Add(inti)
                End If
            Next

            'If grd_AuditingFacility.VisibleRowCount > 0 Then
            '    For i = 0 To (UBound(rows) - 1)
            If grd_AuditingFacility.VisibleRowCount > 0 Then
                If Selectedrows.Count > 0 Then
                    For i = 0 To Selectedrows.Count - 1
                        '----------------------------------------------------------

                        SqlDS_AuditingFacility.UpdateParameters("FA_VoucherID").DefaultValue = grd_AuditingFacility.GetRowValues(Selectedrows(i), "FA_VoucherID")
                        Dim chkaudited As ASPxCheckBox = TryCast(grd_AuditingFacility.FindRowCellTemplateControl(Selectedrows(i), col, "chkaudited" & Selectedrows(i)), ASPxCheckBox)
                        Dim chkReview As ASPxCheckBox = TryCast(grd_AuditingFacility.FindRowCellTemplateControl(Selectedrows(i), colReview, "chkReview" & Selectedrows(i)), ASPxCheckBox)

                        If chkaudited.Checked = True Then
                            SqlDS_AuditingFacility.UpdateParameters("Audited").DefaultValue = 1
                        Else
                            SqlDS_AuditingFacility.UpdateParameters("Audited").DefaultValue = 0
                        End If

                        If chkReview.Checked = True Then
                            SqlDS_AuditingFacility.UpdateParameters("IsReview").DefaultValue = 1
                        Else
                            SqlDS_AuditingFacility.UpdateParameters("IsReview").DefaultValue = 0
                        End If

                        Dim txtauditremarks As ASPxTextBox = TryCast(grd_AuditingFacility.FindRowCellTemplateControl(Selectedrows(i), col1, "txtRemarks" & Selectedrows(i)), ASPxTextBox)
                        If txtauditremarks.Text = "" Then
                            SqlDS_AuditingFacility.UpdateParameters("AuditedRemarks").DefaultValue = ""
                        Else
                            SqlDS_AuditingFacility.UpdateParameters("AuditedRemarks").DefaultValue = txtauditremarks.Text
                        End If

                        'If chkaudited.Checked = False And txtauditremarks.Text = "" Then
                        '    SqlDS_AuditingFacility.UpdateParameters("Audited_ExecutiveID").DefaultValue = ""
                        '    SqlDS_AuditingFacility.UpdateParameters("AuditedOn").DefaultValue = ""
                        'Else
                        '    If chkaudited.Checked = True Then
                        '        SqlDS_AuditingFacility.UpdateParameters("Audited_ExecutiveID").DefaultValue = Session("empid")
                        '        Dim dt As DateTime = DateTime.Now
                        '        hidCurrDt.Value = dt.ToString("dd-MMM-yyyy HH:mm:ss")
                        '        hidCurrDt1.Value = dt.ToString("dd-MMM-yyyy")
                        '        SqlDS_AuditingFacility.UpdateParameters("AuditedOn").DefaultValue = hidCurrDt.Value
                        '    End If
                        'End If

                        'Dim txtAuditSaveFlag As ASPxTextBox = TryCast(grd_AuditingFacility.FindRowCellTemplateControl(Selectedrows(i), grd_AuditingFacility.Columns("AuditSaveFlag"), "txtAuditSaveFlag" & Selectedrows(i)), ASPxTextBox)
                        'Dim txtReviewSaveFlag As ASPxTextBox = TryCast(grd_AuditingFacility.FindRowCellTemplateControl(Selectedrows(i), grd_AuditingFacility.Columns("ReviewSaveFlag"), "txtReviewSaveFlag" & Selectedrows(i)), ASPxTextBox)

                        'If chkaudited.Checked = False And txtauditremarks.Text = "" Then
                        '    SqlDS_AuditingFacility.UpdateParameters("Audited_ExecutiveID").DefaultValue = ""
                        '    SqlDS_AuditingFacility.UpdateParameters("AuditedOn").DefaultValue = ""
                        'Else
                        'If txtAuditSaveFlag.Text = "1" Then
                        SqlDS_AuditingFacility.UpdateParameters("Audited_ExecutiveID").DefaultValue = Session("empid")
                        Dim dt As DateTime = DateTime.Now
                        hidCurrDt.Value = dt.ToString("dd-MMM-yyyy HH:mm:ss")
                        hidCurrDt1.Value = dt.ToString("dd-MMM-yyyy")
                        SqlDS_AuditingFacility.UpdateParameters("AuditedOn").DefaultValue = hidCurrDt.Value
                        'End If

                        Dim txtReviewremarks As ASPxTextBox = TryCast(grd_AuditingFacility.FindRowCellTemplateControl(Selectedrows(i), colReviewRemarks, "txtReviewRemarks" & Selectedrows(i)), ASPxTextBox)
                        If txtReviewremarks.Text = "" Then
                            SqlDS_AuditingFacility.UpdateParameters("ReviewRemarks").DefaultValue = ""
                        Else
                            SqlDS_AuditingFacility.UpdateParameters("ReviewRemarks").DefaultValue = txtReviewremarks.Text
                        End If

                        'If chkReview.Checked = False And txtReviewremarks.Text = "" Then
                        '    SqlDS_AuditingFacility.UpdateParameters("Review_ExecutiveID").DefaultValue = ""
                        '    SqlDS_AuditingFacility.UpdateParameters("ReviewOn").DefaultValue = ""
                        'Else
                        '    If chkReview.Checked = True Then
                        '        SqlDS_AuditingFacility.UpdateParameters("Review_ExecutiveID").DefaultValue = Session("empid")
                        '        Dim dt As DateTime = DateTime.Now
                        '        hidCurrDt.Value = dt.ToString("dd-MMM-yyyy HH:mm:ss")
                        '        hidCurrDt1.Value = dt.ToString("dd-MMM-yyyy")
                        '        SqlDS_AuditingFacility.UpdateParameters("ReviewOn").DefaultValue = hidCurrDt.Value
                        '    End If
                        'End If

                        'If chkReview.Checked = False And txtReviewremarks.Text = "" Then
                        '    SqlDS_AuditingFacility.UpdateParameters("Review_ExecutiveID").DefaultValue = ""
                        '    SqlDS_AuditingFacility.UpdateParameters("ReviewOn").DefaultValue = ""
                        'Else
                        'If txtReviewSaveFlag.Text = "1" Then
                        'Dim dt As DateTime = DateTime.Now
                        SqlDS_AuditingFacility.UpdateParameters("Review_ExecutiveID").DefaultValue = Session("empid")
                        hidCurrDt.Value = dt.ToString("dd-MMM-yyyy HH:mm:ss")
                        hidCurrDt1.Value = dt.ToString("dd-MMM-yyyy")
                        SqlDS_AuditingFacility.UpdateParameters("ReviewOn").DefaultValue = hidCurrDt.Value
                        'End If

                        SqlDS_AuditingFacility.Update()
                        SqlDS_AuditingFacility.DataBind()
                        'End If
                        '----------------------------------------------------------
                    Next

                    Udpgvw.Update()
                    Array.Clear(rows, 0, rows.Length)
                    'Next
                    lblmsg.Visible = True
                    lblmsg.Text = "Auditing Facility Updated successfully"
                    lblmsgup.Visible = True
                    lblmsgup.Text = "Auditing Facility Updated successfully"
                    'btnSave.Enabled = False
                    Session("reset") = "Updated"
                Else
                    Udpgvw.Update()
                    lblmsg.Visible = True
                    lblmsg.Text = "Auditing Facility Updated successfully"
                    lblmsgup.Visible = True
                    lblmsgup.Text = "Auditing Facility Updated successfully"
                    'btnSave.Enabled = False
                    Session("reset") = "Updated"
                End If
            Else
                lblmsg.Visible = True
                lblmsg.Text = "Grid Should not be empty"
                lblmsgup.Visible = True
                lblmsgup.Text = "Grid Should not be empty"
                ' End If
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.AuditingFacility, "", "", 1, "Grid Should not be empty")
            End If
            'If grd_AuditingFacility.VisibleRowCount > 0 Then


            '    Dim listid As List(Of Object) = grd_AuditingFacility.GetCurrentPageRowValues("FA_VoucherID")
            '    For j = 0 To listid.Count - 1

            '        SqlDS_AuditingFacility.UpdateParameters("FA_VoucherID").DefaultValue = grd_AuditingFacility.GetRowValues(j, "FA_VoucherID")
            '        Dim chkaudited As CheckBox = TryCast(grd_AuditingFacility.FindRowCellTemplateControl(j, col, "chkaudited"), CheckBox)
            '        If chkaudited.Checked = True Then
            '            SqlDS_AuditingFacility.UpdateParameters("Audited").DefaultValue = 1
            '        Else
            '            SqlDS_AuditingFacility.UpdateParameters("Audited").DefaultValue = 0
            '        End If
            '        Dim txtauditremarks As TextBox = TryCast(grd_AuditingFacility.FindRowCellTemplateControl(j, col1, "txtRemarks"), TextBox)
            '        If txtauditremarks.Text = "" Then
            '            SqlDS_AuditingFacility.UpdateParameters("AuditedRemarks").DefaultValue = ""
            '        Else
            '            SqlDS_AuditingFacility.UpdateParameters("AuditedRemarks").DefaultValue = txtauditremarks.Text
            '        End If
            '        If chkaudited.Checked = False And txtauditremarks.Text = "" Then
            '            SqlDS_AuditingFacility.UpdateParameters("Audited_ExecutiveID").DefaultValue = ""
            '            SqlDS_AuditingFacility.UpdateParameters("AuditedOn").DefaultValue = ""
            '        Else
            '            SqlDS_AuditingFacility.UpdateParameters("Audited_ExecutiveID").DefaultValue = Session("empid")
            '            Dim dt As DateTime = DateTime.Now
            '            hidCurrDt.Value = dt.ToString("dd-MMM-yyyy HH:mm:ss")
            '            SqlDS_AuditingFacility.UpdateParameters("AuditedOn").DefaultValue = hidCurrDt.Value
            '        End If

            '        SqlDS_AuditingFacility.Update()
            '        SqlDS_AuditingFacility.DataBind()
            '    Next
            'Udpgvw.Update()
            ''Next
            'lblmsg.Visible = True
            'lblmsg.Text = "Auditing Facility saved successfully"
            'btnSave.Enabled = False
            ''  Else
            'lblmsg.Visible = True
            'lblmsg.Text = "Grid Should not be empty"
            ' End If

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btnGenerate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGenerate.Click
        If cboStatus.SelectedValue = 0 Or cboStatus.SelectedValue = 3 Then
            grd_AuditingFacility.Columns("AuditedOn").Visible = False
            grd_AuditingFacility.Columns("AuditedBy").Visible = False
        Else
            grd_AuditingFacility.Columns("AuditedOn").Visible = True
            grd_AuditingFacility.Columns("AuditedBy").Visible = True
        End If
        'Udpgvw.Update()

        grd_AuditingFacility.Enabled = True
        Dim i As Integer
        For i = 0 To grd_AuditingFacility.Columns.Count - 1
            grd_AuditingFacility.UnGroup(grd_AuditingFacility.Columns(i))
        Next
        grd_AuditingFacility.DetailRows.CollapseAllRows()
        grd_AuditingFacility.FilterEnabled = True
        grd_AuditingFacility.FilterExpression = ""
        grd_AuditingFacility.PageIndex = 0
        'txtDateFrom.Value = hidFromDte.Value
        'txtDateTo.Value = hidToDte.Value
        'sb_FillDataset()
        sb_loadGrid()
        db_loaddropdown()
        Udpgvw.Update()
        cnt = 0
        'If grd_AuditingFacility.VisibleRowCount > 0 Then
        '    pnlExport.Style.Add("display", "block")
        'End If

        cboBranch.Enabled = False
        cboVType.Enabled = False
        'txtDateFrom.EnableViewState = False
        'txtDateTo.EnableViewState = False
        txtDateFrom.Disabled = True
        txtDateTo.Disabled = True
        cboStatus.Enabled = False
        'btnGenerate.Enabled = False

        'uplMain.Update()

    End Sub
    Private Sub sb_FillDataset()
        Try

            If txtDateFrom.Value = "" And txtDateTo.Value = "" Then
                Exit Sub
            End If

            Dim intfromFinYear As Integer = CDate(txtDateFrom.Value).Year
            Dim inttoFinYear As Integer = CDate(txtDateTo.Value).Year
            Dim intYearDiff As Integer = inttoFinYear - intfromFinYear
            Dim strparam As String = ""
            Dim strFDate As String = ""
            Dim strTDate As String = ""
            Dim intIndex As Integer
            For intIndex = 0 To intYearDiff
                strparam = dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intfromFinYear + intIndex, 1)

                If intYearDiff = 0 Then
                    If IsDate(txtDateFrom.Value) Then
                        strparam &= dbac.fn_concat("FromDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDateFrom.Value), 1)
                        Session("AuditFromDate") = txtDateFrom.Value

                    Else
                        strparam &= dbac.fn_concat("FromDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Date.Today.ToString("dd-MMM-yyyy"), 1)
                        Session("AuditFromDate") = Date.Today.ToString("dd-MMM-yyyy")
                    End If
                ElseIf intIndex = 0 Then
                    If IsDate(txtDateFrom.Value) Then
                        strparam &= dbac.fn_concat("FromDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDateFrom.Value), 1)
                        Session("AuditFromDate") = txtDateFrom.Value
                    Else
                        strparam &= dbac.fn_concat("FromDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Date.Today.ToString("dd-MMM-yyyy"), 1)
                        Session("AuditFromDate") = Date.Today.ToString("dd-MMM-yyyy")
                    End If
                ElseIf intIndex <> 0 And intYearDiff <> 0 Then
                    strFDate = "01-Apr-" & intfromFinYear + intIndex
                    strparam &= dbac.fn_concat("FromDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", strFDate), 1)
                    Session("AuditFromDate") = strFDate
                End If


                If intIndex = intYearDiff Then
                    If IsDate(txtDateTo.Value) Then
                        strparam &= dbac.fn_concat("ToDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDateTo.Value), 1)
                        Session("AuditToDate") = txtDateTo.Value
                    Else
                        strparam &= dbac.fn_concat("ToDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Date.Today.ToString("dd-MMM-yyyy"), 1)
                        Session("AuditToDate") = Date.Today.ToString("dd-MMM-yyyy")
                    End If
                Else
                    strTDate = "31-Mar-" & intfromFinYear + intIndex + 1
                    strparam &= dbac.fn_concat("ToDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", strTDate), 1)
                    Session("AuditToDate") = strTDate
                End If
                'strparam &= dbac.fn_concat("FromDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, txtDateFrom.Value, 1)
                'strparam &= dbac.fn_concat("ToDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, txtDateTo.Value, 1)

                ' strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchId"), 1)
                If cboBranch.SelectedItem.Value <> -1 Then
                    strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboBranch.SelectedItem.Value, 1)
                    Session("AuditBranch") = cboBranch.SelectedItem.Value
                Else
                    strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                    Session("AuditBranch") = 0
                End If

                If cboVType.SelectedItem.Value <> -1 Then
                    strparam &= dbac.fn_concat("FA_VoucherTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboVType.SelectedItem.Value, 1)
                    Session("AuditVType") = cboVType.SelectedItem.Value
                Else
                    strparam &= dbac.fn_concat("FA_VoucherTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                    Session("AuditVType") = ""
                End If

                If cboStatus.SelectedItem.Value = "1" Then
                    strparam &= dbac.fn_concat("Status", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)
                    status = "3"
                    Session("AuditStatus") = "3"
                ElseIf cboStatus.SelectedItem.Value = "2" Then
                    strparam &= dbac.fn_concat("Status", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)
                    status = "1"
                    Session("AuditStatus") = "1"
                Else
                    strparam &= dbac.fn_concat("Status", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)
                    status = "0"
                    Session("AuditStatus") = "0"
                End If

                ds = dbac.fn_sp_DataSetTblNm("RP_00002_AuditingFacility", strparam, "AuditingFacility")



                If Not ds Is Nothing Then
                    Session("DS_AuditFacility") = ds
                    sb_loadGrid()

                End If
                If ((intfromFinYear + intIndex) = CInt(Session("FinYear"))) Then
                    Exit For
                End If
            Next



        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Public Sub SetDefaultDate()
        Dim dtTodayDate As Date
        dtTodayDate = dbac.fn_LocalDt(Session("offset"))

        'If dtTodayDate >= hidFinStartDate.Value And dtTodayDate <= hidFinEndDate.Value Then
        '    txtDateFrom.Value = hidFinStartDate.Value
        '    txtDateTo.Value = Format(dtTodayDate, "dd-MMM-yyyy")
        '    hidDefaultEndDate.Value = Format(dtTodayDate, "dd-MMM-yyyy")
        'Else
        txtDateFrom.Value = hidFinStartDate.Value
        txtDateTo.Value = hidCurrDt1.Value
        hidDefaultEndDate.Value = hidFinEndDate.Value
        'End If
    End Sub

    Protected Sub grd_AuditingFacility_AfterPerformCallback(ByVal sender As Object, ByVal e As ASPxGridViewAfterPerformCallbackEventArgs) Handles grd_AuditingFacility.AfterPerformCallback
        Try
            's = grd_AuditingFacility.VisibleRowCount


            'Dim i As Integer
            ''Dim j As Integer
            'Dim col As GridViewDataColumn = grd_AuditingFacility.Columns("Audited")
            'Dim col1 As GridViewDataColumn = grd_AuditingFacility.Columns("AuditedRemarks")
            'Dim strparam As String = ""
            'ds = Session("DS_AuditFacility")
            'If grd_AuditingFacility.VisibleRowCount > 0 Then
            '    For i = 0 To grd_AuditingFacility.VisibleRowCount
            '        Dim s1 As Object = grd_AuditingFacility.GetRowValues(i, "FA_VoucherID")
            '        For j As Integer = 0 To (VoucherID.Length - 1)
            '            If (Not s1 Is Nothing) And (s1 = VoucherID(j)) And (VoucherID(j) <> 0) Then
            '                If checked(j) = 0 Then
            '                    Dim chkaudited As CheckBox = TryCast(grd_AuditingFacility.FindRowCellTemplateControl(i, col, "chkaudited" & i), CheckBox)
            '                    Dim txtauditremarks As ASPxTextBox = TryCast(grd_AuditingFacility.FindRowCellTemplateControl(i, col1, "txtRemarks" & i), ASPxTextBox)
            '                    chkaudited.Checked = True
            '                    txtauditremarks.Enabled = True
            '                    txtauditremarks.Text = remarks(j)

            '                Else
            '                    Dim chkaudited As CheckBox = TryCast(grd_AuditingFacility.FindRowCellTemplateControl(i, col, "chkaudited" & i), CheckBox)
            '                    Dim txtauditremarks As ASPxTextBox = TryCast(grd_AuditingFacility.FindRowCellTemplateControl(i, col1, "txtRemarks" & i), ASPxTextBox)
            '                    chkaudited.Checked = False
            '                    txtauditremarks.Enabled = False
            '                    txtauditremarks.Text = ""

            '                End If
            '            End If
            '        Next j
            '    Next i

            'End If

        Catch ex As Exception

        End Try
    End Sub
    'Protected Sub grd_AuditingFacility_HtmlRowCreated(ByVal sender As Object, ByVal e As ASPxGridViewTableRowEventArgs) Handles grd_AuditingFacility.HtmlRowCreated
    '    Dim gvwStage As ASPxGridView
    '    gvwStage = CType(sender, ASPxGridView)

    '    Try

    '        If e.VisibleIndex <> -1 Then

    '            Dim chkaudited As ASPxCheckBox = gvwStage.FindRowCellTemplateControl(e.VisibleIndex, gvwStage.Columns("Audited"), "chkaudited" & e.VisibleIndex)
    '            Dim txtRemarks As ASPxTextBox = gvwStage.FindRowCellTemplateControl(e.VisibleIndex, gvwStage.Columns("AuditedRemarks"), "txtRemarks" & e.VisibleIndex)

    '            If (chkaudited.Checked = True) Then
    '                txtRemarks.ClientEnabled = True
    '                txtRemarks.Border.BorderColor = System.Drawing.Color.Black
    '            Else
    '                txtRemarks.ClientEnabled = False
    '                txtRemarks.Border.BorderColor = System.Drawing.Color.Empty
    '            End If


    '            Dim chkReview As ASPxCheckBox = gvwStage.FindRowCellTemplateControl(e.VisibleIndex, gvwStage.Columns("Review"), "chkReview" & e.VisibleIndex)
    '            Dim txtReviewRemarks As ASPxTextBox = gvwStage.FindRowCellTemplateControl(e.VisibleIndex, gvwStage.Columns("ReviewRemarks"), "txtReviewRemarks" & e.VisibleIndex)

    '            If (chkReview.Checked = True) Then
    '                txtReviewRemarks.ClientEnabled = True
    '                txtReviewRemarks.Border.BorderColor = System.Drawing.Color.Black
    '            Else
    '                txtReviewRemarks.ClientEnabled = False
    '                txtReviewRemarks.Border.BorderColor = System.Drawing.Color.Empty
    '            End If

    '        End If

    '    Catch ex As Exception
    '        lblErrMsg.Text = ex.Message
    '    End Try
    'End Sub
    'Protected Sub Onchange(ByVal sender As Object, ByVal e As EventArgs)
    '    If rows.Length >= 1 And cnt <> -1 Then
    '        Dim chk As ASPxCheckBox = TryCast(sender, ASPxCheckBox)

    '        Dim container As GridViewDataItemTemplateContainer = TryCast(chk.NamingContainer, GridViewDataItemTemplateContainer)
    '        Dim str As Integer = container.VisibleIndex


    '        rows(cnt) = str
    '        ' listRow(cnt) = str

    '        Dim txtRemarks As ASPxTextBox = grd_AuditingFacility.FindRowCellTemplateControl(container.VisibleIndex, grd_AuditingFacility.Columns("AuditedRemarks"), "txtRemarks" & container.VisibleIndex)
    '        Dim txtReviewRemarks As ASPxTextBox = grd_AuditingFacility.FindRowCellTemplateControl(container.VisibleIndex, grd_AuditingFacility.Columns("ReviewRemarks"), "txtReviewRemarks" & container.VisibleIndex)
    '        Dim lblAuditedBy As Label = grd_AuditingFacility.FindRowCellTemplateControl(container.VisibleIndex, grd_AuditingFacility.Columns("AuditedBy"), "lblAuditedBy")
    '        Dim lblAuditedOn As Label = grd_AuditingFacility.FindRowCellTemplateControl(container.VisibleIndex, grd_AuditingFacility.Columns("AuditedOn"), "lblAuditedOn")
    '        Dim chkReview As ASPxCheckBox = grd_AuditingFacility.FindRowCellTemplateControl(container.VisibleIndex, grd_AuditingFacility.Columns("IsReview"), "chkReview" & container.VisibleIndex)


    '        If chk.Checked = True Then
    '            txtRemarks.Enabled = True
    '            chkReview.Checked = False
    '            txtReviewRemarks.Enabled = False
    '            'lblAuditedBy.Text = ""
    '            'lblAuditedOn.Text = ""
    '            checked(cnt) = 0
    '            Dim s1 As Object = grd_AuditingFacility.GetRowValues(rows(cnt), "FA_VoucherID")
    '            VoucherID(cnt) = s1
    '        Else

    '            'txtRemarks.Text = ""
    '            'lblAuditedBy.Text = ""
    '            'lblAuditedOn.Text = ""
    '            txtRemarks.Enabled = False
    '            checked(cnt) = 1
    '            Dim s1 As Object = grd_AuditingFacility.GetRowValues(rows(cnt), "FA_VoucherID")
    '            VoucherID(cnt) = s1
    '            'End If

    '        End If

    '        'Dim txtSaveFlag As TextBox = grd_AuditingFacility.FindRowCellTemplateControl(container.VisibleIndex, grd_AuditingFacility.Columns("SaveFlag"), "txtSaveFlag")
    '        'txtSaveFlag.Text = 1
    '        'SaveFlag(cnt) = txtSaveFlag.Text
    '        cnt = cnt + 1

    '        ReDim Preserve rows(cnt)
    '        ReDim Preserve VoucherID(cnt)
    '        ReDim Preserve remarks(cnt)
    '        ReDim Preserve checked(cnt)
    '        'ReDim Preserve SaveFlag(cnt)
    '        'Udpgvw.Update()
    '    End If
    'End Sub
    'Protected Sub OnchangeRemarks(ByVal sender As Object, ByVal e As EventArgs)

    '    If rows.Length >= 1 And cnt <> -1 Then
    '        Dim txt As ASPxTextBox = TryCast(sender, ASPxTextBox)
    '        Dim container As GridViewDataItemTemplateContainer = TryCast(txt.NamingContainer, GridViewDataItemTemplateContainer)
    '        Dim str As Integer = container.VisibleIndex
    '        rows(cnt) = str           ' listRow(cnt) = str


    '        Dim txtRemarks As ASPxTextBox = grd_AuditingFacility.FindRowCellTemplateControl(container.VisibleIndex, grd_AuditingFacility.Columns("AuditedRemarks"), "txtRemarks" & container.VisibleIndex)
    '        Dim s1 As Object = grd_AuditingFacility.GetRowValues(rows(cnt), "FA_VoucherID")
    '        VoucherID(cnt) = s1
    '        remarks(cnt) = txtRemarks.Text

    '        'Dim txtSaveFlag As TextBox = grd_AuditingFacility.FindRowCellTemplateControl(container.VisibleIndex, grd_AuditingFacility.Columns("SaveFlag"), "txtSaveFlag")
    '        'txtSaveFlag.Text = 1
    '        'SaveFlag(cnt) = txtSaveFlag.Text
    '        cnt = cnt + 1

    '        ReDim Preserve rows(cnt)
    '        ReDim Preserve VoucherID(cnt)
    '        ReDim Preserve remarks(cnt)
    '        ReDim Preserve checked(cnt)
    '        'ReDim Preserve SaveFlag(cnt)
    '        'If chk.Checked = True Then
    '        '    txtRemarks.Enabled = True
    '        'Else
    '        '    txtRemarks.Text = ""
    '        '    txtRemarks.Enabled = False
    '        'End If
    '        ' Udpgvw.Update()
    '    End If

    'End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.AuditingFacility
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub

    Sub sb_Rights()

        Try
            If (dsRights.Tables("ModulesUserRights").Rows.Count > 0) Then
                dbac.ModuleName = dsRights.Tables("ModulesUserRights").Rows(0)("Name")
                Me.Title = dsRights.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If
            If (Session("isSupervisor") = False) Then
                If (dsRights.Tables("ModulesUserRights1").Rows.Count = 0 And dsRights.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                End If

                If (dsRights.Tables("ModulesUserRights2").Rows.Count > 0) Then
                    If dsRights.Tables("ModulesUserRights2").Rows(0)("Update") = 1 Then
                        btnSave.Visible = True
                        btnSaveUp.Visible = True
                        btnReset.Visible = True
                        btnResetUp.Visible = True
                    Else
                        btnSave.Visible = False
                        btnSaveUp.Visible = False
                        btnReset.Visible = False
                        btnResetUp.Visible = False
                    End If

                    If dsRights.Tables("ModulesUserRights2").Rows(0)("Approval") = 1 Then
                        Session("RightsForAuditReview") = 1
                    End If


                End If
            Else
                Session("RightsForAuditReview") = 1
            End If
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btn_Export_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_Export.Click

        Try
            Dim strSubscriber As String = ""
            Dim Strheading As String = ""
            Dim strReportName As String = ""
            Dim StrFilter As String = ""
            Dim dsNew As New System.Data.DataSet
            Dim Address As String = ""
            Dim PrincipalAddress As String = ""
            Dim str As String = ""
            Dim strName As String = ""
            Dim strparam As String = ""
            strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchId"), 0)

            dsNew = dbac.fn_sp_DataSet("USP_S_10067_S_CompanyaddressExport", strparam)

            If dsNew.Tables(0).Rows().Count > 0 Then
                If dsNew.Tables(0).Rows(0)("ComanyName") <> "" Then
                    strSubscriber &= dsNew.Tables(0).Rows(0)("ComanyName")
                End If
                If dsNew.Tables(0).Rows(0)("Address1") <> "" And dsNew.Tables(0).Rows(0)("Address2") <> "" Then
                    Strheading = dsNew.Tables(0).Rows(0)("Address1") & "," & dsNew.Tables(0).Rows(0)("Address2")
                ElseIf dsNew.Tables(0).Rows(0)("Address1") = "" And dsNew.Tables(0).Rows(0)("Address2") <> "" Then
                    Strheading = dsNew.Tables(0).Rows(0)("Address2")
                ElseIf dsNew.Tables(0).Rows(0)("Address1") <> "" And dsNew.Tables(0).Rows(0)("Address2") = "" Then
                    Strheading = dsNew.Tables(0).Rows(0)("Address1")
                End If
                If dsNew.Tables(0).Rows(0)("City") <> "" And dsNew.Tables(0).Rows(0)("Pincode") <> "" Then
                    Strheading &= "\par " & dsNew.Tables(0).Rows(0)("City") & "-" & dsNew.Tables(0).Rows(0)("Pincode")
                ElseIf dsNew.Tables(0).Rows(0)("City") = "" And dsNew.Tables(0).Rows(0)("Pincode") <> "" Then
                    Strheading &= "\par " & dsNew.Tables(0).Rows(0)("Pincode")
                ElseIf dsNew.Tables(0).Rows(0)("City") <> "" And dsNew.Tables(0).Rows(0)("Pincode") = "" Then
                    Strheading &= "\par " & dsNew.Tables(0).Rows(0)("City")
                End If
            End If

            strReportName = "Audit"


            If txtDateFrom.Value <> "" And txtDateTo.Value <> "" Then
                StrFilter &= "Date From : " + txtDateFrom.Value + " and Date To : " + txtDateTo.Value + ", "
            ElseIf txtDateFrom.Value <> "" Then
                StrFilter &= "Date From : " + txtDateFrom.Value + ", "
            ElseIf txtDateTo.Value <> "" Then
                StrFilter &= "Date To : " + txtDateTo.Value + ", "
            End If

            Dim ReportHeader As String
            ReportHeader = "{\rtf1\ansi\ansicpg1252\deff0\deflang1033{\fonttbl{\f0\fnil\fcharset0 Times New Roman;}}\viewkind4\uc1\pard\qc\b\fs28 " & strSubscriber & "\fs32\par\b0\fs22 " & Strheading & "\par\fs10\par\b\fs24 " & strReportName & "\par\b0\fs20\par " & StrFilter & " \par\par}"

            gvexport_AuditingFacility.ReportHeader = ReportHeader

            If cboExport.SelectedItem.Value = "1" Then
                gSno = 0
                grd_AuditingFacility.Columns("SaveFlag").Visible = False
                Dim op As New XlsExportOptionsEx()
                AddHandler op.CustomizeCell, AddressOf op_CustomizeCell
                gvexport_AuditingFacility.WriteXlsToResponse(True, op)
                gvexport_AuditingFacility.Landscape = True
                grd_AuditingFacility.Columns("SaveFlag").Visible = True
                'gvexport_AuditingFacility.WriteCsvToResponse()
                'gvexport_AuditingFacility.Landscape = True

            ElseIf cboExport.SelectedItem.Value = "2" Then
                grd_AuditingFacility.Columns("SaveFlag").Visible = False
                gvexport_AuditingFacility.Landscape = True
                gvexport_AuditingFacility.PageHeader.Right = String.Format("{0}  {1}", DateTime.Now.ToString("dd-MMM-yyyy"), DateTime.Now.ToString(" h:mm tt"))
                gvexport_AuditingFacility.PageFooter.Right = "[Page # of Pages #]"
                gvexport_AuditingFacility.WritePdfToResponse()
                grd_AuditingFacility.Columns("SaveFlag").Visible = True

            ElseIf cboExport.SelectedItem.Value = "3" Then
                grd_AuditingFacility.Columns("SaveFlag").Visible = False
                gvexport_AuditingFacility.WriteXlsToResponse()
                grd_AuditingFacility.Columns("SaveFlag").Visible = True
                gvexport_AuditingFacility.Landscape = True
            ElseIf cboExport.SelectedItem.Value = "4" Then
                grd_AuditingFacility.Columns("SaveFlag").Visible = False
                gvexport_AuditingFacility.WriteRtfToResponse()
                gvexport_AuditingFacility.Landscape = True
                grd_AuditingFacility.Columns("SaveFlag").Visible = True
            End If


        Catch ex As Exception

        End Try

        'Try

        '    s = grd_AuditingFacility.VisibleRowCount
        '    If s > 0 Then

        '        ds = Session("DS_AuditFacility")
        '        If ds.Tables.Count > 0 Then
        '            If ds.Tables(0).Rows.Count > 0 Then

        '                If cboExport.SelectedItem.Value = "1" Then

        '                    Dim dt As DataTable

        '                    dv = CType(Me.SqlDS_AuditingFacility.Select(DataSourceSelectArguments.Empty), DataView)

        '                    dt = dv.Table
        '                    dt.Columns.Remove("SNo")
        '                    dt.Columns.Remove("FA_VoucherID")
        '                    dt.Columns.Remove("CreditCount")
        '                    dt.Columns.Remove("DebitCount")
        '                    dt.Columns.Remove("Date")

        '                    dt.Rows.Clear()
        '                    For drow As Integer = 0 To grd_AuditingFacility.VisibleRowCount
        '                        dt.ImportRow(grd_AuditingFacility.GetDataRow(drow))
        '                    Next
        '                    Dim attachment As String = "attachment; filename=AuditingFacility.xls"
        '                    Response.ClearContent()
        '                    Response.AddHeader("content-disposition", attachment)
        '                    Response.ContentType = "application/ms-excel"
        '                    Dim sw As New StringWriter()
        '                    Dim htw As New HtmlTextWriter(sw)
        '                    Dim gv As New GridView()

        '                    gv.DataSource = dt
        '                    gv.DataBind()

        '                    gv.HeaderRow.Cells(9).Text = "Audited On"
        '                    gv.HeaderRow.Cells(3).Text = "Branch Name"
        '                    gv.HeaderRow.Cells(2).Text = "Voucher TypeName"
        '                    gv.HeaderRow.Cells(0).Text = "Date"

        '                    gv.RenderControl(htw)

        '                    Response.Write(sw.ToString())
        '                    Response.End()


        '                ElseIf cboExport.SelectedItem.Value = "2" Then

        '                    '---------------------------------------------------------
        '                    Dim dt As DataTable

        '                    dv = CType(Me.SqlDS_AuditingFacility.Select(DataSourceSelectArguments.Empty), DataView)
        '                    dt = dv.Table

        '                    dt.Columns.Remove("SNo")
        '                    dt.Columns.Remove("FA_VoucherID")
        '                    dt.Columns.Remove("CreditCount")
        '                    dt.Columns.Remove("DebitCount")
        '                    dt.Columns.Remove("Date")

        '                    dt.Rows.Clear()
        '                    For drow As Integer = 0 To grd_AuditingFacility.VisibleRowCount
        '                        dt.ImportRow(grd_AuditingFacility.GetDataRow(drow))

        '                    Next


        '                    Dim gv As New GridView()
        '                    gv.DataSource = dt

        '                    gv.DataBind()
        '                    gv.HeaderRow.Cells(9).Text = "Audited On"
        '                    gv.HeaderRow.Cells(3).Text = "Branch Name"
        '                    gv.HeaderRow.Cells(2).Text = "Voucher TypeName"
        '                    gv.HeaderRow.Cells(0).Text = "Date"
        '                    Dim sw As StringWriter = New StringWriter()
        '                    Dim hw As HtmlTextWriter = New HtmlTextWriter(sw)
        '                    gv.AllowPaging = False

        '                    gv.HeaderStyle.Font.Bold = True
        '                    gv.HeaderStyle.Font.Size = 13
        '                    gv.RenderControl(hw)
        '                    Dim sr As StringReader = New StringReader(sw.ToString())
        '                    'Dim pdfDoc As Document = New Document(PageSize.A2, 10.0F, 10.0F, 10.0F, 0.0F)
        '                    'Dim htmlparser As HTMLWorker = New HTMLWorker(pdfDoc)
        '                    'PdfWriter.GetInstance(pdfDoc, Response.OutputStream)

        '                    'pdfDoc.Open()
        '                    'htmlparser.Parse(sr)
        '                    'pdfDoc.Close()
        '                    'Response.ContentType = "application/pdf"
        '                    'Response.AddHeader("content-disposition", "attachment;filename=AuditingFacility.pdf")
        '                    'Response.Cache.SetCacheability(HttpCacheability.NoCache)
        '                    'Response.Write(pdfDoc)
        '                    'Response.End()

        '                End If
        '            End If
        '        End If

        '    Else
        '        ' pnlExport.Style.Add("display", "none")
        '        'lblErrMsg.Text = "No Data to Export"
        '        'Udpgvw.Update()
        '    End If
        'Catch ex As Exception
        'End Try
    End Sub

    Private Sub op_CustomizeCell(ea As DevExpress.Export.CustomizeCellEventArgs)
        If DirectCast(DirectCast(ea, DevExpress.Export.CustomizeCellEventArgsExtended).Column, DevExpress.Web.Internal.GridViewXlsExportColumn).DataColumn.Caption = "S.No" Then
            If gSno = 0 Then
                gSno = gSno + 1
            Else
                ea.Value = gSno
                gSno = gSno + 1
                ea.Handled = True
            End If

        End If
    End Sub


    Protected Sub OnLinkInit(ByVal sender As Object, ByVal e As EventArgs)
        Try


            Dim anc As HtmlAnchor = TryCast(sender, HtmlAnchor)
            Dim container As GridViewDataItemTemplateContainer = TryCast(anc.NamingContainer, GridViewDataItemTemplateContainer)
            anc.InnerText = container.Grid.GetRowValues(container.VisibleIndex, "VoucherNo").ToString()
            ' Dim s As String = "FA/TN_Voucher.aspx?id=" & container.Grid.GetRowValues(container.VisibleIndex, "FA_VoucherID").ToString() & "&MFlag=1"
            anc.Attributes("href") = "../FA/TN_Voucher.aspx?id=" & container.Grid.GetRowValues(container.VisibleIndex, "FA_VoucherID") & "&FA_VFlag=" & 1
            anc.Attributes("rel") = "opener"

        Catch ex As Exception


        End Try
    End Sub
    Protected Sub OnLinkInitImages(ByVal sender As Object, ByVal e As EventArgs)
        Try


            Dim anc As HtmlAnchor = TryCast(sender, HtmlAnchor)
            Dim container As GridViewDataItemTemplateContainer = TryCast(anc.NamingContainer, GridViewDataItemTemplateContainer)

            If container.Grid.GetRowValues(container.VisibleIndex, "Images").ToString() = "Yes" Then
                anc.InnerText = container.Grid.GetRowValues(container.VisibleIndex, "Images").ToString()
                'anc.Attributes("href") = "../FA/TN_Voucher.aspx?id=" & container.Grid.GetRowValues(container.VisibleIndex, "FA_VoucherID") & "&FA_VFlag=" & 1
                anc.Attributes("href") = "javascript:InvokePop(" & container.Grid.GetRowValues(container.VisibleIndex, "FA_VoucherID") & ");"
                'anc.Attributes.Add("href", "javascript:InvokePop('" & container.Grid.GetRowValues(container.VisibleIndex, "FA_VoucherID") & "');")

            Else
                anc.InnerText = container.Grid.GetRowValues(container.VisibleIndex, "Images").ToString()
                anc.Attributes.Remove("Onclick")
                anc.Style.Add("color", "Grey")
            End If

        Catch ex As Exception


        End Try
    End Sub
    Protected Sub OnLinkInitCredit(ByVal sender As Object, ByVal e As EventArgs)
        Try
            Dim anc As HtmlAnchor = TryCast(sender, HtmlAnchor)
            Dim container As GridViewDataItemTemplateContainer = TryCast(anc.NamingContainer, GridViewDataItemTemplateContainer)
            Dim s1 As String = container.Grid.GetRowValues(container.VisibleIndex, "CreditCount").ToString()
            If Convert.ToInt32(container.Grid.GetRowValues(container.VisibleIndex, "CreditCount").ToString()) > 1 Then
                ' Dim str As Integer = Convert.ToInt32(container.Grid.GetRowValues(container.VisibleIndex, "FA_VoucherID"))
                Dim s As String = container.Grid.GetRowValues(container.VisibleIndex, "CreditCount").ToString()
                If (Convert.ToInt32(container.Grid.GetRowValues(container.VisibleIndex, "CreditCount").ToString()) And Convert.ToInt32(container.Grid.GetRowValues(container.VisibleIndex, "DebitCount").ToString())) > 1 Then
                    anc.InnerText = container.Grid.GetRowValues(container.VisibleIndex, "Credit").ToString()
                    anc.Attributes("href") = "AM_AuditingDetails.aspx?FA_VoucherID=" & container.Grid.GetRowValues(container.VisibleIndex, "FA_VoucherID").ToString() & "&Mode=" & 1 & "&Date=" & Format(container.Grid.GetRowValues(container.VisibleIndex, "Date"), "dd-MMM-yyyy") & "&VNo=" & container.Grid.GetRowValues(container.VisibleIndex, "VoucherNo").ToString() & "&VType=" & container.Grid.GetRowValues(container.VisibleIndex, "VoucherTypeName").ToString() & "&Branch=" & container.Grid.GetRowValues(container.VisibleIndex, "BranchName").ToString() & "&Amount=" & container.Grid.GetRowValues(container.VisibleIndex, "Amount").ToString()
                    anc.Attributes.Add("onclick", "window.open (this.href, 'child', 'height=350,width=700,left=200,top=200'); return false;")
                Else
                    anc.InnerText = container.Grid.GetRowValues(container.VisibleIndex, "Credit").ToString()
                    anc.Attributes("href") = "AM_AuditingDetails.aspx?FA_VoucherID=" & container.Grid.GetRowValues(container.VisibleIndex, "FA_VoucherID").ToString() & "&Mode=" & 2 & "&Date=" & Format(container.Grid.GetRowValues(container.VisibleIndex, "Date"), "dd-MMM-yyyy") & "&VNo=" & container.Grid.GetRowValues(container.VisibleIndex, "VoucherNo").ToString() & "&VType=" & container.Grid.GetRowValues(container.VisibleIndex, "VoucherTypeName").ToString() & "&Branch=" & container.Grid.GetRowValues(container.VisibleIndex, "BranchName").ToString() & "&Amount=" & container.Grid.GetRowValues(container.VisibleIndex, "Amount").ToString()
                    anc.Attributes.Add("onclick", "window.open (this.href, 'child', 'height=350,width=700,left=200,top=200'); return false;")
                End If
            Else
                anc.InnerText = container.Grid.GetRowValues(container.VisibleIndex, "Credit").ToString()
                anc.Attributes.Remove("Onclick")
                anc.Style.Add("color", "Grey")
            End If

        Catch ex As Exception


        End Try
    End Sub
    Protected Sub OnLinkInitDebit(ByVal sender As Object, ByVal e As EventArgs)
        Try
            Dim anc As HtmlAnchor = TryCast(sender, HtmlAnchor)
            Dim container As GridViewDataItemTemplateContainer = TryCast(anc.NamingContainer, GridViewDataItemTemplateContainer)
            Dim s1 As String = container.Grid.GetRowValues(container.VisibleIndex, "DebitCount").ToString()
            If Convert.ToInt32(container.Grid.GetRowValues(container.VisibleIndex, "DebitCount").ToString()) > 1 Then
                ' Dim str As Integer = Convert.ToInt32(container.Grid.GetRowValues(container.VisibleIndex, "FA_VoucherID"))
                Dim s As String = container.Grid.GetRowValues(container.VisibleIndex, "DebitCount").ToString()
                If (Convert.ToInt32(container.Grid.GetRowValues(container.VisibleIndex, "CreditCount").ToString()) And Convert.ToInt32(container.Grid.GetRowValues(container.VisibleIndex, "DebitCount").ToString())) > 1 Then
                    anc.InnerText = container.Grid.GetRowValues(container.VisibleIndex, "Debit").ToString()
                    anc.Attributes("href") = "AM_AuditingDetails.aspx?FA_VoucherID=" & container.Grid.GetRowValues(container.VisibleIndex, "FA_VoucherID").ToString() & "&Mode=" & 1 & "&Date=" & Format(container.Grid.GetRowValues(container.VisibleIndex, "Date"), "dd-MMM-yyyy") & "&VNo=" & container.Grid.GetRowValues(container.VisibleIndex, "VoucherNo").ToString() & "&VType=" & container.Grid.GetRowValues(container.VisibleIndex, "VoucherTypeName").ToString() & "&Branch=" & container.Grid.GetRowValues(container.VisibleIndex, "BranchName").ToString() & "&Amount=" & container.Grid.GetRowValues(container.VisibleIndex, "Amount").ToString()
                    anc.Attributes.Add("onclick", "window.open (this.href, 'child', 'height=350,width=700,left=200,top=200'); return false;")
                Else
                    anc.InnerText = container.Grid.GetRowValues(container.VisibleIndex, "Debit").ToString()
                    anc.Attributes("href") = "AM_AuditingDetails.aspx?FA_VoucherID=" & container.Grid.GetRowValues(container.VisibleIndex, "FA_VoucherID").ToString() & "&Mode=" & 3 & "&Date=" & Format(container.Grid.GetRowValues(container.VisibleIndex, "Date"), "dd-MMM-yyyy") & "&VNo=" & container.Grid.GetRowValues(container.VisibleIndex, "VoucherNo").ToString() & "&VType=" & container.Grid.GetRowValues(container.VisibleIndex, "VoucherTypeName").ToString() & "&Branch=" & container.Grid.GetRowValues(container.VisibleIndex, "BranchName").ToString() & "&Amount=" & container.Grid.GetRowValues(container.VisibleIndex, "Amount").ToString()
                    anc.Attributes.Add("onclick", "window.open (this.href, 'child', 'height=350,width=700,left=200,top=200'); return false;")
                End If
            Else
                'anc.Disabled = True
                anc.InnerText = container.Grid.GetRowValues(container.VisibleIndex, "Debit").ToString()
                anc.Attributes.Remove("Onclick")
                anc.Style.Add("color", "Grey")
            End If

        Catch ex As Exception


        End Try
    End Sub
    Protected Sub btnSaveUp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSaveUp.Click
        Try
            lblmsg.Text = ""
            lblmsgup.Text = ""
            Dim i As Integer
            'Dim j As Integer
            Dim col As GridViewDataColumn = grd_AuditingFacility.Columns("Audited")
            Dim col1 As GridViewDataColumn = grd_AuditingFacility.Columns("AuditedRemarks")
            Dim colReview As GridViewDataColumn = grd_AuditingFacility.Columns("IsReview")

            Dim colReviewRemarks As GridViewDataColumn = grd_AuditingFacility.Columns("ReviewRemarks")
            Dim colRewviewBy As GridViewDataColumn = grd_AuditingFacility.Columns("ReviewBy")
            Dim colReviewOn As GridViewDataColumn = grd_AuditingFacility.Columns("ReviewOn")

            Dim strparam As String = ""
            ds = Session("DS_AuditFacility")

            Dim Selectedrows As New ArrayList

            For inti As Integer = 0 To grd_AuditingFacility.VisibleRowCount - 1
                'Dim txtAuditSaveFlag As ASPxTextBox = TryCast(grd_AuditingFacility.FindRowCellTemplateControl(inti, grd_AuditingFacility.Columns("AuditSaveFlag"), "txtAuditSaveFlag" & inti), ASPxTextBox)
                'Dim txtReviewSaveFlag As ASPxTextBox = TryCast(grd_AuditingFacility.FindRowCellTemplateControl(inti, grd_AuditingFacility.Columns("ReviewSaveFlag"), "txtReviewSaveFlag" & inti), ASPxTextBox)
                Dim txtSaveFlag As ASPxTextBox = TryCast(grd_AuditingFacility.FindRowCellTemplateControl(inti, grd_AuditingFacility.Columns("SaveFlag"), "txtSaveFlag" & inti), ASPxTextBox)
                If txtSaveFlag.Text = 1 Then
                    Selectedrows.Add(inti)
                End If
            Next

            'If grd_AuditingFacility.VisibleRowCount > 0 Then
            '    For i = 0 To (UBound(rows) - 1)
            If grd_AuditingFacility.VisibleRowCount > 0 Then
                If Selectedrows.Count > 0 Then
                    For i = 0 To Selectedrows.Count - 1
                        '----------------------------------------------------------
                        'Dim txtSaveFlag As TextBox = TryCast(grd_AuditingFacility.FindRowCellTemplateControl(rows(i), grd_AuditingFacility.Columns("SaveFlag"), "txtSaveFlag"), TextBox)

                        'If txtSaveFlag.Text = 1 Then

                        SqlDS_AuditingFacility.UpdateParameters("FA_VoucherID").DefaultValue = grd_AuditingFacility.GetRowValues(Selectedrows(i), "FA_VoucherID")
                        Dim chkaudited As ASPxCheckBox = TryCast(grd_AuditingFacility.FindRowCellTemplateControl(Selectedrows(i), col, "chkaudited" & Selectedrows(i)), ASPxCheckBox)
                        Dim chkReview As ASPxCheckBox = TryCast(grd_AuditingFacility.FindRowCellTemplateControl(Selectedrows(i), colReview, "chkReview" & Selectedrows(i)), ASPxCheckBox)
                        If chkaudited.Checked = True Then
                            SqlDS_AuditingFacility.UpdateParameters("Audited").DefaultValue = 1
                        Else
                            SqlDS_AuditingFacility.UpdateParameters("Audited").DefaultValue = 0
                        End If

                        If chkReview.Checked = True Then
                            SqlDS_AuditingFacility.UpdateParameters("IsReview").DefaultValue = 1
                        Else
                            SqlDS_AuditingFacility.UpdateParameters("IsReview").DefaultValue = 0
                        End If

                        Dim txtauditremarks As ASPxTextBox = TryCast(grd_AuditingFacility.FindRowCellTemplateControl(Selectedrows(i), col1, "txtRemarks" & Selectedrows(i)), ASPxTextBox)
                        If txtauditremarks.Text = "" Then
                            SqlDS_AuditingFacility.UpdateParameters("AuditedRemarks").DefaultValue = ""
                        Else
                            SqlDS_AuditingFacility.UpdateParameters("AuditedRemarks").DefaultValue = txtauditremarks.Text
                        End If

                        'If chkaudited.Checked = False And txtauditremarks.Text = "" Then
                        '    SqlDS_AuditingFacility.UpdateParameters("Audited_ExecutiveID").DefaultValue = ""
                        '    SqlDS_AuditingFacility.UpdateParameters("AuditedOn").DefaultValue = ""
                        'Else
                        '    If chkaudited.Checked = True Then
                        '        SqlDS_AuditingFacility.UpdateParameters("Audited_ExecutiveID").DefaultValue = Session("empid")
                        '        Dim dt As DateTime = DateTime.Now
                        '        hidCurrDt.Value = dt.ToString("dd-MMM-yyyy HH:mm:ss")
                        '        hidCurrDt1.Value = dt.ToString("dd-MMM-yyyy")
                        '        SqlDS_AuditingFacility.UpdateParameters("AuditedOn").DefaultValue = hidCurrDt.Value
                        '    End If

                        'End If

                        'Dim txtAuditSaveFlag As ASPxTextBox = TryCast(grd_AuditingFacility.FindRowCellTemplateControl(Selectedrows(i), grd_AuditingFacility.Columns("AuditSaveFlag"), "txtAuditSaveFlag" & Selectedrows(i)), ASPxTextBox)
                        'Dim txtReviewSaveFlag As ASPxTextBox = TryCast(grd_AuditingFacility.FindRowCellTemplateControl(Selectedrows(i), grd_AuditingFacility.Columns("ReviewSaveFlag"), "txtReviewSaveFlag" & Selectedrows(i)), ASPxTextBox)

                        'If txtAuditSaveFlag.Text = "1" Then
                        SqlDS_AuditingFacility.UpdateParameters("Audited_ExecutiveID").DefaultValue = Session("empid")
                        Dim dt As DateTime = DateTime.Now
                        hidCurrDt.Value = dt.ToString("dd-MMM-yyyy HH:mm:ss")
                        hidCurrDt1.Value = dt.ToString("dd-MMM-yyyy")
                        SqlDS_AuditingFacility.UpdateParameters("AuditedOn").DefaultValue = hidCurrDt.Value
                        'End If

                        Dim txtReviewremarks As ASPxTextBox = TryCast(grd_AuditingFacility.FindRowCellTemplateControl(Selectedrows(i), colReviewRemarks, "txtReviewRemarks" & Selectedrows(i)), ASPxTextBox)
                        If txtReviewremarks.Text = "" Then
                            SqlDS_AuditingFacility.UpdateParameters("ReviewRemarks").DefaultValue = ""
                        Else
                            SqlDS_AuditingFacility.UpdateParameters("ReviewRemarks").DefaultValue = txtReviewremarks.Text
                        End If

                        'If chkReview.Checked = False And txtReviewremarks.Text = "" Then
                        '    SqlDS_AuditingFacility.UpdateParameters("Review_ExecutiveID").DefaultValue = ""
                        '    SqlDS_AuditingFacility.UpdateParameters("ReviewOn").DefaultValue = ""
                        'Else
                        '    If chkReview.Checked = True Then
                        '        SqlDS_AuditingFacility.UpdateParameters("Review_ExecutiveID").DefaultValue = Session("empid")
                        '        Dim dt As DateTime = DateTime.Now
                        '        hidCurrDt.Value = dt.ToString("dd-MMM-yyyy HH:mm:ss")
                        '        hidCurrDt1.Value = dt.ToString("dd-MMM-yyyy")
                        '        SqlDS_AuditingFacility.UpdateParameters("ReviewOn").DefaultValue = hidCurrDt.Value
                        '    End If
                        'End If

                        'If txtReviewSaveFlag.Text = "1" Then
                        'Dim dt As DateTime = DateTime.Now
                        SqlDS_AuditingFacility.UpdateParameters("Review_ExecutiveID").DefaultValue = Session("empid")
                        hidCurrDt.Value = dt.ToString("dd-MMM-yyyy HH:mm:ss")
                        hidCurrDt1.Value = dt.ToString("dd-MMM-yyyy")
                        SqlDS_AuditingFacility.UpdateParameters("ReviewOn").DefaultValue = hidCurrDt.Value
                        'End If

                        SqlDS_AuditingFacility.Update()
                        SqlDS_AuditingFacility.DataBind()

                        'End If
                        '----------------------------------------------------------
                    Next

                    Udpgvw.Update()
                    Array.Clear(rows, 0, rows.Length)
                    'Next
                    lblmsg.Visible = True
                    lblmsg.Text = "Auditing Facility Updated successfully"
                    lblmsgup.Visible = True
                    lblmsgup.Text = "Auditing Facility Updated successfully"
                    'btnSave.Enabled = False
                    Session("reset") = "update"
                Else
                    lblmsg.Visible = True
                    lblmsg.Text = "Auditing Facility Updated successfully"
                    lblmsgup.Visible = True
                    lblmsgup.Text = "Auditing Facility Updated successfully"
                    'btnSave.Enabled = False
                    Session("reset") = "update"
                End If
            Else
                lblmsg.Visible = True
                lblmsg.Text = "Grid Should not be empty"
                lblmsgup.Visible = True
                lblmsgup.Text = "Grid Should not be empty"
                ' End If
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.AuditingFacility, "", "", 1, "Grid Should not be empty")
            End If
        Catch ex As Exception

        End Try
    End Sub
    Protected Sub btnResetUp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnResetUp.Click
        ClearValue = 1
        gSno = 0
        grd_AuditingFacility.PageIndex = 0
        sb_loadGrid()
        grd_AuditingFacility.DataSource = Nothing
        grd_AuditingFacility.DataBind()
        Dim i As Integer
        For i = 0 To grd_AuditingFacility.Columns.Count - 1
            grd_AuditingFacility.UnGroup(grd_AuditingFacility.Columns(i))
        Next
        Session("DS_AuditFacility") = Nothing
        grd_AuditingFacility.Enabled = True
        grd_AuditingFacility.DetailRows.CollapseAllRows()
        grd_AuditingFacility.FilterEnabled = False
        grd_AuditingFacility.FilterExpression = ""
        'SetDefaultDate()
        lblErrMsg.Text = ""
        lblmsg.Text = ""
        lblmsgup.Text = ""

        'cboStatus.SelectedValue = 3
        cboBranch.SelectedValue = Session("branchid")
        cboVType.SelectedValue = "-1"
        btnSave.Enabled = True


        'cboBranch.Enabled = True
        'cboVType.Enabled = True

        'cboStatus.Enabled = True
        btnGenerate.Enabled = True

        'cboExport.SelectedValue = "1"

        'txtDateFrom.Disabled = False
        'txtDateTo.Disabled = False

        'txtDateFrom.Style.Add("Enabled", "True")
        'txtDateTo.Style.Add("Enabled", "True")

        'Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
        'Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btndtto',singleClick:false});</SCRIPT>")


        'SetDefaultDate()

        'uplMain.Update()


        For i = 0 To grd_AuditingFacility.Columns.Count - 1
            grd_AuditingFacility.Columns(i).VisibleIndex = i
        Next

        grd_AuditingFacility.Columns("DebitCount").Visible = False
        grd_AuditingFacility.Columns("CreditCount").Visible = False
        grd_AuditingFacility.Columns("HAudited").Visible = False

        If cboStatus.SelectedValue = 0 Then
            grd_AuditingFacility.Columns("AuditedOn").Visible = False
            grd_AuditingFacility.Columns("AuditedBy").Visible = False
        Else
            grd_AuditingFacility.Columns("AuditedOn").Visible = True
            grd_AuditingFacility.Columns("AuditedBy").Visible = True
        End If

        ReDim rows(1)
        ReDim checked(1)
        ReDim VoucherID(1)
        ReDim remarks(1)
        'ReDim SaveFlag(1)

        'cnt = -1
        cnt = 0
        Session("reset") = "reset"
        Udpgvw.Update()

        'cboExport.Items.FindByText("Xls").Selected = True



    End Sub
    Protected Sub grd_AuditingFacility_CustomColumnDisplayText(ByVal sender As Object, ByVal e As ASPxGridViewColumnDisplayTextEventArgs) Handles grd_AuditingFacility.CustomColumnDisplayText
        Try
            If e.Column.Caption = "S.No" Then
                e.DisplayText = e.VisibleRowIndex.ToString() + 1
                e.Value = e.VisibleRowIndex.ToString() + 1
            End If

            Udpgvw.Update()

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        ClearValue = 1
        gSno = 0
        grd_AuditingFacility.PageIndex = 0
        sb_loadGrid()
        grd_AuditingFacility.DataSource = Nothing
        grd_AuditingFacility.DataBind()
        Dim i As Integer
        For i = 0 To grd_AuditingFacility.Columns.Count - 1
            grd_AuditingFacility.UnGroup(grd_AuditingFacility.Columns(i))
        Next
        Session("DS_AuditFacility") = Nothing
        grd_AuditingFacility.Enabled = True
        grd_AuditingFacility.DetailRows.CollapseAllRows()
        grd_AuditingFacility.FilterEnabled = False
        grd_AuditingFacility.FilterExpression = ""
        'SetDefaultDate()
        lblErrMsg.Text = ""
        lblmsg.Text = ""
        lblmsgup.Text = ""
        'cboStatus.SelectedValue = 3
        cboBranch.SelectedValue = Session("branchid")
        cboVType.SelectedValue = "-1"
        btnSave.Enabled = True


        'cboBranch.Enabled = True
        'cboVType.Enabled = True
        'cboStatus.Enabled = True
        btnGenerate.Enabled = True

        'uplMain.Update()


        'SetDefaultDate()
        'txtDateFrom.EnableViewState = True
        'txtDateTo.EnableViewState = True



        For i = 0 To grd_AuditingFacility.Columns.Count - 1
            grd_AuditingFacility.Columns(i).VisibleIndex = i
        Next

        grd_AuditingFacility.Columns("DebitCount").Visible = False
        grd_AuditingFacility.Columns("CreditCount").Visible = False
        grd_AuditingFacility.Columns("HAudited").Visible = False

        If cboStatus.SelectedValue = 0 Then
            grd_AuditingFacility.Columns("AuditedOn").Visible = False
            grd_AuditingFacility.Columns("AuditedBy").Visible = False
        Else
            grd_AuditingFacility.Columns("AuditedOn").Visible = True
            grd_AuditingFacility.Columns("AuditedBy").Visible = True
        End If

        ReDim rows(1)
        ReDim checked(1)
        ReDim VoucherID(1)
        ReDim remarks(1)
        'ReDim SaveFlag(1)

        'cnt = -1
        cnt = 0
        Session("reset") = "reset"
        Udpgvw.Update()

        'cboExport.SelectedIndex = 1


    End Sub

    Protected Sub chkauditededitors_Init(ByVal sender As Object, ByVal e As EventArgs)
        'Dim editor As ASPxEdit = CType(sender, ASPxEdit)
        'Dim container = CType(editor.NamingContainer, GridViewDataItemTemplateContainer)
        'Dim gridDataColumnsList = grd_AuditingFacility.DataColumns.Where(Function(s) s.Visible <> False).OrderBy(Function(s) s.VisibleIndex).ToList()

        'Dim editorProperties = New EditorPropertiesCHK With {
        '    .ColumnIndex = gridDataColumnsList.IndexOf(container.Column),
        '    .RowIndex = container.VisibleIndex,
        '    .FieldName = container.Column.FieldName
        '}
        'editor.JSProperties("cp_editorProperties") = editorProperties

        Dim chkaudit As ASPxCheckBox = CType(sender, ASPxCheckBox)
        Dim container = CType(chkaudit.NamingContainer, GridViewDataItemTemplateContainer)

        Dim index = container.VisibleIndex

        chkaudit.ID = "chkaudited" & index
        chkaudit.ClientInstanceName = "chkaudited" & index

        Dim Audit As String = DataBinder.Eval(container.DataItem, "Audited")

        If Audit = "1" Then
            chkaudit.Checked = True
        Else
            chkaudit.Checked = False
        End If

        chkaudit.ClientSideEvents.CheckedChanged = "function(s,e){OnAuditorCheckedChanged(s,e," & index & ") }"

        If Not Session("RightsForAuditReview") Is Nothing Then
            If Session("RightsForAuditReview") = "1" Then
                chkaudit.Enabled = True
            Else
                chkaudit.Enabled = False
            End If
        Else
            chkaudit.Enabled = False
        End If

    End Sub

    Protected Sub chkrevieweditors_Init(ByVal sender As Object, ByVal e As EventArgs)
        'Dim editor As ASPxEdit = CType(sender, ASPxEdit)
        'Dim container = CType(editor.NamingContainer, GridViewDataItemTemplateContainer)
        'Dim gridDataColumnsList = grd_AuditingFacility.DataColumns.Where(Function(s) s.Visible <> False).OrderBy(Function(s) s.VisibleIndex).ToList()

        'Dim editorProperties = New EditorPropertiesCHK With {
        '    .ColumnIndex = gridDataColumnsList.IndexOf(container.Column),
        '    .RowIndex = container.VisibleIndex,
        '    .FieldName = container.Column.FieldName
        '}
        'editor.JSProperties("cpreivew_editorProperties") = editorProperties

        Dim chkRev As ASPxCheckBox = CType(sender, ASPxCheckBox)
        Dim container = CType(chkRev.NamingContainer, GridViewDataItemTemplateContainer)

        Dim Review As String = DataBinder.Eval(container.DataItem, "IsReview")

        If Review = "1" Then
            chkRev.Checked = True
        Else
            chkRev.Checked = False
        End If

        Dim index = container.VisibleIndex

        chkRev.ID = "chkReview" & index
        chkRev.ClientInstanceName = "chkReview" & index

        chkRev.ClientSideEvents.CheckedChanged = "function(s,e){OnReviewCheckedChanged(s,e," & index & ") }"

        If Not Session("RightsForAuditReview") Is Nothing Then
            If Session("RightsForAuditReview") = "1" Then
                chkRev.Enabled = True
            Else
                chkRev.Enabled = False
            End If
        Else
            chkRev.Enabled = False
        End If

    End Sub

    Protected Sub txtRemarks_Init(sender As Object, e As EventArgs)
        Try
            Dim txtRemarks As ASPxTextBox = CType(sender, ASPxTextBox)
            Dim container = CType(txtRemarks.NamingContainer, GridViewDataItemTemplateContainer)

            Dim index = container.VisibleIndex

            txtRemarks.ID = "txtRemarks" & index
            txtRemarks.ClientInstanceName = "txtRemarks" & index

            txtRemarks.ClientSideEvents.TextChanged = "function(s,e){OnAuditorRemarksTextChanged(s,e," & index & ") }"

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub txtReviewRemarks_Init(sender As Object, e As EventArgs)
        Try

            Dim txtReviewRemarks As ASPxTextBox = CType(sender, ASPxTextBox)
            Dim container = CType(txtReviewRemarks.NamingContainer, GridViewDataItemTemplateContainer)

            Dim index = container.VisibleIndex

            txtReviewRemarks.ID = "txtReviewRemarks" & index
            txtReviewRemarks.ClientInstanceName = "txtReviewRemarks" & index

            txtReviewRemarks.ClientSideEvents.TextChanged = "function(s,e){OnReviewRemarksTextChanged(s,e," & index & ") }"

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub txtSaveFlag_Init(sender As Object, e As EventArgs)
        Try

            Dim txtSaveFlag As ASPxTextBox = CType(sender, ASPxTextBox)
            Dim container = CType(txtSaveFlag.NamingContainer, GridViewDataItemTemplateContainer)

            Dim index = container.VisibleIndex

            txtSaveFlag.ID = "txtSaveFlag" & index
            txtSaveFlag.ClientInstanceName = "txtSaveFlag" & index

        Catch ex As Exception

        End Try
    End Sub

    'Protected Sub editorsLabel_Init(ByVal sender As Object, ByVal e As EventArgs)
    '    Dim editor As Label = CType(sender, Label)
    '    Dim container = CType(editor.NamingContainer, GridViewDataItemTemplateContainer)
    '    Dim gridDataColumnsList = grd_AuditingFacility.DataColumns.Where(Function(s) s.Visible <> False).OrderBy(Function(s) s.VisibleIndex).ToList()

    '    Dim editorProperties = New EditorPropertiesLbl With {
    '        .ColumnIndex = gridDataColumnsList.IndexOf(container.Column),
    '        .RowIndex = container.VisibleIndex,
    '        .FieldName = container.Column.FieldName
    '    }

    'End Sub

    'Protected Sub OnchangeReview(ByVal sender As Object, ByVal e As EventArgs)

    '    If rows.Length >= 1 And cnt <> -1 Then
    '        Dim chk As ASPxCheckBox = TryCast(sender, ASPxCheckBox)
    '        Dim container As GridViewDataItemTemplateContainer = TryCast(chk.NamingContainer, GridViewDataItemTemplateContainer)
    '        Dim str As Integer = container.VisibleIndex

    '        rows(cnt) = str
    '        ' listRow(cnt) = str

    '        Dim txtRemarks As ASPxTextBox = grd_AuditingFacility.FindRowCellTemplateControl(container.VisibleIndex, grd_AuditingFacility.Columns("AuditedRemarks"), "txtRemarks" & container.VisibleIndex)
    '        Dim chkAudited As ASPxCheckBox = grd_AuditingFacility.FindRowCellTemplateControl(container.VisibleIndex, grd_AuditingFacility.Columns("Audited"), "chkaudited" & container.VisibleIndex)
    '        Dim txtReviewRemarks As ASPxTextBox = grd_AuditingFacility.FindRowCellTemplateControl(container.VisibleIndex, grd_AuditingFacility.Columns("ReviewRemarks"), "txtReviewRemarks" & container.VisibleIndex)

    '        'Dim lblAuditedBy As Label = grd_AuditingFacility.FindRowCellTemplateControl(container.VisibleIndex, grd_AuditingFacility.Columns("AuditedBy"), "lblAuditedBy")
    '        'Dim lblAuditedOn As Label = grd_AuditingFacility.FindRowCellTemplateControl(container.VisibleIndex, grd_AuditingFacility.Columns("AuditedOn"), "lblAuditedOn")
    '        Dim lblReviewBy As Label = grd_AuditingFacility.FindRowCellTemplateControl(container.VisibleIndex, grd_AuditingFacility.Columns("ReviewBy"), "lblReviewBy")
    '        Dim lblReviewdOn As Label = grd_AuditingFacility.FindRowCellTemplateControl(container.VisibleIndex, grd_AuditingFacility.Columns("ReviewOn"), "lblReviewOn")

    '        If chk.Checked = True Then
    '            txtRemarks.Enabled = False
    '            chkAudited.Checked = False
    '            txtReviewRemarks.Enabled = True
    '            checked(cnt) = 0
    '            Dim s1 As Object = grd_AuditingFacility.GetRowValues(rows(cnt), "FA_VoucherID")

    '            VoucherID(cnt) = s1
    '        Else

    '            'txtReviewRemarks.Text = ""
    '            txtReviewRemarks.Enabled = False
    '            checked(cnt) = 1
    '            Dim s1 As Object = grd_AuditingFacility.GetRowValues(rows(cnt), "FA_VoucherID")
    '            VoucherID(cnt) = s1

    '        End If

    '        'Dim txtSaveFlag As TextBox = grd_AuditingFacility.FindRowCellTemplateControl(container.VisibleIndex, grd_AuditingFacility.Columns("SaveFlag"), "txtSaveFlag")
    '        'txtSaveFlag.Text = 1
    '        'SaveFlag(cnt) = txtSaveFlag.Text
    '        cnt = cnt + 1

    '        ReDim Preserve rows(cnt)
    '        ReDim Preserve VoucherID(cnt)
    '        ReDim Preserve remarks(cnt)
    '        ReDim Preserve checked(cnt)
    '        'ReDim Preserve SaveFlag(cnt)

    '    End If
    'End Sub
    Protected Sub Udpgvw_Unload(sender As Object, e As EventArgs) Handles Udpgvw.Unload
        Try
            RegisteruplMain(DirectCast(sender, UpdatePanel))
        Catch ex As Exception

        End Try
    End Sub

    Private Sub RegisteruplMain(updatePanel As UpdatePanel)
        Try
            Dim sType = GetType(ScriptManager)
            Dim mInfo = sType.GetMethod("System.Web.UI.IScriptManagerInternal.RegisterUpdatePanel", BindingFlags.NonPublic Or BindingFlags.Instance)
            If mInfo IsNot Nothing Then
                mInfo.Invoke(System.Web.UI.ScriptManager.GetCurrent(Page), New Object() {Udpgvw})
            End If
        Catch ex As Exception
        End Try
    End Sub

    Protected Sub hidfromvoucher_ValueChanged(sender As Object, e As EventArgs) Handles hidfromvoucher.ValueChanged
        'If hidfromvoucher.Value = "1" Then
        'sb_FillDataset()
        'hidfromvoucher.Value = "0"
        'End If
    End Sub

    'Protected Sub OnchangeReviewRemarks(ByVal sender As Object, ByVal e As EventArgs)

    '    If rows.Length >= 1 And cnt <> -1 Then
    '        Dim txt As ASPxTextBox = TryCast(sender, ASPxTextBox)
    '        Dim container As GridViewDataItemTemplateContainer = TryCast(txt.NamingContainer, GridViewDataItemTemplateContainer)
    '        Dim str As Integer = container.VisibleIndex
    '        rows(cnt) = str


    '        Dim txtReviewRemarks As ASPxTextBox = grd_AuditingFacility.FindRowCellTemplateControl(container.VisibleIndex, grd_AuditingFacility.Columns("ReviewRemarks"), "txtReviewRemarks" & container.VisibleIndex)
    '        Dim s1 As Object = grd_AuditingFacility.GetRowValues(rows(cnt), "FA_VoucherID")
    '        VoucherID(cnt) = s1
    '        remarks(cnt) = txtReviewRemarks.Text

    '        'Dim txtSaveFlag As TextBox = grd_AuditingFacility.FindRowCellTemplateControl(container.VisibleIndex, grd_AuditingFacility.Columns("SaveFlag"), "txtSaveFlag")
    '        'txtSaveFlag.Text = 1
    '        'SaveFlag(cnt) = txtSaveFlag.Text
    '        cnt = cnt + 1

    '        ReDim Preserve rows(cnt)
    '        ReDim Preserve VoucherID(cnt)
    '        ReDim Preserve remarks(cnt)
    '        ReDim Preserve checked(cnt)
    '        'ReDim Preserve SaveFlag(cnt)
    '    End If

    'End Sub

    'Protected Sub cboStatus_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboStatus.SelectedIndexChanged
    '    Try

    '        If cboStatus.SelectedValue = 0 Then
    '            grd_AuditingFacility.Columns("AuditedOn").Visible = False
    '            grd_AuditingFacility.Columns("AuditedBy").Visible = False
    '        Else
    '            grd_AuditingFacility.Columns("AuditedOn").Visible = True
    '            grd_AuditingFacility.Columns("AuditedBy").Visible = True
    '        End If
    '        Udpgvw.Update()
    '    Catch ex As Exception

    '    End Try
    'End Sub

    Protected Sub grd_AuditingFacility_HtmlRowPrepared(sender As Object, e As ASPxGridViewTableRowEventArgs) Handles grd_AuditingFacility.HtmlRowPrepared
        Dim gvwStage As ASPxGridView
        gvwStage = CType(sender, ASPxGridView)

        Try

            If e.VisibleIndex <> -1 Then

                Dim chkaudited As ASPxCheckBox = gvwStage.FindRowCellTemplateControl(e.VisibleIndex, gvwStage.Columns("Audited"), "chkaudited" & e.VisibleIndex)
                Dim txtRemarks As ASPxTextBox = gvwStage.FindRowCellTemplateControl(e.VisibleIndex, gvwStage.Columns("AuditedRemarks"), "txtRemarks" & e.VisibleIndex)

                If (chkaudited.Checked = True) Then
                    If Not Session("RightsForAuditReview") Is Nothing Then
                        If Session("RightsForAuditReview") = "1" Then
                            txtRemarks.ClientEnabled = True
                            txtRemarks.Border.BorderColor = System.Drawing.Color.Black
                        Else
                            txtRemarks.ClientEnabled = False
                            txtRemarks.Border.BorderColor = System.Drawing.Color.Empty
                        End If
                    Else
                        txtRemarks.ClientEnabled = False
                        txtRemarks.Border.BorderColor = System.Drawing.Color.Empty
                    End If
                    'txtRemarks.ClientEnabled = True
                    'txtRemarks.Border.BorderColor = System.Drawing.Color.Black
                Else
                    txtRemarks.ClientEnabled = False
                    txtRemarks.Border.BorderColor = System.Drawing.Color.Empty
                End If


                Dim chkReview As ASPxCheckBox = gvwStage.FindRowCellTemplateControl(e.VisibleIndex, gvwStage.Columns("Review"), "chkReview" & e.VisibleIndex)
                Dim txtReviewRemarks As ASPxTextBox = gvwStage.FindRowCellTemplateControl(e.VisibleIndex, gvwStage.Columns("ReviewRemarks"), "txtReviewRemarks" & e.VisibleIndex)

                If (chkReview.Checked = True) Then
                    If Not Session("RightsForAuditReview") Is Nothing Then
                        If Session("RightsForAuditReview") = "1" Then
                            txtReviewRemarks.ClientEnabled = True
                            txtReviewRemarks.Border.BorderColor = System.Drawing.Color.Black
                        Else
                            txtReviewRemarks.ClientEnabled = False
                            txtReviewRemarks.Border.BorderColor = System.Drawing.Color.Empty
                        End If
                    Else
                        txtReviewRemarks.ClientEnabled = False
                        txtReviewRemarks.Border.BorderColor = System.Drawing.Color.Empty
                    End If
                    'txtReviewRemarks.ClientEnabled = True
                    'txtReviewRemarks.Border.BorderColor = System.Drawing.Color.Black
                Else
                    txtReviewRemarks.ClientEnabled = False
                    txtReviewRemarks.Border.BorderColor = System.Drawing.Color.Empty
                End If

            End If

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
End Class

Public Class EditorPropertiesCHK
    Public Property ColumnIndex As Integer
    Public Property RowIndex As Integer
    Public Property FieldName As String
End Class

Public Class EditorPropertiesLbl
    Public Property ColumnIndex As Integer
    Public Property RowIndex As Integer
    Public Property FieldName As String
End Class
