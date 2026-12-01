Imports System
Imports System.Data
Imports System.Configuration
Imports System.Collections
Imports System.Web
Imports System.Web.Security
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.Web.UI.WebControls.WebParts
Imports System.Web.UI.HtmlControls
Imports DBAccess.DBAccess
Imports DevExpress.Web.ASPxGridView
Imports System.Collections.Generic
Imports System.Globalization

Imports DevExpress.XtraPrinting
Imports DevExpress.XtraExport
Imports DevExpress.XtraPrinting.PrintableComponentLink
Imports System.Xml
Imports DevExpress.Web
Partial Class Reports_RP_Quotation_FollowUp_InHand
    Inherits System.Web.UI.Page
    Dim conStr As String = ConfigurationManager.AppSettings("ConnectionInfo").ToString
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim strcon As String = ConfigurationManager.AppSettings("sqlConnection")
    Dim ds As New DataSet
    Dim DSMain As New DataSet
    Dim colorflag As String = ""


    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Page.Title = "Quotation FollowUp InHand Report"
        hidCurDate.Value = Now.Date.ToString("dd-MMM-yyyy")
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        'Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
        'Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
        'Me.btn_Search.Attributes.Add("OnClick", "return fnvnovalidate();")
        Try
            'lblStrErr.Text = ""
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            sb_ModuleDet()
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()

            If Not Page.IsPostBack Then
                modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
                ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
                sb_Rights()
                sb_ReportRights()
                sale_Load()
                sb_LoadReport()

                If Not Session("FinYear") Is Nothing Then
                    'hidFinStartDate.Value = Format(DateSerial(Session("FinYear"), 4, 1), "dd-MMM-yyyy")
                    'hidFinEndDate.Value = Format(DateSerial(Session("FinYear") + 1, 3, 31), "dd-MMM-yyyy")
                    hidCurDate.Value = dbac.fn_LocalDt(Session("timeoffset"))
                    '   txtDateFrom.Value = hidFinStartDate.Value
                    SetDefaultDate()
                End If
            ElseIf Not Session("DS_QFR") Is Nothing Then

                sale_Load()
            End If


            Me.ClientScript.RegisterStartupScript(Me.GetType(),"test", "<script language='javascript'>RequestHandlerload();</script>")

           
            UpnlgrdMaster.Update()

            If Not Page.IsPostBack Then
                For Each column As GridViewColumn In grdv_QuotationFollowUp.Columns
                    Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                    If col IsNot Nothing Then
                        For inti As Integer = 0 To grdv_QuotationFollowUp.VisibleRowCount - 1
                            Dim value As Object = grdv_QuotationFollowUp.GetRowValues(inti, col.FieldName)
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
            End If

        Catch ex As Exception
        End Try
    End Sub

    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.QuotationFollowUpInHandReport
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub
    Sub sb_Rights()
        Try
            If (ds.Tables("ModulesUserRights").Rows.Count > 0) Then
                dbac.ModuleName = ds.Tables("ModulesUserRights").Rows(0)("Name")
                Me.Title = ds.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If
            If (Session("isSupervisor") = False) Then
                If (ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                Else
                    Dim HidRights As String
                    HidRights = dbac.fn_Get2DTString(ds.Tables("ModulesUserRights"), ds.Tables("ModulesUserRights1"), ds.Tables("ModulesUserRights2"), Session("isSupervisor"))
                    Dim strRights As String = HidRights
                    Dim arRights = strRights.Split("_")
                    If arRights(4) = "Y" Then
                    Else
                        Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                    End If
                End If
            End If
        Catch ex As Exception
            '  lblMessage.Text = ex.Message
        End Try
    End Sub

    Private Sub sb_ReportRights()
        Try

            Dim dsRights As New DataSet
            Dim ArSQL As New ArrayList
            Dim ArTblNm As New ArrayList
            Dim ArParam As New ArrayList
            Dim strParam As String = ""
            Dim hidEsclate As String = ""
            Dim hidFeedback As String = ""
            Dim hidApproval As String = ""
            Dim hidCompletion As String = ""

            ArTblNm.Add("Escalate")
            ArSQL.Add("SP_00261_S_UserRights")
            strParam = dbac.fn_concat("ModuleId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.QuotationEscalate, 1)
            strParam &= dbac.fn_concat("ExecutiveId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("empid"), 0)
            ArParam.Add(strParam)

            ArTblNm.Add("FeedBack")
            ArSQL.Add("SP_00261_S_UserRights")
            strParam = dbac.fn_concat("ModuleId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.QuotationFeedBack, 1)
            strParam &= dbac.fn_concat("ExecutiveId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("empid"), 0)
            ArParam.Add(strParam)

            ArTblNm.Add("Completion")
            ArSQL.Add("SP_00261_S_UserRights")
            strParam = dbac.fn_concat("ModuleId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.QuotationCompletion, 1)
            strParam &= dbac.fn_concat("ExecutiveId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("empid"), 0)
            ArParam.Add(strParam)

            ArTblNm.Add("Approval")
            ArSQL.Add("SP_00261_S_UserRights")
            strParam = dbac.fn_concat("ModuleId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.QUOTATION, 1)
            strParam &= dbac.fn_concat("ExecutiveId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("empid"), 0)
            ArParam.Add(strParam)

            dsRights = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            hidEsclate = dbac.fn_Get2DTString(dsRights.Tables("Escalate"), dsRights.Tables("Escalate1"), dsRights.Tables("Escalate2"), Session("isSupervisor"))
            hidFeedback = dbac.fn_Get2DTString(dsRights.Tables("FeedBack"), dsRights.Tables("FeedBack1"), dsRights.Tables("FeedBack2"), Session("isSupervisor"))
            HidCompletion = dbac.fn_Get2DTString(dsRights.Tables("Completion"), dsRights.Tables("Completion1"), dsRights.Tables("Completion2"), Session("isSupervisor"))
            hidApproval = dbac.fn_Get2DTString(dsRights.Tables("Approval"), dsRights.Tables("Approval1"), dsRights.Tables("Approval2"), Session("isSupervisor"))

            If Not hidEsclate Is Nothing Then
                Dim strEscalate() As String = hidEsclate.ToString.Split("_")

                If strEscalate.Length > 1 Then
                    If strEscalate(4).ToLower = "y" Then
                        HidEscalateRights.Value = 1
                    Else
                        HidEscalateRights.Value = 0
                    End If
                End If
            Else
                HidEscalateRights.Value = 0
            End If

            If Not hidFeedback Is Nothing Then
                Dim strFeedBack() As String = hidFeedback.ToString.Split("_")

                If strFeedBack.Length > 1 Then
                    If strFeedBack(4).ToLower = "y" Then
                        hidFeedBackRights.Value = 1
                    Else
                        hidFeedBackRights.Value = 0
                    End If
                End If
            Else
                hidFeedBackRights.Value = 0
            End If

            If Not HidCompletion Is Nothing Then
                Dim strCompletion() As String = HidCompletion.ToString.Split("_")

                If strCompletion.Length > 1 Then
                    If strCompletion(4).ToLower = "y" Then
                        hidCompletionRights.Value = 1
                    Else
                        hidCompletionRights.Value = 0
                    End If
                End If
            Else
                hidCompletionRights.Value = 0
            End If

            If Not hidApproval Is Nothing Then
                Dim strApproved() As String = hidApproval.ToString.Split("_")

                If strApproved.Length > 1 Then
                    If strApproved(8).ToLower = "y" Then
                        hidModuleApproved.Value = 1
                    Else
                        hidModuleApproved.Value = 0
                    End If
                End If
            Else
                hidModuleApproved.Value = 0
            End If

            If Session("isSupervisor") = True Then
                hidSupervisor.Value = 1
            Else
                hidSupervisor.Value = 0
            End If

        Catch ex As Exception

        End Try
    End Sub
    Public Sub grdv_Contacts(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim grdv_Contacts As ASPxGridView
        grdv_Contacts = CType(sender, ASPxGridView)
        Dim QuotationID As String
        QuotationID = (grdv_Contacts.GetMasterRowKeyValue)
        SqlContacts.SelectParameters("QuotationID").DefaultValue = QuotationID

    End Sub
    Public Sub grdv_QuotationFollowupHistory(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim grdv_QuotationFollowupHistory As ASPxGridView
        grdv_QuotationFollowupHistory = CType(sender, ASPxGridView)
        Dim Quotation As String
        Quotation = (grdv_QuotationFollowupHistory.GetMasterRowKeyValue)
        SqlHistory.SelectParameters("QuotationID").DefaultValue = Quotation

    End Sub
    Public Sub grdv_ItemDet(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim grdv_ItemDet As ASPxGridView
        grdv_ItemDet = CType(sender, ASPxGridView)
        Dim Quotation As String
        Quotation = (grdv_ItemDet.GetMasterRowKeyValue)
        SqlItem.SelectParameters("QuotationID").DefaultValue = Quotation

    End Sub
    Public Sub grdv_OtherDet(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim grdv_OtherDet As ASPxGridView
        grdv_OtherDet = CType(sender, ASPxGridView)
        Dim Quotation As String
        Quotation = (grdv_OtherDet.GetMasterRowKeyValue)
        SqlOther.SelectParameters("QuotationID").DefaultValue = Quotation

    End Sub


    Protected Sub btnExport_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnExport.Click      
        Try

            grdv_QuotationFollowUp.Columns.Remove(grdv_QuotationFollowUp.Columns("ColorFlag"))
            grdv_QuotationFollowUp.Columns.Remove((grdv_QuotationFollowUp.Columns("View")))
            grdv_QuotationFollowUp.Columns.Remove(grdv_QuotationFollowUp.Columns("Feedback"))
            grdv_QuotationFollowUp.Columns.Remove(grdv_QuotationFollowUp.Columns("Escalate"))
            grdv_QuotationFollowUp.Columns.Remove(grdv_QuotationFollowUp.Columns("Completion"))
            '  grdv_QuotationFollowUp.Columns.Remove(grdv_QuotationFollowUp.Columns("Replan"))
            GridExport.FileName = "Quotation Followup"

            If ddlMode.SelectedValue = 1 Then
                grdv_QuotationFollowUp.SettingsDetail.ExportMode = DevExpress.Web.GridViewDetailExportMode.None
            ElseIf ddlMode.SelectedValue = 2 Then
                grdv_QuotationFollowUp.SettingsDetail.ExportMode = DevExpress.Web.GridViewDetailExportMode.All
            End If

            If ddlType.SelectedValue = 1 Then
                GridExport.Landscape = True
                'GridExport.PageHeader.Font.Size = 18
                'GridExport.PageHeader.Center = "QUOTATION FOLLOWUP IN HAND REPORT"
                 GridExport.PageHeader.Right = String.Format("{0}  {1}", DateTime.Now.ToString("dd-MMM-yyyy"), DateTime.Now.ToString(" h:mm tt"))
                GridExport.PageFooter.Right = "[Page # of Pages #]"
                GridExport.WritePdfToResponse()
            ElseIf ddlType.SelectedValue = 2 Then
                'GridExport.PageHeader.Font.Size = 18
                'GridExport.PageHeader.Center = "QUOTATION FOLLOWUP IN HAND REPORT"
                Dim options As New DevExpress.XtraPrinting.XlsxExportOptionsEx
                options.ExportType = DevExpress.Export.ExportType.WYSIWYG
                options.SuppressMaxColumnsWarning = True
                options.TextExportMode = TextExportMode.Text
                options.AllowSortingAndFiltering = DevExpress.Utils.DefaultBoolean.True
                GridExport.WriteXlsxToResponse(options)
            End If

        Catch ex As Exception

        End Try

    End Sub
    Protected Sub btnExport_Load(sender As Object, e As EventArgs) Handles btnExport.Load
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

            strReportName = "Quotation Followup"
            Dim expVno As String
            expVno = ""
            'If txtDateFrom.Value <> "" And txtDateTo.Value <> "" Then
            '    expVno &= "FollowUp Date From : " + txtDateFrom.Value + " and FollowUp Date To : " + txtDateTo.Value + ", "
            'ElseIf txtDateFrom.Value <> "" Then
            '    expVno &= "FollowUp Date From : " + txtDateFrom.Value + ", "
            'ElseIf txtDateTo.Value <> "" Then
            '    expVno &= "FollowUp Date To : " + txtDateTo.Value + ", "
            'End If

           

            Dim ReportHeader As String
            ReportHeader = "{\rtf1\ansi\ansicpg1252\deff0\deflang1033{\fonttbl{\f0\fnil\fcharset0 Times New Roman;}}\viewkind4\uc1\pard\qc\b\fs28 " & strSubscriber & "\fs32\par\b0\fs22 " & Strheading & "\par\fs10\par\b\fs24 " & strReportName & "\par\b0\fs20\par " & expVno & " \par\par}"
            GridExport.ReportHeader = ReportHeader

        Catch ex As Exception
        End Try
    End Sub

    Protected Sub grdv_QuotationFollowUp_CustomColumnDisplayText(sender As Object, e As ASPxGridViewColumnDisplayTextEventArgs) Handles grdv_QuotationFollowUp.CustomColumnDisplayText
        Dim HiIn As CultureInfo = New CultureInfo("hi-In")
        'If e.Column.Caption = "S.No" Then
        '    e.DisplayText = e.VisibleRowIndex.ToString() + 1
        'End If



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

            'If e.Column.FieldName = "ColorFlag" Then
            '    e.Column.Width = 0
            '    e.Column.VisibleIndex = 0
            'ElseIf e.Column.FieldName = "year" Then
            '    e.Column.Width = 0
            'ElseIf e.Column.FieldName = "FollowupInchargeID" Then
            '    e.Column.Width = 0
            'ElseIf e.Column.FieldName = "QuotationID" Then
            '    e.Column.Width = 0
            'ElseIf e.Column.FieldName = "FollowupIncharge" Then
            '    e.Column.Width = 150
            '    e.Column.VisibleIndex = 1
            '    e.Column.Caption = "Followup Incharge"
            '    e.Column.HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Left
            'ElseIf e.Column.FieldName = "FollowUpDate" Then
            '    e.Column.Width = 120
            '    e.Column.VisibleIndex = 2
            '    e.Column.Caption = "FollowUp Date"
            '    e.Column.HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Center

            'ElseIf e.Column.FieldName = "MarketingExecutive" Then
            '    e.Column.Width = 155
            '    e.Column.VisibleIndex = 3
            '    e.Column.Caption = "Sales Executive"
            '    e.Column.HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Left
            'ElseIf e.Column.FieldName = "Customer" Then
            '    e.Column.Width = 200
            '    e.Column.VisibleIndex = 4
            '    e.Column.HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Left
            'ElseIf e.Column.FieldName = "BillReference" Then
            '    e.Column.Width = 120
            '    e.Column.VisibleIndex = 5
            '    e.Column.Caption = "Quotation No"
            '    e.Column.HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Center

            '    'Dim newColumn = New GridViewDataHyperLinkColumn()
            '    'newColumn.PropertiesHyperLinkEdit.NavigateUrlFormatString = "~/RiskUser/Edit?id={0}&hasrisk=false"
            '    'newColumn.Caption = column("ColumnDisplayLabel").ToString()
            '    'newColumn.FieldName = "<Your ID field name>"
            '    'Return newColumn

            'ElseIf e.Column.FieldName = "QDate" Then
            '    e.Column.Width = 130
            '    e.Column.VisibleIndex = 6
            '    e.Column.Caption = "Quotation Date"
            '    e.Column.HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Center
            'ElseIf e.Column.FieldName = "Reference" Then
            '    e.Column.Width = 200
            '    e.Column.VisibleIndex = 7
            '    e.Column.Caption = "Quotation Reference"
            '    e.Column.HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Left
            'ElseIf e.Column.FieldName = "CustomerIncharge" Then
            '    e.Column.Width = 200
            '    e.Column.VisibleIndex = 8
            '    e.Column.Caption = ""
            '    e.Column.HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Left
            'ElseIf e.Column.FieldName = "TotalAmount" Then
            '    e.Column.Width = 150
            '    e.Column.VisibleIndex = 9
            '    e.Column.Caption = "Total Amount"
            '    e.Column.HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Left
            'ElseIf e.Column.FieldName = "Competition" Then
            '    e.Column.Width = 100
            '    e.Column.VisibleIndex = 10
            '    e.Column.Caption = "Competitors"
            '    e.Column.HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Left
            'ElseIf e.Column.FieldName = "Feedback" Then
            '    e.Column.Width = 100
            '    e.Column.VisibleIndex = 11
            '    e.Column.Caption = "Feedback"
            '    e.Column.HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Center
            'ElseIf e.Column.FieldName = "Escalate" Then
            '    e.Column.Width = 100
            '    e.Column.VisibleIndex = 12
            '    e.Column.Caption = "Escalate"
            '    e.Column.HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Center
            'ElseIf e.Column.FieldName = "Completion" Then
            '    e.Column.Width = 100
            '    e.Column.VisibleIndex = 13
            '    e.Column.Caption = "Completion"
            '    e.Column.HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Center
            'ElseIf e.Column.FieldName = "View" Then
            '    e.Column.Width = 70
            '    e.Column.VisibleIndex = 14
            '    e.Column.Caption = "View"
            '    e.Column.HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Center
            'ElseIf e.Column.FieldName = "LastFeedBackDate" Then
            '    e.Column.Width = 160
            '    e.Column.VisibleIndex = 15
            '    e.Column.Caption = "Last FeedBack Date"
            '    e.Column.HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Center
            'ElseIf e.Column.FieldName = "LastFollowupStatus" Then
            '    e.Column.Width = 160
            '    e.Column.VisibleIndex = 16
            '    e.Column.Caption = "Last Followup Status"
            '    e.Column.HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Center
            'ElseIf e.Column.FieldName = "LastFollowupInc" Then
            '    e.Column.Width = 175
            '    e.Column.VisibleIndex = 17
            '    e.Column.Caption = "Last FollowUp Incharge"
            '    e.Column.HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Left
            'ElseIf e.Column.FieldName = "FollowupRemarks" Then
            '    e.Column.Width = 170
            '    e.Column.VisibleIndex = 18
            '    e.Column.Caption = "Last FollowUp Remarks"
            '    e.Column.HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Left
            'ElseIf e.Column.FieldName = "CustStatus" Then
            '    e.Column.Width = 165
            '    e.Column.VisibleIndex = 19
            '    e.Column.Caption = "Last Customer Status"
            '    e.Column.HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Left
            'ElseIf e.Column.FieldName = "CustomerRemarks" Then
            '    e.Column.Width = 180
            '    e.Column.VisibleIndex = 20
            '    e.Column.Caption = "Last Customer FeedBack"
            '    e.Column.HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Left
            'ElseIf e.Column.FieldName = "OrderExpectedDate" Then
            '    e.Column.Width = 155
            '    e.Column.VisibleIndex = 21
            '    e.Column.Caption = "Order Expected Date"
            '    e.Column.HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Center
            'Else
            '    'Dim newColumn As New GridViewDataTextColumn()

            '    'newColumn.Width = 100
            '    'newColumn.Caption = e.Column.FieldName
            '    'newColumn.HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    'newColumn.CellStyle.HorizontalAlign = HorizontalAlign.Center

            '    'grdv_QuotationFollowUp.Columns.Add(newColumn)
            'End If
        Catch ex As Exception
        End Try

    End Sub

    Protected Sub grdv_QuotationFollowUp_CustomGroupDisplayText(sender As Object, e As ASPxGridViewColumnDisplayTextEventArgs) Handles grdv_QuotationFollowUp.CustomGroupDisplayText
        If e.Column.FieldName = "QDate" Then
            e.DisplayText = Convert.ToDateTime(e.Value).ToString("dd-MMM-yyyy")
        End If
    End Sub

    Protected Sub grdv_QuotationFollowUp_HtmlDataCellPrepared(sender As Object, e As ASPxGridViewTableDataCellEventArgs) Handles grdv_QuotationFollowUp.HtmlDataCellPrepared
        Try

            If e.DataColumn.FieldName = "ColorFlag" Then
                colorflag = e.GetValue("ColorFlag")
            End If

            If e.DataColumn.FieldName = "FollowUpDate" Then
                If colorflag = "0" Then
                    e.Cell.ForeColor = System.Drawing.Color.Red
                ElseIf colorflag = "1" Then
                    e.Cell.ForeColor = System.Drawing.Color.Blue
                ElseIf colorflag = "2" Then
                    e.Cell.ForeColor = System.Drawing.Color.Green
                End If
            End If

        Catch ex As Exception

        End Try
    End Sub


    Protected Sub grdv_QuotationFollowUp_HtmlRowCreated(sender As Object, e As ASPxGridViewTableRowEventArgs) Handles grdv_QuotationFollowUp.HtmlRowCreated
        Try

            Dim grdv_QuotationFollowUp As ASPxGridView
            grdv_QuotationFollowUp = CType(sender, ASPxGridView)
            If e.RowType = GridViewRowType.Data Then
                Dim aEscalate As ASPxHyperLink = grdv_QuotationFollowUp.FindRowCellTemplateControl(e.VisibleIndex, grdv_QuotationFollowUp.Columns("Escalate"), "lnkUrl")
                Dim aFeedBack As ASPxHyperLink = grdv_QuotationFollowUp.FindRowCellTemplateControl(e.VisibleIndex, grdv_QuotationFollowUp.Columns("Feedback"), "LinkFeedBack")
                Dim aCompletion As ASPxHyperLink = grdv_QuotationFollowUp.FindRowCellTemplateControl(e.VisibleIndex, grdv_QuotationFollowUp.Columns("Completion"), "lnkCompletion")
                Dim View As ASPxHyperLink = grdv_QuotationFollowUp.FindRowCellTemplateControl(e.VisibleIndex, grdv_QuotationFollowUp.Columns("View"), "lnkPdf")

                If Not aFeedBack Is Nothing Then
                    If hidFeedBackRights.Value = 1 Then

                        Dim FeedBackUrl As String = String.Format("../Reports/Quotation_FeedBack.aspx?QuotationID=" & e.GetValue("QuotationID") & "&QDate=" & e.GetValue("QDate"))
                        aFeedBack.NavigateUrl = "javascript:void(0);"
                        aFeedBack.ClientSideEvents.Click = String.Format("function(s, e) {{ OnMoreInfoClickFeed('{0}'); }}", FeedBackUrl)
                        Me.ClientScript.RegisterStartupScript(Me.GetType(), "width", "<script language='javascript'>setPopupWidth();</script>")
                    Else
                        aFeedBack.Enabled = False
                    End If
                End If

                If Not aEscalate Is Nothing Then
                    If HidEscalateRights.Value = 1 Then
                        Dim contentUrl As String = String.Format("../Reports/QuotationEscalate.aspx?QuotationID=" & e.GetValue("QuotationID") & "&QDate=" & e.GetValue("QDate"))
                        aEscalate.NavigateUrl = "javascript:void(0);"
                        aEscalate.ClientSideEvents.Click = String.Format("function(s, e) {{ OnMoreInfoClick('{0}'); }}", contentUrl)
                    Else
                        aEscalate.Enabled = False
                    End If
                End If

                If Not aCompletion Is Nothing Then
                    If hidCompletionRights.Value = 1 Then
                        Dim CompletionUrl As String = String.Format("../Reports/Completion_Quotation.aspx?QuotationID=" & e.GetValue("QuotationID") & "&QDate=" & e.GetValue("QDate"))
                        aCompletion.NavigateUrl = "javascript:void(0);"
                        aCompletion.ClientSideEvents.Click = String.Format("function(s, e) {{ OnMoreInfoClickcomp('{0}'); }}", CompletionUrl)
                    Else
                        aCompletion.Enabled = False
                    End If
                End If

                ' Template controls don't exist during Export (grid is rendered by the exporter),
                ' so FindRowCellTemplateControl returns Nothing → guard like the other links.
                If Not View Is Nothing Then
                    Dim viewUrl As String = String.Format("RP_QuotationPDF.aspx?ID=" & e.GetValue("QuotationID") & "&IsGST=" & e.GetValue("IsGST"))
                    View.NavigateUrl = viewUrl
                End If
            End If

        Catch ex As Exception
        End Try
    End Sub

    Private Sub SetDefaultDate()
        'Dim dtTodayDate As Date
        'dtTodayDate = dbac.fn_LocalDt(Session("offset"))

        'If dtTodayDate >= hidFinStartDate.Value And dtTodayDate <= hidFinEndDate.Value Then
        '    txtDateTo.Value = Format(dtTodayDate, "dd-MMM-yyyy")
        '    hidDefaultEndDate.Value = Format(dtTodayDate, "dd-MMM-yyyy")
        'Else
        '    txtDateTo.Value = hidFinEndDate.Value
        '    hidDefaultEndDate.Value = hidFinEndDate.Value
        'End If
    End Sub

    'Protected Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
    '    'txtDateFrom.Value = hidFinStartDate.Value
    '    txtDateTo.Value = hidDefaultEndDate.Value
    '    txtDateFrom.Value = ""
    '    'uplFilter.Update()
    '    grdv_QuotationFollowUp.FilterEnabled = False
    '    grdv_QuotationFollowUp.DetailRows.CollapseAllRows()
    '    grdv_QuotationFollowUp.FilterExpression = String.Empty
    '    grdv_QuotationFollowUp.ClearSort()
    '    grdv_QuotationFollowUp.PageIndex = 0

    '    grdv_QuotationFollowUp.PageIndex = 0

    '    For i = 0 To grdv_QuotationFollowUp.Columns.Count - 1
    '        grdv_QuotationFollowUp.Columns(i).Visible = True
    '        grdv_QuotationFollowUp.Columns(i).VisibleIndex = i
    '    Next

    '    grdv_QuotationFollowUp.DataSourceID = ""
    '    grdv_QuotationFollowUp.DataSource = Nothing
    '    grdv_QuotationFollowUp.DataBind()
    '    UpnlgrdMaster.Update()
    'End Sub

    Private Sub sale_Load()
        'If (Session("isSupervisor") = False) Then
        '    If hidModuleApproved.Value = 1 Then
        '        SqlDataSource1.SelectParameters("InchargeID").DefaultValue = 0
        '    Else
        '        SqlDataSource1.SelectParameters("InchargeID").DefaultValue = Session("empid")
        '    End If
        'Else
        '    SqlDataSource1.SelectParameters("InchargeID").DefaultValue = 0
        'End If
        'SqlDataSource1.SelectParameters("BranchID").DefaultValue = Session("BranchID")
        'SqlDataSource1.SelectParameters("FollowUpDateFrom").DefaultValue = IIf(txtDateFrom.Value = "", 0, txtDateFrom.Value)
        'SqlDataSource1.SelectParameters("FollowUpDateTo").DefaultValue = IIf(txtDateTo.Value = "", 0, txtDateTo.Value)
        ''SqlDataSource1.SelectParameters("ApprovedStatus").DefaultValue = cboApprovalStatus.SelectedValue

        'SqlDataSource1.DataBind()
        'If (Session("isSupervisor") = False) Then
        '    If hidModuleApproved.Value = 1 Then
        '        grdv_QuotationFollowUp.Columns(2).Visible = True
        '    Else
        '        grdv_QuotationFollowUp.Columns(2).Visible = False
        '    End If
        'Else
        '    grdv_QuotationFollowUp.Columns(2).Visible = True
        'End If
        'If hidSupervisor.Value = 1 Or hidModuleApproved.Value = 1 Then
        '    grdv_QuotationFollowUp.Columns(16).Visible = True
        'Else
        '    grdv_QuotationFollowUp.Columns(16).Visible = False
        'End If
        'If hidSupervisor.Value = 1 Or HidEscalateRights.Value = 1 Then
        '    grdv_QuotationFollowUp.Columns(15).Visible = True
        'Else
        '    grdv_QuotationFollowUp.Columns(15).Visible = False
        'End If
        'If hidSupervisor.Value = 1 Or hidFeedBackRights.Value = 1 Then
        '    grdv_QuotationFollowUp.Columns(14).Visible = True
        'Else
        '    grdv_QuotationFollowUp.Columns(14).Visible = False
        'End If
        'grdv_QuotationFollowUp.DataSource = grdv_QuotationFollowUp
        'grdv_QuotationFollowUp.DataBind()
        Try
            Session("DS_QFR") = Nothing

            Dim StrParam As String = ""

            'StrParam &= dbac.fn_concat("FollowUpDateFrom", EnumDbtype.DbTypeDBDate, txtDateFrom.Value, 1)
            'StrParam &= dbac.fn_concat("FollowUpDateTo", EnumDbtype.DbTypeDBDate, txtDateTo.Value, 0)
            Dim strSQL As String = ""

            If (Session("isSupervisor") = False) Then
                If hidModuleApproved.Value = 1 Then
                    StrParam = dbac.fn_concat("FollowupExecutiveID", EnumDbtype.DbTypeInteger, 0, 0)
                Else
                    StrParam = dbac.fn_concat("FollowupExecutiveID", EnumDbtype.DbTypeInteger, Session("empid"), 0)
                End If
            Else
                StrParam = dbac.fn_concat("FollowupExecutiveID", EnumDbtype.DbTypeInteger, 0, 0)
            End If

            'DSMain = dbac.fn_sp_DataSet("USP_00074_S_QuotationFollowUpHistory", StrParam)
            DSMain = dbac.fn_sp_DataSet("USP_00074_S_QuotationFollowUpHistoryNew", StrParam)
            'dbac.fn_ReportDataSet(strSQL, StrParam, DSMain, "aSR", 500)
            If Not DSMain Is Nothing Then
                If DSMain.Tables.Count > 0 Then
                    Session("DS_QFR") = DSMain
                End If
            End If
            If Not Session("DS_QFR") Is Nothing Then
                sb_LoadReport()
            End If
        Catch ex As Exception
        End Try

        'Dim DS1 As New DataSet
        'Dim strparam1 As String
        'strparam1 = dbac.fn_concat("QuotationID", EnumDbtype.DbTypeInteger, "", 0)
        'Dim strSQL1 As String = ""
        'strSQL1 = "USP_00080_S_QuotationFollowUpandEscalateHistory"

        'dbac.fn_ReportDataSet(strSQL1, strparam1, DS1, "a1SR", 500)



    End Sub

    'Protected Sub btn_Search_Click(sender As Object, e As EventArgs) Handles btn_Search.Click
    '    sale_Load()


    '    grdv_QuotationFollowUp.ClearSort()
    '    grdv_QuotationFollowUp.FilterExpression = ""
    '    grdv_QuotationFollowUp.FilterExpression = String.Empty
    '    grdv_QuotationFollowUp.DetailRows.CollapseAllRows()
    '    grdv_QuotationFollowUp.PageIndex = 0

    '    For i = 0 To grdv_QuotationFollowUp.Columns.Count - 1
    '        grdv_QuotationFollowUp.Columns(i).Visible = True
    '        grdv_QuotationFollowUp.FilterExpression = ""
    '        grdv_QuotationFollowUp.Columns(i).VisibleIndex = i
    '    Next
    '    UpnlgrdMaster.Update()
    '    If Not Page.IsPostBack Then
    '        For Each column As GridViewColumn In grdv_QuotationFollowUp.Columns
    '            Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
    '            If col IsNot Nothing Then
    '                For inti As Integer = 0 To grdv_QuotationFollowUp.VisibleRowCount - 1
    '                    Dim value As Object = grdv_QuotationFollowUp.GetRowValues(inti, col.FieldName)
    '                    If value IsNot Nothing Then
    '                        If Not TypeOf value Is DBNull Then
    '                            If TypeOf value Is String Then
    '                                col.Settings.AutoFilterCondition = AutoFilterCondition.Contains
    '                                Exit For
    '                            Else
    '                                Exit For
    '                            End If
    '                        End If
    '                    Else
    '                        Exit For
    '                    End If
    '                Next
    '            End If
    '        Next
    '    End If

    '    'sb_LoadReport()
    'End Sub

    Private Sub sb_LoadReport()
        Try
            If Not Session("DS_QFR") Is Nothing Then
                SB_ColumnsAligns()
                grdv_QuotationFollowUp.DataSource = Session("DS_QFR")
                grdv_QuotationFollowUp.DataBind()
            End If
        Catch ex As Exception
        End Try
    End Sub
    Private Sub SB_ColumnsAligns()
        Try
            If Not Page.IsPostBack Then
                'If grdv_QuotationFollowUp.VisibleRowCount > 0 Then
                If Not Session("DS_QFR") Is Nothing Then
                    Dim TempDs As New DataSet()
                    TempDs = Session("DS_QFR")
                    Dim alw As Integer = 0
                    ' Property (pivot) columns go right after Quotation Date, in the SP's order.
                    ' Fallback: end of grid if QDate isn't found.
                    Dim insertAt As Integer = -1
                    For Each gc As GridViewColumn In grdv_QuotationFollowUp.Columns
                        Dim dc As GridViewDataColumn = TryCast(gc, GridViewDataColumn)
                        If dc IsNot Nothing AndAlso dc.FieldName = "QDate" Then
                            insertAt = dc.VisibleIndex + 1
                            Exit For
                        End If
                    Next
                    For Each column As DataColumn In TempDs.Tables(0).Columns
                        If Not column.ColumnName = "ColorFlag" AndAlso Not column.ColumnName = "FollowupIncharge" AndAlso Not column.ColumnName = "FollowUpDate" AndAlso Not column.ColumnName = "MarketingExecutive" _
                            AndAlso Not column.ColumnName = "Customer" AndAlso Not column.ColumnName = "BillReference" AndAlso Not column.ColumnName = "QDate" AndAlso Not column.ColumnName = "Reference" _
                            AndAlso Not column.ColumnName = "CustomerIncharge" AndAlso Not column.ColumnName = "TotalAmount" AndAlso Not column.ColumnName = "Competition" AndAlso Not column.ColumnName = "Feedback" _
                            AndAlso Not column.ColumnName = "Escalate" AndAlso Not column.ColumnName = "Completion" AndAlso Not column.ColumnName = "View" AndAlso Not column.ColumnName = "LastFeedBackDate" _
                            AndAlso Not column.ColumnName = "LastFollowupStatus" AndAlso Not column.ColumnName = "LastFollowupInc" AndAlso Not column.ColumnName = "FollowupRemarks" AndAlso Not column.ColumnName = "CustStatus" _
                            AndAlso Not column.ColumnName = "CustomerRemarks" AndAlso Not column.ColumnName = "OrderExpectedDate" _
                            AndAlso Not column.ColumnName = "year" AndAlso Not column.ColumnName = "FollowupInchargeID" AndAlso Not column.ColumnName = "QuotationID" AndAlso Not column.ColumnName = "IsGST" Then

                            alw = 0

                            For Each grdcol As DevExpress.Web.GridViewDataColumn In grdv_QuotationFollowUp.Columns
                                If grdcol.FieldName = column.ColumnName Then
                                    alw = 1
                                    Exit For
                                Else
                                    alw = 0
                                End If
                            Next
                            If alw <> 1 Then
                                Dim colNew As GridViewDataTextColumn = New GridViewDataTextColumn()
                                colNew.Caption = column.ColumnName
                                colNew.FieldName = column.ColumnName
                                colNew.Width = 150
                                colNew.HeaderStyle.HorizontalAlign = HorizontalAlign.Center
                                colNew.CellStyle.HorizontalAlign = HorizontalAlign.Left
                                colNew.Settings.AutoFilterCondition = AutoFilterCondition.Contains
                                colNew.Settings.AllowEllipsisInText = DevExpress.Utils.DefaultBoolean.True
                                grdv_QuotationFollowUp.Columns.Add(colNew)
                                ' Set VisibleIndex AFTER Add so the grid re-orders: the column is inserted
                                ' at that position and the fixed columns after it shift right.
                                If insertAt >= 0 Then
                                    colNew.VisibleIndex = insertAt
                                    insertAt += 1
                                Else
                                    colNew.VisibleIndex = grdv_QuotationFollowUp.VisibleColumns.Count
                                End If
                            End If
                        End If
                    Next

                End If
                'End If
            End If
            
            'If Not grdv_QuotationFollowUp.Columns("ColorFlag") Is Nothing Then
            '    grdv_QuotationFollowUp.Columns("ColorFlag").Width = 0
            '    grdv_QuotationFollowUp.Columns("ColorFlag").VisibleIndex = 0
            'End If
            'If Not grdv_QuotationFollowUp.Columns("FollowupIncharge") Is Nothing Then
            '    grdv_QuotationFollowUp.Columns("FollowupIncharge").Width = 150
            '    grdv_QuotationFollowUp.Columns("FollowupIncharge").VisibleIndex = 1
            '    grdv_QuotationFollowUp.Columns("FollowupIncharge").Caption = "Followup Incharge"
            '    grdv_QuotationFollowUp.Columns("FollowupIncharge").HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    grdv_QuotationFollowUp.Columns("FollowupIncharge").CellStyle.HorizontalAlign = HorizontalAlign.Left
            'End If
            'If Not grdv_QuotationFollowUp.Columns("FollowUpDate") Is Nothing Then
            '    grdv_QuotationFollowUp.Columns("FollowUpDate").Width = 120
            '    grdv_QuotationFollowUp.Columns("FollowUpDate").VisibleIndex = 2
            '    grdv_QuotationFollowUp.Columns("FollowUpDate").Caption = "FollowUp Date"
            '    grdv_QuotationFollowUp.Columns("FollowUpDate").HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    grdv_QuotationFollowUp.Columns("FollowUpDate").CellStyle.HorizontalAlign = HorizontalAlign.Center
            'End If
            'If Not grdv_QuotationFollowUp.Columns("MarketingExecutive") Is Nothing Then
            '    grdv_QuotationFollowUp.Columns("MarketingExecutive").Width = 155
            '    grdv_QuotationFollowUp.Columns("MarketingExecutive").VisibleIndex = 3
            '    grdv_QuotationFollowUp.Columns("MarketingExecutive").Caption = "Sales Executive"
            '    grdv_QuotationFollowUp.Columns("MarketingExecutive").HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    grdv_QuotationFollowUp.Columns("MarketingExecutive").CellStyle.HorizontalAlign = HorizontalAlign.Left
            'End If
            'If Not grdv_QuotationFollowUp.Columns("Customer") Is Nothing Then
            '    grdv_QuotationFollowUp.Columns("Customer").Width = 200
            '    grdv_QuotationFollowUp.Columns("Customer").VisibleIndex = 4
            '    grdv_QuotationFollowUp.Columns("Customer").HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    grdv_QuotationFollowUp.Columns("Customer").CellStyle.HorizontalAlign = HorizontalAlign.Left
            'End If
            'If Not grdv_QuotationFollowUp.Columns("BillReference") Is Nothing Then
            '    grdv_QuotationFollowUp.Columns("BillReference").Width = 120
            '    grdv_QuotationFollowUp.Columns("BillReference").VisibleIndex = 5
            '    grdv_QuotationFollowUp.Columns("BillReference").Caption = "Quotation No"
            '    grdv_QuotationFollowUp.Columns("BillReference").HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    grdv_QuotationFollowUp.Columns("BillReference").CellStyle.HorizontalAlign = HorizontalAlign.Center
            'End If
            'If Not grdv_QuotationFollowUp.Columns("QDate") Is Nothing Then
            '    grdv_QuotationFollowUp.Columns("QDate").Width = 130
            '    grdv_QuotationFollowUp.Columns("QDate").VisibleIndex = 6
            '    grdv_QuotationFollowUp.Columns("QDate").Caption = "Quotation Date"
            '    grdv_QuotationFollowUp.Columns("QDate").HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    grdv_QuotationFollowUp.Columns("QDate").CellStyle.HorizontalAlign = HorizontalAlign.Center
            'End If
            'If Not grdv_QuotationFollowUp.Columns("Reference") Is Nothing Then
            '    grdv_QuotationFollowUp.Columns("Reference").Width = 200
            '    grdv_QuotationFollowUp.Columns("Reference").VisibleIndex = 7
            '    grdv_QuotationFollowUp.Columns("Reference").Caption = "Quotation Reference"
            '    grdv_QuotationFollowUp.Columns("Reference").HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    grdv_QuotationFollowUp.Columns("Reference").CellStyle.HorizontalAlign = HorizontalAlign.Left
            'End If
            'If Not grdv_QuotationFollowUp.Columns("CustomerIncharge") Is Nothing Then
            '    grdv_QuotationFollowUp.Columns("CustomerIncharge").Width = 200
            '    grdv_QuotationFollowUp.Columns("CustomerIncharge").VisibleIndex = 8
            '    grdv_QuotationFollowUp.Columns("CustomerIncharge").Caption = ""
            '    grdv_QuotationFollowUp.Columns("CustomerIncharge").HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    grdv_QuotationFollowUp.Columns("CustomerIncharge").CellStyle.HorizontalAlign = HorizontalAlign.Left
            'End If
            'If Not grdv_QuotationFollowUp.Columns("TotalAmount") Is Nothing Then
            '    grdv_QuotationFollowUp.Columns("TotalAmount").Width = 150
            '    grdv_QuotationFollowUp.Columns("TotalAmount").VisibleIndex = 9
            '    grdv_QuotationFollowUp.Columns("TotalAmount").Caption = "Total Amount"
            '    grdv_QuotationFollowUp.Columns("TotalAmount").HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    grdv_QuotationFollowUp.Columns("TotalAmount").CellStyle.HorizontalAlign = HorizontalAlign.Left
            'End If
            'If Not grdv_QuotationFollowUp.Columns("Competition") Is Nothing Then
            '    grdv_QuotationFollowUp.Columns("Competition").Width = 100
            '    grdv_QuotationFollowUp.Columns("Competition").VisibleIndex = 10
            '    grdv_QuotationFollowUp.Columns("Competition").Caption = "Competitors"
            '    grdv_QuotationFollowUp.Columns("Competition").HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    grdv_QuotationFollowUp.Columns("Competition").CellStyle.HorizontalAlign = HorizontalAlign.Left
            'End If
            'If Not grdv_QuotationFollowUp.Columns("Feedback") Is Nothing Then
            '    grdv_QuotationFollowUp.Columns("Feedback").Width = 100
            '    grdv_QuotationFollowUp.Columns("Feedback").VisibleIndex = 11
            '    grdv_QuotationFollowUp.Columns("Feedback").Caption = "Feedback"
            '    grdv_QuotationFollowUp.Columns("Feedback").HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    grdv_QuotationFollowUp.Columns("Feedback").CellStyle.HorizontalAlign = HorizontalAlign.Center
            'End If
            'If Not grdv_QuotationFollowUp.Columns("Escalate") Is Nothing Then
            '    grdv_QuotationFollowUp.Columns("Escalate").Width = 100
            '    grdv_QuotationFollowUp.Columns("Escalate").VisibleIndex = 12
            '    grdv_QuotationFollowUp.Columns("Escalate").Caption = "Escalate"
            '    grdv_QuotationFollowUp.Columns("Escalate").HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    grdv_QuotationFollowUp.Columns("Escalate").CellStyle.HorizontalAlign = HorizontalAlign.Center
            'End If
            'If Not grdv_QuotationFollowUp.Columns("Completion") Is Nothing Then
            '    grdv_QuotationFollowUp.Columns("Completion").Width = 100
            '    grdv_QuotationFollowUp.Columns("Completion").VisibleIndex = 13
            '    grdv_QuotationFollowUp.Columns("Completion").Caption = "Completion"
            '    grdv_QuotationFollowUp.Columns("Completion").HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    grdv_QuotationFollowUp.Columns("Completion").CellStyle.HorizontalAlign = HorizontalAlign.Center
            'End If
            'If Not grdv_QuotationFollowUp.Columns("View") Is Nothing Then
            '    grdv_QuotationFollowUp.Columns("View").Width = 70
            '    grdv_QuotationFollowUp.Columns("View").VisibleIndex = 14
            '    grdv_QuotationFollowUp.Columns("View").Caption = "View"
            '    grdv_QuotationFollowUp.Columns("View").HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    grdv_QuotationFollowUp.Columns("View").CellStyle.HorizontalAlign = HorizontalAlign.Center
            'End If
            'If Not grdv_QuotationFollowUp.Columns("LastFeedBackDate") Is Nothing Then
            '    grdv_QuotationFollowUp.Columns("LastFeedBackDate").Width = 160
            '    grdv_QuotationFollowUp.Columns("LastFeedBackDate").VisibleIndex = 15
            '    grdv_QuotationFollowUp.Columns("LastFeedBackDate").Caption = "Last FeedBack Date"
            '    grdv_QuotationFollowUp.Columns("LastFeedBackDate").HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    grdv_QuotationFollowUp.Columns("LastFeedBackDate").CellStyle.HorizontalAlign = HorizontalAlign.Center
            'End If
            'If Not grdv_QuotationFollowUp.Columns("LastFollowupStatus") Is Nothing Then
            '    grdv_QuotationFollowUp.Columns("LastFollowupStatus").Width = 160
            '    grdv_QuotationFollowUp.Columns("LastFollowupStatus").VisibleIndex = 16
            '    grdv_QuotationFollowUp.Columns("LastFollowupStatus").Caption = "Last Followup Status"
            '    grdv_QuotationFollowUp.Columns("LastFollowupStatus").HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    grdv_QuotationFollowUp.Columns("LastFollowupStatus").CellStyle.HorizontalAlign = HorizontalAlign.Center
            'End If
            'If Not grdv_QuotationFollowUp.Columns("LastFollowupInc") Is Nothing Then
            '    grdv_QuotationFollowUp.Columns("LastFollowupInc").Width = 175
            '    grdv_QuotationFollowUp.Columns("LastFollowupInc").VisibleIndex = 17
            '    grdv_QuotationFollowUp.Columns("LastFollowupInc").Caption = "Last FollowUp Incharge"
            '    grdv_QuotationFollowUp.Columns("LastFollowupInc").HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    grdv_QuotationFollowUp.Columns("LastFollowupInc").CellStyle.HorizontalAlign = HorizontalAlign.Left
            'End If
            'If Not grdv_QuotationFollowUp.Columns("FollowupRemarks") Is Nothing Then
            '    grdv_QuotationFollowUp.Columns("FollowupRemarks").Width = 170
            '    grdv_QuotationFollowUp.Columns("FollowupRemarks").VisibleIndex = 18
            '    grdv_QuotationFollowUp.Columns("FollowupRemarks").Caption = "Last FollowUp Remarks"
            '    grdv_QuotationFollowUp.Columns("FollowupRemarks").HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    grdv_QuotationFollowUp.Columns("FollowupRemarks").CellStyle.HorizontalAlign = HorizontalAlign.Left
            'End If
            'If Not grdv_QuotationFollowUp.Columns("CustStatus") Is Nothing Then
            '    grdv_QuotationFollowUp.Columns("CustStatus").Width = 165
            '    grdv_QuotationFollowUp.Columns("CustStatus").VisibleIndex = 19
            '    grdv_QuotationFollowUp.Columns("CustStatus").Caption = "Last Customer Status"
            '    grdv_QuotationFollowUp.Columns("CustStatus").HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    grdv_QuotationFollowUp.Columns("CustStatus").CellStyle.HorizontalAlign = HorizontalAlign.Left
            'End If
            'If Not grdv_QuotationFollowUp.Columns("CustomerRemarks") Is Nothing Then
            '    grdv_QuotationFollowUp.Columns("CustomerRemarks").Width = 180
            '    grdv_QuotationFollowUp.Columns("CustomerRemarks").VisibleIndex = 20
            '    grdv_QuotationFollowUp.Columns("CustomerRemarks").Caption = "Last Customer FeedBack"
            '    grdv_QuotationFollowUp.Columns("CustomerRemarks").HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    grdv_QuotationFollowUp.Columns("CustomerRemarks").CellStyle.HorizontalAlign = HorizontalAlign.Left
            'End If
            'If Not grdv_QuotationFollowUp.Columns("OrderExpectedDate") Is Nothing Then
            '    grdv_QuotationFollowUp.Columns("OrderExpectedDate").Width = 155
            '    grdv_QuotationFollowUp.Columns("OrderExpectedDate").VisibleIndex = 21
            '    grdv_QuotationFollowUp.Columns("OrderExpectedDate").Caption = "Order Expected Date"
            '    grdv_QuotationFollowUp.Columns("OrderExpectedDate").HeaderStyle.HorizontalAlign = HorizontalAlign.Center
            '    grdv_QuotationFollowUp.Columns("OrderExpectedDate").CellStyle.HorizontalAlign = HorizontalAlign.Center
            'End If
        Catch ex As Exception

        End Try
    End Sub
    Protected Sub grdv_QuotationFollowUp_SummaryDisplayText(sender As Object, e As ASPxGridViewSummaryDisplayTextEventArgs) Handles grdv_QuotationFollowUp.SummaryDisplayText
        Dim HiIn As CultureInfo = New CultureInfo("HI-In")
        Try
            If e.Item.FieldName <> "TotalAmount" Then Exit Sub

            ' e.Value is Nothing (not DBNull) when no rows are in the summary,
            ' e.g. a filter that matches nothing / empty page → treat as zero.
            If e.Value Is Nothing OrElse e.Value Is DBNull.Value Then
                e.Text = "0.00"
                Exit Sub
            End If

            Dim Price As Decimal
            If Not Decimal.TryParse(e.Value.ToString(), Price) Then Exit Sub
            ' Indian grouping (12,34,567.89), always 2 decimals
            e.Text = Price.ToString("#,##0.00", HiIn)
        Catch ex As Exception
        End Try
    End Sub
End Class
