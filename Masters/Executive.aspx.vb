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

Partial Public Class Masters_Executive
    Inherits System.Web.UI.Page
    Dim dbac As DBAccess.DBAccess = New DBAccess.DBAccess()
    Dim ds As DataSet
    Dim modRights As New ModuleRights

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        sb_ModuleDet()
        Me.ClientScript.RegisterStartupScript(Me.GetType, "startdate1", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecMaster_ContentPlaceHolder1_txtjn',ifFormat:'dd-M-y',button:'btnDate',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "disdate2", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecMaster_ContentPlaceHolder1_txtDiscnt',ifFormat:'dd-M-y',button:'btndis',singleClick:false});</SCRIPT>")
        hidCurrentDt.Value = dbac.fn_LocalDt(Session("offset"))

        If (Not Request.QueryString("id") Is Nothing) Then
            hid_id.Value = Request.QueryString("id")
        Else
            hid_id.Value = 0
        End If
        Me.ClientScript.RegisterStartupScript(Me.GetType, "close1", "<script language='javascript'>fnload(1);</script>")

        If (Not Request.QueryString("popup") Is Nothing) Then
            hidpopup.Value = Request.QueryString("popup").ToString()
            Session("executiveflag") = 1
        Else
            hidpopup.Value = ""
        End If

        Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
        If (Session("executiveflag") <> Nothing And hid_id.Value <> "0") Then
            hidmode.Value = Session("executiveflag")
            Session("executiveflag") = Nothing
        Else
            hidmode.Value = "0"
        End If

        'If (Not Request.QueryString("id") Is Nothing) Then
        '    hidpopup.Value = Request.QueryString("id").ToString()
        'Else
        '    hidpopup.Value = ""
        'End If
        If hidpopup.Value = "0" Then
            cboBranch.Enabled = False
            cboBranch.SelectedValue = Session("BranchID")
        End If

        If Not Page.IsPostBack Then
            'sb_FocusTxt("txtName")
            Try


                If (Not Request.QueryString("name") Is Nothing) Then
                    txtName.Text = Request.QueryString("name")
                End If

                txtPassword.Attributes.Add("onchange", "fnEncrypt();")
                Dim txtemail As TextBox
                Dim txtadd1 As TextBox
                Dim txtadd2 As TextBox
                Dim txtcity As TextBox
                Dim txtpincode As TextBox
                Dim txtphone2 As TextBox
                Dim txtfax As TextBox
                Dim txtmobile As TextBox
                Dim txtphone1 As TextBox
                Dim strparam As String = ""
                Dim ArSQL As ArrayList = New ArrayList()
                Dim ArParam As ArrayList = New ArrayList()
                Dim ArTblNm As ArrayList = New ArrayList()

                modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

                ArSQL.Add("SP_00121_s_BranchDept")
                ArParam.Add(strparam)
                ArTblNm.Add("Branchdept")

                If (hid_id.Value <> "0") Then
                    strparam = dbac.fn_concat("ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_id.Value, 0)
                    ArSQL.Add("SP_00122_s_Executives")
                    ArParam.Add(strparam)
                    ArTblNm.Add("Executives")
                End If
                ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

                If Not ds Is Nothing Then
                    sb_Rights()
                    dbac.sb_SelectInAssign_SI(cboDept, "Name", "DepartmentID", ds.Tables("Branchdept"))     'IDEATEC  - 4-APR-2008
                    'dbac.sb_SelectInList(cboDept, 0)
                    dbac.sb_SelectInAssign_SI(cboBranch, "Name", "BranchID", ds.Tables("Branchdept1"))      'IDEATEC  - 4-APR-2008
                    'dbac.sb_SelectInList(cboBranch, 0)
                    cboBranch.SelectedValue = Session("branchid")
                    hid_Branchid.Value = Session("branchid")
                End If

                If (hid_id.Value <> "0") Then
                    If Not ds Is Nothing Then
                        If (ds.Tables("Executives").Rows.Count > 0) Then
                            divlogin.Style.Add("display", "none")
                            If Not IsDBNull(ds.Tables("Executives").Rows(0)("Name")) Then
                                txtName.Text = ds.Tables("Executives").Rows(0)("Name")
                            End If
                            If Not IsDBNull(ds.Tables("Executives").Rows(0)("LoginName")) Then
                                txtLoginName.Text = ds.Tables("Executives").Rows(0)("LoginName")
                            End If
                            If Not IsDBNull(ds.Tables("Executives").Rows(0)("LoginPassword")) Then
                                txtPassword.Text = ds.Tables("Executives").Rows(0)("LoginPassword")
                            End If

                            If Not IsDBNull(ds.Tables("Executives").Rows(0)("Address1")) Then
                                txtadd1 = CType(ctrlcommunicationdetails.FindControl("txtAddress1"), TextBox)
                                txtadd1.Text = ds.Tables("Executives").Rows(0)("Address1")
                            End If

                            If Not IsDBNull(ds.Tables("Executives").Rows(0)("Address1")) Then
                                txtadd1 = CType(ctrlcommunicationdetails.FindControl("txtAddress1"), TextBox)
                                txtadd1.Text = ds.Tables("Executives").Rows(0)("Address1")
                            End If
                            If Not IsDBNull(ds.Tables("Executives").Rows(0)("Address2")) Then
                                txtadd2 = CType(ctrlcommunicationdetails.FindControl("txtAddress2"), TextBox)
                                txtadd2.Text = ds.Tables("Executives").Rows(0)("Address2")
                            End If
                            If Not IsDBNull(ds.Tables("Executives").Rows(0)("City")) Then
                                txtcity = CType(ctrlcommunicationdetails.FindControl("txtCity"), TextBox)
                                txtcity.Text = ds.Tables("Executives").Rows(0)("City")
                            End If
                            If Not IsDBNull(ds.Tables("Executives").Rows(0)("Pincode")) Then
                                txtpincode = CType(ctrlcommunicationdetails.FindControl("txtPincode"), TextBox)
                                txtpincode.Text = ds.Tables("Executives").Rows(0)("Pincode")
                            End If
                            If Not IsDBNull(ds.Tables("Executives").Rows(0)("Phone1")) Then
                                txtphone1 = CType(ctrlcommunicationdetails.FindControl("txtPhone1"), TextBox)
                                txtphone1.Text = ds.Tables("Executives").Rows(0)("Phone1")
                            End If
                            If Not IsDBNull(ds.Tables("Executives").Rows(0)("Phone2")) Then
                                txtphone2 = CType(ctrlcommunicationdetails.FindControl("txtPhone2"), TextBox)
                                txtphone2.Text = ds.Tables("Executives").Rows(0)("Phone2")
                            End If
                            If Not IsDBNull(ds.Tables("Executives").Rows(0)("Fax")) Then
                                txtfax = CType(ctrlcommunicationdetails.FindControl("txtFax"), TextBox)
                                txtfax.Text = ds.Tables("Executives").Rows(0)("Fax")
                            End If
                            If Not IsDBNull(ds.Tables("Executives").Rows(0)("Mobile")) Then
                                txtmobile = CType(ctrlcommunicationdetails.FindControl("txtMobile"), TextBox)
                                txtmobile.Text = ds.Tables("Executives").Rows(0)("Mobile")
                            End If
                            If Not IsDBNull(ds.Tables("Executives").Rows(0)("Email")) Then
                                txtemail = CType(ctrlcommunicationdetails.FindControl("txtEmail"), TextBox)
                                txtemail.Text = ds.Tables("Executives").Rows(0)("Email")
                            End If
                            If Not IsDBNull(ds.Tables("Executives").Rows(0)("DepartmentID")) Then

                                cboDept.SelectedValue = ds.Tables("Executives").Rows(0)("DepartmentID")
                            End If
                            If Not IsDBNull(ds.Tables("Executives").Rows(0)("BranchID")) Then
                                cboBranch.SelectedValue = ds.Tables("Executives").Rows(0)("BranchID")
                            End If
                            If Not IsDBNull(ds.Tables("Executives").Rows(0)("DOJ")) Then
                                txtjn.Text = ds.Tables("Executives").Rows(0)("DOJ")
                            End If
                            If Not IsDBNull(ds.Tables("Executives").Rows(0)("DOD")) Then
                                txtDiscnt.Text = ds.Tables("Executives").Rows(0)("DOD")
                            End If
                            If txtDiscnt.Text <> "" Then
                                chkActive.Enabled = False
                            End If

                            Dim bolActive As Boolean = ds.Tables("Executives").Rows(0)("IsActive")
                            If bolActive = True Then
                                chkActive.Visible = True
                                chkActive.Checked = True
                            Else
                                chkActive.Visible = True
                                chkActive.Checked = False
                            End If
                        End If
                    End If
                End If
                If Session("isSupervisor") = True Then
                    cboBranch.Enabled = True
                Else
                    cboBranch.Enabled = False
                End If

            Catch ex As Exception
                CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
            End Try
        End If
    End Sub
  
   
    Protected Sub txtPassword_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidpwd.ValueChanged
        Dim ed As CMSClsEncryptDecrypt = New CMSClsEncryptDecrypt()
        hidpwd.Value = ed.GetEncryptedString(txtPassword.Text)
    End Sub

    Protected Sub txtConfirmPassword_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim ed As CMSClsEncryptDecrypt = New CMSClsEncryptDecrypt()
        hidpwd.Value = ed.GetEncryptedString(txtPassword.Text)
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
        dbac.ModuleId = ModuleRights.ModuleEnumtype.EXECUTIVE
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
