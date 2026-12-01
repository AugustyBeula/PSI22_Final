
Partial Class General_logout
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            lblcomp.Text = HttpContext.Current.Session("companynm")
            Session.Clear()
            Session.Abandon()


        Catch ex As Exception

        End Try
    End Sub
End Class
