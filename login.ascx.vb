Imports System.Globalization
Imports System.Data
Imports System.Data.OleDb
Imports System.Xml
Imports System.Net
Partial Class login
    Inherits System.Web.UI.UserControl
    Dim dbac As New DBAccess.DBAccess
    '  Dim strsql As String
    Dim bactive As Boolean = True
    Dim lcount As Int16

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Session.RemoveAll()
        Session("offset") = hidoffset.Value

        Dim strIPA As String = ""
        strIPA = Dns.GetHostName
        Dim strIPHost As IPHostEntry = Dns.GetHostByName(strIPA)
        Dim strList() As IPAddress = strIPHost.AddressList
        If strList(0).ToString <> "" Then
            Session("IPAddress") = strList(0).ToString
        End If

        ScriptManager1.SetFocus(txtLogin)
    End Sub
    Protected Sub btnlogin_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnlogin.Click
        Dim ds As DataSet = New DataSet()
        Dim strparam As String
        Dim ed As CMSClsEncryptDecrypt = New CMSClsEncryptDecrypt()
        Dim strpassword As String = ed.GetEncryptedString(txtPassword.Text)
        strparam = dbac.fn_concat("loginid", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtLogin.Text, 1)
        strparam &= dbac.fn_concat("loginpass", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strpassword, 1)
        strparam &= dbac.fn_concat("logactive", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, bactive, 0)
        Try
            lblerrmsg.Text = ""
            hidStatus.Value = "0"
            ds = dbac.fn_sp_DataSet("SP_00025_s_Login", strparam)
            If (Not ds Is Nothing) Then
                If (ds.Tables(1).Rows.Count >= 1) Then
                    Session("companynm") = ds.Tables(1).Rows(0)("name")
                    Session("companyid") = ds.Tables(1).Rows(0)("companyid")
                    Session("FinYear") = ds.Tables(1).Rows(0)("workingFY")
                End If
                If (ds.Tables(0).Rows.Count >= 1) Then
                    '   Session("companynm") = "Mehala Sales Corporation"
                    '   Session("companyid") ="1"
                    If (ds.Tables(0).Rows(0)("issupervisor") = 0) Then
                        'Session("isSupervisor") = ds.Tables(0).Rows(0)("issupervisor")
                        Session("isSupervisor") = False
                    Else
                        Session("isSupervisor") = True
                    End If

                    Session("loginname") = txtLogin.Text
                    Session("empid") = ds.Tables(0).Rows(0)("ExecutiveID")
                    Session("empname") = ds.Tables(0).Rows(0)("empName")
                    '  Session("FinYear") = 2008
                    Session("branchnm") = ds.Tables(0).Rows(0)("branchname")
                    Dim strLoginDt As String = dbac.fn_LocalDtTime(Session("offset"))
                    Session("logindatetime") = strLoginDt
                    Session("branchid") = ds.Tables(0).Rows(0)("BranchID")
                    Session("BranchStateID") = ds.Tables(0).Rows(0)("BranchStateID")
                    Session("IsOnlineSales") = ds.Tables(0).Rows(0)("IsOnlineSales")
                    hidStatus.Value = "1"
                    sb_SetFinYear()
                    If (ds.Tables(0).Rows(0)("branchid") = "0") Then
                        'Response.Redirect("/WelcomMenu.Aspx")
                        Response.Redirect("~/general/GN_Branch.aspx")
                    Else
                        Response.Redirect("~/WelcomMenu.Aspx")
                        ' Open WelcomMenu in a NEW tab via window.open() so it can be
                        ' closed by script later (e.g. when logging out from a child page).
                        'Dim script As String = "<script type='text/javascript'>" &
                        '    "window.open('WelcomMenu.aspx','_blank');" &
                        '    "window.close();" &
                        '    "</script>"
                        'Page.ClientScript.RegisterStartupScript(Me.GetType(), "openNav", script, False)
                    End If
                    '  Session("Logintm") = Now.ToShortTimeString

                    'If (Session("branchid") = "-1") Then
                    '    Response.Redirect("../general/GN_Branch.aspx")
                    'Else
                    '    Response.Redirect("../general/welcome.aspx")
                    'End If
                Else
                    'lblerrmsg.Text = "Enter Valid Login Details"
                    lblErrormsg.Text = "Enter Valid Login Details"
                End If
            Else
                'lblerrmsg.Text = "Enter Valid Login Details"
                lblErrormsg.Text = "Enter Valid Login Details"

                '                Me.Page.RegisterStartupScript("test", "<script language='JavaScript'>Loginclear();</script>")
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub
    Public Sub sb_SetFinYear()
        Try


            Dim fnYear As New FinYear
            Dim strDt() As String = fnYear.fn_SetFinancialDate().Split("~")
            '  hidStartDt.Value = strDt(0)
            Session("FinYearStDt") = strDt(0)
            '  hidEndDt.Value = strDt(1)
            Session("FinYearEndDt") = strDt(1)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub
    Protected Sub btnreset_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnreset.Click
        'Session("Resetver") = 1
        Me.Page.RegisterStartupScript("test", "<script language='JavaScript'>Loginclear();</script>")
    End Sub
End Class
