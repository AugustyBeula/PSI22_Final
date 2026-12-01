Imports System.Data
Partial Class Search_GN_SearchCostCentre
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim pnodes As TreeNode
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If

        If Not Page.IsPostBack Then
            PopulateRootLevel()
        End If
    End Sub
    Private Sub PopulateRootLevel()
        Try
            Dim ResultSet As New DataSet

            ResultSet = dbac.fn_sp_DataSet("Usp_11004_S_BaseLevelCostCentre", "")
            If (Not ResultSet Is Nothing) Then
                PopulateNodes(ResultSet.Tables(0), TVLedger.Nodes)
            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Private Sub PopulateNodes(ByVal dt As DataTable, ByVal nodes As TreeNodeCollection)
        Try
            For Each dr As DataRow In dt.Rows
                Dim tn As New TreeNode()
                tn.Text = dr("Name").ToString()
                tn.Value = dr("FA_CostCentreID")
                If (Not nodes.Contains(tn)) Then
                    nodes.Add(tn)
                    tn.PopulateOnDemand = (CInt(dr("ChildNodeCnt")) > 0)
                End If
            Next
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub PopulateSubLevel(ByVal parentid As String, ByVal parentNode As TreeNode)
        Try
            Dim ResultSet As New DataSet
            Dim strparam As String = ""
            strparam = dbac.fn_concat("ParentID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, parentNode.Value, 0)

            ResultSet = dbac.fn_sp_DataSet("Usp_11003_S_SubLevelCostCentre", strparam)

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
            'e.Node.Collapse()
            ' ''If (e.Node.Value = "L") Then
            ' ''    Exit Sub
            ' ''End If
            ' ''If (e.Node.Value = "L") Then
            ' ''    PopulateRootLevel()
            ' ''Else
            ' ''    PopulateSubLevel(e.Node.Value, e.Node)
            ' ''End If

            PopulateSubLevel(e.Node.Value, e.Node)

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub TreeView1_SelectedNodeChanged(ByVal sender As Object, ByVal e As EventArgs) Handles TVLedger.SelectedNodeChanged
        Try
            If (TVLedger.SelectedNode.Value = "L") Then
                Exit Sub
            End If
            Response.Redirect("../FA/TN_FA_CostCentre.aspx?id=" & TVLedger.SelectedNode.Value)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    ''Protected Sub btnCollapx_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCollapx.Click
    ''    'TVLedger.CollapseAll()
    ''End Sub
    Protected Sub btnExpand_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnExpand.Click
        TVLedger.ExpandAll()
    End Sub
    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("../FA/TN_FA_CostCentre.aspx")
    End Sub
    Protected Sub btnSelect_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSelect.Click
        Try
            Response.Redirect("../FA/TN_FA_CostCentre.aspx?id=" & hid_CostCentreID.Value)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
End Class
