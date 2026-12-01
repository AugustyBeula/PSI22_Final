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
Partial Class FA_Reports_RP_GSTR2B_Missing_Vouchers
    Inherits System.Web.UI.Page
    Dim modRights As New ModuleRights
    Dim dbac As New DBAccess.DBAccess
    Dim dsUR As New DataSet

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        hidCurDate.Value = Now.Date.ToString("dd-MMM-yyyy")
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
        Me.btnSearch.Attributes.Add("OnClick", "return fnvnovalidate();")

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
            gv_GSTR2B.DataSourceID = ""
            Session("DS_GSTR2B") = Nothing
            'Dim currentMonth As String = DateTime.Now.ToString("MMM")
            'Dim currentMonthID As String = DateTime.Now.ToString("MM")
            'If ddlMonth.Items.FindByText(currentMonth) IsNot Nothing Then
            '    ddlMonth.SelectedItem.Text = currentMonth
            '    If ddlMonth.Items.FindByValue(currentMonthID) IsNot Nothing Then
            '        ddlMonth.SelectedValue = currentMonthID
            '    End If
            '    UpnlMonth.Update()
            'End If
        ElseIf Not Session("DS_GSTR2B") Is Nothing Then
            sb_Load()
        End If
    End Sub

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
        Dim hidQuery As New HiddenField
        Dim strPropSQL As String = ""
        Dim strTable As String = ""

        Dim strTemp_Item As String = ""
        Dim strSQL As String = ""
        Dim dsSD As New DataSet
        Dim DS As New DataSet
        Dim StrParam As String
        Try
            Session("DS_GSTR2B") = Nothing

            Dim strFDate As String = ""
            Dim strTDate As String = ""

            StrParam = ""
            'StrParam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
            'If txtVoucherFrom.Text <> "" Then
            '    StrParam &= dbac.fn_concat("VNoFrom", EnumDbtype.DbTypeInteger, txtVoucherFrom.Text, 1)
            'Else
            '    StrParam &= dbac.fn_concat("VNoFrom", EnumDbtype.DbTypeInteger, "", 1)
            'End If

            'If txtVoucherTo.Text <> "" Then
            '    StrParam &= dbac.fn_concat("VNoTo", EnumDbtype.DbTypeInteger, txtVoucherTo.Text, 1)
            'Else
            '    StrParam &= dbac.fn_concat("VNoTo", EnumDbtype.DbTypeInteger, "", 1)
            'End If

            StrParam = dbac.fn_concat("DateFrom", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDateFrom.Value), 1)
            StrParam &= dbac.fn_concat("DateTo", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDateTo.Value), 0)
            'StrParam &= dbac.fn_concat("InvoiceNum", EnumDbtype.DbTypeVarChar, txtInvNum.Text, 1)
            Dim strYear As String = ""
            'If ddlMonth.SelectedValue <> "-1" Then
            '    If ddlMonth.SelectedValue = 1 Or ddlMonth.SelectedValue = 2 Or ddlMonth.SelectedValue = 3 Then
            '        strYear = Session("FinYear") + 1
            '    Else
            '        strYear = Session("FinYear")
            '    End If
            '    StrParam &= dbac.fn_concat("GSTMonth", EnumDbtype.DbTypeInteger, ddlMonth.SelectedValue + strYear, 1)
            'Else
            '    StrParam &= dbac.fn_concat("GSTMonth", EnumDbtype.DbTypeInteger, "", 1)
            'End If
            'StrParam &= dbac.fn_concat("Comparision", EnumDbtype.DbTypeInteger, ddlComparision.SelectedValue, 0)
            'StrParam &= dbac.fn_concat("Status", EnumDbtype.DbTypeInteger, ddlStatus.SelectedValue, 0)

            strSQL = "USP_50011_S_GSTR2bMissingVouchersReport"

            dbac.fn_ReportDataSet(strSQL, StrParam, DS, "DCR", 500)

            If Not DS Is Nothing Then
                If DS.Tables.Count > 0 Then
                    Session("DS_GSTR2B") = DS
                End If
            End If

            If Not Session("DS_GSTR2B") Is Nothing Then
                sb_LoadReport()
            End If

        Catch ex As Exception
        End Try
    End Sub

    Private Sub sb_LoadReport()
        Try
            If Not Session("DS_GSTR2B") Is Nothing Then
                gv_GSTR2B.DataSource = Session("DS_GSTR2B")
                gv_GSTR2B.DataBind()
            End If
        Catch ex As Exception
        End Try
    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Try
            sb_Load()
            'sb_LoadReport()
            lblErrMsg.Text = ""
            Upnlerrmsg.Update()
            gv_GSTR2B.Enabled = True
            gv_GSTR2B.ClearSort()
            gv_GSTR2B.FilterExpression = ""
            gv_GSTR2B.FilterExpression = String.Empty
            gv_GSTR2B.DetailRows.CollapseAllRows()
            gv_GSTR2B.PageIndex = 0
            For i = 0 To gv_GSTR2B.Columns.Count - 1
                gv_GSTR2B.Columns(i).Visible = True
                gv_GSTR2B.FilterExpression = ""
                gv_GSTR2B.Columns(i).VisibleIndex = i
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

            Session("DS_GSTR2B") = Nothing

            gv_GSTR2B.Enabled = True
            gv_GSTR2B.DataSourceID = ""
            gv_GSTR2B.DataSource = Nothing
            gv_GSTR2B.DataBind()

            gv_GSTR2B.FilterEnabled = False
            gv_GSTR2B.DetailRows.CollapseAllRows()
            gv_GSTR2B.FilterExpression = String.Empty
            gv_GSTR2B.ClearSort()

            gv_GSTR2B.PageIndex = 0

            For i = 0 To gv_GSTR2B.Columns.Count - 1
                gv_GSTR2B.Columns(i).Visible = True
                gv_GSTR2B.Columns(i).VisibleIndex = i
            Next

            gv_GSTR2B.DataSourceID = ""
            gv_GSTR2B.DataSource = Nothing
            gv_GSTR2B.DataBind()
            UpnlgrdMaster.Update()

            sb_Clear()
            lblErrMsg.Text = ""
            Upnlerrmsg.Update()

        Catch ex As Exception

        End Try
    End Sub

    'Private Sub db_loaddropdown()

    '    Try
    '        Dim ds As DataSet
    '        Dim stringparam = ""
    '        stringparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
    '        ds = dbac.fn_sp_DataSet("RP_00033_S_StockPoint", stringparam)
    '        If Not ds Is Nothing Then
    '            dbac.sb_SelectInAssign(cboStockPoint, "Name", "StockPointID", ds.Tables(0))
    '            dbac.sb_SelectInList(cboStockPoint, -1)
    '        End If
    '    Catch ex As Exception
    '        lblErrMsg.Text = ex.Message
    '    End Try
    'End Sub

    Private Sub sb_Clear()
        PnlMaster.Style.Add("display", "table-cell")
        UpnlgrdMaster.Update()
    End Sub

    Protected Sub hidCustCheckChanged_ValueChanged(sender As Object, e As EventArgs) Handles hidCustCheckChanged.ValueChanged
        Session("DS_GSTR2B") = Nothing
        gv_GSTR2B.DataSource = Nothing
        gv_GSTR2B.DataBind()
        UpnlgrdMaster.Update()
        sb_Clear()
    End Sub

    Protected Sub btn_Export_Click(sender As Object, e As EventArgs) Handles btn_Export.Click
        Try

            gvExport_DCPurReturnDev.GridViewID = "gv_GSTR2B"
            gvExport_DCPurReturnDev.FileName = "GSTR2B Missing Vouchers"

            If cboExport.SelectedItem.Value = "1" Then
                gvExport_DCPurReturnDev.Landscape = True
                gvExport_DCPurReturnDev.PageHeader.Right = String.Format("{0}  {1}", DateTime.Now.ToString("dd-MMM-yyyy"), DateTime.Now.ToString(" h:mm tt"))
                gvExport_DCPurReturnDev.PageFooter.Right = "[Page # of Pages #]"
                gvExport_DCPurReturnDev.WritePdfToResponse()
            ElseIf cboExport.SelectedItem.Value = "2" Then
                gvExport_DCPurReturnDev.Landscape = True
                Dim options As New DevExpress.XtraPrinting.XlsxExportOptionsEx
                options.ExportType = DevExpress.Export.ExportType.WYSIWYG
                options.SuppressMaxColumnsWarning = True
                options.TextExportMode = TextExportMode.Text
                options.AllowSortingAndFiltering = DevExpress.Utils.DefaultBoolean.True
                gvExport_DCPurReturnDev.WriteXlsxToResponse(options)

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
            Dim rpStockPoint As String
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

            strReportName = "GSTR2B Missing Vouchers"
            Dim expVno As String
            expVno = ""

            If txtDateFrom.Value <> "" And txtDateTo.Value <> "" Then
                expVno &= " Date From : " + txtDateFrom.Value + " and Date To : " + txtDateTo.Value + ", "
            ElseIf txtDateFrom.Value <> "" Then
                expVno &= " Date From : " + txtDateFrom.Value + ", "
            ElseIf txtDateTo.Value <> "" Then
                expVno &= " Date To : " + txtDateTo.Value + ", "
            End If

            Dim ReportHeader As String
            ReportHeader = "{\rtf1\ansi\ansicpg1252\deff0\deflang1033{\fonttbl{\f0\fnil\fcharset0 Times New Roman;}}\viewkind4\uc1\pard\qc\b\fs28 " & strSubscriber & "\fs32\par\b0\fs22 " & Strheading & "\par\fs10\par\b\fs24 " & strReportName & "\par\b0\fs20\par " & expVno & " \par\par}"
            gvExport_DCPurReturnDev.ReportHeader = ReportHeader

        Catch ex As Exception
        End Try

    End Sub

    Protected Sub gv_GSTR2B_CustomColumnDisplayText(sender As Object, e As ASPxGridViewColumnDisplayTextEventArgs) Handles gv_GSTR2B.CustomColumnDisplayText

        Try
            If e.Column.Caption = "S.No" Then
                e.DisplayText = e.VisibleRowIndex.ToString + 1
            End If

            Dim HiIn As CultureInfo = New CultureInfo("hi-In")

            If e.Value Is DBNull.Value Then
                If e.Column.FieldName = "Amount" Then

                End If
            Else
                If e.Column.FieldName = "Amount" Then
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

