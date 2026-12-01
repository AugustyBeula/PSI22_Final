Imports Microsoft.VisualBasic
Imports System.Data
Public Class Grid_SalesOrder
    Implements ITIdeaGRIDEvents
    Dim dbac As New DBAccess.DBAccess
    Dim ParentObj As Object
    Dim objSL As Object
    Dim lblerrmsg1 As Label
    Dim usrctrThirdLevel As New UserControl
    Dim usrctrlSecondLevel As New usrctrl_IdeaGridVer21
    Dim lblerrmsg As Label
    Dim objGridGen As New GridGen

    Dim hidGrandTotal As HiddenField

    Public Sub AfterColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate

    End Sub
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    End Sub
    Public Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim dt As New DataTable
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            ' dt = CType(HttpContext.Current.Session("SessSI" + "_" + GID), DataTable)
            dt = CType(HttpContext.Current.Session("SessSO" + "_" + GID), DataTable)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow



            'Dim btn_Item As Button = CType(headerRow.FindControl("btn_Item"), Button)
            Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
            Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)

            Dim txt_FixedRate As TextBox = CType(headerRow.FindControl("txt_FixedRate"), TextBox)

            Dim ID As String = HttpContext.Current.Request.QueryString("ID")
            If Not ID Is Nothing Then
                If (ID <> "0") Then
                    Dim ds As DataSet
                    Dim dTSOC As DataTable
                    Dim astrData As New ArrayList
                    Dim astrSql As New ArrayList
                    Dim astrNme As New ArrayList
                    Dim strParam As String

                    strParam = dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ID, 1)
                    strParam &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 0)

                    astrData.Add(strParam)
                    astrSql.Add("SP_00424_S_tmSalesOrder")
                    astrNme.Add("SO")

                    ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                    If Not ds Is Nothing Then
                        dt = ds.Tables("SO1")
                        HttpContext.Current.Session("SessSO" + "_" + GID) = dt
                        usrctrlSecondLevel.GridViewDataBind("SessSO" + "_" + GID)
                        'objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)

                        If Not ds.Tables("SO3") Is Nothing Then
                            dTSOC = ds.Tables("SO3")
                        End If

                        If dTSOC.Rows.Count > 0 Then
                            HttpContext.Current.Session("SessConsolidateItemsPop" + "_" + GID) = dTSOC
                        End If

                    End If
                End If
            End If

            If (GVIdeaGrid.Rows.Count >= 1) Then
                usrctrlSecondLevel.GridHeader()
            End If

            Dim intIndex As Integer, bolAllowDelete As Boolean
            For intIndex = 0 To dt.Rows.Count - 1
                If Not IsDBNull(dt.Rows(intIndex)("AllowDeletion")) Then
                    If dt.Rows(intIndex)("AllowDeletion") > 0 Then
                        bolAllowDelete = False
                        Exit For
                    Else
                        bolAllowDelete = True
                    End If
                End If
            Next
            Dim amdvc As Object
            amdvc = ParentObj.Parent.FindControl("AMDVC")
            If bolAllowDelete = False Then
                Dim btnDelete As HtmlInputButton
                btnDelete = CType(amdvc.findcontrol("btnDel"), HtmlInputButton)
                btnDelete.Disabled = True
            End If

            ''Dim hidRightsRate As HiddenField
            ''hidRightsRate = amdvc.FindControl("hid_Rate")

            ''If (hidRightsRate.Value.ToLower = "y") Then
            ''    txt_Rate.Attributes.Remove("disabled")
            ''Else
            ''    txt_Rate.Attributes.Remove("disabled")
            ''    txt_Rate.Attributes.Add("disabled", True)
            ''End If
            Dim hidRightsRate As HiddenField
            hidRightsRate = CType(amdvc.FindControl("hid_Rights"), HiddenField)
            Dim strRights As String = hidRightsRate.Value
            Dim arRights = strRights.Split("_")

            If (arRights(6).ToLower = "y") Then
                'txt_Rate.Attributes.Remove("disabled")
                txt_FixedRate.Attributes.Remove("disabled")
            Else
                'txt_Rate.Attributes.Remove("disabled")
                'txt_Rate.Attributes.Add("disabled", True)
                txt_FixedRate.Attributes.Remove("disabled")
                txt_FixedRate.Attributes.Add("disabled", True)
            End If
            HideCol()
            objGridGen.sbSelectMaxUomScale("SessSO" + "_" + GID, usrctrThirdLevel)
            LoadTaxGrid()
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowAdd(ByVal intRowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowAdd
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
            objGridGen.sbSelectMaxUomScale("SessSO" + "_" + GID, usrctrThirdLevel)
            LoadTaxGrid()
            CalculateTotals()
            HideCol()
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessSO" + "_" + GID, usrctrThirdLevel)
        LoadTaxGrid()
        CalculateTotals()
        HideCol()
    End Sub

    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit
        CalculateTotals()
    End Sub

    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessSO" + "_" + GID, usrctrThirdLevel)
        LoadTaxGrid()
        CalculateTotals()
        HideCol()
    End Sub

    Public Sub BeforeColumnEdit(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit

    End Sub

    Public Sub BeforeColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate

    End Sub

    Public Sub BeforeRowAdd(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd
        Try
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)

            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtItemID As HiddenField = CType(headerRow.FindControl("txt_ItemID"), HiddenField)
            Dim dtAdhocSIN As DataTable = CType(HttpContext.Current.Session("SessSO" + "_" + GID), DataTable)
            Dim dr() As DataRow
            'dr = dtAdhocSIN.Select("ItemID=" & txtItemID.Value)
            'If (dr.Length >= 1) Then
            '    Cancel = False
            '    lblerrmsg.Text = "Item - Duplication"
            'End If

            'Umai 29-oct-2014 Avoid duplication
            Dim intIndex As Integer


            Dim cboAgainst As DropDownList = CType(ParentObj.Parent.FindControl("cmbAgainst"), DropDownList)
            Dim txt_Item_DetailId_Id As HiddenField = CType(headerRow.FindControl("txt_Item_DetailId_Id"), HiddenField)

            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If cboAgainst.SelectedValue = 1 Then
                    If GVIdeaGrid.Rows(intIndex).Cells(7).Text = txtItemID.Value Then
                        Cancel = False
                        lblerrmsg.Text = "Item - Duplication"
                        Exit For
                    End If
                Else
                    If GVIdeaGrid.Rows(intIndex).Cells(4).Text = txt_Item_DetailId_Id.Value Then
                        Cancel = False
                        lblerrmsg.Text = "Item - Duplication"
                        Exit For
                    End If
                End If
            Next

            Dim dtPop As New DataTable
            dtPop = CType(HttpContext.Current.Session("SessConsolidateItemsPop" + "_" + GID), DataTable)

            Dim txt_Consolidate As TextBox = CType(headerRow.FindControl("txt_Consolidate"), TextBox)

            If txt_Consolidate.Text = "1" Then
                If dtPop.Rows.Count > 0 Then
                    Dim dritem() As DataRow
                    dritem = dtPop.Select("ItemDetailID = " & CInt(txtItemID.Value) & " AND QuotationDetailID = " & CInt(txt_Item_DetailId_Id.Value))

                    If dritem.Length = 0 Then
                        Cancel = False
                        lblerrmsg.Text = "This item is consolidate item"
                    End If
                End If
            End If

            'For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
            '    If GVIdeaGrid.Rows(intIndex).Cells(3).Text = txtItemID.Value Then
            '        Cancel = False
            '        lblerrmsg.Text = "Item - Duplication"
            '        Exit For
            '    End If
            'Next
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowDelete(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        ''Cancel = True
        ''Dim dt As DataTable
        ''dt = CType(HttpContext.Current.Session("SessSO"), DataTable)
        ''If dt.Rows(intRow)("AllowDeletion") = 1 Then
        ''    Cancel = False
        ''End If
        Try

            Cancel = True

            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim strErrMsg As String = ""
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim dt As DataTable
            dt = CType(HttpContext.Current.Session("SessSO" + "_" + GID), DataTable)
            If dt.Rows(intRow)("AllowDeletion") = 4 Then
                Cancel = False
                strErrMsg = dt.Rows(intRow)("PartNumber") & " : " & "cannot be removed. WO,Invoice & Job Card already raised"
            ElseIf dt.Rows(intRow)("AllowDeletion") = 5 Then
                Cancel = False
                strErrMsg = dt.Rows(intRow)("PartNumber") & " : " & "cannot be removed. WO & Invoice already raised"
            ElseIf dt.Rows(intRow)("AllowDeletion") = 6 Then
                Cancel = False
                strErrMsg = dt.Rows(intRow)("PartNumber") & " : " & "cannot be removed. WO & Job Card already raised"
            ElseIf dt.Rows(intRow)("AllowDeletion") = 7 Then
                Cancel = False
                strErrMsg = dt.Rows(intRow)("PartNumber") & " : " & "cannot be removed. Invoice & Job Card already raised"
            ElseIf dt.Rows(intRow)("AllowDeletion") = 1 Then
                Cancel = False
                strErrMsg = dt.Rows(intRow)("PartNumber") & " : " & "cannot be removed. Invoice already raised"
            ElseIf dt.Rows(intRow)("AllowDeletion") = 2 Then
                Cancel = False
                strErrMsg = dt.Rows(intRow)("PartNumber") & " : " & "cannot be removed. WO already raised"
            ElseIf dt.Rows(intRow)("AllowDeletion") = 3 Then
                Cancel = False
                strErrMsg = dt.Rows(intRow)("PartNumber") & " : " & "cannot be removed. Job Card already raised"
            ElseIf dt.Rows(intRow)("AllowDeletion") = 8 Then
                Cancel = False
                strErrMsg = dt.Rows(intRow)("PartNumber") & " : " & "cannot be removed. Proforma Invoice already raised"
            End If

            Dim dtPOP As DataTable
            'Dim dtSC As DataTable
            'dtSC = CType(HttpContext.Current.Session("SessConsolidateItemDetails"), DataTable)
            dtPOP = CType(HttpContext.Current.Session("SessConsolidateItemsPop" + "_" + GID), DataTable)

            Dim strConsItemID As String = ""
            strConsItemID = HttpContext.Current.Session("SessConsolidateItemDetailsID" + "_" + GID)

            If strErrMsg = "" Then
                If Not dtPOP Is Nothing Then
                    If dtPOP.Rows.Count > 0 Then
                        For inti = dtPOP.Rows.Count - 1 To 0 Step -1
                            If (dtPOP.Rows(inti)("ItemDetailID") = dt.Rows(intRow)("ItemId")) And (dtPOP.Rows(inti)("QuotationDetailID") = dt.Rows(intRow)("Item_DetailId_id")) Then

                                If dtPOP.Rows(inti)("ConsolidateItemID") > "0" Then
                                    If strConsItemID = "" Then
                                        strConsItemID = CType(dtPOP.Rows(inti)("ConsolidateItemID"), String)
                                    Else
                                        strConsItemID &= "," & CType(dtPOP.Rows(inti)("ConsolidateItemID"), String)
                                    End If
                                    HttpContext.Current.Session("SessConsolidateItemDetailsID" + "_" + GID) = strConsItemID
                                End If

                                dtPOP.Rows(inti).Delete()
                                'Exit For
                            End If
                        Next
                        dtPOP.AcceptChanges()
                        HttpContext.Current.Session("SessConsolidateItemsPop" + "_" + GID) = dtPOP
                    End If
                End If
            End If

            lblerrmsg.Text = strErrMsg
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowEdit(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Try
            Cancel = True
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim hidRightsRate As HiddenField
            Dim txt_Rate As TextBox
            Dim txt_Qty As TextBox
            'Dim btn_Item As Button
            Dim amdvc As Object
            amdvc = ParentObj.Parent.FindControl("AMDVC")
            hidRightsRate = amdvc.FindControl("hid_Rate")
            txt_Rate = CType(headerRow.FindControl("txt_Rate"), TextBox)
            txt_Qty = CType(headerRow.FindControl("txt_Qty"), TextBox)
            'btn_Item = CType(headerRow.FindControl("btn_Item"), Button)

            Dim txt_FixedRate As TextBox = CType(headerRow.FindControl("txt_FixedRate"), TextBox)

            'btn_Item.Enabled = False
            If (hidRightsRate.Value.ToLower = "y") Then
            Else
                'txt_Rate.Attributes.Remove("disabled")
                'txt_Rate.Attributes.Add("disabled", True)
                txt_FixedRate.Attributes.Remove("disabled")
                txt_FixedRate.Attributes.Add("disabled", True)
            End If
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim dtAdhocID As DataTable = CType(HttpContext.Current.Session("SessSO" + "_" + GID), DataTable)

            If dtAdhocID.Rows(intRow)("IsService") = 1 Then
                'txt_Qty.Attributes.Add("disabled", True)
            Else
                txt_Qty.Attributes.Add("disabled", False)
                txt_Qty.Attributes.Remove("disabled")
            End If
            objGridGen.sb_FocusTxt("txt_Qty", ParentObj, usrctrlSecondLevel)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowUpdate(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate
        Cancel = True
    End Sub

    Public Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessSO" + "_" + GID, usrctrThirdLevel)
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        'Dim btn_Item As Button
        'btn_Item = CType(headerRow.FindControl("btn_Item"), Button)
        'btn_Item.Enabled = True
    End Sub

    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm '
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Return "SessSO" + "_" + GID
    End Function

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)

    End Sub

    Sub GridFill() Implements ITIdeaGRIDEvents.GridFill
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessSO" + "_" + GID, usrctrThirdLevel)
        HideCol()
        LoadTaxGrid()
    End Sub

    Public Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown

    End Sub

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim cboAgainst As DropDownList = CType(ParentObj.Parent.FindControl("cmbAgainst"), DropDownList)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_ConsolidateButton As TextBox = CType(headerRow.FindControl("txt_ConsolidateButton"), TextBox)

            txt_ConsolidateButton.Style.Add("display", "none")

            If (cboAgainst.SelectedValue = 1) Then
                GVIdeaGrid.Columns(1).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(1).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(1).FooterStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(3).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(3).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(3).FooterStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(5).HeaderStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(5).ItemStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(5).FooterStyle.CssClass = "viscol"
            Else
                GVIdeaGrid.Columns(1).HeaderStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(1).ItemStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(1).FooterStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(3).HeaderStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(3).ItemStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(3).FooterStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(5).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(5).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(5).FooterStyle.CssClass = "hiddencol"
            End If

            '''''''VIGNESHKANNAN  FOR CONSOLIDATE DROPDOWN & SUMMARY'''''''
            Dim txt_Consolidate As TextBox = CType(headerRow.FindControl("txt_Consolidate"), TextBox)
            Dim uplconsodrpdwn As UpdatePanel = CType(ParentObj.Parent.FindControl("uplconsodrpdwn"), UpdatePanel)
            Dim pnlconsodrpdwn As Panel = CType(ParentObj.Parent.FindControl("pnlconsodrpdwn"), Panel)
            Dim drpconsodrpdwn As DropDownList = CType(ParentObj.Parent.FindControl("drpconsodrpdwn"), DropDownList)
            Dim GVconsolidateSummary As GridView = CType(ParentObj.Parent.FindControl("gvconsolidatesummary"), GridView)
            Dim uplconsolidatesummary As UpdatePanel = CType(ParentObj.Parent.FindControl("uplconsolidatesummary"), UpdatePanel)
            Dim pnlconsolidatesummary As Panel = CType(ParentObj.Parent.FindControl("pnlconsolidatesummary"), Panel)
            Dim hidconsodrpdwnvalue As HiddenField = CType(ParentObj.Parent.FindControl("hidconsodrpdwnvalue"), HiddenField)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            If Not HttpContext.Current.Session("SessSO" + "_" + GID) Is Nothing Then
                Dim dt As New DataTable
                dt = CType(HttpContext.Current.Session("SessSO" + "_" + GID), DataTable)
                If Not dt Is Nothing Then
                    If dt.Rows.Count > 0 Then
                        drpconsodrpdwn.Items.Clear()
                        For RCount As Integer = 0 To dt.Rows.Count - 1
                            If (cboAgainst.SelectedValue = 1) Then
                                If Not IsDBNull(dt.Rows(RCount)("partNumber")) Then
                                    Dim lstConSO As New ListItem(dt.Rows(RCount)("partNumber"), RCount)
                                    If dt.Rows(RCount)("Consolidate") = "1" Then
                                        drpconsodrpdwn.Items.Add(lstConSO)
                                    End If
                                End If
                            Else
                                If Not IsDBNull(dt.Rows(RCount)("Item_DetailId")) Then
                                    Dim lstConSO As New ListItem(dt.Rows(RCount)("Item_DetailId"), RCount)
                                    If dt.Rows(RCount)("Consolidate") = "1" Then
                                        drpconsodrpdwn.Items.Add(lstConSO)
                                    End If
                                End If
                            End If

                        Next
                    End If
                End If
            End If
            If drpconsodrpdwn.Items.Count > 0 Then
                pnlconsodrpdwn.Style.Add("Display", "table-cell")
                drpconsodrpdwn.Items.Insert("0", "Select")
                If drpconsodrpdwn.Items.Count = 2 Then
                    pnlconsolidatesummary.Style.Add("Display", "table-cell")
                    drpconsodrpdwn.SelectedIndex = 1
                    hidconsodrpdwnvalue.Value = 1
                    If Not HttpContext.Current.Session("SessConsolidateItemsPop" + "_" + GID) Is Nothing Then
                        Dim dtconsosummary As New DataTable
                        'dtconsosummary = CType(HttpContext.Current.Session("SessConsolidateItemDetails"), DataTable)
                        dtconsosummary = CType(HttpContext.Current.Session("SessConsolidateItemsPop" + "_" + GID), DataTable)
                        If dtconsosummary.Rows.Count > 0 Then
                            For Each RW As DataRow In dtconsosummary.Rows
                                Dim uomscale As Integer = CInt(RW("uomscale"))
                                RW("Qty") = Convert.ToDouble(RW("Qty")).ToString("N" & uomscale)
                            Next
                        End If
                        dtconsosummary.AcceptChanges()
                        GVconsolidateSummary.DataSource = dtconsosummary
                        GVconsolidateSummary.DataBind()
                    Else
                        drpconsodrpdwn.SelectedIndex = "0"
                        pnlconsolidatesummary.Style.Add("Display", "none")
                    End If
                Else
                    If hidconsodrpdwnvalue.Value <> "0" And hidconsodrpdwnvalue.Value <> "" Then
                        drpconsodrpdwn.SelectedIndex = hidconsodrpdwnvalue.Value
                    End If
                    'GVconsolidateSummary.DataSource = ""
                    'GVconsolidateSummary.DataBind()
                    'pnlconsolidatesummary.Style.Add("Display", "none")

                End If

            Else
                GVconsolidateSummary.DataSource = ""
                GVconsolidateSummary.DataBind()
                pnlconsolidatesummary.Style.Add("Display", "none")
                pnlconsodrpdwn.Style.Add("Display", "none")
            End If

            If drpconsodrpdwn.SelectedIndex = "0" Then
                pnlconsolidatesummary.Style.Add("Display", "none")
            End If

            uplconsolidatesummary.Update()
            uplconsodrpdwn.Update()
            '''''''VIGNESHKANNAN  FOR CONSOLIDATE DROPDOWN & SUMMARY'''''''
        Catch ex As Exception

        End Try
    End Sub
    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub


    'Public Sub CalculateTotals()

    '    Try

    '        Dim dbltotothamt As Double, totalamt As Double, j As Integer
    '        Dim Dvaq As DataView


    '        If Not HttpContext.Current.Session("SessSO") Is Nothing Then
    '            Dim dt As New DataTable
    '            dt = CType(HttpContext.Current.Session("SessSO"), DataTable)
    '            If Not dt Is Nothing Then
    '                If dt.Rows.Count > 0 Then
    '                    Dvaq = dt.DefaultView
    '                    Dvaq.RowFilter = "ICURRENT_AMD<>'D'" ' AND ICURRENT_AMD<>'X'"
    '                    For j = 0 To Dvaq.Count - 1
    '                        If Not IsDBNull(Dvaq(j)("Amount")) Then
    '                            totalamt += Dvaq(j)("Amount")
    '                        End If
    '                    Next
    '                End If
    '            End If
    '        End If

    '        Dim hidGrandTotalAmount As HiddenField = CType(ParentObj.Parent.FindControl("hidGrandTotalAmount"), HiddenField)
    '        Dim lblGrandTotalAmount As Label = CType(ParentObj.Parent.FindControl("lblGrandTotalAmount"), Label)
    '        Dim pnlHidden As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlHidden"), UpdatePanel)

    '        hidGrandTotalAmount.Value = totalamt
    '        lblGrandTotalAmount.Text = hidGrandTotalAmount.Value
    '        pnlHidden.Update()
    '    Catch ex As Exception
    '        lblerrmsg1.Text = ex.Message
    '    End Try
    'End Sub

    Sub LoadTaxGrid()

        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim dtPurBill As New DataTable
            dtPurBill = CType(HttpContext.Current.Session("SessSO" + "_" + GID), DataTable)
            Dim gvtax As GridView = CType(ParentObj.Parent.FindControl("gvtax"), GridView)
            Dim pnltax As UpdatePanel = CType(ParentObj.Parent.FindControl("pnltax"), UpdatePanel)
            Dim hidso As HiddenField = CType(ParentObj.Parent.FindControl("hidso"), HiddenField)

            Dim chkGST As CheckBox = CType(ParentObj.Parent.FindControl("chkisGST"), CheckBox)
            Dim hidCustomerStateID As HiddenField = CType(ParentObj.Parent.FindControl("hidCustomerStateID"), HiddenField)
            Dim intSameState As Integer
            Dim cboGSTBillType As DropDownList = CType(ParentObj.Parent.FindControl("cboGSTBillType"), DropDownList)
            Dim dtOtherChgTax As DataTable = CType(HttpContext.Current.Session("SO_OthCharge" + "_" + GID), DataTable)
            Dim drPRecOther() As DataRow

            If Not HttpContext.Current.Session("SO_OthCharge" + "_" + GID) Is Nothing Then
                drPRecOther = dbac.fn_UpdateDetail_Dt_X(dtOtherChgTax)
            End If

            Dim strCurrentMode As String = "ICURRENT_AMD='X'"

            Dim i As Int16
            If (dtPurBill.Rows.Count >= 1) Then
                Dim drDel() As DataRow
                drDel = dtPurBill.Select(strCurrentMode)
                If (drDel.Length >= 1) Then
                    For i = 0 To drDel.Length - 1
                        Dim delIndex As Int16 = dtPurBill.Rows.IndexOf(drDel(i))
                        dtPurBill.Rows(delIndex).Delete()
                    Next
                End If
            End If
            dtPurBill.AcceptChanges()

            Dim dt As New DataTable
            Dim dtSess As New DataTable
            Dim dr As DataRow
            Dim intcnt As Int16 = 0
            Dim decAmt As Decimal
            Dim Col As New Collection

            If (cboGSTBillType.SelectedValue = 1 Or cboGSTBillType.SelectedValue = 3 Or cboGSTBillType.SelectedValue = 5) Then
                dt.Columns.Add("TaxType", GetType(String))
                dt.Columns.Add("%", GetType(Decimal))
                dt.Columns.Add("Ass.Value", GetType(Decimal))
                dt.Columns.Add("Amount", GetType(Decimal))
                dt.Columns.Add("TaxID", GetType(Integer))
                dt.Columns.Add("TaxTypeID", GetType(Integer))
                dt.Columns.Add("SaleOrderTaxID", GetType(Integer))
                dt.Columns.Add("ICURRENT_AMD", GetType(Char))

                If hidso.Value <> "0" Then
                    If chkGST.Checked = True Then

                        If cboGSTBillType.SelectedValue = 1 Then
                            If CInt(hidCustomerStateID.Value) = CInt(HttpContext.Current.Session("BranchStateID")) Then
                                intSameState = 2
                            Else
                                intSameState = 1
                            End If
                        Else
                            intSameState = 1
                        End If

                        Dim Dv() As Data.DataRow
                        Dv = dtPurBill.Select("ICURRENT_AMD<>'D'")
                        For intcnt = 0 To Dv.Length - 1
                            If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
                                If Col.Contains(CStr(Dv(intcnt)("TaxID"))) = False Then
                                    Col.Add(Dv(intcnt)("Amount") & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                                Else
                                    Dim strItem As String = Col.Item(CStr(Dv(intcnt)("TaxID")))
                                    Dim strSplit As String() = strItem.Split("~")
                                    decAmt = Dv(intcnt)("Amount") + CDec(strSplit(0).ToString)
                                    Col.Remove(CStr(Dv(intcnt)("TaxID")))
                                    Col.Add(decAmt & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                                End If
                            End If
                        Next


                        If Not dtOtherChgTax Is Nothing Then
                            Dim DvOther() As Data.DataRow
                            DvOther = dbac.fn_UpdateDetail_Dt_DX(dtOtherChgTax)
                            For intcnt = 0 To DvOther.Length - 1
                                Dim strTaxID() As String = DvOther(intcnt)("Tax_Id").ToString.Split("/")

                                If strTaxID(0) <> "-1" Then
                                    If strTaxID(0) <> "" Then
                                        If Col.Contains(CStr(strTaxID(0))) = False Then
                                            Col.Add(DvOther(intcnt)("OtherAmount") & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0), CStr(strTaxID(0)))
                                        Else
                                            Dim strItem As String = Col.Item(CStr(strTaxID(0)))
                                            Dim strSplit As String() = strItem.Split("~")
                                            decAmt = DvOther(intcnt)("OtherAmount") + CDec(strSplit(0).ToString)
                                            decAmt = Math.Round(CDbl(decAmt), 2)
                                            Col.Remove(CStr(strTaxID(0)))
                                            Col.Add(decAmt & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0), CStr(strTaxID(0)))
                                        End If
                                    End If
                                End If
                            Next
                        End If

                        Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("SOTax" + "_" + GID), DataTable)
                        Dim intj As Integer
                        If Not dtPurBillTax Is Nothing Then

                            For intj = 0 To dtPurBillTax.Rows.Count - 1
                                If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
                                    dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                    dtPurBillTax.AcceptChanges()
                                Else
                                    'Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                                    'Dim strSplit As String() = strItem.Split("~")
                                    'dtPurBillTax.Rows(intj)("Ass.Value") = CDec(strSplit(0).ToString)
                                    'dtPurBillTax.Rows(intj)("Amount") = ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString))
                                    'dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                                    'dtPurBillTax.AcceptChanges()
                                    If dtPurBillTax.Rows(intj)("TaxTypeID") = 1 And intSameState = 1 Then
                                        Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                                        Dim strSplit As String() = strItem.Split("~")
                                        dtPurBillTax.Rows(intj)("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                        If intSameState = 1 Then
                                            dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * (CDec(strSplit(1).ToString))), 2), "F")
                                        Else
                                            dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * (CDec(strSplit(1).ToString) / 2)), 2), "F")
                                        End If
                                        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                                        dtPurBillTax.AcceptChanges()
                                    ElseIf (dtPurBillTax.Rows(intj)("TaxTypeID") = 2 Or dtPurBillTax.Rows(intj)("TaxTypeID") = 3) And intSameState = 2 Then
                                        Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                                        Dim strSplit As String() = strItem.Split("~")
                                        dtPurBillTax.Rows(intj)("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                        If intSameState = 1 Then
                                            dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * (CDec(strSplit(1).ToString))), 2), "F")
                                        Else
                                            dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * (CDec(strSplit(1).ToString) / 2)), 2), "F")
                                        End If
                                        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                                        dtPurBillTax.AcceptChanges()
                                    Else
                                        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                        dtPurBillTax.AcceptChanges()
                                    End If
                                End If

                            Next

                            For intcnt = 1 To Col.Count

                                Dim strItem As String = Col.Item(intcnt).ToString
                                Dim strSplit As String() = strItem.Split("~")
                                Dim DvTaxAdd() As Data.DataRow

                                If intSameState = 1 Then
                                    DvTaxAdd = dtPurBillTax.Select("TaxID=" & CInt(strSplit(2).ToString) & "AND TaxTypeId=1")
                                Else
                                    DvTaxAdd = dtPurBillTax.Select("TaxID=" & CInt(strSplit(2).ToString) & "AND (Taxtypeid=2 or Taxtypeid =3)")
                                End If


                                For intcnt1 = 1 To intSameState
                                    If DvTaxAdd.Length = 0 Then
                                        dr = dtPurBillTax.NewRow
                                        dr("Ass.Value") = CDec(strSplit(0).ToString)
                                        dr("TaxID") = CInt(strSplit(2).ToString)
                                        If intSameState = 1 Then   'For applying GST Within Same or Different state Umai 24-Jun-2017
                                            dr("%") = CDec(strSplit(1).ToString)
                                            dr("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), 2), "F")
                                            dr("TaxTypeID") = ModuleEnum.GSTEnum.IGST
                                            dr("TaxType") = ModuleEnum.GSTEnum.IGST.ToString
                                        Else
                                            dr("%") = (CDec(strSplit(1).ToString) / 2)
                                            dr("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * (CDec(strSplit(1).ToString) / 2)), 2), "F")
                                            If intcnt1 = 1 Then
                                                dr("TaxTypeID") = ModuleEnum.GSTEnum.CGST
                                                dr("TaxType") = ModuleEnum.GSTEnum.CGST.ToString
                                            Else
                                                dr("TaxTypeID") = ModuleEnum.GSTEnum.SGST
                                                dr("TaxType") = ModuleEnum.GSTEnum.SGST.ToString
                                            End If
                                        End If
                                        dr("SaleOrderTaxID") = 0
                                        dr("ICURRENT_AMD") = "I"
                                        dtPurBillTax.Rows.Add(dr)
                                        dtPurBillTax.AcceptChanges()
                                    End If
                                Next

                            Next

                            dt = dtPurBillTax
                            HttpContext.Current.Session("SOTax" + "_" + GID) = dtPurBillTax
                        Else
                            taxLoadtext()
                        End If
                    Else
                        Dim Dv() As Data.DataRow
                        Dv = dtPurBill.Select("ICURRENT_AMD<>'D'")
                        For intcnt = 0 To Dv.Length - 1
                            If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
                                If Col.Contains(CStr(Dv(intcnt)("TaxID"))) = False Then
                                    Col.Add(Dv(intcnt)("Amount") & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                                Else
                                    Dim strItem As String = Col.Item(CStr(Dv(intcnt)("TaxID")))
                                    Dim strSplit As String() = strItem.Split("~")
                                    decAmt = Dv(intcnt)("Amount") + CDec(strSplit(0).ToString)
                                    Col.Remove(CStr(Dv(intcnt)("TaxID")))
                                    Col.Add(decAmt & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                                End If
                            End If
                        Next

                        If Not dtOtherChgTax Is Nothing Then
                            Dim DvOther() As Data.DataRow
                            DvOther = dbac.fn_UpdateDetail_Dt_DX(dtOtherChgTax)
                            For intcnt = 0 To DvOther.Length - 1
                                Dim strTaxID() As String = DvOther(intcnt)("Tax_Id").ToString.Split("/")

                                If strTaxID(0) <> "-1" Then
                                    If strTaxID(0) <> "" Then
                                        If Col.Contains(CStr(strTaxID(0))) = False Then
                                            Col.Add(DvOther(intcnt)("OtherAmount") & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0), CStr(strTaxID(0)))
                                        Else
                                            Dim strItem As String = Col.Item(CStr(strTaxID(0)))
                                            Dim strSplit As String() = strItem.Split("~")
                                            decAmt = DvOther(intcnt)("OtherAmount") + CDec(strSplit(0).ToString)
                                            decAmt = Math.Round(CDbl(decAmt), 2)
                                            Col.Remove(CStr(strTaxID(0)))
                                            Col.Add(decAmt & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0), CStr(strTaxID(0)))
                                        End If
                                    End If
                                End If
                            Next
                        End If

                        Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("SOTax" + "_" + GID), DataTable)
                        Dim intj As Integer
                        If Not dtPurBillTax Is Nothing Then

                            For intj = 0 To dtPurBillTax.Rows.Count - 1
                                If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
                                    dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                    dtPurBillTax.AcceptChanges()
                                Else
                                    If dtPurBillTax.Rows(intj)("TaxTypeID") = 4 Then
                                        Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                                        Dim strSplit As String() = strItem.Split("~")
                                        dtPurBillTax.Rows(intj)("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                        dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), 2), "F")
                                        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                                        dtPurBillTax.AcceptChanges()
                                    Else
                                        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                        dtPurBillTax.AcceptChanges()
                                    End If
                                End If

                            Next

                            For intcnt = 1 To Col.Count

                                Dim strItem As String = Col.Item(intcnt).ToString
                                Dim strSplit As String() = strItem.Split("~")
                                Dim DvTaxAdd() As Data.DataRow


                                DvTaxAdd = dtPurBillTax.Select("TaxID=" & CInt(strSplit(2).ToString) & "And TaxTypeid =4")

                                If DvTaxAdd.Length = 0 Then
                                    dr = dtPurBillTax.NewRow
                                    dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
                                    dr("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                    dr("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), 2), "F")
                                    dr("TaxID") = CInt(strSplit(2).ToString)
                                    dr("TaxType") = ModuleEnum.GSTEnum.IsVat.ToString
                                    dr("TaxTypeID") = ModuleEnum.GSTEnum.IsVat
                                    dr("SaleOrderTaxID") = 0
                                    dr("ICURRENT_AMD") = "I"
                                    dtPurBillTax.Rows.Add(dr)
                                    dtPurBillTax.AcceptChanges()
                                End If

                            Next

                            dt = dtPurBillTax
                            HttpContext.Current.Session("SOTax" + "_" + GID) = dtPurBillTax
                        Else
                            taxLoadtext()
                        End If
                    End If
                Else
                    taxLoadtext()
                    dt = HttpContext.Current.Session("SOTax" + "_" + GID)
                End If

                Dim DVFin As DataView
                DVFin = dt.DefaultView
                DVFin.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U'"
                Dim upnltaxsum As UpdatePanel = CType(ParentObj.Parent.FindControl("upnltaxsum"), UpdatePanel)
                Dim pnltaxsum As Panel = CType(ParentObj.Parent.FindControl("pnltaxsum"), Panel)
                If DVFin.Count > 0 Then
                    pnltaxsum.Style.Add("display", "block")
                    upnltaxsum.Update()
                Else
                    pnltaxsum.Style.Add("display", "none")
                    upnltaxsum.Update()
                End If
                gvtax.DataSource = DVFin
                gvtax.DataBind()
                pnltax.Update()

            End If

            CalculateTotals()
        Catch ex As Exception
            CType(ParentObj.Parent.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try

    End Sub

    Public Sub taxLoadtext()

        Dim dtPurBill As New DataTable
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        dtPurBill = CType(HttpContext.Current.Session("SessSO" + "_" + GID), DataTable)
        Dim gvtax As GridView = CType(ParentObj.Parent.FindControl("gvtax"), GridView)
        Dim pnltax As UpdatePanel = CType(ParentObj.Parent.FindControl("pnltax"), UpdatePanel)
        Dim hidso As HiddenField = CType(ParentObj.Parent.FindControl("hidso"), HiddenField)
        Dim cboGSTBillType As DropDownList = CType(ParentObj.Parent.FindControl("cboGSTBillType"), DropDownList)
        Dim dtOtherChgTax As DataTable = CType(HttpContext.Current.Session("SO_OthCharge" + "_" + GID), DataTable)

        Dim chkGST As CheckBox = CType(ParentObj.Parent.FindControl("chkisGST"), CheckBox)
        Dim hidCustomerStateID As HiddenField = CType(ParentObj.Parent.FindControl("hidCustomerStateID"), HiddenField)
        Dim intSameState As Integer

        Dim dt As New DataTable
        Dim dtSess As New DataTable
        Dim dr As DataRow
        Dim intcnt As Int16 = 0
        Dim decAmt As Decimal
        Dim Col As New Collection

        dt.Columns.Add("TaxType", GetType(String))
        dt.Columns.Add("%", GetType(Decimal))
        dt.Columns.Add("Ass.Value", GetType(Decimal))
        dt.Columns.Add("Amount", GetType(Decimal))
        dt.Columns.Add("TaxID", GetType(Integer))
        dt.Columns.Add("TaxTypeID", GetType(Integer))
        dt.Columns.Add("SaleOrderTaxID", GetType(Integer))
        dt.Columns.Add("ICURRENT_AMD", GetType(Char))

        If chkGST.Checked = True Then

            If cboGSTBillType.SelectedValue = 1 Then
                If CInt(hidCustomerStateID.Value) = CInt(HttpContext.Current.Session("BranchStateID")) Then
                    intSameState = 2
                Else
                    intSameState = 1
                End If
            Else
                intSameState = 1
            End If

            For intcnt = 0 To dtPurBill.Rows.Count - 1
                If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
                    If Col.Contains(CStr(dtPurBill.Rows(intcnt)("TaxID"))) = False Then
                        Col.Add(dtPurBill.Rows(intcnt)("Amount") & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                    Else
                        Dim strItem As String = Col.Item(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                        Dim strSplit As String() = strItem.Split("~")
                        decAmt = dtPurBill.Rows(intcnt)("Amount") + CDec(strSplit(0).ToString)
                        Col.Remove(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                        Col.Add(decAmt & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                    End If
                End If
            Next

            If Not dtOtherChgTax Is Nothing Then
                Dim DvOther() As Data.DataRow
                DvOther = dtOtherChgTax.Select("ICURRENT_AMD<>'X'")

                For intcnt = 0 To DvOther.Length - 1
                    Dim strTaxID() As String = DvOther(intcnt)("Tax_Id").ToString.Split("/")

                    If strTaxID(0) <> "-1" Then
                        If strTaxID(0) <> "" Then
                            If Col.Contains(CStr(strTaxID(0))) = False Then
                                Col.Add(DvOther(intcnt)("OtherAmount") & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0), CStr(strTaxID(0)))
                            Else
                                Dim strItem As String = Col.Item(CStr(strTaxID(0)))
                                Dim strSplit As String() = strItem.Split("~")
                                decAmt = DvOther(intcnt)("OtherAmount") + CDec(strSplit(0).ToString)
                                decAmt = Math.Round(CDbl(decAmt), 2)
                                Col.Remove(CStr(strTaxID(0)))
                                Col.Add(decAmt & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0), CStr(strTaxID(0)))
                            End If
                        End If
                    End If
                Next
            End If

            dt.Rows.Clear()
            For intcnt = 1 To Col.Count
                For intcnt1 = 1 To intSameState
                    dr = dt.NewRow
                    Dim strItem As String = Col.Item(intcnt).ToString
                    Dim strSplit As String() = strItem.Split("~")
                    dr("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                    dr("TaxID") = CInt(strSplit(2).ToString)
                    If intSameState = 1 Then   'For applying GST Within Same or Different state Umai 24-Jun-2017
                        dr("%") = CDec(strSplit(1).ToString)
                        dr("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), 2), "F")
                        dr("TaxTypeID") = ModuleEnum.GSTEnum.IGST
                        dr("TaxType") = ModuleEnum.GSTEnum.IGST.ToString
                    Else
                        dr("%") = CDec(strSplit(1).ToString) / 2
                        dr("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * (CDec(strSplit(1).ToString) / 2)), 2), "F")
                        If intcnt1 = 1 Then
                            dr("TaxTypeID") = ModuleEnum.GSTEnum.CGST
                            dr("TaxType") = ModuleEnum.GSTEnum.CGST.ToString
                        Else
                            dr("TaxTypeID") = ModuleEnum.GSTEnum.SGST
                            dr("TaxType") = ModuleEnum.GSTEnum.SGST.ToString
                        End If
                    End If
                    dr("SaleOrderTaxID") = 0
                    dr("ICURRENT_AMD") = "I"
                    dt.Rows.Add(dr)
                    dt.AcceptChanges()
                Next
            Next
            HttpContext.Current.Session("SOTax" + "_" + GID) = dt
        End If


    End Sub

    Public Sub CalculateTotals()
        Try
            Dim dt As New DataTable
            Dim dbltotothamt As Double, totalamt As Double, j As Integer, totaltaxamt As Double
            Dim hidCustomerStateID As HiddenField = CType(ParentObj.Parent.FindControl("hidCustomerStateID"), HiddenField)
            Dim intSameState As Integer
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim dblTaxOtherCharge As Double = 0
            dt = CType(HttpContext.Current.Session("SessSO" + "_" + GID), System.Data.DataTable)
            If CInt(hidCustomerStateID.Value) = CInt(HttpContext.Current.Session("BranchStateID")) Then
                intSameState = 2
            Else
                intSameState = 1
            End If

            Dim dttax As DataTable = CType(HttpContext.Current.Session("SOTax" + "_" + GID), System.Data.DataTable)
            Dim Dvaq() As Data.DataRow

            If Not HttpContext.Current.Session("SessSO" + "_" + GID) Is Nothing Then
                Dvaq = dt.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")

                For j = 0 To Dvaq.Length - 1
                    totalamt += Dvaq(j)("Amount")
                Next
            End If


            If Not HttpContext.Current.Session("SOTax" + "_" + GID) Is Nothing Then

                Dvaq = dttax.Select("ICURRENT_AMD='I' OR ICURRENT_AMD='U' OR ICURRENT_AMD='N'")
                For j = 0 To Dvaq.Length - 1
                    If intSameState = 1 Then
                        totaltaxamt += Dvaq(j)("Amount")
                    Else

                        totaltaxamt += Dvaq(j)("Amount")
                        'totalamt += Dvaq(j)("Ass.Value")
                    End If
                Next
            End If

            Dim dtother As System.Data.DataTable
            dtother = CType(HttpContext.Current.Session("SO_OthCharge" + "_" + GID), System.Data.DataTable)

            If (Not HttpContext.Current.Session("SO_OthCharge" + "_" + GID) Is Nothing) Then
                Dvaq = dtother.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
                For intj = 0 To Dvaq.Length - 1
                    Dim strTaxableID() As String = Dvaq(intj)("OtherCharges_Id").ToString.Split("/")
                    If strTaxableID(1) = 1 Then
                        dblTaxOtherCharge += Format(CDbl(Dvaq(intj)("OtherAmount")), "F")
                    Else
                        dbltotothamt += Format(CDbl(Dvaq(intj)("OtherAmount")), "F")
                    End If
                Next
            End If


            Dim pnlGridTotal As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlGridTotal"), UpdatePanel)
            Dim gvtotal As GridView = CType(ParentObj.Parent.FindControl("gvtotal"), GridView)

            Dim dttot As New DataTable()
            Dim drtot As DataRow
            Dim Description As New DataColumn("Description")
            Dim Amount As New DataColumn("Amount")

            dttot.Columns.Add(Description)
            dttot.Columns.Add(Amount)

            drtot = dttot.NewRow
            drtot("Description") = "Total Amount"
            drtot("Amount") = Format(totalamt, "F")
            dttot.Rows.Add(drtot)

            'drtot = dttot.NewRow
            'drtot("Description") = "Total Taxable Other Amount"
            'drtot("Amount") = Format(dblTaxOtherCharge, "F")
            'dttot.Rows.Add(drtot)

            drtot = dttot.NewRow
            drtot("Description") = "Total Taxable Other Amount"
            drtot("Amount") = Format(dblTaxOtherCharge, "F")
            dttot.Rows.Add(drtot)

            drtot = dttot.NewRow
            drtot("Description") = "Total Tax Amount"
            drtot("Amount") = Format(totaltaxamt, "F")
            dttot.Rows.Add(drtot)

            drtot = dttot.NewRow
            drtot("Description") = "Total Non Taxable Other Amount"
            drtot("Amount") = Format(dbltotothamt, "F")
            dttot.Rows.Add(drtot)

            Dim dbltamt As Double = 0
            dbltamt = Math.Round(dbltotothamt, 2) + Math.Round(totaltaxamt, 2) + Math.Round(totalamt, 2) + Math.Round(dblTaxOtherCharge, 2)

            Dim hidGrandTotalAmount As HiddenField = CType(ParentObj.Parent.FindControl("hidGrandTotalAmount"), HiddenField)
            Dim lblGrandTotalAmount As Label = CType(ParentObj.Parent.FindControl("lblGrandTotalAmount"), Label)
            Dim pnlHidden As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlHidden"), UpdatePanel)

            hidGrandTotalAmount.Value = dbltamt
            lblGrandTotalAmount.Text = hidGrandTotalAmount.Value
            pnlHidden.Update()

            drtot = dttot.NewRow
            drtot("Description") = "Grand Total Amount"
            drtot("Amount") = Format(dbltamt, "F")
            dttot.Rows.Add(drtot)
            dttot.AcceptChanges()

            gvtotal.DataSource = dttot
            gvtotal.DataBind()
            pnlGridTotal.Update()

        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

End Class
