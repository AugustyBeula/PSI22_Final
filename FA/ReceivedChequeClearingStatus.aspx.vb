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
Imports DevExpress.Web
Partial Class FA_ReceivedChequeClearingStatus
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim ds As New DataSet
    Dim modRights As New ModuleRights
    Dim guidString As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If

        sb_ModuleDet()


        'If Page.IsPostBack Then
            'Exit Sub
        'End If
        Me.RegisterStartupScript("ReceiptDate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtreqdt',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")

        Me.RegisterStartupScript("close1", "<script language='javascript'>fnload(1);</script>")
        Me.RegisterStartupScript("close2", "<script language='javascript'>fnCtrlvisible();</script>")

        'sb_subcontrolEnable()

        Try
            Dim ArrSql As New ArrayList
            Dim ArrData As New ArrayList
            Dim ArrTblNm As New ArrayList
            Dim strparam As String = ""

            modRights.sb_RightsProc(ArrSql, ArrTblNm, ArrData, dbac.ModuleId, Session("empid"))
            'userRights
            If Not IsPostBack Then
                'If Not Session("FinYear") Is Nothing Then
                '    hidFinStartDate.Value = Format(DateSerial(Session("FinYear"), 4, 1), "dd-MMM-yyyy")
                '    hidFinEndDate.Value = Format(DateSerial(Session("FinYear") + 1, 3, 31), "dd-MMM-yyyy")
                'txtreqdt.Text = Format(DateSerial(Session("FinYear"), 4, 1), "dd-MMM-yyyy")
                'End If
                hidCurrDt.Value = dbac.fn_LocalDt(Session("offset"))

                txtreqdt.Text = dbac.fn_LocalDt(Session("timeoffset"))

                ArrData.Add(strparam)
                ArrSql.Add("Usp_00109_S_BankBooks")
                ArrTblNm.Add("Bank Book")

                ArrData.Add(strparam)
                ArrSql.Add(" USP_00115_S_BranchList")
                ArrTblNm.Add("Branches")

                ds = dbac.fn_sp_DataSetTblNm(ArrSql, ArrData, ArrTblNm)
                Dim guid As Guid = guid.NewGuid()
                guidString = guid.ToString()

                hidGID.Value = guidString

                If Not ds Is Nothing Then
                    sb_Rights()
                    dbac.sb_SelectInAssign(ddBankbook, "Name", "Fa_LedgerID", ds.Tables("Bank Book"))
                    dbac.sb_SelectInList(ddBankbook, "-1")
                    ddStatus.SelectedValue = "0"

                    dbac.sb_SelectInAssign_SI(ddlBranch, "BranchName", "BranchID", ds.Tables("Branches"))
                    ddlBranch.Items(0).Text = "All"
                    UpdatePanelBranch.Update()
                End If

                If Not Session("BranchId") Is Nothing Then
                    Dim strval As String = Session("BranchId")
                    dbac.sb_SelectInList(ddlBranch, strval)
                    'ddlBranch.SelectedItem.Value = CInt(Session("BranchId"))
                End If
            Else

                If Not Session("DS_Voucher" + "_" + hidGID.Value) Is Nothing Then
                    'sb_FillDataset()
                    sb_loadGrid()
                End If

            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    'Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
    '    Try
    '        sb_FillDataset()
    '        sb_loadGrid()
    '    Catch ex As Exception
    '        lblErrMsg.Text = ex.Message
    '    End Try
    'End Sub
    Private Sub sb_FillDataset()
        Try
            Dim strparam As String = ""

            strparam = dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
            If ddlBranch.SelectedItem.Value <> "-1" Then
                strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddlBranch.SelectedItem.Value, 1)
            Else
                strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, DBNull.Value.ToString(), 1)
            End If
            strparam &= dbac.fn_concat("BankLedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ddBankbook.SelectedItem.Value, 1)
            strparam &= dbac.fn_concat("Reconsiled", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, IIf(ddStatus.SelectedItem.Value = -1, DBNull.Value.ToString(), ddStatus.SelectedItem.Value), 0)

            ds = dbac.fn_sp_DataSetTblNm("Usp_00110_S_VoucherReconciliations", strparam, "Voucher")

            If Not ds Is Nothing Then
                Session("DS_Voucher" + "_" + hidGID.Value) = ds
                Udpgvw.Update()
            End If

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_loadGrid()
        Try
            If Not Session("DS_Voucher" + "_" + hidGID.Value) Is Nothing Then
                ds = CType(Session("DS_Voucher" + "_" + hidGID.Value), DataSet)
            End If

            If Not ds Is Nothing Then
                gvwReceivedChequeClearingStatus1.DataSource = ds.Tables("Voucher")
                gvwReceivedChequeClearingStatus1.DataBind()
                Udpgvw.Update()
            Else
                gvwReceivedChequeClearingStatus1.DataSource = Nothing
                gvwReceivedChequeClearingStatus1.DataBind()
                Udpgvw.Update()
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub gvwReceivedChequeClearingStatus1_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hid_Reconciled.ValueChanged
        Try
            ''Dim i As Integer
            ''Dim strparam As String
            ' ''gvwReceivedChequeClearingStatus1.gets
            ''For i = 0 To gvwReceivedChequeClearingStatus1.VisibleRowCount - 1
            ''If gvwReceivedChequeClearingStatus1.Selection.IsRowSelected(i) = True Then
            ''    strparam = gvwReceivedChequeClearingStatus1.GetRowValues(i, "FA_VoucherID").ToString()
            ''End If
            ''Next
            'Dim grid As ASPxGridView = TryCast(sender, ASPxGridView)

            ' The focused row's visible index within the master grid view.
            'Dim grid As ASPxGridView = TryCast(sender, ASPxGridView)
            'Dim visibleIndex As Integer ' = Convert.ToInt32(e.Parameters)
            ''grid.Attributes.Item(visibleIndex).Insert(10, '12-Jan-2011')
            ''Dim grid As ASPxGridView = TryCast(sender, ASPxGridView)
            ''Dim visibleIndex As Integer = Convert.ToInt32(e.Parameters)
            ''grid.Attributes.Item(visibleIndex).Insert(10, '12-Jan-2011')

            'visibleIndex = gvwReceivedChequeClearingStatus1.FocusedRowIndex

            'Dim strItem As DevExpress.Web.CollectionItem()
            'Dim arStr As New ArrayList
            'arStr.Add("12-Dec-2011")
            'strItem.SetValue("12-Dec-2011", 10)

            ' ''gvwReceivedChequeClearingStatus1.Columns.Assign(strItem)
            ''If gvwReceivedChequeClearingStatus1.FocusedRowIndex = True Then
            ''    If gvwReceivedChequeClearingStatus1.Columns(10).Name = "EffectiveDate" Then
            ''        gvwReceivedChequeClearingStatus1.Columns.Assign(strItem)
            ''    End If
            ''End If
            'Dim intIndex As Integer
            'For intIndex = 0 To gvwReceivedChequeClearingStatus1.VisibleRowCount - 1
            '    If intIndex = visibleIndex Then
            '        gvwReceivedChequeClearingStatus1.Columns.Assign(strItem)
            '    End If
            'Next
            Dim ds As DataSet = CType(Session("DS_Voucher" + "_" + hidGID.Value), DataSet)
            'Dim dt As DataTable = ds.Tables("Voucher")
            Dim visibleIndex As Integer
            visibleIndex = gvwReceivedChequeClearingStatus1.FocusedRowIndex
            ds.Tables("Voucher").Rows(visibleIndex)("EffectiveDate") = txtreqdt.Text
            ds.Tables("Voucher").Rows(visibleIndex)("Reconsiled") = 1
            ds.Tables("Voucher").Rows(visibleIndex)("ICURRENT_AMD") = "U"
            ds.AcceptChanges()
            gvwReceivedChequeClearingStatus1.DataSource = ds.Tables("Voucher")
            gvwReceivedChequeClearingStatus1.DataBind()
            Session("DS_Voucher") = ds

            gvwReceivedChequeClearingStatus1.Selection.UnselectRow(visibleIndex)
            Udpgvw.Update()
            hidSelectCount.Value = 1
            upnlhidSelCnt.Update()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    '    Protected Sub grid_CustomCallback(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewCustomCallbackEventArgs())
    '        Dim grid As ASPxGridView = TryCast(sender, ASPxGridView)
    '        Dim strEDate As String = grid.GetRowValues(10, "EffectiveDate")
    '        strEDate = dbac.fn_LocalDt(Session("timeoffset"))
    '        grid.SettingsBehavior.AllowFocusedRow = True

    '        If e.Parameters.StartsWith("BTN") Then
    '            Dim key As Integer = Convert.ToInt32(e.Parameters.Substring(3))
    '            grid.JSProperties("cpTest") = String.Format("VisibleIndex={0}; key={1}; D={2}", "?", key,
    'grid.GetRowValuesByKeyValue(key, "D"))
    '        End If


    '    End Sub

    Protected Sub ASPxGridView3_CustomCallback(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewCustomCallbackEventArgs) Handles gvwReceivedChequeClearingStatus1.CustomCallback
        ' The focused row's visible index within the master grid view.

        'Dim grid As ASPxGridView = TryCast(sender, ASPxGridView)
        'Dim visibleIndex As Integer = Convert.ToInt32(e.Parameters)
        ''grid.Attributes.Item(visibleIndex).Insert( 10, '12-Jan-2011')

        'grid.GetRowValues(grid.FocusedRowIndex, "EffectiveDate")
        'Dim strItem As DevExpress.Web.CollectionItem()
        'strItem.SetValue("12-Dec-2011", 10)
        'grid.Columns.Assign(strItem)

    End Sub

    Protected Sub gvwReceivedChequeClearingStatus1_CustomColumnDisplayText(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewColumnDisplayTextEventArgs) Handles gvwReceivedChequeClearingStatus1.CustomColumnDisplayText
        'If gvwReceivedChequeClearingStatus1.FocusedRowIndex = True Then
        '    If e.Column.FieldName = "EffectiveDate" Then
        '        e.DisplayText = "12-Dec-2011"
        '    End If
        'End If
        'Dim grid As ASPxGridView = TryCast(sender, ASPxGridView)
        'Dim visibleIndex As Integer = Convert.ToInt32(e.VisibleRowIndex)
        ' If e.VisibleRowIndex = True Then
        ' End If


    End Sub

    Protected Sub gvwReceivedChequeClearingStatus1_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvwReceivedChequeClearingStatus1.DataBound

    End Sub
    Protected Sub gvwReceivedChequeClearingStatus1_FocusedRowChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvwReceivedChequeClearingStatus1.FocusedRowChanged
        Dim grid As ASPxGridView = TryCast(sender, ASPxGridView)

    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.RECONCILE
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
                End If
            End If

            Dim HidRights As HiddenField = CType(AMDVC.FindControl("hid_Rights"), HiddenField)
            HidRights.Value = dbac.fn_Get2DTString(ds.Tables("ModulesUserRights"), ds.Tables("ModulesUserRights1"), ds.Tables("ModulesUserRights2"), Session("isSupervisor"))

            'If (HidRights.Value.Trim = "") Then
            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub sb_ctrlClear(ByVal sender As Object, ByVal e As EventArgs) Handles hid_Clear.ValueChanged
        Try
            gvwReceivedChequeClearingStatus1.Enabled = True
            gvwReceivedChequeClearingStatus1.FilterEnabled = False
            gvwReceivedChequeClearingStatus1.FilterExpression = ""
            gvwReceivedChequeClearingStatus1.ClearSort()
            gvwReceivedChequeClearingStatus1.PageIndex = 0
            For i = 0 To gvwReceivedChequeClearingStatus1.Columns.Count - 1
                If gvwReceivedChequeClearingStatus1.Columns(i).Visible = True Then
                    gvwReceivedChequeClearingStatus1.Columns(i).VisibleIndex = i
                End If
            Next
            Session("DS_Voucher" + "_" + hidGID.Value) = Nothing
            ds.Clear()
            ' ddlBranch.SelectedItem.Value = Session("BranchId")
            If Not Session("BranchId") Is Nothing Then
                Dim strval As String = Session("BranchId")
                dbac.sb_SelectInList(ddlBranch, strval)
                UpdatePanelBranch.Update()
            End If
            Udpgvw.Update()
            'txtreqdt.Text = dbac.fn_LocalDt(Session("timeoffset"))
            sb_FillDataset()
            sb_loadGrid()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub sb_ctrlclGrid(ByVal sender As Object, ByVal e As EventArgs) Handles hid_Grid.ValueChanged
        gvwReceivedChequeClearingStatus1.Enabled = False
        Udpgvw.Update()
    End Sub
    'Sub sb_subcontrolEnable()
    '    Dim btnAdd As HtmlInputButton = CType(AMDVC.FindControl("btnAdd"), HtmlInputButton)
    '    Dim btnSearch As HtmlInputButton = CType(AMDVC.FindControl("btnSearch"), HtmlInputButton)
    '    Dim btnReport As HtmlInputButton = CType(AMDVC.FindControl("btnReport"), HtmlInputButton)
    '    Dim btnMod As HtmlInputButton = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
    '    btnAdd.Style.Add("display", "none")
    '    btnSearch.Style.Add("display", "none")
    '    btnReport.Style.Add("display", "none")
    '    btnMod.Style.Add("display", "table-cell")
    'End Sub
    'Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
    '    '    Try
    '    '        cboReconcil.SelectedIndex = -1
    '    '        sb_databind()
    '    '        sb_datadisp()
    '    '    Catch ex As Exception
    '    '        lblerrmsg.Text = ex.Message
    '    '    End Try
    '    'End Sub

    Protected Sub ddBankbook_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddBankbook.SelectedIndexChanged

        gvwReceivedChequeClearingStatus1.FilterExpression = ""
        gvwReceivedChequeClearingStatus1.FilterEnabled = False
        gvwReceivedChequeClearingStatus1.ClearSort()
        gvwReceivedChequeClearingStatus1.PageIndex = 0
        For i = 0 To gvwReceivedChequeClearingStatus1.Columns.Count - 1
            If gvwReceivedChequeClearingStatus1.Columns(i).Visible = True Then
                gvwReceivedChequeClearingStatus1.Columns(i).VisibleIndex = i
            End If
        Next
        gvwReceivedChequeClearingStatus1.FilterEnabled = False

        sb_FillDataset()
        sb_loadGrid()

        For Each column As GridViewColumn In gvwReceivedChequeClearingStatus1.Columns
            Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
            If col IsNot Nothing Then
                For inti As Integer = 0 To gvwReceivedChequeClearingStatus1.VisibleRowCount - 1
                    Dim value As Object = gvwReceivedChequeClearingStatus1.GetRowValues(inti, col.FieldName)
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

    Protected Sub ddStatus_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddStatus.SelectedIndexChanged

        gvwReceivedChequeClearingStatus1.FilterExpression = ""
        gvwReceivedChequeClearingStatus1.FilterEnabled = False
        gvwReceivedChequeClearingStatus1.ClearSort()
        gvwReceivedChequeClearingStatus1.PageIndex = 0
        For i = 0 To gvwReceivedChequeClearingStatus1.Columns.Count - 1
            If gvwReceivedChequeClearingStatus1.Columns(i).Visible = True Then
                gvwReceivedChequeClearingStatus1.Columns(i).VisibleIndex = i
            End If
        Next
        gvwReceivedChequeClearingStatus1.FilterEnabled = False

        sb_FillDataset()
        sb_loadGrid()

        For Each column As GridViewColumn In gvwReceivedChequeClearingStatus1.Columns
            Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
            If col IsNot Nothing Then
                For inti As Integer = 0 To gvwReceivedChequeClearingStatus1.VisibleRowCount - 1
                    Dim value As Object = gvwReceivedChequeClearingStatus1.GetRowValues(inti, col.FieldName)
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

    Protected Sub ddlBranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlBranch.SelectedIndexChanged

        gvwReceivedChequeClearingStatus1.FilterExpression = ""
        gvwReceivedChequeClearingStatus1.FilterEnabled = False
        gvwReceivedChequeClearingStatus1.ClearSort()
        gvwReceivedChequeClearingStatus1.PageIndex = 0
        For i = 0 To gvwReceivedChequeClearingStatus1.Columns.Count - 1
            If gvwReceivedChequeClearingStatus1.Columns(i).Visible = True Then
                gvwReceivedChequeClearingStatus1.Columns(i).VisibleIndex = i
            End If
        Next
        gvwReceivedChequeClearingStatus1.FilterEnabled = False

        sb_FillDataset()
        sb_loadGrid()

        For Each column As GridViewColumn In gvwReceivedChequeClearingStatus1.Columns
            Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
            If col IsNot Nothing Then
                For inti As Integer = 0 To gvwReceivedChequeClearingStatus1.VisibleRowCount - 1
                    Dim value As Object = gvwReceivedChequeClearingStatus1.GetRowValues(inti, col.FieldName)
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
End Class
