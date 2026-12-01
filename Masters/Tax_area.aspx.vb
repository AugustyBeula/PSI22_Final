Imports System.Data
Partial Class Masters_Tax_area
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim ds As New DataSet

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        ' Me.RegisterStartupScript("Load", "<script language='javascript'>fnload(1);</script>")
        Dim intLoop As Integer

        Try
            sb_FocusTxt("txtName")

            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            sb_ModuleDet()
            'If (Session("isSupervisor") = False) Then
            '    Response.Redirect("../General/GN_Rights.aspx")
            'End If

            If (Not Request.QueryString("id") Is Nothing) Then
                hid_TaxAreaID.Value = Request.QueryString("id").ToString()
            Else
                hid_TaxAreaID.Value = 0
            End If

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If (Session("TaxAreaflag") <> Nothing And hid_TaxAreaID.Value <> "0") Then
                hidmode.Value = Session("TaxAreaflag")
                Session("TaxAreaflag") = Nothing
            Else
                hidmode.Value = "0"
            End If

            Me.RegisterStartupScript("close1", "<script language='javascript'>fnload(27);</script>")


            Dim ArSQL As New ArrayList
            Dim ArParam As New ArrayList
            Dim ArTblNm As New ArrayList

            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

            If hid_TaxAreaID.Value <> "0" Then
                Dim strparam As String = ""
                strparam = dbac.fn_concat("TaxAreaID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_TaxAreaID.Value, 0)
                ArSQL.Add("SP_01363_S_TaxAreaID")
                ArParam.Add(strparam)
                ArTblNm.Add("TaxArea")
            End If
            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            If Not ds Is Nothing Then
                sb_Rights()
                If hid_TaxAreaID.Value <> "0" Then
                    If (ds.Tables("TaxArea").Rows.Count > 0) Then
                        If Not IsDBNull(ds.Tables("TaxArea").Rows(0)("Name")) Then
                            txtName.Text = ds.Tables("TaxArea").Rows(0)("Name").ToString()
                        End If
                    End If
                    If (ds.Tables("TaxArea1").Rows.Count > 0) Then
                        ds.Tables("TaxArea1").Columns.Add("SNO", GetType(String))
                        For intLoop = 0 To ds.Tables("TaxArea1").Rows.Count - 1
                            ds.Tables("TaxArea1").Rows(intLoop)("SNO") = intLoop + 1
                        Next
                        gvwBranches.DataSource = ds.Tables("TaxArea1")
                        gvwBranches.DataBind()
                    End If
                End If
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.TAXAREA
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
End Class