Imports System.Data
Imports System.Runtime.InteropServices.ComTypes
Partial Class Masters_ChatKeywords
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
            sb_FocusDDL("usrctrlFormReport")
            'Session("sessionquery") = " zM.Chatkeywords <>''"
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If (Session("ChatKeywordflag") <> Nothing And hid_id.Value <> "0") Then
                hidmode.Value = Session("ChatKeywordflag")
            Else
                hidmode.Value = "0"
            End If
            Me.ClientScript.RegisterStartupScript(Me.GetType, "Load3", "<script language='javascript'>fnload(1);</script>")
            ' sb_FocusTxt("txtName")
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()

            Dim strparam As String = ""
            Session("sessionquery") = "ZM.Chatkeywords is not null"
            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

            If (hid_id.Value <> "0") Then
                strparam = dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_id.Value, 0)
                ArSQL.Add("SP_S_ChatKeywords")
                ArTblNm.Add("ChatKeyword")
                ArParam.Add(strparam)
            End If

            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            If Not ds Is Nothing Then
                sb_Rights()
                If hidmode.Value <> "0" And hid_id.Value <> "0" Then

                    Dim bolActive As Boolean

                    If ds.Tables("ChatKeyword").Rows.Count > 0 Then
                        If Not IsDBNull(ds.Tables("ChatKeyword").Rows(0)("ChatKeywords")) Then
                            txtkeywords.Text = ds.Tables("ChatKeyword").Rows(0)("ChatKeywords").ToString()
                        End If

                        If Not IsDBNull(ds.Tables("ChatKeyword").Rows(0)("ModuleID")) Then
                            usrctrlFormReport.UsrCtrlValue = ds.Tables("ChatKeyword").Rows(0)("ModuleID")
                            hidFormReportID.Value = ds.Tables("ChatKeyword").Rows(0)("ModuleID")
                            usrctrlFormReport.UsrCtrlText = ds.Tables("ChatKeyword").Rows(0)("Name")
                            hidFormReport.Value = ds.Tables("ChatKeyword").Rows(0)("Name")
                            usrctrlFormReport.UsrCtrl_AcceptChanges()
                        End If


                    End If
                End If
            End If

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_FocusDDL(ByVal StrctrlNm As String)
        Try
            Dim usrSL As Usr_Ctrl_SearchListVer2 = CType(Me.usrctrlFormReport, Usr_Ctrl_SearchListVer2)
            Dim pn As TextBox = CType(usrSL.FindControl("txtsearch"), TextBox)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(pn)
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
        dbac.ModuleId = ModuleRights.ModuleEnumtype.ChatKeyWords
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub

    'Sub sb_FocusTxt(ByVal StrctrlNm As String)
    '    Try
    '        Dim txt_Ctrl As UsrCtrl_SearchListVer2 = CType(Me.usrctrlFormReport.UsrCtrlText, TextBox)
    '        Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
    '        scr.SetFocus(txt_Ctrl)
    '    Catch ex As Exception
    '        CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
    '    End Try
    'End Sub
End Class
