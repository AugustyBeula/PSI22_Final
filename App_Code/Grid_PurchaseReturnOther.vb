Imports Microsoft.VisualBasic
Imports System.Data
Public Class Grid_PurchaseReturnOther
    Implements ITIdeaGRIDEvents

    Dim dbac As New DBAccess.DBAccess
    Dim ParentObj As Object
    Dim objSL As Object
    Dim lblerrmsg1 As Label
    Dim usrctrThirdLevel As New UserControl
    Dim usrctrlSecondLevel As New usrctrl_IdeaGridVer21
    Dim lblerrmsg As Label
    Dim objGridGen As New GridGen
    Public Sub sb_LoadItems(ByVal GVIdeaGrid As GridView, ByRef lblerrmsg As Label, ByVal txtChangeIndex As TextBox)
        Try
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("FIFTHLEVEL"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
    End Sub
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown
        Try
            Dim ds2 As DataSet = New System.Data.DataSet()
            Dim strparam As String = ""
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim AlTabname As ArrayList = New ArrayList

            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_Ctrl As DropDownList = CType(headerRow.FindControl("dd_Tax"), DropDownList)
            Dim ISVat As CheckBox = CType(ParentObj.parent.FindControl("chkvat"), CheckBox)
            Dim cbotax As DropDownList = CType(ParentObj.parent.FindControl("cboTax"), DropDownList)
            Dim txtTaxID As HiddenField = CType(headerRow.FindControl("txt_Tax"), HiddenField)
            Dim txtTaxPercent As HiddenField = CType(headerRow.FindControl("txt_TaxPercent"), HiddenField)
            Dim IsGST As CheckBox = CType(ParentObj.parent.FindControl("chkGST"), CheckBox)

            txt_Ctrl.Enabled = True
            txt_Ctrl.CssClass = "txtbox"

            ArSQL.Add("sp_00400_s_OtherchargeTax")
            AlTabname.Add("OthChargeTax")
            If IsGST.Checked = True Then
                strparam = dbac.fn_concat("ISVat", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 3, 0)
            ElseIf ISVat.Checked = True Then
                strparam = dbac.fn_concat("ISVat", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 0)
            Else
                strparam = dbac.fn_concat("ISVat", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 0, 0)
            End If
            ArParam.Add(strparam)
            ds2 = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, AlTabname)
            If Not ds2 Is Nothing Then
                If (ds2.Tables(0).Rows.Count > 0) Then
                    dbac.sb_SelectInAssign_SI(txt_Ctrl, "Name", "TaxID", ds2.Tables("OthChargeTax"))
                End If
            End If

            If ISVat.Checked = False And IsGST.Checked = False Then

                Dim ds As New DataSet
                strparam = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbotax.SelectedValue, 0)
                ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

                If ds.Tables("Tax").Rows.Count > 0 Then
                    dbac.sb_SelectIn_AddList(txt_Ctrl, ds.Tables("Tax").Rows(0)("Name"), CStr(ds.Tables("Tax").Rows(0)("TaxID") & "/" & ds.Tables("Tax").Rows(0)("Tax")))
                    txtTaxPercent.Value = ds.Tables("Tax").Rows(0)("Tax")
                    txt_Ctrl.SelectedItem.Text = ds.Tables("Tax").Rows(0)("Name")
                    'txt_Ctrl.Text = ds.Tables("Tax").Rows(0)("Name")
                    txt_Ctrl.Enabled = False
                    txt_Ctrl.CssClass = "txtbox_bold"
                End If
            End If

            If txt_Ctrl.SelectedIndex >= 1 Then
                Dim strsplit() As String = txt_Ctrl.SelectedValue.ToString.Split("/")
                txtTaxID.Value = txt_Ctrl.SelectedValue 'strsplit(0)
                txtTaxPercent.Value = strsplit(1)
            End If

            Dim uptpnl As UpdatePanel = CType(usrctrThirdLevel.FindControl("UpdatePanelSecond"), UpdatePanel)
            uptpnl.Update()
        Catch ex As Exception
            Dim lbex As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Sub AfterRowUpdate(ByVal intRow As Int16) Implements ITIdeaGRIDEvents.AfterRowUpdate
        CalculateTotals()
        loadDropdown()
        loadtaxdropdown()
        objGridGen.sb_Focusdd("dd_OtherCharges", ParentObj, usrctrlSecondLevel)
        LoadTaxGrid()
    End Sub
    Sub AfterRowAdd(ByVal intRowIndex As Int16) Implements ITIdeaGRIDEvents.AfterRowAdd
        LoadTaxGrid()
        loadtaxdropdown()
        CalculateTotals()
        loadDropdown()
        objGridGen.sb_Focusdd("dd_OtherCharges", ParentObj, usrctrlSecondLevel)
    End Sub
    Sub BeforeRowUpdate(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate
        Cancel = True
    End Sub
    Sub AfterRowEdit(ByVal intRow As Int16) Implements ITIdeaGRIDEvents.AfterRowEdit

    End Sub
    Sub BeforeRowDelete(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Cancel = True
    End Sub
    Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        loadtaxdropdown()
        CalculateTotals()
        objGridGen.sb_Focusdd("dd_OtherCharges", ParentObj, usrctrlSecondLevel)
        loadDropdown()
        LoadTaxGrid()
    End Sub
    Sub BeforeColumnEdit(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit

    End Sub
    Sub BeforeColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate

    End Sub
    Sub AfterColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate
    End Sub
    Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim headerrow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim ddOtherCharges As DropDownList = CType(headerrow.FindControl("dd_OtherCharges"), DropDownList)
        Dim txtOtherCharges As HiddenField = CType(headerrow.FindControl("txt_OtherCharges"), HiddenField)
        Dim txtAmount As TextBox = CType(headerrow.FindControl("txt_Amount"), TextBox)
        Dim txtid As HiddenField = CType(headerrow.FindControl("txt_id"), HiddenField)
        txtOtherCharges.Value = "0"
        txtAmount.Text = ""
        txtid.Value = "0"
        ddOtherCharges.Enabled = True
        ddOtherCharges.CssClass = "txtbox"
        objGridGen.sb_Focusdd("dd_OtherCharges", ParentObj, usrctrlSecondLevel)
        loadDropdown()
        LoadServiceTaxPercent()
        loadtaxdropdown()
    End Sub

    Sub LoadTaxGrid()
        Try
            'Dim chkvat As CheckBox = CType(ParentObj.Parent.FindControl("chkVat"), CheckBox)
            'Dim cbovat As DropDownList = CType(ParentObj.Parent.FindControl("cboTax"), DropDownList)
            'Dim gvtax As GridView = CType(ParentObj.Parent.FindControl("gvtax"), GridView)
            'Dim pnltax As UpdatePanel = CType(ParentObj.Parent.FindControl("pnltax"), UpdatePanel)
            'Dim hidpr As HiddenField = CType(ParentObj.Parent.FindControl("hidpr"), HiddenField)
            'Dim dtPurBill As DataTable = CType(HttpContext.Current.Session("SessPurRet"), DataTable)
            Dim chkvat As CheckBox = CType(ParentObj.Parent.FindControl("chkVat"), CheckBox)
            Dim cbovat As DropDownList = CType(ParentObj.Parent.FindControl("cboTax"), DropDownList)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim dtPurBill As DataTable = CType(HttpContext.Current.Session("SessPurRet" & "_" & GID), DataTable)
            Dim gvtax As GridView = CType(ParentObj.Parent.FindControl("gvtax"), GridView)
            Dim pnltax As UpdatePanel = CType(ParentObj.Parent.FindControl("pnltax"), UpdatePanel)
            Dim hidpb As HiddenField = CType(ParentObj.Parent.FindControl("hidpr"), HiddenField)
            Dim cboGSTScheme As DropDownList = CType(ParentObj.Parent.FindControl("cboGSTScheme"), DropDownList)
            Dim chkGST As CheckBox = CType(ParentObj.Parent.FindControl("chkGST"), CheckBox)
            Dim hidSupplierStateID As HiddenField = CType(ParentObj.Parent.FindControl("hidSupplierStateID"), HiddenField)
            Dim IntGSTEmunCount As Integer
            Dim IntGSTEmun As Integer
            Dim dtOtherChgTax As DataTable = CType(HttpContext.Current.Session("PurRtn_OthCharge" & "_" & GID), DataTable)
            Dim cboAgainst As DropDownList = CType(ParentObj.Parent.FindControl("cboAgainst"), DropDownList)

            If cboAgainst.SelectedValue = 2 Then
                If cboGSTScheme.SelectedValue = 1 Or cboGSTScheme.SelectedValue = 5 Then
                    Dim dblAssValue As Double = "0.00"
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

                    dt.Columns.Add("TaxType", GetType(String))
                    dt.Columns.Add("%", GetType(Decimal))
                    dt.Columns.Add("Ass.Value", GetType(Decimal))
                    dt.Columns.Add("Amount", GetType(Decimal))
                    dt.Columns.Add("TaxID", GetType(Integer))
                    dt.Columns.Add("TaxTypeID", GetType(Integer))
                    dt.Columns.Add("PurchaseReturnTaxID", GetType(Integer))
                    dt.Columns.Add("ClassificationID", GetType(Integer))
                    dt.Columns.Add("ICURRENT_AMD", GetType(Char))

                    If hidpb.Value <> "0" Then

                        If chkGST.Checked = True Or chkvat.Checked = True Then

                            If chkGST.Checked = True Then
                                If cboGSTScheme.SelectedValue <> "5" Then
                                    If hidSupplierStateID.Value = HttpContext.Current.Session("BranchStateID") Then
                                        IntGSTEmunCount = 2
                                        IntGSTEmun = 2
                                    Else
                                        IntGSTEmunCount = 1
                                        IntGSTEmun = 3
                                    End If
                                Else
                                    IntGSTEmunCount = 1
                                    IntGSTEmun = 3
                                End If
                            Else
                                IntGSTEmunCount = 1
                                IntGSTEmun = 1
                            End If

                            Dim Dv() As Data.DataRow

                            Dv = dtPurBill.Select("ICURRENT_AMD<>'D'")
                            For intcnt = 0 To Dv.Length - 1
                                ' If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
                                If Col.Contains(CStr(Dv(intcnt)("TaxID"))) = False Then
                                    Col.Add(Dv(intcnt)("Amount") & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID") & "~" & Dv(intcnt)("ClassificationID"), CStr(Dv(intcnt)("TaxID")))
                                Else
                                    Dim strItem As String = Col.Item(CStr(Dv(intcnt)("TaxID")))
                                    Dim strSplit As String() = strItem.Split("~")
                                    dblAssValue = Format(Math.Round(CDec(Dv(intcnt)("Amount")), 2), "F")
                                    decAmt = dblAssValue + CDec(strSplit(0).ToString)
                                    Col.Remove(CStr(Dv(intcnt)("TaxID")))
                                    Col.Add(decAmt & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID") & "~" & Dv(intcnt)("ClassificationID"), CStr(Dv(intcnt)("TaxID")))
                                End If
                                ' End If
                            Next

                            If Not dtOtherChgTax Is Nothing Then
                                Dim DvOther() As Data.DataRow
                                DvOther = dbac.fn_UpdateDetail_Dt_DX(dtOtherChgTax)
                                For intcnt = 0 To DvOther.Length - 1
                                    Dim strTaxID() As String = DvOther(intcnt)("Tax_Id").ToString.Split("/")
                                    If strTaxID(0) <> "-1" Then
                                        If strTaxID(0) <> "" Then
                                            If Col.Contains(CStr(strTaxID(0))) = False Then
                                                Col.Add(DvOther(intcnt)("OtherAmount") & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0) & "~" & 1, CStr(strTaxID(0)))
                                            Else
                                                Dim strItem As String = Col.Item(CStr(strTaxID(0)))
                                                Dim strSplit As String() = strItem.Split("~")
                                                decAmt = DvOther(intcnt)("OtherAmount") + CDec(strSplit(0).ToString)
                                                Col.Remove(CStr(strTaxID(0)))
                                                Col.Add(decAmt & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0) & "~" & 1, CStr(strTaxID(0)))
                                            End If
                                        End If
                                    End If
                                Next
                            End If

                            Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("PurReturnTax" & "_" & GID), DataTable)
                            Dim intj As Integer

                            For intj = 0 To dtPurBillTax.Rows.Count - 1
                                If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
                                    dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                    dtPurBillTax.AcceptChanges()
                                Else
                                    Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                                    Dim strSplit As String() = strItem.Split("~")
                                    'dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")
                                    dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                    dtPurBillTax.Rows(intj)("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F") 'Format(CDec(strSplit(0).ToString), "F")
                                    If IntGSTEmunCount = 2 Then
                                        dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString / 2), 2), "F")
                                    Else
                                        dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString), 2), "F")
                                    End If
                                    dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                                    dtPurBillTax.AcceptChanges()
                                End If

                            Next

                            'For intj = 0 To dtPurBillTax.Rows.Count - 1
                            '    If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
                            '        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                            '        dtPurBillTax.AcceptChanges()
                            '    Else
                            '        Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                            '        Dim strSplit As String() = strItem.Split("~")
                            '        dtPurBillTax.Rows(intj)("Ass.Value") = Format(CDec(strSplit(0).ToString), "F")
                            '        dtPurBillTax.Rows(intj)("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                            '        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                            '        dtPurBillTax.AcceptChanges()
                            '    End If

                            'Next

                            For intcnt = 1 To Col.Count

                                Dim strItem As String = Col.Item(intcnt).ToString
                                Dim strSplit As String() = strItem.Split("~")
                                Dim DvTaxAdd() As Data.DataRow


                                DvTaxAdd = dtPurBillTax.Select("TaxID=" & CInt(strSplit(2).ToString))

                                If strSplit(3) = 1 Then
                                    For inti As Integer = 0 To IntGSTEmunCount - 1
                                        If DvTaxAdd.Length = 0 Then
                                            'dr = dtPurBillTax.NewRow
                                            'dr("%") = CDec(strSplit(1).ToString)
                                            'dr("Ass.Value") = Format(CDec(strSplit(0).ToString), "F")
                                            'dr("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                                            'dr("TaxID") = CInt(strSplit(2).ToString)                                

                                            dr = dtPurBillTax.NewRow
                                            'dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")
                                            dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                            dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                            If IntGSTEmun = 2 Then
                                                dr("%") = CDec(strSplit(1).ToString / 2)
                                                dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString / 2), 2), "F")
                                                If inti = 1 Then
                                                    dr("TaxTypeID") = ModuleEnum.GSTEnum.CGST
                                                    dr("TaxType") = ModuleEnum.GSTEnum.CGST.ToString
                                                Else
                                                    dr("TaxTypeID") = ModuleEnum.GSTEnum.SGST
                                                    dr("TaxType") = ModuleEnum.GSTEnum.SGST.ToString
                                                End If
                                            ElseIf IntGSTEmun = 3 Then
                                                dr("%") = CDec(strSplit(1).ToString)
                                                dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString), 2), "F")
                                                dr("TaxTypeID") = ModuleEnum.GSTEnum.IGST
                                                dr("TaxType") = ModuleEnum.GSTEnum.IGST.ToString
                                            ElseIf IntGSTEmun = 1 Then
                                                dr("%") = CDec(strSplit(1).ToString)
                                                dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString), 2), "F")
                                                dr("TaxTypeID") = ModuleEnum.GSTEnum.IsVat
                                                dr("TaxType") = ModuleEnum.GSTEnum.IsVat.ToString
                                            End If


                                            dr("TaxID") = CInt(strSplit(2).ToString)
                                            dr("PurchaseReturnTaxID") = 0
                                            dr("ClassificationID") = CInt(strSplit(3).ToString)
                                            dr("ICURRENT_AMD") = "I"
                                            dtPurBillTax.Rows.Add(dr)
                                            dtPurBillTax.AcceptChanges()
                                        End If
                                    Next
                                Else
                                    For inti As Integer = 0 To IntGSTEmunCount - 1
                                        If DvTaxAdd.Length = 0 Then
                                            dr = dtPurBillTax.NewRow
                                            dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                            dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                            dr("%") = CDec(strSplit(1).ToString)
                                            dr("Amount") = "0.00"
                                            If strSplit(3).ToString = "2" Then
                                                dr("TaxTypeID") = ModuleEnum.GSTEnum.NonGST
                                                dr("TaxType") = ModuleEnum.GSTEnum.NonGST.ToString
                                            Else
                                                dr("TaxTypeID") = ModuleEnum.GSTEnum.GSTExempted
                                                dr("TaxType") = ModuleEnum.GSTEnum.GSTExempted.ToString
                                            End If
                                            dr("TaxID") = CInt(strSplit(2).ToString)
                                            dr("PurchaseReturnTaxID") = 0
                                            dr("ClassificationID") = CInt(strSplit(3).ToString)
                                            dr("ICURRENT_AMD") = "I"
                                            dtPurBillTax.Rows.Add(dr)
                                            dtPurBillTax.AcceptChanges()
                                        End If
                                    Next
                                End If


                            Next

                            dt = dtPurBillTax
                            HttpContext.Current.Session("PurReturnTax" & "_" & GID) = dtPurBillTax


                        Else

                            If cbovat.SelectedValue <> "-1" Then

                                Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("PurReturnTax" & "_" & GID), DataTable)
                                Dim intj As Integer

                                For intj = 0 To dtPurBillTax.Rows.Count - 1
                                    dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                    dtPurBillTax.AcceptChanges()
                                Next

                                'Dim Dv As New Data.DataView
                                'Dv = dtPurBill.DefaultView

                                'Dv.RowFilter = "ICURRENT_AMD<>'D'"
                                Dim Dv() As Data.DataRow
                                Dv = dtPurBill.Select("ICURRENT_AMD<>'D'AND ICURRENT_AMD<>'X'")

                                For intcnt = 0 To Dv.Length - 1
                                    'If Not IsDBNull(Dv(intcnt)("Amount")) Then
                                    decAmt = decAmt + Dv(intcnt)("Amount")
                                    ' End If
                                Next


                                dr = dtPurBillTax.NewRow
                                Dim ds As New DataSet
                                Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
                                ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

                                'dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                                'dr("Ass.Value") = Format(decAmt, "F")
                                'dr("Amount") = Format(((decAmt / 100) * dr("%")), "F")
                                'dr("TaxID") = cbovat.SelectedValue
                                dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                                dblAssValue = Format(Math.Round(decAmt / (1 + (dr("%") / 100)), 2), "F")
                                dr("Ass.Value") = dblAssValue
                                dr("Amount") = Format(Math.Round((dblAssValue / 100) * dr("%"), 2), "F")
                                dr("TaxID") = cbovat.SelectedValue
                                dr("PurchaseReturnTaxID") = 0
                                dr("ClassificationID") = 0
                                dr("ICURRENT_AMD") = "I"
                                dtPurBillTax.Rows.Add(dr)
                                dtPurBillTax.AcceptChanges()
                                HttpContext.Current.Session("PurReturnTax" & "_" & GID) = dtPurBillTax
                                dt = dtPurBillTax

                            End If
                        End If

                    Else

                        If chkGST.Checked = True Or chkvat.Checked = True Then

                            If chkGST.Checked = True Then
                                If cboGSTScheme.SelectedValue <> "5" Then
                                    If hidSupplierStateID.Value = HttpContext.Current.Session("BranchStateID") Then
                                        IntGSTEmunCount = 2
                                        IntGSTEmun = 2
                                    Else
                                        IntGSTEmunCount = 1
                                        IntGSTEmun = 3
                                    End If
                                Else
                                    IntGSTEmunCount = 1
                                    IntGSTEmun = 3
                                End If
                            Else
                                IntGSTEmunCount = 1
                                IntGSTEmun = 1
                            End If

                            For intcnt = 0 To dtPurBill.Rows.Count - 1
                                If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
                                    If Col.Contains(CStr(dtPurBill.Rows(intcnt)("TaxID"))) = False Then
                                        Col.Add(dtPurBill.Rows(intcnt)("Amount") & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID") & "~" & dtPurBill.Rows(intcnt)("ClassificationID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                    Else
                                        Dim strItem As String = Col.Item(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                        Dim strSplit As String() = strItem.Split("~")
                                        dblAssValue = Format(Math.Round(CDec(dtPurBill.Rows(intcnt)("Amount")), 2), "F")
                                        decAmt = dblAssValue + CDec(strSplit(0).ToString)
                                        Col.Remove(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                        Col.Add(decAmt & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID") & "~" & dtPurBill.Rows(intcnt)("ClassificationID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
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
                                                Col.Add(DvOther(intcnt)("OtherAmount") & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0) & "~" & 1, CStr(strTaxID(0)))
                                            Else
                                                Dim strItem As String = Col.Item(CStr(strTaxID(0)))
                                                Dim strSplit As String() = strItem.Split("~")
                                                decAmt = DvOther(intcnt)("OtherAmount") + CDec(strSplit(0).ToString)
                                                Col.Remove(CStr(strTaxID(0)))
                                                Col.Add(decAmt & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0) & "~" & 1, CStr(strTaxID(0)))
                                            End If
                                        End If
                                    End If
                                Next
                            End If

                            dt.Rows.Clear()
                            For intcnt = 1 To Col.Count
                                For inti As Integer = 0 To IntGSTEmunCount - 1
                                    'dr = dt.NewRow
                                    'Dim strItem As String = Col.Item(intcnt).ToString
                                    'Dim strSplit As String() = strItem.Split("~")
                                    'dr("%") = CDec(strSplit(1).ToString)
                                    'dr("Ass.Value") = Format(CDec(strSplit(0).ToString), "F")
                                    'dr("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                                    'dr("TaxID") = CInt(strSplit(2).ToString)
                                    dr = dt.NewRow
                                    Dim strItem As String = Col.Item(intcnt).ToString
                                    Dim strSplit As String() = strItem.Split("~")

                                    'dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")
                                    dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                    dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                    If strSplit(3) = 1 Then
                                        If IntGSTEmun = 3 Then
                                            dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
                                            dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString), 2), "F")
                                            dr("TaxTypeID") = ModuleEnum.GSTEnum.IGST
                                            dr("TaxType") = ModuleEnum.GSTEnum.IGST.ToString
                                        ElseIf IntGSTEmun = 2 Then
                                            If inti = 0 Then
                                                dr("%") = Format(Math.Round(CDec(strSplit(1).ToString / 2), 2), "F")
                                                dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString / 2), 2), "F")
                                                dr("TaxTypeID") = ModuleEnum.GSTEnum.CGST
                                                dr("TaxType") = ModuleEnum.GSTEnum.CGST.ToString
                                            Else
                                                dr("%") = Format(Math.Round(CDec(strSplit(1).ToString / 2), 2), "F")
                                                dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString / 2), 2), "F")
                                                dr("TaxTypeID") = ModuleEnum.GSTEnum.SGST
                                                dr("TaxType") = ModuleEnum.GSTEnum.SGST.ToString
                                            End If
                                        ElseIf IntGSTEmun = 1 Then
                                            dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
                                            dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString), 2), "F")
                                            dr("TaxTypeID") = ModuleEnum.GSTEnum.IsVat
                                            dr("TaxType") = ModuleEnum.GSTEnum.IsVat.ToString
                                        End If
                                    Else
                                        dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
                                        dr("Amount") = "0.00"
                                        If strSplit(3).ToString = "2" Then
                                            dr("TaxTypeID") = ModuleEnum.GSTEnum.NonGST
                                            dr("TaxType") = ModuleEnum.GSTEnum.NonGST.ToString
                                        Else
                                            dr("TaxTypeID") = ModuleEnum.GSTEnum.GSTExempted
                                            dr("TaxType") = ModuleEnum.GSTEnum.GSTExempted.ToString
                                        End If
                                    End If
                                    dr("TaxID") = CInt(strSplit(2).ToString)
                                    dr("PurchaseReturnTaxID") = 0
                                    dr("ClassificationID") = CInt(strSplit(3).ToString)
                                    dr("ICURRENT_AMD") = "I"
                                    dt.Rows.Add(dr)
                                    dt.AcceptChanges()
                                Next
                            Next

                            HttpContext.Current.Session("PurReturnTax" & "_" & GID) = dt

                        Else

                            If cbovat.SelectedValue <> "-1" Then

                                For intcnt = 0 To dtPurBill.Rows.Count - 1
                                    If Not IsDBNull(dtPurBill.Rows(intcnt)("Amount")) Then
                                        decAmt = decAmt + dtPurBill.Rows(intcnt)("Amount")
                                    End If
                                Next

                                dt.Rows.Clear()
                                dr = dt.NewRow
                                Dim ds As New DataSet
                                Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
                                ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

                                'dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                                'dr("Ass.Value") = Format(decAmt, "F")
                                'dr("Amount") = Format(((decAmt / 100) * dr("%")), "F")
                                'dr("TaxID") = cbovat.SelectedValue
                                dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                                dblAssValue = Format(Math.Round(decAmt / (1 + (dr("%") / 100)), 2), "F")
                                dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                dr("Amount") = Format(Math.Round((dblAssValue / 100) * dr("%"), 2), "F")
                                dr("TaxID") = cbovat.SelectedValue
                                dr("PurchaseReturnTaxID") = 0
                                dr("ClassificationID") = 0
                                dr("ICURRENT_AMD") = "I"
                                dt.Rows.Add(dr)
                                dt.AcceptChanges()
                                HttpContext.Current.Session("PurReturnTax" & "_" & GID) = dt

                            End If
                        End If
                    End If

                    Dim DVFin As New DataView
                    DVFin = dt.DefaultView
                    DVFin.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U'"
                    gvtax.DataSource = DVFin
                    gvtax.DataBind()
                    pnltax.Update()
                    'CalculateTotals()
                End If
            Else
                Dim dblAssValue As Double = "0.00"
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

                dt.Columns.Add("TaxType", GetType(String))
                dt.Columns.Add("%", GetType(Decimal))
                dt.Columns.Add("Ass.Value", GetType(Decimal))
                dt.Columns.Add("Amount", GetType(Decimal))
                dt.Columns.Add("TaxID", GetType(Integer))
                dt.Columns.Add("TaxTypeID", GetType(Integer))
                dt.Columns.Add("PurchaseReturnTaxID", GetType(Integer))
                dt.Columns.Add("ClassificationID", GetType(Integer))
                dt.Columns.Add("ICURRENT_AMD", GetType(Char))

                If hidpb.Value <> "0" Then

                    If chkGST.Checked = True Or chkvat.Checked = True Then

                        If chkGST.Checked = True Then
                            If hidSupplierStateID.Value = HttpContext.Current.Session("BranchStateID") Then
                                IntGSTEmunCount = 2
                                IntGSTEmun = 2
                            Else
                                IntGSTEmunCount = 1
                                IntGSTEmun = 3
                            End If
                        Else
                            IntGSTEmunCount = 1
                            IntGSTEmun = 1
                        End If

                        Dim Dv() As Data.DataRow

                        Dv = dtPurBill.Select("ICURRENT_AMD<>'D'")
                        For intcnt = 0 To Dv.Length - 1
                            ' If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
                            If Col.Contains(CStr(Dv(intcnt)("TaxID"))) = False Then
                                Col.Add(Dv(intcnt)("Amount") & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID") & "~" & Dv(intcnt)("ClassificationID"), CStr(Dv(intcnt)("TaxID")))
                            Else
                                Dim strItem As String = Col.Item(CStr(Dv(intcnt)("TaxID")))
                                Dim strSplit As String() = strItem.Split("~")
                                dblAssValue = Format(Math.Round(CDec(Dv(intcnt)("Amount")), 2), "F")
                                decAmt = dblAssValue + CDec(strSplit(0).ToString)
                                Col.Remove(CStr(Dv(intcnt)("TaxID")))
                                Col.Add(decAmt & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID") & "~" & Dv(intcnt)("ClassificationID"), CStr(Dv(intcnt)("TaxID")))
                            End If
                            ' End If
                        Next

                        If Not dtOtherChgTax Is Nothing Then
                            Dim DvOther() As Data.DataRow
                            DvOther = dbac.fn_UpdateDetail_Dt_DX(dtOtherChgTax)
                            For intcnt = 0 To DvOther.Length - 1
                                Dim strTaxID() As String = DvOther(intcnt)("Tax_Id").ToString.Split("/")
                                If strTaxID(0) <> "-1" Then
                                    If strTaxID(0) <> "" Then
                                        If Col.Contains(CStr(strTaxID(0))) = False Then
                                            Col.Add(DvOther(intcnt)("OtherAmount") & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0) & "~" & 1, CStr(strTaxID(0)))
                                        Else
                                            Dim strItem As String = Col.Item(CStr(strTaxID(0)))
                                            Dim strSplit As String() = strItem.Split("~")
                                            decAmt = DvOther(intcnt)("OtherAmount") + CDec(strSplit(0).ToString)
                                            Col.Remove(CStr(strTaxID(0)))
                                            Col.Add(decAmt & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0) & "~" & 1, CStr(strTaxID(0)))
                                        End If
                                    End If
                                End If
                            Next
                        End If

                        Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("PurReturnTax" & "_" & GID), DataTable)
                        Dim intj As Integer

                        For intj = 0 To dtPurBillTax.Rows.Count - 1
                            If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
                                dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                dtPurBillTax.AcceptChanges()
                            Else
                                Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                                Dim strSplit As String() = strItem.Split("~")
                                'dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")
                                dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                dtPurBillTax.Rows(intj)("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F") 'Format(CDec(strSplit(0).ToString), "F")
                                If IntGSTEmunCount = 2 Then
                                    dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString / 2), 2), "F")
                                Else
                                    dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString), 2), "F")
                                End If
                                dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                                dtPurBillTax.AcceptChanges()
                            End If

                        Next

                        'For intj = 0 To dtPurBillTax.Rows.Count - 1
                        '    If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
                        '        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                        '        dtPurBillTax.AcceptChanges()
                        '    Else
                        '        Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                        '        Dim strSplit As String() = strItem.Split("~")
                        '        dtPurBillTax.Rows(intj)("Ass.Value") = Format(CDec(strSplit(0).ToString), "F")
                        '        dtPurBillTax.Rows(intj)("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                        '        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                        '        dtPurBillTax.AcceptChanges()
                        '    End If

                        'Next

                        For intcnt = 1 To Col.Count

                            Dim strItem As String = Col.Item(intcnt).ToString
                            Dim strSplit As String() = strItem.Split("~")
                            Dim DvTaxAdd() As Data.DataRow


                            DvTaxAdd = dtPurBillTax.Select("TaxID=" & CInt(strSplit(2).ToString))

                            If strSplit(3) = 1 Then
                                For inti As Integer = 0 To IntGSTEmunCount - 1
                                    If DvTaxAdd.Length = 0 Then
                                        'dr = dtPurBillTax.NewRow
                                        'dr("%") = CDec(strSplit(1).ToString)
                                        'dr("Ass.Value") = Format(CDec(strSplit(0).ToString), "F")
                                        'dr("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                                        'dr("TaxID") = CInt(strSplit(2).ToString)                                

                                        dr = dtPurBillTax.NewRow
                                        'dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")
                                        dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                        dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                        If IntGSTEmun = 2 Then
                                            dr("%") = CDec(strSplit(1).ToString / 2)
                                            dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString / 2), 2), "F")
                                            If inti = 1 Then
                                                dr("TaxTypeID") = ModuleEnum.GSTEnum.CGST
                                                dr("TaxType") = ModuleEnum.GSTEnum.CGST.ToString
                                            Else
                                                dr("TaxTypeID") = ModuleEnum.GSTEnum.SGST
                                                dr("TaxType") = ModuleEnum.GSTEnum.SGST.ToString
                                            End If
                                        ElseIf IntGSTEmun = 3 Then
                                            dr("%") = CDec(strSplit(1).ToString)
                                            dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString), 2), "F")
                                            dr("TaxTypeID") = ModuleEnum.GSTEnum.IGST
                                            dr("TaxType") = ModuleEnum.GSTEnum.IGST.ToString
                                        ElseIf IntGSTEmun = 1 Then
                                            dr("%") = CDec(strSplit(1).ToString)
                                            dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString), 2), "F")
                                            dr("TaxTypeID") = ModuleEnum.GSTEnum.IsVat
                                            dr("TaxType") = ModuleEnum.GSTEnum.IsVat.ToString
                                        End If


                                        dr("TaxID") = CInt(strSplit(2).ToString)
                                        dr("PurchaseReturnTaxID") = 0
                                        dr("ClassificationID") = CInt(strSplit(3).ToString)
                                        dr("ICURRENT_AMD") = "I"
                                        dtPurBillTax.Rows.Add(dr)
                                        dtPurBillTax.AcceptChanges()
                                    End If
                                Next
                            Else
                                For inti As Integer = 0 To IntGSTEmunCount - 1
                                    If DvTaxAdd.Length = 0 Then
                                        dr = dtPurBillTax.NewRow
                                        dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                        dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                        dr("%") = CDec(strSplit(1).ToString)
                                        dr("Amount") = "0.00"
                                        If strSplit(3).ToString = "2" Then
                                            dr("TaxTypeID") = ModuleEnum.GSTEnum.NonGST
                                            dr("TaxType") = ModuleEnum.GSTEnum.NonGST.ToString
                                        Else
                                            dr("TaxTypeID") = ModuleEnum.GSTEnum.GSTExempted
                                            dr("TaxType") = ModuleEnum.GSTEnum.GSTExempted.ToString
                                        End If
                                        dr("TaxID") = CInt(strSplit(2).ToString)
                                        dr("PurchaseReturnTaxID") = 0
                                        dr("ClassificationID") = CInt(strSplit(3).ToString)
                                        dr("ICURRENT_AMD") = "I"
                                        dtPurBillTax.Rows.Add(dr)
                                        dtPurBillTax.AcceptChanges()
                                    End If
                                Next
                            End If


                        Next

                        dt = dtPurBillTax
                        HttpContext.Current.Session("PurReturnTax" & "_" & GID) = dtPurBillTax


                    Else

                        If cbovat.SelectedValue <> "-1" Then

                            Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("PurReturnTax" & "_" & GID), DataTable)
                            Dim intj As Integer

                            For intj = 0 To dtPurBillTax.Rows.Count - 1
                                dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                dtPurBillTax.AcceptChanges()
                            Next

                            'Dim Dv As New Data.DataView
                            'Dv = dtPurBill.DefaultView

                            'Dv.RowFilter = "ICURRENT_AMD<>'D'"
                            Dim Dv() As Data.DataRow
                            Dv = dtPurBill.Select("ICURRENT_AMD<>'D'AND ICURRENT_AMD<>'X'")

                            For intcnt = 0 To Dv.Length - 1
                                'If Not IsDBNull(Dv(intcnt)("Amount")) Then
                                decAmt = decAmt + Dv(intcnt)("Amount")
                                ' End If
                            Next


                            dr = dtPurBillTax.NewRow
                            Dim ds As New DataSet
                            Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
                            ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

                            'dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                            'dr("Ass.Value") = Format(decAmt, "F")
                            'dr("Amount") = Format(((decAmt / 100) * dr("%")), "F")
                            'dr("TaxID") = cbovat.SelectedValue
                            dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                            dblAssValue = Format(Math.Round(decAmt / (1 + (dr("%") / 100)), 2), "F")
                            dr("Ass.Value") = dblAssValue
                            dr("Amount") = Format(Math.Round((dblAssValue / 100) * dr("%"), 2), "F")
                            dr("TaxID") = cbovat.SelectedValue
                            dr("PurchaseReturnTaxID") = 0
                            dr("ClassificationID") = 0
                            dr("ICURRENT_AMD") = "I"
                            dtPurBillTax.Rows.Add(dr)
                            dtPurBillTax.AcceptChanges()
                            HttpContext.Current.Session("PurReturnTax" & "_" & GID) = dtPurBillTax
                            dt = dtPurBillTax

                        End If
                    End If

                Else

                    If chkGST.Checked = True Or chkvat.Checked = True Then

                        If chkGST.Checked = True Then

                            If hidSupplierStateID.Value = HttpContext.Current.Session("BranchStateID") Then
                                IntGSTEmunCount = 2
                                IntGSTEmun = 2
                            Else
                                IntGSTEmunCount = 1
                                IntGSTEmun = 3
                            End If
                        
                        Else
                            IntGSTEmunCount = 1
                            IntGSTEmun = 1
                        End If

                        For intcnt = 0 To dtPurBill.Rows.Count - 1
                            If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
                                If Col.Contains(CStr(dtPurBill.Rows(intcnt)("TaxID"))) = False Then
                                    Col.Add(dtPurBill.Rows(intcnt)("Amount") & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID") & "~" & dtPurBill.Rows(intcnt)("ClassificationID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                Else
                                    Dim strItem As String = Col.Item(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                    Dim strSplit As String() = strItem.Split("~")
                                    dblAssValue = Format(Math.Round(CDec(dtPurBill.Rows(intcnt)("Amount")), 2), "F")
                                    decAmt = dblAssValue + CDec(strSplit(0).ToString)
                                    Col.Remove(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                    Col.Add(decAmt & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID") & "~" & dtPurBill.Rows(intcnt)("ClassificationID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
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
                                            Col.Add(DvOther(intcnt)("OtherAmount") & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0) & "~" & 1, CStr(strTaxID(0)))
                                        Else
                                            Dim strItem As String = Col.Item(CStr(strTaxID(0)))
                                            Dim strSplit As String() = strItem.Split("~")
                                            decAmt = DvOther(intcnt)("OtherAmount") + CDec(strSplit(0).ToString)
                                            Col.Remove(CStr(strTaxID(0)))
                                            Col.Add(decAmt & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0) & "~" & 1, CStr(strTaxID(0)))
                                        End If
                                    End If
                                End If
                            Next
                        End If

                        dt.Rows.Clear()
                        For intcnt = 1 To Col.Count
                            For inti As Integer = 0 To IntGSTEmunCount - 1
                                'dr = dt.NewRow
                                'Dim strItem As String = Col.Item(intcnt).ToString
                                'Dim strSplit As String() = strItem.Split("~")
                                'dr("%") = CDec(strSplit(1).ToString)
                                'dr("Ass.Value") = Format(CDec(strSplit(0).ToString), "F")
                                'dr("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                                'dr("TaxID") = CInt(strSplit(2).ToString)
                                dr = dt.NewRow
                                Dim strItem As String = Col.Item(intcnt).ToString
                                Dim strSplit As String() = strItem.Split("~")

                                'dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")
                                dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                If strSplit(3) = 1 Then
                                    If IntGSTEmun = 3 Then
                                        dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
                                        dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString), 2), "F")
                                        dr("TaxTypeID") = ModuleEnum.GSTEnum.IGST
                                        dr("TaxType") = ModuleEnum.GSTEnum.IGST.ToString
                                    ElseIf IntGSTEmun = 2 Then
                                        If inti = 0 Then
                                            dr("%") = Format(Math.Round(CDec(strSplit(1).ToString / 2), 2), "F")
                                            dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString / 2), 2), "F")
                                            dr("TaxTypeID") = ModuleEnum.GSTEnum.CGST
                                            dr("TaxType") = ModuleEnum.GSTEnum.CGST.ToString
                                        Else
                                            dr("%") = Format(Math.Round(CDec(strSplit(1).ToString / 2), 2), "F")
                                            dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString / 2), 2), "F")
                                            dr("TaxTypeID") = ModuleEnum.GSTEnum.SGST
                                            dr("TaxType") = ModuleEnum.GSTEnum.SGST.ToString
                                        End If
                                    ElseIf IntGSTEmun = 1 Then
                                        dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
                                        dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString), 2), "F")
                                        dr("TaxTypeID") = ModuleEnum.GSTEnum.IsVat
                                        dr("TaxType") = ModuleEnum.GSTEnum.IsVat.ToString
                                    End If
                                Else
                                    dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
                                    dr("Amount") = "0.00"
                                    If strSplit(3).ToString = "2" Then
                                        dr("TaxTypeID") = ModuleEnum.GSTEnum.NonGST
                                        dr("TaxType") = ModuleEnum.GSTEnum.NonGST.ToString
                                    Else
                                        dr("TaxTypeID") = ModuleEnum.GSTEnum.GSTExempted
                                        dr("TaxType") = ModuleEnum.GSTEnum.GSTExempted.ToString
                                    End If
                                End If
                                dr("TaxID") = CInt(strSplit(2).ToString)
                                dr("PurchaseReturnTaxID") = 0
                                dr("ClassificationID") = CInt(strSplit(3).ToString)
                                dr("ICURRENT_AMD") = "I"
                                dt.Rows.Add(dr)
                                dt.AcceptChanges()
                            Next
                        Next

                        HttpContext.Current.Session("PurReturnTax" & "_" & GID) = dt

                    Else

                        If cbovat.SelectedValue <> "-1" Then

                            For intcnt = 0 To dtPurBill.Rows.Count - 1
                                If Not IsDBNull(dtPurBill.Rows(intcnt)("Amount")) Then
                                    decAmt = decAmt + dtPurBill.Rows(intcnt)("Amount")
                                End If
                            Next

                            dt.Rows.Clear()
                            dr = dt.NewRow
                            Dim ds As New DataSet
                            Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
                            ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

                            'dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                            'dr("Ass.Value") = Format(decAmt, "F")
                            'dr("Amount") = Format(((decAmt / 100) * dr("%")), "F")
                            'dr("TaxID") = cbovat.SelectedValue
                            dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                            dblAssValue = Format(Math.Round(decAmt / (1 + (dr("%") / 100)), 2), "F")
                            dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                            dr("Amount") = Format(Math.Round((dblAssValue / 100) * dr("%"), 2), "F")
                            dr("TaxID") = cbovat.SelectedValue
                            dr("PurchaseReturnTaxID") = 0
                            dr("ClassificationID") = 0
                            dr("ICURRENT_AMD") = "I"
                            dt.Rows.Add(dr)
                            dt.AcceptChanges()
                            HttpContext.Current.Session("PurReturnTax" & "_" & GID) = dt

                        End If
                    End If
                End If

                Dim DVFin As New DataView
                DVFin = dt.DefaultView
                DVFin.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U'"
                gvtax.DataSource = DVFin
                gvtax.DataBind()
                pnltax.Update()
                'CalculateTotals()
            End If
            CalculateTotals()
        Catch ex As Exception
            Dim lbex As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub

    Public Sub CalculateTotals()
        Try
            Dim dbltotothamt As Double, totalamt As Double, totaltaxamt As Double, j As Integer
            'Dim Dvaq() As DataRow
            Dim Dvaq As DataView
            Dim DvaqOther() As DataRow
            Dim dblTaxabletotothamt As Double
            Dim dblnonTaxabletotothamt As Double
            Dim dbltotalAmt As Double

            'If Not HttpContext.Current.Session("SessPurRet") Is Nothing Then
            '    Dim dt As DataTable
            '    dt = CType(HttpContext.Current.Session("SessPurRet"), DataTable)
            '    If Not dt Is Nothing Then
            '        If dt.Rows.Count > 0 Then
            '            Dvaq = dt.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
            '            '   Dvaq.RowFilter = "ICURRENT_AMD<>'D'" ' AND ICURRENT_AMD<>'X'"
            '            For j = 0 To Dvaq.Length - 1
            '                If Not IsDBNull(Dvaq(j)("Amount")) Then
            '                    totalamt += Dvaq(j)("Amount")
            '                End If
            '            Next
            '        End If
            '    End If
            'End If


            ''If Not HttpContext.Current.Session("SessPurRet") Is Nothing Then
            ''    Dim dt As New DataTable
            ''    dt = CType(HttpContext.Current.Session("SessPurRet"), DataTable)
            ''    If Not dt Is Nothing Then
            ''        If dt.Rows.Count > 0 Then
            ''            Dvaq = dt.DefaultView
            ''            Dvaq.RowFilter = "ICURRENT_AMD<>'D'" ' AND ICURRENT_AMD<>'X'"
            ''            For j = 0 To Dvaq.Count - 1
            ''                If Not IsDBNull(Dvaq(j)("Amount")) Then
            ''                    totalamt += Dvaq(j)("Amount")
            ''                End If
            ''            Next
            ''        End If
            ''    End If
            ''End If


            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim dttax As DataTable = CType(HttpContext.Current.Session("PurReturnTax" & "_" & GID), System.Data.DataTable)

            'If Not HttpContext.Current.Session("PurReturnTax") Is Nothing Then
            '    Dvaq = dttax.Select("ICURRENT_AMD='I' OR ICURRENT_AMD='U' OR ICURRENT_AMD='N'")

            '    For j = 0 To Dvaq.Length - 1
            '        totaltaxamt += (Dvaq(j)("Ass.Value") / 100) * Dvaq(j)("%")
            '    Next
            'End If

            If Not HttpContext.Current.Session("SessPurRet" & "_" & GID) Is Nothing Then
                Dim dt As New DataTable
                dt = CType(HttpContext.Current.Session("SessPurRet" & "_" & GID), DataTable)
                If Not dt Is Nothing Then
                    If dt.Rows.Count > 0 Then
                        Dvaq = dt.DefaultView
                        Dvaq.RowFilter = "ICURRENT_AMD<>'D'" ' AND ICURRENT_AMD<>'X'"
                        For j = 0 To Dvaq.Count - 1
                            If Not IsDBNull(Dvaq(j)("Amount")) Then
                                totalamt += Dvaq(j)("Amount")
                            End If
                        Next
                    End If
                End If
            End If

            If Not HttpContext.Current.Session("PurReturnTax" & "_" & GID) Is Nothing Then
                Dvaq = dttax.DefaultView
                Dvaq.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U' OR ICURRENT_AMD='N'"
                For j = 0 To Dvaq.Count - 1
                    'Amount
                    totaltaxamt += (Dvaq(j)("Ass.Value") / 100) * Dvaq(j)("%")
                Next
            End If


            Dim dtother As System.Data.DataTable

            dtother = CType(HttpContext.Current.Session("PurRtn_OthCharge" & "_" & GID), System.Data.DataTable)

            Dim intj As Integer
            If (Not HttpContext.Current.Session("PurRtn_OthCharge" & "_" & GID) Is Nothing) Then
                DvaqOther = dbac.fn_UpdateDetail_Dt_DX(dtother)
                For intj = 0 To DvaqOther.Length - 1
                    If Not IsDBNull(DvaqOther(intj)("OtherAmount")) Then
                        If CDbl(DvaqOther(intj)("TaxPercent")) <> "0" Or CDbl(DvaqOther(intj)("TaxPercent")) <> "0.00" Then
                            dblTaxabletotothamt += CDbl(DvaqOther(intj)("OtherAmount"))
                        Else
                            dblnonTaxabletotothamt += CDbl(DvaqOther(intj)("OtherAmount"))
                        End If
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

            drtot = dttot.NewRow
            drtot("Description") = "Taxable Other Amount"
            drtot("Amount") = Format(dblTaxabletotothamt, "F")
            dttot.Rows.Add(drtot)

            drtot = dttot.NewRow
            drtot("Description") = "NonTaxable Other Amount"
            drtot("Amount") = Format(dblnonTaxabletotothamt, "F")
            dttot.Rows.Add(drtot)

            drtot = dttot.NewRow
            drtot("Description") = "Total Tax Amount"
            drtot("Amount") = Format(totaltaxamt, "F")
            dttot.Rows.Add(drtot)

            'drtot = dttot.NewRow
            'drtot("Description") = "Total Other Amount"
            'drtot("Amount") = Format(dbltotothamt, "F")
            'dttot.Rows.Add(drtot)

            drtot = dttot.NewRow
            drtot("Description") = "Grand Total Amount"
            'drtot("Amount") = Format(dbltotothamt + totaltaxamt + totalamt, "F")
            drtot("Amount") = Format(dblnonTaxabletotothamt + dblTaxabletotothamt + totaltaxamt + totalamt, "F")
            dttot.Rows.Add(drtot)
            dttot.AcceptChanges()

            gvtotal.DataSource = dttot
            gvtotal.DataBind()

            pnlGridTotal.Update()

        Catch ex As Exception
            'lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Try



            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)

            Dim ds As DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList
            Dim strParam As String = ""
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtAmount As TextBox = CType(headerRow.FindControl("txt_Amount"), TextBox)
            'txtAmount.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            strParam = dbac.fn_concat("PurchaseReturnid", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Request.QueryString("id"), 1)
            strParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 0)

            astrData.Add(strParam)
            astrSql.Add("SP_00415_S_PurRetItemDet")
            astrNme.Add("PurRet")
            If (HttpContext.Current.Session("PurchaseReturnflag") <> Nothing) Then
                ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

                If Not ds Is Nothing Then
                    HttpContext.Current.Session("PurRtn_OthCharge" & "_" & GID) = ds.Tables("PurRet3")
                    If ds.Tables("PurRet3").Rows.Count > 0 Then
                        usrctrlSecondLevel.GridViewDataBind("PurRtn_OthCharge" & "_" & GID)
                    End If
                End If
            End If
            CalculateTotals()
            loadtaxdropdown()
            LoadTaxGrid()
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub
    'Sub BeforeRowAdd(ByVal intRow As Int16, ByRef Cancel As Boolean, ByVal Ideagrid As GridView, ByVal lbl As Label)
    Sub BeforeRowAdd(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd
        Try
            Cancel = True
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)

            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim txtDesc As HiddenField = CType(headerRow.FindControl("txt_OtherCharges"), HiddenField)
            Dim dt As New DataTable
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            dt = CType(HttpContext.Current.Session("PurRtn_OthCharge" & "_" & GID), System.Data.DataTable)
            Dim dr() As DataRow
            'Umai 28-oct-2014 Avoid duplication
            Dim intIndex As Integer
            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If GVIdeaGrid.Rows(intIndex).Cells(2).Text = txtDesc.Value Then
                    Cancel = False
                    lblerrmsg.Text = "Other Charges - Duplication"
                    Exit For
                End If
            Next

            'If Not dt Is Nothing Then
            '    dr = dt.Select("OtherCharges_Id=" & txtDesc.Value)
            '    If (dr.Length >= 1) Then
            '        Cancel = False
            '        lblerrmsg.Text = "Other Charges - Duplication"
            '    End If
            'End If
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub
    '  Sub sb_BeforeRowEdit(ByVal intRow As Int16, ByRef Cancel As Boolean, ByVal lblerrmsg As Label, ByVal GVIdeaGrid As GridView)
    Sub BeforeRowEdit(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Try
            Cancel = True

            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim txtAmount As TextBox = CType(headerRow.FindControl("txt_Amount"), TextBox)
            'txtAmount.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            loadDropdown()
            objGridGen.sb_FocusTxt("txt_Amount", ParentObj, usrctrlSecondLevel)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        Return "PurRtn_OthCharge" & "_" & GID
    End Function
    Sub sb_GridFill() Implements ITIdeaGRIDEvents.GridFill
        CalculateTotals()
        loadDropdown()
        loadtaxdropdown()
    End Sub
    Public Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown
        Try

            Dim ds2 As DataSet = New System.Data.DataSet()
            Dim strparam As String = ""
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim AlTabname As ArrayList = New ArrayList

            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_Ctrl As DropDownList = CType(headerRow.FindControl("dd_OtherCharges"), DropDownList)

            txt_Ctrl.Enabled = True
            txt_Ctrl.CssClass = "txtbox"

            ArSQL.Add("sp_00411_s_OtherChargesTax")
            AlTabname.Add("OthCharge")
            ArParam.Add(strparam)
            ds2 = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, AlTabname)
            If Not ds2 Is Nothing Then
                If (ds2.Tables(0).Rows.Count > 0) Then
                    dbac.sb_SelectInAssign_SI(txt_Ctrl, "Name", "OtherChargeID", ds2.Tables("OthCharge"))
                End If
            End If
            Dim uptpnl As UpdatePanel = CType(usrctrThirdLevel.FindControl("UpdatePanelSecond"), UpdatePanel)
            uptpnl.Update()
        Catch ex As Exception
            Dim lbex As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Public Sub LoadServiceTaxPercent()

        Try

            Dim sp As HiddenField = CType(ParentObj.FindControl("hidservicetaxpercent"), HiddenField)
            Dim obj As Object, FLEVEL As Object
            FLEVEL = ParentObj.FindControl("FOURTHLEVEL")
            obj = FLEVEL.FindControl("SECONDLEVEL")
            Dim GVIdeaGrid2 As GridView
            GVIdeaGrid2 = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            If Not GVIdeaGrid2.HeaderRow Is Nothing Then
                Dim headerRow2 As GridViewRow = GVIdeaGrid2.HeaderRow
                Dim lblsp As Label = headerRow2.Cells(4).Controls(0)
                lblsp.Text = "Service Tax @ " & sp.Value & "%"
            End If

        Catch ex As Exception

        End Try
    End Sub

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol

    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub
End Class
