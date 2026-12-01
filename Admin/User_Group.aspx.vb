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
Partial Class Admin_User_Group
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
      
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            If (Session("isSupervisor") = False) Then
                Response.Redirect("../General/GN_Rights.aspx")
            End If
            If (Not Request.QueryString("id") Is Nothing) Then
                hid_ID.Value = Request.QueryString("id").ToString()
            Else
                hid_ID.Value = 0
            End If
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If (Session("UserGroupflag") <> Nothing And hid_ID.Value <> "0") Then
                hidmode.Value = Session("UserGroupflag")
            Else
                hidmode.Value = "0"
            End If
            Me.ClientScript.RegisterStartupScript(Me.GetType, "close1", "<script language='javascript'>fnload(1);</script>")
            dbac = New DBAccess.DBAccess()
            Dim ds As DataSet = New DataSet()
            ' Dim bolact As Boolean

            Dim strparam As String
            strparam = dbac.fn_concat("UserGroupID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_ID.Value, 0)
            If hid_ID.Value <> "0" Then
                ds = dbac.fn_sp_DataSet("SP_00291_s_UserGroups", strparam)
                If Not ds Is Nothing Then

                    If Not IsDBNull(ds.Tables(0).Rows(0)("Name")) Then
                        txtName.Text = ds.Tables(0).Rows(0)("Name").ToString()
                    End If
                End If
            End If
            ScriptManager1.SetFocus(txtName)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
End Class
