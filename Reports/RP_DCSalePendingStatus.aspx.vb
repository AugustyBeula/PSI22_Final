Imports System
Imports System.Data
Imports System.Web
Imports System.Data.SqlClient
Imports System.IO
Imports System.Globalization
Imports DevExpress.Web

Partial Class Reports_RP_DCSalePendingStatus
    Inherits System.Web.UI.Page
    Dim conStr As String = ConfigurationManager.AppSettings("ConnectionInfo").ToString
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            If Not Session("FinYear") Is Nothing Then
                hidFinStartDate.Value = Format(DateSerial(Session("FinYear"), 4, 1), "dd-MMM-yyyy")
                hidFinEndDate.Value = Format(DateSerial(Session("FinYear") + 1, 3, 31), "dd-MMM-yyyy")
                hidCurDate.Value = dbac.fn_LocalDt(Session("timeoffset"))
            End If
            If Not Page.IsPostBack Then
                SetDefaultDate()
                'sb_ModuleDet()
                'sb_Rights()
            End If
            sale_Load()

            If Not Page.IsPostBack Then
                For Each column As GridViewColumn In grdv_DCSalePending.Columns
                    Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                    If col IsNot Nothing Then
                        For inti As Integer = 0 To grdv_DCSalePending.VisibleRowCount - 1
                            Dim value As Object = grdv_DCSalePending.GetRowValues(inti, col.FieldName)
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

            Me.ClientScript.RegisterStartupScript(Me.GetType(), "test", "<script language='javascript'>RequestHandlerload();</script>")
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDate',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
            Me.btnSearch.Attributes.Add("OnClick", "return fnValidate();")
            Me.btnClear.Attributes.Add("OnClick", "return fnCustomizationWindowClear();")
        Catch ex As Exception

        End Try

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
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.DCSalePendingStatusReport
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)

        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Dim strparam As String = ""
        modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
        dsUR = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
    End Sub

    Public Sub sale_Load()
        SQL_DCSalePending.SelectParameters("BranchID").DefaultValue = Session("BranchID")
        SQL_DCSalePending.SelectParameters("FYear").DefaultValue = Session("FinYear")
        SQL_DCSalePending.SelectParameters("ExecutiveID").DefaultValue = Session("empid")
        SQL_DCSalePending.SelectParameters("AsOndate").DefaultValue = txtDate.Value
        grdv_DCSalePending.DataSource = SQL_DCSalePending
        grdv_DCSalePending.DataBind()
    End Sub
    Public Sub DCSaleDetailPendingStatus(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim grdv_DCSaleDetailPendingStatus As DevExpress.Web.ASPxGridView
        grdv_DCSaleDetailPendingStatus = CType(sender, DevExpress.Web.ASPxGridView)
        Dim DcSaleID As String
        DcSaleID = (grdv_DCSaleDetailPendingStatus.GetMasterRowKeyValue)
        SQL_DCSaleDetailPendingStatus.SelectParameters("DcSaleID").DefaultValue = DcSaleID

    End Sub

    Protected Sub ddlMode_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlMode.SelectedIndexChanged

    End Sub

    Protected Sub btnExport_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnExport.Click
        If ddlMode.SelectedValue = 0 Then
            grdv_DCSalePending.SettingsDetail.ExportMode = DevExpress.Web.GridViewDetailExportMode.None
        ElseIf ddlMode.SelectedValue = 1 Then
            grdv_DCSalePending.SettingsDetail.ExportMode = DevExpress.Web.GridViewDetailExportMode.All
        End If

        If ddlType.SelectedValue = 0 Then
            GridExport.Landscape = True
            GridExport.PageHeader.Right = String.Format("{0}  {1}", DateTime.Now.ToString("dd-MMM-yyyy"), DateTime.Now.ToString(" h:mm tt"))
            GridExport.PageFooter.Right = "[Page # of Pages #]"
            GridExport.WritePdfToResponse()
        ElseIf ddlType.SelectedValue = 1 Then
            GridExport.WriteXlsToResponse()
        ElseIf ddlType.SelectedValue = 2 Then
            GridExport.WriteCsvToResponse()
        ElseIf ddlType.SelectedValue = 3 Then
            GridExport.Landscape = True
            GridExport.WriteRtfToResponse()
        End If
    End Sub
    Protected Sub grdvDetail_DCSalePending_CustomColumnDisplayText(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewColumnDisplayTextEventArgs) Handles grdv_DCSalePending.CustomColumnDisplayText
        Dim HiIn As CultureInfo = New CultureInfo("hi-In")

        If e.Column.Caption = "S.No" Then
            e.DisplayText = e.VisibleRowIndex.ToString() + 1
        End If

        If e.Value Is DBNull.Value Then

            If e.Column.FieldName = "SaleRate" Or e.Column.FieldName = "Amount" Then
            End If
        Else

            If e.Column.FieldName = "SaleRate" Or e.Column.FieldName = "Amount" Then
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



    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Try

            SetDefaultDate()
            grdv_DCSalePending.FilterEnabled = False
            grdv_DCSalePending.DetailRows.CollapseAllRows()
            grdv_DCSalePending.FilterExpression = String.Empty
            grdv_DCSalePending.ClearSort()

            grdv_DCSalePending.PageIndex = 0

            For i = 0 To grdv_DCSalePending.Columns.Count - 1
                grdv_DCSalePending.Columns(i).Visible = True
                grdv_DCSalePending.Columns(i).VisibleIndex = i
            Next

            sale_Load()
            ddlType.SelectedValue = 0
            ddlMode.SelectedValue = 0

        Catch ex As Exception

        End Try
    End Sub
    Private Sub SetDefaultDate()
        Dim dtTodayDate As Date
        dtTodayDate = dbac.fn_LocalDt(Session("offset"))

        If dtTodayDate >= hidFinStartDate.Value And dtTodayDate <= hidFinEndDate.Value Then
            txtDate.Value = Format(dtTodayDate, "dd-MMM-yyyy")
        Else
            txtDate.Value = hidFinEndDate.Value
        End If
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try

            grdv_DCSalePending.FilterEnabled = False
            grdv_DCSalePending.DetailRows.CollapseAllRows()
            grdv_DCSalePending.FilterExpression = String.Empty
            grdv_DCSalePending.ClearSort()

            grdv_DCSalePending.PageIndex = 0

            For i = 0 To grdv_DCSalePending.Columns.Count - 1
                grdv_DCSalePending.Columns(i).Visible = True
                grdv_DCSalePending.Columns(i).VisibleIndex = i
            Next

            For Each column As GridViewColumn In grdv_DCSalePending.Columns
                Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                If col IsNot Nothing Then
                    For inti As Integer = 0 To grdv_DCSalePending.VisibleRowCount - 1
                        Dim value As Object = grdv_DCSalePending.GetRowValues(inti, col.FieldName)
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

    Protected Sub btnExport_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnExport.Load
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
            Dim StrProcedure As String

            StrProcedure = "SP_001_S_mCompanies"
            strparam = ""
            dsPrincipalAddr = dbac.fn_sp_DataSetTblNm(StrProcedure, strparam, "dsPrincipalAddr")

            If dsPrincipalAddr.Tables(0).Rows().Count > 0 Then
                If dsPrincipalAddr.Tables(0).Rows(0)("Name") <> "" Then
                    strSubscriber &= dsPrincipalAddr.Tables(0).Rows(0)("Name")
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

            strReportName = "DC Sale Pending Status Report" '"Consumption Statement"

            'Dim Str As String = ""
            'Str = "Mehala Mechines Pvt Ltd"
            'Dim St As String = ""
            'St += "Supplier Proforma Invoice Register Report"
            'gvExport_Proformainvoice.ReportHeader = True
            'gvExport_Proformainvoice.PageHeader.Font.Size = "8"
            Dim expVno As String
            expVno = ""

            If txtDate.Value <> "" Then
                expVno &= "As On Date : " + txtDate.Value
            End If

            Dim ReportHeader As String
            ReportHeader = "{\rtf1\ansi\ansicpg1252\deff0\deflang1033{\fonttbl{\f0\fnil\fcharset0 Times New Roman;}}\viewkind4\uc1\pard\qc\b\fs28 " & strSubscriber & "\fs32\par\b0\fs22 " & Strheading & "\par\fs10\par\b\fs24 " & strReportName & "\par\b0\fs20\par " & expVno & " \par\par}"
            GridExport.ReportHeader = ReportHeader


        Catch ex As Exception

        End Try
    End Sub
    Protected Sub grdv_DCSalePending_CustomColumnDisplayText(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewColumnDisplayTextEventArgs) Handles grdv_DCSalePending.CustomColumnDisplayText
        Try

            Dim HiIn As CultureInfo = New CultureInfo("hi-In")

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
    End Sub

    Protected Sub grdv_DCSalePending_HeaderFilterFillItems(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewHeaderFilterEventArgs) Handles grdv_DCSalePending.HeaderFilterFillItems

    End Sub
End Class

