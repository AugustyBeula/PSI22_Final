
Partial Class Usr_Ctrl_FocusColoring
    Inherits System.Web.UI.UserControl
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        hid_ActiveCtrlColorReQ.Value = ConfigurationManager.AppSettings("ActiveCtrlColorReQ")
        If (ConfigurationManager.AppSettings("ActiveCtrlColorReQ") = "1") Then
            Page.ClientScript.RegisterStartupScript(Me.GetType, "fn_SetCtrlColors", "<script language='javascript'>fn_SetCtrlColors();</script>")
        End If

    End Sub
End Class
