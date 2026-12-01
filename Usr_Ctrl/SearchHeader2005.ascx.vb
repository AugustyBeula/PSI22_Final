
Partial Class Usr_Ctrl_SearchHeader2005
    Inherits System.Web.UI.UserControl

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        banner.Src = ConfigurationManager.AppSettings("BannerImgURL")

        If Session("TGCheck") = "1" Then
            hidListDark.Value = Session("TGCheck")
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript>fnListPage();</script>")
        ElseIf Session("TGCheckF") = "2" Then
            hidListDark.Value = Session("TGCheckF")
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript>fnListPage();</script>")
        End If
    End Sub
End Class
