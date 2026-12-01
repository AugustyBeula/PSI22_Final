Imports System.Data
Imports DevExpress.Web

Partial Class Reports_RP_PreCosting_Register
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
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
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
            dbac.ModuleId = ModuleRights.ModuleEnumtype.PreCostingReport
            Dim strpath As String = Request.CurrentExecutionFilePath.ToString
            dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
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
            lblerrmsg.Text = ex.Message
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
    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            gv_PreCosting.DetailRows.CollapseAllRows()
            gv_PreCosting.FilterEnabled = False
            gv_PreCosting.FilterExpression = ""
            gv_PreCosting.PageIndex = 0
            sb_load()
            gv_PreCosting.DataBind()
            For Each column As GridViewColumn In gv_PreCosting.Columns
                Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                If col IsNot Nothing Then
                    For inti As Integer = 0 To gv_PreCosting.VisibleRowCount - 1
                        Dim value As Object = gv_PreCosting.GetRowValues(inti, col.FieldName)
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

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        ClearValue = 1
        sb_load()
        sb_clear()
    End Sub

    Protected Sub btn_export_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_export.Click
        Try
            If cboEMode.SelectedValue = 0 Then
                gv_PreCosting.SettingsDetail.ExportMode = DevExpress.Web.GridViewDetailExportMode.None
            ElseIf cboEMode.SelectedValue = 1 Then
                gv_PreCosting.SettingsDetail.ExportMode = DevExpress.Web.GridViewDetailExportMode.All
            End If

            If cboExport.SelectedItem.Value = "1" Then
                gvExp_PreCosting.WriteCsvToResponse()
            ElseIf cboExport.SelectedItem.Value = "2" Then
                gvExp_PreCosting.Landscape = True
                gvExp_PreCosting.WritePdfToResponse()
            ElseIf cboExport.SelectedItem.Value = "3" Then
                gvExp_PreCosting.WriteXlsToResponse()
            ElseIf cboExport.SelectedItem.Value = "4" Then
                gvExp_PreCosting.Landscape = True
                gvExp_PreCosting.WriteRtfToResponse()
            End If

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub sb_PreCostingCost(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim PreCostingId As Integer
        Try
            Dim gvwPreCostMas As DevExpress.Web.ASPxGridView
            gvwPreCostMas = CType(sender, DevExpress.Web.ASPxGridView)
            PreCostingId = gvwPreCostMas.GetMasterRowKeyValue
            SqlDS_Cost.SelectParameters("PreCostingId").DefaultValue = PreCostingId
        Catch ex As Exception
        End Try
    End Sub
    Protected Sub sb_PreCostingRawMtrl(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim PreCostingId As Integer
        Try
            Dim gvwPreCostRaw As DevExpress.Web.ASPxGridView
            gvwPreCostRaw = CType(sender, DevExpress.Web.ASPxGridView)
            PreCostingId = gvwPreCostRaw.GetMasterRowKeyValue
            SqlDS_RawMtrl.SelectParameters("PreCostingId").DefaultValue = PreCostingId
        Catch ex As Exception
        End Try
    End Sub
    Protected Sub sb_load()
        Try
            SqlDS_PreCosting.SelectParameters("FromDate").DefaultValue = IIf(txtDateFrom.Value = "", "", txtDateFrom.Value)
            If ClearValue = 1 Then
                SqlDS_PreCosting.SelectParameters("ToDate").DefaultValue = "01-01-1990"
            Else
                SqlDS_PreCosting.SelectParameters("ToDate").DefaultValue = IIf(txtDateTo.Value = "", "", txtDateTo.Value)
            End If
        Catch ex As Exception

        End Try

    End Sub
    Protected Sub sb_clear()
        Try
            txtDateFrom.Value = hidFinStartDate.Value
            txtDateTo.Value = hidDefaultEndDate.Value
            gv_PreCosting.DetailRows.CollapseAllRows()
            gv_PreCosting.FilterEnabled = False
            gv_PreCosting.FilterExpression = ""
            ClearValue = 0
            cboEMode.SelectedValue = 0
            cboExport.SelectedValue = -1
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub gv_PreCosting_CustomColumnDisplayText(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewColumnDisplayTextEventArgs) Handles gv_PreCosting.CustomColumnDisplayText
        Try
            If e.Column.Caption = "S.No" Then
                e.DisplayText = e.VisibleRowIndex.ToString() + 1
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
End Class
