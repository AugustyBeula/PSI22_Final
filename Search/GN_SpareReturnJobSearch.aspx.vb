Imports System.Data
Imports System.Xml
Partial Class Search_GN_SpareReturnJobSearch
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If


        Session("sessionPopUpQuery") = "  tmjobs.jobbranchid =" & Session("branchid")
        Dim jobid As String
        AddHandler GRID.SelectData, AddressOf Me.fnSelectData
    End Sub
    Sub fnSelectData(ByVal jobid As String)
        Try
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >window.opener.fnJobSearch(" & jobid & ");self.close();</script>")
        Catch ex As Exception
            Dim lblerr As Label
            lblerr = CType(GRID.FindControl("lblerrmsg"), Label)
            lblerr.Text = ex.Message

        End Try
    End Sub
End Class
