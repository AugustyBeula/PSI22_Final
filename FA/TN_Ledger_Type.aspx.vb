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
Partial Class Fiance_TN_Ledger_Type
    Inherits System.Web.UI.Page
    Dim dbac As DBAccess.DBAccess = New DBAccess.DBAccess
    Dim ds As DataSet
    Dim modRights As New ModuleRights
    Dim strparam As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            sb_ModuleDet()

            If (Not Request.QueryString("id") Is Nothing) Then
                hidid.Value = Request.QueryString("id").ToString()
            Else
                hidid.Value = 0
            End If


            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If (Session("LedgerTypeflag") <> Nothing And hidid.Value <> "0") Then
                hidmode.Value = Session("LedgerTypeflag")
                If Page.IsPostBack Then
                    Session("LedgerTypeflag") = Nothing
                End If
            Else
                hidmode.Value = "0"
            End If
            Me.RegisterStartupScript("fnLoad", "<script language='javascript'>fnload(1);</script>")

            If Not Page.IsPostBack Then
                btnLedgerList.Style.Add("display", "none")
            End If

            Dim strSQL As ArrayList = New ArrayList()
            '  chkActive.Visible = False
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

            strparam = ""
            ArSQL.Add("SP_FA_01022_S_BasicType")
            ArParam.Add(strparam)
            ArTblNm.Add("Led")


            If Session("LedgerTypeflag") <> "0" And hidid.Value <> "0" Then
                Dim strparam As String
                strparam = dbac.fn_concat("FA_LedgerTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidid.Value, 0)
                ArSQL.Add("SP_FA_01024_S_LedgerTypes")
                ArParam.Add(strparam)
                ArTblNm.Add("LedDel")
            End If
            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            If Not ds Is Nothing Then
                sb_Rights()
                dbac.sb_SelectInAssign_SI(cboBasicType, "Name", "FA_LedgerTypeId", ds.Tables("Led"))       'IDEATEC  - 4-APR-2008
            End If
            sb_FocusTxt("txtName")

            If Not ds Is Nothing Then
                sb_Rights()
                If Session("LedgerTypeflag") <> "0" And hidid.Value <> "0" Then
                    If (ds.Tables("LedDel").Rows.Count > 0) Then
                        If Not IsDBNull(ds.Tables("LedDel").Rows(0)("Name")) Then
                            txtName.Text = ds.Tables("LedDel").Rows(0)("Name")
                        End If

                        If Not IsDBNull(ds.Tables("LedDel").Rows(0)("Basic_FA_LedgerTypeID")) Then
                            'cboBasicType.SelectedIndex = ds.Tables("LedDel").Rows(0)("Basic_FA_LedgerTypeID")
                            If ds.Tables("LedDel").Rows(0)("Basic_FA_LedgerTypeID") = 0 Then
                                cboBasicType.SelectedItem.Value = -1
                            Else
                                dbac.sb_SelectIn_AddList(cboBasicType, ds.Tables("LedDel").Rows(0)("BasicName"), ds.Tables("LedDel").Rows(0)("Basic_FA_LedgerTypeID"))
                            End If
                        End If

                        Dim stract As Boolean = ds.Tables("LedDel").Rows(0)("HasAddress")
                        If stract = True Then
                            chkHasAddress.Checked = True
                        Else
                            chkHasAddress.Checked = False
                        End If

                        Dim bolIsActive As Boolean = ds.Tables("LedDel").Rows(0)("IsActive")
                        If bolIsActive = True Then
                            chkIsActive.Checked = True
                        Else
                            chkIsActive.Checked = False
                        End If
                        chkIsActive.Visible = True
                        btnLedgerList.Style.Add("display", "block")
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

            'If (ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count = 0) Then
            '    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            'End If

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
        dbac.ModuleId = ModuleRights.ModuleEnumtype.LEDGERTYPES
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub
    Sub sb_FocusTxt(ByVal StrctrlNm As String)
        Try
            Dim usrSL As TextBox = CType(Me.txtName, TextBox)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(usrSL)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
End Class
