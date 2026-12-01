Imports System.Globalization
Imports System.Data
Imports System.Data.OleDb
Imports System.Xml
Imports System.Drawing.Color

Partial Class Masters_Ctrl_Header
    Inherits System.Web.UI.UserControl

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        ' Modern app bar only on the redesigned forms; classic PSI2013 header everywhere else
        Dim isRedesign As Boolean = PSIRedesign.IsRedesignPage()
        phModern.Visible = isRedesign
        phClassic.Visible = Not isRedesign

        If (Not Page.IsPostBack) Then
            Dim currentdt As DateTime = DateTime.Now
            Dim strdt As String
            strdt = currentdt.ToString("D", DateTimeFormatInfo.InvariantInfo)
            login.Text = Session("empname")
            lblbranch.Text = Session("branchnm")
            lbldttime.Text = " @ " & Session("logindatetime")
            lblWKgFY.Text = Session("FinYear") & "-" & Session("FinYear") + 1

        End If

        ' Redesigned forms use the app bar's light/dark toggle; the legacy Night Mode
        ' script (DarkTheme.js) would force an inline body background over it.
        If isRedesign Then Exit Sub

        If Session("TGCheck") = "1" Then
            hidListDark.Value = Session("TGCheck")
            lnkDark.InnerText = "Night Mode"
            If Page.MasterPageFile = "/General/MasterPage.master" Then
                Page.ClientScript.RegisterStartupScript(Me.GetType(), "Close", "<script language=javascript>fnLightChangeee();</script>")
            Else
                Page.ClientScript.RegisterStartupScript(Me.GetType(), "Close", "<script language=javascript>fnLightChange();</script>")
            End If

        ElseIf Session("TGCheckF") = "2" Then
            hidListDark.Value = Session("TGCheckF")
            lnkDark.InnerText = "Day Mode"
            If Page.MasterPageFile = "/General/MasterPage.master" Then
                Page.ClientScript.RegisterStartupScript(Me.GetType(), "Close", "<script language=javascript>fnLightChangeee();</script>")
            Else
                Page.ClientScript.RegisterStartupScript(Me.GetType(), "Close", "<script language=javascript>fnLightChange();</script>")
            End If
        End If

        If Session("TGCheck") = "1" Then
            hidListDark.Value = Session("TGCheck")
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript>fnListPage();</script>")
        ElseIf Session("TGCheckF") = "2" Then
            hidListDark.Value = Session("TGCheckF")
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript>fnListPage();</script>")
        End If
      
    End Sub
End Class
