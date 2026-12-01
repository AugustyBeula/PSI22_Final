Imports Microsoft.VisualBasic
Imports System.Data

Public Class Grid_SalesOrderOther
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
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

        Dim strparam As String = ""
        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim AlTabname As ArrayList = New ArrayList
        Dim ds2 As DataSet = New System.Data.DataSet()

        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim txt_Ctrl As DropDownList = CType(headerRow.FindControl("dd_Tax"), DropDownList)
        Dim txtTaxID As HiddenField = CType(headerRow.FindControl("txt_Tax"), HiddenField)
        Dim txtTaxPercent As HiddenField = CType(headerRow.FindControl("txt_TaxPercent"), HiddenField)
        Dim IsGST As CheckBox = CType(ParentObj.parent.FindControl("chkisGST"), CheckBox)

        ArSQL.Add("sp_00400_s_OtherchargeTax")
        AlTabname.Add("OthChargeTax")
        If IsGST.Checked = True Then
            strparam = dbac.fn_concat("ISVat", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 3, 0)
        Else
            strparam = dbac.fn_concat("ISVat", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 0)
        End If
        ArParam.Add(strparam)
        ds2 = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, AlTabname)
        If Not ds2 Is Nothing Then
            If (ds2.Tables(0).Rows.Count > 0) Then
                dbac.sb_SelectInAssign_SI(txt_Ctrl, "Name", "TaxID", ds2.Tables("OthChargeTax"))
            End If
        End If

        If txt_Ctrl.SelectedIndex >= 1 Then
            Dim strsplit() As String = txt_Ctrl.SelectedValue.ToString.Split("/")
            txtTaxID.Value = txt_Ctrl.SelectedValue 'strsplit(0)
            txtTaxPercent.Value = strsplit(1)
        End If

        Dim uptpnl As UpdatePanel = CType(usrctrThirdLevel.FindControl("UpdatePanelSecond"), UpdatePanel)
        uptpnl.Update()

    End Sub
    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("FIFTHLEVEL"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
    End Sub
    Sub AfterRowUpdate(ByVal intRow As Int16) Implements ITIdeaGRIDEvents.AfterRowUpdate
        LoadTaxGrid()
        CalculateTotals()
        loadDropdown()
        loadtaxdropdown()
        objGridGen.sb_Focusdd("dd_OtherCharges", ParentObj, usrctrlSecondLevel)
    End Sub
    Sub AfterRowAdd(ByVal intRowIndex As Int16) Implements ITIdeaGRIDEvents.AfterRowAdd
        LoadTaxGrid()
        CalculateTotals()
        loadDropdown()
        loadtaxdropdown()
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
        LoadTaxGrid()
        CalculateTotals()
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
        loadtaxdropdown()
        LoadTaxGrid()
    End Sub
    Sub LoadTaxGrid()

        Try
            Dim dtPurBill As New DataTable
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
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
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim dtPurBill As New DataTable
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
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim dt As New DataTable
            Dim dbltotothamt As Double, totalamt As Double, j As Integer, totaltaxamt As Double
            Dim hidCustomerStateID As HiddenField = CType(ParentObj.Parent.FindControl("hidCustomerStateID"), HiddenField)
            Dim intSameState As Integer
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
            txtAmount.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim dt As New DataTable
            dt = CType(HttpContext.Current.Session("SO_OthCharge" + "_" + GID), DataTable)

            strParam = dbac.fn_concat("SalesOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Request.QueryString("id"), 1)
            strParam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 0)
            astrSql.Add("SP_00424_S_tmSalesOrder")
            astrNme.Add("SO")
            astrData.Add(strParam)

            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

            If Not ds Is Nothing Then
                dt = ds.Tables("SO4")
                'HttpContext.Current.Session("SO_OthCharge") = dt
                'usrctrlSecondLevel.GridViewDataBind("SO_OthCharge")
                If dt.Rows.Count > 0 Then
                    HttpContext.Current.Session("SO_OthCharge" + "_" + GID) = dt
                    usrctrlSecondLevel.GridViewDataBind("SO_OthCharge" + "_" + GID)
                End If
            End If

            If (GVIdeaGrid.Rows.Count >= 1) Then
                usrctrlSecondLevel.GridHeader()
            End If

            loadtaxdropdown()
            LoadTaxGrid()
            CalculateTotals()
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
            Dim ddTax As DropDownList = CType(headerRow.FindControl("dd_Tax"), DropDownList)
            Dim dt As New DataTable
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            dt = CType(HttpContext.Current.Session("SO_OthCharge" + "_" + GID), System.Data.DataTable)
            Dim dr() As DataRow
            Dim strOtherID() As String = txtDesc.Value.ToString.Split("/")
            Dim intOtherID As Integer = strOtherID(0)
            dr = dt.Select("OtherCharges_Id='" & txtDesc.Value & "'")
            If (dr.Length >= 1) Then
                Cancel = False
                lblerrmsg.Text = "Other Charges - Duplication"
            End If

            Dim ddOtherChare As HiddenField = CType(headerRow.FindControl("txt_TaxPercent"), HiddenField)


            If ddOtherChare.Value = "0" Then
                ddTax.SelectedItem.Text = ""
            End If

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
            txtAmount.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            loadDropdown()
            loadtaxdropdown()
            LoadTaxGrid()
            objGridGen.sb_FocusTxt("txt_Amount", ParentObj, usrctrlSecondLevel)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Return "SO_OthCharge" + "_" + GID
    End Function
    Sub sb_GridFill() Implements ITIdeaGRIDEvents.GridFill
        LoadTaxGrid()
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
            Dim IsGST As CheckBox = CType(ParentObj.parent.FindControl("chkGST"), CheckBox)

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

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol

    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub

End Class