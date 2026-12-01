
Partial Class Sales_TN_OnlineSaleOrders
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        If (Request.QueryString("pathflag") = "1") Then
            Dim intIsOnlineBranch As Integer = HttpContext.Current.Session("IsOnlineSales")

            If intIsOnlineBranch = 1 Then
                Session("sessionquery") = " tmS.branchid= 0"
            Else
                Session("sessionQuery") = " tmS.branchid=" & Session("branchid") & " and tmS.year=" & Session("FinYear")
            End If
        End If
        If (Request.QueryString("pathflag") = "1") Then
            Response.Redirect("../Search/Search2005.aspx?tgnm=sr_OnlineSaleOrder")
        Else
            Session("sessionQuery") = " tmS.branchid=" & Session("branchid") & " and tmS.year=" & Session("FinYear")
            Response.Redirect("../Search/Search2005.aspx?tgnm=sr_invoiceV1")
        End If

    End Sub
End Class