#Region "Rights"
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.GSTR2BMissingVouchers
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
                    'Else
                    '    hidrights.Value = dbac.fn_Get2DTString(dsUR.Tables("ModulesUserRights"), dsUR.Tables("ModulesUserRights1"), dsUR.Tables("ModulesUserRights2"), Session("isSupervisor"))
                    '    Dim strRights As String = hidrights.Value
                    '    Dim arRights = strRights.Split("_")
                    '    If arRights(4) = "N" Then
                    '        Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                    '    End If
                End If
            End If


        Catch ex As Exception
            lblErrMsg.Text = ex.Message
            Upnlerrmsg.Update()
        End Try
    End Sub
#End Region

    Protected Sub gv_GSTR2B_CustomGroupDisplayText(sender As Object, e As ASPxGridViewColumnDisplayTextEventArgs) Handles gv_GSTR2B.CustomGroupDisplayText
        If e.Column.FieldName = "Date" Then
            e.DisplayText = Convert.ToDateTime(e.Value).ToString("dd-MMM-yyyy")
        End If
    End Sub

    Protected Sub gv_GSTR2B_HtmlRowPrepared(ByVal sender As Object, ByVal e As ASPxGridViewTableRowEventArgs) Handles gv_GSTR2B.HtmlRowPrepared
        Try

            If e.RowType <> GridViewRowType.Data Then
                Return
            End If

            Dim Numlink As HyperLink = gv_GSTR2B.FindRowCellTemplateControl(e.VisibleIndex, gv_GSTR2B.Columns("InvoiceNumber"), "GSTR2Blink")
            If Not Numlink Is Nothing Then
                If e.GetValue("BackID") = "0" Then
                    Numlink.Enabled = False
                Else
                    Numlink.NavigateUrl = e.GetValue("BackURL") & e.GetValue("BackID")
                    Numlink.ForeColor = System.Drawing.Color.FromArgb(0, 0, 255)
                    Numlink.Font.Bold = True
                End If
            End If

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
            Upnlerrmsg.Update()
        End Try
    End Sub

    Protected Sub gv_GSTR2B_SummaryDisplayText(sender As Object, e As ASPxGridViewSummaryDisplayTextEventArgs) Handles gv_GSTR2B.SummaryDisplayText
        Try

            Dim HiIn As CultureInfo = New CultureInfo("hi-In")

            If e.Value Is DBNull.Value Then

                If e.Item.FieldName = "TaxableValue" Then
                End If
            Else
                If e.Item.FieldName = "TaxableValue" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
                    If e.Value = "0" Then
                        e.Text = "0.00"
                    ElseIf e.Value.ToString.Substring(Pre) = "00" Or Pre = 0 Then
                        e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        If e.Value.ToString.Substring(Pre + 1) = "0" Or e.Value.ToString.Substring(Pre + 1) = "" Then
                            e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                        Else
                            e.Text = String.Format(HiIn, "{0:#,#.##;;""}", Price)
                        End If
                    End If
                End If

            End If

            If e.Value Is DBNull.Value Then

                If e.Item.FieldName = "IGST" Then
                End If
            Else
                If e.Item.FieldName = "IGST" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
                    If e.Value = "0" Then
                        e.Text = "0.00"
                    ElseIf e.Value.ToString.Substring(Pre) = "00" Or Pre = 0 Then
                        e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        If e.Value.ToString.Substring(Pre + 1) = "0" Or e.Value.ToString.Substring(Pre + 1) = "" Then
                            e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                        Else
                            e.Text = String.Format(HiIn, "{0:#,#.##;;""}", Price)
                        End If
                    End If
                End If

            End If

            If e.Value Is DBNull.Value Then

                If e.Item.FieldName = "CGST" Then
                End If
            Else
                If e.Item.FieldName = "CGST" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
                    If e.Value = "0" Then
                        e.Text = "0.00"
                    ElseIf e.Value.ToString.Substring(Pre) = "00" Or Pre = 0 Then
                        e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        If e.Value.ToString.Substring(Pre + 1) = "0" Or e.Value.ToString.Substring(Pre + 1) = "" Then
                            e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                        Else
                            e.Text = String.Format(HiIn, "{0:#,#.##;;""}", Price)
                        End If
                    End If
                End If

            End If

            If e.Value Is DBNull.Value Then

                If e.Item.FieldName = "SGST" Then
                End If
            Else
                If e.Item.FieldName = "SGST" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
                    If e.Value = "0" Then
                        e.Text = "0.00"
                    ElseIf e.Value.ToString.Substring(Pre) = "00" Or Pre = 0 Then
                        e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        If e.Value.ToString.Substring(Pre + 1) = "0" Or e.Value.ToString.Substring(Pre + 1) = "" Then
                            e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                        Else
                            e.Text = String.Format(HiIn, "{0:#,#.##;;""}", Price)
                        End If
                    End If
                End If

            End If

            If e.Value Is DBNull.Value Then

                If e.Item.FieldName = "CESS" Then
                End If
            Else
                If e.Item.FieldName = "CESS" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
                    If e.Value = "0" Then
                        e.Text = "0.00"
                    ElseIf e.Value.ToString.Substring(Pre) = "00" Or Pre = 0 Then
                        e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        If e.Value.ToString.Substring(Pre + 1) = "0" Or e.Value.ToString.Substring(Pre + 1) = "" Then
                            e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                        Else
                            e.Text = String.Format(HiIn, "{0:#,#.##;;""}", Price)
                        End If
                    End If
                End If

            End If

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try

            lblErrMsg.Text = ""
            Upnlerrmsg.Update()
            Dim Selectedrows As New ArrayList

            For inti As Integer = 0 To gv_GSTR2B.VisibleRowCount - 1
                Dim hfSaveFlag As ASPxHiddenField = TryCast(gv_GSTR2B.FindRowCellTemplateControl(inti, gv_GSTR2B.Columns("GSTRRemarks"), "hfSaveFlag"), ASPxHiddenField)

                If hfSaveFlag IsNot Nothing AndAlso hfSaveFlag.Contains("SaveFlag") AndAlso hfSaveFlag("SaveFlag") = "1" Then

                    Selectedrows.Add(inti)

                End If
            Next

            If gv_GSTR2B.VisibleRowCount > 0 Then
                If Selectedrows.Count > 0 Then
                    For i = 0 To Selectedrows.Count - 1
                        Dim hfRemarks As ASPxHiddenField = TryCast(gv_GSTR2B.FindRowCellTemplateControl(Selectedrows(i), gv_GSTR2B.Columns("GSTRRemarks"), "hfRemarks"), ASPxHiddenField)
                        Dim remarks As String = ""
                        If hfRemarks IsNot Nothing AndAlso hfRemarks.Contains("Remarks") Then
                            remarks = hfRemarks("Remarks").ToString()
                        End If
                        SqlDS_MissingVouchers.UpdateParameters("FA_VoucherID").DefaultValue = gv_GSTR2B.GetRowValues(Selectedrows(i), "FA_VoucherID")
                        SqlDS_MissingVouchers.UpdateParameters("GSTRRemarks").DefaultValue = remarks
                        SqlDS_MissingVouchers.Update()
                        SqlDS_MissingVouchers.DataBind()
                    Next
                End If
                UpnlgrdMaster.Update()
                lblErrMsg.Text = "GSTR2B Missing Vouchers Updated successfully"
                Upnlerrmsg.Update()
                sb_Load()
                gv_GSTR2B.Enabled = False
            Else
                lblErrMsg.Text = "Grid should not be empty"
                Upnlerrmsg.Update()
            End If

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
            Upnlerrmsg.Update()
        End Try
    End Sub

End Class
