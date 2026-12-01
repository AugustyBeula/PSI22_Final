
Partial Class Usr_Ctrl_ProcessDisplay
    Inherits System.Web.UI.UserControl

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Page.ClientScript.RegisterStartupScript(Me.GetType, "Init", "<script language='javascript'>fninit('" & lblstart.ClientID & "','" & lblend.ClientID & "','" & lbldiff.ClientID & "');</script>")

    End Sub
End Class
