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
Partial Public Class Masters_Currency
    Inherits System.Web.UI.Page
    Dim dbac As DBAccess.DBAccess = New DBAccess.DBAccess
    Dim ds As DataSet
    Dim modRights As New ModuleRights

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Me.RegisterStartupScript("close1", "<script language='javascript'>fnload(29);</script>")
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            sb_ModuleDet()
            sb_FocusTxt("txtName")
            If (Not Request.QueryString("id") Is Nothing) Then
                hidid.Value = Request.QueryString("id").ToString()
            Else
                hidid.Value = 0
            End If

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If (Session("Currencyflag") <> Nothing And hidid.Value <> "0") Then
                hidmode.Value = Session("Currencyflag")
                Session("Currencyflag") = Nothing
            Else
                hidmode.Value = "0"
            End If


            Dim strSQL As ArrayList = New ArrayList()
            chkActive.Visible = False
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

            If Session("Currencyflag") <> "0" And hidid.Value <> "0" Then
                Dim strparam As String
                strparam = dbac.fn_concat("CurrencyID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidid.Value, 0)
                ArSQL.Add("SP_00103_s_Currency")
                ArParam.Add(strparam)
                ArTblNm.Add("currency")
            End If
            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            If Not ds Is Nothing Then
                sb_Rights()
                If Session("Currencyflag") <> "0" And hidid.Value <> "0" Then
                    If (ds.Tables("currency").Rows.Count > 0) Then
                        If Not IsDBNull(ds.Tables("currency").Rows(0)("Name")) Then
                            txtName.Text = ds.Tables("currency").Rows(0)("Name")
                        End If
                        If Not IsDBNull(ds.Tables("currency").Rows(0)("Symbol")) Then
                            txtSymbol.Text = ds.Tables("currency").Rows(0)("Symbol")
                        End If

                        If Not IsDBNull(ds.Tables("currency").Rows(0)("ShortName")) Then
                            txtShortName.Text = ds.Tables("currency").Rows(0)("ShortName")
                        End If

                        If Not IsDBNull(ds.Tables("currency").Rows(0)("FractionName")) Then
                            txtFraction.Text = ds.Tables("currency").Rows(0)("FractionName")
                        End If

                        Dim stract As Boolean = ds.Tables("currency").Rows(0)("IsActive")
                        chkActive.Visible = True
                        If stract = True Then
                            chkActive.Checked = True
                        Else
                            chkActive.Checked = False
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
            '            If (HidRights.Value.Trim = "") Then
            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.CURRENCY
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
