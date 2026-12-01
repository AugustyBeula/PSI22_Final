Imports System.Data
Partial Class Masters_Service_Status
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim ds As New DataSet

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            sb_ModuleDet()
            sb_FocusTxt("txtName")
            If (Not Request.QueryString("id") Is Nothing) Then
                hid_id.Value = Request.QueryString("id").ToString()
            Else
                hid_id.Value = 0
                chkActive.ControlStyle.CssClass = "hiddenctrl"
            End If

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)

            If (Session("ServiceStatusflag") <> Nothing And hid_id.Value <> "0") Then
                hidmode.Value = Session("ServiceStatusflag")
                Session("ServiceStatusflag") = Nothing
            Else
                hidmode.Value = "0"
            End If
            Me.ClientScript.RegisterStartupScript(Me.GetType, "close1", "<script language='javascript'>fnload(1);</script>")


            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()


            Dim strparam As String = ""

            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
           
 
            If (hid_id.Value <> "0") Then
                strparam = dbac.fn_concat("ServiceStatusId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_id.Value, 0)
                ArSQL.Add("SP_00241_s_ServiceStatus")
                ArTblNm.Add("ServiceStatus")
                ArParam.Add(strparam)
            End If

            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            If Not ds Is Nothing Then
                sb_Rights()

                If hidmode.Value <> "0" And hid_id.Value <> "0" Then
                    chkActive.Visible = True
                    Dim bolActive As Boolean

                    If ds.Tables("ServiceStatus").Rows.Count > 0 Then
                        If Not IsDBNull(ds.Tables("ServiceStatus").Rows(0)("Name")) Then
                            txtName.Text = ds.Tables("ServiceStatus").Rows(0)("Name").ToString()
                        End If

                        If Not IsDBNull(ds.Tables("ServiceStatus").Rows(0)("Description")) Then
                            textarea_Description.Text = ds.Tables("ServiceStatus").Rows(0)("Description").ToString()
                        End If

                        If Not IsDBNull(ds.Tables("ServiceStatus").Rows(0)("Priority")) Then
                            cboPriorityLevel.SelectedValue = ds.Tables("ServiceStatus").Rows(0)("Priority")

                        End If

                        If Not IsDBNull(ds.Tables("ServiceStatus").Rows(0)("IsActive")) Then
                            bolActive = ds.Tables("ServiceStatus").Rows(0)("IsActive")
                            chkActive.Visible = True
                            If bolActive = True Then
                                chkActive.Checked = True
                            Else
                                chkActive.Checked = False
                            End If
                        End If
                    End If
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
        dbac.ModuleId = ModuleRights.ModuleEnumtype.SERVICESTATUS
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
