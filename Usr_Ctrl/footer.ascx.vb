Imports System.Data
Partial Class Masters_Ctrl_footer
    Inherits System.Web.UI.UserControl

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        hidStartDt.Value = Session("FinYearStDt")
        hidEndDt.Value = Session("FinYearEndDt")
        lblcomp.Text = HttpContext.Current.Session("companynm")
    End Sub
End Class
