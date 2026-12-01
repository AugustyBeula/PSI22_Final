Imports System
Imports System.Data
Imports DevExpress.Web
Imports DevExpress.XtraPrinting
Imports DevExpress.Utils
Imports DevExpress.Data.Filtering
Imports DBAccess.DBAccess
Imports DevExpress.Web.Export

Partial Class Reports_RP_ProductionReport
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim dsProdReport As DataSet
    Dim dtProdIssue As DataTable
    Dim Fromdate As String
    Dim modRights As New ModuleRights
    Dim dsRights As DataSet

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDtFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDtFrom',ifFormat:'dd-M-y',button:'btnDtFrom',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDtTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDtTo',ifFormat:'dd-M-y',button:'btnDtTo',singleClick:false});</SCRIPT>")
            hidCurrDt.Value = dbac.fn_LocalDt(Session("timeoffset"))
            If Not IsPostBack Then
                If Not Session("FinYear") Is Nothing Then
                    hidFinStartDate.Value = Format(DateSerial(Session("FinYear"), 4, 1), "dd-MMM-yyyy")
                    hidFinEndDate.Value = Format(DateSerial(Session("FinYear") + 1, 3, 31), "dd-MMM-yyyy")
                    txtDtFrom.Text = Format(DateSerial(Session("FinYear"), 4, 1), "dd-MMM-yyyy")
                End If
                SetDefaultDate()
            End If
            If Not IsPostBack Then
                sb_ModuleDet()
                sb_Rights()
                sb_Filldataset()
                sb_LoadReport()

                For Each column As GridViewColumn In gvwJobItems.Columns
                    Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                    If col IsNot Nothing Then
                        For inti As Integer = 0 To gvwJobItems.VisibleRowCount - 1
                            Dim value As Object = gvwJobItems.GetRowValues(inti, col.FieldName)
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
            If Not Session("DS_ProdReport") Is Nothing Then
                sb_LoadReport()
            End If

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Public Sub SetDefaultDate()
        Dim dtTodayDate As Date
        dtTodayDate = dbac.fn_LocalDt(Session("offset"))

        If dtTodayDate >= hidFinStartDate.Value And dtTodayDate <= hidFinEndDate.Value Then
            txtDtTo.Text = Format(dtTodayDate, "dd-MMM-yyyy")
            hidDefaultEndDate.Value = Format(dtTodayDate, "dd-MMM-yyyy")
        Else
            txtDtTo.Text = hidFinEndDate.Value
            hidDefaultEndDate.Value = hidFinEndDate.Value
        End If
    End Sub
    Private Sub sb_Filldataset()
        Try
            Dim strParm As String = ""
            strParm &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
            strParm &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
            strParm &= dbac.fn_concat("FromDt", DBAccess.DBAccess.EnumDbtype.DbTypeDate, txtDtFrom.Text, 1)
            strParm &= dbac.fn_concat("ToDt", DBAccess.DBAccess.EnumDbtype.DbTypeDate, txtDtTo.Text, 1)
            strParm &= dbac.fn_concat("JobStatus", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboJobStatus.SelectedValue, 0)
            dsProdReport = dbac.fn_sp_DataSetTblNm("RP_10429_S_ProductionReport", strParm, "ProductionReport")
            If Not dsProdReport Is Nothing Then
                If dsProdReport.Tables.Count > 0 Then
                    Session("DS_ProdReport") = dsProdReport
                End If
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_LoadReport()
        Try
            If Not Session("DS_ProdReport") Is Nothing Then
                dsProdReport = CType(Session("DS_ProdReport"), DataSet)
            End If
            If Not dsProdReport Is Nothing Then
                If dsProdReport.Tables.Count > 0 Then
                    gvwJobItems.DataSource = dsProdReport.Tables("ProductionReport")
                    gvwJobItems.DataBind()
                End If
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub sbStages(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            'Dim intIndex As Integer
            Dim gvwStage As ASPxGridView
            gvwStage = CType(sender, ASPxGridView)
            dsProdReport = CType(Session("DS_ProdReport"), DataSet)
            If Not dsProdReport Is Nothing Then
                If dsProdReport.Tables.Count > 0 Then
                    Dim dvStage As DataView
                    dvStage = dsProdReport.Tables("ProductionReport1").DefaultView
                    dvStage.RowFilter = "JobDetailID=" & gvwStage.GetMasterRowKeyValue
                    gvwStage.DataSource = dvStage
                    'AddHandler gvwStage.HtmlRowCreated, AddressOf gvwStages_HtmlRowCreated

                End If
            End If

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    'Protected Sub sbRMItems(ByVal sender As Object, ByVal e As System.EventArgs)
    '    Try
    '        Dim gvwRMItem As ASPxGridView
    '        gvwRMItem = CType(sender, ASPxGridView)
    '        dsProdReport = CType(Session("DS_ProdReport"), DataSet)
    '        If Not dsProdReport Is Nothing Then
    '            If dsProdReport.Tables.Count > 0 Then
    '                Dim dvRMItems As DataView
    '                dvRMItems = dsProdReport.Tables("ProductionReport2").DefaultView
    '                dvRMItems.RowFilter = "JobDetailID=" & gvwRMItem.GetMasterRowKeyValue
    '                gvwRMItem.DataSource = dvRMItems
    '                'gvwRMItem.DataBind()
    '                AddHandler gvwRMItem.HtmlRowCreated, AddressOf gvwRMItem_HtmlRowCreated
    '            End If
    '        End If
    '    Catch ex As Exception
    '        lblErrMsg.Text = ex.Message
    '    End Try
    'End Sub

    Protected Sub gvwJobItems_HtmlRowCreated(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewTableRowEventArgs) Handles gvwJobItems.HtmlRowCreated
        'Try
        '    If e.RowType = GridViewRowType.Data Then
        '        Dim aFinQuantity As HyperLink = gvwJobItems.FindRowCellTemplateControl(e.VisibleIndex, gvwJobItems.Columns("FinQty"), "aFinQty")
        '        If e.GetValue("FinQty") = "0.00" Then
        '            aFinQuantity.Enabled = False
        '        Else
        '            'aFinQuantity.Target = "RP_FinishedGoodsReceiptsReport.aspx?JobID=" & e.GetValue("JobID") & "&JobDetailID=" & e.GetValue("JobDetailID")
        '            aFinQuantity.NavigateUrl = "RP_FinishedGoodsReceiptsReport.aspx?JobID=" & e.GetValue("JobID") & "&JobDetailID=" & e.GetValue("JobDetailID")
        '        End If
        '    End If
        'Catch ex As Exception
        '    lblErrMsg.Text = ex.Message
        'End Try
    End Sub

    'Protected Sub gvwStages_HtmlRowCreated(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewTableRowEventArgs)
    '    Try
    '        Dim gvwStage As ASPxGridView
    '        gvwStage = CType(sender, ASPxGridView)

    '        If e.RowType = GridViewRowType.Data Then
    '            Dim aQty As HyperLink = gvwStage.FindRowCellTemplateControl(e.VisibleIndex, gvwStage.Columns("Qty"), "aQty")
    '            If e.GetValue("Qty") = "0.00" Then
    '                aQty.Enabled = False
    '            Else
    '                aQty.NavigateUrl = "RP_StagewiseJobDetails.aspx?JobDetailID=" & e.GetValue("JobDetailID") & "&StageID=" & e.GetValue("StageID")
    '            End If
    '        End If
    '    Catch ex As Exception
    '        lblErrMsg.Text = ex.Message
    '    End Try
    'End Sub

    'Protected Sub gvwRMItem_HtmlRowCreated(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewTableRowEventArgs)
    '    Try
    '        Dim gvwRMItem As ASPxGridView
    '        gvwRMItem = CType(sender, ASPxGridView)

    '        If e.RowType = GridViewRowType.Data Then
    '            Dim aIssQty As HyperLink = gvwRMItem.FindRowCellTemplateControl(e.VisibleIndex, gvwRMItem.Columns("IssQty"), "aIssQty")
    '            If e.GetValue("IssQty") = "0.00" Then
    '                aIssQty.Enabled = False
    '            Else
    '                aIssQty.NavigateUrl = "RP_JobwiseProdIssuesReg.aspx?JobID=" & e.GetValue("JobID")
    '            End If
    '        End If
    '    Catch ex As Exception
    '        lblErrMsg.Text = ex.Message
    '    End Try
    'End Sub

    Private Sub sb_ModuleDet()
        Try
            dbac.ModuleId = ModuleRights.ModuleEnumtype.ProductionReport
            Dim strpath As String = Request.CurrentExecutionFilePath.ToString
            dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim strparam As String = ""

            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
            dsRights = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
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

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        sb_Filldataset()
        sb_LoadReport()

        For Each column As GridViewColumn In gvwJobItems.Columns
            Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
            If col IsNot Nothing Then
                For inti As Integer = 0 To gvwJobItems.VisibleRowCount - 1
                    Dim value As Object = gvwJobItems.GetRowValues(inti, col.FieldName)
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

        UplGrid.Update()

    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        sb_Filldataset()
        sb_LoadReport()

        gvwJobItems.DetailRows.CollapseAllRows()
        gvwJobItems.FilterEnabled = False
        gvwJobItems.FilterExpression = ""

        For Each column As GridViewColumn In gvwJobItems.Columns
            Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
            If col IsNot Nothing Then
                For inti As Integer = 0 To gvwJobItems.VisibleRowCount - 1
                    Dim value As Object = gvwJobItems.GetRowValues(inti, col.FieldName)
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

        UplGrid.Update()

    End Sub
End Class
