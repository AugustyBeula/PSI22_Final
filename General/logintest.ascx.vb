Imports System.Globalization
Imports System.Data
Imports System.Data.OleDb
Imports System.Xml
Partial Class logintest
    Inherits System.Web.UI.UserControl
    Dim dbac As New DBAccess.DBAccess
    '  Dim strsql As String
    Dim bactive As Boolean = True
    Dim lcount As Int16

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Session.RemoveAll()
        Session("offset") = hidoffset.Value
    End Sub
    Protected Sub btnlogin_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles btnlogin.Click
        Dim ds As DataSet = New DataSet()
        Dim strparam As String
        Dim ed As CMSClsEncryptDecrypt = New CMSClsEncryptDecrypt()
        Dim strpassword As String = ed.GetEncryptedString(txtPassword.Text)
        strparam = "loginid" & "$" & DBAccess.DBAccess.EnumDbtype.DbTypeVarChar & "$" & txtLogin.Text & "~"
        strparam &= "loginpass" & "$" & DBAccess.DBAccess.EnumDbtype.DbTypeVarChar & "$" & txtPassword.Text & "~"
        strparam &= "logactive" & "$" & DBAccess.DBAccess.EnumDbtype.DbTypeBoolean & "$" & bactive
        Try
            ds = dbac.fn_sp_DataSet("SP_00025_s_Login", strparam)
            If (ds.Tables(0).Rows.Count >= 1) Then
                Session("companynm") = "GKTEX"
                Session("loginname") = txtLogin.Text
                Session("empid") = ds.Tables(0).Rows(0)("ExecutiveID")
                Session("empname") = ds.Tables(0).Rows(0)("Name")
                Session("branchid") = ds.Tables(0).Rows(0)("BranchID")
                Session("Logintm") = Now.ToShortTimeString
                Response.Redirect("../Masters/welcome.aspx")
            Else
                Me.Page.RegisterStartupScript("test", "<script language='JavaScript'>Loginclear();</script>")
            End If
        Catch ex As Exception

        End Try

    End Sub

    Protected Sub btnreset_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles btnreset.Click
        'Session("Resetver") = 1
        Me.Page.RegisterStartupScript("test", "<script language='JavaScript'>Loginclear();</script>")
    End Sub
End Class
