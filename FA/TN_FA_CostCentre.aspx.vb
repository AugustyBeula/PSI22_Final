Imports System.Data
Partial Class FA_TN_FA_CostCentre
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim dsLocations As New DataSet
    Dim ds As New DataSet
    Dim dsRights As New DataSet
    Dim modRights As New ModuleRights
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            sb_ModuleDet()
            If (Not Request.QueryString("id") Is Nothing) Then
                hid_id.Value = Request.QueryString("id")
            Else
                hid_id.Value = 0
            End If

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)

            If Request.QueryString("id") <> 0 Then
                hidmode.Value = "1"
            Else
                hidmode.Value = "0"
            End If

            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()

            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
            dsRights = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            Dim strparam As String = ""

            If (hid_id.Value <> "0") Then

                Dim ArsSQL As ArrayList = New ArrayList()
                Dim ArsParam As ArrayList = New ArrayList()
                Dim ArsTblNm As ArrayList = New ArrayList()

                strparam = dbac.fn_concat("FA_CostCentreID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("id"), 0)
                ArsSQL.Add("Usp_11005_S_CostCentreChildLevel")
                ArsParam.Add(strparam)
                ArsTblNm.Add("CostCentre")

                ds = dbac.fn_sp_DataSetTblNm(ArsSQL, ArsParam, ArsTblNm)
                If ds.Tables("CostCentre").Rows.Count > 0 Then
                    If Not IsDBNull(ds.Tables("CostCentre").Rows(0)("Name")) Then
                        txtName.Text = ds.Tables("CostCentre").Rows(0)("Name")
                    End If

                    If Not IsDBNull(ds.Tables("CostCentre").Rows(0)("ParentLocation")) Then
                        usrctrlGroupName.UsrCtrlText = ds.Tables("CostCentre").Rows(0)("ParentLocation")
                        usrctrlGroupName.UsrCtrl_AcceptChanges()
                    End If

                    If Not IsDBNull(ds.Tables("CostCentre").Rows(0)("ParentID")) Then
                        usrctrlGroupName.UsrCtrlValue = ds.Tables("CostCentre").Rows(0)("ParentID")
                        usrctrlGroupName.UsrCtrl_AcceptChanges()
                    End If

                    If Not IsDBNull(ds.Tables("CostCentre").Rows(0)("IsGroup")) Then
                        Dim bolISGroup As Boolean = ds.Tables("CostCentre").Rows(0)("IsGroup")
                        If bolISGroup = True Then
                            chkGroup.Checked = True
                        Else
                            chkGroup.Checked = False
                        End If
                    End If

                    txtName.Focus()
                End If
            End If

            If Not IsPostBack Then
                txtName.Focus()
            End If

            If Not dsRights Is Nothing Then
                sb_Rights()
            End If

            Me.RegisterStartupScript("Load", "<script language='javascript'>fnload(1);</script>")

            Dim btndelete As HtmlInputButton = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
            btndelete.Disabled = True

            Dim btnReport As HtmlInputButton = CType(AMDVC.FindControl("btnReport"), HtmlInputButton)
            btnReport.Style.Add("Display", "none")

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try

    End Sub

    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.CostCentre 
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub

    Sub sb_Rights()
        Try

            If (dsRights.Tables("ModulesUserRights").Rows.Count > 0) Then
                dbac.ModuleName = dsRights.Tables("ModulesUserRights").Rows(0)("Name")
                Me.Title = dsRights.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If

            If (Session("isSupervisor") = False) Then
                If (dsRights.Tables("ModulesUserRights1").Rows.Count = 0 And dsRights.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                End If
            End If

            Dim HidRights As HiddenField = CType(AMDVC.FindControl("hid_Rights"), HiddenField)
            HidRights.Value = dbac.fn_Get2DTString(dsRights.Tables("ModulesUserRights"), dsRights.Tables("ModulesUserRights1"), dsRights.Tables("ModulesUserRights2"), Session("isSupervisor"))

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

End Class
