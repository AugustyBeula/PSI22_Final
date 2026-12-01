Imports Microsoft.VisualBasic
Imports System.Data
Public Class Grid_Quotation
    Implements ITIdeaGRIDEvents
    Dim dbac As New DBAccess.DBAccess
    Dim ParentObj As Object
    Dim objSL As Object
    Dim lblerrmsg1 As Label
    Dim usrctrThirdLevel As New UserControl
    Dim usrctrlSecondLevel As New usrctrl_IdeaGridVer21
    Dim lblerrmsg As Label
    Dim objGridGen As New GridGen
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

            dt = CType(HttpContext.Current.Session("SessQT" + "_" + GID), DataTable)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
            txtqty.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
            txt_Rate.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")

            Dim txt_IDisPer As TextBox = CType(headerRow.FindControl("txt_IDisPer"), TextBox)
            txt_IDisPer.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            Dim txt_SaleRate As TextBox = CType(headerRow.FindControl("txt_SaleRate"), TextBox)
            txt_SaleRate.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            Dim txt_CDisPer As TextBox = CType(headerRow.FindControl("txt_CDisPer"), TextBox)
            txt_CDisPer.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")

            Dim hidRowOrder As HiddenField = CType(ParentObj.Parent.FindControl("hidRowOrder"), HiddenField)
            Dim drColumn() As DataRow

            Dim ID As String = HttpContext.Current.Request.QueryString("ID")
            If Not ID Is Nothing Then
                If (ID <> "0") Then
                    Dim ds As DataSet
                    Dim astrData As New ArrayList
                    Dim astrSql As New ArrayList
                    Dim astrNme As New ArrayList

                    astrData.Add(dbac.fn_concat("QuotationID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ID, 0))
                    astrSql.Add("SP_01207_S_Quotation")
                    astrNme.Add("QUOT")

                    ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                    If Not ds Is Nothing Then
                        dt = ds.Tables("QUOT1")

                        For i = 0 To dt.Rows.Count - 1
                            If dt.Rows(i)("SoQty") = 1 Or dt.Rows(i)("PrevQFlag") = 1 Then
                                Dim amdvc As Object, btnDelete As HtmlInputButton
                                amdvc = ParentObj.Parent.FindControl("AMDVC")
                                btnDelete = CType(amdvc.findcontrol("btnDel"), HtmlInputButton)
                                btnDelete.Disabled = True
                                Exit For
                            End If
                        Next

                        drColumn = dt.Select("RowOrder=MAX(RowOrder)")
                        hidRowOrder.Value = drColumn(0)("RowOrder")

                        HttpContext.Current.Session("SessQT" + "_" + GID) = dt
                        usrctrlSecondLevel.GridViewDataBind("SessQT" + "_" + GID)
                        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
                    End If
                End If
            End If

            If (GVIdeaGrid.Rows.Count >= 1) Then
                usrctrlSecondLevel.GridHeader()
            End If

            'Dim intIndex As Integer, bolAllowDelete As Boolean
            'For intIndex = 0 To dt.Rows.Count - 1
            '    If Not IsDBNull(dt.Rows(intIndex)("AllowDeletion")) Then
            '        If dt.Rows(intIndex)("AllowDeletion") = 1 Then
            '            bolAllowDelete = False
            '            Exit For
            '        Else
            '            bolAllowDelete = True
            '        End If
            '    End If
            'Next
            'Dim amdvc As Object
            'amdvc = ParentObj.Parent.FindControl("AMDVC")
            'If bolAllowDelete = False Then
            '    Dim btnDelete As HtmlInputButton
            '    btnDelete = CType(amdvc.findcontrol("btnDel"), HtmlInputButton)
            '    btnDelete.Disabled = True
            'End If

            ''Dim hidreateoverride As HiddenField = CType(ParentObj.Parent.FindControl("hidreateoverride"), HiddenField)
            ''If hidreateoverride.Value = "0" Then
            ''    txt_Rate.Attributes.Add("disabled", True)
            ''    txt_CDisPer.Attributes.Add("disabled", True)
            ''    txt_SaleRate.Attributes.Add("disabled", True)
            ''    txt_IDisPer.Attributes.Add("disabled", True)
            ''End If

            objGridGen.sbSelectMaxUomScale("SessQT" + "_" + GID, usrctrThirdLevel)
            LoadTaxGrid()
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowAdd(ByVal intRowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowAdd
        Try
            Dim dt As New DataTable
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            'objGridGen.sbSelectMaxUomScale("SessQT", usrctrThirdLevel)
            CalculateTotals()
            Dim hidRowOrder As HiddenField = CType(ParentObj.Parent.FindControl("hidRowOrder"), HiddenField)
            dt = CType(HttpContext.Current.Session("SessQT" + "_" + GID), DataTable)
            Dim uplhid As UpdatePanel = CType(ParentObj.Parent.FindControl("UpdHid"), UpdatePanel)
            Dim drColumn(), drRowOrder(), drSameRowOrder() As DataRow
            Dim intSortValue As Integer



            Dim dtVoucher As DataTable = dt.Clone()
            dtVoucher.Columns("RowOrder").DataType = Type.GetType("System.Int32")


            Dim dr As DataRow
            For Each dr In dt.Rows
                dtVoucher.ImportRow(dr)
            Next
            dtVoucher.AcceptChanges()
            Dim dv As DataView = dtVoucher.DefaultView
            dv.Sort = "RowOrder ASC"
            dt = dv.ToTable


            HttpContext.Current.Session("SessQT" + "_" + GID) = dt

            drColumn = dt.Select("RowOrder=MAX(RowOrder)")

            hidRowOrder.Value = drColumn(0)("RowOrder")
            uplhid.Update()

            usrctrlSecondLevel.GridViewDataBind("SessQT" + "_" + GID)
            objGridGen.sbSelectMaxUomScale("SessQT" + "_" + GID, usrctrThirdLevel)
            objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
            LoadTaxGrid()

            ' Row Order Sorting to GridTotal MissMatch Issue... Veera 31-Aug-2024

            Dim TotalAmount As Decimal = 0
            Dim TotalQty As Decimal = 0

            For Each row As DataRow In dt.Rows
                TotalAmount += Convert.ToDecimal(row("Amount"))
                TotalQty += Convert.ToDecimal(row("Qty"))
            Next

            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim FooterRow As GridViewRow = GVIdeaGrid.FooterRow

            If FooterRow IsNot Nothing Then
                FooterRow.Cells(14).Text = TotalAmount
                FooterRow.Cells(11).Text = TotalQty
            End If
            ' Row Order Sorting to GridTotal MissMatch Issue... Veera 31-Aug-2024

        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        'objGridGen.sbSelectMaxUomScale("SessQT", usrctrThirdLevel)
        LoadTaxGrid()
        CalculateTotals()
        ' usrctrlSecondLevel.GridViewDataBind("SessQT")
    End Sub

    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit
        CalculateTotals()
        'usrctrlSecondLevel.GridViewDataBind("SessQT")
    End Sub

    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate
        'Dim dt As New DataTable
        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        'objGridGen.sbSelectMaxUomScale("SessQT", usrctrThirdLevel)
        CalculateTotals()
        Dim hidRowOrder As HiddenField = CType(ParentObj.Parent.FindControl("hidRowOrder"), HiddenField)
        Dim dt As New DataTable
        Dim uplhid As UpdatePanel = CType(ParentObj.Parent.FindControl("UpdHid"), UpdatePanel)
        dt = CType(HttpContext.Current.Session("SessQT" + "_" + GID), DataTable)

        Dim drColumn(), drRowOrder(), drSameRowOrder() As DataRow
        Dim intSortValue As Integer

        Dim dtVoucher As DataTable = dt.Clone()
        dtVoucher.Columns("RowOrder").DataType = Type.GetType("System.Int32")

        Dim dr As DataRow
        For Each dr In dt.Rows
            dtVoucher.ImportRow(dr)
        Next
        dtVoucher.AcceptChanges()
        Dim dv As DataView = dtVoucher.DefaultView
        dv.Sort = "RowOrder ASC"
        dt = dv.ToTable

        HttpContext.Current.Session("SessQT" + "_" + GID) = dt
        drColumn = dt.Select("RowOrder=MAX(RowOrder)")
        hidRowOrder.Value = drColumn(0)("RowOrder")
        uplhid.Update()
        LoadTaxGrid()
        usrctrlSecondLevel.GridViewDataBind("SessQT" + "_" + GID)
        objGridGen.sbSelectMaxUomScale("SessQT" + "_" + GID, usrctrThirdLevel)

        ' Row Order Sorting to GridTotal MissMatch Issue... Veera 31-Aug-2024

        Dim TotalAmount As Decimal = 0
        Dim TotalQty As Decimal = 0

        For Each row As DataRow In dt.Rows
            TotalAmount += Convert.ToDecimal(row("Amount"))
            TotalQty += Convert.ToDecimal(row("Qty"))
        Next

        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim FooterRow As GridViewRow = GVIdeaGrid.FooterRow

        If FooterRow IsNot Nothing Then
            FooterRow.Cells(14).Text = TotalAmount
            FooterRow.Cells(11).Text = TotalQty
        End If
        ' Row Order Sorting to GridTotal MissMatch Issue... Veera 31-Aug-2024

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
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)

            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtItemID As HiddenField = CType(headerRow.FindControl("txt_ItemID"), HiddenField)
            Dim dtAdhocSIN As DataTable = CType(HttpContext.Current.Session("SessQT" + "_" + GID), DataTable)

            Dim RowOrder As TextBox = CType(headerRow.FindControl("txt_RowOrder"), TextBox)

            Dim dr() As DataRow

            'Umai 29-oct-2014 Avoid duplication
            Dim intIndex As Integer
            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If GVIdeaGrid.Rows(intIndex).Cells(3).Text = txtItemID.Value And GVIdeaGrid.Rows(intIndex).Cells(20).Text = RowOrder.Text Then
                    Cancel = False
                    lblerrmsg.Text = "Item,Row Order - Duplication"
                    Exit For
                ElseIf GVIdeaGrid.Rows(intIndex).Cells(3).Text = txtItemID.Value Then
                    Cancel = False
                    lblerrmsg.Text = "Item - Duplication"
                    Exit For
                ElseIf GVIdeaGrid.Rows(intIndex).Cells(20).Text = RowOrder.Text Then
                    Cancel = False
                    lblerrmsg.Text = "Row Order - Duplication"
                    Exit For
                End If
            Next

            'dr = dtAdhocSIN.Select("ItemID=" & txtItemID.Value)
            'If (dr.Length >= 1) Then
            '    Cancel = False
            '    lblerrmsg.Text = "Item - Duplication"
            'End If
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowDelete(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Cancel = True
        Dim dt As DataTable
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        dt = CType(HttpContext.Current.Session("SessQT" + "_" + GID), DataTable)
        lblerrmsg = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        'If dt.Rows(intRow)("AllowDeletion") = 1 Then
        '    Cancel = False
        'End If

        If dt.Rows(intRow)("SoQty") = 1 Then
            Cancel = False
            lblerrmsg.Text = dt.Rows(intRow)("PartNumber") & " : " & "cannot be removed. SO already raised"
        End If

        If dt.Rows(intRow)("PrevQFlag") = 1 Then
            Cancel = False
            lblerrmsg.Text = dt.Rows(intRow)("PartNumber") & " : " & "cannot be removed. Prev Q.No already raised"
        End If


    End Sub

    Public Sub BeforeRowEdit(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Try
            Cancel = True
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            lblerrmsg = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            GVIdeaGrid = CType(headerRow.FindControl("GV_IdeaGrid"), GridView)

            Dim txt_IDisPer As TextBox = CType(headerRow.FindControl("txt_IDisPer"), TextBox)
            txt_IDisPer.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            Dim txt_SaleRate As TextBox = CType(headerRow.FindControl("txt_SaleRate"), TextBox)
            txt_SaleRate.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            Dim txt_CDisPer As TextBox = CType(headerRow.FindControl("txt_CDisPer"), TextBox)
            txt_CDisPer.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")

            Dim hidRightsRate As HiddenField
            Dim txt_Rate As TextBox
            Dim btn_Item As Button
            Dim amdvc As Object
            amdvc = ParentObj.Parent.FindControl("AMDVC")
            hidRightsRate = amdvc.FindControl("hid_Rate")
            txt_Rate = CType(headerRow.FindControl("txt_Rate"), TextBox)
            'btn_Item = CType(headerRow.FindControl("btn_Item"), Button)
            'btn_Item.Enabled = False
            If (hidRightsRate.Value.ToLower = "y") Then
                txt_Rate.Attributes.Remove("disabled")
            Else
                txt_Rate.Attributes.Remove("disabled")
                txt_Rate.Attributes.Add("disabled", True)
            End If
            Dim hidreateoverride As HiddenField = CType(ParentObj.Parent.FindControl("hidreateoverride"), HiddenField)
            If hidreateoverride.Value = "0" Then
                txt_Rate.Attributes.Add("disabled", True)
                txt_CDisPer.Attributes.Add("disabled", True)
                txt_SaleRate.Attributes.Add("disabled", True)
                txt_IDisPer.Attributes.Add("disabled", True)
            End If

            Dim dtQuot As DataTable = CType(HttpContext.Current.Session("SessQT" + "_" + GID), DataTable)
            If hidreateoverride.Value = "0" Then
                objGridGen.sb_FocusTxt("txt_Rate", ParentObj, usrctrlSecondLevel)
            Else
                objGridGen.sb_FocusTxt("txt_Qty", ParentObj, usrctrlSecondLevel)
            End If
            CalculateTotals()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowUpdate(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate

        Try
            'Cancel = True

            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            lblerrmsg = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim RowOrder As TextBox = CType(headerRow.FindControl("txt_RowOrder"), TextBox)

            Dim txtItemID As HiddenField = CType(headerRow.FindControl("txt_ItemID"), HiddenField)

            Dim intIndex As Integer

            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If GVIdeaGrid.Rows(intIndex).Cells(20).Text = RowOrder.Text And GVIdeaGrid.Rows(intIndex).Cells(3).Text <> txtItemID.Value Then
                    Cancel = False
                    lblerrmsg.Text = "Row Order - Duplication"
                    Exit For
                End If
            Next

        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessQT" + "_" + GID, usrctrThirdLevel)
        CalculateTotals()
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim btn_Item As Button
        'btn_Item = CType(headerRow.FindControl("btn_Item"), Button)
        'btn_Item.Enabled = True
    End Sub

    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Return "SessQT" + "_" + GID
    End Function

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)

    End Sub

    Public Sub GridFill() Implements ITIdeaGRIDEvents.GridFill
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessQT" + "_" + GID, usrctrThirdLevel)
        LoadTaxGrid()
        CalculateTotals()
        loadDropdown()
    End Sub

    Public Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown
        'Dim ds2 As DataSet = New System.Data.DataSet()
        'Dim strparam As String = ""
        'Dim ArSQL As ArrayList = New ArrayList()
        'Dim ArParam As ArrayList = New ArrayList()
        'Dim AlTabname As ArrayList = New ArrayList

        'Dim GVIdeaGrid As GridView
        'GVIdeaGrid = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        'Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        'Dim txt_Ctrl As DropDownList = CType(headerRow.FindControl("dd_OtherCharges"), DropDownList)

        'txt_Ctrl.Enabled = True
        'txt_Ctrl.CssClass = "txtbox"

        'ArSQL.Add("sp_00411_s_OtherCharges")
        'AlTabname.Add("OthCharge")
        'ArParam.Add(strparam)
        'ds2 = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, AlTabname)
        'If Not ds2 Is Nothing Then
        '    If (ds2.Tables(0).Rows.Count > 0) Then
        '        dbac.sb_SelectInAssign_SI(txt_Ctrl, "Name", "OtherChargeID", ds2.Tables("OthCharge"))
        '    End If
        'End If
        'Dim uptpnl As UpdatePanel = CType(usrctrThirdLevel.FindControl("UpdatePanelSecond"), UpdatePanel)
        'uptpnl.Update()

    End Sub

    Sub LoadTaxGrid()

        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim dtPurBill As New DataTable
            dtPurBill = CType(HttpContext.Current.Session("SessQT" + "_" + GID), DataTable)
            Dim gvtax As GridView = CType(ParentObj.Parent.FindControl("gvtax"), GridView)
            Dim pnltax As UpdatePanel = CType(ParentObj.Parent.FindControl("pnltax"), UpdatePanel)
            Dim hidQNo As HiddenField = CType(ParentObj.Parent.FindControl("hidQNo"), HiddenField)

            Dim chkGST As CheckBox = CType(ParentObj.Parent.FindControl("chkisGST"), CheckBox)
            Dim hidCustomerStateID As HiddenField = CType(ParentObj.Parent.FindControl("hidCustomerStateID"), HiddenField)
            Dim intSameState As Integer
            Dim cboGSTBillType As DropDownList = CType(ParentObj.Parent.FindControl("cboGSTBillType"), DropDownList)
            Dim dtOtherChgTax As DataTable = CType(HttpContext.Current.Session("Quot_OthCharge" + "_" + GID), DataTable)
            Dim drPRecOther() As DataRow

            If Not HttpContext.Current.Session("Quot_OthCharge" + "_" + GID) Is Nothing Then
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
                dt.Columns.Add("QuotationTaxID", GetType(Integer))
                dt.Columns.Add("ICURRENT_AMD", GetType(Char))

                If hidQNo.Value <> "0" Then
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

                        Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("QuotInvTax" + "_" + GID), DataTable)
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
                                        dr("QuotationTaxID") = 0
                                        dr("ICURRENT_AMD") = "I"
                                        dtPurBillTax.Rows.Add(dr)
                                        dtPurBillTax.AcceptChanges()
                                    End If
                                Next

                            Next

                            dt = dtPurBillTax
                            HttpContext.Current.Session("QuotInvTax" + "_" + GID) = dtPurBillTax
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

                        Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("QuotInvTax" + "_" + GID), DataTable)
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
                                    dr("QuotationTaxID") = 0
                                    dr("ICURRENT_AMD") = "I"
                                    dtPurBillTax.Rows.Add(dr)
                                    dtPurBillTax.AcceptChanges()
                                End If

                            Next

                            dt = dtPurBillTax
                            HttpContext.Current.Session("QuotInvTax" + "_" + GID) = dtPurBillTax
                        Else
                            taxLoadtext()
                        End If
                    End If
                    Else
                        taxLoadtext()
                        dt = HttpContext.Current.Session("QuotInvTax" + "_" + GID)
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
        dtPurBill = CType(HttpContext.Current.Session("SessQT" + "_" + GID), DataTable)
        Dim gvtax As GridView = CType(ParentObj.Parent.FindControl("gvtax"), GridView)
        Dim pnltax As UpdatePanel = CType(ParentObj.Parent.FindControl("pnltax"), UpdatePanel)
        Dim hidQNo As HiddenField = CType(ParentObj.Parent.FindControl("hidQNo"), HiddenField)
        Dim cboGSTBillType As DropDownList = CType(ParentObj.Parent.FindControl("cboGSTBillType"), DropDownList)
        Dim dtOtherChgTax As DataTable = CType(HttpContext.Current.Session("Quot_OthCharge" + "_" + GID), DataTable)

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
        dt.Columns.Add("QuotationTaxID", GetType(Integer))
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
                    dr("QuotationTaxID") = 0
                    dr("ICURRENT_AMD") = "I"
                    dt.Rows.Add(dr)
                    dt.AcceptChanges()
                Next
            Next
            HttpContext.Current.Session("QuotInvTax" + "_" + GID) = dt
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
            dt = CType(HttpContext.Current.Session("SessQT" + "_" + GID), System.Data.DataTable)
            If CInt(hidCustomerStateID.Value) = CInt(HttpContext.Current.Session("BranchStateID")) Then
                intSameState = 2
            Else
                intSameState = 1
            End If

            Dim dttax As DataTable = CType(HttpContext.Current.Session("QuotInvTax" + "_" + GID), System.Data.DataTable)
            Dim Dvaq() As Data.DataRow

            If Not HttpContext.Current.Session("SessQT" + "_" + GID) Is Nothing Then
                Dvaq = dt.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")

                For j = 0 To Dvaq.Length - 1
                    totalamt += Dvaq(j)("Amount")
                Next
            End If


            If Not HttpContext.Current.Session("QuotInvTax" + "_" + GID) Is Nothing Then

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
            dtother = CType(HttpContext.Current.Session("Quot_OthCharge" + "_" + GID), System.Data.DataTable)

            If (Not HttpContext.Current.Session("Quot_OthCharge" + "_" + GID) Is Nothing) Then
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

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol

    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub
End Class
