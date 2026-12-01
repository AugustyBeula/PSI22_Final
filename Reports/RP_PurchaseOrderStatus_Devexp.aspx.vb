Imports System.Data.SqlClient
Imports System.Data
Imports System.Xml
Imports System.Runtime.Serialization
Imports DevExpress.Web
Imports DevExpress.XtraPrinting


Partial Class Reports_RP_PurchaseOrderStatus_Devexp
    Inherits System.Web.UI.Page
    'Dim ds As New System.Data.DataSet

    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Dim strparam As String
    Dim strdatime As String
    Dim strfinyear As String
    Dim strcurrdate As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        strdatime = dbac.fn_LocalDt(Session("offset"))
        strfinyear = Session("Finyear")
        strcurrdate = CDate(strdatime)
        hidCurrDt.Value = strdatime

        Session("PurchaseOrderflag") = 1

        Me.ClientScript.RegisterStartupScript(Me.GetType, "test", "<script language='javascript'>RequestHandlerload();</script>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")

        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btndtto',singleClick:false});</SCRIPT>")


        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDueFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDueFrom',ifFormat:'dd-M-y',button:'btnDueFrom',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDueTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDueTo',ifFormat:'dd-M-y',button:'btnDueTo',singleClick:false});</SCRIPT>")

        Me.lblErrMsg.Text = ""
        strdatime = dbac.fn_LocalDt(Session("offset"))
        hidCurrDt.Value = strdatime
        If Not Page.IsPostBack Then
            'Me.txtDateFrom.Value = "1-Apr-" & Session("Finyear")
            'Me.txtDateTo.Value = strdatime
        End If
        usrctrlSupplier.UsrCtrlText = hidSupplier.Value
        usrctrlSupplier.UsrCtrl_AcceptChanges()
        ''usrctrlPartNumber.UsrCtrlText = hidPartNumber.Value
        '' usrctrlPartNumber.UsrCtrl_AcceptChanges()
        ''usrctrlItem.UsrCtrlText = hidItem.Value
        '' usrctrlItem.UsrCtrl_AcceptChanges()
        If hidPartNumber.Value <> "" Then
            '' Me.usrctrlItem.UsrCtrlEnabled = False
            ''  Me.usrctrlItem.UsrCtrl_AcceptChanges()
        Else
            ''  usrctrlItem.UsrCtrlEnabled = True
            '' Me.usrctrlItem.UsrCtrl_AcceptChanges()
        End If

        If Not Page.IsPostBack Then
            sb_ModuleDet()
            sb_Rights()
            chkFilters.Checked = True

            ''Me.cboBalQty.SelectedIndex = 1
            cboPoStatus.SelectedIndex = 1
            cboBalQty.SelectedIndex = 0

        End If



    End Sub

