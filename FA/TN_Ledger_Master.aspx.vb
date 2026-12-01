Imports System.Data
Partial Class FA_TN_Ledger_Master
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim ds As New DataSet
    Dim modRights As New ModuleRights

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            sb_ModuleDet()
            If (Not Request.QueryString("id") Is Nothing) Then
                hid_id.Value = Request.QueryString("id")
            Else
                hid_id.Value = 0
            End If

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If (Session("LEDFLAG") <> Nothing And hid_id.Value <> "0") Then
                hidmode.Value = Session("LEDFLAG")
                Session("LEDFLAG") = Nothing
            Else
                hidmode.Value = "0"
                If (Not Request.QueryString("ctrlmode") Is Nothing) Then
                    hidmode.Value = Request.QueryString("ctrlmode")
                End If
            End If

            Dim btndelete As HtmlInputButton = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
            btndelete.Disabled = True

            Dim btnReport As HtmlInputButton = CType(AMDVC.FindControl("btnReport"), HtmlInputButton)
            btnReport.Style.Add("Display", "none")

            Me.ClientScript.RegisterStartupScript(Me.GetType(), "close1", "<script language='javascript'>fnload(1);</script>")

            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()

            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
            Dim strparam As String = ""

            If (Not Page.IsPostBack) Then

                divaddress.Style.Add("display", "none")
                btnAddress.Attributes.Add("onclick", "fnviewadd();")
                cboLedgerType.Attributes.Add("onchange", "fnviewOutAdd();")
                chkGroup.Attributes.Add("onclick", "fngroup();")
                btnAddress.Disabled = True
                cboOutStandings.Enabled = False
                CboAttributeGroup.Enabled = True

                hidPayParty.Value = ConfigurationManager.AppSettings("PayableParty")
                hidRecParty.Value = ConfigurationManager.AppSettings("RecivableParty")
                hidBankAC.Value = ConfigurationManager.AppSettings("BankAC")

                If (hid_id.Value <> "0") Then
                    strparam = dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("id"), 0)
                    ArSQL.Add("sp_FA_01055_S_LEDGERDET")
                    ArParam.Add(strparam)
                    ArTblNm.Add("LEDGER")
                    ArSQL.Add("SP_FA_01059_S_LedgerAddress")
                    ArParam.Add(strparam)
                    ArTblNm.Add("LEDGERADDRESS")
                    'Use Ledger Property data RamaKrishnana 11-Feb-2011
                    strparam = dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("id"), 0)
                    ArSQL.Add("USP_10435_S_mxLedger_Properties_2")
                    ArParam.Add(strparam)
                    ArTblNm.Add("mxLedgerProperties")
                    'Use Ledger Property RamaKrishnana 09-Feb-2011
                    'strparam = dbac.fn_concat("ID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)
                    'ArSQL.Add("USP_10420_S_LedgerProperty")
                    'ArParam.Add(strparam)
                    'ArTblNm.Add("Property")
                    'Use Ledger Property RamaKrishnana 09-Feb-2011
                End If

                '  If (hid_id.Value <> "0") Then
                ArSQL.Add("sp_FA_01051_S_GRPLEDBRANCH")
                strparam = dbac.fn_concat("Cur_Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 0)
                ArParam.Add(strparam)
                ArTblNm.Add("GRPLEDBRANCH")
                '  End If

                'Use Ledger Property RamaKrishnana 09-Feb-2011
                strparam = dbac.fn_concat("ID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)
                ArSQL.Add("USP_10420_S_LedgerProperty")
                ArParam.Add(strparam)
                ArTblNm.Add("Property")
                'Use Ledger Property RamaKrishnana 09-Feb-2011

                ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
                ' ds = dbac.fn_sp_DataSetTblNm("sp_01051_S_GRPLEDBRANCH", "", "GRPLEDBRANCH")

                sb_Focustxt("txtName")
                If Not ds Is Nothing Then
                    sb_Rights()
                    If (Not Page.IsPostBack) Then
                        dbac.sb_SelectInAssign_SI(cboGroupName, "Name", "GLP", ds.Tables("GRPLEDBRANCH"))
                        dbac.sb_SelectInAssign_SI(cboLedgerType, "Name", "FA_LedgerTypeID", ds.Tables("GRPLEDBRANCH2"))
                        dbac.sb_SelectInAssign_SI(cboBranch, "Name", "BranchID", ds.Tables("GRPLEDBRANCH1"))
                        'List the Combo RamaKrishnana 09-Feb-2011
                        dbac.sb_SelectInAssign_SI(CboAttributeGroup, "PropertyGroup", "PropertyGroup", ds.Tables("Property"))
                        'List the Combo RamaKrishnana 09-Feb-2011

                        '   UpdatePanelSecond.Update()
                        If (hid_id.Value <> "0") Then
                            If (ds.Tables("LEDGER").Rows.Count > 0) Then

                                Dim btnUpdate As HtmlInputButton = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
                                If Not IsDBNull(ds.Tables("LEDGER").Rows(0)("GroupLevel")) Then
                                    If ds.Tables("LEDGER").Rows(0)("GroupLevel") = 0 Then
                                        btnUpdate.Disabled = True
                                    End If
                                End If

                                'List the Combo RamaKrishnana 14-Feb-2011

                                'List the Combo RamaKrishnana 14-Feb-2011


                                'ltrim(groupid) +':'+ ltrim(isnull(groupLevel,0)) +':'+ ltrim(LAIE)+ ':'+ltrim(fa_LedgerID) as GLP 

                                If Not IsDBNull(ds.Tables("LEDGER").Rows(0)("ledgername")) Then
                                    txtName.Text = ds.Tables("LEDGER").Rows(0)("ledgername")
                                End If
                                If Not IsDBNull(ds.Tables("LEDGER").Rows(0)("FA_BranchID")) And Not IsDBNull(ds.Tables("LEDGER").Rows(0)("branchname")) Then  'Sathis - 25-May-2009
                                    dbac.sb_SelectIn_AddList(cboBranch, ds.Tables("LEDGER").Rows(0)("branchname"), ds.Tables("LEDGER").Rows(0)("FA_BranchID"))
                                End If

                                'Ideatec Nathan 5-Jun-2008
                                If Not IsDBNull(ds.Tables("LEDGER").Rows(0)("GLP1")) Then
                                    Dim strSplitLedParent() As String = ds.Tables("LEDGER").Rows(0)("GLP1").ToString.Split(",")
                                    If strSplitLedParent.Length > 0 Then
                                        'dbac.sb_SelectIn_AddList(cboGroupName, Request.QueryString("ptxt"), Request.QueryString("pid"))
                                        dbac.sb_SelectIn_AddList(cboGroupName, strSplitLedParent(0), strSplitLedParent(1))
                                    End If
                                End If
                                'Ideatec Nathan 5-Jun-2008

                                'If Not IsDBNull(ds.Tables("LEDGER").Rows(0)("isgroup")) Then
                                '    If (ds.Tables("LEDGER").Rows(0)("isgroup") = True) Then
                                '        chkGroup.Checked = True
                                '    Else
                                '        chkGroup.Checked = False
                                '    End If
                                'End If
                                If Not IsDBNull(ds.Tables("LEDGER").Rows(0)("isgroup")) Then
                                    Dim bolGroup As Boolean
                                    bolGroup = ds.Tables("LEDGER").Rows(0)("isgroup")
                                    If bolGroup = True Then
                                        chkGroup.Checked = True
                                        'cboLedgerType.Enabled = False
                                        cboBranch.Enabled = False
                                    Else
                                        chkGroup.Checked = False
                                        'cboLedgerType.Enabled = True
                                        cboBranch.Enabled = True
                                    End If
                                End If

                                'Sathis - 26-May-2009
                                If Not IsDBNull(ds.Tables("LEDGER").Rows(0)("Reserved")) Then
                                    hidReserved.Value = ds.Tables("LEDGER").Rows(0)("Reserved")
                                    If ds.Tables("LEDGER").Rows(0)("Reserved") <> 0 Then
                                        txtName.Enabled = False
                                        cboGroupName.Enabled = False
                                        'cboLedgerType.Enabled = False
                                        cboBranch.Enabled = False
                                        'btndelete.Disabled = False
                                    End If

                                    If ds.Tables("LEDGER").Rows(0)("Reserved") = 2 Then
                                        cboGroupName.Enabled = True
                                    End If
                                End If

                                'Property data RamaKrishnan 11-Feb-2011
                                'If Not ds.Tables("Property") Is Nothing Then
                                '    dbac.sb_SelectInAssign_SI(CboAttributeGroup, "PropertyGroup", "PropertyGroup", ds.Tables("Property"))
                                'End If

                                If ds.Tables("mxLedgerProperties").Rows.Count > 0 Then
                                    If Not IsDBNull(ds.Tables("mxLedgerProperties").Rows(0)("PropertyGroup")) Then
                                        CboAttributeGroup.SelectedValue = ds.Tables("mxLedgerProperties").Rows(0)("PropertyGroup")
                                        CboAttributeGroup.Enabled = False
                                    End If
                                End If

                                Dim dr As Data.DataRow
                                For Each dr In ds.Tables("mxLedgerProperties").Rows
                                    hid_propertyData.Value &= "`" & dr("FAAttributeID")
                                    hid_propertyData.Value &= "~" & dr("AttributeID")
                                    hid_propertyData.Value &= "~" & dr("Value")
                                Next
                                If ds.Tables("mxLedgerProperties").Rows.Count > 0 Then
                                    hid_propertyData.Value = Right(hid_propertyData.Value, Len(hid_propertyData.Value) - 1)
                                End If
                                'Property data RamaKrishnan 11-Feb-2011
                                If Not IsDBNull(ds.Tables("LEDGER").Rows(0)("LAIE")) Then
                                    hidLAIE.Value = ds.Tables("LEDGER").Rows(0)("LAIE")
                                End If
                                'Sathis - 26-May-2009

                                divGroup.Disabled = True     'Sathis - 27-May-2009


                                If Not IsDBNull(ds.Tables("LEDGER").Rows(0)("FA_LedgerTypeID")) And Not IsDBNull(ds.Tables("LEDGER").Rows(0)("ledgertypename")) Then
                                    dbac.sb_SelectIn_AddList(cboLedgerType, ds.Tables("LEDGER").Rows(0)("ledgertypename"), ds.Tables("LEDGER").Rows(0)("FA_LedgerTypeID"))

                                    'Sathis - 27-May-2009
                                    Dim strSplitLedType() As String = Split(ds.Tables("LEDGER").Rows(0)("FA_LedgerTypeID"), ":")
                                    If strSplitLedType.Length > 2 Then
                                        If strSplitLedType(2) = 1 Then btnAddress.Disabled = False
                                    End If
                                End If

                            End If

                            If (ds.Tables("LEDGERADDRESS").Rows.Count > 0) Then
                                If Not IsDBNull(ds.Tables("LEDGERADDRESS").Rows(0)("Address1")) Then
                                    txtAddress1.Text = ds.Tables("LEDGERADDRESS").Rows(0)("Address1")
                                End If
                                If Not IsDBNull(ds.Tables("LEDGERADDRESS").Rows(0)("Address2")) Then
                                    txtAddress2.Text = ds.Tables("LEDGERADDRESS").Rows(0)("Address2")
                                End If
                                If Not IsDBNull(ds.Tables("LEDGERADDRESS").Rows(0)("City")) Then
                                    txtCity.Text = ds.Tables("LEDGERADDRESS").Rows(0)("City")
                                End If
                                If Not IsDBNull(ds.Tables("LEDGERADDRESS").Rows(0)("Pin")) Then
                                    txtPincode.Text = ds.Tables("LEDGERADDRESS").Rows(0)("Pin")
                                End If
                                If Not IsDBNull(ds.Tables("LEDGERADDRESS").Rows(0)("phone")) Then
                                    txtPhone.Text = ds.Tables("LEDGERADDRESS").Rows(0)("phone")
                                End If
                            End If
                            'Ramakrishnan Begin 08-Sep-2012

                            If Not IsDBNull(ds.Tables("LEDGER").Rows(0)("RequiresBR")) Then
                                Dim bolRequiresBR As Boolean
                                bolRequiresBR = ds.Tables("LEDGER").Rows(0)("RequiresBR")
                                If bolRequiresBR = True Then
                                    chkRequireBR.Checked = True
                                Else
                                    chkRequireBR.Checked = False
                                End If
                            End If
                            If (ds.Tables("LEDGER1").Rows.Count > 0) Then
                                If Not IsDBNull(ds.Tables("LEDGER1").Rows(0)("RaisFlag")) Then
                                    HidVoucherRaiseFlag.Value = ds.Tables("LEDGER1").Rows(0)("RaisFlag")
                                End If
                            End If

                            'Ramakrishnan End 08-Sep-2012
                        End If
                    End If
                End If
                Me.ClientScript.RegisterStartupScript(Me.GetType(), "ed2", "<SCRIPT type='text/javascript'>LoadAttributes(); </SCRIPT>")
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

            'If (HidRights.Value.Trim = "") Then
            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.LEDGER
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub
    Sub sb_Focustxt(ByVal StrctrlNm As String)
        Try
            Dim usrSL As TextBox = CType(Me.txtName, TextBox)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(usrSL)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Protected Sub fnEnableLedgerAddress(ByVal sender As Object, ByVal e As System.EventArgs)

    End Sub
    Sub hidFillGroupNames_ValueChange(ByVal sender As Object, ByVal e As EventArgs) Handles hidFillGroupNames.ValueChanged
        Try
            Dim strparam As String = ""
            strparam = dbac.fn_concat("Cur_Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 0)
            ds = dbac.fn_sp_DataSetTblNm("sp_FA_01051_S_GRPLEDBRANCH", strparam, "GRPLEDBRANCH")
            dbac.sb_SelectInAssign_SI(cboGroupName, "Name", "GLP", ds.Tables("GRPLEDBRANCH"))
            dbac.sb_SelectInAssign_SI(cboLedgerType, "Name", "FA_LedgerTypeID", ds.Tables("GRPLEDBRANCH2"))

            cboBranch.Enabled = True
            cboGroupName.Enabled = True
            cboLedgerType.Enabled = True
            divGroup.Disabled = False
            divaddress.Disabled = True
            txtName.Enabled = True
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub


End Class
