Imports System.Data
Partial Class Masters_Country
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim ds As DataSet
    Dim modRights As New ModuleRights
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
            End If
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If (Session("Countryflag") <> Nothing And hid_id.Value <> "0") Then
                hidmode.Value = Session("Countryflag")
                Session("Countryflag") = Nothing
            Else
                hidmode.Value = "0"
            End If
            Me.RegisterStartupScript("close1", "<script language='javascript'>fnload(31);</script>")


            ds = New DataSet()
            Dim strparam As String = ""
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

            arSQL.Add("SP_00115_s_Currency")
            arParam.Add(strparam)
            ArTblNm.Add("currency")
            If (hid_id.Value <> "0") Then
                strparam = dbac.fn_concat("CountryID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_id.Value, 0)
                arSQL.Add("SP_00114_s_Country")
                ArParam.Add(strparam)
                ArTblNm.Add("country")
            End If

            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            If (Not ds Is Nothing) Then
                dbac.sb_SelectInAssign_SI(cboCurrencyID, "Name", "CurrencyID", ds.Tables("currency"))       'IDEATEC  - 4-APR-2008
            End If



        
            If Not ds Is Nothing Then
                sb_Rights()
                If (hid_id.Value <> "0") Then
                    If (ds.Tables("country").Rows.Count > 0) Then
                        chkActive.Visible = True
                        Dim bolActive As Boolean

                        If Not IsDBNull(ds.Tables("country").Rows(0)("Name")) Then
                            txtName.Text = ds.Tables("country").Rows(0)("Name").ToString()
                        End If

                        If Not IsDBNull(ds.Tables("country").Rows(0)("Alias")) Then
                            txtAlias.Text = ds.Tables("country").Rows(0)("Alias").ToString()
                        End If

                        If Not IsDBNull(ds.Tables("country").Rows(0)("CurrencyID")) Then
                            cboCurrencyID.SelectedValue = ds.Tables("country").Rows(0)("CurrencyID")
                        End If

                        If Not IsDBNull(ds.Tables("country").Rows(0)("IsActive")) Then
                            bolActive = ds.Tables("country").Rows(0)("IsActive")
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
        dbac.ModuleId = ModuleRights.ModuleEnumtype.COUNTRY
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
