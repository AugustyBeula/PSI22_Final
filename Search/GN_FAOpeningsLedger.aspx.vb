Imports System.Data
Partial Class Search_GN_FAOpeningsLedger
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Session("LEDFLAG") = "1"
        Session("companyid") = "1"
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
    End Sub
    Private Sub PopulateRootLevel()
        Try
            Dim ResultSet As New DataSet
            Dim strparam As String = ""
            strparam = dbac.fn_concat("companyid", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 0)
            ResultSet = dbac.fn_sp_DataSet("sp_FA_01053_S_LEDGERROOT", strparam)
            If (Not ResultSet Is Nothing) Then
                PopulateNodes(ResultSet.Tables(0), TVLedger.Nodes)
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub PopulateParentLevel(ByVal parentid As String, ByVal parentNode As TreeNode)
        Try
            Dim strparam As String = ""
            Dim ResultSet As New DataSet
            strparam = dbac.fn_concat("companyid", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
            strparam &= dbac.fn_concat("LAIE", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Asc(parentid), 0)
            ResultSet = dbac.fn_sp_DataSet("sp_FA_01053_S_LEDGERLAIEOpen", strparam)
            If (Not ResultSet Is Nothing) Then
                PopulateNodes(ResultSet.Tables(0), parentNode.ChildNodes)
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub PopulateNodes(ByVal dt As DataTable, ByVal nodes As TreeNodeCollection)
        Try
            For Each dr As DataRow In dt.Rows
                Dim tn As New TreeNode()
                tn.Text = dr("name").ToString()
                tn.Value = dr("ledgeridGLGID").ToString()
                If (Not nodes.Contains(tn)) Then
                    nodes.Add(tn)
                    tn.PopulateOnDemand = (CInt(dr("childnodecount")) > 0)
                End If
            Next
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub PopulateSubLevel(ByVal parentid As String, ByVal parentNode As TreeNode)
        Try
            Dim strNodeVal As String = parentNode.Value 'parentid
            Dim strLIGLGID() As String = strNodeVal.Split(":")
            Dim ResultSet As New DataSet
            Dim strparam As String = ""
            strparam = dbac.fn_concat("companyid", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
            strparam &= dbac.fn_concat("GROUPLEVEL", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, strLIGLGID(1), 1)
            strparam &= dbac.fn_concat("GROUPID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strLIGLGID(3), 0)
            ResultSet = dbac.fn_sp_DataSet("sp_FA_01054_S_LEDGERSUBLEVELOpen", strparam)

            If (Not ResultSet Is Nothing) Then
                PopulateNodes(ResultSet.Tables(0), parentNode.ChildNodes)
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub TreeView1_TreeNodePopulate(ByVal sender As Object, _
  ByVal e As System.Web.UI.WebControls.TreeNodeEventArgs) Handles TVLedger.TreeNodePopulate
        Try
            e.Node.Collapse()
            If (e.Node.Value = "P") Then
                Exit Sub
            End If
            If (e.Node.Value = "L" Or e.Node.Value = "A" Or e.Node.Value = "I" Or e.Node.Value = "E") Then
                PopulateParentLevel(e.Node.Value, e.Node)
            Else
                PopulateSubLevel(e.Node.Value, e.Node)
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub TreeView1_SelectedNodeChanged(ByVal sender As Object, ByVal e As EventArgs) Handles TVLedger.SelectedNodeChanged
        Try
            If (TVLedger.SelectedNode.Value = "L" Or TVLedger.SelectedNode.Value = "A" Or TVLedger.SelectedNode.Value = "I" Or TVLedger.SelectedNode.Value = "E") Then
                Exit Sub
            End If
            Dim strLedgerDet As String = TVLedger.SelectedNode.Value
            Dim strLedgerID() As String = strLedgerDet.Split(":")
            If strLedgerID.Length > 1 Then
                If strLedgerID(4) <> 0 Then
                    Exit Sub
                End If
            Else
                Exit Sub
            End If
            Dim strPLedgerDet As String = TVLedger.SelectedNode.Parent.Value
            Dim strPLedgerID() As String = strPLedgerDet.Split(":")
            Session("FillGridOpen") = TVLedger.SelectedNode.Value & ":" & TVLedger.SelectedNode.Text
            Dim dt As DataTable = CType(HttpContext.Current.Session("SessOpenLed"), DataTable)
            Dim drDup() As DataRow
            drDup = dt.Select("Ledger='" & TVLedger.SelectedNode.Text & "'")
            If (drDup.Length >= 1) Then
                lblerrmsg.Text = "Item - Duplication"
            Else
                Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >window.opener.postBackHiddenField('" & ConfigurationManager.AppSettings("TransactionId") & "$" & ConfigurationManager.AppSettings("ContentId") & "$hid_GridFill');self.close();</script>")
            End If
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
    Private Sub PopulateNodesSearch(ByVal dt As DataTable, ByVal nodes As TreeNodeCollection)
        Try
            Dim tnode As TreeNode
            Dim dtTree As DataTable
            dtTree = CType(Session("dt"), DataTable)
            For Each dr As DataRow In dt.Rows
                Dim tn As New TreeNode()
                tn.Text = dr("name").ToString()
                tn.Value = dr("ledgeridGLGID").ToString()
                If (Not nodes.Contains(tn)) Then
                    nodes.Add(tn)
                    tn.PopulateOnDemand = (CInt(dr("childnodecount")) > 0)
                End If
            Next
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
        ' Response.Redirect("../FA/TN_Opening_Ledger.aspx")
        Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >self.close();</script>")
    End Sub

    Public Sub Ledgerchage(ByVal sender As Object, ByVal e As EventArgs) Handles hid_LedgerChange.ValueChanged

    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            Dim ResultSet As New DataSet
            Dim strparam As String = ""
            strparam = dbac.fn_concat("LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_LedgerID.Value, 1)
            strparam &= dbac.fn_concat("companyid", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
            strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)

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
            usrctrlLedger.UsrCtrlText = hid_LedgerIDName.Value
            usrctrlLedger.UsrCtrlValue = hid_LedgerID.Value
            usrctrlLedger.UsrCtrl_AcceptChanges()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
End Class
