Imports System
Imports System.Data
Imports System.Configuration
Imports System.Collections
Imports System.Web
Imports System.Web.Security
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.Web.UI.WebControls.WebParts
Imports System.Web.UI.HtmlControls
Partial Class GN_Session
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'Put user code to initialize the page here
      


        lblcomp.Text = HttpContext.Current.Session("companynm")



    End Sub
End Class
