Imports System.Data
Partial Class AM_Group_ExeAssign
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim ds As New DataSet
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Try
                If (Session("empid") Is Nothing) Then
                    Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
                End If

                If (Session("isSupervisor") = False) Then
                    Response.Redirect("../General/GN_Rights.aspx")
                End If
                Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
                hidmode.Value = "1"
                Me.ClientScript.RegisterStartupScript(Me.GetType, "close1", "<script language='javascript'>fnload(1);</script>")

                Dim btnsearch As HtmlInputButton = CType(AMDVC.FindControl("btnsearch"), HtmlInputButton)
                btnsearch.Visible = False
                Dim btnupdate As HtmlInputButton = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
                btnupdate.Value = "Save"
                Dim btndel As HtmlInputButton = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
                btndel.Attributes.Add("OnClick", "return fnvalidate();")
                btnNewUser.Attributes.Add("OnClick", "return fnnewuserPopUp();")
                Dim strparam As String = ""
                Dim arSQL As New ArrayList
                Dim arParam As New ArrayList
                arSQL.Add("SP_00301_s_GroupExeAssign")
                arParam.Add(strparam)
                ds = dbac.fn_sp_DataSet(arSQL, arParam)
                If (Not ds Is Nothing) Then
                    dbac.sb_SelectInAssign_SI(cboAvailableGroups, "Name", "UserGroupID", ds.Tables(0))
                    If cboAvailableGroups.Items.Count = 2 Then
                        cboAvailableGroups_SelectedIndexChanged(Nothing, Nothing)
                    End If
                End If
                sb_btndisp()
                btnLeft.Attributes.Add("Onclick", "return fnGroupsSeleted();")
                btnRight.Attributes.Add("Onclick", "return fnGroupsSeleted();")
                Me.ClientScript.RegisterStartupScript(Me.GetType, "test", "<script language='javascript'>RequestHandlerload();</script>")
                ScriptManager1.SetFocus(cboAvailableGroups)
            Catch ex As Exception
                CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
            End Try
        End If
    End Sub
    Sub sb_btndisp()
        Try
            If cboAvailableGroups.SelectedItem.Value = "-1" Then
                lblavl.Visible = False
                lblsel.Visible = False
                lstAvailableUsers.Visible = False
                lstSelectedUsers.Visible = False
                btnRight.Visible = False
                btnLeft.Visible = False
            Else
                lblavl.Visible = True
                lblsel.Visible = True
                lstAvailableUsers.Visible = True
                lstSelectedUsers.Visible = True
                If lstSelectedUsers.Items.Count <= 0 Then
                    btnRight.Visible = False
                Else
                    btnRight.Visible = True
                End If
                If lstAvailableUsers.Items.Count <= 0 Then
                    btnLeft.Visible = False
                Else
                    btnLeft.Visible = True
                End If
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Protected Sub cboAvailableGroups_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboAvailableGroups.SelectedIndexChanged
        Try
            Dim strparam As String = ""
            Dim arSQL As New ArrayList
            Dim arParam As New ArrayList
            strparam = dbac.fn_concat("UserGroupID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboAvailableGroups.SelectedValue, 0)
            arSQL.Add("SP_00302_s_GroupExeAssign")
            arParam.Add(strparam)
            'strparam = dbac.fn_concat("UserGroupID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboAvailableGroups.SelectedValue, 0)
            arSQL.Add("SP_00303_s_selectedgroupusers")
            arParam.Add(strparam)
            ds = dbac.fn_sp_DataSet(arSQL, arParam)
            If (Not ds Is Nothing) Then
                lstAvailableUsers.DataSource = ds.Tables(0)
                lstAvailableUsers.DataTextField = "Name"
                lstAvailableUsers.DataValueField = "ExecutiveID"
                lstAvailableUsers.DataBind()
                lstSelectedUsers.DataSource = ds.Tables(1)
                lstSelectedUsers.DataTextField = "Name"
                lstSelectedUsers.DataValueField = "ExecutiveID"
                lstSelectedUsers.DataBind()
            End If
            sb_btndisp()
            hid_AddId.Value = ""
            hid_deleteID.Value = ""
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub btnLeft_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles btnLeft.Click
        Try
            Dim intRcount As Int16 = lstAvailableUsers.Items.Count - 1
            Dim inti As Int16
            If (lstAvailableUsers.SelectedIndex >= 0) Then
                For inti = intRcount To 0 Step -1
                    If lstAvailableUsers.Items(inti).Selected = True Then
                        Dim intlstIndex As Int16
                        intlstIndex = lstAvailableUsers.SelectedIndex
                        Dim lst As ListItem = New ListItem(lstAvailableUsers.SelectedItem.Text, lstAvailableUsers.SelectedItem.Value)

                        Dim strparam As String = lstAvailableUsers.SelectedItem.Value
                        Dim strsplit() As String
                        strsplit = strparam.Split("~")
                        If strsplit(1) = 0 Then
                            hid_AddId.Value += "," + strsplit(0)
                        End If
                        lstSelectedUsers.Items.Add(lst)
                        lstAvailableUsers.Items.Remove(lst)
                    End If
                Next
            End If
            sb_btndisp()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub btnRight_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles btnRight.Click
        Try
            Dim intRcount As Int16 = lstSelectedUsers.Items.Count - 1
            Dim inti As Int16
            If (lstSelectedUsers.SelectedIndex >= 0) Then
                'Dim strparam As String = lstSelectedUsers.SelectedItem.Value
                'Dim strsplit() As String
                'strsplit = strparam.Split("~")
                'If strsplit(1) <> 0 Then
                '    hid_deleteID.Value += "," + strsplit(0)
                'End If
                For inti = intRcount To 0 Step -1
                    If lstSelectedUsers.Items(inti).Selected = True Then
                        Dim intlstIndex As Int16
                        intlstIndex = lstSelectedUsers.SelectedIndex

                        Dim strparam As String = lstSelectedUsers.SelectedItem.Value
                        Dim strsplit() As String
                        strsplit = strparam.Split("~")
                        If strsplit(1) <> 0 Then
                            'hid_deleteID.Value += "," + strsplit(0)
                            hid_deleteID.Value += "," + strsplit(1)
                        Else
                            hid_deleteID.Value += "," + strsplit(0)
                        End If
                        'hid_AddId.Value = hid_AddId.Value.Replace(hid_deleteID.Value, "")

                        lstSelectedUsers.SelectedItem.Value = strsplit(0) & "~0"
                        Dim lst As ListItem = New ListItem(lstSelectedUsers.SelectedItem.Text, lstSelectedUsers.SelectedItem.Value)
                        lstAvailableUsers.Items.Add(lst)
                        lstSelectedUsers.Items.Remove(lst)
                    End If
                Next
                hid_AddId.Value = hid_AddId.Value.Replace(hid_deleteID.Value, "")
            End If
            sb_btndisp()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub


End Class
