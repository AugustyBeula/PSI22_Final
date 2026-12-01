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
Imports System.Collections.Generic
Partial Class FA_TN_BankReconciliation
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
        Me.RegisterStartupScript("ReceiptDate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtreqdt',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
        Me.RegisterStartupScript("close1", "<script language='javascript'>fnload(1);</script>")
        Me.RegisterStartupScript("close2", "<script language='javascript'>fnCtrlvisible();</script>")

        Try
            Dim ArrSql As New ArrayList
            Dim ArrData As New ArrayList
            Dim ArrTblNm As New ArrayList
            Dim strparam As String = ""

            modRights.sb_RightsProc(ArrSql, ArrTblNm, ArrData, dbac.ModuleId, Session("empid"))
            'userRights
            If Not IsPostBack Then
                hidCurrDt.Value = dbac.fn_LocalDt(Session("offset"))
                txtreqdt.Text = dbac.fn_LocalDt(Session("timeoffset"))
                ArrData.Add(strparam)
                ArrSql.Add("Usp_00109_S_BankBooks")
                ArrTblNm.Add("Bank Book")
                ArrData.Add(strparam)
                ArrSql.Add("USP_00115_S_BranchList")
                ArrTblNm.Add("Branches")
                Dim guid As Guid = guid.NewGuid()
                guidString = guid.ToString()

                hidGID.Value = guidString

                ds = dbac.fn_sp_DataSetTblNm(ArrSql, ArrData, ArrTblNm)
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
                End If
            Else
                If Not Session("DS_Voucher" + "_" + hidGID.Value) Is Nothing Then
                    sb_loadGrid()
                End If
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_FillDataset()
        Try
            Dim arTbl As New ArrayList
            Dim arData As New ArrayList
            Dim arSQL As New ArrayList

            arTbl.Clear()
            arData.Clear()
            arSQL.Clear()

            Dim strparam As String = ""

            strparam = dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
            If ddlBranch.SelectedItem.Value <> "-1" Then
                strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddlBranch.SelectedItem.Value, 1)
            Else
                strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, DBNull.Value.ToString(), 1)
            End If
            strparam &= dbac.fn_concat("BankLedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ddBankbook.SelectedItem.Value, 1)
            strparam &= dbac.fn_concat("Reconsiled", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, IIf(ddStatus.SelectedItem.Value = -1, DBNull.Value.ToString(), ddStatus.SelectedItem.Value), 0)
            arTbl.Add("Voucher")
            arData.Add(strparam)
            arSQL.Add("Usp_00110_S_VoucherReconciliations")

            ds = dbac.fn_sp_DataSetTblNm(arSQL, arData, arTbl, 360000)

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
    Protected Sub gvwReceivedChequeClearingStatus1_RowDeleting(ByVal sender As Object, ByVal e As DevExpress.Web.Data.ASPxDataDeletingEventArgs) Handles gvwReceivedChequeClearingStatus1.RowDeleting

        Try
            Dim ds As DataSet = CType(Session("DS_Voucher" + "_" + hidGID.Value), DataSet)
            Dim visibleIndex As Integer
            Dim VoucherID As Integer
            visibleIndex = gvwReceivedChequeClearingStatus1.FocusedRowIndex
            VoucherID = gvwReceivedChequeClearingStatus1.GetRowValues(gvwReceivedChequeClearingStatus1.FocusedRowIndex, "FA_VoucherID")
            Session("VoucherID") = VoucherID
            For i = 0 To ds.Tables("Voucher").Rows.Count - 1
                If VoucherID = ds.Tables("Voucher").Rows(i)("FA_VoucherID") Then
                    ds.Tables("Voucher").Rows(i)("EffectiveDate") = txtreqdt.Text
                    ds.Tables("Voucher").Rows(i)("Reconsiled") = 1
                    ds.Tables("Voucher").Rows(i)("ChequeBounce") = 1
                    ds.Tables("Voucher").Rows(i)("ICURRENT_AMD") = "U"
                    ds.AcceptChanges()
                    gvwReceivedChequeClearingStatus1.DataSource = ds.Tables("Voucher")
                    gvwReceivedChequeClearingStatus1.DataBind()
                    Session("DS_Voucher" + "_" + hidGID.Value) = ds
                    'gvwReceivedChequeClearingStatus1.Selection.UnselectRow(visibleIndex)
                    Udpgvw.Update()
                    hidSelectCount.Value = 1
                    upnlhidSelCnt.Update()
                    e.Cancel = True
                End If
            Next
           
         
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try

    End Sub

    Protected Sub gvwReceivedChequeClearingStatus1_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hid_Reconciled.ValueChanged
        Try
            Dim ds As DataSet = CType(Session("DS_Voucher" + "_" + hidGID.Value), DataSet)
            Dim visibleIndex As Integer
            Dim VoucherID As Integer
            visibleIndex = gvwReceivedChequeClearingStatus1.FocusedRowIndex
            VoucherID = gvwReceivedChequeClearingStatus1.GetRowValues(gvwReceivedChequeClearingStatus1.FocusedRowIndex, "FA_VoucherID")
            Session("VoucherID") = VoucherID
            For i = 0 To ds.Tables("Voucher").Rows.Count - 1
                If VoucherID = ds.Tables("Voucher").Rows(i)("FA_VoucherID") Then
                    ds.Tables("Voucher").Rows(i)("EffectiveDate") = txtreqdt.Text
                    ds.Tables("Voucher").Rows(i)("Reconsiled") = 1
                    ds.Tables("Voucher").Rows(i)("ChequeBounce") = 0
                    ds.Tables("Voucher").Rows(i)("ICURRENT_AMD") = "U"
                    ds.AcceptChanges()
                    gvwReceivedChequeClearingStatus1.DataSource = ds.Tables("Voucher")
                    gvwReceivedChequeClearingStatus1.DataBind()
                    Session("DS_Voucher" + "_" + hidGID.Value) = ds

                    'gvwReceivedChequeClearingStatus1.Selection.UnselectRow(visibleIndex)
                    Udpgvw.Update()
                    hidSelectCount.Value = 1
                    upnlhidSelCnt.Update()
                End If
            Next
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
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
            If Not Session("BranchId") Is Nothing Then
                Dim strval As String = Session("BranchId")
                dbac.sb_SelectInList(ddlBranch, strval)
                UpdatePanelBranch.Update()
            End If
            Udpgvw.Update()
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

        gvwReceivedChequeClearingStatus1.FilterExpression = ""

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

    Protected Sub gvwReceivedChequeClearingStatus1_HtmlRowCreated(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewTableRowEventArgs) Handles gvwReceivedChequeClearingStatus1.HtmlRowCreated
        Try
            If ddStatus.SelectedItem.Value = 0 Then
                SetCommandColumnClass("Bounce", "viscol")
                SetCommandColumnClass("Reconcile", "viscol")
            ElseIf ddStatus.SelectedItem.Value = 1 Then
                SetCommandColumnClass("Bounce", "viscol")
                SetCommandColumnClass("Reconcile", "hiddencol")
            Else
                SetCommandColumnClass("Bounce", "hiddencol")
                SetCommandColumnClass("Reconcile", "hiddencol")
            End If
            HideFilterCellIfHidden(e)
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    ' Show/hide a Reconcile/Bounce column via CSS. The filter-row (and footer) cell must get
    ' the class too, otherwise a hidden column leaves an empty cell at the end of the filter row
    ' and a blank strip appears to the right of the last visible column.
    Private Sub SetCommandColumnClass(ByVal colName As String, ByVal cssClass As String)
        Dim col As DevExpress.Web.GridViewColumn = gvwReceivedChequeClearingStatus1.Columns(colName)
        If col Is Nothing Then Exit Sub
        col.CellStyle.CssClass = cssClass
        col.HeaderStyle.CssClass = cssClass
        col.FooterCellStyle.CssClass = cssClass
    End Sub

    ' Command columns have no FilterCellStyle, so tag their filter-row cell here.
    Private Sub HideFilterCellIfHidden(ByVal e As DevExpress.Web.ASPxGridViewTableRowEventArgs)
        If e.RowType <> DevExpress.Web.GridViewRowType.Filter Then Exit Sub
        Dim visCols As New List(Of DevExpress.Web.GridViewColumn)
        For Each c As DevExpress.Web.GridViewColumn In gvwReceivedChequeClearingStatus1.VisibleColumns
            visCols.Add(c)
        Next
        ' Group indent cells (when grouped) come before the column cells
        Dim offset As Integer = e.Row.Cells.Count - visCols.Count
        If offset < 0 Then Exit Sub
        For i As Integer = 0 To visCols.Count - 1
            If visCols(i).HeaderStyle.CssClass = "hiddencol" Then
                Dim cell As System.Web.UI.WebControls.TableCell = e.Row.Cells(offset + i)
                cell.CssClass = (cell.CssClass & " hiddencol").Trim()
            End If
        Next
    End Sub


    'Protected Sub gvwReceivedChequeClearingStatus1_ChkBounce(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidChkBounce.ValueChanged
    '    Try
    '        Dim ds As DataSet = CType(Session("DS_Voucher"), DataSet)
    '        Dim visibleIndex As Integer
    '        For i = 0 To gvwReceivedChequeClearingStatus1.VisibleRowCount - 1
    '            Dim chkCHBounce As CheckBox = gvwReceivedChequeClearingStatus1.FindRowCellTemplateControl(i, gvwReceivedChequeClearingStatus1.Columns("ChequeBounce"), "chkChequeBounce")
    '            If chkCHBounce.Checked = True Then
    '                ds.Tables("Voucher").Rows(visibleIndex)("ChequeBounce") = 1
    '                ds.Tables("Voucher").Rows(visibleIndex)("ICURRENT_AMD") = "U"
    '                ds.AcceptChanges()
    '                gvwReceivedChequeClearingStatus1.DataSource = ds.Tables("Voucher")
    '                gvwReceivedChequeClearingStatus1.DataBind()
    '                Session("DS_Voucher") = ds

    '                'gvwReceivedChequeClearingStatus1.Selection.UnselectRow(visibleIndex)
    '                'Udpgvw.Update()
    '            Else
    '                ds.Tables("Voucher").Rows(visibleIndex)("ChequeBounce") = 0
    '                ds.Tables("Voucher").Rows(visibleIndex)("ICURRENT_AMD") = "U"
    '                ds.AcceptChanges()
    '                gvwReceivedChequeClearingStatus1.DataSource = ds.Tables("Voucher")
    '                gvwReceivedChequeClearingStatus1.DataBind()
    '                Session("DS_Voucher") = ds

    '                'gvwReceivedChequeClearingStatus1.Selection.UnselectRow(visibleIndex)
    '                'Udpgvw.Update()
    '            End If
    '        Next
    '    Catch ex As Exception
    '        lblErrMsg.Text = ex.Message
    '    End Try
    'End Sub
End Class
