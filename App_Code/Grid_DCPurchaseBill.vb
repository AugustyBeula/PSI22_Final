Imports Microsoft.VisualBasic
Imports System.Data
Public Class Grid_DCPurchaseBill
    Implements ITIdeaGRIDEvents

    Dim dbac As New DBAccess.DBAccess
    Dim ParentObj As Object
    Dim objSL As Object
    Dim lblerrmsg1 As Label
    Dim usrctrThirdLevel As Object
    Dim usrctrlSecondLevel As Object
    Dim lblerrmsg As Label
    Dim objGridGen As New GridGen
    Public Sub sb_LoadItems(ByVal GVIdeaGrid As GridView, ByRef lblerrmsg As Label, ByVal txtChangeIndex As TextBox)
        Try
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub AfterColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate
    End Sub
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    End Sub
    Public Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Try

            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)

            Dim dt As DataTable
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
            txtqty.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")

            Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
            txt_Rate.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")

            Dim hidreateoverride As HiddenField = CType(ParentObj.Parent.FindControl("hidreateoverride"), HiddenField)
            If hidreateoverride.Value = "0" Then txt_Rate.Attributes.Add("disabled", True)

            Dim id As String = HttpContext.Current.Request.QueryString("id")
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            If id <> "0" And HttpContext.Current.Request.QueryString("id") <> Nothing And HttpContext.Current.Session("PurchaseBillflag") <> Nothing Then


                Dim strParam As String = ""
                Dim ds As DataSet
                strParam = dbac.fn_concat("DCPurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, id, 1)
                strParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 0)
                ds = dbac.fn_sp_DataSet("SP_00389_S_DCPurchaseBills", strParam)
                dt = ds.Tables(1)
                HttpContext.Current.Session("SessPurBill" & "_" & GID) = dt
                usrctrlSecondLevel.GridViewDataBind("SessPurBill" & "_" & GID)

                Dim i As Integer, bolAllowDelete As Boolean

                For i = 0 To dt.Rows.Count - 1
                    If dt.Rows(i)("AllowDeletion") = 1 Then
                        bolAllowDelete = False
                        Exit For
                    Else
                        bolAllowDelete = True
                    End If
                    If dt.Rows(i)("ParentAllowDeletion") = 1 Then
                        bolAllowDelete = False
                        Exit For
                    Else
                        bolAllowDelete = True
                    End If
                Next

                If Not bolAllowDelete Then
                    Dim amdvc As Object, btnDelete As HtmlInputButton
                    amdvc = ParentObj.Parent.FindControl("AMDVC")
                    btnDelete = CType(amdvc.findcontrol("btnDel"), HtmlInputButton)
                    btnDelete.Disabled = True
                End If
                FocusNOPN()
            End If
            HideCol()
            LoadTaxGrid()
            'objGridGen.sbSelectMaxUomTransScale("SessPurBill", usrctrThirdLevel)
            objGridGen.sbSelectMaxUomScale("SessPurBill" & "_" & GID, usrctrThirdLevel)
            objGridGen.sbSelectMaxBaseUomScale("SessPurBill" & "_" & GID, usrctrThirdLevel)
        Catch ex As Exception
            Dim lbex As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowAdd(ByVal intRowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowAdd
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        LoadTaxGrid()
        HideCol()
        'objGridGen.sbSelectMaxUomTransScale("SessPurBill", usrctrThirdLevel)
        objGridGen.sbSelectMaxUomScale("SessPurBill" & "_" & GID, usrctrThirdLevel)
        objGridGen.sbSelectMaxBaseUomScale("SessPurBill" & "_" & GID, usrctrThirdLevel)
        FocusNOPN()
    End Sub

    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        LoadTaxGrid()
        HideCol()
        'objGridGen.sbSelectMaxUomTransScale("SessPurBill", usrctrThirdLevel)
        objGridGen.sbSelectMaxUomScale("SessPurBill" & "_" & GID, usrctrThirdLevel)
        objGridGen.sbSelectMaxBaseUomScale("SessPurBill" & "_" & GID, usrctrThirdLevel)
        FocusNOPN()
    End Sub

    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

        Dim txt_uomid As HiddenField = CType(headerRow.FindControl("txt_uomid"), HiddenField)
        Dim txt_Baseuomid As HiddenField = CType(headerRow.FindControl("txt_Baseuomid"), HiddenField)

        Dim hidreateoverride As HiddenField = CType(ParentObj.Parent.FindControl("hidreateoverride"), HiddenField)
        Dim inti As Integer
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        LoadTaxGrid()
        HideCol()
        'objGridGen.sbSelectMaxUomTransScale("SessPurBill", usrctrThirdLevel)
        objGridGen.sbSelectMaxUomScale("SessPurBill" & "_" & GID, usrctrThirdLevel)
        objGridGen.sbSelectMaxBaseUomScale("SessPurBill" & "_" & GID, usrctrThirdLevel)
        If hidreateoverride.Value = "0" Then
            objGridGen.sb_FocusTxt("txt_Qty", ParentObj, usrctrlSecondLevel)
        Else
            objGridGen.sb_FocusTxt("txt_Rate", ParentObj, usrctrlSecondLevel)
        End If

        Dim id As String = HttpContext.Current.Request.QueryString("id")
        If id <> "0" And HttpContext.Current.Request.QueryString("id") <> Nothing And HttpContext.Current.Session("PurchaseBillflag") <> Nothing Then

            headerRow.Cells(headerRow.Cells.Count - 24).Enabled = False
            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 24).Enabled = False
            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 24).Enabled = False
            Next
        End If
        If txt_uomid.Value = txt_Baseuomid.Value Then
            headerRow.Cells(headerRow.Cells.Count - 12).Enabled = False
            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 12).Enabled = False
            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                headerRow.Cells(headerRow.Cells.Count - 12).Enabled = False
                GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 12).Enabled = False
            Next
        Else
            headerRow.Cells(headerRow.Cells.Count - 12).Enabled = True
            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 12).Enabled = True
            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                headerRow.Cells(headerRow.Cells.Count - 12).Enabled = True
                GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 12).Enabled = True
            Next
        End If
    End Sub

    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        LoadTaxGrid()
        HideCol()
        'objGridGen.sbSelectMaxUomTransScale("SessPurBill", usrctrThirdLevel)
        objGridGen.sbSelectMaxUomScale("SessPurBill" & "_" & GID, usrctrThirdLevel)
        objGridGen.sbSelectMaxBaseUomScale("SessPurBill" & "_" & GID, usrctrThirdLevel)
        FocusNOPN()

    End Sub

    Public Sub BeforeColumnEdit(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit
    End Sub

    Public Sub BeforeColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate
    End Sub

    Public Sub BeforeRowAdd(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd
        Dim lbex As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim dtPurBill As DataTable = CType(HttpContext.Current.Session("SessPurBill" & "_" & GID), DataTable)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_DCPurchaseID As TextBox = CType(headerRow.FindControl("txt_DCPurchaseID"), TextBox)
            Dim txt_PORefNO As TextBox = CType(headerRow.FindControl("txt_PORef"), TextBox)
            Dim txtitemid As HiddenField = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
            Dim ddlpn As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_DCNO"), Usr_Ctrl_SearchListVer2)
            Dim txt_DCNO As TextBox = CType(ddlpn.FindControl("txtsearch"), TextBox)

            Dim txtitemDetailid As HiddenField = CType(headerRow.FindControl("txt_DCPurItem_PurDetailId"), HiddenField)

            Dim dr() As DataRow

            'Umai 27-Oct-2014
            Dim intIndex As Integer
            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                'If txt_PORefNO.Text = "" Or txt_PORefNO.Text = "0" Then
                If GVIdeaGrid.Rows(intIndex).Cells(5).Text = txtitemDetailid.Value Then
                    Cancel = False
                    lbex.Text = "Item - Duplication"
                    Exit For
                End If
                'End If
            Next

            ''   dr = dtPurBill.Select("ItemId=" & txtitemid.Value & " AND DCNO=" & txt_DCNO.Text)
            'Dim sr() As String = txt_DCNO.Text.Split("/")
            'If txt_PORefNO.Text = "" Or txt_PORefNO.Text = "0" Then
            '    dr = dtPurBill.Select("ItemId=" & txtitemid.Value & " AND DCPurchaseID='" & txt_DCPurchaseID.Text & "'")
            'Else
            '    dr = dtPurBill.Select("ItemId=" & txtitemid.Value & " AND DCPurchaseID='" & txt_DCPurchaseID.Text & "' AND PORef='" & txt_PORefNO.Text & "'")
            'End If

            'If (dr.Length >= 1) Then
            '    Cancel = False
            '    lbex.Text = "Item - Duplication"
            'End If

            'Dim txtBillNID As HiddenField = CType(headerRow.FindControl("txt_BillNID"), HiddenField)
            'Dim txtitemid As HiddenField = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
            'Dim txtQty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
            'Dim dtPurBill As DataTable = CType(HttpContext.Current.Session("SessPO"), DataTable)
            'Dim cbotype As DropDownList = CType(ParentObj.Parent.FindControl("cboAgainst"), DropDownList)
            'Dim dr() As DataRow
            'If cbotype.SelectedValue = 2 Or cbotype.SelectedValue = 3 Then
            '    dr = dtPurBill.Select("BillID=" & txtBillNID.Value & " and ItemId=" & txtitemid.Value)
            '    If (dr.Length >= 1) Then
            '        Cancel = False
            '        lblerrmsg.Text = "Item - Duplication"
            '    End If
            'Else
            '    Dim inti As Integer
            '    dr = dtPurBill.Select("ItemId=" & txtitemid.Value)
            '    If (dr.Length >= 1) Then
            '        'For inti = 0 To dtPurBill.Rows.Count - 1
            '        '    If dr(0)("ItemId") = dtPurBill.Rows(inti)("ItemId") Then
            '        '        dtPurBill.Rows(inti)("Qty") = CDbl(dtPurBill.Rows(inti)("Qty")) + CDbl(txtQty.Text)
            '        '        dtPurBill.AcceptChanges()
            '        '        Exit For
            '        '    End If
            '        'Next
            '        Cancel = False
            '        lblerrmsg.Text = "Item - Duplication"
            '    End If
            'End If

        Catch ex As Exception

            lbex.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowDelete(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Try
            Dim lbex As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim dtDC As DataTable = CType(HttpContext.Current.Session("SessPurBill" & "_" & GID), DataTable)
            If dtDC.Rows(intRow)("AllowDeletion") = 0 Then
                Cancel = True
            Else
                Cancel = False
                Dim inti As Int16
                For inti = 0 To dtDC.Rows.Count - 1
                    If dtDC.Rows(intRow)("AllowDeletion") = 1 Then
                        lbex.Text = dtDC.Rows(intRow)("DCPurItem_PurDetailId") & " : " & "cannot be removed, already referred in Purchase Return"
                    End If
                Next
                'lbex.Text = "This Item is already referred"
            End If
        Catch ex As Exception
            Dim lbex As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowEdit(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Try
            Cancel = True


        Catch ex As Exception
            Dim lbex As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowUpdate(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate
        Cancel = True

    End Sub

    Public Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        Cancel = True
        'objGridGen.sbSelectMaxUomTransScale("SessPurBill", usrctrThirdLevel)
        objGridGen.sbSelectMaxUomScale("SessPurBill" & "_" & GID, usrctrThirdLevel)
        objGridGen.sbSelectMaxBaseUomScale("SessPurBill" & "_" & GID, usrctrThirdLevel)
        FocusNOPN()
    End Sub

    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        Return "SessPurBill" & "_" & GID
    End Function

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), Object)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), Object)
    End Sub

    Public Sub GridFill() Implements ITIdeaGRIDEvents.GridFill

        Try

            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            LoadTaxGrid()
            'objGridGen.sbSelectMaxUomTransScale("SessPurBill", usrctrThirdLevel)
            objGridGen.sbSelectMaxUomScale("SessPurBill" & "_" & GID, usrctrThirdLevel)
            objGridGen.sbSelectMaxBaseUomScale("SessPurBill" & "_" & GID, usrctrThirdLevel)
            FocusNOPN()
            HideCol()
        Catch ex As Exception
            Dim lbex As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub

    Public Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown

    End Sub

    'Sub LoadTaxGrid()
    '    Try
    '        Dim chkvat As CheckBox = CType(ParentObj.Parent.FindControl("chkIsVat"), CheckBox)
    '        Dim cbovat As DropDownList = CType(ParentObj.Parent.FindControl("cboTax"), DropDownList)
    '        Dim dtPurBill As DataTable = CType(HttpContext.Current.Session("SessPurBill"), DataTable)
    '        Dim gvtax As GridView = CType(ParentObj.Parent.FindControl("gvtax"), GridView)
    '        Dim pnltax As UpdatePanel = CType(ParentObj.Parent.FindControl("pnltax"), UpdatePanel)
    '        Dim hidpb As HiddenField = CType(ParentObj.Parent.FindControl("hidpb"), HiddenField)

    '        Dim dblAssValue As Double = "0.00"

    '        Dim strCurrentMode As String = "ICURRENT_AMD='X'"

    '        Dim i As Int16
    '        If (dtPurBill.Rows.Count >= 1) Then
    '            Dim drDel() As DataRow
    '            drDel = dtPurBill.Select(strCurrentMode)
    '            If (drDel.Length >= 1) Then
    '                For i = 0 To drDel.Length - 1
    '                    Dim delIndex As Int16 = dtPurBill.Rows.IndexOf(drDel(i))
    '                    dtPurBill.Rows(delIndex).Delete()
    '                Next
    '            End If
    '        End If
    '        dtPurBill.AcceptChanges()

    '        Dim dt As New DataTable
    '        Dim dtSess As New DataTable
    '        Dim dr As DataRow
    '        Dim intcnt As Int16 = 0
    '        Dim decAmt As Decimal
    '        Dim Col As New Collection

    '        dt.Columns.Add("%", GetType(Decimal))
    '        dt.Columns.Add("Ass.Value", GetType(Decimal))
    '        dt.Columns.Add("Amount", GetType(Decimal))
    '        dt.Columns.Add("TaxID", GetType(Integer))
    '        dt.Columns.Add("DCPurchaseBillTaxID", GetType(Integer))
    '        dt.Columns.Add("ICURRENT_AMD", GetType(Char))

    '        If hidpb.Value <> "0" Then

    '            If chkvat.Checked = True Then

    '                Dim Dv() As Data.DataRow

    '                Dv = dtPurBill.Select("ICURRENT_AMD<>'D'")
    '                For intcnt = 0 To Dv.Length - 1
    '                    ' If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
    '                    If Col.Contains(CStr(Dv(intcnt)("TaxID"))) = False Then
    '                        Col.Add(Dv(intcnt)("Amount") & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
    '                    Else
    '                        Dim strItem As String = Col.Item(CStr(Dv(intcnt)("TaxID")))
    '                        Dim strSplit As String() = strItem.Split("~")
    '                        decAmt = Dv(intcnt)("Amount") + CDec(strSplit(0).ToString)
    '                        Col.Remove(CStr(Dv(intcnt)("TaxID")))
    '                        Col.Add(decAmt & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
    '                    End If
    '                    ' End If
    '                Next

    '                Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("PurBillTax"), DataTable)
    '                Dim intj As Integer

    '                For intj = 0 To dtPurBillTax.Rows.Count - 1
    '                    If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
    '                        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
    '                        dtPurBillTax.AcceptChanges()
    '                    Else
    '                        Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
    '                        Dim strSplit As String() = strItem.Split("~")
    '                        'dblAssValue = Format(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), "F")
    '                        dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")
    '                        'dtPurBillTax.Rows(intj)("Ass.Value") = Format(dblAssValue, "F") 'Format(CDec(strSplit(0).ToString), "F")
    '                        dtPurBillTax.Rows(intj)("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F") 'Format(CDec(strSplit(0).ToString), "F")
    '                        'dtPurBillTax.Rows(intj)("Amount") = Format(((dblAssValue / 100) * CDec(strSplit(1).ToString)), "F")
    '                        dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((dblAssValue / 100) * CDec(strSplit(1).ToString)), 2), "F")
    '                        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
    '                        dtPurBillTax.AcceptChanges()
    '                    End If

    '                Next

    '                'For intj = 0 To dtPurBillTax.Rows.Count - 1
    '                '    If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
    '                '        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
    '                '        dtPurBillTax.AcceptChanges()
    '                '    Else
    '                '        Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
    '                '        Dim strSplit As String() = strItem.Split("~")
    '                '        dtPurBillTax.Rows(intj)("Ass.Value") = Format(CDec(strSplit(0).ToString), "F")
    '                '        dtPurBillTax.Rows(intj)("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
    '                '        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
    '                '        dtPurBillTax.AcceptChanges()
    '                '    End If

    '                'Next

    '                For intcnt = 1 To Col.Count

    '                    Dim strItem As String = Col.Item(intcnt).ToString
    '                    Dim strSplit As String() = strItem.Split("~")
    '                    Dim DvTaxAdd() As Data.DataRow


    '                    DvTaxAdd = dtPurBillTax.Select("TaxID=" & CInt(strSplit(2).ToString))

    '                    If DvTaxAdd.Length = 0 Then
    '                        'dr = dtPurBillTax.NewRow
    '                        'dr("%") = CDec(strSplit(1).ToString)
    '                        'dr("Ass.Value") = Format(CDec(strSplit(0).ToString), "F")
    '                        'dr("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
    '                        'dr("TaxID") = CInt(strSplit(2).ToString)
    '                        dr = dtPurBillTax.NewRow
    '                        dr("%") = CDec(strSplit(1).ToString)
    '                        'dr("Ass.Value") = Format(CDec(strSplit(0).ToString) - ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
    '                        'dblAssValue = Format(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), "F")
    '                        dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")
    '                        dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
    '                        'dr("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
    '                        dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString), 2), "F")
    '                        dr("TaxID") = CInt(strSplit(2).ToString)
    '                        dr("DCPurchaseBillTaxID") = 0
    '                        dr("ICURRENT_AMD") = "I"
    '                        dtPurBillTax.Rows.Add(dr)
    '                        dtPurBillTax.AcceptChanges()
    '                    End If

    '                Next

    '                dt = dtPurBillTax
    '                HttpContext.Current.Session("PurBillTax") = dtPurBillTax


    '            Else

    '                If cbovat.SelectedValue <> "-1" Then

    '                    Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("PurBillTax"), DataTable)
    '                    Dim intj As Integer

    '                    For intj = 0 To dtPurBillTax.Rows.Count - 1
    '                        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
    '                        dtPurBillTax.AcceptChanges()
    '                    Next

    '                    'Dim Dv As New Data.DataView
    '                    'Dv = dtPurBill.DefaultView

    '                    'Dv.RowFilter = "ICURRENT_AMD<>'D'"
    '                    Dim Dv() As Data.DataRow
    '                    Dv = dtPurBill.Select("ICURRENT_AMD<>'D'AND ICURRENT_AMD<>'X'")

    '                    For intcnt = 0 To Dv.Length - 1
    '                        'If Not IsDBNull(Dv(intcnt)("Amount")) Then
    '                        decAmt = decAmt + Dv(intcnt)("Amount")
    '                        ' End If
    '                    Next


    '                    dr = dtPurBillTax.NewRow
    '                    Dim ds As New DataSet
    '                    Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
    '                    ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

    '                    'dr("%") = ds.Tables("Tax").Rows(0)("Tax")
    '                    'dr("Ass.Value") = Format(decAmt, "F")
    '                    'dr("Amount") = Format(((decAmt / 100) * dr("%")), "F")
    '                    'dr("TaxID") = cbovat.SelectedValue
    '                    dr("%") = ds.Tables("Tax").Rows(0)("Tax")
    '                    dblAssValue = Format(Math.Round(decAmt / (1 + (dr("%") / 100)), 2), "F")
    '                    dr("Ass.Value") = dblAssValue
    '                    dr("Amount") = Format(Math.Round(((dblAssValue / 100) * dr("%")), 2), "F")
    '                    dr("TaxID") = cbovat.SelectedValue
    '                    dr("DCPurchaseBillTaxID") = 0
    '                    dr("ICURRENT_AMD") = "I"
    '                    dtPurBillTax.Rows.Add(dr)
    '                    dtPurBillTax.AcceptChanges()
    '                    HttpContext.Current.Session("PurBillTax") = dtPurBillTax
    '                    dt = dtPurBillTax

    '                End If
    '            End If

    '        Else

    '            If chkvat.Checked = True Then

    '                For intcnt = 0 To dtPurBill.Rows.Count - 1
    '                    If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
    '                        If Col.Contains(CStr(dtPurBill.Rows(intcnt)("TaxID"))) = False Then
    '                            Col.Add(dtPurBill.Rows(intcnt)("Amount") & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
    '                        Else
    '                            Dim strItem As String = Col.Item(CStr(dtPurBill.Rows(intcnt)("TaxID")))
    '                            Dim strSplit As String() = strItem.Split("~")
    '                            decAmt = dtPurBill.Rows(intcnt)("Amount") + CDec(strSplit(0).ToString)
    '                            Col.Remove(CStr(dtPurBill.Rows(intcnt)("TaxID")))
    '                            Col.Add(decAmt & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
    '                        End If
    '                    End If
    '                Next

    '                dt.Rows.Clear()
    '                For intcnt = 1 To Col.Count
    '                    'dr = dt.NewRow
    '                    'Dim strItem As String = Col.Item(intcnt).ToString
    '                    'Dim strSplit As String() = strItem.Split("~")
    '                    'dr("%") = CDec(strSplit(1).ToString)
    '                    'dr("Ass.Value") = Format(CDec(strSplit(0).ToString), "F")
    '                    'dr("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
    '                    'dr("TaxID") = CInt(strSplit(2).ToString)
    '                    dr = dt.NewRow
    '                    Dim strItem As String = Col.Item(intcnt).ToString
    '                    Dim strSplit As String() = strItem.Split("~")
    '                    dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
    '                    dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")
    '                    dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
    '                    dr("Amount") = Format(Math.Round(((dblAssValue / 100) * CDec(strSplit(1).ToString)), 2), "F")
    '                    dr("TaxID") = CInt(strSplit(2).ToString)
    '                    dr("DCPurchaseBillTaxID") = 0
    '                    dr("ICURRENT_AMD") = "I"
    '                    dt.Rows.Add(dr)
    '                    dt.AcceptChanges()
    '                Next

    '                HttpContext.Current.Session("PurBillTax") = dt

    '            Else

    '                If cbovat.SelectedValue <> "-1" Then

    '                    For intcnt = 0 To dtPurBill.Rows.Count - 1
    '                        If Not IsDBNull(dtPurBill.Rows(intcnt)("Amount")) Then
    '                            decAmt = decAmt + dtPurBill.Rows(intcnt)("Amount")
    '                        End If
    '                    Next

    '                    dt.Rows.Clear()
    '                    dr = dt.NewRow
    '                    Dim ds As New DataSet
    '                    Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
    '                    ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

    '                    'dr("%") = ds.Tables("Tax").Rows(0)("Tax")
    '                    'dr("Ass.Value") = Format(decAmt, "F")
    '                    'dr("Amount") = Format(((decAmt / 100) * dr("%")), "F")
    '                    'dr("TaxID") = cbovat.SelectedValue
    '                    dr("%") = ds.Tables("Tax").Rows(0)("Tax")
    '                    dblAssValue = Format(Math.Round(decAmt / (1 + (dr("%") / 100)), 2), "F")
    '                    dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
    '                    dr("Amount") = Format(Math.Round(((dblAssValue / 100) * dr("%")), 2), "F")
    '                    dr("TaxID") = cbovat.SelectedValue
    '                    dr("DCPurchaseBillTaxID") = 0
    '                    dr("ICURRENT_AMD") = "I"
    '                    dt.Rows.Add(dr)
    '                    dt.AcceptChanges()
    '                    HttpContext.Current.Session("PurBillTax") = dt

    '                End If
    '            End If
    '        End If

    '        Dim DVFin As New DataView
    '        DVFin = dt.DefaultView
    '        DVFin.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U'"
    '        gvtax.DataSource = DVFin
    '        gvtax.DataBind()
    '        pnltax.Update()
    '        CalculateTotals()
    '    Catch ex As Exception
    '        Dim lbex As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
    '        lbex.Text = ex.Message
    '    End Try

    'End Sub


    Private Sub FocusNOPN()

        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim ddlpn As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_DCNO"), Usr_Ctrl_SearchListVer2)
        Dim txt_s As TextBox = CType(ddlpn.FindControl("txtsearch"), TextBox)
        Dim sm As ScriptManager = CType(ParentObj.Parent.FindControl("scriptmanager1"), ScriptManager)
        sm.SetFocus(txt_s)
    End Sub

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol
        Dim inti As Integer
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

        Dim Chk_Status As CheckBox = CType(Me.ParentObj.FindControl("chkIsVat"), CheckBox)
        Dim ChkGST As CheckBox = CType(Me.ParentObj.FindControl("chkGST"), CheckBox)
        Dim hidUomConversion As HiddenField = CType(Me.ParentObj.FindControl("hidUomConvesion"), HiddenField)
        If Chk_Status.Checked = False And ChkGST.Checked = False Then
            headerRow.Cells(headerRow.Cells.Count - 10).Style.Add("display", "none")
            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 10).Style.Add("display", "none")
            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 10).Style.Add("display", "none")
            Next
        Else
            headerRow.Cells(headerRow.Cells.Count - 10).Style.Add("display", "table-cell")
            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 10).Style.Add("display", "table-cell")
            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 10).Style.Add("display", "table-cell")
            Next
        End If

        If hidUomConversion.Value = "0" Then

            headerRow.Cells(headerRow.Cells.Count - 11).Style.Add("display", "none")
            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 11).Style.Add("display", "none")
            headerRow.Cells(headerRow.Cells.Count - 12).Style.Add("display", "none")
            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 12).Style.Add("display", "none")
            headerRow.Cells(headerRow.Cells.Count - 15).Style.Add("display", "none")
            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 15).Style.Add("display", "none")

            headerRow.Cells(headerRow.Cells.Count - 24).Enabled = False
            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 24).Enabled = False

            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 11).Style.Add("display", "none")
                GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 12).Style.Add("display", "none")
                GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 15).Style.Add("display", "none")

                GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 24).Enabled = False
            Next
        Else
            headerRow.Cells(headerRow.Cells.Count - 11).Style.Add("display", "table-cell")
            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 11).Style.Add("display", "table-cell")
            headerRow.Cells(headerRow.Cells.Count - 12).Style.Add("display", "table-cell")
            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 12).Style.Add("display", "table-cell")
            headerRow.Cells(headerRow.Cells.Count - 15).Style.Add("display", "table-cell")
            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 15).Style.Add("display", "table-cell")

            headerRow.Cells(headerRow.Cells.Count - 24).Enabled = False
            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 24).Enabled = False

            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 11).Style.Add("display", "table-cell")
                GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 12).Style.Add("display", "table-cell")
                GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 15).Style.Add("display", "table-cell")

                GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 24).Enabled = False
            Next
        End If



    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub
    Sub LoadTaxGrid()
        Try
            Dim chkExcTax As CheckBox = CType(ParentObj.Parent.FindControl("chkExcTax"), CheckBox)
            Dim chkvat As CheckBox = CType(ParentObj.Parent.FindControl("chkIsVat"), CheckBox)
            Dim cbovat As DropDownList = CType(ParentObj.Parent.FindControl("cboTax"), DropDownList)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim dtPurBill As DataTable = CType(HttpContext.Current.Session("SessPurBill" & "_" & GID), DataTable)
            Dim gvtax As GridView = CType(ParentObj.Parent.FindControl("gvtax"), GridView)
            Dim pnltax As UpdatePanel = CType(ParentObj.Parent.FindControl("pnltax"), UpdatePanel)
            Dim hidpb As HiddenField = CType(ParentObj.Parent.FindControl("hidpb"), HiddenField)
            Dim chkGST As CheckBox = CType(ParentObj.Parent.FindControl("chkGST"), CheckBox)
            Dim hidSupplierID As HiddenField = CType(ParentObj.Parent.FindControl("hidSupplierID"), HiddenField)
            Dim hidSupplierStateID As HiddenField = CType(ParentObj.Parent.FindControl("hidSupplierStateID"), HiddenField)
            Dim intSameState As Integer


            Dim dblAssValue As Double = "0.00"

            Dim strCurrentMode As String = "ICURRENT_AMD='X'"

            'OtherCharges
            Dim dtOtherChgTax As DataTable = CType(HttpContext.Current.Session("PurBill_OthCharge" & "_" & GID), DataTable)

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
            Dim intcnt1 As Int16 = 0
            Dim decAmt As Decimal
            Dim Col As New Collection

            dt.Columns.Add("%", GetType(Decimal))
            dt.Columns.Add("Ass.Value", GetType(Decimal))
            dt.Columns.Add("Amount", GetType(Decimal))
            dt.Columns.Add("TaxID", GetType(Integer))
            dt.Columns.Add("TaxTypeID", GetType(Integer))
            dt.Columns.Add("TaxType", GetType(String))
            dt.Columns.Add("DCPurchaseBillTaxID", GetType(Integer))
            dt.Columns.Add("ICURRENT_AMD", GetType(Char))

            If hidpb.Value <> "0" Then
                If chkGST.Checked = True Then
                    If (HttpContext.Current.Session("BranchStateID") <> hidSupplierStateID.Value) Then
                        intSameState = 1
                    Else
                        intSameState = 2
                    End If

                    Dim Dv() As Data.DataRow

                    Dv = dtPurBill.Select("ICURRENT_AMD<>'D'")

                    If chkExcTax.Checked = True Then
                        For intcnt = 0 To Dv.Length - 1
                            If Col.Contains(CStr(Dv(intcnt)("TaxID"))) = False Then
                                Col.Add(Dv(intcnt)("Amount") & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                            Else
                                Dim strItem As String = Col.Item(CStr(Dv(intcnt)("TaxID")))
                                Dim strSplit As String() = strItem.Split("~")
                                decAmt = Dv(intcnt)("Amount") + CDec(strSplit(0).ToString)
                                Col.Remove(CStr(Dv(intcnt)("TaxID")))
                                Col.Add(decAmt & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                            End If
                        Next
                    Else
                        For intcnt = 0 To Dv.Length - 1
                            If Col.Contains(CStr(Dv(intcnt)("TaxID"))) = False Then
                                dblAssValue = Format(Math.Round(CDec(Dv(intcnt)("Amount")) / (1 + (Dv(intcnt)("TaxPercent") / 100)), 2), "F")
                                Col.Add(dblAssValue & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                            Else
                                Dim strItem As String = Col.Item(CStr(Dv(intcnt)("TaxID")))
                                Dim strSplit As String() = strItem.Split("~")
                                dblAssValue = Format(Math.Round(CDec(Dv(intcnt)("Amount")) / (1 + (Dv(intcnt)("TaxPercent") / 100)), 2), "F")
                                decAmt = dblAssValue + CDec(strSplit(0).ToString)
                                Col.Remove(CStr(Dv(intcnt)("TaxID")))
                                Col.Add(decAmt & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                            End If
                        Next
                    End If

                    'For TaxableOtherCharges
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


                    Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("PurBillTax" & "_" & GID), DataTable)
                    Dim intj As Integer

                    For intj = 0 To dtPurBillTax.Rows.Count - 1
                        If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
                            dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                            dtPurBillTax.AcceptChanges()
                        Else
                            Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                            Dim strSplit As String() = strItem.Split("~")
                            dblAssValue = Format(Math.Round((CDec(strSplit(0).ToString)), 2), "F")
                            dtPurBillTax.Rows(intj)("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                            If intSameState = 1 Then
                                dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString)) / 100), 2), "F")
                            Else
                                dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString / 2)) / 100), 2), "F")
                            End If
                            dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                            dtPurBillTax.AcceptChanges()
                        End If

                    Next

                    For intcnt = 1 To Col.Count
                        Dim strItem As String = Col.Item(intcnt).ToString
                        Dim strSplit As String() = strItem.Split("~")
                        Dim DvTaxAdd() As Data.DataRow


                        DvTaxAdd = dtPurBillTax.Select("TaxID=" & CInt(strSplit(2).ToString))

                        For intcnt1 = 1 To intSameState
                            If DvTaxAdd.Length = 0 Then
                                dr = dtPurBillTax.NewRow
                                dblAssValue = Format(Math.Round((CDec(strSplit(0).ToString)), 2), "F")
                                If intSameState = 1 Then
                                    dr("%") = CDec(strSplit(1).ToString)
                                    dr("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString)) / 100), 2), "F")
                                    dr("TaxTypeID") = ModuleEnum.GSTEnum.IGST
                                    dr("TaxType") = ModuleEnum.GSTEnum.IGST.ToString
                                Else
                                    dr("%") = CDec(strSplit(1).ToString / 2)
                                    dr("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString / 2)) / 100), 2), "F")
                                    If intcnt1 = 1 Then
                                        dr("TaxTypeID") = ModuleEnum.GSTEnum.CGST
                                        dr("TaxType") = ModuleEnum.GSTEnum.CGST.ToString
                                    Else
                                        dr("TaxTypeID") = ModuleEnum.GSTEnum.SGST
                                        dr("TaxType") = ModuleEnum.GSTEnum.SGST.ToString
                                    End If
                                End If

                                dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                dr("TaxID") = CInt(strSplit(2).ToString)
                                dr("DCPurchaseBillTaxID") = 0
                                dr("ICURRENT_AMD") = "I"
                                dtPurBillTax.Rows.Add(dr)
                                dtPurBillTax.AcceptChanges()
                            End If
                        Next
                    Next

                    dt = dtPurBillTax

                    HttpContext.Current.Session("PurBillTax" & "_" & GID) = dtPurBillTax
                Else

                    If chkvat.Checked = True Then

                        Dim Dv() As Data.DataRow
                        Dv = dtPurBill.Select("ICURRENT_AMD<>'D'")

                        If chkExcTax.Checked = True Then
                            For intcnt = 0 To Dv.Length - 1
                                If Col.Contains(CStr(Dv(intcnt)("TaxID"))) = False Then
                                    Col.Add(Dv(intcnt)("Amount") & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                                Else
                                    Dim strItem As String = Col.Item(CStr(Dv(intcnt)("TaxID")))
                                    Dim strSplit As String() = strItem.Split("~")
                                    decAmt = Dv(intcnt)("Amount") + CDec(strSplit(0).ToString)
                                    Col.Remove(CStr(Dv(intcnt)("TaxID")))
                                    Col.Add(decAmt & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                                End If
                            Next
                        Else
                            For intcnt = 0 To Dv.Length - 1
                                If Col.Contains(CStr(Dv(intcnt)("TaxID"))) = False Then
                                    dblAssValue = Format(Math.Round(CDec(Dv(intcnt)("Amount")) / (1 + (Dv(intcnt)("TaxPercent") / 100)), 2), "F")
                                    Col.Add(dblAssValue & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                                Else
                                    Dim strItem As String = Col.Item(CStr(Dv(intcnt)("TaxID")))
                                    Dim strSplit As String() = strItem.Split("~")
                                    dblAssValue = Format(Math.Round(CDec(Dv(intcnt)("Amount")) / (1 + (Dv(intcnt)("TaxPercent") / 100)), 2), "F")
                                    decAmt = dblAssValue + CDec(strSplit(0).ToString)
                                    Col.Remove(CStr(Dv(intcnt)("TaxID")))
                                    Col.Add(decAmt & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                                End If
                            Next
                        End If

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

                        Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("PurBillTax" & "_" & GID), DataTable)
                        Dim intj As Integer


                        For intj = 0 To dtPurBillTax.Rows.Count - 1
                            If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
                                dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                dtPurBillTax.AcceptChanges()
                            Else
                                Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                                Dim strSplit As String() = strItem.Split("~")
                                dblAssValue = Format(Math.Round((CDec(strSplit(0).ToString)), 2), "F")
                                dtPurBillTax.Rows(intj)("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString)) / 100), 2), "F")
                                dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                                dtPurBillTax.AcceptChanges()
                            End If

                        Next

                        For intcnt = 1 To Col.Count
                            Dim strItem As String = Col.Item(intcnt).ToString
                            Dim strSplit As String() = strItem.Split("~")
                            Dim DvTaxAdd() As Data.DataRow


                            DvTaxAdd = dtPurBillTax.Select("TaxID=" & CInt(strSplit(2).ToString))

                            If DvTaxAdd.Length = 0 Then
                                dr = dtPurBillTax.NewRow
                                dr("%") = CDec(strSplit(1).ToString)
                                dblAssValue = Format(Math.Round((CDec(strSplit(0).ToString)), 2), "F")
                                dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                dr("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString)) / 100), 2), "F")
                                dr("TaxTypeID") = ModuleEnum.GSTEnum.IsVat
                                dr("TaxType") = ModuleEnum.GSTEnum.IsVat.ToString
                                dr("TaxID") = CInt(strSplit(2).ToString)
                                dr("DCPurchaseBillTaxID") = 0
                                dr("ICURRENT_AMD") = "I"
                                dtPurBillTax.Rows.Add(dr)
                                dtPurBillTax.AcceptChanges()
                            End If

                        Next

                        dt = dtPurBillTax

                        HttpContext.Current.Session("PurBillTax" & "_" & GID) = dtPurBillTax


                    Else

                        If cbovat.SelectedValue <> "-1" Then

                            Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("PurBillTax" & "_" & GID), DataTable)
                            Dim intj As Integer


                            dr = dtPurBillTax.NewRow
                            Dim ds As New DataSet
                            Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
                            ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")


                            For intj = 0 To dtPurBillTax.Rows.Count - 1
                                dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                dtPurBillTax.AcceptChanges()
                            Next

                            'Dim Dv As New Data.DataView
                            'Dv = dtPurBill.DefaultView

                            'Dv.RowFilter = "ICURRENT_AMD<>'D'"
                            Dim Dv() As Data.DataRow
                            Dv = dtPurBill.Select("ICURRENT_AMD<>'D'AND ICURRENT_AMD<>'X'")

                            'For intcnt = 0 To Dv.Length - 1
                            '    'If Not IsDBNull(Dv(intcnt)("Amount")) Then
                            '    decAmt = decAmt + Dv(intcnt)("Amount")
                            '    ' End If
                            'Next


                            If chkExcTax.Checked = True Then
                                dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                                For intcnt = 0 To Dv.Length - 1
                                    decAmt = decAmt + Dv(intcnt)("Amount")
                                Next

                            Else
                                dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                                For intcnt = 0 To Dv.Length - 1
                                    decAmt = decAmt + (Dv(intcnt)("Amount") / (1 + (dr("%") / 100)))
                                Next

                            End If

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

                            'If drPRecOther.Length >= 1 Then
                            '    For intcnt = 0 To drPRecOther.Length - 1
                            '        If CDbl(drPRecOther(intcnt)("TaxPercent")) <> "0" Or CDbl(drPRecOther(intcnt)("TaxPercent")) <> "0.00" Then
                            '            decAmt = decAmt + CDbl(drPRecOther(intcnt)("OtherAmount"))
                            '        End If
                            '    Next
                            'End If


                            'dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                            'dr("Ass.Value") = Format(decAmt, "F")
                            'dr("Amount") = Format(((decAmt / 100) * dr("%")), "F")
                            'dr("TaxID") = cbovat.SelectedValue
                            'If chkExcTax.Checked = True Then
                            '    dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                            '    dblAssValue = Format(Math.Round(decAmt, 2), "F")
                            'Else
                            '    dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                            '    dblAssValue = Format(Math.Round(decAmt / (1 + (dr("%") / 100)), 2), "F")
                            'End If
                            'dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                            'dblAssValue = Format(Math.Round(decAmt / (1 + (dr("%") / 100)), 2), "F")

                            dblAssValue = Format(Math.Round(decAmt, 2), "F")

                            dr("Ass.Value") = dblAssValue
                            dr("Amount") = Format(Math.Round(((dblAssValue / 100) * dr("%")), 2), "F")
                            dr("TaxID") = cbovat.SelectedValue
                            dr("TaxTypeID") = ModuleEnum.GSTEnum.NonVat
                            dr("TaxType") = ModuleEnum.GSTEnum.NonVat.ToString
                            dr("DCPurchaseBillTaxID") = 0
                            dr("ICURRENT_AMD") = "I"
                            dtPurBillTax.Rows.Add(dr)
                            dtPurBillTax.AcceptChanges()
                            HttpContext.Current.Session("PurBillTax" & "_" & GID) = dtPurBillTax
                            dt = dtPurBillTax

                        End If
                    End If
                End If
            Else
                'To chk Now
                If chkGST.Checked = True Then

                    If (HttpContext.Current.Session("BranchStateID") <> hidSupplierStateID.Value) Then
                        intSameState = 1
                    Else
                        intSameState = 2
                    End If

                    If chkExcTax.Checked = True Then
                        For intcnt = 0 To dtPurBill.Rows.Count - 1
                            If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
                                If Col.Contains(CStr(dtPurBill.Rows(intcnt)("TaxID"))) = False Then
                                    Col.Add(dtPurBill.Rows(intcnt)("Amount") & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID") & "~" & dtPurBill.Rows(intcnt)("Rate") & "~" & dtPurBill.Rows(intcnt)("Qty"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                Else
                                    Dim strItem As String = Col.Item(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                    Dim strSplit As String() = strItem.Split("~")
                                    decAmt = dtPurBill.Rows(intcnt)("Amount") + CDec(strSplit(0).ToString)
                                    Col.Remove(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                    Col.Add(decAmt & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID") & "~" & dtPurBill.Rows(intcnt)("Rate") & "~" & dtPurBill.Rows(intcnt)("Qty"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                End If
                            End If
                        Next
                    Else
                        For intcnt = 0 To dtPurBill.Rows.Count - 1
                            If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
                                If Col.Contains(CStr(dtPurBill.Rows(intcnt)("TaxID"))) = False Then
                                    dblAssValue = Format(Math.Round(CDec(dtPurBill.Rows(intcnt)("Amount")) / (1 + (dtPurBill.Rows(intcnt)("TaxPercent") / 100)), 2), "F")
                                    Col.Add(dblAssValue & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID") & "~" & dtPurBill.Rows(intcnt)("Rate") & "~" & dtPurBill.Rows(intcnt)("Qty"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                Else
                                    Dim strItem As String = Col.Item(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                    Dim strSplit As String() = strItem.Split("~")
                                    dblAssValue = Format(Math.Round(CDec(dtPurBill.Rows(intcnt)("Amount")) / (1 + (dtPurBill.Rows(intcnt)("TaxPercent") / 100)), 2), "F")
                                    decAmt = dblAssValue + CDec(strSplit(0).ToString)
                                    Col.Remove(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                    Col.Add(decAmt & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID") & "~" & dtPurBill.Rows(intcnt)("Rate") & "~" & dtPurBill.Rows(intcnt)("Qty"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                End If
                            End If
                        Next
                    End If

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

                            dblAssValue = Format(Math.Round((CDec(strSplit(0).ToString)), 2), "F")
                            If intSameState = 1 Then
                                dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
                                dr("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString)) / 100), 2), "F")
                                dr("TaxTypeID") = ModuleEnum.GSTEnum.IGST
                                dr("TaxType") = ModuleEnum.GSTEnum.IGST.ToString
                            Else
                                dr("%") = Format(Math.Round(CDec(strSplit(1).ToString / 2), 2), "F")
                                dr("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString / 2)) / 100), 2), "F")
                                If intcnt1 = 1 Then
                                    dr("TaxTypeID") = ModuleEnum.GSTEnum.CGST
                                    dr("TaxType") = ModuleEnum.GSTEnum.CGST.ToString
                                Else
                                    dr("TaxTypeID") = ModuleEnum.GSTEnum.SGST
                                    dr("TaxType") = ModuleEnum.GSTEnum.SGST.ToString
                                End If
                            End If

                            dblAssValue = Format(Math.Round((CDec(strSplit(0).ToString)), 2), "F")
                            dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                            dr("TaxID") = CInt(strSplit(2).ToString)
                            dr("DCPurchaseBillTaxID") = 0
                            dr("ICURRENT_AMD") = "I"
                            dt.Rows.Add(dr)
                            dt.AcceptChanges()
                        Next
                    Next

                    HttpContext.Current.Session("PurBillTax" & "_" & GID) = dt

                Else
                    If chkvat.Checked = True Then

                        If chkExcTax.Checked = True Then
                            For intcnt = 0 To dtPurBill.Rows.Count - 1
                                If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
                                    If Col.Contains(CStr(dtPurBill.Rows(intcnt)("TaxID"))) = False Then
                                        Col.Add(dtPurBill.Rows(intcnt)("Amount") & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID") & "~" & dtPurBill.Rows(intcnt)("Rate") & "~" & dtPurBill.Rows(intcnt)("Qty"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                    Else
                                        Dim strItem As String = Col.Item(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                        Dim strSplit As String() = strItem.Split("~")
                                        decAmt = dtPurBill.Rows(intcnt)("Amount") + CDec(strSplit(0).ToString)
                                        Col.Remove(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                        Col.Add(decAmt & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID") & "~" & dtPurBill.Rows(intcnt)("Rate") & "~" & dtPurBill.Rows(intcnt)("Qty"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                    End If
                                End If
                            Next
                        Else
                            For intcnt = 0 To dtPurBill.Rows.Count - 1
                                If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
                                    If Col.Contains(CStr(dtPurBill.Rows(intcnt)("TaxID"))) = False Then
                                        dblAssValue = Format(Math.Round(CDec(dtPurBill.Rows(intcnt)("Amount")) / (1 + (dtPurBill.Rows(intcnt)("TaxPercent") / 100)), 2), "F")
                                        Col.Add(dblAssValue & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID") & "~" & dtPurBill.Rows(intcnt)("Rate") & "~" & dtPurBill.Rows(intcnt)("Qty"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                    Else
                                        Dim strItem As String = Col.Item(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                        Dim strSplit As String() = strItem.Split("~")
                                        dblAssValue = Format(Math.Round(CDec(dtPurBill.Rows(intcnt)("Amount")) / (1 + (dtPurBill.Rows(intcnt)("TaxPercent") / 100)), 2), "F")
                                        decAmt = dblAssValue + CDec(strSplit(0).ToString)
                                        Col.Remove(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                        Col.Add(decAmt & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID") & "~" & dtPurBill.Rows(intcnt)("Rate") & "~" & dtPurBill.Rows(intcnt)("Qty"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                    End If
                                End If
                            Next
                        End If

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
                            dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
                            dblAssValue = Format(Math.Round((CDec(strSplit(0).ToString)), 2), "F")
                            dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                            dr("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString)) / 100), 2), "F")
                            dr("TaxID") = CInt(strSplit(2).ToString)
                            dr("TaxTypeID") = ModuleEnum.GSTEnum.IsVat
                            dr("TaxType") = ModuleEnum.GSTEnum.IsVat.ToString
                            dr("DCPurchaseBillTaxID") = 0
                            dr("ICURRENT_AMD") = "I"
                            dt.Rows.Add(dr)
                            dt.AcceptChanges()
                        Next

                        HttpContext.Current.Session("PurBillTax" & "_" & GID) = dt

                    Else

                        If cbovat.SelectedValue <> "-1" Then

                            'For intcnt = 0 To dtPurBill.Rows.Count - 1
                            '    If Not IsDBNull(dtPurBill.Rows(intcnt)("Amount")) Then
                            '        decAmt = decAmt + dtPurBill.Rows(intcnt)("Amount")
                            '    End If
                            'Next

                            dt.Rows.Clear()
                            dr = dt.NewRow
                            Dim ds As New DataSet
                            Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
                            ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

                            dr("%") = ds.Tables("Tax").Rows(0)("Tax")

                            If chkExcTax.Checked = True Then
                                For intcnt = 0 To dtPurBill.Rows.Count - 1
                                    If (Not IsDBNull(dtPurBill.Rows(intcnt)("Amount"))) Then
                                        decAmt = decAmt + dtPurBill.Rows(intcnt)("Amount")
                                    End If
                                Next
                            Else
                                For intcnt = 0 To dtPurBill.Rows.Count - 1
                                    If (Not IsDBNull(dtPurBill.Rows(intcnt)("Amount"))) Then
                                        decAmt = decAmt + (dtPurBill.Rows(intcnt)("Amount") / (1 + (dr("%") / 100)))
                                    End If
                                Next
                            End If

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


                            dblAssValue = Format(Math.Round(decAmt, 2), "F")

                            dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                            dr("Amount") = Format(Math.Round(((dblAssValue / 100) * dr("%")), 2), "F")
                            dr("TaxID") = cbovat.SelectedValue
                            dr("TaxTypeID") = ModuleEnum.GSTEnum.NonVat
                            dr("TaxType") = ModuleEnum.GSTEnum.NonVat.ToString
                            dr("DCPurchaseBillTaxID") = 0
                            dr("ICURRENT_AMD") = "I"
                            dt.Rows.Add(dr)
                            dt.AcceptChanges()
                            HttpContext.Current.Session("PurBillTax" & "_" & GID) = dt

                        End If
                    End If
                End If
            End If

            Dim DVFin As New DataView
            DVFin = dt.DefaultView
            DVFin.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U'"
            gvtax.DataSource = DVFin
            gvtax.DataBind()
            pnltax.Update()
            CalculateTotals()
        Catch ex As Exception
            Dim lbex As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try

    End Sub
    Public Sub CalculateTotals()

        Try

            Dim dbltotothamt As Double, totalamt As Double, totaltaxamt As Double, j As Integer
            Dim dblTaxabletotothamt As Double
            Dim dblnonTaxabletotothamt As Double
            Dim Dvaq() As DataRow
            Dim Dvaqs As DataView
            Dim DvaqAssval() As DataRow
            Dim DvItemGrid() As DataRow
            Dim DvaqOther() As DataRow
            Dim chkExcTax As CheckBox = CType(ParentObj.Parent.FindControl("chkExcTax"), CheckBox)
            Dim dbltotalAmt As Double
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            'If Not HttpContext.Current.Session("SessPurBill") Is Nothing Then
            '    Dim dt As New DataTable
            '    dt = CType(HttpContext.Current.Session("SessPurBill"), DataTable)
            '    If Not dt Is Nothing Then
            '        If dt.Rows.Count > 0 Then

            '            Dvaq = dt.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
            '            For j = 0 To Dvaq.Length - 1
            '                If Not IsDBNull(Dvaq(j)("Amount")) Then
            '                    totalamt += Dvaq(j)("Amount")
            '                End If
            '            Next
            '        End If
            '    End If
            'End If

            Dim dttax As DataTable = CType(HttpContext.Current.Session("PurBillTax" & "_" & GID), System.Data.DataTable)

            If Not HttpContext.Current.Session("PurBillTax" & "_" & GID) Is Nothing Then
                Dvaqs = dttax.DefaultView
                Dvaqs.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U' OR ICURRENT_AMD='N'"
                For j = 0 To Dvaqs.Count - 1
                    totaltaxamt += Dvaqs(j)("Amount")
                    If Dvaqs(j)("TaxTypeID") <> 3 Then
                        totalamt += Dvaqs(j)("Ass.Value")
                    End If
                Next
            End If




            Dim dtother As System.Data.DataTable

            dtother = CType(HttpContext.Current.Session("PurBill_OthCharge" & "_" & GID), System.Data.DataTable)

            Dim intj As Integer

            If (Not HttpContext.Current.Session("PurBill_OthCharge" & "_" & GID) Is Nothing) Then
                Dvaq = dtother.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
                For intj = 0 To Dvaq.Length - 1
                    'dbltotothamt += CDbl(Dvaq(intj)("OtherAmount"))
                    If CDbl(Dvaq(intj)("TaxPercent")) <> "0" Or CDbl(Dvaq(intj)("TaxPercent")) <> "0.00" Then
                        dblTaxabletotothamt += CDbl(Dvaq(intj)("OtherAmount"))
                    Else
                        dblnonTaxabletotothamt += CDbl(Dvaq(intj)("OtherAmount"))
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
            '            drtot("Amount") = Format(totalamt - totaltaxamt, "F")
            drtot("Amount") = Format(Math.Round(CDec((CDec(totalamt) - CDec(dblTaxabletotothamt))), 2), "F")
            dbltotalAmt = Format(Math.Round(CDec((CDec(totalamt) - CDec(dblTaxabletotothamt))), 2), "F")
            dttot.Rows.Add(drtot)

            drtot = dttot.NewRow
            drtot("Description") = "Taxable Other Amount"
            drtot("Amount") = Format(dblTaxabletotothamt, "F")
            dttot.Rows.Add(drtot)

            drtot = dttot.NewRow
            drtot("Description") = "Total Tax Amount"
            drtot("Amount") = Format(totaltaxamt, "F")
            dttot.Rows.Add(drtot)

            drtot = dttot.NewRow
            drtot("Description") = "NonTaxable Other Amount"
            drtot("Amount") = Format(dblnonTaxabletotothamt, "F")
            dttot.Rows.Add(drtot)

            drtot = dttot.NewRow
            drtot("Description") = "Grand Total Amount"
            '            drtot("Amount") = Format(dbltotothamt + totaltaxamt + (totalamt - totaltaxamt), "F")
            drtot("Amount") = Format(dblnonTaxabletotothamt + dblTaxabletotothamt + totaltaxamt + dbltotalAmt, "F")
            dttot.Rows.Add(drtot)
            dttot.AcceptChanges()

            gvtotal.DataSource = dttot
            gvtotal.DataBind()

            pnlGridTotal.Update()

        Catch ex As Exception
            Dim lbex As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
End Class
