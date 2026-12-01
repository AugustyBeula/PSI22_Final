Imports System.Data
Partial Class General_GN_Branch
    Inherits System.Web.UI.Page
    Dim arSQL As New ArrayList
    Dim arStrParam As New ArrayList
    Dim arTabName As New ArrayList
    Dim ds As New DataSet
    Dim strparam As String = ""
    Dim dbac As New DBAccess.DBAccess
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        If (Not Page.IsPostBack) Then
            Try
                strparam = dbac.fn_concat("ID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "0", 0)
                arSQL.Add("SP_00052_S_Branches")
                arStrParam.Add(strparam)
                arTabName.Add("branches")

                strparam = dbac.fn_concat("ID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("empid"), 0)
                arSQL.Add("SP_00053_S_ExeBranch")
                arStrParam.Add(strparam)
                arTabName.Add("Exebranches")

                ds = dbac.fn_sp_DataSetTblNm(arSQL, arStrParam, arTabName)

                If (ds.Tables("Exebranches").Rows(0)("BranchID") <> "0") Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                End If
                If (ds.Tables("Exebranches").Rows(0)("BranchID") = "0") Then
                    dbac.sb_SelectInAssign(cboBranch, "Name", "BranchID", ds.Tables("branches"))
                    dbac.sb_SelectInList(cboBranch, "-1")
                End If
                cboBranch.Focus()
            Catch ex As Exception
                lblerrmsg.Text = ex.Message
            End Try
        End If

    End Sub

    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click
        If (cboBranch.SelectedItem.Value <> "-1") Then
            Session("StateName") = Nothing
            Session("BranchStateID") = Nothing
            Session("branchid") = cboBranch.SelectedItem.Value
            Session("branchnm") = cboBranch.SelectedItem.Text

            strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("branchid"), 0)
            arSQL.Add("SP_00057_S_BrStates")
            arStrParam.Add(strparam)
            arTabName.Add("BStates")

            ds = dbac.fn_sp_DataSetTblNm(arSQL, arStrParam, arTabName)

            Session("StateName") = ds.Tables("BStates").Rows(0)("StateName")
            Session("BranchStateID") = ds.Tables("BStates").Rows(0)("StateID")

            Dim strParameter As String = ""
            strParameter = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("branchid"), 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_10902_S_IsOnlilneBranch", strParameter, "IsOnlineBranch")
            If Not ds.Tables("IsOnlineBranch") Is Nothing Then
                If ds.Tables("IsOnlineBranch").Rows.Count > 0 Then
                    Session("IsOnlineSales") = ds.Tables("IsOnlineBranch").Rows(0)("IsOnlineSales")
                End If
            End If
            'Response.Redirect("../general/welcome.aspx")
            Response.Redirect("../WelcomMenu.Aspx")
        End If

    End Sub
End Class
