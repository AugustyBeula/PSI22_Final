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
Partial Class General_GN_QuotationStatusReg
    Inherits System.Web.UI.Page
    Public Shared intind As Int16
    Dim dbac As New DBAccess.DBAccess
    Dim dt As DataTable
    Dim ds As New DataSet

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim QuotationID As String = Request.QueryString("QuotationID")
        Dim Flag As String = Request.QueryString("Flag")
        Dim hidFlag As String = Flag
        Try
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "OpenWindow", "window.open('../General/GN_QuotationStatusReg.aspx?QuotationID='" + QuotationID + "Flag=" + Flag + ",'_blank','width=600,height=300,left=100,top=100,resizable=yes');", True)
        Catch ex As Exception

        End Try
        If (hidFlag = 1) Then
            Page.Title = "Sales Order Details"
            SqlDS_PendingPo.SelectParameters("QuotationID").DefaultValue = QuotationID
            SqlDS_PendingPo.SelectParameters("Flag").DefaultValue = Flag
            grdQoStatus.DataBind()
        ElseIf (hidFlag = 2) Then
            Page.Title = "Invoice Details"
            SqlDS_PendingPo.SelectParameters("QuotationID").DefaultValue = QuotationID
            SqlDS_PendingPo.SelectParameters("Flag").DefaultValue = Flag
            grdQoStatus.DataBind()
        End If
    End Sub
End Class
