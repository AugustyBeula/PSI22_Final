
Partial Class Reports_RP_MessageBox
    Inherits System.Web.UI.Page

    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        hidMsg.Value = Request.QueryString("strMsg")
        Me.RegisterStartupScript("Load", "<script language='javascript'>fnMessegeBox();</script>")
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >self.close();</script>")
    End Sub
End Class
