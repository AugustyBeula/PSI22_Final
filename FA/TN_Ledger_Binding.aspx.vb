Imports System.Data
Partial Class FA_TN_Ledger_Binding
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim ds As DataSet = New System.Data.DataSet()

    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.LEDGERBINDING
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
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

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If

        If (Session("isSupervisor") = False) Then
            Response.Redirect("../General/GN_Rights.aspx")
        End If

        sb_ModuleDet()

        Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
        hidmode.Value = "0"

        Dim btnAdd As HtmlInputButton = CType(AMDVC.FindControl("btnAdd"), HtmlInputButton)
        btnAdd.Value = "Save"

        Dim btnClear As HtmlInputButton = CType(AMDVC.FindControl("btnClear"), HtmlInputButton)
        btnClear.Value = "Exit"

        Me.ClientScript.RegisterStartupScript(Me.GetType(), "close1", "<script language='javascript'>fnload(1);</script>")

        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()

        modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

        Try
            Dim strParam As String = ""
            If Not Page.IsPostBack Then
                'Cash Ledger
                ArSQL.Add("SP_FA_1060_S_LedgersForLedgerBinding")
                strParam = dbac.fn_concat("@BasicLedgerTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleEnum.EnumBasicLedgerTypes.bltCashBook, 0)
                ArParam.Add(strParam)
                ArTblNm.Add("CashLedgers")

                'Credit Card Ledger
                ArSQL.Add("SP_FA_1060_S_LedgersForLedgerBinding")
                strParam = dbac.fn_concat("@BasicLedgerTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleEnum.EnumBasicLedgerTypes.bltBankBook, 0)
                ArParam.Add(strParam)
                ArTblNm.Add("CrCardLedgers")

                'Labour Charges
                ArSQL.Add("SP_FA_1060_S_LedgersForLedgerBinding")
                strParam = dbac.fn_concat("@BasicLedgerTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleEnum.EnumBasicLedgerTypes.bltSales, 0)
                ArParam.Add(strParam)
                ArTblNm.Add("LabourCharges")

                'STC Purchase
                ArSQL.Add("SP_FA_1060_S_LedgersForLedgerBinding")
                strParam = dbac.fn_concat("@BasicLedgerTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleEnum.EnumBasicLedgerTypes.bltPurchase, 0)
                ArParam.Add(strParam)
                ArTblNm.Add("STCPurchase")

                'STC Sales
                ArSQL.Add("SP_FA_1060_S_LedgersForLedgerBinding")
                strParam = dbac.fn_concat("@BasicLedgerTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleEnum.EnumBasicLedgerTypes.bltSales, 0)
                ArParam.Add(strParam)
                ArTblNm.Add("STCSales")


                ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
                If Not ds Is Nothing Then
                    sb_Rights()

                    dbac.sb_SelectInAssign_SI(cboCashLedger, "Name", "FA_LedgerID", ds.Tables("CashLedgers"))
                    dbac.sb_SelectInAssign_SI(cboCreditCardLedger, "Name", "FA_LedgerID", ds.Tables("CrCardLedgers"))
                    dbac.sb_SelectInAssign_SI(cboLabourCharges, "Name", "FA_LedgerID", ds.Tables("LabourCharges"))
                    dbac.sb_SelectInAssign_SI(cboSTCPurchase, "Name", "FA_LedgerID", ds.Tables("STCPurchase"))
                    dbac.sb_SelectInAssign_SI(cboSTCSales, "Name", "FA_LedgerID", ds.Tables("STCSales"))
                End If

                ArSQL.Clear()
                ArParam.Clear()
                ArTblNm.Clear()
                Dim dsLedgerBindings As New DataSet

                ArSQL.Add("SP_FA_01063_S_LedgerBindings")
                strParam = dbac.fn_concat("@Keys", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, ModuleEnum.EnumLedgerBindingKeys.lbkCashLedger & "," & _
                                                                                               ModuleEnum.EnumLedgerBindingKeys.lbkCrCardLedger & "," & _
                                                                                               ModuleEnum.EnumLedgerBindingKeys.lbkLabourCharges & "," & _
                                                                                               ModuleEnum.EnumLedgerBindingKeys.lbkServiceTax & "," & _
                                                                                               ModuleEnum.EnumLedgerBindingKeys.lbkSTCPurchase & "," & _
                                                                                               ModuleEnum.EnumLedgerBindingKeys.lbkSTCSales & "," & _
                                                                                               ModuleEnum.EnumLedgerBindingKeys.lbkRoundOff, 0)
                ArParam.Add(strParam)
                ArTblNm.Add("LedgerBindings")


                dsLedgerBindings = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

                If Not dsLedgerBindings Is Nothing Then
                    Dim drRow() As DataRow
                    With dsLedgerBindings.Tables("LedgerBindings")
                        drRow = .Select("[Key] = " & ModuleEnum.EnumLedgerBindingKeys.lbkCashLedger)
                        sbAssignCombo(cboCashLedger, drRow)

                        drRow = .Select("[Key] = " & ModuleEnum.EnumLedgerBindingKeys.lbkCrCardLedger)
                        sbAssignCombo(cboCreditCardLedger, drRow)

                        drRow = .Select("[Key] = " & ModuleEnum.EnumLedgerBindingKeys.lbkLabourCharges)
                        sbAssignCombo(cboLabourCharges, drRow)

                        drRow = .Select("[Key] = " & ModuleEnum.EnumLedgerBindingKeys.lbkSTCPurchase)
                        sbAssignCombo(cboSTCPurchase, drRow)

                        drRow = .Select("[Key] = " & ModuleEnum.EnumLedgerBindingKeys.lbkSTCSales)
                        sbAssignCombo(cboSTCSales, drRow)

                        drRow = .Select("[Key] = " & ModuleEnum.EnumLedgerBindingKeys.lbkServiceTax)
                        If drRow.Length > 0 Then
                            If Not IsDBNull(drRow(0)("Value")) And Not IsDBNull(drRow(0)("LedgerName")) Then
                                usrctrlServiceTax.UsrCtrlText = drRow(0)("LedgerName")
                                usrctrlServiceTax.UsrCtrlValue = drRow(0)("Value")
                                hidServTaxLedgerID.Value = drRow(0)("Value")
                            End If
                        End If

                        drRow = .Select("[Key] = " & ModuleEnum.EnumLedgerBindingKeys.lbkRoundOff)
                        If drRow.Length > 0 Then
                            If Not IsDBNull(drRow(0)("Value")) And Not IsDBNull(drRow(0)("LedgerName")) Then
                                usrctrlRoundoff.UsrCtrlText = drRow(0)("LedgerName")
                                usrctrlRoundoff.UsrCtrlValue = drRow(0)("Value")
                                hidRoundOffLedgerID.Value = drRow(0)("Value")
                            End If
                        End If
                    End With
                End If
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Private Sub sbAssignCombo(ByRef cboCombo As DropDownList, ByVal drRow() As DataRow)
        If drRow.Length > 0 Then
            If Not IsDBNull(drRow(0)("Value")) And Not IsDBNull(drRow(0)("LedgerName")) Then
                dbac.sb_SelectIn_AddList(cboCombo, drRow(0)("LedgerName"), drRow(0)("Value"))
            End If
        End If
    End Sub
End Class
