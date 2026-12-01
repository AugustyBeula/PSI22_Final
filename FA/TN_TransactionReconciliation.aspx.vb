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
Imports System.Runtime.Serialization
Partial Class FA_TN_TransactionReconciliation

    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim ds As New DataSet
    Dim modRights As New ModuleRights
    Dim intindex, intADelet As Int16

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            sb_ModuleDet()
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()

            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

            ArParam.Add("")
            ArSQL.Add("USP_10457_Options")
            ArTblNm.Add("RelaodOption")


            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            ' ds = dbac.fn_sp_DataSetTblNm("sp_01051_S_GRPLEDBRANCH", "", "GRPLEDBRANCH")


            If Not ds Is Nothing Then
                sb_Rights()
                'If Not Page.IsPostBack Then
                If Not ds.Tables("RelaodOption") Is Nothing Then
                    If ds.Tables("RelaodOption").Rows.Count > 0 Then
                        hidReloadOption.Value = ds.Tables("RelaodOption").Rows(0)("Value")
                    End If
                End If
                'If ds.Tables("RelaodOption").Rows(0)("Value").ToString.ToLower = "auto" Then
                '    btnReload.Attributes.Add("display", "none")
                'End If
                'End If
            End If

            If Not IsPostBack Then
                If Not (Request.QueryString("FA_LedgerID")) Is Nothing Then
                    hidLedger.Value = Request.QueryString("LedgerName")
                    hidLedgerID.Value = Request.QueryString("FA_LedgerID")
                    usrctrlLedger.UsrCtrlText = hidLedger.Value
                    usrctrlLedger.UsrCtrlValue = hidLedgerID.Value
                    usrctrlLedger.UsrCtrl_AcceptChanges()
                    LoadReport()
                End If
            Else
                If hidLedgerID.Value <> "" Then
                    LoadReport()
                    If hid_PBBRID.Value <> "" Then
                        'Dim s() As String = hid_PBBRID.Value.Split(",")
                        'Dim intIndex As Integer = 0
                        'For intIndex = 0 To s.Length - 1
                        '    gvwPendingBills.Selection.SelectRowByKey(s(intIndex))
                        '    UdpgvwPendingBills.Update()
                        'Next

                    End If
                End If

            End If
        Catch ex As Exception

        End Try
    End Sub

    'Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
    '    Try
    '        LoadReport()
    '    Catch ex As Exception

    '    End Try
    'End Sub
    Sub LoadReport()
        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Dim strparam As String = ""

        strparam = dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("branchid"), 1)
        strparam &= dbac.fn_concat("Basic_FA_LedgerTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        strparam &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidLedgerID.Value, 1)
        strparam &= dbac.fn_concat("Against", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboAgainst.SelectedValue, 0)

        ArSQL.Add("USP_FA_000127_PendingBills")
        ArParam.Add(strparam)
        ArTblNm.Add("PendingBills")
        ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

        If Not ds Is Nothing Then
            ' Page.ClientScript.RegisterStartupScript(GetType(Page), "bills", "fnvisible();", True)
            ' ScriptManager.RegisterStartupScript(Me, Page.GetType, "Script", "fnCtrlvisible();", True)
            ScriptManager.RegisterStartupScript(Me, Page.GetType, "Script", "fnvisible();", True)
            If ds.Tables("PendingBills").Rows.Count > 0 Then

                gvwPendingBills.DataSource = ds.Tables("PendingBills")
                gvwPendingBills.DataBind()
                UdpgvwPendingBills.Update()
            Else
                gvwPendingBills.DataSource = Nothing
                gvwPendingBills.DataBind()
                UdpgvwPendingBills.Update()

            End If
            strparam = dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("branchid"), 1)
            strparam &= dbac.fn_concat("Basic_FA_LedgerTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            strparam &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidLedgerID.Value, 1)
            strparam &= dbac.fn_concat("Against", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboAgainst.SelectedValue, 0)
            ArSQL.Add("USP_FA_000127_UnAdjustmentAmount")
            ArParam.Add(strparam)
            ArTblNm.Add("UnadjustmentAmount")
            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            Dim inti As Integer
            If ds.Tables("UnadjustmentAmount").Rows.Count > 0 Then

                gvwUnAdjustmentAmount.DataSource = ds.Tables("UnadjustmentAmount")
                gvwUnAdjustmentAmount.DataBind()
                If cboAgainst.SelectedValue = 2 Then
                    gvwPendingBills.Columns("Against").Visible = True
                Else
                    gvwPendingBills.Columns("Against").Visible = False

                End If

                For inti = 0 To gvwUnAdjustmentAmount.VisibleRowCount - 1
                    If gvwUnAdjustmentAmount.Selection.IsRowSelected(inti) = True Then
                        hid_UAAmount.Value = ds.Tables("UnadjustmentAmount").Rows(inti)("Amount")
                        UpdatePanelChklstUAHid.Update()
                    End If
                Next

                UdpgvwUnAdjustmentAmount.Update()
            Else

                gvwUnAdjustmentAmount.DataSource = Nothing
                gvwUnAdjustmentAmount.DataBind()

                UdpgvwUnAdjustmentAmount.Update()
                ScriptManager.RegisterStartupScript(Me, Page.GetType, "Script", "fnhide();", True)
            End If
        Else
            gvwPendingBills.DataSource = Nothing
            gvwPendingBills.DataBind()
            UdpgvwPendingBills.Update()
            gvwUnAdjustmentAmount.DataSource = Nothing
            gvwUnAdjustmentAmount.DataBind()

            UdpgvwUnAdjustmentAmount.Update()
            ScriptManager.RegisterStartupScript(Me, Page.GetType, "Script", "fnhide();", True)
        End If

    End Sub
    Sub sb_FillChk(ByVal sender As Object, ByVal e As EventArgs) Handles hidChk.ValueChanged
        Dim inti As Int16
        Dim strAddID As String = ""
        If HidChangeIndex.Value = 2 Then
            'For inti = 0 To chklstUA.Items.Count - 1
            '    If chklstUA.Items(inti).Selected = True Then
            '        strAddID &= "," & chklstUA.Items(inti).Value
            '    End If
            'Next
            'UpdatePanelChklstUA.Update()
            If strAddID.Length >= 2 Then
                Dim strretID As String
                strretID = strAddID.Substring(1, strAddID.Length - 1)
                'hidUAID.Value = strretID
            Else
                ' hidUAID.Value = ""
            End If
            UpdatePanelChklstUAHid.Update()
        End If

        If HidChangeIndex.Value = 1 Then
            'For inti = 0 To chklstPB.Items.Count - 1
            '    If chklstPB.Items(inti).Selected = True Then
            '        strAddID &= "," & chklstPB.Items(inti).Value
            '    End If
            'Next
            'UpdatePanelChklstPB.Update()
            If strAddID.Length >= 2 Then
                Dim strretID As String
                strretID = strAddID.Substring(1, strAddID.Length - 1)
                ' hidPBID.Value = strretID
            Else
                ' hidPBID.Value = ""
            End If
            UpdatePanelChklstPBHid.Update()
        End If
    End Sub


    Protected Sub sessionclear(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            usrctrlLedger.UsrCtrlValue = ""
            usrctrlLedger.UsrCtrlText = ""
            usrctrlLedger.UsrCtrl_AcceptChanges()
            UpnlLedger.Update()
            hidLedger.Value = ""
            hidLedgerID.Value = ""
            hid_PBFAVoucherid.Value = ""
            hid_PBAmount.Value = ""
            hid_PBBRID.Value = ""
            hid_PBExtVoucherid.Value = ""
            hid_PBExtVoucherTypeid.Value = ""
            hid_PBID.Value = ""
            hid_PBLedgerid.Value = ""
            hid_PBParticulars.Value = ""
            UpdatePanelChklstPBHid.Update()
            hid_UAFAVoucherid.Value = ""
            hid_UAAmount.Value = ""
            hid_UABRID.Value = ""
            hid_UAExtVoucherid.Value = ""
            hid_UAExtVoucherTypeid.Value = ""
            hid_UAID.Value = ""
            cboAgainst.SelectedValue = "1"
            hid_UAParticulars.Value = ""
            UpdatePanelChklstUAHid.Update()
            ds = Nothing
            usrctrlLedger.CtrlFocus()
        Catch ex As Exception

        End Try
    End Sub
    Sub sb_SessClear(ByVal sender As Object, ByVal e As EventArgs) Handles hidSessclr.ValueChanged
        Try
            sessionclear(sender, e)

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub hidRefresh_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidRefresh.ValueChanged
        Try
            gvwPendingBills.Selection.UnselectAll()
            gvwUnAdjustmentAmount.Selection.UnselectAll()

            LoadReport()

        Catch ex As Exception

        End Try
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

            'If (ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count = 0) Then
            '    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            'End If

            Dim HidRights As HiddenField = CType(AMDVC.FindControl("hid_Rights"), HiddenField)
            HidRights.Value = dbac.fn_Get2DTString(ds.Tables("ModulesUserRights"), ds.Tables("ModulesUserRights1"), ds.Tables("ModulesUserRights2"), Session("isSupervisor"))
            Dim strRights As String = HidRights.Value
            Dim arRights = strRights.Split("_")
            Dim strDateRights As String = arRights(ConfigurationManager.AppSettings("dtRightsIndex"))
            'If (strDateRights.ToLower = "y") Then
            '    divdt.Style.Add("Display", "table-cell")
            'Else
            '    divdt.Style.Add("Display", "none")
            'End If
            If (HidRights.Value.Trim = "") Then
                If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                End If
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.TransactionReconciliation
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub



    'Private Sub GridView1_CustomColumnSort(ByVal sender As System.Object, _
    'ByVal e As CustomColumnSortEventArgs) Handles gvwPendingBills.CustomColumnSort
    '    Dim view As GridView = sender
    '    If view Is Nothing Then
    '        Return
    '    End If
    '    Try
    '        If e.Column.FieldName = "VDate" Then
    '            Dim val1 As Object = view.Columns.Item(e.ListSourceRowIndex1) ' view.GetListSourceRowCellValue(e.ListSourceRowIndex1, "IsEmptyRow")
    '            Dim val2 As Object = view.Columns.Item(e.ListSourceRowIndex2) 'view.GetListSourceRowCellValue(e.ListSourceRowIndex2, "IsEmptyRow")
    '            e.Handled = True
    '            e.Result = System.Collections.Comparer.Default.Compare(val1, val2)
    '        End If
    '    Catch ee As Exception
    '        '...
    '    End Try
    'End Sub

End Class
