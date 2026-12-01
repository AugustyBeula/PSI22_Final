Imports System
Imports System.Data
Partial Class Masters_Other_Charge
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim ds As DataSet
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        sb_ModuleDet()
        loaddata()
        sb_FocusTxt("txtName")
    End Sub

    Public Sub loaddata()
        Try
            If (Not Request.QueryString("id") Is Nothing) Then
                hidid.Value = Request.QueryString("id").ToString()
            Else
                hidid.Value = 0
            End If

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If (Session("OtherChargeflag") <> Nothing And hidid.Value <> "0") Then
                hidmode.Value = Session("OtherChargeflag")
                Session("OtherChargeflag") = Nothing
            Else
                hidmode.Value = "0"
            End If

            Me.ClientScript.RegisterStartupScript(Me.GetType, "close1", "<script language='javascript'>fnload(24);</script>")



            ds = New DataSet()
            Dim bolact As Boolean


            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()

            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))




            Dim strparam As String


            If (hidid.Value <> "0") Then
                strparam = dbac.fn_concat("OtherChargeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidid.Value, 0)
                ArSQL.Add("SP_00251_S_OtherCharges")
                ArTblNm.Add("OtherCharges")
                ArParam.Add(strparam)
            End If

            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)


            If Not ds Is Nothing Then
                sb_Rights()
                If (hidid.Value <> "0") Then
                    If ds.Tables("OtherCharges").Rows.Count > 0 Then
                        If Not IsDBNull(ds.Tables("OtherCharges").Rows(0)("Name")) Then
                            txtName.Text = ds.Tables("OtherCharges").Rows(0)("Name").ToString()
                        End If
                        If Not IsDBNull(ds.Tables("OtherCharges").Rows(0)("FA_LedgerID")) And Not IsDBNull(ds.Tables("OtherCharges").Rows(0)("LedgerName")) Then
                            usrctrlLedger.UsrCtrlValue = ds.Tables("OtherCharges").Rows(0)("FA_LedgerID")
                            usrctrlLedger.UsrCtrlText = ds.Tables("OtherCharges").Rows(0)("LedgerName")
                            hid_LedgerID.Value = ds.Tables("OtherCharges").Rows(0)("FA_LedgerID")
                        End If

                        bolact = ds.Tables("OtherCharges").Rows(0)("IsActive")
                        chkActive.Visible = True
                        If bolact = True Then
                            chkActive.Checked = True
                        Else
                            chkActive.Checked = False
                        End If

                        Dim boltaxable As Boolean
                        boltaxable = ds.Tables("OtherCharges").Rows(0)("Taxable")
                        If boltaxable = True Then
                            chkTaxable.Checked = True
                        Else
                            chkTaxable.Checked = False
                        End If

                        If Not IsDBNull(ds.Tables("OtherCharges").Rows(0)("SACCode")) Then
                            txtSACCode.Text = ds.Tables("OtherCharges").Rows(0)("SACCode").ToString()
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
        dbac.ModuleId = ModuleRights.ModuleEnumtype.OTHERCHARGE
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
