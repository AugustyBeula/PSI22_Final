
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

Partial Class FA_Reports_RP_CollectionFollowup
    Inherits System.Web.UI.Page
    Dim conStr As String = ConfigurationManager.AppSettings("ConnectionInfo").ToString
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim strcon As String = ConfigurationManager.AppSettings("sqlConnection")
    Dim ds As New DataSet
    Dim colorflag As String = ""
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            lblStrErr.Text = ""
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            If Not Session("FinYear") Is Nothing Then
                'hidFinStartDate.Value = Format(DateSerial(Session("FinYear"), 4, 1), "dd-MMM-yyyy")
                'hidFinEndDate.Value = Format(DateSerial(Session("FinYear") + 1, 3, 31), "dd-MMM-yyyy")
                hidCurDate.Value = dbac.fn_LocalDt(Session("timeoffset"))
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
            End If
            'Dim astrData As New ArrayList
            'Dim astrSql As New ArrayList
            'Dim astrNme As New ArrayList
            'astrSql.Add("USP_00057_S_UserRloe")
            'strparam = dbac.fn_concat("EmpId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("empid"), 0)
            'astrData.Add(strparam)
            'astrNme.Add("UserRole") 'Issupervissor

            'astrSql.Add("RP_10078_S_ModuleRights")
            'strparam = dbac.fn_concat("EmpId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("empid"), 0)
            'astrData.Add(strparam)
            'astrNme.Add("ModuleRights") 'Get Sales Approval

            'astrSql.Add("RP_10079_S_FeedBackModuleRights")
            'strparam = dbac.fn_concat("EmpId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("empid"), 0)
            'astrData.Add(strparam)
            'astrNme.Add("ModuleRightsFeedBack") 'Get FeedBack Rights

            'astrSql.Add("RP_10080_S_EscalateModuleRights")
            'strparam = dbac.fn_concat("EmpId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("empid"), 0)
            'astrData.Add(strparam)
            'astrNme.Add("ModuleRightsEscalate") 'Get Escalate Rights

            'ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

            'If Not ds Is Nothing Then
            '    If ds.Tables.Count > 0 Then
            '        If (Session("isSupervisor") = False) Then
            '            If ds.Tables("ModuleRights").Rows.Count > 0 Then
            '                hidModuleApproved.Value = ds.Tables("ModuleRights").Rows(0)("approval")
            '            Else
            '                hidModuleApproved.Value = 0
            '            End If
            '            If ds.Tables("UserRole").Rows.Count > 0 Then
            '                hidSupervisor.Value = ds.Tables("UserRole").Rows(0)("IsSupervisor")
            '            Else
            '                hidSupervisor.Value = 0
            '            End If
            '            If ds.Tables("ModuleRightsFeedBack").Rows.Count > 0 Then
            '                hidFeedBackRights.Value = ds.Tables("ModuleRightsFeedBack").Rows(0)("Report")
            '            Else
            '                hidFeedBackRights.Value = 0
            '            End If
            '            If ds.Tables("ModuleRightsEscalate").Rows.Count > 0 Then
            '                HidEscalateRights.Value = ds.Tables("ModuleRightsEscalate").Rows(0)("Report")
            '            Else
            '                HidEscalateRights.Value = 0
            '            End If
            '        Else
            '            hidModuleApproved.Value = 1
            '            hidSupervisor.Value = 1
            '            HidEscalateRights.Value = 1
            '            hidFeedBackRights.Value = 1
            '        End If
            '    End If
            'End If

            Me.RegisterStartupScript("test", "<script language='javascript'>RequestHandlerload();</script>")
            sale_Load()

            If Not Page.IsPostBack Then
                For Each column As GridViewColumn In grdv_CollectionFollowUp.Columns
                    Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                    If col IsNot Nothing Then
                        For inti As Integer = 0 To grdv_CollectionFollowUp.VisibleRowCount - 1
                            Dim value As Object = grdv_CollectionFollowUp.GetRowValues(inti, col.FieldName)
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
    Sub sb_ReportRights()
        Try

            Dim dsRights As New DataSet
            Dim ArSQL As New ArrayList
            Dim ArTblNm As New ArrayList
            Dim ArParam As New ArrayList
            Dim strParam As String = ""
            Dim hidEsclate As String = ""
            Dim hidFeedback As String = ""
            Dim hidApproval As String = ""

            ArTblNm.Add("Escalate")
            ArSQL.Add("SP_00261_S_UserRights")
            strParam = dbac.fn_concat("ModuleId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.Escalate, 1)
            strParam &= dbac.fn_concat("ExecutiveId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("empid"), 0)
            ArParam.Add(strParam)

            ArTblNm.Add("FeedBack")
            ArSQL.Add("SP_00261_S_UserRights")
            strParam = dbac.fn_concat("ModuleId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.FeedBack, 1)
            strParam &= dbac.fn_concat("ExecutiveId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("empid"), 0)
            ArParam.Add(strParam)

            ArTblNm.Add("Approval")
            ArSQL.Add("SP_00261_S_UserRights")
            strParam = dbac.fn_concat("ModuleId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.INVOICE, 1)
            strParam &= dbac.fn_concat("ExecutiveId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("empid"), 0)
            ArParam.Add(strParam)

            dsRights = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            hidEsclate = dbac.fn_Get2DTString(dsRights.Tables("Escalate"), dsRights.Tables("Escalate1"), dsRights.Tables("Escalate2"), Session("isSupervisor"))
            hidFeedback = dbac.fn_Get2DTString(dsRights.Tables("FeedBack"), dsRights.Tables("FeedBack1"), dsRights.Tables("FeedBack2"), Session("isSupervisor"))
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

    Public Sub sale_Load()
        If (Session("isSupervisor") = False) Then
            If hidModuleApproved.Value = 1 Then
                SQL_CollectionFollowUp.SelectParameters("InchargeID").DefaultValue = 0
            Else
                SQL_CollectionFollowUp.SelectParameters("InchargeID").DefaultValue = Session("empid")
            End If
        Else
            SQL_CollectionFollowUp.SelectParameters("InchargeID").DefaultValue = 0
        End If
        SQL_CollectionFollowUp.SelectParameters("BranchID").DefaultValue = Session("BranchID")
        SQL_CollectionFollowUp.SelectParameters("AgeRangeFrom").DefaultValue = IIf(txtAgeRangeFrom.Text = "", 0, txtAgeRangeFrom.Text)
        SQL_CollectionFollowUp.SelectParameters("AgeRangeTo").DefaultValue = IIf(txtAgeRangeTo.Text = "", 0, txtAgeRangeTo.Text)
        SQL_CollectionFollowUp.SelectParameters("ApprovedStatus").DefaultValue = cboApprovalStatus.SelectedValue

        'SQL_CollectionFollowUp.DataBind()
        If (Session("isSupervisor") = False) Then
            If hidModuleApproved.Value = 1 Then
                grdv_CollectionFollowUp.Columns(2).Visible = True
            Else
                grdv_CollectionFollowUp.Columns(2).Visible = False
            End If
        Else
            grdv_CollectionFollowUp.Columns(2).Visible = True
        End If
        If hidSupervisor.Value = 1 Or hidModuleApproved.Value = 1 Then
            grdv_CollectionFollowUp.Columns(16).Visible = True
        Else
            grdv_CollectionFollowUp.Columns(16).Visible = False
        End If
        If hidSupervisor.Value = 1 Or HidEscalateRights.Value = 1 Then
            grdv_CollectionFollowUp.Columns(15).Visible = True
        Else
            grdv_CollectionFollowUp.Columns(15).Visible = False
        End If
        If hidSupervisor.Value = 1 Or hidFeedBackRights.Value = 1 Then
            grdv_CollectionFollowUp.Columns(14).Visible = True
        Else
            grdv_CollectionFollowUp.Columns(14).Visible = False
        End If
        'grdv_CollectionFollowUp.DataSource = SQL_CollectionFollowUp
        grdv_CollectionFollowUp.DataBind()
    End Sub
    Public Sub grdv_CollectionFollowUpContacts(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim grdv_CollectionFollowUpContacts As ASPxGridView
        grdv_CollectionFollowUpContacts = CType(sender, ASPxGridView)
        Dim SaleID As String
        SaleID = (grdv_CollectionFollowUpContacts.GetMasterRowKeyValue)
        SQL_grdv_CollectionFollowUpContacts.SelectParameters("SaleID").DefaultValue = SaleID

    End Sub
    Public Sub grdv_CollectionFollowUpCollectionPlan(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim grdv_CollectionPlan As ASPxGridView
        grdv_CollectionPlan = CType(sender, ASPxGridView)
        Dim SaleID As String
        SaleID = (grdv_CollectionPlan.GetMasterRowKeyValue)
        SQL_grdv_CollectionFollowUpCollectionPlan.SelectParameters("SaleID").DefaultValue = SaleID

    End Sub
    Public Sub grdv_CollectionPlanFollowupHistory(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim grdv_CollectionPlanFollowupHistory As ASPxGridView
        grdv_CollectionPlanFollowupHistory = CType(sender, ASPxGridView)
        Dim SaleID As String
        SaleID = (grdv_CollectionPlanFollowupHistory.GetMasterRowKeyValue)
        SQL_grdv_CollectionPlanFollowupHistory.SelectParameters("SaleID").DefaultValue = SaleID

    End Sub
    Protected Sub btnExport_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnExport.Click
        Try

            grdv_CollectionFollowUp.Columns.Remove(grdv_CollectionFollowUp.Columns("ColorFlag"))
            grdv_CollectionFollowUp.Columns.Remove((grdv_CollectionFollowUp.Columns("View Ledger")))
            grdv_CollectionFollowUp.Columns.Remove(grdv_CollectionFollowUp.Columns("Feedback"))
            grdv_CollectionFollowUp.Columns.Remove(grdv_CollectionFollowUp.Columns("Escalate"))
            grdv_CollectionFollowUp.Columns.Remove(grdv_CollectionFollowUp.Columns("Replan"))


            If ddlMode.SelectedValue = 0 Then
                grdv_CollectionFollowUp.SettingsDetail.ExportMode = DevExpress.Web.GridViewDetailExportMode.None
            ElseIf ddlMode.SelectedValue = 1 Then
                grdv_CollectionFollowUp.SettingsDetail.ExportMode = DevExpress.Web.GridViewDetailExportMode.All
            End If

            If ddlType.SelectedValue = 0 Then
                GridExport.Landscape = True
                GridExport.PageHeader.Font.Size = 18
                GridExport.PageHeader.Center = "COLLECTION FOLLOWUP IN HAND REPORT"
                'GridExport.PageHeader.Right = String.Format("{0}  {1}", DateTime.Now.ToString("dd-MMM-yyyy"), DateTime.Now.ToString(" h:mm tt"))
                'GridExport.PageFooter.Right = "[Page # of Pages #]"

                GridExport.WritePdfToResponse()
            ElseIf ddlType.SelectedValue = 1 Then
                GridExport.PageHeader.Font.Size = 18
                GridExport.PageHeader.Center = "COLLECTION FOLLOWUP IN HAND REPORT"
                GridExport.WriteXlsToResponse()
            End If

        Catch ex As Exception

        End Try

    End Sub
    'Protected Sub btnExport_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnExport.Load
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
    '        Dim StrProcedure As String

    '        StrProcedure = "SP_001_S_mCompanies"
    '        strparam = ""
    '        dsPrincipalAddr = dbac.fn_sp_DataSetTblNm(StrProcedure, strparam, "dsPrincipalAddr")

    '        If dsPrincipalAddr.Tables(0).Rows().Count > 0 Then
    '            If dsPrincipalAddr.Tables(0).Rows(0)("Name") <> "" Then
    '                strSubscriber &= dsPrincipalAddr.Tables(0).Rows(0)("Name")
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

    '        strReportName = "COLLECTION FOLLOWUP IN HAND REPORT" '"Consumption Statement"

    '        'Dim Str As String = ""
    '        'Str = "Mehala Mechines Pvt Ltd"
    '        'Dim St As String = ""
    '        'St += "Supplier Proforma Invoice Register Report"
    '        'gvExport_Proformainvoice.ReportHeader = True
    '        'gvExport_Proformainvoice.PageHeader.Font.Size = "8"
    '        Dim expVno As String
    '        expVno = ""

    '        'If txtDate.Value <> "" Then
    '        '    expVno &= "As On Date : " + txtDate.Value
    '        'End If

    '        Dim ReportHeader As String
    '        ReportHeader = "{\rtf1\ansi\ansicpg1252\deff0\deflang1033{\fonttbl{\f0\fnil\fcharset0 Times New Roman;}}\viewkind4\uc1\pard\qc\b\fs28 " & strSubscriber & "\fs32\par\b0\fs22 " & Strheading & "\par\fs10\par\b\fs24 " & strReportName & "\par\b0\fs20\par " & expVno & " \par\par}"
    '        GridExport.ReportHeader = ReportHeader

    '    Catch ex As Exception
    '    End Try
    'End Sub
    Protected Sub grdv_CollectionFollowUp_CustomColumnDisplayText(ByVal sender As Object, ByVal e As ASPxGridViewColumnDisplayTextEventArgs) Handles grdv_CollectionFollowUp.CustomColumnDisplayText
        Try
            Dim HiIn As CultureInfo = New CultureInfo("hi-In")
            If e.Column.Caption = "S.No" Then
                e.DisplayText = e.VisibleRowIndex.ToString() + 1
            End If
            If e.Value Is DBNull.Value Then
                If e.Column.FieldName = "BillAmount" Or e.Column.FieldName = "CollectedAmount" Or e.Column.FieldName = "BillBalance" Then
                End If
            Else
                If e.Column.FieldName = "BillAmount" Or e.Column.FieldName = "CollectedAmount" Or e.Column.FieldName = "BillBalance" Then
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

    Protected Sub grdv_CollectionFollowUp_CustomColumnSort(ByVal sender As Object, ByVal e As CustomColumnSortEventArgs) Handles grdv_CollectionFollowUp.CustomColumnSort
        Try
            If e.Column.FieldName = "FollowupDate" Then
                If e.SortOrder = DevExpress.Data.ColumnSortOrder.Ascending Then


                    Dim d1 As DateTime = CType(e.Value1, DateTime)
                    Dim d2 As DateTime = CType(e.Value2, DateTime)

                    If d1 = DateTime.MinValue AndAlso d2 <> DateTime.MinValue Then
                        e.Handled = True
                        e.Result = 1
                    ElseIf d2 = DateTime.MinValue AndAlso d1 <> DateTime.MinValue Then
                        e.Handled = True
                        e.Result = -1
                    End If
                End If

            End If
            If e.Column.FieldName = "FollowupDate" Then
                If e.SortOrder = DevExpress.Data.ColumnSortOrder.Descending Then


                    Dim d3 As DateTime = CType(e.Value2, DateTime)
                    Dim d4 As DateTime = CType(e.Value1, DateTime)

                    If d3 = DateTime.MinValue AndAlso d4 <> DateTime.MinValue Then
                        e.Handled = True
                        e.Result = 1
                    ElseIf d4 = DateTime.MinValue AndAlso d3 <> DateTime.MinValue Then
                        e.Handled = True
                        e.Result = -1
                    End If

                End If
            End If
            If e.Column.FieldName = "BillDueDate" Then
                If e.SortOrder = DevExpress.Data.ColumnSortOrder.Ascending Then


                    Dim d5 As DateTime = CType(e.Value1, DateTime)
                    Dim d6 As DateTime = CType(e.Value2, DateTime)

                    If d5 = DateTime.MinValue AndAlso d6 <> DateTime.MinValue Then
                        e.Handled = True
                        e.Result = 1
                    ElseIf d6 = DateTime.MinValue AndAlso d5 <> DateTime.MinValue Then
                        e.Handled = True
                        e.Result = -1
                    End If
                End If

            End If
            If e.Column.FieldName = "BillDueDate" Then
                If e.SortOrder = DevExpress.Data.ColumnSortOrder.Descending Then


                    Dim d7 As DateTime = CType(e.Value2, DateTime)
                    Dim d8 As DateTime = CType(e.Value1, DateTime)

                    If d7 = DateTime.MinValue AndAlso d8 <> DateTime.MinValue Then
                        e.Handled = True
                        e.Result = 1
                    ElseIf d8 = DateTime.MinValue AndAlso d7 <> DateTime.MinValue Then
                        e.Handled = True
                        e.Result = -1
                    End If

                End If
            End If
            If e.Column.FieldName = "LastFeedbackDate" Then
                If e.SortOrder = DevExpress.Data.ColumnSortOrder.Ascending Then


                    Dim d9 As DateTime = CType(e.Value1, DateTime)
                    Dim d10 As DateTime = CType(e.Value2, DateTime)

                    If d9 = DateTime.MinValue AndAlso d10 <> DateTime.MinValue Then
                        e.Handled = True
                        e.Result = 1
                    ElseIf d10 = DateTime.MinValue AndAlso d9 <> DateTime.MinValue Then
                        e.Handled = True
                        e.Result = -1
                    End If
                End If

            End If
            If e.Column.FieldName = "LastFeedbackDate" Then
                If e.SortOrder = DevExpress.Data.ColumnSortOrder.Descending Then


                    Dim d11 As DateTime = CType(e.Value2, DateTime)
                    Dim d12 As DateTime = CType(e.Value1, DateTime)

                    If d11 = DateTime.MinValue AndAlso d12 <> DateTime.MinValue Then
                        e.Handled = True
                        e.Result = 1
                    ElseIf d12 = DateTime.MinValue AndAlso d11 <> DateTime.MinValue Then
                        e.Handled = True
                        e.Result = -1
                    End If

                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub grdv_CollectionFollowUp_HtmlDataCellPrepared(ByVal sender As Object, ByVal e As ASPxGridViewTableDataCellEventArgs) Handles grdv_CollectionFollowUp.HtmlDataCellPrepared
        Try

            If e.DataColumn.FieldName = "ColorFlag" Then
                colorflag = e.GetValue("ColorFlag")

            End If


            If e.DataColumn.FieldName = "FollowupDate" Then
                If colorflag = "0" Then
                    e.Cell.ForeColor = System.Drawing.Color.Red
                ElseIf colorflag = "1" Then
                    e.Cell.ForeColor = System.Drawing.Color.Blue
                ElseIf colorflag = "2" Then
                    e.Cell.ForeColor = System.Drawing.Color.Green
                End If
            End If

            'If e.DataColumn.FieldName = "BillDueDate" Then
            '    If colorflag = "0" Then
            '        e.Cell.ForeColor = System.Drawing.Color.Red
            '    ElseIf colorflag = "1" Then
            '        e.Cell.ForeColor = System.Drawing.Color.Blue
            '    ElseIf colorflag = "2" Then
            '        e.Cell.ForeColor = System.Drawing.Color.Green
            '    End If
            'End If

            If e.DataColumn.FieldName = "BalanceDueDays" Then
                Dim isVisible As Object = grdv_CollectionFollowUp.GetRowValues(e.VisibleIndex, "BalanceDueDays")
                If isVisible = 0 Then
                    e.Cell.Text = ""
                End If
            End If

        Catch ex As Exception

        End Try
    End Sub


    Protected Sub grdv_CollectionFollowUp_HtmlRowCreated(ByVal sender As Object, ByVal e As ASPxGridViewTableRowEventArgs) Handles grdv_CollectionFollowUp.HtmlRowCreated
        Try

            Dim grdv_CollectionFollowUp As ASPxGridView
            grdv_CollectionFollowUp = CType(sender, ASPxGridView)
            If e.RowType = GridViewRowType.Data Then
                Dim aEscalate As ASPxHyperLink = grdv_CollectionFollowUp.FindRowCellTemplateControl(e.VisibleIndex, grdv_CollectionFollowUp.Columns("Escalate"), "lnkUrl")
                Dim aFeedBack As ASPxHyperLink = grdv_CollectionFollowUp.FindRowCellTemplateControl(e.VisibleIndex, grdv_CollectionFollowUp.Columns("FeedBack"), "LinkFeedBack")

                If Not aFeedBack Is Nothing Then
                    If hidFeedBackRights.Value = 1 Then
                        Dim FeedBackUrl As String = String.Format("FeedBack.aspx?SaleID=" & e.GetValue("SaleID") & "&LedgerName=" & e.GetValue("Ledger") & "&BillRef=" & e.GetValue("BillReference"))
                        aFeedBack.NavigateUrl = "javascript:void(0);"
                        aFeedBack.ClientSideEvents.Click = String.Format("function(s, e) {{ OnMoreInfoClickFeed('{0}'); }}", FeedBackUrl)
                    Else
                        aFeedBack.Enabled = False
                    End If
                End If

                If Not aEscalate Is Nothing Then
                    If HidEscalateRights.Value = 1 Then
                        Dim contentUrl As String = String.Format("Escalte.aspx?SaleID=" & e.GetValue("SaleID") & "&LedgerName=" & e.GetValue("Ledger") & "&BillRef=" & e.GetValue("BillReference"))
                        aEscalate.NavigateUrl = "javascript:void(0);"
                        aEscalate.ClientSideEvents.Click = String.Format("function(s, e) {{ OnMoreInfoClick('{0}'); }}", contentUrl)
                    Else
                        aEscalate.Enabled = False
                    End If
                End If
            End If

        Catch ex As Exception
        End Try
    End Sub
    'Protected Sub btnGrdpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGrdpdate.Click
    '    Try
    '        Dim strDBResult As String = ""
    '        dbac.OpenDatabase()
    '        dbac.BeginDBTransaction()
    '        Dim dtFeedBack As New DataTable
    '        dtFeedBack = HttpContext.Current.Session("dtSaleFeedback")
    '        If Not dtFeedBack Is Nothing Then
    '            If dtFeedBack.Rows.Count > 0 Then
    '                For rowi As Integer = 0 To dtFeedBack.Rows.Count - 1
    '                    strparam = ""
    '                    If dtFeedBack.Rows(rowi)("Mode") = "I" Then
    '                        strparam = dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtFeedBack.Rows(rowi)("SaleID"), 1)
    '                        strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dtFeedBack.Rows(rowi)("Date"), 1)
    '                        strparam &= dbac.fn_concat("CollectionStatusID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtFeedBack.Rows(rowi)("CollectionStatusID"), 1)
    '                        strparam &= dbac.fn_concat("NextFollowupOn", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dtFeedBack.Rows(rowi)("NextFollowupOn"), 1)
    '                        strparam &= dbac.fn_concat("ContactPersonID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtFeedBack.Rows(rowi)("ContactedPersonID"), 1)
    '                        strparam &= dbac.fn_concat("ContactedPhone", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dtFeedBack.Rows(rowi)("ContactedPhone"), 1)
    '                        strparam &= dbac.fn_concat("Remarks", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, IIf(IsDBNull(dtFeedBack.Rows(rowi)("Remarks")), "", dtFeedBack.Rows(rowi)("Remarks")), 0)
    '                        Dim Res = dbac.fn_sp_ExecuteScalar("SP_20372_I_txSales_SalesFeedBack", strparam)
    '                        If Res = -1 Then
    '                            lblStrErr.Text = "Duplicate Record Found For Feed Back details."
    '                        Else
    '                            lblStrErr.Text = "Updated Successfully."
    '                        End If
    '                    End If
    '                    If dtFeedBack.Rows(rowi)("Mode") = "U" Then
    '                        strparam = dbac.fn_concat("SaleFeedbackID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtFeedBack.Rows(rowi)("SaleFeedbackID"), 1)
    '                        strparam &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtFeedBack.Rows(rowi)("SaleID"), 1)
    '                        strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dtFeedBack.Rows(rowi)("Date"), 1)
    '                        strparam &= dbac.fn_concat("CollectionStatusID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtFeedBack.Rows(rowi)("CollectionStatusID"), 1)
    '                        strparam &= dbac.fn_concat("NextFollowupOn", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dtFeedBack.Rows(rowi)("NextFollowupOn"), 1)
    '                        strparam &= dbac.fn_concat("ContactPersonID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtFeedBack.Rows(rowi)("ContactedPersonID"), 1)
    '                        strparam &= dbac.fn_concat("ContactedPhone", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dtFeedBack.Rows(rowi)("ContactedPhone"), 1)
    '                        strparam &= dbac.fn_concat("Remarks", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, IIf(IsDBNull(dtFeedBack.Rows(rowi)("Remarks")), "", dtFeedBack.Rows(rowi)("Remarks")), 0)
    '                        Dim Res = dbac.fn_sp_ExecuteScalar("SP_20373_U_txSales_Feedback", strparam)
    '                        If Res = -1 Then
    '                            lblStrErr.Text = "Duplicate Record Found For Feed Back details."
    '                        Else
    '                            lblStrErr.Text = "Updated Successfully."
    '                        End If
    '                    End If

    '                Next
    '            End If
    '        End If


    '        Dim dtEscalateReason As New DataTable
    '        dtEscalateReason = HttpContext.Current.Session("dtSaleEscalate")
    '        If Not dtEscalateReason Is Nothing Then
    '            If dtEscalateReason.Rows.Count > 0 Then
    '                For rowi As Integer = 0 To dtEscalateReason.Rows.Count - 1
    '                    strparam = ""
    '                    If dtEscalateReason.Rows(rowi)("Mode") = "I" Then
    '                        strparam = dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtEscalateReason.Rows(rowi)("SaleID"), 1)
    '                        strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dtEscalateReason.Rows(rowi)("EscalateDate"), 1)
    '                        strparam &= dbac.fn_concat("EscalateToID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtEscalateReason.Rows(rowi)("EscalateToID"), 1)
    '                        strparam &= dbac.fn_concat("EscalateReasonID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtEscalateReason.Rows(rowi)("EscalateReasonID"), 0)
    '                        Dim Res = dbac.fn_sp_ExecuteScalar("SP_10076_I_SaleEscalate", strparam)
    '                        If Res = -1 Then
    '                            lblStrErr.Text = "Duplicate Record Found For Escalate details."
    '                        Else
    '                            lblStrErr.Text = "Updated Successfully."
    '                        End If

    '                    End If
    '                    If dtEscalateReason.Rows(rowi)("Mode") = "U" Then
    '                        strparam = dbac.fn_concat("SaleEscalateID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtEscalateReason.Rows(rowi)("SaleEscalateID"), 1)
    '                        strparam &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtEscalateReason.Rows(rowi)("SaleID"), 1)
    '                        strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dtEscalateReason.Rows(rowi)("EscalateDate"), 1)
    '                        strparam &= dbac.fn_concat("EscalateToID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtEscalateReason.Rows(rowi)("EscalateToID"), 1)
    '                        strparam &= dbac.fn_concat("EscalateReasonID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtEscalateReason.Rows(rowi)("EscalateReasonID"), 0)
    '                        Dim Res = dbac.fn_sp_ExecuteScalar("SP_10077_U_SaleEscalate", strparam)
    '                        If Res = -1 Then
    '                            lblStrErr.Text = "Duplicate Record Found For Escalate details."
    '                        Else
    '                            lblStrErr.Text = "Updated Successfully."
    '                        End If
    '                    End If
    '                Next
    '            End If
    '        End If
    '        If Not HttpContext.Current.Session("DeldtSaleFeedbacktable") Is Nothing Then
    '            Dim delSalesFeed As String = ""
    '            delSalesFeed = HttpContext.Current.Session("DeldtSaleFeedbacktable")
    '            Dim IntSplit As Integer
    '            Dim SplitStr() As String
    '            SplitStr = delSalesFeed.Split(",")
    '            For IntSplit = 0 To SplitStr.Length - 1
    '                strparam = ""
    '                strparam &= dbac.fn_concat("SaleFeedbackID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, SplitStr(IntSplit), 0)
    '                strDBResult = dbac.fn_sp_ExecuteScalar("SP_20374_D_txSales_FeedBack", strparam)
    '                lblStrErr.Text = "Deleted Successfully."
    '            Next
    '        End If
    '        If Not HttpContext.Current.Session("DeldtEscalateReasontable") Is Nothing Then
    '            Dim delSalesEscalate As String = ""
    '            delSalesEscalate = HttpContext.Current.Session("DeldtEscalateReasontable")
    '            Dim IntSplit As Integer
    '            Dim SplitStr() As String
    '            SplitStr = delSalesEscalate.Split(",")
    '            For IntSplit = 0 To SplitStr.Length - 1
    '                strparam = ""
    '                strparam &= dbac.fn_concat("SaleEscalateID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, SplitStr(IntSplit), 0)
    '                strDBResult = dbac.fn_sp_ExecuteScalar("SP_20375_D_txSales_Escalate", strparam)
    '                lblStrErr.Text = "Deleted Successfully."
    '            Next
    '        End If
    '        dbac.CommitDBTransaction()
    '    Catch ex As Exception
    '        dbac.RollbackDBTransaction()
    '    End Try
    'End Sub

    'Protected Sub btnGrdCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGrdCancel.Click
    '    Session("dtSaleFeedback") = Nothing
    '    Session("dtSaleEscalate") = Nothing
    'End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.CollectionFollowUpReport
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

    Protected Sub grdv_CollectionFollowUp_HtmlRowPrepared(ByVal sender As Object, ByVal e As ASPxGridViewTableRowEventArgs) Handles grdv_CollectionFollowUp.HtmlRowPrepared
        Try
            If e.RowType = GridViewRowType.Data Then
                e.Row.ToolTip = e.GetValue("LastFollowupRemarks")

            End If
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btn_Search_Click(sender As Object, e As EventArgs) Handles btn_Search.Click
        Try
            sale_Load()
        Catch ex As Exception

        End Try
    End Sub
End Class
