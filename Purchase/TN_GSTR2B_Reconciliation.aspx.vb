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

Partial Class Purchase_TN_GSTR2B_Reconciliation
    Inherits System.Web.UI.Page
    Dim modRights As New ModuleRights
    Dim dbac As New DBAccess.DBAccess
    Public Shared rows() As Integer = {0}
    Dim dsUR As New DataSet

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        hidCurDate.Value = Now.Date.ToString("dd-MMM-yyyy")
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")

        If Not Page.IsPostBack Then
            'db_loaddropdown()
            sb_ModuleDet()
            sb_Rights()
            If Not Session("FinYear") Is Nothing Then
                hidFinStartDate.Value = Format(DateSerial(Session("FinYear"), 4, 1), "dd-MMM-yyyy")
                hidFinEndDate.Value = Format(DateSerial(Session("FinYear") + 1, 3, 31), "dd-MMM-yyyy")
                hidCurDate.Value = dbac.fn_LocalDt(Session("timeoffset"))
                txtDateFrom.Value = hidFinStartDate.Value
                HidFinYear.Value = Session("FinYear")
                SetDefaultDate()
            End If
        End If
    End Sub

#Region "Rights"
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.GSTR2BReconcilation
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)

        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Dim strparam As String = ""
        modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
        dsUR = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
    End Sub

    Private Sub sb_Rights()
        Try

            If (dsUR.Tables("ModulesUserRights").Rows.Count > 0) Then
                dbac.ModuleName = dsUR.Tables("ModulesUserRights").Rows(0)("Name")
                Me.Title = dsUR.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If
            If (Session("isSupervisor") = False) Then
                If (dsUR.Tables("ModulesUserRights1").Rows.Count = 0 And dsUR.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                End If
            End If

            'Dim HidRights As HiddenField = CType(AMDVC.FindControl("hid_Rights"), HiddenField)
            'HidRights.Value = dbac.fn_Get2DTString(dsUR.Tables("ModulesUserRights"), dsUR.Tables("ModulesUserRights1"), dsUR.Tables("ModulesUserRights2"), Session("isSupervisor"))

            ''If (HidRights.Value.Trim = "") Then
            'If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
            '    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            'End If

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
#End Region

    Private Sub SetDefaultDate()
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

    Private Sub sb_Load()
        Try
            Session("DS_GSTR2BRecon") = Nothing

            SqlDS_GSTR2B.SelectParameters("DateFrom").DefaultValue = IIf(txtDateFrom.Value = "", "", txtDateFrom.Value)
            SqlDS_GSTR2B.SelectParameters("DateTo").DefaultValue = IIf(txtDateTo.Value = "", "", txtDateTo.Value)
            SqlDS_GSTR2B.SelectParameters("Comparision").DefaultValue = IIf(ddlComparision.SelectedValue = "", 0, ddlComparision.SelectedValue)

            gv_GSTR2B.DataSourceID = "SqlDS_GSTR2B"

        Catch ex As Exception
        End Try
    End Sub

    'Protected Sub gv_GSTR2B_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hid_Reconciled.ValueChanged
    '    Try
    '        Dim ds As DataSet = CType(Session("DS_GSTR2B"), DataSet)
    '        'Dim dt As DataTable = ds.Tables("Voucher")
    '        Dim visibleIndex As Integer
    '        Dim GSTR2BDetID As Integer
    '        visibleIndex = gv_GSTR2B.FocusedRowIndex
    '        GSTR2BDetID = gv_GSTR2B.GetRowValues(gv_GSTR2B.FocusedRowIndex, "GSTR2BDetID")
    '        Session("GSTR2BDetID") = GSTR2BDetID

    '        For i = 0 To ds.Tables("GSTR2B").Rows.Count - 1
    '            If GSTR2BDetID = ds.Tables("GSTR2B").Rows(i)("GSTR2BDetID") Then
    '                ds.Tables("GSTR2B").Rows(i)("Reconsiled") = 1
    '                ds.Tables("GSTR2B").Rows(i)("ICURRENT_AMD") = "U"
    '                ds.AcceptChanges()
    '                gv_GSTR2B.DataSource = ds.Tables("GSTR2B")
    '                gv_GSTR2B.DataBind()
    '                Session("DS_GSTR2B") = ds
    '                UpnlgrdMaster.Update()
    '                hidSelectCount.Value = 1
    '                upnlhidSelCnt.Update()
    '            End If
    '        Next

    '    Catch ex As Exception
    '        lblErrMsg.Text = ex.Message
    '    End Try
    'End Sub

    Protected Sub chkreconcile_Init(ByVal sender As Object, ByVal e As EventArgs)

        Try
            Dim chkreconcile As ASPxCheckBox = CType(sender, ASPxCheckBox)
            Dim container = CType(chkreconcile.NamingContainer, GridViewDataItemTemplateContainer)

            Dim index = container.VisibleIndex

            chkreconcile.ID = "chkreconcile" & index
            chkreconcile.ClientInstanceName = "chkreconcile" & index

            'Dim reconcile As String = DataBinder.Eval(container.DataItem, "Reconsiled")

            'If reconcile = "1" Then
            '    chkreconcile.Checked = True
            'Else
            '    chkreconcile.Checked = False
            'End If
            chkreconcile.ClientSideEvents.CheckedChanged = "function(s,e){Onreconcilecheckedchanged(s,e," & index & ") }"

        Catch ex As Exception

        End Try

    End Sub

    Protected Sub txtReconsiled_Init(ByVal sender As Object, ByVal e As EventArgs)

        Try
            Dim txtReconFlag As ASPxTextBox = CType(sender, ASPxTextBox)
            Dim container = CType(txtReconFlag.NamingContainer, GridViewDataItemTemplateContainer)

            Dim index = container.VisibleIndex

            txtReconFlag.ID = "txtReconFlag" & index
            txtReconFlag.ClientInstanceName = "txtReconFlag" & index

        Catch ex As Exception

        End Try

    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Try
            lblmsg.Text = ""
            UpnlMsg.Update()
            sb_Load()
            'sb_LoadReport()
            gv_GSTR2B.ClearSort()
            gv_GSTR2B.FilterExpression = ""
            gv_GSTR2B.FilterExpression = String.Empty
            gv_GSTR2B.DetailRows.CollapseAllRows()
            gv_GSTR2B.PageIndex = 0
            For i = 0 To gv_GSTR2B.Columns.Count - 1
                If gv_GSTR2B.Columns(i).Visible = True Then
                    gv_GSTR2B.Columns(i).VisibleIndex = i
                End If
            Next
            UpnlgrdMaster.Update()
        Catch ex As Exception
        End Try


        'Dim sortOrder As String = cboOrderBy.SelectedItem.Value.ToString()


        'If sortOrder = "1" And cboOrder.SelectedValue = "1" Then
        '    gv_GSTR2B.SortBy(gv_GSTR2B.Columns("No"), DevExpress.Data.ColumnSortOrder.Ascending)
        '    gv_GSTR2B.DataBind()
        'ElseIf sortOrder = "2" And cboOrder.SelectedValue = "1" Then
        '    gv_GSTR2B.SortBy(gv_GSTR2B.Columns("Date"), DevExpress.Data.ColumnSortOrder.Ascending)
        '    gv_GSTR2B.DataBind()
        'ElseIf sortOrder = "3" And cboOrder.SelectedValue = "1" Then
        '    gv_GSTR2B.SortBy(gv_GSTR2B.Columns("Supplier"), DevExpress.Data.ColumnSortOrder.Ascending)
        '    gv_GSTR2B.DataBind()
        'ElseIf sortOrder = "1" And cboOrder.SelectedValue = "-1" Then
        '    gv_GSTR2B.SortBy(gv_GSTR2B.Columns("No"), DevExpress.Data.ColumnSortOrder.Descending)
        '    gv_GSTR2B.DataBind()
        'ElseIf sortOrder = "2" And cboOrder.SelectedValue = "-1" Then
        '    gv_GSTR2B.SortBy(gv_GSTR2B.Columns("Date"), DevExpress.Data.ColumnSortOrder.Descending)
        '    gv_GSTR2B.DataBind()
        'ElseIf sortOrder = "3" And cboOrder.SelectedValue = "-1" Then
        '    gv_GSTR2B.SortBy(gv_GSTR2B.Columns("Supplier"), DevExpress.Data.ColumnSortOrder.Descending)
        '    gv_GSTR2B.DataBind()
        'Else
        '    gv_GSTR2B.ClearSort()
        'End If


        For Each column As GridViewColumn In gv_GSTR2B.Columns
            Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
            If col IsNot Nothing Then
                For inti As Integer = 0 To gv_GSTR2B.VisibleRowCount - 1
                    Dim value As Object = gv_GSTR2B.GetRowValues(inti, col.FieldName)
                    If value IsNot Nothing Then
                        If Not TypeOf value Is DBNull Then
                            If TypeOf value Is String Then
                                col.Settings.AutoFilterCondition = AutoFilterCondition.Contains
                                Exit For
                            Else
                                Exit For
                            End If
                        End If
                    Else
                        Exit For
                    End If
                Next
            End If
        Next

    End Sub

    Protected Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        Try

            'txtDateFrom.Value = hidFinStartDate.Value
            'txtDateTo.Value = hidDefaultEndDate.Value
            'cboExport.SelectedItem.Value = 1

            gv_GSTR2B.DataSourceID = ""
            gv_GSTR2B.DataSource = Nothing
            gv_GSTR2B.DataBind()

            gv_GSTR2B.FilterEnabled = False
            gv_GSTR2B.DetailRows.CollapseAllRows()
            gv_GSTR2B.FilterExpression = String.Empty
            gv_GSTR2B.ClearSort()

            gv_GSTR2B.PageIndex = 0

            For i = 0 To gv_GSTR2B.Columns.Count - 1
                If gv_GSTR2B.Columns(i).Visible = True Then
                    gv_GSTR2B.Columns(i).VisibleIndex = i
                End If
            Next

            gv_GSTR2B.DataSourceID = ""
            gv_GSTR2B.DataSource = Nothing
            gv_GSTR2B.DataBind()
            UpnlgrdMaster.Update()
            lblmsg.Text = ""
            UpnlMsg.Update()
            sb_Clear()

        Catch ex As Exception

        End Try
    End Sub
    Private Sub sb_Clear()
        PnlMaster.Style.Add("display", "table-cell")
        UpnlgrdMaster.Update()
    End Sub

    'Protected Sub btn_Export_Click(sender As Object, e As EventArgs) Handles btn_Export.Click
    '    Try

    '        gvExport_DCPurReturnDev.GridViewID = "gv_GSTR2B"
    '        gvExport_DCPurReturnDev.FileName = "GSTR2B Register Report"

    '        If cboExport.SelectedItem.Value = "1" Then
    '            gvExport_DCPurReturnDev.Landscape = True
    '            gvExport_DCPurReturnDev.PageHeader.Right = String.Format("{0}  {1}", DateTime.Now.ToString("dd-MMM-yyyy"), DateTime.Now.ToString(" h:mm tt"))
    '            gvExport_DCPurReturnDev.PageFooter.Right = "[Page # of Pages #]"
    '            gvExport_DCPurReturnDev.WritePdfToResponse()
    '        ElseIf cboExport.SelectedItem.Value = "2" Then
    '            gvExport_DCPurReturnDev.Landscape = True
    '            Dim options As New DevExpress.XtraPrinting.XlsxExportOptionsEx
    '            options.ExportType = DevExpress.Export.ExportType.WYSIWYG
    '            options.SuppressMaxColumnsWarning = True
    '            options.TextExportMode = TextExportMode.Text
    '            options.AllowSortingAndFiltering = DevExpress.Utils.DefaultBoolean.True
    '            gvExport_DCPurReturnDev.WriteXlsxToResponse(options)

    '        End If

    '    Catch ex As Exception

    '    End Try
    'End Sub

    'Protected Sub btn_Export_Load(sender As Object, e As EventArgs) Handles btn_Export.Load


    '    Try

    '        Dim dsPrincipalAddr As New DataSet
    '        Dim Address As String = ""
    '        Dim PrincipalAddress As String = ""
    '        Dim Strheading As String = ""
    '        Dim str As String = ""
    '        Dim strName As String = ""
    '        Dim strReportName As String = ""
    '        Dim strSubscriber As String = ""
    '        Dim strparam As String = ""
    '        Dim rpStockPoint As String
    '        strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchId"), 0)

    '        dsPrincipalAddr = dbac.fn_sp_DataSet("USP_S_10067_S_CompanyaddressExport", strparam)

    '        If dsPrincipalAddr.Tables(0).Rows().Count > 0 Then
    '            If dsPrincipalAddr.Tables(0).Rows(0)("ComanyName") <> "" Then
    '                strSubscriber &= dsPrincipalAddr.Tables(0).Rows(0)("ComanyName")
    '            End If
    '            If dsPrincipalAddr.Tables(0).Rows(0)("Address1") <> "" And dsPrincipalAddr.Tables(0).Rows(0)("Address2") <> "" Then
    '                Strheading = dsPrincipalAddr.Tables(0).Rows(0)("Address1") & "," & dsPrincipalAddr.Tables(0).Rows(0)("Address2")
    '            ElseIf dsPrincipalAddr.Tables(0).Rows(0)("Address1") = "" And dsPrincipalAddr.Tables(0).Rows(0)("Address2") <> "" Then
    '                Strheading = dsPrincipalAddr.Tables(0).Rows(0)("Address2")
    '            ElseIf dsPrincipalAddr.Tables(0).Rows(0)("Address1") <> "" And dsPrincipalAddr.Tables(0).Rows(0)("Address2") = "" Then
    '                Strheading = dsPrincipalAddr.Tables(0).Rows(0)("Address1")
    '            End If
    '            If dsPrincipalAddr.Tables(0).Rows(0)("City") <> "" And dsPrincipalAddr.Tables(0).Rows(0)("Pincode") <> "" Then
    '                Strheading &= "\par " & dsPrincipalAddr.Tables(0).Rows(0)("City") & "-" & dsPrincipalAddr.Tables(0).Rows(0)("Pincode")
    '            ElseIf dsPrincipalAddr.Tables(0).Rows(0)("City") = "" And dsPrincipalAddr.Tables(0).Rows(0)("Pincode") <> "" Then
    '                Strheading &= "\par " & dsPrincipalAddr.Tables(0).Rows(0)("Pincode")
    '            ElseIf dsPrincipalAddr.Tables(0).Rows(0)("City") <> "" And dsPrincipalAddr.Tables(0).Rows(0)("Pincode") = "" Then
    '                Strheading &= "\par " & dsPrincipalAddr.Tables(0).Rows(0)("City")
    '            End If
    '        End If

    '        strReportName = "GSTR2B Reconciliation"
    '        Dim expVno As String
    '        expVno = ""

    '        If txtDateFrom.Value <> "" And txtDateTo.Value <> "" Then
    '            expVno &= " Date From : " + txtDateFrom.Value + " and Date To : " + txtDateTo.Value + ", "
    '        ElseIf txtDateFrom.Value <> "" Then
    '            expVno &= " Date From : " + txtDateFrom.Value + ", "
    '        ElseIf txtDateTo.Value <> "" Then
    '            expVno &= " Date To : " + txtDateTo.Value + ", "
    '        End If

    '        'If txtInvNum.Text <> "" Then
    '        '    expVno &= " Invoice Number/Bill Ref : " + txtInvNum.Text + ", "
    '        'End If

    '        Dim ReportHeader As String
    '        ReportHeader = "{\rtf1\ansi\ansicpg1252\deff0\deflang1033{\fonttbl{\f0\fnil\fcharset0 Times New Roman;}}\viewkind4\uc1\pard\qc\b\fs28 " & strSubscriber & "\fs32\par\b0\fs22 " & Strheading & "\par\fs10\par\b\fs24 " & strReportName & "\par\b0\fs20\par " & expVno & " \par\par}"
    '        gvExport_DCPurReturnDev.ReportHeader = ReportHeader

    '    Catch ex As Exception
    '    End Try


    'End Sub

    Protected Sub gv_GSTR2B_CustomColumnDisplayText(sender As Object, e As ASPxGridViewColumnDisplayTextEventArgs) Handles gv_GSTR2B.CustomColumnDisplayText
        Try
            Dim HiIn As CultureInfo = New CultureInfo("hi-In")
            If e.Column.Caption = "S.No" Then
                e.DisplayText = e.VisibleRowIndex.ToString + 1
            End If

            If e.Value Is DBNull.Value Then

                If e.Column.FieldName = "InvoiceValue" Then
                End If
            Else
                If e.Column.FieldName = "InvoiceValue" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
                    If e.Value = "0" Then
                        e.DisplayText = "0.00"
                    ElseIf e.Value.ToString.Substring(Pre) = "00" Or Pre = 0 Then
                        e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        If e.Value.ToString.Substring(Pre + 1) = "0" Or e.Value.ToString.Substring(Pre + 1) = "" Then
                            e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                        Else
                            e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", Price)
                        End If
                    End If
                End If

            End If

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub gv_GSTR2B_HtmlRowPrepared(sender As Object, e As ASPxGridViewTableRowEventArgs) Handles gv_GSTR2B.HtmlRowPrepared
        Try

            If e.RowType <> GridViewRowType.Data Then
                Return
            End If

            Dim colorflag As Integer
            If e.GetValue("ColorFlag") Then
                colorflag = e.GetValue("ColorFlag")
            End If

            Dim Numlink As HyperLink = gv_GSTR2B.FindRowCellTemplateControl(e.VisibleIndex, gv_GSTR2B.Columns("InvoiceNumber"), "GSTR2Blink")
            If Not Numlink Is Nothing Then
                If e.GetValue("BackID") = "0" Then
                    Numlink.Enabled = False
                    If colorflag = "2" Then
                        Numlink.ForeColor = System.Drawing.Color.FromArgb(0, 112, 192)
                    ElseIf colorflag = "3" Then
                        Numlink.ForeColor = System.Drawing.Color.FromArgb(198, 89, 17)
                    End If
                Else
                    Numlink.NavigateUrl = e.GetValue("BackURL") & e.GetValue("BackID")
                    Numlink.ForeColor = System.Drawing.Color.FromArgb(0, 0, 255)
                    Numlink.Font.Bold = True
                End If
            End If

            If colorflag = "2" Then
                e.Row.BackColor = System.Drawing.Color.FromArgb(219, 229, 241)
                e.Row.ForeColor = System.Drawing.Color.FromArgb(0, 112, 192)
            ElseIf colorflag = "3" Then
                e.Row.BackColor = System.Drawing.Color.FromArgb(255, 229, 180)
                e.Row.ForeColor = System.Drawing.Color.FromArgb(198, 89, 17)
            End If

        Catch ex As Exception

        End Try
    End Sub

    'Protected Sub ddlMonth_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlMonth.SelectedIndexChanged

    '    gv_GSTR2B.FilterExpression = ""
    '    gv_GSTR2B.FilterEnabled = False
    '    gv_GSTR2B.ClearSort()
    '    gv_GSTR2B.PageIndex = 0
    '    For i = 0 To gv_GSTR2B.Columns.Count - 1
    '        If gv_GSTR2B.Columns(i).Visible = True Then
    '            gv_GSTR2B.Columns(i).VisibleIndex = i
    '        End If
    '    Next
    '    gv_GSTR2B.FilterEnabled = False

    '    sb_Load()
    '    sb_LoadReport()

    '    For Each column As GridViewColumn In gv_GSTR2B.Columns
    '        Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
    '        If col IsNot Nothing Then
    '            For inti As Integer = 0 To gv_GSTR2B.VisibleRowCount - 1
    '                Dim value As Object = gv_GSTR2B.GetRowValues(inti, col.FieldName)
    '                If value IsNot Nothing Then
    '                    If Not TypeOf value Is DBNull Then
    '                        If TypeOf value Is String Then
    '                            col.Settings.AutoFilterCondition = AutoFilterCondition.Contains
    '                            Exit For
    '                        Else
    '                            Exit For
    '                        End If
    '                    End If
    '                Else
    '                    Exit For
    '                End If
    '            Next
    '        End If
    '    Next

    'End Sub

    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try

            lblmsg.Text = ""
            UpnlMsg.Update()
            Dim i As Integer
            Dim STRDATA As String = ""
            Dim strparam As String = ""
            Dim RID As Integer

            Dim Selectedrows As New ArrayList

            For inti As Integer = 0 To gv_GSTR2B.VisibleRowCount - 1
                Dim txtReconFlag As ASPxTextBox = TryCast(gv_GSTR2B.FindRowCellTemplateControl(inti, gv_GSTR2B.Columns("ReconFlag"), "txtReconFlag" & inti), ASPxTextBox)
                If txtReconFlag.Text = 1 Then
                    Selectedrows.Add(inti)
                End If
            Next

            If gv_GSTR2B.VisibleRowCount > 0 Then
                If Selectedrows.Count > 0 Then

                    For i = 0 To Selectedrows.Count - 1
                        'STRDATA = dbac.fn_concat("GSTR2BDetID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, gv_GSTR2B.GetRowValues(Selectedrows(i), "GSTR2BDetID"), 1)
                        'STRDATA &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, gv_GSTR2B.GetRowValues(Selectedrows(i), "FA_VoucherID"), 1)
                        'STRDATA &= dbac.fn_concat("Reconsiled", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 0)
                        'RID = dbac.fn_sp_ExecuteScalar("USP_50011_U_GSTR2BReconsied", STRDATA)

                        SqlDS_GSTR2B.UpdateParameters("GSTR2BDetID").DefaultValue = gv_GSTR2B.GetRowValues(Selectedrows(i), "GSTR2BDetID")
                        SqlDS_GSTR2B.UpdateParameters("VoucherID").DefaultValue = gv_GSTR2B.GetRowValues(Selectedrows(i), "FA_VoucherID")
                        SqlDS_GSTR2B.UpdateParameters("Reconsiled").DefaultValue = 1

                        SqlDS_GSTR2B.Update()
                        SqlDS_GSTR2B.DataBind()
                    Next

                    UpnlgrdMaster.Update()
                    Array.Clear(rows, 0, rows.Length)
                    lblmsg.Visible = True
                    lblmsg.Text = "GSTR2B Reconciliation Updated Successfully"
                    UpnlMsg.Update()

                    Session("reset") = "Updated"
                Else
                    UpnlgrdMaster.Update()
                    lblmsg.Visible = True
                    lblmsg.Text = "Atleast One Row Should Be Reconciled"
                    UpnlMsg.Update()
                    sb_Load()
                    Session("reset") = "Updated"
                End If
            Else
                lblmsg.Visible = True
                lblmsg.Text = "Grid Should not be empty"
                UpnlMsg.Update()
                'lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.AuditingFacility, "", "", 1, "Grid Should not be empty")
            End If

        Catch ex As Exception
            lblmsg.Text = ex.Message
            UpnlMsg.Update()
        End Try
    End Sub

    'Protected Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
    '    Try

    '        'txtDateFrom.Value = hidFinStartDate.Value
    '        'txtDateTo.Value = hidDefaultEndDate.Value
    '        'cboExport.SelectedItem.Value = 1

    '        gv_GSTR2B.DataSourceID = ""
    '        gv_GSTR2B.DataSource = Nothing
    '        gv_GSTR2B.DataBind()

    '        gv_GSTR2B.FilterEnabled = False
    '        gv_GSTR2B.DetailRows.CollapseAllRows()
    '        gv_GSTR2B.FilterExpression = String.Empty
    '        gv_GSTR2B.ClearSort()

    '        gv_GSTR2B.PageIndex = 0

    '        For i = 0 To gv_GSTR2B.Columns.Count - 1
    '            If gv_GSTR2B.Columns(i).Visible = True Then
    '                gv_GSTR2B.Columns(i).VisibleIndex = i
    '            End If
    '        Next

    '        gv_GSTR2B.DataSourceID = ""
    '        gv_GSTR2B.DataSource = Nothing
    '        gv_GSTR2B.DataBind()
    '        UpnlgrdMaster.Update()
    '        lblmsg.Text = ""
    '        UpnlMsg.Update()
    '        sb_Clear()

    '    Catch ex As Exception

    '    End Try
    'End Sub
End Class
