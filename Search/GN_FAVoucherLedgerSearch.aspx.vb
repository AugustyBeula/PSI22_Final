Imports System.Data
Partial Class Search_GN_FAVoucherLedgerSearch
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Shared ACTypeID, VoTypeID As Int16
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Session("LEDFLAG") = "1"
        If Not Page.IsPostBack Then
            ACTypeID = Request.QueryString("ACTID")
            VoTypeID = Request.QueryString("VOTID")
            hid_VoucherID.Value = Request.QueryString("VOTID")
            hid_ActypeID.Value = Request.QueryString("ACTID")
        End If
    End Sub
    Private Sub PopulateParentLevel(ByVal parentid As String, ByVal parentNode As TreeNode)
        Dim strparam As String = ""
        Dim ResultSet As New DataSet
        strparam = dbac.fn_concat("companyid", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
        strparam &= dbac.fn_concat("LAIE", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Asc(parentid), 0)
        ResultSet = dbac.fn_sp_DataSet("sp_FA_01083_S_LEDGERLAIE", strparam)
        If (Not ResultSet Is Nothing) Then
            PopulateNodes(ResultSet.Tables(0), parentNode.ChildNodes)
        End If
    End Sub
    Private Sub PopulateNodes(ByVal dt As DataTable, ByVal nodes As TreeNodeCollection)

        For Each dr As DataRow In dt.Rows
            Dim tn As New TreeNode()
            tn.Text = dr("name").ToString()
            tn.Value = dr("LedIDDet").ToString()
            nodes.Add(tn)
            tn.PopulateOnDemand = (CInt(dr("childnodecount")) > 0)
        Next
    End Sub
    Private Sub PopulateSubLevel(ByVal parentid As String, ByVal parentNode As TreeNode)
        Dim strNodeVal As String = parentNode.Value 'parentid
        Dim strLIGLGID() As String = strNodeVal.Split(":")
        Dim ResultSet As New DataSet
        Dim strparam As String = ""
        strparam = dbac.fn_concat("ACtype", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, ACTypeID, 1)
        strparam &= dbac.fn_concat("FA_VoucherTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, VoTypeID, 1)
        strparam &= dbac.fn_concat("GROUPLEVEL", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, strLIGLGID(1), 1)
        strparam &= dbac.fn_concat("companyid", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
        strparam &= dbac.fn_concat("GROUPID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strLIGLGID(0), 0)
        ResultSet = dbac.fn_sp_DataSet("SP_FA_01085_S_Ledgerdet", strparam)
        PopulateNodes(ResultSet.Tables(0), parentNode.ChildNodes)
    End Sub
    Protected Sub TreeView1_TreeNodePopulate(ByVal sender As Object, _
ByVal e As System.Web.UI.WebControls.TreeNodeEventArgs) Handles TVLedger.TreeNodePopulate
        If (e.Node.Value = "P") Then
            Exit Sub
        End If
        If (e.Node.Value = "L" Or e.Node.Value = "A" Or e.Node.Value = "I" Or e.Node.Value = "E") Then
            PopulateParentLevel(e.Node.Value, e.Node)
        Else
            PopulateSubLevel(e.Node.Value, e.Node)
        End If

    End Sub
    Protected Sub TreeView1_SelectedNodeChanged(ByVal sender As Object, ByVal e As EventArgs) Handles TVLedger.SelectedNodeChanged
        Try
            Dim strLedgerDet As String = TVLedger.SelectedNode.Value
            Dim strLedgerID() As String = strLedgerDet.Split(":")
            If (TVLedger.SelectedNode.Value = "L" Or TVLedger.SelectedNode.Value = "A" Or TVLedger.SelectedNode.Value = "I" Or TVLedger.SelectedNode.Value = "E") Then
                Exit Sub
            End If
            If strLedgerID.Length > 1 Then
                If strLedgerID(4) <> 0 Then
                    Exit Sub
                End If
            Else
                Exit Sub
            End If
            Dim strPLedgerDet As String = TVLedger.SelectedNode.Parent.Value
            Dim strPLedgerID() As String = strPLedgerDet.Split(":")
            Session("FillGridret") = TVLedger.SelectedNode.Value & ":" & TVLedger.SelectedNode.Text
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >window.opener.postBackHiddenField('" & ConfigurationManager.AppSettings("TransactionId") & "$" & ConfigurationManager.AppSettings("ContentId") & "$hidGridFill');self.close();</script>")
            '$FillGridRet.value=" & TVLedger.SelectedNode.Value & "
            'Response.Redirect("../FA/TN_Ledger_Master.aspx?id=" & strLedgerID(3) & "&PID=" & TVLedger.SelectedNode.Parent.Value & "&PTXT=" & TVLedger.SelectedNode.Parent.Text)

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnCollapx_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCollapx.Click
        TVLedger.CollapseAll()
    End Sub

    Protected Sub btnExpand_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnExpand.Click
        TVLedger.ExpandAll()
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        'Response.Redirect("../FA/TN_Voucher.aspx")
        Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >self.close();</script>")
    End Sub
    Public Sub LedgerChage(ByVal sender As Object, ByVal e As EventArgs) Handles hid_LedgerChange.ValueChanged

    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            Dim ResultSet As New DataSet
            Dim strparam As String = ""
            strparam = dbac.fn_concat("LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_LedgerID.Value, 1)
            strparam &= dbac.fn_concat("companyid", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
            strparam &= dbac.fn_concat("FA_BRANCHID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)

            ResultSet = dbac.fn_sp_DataSet("SP_FA_1058_RootLedgerSrch", strparam)
            If ResultSet.Tables(0).Rows.Count > 0 Then
                txtLAIE.Text = ResultSet.Tables(0).Rows(0)("LAIE")
            Else
                Exit Try
            End If


            If (Not ResultSet Is Nothing) Then
                Session("dt") = ResultSet.Tables(0)
                Dim tn As New TreeNode
                Select Case txtLAIE.Text
                    Case "76"
                        TVLedger.Nodes(0).Expand()
                        TVLedger.Nodes(0).ChildNodes(0).Expand()
                        PopulateParentLevelSearch(TVLedger.Nodes(0).ChildNodes(0))

                    Case "65"
                        TVLedger.Nodes(0).Expand()
                        TVLedger.Nodes(0).ChildNodes(1).Expand()
                        PopulateParentLevelSearch(TVLedger.Nodes(0).ChildNodes(1))
                    Case "73"
                        TVLedger.Nodes(0).Expand()
                        TVLedger.Nodes(0).ChildNodes(2).Expand()
                        PopulateParentLevelSearch(TVLedger.Nodes(0).ChildNodes(2))
                    Case "69"
                        TVLedger.Nodes(0).Expand()
                        TVLedger.Nodes(0).ChildNodes(3).Expand()
                        PopulateParentLevelSearch(TVLedger.Nodes(0).ChildNodes(3))
                End Select

                Select Case txtLAIE.Text
                    Case "76"
                        TVLedger.Nodes(0).Expand()
                        TVLedger.Nodes(0).ChildNodes(0).Expand()
                        PopulateParentLevelSearch(TVLedger.Nodes(0).ChildNodes(0))

                    Case "65"
                        TVLedger.Nodes(0).Expand()
                        TVLedger.Nodes(0).ChildNodes(1).Expand()
                        PopulateParentLevelSearch(TVLedger.Nodes(0).ChildNodes(1))
                    Case "73"
                        TVLedger.Nodes(0).Expand()
                        TVLedger.Nodes(0).ChildNodes(2).Expand()
                        PopulateParentLevelSearch(TVLedger.Nodes(0).ChildNodes(2))
                    Case "69"
                        TVLedger.Nodes(0).Expand()
                        TVLedger.Nodes(0).ChildNodes(3).Expand()
                        PopulateParentLevelSearch(TVLedger.Nodes(0).ChildNodes(3))
                End Select
            End If

            usrctrlLedger.UsrCtrlText = hid_LedgerName.Value
            usrctrlLedger.UsrCtrlValue = hid_LedgerIDAll.Value
            usrctrlLedger.UsrCtrl_AcceptChanges()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub PopulateParentLevelSearch(ByVal parentNode As TreeNode)
        Try
            Dim dt As DataTable
            dt = CType(Session("dt"), DataTable)
            Dim Flag = False
            Dim tvnode As TreeNode
            tvnode = Nothing
            Dim intIndex As Integer
            For intIndex = 0 To parentNode.ChildNodes.Count - 1
                Dim dr() As DataRow
                dr = dt.Select("Name='" & parentNode.ChildNodes(intIndex).Text & "'")
                If (dr.Length >= 1) Then
                    parentNode.ChildNodes(intIndex).Expand()
                    tvnode = parentNode.ChildNodes(intIndex)
                    If (parentNode.ChildNodes(intIndex).ChildNodes.Count > 0) Then
                        Flag = True
                    End If
                End If
            Next
            If (Flag = True) Then
                PopulateParentLevelSearch(tvnode)
            Else
                Exit Sub
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
End Class
