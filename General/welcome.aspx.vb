Partial Class Masters_welcome
    Inherits System.Web.UI.Page
    Dim btnall As New MasterPage
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
    End Sub
End Class
