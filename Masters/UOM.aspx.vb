Imports System.Data
Imports System.Data.OleDb
Partial Class Masters_UOM
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim ds As New DataSet
    Dim modRights As New ModuleRights
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        sb_ModuleDet()
        sb_FocusTxt("txtUOM")
        Try
            If (Not Page.IsPostBack) Then
                If (Not Request.QueryString("id") Is Nothing) Then
                    hid_id.Value = Request.QueryString("id").ToString()
                Else
                    hid_id.Value = 0
                End If

                Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
                If (Session("UOMflag") <> Nothing And hid_id.Value <> "0") Then
                    hidmode.Value = Session("UOMflag")
                Else
                    hidmode.Value = "0"
                End If
                Me.RegisterStartupScript("close1", "<script language='javascript'>fnload(1);</script>")
                txtPrecision.Text = 0
                txtBUom1.Text = 0
                txtBUom2.Text = 0

            End If
            ds = New DataSet()
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

            Dim strparam As String = ""
            ArSQL.Add("sp_00061_s_UOM")
            ArParam.Add(strparam)
            ArTblNm.Add("baseuom")
            If (hid_id.Value <> "0") Then
                strparam = dbac.fn_concat("UOMId", "2", hid_id.Value, 0)
                ArSQL.Add("sp_00063_S_UOMDetails")
                ArParam.Add(strparam)
                ArTblNm.Add("uomdet")
            End If

            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            If Not ds Is Nothing Then
                dbac.sb_SelectInAssign_SI(comboBasicUOM, "Name", "BasicUOMID", ds.Tables("baseuom"))        'IDEATEC  - 4-APR-2008
                'dbac.sb_SelectInList(comboBasicUOM, 11)
            End If
            If Not ds Is Nothing Then
                sb_Rights()
                If (hid_id.Value <> "0") Then
                    If ds.Tables("uomdet").Rows.Count > 0 Then
                        If Not IsDBNull(ds.Tables("uomdet").Rows(0)("Name")) Then
                            txtUOM.Text = ds.Tables("uomdet").Rows(0)("Name").ToString()
                            lblRadioUm1.Text = "1 " & ds.Tables("uomdet").Rows(0)("Name").ToString()
                            lblRadioUom2.Text = ds.Tables("uomdet").Rows(0)("Name").ToString()
                        End If

                        If Not IsDBNull(ds.Tables("uomdet").Rows(0)("BasicUOMID")) Then
                            comboBasicUOM.SelectedIndex = ds.Tables("uomdet").Rows(0)("BasicUOMID").ToString()
                            lblRadiobuom1.Text = comboBasicUOM.SelectedItem.Text
                            lblRadioBUm2.Text = "1 " & comboBasicUOM.SelectedItem.Text
                        End If

                        If Not IsDBNull(ds.Tables("uomdet").Rows(0)("Scale")) Then
                            txtPrecision.Text = ds.Tables("uomdet").Rows(0)("Scale").ToString()
                        End If

                        If Not IsDBNull(ds.Tables("uomdet").Rows(0)("Ratio")) Then
                            txtBUom1.Text = ds.Tables("uomdet").Rows(0)("Ratio").ToString()
                        End If

                        If Not IsDBNull(ds.Tables("uomdet").Rows(0)("BasicRatio")) Then
                            txtBUom2.Text = ds.Tables("uomdet").Rows(0)("BasicRatio").ToString()
                        End If
                    End If
                End If
            End If
        Catch ex As Exception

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
        dbac.ModuleId = ModuleRights.ModuleEnumtype.UOM
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub
    Sub sb_FocusTxt(ByVal StrctrlNm As String)
        Try
            Dim txt_Ctrl As TextBox = CType(Me.txtUOM, TextBox)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(txt_Ctrl)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
End Class
