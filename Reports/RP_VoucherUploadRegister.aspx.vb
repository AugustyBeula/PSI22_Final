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
Partial Class Reports_RP_VoucherUploadRegister
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim dsUr As New DataSet
    Dim FGR As DataTable
    Dim modRights As New ModuleRights
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If

        hidCurDate.Value = Now.Date.ToString("dd-MMM-yyyy")
        Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
      

        Me.btnSearch.Attributes.Add("OnClick", "return fnvnovalidate();")
      
      
        usrctrlSupplier.UsrCtrlText = hidSupplier.Value
        usrctrlSupplier.UsrCtrlValue = hidSupplierID.Value

        If Not Page.IsPostBack Then
            sb_ModuleDet()
            sb_Rights()
            'db_loaddropdown()
            If Not Session("FinYear") Is Nothing Then
                hidFinStartDate.Value = Format(DateSerial(Session("FinYear"), 4, 1), "dd-MMM-yyyy")
                hidFinEndDate.Value = Format(DateSerial(Session("FinYear") + 1, 3, 31), "dd-MMM-yyyy")
                hidCurDate.Value = dbac.fn_LocalDt(Session("timeoffset"))
                txtDateFrom.Value = hidFinStartDate.Value
                'txtDueDateFrom.Value = hidFinStartDate.Value
                SetDefaultDate()
            End If
            chkFilters.Checked = True

            hiddetail.Value = 0

         
            gv_Voucherupload.DataSourceID = ""

        ElseIf Not Session("DS_Voucherupload") Is Nothing Then


            sb_Load()
        End If

        HidFinYear.Value = HttpContext.Current.Session("FinYear")
        'Me.ClientScript.RegisterStartupScript(Me.GetType(), "test", "<script language='javascript'>fnchkchange();</script>")


    End Sub

    'Private Sub db_loaddropdown()

    '    Try
    '        Dim dsPostatus As New DataSet

    '        Dim stringparam = ""
    '        stringparam = ""
    '        dsPostatus = dbac.fn_sp_DataSet("USP_20205_S_TransactionType", stringparam)
    '        If Not dsPostatus Is Nothing Then
    '            dbac.sb_SelectInAssign(cboPoStatus, "Name", "TransactionTypeID", dsPostatus.Tables(0))
    '            cboPoStatus.Items(0).Text = "All"
    '        End If
    '    Catch ex As Exception
    '        lblerrmsg.Text = ex.Message
    '    End Try

    'End Sub

