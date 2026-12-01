
Partial Class General_GN_DarkTheme
    Inherits System.Web.UI.Page


    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Session("TGCheckF") = "2" Then
            cboDark.Items.FindByText("Night").Selected = True
        End If

    End Sub

    Protected Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Session("TGCheck") = Nothing
        Session("TGCheckF") = Nothing

        If cboDark.SelectedValue = "1" Then
            hidListDark.Value = "1"
            Session("TGCheck") = hidListDark.Value
        Else
            hidListDark.Value = "2"
            Session("TGCheckF") = hidListDark.Value
        End If

        Response.Redirect("welcome.aspx")
    End Sub

End Class
