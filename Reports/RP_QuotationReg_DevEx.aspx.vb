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
Imports DevExpress.XtraGrid.Views.Grid

Partial Class Reports_RP_QuotationReg_DevEx
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim ArSQL As ArrayList = New ArrayList()
    Dim ArParam As ArrayList = New ArrayList()
    Dim ArTblNm As ArrayList = New ArrayList()
    Dim dsRights As New DataSet
    Dim ClearValue = 0

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try

            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            usrctrlCustomer.UsrCtrlText = hidcustomer.Value
            usrctrlCustomer.UsrCtrlValue = hidcustomerid.Value
            If Not Page.IsPostBack Then
                sb_ModuleDet()
                modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
                dsRights = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
                sb_Rights()
                If Not Session("FinYear") Is Nothing Then
                    hidFinStartDate.Value = Format(DateSerial(Session("FinYear"), 4, 1), "dd-MMM-yyyy")
                    hidFinEndDate.Value = Format(DateSerial(Session("FinYear") + 1, 3, 31), "dd-MMM-yyyy")
                    hidCurrDt.Value = dbac.fn_LocalDt(Session("timeoffset"))
                    txtDateFrom.Value = hidFinStartDate.Value
                    SetDefaultDate()
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Sub sb_ModuleDet()
        Try
            dbac.ModuleId = ModuleRights.ModuleEnumtype.QuotationReport
            Dim strpath As String = Request.CurrentExecutionFilePath.ToString
            dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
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
            End If
            'Dim strRights As String = dbac.fn_Get2DTString(dsRights.Tables("ModulesUserRights"), dsRights.Tables("ModulesUserRights1"), dsRights.Tables("ModulesUserRights2"), Session("isSupervisor"))
            'Dim arRights = strRights.Split("_")
            'If arRights(4) = "N" Then
            '    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            'End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Public Sub SetDefaultDate()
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


    Protected Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        gv_Quotation.GetSelectedFieldValues()
        ClearValue = 1

        gv_Quotation.FilterEnabled = False
        gv_Quotation.DetailRows.CollapseAllRows()
        gv_Quotation.FilterExpression = String.Empty
        gv_Quotation.ClearSort()
        gv_Quotation.CollapseAll()

      
        gv_Quotation.PageIndex = 0

        sb_Load()
        sb_clear()
    End Sub


    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Try

            gv_Quotation.DetailRows.CollapseAllRows()
            gv_Quotation.FilterEnabled = False
            gv_Quotation.FilterExpression = ""
            gv_Quotation.PageIndex = 0
            sb_Load()
            gv_Quotation.DataBind()
            usrctrlCustomer.UsrCtrlText = hidcustomer.Value
            usrctrlCustomer.UsrCtrlValue = hidcustomerid.Value
            usrctrlCustomer.UsrCtrl_AcceptChanges()

            For Each column As GridViewColumn In gv_Quotation.Columns
                Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                If col IsNot Nothing Then
                    For inti As Integer = 0 To gv_Quotation.VisibleRowCount - 1
                        Dim value As Object = gv_Quotation.GetRowValues(inti, col.FieldName)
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

        Catch ex As Exception

        End Try

    End Sub


    Protected Sub btn_export_Click(sender As Object, e As EventArgs) Handles btn_export.Click
        Try

            gvExp_Quotation.GridViewID = "gv_Quotation"
            gvExp_Quotation.FileName = "Quotation Register New"

            If cboEMode.SelectedValue = 0 Then
                gv_Quotation.SettingsDetail.ExportMode = DevExpress.Web.GridViewDetailExportMode.None
            ElseIf cboEMode.SelectedValue = 1 Then
                gv_Quotation.SettingsDetail.ExportMode = DevExpress.Web.GridViewDetailExportMode.All
            End If

            If cboExport.SelectedItem.Value = "1" Then
                gvExp_Quotation.Landscape = True
                gvExp_Quotation.Styles.Cell.Font.Bold = True
                gvExp_Quotation.WritePdfToResponse()
            ElseIf cboExport.SelectedItem.Value = "2" Then
                gvExp_Quotation.Landscape = True
                Dim options As New DevExpress.XtraPrinting.XlsxExportOptionsEx
                options.ExportType = DevExpress.Export.ExportType.WYSIWYG
                options.SuppressMaxColumnsWarning = True
                options.TextExportMode = TextExportMode.Text
                gvExp_Quotation.WriteXlsxToResponse(options)
            End If
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub sb_clear()
        Try
            txtDateFrom.Value = hidFinStartDate.Value
            txtDateTo.Value = hidDefaultEndDate.Value
            gv_Quotation.DetailRows.CollapseAllRows()
            gv_Quotation.FilterEnabled = False
            gv_Quotation.FilterExpression = ""
            cboEMode.SelectedValue = 0
            cboExport.SelectedValue = -1
            usrctrlCustomer.UsrCtrlText = ""
            usrctrlCustomer.UsrCtrlValue = ""
            usrctrlCustomer.UsrCtrl_AcceptChanges()
            hidcustomerid.Value = ""
            hidcustomer.Value = ""

            For i = 0 To gv_Quotation.Columns.Count - 1
                gv_Quotation.Columns(i).Visible = True
            Next
            For i = 0 To gv_Quotation.Columns.Count - 1
                gv_Quotation.Columns(i).Visible = True
                gv_Quotation.Columns(i).VisibleIndex = i
            Next

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub sb_QuotationItem(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim QuotationId As Integer
        Try
            Dim gvwQuotationMaster As DevExpress.Web.ASPxGridView
            gvwQuotationMaster = CType(sender, DevExpress.Web.ASPxGridView)
            QuotationId = gvwQuotationMaster.GetMasterRowKeyValue
            SqlDS_QuotationItem.SelectParameters("QuotationID").DefaultValue = QuotationId
        Catch ex As Exception

        End Try
    End Sub
    Protected Sub sb_QuotationOtherCharge(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim QuotationMasId As Integer
        Try
            Dim gvwQuotationMaster As DevExpress.Web.ASPxGridView
            gvwQuotationMaster = CType(sender, DevExpress.Web.ASPxGridView)
            QuotationMasId = gvwQuotationMaster.GetMasterRowKeyValue
            SqlDS_QuotationOC.SelectParameters("QuotationID").DefaultValue = QuotationMasId
        Catch ex As Exception

        End Try
    End Sub
    Protected Sub sb_QuotationTax(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim QuotationMasId As Integer
        Try
            Dim gv_QuotationTax As DevExpress.Web.ASPxGridView
            gv_QuotationTax = CType(sender, DevExpress.Web.ASPxGridView)
            QuotationMasId = gv_QuotationTax.GetMasterRowKeyValue
            SqlDS_QuotationTax.SelectParameters("QuotationID").DefaultValue = QuotationMasId
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub sb_Load()
        SqlDS_Quotation.SelectParameters("FromDate").DefaultValue = IIf(txtDateFrom.Value = "", "", txtDateFrom.Value)
        SqlDS_Quotation.SelectParameters("ToDate").DefaultValue = IIf(txtDateTo.Value = "", "", txtDateTo.Value)
        If ClearValue = 1 Then
            SqlDS_Quotation.SelectParameters("CustomerId").DefaultValue = 0
        Else
            SqlDS_Quotation.SelectParameters("CustomerId").DefaultValue = hidcustomerid.Value
        End If

        SqlDS_Quotation.SelectParameters("BranchId").DefaultValue = HttpContext.Current.Session("BranchId")
    End Sub

    Protected Sub gv_Quotation_CustomColumnDisplayText(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewColumnDisplayTextEventArgs) Handles gv_Quotation.CustomColumnDisplayText

        Try

            If e.Column.Caption = "S.No" Then
                e.DisplayText = e.VisibleRowIndex.ToString + 1
            End If

            Dim HiIn As CultureInfo = New CultureInfo("HI-In")
            If e.Column.FieldName = "TotalAmount" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"

                Else
                    If e.Column.FieldName = "TotalAmount" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                End If
                            End If
                        End If
                    End If
                End If
            End If

            If e.Column.FieldName = "TotalTaxAmount" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"

                Else
                    If e.Column.FieldName = "TotalTaxAmount" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                End If
                            End If
                        End If
                    End If
                End If
            End If

            If e.Column.FieldName = "TotalOtherAmount" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"

                Else
                    If e.Column.FieldName = "TotalOtherAmount" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                End If
                            End If
                        End If
                    End If
                End If
            End If

            If e.Column.FieldName = "GrandTotalAmount" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"

                Else
                    If e.Column.FieldName = "GrandTotalAmount" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                End If
                            End If
                        End If
                    End If
                End If
            End If

        Catch ex As Exception
        End Try
    End Sub
    Protected Sub gv_Quotation_CustomColumnDisplayTextDetailedItem(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewColumnDisplayTextEventArgs) Handles gv_Quotation.CustomColumnDisplayText
        Try
            Dim HiIn As CultureInfo = New CultureInfo("HI-In")
            If e.Column.FieldName = "Rate" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"

                Else
                    If e.Column.FieldName = "Rate" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                End If
                            End If
                        End If
                    End If
                End If
            End If
            If e.Column.FieldName = "Amount" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"

                Else
                    If e.Column.FieldName = "Amount" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                End If
                            End If
                        End If
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub gv_Quotation_CustomColumnDisplayTextOther(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewColumnDisplayTextEventArgs) Handles gv_Quotation.CustomColumnDisplayText
        Try
            Dim HiIn As CultureInfo = New CultureInfo("HI-In")
            If e.Column.FieldName = "OtherAmount" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"

                Else
                    If e.Column.FieldName = "OtherAmount" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                End If
                            End If
                        End If
                    End If
                End If
            End If

            If e.Column.FieldName = "TaxAmount" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"

                Else
                    If e.Column.FieldName = "TaxAmount" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                End If
                            End If
                        End If
                    End If
                End If
            End If

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub gv_Quotation_CustomColumnDisplayTextTax(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewColumnDisplayTextEventArgs) Handles gv_Quotation.CustomColumnDisplayText
        Try
            Dim HiIn As CultureInfo = New CultureInfo("HI-In")
            If e.Column.FieldName = "Ass.Value" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"

                Else
                    If e.Column.FieldName = "Ass.Value" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                End If
                            End If
                        End If
                    End If
                End If
            End If

            If e.Column.FieldName = "Amount" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"

                Else
                    If e.Column.FieldName = "Amount" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                End If
                            End If
                        End If
                    End If
                End If
            End If

        Catch ex As Exception

        End Try
    End Sub
    'Public Sub ungroup()
    '    gv_Quotation.UnGroup()
    'End Sub

    
    Protected Sub gv_Quotation_CustomGroupDisplayText(sender As Object, e As ASPxGridViewColumnDisplayTextEventArgs) Handles gv_Quotation.CustomGroupDisplayText
        If e.Column.FieldName = "Date" Then
            e.DisplayText = Convert.ToDateTime(e.Value).ToString("dd-MMM-yyyy")
        End If
    End Sub

    Protected Sub gv_Quotation_SummaryDisplayText(sender As Object, e As ASPxGridViewSummaryDisplayTextEventArgs) Handles gv_Quotation.SummaryDisplayText
        If e.Item.FieldName = "TotalAmount" Then

            Dim price As Decimal = Convert.ToDecimal(e.Value)
            Dim HiIn As CultureInfo = New CultureInfo("hi-IN")

            Dim Pre As Int16 = price.ToString().IndexOf(".") + 1
            If price = 0 Then
                e.Text = "0.00"
            Else
                If price.ToString().Substring(Pre) = "0000" Or Pre = 0 Then
                    e.Text = String.Format(HiIn, "{0:#,#.00;;""}", price)
                Else
                    If price.ToString().Substring(Pre + 1) = "0" Or price.ToString().Substring(Pre + 1) = "" Then
                        e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                    Else
                        e.Text = String.Format(HiIn, "{0:#,#.##;;""}", price)
                    End If
                End If
            End If
        End If
        If e.Item.FieldName = "TotalTaxAmount" Then
            Dim price As Decimal = Convert.ToDecimal(e.Value)
            Dim HiIn As CultureInfo = New CultureInfo("hi-IN")

            Dim Pre As Int16 = price.ToString().IndexOf(".") + 1
            If price = 0 Then
                e.Text = "0.00"
            Else
                If price.ToString().Substring(Pre) = "0000" Or Pre = 0 Then
                    e.Text = String.Format(HiIn, "{0:#,#.00;;""}", price)
                Else
                    If price.ToString().Substring(Pre + 1) = "0" Or price.ToString().Substring(Pre + 1) = "" Then
                        e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                    Else
                        e.Text = String.Format(HiIn, "{0:#,#.##;;""}", price)
                    End If
                End If
            End If
        End If
        If e.Item.FieldName = "TotalOtherAmount" Then

            Dim price As Decimal = Convert.ToDecimal(e.Value)
            Dim HiIn As CultureInfo = New CultureInfo("hi-IN")

            Dim Pre As Int16 = price.ToString().IndexOf(".") + 1
            If price = 0 Then
                e.Text = "0.00"
            Else
                If price.ToString().Substring(Pre) = "0000" Or Pre = 0 Then
                    e.Text = String.Format(HiIn, "{0:#,#.00;;""}", price)
                Else
                    If price.ToString().Substring(Pre + 1) = "0" Or price.ToString().Substring(Pre + 1) = "" Then
                        e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                    Else
                        e.Text = String.Format(HiIn, "{0:#,#.##;;""}", price)
                    End If
                End If
            End If
        End If
        If e.Item.FieldName = "GrandTotalAmount" Then

            Dim price As Decimal = Convert.ToDecimal(e.Value)
            Dim HiIn As CultureInfo = New CultureInfo("hi-IN")

            Dim Pre As Int16 = price.ToString().IndexOf(".") + 1
            If price = 0 Then
                e.Text = "0.00"
            Else
                If price.ToString().Substring(Pre) = "0000" Or Pre = 0 Then
                    e.Text = String.Format(HiIn, "{0:#,#.00;;""}", price)
                Else
                    If price.ToString().Substring(Pre + 1) = "0" Or price.ToString().Substring(Pre + 1) = "" Then
                        e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                    Else
                        e.Text = String.Format(HiIn, "{0:#,#.##;;""}", price)
                    End If
                End If
            End If
        End If
    End Sub

    Protected Sub btn_export_Load(sender As Object, e As EventArgs) Handles btn_export.Load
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

            strReportName = "Quotation Register New"
            Dim expVno As String
            expVno = ""

            If txtDateFrom.Value <> "" And txtDateTo.Value <> "" Then
                expVno &= " Date From : " + txtDateFrom.Value + " and Date To : " + txtDateTo.Value + ", "
            ElseIf txtDateFrom.Value <> "" Then
                expVno &= " Date From : " + txtDateFrom.Value + ", "
            ElseIf txtDateTo.Value <> "" Then
                expVno &= " Date To : " + txtDateTo.Value + ", "
            End If

            If usrctrlCustomer.UsrCtrlText <> "" Then
                expVno &= " Customer : " + usrctrlCustomer.UsrCtrlText + ", "
            Else
                expVno &= " Customer : " + usrctrlCustomer.UsrCtrlText + ", "
            End If
            Dim ReportHeader As String
            ReportHeader = "{\rtf1\ansi\ansicpg1252\deff0\deflang1033{\fonttbl{\f0\fnil\fcharset0 Times New Roman;}}\viewkind4\uc1\pard\qc\b\fs28 " & strSubscriber & "\fs32\par\b0\fs22 " & Strheading & "\par\fs10\par\b\fs24 " & strReportName & "\par\b0\fs20\par " & expVno & " \par\par}"
            gvExp_Quotation.ReportHeader = ReportHeader

        Catch ex As Exception

        End Try
    End Sub
End Class
