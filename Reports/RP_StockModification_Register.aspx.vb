Imports System.Data
Imports DevExpress.Web

Partial Class Reports_RP_StockModification_Register
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim ArSQL As ArrayList = New ArrayList()
    Dim ArParam As ArrayList = New ArrayList()
    Dim ArTblNm As ArrayList = New ArrayList()
    Dim dsRights As New DataSet
    Dim ClearValue = 0

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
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
            dbac.ModuleId = ModuleRights.ModuleEnumtype.StockModificationReport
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
    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        ClearValue = 1
        sb_Load()
        sb_clear()

    End Sub

    Protected Sub btn_export_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_export.Click
        Try
            If cboEMode.SelectedValue = 0 Then
                gv_StockModification.SettingsDetail.ExportMode = DevExpress.Web.GridViewDetailExportMode.None
            ElseIf cboEMode.SelectedValue = 1 Then
                gv_StockModification.SettingsDetail.ExportMode = DevExpress.Web.GridViewDetailExportMode.All
            End If

            If cboExport.SelectedItem.Value = "1" Then
                gvExp_StockModification.WriteCsvToResponse()
            ElseIf cboExport.SelectedItem.Value = "2" Then
                gvExp_StockModification.Landscape = True
                gvExp_StockModification.WritePdfToResponse()
            ElseIf cboExport.SelectedItem.Value = "3" Then
                gvExp_StockModification.WriteXlsToResponse()
            ElseIf cboExport.SelectedItem.Value = "4" Then
                gvExp_StockModification.Landscape = True
                gvExp_StockModification.WriteRtfToResponse()
            End If
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            gv_StockModification.DetailRows.CollapseAllRows()
            gv_StockModification.FilterEnabled = False
            gv_StockModification.FilterExpression = ""
            gv_StockModification.PageIndex = 0
            sb_Load()
            gv_StockModification.DataBind()
            usrctrlExec.UsrCtrlText = hidExecutive.Value
            usrctrlExec.UsrCtrlValue = hidExecutiveId.Value
            usrctrlExec.UsrCtrl_AcceptChanges()

            For Each column As GridViewColumn In gv_StockModification.Columns
                Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                If col IsNot Nothing Then
                    For inti As Integer = 0 To gv_StockModification.VisibleRowCount - 1
                        Dim value As Object = gv_StockModification.GetRowValues(inti, col.FieldName)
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
    Protected Sub sb_clear()
        Try
            txtDateFrom.Value = hidFinStartDate.Value
            txtDateTo.Value = hidDefaultEndDate.Value
            gv_StockModification.DetailRows.CollapseAllRows()
            gv_StockModification.FilterEnabled = False
            gv_StockModification.FilterExpression = ""
            cboEMode.SelectedValue = 0
            cboExport.SelectedValue = -1
            usrctrlExec.UsrCtrlText = ""
            usrctrlExec.UsrCtrlValue = ""
            usrctrlExec.UsrCtrl_AcceptChanges()
            hidExecutiveId.Value = ""
            hidExecutive.Value = ""
        Catch ex As Exception

        End Try
    End Sub
    Protected Sub sb_StockModifItem(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim StockModificationId As Integer
        Try
            Dim gvwStockModifMaster As DevExpress.Web.ASPxGridView
            gvwStockModifMaster = CType(sender, DevExpress.Web.ASPxGridView)
            StockModificationId = gvwStockModifMaster.GetMasterRowKeyValue
            SqlDS_StockModifItem.SelectParameters("StockModificationID").DefaultValue = StockModificationId
        Catch ex As Exception

        End Try
    End Sub
    Protected Sub sb_Load()
        SqlDS_StockModification.SelectParameters("FromDate").DefaultValue = IIf(txtDateFrom.Value = "", "", txtDateFrom.Value)
        SqlDS_StockModification.SelectParameters("ToDate").DefaultValue = IIf(txtDateTo.Value = "", "", txtDateTo.Value)
        If ClearValue = 1 Then
            SqlDS_StockModification.SelectParameters("ExecutiveID").DefaultValue = 0
        Else
            SqlDS_StockModification.SelectParameters("ExecutiveID").DefaultValue = hidExecutiveId.Value
        End If

        SqlDS_StockModification.SelectParameters("BranchId").DefaultValue = HttpContext.Current.Session("BranchId")
    End Sub

    Protected Sub gv_StockModification_CustomColumnDisplayText(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewColumnDisplayTextEventArgs) Handles gv_StockModification.CustomColumnDisplayText
        Try
            If e.Column.Caption = "S.No" Then
                e.DisplayText = e.VisibleRowIndex.ToString + 1
            End If
        Catch ex As Exception

        End Try
    End Sub
End Class
