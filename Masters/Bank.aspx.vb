Imports System.Data
Partial Class Masters_Bank
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim ds As New DataSet
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            sb_ModuleDet()

            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            If (Not Request.QueryString("id") Is Nothing) Then
                hid_id.Value = Request.QueryString("id").ToString()
            Else
                hid_id.Value = 0
            End If

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If (Session("Bankflag") <> Nothing And hid_id.Value <> "0") Then
                hidmode.Value = Session("Bankflag")
            Else
                hidmode.Value = "0"
            End If
            Me.RegisterStartupScript("close1", "<script language='javascript'>fnload(30);</script>")
            sb_FocusTxt("txtName")
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()

            Dim strparam As String = ""

            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

            ArSQL.Add("SP_000171_s_Country")
            ArTblNm.Add("BankCountry")
            arParam.Add(strparam)
            ArSQL.Add("SP_000172_s_Customer")
            ArTblNm.Add("BankCustomer")
            arParam.Add(strparam)

            If (hid_id.Value <> "0") Then
                strparam = dbac.fn_concat("BankID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_id.Value, 0)
                ArSQL.Add("SP_00176_s_MBank")
                ArTblNm.Add("Bank")
                ArParam.Add(strparam)
            End If

            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            If (Not ds Is Nothing) Then
                sb_Rights()
                dbac.sb_SelectInAssign_SI(cboCountryid, "Name", "CountryID", ds.Tables("BankCountry"))      'IDEATEC  - 4-APR-2008
                dbac.sb_SelectInAssign_SI(cboCustomerid, "Name", "CustomerID", ds.Tables("BankCustomer"))   'IDEATEC  - 4-APR-2008
            End If

            If Not ds Is Nothing Then
                If hidmode.Value <> "0" And hid_id.Value <> "0" Then
                    chkActive.Visible = True
                    Dim bolActive As Boolean

                    If ds.Tables("Bank").Rows.Count > 0 Then
                        If Not IsDBNull(ds.Tables("Bank").Rows(0)("Name")) Then
                            txtName.Text = ds.Tables("Bank").Rows(0)("Name").ToString()
                        End If

                        If Not IsDBNull(ds.Tables("Bank").Rows(0)("Address1")) Then
                            txtAddress1.Text = ds.Tables("Bank").Rows(0)("Address1").ToString()
                        End If

                        If Not IsDBNull(ds.Tables("Bank").Rows(0)("Address2")) Then
                            txtAddress2.Text = ds.Tables("Bank").Rows(0)("Address2").ToString()
                        End If

                        If Not IsDBNull(ds.Tables("Bank").Rows(0)("Address3")) Then
                            txtAddress3.Text = ds.Tables("Bank").Rows(0)("Address3").ToString()
                        End If

                        If Not IsDBNull(ds.Tables("Bank").Rows(0)("City")) Then
                            txtcity.Text = ds.Tables("Bank").Rows(0)("City")
                        End If

                        If Not IsDBNull(ds.Tables("Bank").Rows(0)("Pin")) Then
                            txtPincode.Text = ds.Tables("Bank").Rows(0)("Pin").ToString()
                        End If

                        If Not IsDBNull(ds.Tables("Bank").Rows(0)("Countryid")) Then
                            cboCountryid.SelectedValue = ds.Tables("Bank").Rows(0)("Countryid")
                        End If

                        If Not IsDBNull(ds.Tables("Bank").Rows(0)("Customerid")) Then
                            cboCustomerid.SelectedValue = ds.Tables("Bank").Rows(0)("Customerid")
                        End If

                        If Not IsDBNull(ds.Tables("Bank").Rows(0)("IsActive")) Then
                            bolActive = ds.Tables("Bank").Rows(0)("IsActive")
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
        dbac.ModuleId = ModuleRights.ModuleEnumtype.BANK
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
