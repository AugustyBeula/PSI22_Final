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
Partial Class Masters_Form_Property
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim ds As New Data.DataSet

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            sb_ModuleDet()

            If Page.IsPostBack Then Exit Sub

            If Not Request.QueryString("id") Is Nothing Then
                h_PropIds.Value = Request.QueryString("id")
                h_PropIds2.Value = Request.QueryString("id")
            Else
                h_PropIds2.Value = "0"
            End If

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If (Session("formpropertyflag") <> Nothing And h_PropIds2.Value <> "0") Then
                hidmode.Value = Session("formpropertyflag")
                Session("formpropertyflag") = Nothing
            Else
                hidmode.Value = "0"
            End If
            Me.RegisterStartupScript("close1", "<script language='javascript'>fnload(25);</script>")

            sb_FocusTxt("txtPropertyGroup")
            Dim arrSql As New ArrayList
            Dim arrData As New ArrayList
            Dim arrTblNm As New ArrayList

            Dim strparam As String
            'User Rights
            modRights.sb_RightsProc(arrSql, arrTblNm, arrData, dbac.ModuleId, Session("empid"))
            'User Rights

            strparam = dbac.fn_concat("ID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)

            arrData.Add(strparam)
            arrSql.Add("USP_50096_S_FormPropertyCount")
            arrTblNm.Add("PropertyCount")


            If Session("formpropertyflag") <> "0" And h_PropIds2.Value <> "0" Then
                strparam = dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, h_PropIds.Value, 0)
                arrData.Add(strparam)
                arrSql.Add("USP_50097_S_aFormProperties_Data")
                arrTblNm.Add("PropertyData")
            End If

            ds = dbac.fn_sp_DataSetTblNm(arrSql, arrData, arrTblNm)

            Dim intHighCnt As Integer, intLowCnt As Integer = 1, intCnt As Integer
            Dim var_txtProp As TextBox, var_SelType As DropDownList, strCntRef As String = ctrlstr.Value

            If Not ds Is Nothing Then
                'User Rights
                sb_Rights()
                'User Rights
                Dim AlwDlt As Integer = 0
                If Not ds.Tables("PropertyData") Is Nothing Then
                    For Each Row As DataRow In ds.Tables("PropertyData").Rows
                        If Row("AllowFGDeletion") = 1 Then
                            AlwDlt = 1
                            Exit For
                        End If
                    Next
                End If
                
                If AlwDlt = 1 Then
                    txtPropertyGroup.Enabled = False
                Else
                    txtPropertyGroup.Enabled = True
                End If

                If ds.Tables("PropertyCount").Rows.Count > 0 Then
                    If ds.Tables("PropertyCount").Rows(0)(0) > 40 Then

                        If h_PropIds2.Value <> "0" Then
                            intHighCnt = 50 - ds.Tables("PropertyCount").Rows(0)(0) - ds.Tables("PropertyData").Rows.Count
                            If ds.Tables("PropertyCount").Rows(0)(0) = 50 Then
                                intHighCnt = 10 - ds.Tables("PropertyData").Rows.Count
                            End If
                        Else
                            intHighCnt = 50 - ds.Tables("PropertyCount").Rows(0)(0)
                            If ds.Tables("PropertyCount").Rows(0)(0) = 50 Then
                                intHighCnt = 10
                            End If
                        End If

                        For intCnt = intHighCnt To intLowCnt Step -1
                            var_txtProp = CType(Me.FindControl(strCntRef & "txtProperty" & 11 - intCnt), TextBox)
                            var_SelType = CType(Me.FindControl(strCntRef & "cboType" & 11 - intCnt), DropDownList)
                            var_txtProp.Enabled = False : var_txtProp.BackColor = Drawing.Color.Gray
                            var_SelType.Enabled = False : var_SelType.BackColor = Drawing.Color.Gray
                        Next
                    End If
                End If
            End If

            If h_PropIds2.Value <> "0" Then

                txtPropertyGroup.Text = h_PropIds.Value
                If h_PropIds2.Value = "0" Then
                    Session.Remove("formpropertyflag")
                    Session("formpropertyflag") = "0"
                End If

                If Session("formpropertyflag") <> "0" And h_PropIds2.Value <> "0" Then

                    txtProperty1.Text = "" : cboType1.SelectedValue = 0
                    txtProperty1.Enabled = True : cboType1.Enabled = True
                    h_Data1.Value = ""
                    btn_MaxSave.Disabled = True : btn_ScaleSave.Disabled = True : btn_ValueSave.Disabled = True

                    If Not ds Is Nothing Then
                        For intCnt = 0 To ds.Tables("PropertyData").Rows.Count - 1
                            If Not IsDBNull(ds.Tables("PropertyData").Rows(intCnt)("Name")) Then
                                var_txtProp = CType(Me.FindControl(strCntRef & "txtProperty" & intCnt + 1), TextBox)
                                var_txtProp.Text = ds.Tables("PropertyData").Rows(intCnt)("Name")
                                var_txtProp.BackColor = Drawing.Color.Cyan
                                If ds.Tables("PropertyData").Rows(intCnt)("AllowDeletion") = 1 Then
                                    var_txtProp.Enabled = False
                                End If
                            End If
                            If Not IsDBNull(ds.Tables("PropertyData").Rows(intCnt)("Type")) Then
                                var_SelType = CType(Me.FindControl(strCntRef & "cboType" & intCnt + 1), DropDownList)
                                var_SelType.SelectedValue = ds.Tables("PropertyData").Rows(intCnt)("Type")
                                var_SelType.BackColor = Drawing.Color.Cyan
                                If Not IsDBNull(ds.Tables("PropertyData").Rows(intCnt)("AllowDeletion")) Then
                                    If ds.Tables("PropertyData").Rows(intCnt)("AllowDeletion") = 1 Then
                                        var_SelType.Enabled = False
                                    End If
                                End If
                            End If
                            If Not IsDBNull(ds.Tables("PropertyData").Rows(intCnt)("DATA")) Then
                                Dim var_h_Data As HtmlInputHidden = CType(Me.FindControl(strCntRef & "h_Data" & intCnt + 1), HtmlInputHidden)
                                var_h_Data.Value = CStr(ds.Tables("PropertyData").Rows(intCnt)("DATA"))
                            End If
                        Next
                    End If
                End If
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message

        End Try
    End Sub

#Region "Custom"
    Sub sb_Rights()
        Try
            If (ds.Tables("ModulesUserRights").Rows.Count > 0) Then
                dbac.ModuleName = ds.Tables("ModulesUserRights").Rows(0)("Name")
                'Me.Title = ds.Tables("ModulesUserRights").Rows(0)("PageTitle")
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
            'CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.FormProperty
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub
#End Region
    Sub sb_FocusTxt(ByVal StrctrlNm As String)
        Try
            Dim txt_Ctrl As TextBox = CType(Me.txtPropertyGroup, TextBox)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(txt_Ctrl)
        Catch ex As Exception
            ' CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
End Class