#Region "Rights"
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.PURCHASEORDERSTATUS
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
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
#End Region
    'Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
    '    Try

    '        GC.Collect()
    '    Catch ex As Exception
    '        lblErrMsg.Text = ex.Message
    '    End Try
    'End Sub


    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try

            If hidPartNumber.Value <> "" Then
                '' Me.usrctrlItem.UsrCtrlEnabled = False
                '' Me.usrctrlItem.UsrCtrl_AcceptChanges()
            Else
                ''usrctrlItem.UsrCtrlEnabled = True
                ''Me.usrctrlItem.UsrCtrl_AcceptChanges()
            End If

            chkFilters.Checked = False
            'PnlDateFilter.Style.Add("Display", "None")

            sb_LoadReport()

            For Each column As GridViewColumn In Grd_PurchaseOrderStatus.Columns
                Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                If col IsNot Nothing Then
                    For inti As Integer = 0 To Grd_PurchaseOrderStatus.VisibleRowCount - 1
                        Dim value As Object = Grd_PurchaseOrderStatus.GetRowValues(inti, col.FieldName)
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

            Sb_ReportClear()
            upnlGrid.Update()

            'UpnlPurchaseOrder.Update()
            'Upnldt.Update()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Me.txtDateFrom.Value = ""
        'upnlDateFrom.Update()
        Me.txtDateTo.Value = ""
        ' upnlDateTo.Update()
        Me.usrctrlSupplier.UsrCtrlText = ""
        '' usrctrlItem.UsrCtrlEnabled = True
        '' Me.usrctrlItem.UsrCtrl_AcceptChanges()
        Me.txtPONoFrom.Text = ""
        Me.txtPOTo.Text = ""
        Me.txtDueFrom.Value = ""
        ' upnlDueFrom.Update()
        Me.txtDueTo.Value = ""
        '' Me.cboBalQty.SelectedIndex = 1
        'upnlDueTo.Update()
        cboPoStatus.SelectedIndex = 1
        cboBalQty.SelectedIndex = 0

        chkFilters.Checked = True
        PnlDateFilter.Style.Add("Display", "table-cell")
        hidSupplier.Value = ""
        hidItem.Value = ""
        hidPartNumber.Value = ""
        hidItemId.Value = ""
        usrctrlSupplier.UsrCtrlText = hidSupplier.Value
        usrctrlSupplier.UsrCtrl_AcceptChanges()

        '' usrctrlPartNumber.UsrCtrlText = hidPartNumber.Value
        '' usrctrlPartNumber.UsrCtrl_AcceptChanges()
        '' usrctrlItem.UsrCtrlText = hidItem.Value
        '' usrctrlItem.UsrCtrl_AcceptChanges()

        Sb_Clear()
        upnlGrid.Update()

        ' UpnlPurchaseOrder.Update()
        'UpnlPurchaseOrder.Update()
    End Sub
    Protected Sub Sb_Clear()
        If Grd_PurchaseOrderStatus.Columns.Count > 0 Then
            Sb_ReportClear()

            Grd_PurchaseOrderStatus.PageIndex = 0
            Grd_PurchaseOrderStatus.DataSourceID = ""
            Grd_PurchaseOrderStatus.DataBind()
        End If
    End Sub
    Protected Sub Sb_ReportClear()
        If Grd_PurchaseOrderStatus.Columns.Count > 0 Then
            Grd_PurchaseOrderStatus.DetailRows.CollapseAllRows()
            Grd_PurchaseOrderStatus.FilterEnabled = False
            Grd_PurchaseOrderStatus.FilterExpression = ""
            Dim i As Integer
            For i = 0 To Grd_PurchaseOrderStatus.Columns.Count - 1
                Grd_PurchaseOrderStatus.UnGroup(Grd_PurchaseOrderStatus.Columns(i))
            Next
            For i = 0 To Grd_PurchaseOrderStatus.Columns.Count - 1
                Grd_PurchaseOrderStatus.Columns(i).Visible = True
                Grd_PurchaseOrderStatus.Columns(i).VisibleIndex = i
            Next



        End If
    End Sub
    Private Sub sb_LoadReport()
        Try
            Grd_PurchaseOrderStatus.DataSourceID = "Sql_DSPurchaseOrderStatus"
            Grd_PurchaseOrderStatus.AutoGenerateColumns = True

            Sql_DSPurchaseOrderStatus.SelectParameters("PONoFrom").DefaultValue = txtPONoFrom.Text
            Sql_DSPurchaseOrderStatus.SelectParameters("PONoTo").DefaultValue = txtPOTo.Text
            Sql_DSPurchaseOrderStatus.SelectParameters("FromDate").DefaultValue = txtDateFrom.Value
            Sql_DSPurchaseOrderStatus.SelectParameters("ToDate").DefaultValue = txtDateTo.Value
            Sql_DSPurchaseOrderStatus.SelectParameters("Supplier").DefaultValue = hidSupplier.Value
            Sql_DSPurchaseOrderStatus.SelectParameters("DueFrom").DefaultValue = txtDueFrom.Value
            Sql_DSPurchaseOrderStatus.SelectParameters("DueTo").DefaultValue = txtDueTo.Value
            Sql_DSPurchaseOrderStatus.SelectParameters("BranchID").DefaultValue = Session("BranchID")
            Sql_DSPurchaseOrderStatus.SelectParameters("FYear").DefaultValue = Session("Finyear")
            Sql_DSPurchaseOrderStatus.SelectParameters("PoStatus").DefaultValue = IIf(cboPoStatus.SelectedItem.Value = -1, -1, cboPoStatus.SelectedItem.Value)
            Sql_DSPurchaseOrderStatus.SelectParameters("BalQty").DefaultValue = cboBalQty.SelectedItem.Value

            Grd_PurchaseOrderStatus.DataBind()
        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub
    Protected Sub OnBef_DSPurchaseOrderStatus(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim PurchaseOrderID As Int16
            Dim GvPurchaseOrderStatusMaster As DevExpress.Web.ASPxGridView
            GvPurchaseOrderStatusMaster = CType(sender, DevExpress.Web.ASPxGridView)

            'GvAgeingMaster.Columns.Clear()

            PurchaseOrderID = GvPurchaseOrderStatusMaster.GetMasterRowKeyValue
            Sql_DSDetPurchaseOrderStatus.SelectParameters("PurchaseOrderID").DefaultValue = PurchaseOrderID
            '' Sql_DSDetPurchaseOrderStatus.SelectParameters("PartNumber").DefaultValue = hidItemId.Value
            ''Sql_DSDetPurchaseOrderStatus.SelectParameters("ItemName").DefaultValue = hidItem.Value
            ''Sql_DSDetPurchaseOrderStatus.SelectParameters("BalQty").DefaultValue = cboBalQty.SelectedItem.Value
            Sql_DSDetPurchaseOrderStatus.SelectParameters("BalQty").DefaultValue = cboBalQty.SelectedItem.Value
            GvPurchaseOrderStatusMaster.DataSourceID = "Sql_DSDetPurchaseOrderStatus"
            'GvAgeingMaster.DataBind()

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
            dsNew = dbac.fn_sp_DataSet("RP_00173_S_PurchaseOrderExportDetail_Devexp", "")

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
            strReportName = "Purchase Order Status Report"


            If txtDateFrom.Value <> "" And txtDateTo.Value <> "" Then
                StrFilter &= "Date From : " + txtDateFrom.Value + " and Date To : " + txtDateTo.Value + ", "
            ElseIf txtDateFrom.Value <> "" Then
                StrFilter &= "Date From : " + txtDateFrom.Value + ", "
            ElseIf txtDateTo.Value <> "" Then
                StrFilter &= "Date To : " + txtDateTo.Value + ", "
            End If

            If txtPONoFrom.Text <> "" And txtPOTo.Text <> "" Then
                StrFilter &= " PONo From : " + txtPONoFrom.Text + " and PONo To " + txtPOTo.Text
            ElseIf txtPONoFrom.Text <> "" Then
                StrFilter &= " PONo From : " + txtPONoFrom.Text
            ElseIf txtPOTo.Text <> "" Then
                StrFilter &= " PONo Upto : " + txtPOTo.Text
            End If

            If Me.hidSupplier.Value.Trim.Length > 0 Then
                StrFilter &= " Customer : " & Me.hidSupplier.Value.Trim & "*"
            Else
                StrFilter &= ""
            End If

            If Me.cboPoStatus.SelectedIndex = 0 Then
                StrFilter &= ""
            Else
                StrFilter &= " Status : " & Me.cboPoStatus.SelectedItem.Text


            End If
            Dim ReportHeader As String
            ReportHeader = "{\rtf1\ansi\ansicpg1252\deff0\deflang1033{\fonttbl{\f0\fnil\fcharset0 Times New Roman;}}\viewkind4\uc1\pard\qc\b\fs28 " & strSubscriber & "\fs32\par\b0\fs22 " & Strheading & "\par\fs10\par\b\fs24 " & strReportName & "\par\b0\fs20\par " & StrFilter & " \par\par}"
            gvexport_PurchaseOrderStatus.ReportHeader = ReportHeader
            'If Grd_PurchaseOrderStatus.VisibleRowCount > 0 Then


            If cboEMode.SelectedValue = 1 Then
                Grd_PurchaseOrderStatus.SettingsDetail.ExportMode = DevExpress.Web.GridViewDetailExportMode.None
            ElseIf cboEMode.SelectedValue = 2 Then
                Grd_PurchaseOrderStatus.SettingsDetail.ExportMode = DevExpress.Web.GridViewDetailExportMode.All
            End If

            If cboExport.SelectedItem.Value = "1" Then
                gvexport_PurchaseOrderStatus.Landscape = True
                Dim options As New DevExpress.XtraPrinting.CsvExportOptionsEx
                options.ExportType = DevExpress.Export.ExportType.WYSIWYG
                options.TextExportMode = TextExportMode.Text
                gvexport_PurchaseOrderStatus.WriteCsvToResponse(options)
            ElseIf cboExport.SelectedItem.Value = "2" Then
                gvexport_PurchaseOrderStatus.Landscape = True
                gvexport_PurchaseOrderStatus.MaxColumnWidth = 550

                gvexport_PurchaseOrderStatus.WritePdfToResponse()


            ElseIf cboExport.SelectedItem.Value = "3" Then
                gvexport_PurchaseOrderStatus.Landscape = True
                Dim options As New DevExpress.XtraPrinting.XlsxExportOptionsEx
                options.ExportType = DevExpress.Export.ExportType.WYSIWYG
                options.SuppressMaxColumnsWarning = True
                options.TextExportMode = TextExportMode.Text
                gvexport_PurchaseOrderStatus.WriteXlsxToResponse(options)
            ElseIf cboExport.SelectedItem.Value = "4" Then
                gvexport_PurchaseOrderStatus.Landscape = True
                gvexport_PurchaseOrderStatus.WriteRtfToResponse()
            End If
            'End If
        Catch ex As Exception
            'LoadingPanel.ContainerElementID = ""
            lblErrMsg.Text = ex.Message
        End Try
    End Sub


    Protected Sub Grd_PurchaseOrderStatus_CustomColumnDisplayText(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewColumnDisplayTextEventArgs) Handles Grd_PurchaseOrderStatus.CustomColumnDisplayText
        Try
            'If e.Column.Caption = "S.No" Then
            '    e.DisplayText = e.VisibleRowIndex.ToString() + 1
            'End If

        Catch ex As Exception

        End Try
    End Sub
End Class
