Imports System.Data
Partial Class Admin_User_Rights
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

            If (Not Page.IsPostBack) Then
                'fn_LoadDropDown()
                btn_Add.Attributes.Add("OnClick", "return fnvalidate();")
                btn_delete.Attributes.Add("OnClick", "return fnvalidate(1);")
                'tr1.Style.Add("display", "none")
                tr2.Style.Add("display", "none")
            End If
            sb_FocusDDL("usrctrlExecutive")
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
            lblErrormsg.Text = ex.Message

        End Try
    End Sub
    'Protected Sub fn_LoadDropDown()
    'Try
    '    Dim ds As DataSet = New System.Data.DataSet()
    '    ds = dbac.fn_sp_DataSet("SP_00341_S_ExecutivesModule", "")
    '    If Not ds Is Nothing Then
    '        dbac.sb_SelectInAssign_SI(cboAvailableUsers, "Executivename", "ExecutiveID", ds.Tables(0))
    '        dbac.sb_SelectInAssign_SI(cboModules, "ModuleGroup", "Priority", ds.Tables(2))
    '        DbGrid.DataSource = ds.Tables(1)
    '        DbGrid.DataBind()
    '        txtmode.Text = "I"
    '        sb_gridReset(ds.Tables(1))
    '    End If
    'Catch ex As Exception
    '    lblerrmsg.Text = ex.Message
    '    lblErrormsg.Text = ex.Message
    'End Try
    'End Sub

    Sub sb_gridReset(ByVal dt As DataTable)
        Try
            Dim GridItem As DataGridItem
            Dim intIndex As Int16 = 0

            Dim chkadd As CheckBox
            Dim chkupd As CheckBox
            Dim chkdel As CheckBox
            Dim chkview As CheckBox
            Dim chkreport As CheckBox
            Dim chkqtyOR As CheckBox
            Dim chkRateOR As CheckBox
            Dim chkDateOR As CheckBox
            Dim chkApproval As CheckBox
            Dim chkFormProperty As CheckBox


            For Each GridItem In DbGrid.Items
                chkadd = GridItem.FindControl("chkadd")
                chkupd = GridItem.FindControl("chkupd")
                chkdel = GridItem.FindControl("chkdel")
                chkview = GridItem.FindControl("chkview")
                chkreport = GridItem.FindControl("chkreport")
                chkqtyOR = GridItem.FindControl("chkQtyOR")
                chkRateOR = GridItem.FindControl("chkRateOR")
                chkDateOR = GridItem.FindControl("chkDateOR")
                chkApproval = GridItem.FindControl("chkApproval")
                chkFormProperty = GridItem.FindControl("chkFormProperty")

                chkadd.Checked = False
                chkupd.Checked = False
                chkview.Checked = False
                chkreport.Checked = False
                chkqtyOR.Checked = False
                chkRateOR.Checked = False
                chkDateOR.Checked = False
                chkApproval.Checked = False
                chkFormProperty.Checked = False

                Dim lblid As Label = GridItem.FindControl("moduleid")
                For intIndex = 0 To dt.Rows.Count - 1
                    If (lblid.Text = dt.Rows(intIndex)("moduleid")) Then

                        If (dt.Rows(intIndex)("new") = 1) Then
                            chkadd.Visible = True
                        Else
                            chkadd.Visible = False
                        End If
                        If (dt.Rows(intIndex)("mupdate") = 1) Then
                            chkupd.Visible = True
                        Else
                            chkupd.Visible = False
                        End If
                        If (dt.Rows(intIndex)("mdelete") = 1) Then
                            chkdel.Visible = True
                        Else
                            chkdel.Visible = False
                        End If

                        If (dt.Rows(intIndex)("mview") = 1) Then
                            chkview.Visible = True
                        Else
                            chkview.Visible = False
                        End If

                        If (dt.Rows(intIndex)("mreport") = 1) Then
                            chkreport.Visible = True
                        Else
                            chkreport.Visible = False
                        End If
                        If (dt.Rows(intIndex)("mQtyOR") = 1) Then
                            chkqtyOR.Visible = True
                        Else
                            chkqtyOR.Visible = False
                        End If
                        If (dt.Rows(intIndex)("mRateOR") = 1) Then
                            chkRateOR.Visible = True
                        Else
                            chkRateOR.Visible = False
                        End If
                        If (dt.Rows(intIndex)("mDateOR") = 1) Then
                            chkDateOR.Visible = True
                        Else
                            chkDateOR.Visible = False
                        End If
                        If (dt.Rows(intIndex)("mApproval") = 1) Then
                            chkApproval.Visible = True
                        Else
                            chkApproval.Visible = False
                        End If
                        If (dt.Rows(intIndex)("mFormProperty") = 1) Then
                            chkFormProperty.Visible = True
                        Else
                            chkFormProperty.Visible = False
                        End If
                    End If
                Next
            Next
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
            lblErrormsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub userctrlExecutive_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidgridfill.ValueChanged
        Try

            If hid_memberid.Value <> "0" Then
                usrctrlExecutive.UsrCtrlText = hidmember.Value
                usrctrlExecutive.UsrCtrlValue = hid_memberid.Value
                usrctrlExecutive.UsrCtrl_AcceptChanges()
            End If

            If hid_moduleid.Value <> "0" Then
                usrctrlModule.UsrCtrlText = hidmodule.Value
                usrctrlModule.UsrCtrlValue = hid_moduleid.Value
                usrctrlModule.UsrCtrl_AcceptChanges()
            End If

            sb_GridDisplay()

            'tr1.Style.Add("display", "table-cell")
            tr2.Style.Add("display", "table-cell")

            Dim strparam As String = ""
            Dim ds As New DataSet

            If usrctrlExecutive.UsrCtrlValue <> "" Then
                strparam = dbac.fn_concat("Priority", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, usrctrlExecutive.UsrCtrlValue, 0)
            End If
            ds = dbac.fn_sp_DataSet("USP_50015_S_selectedgroup", strparam)

            If Not ds Is Nothing Then
                If ds.Tables.Count > 0 Then
                    If ds.Tables(0).Rows.Count > 0 Then
                        If Not IsDBNull(ds.Tables(0).Rows(0)("UserGroup")) Then
                            Dim msg As String = ""
                            msg = "Member of this groups :"
                            msg = msg.ToString()
                            lblGroupMsg2.Text = ds.Tables(0).Rows(0)("UserGroup")
                            lblGroupMsg1.Style.Add("display", "table-cell")
                        Else
                            lblGroupMsg2.Text = ""
                            lblGroupMsg1.Text = ""
                            'tr1.Style.Add("display", "none")
                            tr2.Style.Add("display", "none")
                            lblGroupMsg1.Style.Add("display", "none")
                        End If
                    Else
                        lblGroupMsg2.Text = ""
                        lblGroupMsg1.Text = ""
                        'tr1.Style.Add("display", "none")
                        tr2.Style.Add("display", "none")
                        lblGroupMsg1.Style.Add("display", "none")
                    End If
                Else
                    lblGroupMsg2.Text = ""
                    lblGroupMsg1.Text = ""
                    'tr1.Style.Add("display", "none")
                    tr2.Style.Add("display", "none")
                    lblGroupMsg1.Style.Add("display", "none")
                End If
            Else
                lblGroupMsg2.Text = ""
                lblGroupMsg1.Text = ""
                'tr1.Style.Add("display", "none")
                tr2.Style.Add("display", "none")
                lblGroupMsg1.Style.Add("display", "none")
            End If

            'End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
            lblErrormsg.Text = ex.Message
        End Try
    End Sub
    Sub sb_GridDisplay()

        Dim dbac As DBAccess.DBAccess = New DBAccess.DBAccess()

        Try
            If (usrctrlExecutive.UsrCtrlValue <> "" And usrctrlModule.UsrCtrlValue <> "") Then
                Dim strparam As String = ""
                Dim alstrSQL As ArrayList = New ArrayList
                Dim ds As DataSet = New System.Data.DataSet()
                strparam = dbac.fn_concat("ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, usrctrlExecutive.UsrCtrlValue, 1)
                If usrctrlModule.UsrCtrlValue = "-1" Then
                    strparam &= dbac.fn_concat("Priority", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)
                Else
                    strparam &= dbac.fn_concat("Priority", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, usrctrlModule.UsrCtrlValue, 0)
                End If
                ds = dbac.fn_sp_DataSet("SP_00342_S_ExecutiveRights", strparam)
                lblerrmsg.Text = ""
                lblErrormsg.Text = ""
                Dim bolflag As Boolean = False

                If Not ds Is Nothing Then

                    DbGrid.DataSource = ds.Tables(1).DefaultView
                    DbGrid.DataBind()

                    sb_gridReset(ds.Tables(1))

                    Dim GridItem As DataGridItem
                    Dim intIndex As Int16 = 0

                    Dim chkadd As CheckBox
                    Dim chkupd As CheckBox
                    Dim chkdel As CheckBox
                    Dim chkview As CheckBox
                    Dim chkreport As CheckBox
                    Dim chkQtyOR As CheckBox
                    Dim chkRateOR As CheckBox
                    Dim chkDateOR As CheckBox
                    Dim chkApproval As CheckBox
                    Dim chkFormProperty As CheckBox

                    If (ds.Tables(0).Rows.Count = 0) Then
                        txtmode.Text = "I"
                    Else
                        txtmode.Text = "M"
                    End If


                    For Each GridItem In DbGrid.Items
                        chkadd = GridItem.FindControl("chkadd")
                        chkupd = GridItem.FindControl("chkupd")
                        chkdel = GridItem.FindControl("chkdel")
                        chkview = GridItem.FindControl("chkview")
                        chkreport = GridItem.FindControl("chkreport")
                        chkQtyOR = GridItem.FindControl("chkQtyOR")
                        chkRateOR = GridItem.FindControl("chkRateOR")
                        chkDateOR = GridItem.FindControl("chkDateOR")
                        chkApproval = GridItem.FindControl("chkApproval")
                        chkFormProperty = GridItem.FindControl("chkFormProperty")

                        Dim lblid As Label = GridItem.FindControl("moduleid")
                        Dim lblrightsid As Label = GridItem.FindControl("PrivilegeID")
                        For intIndex = 0 To ds.Tables(0).Rows.Count - 1

                            If (lblid.Text = ds.Tables(0).Rows(intIndex)("moduleid")) Then
                                lblrightsid.Text = ds.Tables(0).Rows(intIndex)("PrivilegeID")
                                If (ds.Tables(0).Rows(intIndex)("new") = 1) Then
                                    chkadd.Checked = True
                                Else
                                    chkadd.Checked = False
                                End If
                                If (ds.Tables(0).Rows(intIndex)("urupdate") = 1) Then
                                    chkupd.Checked = True
                                Else
                                    chkupd.Checked = False
                                End If
                                If (ds.Tables(0).Rows(intIndex)("urDelete") = 1) Then
                                    chkdel.Checked = True
                                Else
                                    chkdel.Checked = False
                                End If

                                If (ds.Tables(0).Rows(intIndex)("urView") = 1) Then
                                    chkview.Checked = True
                                Else
                                    chkview.Checked = False
                                End If

                                If (ds.Tables(0).Rows(intIndex)("urReports") = 1) Then
                                    chkreport.Checked = True
                                Else
                                    chkreport.Checked = False
                                End If
                                If (ds.Tables(0).Rows(intIndex)("urQtyOR") = 1) Then
                                    chkQtyOR.Checked = True
                                Else
                                    chkQtyOR.Checked = False
                                End If
                                If (ds.Tables(0).Rows(intIndex)("urRateOR") = 1) Then
                                    chkRateOR.Checked = True
                                Else
                                    chkRateOR.Checked = False
                                End If
                                If (ds.Tables(0).Rows(intIndex)("urDateOR") = 1) Then
                                    chkDateOR.Checked = True
                                Else
                                    chkDateOR.Checked = False
                                End If

                                If (ds.Tables(0).Rows(intIndex)("urApproval") = 1) Then
                                    chkApproval.Checked = True
                                Else
                                    chkApproval.Checked = False
                                End If

                                If (ds.Tables(0).Rows(intIndex)("urFormProperty") = 1) Then
                                    chkFormProperty.Checked = True
                                Else
                                    chkFormProperty.Checked = False
                                End If

                            End If
                        Next
                    Next

                End If
                btn_Add.Enabled = True
                btn_delete.Enabled = True
            Else
                DbGrid.DataSource = Nothing
                DbGrid.DataBind()
                'usrctrlExecutive.UsrCtrlText = hidmember.Value
                'usrctrlExecutive.UsrCtrl_AcceptChanges()
                'usrctrlModule.UsrCtrlText = hidmodule.Value
                'usrctrlModule.UsrCtrl_AcceptChanges()
                btn_Add.Enabled = True
                btn_delete.Enabled = True
                lblerrmsg.Text = ""
                lblErrormsg.Text = ""
            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
            lblErrormsg.Text = ex.Message
        End Try
    End Sub
    Sub sb_FocusDDL(ByVal StrctrlNm As String)
        Try
            Dim usrSL As Usr_Ctrl_SearchListVer2 = CType(Me.usrctrlExecutive, Usr_Ctrl_SearchListVer2)
            Dim pn As TextBox = CType(usrSL.FindControl("txtsearch"), TextBox)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(pn)
        Catch ex As Exception
        End Try
    End Sub
    Protected Sub btn_clear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_clear.Click
        Try
            Dim GridItem As DataGridItem
            Dim chkadd As CheckBox
            Dim chkupd As CheckBox
            Dim chkdel As CheckBox
            Dim chkview As CheckBox
            Dim chkreport As CheckBox
            Dim chkQtyOR As CheckBox
            Dim chkRateOR As CheckBox
            Dim chkDateOR As CheckBox
            Dim chkApproval As CheckBox
            Dim chkFormProperty As CheckBox

            For Each GridItem In DbGrid.Items
                chkadd = GridItem.FindControl("chkadd")
                chkupd = GridItem.FindControl("chkupd")
                chkdel = GridItem.FindControl("chkdel")
                chkview = GridItem.FindControl("chkview")
                chkreport = GridItem.FindControl("chkreport")
                chkQtyOR = GridItem.FindControl("chkQtyOR")
                chkRateOR = GridItem.FindControl("chkRateOR")
                chkDateOR = GridItem.FindControl("chkDateOR")
                chkApproval = GridItem.FindControl("chkApproval")
                chkFormProperty = GridItem.FindControl("chkFormProperty")

                chkadd.Checked = False
                chkupd.Checked = False
                chkview.Checked = False
                chkdel.Checked = False
                chkreport.Checked = False
                chkQtyOR.Checked = False
                chkRateOR.Checked = False
                chkDateOR.Checked = False
                chkApproval.Checked = False
                chkFormProperty.Checked = False

            Next
            'cboModules.SelectedValue = "-1"
            'cboAvailableUsers.SelectedValue = "-1"
            'usrctrlExecutive.UsrCtrlValue = ""
            'usrctrlExecutive.UsrCtrlText = ""
            'usrctrlModule.UsrCtrlValue = ""
            'usrctrlModule.UsrCtrlText = ""
            hid_memberid.Value = ""
            hid_moduleid.Value = ""
            hidmember.Value = ""
            hidmodule.Value = ""
            usrctrlExecutive.UsrCtrlValue = ""
            usrctrlExecutive.UsrCtrlText = ""
            usrctrlExecutive.UsrCtrl_AcceptChanges()

            usrctrlModule.UsrCtrlValue = ""
            usrctrlModule.UsrCtrlText = ""
            usrctrlModule.UsrCtrl_AcceptChanges()
            lblerrmsg.Text = ""
            lblErrormsg.Text = ""
            'usrctrlExecutive.UsrCtrlEnabled = True
            'usrctrlModule.UsrCtrlEnabled = True
            btn_Add.Enabled = True
            btn_delete.Enabled = True
            'DbGrid.Enabled = True
            'updmodule.Update()
            'updmember.Update()
            sb_GridDisplay()
            sb_FocusDDL("usrctrlExecutive")
            'fn_LoadDropDown()
            DbGrid.DataSourceID = Nothing
            DbGrid.DataBind()

            lblGroupMsg2.Text = ""
            'lblGroupMsg1.Text = ""
            'lblGroupMsg1.Style.Add("display", "table-cell")
            'tr1.Style.Add("display", "none")
            tr2.Style.Add("display", "none")

            'DbGrid.Visible = False
            'ScriptManager1.SetFocus(usrctrlExecutive)

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
            lblErrormsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub btn_Add_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_Add.Click
        Try
            usrctrlExecutive.UsrCtrlValue = hid_memberid.Value
            usrctrlExecutive.UsrCtrlText = hidmember.Value
            usrctrlExecutive.UsrCtrl_AcceptChanges()

            usrctrlModule.UsrCtrlValue = hid_moduleid.Value
            usrctrlModule.UsrCtrlText = hidmodule.Value
            usrctrlModule.UsrCtrl_AcceptChanges()

            If (usrctrlExecutive.UsrCtrlValue <> "") Then
                Dim GridItem As DataGridItem
                Dim chkadd As CheckBox
                Dim chkupd As CheckBox
                Dim chkdel As CheckBox
                Dim chkview As CheckBox
                Dim chkreport As CheckBox
                Dim chkQtyOR As CheckBox
                Dim chkRateOR As CheckBox
                Dim chkDateOR As CheckBox
                Dim chkApproval As CheckBox
                Dim chkFormProperty As CheckBox

                Dim bolchkadd As Boolean = False
                Dim bolchkupd As Boolean = False
                Dim bolchkdel As Boolean = False
                Dim bolchkview As Boolean = False
                Dim bolchkreport As Boolean = False
                Dim bolchkQtyOR As Boolean = False
                Dim bolchkRateOR As Boolean = False
                Dim bolchkDateOR As Boolean = False
                Dim bolchkApproval As Boolean = False
                Dim bolchkFormProperty As Boolean = False

                Dim alstrSQL As ArrayList = New ArrayList
                Dim alstrData As ArrayList = New ArrayList
                Dim strdata As String = ""
                ' If (txtmode.Text = "I") Then
                For Each GridItem In DbGrid.Items
                    bolchkadd = False
                    bolchkupd = False
                    bolchkdel = False
                    bolchkview = False
                    bolchkreport = False
                    bolchkQtyOR = False
                    bolchkRateOR = False
                    bolchkDateOR = False
                    bolchkApproval = False
                    bolchkFormProperty = False

                    Dim lblid As Label = GridItem.FindControl("moduleid")
                    Dim lblrightsid As Label = GridItem.FindControl("PrivilegeID")
                    chkadd = GridItem.FindControl("chkadd")
                    chkupd = GridItem.FindControl("chkupd")
                    chkdel = GridItem.FindControl("chkdel")
                    chkview = GridItem.FindControl("chkview")
                    chkreport = GridItem.FindControl("chkreport")
                    chkQtyOR = GridItem.FindControl("chkQtyOR")
                    chkRateOR = GridItem.FindControl("chkRateOR")
                    chkDateOR = GridItem.FindControl("chkDateOR")
                    chkApproval = GridItem.FindControl("chkApproval")
                    chkFormProperty = GridItem.FindControl("chkFormProperty")

                    strdata = dbac.fn_concat("GroupID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                    strdata &= dbac.fn_concat("ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, usrctrlExecutive.UsrCtrlValue, 1)
                    strdata &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, lblid.Text, 1)
                    If (chkadd.Checked = True) Then
                        bolchkadd = True
                        strdata &= dbac.fn_concat("Cnew", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 1)
                    Else
                        strdata &= dbac.fn_concat("Cnew", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                    End If
                    If (chkupd.Checked = True) Then
                        bolchkupd = True
                        strdata &= dbac.fn_concat("Cupdate", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 1)
                    Else
                        strdata &= dbac.fn_concat("Cupdate", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                    End If
                    If (chkdel.Checked = True) Then
                        bolchkdel = True
                        strdata &= dbac.fn_concat("CDelete", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 1)
                    Else
                        strdata &= dbac.fn_concat("CDelete", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                    End If
                    If (chkview.Checked = True) Then
                        bolchkview = True
                        strdata &= dbac.fn_concat("CView", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 1)
                    Else
                        strdata &= dbac.fn_concat("CView", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                    End If
                    If (chkreport.Checked = True) Then
                        bolchkreport = True
                        strdata &= dbac.fn_concat("CReport", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 1)
                    Else
                        strdata &= dbac.fn_concat("CReport", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                    End If
                    If (chkQtyOR.Checked = True) Then
                        bolchkQtyOR = True
                        strdata &= dbac.fn_concat("CQtyOR", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 1)
                    Else
                        strdata &= dbac.fn_concat("CQtyOR", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                    End If
                    If (chkRateOR.Checked = True) Then
                        bolchkRateOR = True
                        strdata &= dbac.fn_concat("CRateOR", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 1)
                    Else
                        strdata &= dbac.fn_concat("CRateOR", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                    End If
                    If (chkDateOR.Checked = True) Then
                        bolchkDateOR = True
                        strdata &= dbac.fn_concat("CDateOR", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 1)
                    Else
                        strdata &= dbac.fn_concat("CDateOR", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                    End If

                    If (chkApproval.Checked = True) Then
                        bolchkApproval = True
                        strdata &= dbac.fn_concat("CApproval", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 1)
                    Else
                        strdata &= dbac.fn_concat("CApproval", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                    End If

                    If (chkFormProperty.Checked = True) Then
                        bolchkFormProperty = True
                        strdata &= dbac.fn_concat("FormProperty", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 1)
                    Else
                        strdata &= dbac.fn_concat("FormProperty", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                    End If

                    strdata &= dbac.fn_concat("PrivilegeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, lblrightsid.Text, 0)
                    'lblrightsid.Text = "0" And 
                    'If (chkadd.Checked = False And chkupd.Checked = False And chkdel.Checked = False And chkview.Checked = False And chkreport.Checked = False And chkQtyOR.Checked = False And chkRateOR.Checked = False And chkDateOR.Checked = False) Then
                    '    strdata = dbac.fn_concat("PrivilegeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, lblrightsid.Text, 0)
                    '    alstrSQL.Add("SP_00344_D_ExecutivesRightsTemp")
                    '    alstrData.Add(strdata)
                    'Else
                    '    alstrSQL.Add("SP_00343_IUD_ExecutivesRights")
                    '    alstrData.Add(strdata)
                    '    'Continue For
                    'End If


                    If (bolchkadd = False And bolchkupd = False And bolchkdel = False And bolchkview = False And bolchkreport = False And bolchkQtyOR = False And bolchkRateOR = False And bolchkDateOR = False And bolchkApproval = False And bolchkFormProperty = False) Then
                        strdata = dbac.fn_concat("PrivilegeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, lblrightsid.Text, 0)
                        alstrSQL.Add("SP_00344_D_ExecutivesRightsTemp")
                        alstrData.Add(strdata)
                    Else
                        alstrSQL.Add("SP_00343_IUD_ExecutivesRights")
                        alstrData.Add(strdata)
                        'Continue For
                    End If



                Next
                Dim intStatus As Int16 = dbac.fn_sp_Execute(alstrSQL, alstrData)
                If (intStatus = 1) Then
                    'BtnClear(sender, e)
                    lblerrmsg.Text = "Data Updated Successfully"
                    lblErrormsg.Text = "Data Updated Successfully"
                    'usrctrlExecutive.UsrCtrlEnabled = False
                    'usrctrlModule.UsrCtrlEnabled = False
                    btn_Add.Enabled = False
                    btn_delete.Enabled = False
                    'DbGrid.Enabled = False
                Else
                    If (txtmode.Text = "I") Then
                        lblerrmsg.Text = "Error During Insertion"
                        lblErrormsg.Text = "Error During Insertion"
                    Else
                        lblerrmsg.Text = "Error During Updation"
                        lblErrormsg.Text = "Error During Updation"
                    End If
                End If
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
            lblErrormsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub btn_delete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_delete.Click
        Try
            usrctrlExecutive.UsrCtrlValue = hid_memberid.Value
            usrctrlExecutive.UsrCtrlText = hidmember.Value
            usrctrlExecutive.UsrCtrl_AcceptChanges()

            usrctrlModule.UsrCtrlValue = hid_moduleid.Value
            usrctrlModule.UsrCtrlText = hidmodule.Value
            usrctrlModule.UsrCtrl_AcceptChanges()

            Dim intStatus As Int16 = dbac.fn_sp_Execute("SP_00344_D_ExecutivesRights", dbac.fn_concat("ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, usrctrlExecutive.UsrCtrlValue, 0))
            If (intStatus = 1) Then
                'BtnClear(sender, e)
                lblerrmsg.Text = "Data Deleted Successfully"
                lblErrormsg.Text = "Data Deleted Successfully"
                'usrctrlExecutive.UsrCtrlEnabled = False
                'usrctrlModule.UsrCtrlEnabled = False
                btn_Add.Enabled = False
                btn_delete.Enabled = False
                'DbGrid.Enabled = False
            Else
                lblerrmsg.Text = "Error During Deletion"
                lblErrormsg.Text = "Error During Deletion"
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
            lblErrormsg.Text = ex.Message
        End Try
    End Sub
End Class
