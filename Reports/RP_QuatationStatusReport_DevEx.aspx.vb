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
Partial Class Reports_RP_QuatationStatusReport_DevEx
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim ArSQL As ArrayList = New ArrayList()
    Dim ArParam As ArrayList = New ArrayList()
    Dim ArTblNm As ArrayList = New ArrayList()
    Dim dsRights As New DataSet


    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        hidCurDate.Value = Now.Date.ToString("dd-MMM-yyyy")
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
        Me.btnSearch.Attributes.Add("OnClick", "return fnvnovalidate();")
        
        usrctrlCustomer.UsrCtrlText = hidCustomer.Value
        usrctrlCustomer.UsrCtrlValue = hidcustomerid.Value

     



        If Not Page.IsPostBack Then         
            sb_ModuleDet()
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim strparam As String = ""
            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
            dsRights = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            sb_Rights()

            If Not Session("FinYear") Is Nothing Then
                hidFinStartDate.Value = Format(DateSerial(Session("FinYear"), 4, 1), "dd-MMM-yyyy")
                hidFinEndDate.Value = Format(DateSerial(Session("FinYear") + 1, 3, 31), "dd-MMM-yyyy")
                hidCurDate.Value = dbac.fn_LocalDt(Session("timeoffset"))
                txtDateFrom.Value = hidFinStartDate.Value
                SetDefaultDate()
            End If
         
            chkFilters.Checked = True
            gv_QuatationStat.DataSourceID = ""
            Session("DS_QSR") = Nothing
        ElseIf Not Session("DS_QSR") Is Nothing Then
            sb_Assignvalues_ItemProperty()
            sb_Load()
        End If

        HidFinYear.Value = HttpContext.Current.Session("FinYear")
        Me.ClientScript.RegisterStartupScript(Me.GetType(), "test", "<script language='javascript'>fnchkchange();</script>")

    End Sub

    Sub sb_ModuleDet()
        Try
            dbac.ModuleId = ModuleRights.ModuleEnumtype.QuotataionStatusReport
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
        End Try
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
            Session("DS_QSR") = Nothing
            Dim strFDate As String = ""
            Dim strTDate As String = ""
            StrParam = ""
           
            StrParam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)

            StrParam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
            StrParam &= dbac.fn_concat("DateFrom", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDateFrom.Value), 1)
            StrParam &= dbac.fn_concat("DateTo", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDateTo.Value), 1)
            If txtVoucherFrom.Text <> "" Then
                StrParam &= dbac.fn_concat("NoFrom", EnumDbtype.DbTypeInteger, txtVoucherFrom.Text, 1)
            Else
                StrParam &= dbac.fn_concat("NoFrom", EnumDbtype.DbTypeInteger, "", 1)
            End If

            If txtVoucherTo.Text <> "" Then
                StrParam &= dbac.fn_concat("NoTo", EnumDbtype.DbTypeInteger, txtVoucherTo.Text, 1)
            Else
                StrParam &= dbac.fn_concat("NoTo", EnumDbtype.DbTypeInteger, "", 1)
            End If

            StrParam &= dbac.fn_concat("CustomerID", EnumDbtype.DbTypeInteger, hidcustomerid.Value, 0)
            strSQL = "USP_S_50080_QuotationStatusReport"

            dbac.fn_ReportDataSet(strSQL, StrParam, DS, "QSR", 500)
            If Not DS Is Nothing Then
                If DS.Tables.Count > 0 Then
                    Session("DS_QSR") = DS
                End If
            End If
            If Not Session("DS_QSR") Is Nothing Then
                sb_LoadReport()
            End If
        Catch ex As Exception
        End Try

    End Sub

    Private Sub sb_Assignvalues_ItemProperty()
       
    End Sub

    Private Sub sb_LoadReport()
        Try
            If Not Session("DS_QSR") Is Nothing Then
                gv_QuatationStat.DataSource = Session("DS_QSR")
                gv_QuatationStat.DataBind()
            End If
        Catch ex As Exception
        End Try

    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        If chkFilters.Checked = False Then
            PnlDateFilter.Style.Add("display", "none")
        End If
                sb_Load()
        gv_QuatationStat.ClearSort()
        gv_QuatationStat.FilterExpression = ""
        gv_QuatationStat.FilterExpression = String.Empty
        gv_QuatationStat.DetailRows.CollapseAllRows()
        gv_QuatationStat.PageIndex = 0

        For i = 0 To gv_QuatationStat.Columns.Count - 1
            gv_QuatationStat.Columns(i).Visible = True
            gv_QuatationStat.FilterExpression = ""
            gv_QuatationStat.Columns(i).VisibleIndex = i
        Next
           
           
                UpnlgrdMaster.Update()
        uplFilter.Update()

       
        For Each column As GridViewColumn In gv_QuatationStat.Columns
            Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
            If col IsNot Nothing Then
                For inti As Integer = 0 To gv_QuatationStat.VisibleRowCount - 1
                    Dim value As Object = gv_QuatationStat.GetRowValues(inti, col.FieldName)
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

    Private Sub sb_Clear()

            PnlMaster.Style.Add("display", "table-cell")
            UpnlgrdMaster.Update()

    End Sub

    Protected Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        Try

            usrctrlCustomer.UsrCtrlText = ""
            usrctrlCustomer.UsrCtrlValue = ""
            hidCustomer.Value = ""
            chkFilters.Checked = True
            txtVoucherFrom.Text = ""
            txtVoucherTo.Text = ""
            hidcustomerid.Value = ""

            usrctrlCustomer.UsrCtrl_AcceptChanges()

            txtVoucherTo.Text = ""
            txtVoucherTo.Text = ""
            txtDateFrom.Value = hidFinStartDate.Value
            txtDateTo.Value = hidDefaultEndDate.Value
            uplFilter.Update()
            hiddetail.Value = 0

            Session("DS_QSR") = Nothing

            gv_QuatationStat.DataSourceID = ""
            gv_QuatationStat.DataSource = Nothing
            gv_QuatationStat.DataBind()

            gv_QuatationStat.FilterEnabled = False
            gv_QuatationStat.DetailRows.CollapseAllRows()
            gv_QuatationStat.FilterExpression = String.Empty
            gv_QuatationStat.ClearSort()
            gv_QuatationStat.PageIndex = 0

            For i = 0 To gv_QuatationStat.Columns.Count - 1
                gv_QuatationStat.Columns(i).Visible = True
                gv_QuatationStat.Columns(i).VisibleIndex = i
            Next

            gv_QuatationStat.DataSourceID = ""
            gv_QuatationStat.DataSource = Nothing
            gv_QuatationStat.DataBind()
            UpnlgrdMaster.Update()
            sb_Clear()

        Catch ex As Exception

        End Try
    End Sub



    Protected Sub hidCustCheckChanged_ValueChanged(sender As Object, e As EventArgs) Handles hidCustCheckChanged.ValueChanged
        Session("DS_QSR") = Nothing
        gv_QuatationStat.DataSource = Nothing
        gv_QuatationStat.DataBind()
        UpnlgrdMaster.Update()
        sb_Clear()
    End Sub
    Protected Sub btn_Export_Click(sender As Object, e As EventArgs) Handles btn_Export.Click


    

        Try
            gvExport_SaleReturnDev.GridViewID = "gv_QuatationStat"
            gvExport_SaleReturnDev.FileName = "Quotation Status Report"

            If cboExport.SelectedItem.Value = "1" Then
                gvExport_SaleReturnDev.Landscape = True
                gvExport_SaleReturnDev.PageHeader.Right = String.Format("{0}  {1}", DateTime.Now.ToString("dd-MMM-yyyy"), DateTime.Now.ToString(" h:mm tt"))
                gvExport_SaleReturnDev.PageFooter.Right = "[Page # of Pages #]"
                gvExport_SaleReturnDev.WritePdfToResponse()
            ElseIf cboExport.SelectedItem.Value = "2" Then
                gvExport_SaleReturnDev.Landscape = True
                Dim options As New DevExpress.XtraPrinting.XlsxExportOptionsEx
                options.ExportType = DevExpress.Export.ExportType.WYSIWYG
                options.SuppressMaxColumnsWarning = True
                options.TextExportMode = TextExportMode.Text
                options.AllowSortingAndFiltering = DevExpress.Utils.DefaultBoolean.True
                gvExport_SaleReturnDev.WriteXlsxToResponse(options)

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

            strReportName = "Quotation Status Report"
            Dim expVno As String
            expVno = ""
            If txtDateFrom.Value <> "" And txtDateTo.Value <> "" Then
                expVno &= " Date From : " + txtDateFrom.Value + " and Date To : " + txtDateTo.Value + ", "
            ElseIf txtDateFrom.Value <> "" Then
                expVno &= " Date From : " + txtDateFrom.Value + ", "
            ElseIf txtDateTo.Value <> "" Then
                expVno &= " Date To : " + txtDateTo.Value + ", "
            End If

            If txtVoucherFrom.Text <> "" And txtVoucherTo.Text <> "" Then
                expVno &= " V.No From: " + txtVoucherFrom.Text + " and V.No To " + txtVoucherTo.Text + ", "
            ElseIf txtVoucherFrom.Text <> "" Then
                expVno &= " V.No From : " + txtVoucherFrom.Text + ", "
            ElseIf txtVoucherTo.Text <> "" Then
                expVno &= " V.No To : " + txtVoucherTo.Text + ", "
            End If

            If usrctrlCustomer.UsrCtrlText <> "" Then
                expVno &= " Customer : " + usrctrlCustomer.UsrCtrlText + ", "
            End If


            Dim ReportHeader As String
            ReportHeader = "{\rtf1\ansi\ansicpg1252\deff0\deflang1033{\fonttbl{\f0\fnil\fcharset0 Times New Roman;}}\viewkind4\uc1\pard\qc\b\fs28 " & strSubscriber & "\fs32\par\b0\fs22 " & Strheading & "\par\fs10\par\b\fs24 " & strReportName & "\par\b0\fs20\par " & expVno & " \par\par}"
            gvExport_SaleReturnDev.ReportHeader = ReportHeader

        Catch ex As Exception
        End Try

    End Sub

   




    Protected Sub gv_QuatationStat_CustomColumnDisplayText(sender As Object, e As ASPxGridViewColumnDisplayTextEventArgs) Handles gv_QuatationStat.CustomColumnDisplayText

        Try
            If e.Column.Caption = "S.No" Then
                e.DisplayText = e.VisibleRowIndex.ToString + 1
            End If
        Catch ex As Exception
        End Try

        Dim HiIn As CultureInfo = New CultureInfo("hi-In")
        Try
            If e.Value Is DBNull.Value Then
                If e.Column.FieldName = "TotalAmount" Then
                End If
            Else
                If e.Column.FieldName = "TotalAmount" Then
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



        Try
            If e.Value Is DBNull.Value Then
                If e.Column.FieldName = "TotalOtherAmount" Then
                End If
            Else
                If e.Column.FieldName = "TotalOtherAmount" Then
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


        Try
            If e.Value Is DBNull.Value Then
                If e.Column.FieldName = "TotalTaxAmount" Then
                End If
            Else
                If e.Column.FieldName = "TotalTaxAmount" Then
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


        Try
            If e.Value Is DBNull.Value Then
                If e.Column.FieldName = "TotalQuantity" Then
                End If
            Else
                If e.Column.FieldName = "TotalQuantity" Then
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



        Try
            If e.Value Is DBNull.Value Then
                If e.Column.FieldName = "GrandTotalAmount" Then
                End If
            Else
                If e.Column.FieldName = "GrandTotalAmount" Then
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



        Try
            If e.Value Is DBNull.Value Then
                If e.Column.FieldName = "Rate" Then
                End If
            Else
                If e.Column.FieldName = "Rate" Then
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


        Try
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



        Try
            If e.Value Is DBNull.Value Then
                If e.Column.FieldName = "InvAmt" Then
                End If
            Else
                If e.Column.FieldName = "InvAmt" Then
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



        Try
            If e.Value Is DBNull.Value Then
                If e.Column.FieldName = "TaxAmount" Then
                End If
            Else
                If e.Column.FieldName = "TaxAmount" Then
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



        Try
            If e.Value Is DBNull.Value Then
                If e.Column.FieldName = "OtherAmount" Then
                End If
            Else
                If e.Column.FieldName = "OtherAmount" Then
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

    Protected Sub gv_QuatationStat_CustomGroupDisplayText(sender As Object, e As ASPxGridViewColumnDisplayTextEventArgs) Handles gv_QuatationStat.CustomGroupDisplayText
        If e.Column.FieldName = "Date" Then
            e.DisplayText = Convert.ToDateTime(e.Value).ToString("dd-MMM-yyyy")
        End If
    End Sub

    'Protected Sub gv_QuatationStat_CustomUnboundColumnData(sender As Object, e As ASPxGridViewColumnDataEventArgs) Handles gv_QuatationStat.CustomUnboundColumnData
    '    If e.Column.FieldName = "SNo" Then
    '        e.Value = String.Format("Item #{0}", e.ListSourceRowIndex)
    '    End If
    'End Sub


    Protected Sub gv_QuatationStat_HtmlDataCellPrepared(sender As Object, e As ASPxGridViewTableDataCellEventArgs) Handles gv_QuatationStat.HtmlDataCellPrepared
        If e.DataColumn.FieldName = "Reference" Then
            e.Cell.Style("Word-Wrap") = "break-word"
        End If

        If e.DataColumn.FieldName = "Remarks" Then
            e.Cell.Style("Word-Wrap") = "break-word"
        End If

        If e.DataColumn.FieldName = "CustomerReference" Then
            e.Cell.Style("Word-Wrap") = "break-word"
        End If


        'If e.DataColumn.FieldName = "SNo" Then
        '    e.Cell.Text = e.VisibleIndex.ToString() + 1
        'End If



    End Sub

    Protected Sub gv_QuatationStat_SummaryDisplayText(sender As Object, e As ASPxGridViewSummaryDisplayTextEventArgs) Handles gv_QuatationStat.SummaryDisplayText



        Dim HiIn As CultureInfo = New CultureInfo("HI-In")
        Try
            If e.Value Is DBNull.Value Then
                e.Text = "0.00"
            Else
                If e.Item.FieldName = "OtherAmount" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
                    If Price = 0 Then
                        e.Text = "0.00"
                    Else
                        If Price.ToString().Substring(Pre) = "0000" Or Pre = 0 Then
                            e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                        Else
                            If Price.ToString().Substring(Pre + 1) = "0" Or Price.ToString().Substring(Pre + 1) = "" Then
                                e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                            Else
                                e.Text = String.Format(HiIn, "{0:#,#.##;;""}", Price)
                            End If
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
        End Try




        Try
            If e.Value Is DBNull.Value Then
                e.Text = "0.00"
            Else
                If e.Item.FieldName = "GrandTotalAmount" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
                    If Price = 0 Then
                        e.Text = "0.00"
                    Else
                        If Price.ToString().Substring(Pre) = "0000" Or Pre = 0 Then
                            e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                        Else
                            If Price.ToString().Substring(Pre + 1) = "0" Or Price.ToString().Substring(Pre + 1) = "" Then
                                e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                            Else
                                e.Text = String.Format(HiIn, "{0:#,#.##;;""}", Price)
                            End If
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
        End Try



        Try
            If e.Value Is DBNull.Value Then
                e.Text = "0.00"
            Else
                If e.Item.FieldName = "TotalOtherAmount" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
                    If Price = 0 Then
                        e.Text = "0.00"
                    Else
                        If Price.ToString().Substring(Pre) = "0000" Or Pre = 0 Then
                            e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                        Else
                            If Price.ToString().Substring(Pre + 1) = "0" Or Price.ToString().Substring(Pre + 1) = "" Then
                                e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                            Else
                                e.Text = String.Format(HiIn, "{0:#,#.##;;""}", Price)
                            End If
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
        End Try


        Try
            If e.Value Is DBNull.Value Then
               e.Text = "0.00"
            Else
                If e.Item.FieldName = "TotalTaxAmount" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
                    If Price = 0 Then
                        e.Text = "0.00"
                    Else
                        If Price.ToString().Substring(Pre) = "0000" Or Pre = 0 Then
                            e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                        Else
                            If Price.ToString().Substring(Pre + 1) = "0" Or Price.ToString().Substring(Pre + 1) = "" Then
                                e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                            Else
                                e.Text = String.Format(HiIn, "{0:#,#.##;;""}", Price)
                            End If
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
        End Try


        Try
            If e.Value Is DBNull.Value Then
               e.Text = "0.00"
            Else
                If e.Item.FieldName = "TotalAmount" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
                    If Price = 0 Then
                        e.Text = "0.00"
                    Else
                        If Price.ToString().Substring(Pre) = "0000" Or Pre = 0 Then
                            e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                        Else
                            If Price.ToString().Substring(Pre + 1) = "0" Or Price.ToString().Substring(Pre + 1) = "" Then
                                e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                            Else
                                e.Text = String.Format(HiIn, "{0:#,#.##;;""}", Price)
                            End If
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
        End Try


        Try
            If e.Value Is DBNull.Value Then
              e.Text = "0.00"
            Else
                If e.Item.FieldName = "InvAmt" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
                    If Price = 0 Then
                        e.Text = "0.00"
                    Else
                        If Price.ToString().Substring(Pre) = "0000" Or Pre = 0 Then
                            e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                        Else
                            If Price.ToString().Substring(Pre + 1) = "0" Or Price.ToString().Substring(Pre + 1) = "" Then
                                e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                            Else
                                e.Text = String.Format(HiIn, "{0:#,#.##;;""}", Price)
                            End If
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
        End Try




        Try
            If e.Value Is DBNull.Value Then
                e.Text = "0.00"
            Else
                If e.Item.FieldName = "Amount" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
                    If Price = 0 Then
                        e.Text = "0.00"
                    Else
                        If Price.ToString().Substring(Pre) = "0000" Or Pre = 0 Then
                            e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                        Else
                            If Price.ToString().Substring(Pre + 1) = "0" Or Price.ToString().Substring(Pre + 1) = "" Then
                                e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                            Else
                                e.Text = String.Format(HiIn, "{0:#,#.##;;""}", Price)
                            End If
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
        End Try


        Try
            If e.Value Is DBNull.Value Then
                e.Text = "0.00"
            Else
                If e.Item.FieldName = "TaxAmount" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
                    If price = 0 Then
                        e.Text = "0.00"
                    Else
                        If Price.ToString().Substring(Pre) = "0000" Or Pre = 0 Then
                            e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                        Else
                            If Price.ToString().Substring(Pre + 1) = "0" Or Price.ToString().Substring(Pre + 1) = "" Then
                                e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                            Else
                                e.Text = String.Format(HiIn, "{0:#,#.##;;""}", Price)
                            End If
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
        End Try
    End Sub
End Class
