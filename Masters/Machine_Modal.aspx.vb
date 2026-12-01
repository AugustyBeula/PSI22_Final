Imports System
Imports System.Data
Partial Class Masters_Machine_Modal
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim ds As DataSet
    Dim modRights As New ModuleRights
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        sb_ModuleDet()
        If Not (IsPostBack) Then
            sb_loaddata()
        End If
    End Sub
    Public Sub sb_loaddata()
        Try
            If (Not Request.QueryString("id") Is Nothing) Then
                hidid.Value = Request.QueryString("id").ToString()
            Else
                hidid.Value = 0
            End If

            sb_FocusTxt("txtName")
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If (Session("MachineModalflag") <> Nothing And hidid.Value <> "0") Then
                hidmode.Value = Session("MachineModalflag")
                Session("MachineModalflag") = Nothing
            Else
                hidmode.Value = "0"
            End If

            Me.RegisterStartupScript("close1", "<script language='javascript'>fnload(23);</script>")


            ds = New DataSet()
            Dim bolact As Boolean



            Dim strparam As String = ""

            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()

            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
            strparam = dbac.fn_concat("MachineGroupID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)
            ArSQL.Add("SP_00032_s_MachineGroup")
            ArParam.Add(strparam)
            ArTblNm.Add("MachineGroup")

            If (hidid.Value <> "0") Then
                strparam = dbac.fn_concat("MachineID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidid.Value, 0)
                ArSQL.Add("SP_00034_s_MachineModal")
                ArParam.Add(strparam)
                ArTblNm.Add("MachineModal")
            End If

            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            If Not ds Is Nothing Then
                sb_Rights()
                dbac.sb_SelectInAssign_SI(cboParent, "Name", "MachineGroupID", ds.Tables("MachineGroup"))       'IDEATEC  - 4-APR-2008
                'dbac.sb_SelectInList(cboParent, -1)
            End If

            If hidid.Value <> "0" Then


                If Not ds Is Nothing Then

                    If (ds.Tables("MachineModal").Rows.Count > 0) Then
                        If Not IsDBNull(ds.Tables("MachineModal").Rows(0)("Name")) Then
                            txtName.Text = ds.Tables("MachineModal").Rows(0)("Name").ToString()
                        End If
                        If Not IsDBNull(ds.Tables("MachineModal").Rows(0)("MachineGroupID")) Then
                            cboParent.SelectedValue = ds.Tables("MachineModal").Rows(0)("MachineGroupID").ToString()
                        End If

                        If Not IsDBNull(ds.Tables("MachineModal").Rows(0)("Description")) Then
                            txtDesc.Text = ds.Tables("MachineModal").Rows(0)("Description").ToString()
                        End If
                        bolact = ds.Tables("MachineModal").Rows(0)("IsActive")
                        If bolact = True Then
                            chkActive.Visible = True
                            chkActive.Checked = True
                        Else
                            chkActive.Visible = True
                            chkActive.Checked = False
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
        dbac.ModuleId = ModuleRights.ModuleEnumtype.MACHINEMODEL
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
