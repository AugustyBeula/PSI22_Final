Imports Microsoft.VisualBasic
Imports System.Data
Public Class Grid_SaleReturnOther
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


    Sub AfterRowUpdate(ByVal intRow As Int16) Implements ITIdeaGRIDEvents.AfterRowUpdate
        'Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
        'btnGridAdd.Style.Add("display", "none")
        LoadTaxGrid()
        loadtaxDropdown()
        loadDropdown()
        objGridGen.sb_Focusdd("dd_OtherCharges", ParentObj, usrctrlSecondLevel)
    End Sub
    Sub AfterRowAdd(ByVal intRowIndex As Int16) Implements ITIdeaGRIDEvents.AfterRowAdd

        LoadTaxGrid()
        loadtaxDropdown()
        loadDropdown()
        'Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
        'btnGridAdd.Style.Add("display", "none")
        objGridGen.sb_Focusdd("dd_OtherCharges", ParentObj, usrctrlSecondLevel)
    End Sub
    Sub BeforeRowUpdate(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate
        Cancel = True
    End Sub
    Sub AfterRowEdit(ByVal intRow As Int16) Implements ITIdeaGRIDEvents.AfterRowEdit
        LoadTaxGrid()
        'Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
        'btnGridAdd.Style.Add("display", "none")
    End Sub
    Sub BeforeRowDelete(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Cancel = True
    End Sub
    Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        'Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
        'btnGridAdd.Style.Add("display", "none")
        'CalculateTotals()
        LoadTaxGrid()
        loadtaxDropdown()
        objGridGen.sb_Focusdd("dd_OtherCharges", ParentObj, usrctrlSecondLevel)
        loadDropdown()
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
        'LoadServiceTaxPercent()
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
            Dim ID As String = HttpContext.Current.Request.QueryString("ID")
            If (ID <> "0" And ID <> Nothing And HttpContext.Current.Session("SalesReturnflag") <> Nothing) Then

                strParam = dbac.fn_concat("SaleReturnid", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ID, 1)
                strParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 0)

                astrData.Add(strParam)
                astrSql.Add("SP_00465_S_SalRetItemDet")
                astrNme.Add("SalRet")
                ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                If Not ds Is Nothing Then
                    HttpContext.Current.Session("SalReturnOthCharge" + "_" + GID) = ds.Tables("SalRet2")
                    If ds.Tables("SalRet2").Rows.Count > 0 Then
                        usrctrlSecondLevel.GridViewDataBind("SalReturnOthCharge" + "_" + GID)
                        LoadTaxGrid()
                    End If
                End If
            End If
            loadtaxDropdown()
            'CalculateTotals()
            'Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
            'btnGridAdd.Style.Add("display", "none")
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub
    'Sub BeforeRowAdd(ByVal intRow As Int16, ByRef Cancel As Boolean, ByVal Ideagrid As GridView, ByVal lbl As Label)
    Sub BeforeRowAdd(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd
        Try
            Cancel = True
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim txtDesc As HiddenField = CType(headerRow.FindControl("txt_OtherCharges"), HiddenField)
            Dim dt As New DataTable
            dt = CType(HttpContext.Current.Session("SalReturnOthCharge" + "_" + GID), System.Data.DataTable)

            'Umai 29-oct-2014 Avoid duplication
            Dim intIndex As Integer
            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If GVIdeaGrid.Rows(intIndex).Cells(2).Text = txtDesc.Value Then
                    Cancel = False
                    lblerrmsg.Text = "Other Charges - Duplication"
                    Exit For
                End If
            Next


            'Dim dr() As DataRow
            'dr = dt.Select("OtherCharges_Id=" & txtDesc.Value)
            'If (dr.Length >= 1) Then
            '    Cancel = False
            '    lblerrmsg.Text = "Other Charges - Duplication"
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
        Return "SalReturnOthCharge" + "_" + GID
    End Function
    Sub sb_GridFill() Implements ITIdeaGRIDEvents.GridFill
        LoadTaxGrid()
        CalculateTotals()
        loadDropdown()
        loadtaxDropdown()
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
            'Header row is only present once the grid's static row is built. When gridFill
            'runs from the page's Page_Load this can fire mid-bind (header not ready yet);
            'skip now and let a later pass (post-bind) populate the dropdown.
            If GVIdeaGrid Is Nothing OrElse GVIdeaGrid.HeaderRow Is Nothing Then Exit Sub
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_Ctrl As DropDownList = CType(headerRow.FindControl("dd_OtherCharges"), DropDownList)
            'Header template controls may not be materialised yet on an early/mid-bind pass.
            If txt_Ctrl Is Nothing Then Exit Sub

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

    Public Sub LoadTaxGrid()
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim isvat As CheckBox = CType(ParentObj.Parent.FindControl("chkVat"), CheckBox)
            Dim cboTax As DropDownList = CType(ParentObj.Parent.FindControl("cboTax"), DropDownList)
            Dim gvtax As GridView = CType(ParentObj.Parent.FindControl("gvtax"), GridView)
            Dim pnltax As UpdatePanel = CType(ParentObj.Parent.FindControl("pnltax"), UpdatePanel)
            Dim hidsr As HiddenField = CType(ParentObj.Parent.FindControl("hidsr"), HiddenField)
            'Items are stored under the GID-suffixed key (see sb_LoadInvoiceDet in the page
            'and lines 840/858 below). The old un-suffixed "SessSalesRet" is only set by a
            'stray late copy, so it is Nothing on form open -> NRE. Read suffixed, fall back.
            Dim dtSaleRet As DataTable = CType(HttpContext.Current.Session("SessSalesRet" + "_" + GID), DataTable)
            If dtSaleRet Is Nothing Then dtSaleRet = CType(HttpContext.Current.Session("SessSalesRet"), DataTable)
            'No items table yet (brand-new return) -> no item tax to compute; avoid NRE.
            If dtSaleRet Is Nothing Then Exit Sub

            Dim chkGST As CheckBox = CType(ParentObj.Parent.FindControl("chkisGST"), CheckBox)
            Dim hidCustomerStateID As HiddenField = CType(ParentObj.Parent.FindControl("hidCustomerStateID"), HiddenField)
            Dim intSameState As Integer

            Dim cboGSTBillType As DropDownList = CType(ParentObj.Parent.FindControl("cboGSTBillType"), DropDownList)

            Dim dblAssValue As Double = "0.00"

            Dim strCurrentMode As String = "ICURRENT_AMD='X'"

            Dim dtOtherChgTax As DataTable = CType(HttpContext.Current.Session("SalReturnOthCharge" + "_" + GID), DataTable)

            Dim drPRetOther() As DataRow

            If (cboGSTBillType.SelectedValue = 1 Or cboGSTBillType.SelectedValue = 3 Or cboGSTBillType.SelectedValue = 5) Then

                If Not HttpContext.Current.Session("SalReturnOthCharge" + "_" + GID) Is Nothing Then
                    drPRetOther = dbac.fn_UpdateDetail_Dt_X(dtOtherChgTax)
                End If

                Dim i As Int16
                If (dtSaleRet.Rows.Count >= 1) Then
                    Dim drDel() As DataRow
                    drDel = dtSaleRet.Select(strCurrentMode)
                    If (drDel.Length >= 1) Then
                        For i = 0 To drDel.Length - 1
                            Dim delIndex As Int16 = dtSaleRet.Rows.IndexOf(drDel(i))
                            dtSaleRet.Rows(delIndex).Delete()
                        Next
                    End If
                End If
                dtSaleRet.AcceptChanges()

                Dim dt As New DataTable
                Dim dtSess As New DataTable
                Dim dr As DataRow
                Dim intcnt As Int16 = 0
                Dim intcnt1 As Int16 = 0
                Dim decAmt As Decimal
                Dim Col As New Collection

                dt.Columns.Add("TaxType", GetType(String))
                dt.Columns.Add("%", GetType(Decimal))
                dt.Columns.Add("Ass.Value", GetType(Decimal))
                dt.Columns.Add("Amount", GetType(Decimal))
                dt.Columns.Add("TaxID", GetType(Integer))
                dt.Columns.Add("TaxTypeID", GetType(Integer))
                dt.Columns.Add("SalesReturnTaxID", GetType(Integer))
                dt.Columns.Add("ICURRENT_AMD", GetType(Char))
                If hidsr.Value <> "0" And hidsr.Value <> "" Then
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
                        Dv = dtSaleRet.Select("ICURRENT_AMD<>'D'")
                        For intcnt = 0 To Dv.Length - 1
                            If Col.Contains(CStr(Dv(intcnt)("TaxID"))) = False Then
                                Col.Add(Dv(intcnt)("Amount") & "~" & Dv(intcnt)("VatPer") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                            Else
                                Dim strItem As String = Col.Item(CStr(Dv(intcnt)("TaxID")))
                                Dim strSplit As String() = strItem.Split("~")
                                decAmt = Dv(intcnt)("Amount") + CDec(strSplit(0).ToString)
                                Col.Remove(CStr(Dv(intcnt)("TaxID")))
                                Col.Add(decAmt & "~" & Dv(intcnt)("VatPer") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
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

                        Dim dtSaleRetTax As DataTable
                        'If Not HttpContext.Current.Session("SalReturnTax") Is Nothing Then
                        dtSaleRetTax = CType(HttpContext.Current.Session("SalReturnTax" + "_" + GID), DataTable)

                        Dim intj As Integer

                        For intj = 0 To dtSaleRetTax.Rows.Count - 1
                            If Col.Contains(CStr(dtSaleRetTax.Rows(intj)("TaxID"))) = False Then
                                dtSaleRetTax.Rows(intj)("ICURRENT_AMD") = "D"
                                dtSaleRetTax.AcceptChanges()
                            Else
                                If dtSaleRetTax.Rows(intj)("TaxTypeID") = 1 And intSameState = 1 Then
                                    Dim strItem As String = Col.Item(CStr(dtSaleRetTax.Rows(intj)("TaxID"))).ToString
                                    Dim strSplit As String() = strItem.Split("~")
                                    dtSaleRetTax.Rows(intj)("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                    If intSameState = 1 Then
                                        dtSaleRetTax.Rows(intj)("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * (CDec(strSplit(1).ToString))), 2), "F")
                                    Else
                                        dtSaleRetTax.Rows(intj)("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * (CDec(strSplit(1).ToString) / 2)), 2), "F")
                                    End If
                                    dtSaleRetTax.Rows(intj)("ICURRENT_AMD") = "U"
                                    dtSaleRetTax.AcceptChanges()
                                ElseIf (dtSaleRetTax.Rows(intj)("TaxTypeID") = 2 Or dtSaleRetTax.Rows(intj)("TaxTypeID") = 3) And intSameState = 2 Then
                                    Dim strItem As String = Col.Item(CStr(dtSaleRetTax.Rows(intj)("TaxID"))).ToString
                                    Dim strSplit As String() = strItem.Split("~")
                                    dtSaleRetTax.Rows(intj)("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                    If intSameState = 1 Then
                                        dtSaleRetTax.Rows(intj)("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * (CDec(strSplit(1).ToString))), 2), "F")
                                    Else
                                        dtSaleRetTax.Rows(intj)("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * (CDec(strSplit(1).ToString) / 2)), 2), "F")
                                    End If
                                    dtSaleRetTax.Rows(intj)("ICURRENT_AMD") = "U"
                                    dtSaleRetTax.AcceptChanges()
                                Else
                                    dtSaleRetTax.Rows(intj)("ICURRENT_AMD") = "D"
                                    dtSaleRetTax.AcceptChanges()
                                End If
                                'Dim strItem As String = Col.Item(CStr(dtSaleRetTax.Rows(intj)("TaxID"))).ToString
                                'Dim strSplit As String() = strItem.Split("~")
                                'dtSaleRetTax.Rows(intj)("Ass.Value") = Format(CDec(strSplit(0).ToString), "F")
                                'dtSaleRetTax.Rows(intj)("Amount") = Format((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString), "F")
                                'dtSaleRetTax.Rows(intj)("ICURRENT_AMD") = "U"
                                'dtSaleRetTax.AcceptChanges()
                            End If
                        Next



                        For intcnt = 1 To Col.Count
                            Dim strItem As String = Col.Item(intcnt).ToString
                            Dim strSplit As String() = strItem.Split("~")
                            Dim DvTaxAdd() As Data.DataRow
                            If intSameState = 1 Then
                                DvTaxAdd = dtSaleRetTax.Select("TaxID=" & CInt(strSplit(2).ToString) & "AND TaxTypeId=1")
                            Else
                                DvTaxAdd = dtSaleRetTax.Select("TaxID=" & CInt(strSplit(2).ToString) & "AND (Taxtypeid=2 or Taxtypeid =3)")
                            End If
                            For intcnt1 = 1 To intSameState
                                If DvTaxAdd.Length = 0 Then
                                    dr = dtSaleRetTax.NewRow
                                    'dr("%") = CDec(strSplit(1).ToString)
                                    dr("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                    'dr("Amount") = Format(Math.Round((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString), 2), "F")
                                    dr("TaxID") = CInt(strSplit(2).ToString)
                                    If intSameState = 1 Then   'For applying GST Within Same or Different state Umai 24-Jun-2017
                                        dr("%") = CDec(strSplit(1).ToString)
                                        dr("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), 2), "F")
                                        dr("TaxTypeID") = ModuleEnum.GSTEnum.IGST
                                        dr("TaxType") = ModuleEnum.GSTEnum.IGST.ToString
                                    Else
                                        dr("%") = Format(Math.Round((CDec(strSplit(1).ToString) / 2), 2), "F")
                                        dr("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * (CDec(strSplit(1).ToString) / 2)), 2), "F")
                                        If intcnt1 = 1 Then
                                            dr("TaxTypeID") = ModuleEnum.GSTEnum.CGST
                                            dr("TaxType") = ModuleEnum.GSTEnum.CGST.ToString
                                        Else
                                            dr("TaxTypeID") = ModuleEnum.GSTEnum.SGST
                                            dr("TaxType") = ModuleEnum.GSTEnum.SGST.ToString
                                        End If
                                    End If
                                    dr("SalesReturnTaxID") = 0
                                    dr("ICURRENT_AMD") = "I"
                                    dtSaleRetTax.Rows.Add(dr)
                                    dtSaleRetTax.AcceptChanges()
                                End If
                            Next
                        Next
                        dt = dtSaleRetTax
                        HttpContext.Current.Session("SalReturnTax" + "_" + GID) = dtSaleRetTax
                    Else
                        If isvat.Checked = True Then
                            Dim Dv() As Data.DataRow
                            Dv = dtSaleRet.Select("ICURRENT_AMD<>'D'")
                            For intcnt = 0 To Dv.Length - 1
                                If Col.Contains(CStr(Dv(intcnt)("TaxID"))) = False Then
                                    Col.Add(Dv(intcnt)("Amount") & "~" & Dv(intcnt)("VatPer") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                                Else
                                    Dim strItem As String = Col.Item(CStr(Dv(intcnt)("TaxID")))
                                    Dim strSplit As String() = strItem.Split("~")
                                    decAmt = Dv(intcnt)("Amount") + CDec(strSplit(0).ToString)
                                    Col.Remove(CStr(Dv(intcnt)("TaxID")))
                                    Col.Add(decAmt & "~" & Dv(intcnt)("VatPer") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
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

                            Dim dtSaleRetTax As DataTable
                            'If Not HttpContext.Current.Session("SalReturnTax") Is Nothing Then
                            dtSaleRetTax = CType(HttpContext.Current.Session("SalReturnTax" + "_" + GID), DataTable)

                            Dim intj As Integer

                            For intj = 0 To dtSaleRetTax.Rows.Count - 1
                                If Col.Contains(CStr(dtSaleRetTax.Rows(intj)("TaxID"))) = False Then
                                    dtSaleRetTax.Rows(intj)("ICURRENT_AMD") = "D"
                                    dtSaleRetTax.AcceptChanges()
                                Else
                                    Dim strItem As String = Col.Item(CStr(dtSaleRetTax.Rows(intj)("TaxID"))).ToString
                                    Dim strSplit As String() = strItem.Split("~")
                                    dtSaleRetTax.Rows(intj)("Ass.Value") = Format(CDec(strSplit(0).ToString), "F")
                                    dtSaleRetTax.Rows(intj)("Amount") = Format((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString), "F")
                                    dtSaleRetTax.Rows(intj)("ICURRENT_AMD") = "U"
                                    dtSaleRetTax.AcceptChanges()
                                End If
                            Next
                            '
                            For intcnt = 1 To Col.Count
                                Dim strItem As String = Col.Item(intcnt).ToString
                                Dim strSplit As String() = strItem.Split("~")
                                Dim DvTaxAdd() As Data.DataRow
                                DvTaxAdd = dtSaleRetTax.Select("TaxID=" & CInt(strSplit(2).ToString))
                                If DvTaxAdd.Length = 0 Then
                                    dr = dtSaleRetTax.NewRow
                                    dr("%") = CDec(strSplit(1).ToString)
                                    dr("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                    dr("Amount") = Format(Math.Round((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString), 2), "F")
                                    dr("TaxID") = CInt(strSplit(2).ToString)
                                    dr("TaxTypeID") = ModuleEnum.GSTEnum.IsVat
                                    dr("TaxType") = ModuleEnum.GSTEnum.IsVat.ToString
                                    dr("SalesReturnTaxID") = 0
                                    dr("ICURRENT_AMD") = "I"
                                    dtSaleRetTax.Rows.Add(dr)
                                    dtSaleRetTax.AcceptChanges()
                                End If
                            Next
                            dt = dtSaleRetTax
                            HttpContext.Current.Session("SalReturnTax" + "_" + GID) = dtSaleRetTax

                        Else
                            If cboTax.Text <> "-1" Then
                                Dim dtSaleRetTax As DataTable = CType(HttpContext.Current.Session("SalReturnTax" + "_" + GID), DataTable)
                                Dim intj As Integer
                                For intj = 0 To dtSaleRetTax.Rows.Count - 1
                                    dtSaleRetTax.Rows(intj)("ICURRENT_AMD") = "D"
                                    dtSaleRetTax.AcceptChanges()
                                Next
                                Dim Dv() As Data.DataRow
                                Dv = dtSaleRet.Select("ICURRENT_AMD<>'D'")
                                For intcnt = 0 To Dv.Length - 1
                                    decAmt = decAmt + Dv(intcnt)("Amount")
                                Next

                                'Other Charges Grid
                                If Not dtOtherChgTax Is Nothing Then
                                    Dim DvOther() As Data.DataRow
                                    DvOther = dbac.fn_UpdateDetail_Dt_DX(dtOtherChgTax)
                                    For intcnt = 0 To DvOther.Length - 1
                                        Dim strTaxID() As String = DvOther(intcnt)("Tax_Id").ToString.Split("/")

                                        If strTaxID(0) <> "-1" Then
                                            If Not IsDBNull(DvOther(intcnt)("OtherAmount")) Then
                                                decAmt = decAmt + DvOther(intcnt)("OtherAmount")
                                            End If
                                        End If
                                    Next
                                End If

                                dr = dtSaleRetTax.NewRow
                                Dim ds As New DataSet
                                Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboTax.Text, 0)
                                ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")
                                dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                                dr("Ass.Value") = Format(Math.Round(decAmt, 2), "F")
                                dr("Amount") = Format(Math.Round((decAmt / 100) * dr("%"), 2), "F")
                                dr("TaxID") = cboTax.Text
                                dr("TaxType") = ModuleEnum.GSTEnum.NonVat.ToString
                                dr("TaxTypeID") = ModuleEnum.GSTEnum.NonVat
                                dr("SalesReturnTaxID") = 0
                                dr("ICURRENT_AMD") = "I"
                                dtSaleRetTax.Rows.Add(dr)
                                dtSaleRetTax.AcceptChanges()
                                HttpContext.Current.Session("SalReturnTax" + "_" + GID) = dtSaleRetTax
                                dt = dtSaleRetTax

                            End If
                        End If
                    End If

                    'End If
                Else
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

                        For intcnt = 0 To dtSaleRet.Rows.Count - 1
                            If Not IsDBNull(dtSaleRet.Rows(intcnt)("TaxID")) Then
                                If Col.Contains(CStr(dtSaleRet.Rows(intcnt)("TaxID"))) = False Then
                                    Col.Add(dtSaleRet.Rows(intcnt)("Amount") & "~" & dtSaleRet.Rows(intcnt)("VatPer") & "~" & dtSaleRet.Rows(intcnt)("TaxID"), CStr(dtSaleRet.Rows(intcnt)("TaxID")))
                                Else
                                    Dim strItem As String = Col.Item(CStr(dtSaleRet.Rows(intcnt)("TaxID")))
                                    Dim strSplit As String() = strItem.Split("~")
                                    decAmt = dtSaleRet.Rows(intcnt)("Amount") + CDec(strSplit(0).ToString)
                                    Col.Remove(CStr(dtSaleRet.Rows(intcnt)("TaxID")))
                                    Col.Add(decAmt & "~" & dtSaleRet.Rows(intcnt)("VatPer") & "~" & dtSaleRet.Rows(intcnt)("TaxID"), CStr(dtSaleRet.Rows(intcnt)("TaxID")))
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
                                ' dr("%") = CDec(strSplit(1).ToString)
                                dr("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                dr("TaxID") = CInt(strSplit(2).ToString)
                                'dr("Amount") = Format((CDbl(dr("Ass.Value")) - (((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)))), "F")
                                If intSameState = 1 Then   'For applying GST Within Same or Different state Umai 24-Jun-2017
                                    dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
                                    dr("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), 2), "F")
                                    dr("TaxTypeID") = ModuleEnum.GSTEnum.IGST
                                    dr("TaxType") = ModuleEnum.GSTEnum.IGST.ToString
                                Else
                                    dr("%") = Format(Math.Round((CDec(strSplit(1).ToString) / 2), 2), "F")
                                    dr("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * (CDec(strSplit(1).ToString) / 2)), 2), "F")
                                    If intcnt1 = 1 Then
                                        dr("TaxTypeID") = ModuleEnum.GSTEnum.CGST
                                        dr("TaxType") = ModuleEnum.GSTEnum.CGST.ToString
                                    Else
                                        dr("TaxTypeID") = ModuleEnum.GSTEnum.SGST
                                        dr("TaxType") = ModuleEnum.GSTEnum.SGST.ToString
                                    End If
                                End If
                                'dr("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), 2), "F")
                                dr("SalesReturnTaxID") = 0
                                dr("ICURRENT_AMD") = "I"
                                dt.Rows.Add(dr)
                                dt.AcceptChanges()
                            Next
                        Next

                        HttpContext.Current.Session("SalReturnTax" + "_" + GID) = dt
                    Else
                        If isvat.Checked = True Then
                            'For intcnt = 0 To dtSaleRet.Rows.Count - 1
                            '    If Not IsDBNull(dtSaleRet.Rows(intcnt)("TaxID")) Then 'shan
                            '        If Col.Contains(CStr(dtSaleRet.Rows(intcnt)("TaxID"))) = False Then
                            '            Col.Add(dtSaleRet.Rows(intcnt)("Amount") & "~" & dtSaleRet.Rows(intcnt)("VatPer") & "~" & dtSaleRet.Rows(intcnt)("TaxID"), CStr(dtSaleRet.Rows(intcnt)("TaxID")))
                            '            '    End If
                            '        Else
                            '            '    If Not IsDBNull(dtSaleRet.Rows(intcnt)("TaxID")) Then
                            '            Dim strItem As String = Col.Item(CStr(dtSaleRet.Rows(intcnt)("TaxID")))
                            '            Dim strSplit As String() = strItem.Split("~")
                            '            decAmt = Format(dtSaleRet.Rows(intcnt)("Amount") + CDec(strItem(0).ToString), "F")
                            '            Col.Remove(CStr(dtSaleRet.Rows(intcnt)("TaxID")))
                            '            Col.Add(decAmt & "~" & dtSaleRet.Rows(intcnt)("VatPer") & "~" & dtSaleRet.Rows(intcnt)("TaxID"), CStr(dtSaleRet.Rows(intcnt)("TaxID")))
                            '        End If
                            '    End If
                            'Next

                            For intcnt = 0 To dtSaleRet.Rows.Count - 1
                                If Not IsDBNull(dtSaleRet.Rows(intcnt)("TaxID")) Then
                                    If Col.Contains(CStr(dtSaleRet.Rows(intcnt)("TaxID"))) = False Then
                                        Col.Add(dtSaleRet.Rows(intcnt)("Amount") & "~" & dtSaleRet.Rows(intcnt)("VatPer") & "~" & dtSaleRet.Rows(intcnt)("TaxID"), CStr(dtSaleRet.Rows(intcnt)("TaxID")))
                                    Else
                                        Dim strItem As String = Col.Item(CStr(dtSaleRet.Rows(intcnt)("TaxID")))
                                        Dim strSplit As String() = strItem.Split("~")
                                        decAmt = dtSaleRet.Rows(intcnt)("Amount") + CDec(strSplit(0).ToString)
                                        Col.Remove(CStr(dtSaleRet.Rows(intcnt)("TaxID")))
                                        Col.Add(decAmt & "~" & dtSaleRet.Rows(intcnt)("VatPer") & "~" & dtSaleRet.Rows(intcnt)("TaxID"), CStr(dtSaleRet.Rows(intcnt)("TaxID")))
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
                                dr = dt.NewRow
                                Dim strItem As String = Col.Item(intcnt).ToString
                                Dim strSplit As String() = strItem.Split("~")
                                dr("%") = CDec(strSplit(1).ToString)
                                dr("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                dr("TaxType") = ModuleEnum.GSTEnum.IsVat.ToString
                                dr("TaxTypeID") = ModuleEnum.GSTEnum.IsVat
                                'dr("Amount") = Format((CDbl(dr("Ass.Value")) - (((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)))), "F")
                                dr("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), 2), "F")
                                dr("TaxID") = CInt(strSplit(2).ToString)
                                dr("SalesReturnTaxID") = 0
                                dr("ICURRENT_AMD") = "I"
                                dt.Rows.Add(dr)
                                dt.AcceptChanges()
                            Next

                            HttpContext.Current.Session("SalReturnTax" + "_" + GID) = dt
                        Else
                            ' If isvat.Checked <> False Then
                            If cboTax.Text <> "-1" Then

                                dt.Rows.Clear()
                                dr = dt.NewRow
                                Dim ds As New DataSet
                                Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboTax.Text, 0)
                                ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

                                dr("%") = ds.Tables("Tax").Rows(0)("Tax")

                                If Not dtSaleRet Is Nothing Then
                                    If dtSaleRet.Rows.Count > 0 Then
                                        If Not IsDBNull(dtSaleRet.Rows(intcnt)("Amount")) Then 'shan
                                            For intcnt = 0 To dtSaleRet.Rows.Count - 1
                                                decAmt = decAmt + dtSaleRet.Rows(intcnt)("Amount")
                                            Next
                                        End If
                                    End If
                                End If

                                'If Not dtOtherChgTax Is Nothing Then
                                '    Dim DvOther() As Data.DataRow
                                '    DvOther = dtOtherChgTax.Select("ICURRENT_AMD<>'X'")

                                '    For intcnt = 0 To DvOther.Length - 1
                                '        Dim strTaxID() As String = DvOther(intcnt)("Tax_Id").ToString.Split("/")

                                '        If strTaxID(0) <> "-1" Then
                                '            If strTaxID(0) <> "" Then
                                '                If Col.Contains(CStr(strTaxID(0))) = False Then
                                '                    Col.Add(DvOther(intcnt)("OtherAmount") & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0), CStr(strTaxID(0)))
                                '                Else
                                '                    Dim strItem As String = Col.Item(CStr(strTaxID(0)))
                                '                    Dim strSplit As String() = strItem.Split("~")
                                '                    decAmt = DvOther(intcnt)("OtherAmount") + CDec(strSplit(0).ToString)
                                '                    decAmt = Math.Round(CDbl(decAmt), 2)
                                '                    Col.Remove(CStr(strTaxID(0)))
                                '                    Col.Add(decAmt & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0), CStr(strTaxID(0)))
                                '                End If
                                '            End If
                                '        End If
                                '    Next
                                'End If

                                If Not dtOtherChgTax Is Nothing Then
                                    Dim DvOther() As Data.DataRow
                                    DvOther = dtOtherChgTax.Select("ICURRENT_AMD<>'X'")
                                    For intcnt = 0 To DvOther.Length - 1
                                        Dim strTaxID() As String = DvOther(intcnt)("Tax_Id").ToString.Split("/")

                                        If strTaxID(0) <> "-1" Then
                                            If Not IsDBNull(DvOther(intcnt)("OtherAmount")) Then
                                                decAmt = decAmt + DvOther(intcnt)("OtherAmount")
                                            End If
                                        End If
                                    Next
                                End If

                                'dt.Rows.Clear()
                                'dr = dt.NewRow
                                'Dim ds As New DataSet
                                'Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboTax.Text, 0)
                                'ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

                                'dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                                dr("Ass.Value") = Format(Math.Round(decAmt, 2), "F")
                                dr("TaxType") = ModuleEnum.GSTEnum.NonVat.ToString
                                dr("TaxTypeID") = ModuleEnum.GSTEnum.NonVat
                                dr("Amount") = Format(Math.Round((decAmt / 100) * dr("%"), 2), "F")
                                dr("TaxID") = cboTax.Text
                                dr("SalesReturnTaxID") = 0
                                dr("ICURRENT_AMD") = "I"
                                dt.Rows.Add(dr)
                                dt.AcceptChanges()
                                HttpContext.Current.Session("SalReturnTax" + "_" + GID) = dt

                            End If
                        End If
                    End If
                End If


                Dim DVFin As New DataView
                DVFin = dt.DefaultView
                DVFin.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U'"
                'dbac.fn_UpdateDetail_Dt_NDX(dt)
                Dim lblTax As Label = CType(ParentObj.Parent.FindControl("lblTax"), Label)
                Dim upnlTax As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlTax"), UpdatePanel)
                If DVFin.Count > 0 Then
                    lblTax.Style.Add("display", "table-cell")
                    upnlTax.Update()
                Else
                    lblTax.Style.Add("display", "none")
                    upnlTax.Update()
                End If

                gvtax.DataSource = DVFin
                gvtax.DataBind()

                pnltax.Update()
            End If
            CalculateTotals()
        Catch ex As Exception
            'lblerrmsg.Text = ex.Message
        End Try

    End Sub
    Public Sub CalculateTotals()
        Try
            Dim hidCustomerStateID As HiddenField = CType(ParentObj.Parent.FindControl("hidCustomerStateID"), HiddenField)
            Dim intSameState As Integer

            If CInt(hidCustomerStateID.Value) = CInt(HttpContext.Current.Session("BranchStateID")) Then
                intSameState = 2
            Else
                intSameState = 1
            End If
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim dbltotothamt As Double, totalamt As Double, totaltaxamt As Double, j As Integer
            Dim dbltotgrandamt As Double
            Dim Dvaq() As Data.DataRow
            Dim dt As DataTable = CType(HttpContext.Current.Session("SessSalesRet" + "_" + GID), System.Data.DataTable)
            Dim dblTaxOtherCharge As Double = 0
            'If Not HttpContext.Current.Session("SessSalesRet") Is Nothing Then
            '    Dim dt As DataTable
            '    dt = CType(HttpContext.Current.Session("SessSalesRet"), DataTable)
            '    If Not dt Is Nothing Then
            '        If dt.Rows.Count > 0 Then
            '            'Dvaq = dt.DefaultView
            '            'Dvaq.RowFilter = "ICURRENT_AMD<>'D'"
            '            dbac.fn_UpdateDetail_Dt_DX(dt)
            '            For j = 0 To dt.Rows.Count - 1
            '                If Not IsDBNull(dt.Rows(j)("Amount")) Then
            '                    totalamt += dt.Rows(j)("Amount")
            '                End If
            '            Next
            '        End If
            '    End If
            'End If
            If Not HttpContext.Current.Session("SessSalesRet" + "_" + GID) Is Nothing Then

                Dvaq = dt.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")

                For j = 0 To Dvaq.Length - 1
                    totalamt += Dvaq(j)("Amount")
                Next
            End If


            Dim dttax As DataTable = CType(HttpContext.Current.Session("SalReturnTax" + "_" + GID), System.Data.DataTable)

            'If Not HttpContext.Current.Session("SalReturnTax") Is Nothing Then
            '    'Dvaq = dttax.DefaultView
            '    'Dvaq.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U' OR ICURRENT_AMD='N'"
            '    Dim drTax() As DataRow
            '    drTax = dbac.fn_UpdateDetail_Dt_NDX(dttax)
            '    For j = 0 To drTax.Length - 1
            '        totalamt += drTax(j)("Ass.Value")
            '        totaltaxamt += drTax(j)("Amount")
            '    Next
            'End If
            If Not HttpContext.Current.Session("SalReturnTax" + "_" + GID) Is Nothing Then

                Dvaq = dttax.Select("ICURRENT_AMD='I' OR ICURRENT_AMD='U' OR ICURRENT_AMD='N'")
                For j = 0 To Dvaq.Length - 1
                    If intSameState = 1 Then
                        'totalamt += Dvaq(j)("Ass.Value")
                        totaltaxamt += Dvaq(j)("Amount")
                    Else
                        If (Dvaq(j)("TaxTypeID") <> 3) Then
                            'totalamt += Dvaq(j)("Ass.Value")
                        End If
                        totaltaxamt += Dvaq(j)("Amount")
                    End If

                Next
            End If

            Dim dtother As System.Data.DataTable
            dtother = CType(HttpContext.Current.Session("SalReturnOthCharge" + "_" + GID), System.Data.DataTable)
            Dim intj As Integer
            'Dim drOther() As DataRow
            'If (Not HttpContext.Current.Session("SalReturnOthCharge") Is Nothing) Then
            '    drOther = dbac.fn_UpdateDetail_Dt_DX(dtother)
            '    For intj = 0 To drOther.Length - 1
            '        dbltotothamt += CDbl(drOther(intj)("OtherAmount"))
            '    Next
            'End If



            If (Not HttpContext.Current.Session("SalReturnOthCharge" + "_" + GID) Is Nothing) Then
                Dvaq = dtother.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
                For intj = 0 To Dvaq.Length - 1
                    Dim strTaxableID() As String = Dvaq(intj)("OtherCharges_Id").ToString.Split("/")
                    If strTaxableID(1) = 1 Then
                        dblTaxOtherCharge += Format(CDbl(Dvaq(intj)("OtherAmount")), "F")
                    Else
                        dbltotothamt += Format(CDbl(Dvaq(intj)("OtherAmount")), "F")
                    End If

                    'For intj = 0 To Dvaq.Length - 1
                    '    dbltotothamt += CDbl(Dvaq(intj)("OtherAmount"))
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

            'drtot = dttot.NewRow
            'drtot("Description") = "Total Other Amount"
            'drtot("Amount") = Format(dbltotothamt, "F")
            'dttot.Rows.Add(drtot)
            'drtot = dttot.NewRow

            'dbltotgrandamt = Math.Round(dbltotothamt, 2) + Math.Round(totaltaxamt, 2) + Math.Round(totalamt, 2) + Math.Round(dblTaxOtherCharge, 2)
            'drtot = dttot.NewRow
            'drtot("Description") = "Grand Total Amount"

            'dbltotgrandamt = Format(dbltotothamt + totaltaxamt + totalamt, "F")


            'Nathan
            ''Dim strdbltotgrandamt As String = CStr(dbltotgrandamt)
            ''Dim strGrandTotalSplit() As String = strdbltotgrandamt.Split(".")
            ''If strGrandTotalSplit.Length > 1 Then
            ''    If CDbl(strGrandTotalSplit(1)) > 50 Then
            ''        drtot("Amount") = Format(Math.Ceiling(dbltotgrandamt), "F")
            ''    Else
            ''        drtot("Amount") = Format(Math.Floor(dbltotgrandamt), "F")
            ''    End If
            ''Else
            'drtot("Amount") = Format(dbltotgrandamt, "F")
            ''End If
            'Nathan

            Dim dbltamt As Double = 0
            dbltamt = Math.Round(dbltotothamt, 2) + Math.Round(totaltaxamt, 2) + Math.Round(totalamt, 2) + Math.Round(dblTaxOtherCharge, 2)

            drtot = dttot.NewRow
            drtot("Description") = "Sub Total Amount"
            drtot("Amount") = Format(dbltamt, "F")
            dttot.Rows.Add(drtot)
            Dim tot As Decimal = Format(dbltamt, "F")
            drtot = dttot.NewRow
            drtot("Description") = "Round Off"
            Dim strTot As String = CStr(tot)
            Dim strTotSplit() As String = strTot.Split(".")
            If strTotSplit.Length > 1 Then
                If CDbl(strTotSplit(1)) >= 50 Then
                    drtot("Amount") = Format(Math.Ceiling(tot) - (tot), "F")
                Else
                    drtot("Amount") = Format(Math.Floor(tot) - (tot), "F")
                End If
            Else
                drtot("Amount") = 0
            End If
            dttot.Rows.Add(drtot)
            drtot = dttot.NewRow
            drtot("Description") = "Grand Total Amount"
            If strTotSplit.Length > 1 Then
                If CDbl(strTotSplit(1)) >= 50 Then
                    drtot("Amount") = Format(Math.Ceiling(tot), "F")
                Else
                    drtot("Amount") = Format(Math.Floor(tot), "F")
                End If
            Else
                drtot("Amount") = Format(tot, "F")
            End If

            dttot.Rows.Add(drtot)
            dttot.AcceptChanges()
            gvtotal.DataSource = dttot
            gvtotal.DataBind()
            pnlGridTotal.Update()
        Catch ex As Exception
            'lblerrmsg.Text = ex.Message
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

    'Public Sub loadtaxDropdown() Implements ITIdeaGRIDEvents.loadtaxDropdown

    'End Sub

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol

    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub
    Public Sub loadtaxDropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown
        Try
            Dim ds2 As DataSet = New System.Data.DataSet()
            Dim strparam As String = ""
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim AlTabname As ArrayList = New ArrayList

            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            'Header row may not be built yet if this fires mid-bind (gridFill from Page_Load);
            'skip now and let a later post-bind pass populate the tax dropdown.
            If GVIdeaGrid Is Nothing OrElse GVIdeaGrid.HeaderRow Is Nothing Then Exit Sub
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_Ctrl As DropDownList = CType(headerRow.FindControl("dd_Tax"), DropDownList)
            'Header template controls may not be materialised yet on an early/mid-bind pass;
            'skip now and let a later post-bind pass populate the tax dropdown.
            If txt_Ctrl Is Nothing Then Exit Sub
            Dim ISVat As CheckBox = CType(ParentObj.Parent.FindControl("chkVat"), CheckBox)
            Dim cbotax As DropDownList = CType(ParentObj.Parent.FindControl("cboTax"), DropDownList)
            Dim txtTaxID As HiddenField = CType(headerRow.FindControl("txt_Tax"), HiddenField)
            Dim txtTaxPercent As HiddenField = CType(headerRow.FindControl("txt_TaxPercent"), HiddenField)
            Dim ISGST As CheckBox = CType(ParentObj.Parent.FindControl("chkisGST"), CheckBox)


            txt_Ctrl.Enabled = True
            txt_Ctrl.CssClass = "txtbox"

            ArSQL.Add("sp_00400_s_OtherchargeTax")
            AlTabname.Add("OthChargeTax")
            If ISGST.Checked = True Then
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

            If ISVat.Checked = False And ISGST.Checked = False Then

                Dim ds As New DataSet
                strparam = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbotax.SelectedValue, 0)
                ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")


                If ds.Tables("Tax").Rows.Count > 0 Then
                    dbac.sb_SelectIn_AddList(txt_Ctrl, ds.Tables("Tax").Rows(0)("Name"), CStr(ds.Tables("Tax").Rows(0)("TaxID") & "/" & ds.Tables("Tax").Rows(0)("Tax")))
                    txtTaxPercent.Value = ds.Tables("Tax").Rows(0)("Tax")
                    txt_Ctrl.SelectedItem.Text = ds.Tables("Tax").Rows(0)("Name")
                    txt_Ctrl.Enabled = False
                    txt_Ctrl.CssClass = "txtbox_bold"
                End If
            End If

            If txt_Ctrl.SelectedIndex >= 1 Then
                Dim strsplit() As String = txt_Ctrl.SelectedValue.ToString.Split("/")
                txtTaxID.Value = txt_Ctrl.SelectedValue 'strsplit(0)
                txtTaxPercent.Value = strsplit(1)
            End If


        Catch ex As Exception

        End Try
    End Sub
End Class
