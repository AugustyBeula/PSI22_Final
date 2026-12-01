Imports System.Data.SqlClient
Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine
Imports DevExpress.Web
Imports System.Globalization
Partial Class Reports_RP_SalesOrderSatusDevExpress
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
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
    Dim modRights As New ModuleRights
    Dim strparam As String
    Dim dsUR As New DataSet
    Dim alstrSQL As String
    Dim strsql As String
    Dim DSSOStatus As New DataSet
    Dim dt As New DataSet
    Dim Gv_invItem As ASPxGridView
    Dim GV_ConsolidateItem As ASPxGridView
    Dim colorflag As String = ""

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        strdatime = dbac.fn_LocalDt(Session("offset"))
        strfinyear = Session("Finyear")
        strcurrdate = CDate(strdatime)
        hidCurrDt.Value = strdatime

        Session("SalesOrderflag") = 1

        Me.ClientScript.RegisterStartupScript(Me.GetType, "test", "<script language='javascript'>RequestHandlerload();</script>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecMaster_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecMaster_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDueFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecMaster_ContentPlaceHolder1_txtDueFrom',ifFormat:'dd-M-y',button:'btnDueFrom',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDueTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecMaster_ContentPlaceHolder1_txtDueTo',ifFormat:'dd-M-y',button:'btnDueTo',singleClick:false});</SCRIPT>")
        'Me.btnSearch.Attributes.Add("OnClick", "return fnFromToDateCompare();")
        Me.lblErrMsg.Text = ""
        strdatime = dbac.fn_LocalDt(Session("offset"))

        
        If Not Page.IsPostBack Then

            sb_ModuleDet()
            sb_Rights()

            chkFilters.Checked = True
            cboExport.SelectedValue = "2"
            Session("SalesOrderDevexpress") = Nothing
        Else
            'Exit Sub
        End If

        usrctrlCustomer.UsrCtrlText = hidCustomer.Value
        usrctrlCustomer.UsrCtrl_AcceptChanges()
        usrctrlPartNumber.UsrCtrlText = hidPartNumber.Value
        usrctrlPartNumber.UsrCtrl_AcceptChanges()
        usrctrlItem.UsrCtrlText = hidItem.Value
        usrctrlItem.UsrCtrl_AcceptChanges()

        If Not Page.IsPostBack Then
            cboBalQty.SelectedIndex = 1
            cboStatus.SelectedIndex = 1
            cboBalanceQty.SelectedIndex = 0

        End If

        If Page.IsCallback Then
            gvwSalesOrderViewer.DataSource = Session("SalesOrderDevexpress")
            gvwSalesOrderViewer.DataBind()
        End If

    End Sub
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.SALESORDERSTATUS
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
                Else
                    Dim HidRights As String
                    HidRights = dbac.fn_Get2DTString(dsUR.Tables("ModulesUserRights"), dsUR.Tables("ModulesUserRights1"), dsUR.Tables("ModulesUserRights2"), Session("isSupervisor"))
                    Dim strRights As String = HidRights
                    Dim arRights = strRights.Split("_")
                    If arRights(8) = "Y" Then
                        Session("RightsForSOReview") = 1
                    Else
                        Session("RightsForSOReview") = 0
                    End If
                End If

                'If dsUR.Tables("ModulesUserRights2").Rows(0)("Approval") = 1 Then
                '    Session("RightsForSOReview") = 1
                'Else
                '    Session("RightsForSOReview") = 0
                'End If
            Else
                Session("RightsForSOReview") = 1
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try

            If hidPartNumber.Value <> "" Then
                Me.usrctrlItem.UsrCtrlEnabled = False
                Me.usrctrlItem.UsrCtrl_AcceptChanges()
            Else
                usrctrlItem.UsrCtrlEnabled = True
                Me.usrctrlItem.UsrCtrl_AcceptChanges()
            End If

            usrctrlCustomer.UsrCtrlText = hidCustomer.Value
            usrctrlCustomer.UsrCtrl_AcceptChanges()

            sb_FillDataSets()
            gvwSalesOrderViewer.DataSource = Session("SalesOrderDevexpress")
            gvwSalesOrderViewer.DataBind()
            sb_LoadReportClear()

            If Not Page.IsPostBack Then
                PnlDateFilter.Style.Add("display", "none")
            End If

            If (chkFilters.Checked) Then
                chkFilters.Checked = False
                PnlDateFilter.Style.Add("display", "none")
            End If

            For Each column As GridViewColumn In gvwSalesOrderViewer.Columns
                Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                If col IsNot Nothing Then
                    For inti As Integer = 0 To gvwSalesOrderViewer.VisibleRowCount - 1
                        Dim value As Object = gvwSalesOrderViewer.GetRowValues(inti, col.FieldName)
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
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_FillDataSets()

        Try
            Dim alstroffno As Array
            Dim strOfferNo As String
            Dim strfinyear As String
            Dim intRow As Integer
            strOffNo = ""
            strOfferNo = ""
            strfinyear = ""
            alstrSQL = "USP_S_10065_S_SalesorderSatatus"
            strparam = ""
            strparam &= dbac.fn_concat("SONoFrom", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtSONoFrom.Text, 1)
            strparam &= dbac.fn_concat("SONoTo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtSOTo.Text, 1)
            strparam &= dbac.fn_concat("FromDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Me.txtDateFrom.Value, 1)
            strparam &= dbac.fn_concat("ToDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Me.txtDateTo.Value, 1)
            strparam &= dbac.fn_concat("Customer", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidCustomer.Value, 1)
            strparam &= dbac.fn_concat("DueFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Me.txtDueFrom.Value, 1)
            strparam &= dbac.fn_concat("DueTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Me.txtDueTo.Value, 1)
            strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
            strparam &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("Finyear"), 1)
            strparam &= dbac.fn_concat("Status", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboStatus.SelectedItem.Value, 1)
            strparam &= dbac.fn_concat("BalQty", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboBalanceQty.SelectedItem.Value, 1)
            strparam &= dbac.fn_concat("ApprovalStatus", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboApprovalStatus.SelectedItem.Value, 0)

            DSSOStatus = dbac.fn_sp_DataSet(alstrSQL, strparam, 300)
            Session("SalesOrderDevexpress") = DSSOStatus

            If Not IsNothing(DSSOStatus) Then
                intRow = DSSOStatus.Tables(0).Rows.Count
                Session("SOStatusRowCount") = intRow
            End If

        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Me.txtDateFrom.Value = ""
        Me.txtDateTo.Value = ""
        strFromDate = ""
        strToDate = ""
        Me.usrctrlCustomer.UsrCtrlText = ""
        Me.txtSONoFrom.Text = ""
        Me.txtSOTo.Text = ""
        cboStatus.SelectedIndex = 1
        Me.txtDueFrom.Value = ""
        Me.txtDueTo.Value = ""
        Me.cboBalQty.SelectedIndex = 1
        Me.cboBalanceQty.SelectedIndex = 0
        Me.cboApprovalStatus.SelectedIndex = 0
        hidCustomer.Value = ""
        hidItem.Value = ""
        hidPartNumber.Value = ""
        hidItemId.Value = ""
        usrctrlItem.UsrCtrlEnabled = True
        Me.usrctrlItem.UsrCtrl_AcceptChanges()
        usrctrlCustomer.UsrCtrlText = hidCustomer.Value
        usrctrlCustomer.UsrCtrl_AcceptChanges()
        usrctrlPartNumber.UsrCtrlText = hidPartNumber.Value
        usrctrlPartNumber.UsrCtrl_AcceptChanges()
        usrctrlItem.UsrCtrlText = hidItem.Value
        usrctrlItem.UsrCtrl_AcceptChanges()
        sb_LoadReportClear()
        If Not Session("SalesOrderDevexpress") Is Nothing Then
            Session("SalesOrderDevexpress") = Nothing
            gvwSalesOrderViewer.DataSource = Nothing
            gvwSalesOrderViewer.DataBind()

        End If
        chkFilters.Checked = True
        PnlDateFilter.Style.Add("display", "table-cell")
   
    End Sub
    Protected Sub sb_LoadReportClear()
        Try

            gvwSalesOrderViewer.DetailRows.CollapseAllRows()
            gvwSalesOrderViewer.FilterEnabled = False
            gvwSalesOrderViewer.FilterExpression = ""
            Dim i As Integer
            For i = 0 To gvwSalesOrderViewer.Columns.Count - 1
                gvwSalesOrderViewer.UnGroup(gvwSalesOrderViewer.Columns(i))
            Next
            For i = 0 To gvwSalesOrderViewer.Columns.Count - 1
                If Not (gvwSalesOrderViewer.Columns(i).Caption = "ProcessExecutiveID" Or gvwSalesOrderViewer.Columns(i).Caption = "Review") Then

                    gvwSalesOrderViewer.Columns(i).Visible = True
                    gvwSalesOrderViewer.Columns(i).VisibleIndex = i

                Else
                    If gvwSalesOrderViewer.Columns(i).Caption = "Review" And Session("RightsForSOReview") = 1 Then
                        gvwSalesOrderViewer.Columns(i).Visible = True
                        gvwSalesOrderViewer.Columns(i).VisibleIndex = i
                    Else
                        gvwSalesOrderViewer.Columns(i).Visible = False
                    End If

                End If
            Next


            gvwSalesOrderViewer.PageIndex = 0

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub gvwSalesOrderViewer_CustomCallback(sender As Object, e As ASPxGridViewCustomCallbackEventArgs) Handles gvwSalesOrderViewer.CustomCallback
        Try

            If hidPartNumber.Value <> "" Then
                Me.usrctrlItem.UsrCtrlEnabled = False
                Me.usrctrlItem.UsrCtrl_AcceptChanges()
            Else
                usrctrlItem.UsrCtrlEnabled = True
                Me.usrctrlItem.UsrCtrl_AcceptChanges()
            End If

            usrctrlCustomer.UsrCtrlText = hidCustomer.Value
            usrctrlCustomer.UsrCtrl_AcceptChanges()

            sb_FillDataSets()
            gvwSalesOrderViewer.DataSource = Session("SalesOrderDevexpress")
            gvwSalesOrderViewer.DataBind()
            sb_LoadReportClear()

            If Not Page.IsPostBack Then
                PnlDateFilter.Style.Add("display", "none")
            End If

            If (chkFilters.Checked) Then
                chkFilters.Checked = False
                PnlDateFilter.Style.Add("display", "none")
            End If

            For Each column As GridViewColumn In gvwSalesOrderViewer.Columns
                Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                If col IsNot Nothing Then
                    For inti As Integer = 0 To gvwSalesOrderViewer.VisibleRowCount - 1
                        Dim value As Object = gvwSalesOrderViewer.GetRowValues(inti, col.FieldName)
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
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub gvwSalesOrderViewer_CustomColumnDisplayText(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewColumnDisplayTextEventArgs) Handles gvwSalesOrderViewer.CustomColumnDisplayText
        'If e.Column.Caption = "S.No" Then
        '    e.DisplayText = e.VisibleRowIndex.ToString() + 1
        'End If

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
            lblErrMsg.Text = ex.Message
        End Try

    End Sub
    Protected Sub btn_Export_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_Export.Click
        Try
            Dim strSubscriber As String = ""
            Dim Strheading As String = ""
            Dim strReportName As String = ""
            Dim StrFilter As String = ""
            Dim dsNew As New System.Data.DataSet
            dsNew = dbac.fn_sp_DataSet("USP_S_10066_S_CompanyaddressExport", "")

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
            strReportName = "Sales Order Status Register"

            If txtSONoFrom.Text <> "" And txtSOTo.Text <> "" Then
                StrFilter &= " SONo From : " + txtSONoFrom.Text + " and VNo To " + txtSOTo.Text
            ElseIf txtSONoFrom.Text <> "" Then
                StrFilter &= " SONo From : " + txtSONoFrom.Text
            ElseIf txtSOTo.Text <> "" Then
                StrFilter &= " SONo Upto : " + txtSOTo.Text
            End If

            If txtDateFrom.Value <> "" And txtDateTo.Value <> "" Then
                StrFilter &= "Date From : " + txtDateFrom.Value + " and Date To : " + txtDateTo.Value + ", "
            ElseIf txtDateFrom.Value <> "" Then
                StrFilter &= "Date From : " + txtDateFrom.Value + ", "
            ElseIf txtDateTo.Value <> "" Then
                StrFilter &= "Date To : " + txtDateTo.Value + ", "
            End If

           
            If Me.hidCustomer.Value.Trim.Length > 0 Then
                StrFilter &= " Customer : " & Me.hidCustomer.Value.Trim & "*"
            Else
                StrFilter &= ""
            End If

            If txtDueFrom.Value <> "" And txtDueTo.Value <> "" Then
                StrFilter &= "Due Date From : " + txtDueFrom.Value + " and Due Date To : " + txtDueTo.Value + ", "
            ElseIf txtDueFrom.Value <> "" Then
                StrFilter &= "Due Date From : " + txtDueFrom.Value + ", "
            ElseIf txtDateTo.Value <> "" Then
                StrFilter &= "Due Date To : " + txtDueTo.Value + ", "
            End If

            If Me.cboStatus.SelectedIndex = 0 Then
                StrFilter &= ""
            Else
                StrFilter &= " Status : " & Me.cboStatus.SelectedItem.Text


            End If
            Dim ReportHeader As String
            ReportHeader = "{\rtf1\ansi\ansicpg1252\deff0\deflang1033{\fonttbl{\f0\fnil\fcharset0 Times New Roman;}}\viewkind4\uc1\pard\qc\b\fs28 " & strSubscriber & "\fs32\par\b0\fs22 " & Strheading & "\par\fs10\par\b\fs24 " & strReportName & "\par\b0\fs20\par " & StrFilter & " \par\par}"

            gvwSalesOrderViewer.DataSource = Session("SalesOrderDevexpress")
            gvwSalesOrderViewer.DataBind()


            gweSalesOrder.ReportHeader = ReportHeader
            gweSalesOrder.FileName = "Sales Order Status Register"

            If cboEMode.SelectedValue = 0 Then
                gvwSalesOrderViewer.SettingsDetail.ExportMode = GridViewDetailExportMode.None
            ElseIf cboEMode.SelectedValue = 1 Then
                gvwSalesOrderViewer.SettingsDetail.ExportMode = GridViewDetailExportMode.All
            End If

            gvwSalesOrderViewer.Columns("ApprovalStatus").Visible = False

            If cboExport.SelectedItem.Value = "1" Then
                gweSalesOrder.WriteCsvToResponse()
                gweSalesOrder.Landscape = True

            ElseIf cboExport.SelectedItem.Value = "2" Then
                gweSalesOrder.Landscape = True
                gweSalesOrder.PageHeader.Right = String.Format("{0}  {1}", DateTime.Now.ToString("dd-MMM-yyyy"), DateTime.Now.ToString(" h:mm tt"))
                gweSalesOrder.PageFooter.Right = "[Page # of Pages #]"

                gweSalesOrder.WritePdfToResponse()

            ElseIf cboExport.SelectedItem.Value = "3" Then
                'gweSalesOrder.WriteXlsToResponse()
                gweSalesOrder.WriteXlsToResponse(New DevExpress.XtraPrinting.XlsExportOptionsEx() With {.ExportType = DevExpress.Export.ExportType.WYSIWYG})
                gweSalesOrder.Landscape = True
            ElseIf cboExport.SelectedItem.Value = "4" Then
                gweSalesOrder.WriteRtfToResponse()
                gweSalesOrder.Landscape = True
            End If


        Catch ex As Exception

        End Try
    End Sub
    Protected Sub Gv_invItem_BeforePerformDataSelect(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim Gv_invItem As ASPxGridView
        Gv_invItem = CType(sender, ASPxGridView)
        Dim strsql As String
        strsql = "USP_S_10064_S_SalesorderItemDeatils"
        Dim strpram As String = ""
        Dim SaleOrderID As Integer


        SaleOrderID = Gv_invItem.GetMasterRowKeyValue
        strpram = dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, SaleOrderID, 1)
        strpram &= dbac.fn_concat("BalQty", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboBalanceQty.SelectedItem.Value, 0)
        dt = dbac.fn_sp_DataSet(strsql, strpram)
        Gv_invItem.DataSource = dt

        

    End Sub
    Protected Sub Salesorder_CustomColumnDisplayText(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewColumnDisplayTextEventArgs) Handles gvwSalesOrderViewer.CustomColumnDisplayText
        Dim HiIn As CultureInfo = New CultureInfo("hi-In")

        Try

        
        If e.Value Is DBNull.Value Then

            If e.Column.FieldName = "Amount" Or e.Column.FieldName = "Rate" Then
            End If
        Else
            If e.Column.FieldName = "Amount" Or e.Column.FieldName = "Rate" Then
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
            lblErrMsg.Text = ex.Message
        End Try

    End Sub

    Protected Sub Onchange(ByVal sender As Object, ByVal e As EventArgs)

        Dim chk As ASPxCheckBox = TryCast(sender, ASPxCheckBox)
        Dim container As GridViewDataItemTemplateContainer = TryCast(chk.NamingContainer, GridViewDataItemTemplateContainer)
        Dim str As Integer = container.VisibleIndex
        Dim intCheckbox As Integer

        Dim intRow As Integer
        intRow = Session("SOStatusRowCount")

        If intRow > 0 Then

            If chk.Checked = True Then
                intCheckbox = 1
            Else
                intCheckbox = 0
            End If

            Try
                strparam = dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, gvwSalesOrderViewer.GetRowValues(container.VisibleIndex, "SaleOrderID"), 1)
                strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                strparam &= dbac.fn_concat("Despatch", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intCheckbox, 0)
                dbac.fn_sp_Execute("SP_U_tmSaleOrdersOKtodespatch", strparam)

            Catch ex As Exception
            End Try


        End If


    End Sub

    Protected Sub gvwSalesOrderViewer_HtmlDataCellPrepared(sender As Object, e As ASPxGridViewTableDataCellEventArgs) Handles gvwSalesOrderViewer.HtmlDataCellPrepared
        If e.DataColumn.FieldName = "ColorFlag" Then
            colorflag = e.GetValue("ColorFlag")
        End If

        If e.DataColumn.FieldName = "DueDate" Then
            If colorflag = "0" Then
                e.Cell.ForeColor = System.Drawing.Color.Red
            ElseIf colorflag = "1" Then
                e.Cell.ForeColor = System.Drawing.Color.Blue
            ElseIf colorflag = "2" Then
                e.Cell.ForeColor = System.Drawing.Color.Green
            End If
        End If

        If Not Session("RightsForSOReview") Is Nothing Then
            If Session("RightsForSOReview") <> "1" Then
                If e.DataColumn.FieldName = "Review" Then
                    e.DataColumn.Visible = False
                End If
            End If
        End If

    End Sub

    Protected Sub gvwSalesOrderViewer_HtmlRowCreated(sender As Object, e As ASPxGridViewTableRowEventArgs) Handles gvwSalesOrderViewer.HtmlRowCreated
        Try
            Dim grdv_SalesOrderViewer As ASPxGridView
            grdv_SalesOrderViewer = CType(sender, ASPxGridView)
            If e.RowType = GridViewRowType.Data Then
                Dim aReview As ASPxHyperLink = gvwSalesOrderViewer.FindRowCellTemplateControl(e.VisibleIndex, grdv_SalesOrderViewer.Columns("Review"), "lnkUrl")

                If Not aReview Is Nothing Then

                    Dim contentUrl As String = String.Format("SaleOrderReview.aspx?SaleOrderID=" & e.GetValue("SaleOrderID") & "&ProcessExecutiveID=" & e.GetValue("ProcessExecutiveID"))
                    aReview.NavigateUrl = "javascript:void(0);"
                    aReview.ClientSideEvents.Click = String.Format("function(s, e) {{ OnMoreInfoClick('{0}'); }}", contentUrl)
                End If
            End If

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try


    End Sub

    Protected Sub Gv_ReviewHistory_BeforePerformDataSelect(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim Gv_invItem As ASPxGridView
        Gv_invItem = CType(sender, ASPxGridView)
        Dim strsql As String
        strsql = "SP_S_SaleOrderReviewInReport"
        Dim strpram As String = ""
        Dim SaleOrderID As Integer
        SaleOrderID = Gv_invItem.GetMasterRowKeyValue
        strpram = dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, SaleOrderID, 0)
        dt = dbac.fn_sp_DataSet(strsql, strpram)
        Gv_invItem.DataSource = dt
    End Sub

    Protected Sub OnchangeStockAvailable(ByVal sender As Object, ByVal e As EventArgs)

        Dim chk As ASPxCheckBox = TryCast(sender, ASPxCheckBox)
        Dim container As GridViewDataItemTemplateContainer = TryCast(chk.NamingContainer, GridViewDataItemTemplateContainer)
        Dim str As Integer = container.VisibleIndex
        Dim intCheckbox As Integer


            If chk.Checked = True Then
                intCheckbox = 1
            Else
                intCheckbox = 0
            End If

        Try

            strparam = dbac.fn_concat("SaleOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Gv_invItem.GetRowValues(container.VisibleIndex, "SaleOrderDetailID"), 1)
            strparam &= dbac.fn_concat("IsStockAvailable", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intCheckbox, 0)
            dbac.fn_sp_Execute("SP_U_txSaleOrdersIsStockAvailable", strparam)

            strparam = dbac.fn_concat("SaleOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Gv_invItem.GetRowValues(container.VisibleIndex, "SaleOrderDetailID"), 1)
            strparam &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Gv_invItem.GetMasterRowKeyValue, 1)
            strparam &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Gv_invItem.GetRowValues(container.VisibleIndex, "ItemID"), 1)
            strparam &= dbac.fn_concat("SOQty", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Gv_invItem.GetRowValues(container.VisibleIndex, "SOQty"), 1)
            strparam &= dbac.fn_concat("DlvdQty", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Gv_invItem.GetRowValues(container.VisibleIndex, "DlvdQty"), 1)
            strparam &= dbac.fn_concat("BalQty", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Gv_invItem.GetRowValues(container.VisibleIndex, "BalQty"), 1)
            strparam &= dbac.fn_concat("IsStockAvailable", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intCheckbox, 1)
            strparam &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("Empid"), 0)
            dbac.fn_sp_Execute("SP_I_txSaleOrdersStockAvailable_History", strparam)


        Catch ex As Exception
        End Try



    End Sub

    Protected Sub Gv_invItem_init(ByVal sender As Object, ByVal e As EventArgs)
        Gv_invItem = TryCast(sender, ASPxGridView)
    End Sub

    Protected Sub editors_Init(ByVal sender As Object, ByVal e As EventArgs)
        Dim editor As ASPxEdit = CType(sender, ASPxEdit)
        Dim container = CType(editor.NamingContainer, GridViewDataItemTemplateContainer)
        Dim gridDataColumnsList = Gv_invItem.DataColumns.Where(Function(s) s.Visible <> False).OrderBy(Function(s) s.VisibleIndex).ToList()

        If (DataBinder.Eval(container.DataItem, "IsService")) = 1 Then
            editor.Enabled = False
        Else
            editor.Enabled = True
        End If

        Dim editorProperties = New EditorProperties With {
            .ColumnIndex = gridDataColumnsList.IndexOf(container.Column),
            .RowIndex = container.VisibleIndex,
            .FieldName = container.Column.FieldName
        }
        editor.JSProperties("cp_editorProperties") = editorProperties

    End Sub

    Protected Sub GVSalesOrdereditors_Init(ByVal sender As Object, ByVal e As EventArgs)
        Dim editor As ASPxEdit = CType(sender, ASPxEdit)
        Dim container = CType(editor.NamingContainer, GridViewDataItemTemplateContainer)
        Dim gridDataColumnsList = gvwSalesOrderViewer.DataColumns.Where(Function(s) s.Visible <> False).OrderBy(Function(s) s.VisibleIndex).ToList()

        Dim editorProperties = New gvSOEditorProperties With {
            .ColumnIndex = gridDataColumnsList.IndexOf(container.Column),
            .RowIndex = container.VisibleIndex,
            .FieldName = container.Column.FieldName
        }
        editor.JSProperties("cp_editorProperties") = editorProperties

    End Sub

    Protected Sub GV_ConsolidateItem_BeforePerformDataSelect(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim GV_ConsolidateItem As ASPxGridView
            GV_ConsolidateItem = CType(sender, ASPxGridView)
            Dim strsql As String
            strsql = "USP_50094_S_ConsolidateItemView_SOReport"
            Dim strpram As String = ""
            Dim VoucherDetailID As Integer
            VoucherDetailID = GV_ConsolidateItem.GetMasterRowKeyValue
            strpram = dbac.fn_concat("VoucherDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, VoucherDetailID, 0)
            dt = dbac.fn_sp_DataSet(strsql, strpram)
            GV_ConsolidateItem.DataSource = dt
        Catch ex As Exception
        End Try
    End Sub
  Protected Sub Gv_invItem_HtmlRowPrepared(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewTableRowEventArgs)
        If e.RowType = DevExpress.Web.GridViewRowType.Detail Then
            Dim dataItem As Object = Gv_invItem.GetRow(e.VisibleIndex)

            If dataItem IsNot Nothing Then
                Dim consolidateItemValue As Object = DataBinder.Eval(dataItem, "ConsolidateItem")

                If consolidateItemValue IsNot Nothing AndAlso consolidateItemValue.ToString() = "No" Then
                    e.Row.CssClass = "hiddencol"
                End If
            End If
        End If
    End Sub

    Protected Sub GV_ConsolidateItem_init(ByVal sender As Object, ByVal e As EventArgs)
        GV_ConsolidateItem = TryCast(sender, ASPxGridView)
    End Sub

End Class

Public Class EditorProperties
    Public Property ColumnIndex As Integer
    Public Property RowIndex As Integer
    Public Property FieldName As String
End Class

Public Class gvSOEditorProperties
    Public Property ColumnIndex As Integer
    Public Property RowIndex As Integer
    Public Property FieldName As String
End Class