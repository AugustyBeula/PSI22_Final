Imports System.Data
Partial Class UserGroupRights
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String = ""
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            If (Session("isSupervisor") = False) Then
                Response.Redirect("../General/GN_Rights.aspx")
            End If
            If (Not Page.IsPostBack) Then
                fn_LoadDropDown()
                btn_Add.Attributes.Add("OnClick", "return fnvalidate();")
                btn_delete.Attributes.Add("OnClick", "return fnvalidate(1);")
            End If
            ScriptManager1.SetFocus(ddusers)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
            lblErrormsg.text = ex.Message
        End Try
    End Sub
    Protected Sub fn_LoadDropDown()
        Try
            Dim ds As DataSet = New System.Data.DataSet()
            Dim ArSql As New ArrayList
            Dim ArParam As New ArrayList
            Dim ArTBL As New ArrayList

            ArSql.Add("SP_00331_S_UserGroupModule")
            ArParam.Add(strparam)
            ArTBL.Add("userGroup")
            ArSql.Add("SP_00337_S_UserGroupModule")
            ArParam.Add(strparam)
            ArTBL.Add("Modules")

            ds = dbac.fn_sp_DataSetTblNm(ArSql, ArParam, ArTBL)
            If Not ds Is Nothing Then
                dbac.sb_SelectInAssign_SI(ddusers, "usergroupname", "usergroupid", ds.Tables("userGroup"))
                dbac.sb_SelectInAssign_SI(cboModules, "ModuleGroup", "Priority", ds.Tables("Modules"))
                DbGrid.DataSource = ds.Tables("userGroup1")
                DbGrid.DataBind()
                txtmode.Text = "I"
                sb_gridReset(ds.Tables("userGroup1"))
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
            lblErrormsg.text = ex.Message
        End Try
    End Sub

    Protected Sub ddusers_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidgridfill.ValueChanged
        Try
            sb_GridDisplay()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
            lblErrormsg.text = ex.Message
        End Try
    End Sub

    Sub sb_gridReset(ByVal dt As DataTable)
        Try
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
                chkreport.Checked = False
                chkQtyOR.Checked = False
                chkRateOR.Checked = False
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
                            chkQtyOR.Visible = True
                        Else
                            chkQtyOR.Visible = False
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
            lblErrormsg.text = ex.Message
        End Try
    End Sub
    Sub sb_GridDisplay()

        Dim dbac As DBAccess.DBAccess = New DBAccess.DBAccess()


        Try

            If (ddusers.SelectedItem.Value <> "-1") Then
                Dim alstrSQL As ArrayList = New ArrayList
                Dim ds As DataSet = New System.Data.DataSet()
                Dim strparam As String = ""
                strparam = dbac.fn_concat("GroupId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddusers.SelectedItem.Value, 1)
                If cboModules.SelectedValue = -1 Then
                    strparam &= dbac.fn_concat("Priority", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)
                Else
                    strparam &= dbac.fn_concat("Priority", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboModules.SelectedItem.Value, 0)
                End If
                ds = dbac.fn_sp_DataSet("SP_00332_S_UserRights", strparam)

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
            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
            lblErrormsg.text = ex.Message
        End Try

    End Sub

    Protected Sub btn_clear_Click(ByVal sender As Object, ByVal e As System.EventArgs)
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
            'ddusers.SelectedValue = "-1"
            fn_LoadDropDown()
            lblerrmsg.Text = ""
            lblErrormsg.Text = ""
            ScriptManager1.SetFocus(ddusers)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
            lblErrormsg.text = ex.Message
        End Try
    End Sub

    Protected Sub btn_Add_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            If (ddusers.SelectedItem.Value <> "-1") Then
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

                Dim alstrSQL As ArrayList = New ArrayList
                Dim alstrData As ArrayList = New ArrayList
                Dim strdata As String = ""
                ' If (txtmode.Text = "I") Then
                For Each GridItem In DbGrid.Items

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


                    strdata = dbac.fn_concat("GroupId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddusers.SelectedItem.Value, 1)
                    strdata &= dbac.fn_concat("ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                    strdata &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, lblid.Text, 1)
                    If (chkadd.Checked = True) Then
                        strdata &= dbac.fn_concat("Cnew", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 1)
                    Else
                        strdata &= dbac.fn_concat("Cnew", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                    End If
                    If (chkupd.Checked = True) Then
                        strdata &= dbac.fn_concat("Cupdate", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 1)
                    Else
                        strdata &= dbac.fn_concat("Cupdate", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                    End If
                    If (chkdel.Checked = True) Then
                        strdata &= dbac.fn_concat("CDelete", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 1)
                    Else
                        strdata &= dbac.fn_concat("CDelete", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                    End If
                    If (chkview.Checked = True) Then
                        strdata &= dbac.fn_concat("CView", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 1)
                    Else
                        strdata &= dbac.fn_concat("CView", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                    End If
                    If (chkreport.Checked = True) Then
                        strdata &= dbac.fn_concat("CReport", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 1)
                    Else
                        strdata &= dbac.fn_concat("CReport", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                    End If
                    If (chkQtyOR.Checked = True) Then
                        strdata &= dbac.fn_concat("CQtyOR", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 1)
                    Else
                        strdata &= dbac.fn_concat("CQtyOR", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                    End If
                    If (chkRateOR.Checked = True) Then
                        strdata &= dbac.fn_concat("CRateOR", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 1)
                    Else
                        strdata &= dbac.fn_concat("CRateOR", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                    End If
                    If (chkDateOR.Checked = True) Then
                        strdata &= dbac.fn_concat("CDateOR", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 1)
                    Else
                        strdata &= dbac.fn_concat("CDateOR", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                    End If

                    If (chkApproval.Checked = True) Then
                        strdata &= dbac.fn_concat("CApproval", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 1)
                    Else
                        strdata &= dbac.fn_concat("CApproval", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                    End If

                    If (chkFormProperty.Checked = True) Then
                        strdata &= dbac.fn_concat("FormProperty", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 1)
                    Else
                        strdata &= dbac.fn_concat("FormProperty", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                    End If

                    strdata &= dbac.fn_concat("PrivilegeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(lblrightsid.Text), 0)

                    If (lblrightsid.Text = "0" And chkadd.Checked = False And chkupd.Checked = False And chkdel.Checked = False And chkview.Checked = False And chkreport.Checked = False And chkQtyOR.Checked = False And chkRateOR.Checked = False And chkDateOR.Checked = False And chkApproval.Checked = False And chkFormProperty.Checked = False) Then
                        Continue For
                    End If
                    alstrSQL.Add("SP_00333_IUD_UserRights")
                    alstrData.Add(strdata)
                Next
                Dim intStatus As Int16 = dbac.fn_sp_Execute(alstrSQL, alstrData)
                If (intStatus = 1) Then
                    btn_clear_Click(sender, e)
                    lblerrmsg.Text = "Data Updated Successfully"
                    lblErrormsg.Text = "Data Updated Successfully"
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

    Protected Sub btn_delete_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim intStatus As Int16 = dbac.fn_sp_Execute("SP_00334_D_UserRights", dbac.fn_concat("GroupId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddusers.SelectedItem.Value, 0))
            If (intStatus = 1) Then
                btn_clear_Click(sender, e)
                lblerrmsg.Text = "Data Deleted Successfully"
                lblErrormsg.Text = "Data Deleted Successfully"
            Else
                lblerrmsg.Text = "Error During Deletion"
                lblErrormsg.Text = "Error During Deletion"
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
            lblErrormsg.text = ex.Message
        End Try
    End Sub
End Class
