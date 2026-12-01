Imports System.Data
Partial Class Admin_User_Registration
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            txtUserName.Enabled = False

            If (Session("isSupervisor") = False) Then
                If CInt(Request.QueryString("MID")) = 1 Then
                    txtAvailableUsers.UsrCtrlText = Session("empname")
                    txtAvailableUsers.UsrCtrlValue = Session("empid")
                    txtAvailableUsers.UsrCtrlEnabled = False
                    txtAvailableUsers.UsrCtrl_AcceptChanges()
                    txtUserName.Text = Session("loginname")
                    hid_IsSupervisor.Value = CInt(Request.QueryString("MID"))
                Else
                    Response.Redirect("../General/GN_Rights.aspx")
                End If
            Else
                If CInt(Request.QueryString("MID")) = 1 Then
                    txtAvailableUsers.UsrCtrlText = Session("empname")
                    txtAvailableUsers.UsrCtrlValue = Session("empid")
                    txtAvailableUsers.UsrCtrlEnabled = False
                    txtAvailableUsers.UsrCtrl_AcceptChanges()
                    txtUserName.Text = Session("loginname")
                    hid_IsSupervisor.Value = CInt(Request.QueryString("MID"))
                End If
            End If
            Dim btnsearch As HtmlInputButton = CType(AMDVC.FindControl("btnsearch"), HtmlInputButton)
            btnsearch.Visible = False
            Dim btnReport As HtmlInputButton = CType(AMDVC.FindControl("btnReport"), HtmlInputButton)
            btnReport.Visible = False
            Dim btnAdd As HtmlInputButton = CType(AMDVC.FindControl("btnAdd"), HtmlInputButton)
            btnAdd.Value = "Save"
            If (Not Page.IsPostBack) Then
                'fn_LoadDropDown()
            End If
            If CInt(Request.QueryString("MID")) = 1 Then
                lblUsers.Text = "Current User"
            Else
                lblUsers.Text = "Available Users"
            End If

            sb_FocusDDL("txtAvailableUsers")
            'ScriptManager1.SetFocus(cboAvailableUsers)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_FocusDDL(ByVal StrctrlNm As String)
        Try
            Dim usrSL As Usr_Ctrl_SearchListVer2 = CType(Me.txtAvailableUsers, Usr_Ctrl_SearchListVer2)
            Dim pn As TextBox = CType(usrSL.FindControl("txtsearch"), TextBox)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(pn)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub fn_LoadDropDown()
        Try
            Dim ds As DataSet = New System.Data.DataSet()
            ds = dbac.fn_sp_DataSet("SP_00351_S_Executive", "")
            If Not ds Is Nothing Then
                ' dbac.sb_SelectInAssign_SI(cboAvailableUsers, "Executivename", "ExecutiveID", ds.Tables(0))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
End Class
