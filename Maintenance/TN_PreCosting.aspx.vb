Imports System.Data

Partial Class Maintenance_PreCosting
    Inherits System.Web.UI.Page

    Dim dbac As New DBAccess.DBAccess
    Dim odtPreCosting As New DataTable
    Dim odtPreCostingDetails As DataTable
    Dim ds As New DataSet
    Dim modRights As New ModuleRights
    Dim strParam As String
    Dim strErrMsg As String = ""
    Dim strLastPkgPartNo As String = ""
    Dim lngSearchList As New SearchList

    Private Function fnIIsDBNull(ByVal objField As Object, Optional ByVal objReturn As Object = "") As Object
        Try
            If IsDBNull(objField) Then
                Return objReturn
            Else
                Return objField
            End If
        Catch ex As Exception
            Return objReturn
        End Try
    End Function

    Private Function fnReturnPercentValue(ByVal dblAmount As Double, ByVal sngPercent As Single) As Double
        Dim dblRetAmt As Double
        dblRetAmt = dblAmount * (sngPercent / 100)
        Return dblRetAmt
    End Function

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            Me.ClientScript.RegisterStartupScript(Me.GetType, "KeyApprovaldate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtApprovaldate',ifFormat:'dd-M-y',button:'btnAppDate',singleClick:false});</SCRIPT>")

            Session("sessionquery") = " tmPC.Year = " & Session("Finyear")

            If Not IsPostBack Then
                pnlRawMetrialCost.Style.Add("display", "none")
                pnlPackingMetrialCost.Style.Add("display", "none")
                pnlRMC.Update()
                pnlPMC.Update()

                Me.ClientScript.RegisterStartupScript(Me.GetType, "closedate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDate',ifFormat:'dd-M-y',button:'btnDate',singleClick:false});</SCRIPT>")
                hidyear.Value = Session("Finyear")
                txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
                hidDate.Value = dbac.fn_LocalDt(Session("timeoffset"))

                'ArParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleOptions.DirectExpenses, 0))
                'ArSQL.Add("SP_00502_S_GetKeyOptions")
                'ArTblNm.Add("DirExpenses")

                ArParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleOptions.InDirectExpenses, 0))
                ArSQL.Add("SP_00502_S_GetKeyOptions")
                ArTblNm.Add("InDirExpenses")

                ArParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleOptions.ExciseDuty, 0))
                ArSQL.Add("SP_00502_S_GetKeyOptions")
                ArTblNm.Add("ExciseDuty")

                ArParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleOptions.EdCess, 0))
                ArSQL.Add("SP_00502_S_GetKeyOptions")
                ArTblNm.Add("EdCess")

                ArParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleOptions.HSecCess, 0))
                ArSQL.Add("SP_00502_S_GetKeyOptions")
                ArTblNm.Add("HSecCess")

                If (ArSQL.Count > 0) Then
                    ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
                End If

                If Not ds Is Nothing Then
                    'If ds.Tables("DirExpenses").Rows.Count > 0 Then
                    '    txtDirectExpenses.Text = ds.Tables("DirExpenses").Rows(0)("Value")
                    '    hidDirectExpenses.Value = ds.Tables("DirExpenses").Rows(0)("Value")
                    '    txtDirectExpensesValue.Text = Val(txtTargetQty.Text.Trim) * Val(txtDirectExpenses.Text.Trim)
                    'End If
                    If ds.Tables("InDirExpenses").Rows.Count > 0 Then
                        'txtInDirectExpenses.Text = ds.Tables("InDirExpenses").Rows(0)("Value")
                        hidIndirectExpenses.Value = ds.Tables("InDirExpenses").Rows(0)("Value")
                    End If
                    If ds.Tables("ExciseDuty").Rows.Count > 0 Then
                        hidExciseDuty.Value = ds.Tables("ExciseDuty").Rows(0)("Value")
                    End If
                    If ds.Tables("EdCess").Rows.Count > 0 Then
                        hidEdCess.Value = ds.Tables("EdCess").Rows(0)("Value")
                    End If
                    If ds.Tables("HSecCess").Rows.Count > 0 Then
                        hidHSecCess.Value = ds.Tables("HSecCess").Rows(0)("Value")
                    End If
                End If

                btnOpenPackingCost.Visible = False
                btnOpenRawMaterialCost.Visible = False

                Dim txtPartNumber As TextBox = CType(usrctrlPartNumber.FindControl("txtSearch"), TextBox)
                ScriptManager1.SetFocus(txtPartNumber)
            End If


            sb_ModuleDet()

            Session("GeneralIndex") = Nothing
            Me.ClientScript.RegisterStartupScript(Me.GetType, "closedate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDate',ifFormat:'dd-M-y',button:'btnDate',singleClick:false});</SCRIPT>")
            hidyear.Value = Session("Finyear")
            txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
            hidDate.Value = dbac.fn_LocalDt(Session("timeoffset"))

            If Not IsPostBack Then
                If (Not Request.QueryString("id") Is Nothing) Then
                    hidid.Value = Request.QueryString("id").ToString()
                Else
                    hidid.Value = 0
                End If
            End If

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If (hidid.Value <> 0 And Session("PreCostingflag") <> Nothing) Then
                hidmode.Value = Session("PreCostingflag")
            Else
                Session("PreCostingflag") = Nothing
                hidmode.Value = "0"
            End If

            Me.RegisterStartupScript("close3", "<script language='javascript'>fnload(1);</script>")

            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

            If (hidid.Value <> "0") Then
                strParam = dbac.fn_concat("PreCostingID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidid.Value, 0)
                ArSQL.Add("SP_02228_S_PreCosting")
                ArTblNm.Add("PreCosting")
                ArParam.Add(strParam)

                'strParam = dbac.fn_concat("PreCostingID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidid.Value, 0)

                'ds = dbac.fn_sp_DataSetTblNm("SP_02228_S_PreCosting", strParam, "PreCosting")
            End If

            If (ArSQL.Count > 0) Then
                ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            End If


            If Not ds Is Nothing Then
                sb_Rights()

                If Not IsPostBack Then
                    If (hidid.Value <> "0" And Session("PreCostingflag") <> Nothing) Then

                        If ds.Tables("PreCosting4").Rows.Count > 0 Then
                            hidExciseDuty.Value = fnIIsDBNull(ds.Tables("PreCosting4").Rows(0)("ED_Percent"), 0)
                            hidEdCess.Value = fnIIsDBNull(ds.Tables("PreCosting4").Rows(0)("EDCess_Percent"), 0)
                            hidHSecCess.Value = fnIIsDBNull(ds.Tables("PreCosting4").Rows(0)("HS_EdCess_Percent"), 0)
                        End If

                        If ds.Tables("PreCosting").Rows.Count > 0 Then
                            Me.ClientScript.RegisterStartupScript(Me.GetType, "Print", "<script language='javascript'>fnPrint();</script>")
                            With ds.Tables("PreCosting")
                                If Not IsDBNull(.Rows(0)("ItemID")) Then
                                    usrctrlPartNumber.UsrCtrlText = fnIIsDBNull(.Rows(0)("ItemCode"))
                                    usrctrlPartNumber.UsrCtrlValue = fnIIsDBNull(.Rows(0)("ItemID"))

                                    usrctrlPartNumber.UsrCtrlEnabled = False
                                    usrctrlPartNumber.UsrCtrl_AcceptChanges()

                                    txtItem.Text = fnIIsDBNull(.Rows(0)("ItemName"))
                                    hidBaseItemCode.Value = fnIIsDBNull(.Rows(0)("ItemCode"))
                                    hidBaseItemID.Value = fnIIsDBNull(.Rows(0)("ItemID"))
                                    hidBaseItemUOMID.Value = fnIIsDBNull(.Rows(0)("UOMID"))
                                    hidBaseItemUOMName.Value = fnIIsDBNull(.Rows(0)("UOMName"))
                                    hidBaseItemUOMScale.Value = fnIIsDBNull(.Rows(0)("UOMScale"))
                                End If

                                hidNo.Value = fnIIsDBNull(.Rows(0)("No"))

                                txtDate.Text = Format(fnIIsDBNull(.Rows(0)("Date")), "dd-MMM-yyyy")
                                txtTargetQty.Text = fnIIsDBNull(.Rows(0)("DesignQuantity"))
                                hidTransTargetQty.Value = fnIIsDBNull(.Rows(0)("Trans_DesignQuantity"))
                                txtRawMaterialCost.Text = fnIIsDBNull(.Rows(0)("TotalRawMaterialCost"))
                                txtProcessLossPercent.Text = fnIIsDBNull(.Rows(0)("ProcessLossPercent"))
                                txtPLPercentValue.Text = fnIIsDBNull(.Rows(0)("ProcessLossAmount"))
                                txtDirectExpenses.Text = fnIIsDBNull(.Rows(0)("DirectExpensesPrecent"))
                                txtDirectExpensesValue.Text = fnIIsDBNull(.Rows(0)("TotalDirectExpenses"))
                                txtConsumableCost.Text = fnIIsDBNull(.Rows(0)("ConsumableCost"))
                                txtOtherExpenses.Text = fnIIsDBNull(.Rows(0)("OtherExpenses"))
                                txtPackingCost.Text = fnIIsDBNull(.Rows(0)("PackingCost"))
                                txtInDirectExpenses.Text = fnIIsDBNull(.Rows(0)("InDirectExpensesPrecent"))
                                txtInDEAmount.Text = fnIIsDBNull(.Rows(0)("InDirectExpensesAmount"))
                                txtNettCost.Text = fnIIsDBNull(.Rows(0)("GrandTotal"))
                                txtListPrice.Text = fnIIsDBNull(.Rows(0)("ListPrice"))
                                txtMargin.Text = fnIIsDBNull(.Rows(0)("MarginPrecent"))
                                txtMarginValue.Text = fnIIsDBNull(.Rows(0)("MarginValue"))

                                'txtInDirectExpenses.Text = fnIIsDBNull(.Rows(0)("IndirectPercent"))

                                txtGrandTotal.Text = fnIIsDBNull(.Rows(0)("ProductCost"))
                                ''                                txtProductCostPerUnit.Text = fnIIsDBNull(.Rows(0)("CostPrice"))
                                ''                                lblDesignUOM.Text = fnIIsDBNull(.Rows(0)("DesignUOM"))

                                ''                                txtProductCostPerBaseUOM.Text = fnIIsDBNull(.Rows(0)("Trans_CostPrice"))
                                ''                                lblBaseUOM.Text = hidBaseItemUOMName.Value

                                hidDesignUOMID.Value = fnIIsDBNull(.Rows(0)("DesignUOMID"))
                                txtDesignUOM.Text = fnIIsDBNull(.Rows(0)("DesignUOM"))
                                ''                                txtDesignSPGravity.Text = fnIIsDBNull(.Rows(0)("DesignSPGravity"))

                                txtApprovaldate.Text = ""

                                Dim bolApproved As Boolean = .Rows(0)("Approved")
                                If bolApproved = True Then
                                    chkIsApproved.Checked = True
                                Else
                                    chkIsApproved.Checked = False
                                End If

                                If Not IsDBNull(.Rows(0)("ApprovedDate")) Then
                                    txtApprovaldate.Text = Format(.Rows(0)("ApprovedDate"), "dd-MMM-yyyy")
                                    uplApprovaldate.Update()
                                End If


                                If chkIsApproved.Checked = True Then
                                    txtItem.Enabled = False
                                    txtTargetQty.Enabled = False
                                    txtRawMaterialCost.Enabled = False
                                    txtProcessLossPercent.Enabled = False
                                    txtPLPercentValue.Enabled = False
                                    txtDirectExpenses.Enabled = False
                                    txtDirectExpensesValue.Enabled = False
                                    txtInDirectExpenses.Enabled = False
                                    txtGrandTotal.Enabled = False
                                    ''                                    txtProductCostPerUnit.Enabled = False
                                    ''                                    txtProductCostPerBaseUOM.Enabled = False
                                    txtDesignUOM.Enabled = False
                                    ''txtDesignSPGravity.Enabled = False
                                    chkIsApproved.Enabled = False
                                    uplApproved.Update()
                                    btnGoProductDesign.Enabled = False
                                    btnPDRefresh.Enabled = False

                                    Dim btnUpdate As HtmlInputButton = CType(Me.AMDVC.FindControl("btnMod"), HtmlInputButton)
                                    btnUpdate.Disabled = True

                                    Dim btnDelete As HtmlInputButton = CType(Me.AMDVC.FindControl("btnDel"), HtmlInputButton)
                                    btnDelete.Disabled = True
                                End If

                                If CStr(fnIIsDBNull(.Rows(0)("DesignID"))) <> "" Then
                                    Dim lstItem As New ListItem(fnIIsDBNull(.Rows(0)("DesignNo")), fnIIsDBNull(.Rows(0)("DesignID")))
                                    cboDesignNo.Items.Add(lstItem)
                                    cboDesignNo.Enabled = False
                                    cboDesignNo.SelectedValue = fnIIsDBNull(.Rows(0)("DesignID"), -1)
                                    hidDesignID.Value = fnIIsDBNull(.Rows(0)("DesignID"))
                                End If

                                'txtDesignNo.Text = fnIIsDBNull(.Rows(0)("DesignNo"))
                                'pnlDesignNos.Style.Add("display", "none")
                                'pnlTxtDesignNos.Style.Add("display", "table-cell")
                                'txtProcessLossPercent.Enabled = False
                                'txtDirectExpenses.Enabled = False
                                'txtInDirectExpenses.Enabled = False

                                'btnGoProductDesign.Visible = False
                                'btnPDRefresh.Visible = False
                                btnShowAllDesigns.Enabled = False
                                'umai 11-dec-2014 disable I and refresh button in updation mode
                                btnPDRefresh.Enabled = False
                                btnGoProductDesign.Enabled = False
                            End With

                            hidLoadDesignNos_ValueChanged(sender, e)
                        End If
                    Else
                        'pnlTxtDesignNos.Style.Add("display", "none")
                        'txtDesignNo.Text = ""
                        cboDesignNo.Enabled = True
                        hidDesignID.Value = ""
                        btnGoProductDesign.Visible = True
                        btnPDRefresh.Visible = True
                        btnShowAllDesigns.Enabled = True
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
            Dim arRights = strRights.Split("_")
            Dim strDateRights As String = arRights(ConfigurationManager.AppSettings("dtRightsIndex"))
            If (strDateRights.ToLower = "y") Then
                divdt.Style.Add("Display", "table-cell")
            Else
                divdt.Style.Add("Display", "none")
            End If
            If (arRights(5).ToLower = "y") Then
                hidqtyoverridable.Value = "1"
            Else
                hidqtyoverridable.Value = "0"
            End If

            If (arRights(8).ToLower = "y") Then
                hidApproval.Value = "1"
                chkIsApproved.Enabled = True
            Else
                hidApproval.Value = "0"
                chkIsApproved.Enabled = False
            End If

            uplApproved.Update()

            'If (HidRights.Value.Trim = "") Then
            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.PRECOSTING
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub

    Protected Sub hidLoadDesignNos_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidLoadDesignNos.ValueChanged
        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Dim dsDesignNos As New DataSet
        Dim lngLoop As Long
        Try
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ""

            usrctrlPartNumber.UsrCtrlText = hidBaseItemCode.Value
            usrctrlPartNumber.UsrCtrlValue = hidBaseItemID.Value
            usrctrlPartNumber.UsrCtrl_AcceptChanges()


            ArSQL.Add("SP_02221_S_FinishItemsPackings")
            ' ArParam.Add(dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, usrctrlPartNumber.UsrCtrlText, 0))
            ArParam.Add(dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, hidBaseItemCode.Value, 0))

            ArTblNm.Add("Packings")

            ArSQL.Add("SP_02224_S_Abbidavit_ListPrice_MRP")
            '   ArParam.Add(dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, usrctrlPartNumber.UsrCtrlText, 0))
            ArParam.Add(dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, hidBaseItemCode.Value, 0))

            ArTblNm.Add("LP_MRP")

            ArSQL.Add("SP_02222_S_ProductDesignNos")
            strParam = dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidBaseItemID.Value, 1)
            strParam &= dbac.fn_concat("IsActive", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 0)
            ArParam.Add(strParam)
            ArTblNm.Add("DesignNos")

            dsDesignNos = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            If Not dsDesignNos Is Nothing Then

                Session("Packings") = dsDesignNos

                

                With dsDesignNos
                    If Not Session("PreCosting") Is Nothing Then
                        odtPreCosting = CType(Session("PreCosting"), DataTable)
                    End If

                    odtPreCosting.Rows.Clear()
                    odtPreCosting.Columns.Clear()
                    odtPreCosting.AcceptChanges()

                    gvwPreCosting.Columns.Clear()
                    gvwPreCosting.AutoGenerateColumns = False

                    Dim bfRowID As New BoundField
                    bfRowID.HeaderText = ""
                    bfRowID.DataField = "RowID"
                    bfRowID.Visible = False

                    Dim bfRows As New BoundField
                    bfRows.HeaderText = ""
                    bfRows.DataField = "Rows"
                    bfRows.ItemStyle.Width = "120"
                    bfRows.Visible = True

                    gvwPreCosting.Columns.Add(bfRowID)
                    gvwPreCosting.Columns.Add(bfRows)

                    odtPreCosting.Columns.Add("RowID", GetType(Byte))
                    odtPreCosting.Columns.Add("Rows")

                    For lngLoop = 0 To .Tables("Packings").Rows.Count - 1
                        Dim bfBoundField As New BoundField
                        bfBoundField.DataField = .Tables("Packings").Rows(lngLoop)("ItemID")
                        bfBoundField.HeaderText = .Tables("Packings").Rows(lngLoop)("PackingHeader")
                        gvwPreCosting.Columns.Add(bfBoundField)

                        odtPreCosting.Columns.Add(.Tables("Packings").Rows(lngLoop)("ItemID"))
                        odtPreCosting.Columns.Add("PreCostingProductID" & CStr(.Tables("Packings").Rows(lngLoop)("ItemID")))
                    Next

                    Dim drRow1, drRow2, drRow3, drRow4, drRow5, drRow6, drRow7, drRow8, drRow9, drRow10, drRow11, drRow12 As DataRow
                    drRow1 = odtPreCosting.NewRow
                    drRow2 = odtPreCosting.NewRow
                    drRow3 = odtPreCosting.NewRow
                    drRow4 = odtPreCosting.NewRow
                    drRow5 = odtPreCosting.NewRow
                    drRow6 = odtPreCosting.NewRow
                    drRow7 = odtPreCosting.NewRow
                    drRow8 = odtPreCosting.NewRow
                    drRow9 = odtPreCosting.NewRow
                    drRow10 = odtPreCosting.NewRow
                    drRow11 = odtPreCosting.NewRow
                    drRow12 = odtPreCosting.NewRow

                    If (hidid.Value <> "0" And Session("PreCostingflag") <> Nothing) Then
                        'Dim btnUpdate As HtmlInputButton = CType(Me.AMDVC.FindControl("btnMod"), HtmlInputButton)
                        'btnUpdate.Disabled = True
                        If Not ds Is Nothing Then
                            If ds.Tables("PreCosting1").Rows.Count > 0 Then
                                With ds.Tables("PreCosting1")
                                    For lngLoop = 0 To .Rows.Count - 1
                                        Dim strColumName As String = .Rows(lngLoop)("ItemID")
                                        drRow1(strColumName) = Format(fnIIsDBNull(.Rows(lngLoop)("SaleRate"), 0), "0.00")
                                        drRow2(strColumName) = Format(fnIIsDBNull(.Rows(lngLoop)("MRPRate"), 0), "0.00")
                                        drRow3(strColumName) = Format(fnIIsDBNull(.Rows(lngLoop)("AbbidavitPercent"), 0), "0.00")
                                        drRow4(strColumName) = Format(fnIIsDBNull(.Rows(lngLoop)("AssessableValue"), 0), "0.00")
                                        drRow5(strColumName) = Format(fnIIsDBNull(.Rows(lngLoop)("ProductValue"), 0), "0.00")
                                        drRow6(strColumName) = Format(fnIIsDBNull(.Rows(lngLoop)("TotalPackingCost"), 0), "0.00")
                                        drRow7(strColumName) = Format(fnIIsDBNull(.Rows(lngLoop)("TotalExciseDuty"), 0), "0.00")
                                        drRow8(strColumName) = Format(fnIIsDBNull(.Rows(lngLoop)("IndirectAmount"), 0), "0.00")
                                        drRow9(strColumName) = Format(fnIIsDBNull(.Rows(lngLoop)("CostPrice"), 0), "0.00")
                                        drRow10(strColumName) = Format(fnIIsDBNull(.Rows(lngLoop)("Margin"), 0), "0.00")
                                        drRow11(strColumName) = Format(fnIIsDBNull(.Rows(lngLoop)("MarginPercent"), 0), "0.00")
                                        drRow12(strColumName) = Format(fnIIsDBNull(.Rows(lngLoop)("IndirectPercent"), 0), "0.00")
                                    Next
                                End With
                            End If

                            btnOpenRawMaterialCost.Visible = True
                            btnOpenPackingCost.Visible = True

                            Session("RawMaterialCost") = ds.Tables("PreCosting2")
                            gvwRawMetrialCost.DataSource = ds.Tables("PreCosting2")
                            gvwRawMetrialCost.DataBind()
                            pnlRMC.Update()

                            strLastPkgPartNo = ""

                            Session("PackingMaterialCost") = ds.Tables("PreCosting3")
                            gvwPackingMetrialCost.DataSource = ds.Tables("PreCosting3")
                            gvwPackingMetrialCost.DataBind()
                            pnlPMC.Update()
                        End If

                    Else

                        For lngLoop = 0 To .Tables("Packings").Rows.Count - 1
                            Dim strColumName As String = .Tables("Packings").Rows(lngLoop)("ItemID")
                            Dim dvLP_MRP As DataView
                            If Not dvLP_MRP Is Nothing Then
                                '  Dim dvLP_MRP As DataView = .Tables("LP_MRP1").DefaultView
                                dvLP_MRP = .Tables("LP_MRP1").DefaultView

                                dvLP_MRP.RowFilter = "ItemID = " & .Tables("Packings").Rows(lngLoop)("ItemID")

                                If dvLP_MRP.Count > 0 Then
                                    drRow1(strColumName) = Format(Val(fnIIsDBNull(dvLP_MRP(0)("SaleRate"))), "0.00")
                                    drRow2(strColumName) = Format(Val(fnIIsDBNull(dvLP_MRP(0)("MRPRate"))), "0.00")
                                End If
                            End If
                            Dim dvAbbi As DataView
                            If Not dvAbbi Is Nothing Then
                                dvAbbi = .Tables("LP_MRP").DefaultView
                                '   Dim dvAbbi As DataView = .Tables("LP_MRP").DefaultView
                                dvAbbi.RowFilter = "ItemID = " & .Tables("Packings").Rows(lngLoop)("ItemID")


                                If dvAbbi.Count > 0 Then
                                    drRow3(strColumName) = Format(Val(fnIIsDBNull(dvAbbi(0)("Abbidavit"))), "0.00")
                                End If
                                drRow4(strColumName) = Format(Val(fnIIsDBNull(drRow2(strColumName))) - fnReturnPercentValue(Val(fnIIsDBNull(drRow2(strColumName))), Val(fnIIsDBNull(drRow3(strColumName)))), "0.00")

                                drRow12(strColumName) = Val(txtInDirectExpenses.Text)
                            End If

                        Next
                    End If

                    'Row2 - MRP
                    drRow2("RowID") = Enum_PreCostingRowIDs.pcrMRP
                    drRow2("Rows") = "MRP"
                    odtPreCosting.Rows.Add(drRow2)
                    odtPreCosting.AcceptChanges()

                    'Row3 - Abbidavit
                    drRow3("RowID") = Enum_PreCostingRowIDs.pcrAbbidavit
                    drRow3("Rows") = "Abbidavit"
                    odtPreCosting.Rows.Add(drRow3)
                    odtPreCosting.AcceptChanges()

                    'Row4 - Assessable Value
                    drRow4("RowID") = Enum_PreCostingRowIDs.pcrAssessableValue
                    drRow4("Rows") = "Assessable Value"
                    odtPreCosting.Rows.Add(drRow4)
                    odtPreCosting.AcceptChanges()

                    'Row5 - Product Cost
                    drRow5("RowID") = Enum_PreCostingRowIDs.pcrProductCost
                    drRow5("Rows") = "Product Cost"
                    odtPreCosting.Rows.Add(drRow5)
                    odtPreCosting.AcceptChanges()

                    'Row6 - Packing Cost
                    drRow6("RowID") = Enum_PreCostingRowIDs.pcrPackingCost
                    drRow6("Rows") = "Packing Cost"
                    odtPreCosting.Rows.Add(drRow6)
                    odtPreCosting.AcceptChanges()

                    'Row7 - Excise Duty
                    drRow7("RowID") = Enum_PreCostingRowIDs.pcrExciseDuty
                    drRow7("Rows") = "Excise Duty"
                    odtPreCosting.Rows.Add(drRow7)
                    odtPreCosting.AcceptChanges()

                    'Row8 - Indirect Expenses
                    drRow8("RowID") = Enum_PreCostingRowIDs.pcrIndirectExpenses
                    drRow8("Rows") = "Indirect Expenses"
                    odtPreCosting.Rows.Add(drRow8)
                    odtPreCosting.AcceptChanges()

                    'Row9 - Nett Cost
                    drRow9("RowID") = Enum_PreCostingRowIDs.pcrNettCost
                    drRow9("Rows") = "Nett Cost"
                    odtPreCosting.Rows.Add(drRow9)
                    odtPreCosting.AcceptChanges()

                    'Row1 - List Price
                    drRow1("RowID") = Enum_PreCostingRowIDs.pcrListPrice
                    drRow1("Rows") = "List Price"
                    odtPreCosting.Rows.Add(drRow1)
                    odtPreCosting.AcceptChanges()

                    'Row10 - Margin
                    drRow10("RowID") = Enum_PreCostingRowIDs.pcrMargin
                    drRow10("Rows") = "Margin"
                    odtPreCosting.Rows.Add(drRow10)
                    odtPreCosting.AcceptChanges()

                    'Row11 - Margin%
                    drRow11("RowID") = Enum_PreCostingRowIDs.pcrMarginPercent
                    drRow11("Rows") = "Margin%"
                    odtPreCosting.Rows.Add(drRow11)
                    odtPreCosting.AcceptChanges()

                    'Row12 - Indirect Expenses%
                    drRow12("RowID") = Enum_PreCostingRowIDs.pcrIndirectExpensesPercent
                    drRow12("Rows") = "Indirect Expenses%"
                    odtPreCosting.Rows.Add(drRow12)
                    odtPreCosting.AcceptChanges()

                    Session("PreCosting") = odtPreCosting

                    gvwPreCosting.DataSource = odtPreCosting
                    gvwPreCosting.DataBind()
                    pnlGrid.Update()
                    '    CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = " "
                    If ((hidid.Value = "0" Or hidid.Value = "") And Session("PreCostingflag") Is Nothing) Then
                        If .Tables("DesignNos").Rows.Count = 0 Then
                            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = "There is no Design Number for selected Part Number"
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PRECOSTING, "", "", 1, "There is no Design Number for selected Part Number")
                        Else

                        End If
                        dbac.sb_SelectInAssign_SI(cboDesignNo, "DesignNo", "DesignID", .Tables("DesignNos"))
                        pnlDesign.Update()
                        If cboDesignNo.SelectedValue <> -1 Then cboDesignNo_SelectedIndexChanged(sender, e)
                    End If
                    UpdatePanelCtrl.Update()
                End With
            End If

            If txtRawMaterialCost.Text = "" Then
                txtRawMaterialCost.Text = 0.0
            End If
            If txtPLPercentValue.Text = "" Then
                txtPLPercentValue.Text = 0.0
            End If
            If txtDirectExpensesValue.Text = "" Then
                txtDirectExpensesValue.Text = 0.0
            End If
            If txtConsumableCost.Text = "" Then
                txtConsumableCost.Text = 0.0
            End If
            If txtOtherExpenses.Text = "" Then
                txtOtherExpenses.Text = 0.0
            End If

            txtGrandTotal.Text = CDec(txtRawMaterialCost.Text) + CDec(txtPLPercentValue.Text) + CDec(txtDirectExpensesValue.Text) + CDec(txtConsumableCost.Text) + CDec(txtOtherExpenses.Text)
            If txtPackingCost.Text = "" Then
                txtPackingCost.Text = 0.0
            End If
            If txtGrandTotal.Text = "" Then
                txtGrandTotal.Text = 0.0
            End If
            If txtInDirectExpenses.Text = "" Then
                txtInDirectExpenses.Text = 0.0
            End If
            If txtPackingCost.Text = "" Then
                txtPackingCost.Text = 0.0
            End If
            If txtInDEAmount.Text = "" Then
                txtInDEAmount.Text = 0.0
            End If

            txtInDEAmount.Text = (CDec(txtGrandTotal.Text) + CDec(txtPackingCost.Text)) * (CDec(txtInDirectExpenses.Text) / 100)
            'txtInDEAmount.Text = (CDec(txtGrandTotal.Text) * CDec(txtInDirectExpenses.Text)) / 100
            txtNettCost.Text = CDec(txtGrandTotal.Text) + CDec(txtPackingCost.Text) + CDec(txtInDEAmount.Text)

            If Not dsDesignNos Is Nothing Then
                If dsDesignNos.Tables("LP_MRP").Rows.Count > 0 Then
                    txtListPrice.Text = IIf(IsDBNull(dsDesignNos.Tables("LP_MRP").Rows(0)("SaleRate")), 0, dsDesignNos.Tables("LP_MRP").Rows(0)("SaleRate"))
                End If
                If txtListPrice.Text = "" Then
                    txtListPrice.Text = 0.0
                End If
                If CDec(txtListPrice.Text) > 0 Then
                    txtMarginValue.Text = Format(CDec(txtListPrice.Text) - CDec(txtNettCost.Text), "F")
                    txtMargin.Text = Format(CDec(txtMarginValue.Text) / CDec(txtListPrice.Text) * 100, "F")
                Else
                    txtMarginValue.Text = 0.0
                    txtMargin.Text = 0.0
                End If
            End If

            txtConsumableCost.Text = Format(CDec(txtConsumableCost.Text), "F")
            txtOtherExpenses.Text = Format(CDec(txtOtherExpenses.Text), "F")
            txtGrandTotal.Text = Format(CDec(txtGrandTotal.Text), "F")
            txtPackingCost.Text = Format(CDec(txtPackingCost.Text), "F")
            txtInDEAmount.Text = Format(CDec(txtInDEAmount.Text), "F")
            txtNettCost.Text = Format(CDec(txtNettCost.Text), "F")
            txtListPrice.Text = Format(CDec(txtListPrice.Text), "F")


        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PRECOSTING, "", "", 1, ex.Message)
        End Try
    End Sub

    Protected Sub gvwPreCosting_RowCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwPreCosting.RowCreated
        Dim intLoop As Integer
        Try
            If e.Row.RowType = DataControlRowType.DataRow Then
                e.Row.Cells(1).HorizontalAlign = HorizontalAlign.Left
                Select Case e.Row.RowIndex
                    Case 0, 1, 2, 11
                        e.Row.Style.Add("display", "none")
                    Case 7, 8
                        e.Row.Font.Bold = True
                End Select

                For intLoop = 2 To e.Row.Cells.Count - 1
                    e.Row.Cells(intLoop).HorizontalAlign = HorizontalAlign.Right
                Next
            End If
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub gvwPreCosting_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwPreCosting.RowDataBound
        Dim intLoop As Integer
        Try
            If e.Row.RowType = DataControlRowType.DataRow Then
                Select Case e.Row.RowIndex
                    Case 9, 10
                        For intLoop = 0 To e.Row.Cells.Count - 1
                            If Not IsNumeric(e.Row.Cells(intLoop).Text) Then Continue For
                            If Val(e.Row.Cells(intLoop).Text) < 0 Then
                                e.Row.Cells(intLoop).ForeColor = Drawing.Color.Red
                            End If
                        Next
                End Select
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub sbClear()
        strErrMsg = ""
        btnOpenRawMaterialCost.Visible = False
        hidDesignDate.Value = ""
        txtDesignUOM.Text = ""
        hidDesignUOMID.Value = ""
        txtRawMaterialCost.Text = ""
        txtProcessLossPercent.Text = ""
        txtPLPercentValue.Text = ""
        txtTargetQty.Text = ""
        txtDirectExpenses.Text = ""
        txtInDirectExpenses.Text = hidIndirectExpenses.Value
        'txtInDirectExpenses.Text = ""
        txtDirectExpensesValue.Text = ""
        txtGrandTotal.Text = ""
        'umai 11-dec-2014 clearing all textbox value 
        txtConsumableCost.Text = ""
        txtOtherExpenses.Text = ""
        txtPackingCost.Text = ""
        txtInDirectExpenses.Text = ""
        txtInDEAmount.Text = ""
        txtNettCost.Text = ""
        txtListPrice.Text = ""
        txtMargin.Text = ""
        txtMarginValue.Text = ""
        hidClose.Value = "0"
        hidRawMaterialOpen.Value = ""
        ''txtProductCostPerUnit.Text = ""
        ''txtProductCostPerBaseUOM.Text = ""
        ''txtDesignSPGravity.Text = ""
        ''lblBaseUOM.Text = ""
        ''lblDesignUOM.Text = ""
        pnlRMCost.Update()
        pnlTargetQty.Update()
        pnlDesignUOM.Update()
        pnlhid.Update()
        ''pnlDesignSPGravity.Update()

        Dim btnAdd As HtmlInputButton = CType(Me.AMDVC.FindControl("btnAdd"), HtmlInputButton)
        btnAdd.Disabled = False
        CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ""
        UpdatePanelCtrl.Update()

        'If hidBaseItemID.Value <> "" Then
        '    If Not Session("PreCosting") Is Nothing Then
        '        odtPreCosting = CType(Session("PreCosting"), DataTable)

        '        If odtPreCosting.Rows.Count = 0 Then Exit Sub

        '        Dim drRow5, drRow6, drRow7, drRow8, drRow9, drRow10, drRow11 As DataRow
        '        Dim dsPackings As DataSet
        '        Dim intLoop As Integer
        '        Dim strColumName As String
        '        drRow5 = fnReturnSelectRow(odtPreCosting, Enum_PreCostingRowIDs.pcrProductCost)
        '        drRow6 = fnReturnSelectRow(odtPreCosting, Enum_PreCostingRowIDs.pcrPackingCost)
        '        drRow7 = fnReturnSelectRow(odtPreCosting, Enum_PreCostingRowIDs.pcrExciseDuty)
        '        drRow8 = fnReturnSelectRow(odtPreCosting, Enum_PreCostingRowIDs.pcrIndirectExpenses)
        '        drRow9 = fnReturnSelectRow(odtPreCosting, Enum_PreCostingRowIDs.pcrNettCost)
        '        drRow10 = fnReturnSelectRow(odtPreCosting, Enum_PreCostingRowIDs.pcrMargin)
        '        drRow11 = fnReturnSelectRow(odtPreCosting, Enum_PreCostingRowIDs.pcrMarginPercent)

        '        If Not Session("Packings") Is Nothing Then
        '            dsPackings = CType(Session("Packings"), DataSet)
        '            If Not dsPackings Is Nothing Then
        '                For intLoop = 0 To dsPackings.Tables("Packings").Rows.Count - 1
        '                    strColumName = dsPackings.Tables("Packings").Rows(intLoop)("ItemID")

        '                    drRow5(strColumName) = DBNull.Value
        '                    drRow6(strColumName) = DBNull.Value
        '                    drRow7(strColumName) = DBNull.Value
        '                    drRow8(strColumName) = DBNull.Value
        '                    drRow9(strColumName) = DBNull.Value
        '                    drRow10(strColumName) = DBNull.Value
        '                    drRow11(strColumName) = DBNull.Value
        '                Next
        '            End If

        '            btnOpenPackingCost.Visible = False
        '            odtPreCosting.AcceptChanges()
        '            Session("PreCosting") = odtPreCosting
        '            gvwPreCosting.DataSource = odtPreCosting
        '            gvwPreCosting.DataBind()
        '            pnlGrid.Update()
        '        End If
        '    End If
        'Else
        '    If Not Session("PreCosting") Is Nothing Then
        '        odtPreCosting = CType(Session("PreCosting"), DataTable)
        '    End If

        '    'Dim intLoop As Integer
        '    'For intLoop = cboDesignNo.Items.Count - 1 To 0 Step -1
        '    '    If cboDesignNo.Items(intLoop).Value <> -1 Then
        '    '        cboDesignNo.Items.RemoveAt(intLoop)
        '    '    End If
        '    'Next

        '    odtPreCosting.Rows.Clear()
        '    odtPreCosting.Columns.Clear()
        '    odtPreCosting.AcceptChanges()

        '    btnOpenPackingCost.Visible = False

        '    gvwPreCosting.DataSource = Nothing
        '    gvwPreCosting.DataBind()
        '    pnlGrid.Update()
        '    pnlDesign.Update()


        '    Session("Packings") = Nothing
        '    Session("PreCosting") = Nothing
        'End If

    End Sub

    Protected Sub cboDesignNo_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidDesignChange.ValueChanged 'cboDesignNo.SelectedIndexChanged
        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Dim dsRMCost As New DataSet
        Try
            usrctrlPartNumber.UsrCtrlText = hidBaseItemCode.Value
            usrctrlPartNumber.UsrCtrlValue = hidBaseItemID.Value
            usrctrlPartNumber.UsrCtrl_AcceptChanges()

            strErrMsg = ""


            If cboDesignNo.SelectedValue <> "-1" Then
                ArSQL.Add("SP_02223_S_GetRawMaterialTotCost")
                ArParam.Add(dbac.fn_concat("DesignID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, cboDesignNo.SelectedValue, 1) & dbac.fn_concat("PreCostingDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtDate.Text, 0))
                ArTblNm.Add("RMCost")

                dsRMCost = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

                If Not dsRMCost Is Nothing Then
                    'Checking whether Cost is available for every Raw Material.
                    Dim intLoop As Integer
                    For intLoop = 0 To dsRMCost.Tables("RMCost1").Rows.Count - 1
                        If fnIIsDBNull(dsRMCost.Tables("RMCost1").Rows(intLoop)("RawMaterialCost"), 0) = 0 Then
                            strErrMsg &= " * Raw Material Cost<BR>"
                            Exit For
                        End If
                    Next

                    If dsRMCost.Tables("RMCost").Rows.Count > 0 Then
                        With dsRMCost.Tables("RMCost")

                            hidDesignDate.Value = .Rows(0)("Date")

                            txtDesignUOM.Text = .Rows(0)("DesignUOM")
                            hidDesignUOMID.Value = .Rows(0)("DesignUOMID")
                            ''lblDesignUOM.Text = .Rows(0)("DesignUOM")
                            pnlDesignUOM.Update()

                            txtRawMaterialCost.Text = Format(Val(.Rows(0)("RMCost")), "0.00")
                            If Not IsDBNull(.Rows(0)("ProcessLossPercent")) Then
                                txtProcessLossPercent.Text = Format(Val(.Rows(0)("ProcessLossPercent")), "0.00")
                                txtPLPercentValue.Text = Format(Val(txtRawMaterialCost.Text.Trim) * (Val(txtProcessLossPercent.Text.Trim) / 100), "0.00")
                            End If

                            If Not IsDBNull(.Rows(0)("DirectExpenses")) Then
                                txtDirectExpenses.Text = Format(Val(.Rows(0)("DirectExpenses")), "0.00")
                                txtDirectExpensesValue.Text = Val(txtTargetQty.Text.Trim) * Val(txtDirectExpenses.Text.Trim)
                            End If

                            If Not IsDBNull(.Rows(0)("TargetQty")) Then
                                txtTargetQty.Text = Format(Val(.Rows(0)("TargetQty")), "0.00")
                                hidTransTargetQty.Value = Format(Val(.Rows(0)("Trans_DesignQuantity")), "0.00")
                                txtDirectExpensesValue.Text = Format(Val(txtTargetQty.Text.Trim) * Val(txtDirectExpenses.Text.Trim), "0.00")
                            End If
                            txtGrandTotal.Text = Format(Val(txtRawMaterialCost.Text.Trim) + Val(txtPLPercentValue.Text.Trim) + Val(txtDirectExpensesValue.Text.Trim), "0.00")
                            ''txtProductCostPerUnit.Text = Format(Val(txtGrandTotal.Text.Trim) / Val(txtTargetQty.Text.Trim), "0.00")

                            ''lblBaseUOM.Text = hidBaseItemUOMName.Value
                            ''txtDesignSPGravity.Text = fnIIsDBNull(.Rows(0)("DesignSPGravity"))

                            If hidBaseItemUOMID.Value <> hidDesignUOMID.Value Then
                                Dim strConvUOMResult As String = ""
                                Dim strSplit() As String
                                Dim cSL As New SearchList
                                If hidDesignUOMID.Value = Enum_UOMs.uKgs Then
                                    'strConvUOMResult = cSL.GetConvUOMResult(1, 0, Val(txtProductCostPerUnit.Text), Val(txtDesignSPGravity.Text))
                                ElseIf hidDesignUOMID.Value = Enum_UOMs.uLtrs Then
                                    'strConvUOMResult = cSL.GetConvUOMResult(2, 0, Val(txtProductCostPerUnit.Text), Val(txtDesignSPGravity.Text))
                                End If

                                strSplit = Split(strConvUOMResult, "^")
                                If strSplit.Length > 1 Then
                                    ' txtProductCostPerBaseUOM.Text = Format(Val(strSplit(1)), "0.00")
                                End If
                            Else
                                ' txtProductCostPerBaseUOM.Text = txtProductCostPerUnit.Text
                            End If

                            btnOpenRawMaterialCost.Visible = True

                            ''pnlDesignSPGravity.Update()
                            pnlRMCost.Update()
                            pnlTargetQty.Update()
                        End With

                        'sbCalculateCosting()
                        'hidLoadDesignNos_ValueChanged(sender, e)
                    End If

                    Session("RawMaterialCost") = dsRMCost.Tables("RMCost1")
                    gvwRawMetrialCost.DataSource = dsRMCost.Tables("RMCost1")
                    gvwRawMetrialCost.DataBind()
                    pnlRMC.Update()
                End If
            Else
                sbClear()
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PRECOSTING, "", "", 1, ex.Message)
        End Try
    End Sub

    'Private Sub sbCalculateCosting()
    '    Dim ArSQL As ArrayList = New ArrayList()
    '    Dim ArParam As ArrayList = New ArrayList()
    '    Dim ArTblNm As ArrayList = New ArrayList()
    '    Dim dsPackingCost As DataSet
    '    Dim strParam As String = ""

    '    Dim drRow1, drRow2, drRow3, drRow4, drRow5, drRow6, drRow7, drRow8, drRow9, drRow10, drRow11, drRow12 As DataRow
    '    Dim dsPackings As New DataSet
    '    Dim intLoop As Integer
    '    Dim strColumName As String

    '    usrctrlPartNumber.UsrCtrlText = hidBaseItemCode.Value
    '    usrctrlPartNumber.UsrCtrlValue = hidBaseItemID.Value
    '    usrctrlPartNumber.UsrCtrl_AcceptChanges()

    '    If Not Session("PreCosting") Is Nothing Then
    '        odtPreCosting = CType(Session("PreCosting"), DataTable)

    '        If odtPreCosting.Rows.Count = 0 Then Exit Sub

    '        ArSQL.Add("SP_02225_S_PackingCost")
    '        strParam = dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, usrctrlPartNumber.UsrCtrlText, 1)
    '        strParam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, txtDate.Text, 0)
    '        ArParam.Add(strParam)
    '        ArTblNm.Add("PackingCost")

    '        dsPackingCost = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

    '        drRow1 = fnReturnSelectRow(odtPreCosting, Enum_PreCostingRowIDs.pcrListPrice)
    '        drRow2 = fnReturnSelectRow(odtPreCosting, Enum_PreCostingRowIDs.pcrMRP)
    '        drRow3 = fnReturnSelectRow(odtPreCosting, Enum_PreCostingRowIDs.pcrAbbidavit)
    '        drRow4 = fnReturnSelectRow(odtPreCosting, Enum_PreCostingRowIDs.pcrAssessableValue)
    '        drRow5 = fnReturnSelectRow(odtPreCosting, Enum_PreCostingRowIDs.pcrProductCost)
    '        drRow6 = fnReturnSelectRow(odtPreCosting, Enum_PreCostingRowIDs.pcrPackingCost)
    '        drRow7 = fnReturnSelectRow(odtPreCosting, Enum_PreCostingRowIDs.pcrExciseDuty)
    '        drRow8 = fnReturnSelectRow(odtPreCosting, Enum_PreCostingRowIDs.pcrIndirectExpenses)
    '        drRow9 = fnReturnSelectRow(odtPreCosting, Enum_PreCostingRowIDs.pcrNettCost)
    '        drRow10 = fnReturnSelectRow(odtPreCosting, Enum_PreCostingRowIDs.pcrMargin)
    '        drRow11 = fnReturnSelectRow(odtPreCosting, Enum_PreCostingRowIDs.pcrMarginPercent)
    '        drRow12 = fnReturnSelectRow(odtPreCosting, Enum_PreCostingRowIDs.pcrIndirectExpensesPercent)

    '        If Not Session("Packings") Is Nothing Then
    '            dsPackings = CType(Session("Packings"), DataSet)
    '            If Not dsPackings Is Nothing Then
    '                Dim bolIsAbbidavit, bolIsListPrice As Boolean
    '                For intLoop = 0 To dsPackings.Tables("Packings").Rows.Count - 1
    '                    Dim sngExciseDuty As Single = 0
    '                    strColumName = dsPackings.Tables("Packings").Rows(intLoop)("ItemID")
    '                    'drRow5(strColumName) = Format(Val(fnIIsDBNull(dsPackings.Tables("Packings").Rows(intLoop)("Packing"))) * Val(txtProductCostPerBaseUOM.Text.Trim), "0.00")
    '                    drRow5(strColumName) = Format(Val(fnIIsDBNull(dsPackings.Tables("Packings").Rows(intLoop)("Packing"))), "0.00")

    '                    If Not dsPackingCost Is Nothing Then
    '                        Dim dvPackingCost As DataView = dsPackingCost.Tables("PackingCost").DefaultView
    '                        dvPackingCost.RowFilter = "ItemID = '" & dsPackings.Tables("Packings").Rows(intLoop)("ItemID") & "'"
    '                        If dvPackingCost.Count > 0 Then
    '                            drRow6(strColumName) = Format(dvPackingCost(0)("PackingCost"), "0.00")
    '                        Else
    '                            strErrMsg &= " * Packing Material Not available for Packing " & dsPackings.Tables("Packings").Rows(intLoop)("PackingHeader") & "<BR>"
    '                        End If

    '                        btnOpenPackingCost.Visible = True
    '                        Session("PackingMaterialCost") = dsPackingCost.Tables("PackingCost1")

    '                        strLastPkgPartNo = ""

    '                        gvwPackingMetrialCost.DataSource = dsPackingCost.Tables("PackingCost1")
    '                        gvwPackingMetrialCost.DataBind()
    '                        pnlPMC.Update()
    '                    End If

    '                    sngExciseDuty = fnReturnPercentValue(Val(fnIIsDBNull(drRow4(strColumName))), Val(hidExciseDuty.Value.Trim))
    '                    drRow7(strColumName) = Format(sngExciseDuty + fnReturnPercentValue(sngExciseDuty, Val(hidEdCess.Value.Trim)) + fnReturnPercentValue(sngExciseDuty, Val(hidHSecCess.Value.Trim)), "0.00")

    '                    drRow8(strColumName) = Format(fnReturnPercentValue(Val(fnIIsDBNull(drRow5(strColumName))) + Val(fnIIsDBNull(drRow6(strColumName))) + Val(fnIIsDBNull(drRow7(strColumName))), Val(fnIIsDBNull(drRow12(strColumName)))), "0.00")
    '                    drRow9(strColumName) = Format(Val(fnIIsDBNull(drRow5(strColumName))) + Val(fnIIsDBNull(drRow6(strColumName))) + Val(fnIIsDBNull(drRow7(strColumName))) + Val(fnIIsDBNull(drRow8(strColumName))), "0.00")
    '                    drRow10(strColumName) = Format(Val(fnIIsDBNull(drRow1(strColumName))) - Val(fnIIsDBNull(drRow9(strColumName))), "0.00")
    '                    drRow11(strColumName) = Format(Val(fnIIsDBNull(drRow10(strColumName))) / (Val(fnIIsDBNull(drRow1(strColumName))) / 100), "0.00")

    '                    If fnIIsDBNull(drRow3(strColumName), 0) = 0 Then
    '                        bolIsAbbidavit = True
    '                    End If

    '                    If fnIIsDBNull(drRow1(strColumName), 0) = 0 Then
    '                        bolIsListPrice = True
    '                    End If
    '                Next

    '                If bolIsAbbidavit Then strErrMsg &= " * Abbidavit Percent<BR>"
    '                If bolIsListPrice Then strErrMsg &= " * List Price<BR>"


    '                'Checking whether Cost is available for every Packing Material.
    '                Dim intPCLoop As Integer
    '                For intPCLoop = 0 To dsPackingCost.Tables("PackingCost1").Rows.Count - 1
    '                    If fnIIsDBNull(dsPackingCost.Tables("PackingCost1").Rows(intPCLoop)("PackingCost"), 0) = 0 Then
    '                        strErrMsg &= " * Packing Material Cost<BR>"
    '                        Exit For
    '                    End If
    '                Next
    '            End If
    '        End If

    '        If strErrMsg <> "" Then
    '            Dim btnAdd As HtmlInputButton = CType(Me.AMDVC.FindControl("btnAdd"), HtmlInputButton)
    '            btnAdd.Disabled = True
    '            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerHtml = "Need details for the following <BR>" & strErrMsg
    '        Else
    '            Dim btnAdd As HtmlInputButton = CType(Me.AMDVC.FindControl("btnAdd"), HtmlInputButton)
    '            btnAdd.Disabled = False
    '        End If
    '        UpdatePanelCtrl.Update()

    '        odtPreCosting.AcceptChanges()
    '        Session("PreCosting") = odtPreCosting
    '        gvwPreCosting.DataSource = odtPreCosting
    '        gvwPreCosting.DataBind()
    '        pnlGrid.Update()
    '    End If
    'End Sub

    Private Function fnReturnSelectRow(ByRef dtDataTable As DataTable, ByVal enmPreCostingRowID As Enum_PreCostingRowIDs) As DataRow
        Dim drRow() As DataRow
        drRow = dtDataTable.Select("RowID = " & enmPreCostingRowID)
        Return drRow(0)
    End Function

    Public Sub sessionclear(ByVal sender As Object, ByVal e As EventArgs) Handles hidSessclr.ValueChanged
        Try
            Session("PreCostingflag") = Nothing
            Session("PackingMaterialCost") = Nothing
            Session("RawMaterialCost") = Nothing

            'HttpContext.Current.Session("SessPDesignID") = Nothing
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)

            hidmode.Value = "0"
            hidid.Value = "0"

            strErrMsg = ""

            'If Not Session("PreCosting") Is Nothing Then
            '    odtPreCosting = CType(Session("PreCosting"), DataTable)
            '    odtPreCosting.Rows.Clear()
            '    odtPreCosting.Columns.Clear()
            '    Session("PreCosting") = odtPreCosting
            'End If

            btnShowAllDesigns.Text = "Show InActive"
            btnShowAllDesigns.Enabled = True
            btnGoProductDesign.Visible = True
            btnGoProductDesign.Enabled = True
            btnPDRefresh.Enabled = True
            btnPDRefresh.Visible = True

            'pnlDesignNos.Style.Add("display", "table-cell")
            'pnlTxtDesignNos.Style.Add("display", "none")

            Dim intLoop As Integer
            For intLoop = cboDesignNo.Items.Count - 1 To 0 Step -1
                If cboDesignNo.Items(intLoop).Value <> -1 Then
                    cboDesignNo.Items.RemoveAt(intLoop)
                End If
            Next
            cboDesignNo.Enabled = True
            pnlDesign.Update()

            chkIsApproved.Checked = False
            If hidreateoverride.Value = "1" Then chkIsApproved.Enabled = True
            uplApproved.Update()

            txtProcessLossPercent.Enabled = True
            txtDirectExpenses.Enabled = True
            txtInDirectExpenses.Enabled = True

            usrctrlPartNumber.UsrCtrlEnabled = True
            usrctrlPartNumber.UsrCtrl_AcceptChanges()


            btnOpenRawMaterialCost.Visible = False
            btnOpenPackingCost.Visible = False
            ''lblBaseUOM.Text = ""
            ''lblDesignUOM.Text = ""
            pnlRMCost.Update()

            gvwPreCosting.DataSource = Nothing
            gvwPreCosting.DataBind()
            pnlGrid.Update()

            gvwPackingMetrialCost.DataSource = Nothing
            gvwPackingMetrialCost.DataBind()
            pnlPMC.Update()

            gvwRawMetrialCost.DataSource = Nothing
            gvwRawMetrialCost.DataBind()
            pnlRMC.Update()

            Dim btnAdd As HtmlInputButton = CType(Me.AMDVC.FindControl("btnAdd"), HtmlInputButton)
            btnAdd.Disabled = False
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ""
            UpdatePanelCtrl.Update()
            hidmode.Value = "0"
            pnlhid.Update()

            Dim txtPartNumber As TextBox = CType(usrctrlPartNumber.FindControl("txtSearch"), TextBox)
            ScriptManager1.SetFocus(txtPartNumber)
            pnlPartNumber.Update()

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub hidPLDRChange_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidPLDRChange.ValueChanged
        'sbCalculateCosting()
    End Sub

    Public Sub sbBaseItemClear(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidBaseItemClear.ValueChanged
        sbClear()
    End Sub

    Protected Sub hidInDirExpensesChange_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidInDirExpensesChange.ValueChanged
        Dim dsPackings As DataSet
        Dim intLoop As Integer
        Try
            If txtInDirectExpenses.Text.Trim <> "" Then
                If Not Session("PreCosting") Is Nothing Then
                    odtPreCosting = CType(Session("PreCosting"), DataTable)

                    Dim drRow12 As DataRow
                    drRow12 = fnReturnSelectRow(odtPreCosting, Enum_PreCostingRowIDs.pcrIndirectExpensesPercent)

                    If Not Session("Packings") Is Nothing Then
                        dsPackings = CType(Session("Packings"), DataSet)

                        For intLoop = 0 To dsPackings.Tables("Packings").Rows.Count - 1
                            drRow12(CStr(dsPackings.Tables("Packings").Rows(intLoop)("ItemID"))) = txtInDirectExpenses.Text
                        Next
                    End If

                    odtPreCosting.AcceptChanges()
                    Session("PreCosting") = odtPreCosting
                    gvwPreCosting.DataSource = odtPreCosting
                    gvwPreCosting.DataBind()
                    pnlGrid.Update()
                End If
                'sbCalculateCosting()
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub btnShowAllDesigns_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnShowAllDesigns.Click
        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Dim dsDesignNos As New DataSet
        Try
            usrctrlPartNumber.UsrCtrlText = hidBaseItemCode.Value
            usrctrlPartNumber.UsrCtrlValue = hidBaseItemID.Value
            usrctrlPartNumber.UsrCtrl_AcceptChanges()

            strParam = dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, usrctrlPartNumber.UsrCtrlValue, 1)
            If btnShowAllDesigns.Text.ToLower = "Show InActive".ToLower Then
                btnShowAllDesigns.Text = "Hide InActive"
                strParam &= dbac.fn_concat("IsActive", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, "", 0)
            Else
                strParam &= dbac.fn_concat("IsActive", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 0)
                btnShowAllDesigns.Text = "Show InActive"
            End If

            ArSQL.Add("SP_02222_S_ProductDesignNos")
            ArParam.Add(strParam)
            ArTblNm.Add("DesignNos")

            dsDesignNos = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            If Not dsDesignNos Is Nothing Then
                dbac.sb_SelectInAssign_SI(cboDesignNo, "DesignNo", "DesignID", dsDesignNos.Tables("DesignNos"))
                pnlDesign.Update()
                If cboDesignNo.SelectedValue <> -1 Then
                    cboDesignNo_SelectedIndexChanged(sender, e)
                Else
                    sbClear()
                End If
            End If

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub gvwPackingMetrialCost_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwPackingMetrialCost.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.DataRow Then
                If strLastPkgPartNo <> e.Row.Cells(0).Text Then
                    strLastPkgPartNo = e.Row.Cells(0).Text
                Else
                    e.Row.Cells(0).Text = ""
                    e.Row.Cells(1).Text = ""
                End If
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub btnRMCClose_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnRMCClose.Click
        Dim intI As Integer
        Dim DecRawMCost As Decimal = 0.0
        hidClose.Value = "1"
        If Not Session("RawMaterialCost") Is Nothing Then
            Dim dtRawCost As DataTable = CType(HttpContext.Current.Session("RawMaterialCost"), DataTable)
            If gvwRawMetrialCost.Rows.Count > 0 Then
                For intI = 0 To gvwRawMetrialCost.Rows.Count - 1
                    Dim txtRate As TextBox = CType(gvwRawMetrialCost.Rows(intI).FindControl("txtRate"), TextBox)
                    If CInt(dtRawCost.Rows(intI)("ID")) = CInt(gvwRawMetrialCost.Rows(intI).Cells(0).Text) Then
                        dtRawCost.Rows(intI)("Trans_Rate") = Format(CDec(txtRate.Text), "F")

                        dtRawCost.Rows(intI)("Rate") = Format(CDec(txtRate.Text), "F")
                        dtRawCost.Rows(intI)("RawMaterialCost") = Format(CDec(dtRawCost.Rows(intI)("Trans_Quantity")) * CDec(txtRate.Text), "F")
                        DecRawMCost = DecRawMCost + (CDec(dtRawCost.Rows(intI)("Trans_Quantity")) * CDec(txtRate.Text))
                    End If
                Next
                dtRawCost.AcceptChanges()
            End If
            Session("RawMaterialCost") = dtRawCost
            gvwRawMetrialCost.DataSource = dtRawCost
            gvwRawMetrialCost.DataBind()
            txtRawMaterialCost.Text = Format(DecRawMCost, "F")
            txtPLPercentValue.Text = CDec(txtRawMaterialCost.Text) * (CDec(txtProcessLossPercent.Text) / 100)

            txtGrandTotal.Text = CDec(txtRawMaterialCost.Text) + CDec(txtPLPercentValue.Text) + CDec(txtDirectExpensesValue.Text) + CDec(txtConsumableCost.Text) + CDec(txtOtherExpenses.Text)
            txtInDEAmount.Text = ((CDec(txtGrandTotal.Text) + CDec(txtPackingCost.Text)) * CDec(txtInDirectExpenses.Text)) / 100
            txtNettCost.Text = CDec(txtGrandTotal.Text) + CDec(txtPackingCost.Text) + CDec(txtInDEAmount.Text)
            If CDec(txtListPrice.Text) > 0 Then
                txtMarginValue.Text = CDec(txtListPrice.Text) - CDec(txtNettCost.Text)
                txtMargin.Text = CDec(txtMarginValue.Text) / CDec(txtListPrice.Text) * 100
            Else
                txtMarginValue.Text = 0.0
                txtMargin.Text = 0.0
            End If
            
            pnlRMCost.Update()
        End If
        Dim strMsg = ""


        If gvwRawMetrialCost.Rows.Count > 0 Then
            For intI = 0 To gvwRawMetrialCost.Rows.Count - 1
                Dim txtRate As TextBox = CType(gvwRawMetrialCost.Rows(intI).FindControl("txtRate"), TextBox)
                If CDec(txtRate.Text) <= 0 Then
                    strMsg = "Need details for the following <BR> * Raw Material Cost"
                    Exit For
                End If
            Next
        End If
        txtConsumableCost.Text = Format(CDec(txtConsumableCost.Text), "F")
        txtOtherExpenses.Text = Format(CDec(txtOtherExpenses.Text), "F")
        txtGrandTotal.Text = Format(CDec(txtGrandTotal.Text), "F")
        txtPackingCost.Text = Format(CDec(txtPackingCost.Text), "F")
        txtInDEAmount.Text = Format(CDec(txtInDEAmount.Text), "F")
        txtNettCost.Text = Format(CDec(txtNettCost.Text), "F")
        txtListPrice.Text = Format(CDec(txtListPrice.Text), "F")
        txtMarginValue.Text = Format(CDec(txtMarginValue.Text), "F")
        txtMargin.Text = Format(CDec(txtMargin.Text), "F")

        If strMsg = "" Then
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerHtml = ""
            Dim btnAdd As HtmlInputButton = CType(Me.AMDVC.FindControl("btnAdd"), HtmlInputButton)
            btnAdd.Disabled = False
            'update btn disable for raw material cost 0 Umai 11-Dec-2014
            Dim btnUpdate As HtmlInputButton = CType(Me.AMDVC.FindControl("btnMod"), HtmlInputButton)
            btnUpdate.Disabled = False
        Else
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerHtml = strMsg.ToString
            Dim btnAdd As HtmlInputButton = CType(Me.AMDVC.FindControl("btnAdd"), HtmlInputButton)
            btnAdd.Disabled = True
            'update btn disable for raw material cost 0 Umai 11-Dec-2014
            Dim btnUpdate As HtmlInputButton = CType(Me.AMDVC.FindControl("btnMod"), HtmlInputButton)
            btnUpdate.Disabled = True
        End If
        UpdatePanelCtrl.Update()
        pnlhid.Update()
    End Sub

End Class
