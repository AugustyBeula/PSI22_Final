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
Partial Class Masters_Complaint
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim ds As DataSet
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            sb_ModuleDet()
            sb_FocusTxt("txtName")
            If Not Request.QueryString("id") Is Nothing Then
                h_txt_id.Value = Request.QueryString("id")
            Else
                h_txt_id.Value = "0"
            End If

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If (Session("complaintsflag") <> Nothing And h_txt_id.Value <> "0") Then
                hidmode.Value = Session("complaintsflag")
                Session("complaintsflag") = Nothing
            Else
                hidmode.Value = "0"
            End If

            Me.ClientScript.RegisterStartupScript(Me.GetType, "close1", "<script language='javascript'>fnload(16);</script>")


            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()


            Dim strparam As String = ""


            'User Rights
            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
            'User Rights


            chkActive.Visible = False


            If h_txt_id.Value <> "0" Then
                strparam = dbac.fn_concat("ComplaintID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, h_txt_id.Value, 0)
                ArParam.Add(strparam)
                ArSQL.Add("SP_00041_S_MASComplaints")
                ArTblNm.Add("Complaints")
            End If

            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)


            If Not ds Is Nothing Then
                'User Rights
                sb_Rights()
                'User Rights
                If h_txt_id.Value <> "0" Then

                    If Not IsDBNull(ds.Tables("Complaints").Rows(0)("Name")) Then
                        txtName.Text = ds.Tables("Complaints").Rows(0)("Name")
                    End If

                    If Not IsDBNull(ds.Tables("Complaints").Rows(0)("Description")) Then
                        txt_description.Text = ds.Tables("Complaints").Rows(0)("Description")
                    End If

                    If Not IsDBNull(ds.Tables("Complaints").Rows(0)("Priority")) Then
                        cboPriorityLevel.SelectedValue = ds.Tables("Complaints").Rows(0)("Priority")
                    End If

                    chkActive.Visible = True
                    chkActive.Checked = ds.Tables("Complaints").Rows(0)("IsActive")

                End If

            End If

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try

    End Sub

    Sub sb_Rights()
        Try
            If (ds.Tables("ModulesUserRights").Rows.Count > 0) Then
                dbac.ModuleName = ds.Tables("ModulesUserRights").Rows(0)("Name")
                Me.Title = ds.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If
            If (Session("isSupervisor") = False) Then
                If (ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                End If
            End If

            Dim HidRights As HiddenField = CType(AMDVC.FindControl("hid_Rights"), HiddenField)
            HidRights.Value = dbac.fn_Get2DTString(ds.Tables("ModulesUserRights"), ds.Tables("ModulesUserRights1"), ds.Tables("ModulesUserRights2"), Session("isSupervisor"))

            'If (HidRights.Value.Trim = "") Then
            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.COMPLAINT
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub

    Sub sb_FocusTxt(ByVal StrctrlNm As String)
        Try
            Dim txt_Ctrl As TextBox = CType(Me.txtName, TextBox)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(txt_Ctrl)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
End Class