#Region "Rights"
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.VoucherFiledata
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)

        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Dim strparam As String = ""
        modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
        dsUr = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
    End Sub

    Private Sub sb_Rights()
        Try
            If (dsUr.Tables("ModulesUserRights").Rows.Count > 0) Then
                dbac.ModuleName = dsUr.Tables("ModulesUserRights").Rows(0)("Name")
                Me.Title = dsUr.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If
            If (Session("isSupervisor") = False) Then
                If (dsUr.Tables("ModulesUserRights1").Rows.Count = 0 And dsUr.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                   
                End If
            End If


        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
#End Region

    Private Sub SetDefaultDate()
        Dim dtTodayDate As Date
        dtTodayDate = dbac.fn_LocalDt(Session("date"))

        If dtTodayDate >= hidFinStartDate.Value And dtTodayDate <= hidFinEndDate.Value Then
            txtDateTo.Value = Format(dtTodayDate, "dd-MMM-yyyy")
            'txtDueDateTo.Value = Format(dtTodayDate, "dd-MMM-yyyy")
            hidDefaultEndDate.Value = Format(dtTodayDate, "dd-MMM-yyyy")
        Else
            txtDateTo.Value = hidFinEndDate.Value
            'txtDueDateTo.Value = hidFinEndDate.Value
            hidDefaultEndDate.Value = hidFinEndDate.Value
        End If
    End Sub

    Private Sub sb_Load()
        Dim hidQuery As New HiddenField
        Dim GVItemProperties As DataList
        Dim cbo_PropertyGroup_PartNumber As DropDownList
        Dim strPropSQL As String = ""
        Dim strTable As String = ""
        Dim strTemp_Customer As String = ""
        Dim strTemp_Item As String = ""
        Dim strSQL As String = ""
        Dim dsSD As New DataSet
        Dim DS As New DataSet

        Dim StrParam As String
        Try
            Session("DS_Voucherupload") = Nothing

            Dim strFDate As String = ""
            Dim strTDate As String = ""

            StrParam = ""

            'If hiddetail.Value = 1 Then
            'StrParam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
            'Else
            StrParam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
            'End If
            StrParam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)

            If (ddlVochClass.SelectedValue = "-1") Then
                StrParam &= dbac.fn_concat("@VoucherClassificationid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            Else
                StrParam &= dbac.fn_concat("@VoucherClassificationid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddlVochClass.SelectedValue, 1)
            End If


            If txtVoucherFrom.Text <> "" Then
                StrParam &= dbac.fn_concat("NoFrom", EnumDbtype.DbTypeVarChar, txtVoucherFrom.Text, 1)
            Else
                StrParam &= dbac.fn_concat("NoFrom", EnumDbtype.DbTypeVarChar, "", 1)
            End If

            If txtVoucherTo.Text <> "" Then
                StrParam &= dbac.fn_concat("NOTo", EnumDbtype.DbTypeVarChar, txtVoucherTo.Text, 1)
            Else
                StrParam &= dbac.fn_concat("NOTo", EnumDbtype.DbTypeVarChar, "", 1)
            End If

            StrParam &= dbac.fn_concat("DateFrom", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDateFrom.Value), 1)
            StrParam &= dbac.fn_concat("DateTo", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDateTo.Value), 1)

            StrParam &= dbac.fn_concat("Supplier", EnumDbtype.DbTypeInteger, hidSupplierID.Value, 1)
           
            If (DDlGST.SelectedValue = "-1") Then
                StrParam &= dbac.fn_concat("GST", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            Else
                StrParam &= dbac.fn_concat("GST", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, DDlGST.SelectedValue, 1)
            End If

            If (DDlTds.SelectedValue = "-1") Then
                StrParam &= dbac.fn_concat("TDS", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            Else
                StrParam &= dbac.fn_concat("TDS", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, DDlTds.SelectedValue, 1)
            End If

            If (DDlType.SelectedValue = "-1") Then
                StrParam &= dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            Else
                StrParam &= dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, DDlType.SelectedValue, 1)
            End If

            If (DdlIscompleted.SelectedValue = "-1") Then
                StrParam &= dbac.fn_concat("Iscompleted", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)
            Else
                StrParam &= dbac.fn_concat("Iscompleted", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, DdlIscompleted.SelectedValue, 0)
            End If

            strSQL = "RP_S_VoucherUploadReport"

            dbac.fn_ReportDataSet(strSQL, StrParam, DS, "VU")

            If Not DS Is Nothing Then
                If DS.Tables.Count > 0 Then
                    Session("DS_Voucherupload") = DS
                End If
            End If

            If Not Session("DS_Voucherupload") Is Nothing Then
                sb_LoadReport()
            End If

        Catch ex As Exception
        End Try

    End Sub

    Private Sub sb_LoadReport()
        Try
           
            If Not Session("DS_Voucherupload") Is Nothing Then
                gv_Voucherupload.DataSource = Session("DS_Voucherupload")
                gv_Voucherupload.DataBind()
            End If

        Catch ex As Exception
        End Try
    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Try
            If (chkFilters.Checked) Then
                chkFilters.Checked = False
                PnlDateFilter.Style.Add("display", "none")
            End If

            If chkFilters.Checked = False Then
                PnlDateFilter.Style.Add("display", "none")
            End If

            sb_Load()
            'sb_LoadReport()
            gv_Voucherupload.ClearSort()

            gv_Voucherupload.FilterExpression = ""

            gv_Voucherupload.FilterExpression = String.Empty
            gv_Voucherupload.DetailRows.CollapseAllRows()
            gv_Voucherupload.PageIndex = 0

            For i = 0 To gv_Voucherupload.Columns.Count - 1
                gv_Voucherupload.Columns(i).Visible = True
                gv_Voucherupload.FilterExpression = ""
                gv_Voucherupload.Columns(i).VisibleIndex = i
            Next
      
            

            uplFilter.Update()
            UpnlgrdMaster.Update()
        Catch ex As Exception
        End Try

      

    End Sub

    Protected Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        Try
            'db_loaddropdown()
            usrctrlSupplier.UsrCtrlText = ""
            usrctrlSupplier.UsrCtrlValue = ""
            hidSupplier.Value = ""
            hidSupplierID.Value = ""
            usrctrlSupplier.UsrCtrl_AcceptChanges()
            'usrctrlSupllierrefno.UsrCtrlText = ""
            'usrctrlSupllierrefno.UsrCtrlValue = ""
            'hidSuppRefNo.Value = ""
            'usrctrlSupllierrefno.UsrCtrl_AcceptChanges()
            chkFilters.Checked = True
            'Session("DS_Itemlist") = Nothing
         

          
          
          
            PnlDateFilter.Style.Add("display", "table-cell")
            uplFilter.Update()
            txtVoucherTo.Text = ""
            txtVoucherTo.Text = ""
            'txtDateFrom.Value = hidFinStartDate.Value
            'txtDateTo.Value = hidDefaultEndDate.Value
            txtDateFrom.Value = ""
            txtDateTo.Value = ""
            cboExport.SelectedItem.Value = 1

          
            Session("DS_Voucherupload") = Nothing

           

            gv_Voucherupload.DataSourceID = ""
            gv_Voucherupload.DataSource = Nothing
            gv_Voucherupload.DataBind()

            gv_Voucherupload.FilterEnabled = False
            gv_Voucherupload.DetailRows.CollapseAllRows()
            gv_Voucherupload.FilterExpression = String.Empty
            gv_Voucherupload.ClearSort()

            gv_Voucherupload.PageIndex = 0

            For i = 0 To gv_Voucherupload.Columns.Count - 1
                'And gv_PurOrderRegDetailed.Columns.Count - 1
                gv_Voucherupload.Columns(i).Visible = True
                gv_Voucherupload.Columns(i).VisibleIndex = i
                'gv_PurOrderRegDetailed.Columns(i).Visible = True
                'gv_PurOrderRegDetailed.Columns(i).VisibleIndex = i
            Next
            'UpnlgrdMaster.Update()
            'End If

       
            gv_Voucherupload.DataSourceID = ""
            gv_Voucherupload.DataSource = Nothing
            gv_Voucherupload.DataBind()
            UpnlgrdMaster.Update()



        Catch ex As Exception

        End Try


    End Sub

   

    Protected Sub hidCustCheckChanged_ValueChanged(sender As Object, e As EventArgs) Handles hidCustCheckChanged.ValueChanged
        Session("DS_Voucherupload") = Nothing
        gv_Voucherupload.DataSource = Nothing
        gv_Voucherupload.DataBind()
        UpnlgrdMaster.Update()

      

    End Sub

    Protected Sub btn_Export_Click(sender As Object, e As EventArgs) Handles btn_Export.Click
        Try

            gvExport_PurOrderReg.GridViewID = "gv_Voucherupload"
            gvExport_PurOrderReg.FileName = "Voucher upload Register"
          
          
            'If cboExport.SelectedItem.Value = "1" Then
            '    gvExport_PurOrderReg.Landscape = True
            '    gvExport_PurOrderReg.PageHeader.Right = String.Format("{0}  {1}", DateTime.Now.ToString("dd-MMM-yyyy"), DateTime.Now.ToString(" h:mm tt"))
            '    gvExport_PurOrderReg.PageFooter.Right = "[Page # of Pages #]"
            '    gvExport_PurOrderReg.WritePdfToResponse()
            'ElseIf cboExport.SelectedItem.Value = "2" Then
            '    gvExport_PurOrderReg.Landscape = True

            '    Dim options As New DevExpress.XtraPrinting.XlsxExportOptionsEx
            '    options.ExportType = DevExpress.Export.ExportType.WYSIWYG
            '    options.SuppressMaxColumnsWarning = True
            '    options.TextExportMode = TextExportMode.Text
            '    options.FitToPrintedPageWidth = True
            '    gvExport_PurOrderReg.WriteXlsxToResponse(options)
            'End If


            If cboExport.SelectedItem.Value = "1" Then
                gvExport_PurOrderReg.Landscape = True
                gvExport_PurOrderReg.PageHeader.Right = String.Format("{0}  {1}", DateTime.Now.ToString("dd-MMM-yyyy"), DateTime.Now.ToString(" h:mm tt"))
                gvExport_PurOrderReg.PageFooter.Right = "[Page # of Pages #]"
                gvExport_PurOrderReg.WritePdfToResponse()
            ElseIf cboExport.SelectedItem.Value = "2" Then
                gvExport_PurOrderReg.Landscape = True

                'gvExport_Proformainvoice.WriteXlsToResponse()
                gvExport_PurOrderReg.WriteXlsxToResponse(New DevExpress.XtraPrinting.XlsxExportOptionsEx() With {.ExportType = DevExpress.Export.ExportType.WYSIWYG})
            End If




        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btn_Export_Load(sender As Object, e As EventArgs) Handles btn_Export.Load
        'Protected Sub btn_Export_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_Export.Load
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

            strReportName = "Voucher upload Register"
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

            If usrctrlSupplier.UsrCtrlText <> "" Then
                expVno &= " Supplier : " + usrctrlSupplier.UsrCtrlText + ", "
            End If
            If ddlVochClass.SelectedValue <> "-1" Then
                expVno &= " Voucher Classification : " + ddlVochClass.SelectedItem.Text + ", "
            End If

           
            If DDlGST.SelectedValue <> "-1" Then
                expVno &= " GST : " + DDlGST.SelectedItem.Text + ", "
            End If
            If DDlTds.SelectedValue <> "-1" Then
                expVno &= " TDS : " + DDlTds.SelectedItem.Text + ". "
            End If

            If DDlType.SelectedValue <> "-1" Then
                expVno &= " Type : " + DDlType.SelectedItem.Text + ". "
            End If

            If DdlIscompleted.SelectedValue <> "-1" Then
                expVno &= " Iscompleted : " + DdlIscompleted.SelectedItem.Text + ". "
            End If
            Dim ReportHeader As String
            'If cboExport.SelectedValue = "1" Then
            ReportHeader = "{\rtf1\ansi\ansicpg1252\deff0\deflang1033{\fonttbl{\f0\fnil\fcharset0 Times New Roman;}}\viewkind4\uc1\pard\qc\b\fs28 " & strSubscriber & "\fs32\par\b0\fs22 " & Strheading & "\par\fs10\par\b\fs24 " & strReportName & "\par\b0\fs20\par " & expVno & " \par\par}"
            'Else
            '    ReportHeader = "{\rtf1\ansi\ansicpg1252\deff0\deflang1033{\fonttbl{\f0\fnil\fcharset0 Times New Roman;}}\viewkind4\uc1\pard\qc\b\fs28 " & strSubscriber & "\fs32\par\b0\fs22 " & Strheading & "\par\fs10\par\b\fs24 " & strReportName & "\par\b0\fs20\par " & expVno & " \par\par}"

            '  End If
            gvExport_PurOrderReg.ReportHeader = ReportHeader

        Catch ex As Exception

        End Try
    End Sub



    Protected Sub gv_Voucherupload_CustomColumnDisplayText(sender As Object, e As ASPxGridViewColumnDisplayTextEventArgs) Handles gv_Voucherupload.CustomColumnDisplayText

        If e.Column.Caption = "S.No" Then
            e.DisplayText = e.VisibleIndex.ToString + 1
        End If




    End Sub

  

    Protected Sub gv_Voucherupload_CustomGroupDisplayText(sender As Object, e As ASPxGridViewColumnDisplayTextEventArgs) Handles gv_Voucherupload.CustomGroupDisplayText
        If e.Column.FieldName = "Date" Then
            e.DisplayText = Convert.ToDateTime(e.Value).ToString("dd-MMM-yyyy")
        End If
       
    End Sub

    Protected Sub gv_Voucherupload_HtmlDataCellPrepared(sender As Object, e As ASPxGridViewTableDataCellEventArgs) Handles gv_Voucherupload.HtmlDataCellPrepared

        If e.DataColumn.FieldName = "Reference" Then
            e.Cell.Style("word-wrap") = "break-word"
        End If

        If e.DataColumn.FieldName = "Narration" Then
            e.Cell.Style("word-wrap") = "break-word"
        End If
    End Sub


End Class
