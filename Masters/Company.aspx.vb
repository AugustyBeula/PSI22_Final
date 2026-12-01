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


Partial Public Class Masters_Company
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim ds As New DataSet
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If

        sb_ModuleDet()

        If (Not Request.QueryString("id") Is Nothing) Then
            hid_id.Value = Request.QueryString("id").ToString()
        Else
            hid_id.Value = 0
        End If

        Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
        hidmode.Value = "1"

        'Dim btndel As HtmlInputButton = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
        'btndel.Style.Add("display", "none")
        'Dim btnsearch As HtmlInputButton = CType(AMDVC.FindControl("btnSearch"), HtmlInputButton)
        'btnsearch.Style.Add("display", "none")
        ''btnsearch.Visible = False
        'Dim btnclear As HtmlInputButton = CType(AMDVC.FindControl("btnClear"), HtmlInputButton)
        'btnclear.Style.Add("display", "none")
        ''btnclear.Visible = False
        'Dim btnReport As HtmlInputButton = CType(AMDVC.FindControl("btnReport"), HtmlInputButton)
        'btnReport.Attributes.Add("display", "none")
        ''btnReport.Style.Add("display", "none")
        ''btnReport.Visible = False
        If Not IsPostBack Then

            HidState.Value = Session("BranchStateID")
        End If

        Me.RegisterStartupScript("close1", "<script language='javascript'>fnload(1);fnUsrCtrlDlpy();</script>")

        Dim txtemail As TextBox
        Dim txtadd1 As TextBox
        Dim txtadd2 As TextBox
        Dim txtcity As TextBox
        Dim txtpincode As TextBox
        Dim txtphone2 As TextBox
        Dim txtfax As TextBox
        Dim txtmobile As TextBox
        Dim txtphone1 As TextBox
        Try



            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()

            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))



            '            strSQL.Add("SP_00001_s_Companies$0$0")


            Dim strparam As String
            strparam = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_id.Value, 0)

            ArSQL.Add("SP_00001_s_Company")
            ArParam.Add(strparam)
            ArTblNm.Add("Company")


            strparam = ""
            ArSQL.Add("SP_10943_S_mStates")
            ArParam.Add(strparam)
            ArTblNm.Add("PS")

            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            dbac.sb_SelectInAssign_SI(cboState, "StateName", "stateID", ds.Tables("PS"))     'IDEATEC  - 4-APR-2008
            cboState.SelectedValue = Session("BranchStateID")

            If Not ds Is Nothing Then
                sb_Rights()

                If Not IsDBNull(ds.Tables("Company").Rows(0)("Name")) Then
                    txtName.Text = ds.Tables("Company").Rows(0)("Name")
                End If
                If Not IsDBNull(ds.Tables("Company").Rows(0)("Address1")) Then
                    txtadd1 = CType(ctrlcommunicationdetails.FindControl("txtAddress1"), TextBox)
                    txtadd1.Text = ds.Tables("Company").Rows(0)("Address1")
                End If
                If Not IsDBNull(ds.Tables("Company").Rows(0)("Address2")) Then
                    txtadd2 = CType(ctrlcommunicationdetails.FindControl("txtAddress2"), TextBox)
                    txtadd2.Text = ds.Tables("Company").Rows(0)("Address2")
                End If
                If Not IsDBNull(ds.Tables("Company").Rows(0)("City")) Then
                    txtcity = CType(ctrlcommunicationdetails.FindControl("txtCity"), TextBox)
                    txtcity.Text = ds.Tables("Company").Rows(0)("City")
                End If
                If Not IsDBNull(ds.Tables("Company").Rows(0)("Pincode")) Then
                    txtpincode = CType(ctrlcommunicationdetails.FindControl("txtPincode"), TextBox)
                    txtpincode.Text = ds.Tables("Company").Rows(0)("Pincode")
                End If
                If Not IsDBNull(ds.Tables("Company").Rows(0)("Phone1")) Then
                    txtphone1 = CType(ctrlcommunicationdetails.FindControl("txtPhone1"), TextBox)
                    txtphone1.Text = ds.Tables("Company").Rows(0)("Phone1")
                End If
                If Not IsDBNull(ds.Tables("Company").Rows(0)("Phone2")) Then
                    txtphone2 = CType(ctrlcommunicationdetails.FindControl("txtPhone2"), TextBox)
                    txtphone2.Text = ds.Tables("Company").Rows(0)("Phone2")
                End If
                If Not IsDBNull(ds.Tables("Company").Rows(0)("Fax")) Then
                    txtfax = CType(ctrlcommunicationdetails.FindControl("txtFax"), TextBox)
                    txtfax.Text = ds.Tables("Company").Rows(0)("Fax")
                End If
                If Not IsDBNull(ds.Tables("Company").Rows(0)("Mobile")) Then
                    txtmobile = CType(ctrlcommunicationdetails.FindControl("txtMobile"), TextBox)
                    txtmobile.Text = ds.Tables("Company").Rows(0)("Mobile")
                End If
                If Not IsDBNull(ds.Tables("Company").Rows(0)("Email")) Then
                    txtemail = CType(ctrlcommunicationdetails.FindControl("txtEmail"), TextBox)
                    txtemail.Text = ds.Tables("Company").Rows(0)("Email")
                End If


                If Not IsDBNull(ds.Tables("Company").Rows(0)("TIN")) Then
                    txtTinNO.Text = ds.Tables("Company").Rows(0)("TIN")

                End If
                If Not IsDBNull(ds.Tables("Company").Rows(0)("CST")) Then
                    txtCST.Text = ds.Tables("Company").Rows(0)("CST")

                End If

                If Not IsDBNull(ds.Tables("Company").Rows(0)("ARNNo")) Then
                    txtARNno.Text = ds.Tables("Company").Rows(0)("ARNNo")

                End If

                If Not IsDBNull(ds.Tables("Company").Rows(0)("GSTNo")) Then
                    txtGSTNo.Text = ds.Tables("Company").Rows(0)("GSTNo")

                End If

                If Not IsDBNull(ds.Tables("Company").Rows(0)("stateid")) Then

                    If Val(ds.Tables("Company").Rows(0)("stateid")) = 0 Then
                        HidState.Value = 0
                    Else
                        ' cboState.SelectedItem.Value = ds.Tables("Company").Rows(0)("StateName")
                        cboState.SelectedValue = ds.Tables("Company").Rows(0)("stateid")
                        HidState.Value = Session("BranchStateID")
                    End If
                End If

                If Not IsDBNull(ds.Tables("Company").Rows(0)("ProvisionalID")) Then
                    txtProvisional.Text = ds.Tables("Company").Rows(0)("ProvisionalID")
                End If
                If Not IsDBNull(ds.Tables("Company").Rows(0)("ContactPerson")) Then
                    txtContactPerson.Text = ds.Tables("Company").Rows(0)("ContactPerson")
                End If
                If Not IsDBNull(ds.Tables("Company").Rows(0)("ServiceTaxNo")) Then
                    txtServiceTax.Text = ds.Tables("Company").Rows(0)("ServiceTaxNo")
                End If
                If Not IsDBNull(ds.Tables("Company").Rows(0)("PANNo")) Then
                    txtPanNo.Text = ds.Tables("Company").Rows(0)("PANNo")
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
            Dim strRights As String = HidRights.Value
            'If (HidRights.Value.Trim = "") Then
            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.COMPANY
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub

End Class
