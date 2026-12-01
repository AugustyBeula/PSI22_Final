Imports System.Data
Partial Class Search_SearchLedger
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Session("LEDFLAG") = "1"
        'Session("companyid") = "1"
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        If Not Page.IsPostBack Then
            'PopulateRootLevel()
        End If
    End Sub
    Private Sub PopulateRootLevel()
        Try

            ' Dim sqlQuery As String
            'sqlQuery = "select fa_ledgerid,grouplevel,groupid,(select count(*) from mfa_ledgertree wshere level=1  and " _
            '          & " fa_ledgergroupid=mfal.groupid) as childnodecount ,mfal.name  +ltrim(mfal.fa_ledgerid) + ':' +  ltrim(grouplevel) +  ':' + ltrim(isnull(groupid,0))  as name ,ltrim(mfal.fa_ledgerid) + ':' +  ltrim(grouplevel) +  ':' + ltrim(isnull(groupid,0)) as ledgeridGLGID " _
            '          & " from mfa_ledgers mfal where grouplevel=0 " _
            '          & " and companyid=0 order by sorter,mfal.isgroup desc ,name"
            Dim ResultSet As New DataSet
            ' ResultSet = dbac.fn_SQL_DataSet(sqlQuery)
            Dim strparam As String = ""
            strparam = dbac.fn_concat("companyid", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
            strparam &= dbac.fn_concat("fa_branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("branchid"), 0)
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
            strparam &= dbac.fn_concat("LAIE", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Asc(parentid), 1)
            strparam &= dbac.fn_concat("fa_branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("branchid"), 0)

            ResultSet = dbac.fn_sp_DataSet("sp_FA_01053_S_LEDGERLAIE", strparam)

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
                tn.Text = dr("Name").ToString()
                'tn.Value = dr("ledgeridGLGID").ToString()
                tn.Value = dr("FA_LedgerID")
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
            Dim ResultSet As New DataSet
            Dim strparam As String = ""
            strparam = dbac.fn_concat("FA_LedgerID_Parent", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, parentNode.Value, 1)
            strparam &= dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
            strparam &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("branchid"), 0)
            ResultSet = dbac.fn_sp_DataSet("sp_FA_01054_S_LEDGERSUBLEVEL", strparam)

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
            'Dim strLedgerDet As String = TVLedger.SelectedNode.Value
            'Dim strLedgerID() As String = strLedgerDet.Split(":")
            'Dim strPLedgerDet As String = TVLedger.SelectedNode.Parent.Value
            'Dim strPLedgerID() As String = strPLedgerDet.Split(":")
            Response.Redirect("../FA/TN_Ledger_Master.aspx?id=" & TVLedger.SelectedNode.Value)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            Dim ResultSet As New DataSet
            Dim strparam As String = ""
            strparam = dbac.fn_concat("LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_LedgerID.Value, 1)
            strparam &= dbac.fn_concat("companyid", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
            strparam &= dbac.fn_concat("fa_branchid", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("branchid"), 0)
            ResultSet = dbac.fn_sp_DataSet("SP_FA_1058_RootLedgerSrch", strparam)

            'Dim strNodeVal As String = parentNode.Value 'parentid
            'Dim strLIGLGID() As String = strNodeVal.Split(":")
            'Dim ResultSet As New DataSet
            'Dim strparam As String = ""
            'strparam = dbac.fn_concat("companyid", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
            'strparam &= dbac.fn_concat("GROUPLEVEL", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, txtGroupLevel.Text, 1)
            'strparam &= dbac.fn_concat("GROUPID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, txtstrLIGLGID(3), 0)
            'ResultSet = dbac.fn_sp_DataSet("sp_FA_01054_S_LEDGERSUBLEVEL", strparam)

            'If (Not ResultSet Is Nothing) Then
            '    PopulateNodes(ResultSet.Tables(0), parentNode.ChildNodes)
            'End If

            txtLAIE.Text = ResultSet.Tables(0).Rows(0)("LAIE")

            'TVLedger.Nodes(0).Expand()
            If (Not ResultSet Is Nothing) Then
                Session("dt") = ResultSet.Tables(0)
                Dim tn As New TreeNode
                Select Case txtLAIE.Text
                    Case "76"
                        TVLedger.Nodes(0).Expand()
                        TVLedger.Nodes(0).ChildNodes(0).Expand()
                        PopulateParentLevelSearch(TVLedger.Nodes(0).ChildNodes(0))
                        'UpdatePanelTree.Update()
                        'TVLedger.Nodes(0).ChildNodes(0).Expand()
                        ' tn = GetRootIndex(TVLedger.Nodes(0).ChildNodes(0).ChildNodes, ResultSet.Tables(0))
                        'PopulateSubLevelSearch(TVLedger.Nodes(0).ChildNodes(0), txtGroupLevel.Text, txtSearch.Text)
                    Case "65"
                        TVLedger.Nodes(0).Expand()
                        TVLedger.Nodes(0).ChildNodes(1).Expand()
                        PopulateParentLevelSearch(TVLedger.Nodes(0).ChildNodes(1))
                    Case "73"
                        TVLedger.Nodes(0).Expand()
                        TVLedger.Nodes(0).ChildNodes(2).Expand()
                        PopulateParentLevelSearch(TVLedger.Nodes(0).ChildNodes(2))
                        'tn = GetRootIndex(TVLedger.Nodes(0).ChildNodes(2).ChildNodes, ResultSet.Tables(0))
                        'PopulateSubLevelSearch(TVLedger.Nodes(0).ChildNodes(2), txtGroupLevel.Text, txtSearch.Text)
                    Case "69"
                        TVLedger.Nodes(0).Expand()
                        TVLedger.Nodes(0).ChildNodes(3).Expand()
                        PopulateParentLevelSearch(TVLedger.Nodes(0).ChildNodes(3))
                        '                TVLedger.Nodes(0).ChildNodes(3).Expand()
                        'tn = GetRootIndex(TVLedger.Nodes(0).ChildNodes(3).ChildNodes, ResultSet.Tables(0))
                        'PopulateSubLevelSearch(TVLedger.Nodes(0).ChildNodes(3), txtGroupLevel.Text, txtSearch.Text)
                End Select
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub
    Function GetRootIndex(ByVal parentNode As TreeNodeCollection, ByVal dt As DataTable) As TreeNode
        Dim intIndex As Integer
        For intIndex = 0 To parentNode.Count - 1
            Dim dr() As DataRow
            dr = dt.Select("Name='" & parentNode(intIndex).Text & "'")
            If (dr.Length >= 1) Then
                parentNode(intIndex).Expand()
                If (dr(0)("grouplevel") <> txtGroupLevel.Text) Then
                    If (parentNode(intIndex).ChildNodes.Count > 0) Then
                        GetRootIndex(parentNode(intIndex).ChildNodes, dt)
                    Else
                        Return Nothing
                    End If

                Else
                    Return Nothing
                End If

                '          Return parentNode(intIndex)
            End If
        Next
        Return Nothing
    End Function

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
                    UpdatePanelTree.Update()
                    tvnode = parentNode.ChildNodes(intIndex)
                    If (parentNode.ChildNodes(intIndex).ChildNodes.Count > 0) Then
                        Flag = True
                    End If
                    'If (parentNode.ChildNodes(intIndex).ChildNodes.Count > 0) Then
                    '    PopulateParentLevelSearch(parentNode.ChildNodes(intIndex))
                    'End If
                End If
            Next
            If (Flag = True) Then
                PopulateParentLevelSearch(tvnode)
            Else
                UpdatePanelTree.Update()
                Exit Sub
            End If
            'Dim strparam As String = ""
            'Dim ResultSet As New DataSet
            'strparam = dbac.fn_concat("companyid", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
            'strparam &= dbac.fn_concat("LAIE", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Asc(parentid), 0)
            'ResultSet = dbac.fn_sp_DataSet("sp_FA_01053_S_LEDGERLAIE", strparam)
            'If (Not ResultSet Is Nothing) Then
            '    PopulateNodesSearch(ResultSet.Tables(0), parentNode.ChildNodes)
            'End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub PopulateNodesSearch(ByVal dt As DataTable, ByVal nodes As TreeNodeCollection)
        Try
            Dim tnode As TreeNode
            Dim dtTree As DataTable
            dtTree = CType(Session("dt"), DataTable)

            '   If (Not dtTree Is Nothing) Then
            For Each dr As DataRow In dt.Rows
                Dim tn As New TreeNode()
                tn.Text = dr("name").ToString()
                tn.Value = dr("ledgeridGLGID").ToString()
                If (Not nodes.Contains(tn)) Then
                    nodes.Add(tn)
                    tn.PopulateOnDemand = (CInt(dr("childnodecount")) > 0)
                End If
            Next
            'End If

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
        Response.Redirect("../FA/TN_Ledger_Master.aspx")
    End Sub
    Public Sub LedgerChange(ByVal sender As Object, ByVal e As EventArgs) Handles hid_LedgerChange.ValueChanged

    End Sub
 
    Protected Sub btnSelect_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSelect.Click
        Try
            Response.Redirect("../FA/TN_Ledger_Master.aspx?id=" & hid_LedgerID.Value)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
End Class
