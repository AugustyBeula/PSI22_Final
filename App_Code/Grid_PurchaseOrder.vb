Imports Microsoft.VisualBasic
Imports System.Data
Public Class Grid_PurchaseOrder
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
            dt = CType(HttpContext.Current.Session("SessPO" & "_" & GID), DataTable)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim btn_Item As Button = CType(headerRow.FindControl("btn_Item"), Button)
            Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
            Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
            Dim dtTax As DataTable

            Dim ID As String = HttpContext.Current.Request.QueryString("ID")
            If Not ID Is Nothing And Not HttpContext.Current.Session("PurchaseOrderflag") Is Nothing Then
                If (ID <> "0") Then
                    Dim ds As DataSet
                    Dim astrData As New ArrayList
                    Dim astrSql As New ArrayList
                    Dim astrNme As New ArrayList

                    astrData.Add(dbac.fn_concat("PurchaseOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ID, 0))
                    astrSql.Add("SP_00165_S_tmPurchaseOrder")
                    astrNme.Add("PO")

                    ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                    If Not ds Is Nothing Then
                        dt = ds.Tables("PO1")
                        HttpContext.Current.Session("SessPO" & "_" & GID) = dt
                        usrctrlSecondLevel.GridViewDataBind("SessPO" & "_" & GID)
                        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
                    End If

                    dtTax = ds.Tables("PO3")
                    HttpContext.Current.Session("purOrdtax" & "_" & GID) = dtTax

                End If
            End If

            If (GVIdeaGrid.Rows.Count >= 1) Then
                usrctrlSecondLevel.GridHeader()
            End If

            Dim intIndex As Integer, bolAllowDelete As Boolean
            For intIndex = 0 To dt.Rows.Count - 1
                If Not IsDBNull(dt.Rows(intIndex)("AllowDeletion")) Then
                    If dt.Rows(intIndex)("AllowDeletion") = 1 Then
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

            Dim hidRightsRate As HiddenField
            hidRightsRate = amdvc.FindControl("hid_Rate")

            If (hidRightsRate.Value.ToLower = "y") Then
                ' txt_Rate.Attributes.Remove("disabled")
            Else
                txt_Rate.Attributes.Remove("disabled")
                txt_Rate.Attributes.Add("disabled", True)
            End If
            objGridGen.sbSelectMaxUomScale("SessPO" & "_" & GID, usrctrThirdLevel)
            objGridGen.sbSelectMaxBaseUomScale("SessPO" & "_" & GID, usrctrThirdLevel)
            LoadTaxGrid()
            HideCol()
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowAdd(ByVal intRowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowAdd
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
            objGridGen.sbSelectMaxUomScale("SessPO" & "_" & GID, usrctrThirdLevel)
            objGridGen.sbSelectMaxBaseUomScale("SessPO" & "_" & GID, usrctrThirdLevel)
            LoadTaxGrid()
            HideCol()
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessPO" & "_" & GID, usrctrThirdLevel)
        objGridGen.sbSelectMaxBaseUomScale("SessPO" & "_" & GID, usrctrThirdLevel)
        LoadTaxGrid()
        CalculateTotals()
        HideCol()
    End Sub

    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_uomid As HiddenField = CType(headerRow.FindControl("txt_uomid"), HiddenField)
            Dim txt_Baseuomid As HiddenField = CType(headerRow.FindControl("txt_Baseuomid"), HiddenField)
            Dim txtBaseQty As TextBox = CType(headerRow.FindControl("txt_BaseQty"), TextBox)
            Dim inti As Integer
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            HideCol()
            Dim ID As String = HttpContext.Current.Request.QueryString("ID")
            If Not ID Is Nothing Then
                If (HttpContext.Current.Session("PurchaseOrderflag") <> Nothing And ID <> 0) Then
                    '''headerRow.Cells(headerRow.Cells.Count - 17).Enabled = False
                    GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 17).Enabled = False
                End If
            End If
            If txt_uomid.Value = txt_Baseuomid.Value Then
                txtBaseQty.Enabled = False
                ' ''headerRow.Cells(headerRow.Cells.Count - 10).Enabled = False
                GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 10).Enabled = False
                For inti = 0 To GVIdeaGrid.Rows.Count - 1
                    '''headerRow.Cells(headerRow.Cells.Count - 10).Enabled = False
                    GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 10).Enabled = False
                Next
            Else
                txtBaseQty.Enabled = True
                ' ''headerRow.Cells(headerRow.Cells.Count - 10).Enabled = True
                GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 10).Enabled = True
                For inti = 0 To GVIdeaGrid.Rows.Count - 1
                    ' ''headerRow.Cells(headerRow.Cells.Count - 10).Enabled = True
                    GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 10).Enabled = True
                Next
            End If
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessPO" & "_" & GID, usrctrThirdLevel)
        objGridGen.sbSelectMaxBaseUomScale("SessPO" & "_" & GID, usrctrThirdLevel)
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
            Dim dtAdhocSIN As DataTable = CType(HttpContext.Current.Session("SessPO" & "_" & GID), DataTable)
            Dim dr() As DataRow
            dr = dtAdhocSIN.Select("ItemId=" & txtItemID.Value)
            'Umai
            Dim intIndex As Integer
            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                ' If GVIdeaGrid.Rows(intIndex).Cells(3).Text = txtItemID.Value Then
                If (dr.Length >= 1) Then
                    Cancel = False
                    lblerrmsg.Text = "Item - Duplication"
                    Exit For
                End If
            Next

            'dr = dtAdhocSIN.Select("ItemId=" & txtItemID.Value)
            'If (dr.Length >= 1) Then
            '    Cancel = False
            '    lblerrmsg.Text = "Item - Duplication"
            'End If

            LoadTaxGrid()
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowDelete(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Dim lbex As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Cancel = True
        Dim dt As DataTable

        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        dt = CType(HttpContext.Current.Session("SessPO" & "_" & GID), DataTable)
        If dt.Rows(intRow)("AllowDeletion") = 1 Then
            Cancel = False
            '   lbex.Text = "This Item is already referred"
            Dim inti As Int16
            For inti = 0 To dt.Rows.Count - 1
                If dt.Rows(intRow)("AllowDeletion") = 1 Then
                    lbex.Text = dt.Rows(intRow)("PartNumber") & " : " & "cannot be removed, inward already raised"
                End If
            Next
        End If
        LoadTaxGrid()
    End Sub

    Public Sub BeforeRowEdit(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Try
            Cancel = True
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim hidRightsRate As HiddenField
            Dim txt_Rate As TextBox
            Dim txtQty As TextBox
            Dim btn_Item As Button
            Dim amdvc As Object

            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            amdvc = ParentObj.Parent.FindControl("AMDVC")
            hidRightsRate = amdvc.FindControl("hid_Rate")
            txt_Rate = CType(headerRow.FindControl("txt_Rate"), TextBox)
            txtQty = CType(headerRow.FindControl("txt_Qty"), TextBox)
            btn_Item = CType(headerRow.FindControl("btn_Item"), Button)
            If Not btn_Item Is Nothing Then
                btn_Item.Enabled = False
            End If
            If (hidRightsRate.Value.ToLower = "y") Then
                objGridGen.sb_FocusTxt("txt_Rate", ParentObj, usrctrlSecondLevel)
            Else
                txt_Rate.Attributes.Remove("disabled")
                txt_Rate.Attributes.Add("disabled", True)
                txt_Rate.CssClass = "txtbox_bold"
                objGridGen.sb_FocusTxt("txt_Qty", ParentObj, usrctrlSecondLevel)
            End If

            Dim dtAdhocID As DataTable = CType(HttpContext.Current.Session("SessPO" & "_" & GID), DataTable)

            If dtAdhocID.Rows(intRow)("isService") = 1 Then
                'txtQty.Attributes.Add("disabled", True)
            Else
                txtQty.Attributes.Add("disabled", False)
                txtQty.Attributes.Remove("disabled")
            End If


        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowUpdate(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate
        Cancel = True
        LoadTaxGrid()
    End Sub

    Public Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessPO" & "_" & GID, usrctrThirdLevel)
        objGridGen.sbSelectMaxBaseUomScale("SessPO" & "_" & GID, usrctrThirdLevel)
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim btn_Item As Button
        btn_Item = CType(headerRow.FindControl("btn_Item"), Button)
        If Not btn_Item Is Nothing Then
            btn_Item.Enabled = True
        End If
    End Sub

    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Return "SessPO" & "_" & GID
    End Function

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
    End Sub

    Public Sub GridFill() Implements ITIdeaGRIDEvents.GridFill
        'objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        objGridGen.sbSelectMaxUomScale("SessPO" & "_" & GID, usrctrThirdLevel)
        objGridGen.sbSelectMaxBaseUomScale("SessPO" & "_" & GID, usrctrThirdLevel)
        LoadTaxGrid()
        CalculateTotals()
        HideCol()
    End Sub

    Public Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown

    End Sub

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol
        Try
            Dim inti As Integer
            usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
            Dim hidMultiUomController As HiddenField = CType(Me.ParentObj.FindControl("hidMultiUomController"), HiddenField)

            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim Chk_Status As CheckBox = CType(Me.ParentObj.FindControl("chkVat"), CheckBox)
            Dim Chk_GST As CheckBox = CType(Me.ParentObj.FindControl("chkGST"), CheckBox)

            If Chk_Status.Checked = False And Chk_GST.Checked = False Then
                'headerRow.Cells(headerRow.Cells.Count - 8).Style.Add("display", "none")
                'GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 8).Style.Add("display", "none")
                'For inti = 0 To GVIdeaGrid.Rows.Count - 1
                '    GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 8).Style.Add("display", "none")
                'Next
                headerRow.Cells(headerRow.Cells.Count - 8).Visible = False
                GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 8).Visible = False
                For inti = 0 To GVIdeaGrid.Rows.Count - 1
                    GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 8).Visible = False
                Next
            Else
                'headerRow.Cells(headerRow.Cells.Count - 8).Style.Add("display", "table-cell")
                'GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 8).Style.Add("display", "table-cell")
                'For inti = 0 To GVIdeaGrid.Rows.Count - 1
                '    GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 8).Style.Add("display", "table-cell")
                'Next
                headerRow.Cells(headerRow.Cells.Count - 8).Visible = True
                GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 8).Visible = True
                For inti = 0 To GVIdeaGrid.Rows.Count - 1
                    GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 8).Visible = True
                Next
            End If

            If hidMultiUomController.Value = "0" Then
                'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 11).HeaderStyle.CssClass = "hiddencol"
                'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 11).ItemStyle.CssClass = "hiddencol"
                'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 11).FooterStyle.CssClass = "hiddencol"

                'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 12).HeaderStyle.CssClass = "hiddencol"
                'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 12).ItemStyle.CssClass = "hiddencol"
                'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 12).FooterStyle.CssClass = "hiddencol"

                'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 13).HeaderStyle.CssClass = "hiddencol"
                'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 13).ItemStyle.CssClass = "hiddencol"
                'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 13).FooterStyle.CssClass = "hiddencol"

                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 11).Visible = False
              
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 12).Visible = False
            

                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 13).Visible = False
               





                headerRow.Cells(headerRow.Cells.Count - 23).Enabled = False
                GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 23).Enabled = False

            Else

                'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 13).HeaderStyle.CssClass = "viscol"
                'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 13).ItemStyle.CssClass = "viscol"
                'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 13).FooterStyle.CssClass = "viscol"

                'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 12).HeaderStyle.CssClass = "viscol"
                'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 12).ItemStyle.CssClass = "viscol"
                'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 12).FooterStyle.CssClass = "viscol"

                'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 11).HeaderStyle.CssClass = "viscol"
                'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 11).ItemStyle.CssClass = "viscol"
                'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 11).FooterStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 11).Visible = True

                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 12).Visible = True


                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 13).Visible = True


                headerRow.Cells(headerRow.Cells.Count - 23).Enabled = True
                GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 23).Enabled = True

            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub

    '' ''Sub LoadTaxGrid()
    '' ''    Try
    '' ''        Dim dtPurBill As DataTable = CType(HttpContext.Current.Session("SessPO"), DataTable)
    '' ''        Dim chkExcTax As CheckBox = CType(ParentObj.Parent.FindControl("chkExcTax"), CheckBox)
    '' ''        Dim chkvat As CheckBox = CType(ParentObj.Parent.FindControl("chkvat"), CheckBox)
    '' ''        Dim cbovat As DropDownList = CType(ParentObj.Parent.FindControl("cboTax"), DropDownList)
    '' ''        Dim gvtax As GridView = CType(ParentObj.Parent.FindControl("gvtax"), GridView)
    '' ''        Dim pnltax As UpdatePanel = CType(ParentObj.Parent.FindControl("pnltax"), UpdatePanel)
    '' ''        Dim hidpo As HiddenField = CType(ParentObj.Parent.FindControl("hidpo"), HiddenField)

    '' ''        Dim dblAssValue As Double = "0.00"

    '' ''        Dim strCurrentMode As String = "ICURRENT_AMD='X'"

    '' ''        Dim i As Int16
    '' ''        If (dtPurBill.Rows.Count >= 1) Then
    '' ''            Dim drDel() As DataRow
    '' ''            drDel = dtPurBill.Select(strCurrentMode)
    '' ''            If (drDel.Length >= 1) Then
    '' ''                For i = 0 To drDel.Length - 1
    '' ''                    Dim delIndex As Int16 = dtPurBill.Rows.IndexOf(drDel(i))
    '' ''                    dtPurBill.Rows(delIndex).Delete()
    '' ''                Next
    '' ''            End If
    '' ''        End If
    '' ''        dtPurBill.AcceptChanges()

    '' ''        Dim dt As New DataTable
    '' ''        Dim dtSess As New DataTable
    '' ''        Dim dr As DataRow
    '' ''        Dim intcnt As Int16 = 0
    '' ''        Dim decAmt As Decimal
    '' ''        Dim Col As New Collection

    '' ''        dt.Columns.Add("%", GetType(Decimal))
    '' ''        dt.Columns.Add("Ass.Value", GetType(Decimal))
    '' ''        dt.Columns.Add("Amount", GetType(Decimal))
    '' ''        dt.Columns.Add("TaxID", GetType(Integer))
    '' ''        dt.Columns.Add("PurchaseOrderTaxID", GetType(Integer))
    '' ''        dt.Columns.Add("ICURRENT_AMD", GetType(Char))


    '' ''        If hidpo.Value <> "0" Then

    '' ''            If chkvat.Checked = True Then

    '' ''                Dim Dv() As Data.DataRow
    '' ''                Dv = dtPurBill.Select("ICURRENT_AMD<>'D' ")
    '' ''                'and ICURRENT_AMD<>'X'
    '' ''                'Dv.RowFilter = "ICURRENT_AMD<>'D'"
    '' ''                'Dv.RowFilter = "ICURRENT_AMD<>'X'"
    '' ''                For intcnt = 0 To Dv.Length - 1
    '' ''                    If Col.Contains(CStr(Dv(intcnt)("TaxID"))) = False Then
    '' ''                        Col.Add(Dv(intcnt)("Amount") & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
    '' ''                    Else
    '' ''                        Dim strItem As String = Col.Item(CStr(Dv(intcnt)("TaxID")))
    '' ''                        Dim strSplit As String() = strItem.Split("~")
    '' ''                        decAmt = Dv(intcnt)("Amount") + CDec(strSplit(0).ToString)
    '' ''                        Col.Remove(CStr(Dv(intcnt)("TaxID")))
    '' ''                        Col.Add(decAmt & "~" & Dv(intcnt)("TaxPre") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
    '' ''                    End If
    '' ''                Next

    '' ''                Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("purOrdtax"), DataTable)
    '' ''                Dim intj As Integer

    '' ''                If chkExcTax.Checked = True Then

    '' ''                    For intj = 0 To dtPurBillTax.Rows.Count - 1
    '' ''                        If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
    '' ''                            dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
    '' ''                            dtPurBillTax.AcceptChanges()
    '' ''                        Else
    '' ''                            Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
    '' ''                            Dim strSplit As String() = strItem.Split("~")
    '' ''                            dblAssValue = Format(Math.Round((CDec(strSplit(0).ToString)), 2), "F")

    '' ''                            dtPurBillTax.Rows(intj)("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
    '' ''                            dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString)) / 100), 2), "F")
    '' ''                            dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
    '' ''                            dtPurBillTax.AcceptChanges()
    '' ''                        End If

    '' ''                    Next

    '' ''                    For intcnt = 1 To Col.Count

    '' ''                        Dim strItem As String = Col.Item(intcnt).ToString
    '' ''                        Dim strSplit As String() = strItem.Split("~")
    '' ''                        Dim DvTaxAdd() As Data.DataRow

    '' ''                        DvTaxAdd = dtPurBillTax.Select("TaxID=" & CInt(strSplit(2).ToString))

    '' ''                        If DvTaxAdd.Length = 0 Then
    '' ''                            dr = dtPurBillTax.NewRow
    '' ''                            dr("%") = CDec(strSplit(1).ToString)

    '' ''                            'dr("Ass.Value") = Format(CDec(strSplit(0).ToString) - ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
    '' ''                            'dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")
    '' ''                            'dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
    '' ''                            ''dr("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
    '' ''                            'dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString), 2), "F")

    '' ''                            dblAssValue = Format(Math.Round((CDec(strSplit(0).ToString)), 2), "F")
    '' ''                            dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
    '' ''                            dr("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString)) / 100), 2), "F")
    '' ''                            dr("TaxID") = CInt(strSplit(2).ToString)
    '' ''                            dr("PurchaseOrderTaxID") = 0
    '' ''                            dr("ICURRENT_AMD") = "I"
    '' ''                            dtPurBillTax.Rows.Add(dr)
    '' ''                            dtPurBillTax.AcceptChanges()
    '' ''                        End If

    '' ''                    Next

    '' ''                    dt = dtPurBillTax
    '' ''                    'HttpContext.Current.Session("purOrdtax") = dtPurBillTax

    '' ''                Else
    '' ''                    For intj = 0 To dtPurBillTax.Rows.Count - 1
    '' ''                        If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
    '' ''                            dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
    '' ''                            dtPurBillTax.AcceptChanges()
    '' ''                        Else
    '' ''                            Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
    '' ''                            Dim strSplit As String() = strItem.Split("~")
    '' ''                            dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")

    '' ''                            dtPurBillTax.Rows(intj)("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F") 'Format(CDec(strSplit(0).ToString), "F")
    '' ''                            dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((dblAssValue / 100) * CDec(strSplit(1).ToString)), 2), "F")
    '' ''                            dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
    '' ''                            dtPurBillTax.AcceptChanges()
    '' ''                        End If

    '' ''                    Next

    '' ''                    For intcnt = 1 To Col.Count

    '' ''                        Dim strItem As String = Col.Item(intcnt).ToString
    '' ''                        Dim strSplit As String() = strItem.Split("~")
    '' ''                        Dim DvTaxAdd() As Data.DataRow

    '' ''                        DvTaxAdd = dtPurBillTax.Select("TaxID=" & CInt(strSplit(2).ToString))

    '' ''                        If DvTaxAdd.Length = 0 Then
    '' ''                            dr = dtPurBillTax.NewRow
    '' ''                            dr("%") = CDec(strSplit(1).ToString)
    '' ''                            'dr("Ass.Value") = Format(CDec(strSplit(0).ToString) - ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
    '' ''                            dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")
    '' ''                            dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
    '' ''                            'dr("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
    '' ''                            dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString), 2), "F")
    '' ''                            dr("TaxID") = CInt(strSplit(2).ToString)
    '' ''                            dr("PurchaseOrderTaxID") = 0
    '' ''                            dr("ICURRENT_AMD") = "I"
    '' ''                            dtPurBillTax.Rows.Add(dr)
    '' ''                            dtPurBillTax.AcceptChanges()
    '' ''                        End If

    '' ''                    Next

    '' ''                    dt = dtPurBillTax
    '' ''                    'HttpContext.Current.Session("purOrdtax") = dtPurBillTax
    '' ''                End If
    '' ''                HttpContext.Current.Session("purOrdtax") = dtPurBillTax
    '' ''            Else

    '' ''                If cbovat.SelectedValue <> "-1" Then


    '' ''                    Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("purOrdtax"), DataTable)
    '' ''                    Dim intj As Integer

    '' ''                    For intj = 0 To dtPurBillTax.Rows.Count - 1
    '' ''                        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
    '' ''                        dtPurBillTax.AcceptChanges()
    '' ''                    Next

    '' ''                    Dim Dv() As Data.DataRow
    '' ''                    Dv = dtPurBill.Select("ICURRENT_AMD<>'D'AND ICURRENT_AMD<>'X'")

    '' ''                    For intcnt = 0 To Dv.Length - 1
    '' ''                        decAmt = decAmt + Dv(intcnt)("Amount")
    '' ''                    Next


    '' ''                    dr = dtPurBillTax.NewRow
    '' ''                    Dim ds As New DataSet
    '' ''                    Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
    '' ''                    ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

    '' ''                    If chkExcTax.Checked = True Then
    '' ''                        dr("%") = ds.Tables("Tax").Rows(0)("Tax")
    '' ''                        dblAssValue = Format(Math.Round(decAmt, 2), "F")
    '' ''                    Else
    '' ''                        dr("%") = ds.Tables("Tax").Rows(0)("Tax")
    '' ''                        dblAssValue = Format(Math.Round(decAmt / (1 + (dr("%") / 100)), 2), "F")
    '' ''                    End If
    '' ''                    dr("Ass.Value") = dblAssValue
    '' ''                    dr("Amount") = Format(Math.Round(((dblAssValue / 100) * dr("%")), 2), "F")
    '' ''                    dr("TaxID") = cbovat.SelectedValue
    '' ''                    dr("PurchaseOrderTaxID") = 0
    '' ''                    dr("ICURRENT_AMD") = "I"
    '' ''                    dtPurBillTax.Rows.Add(dr)
    '' ''                    dtPurBillTax.AcceptChanges()
    '' ''                    HttpContext.Current.Session("purOrdtax") = dtPurBillTax
    '' ''                    dt = dtPurBillTax

    '' ''                End If
    '' ''            End If

    '' ''        Else

    '' ''            If chkvat.Checked = True Then

    '' ''                For intcnt = 0 To dtPurBill.Rows.Count - 1
    '' ''                    If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
    '' ''                        If Col.Contains(CStr(dtPurBill.Rows(intcnt)("TaxID"))) = False Then
    '' ''                            Col.Add(dtPurBill.Rows(intcnt)("Amount") & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID") & "~" & dtPurBill.Rows(intcnt)("Rate") & "~" & dtPurBill.Rows(intcnt)("Qty"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
    '' ''                        Else
    '' ''                            Dim strItem As String = Col.Item(CStr(dtPurBill.Rows(intcnt)("TaxID")))
    '' ''                            Dim strSplit As String() = strItem.Split("~")
    '' ''                            decAmt = dtPurBill.Rows(intcnt)("Amount") + CDec(strSplit(0).ToString)
    '' ''                            Col.Remove(CStr(dtPurBill.Rows(intcnt)("TaxID")))
    '' ''                            Col.Add(decAmt & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID") & "~" & dtPurBill.Rows(intcnt)("Rate") & "~" & dtPurBill.Rows(intcnt)("Qty"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
    '' ''                        End If
    '' ''                    End If
    '' ''                Next
    '' ''                dt.Rows.Clear()

    '' ''                If chkExcTax.Checked = True Then
    '' ''                    For intcnt = 1 To Col.Count
    '' ''                        'dr = dt.NewRow
    '' ''                        'Dim strItem As String = Col.Item(intcnt).ToString
    '' ''                        'Dim strSplit As String() = strItem.Split("~")
    '' ''                        'dr("%") = CDec(strSplit(1).ToString)
    '' ''                        'dr("Ass.Value") = Format(CDec(strSplit(0).ToString), "F")
    '' ''                        'dr("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
    '' ''                        'dr("TaxID") = CInt(strSplit(2).ToString)
    '' ''                        dr = dt.NewRow
    '' ''                        Dim strItem As String = Col.Item(intcnt).ToString
    '' ''                        Dim strSplit As String() = strItem.Split("~")
    '' ''                        dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
    '' ''                        dblAssValue = Format(Math.Round((CDec(strSplit(0).ToString)), 2), "F")
    '' ''                        dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
    '' ''                        dr("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString)) / 100), 2), "F")
    '' ''                        dr("TaxID") = CInt(strSplit(2).ToString)
    '' ''                        dr("PurchaseOrderTaxID") = 0
    '' ''                        dr("ICURRENT_AMD") = "I"
    '' ''                        dt.Rows.Add(dr)
    '' ''                        dt.AcceptChanges()
    '' ''                    Next
    '' ''                Else
    '' ''                    For intcnt = 1 To Col.Count
    '' ''                        'dr = dt.NewRow
    '' ''                        'Dim strItem As String = Col.Item(intcnt).ToString
    '' ''                        'Dim strSplit As String() = strItem.Split("~")
    '' ''                        'dr("%") = CDec(strSplit(1).ToString)
    '' ''                        'dr("Ass.Value") = Format(CDec(strSplit(0).ToString), "F")
    '' ''                        'dr("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
    '' ''                        'dr("TaxID") = CInt(strSplit(2).ToString)
    '' ''                        dr = dt.NewRow
    '' ''                        Dim strItem As String = Col.Item(intcnt).ToString
    '' ''                        Dim strSplit As String() = strItem.Split("~")
    '' ''                        dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
    '' ''                        dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")
    '' ''                        dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
    '' ''                        dr("Amount") = Format(Math.Round(((dblAssValue / 100) * CDec(strSplit(1).ToString)), 2), "F")
    '' ''                        dr("TaxID") = CInt(strSplit(2).ToString)
    '' ''                        dr("PurchaseOrderTaxID") = 0
    '' ''                        dr("ICURRENT_AMD") = "I"
    '' ''                        dt.Rows.Add(dr)
    '' ''                        dt.AcceptChanges()
    '' ''                    Next
    '' ''                End If
    '' ''                HttpContext.Current.Session("purOrdtax") = dt
    '' ''            Else

    '' ''                If cbovat.SelectedValue <> "-1" Then

    '' ''                    For intcnt = 0 To dtPurBill.Rows.Count - 1
    '' ''                        If (Not IsDBNull(dtPurBill.Rows(intcnt)("Amount"))) Then
    '' ''                            decAmt = decAmt + dtPurBill.Rows(intcnt)("Amount")
    '' ''                        End If
    '' ''                    Next

    '' ''                    dt.Rows.Clear()
    '' ''                    dr = dt.NewRow
    '' ''                    Dim ds As New DataSet
    '' ''                    Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
    '' ''                    ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")
    '' ''                    dr("%") = ds.Tables("Tax").Rows(0)("Tax")
    '' ''                    If chkExcTax.Checked = True Then
    '' ''                        dblAssValue = Format(Math.Round(decAmt, 2), "F")
    '' ''                    Else
    '' ''                        dblAssValue = Format(Math.Round(decAmt / (1 + (dr("%") / 100)), 2), "F")
    '' ''                    End If

    '' ''                    dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
    '' ''                    dr("Amount") = Format(Math.Round(((dblAssValue / 100) * dr("%")), 2), "F")
    '' ''                    dr("TaxID") = cbovat.SelectedValue
    '' ''                    dr("PurchaseOrderTaxID") = 0
    '' ''                    dr("ICURRENT_AMD") = "I"
    '' ''                    dt.Rows.Add(dr)
    '' ''                    dt.AcceptChanges()
    '' ''                    HttpContext.Current.Session("purOrdtax") = dt

    '' ''                End If
    '' ''            End If
    '' ''        End If


    '' ''        Dim DVFin As New DataView
    '' ''        DVFin = dt.DefaultView
    '' ''        DVFin.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U'"
    '' ''        gvtax.DataSource = DVFin
    '' ''        gvtax.DataBind()
    '' ''        pnltax.Update()
    '' ''        CalculateTotals()

    '' ''    Catch ex As Exception
    '' ''        lblerrmsg.Text = ex.Message
    '' ''    End Try
    '' ''End Sub

    Public Sub CalculateTotals()
        Try
            Dim dbltotothamt As Double, totalamt As Double, totaltaxamt As Double, j As Integer
            Dim Dvaq() As DataRow
            Dim DvItemGrid() As DataRow
            Dim DvaqOther() As DataRow

            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            'If Not HttpContext.Current.Session("SessPO") Is Nothing Then
            '    Dim dt As DataTable
            '    dt = CType(HttpContext.Current.Session("SessPO"), DataTable)
            '    If Not dt Is Nothing Then
            '        If dt.Rows.Count > 0 Then
            '            DvItemGrid = dbac.fn_UpdateDetail_Dt_DX(dt) 'dt.DefaultView
            '            'Dvaq.RowFilter = "ICURRENT_AMD<>'D'" ' AND ICURRENT_AMD<>'X'"
            '            For j = 0 To DvItemGrid.Length - 1
            '                If Not IsDBNull(DvItemGrid(j)("Amount")) Then
            '                    totalamt += DvItemGrid(j)("Amount")
            '                End If
            '            Next
            '        End If
            '    End If
            'End If

            Dim dttax As DataTable = CType(HttpContext.Current.Session("purOrdtax" & "_" & GID), System.Data.DataTable)

            If Not HttpContext.Current.Session("purOrdtax" & "_" & GID) Is Nothing Then
                Dvaq = dbac.fn_UpdateDetail_Dt_DX(dttax)
                'Dvaq.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U' OR ICURRENT_AMD='N'"
                For j = 0 To Dvaq.Length - 1
                    totaltaxamt += Dvaq(j)("Amount") '(Dvaq(j)("Ass.Value") / 100) * Dvaq(j)("%")
                    totalamt += Dvaq(j)("Ass.Value")
                Next
            End If


            Dim dtother As System.Data.DataTable

            dtother = CType(HttpContext.Current.Session("PurOrd_OthCharge" & "_" & GID), System.Data.DataTable)

            Dim intj As Integer
            If (Not HttpContext.Current.Session("PurOrd_OthCharge" & "_" & GID) Is Nothing) Then
                DvaqOther = dbac.fn_UpdateDetail_Dt_DX(dtother)
                For intj = 0 To DvaqOther.Length - 1
                    If Not IsDBNull(DvaqOther(intj)("OtherAmount")) Then
                        dbltotothamt += CDbl(DvaqOther(intj)("OtherAmount"))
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
            drtot("Description") = "Total Tax Amount"
            drtot("Amount") = Format(totaltaxamt, "F")
            dttot.Rows.Add(drtot)
            drtot = dttot.NewRow
            drtot("Description") = "Total Other Amount"
            drtot("Amount") = Format(dbltotothamt, "F")
            dttot.Rows.Add(drtot)
            drtot = dttot.NewRow
            drtot("Description") = "Grand Total Amount"
            drtot("Amount") = Format(dbltotothamt + totaltaxamt + totalamt, "F")
            dttot.Rows.Add(drtot)
            dttot.AcceptChanges()

            gvtotal.DataSource = dttot
            gvtotal.DataBind()

            pnlGridTotal.Update()

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub


    Sub LoadTaxGrid()
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim dtPurOrd As DataTable = CType(HttpContext.Current.Session("SessPO" & "_" & GID), DataTable)
            Dim chkExcTax As CheckBox = CType(ParentObj.Parent.FindControl("chkExcTax"), CheckBox)
            Dim chkvat As CheckBox = CType(ParentObj.Parent.FindControl("chkvat"), CheckBox)
            Dim chkGST As CheckBox = CType(ParentObj.Parent.FindControl("chkGST"), CheckBox)
            Dim cbovat As DropDownList = CType(ParentObj.Parent.FindControl("cboTax"), DropDownList)
            Dim gvtax As GridView = CType(ParentObj.Parent.FindControl("gvtax"), GridView)
            Dim pnltax As UpdatePanel = CType(ParentObj.Parent.FindControl("pnltax"), UpdatePanel)
            Dim hidpo As HiddenField = CType(ParentObj.Parent.FindControl("hidpo"), HiddenField)

            Dim dblAssValue As Double = "0.00"

            Dim strCurrentMode As String = "ICURRENT_AMD='X'"

            Dim i As Int16
            If (dtPurOrd.Rows.Count >= 1) Then
                Dim drDel() As DataRow
                drDel = dtPurOrd.Select(strCurrentMode)
                If (drDel.Length >= 1) Then
                    For i = 0 To drDel.Length - 1
                        Dim delIndex As Int16 = dtPurOrd.Rows.IndexOf(drDel(i))
                        dtPurOrd.Rows(delIndex).Delete()
                    Next
                End If
            End If
            dtPurOrd.AcceptChanges()

            Dim dt As New DataTable
            Dim dtSess As New DataTable
            Dim dr As DataRow
            Dim intcnt As Int16 = 0
            Dim decAmt As Decimal
            Dim Col As New Collection

            dt.Columns.Add("%", GetType(Decimal))
            dt.Columns.Add("Ass.Value", GetType(Decimal))
            dt.Columns.Add("Amount", GetType(Decimal))
            dt.Columns.Add("TaxID", GetType(Integer))
            dt.Columns.Add("PurchaseOrderTaxID", GetType(Integer))
            dt.Columns.Add("ICURRENT_AMD", GetType(Char))

            If hidpo.Value <> "0" Then

                If chkvat.Checked = True Or chkGST.Checked = True Then

                    Dim Dv() As Data.DataRow
                    Dv = dtPurOrd.Select("ICURRENT_AMD<>'D' ")
                    'and ICURRENT_AMD<>'X'
                    'Dv.RowFilter = "ICURRENT_AMD<>'D'"
                    'Dv.RowFilter = "ICURRENT_AMD<>'X'"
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

                    Dim dtPurOrdTax As DataTable = CType(HttpContext.Current.Session("purOrdtax" & "_" & GID), DataTable)
                    Dim intj As Integer

                    If chkExcTax.Checked = True Then

                        For intj = 0 To dtPurOrdTax.Rows.Count - 1
                            If Col.Contains(CStr(dtPurOrdTax.Rows(intj)("TaxID"))) = False Then
                                dtPurOrdTax.Rows(intj)("ICURRENT_AMD") = "D"
                                dtPurOrdTax.AcceptChanges()
                            Else
                                Dim strItem As String = Col.Item(CStr(dtPurOrdTax.Rows(intj)("TaxID"))).ToString
                                Dim strSplit As String() = strItem.Split("~")
                                dblAssValue = Format(Math.Round((CDec(strSplit(0).ToString)), 2), "F")

                                dtPurOrdTax.Rows(intj)("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                dtPurOrdTax.Rows(intj)("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString)) / 100), 2), "F")
                                dtPurOrdTax.Rows(intj)("ICURRENT_AMD") = "U"
                                dtPurOrdTax.AcceptChanges()
                            End If

                        Next

                        For intcnt = 1 To Col.Count

                            Dim strItem As String = Col.Item(intcnt).ToString
                            Dim strSplit As String() = strItem.Split("~")
                            Dim DvTaxAdd() As Data.DataRow

                            DvTaxAdd = dtPurOrdTax.Select("TaxID=" & CInt(strSplit(2).ToString))

                            If DvTaxAdd.Length = 0 Then
                                dr = dtPurOrdTax.NewRow
                                dr("%") = CDec(strSplit(1).ToString)

                                'dr("Ass.Value") = Format(CDec(strSplit(0).ToString) - ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                                'dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")
                                'dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                ''dr("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                                'dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString), 2), "F")

                                dblAssValue = Format(Math.Round((CDec(strSplit(0).ToString)), 2), "F")
                                dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                dr("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString)) / 100), 2), "F")
                                dr("TaxID") = CInt(strSplit(2).ToString)
                                dr("PurchaseOrderTaxID") = 0
                                dr("ICURRENT_AMD") = "I"
                                dtPurOrdTax.Rows.Add(dr)
                                dtPurOrdTax.AcceptChanges()
                            End If

                        Next

                        dt = dtPurOrdTax
                        'HttpContext.Current.Session("purOrdtax") = dtPurOrdTax

                    Else
                        For intj = 0 To dtPurOrdTax.Rows.Count - 1
                            If Col.Contains(CStr(dtPurOrdTax.Rows(intj)("TaxID"))) = False Then
                                dtPurOrdTax.Rows(intj)("ICURRENT_AMD") = "D"
                                dtPurOrdTax.AcceptChanges()
                            Else
                                Dim strItem As String = Col.Item(CStr(dtPurOrdTax.Rows(intj)("TaxID"))).ToString
                                Dim strSplit As String() = strItem.Split("~")
                                dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")

                                dtPurOrdTax.Rows(intj)("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F") 'Format(CDec(strSplit(0).ToString), "F")
                                dtPurOrdTax.Rows(intj)("Amount") = Format(Math.Round(((dblAssValue / 100) * CDec(strSplit(1).ToString)), 2), "F")
                                dtPurOrdTax.Rows(intj)("ICURRENT_AMD") = "U"
                                dtPurOrdTax.AcceptChanges()
                            End If

                        Next

                        For intcnt = 1 To Col.Count

                            Dim strItem As String = Col.Item(intcnt).ToString
                            Dim strSplit As String() = strItem.Split("~")
                            Dim DvTaxAdd() As Data.DataRow

                            DvTaxAdd = dtPurOrdTax.Select("TaxID=" & CInt(strSplit(2).ToString))

                            If DvTaxAdd.Length = 0 Then
                                dr = dtPurOrdTax.NewRow
                                dr("%") = CDec(strSplit(1).ToString)
                                dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")
                                dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString), 2), "F")
                                dr("TaxID") = CInt(strSplit(2).ToString)
                                dr("PurchaseOrderTaxID") = 0
                                dr("ICURRENT_AMD") = "I"
                                dtPurOrdTax.Rows.Add(dr)
                                dtPurOrdTax.AcceptChanges()
                            End If

                        Next
                        dt = dtPurOrdTax
                    End If
                    HttpContext.Current.Session("purOrdtax" & "_" & GID) = dtPurOrdTax
                Else

                    If cbovat.SelectedValue <> "-1" Then


                        Dim dtPurOrdTax As DataTable = CType(HttpContext.Current.Session("purOrdtax" & "_" & GID), DataTable)
                        Dim intj As Integer

                        For intj = 0 To dtPurOrdTax.Rows.Count - 1
                            dtPurOrdTax.Rows(intj)("ICURRENT_AMD") = "D"
                            dtPurOrdTax.AcceptChanges()
                        Next

                        Dim Dv() As Data.DataRow
                        Dv = dtPurOrd.Select("ICURRENT_AMD<>'D'AND ICURRENT_AMD<>'X'")

                        For intcnt = 0 To Dv.Length - 1
                            decAmt = decAmt + Dv(intcnt)("Amount")
                        Next


                        dr = dtPurOrdTax.NewRow
                        Dim ds As New DataSet
                        Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
                        ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

                        If chkExcTax.Checked = True Then
                            dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                            dblAssValue = Format(Math.Round(decAmt, 2), "F")
                        Else
                            dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                            dblAssValue = Format(Math.Round(decAmt / (1 + (dr("%") / 100)), 2), "F")
                        End If
                        dr("Ass.Value") = dblAssValue
                        dr("Amount") = Format(Math.Round(((dblAssValue / 100) * dr("%")), 2), "F")
                        dr("TaxID") = cbovat.SelectedValue
                        dr("PurchaseOrderTaxID") = 0
                        dr("ICURRENT_AMD") = "I"
                        dtPurOrdTax.Rows.Add(dr)
                        dtPurOrdTax.AcceptChanges()
                        HttpContext.Current.Session("purOrdtax" & "_" & GID) = dtPurOrdTax
                        dt = dtPurOrdTax

                    End If
                End If

            Else

                If chkvat.Checked = True Or chkGST.Checked = True Then

                    For intcnt = 0 To dtPurOrd.Rows.Count - 1
                        If Not IsDBNull(dtPurOrd.Rows(intcnt)("TaxID")) Then
                            If Col.Contains(CStr(dtPurOrd.Rows(intcnt)("TaxID"))) = False Then
                                Col.Add(dtPurOrd.Rows(intcnt)("Amount") & "~" & dtPurOrd.Rows(intcnt)("TaxPercent") & "~" & dtPurOrd.Rows(intcnt)("TaxID") & "~" & dtPurOrd.Rows(intcnt)("Rate") & "~" & dtPurOrd.Rows(intcnt)("Qty"), CStr(dtPurOrd.Rows(intcnt)("TaxID")))
                            Else
                                Dim strItem As String = Col.Item(CStr(dtPurOrd.Rows(intcnt)("TaxID")))
                                Dim strSplit As String() = strItem.Split("~")
                                decAmt = dtPurOrd.Rows(intcnt)("Amount") + CDec(strSplit(0).ToString)
                                Col.Remove(CStr(dtPurOrd.Rows(intcnt)("TaxID")))
                                Col.Add(decAmt & "~" & dtPurOrd.Rows(intcnt)("TaxPercent") & "~" & dtPurOrd.Rows(intcnt)("TaxID") & "~" & dtPurOrd.Rows(intcnt)("Rate") & "~" & dtPurOrd.Rows(intcnt)("Qty"), CStr(dtPurOrd.Rows(intcnt)("TaxID")))
                            End If
                        End If
                    Next
                    dt.Rows.Clear()

                    If chkExcTax.Checked = True Then
                        For intcnt = 1 To Col.Count
                            dr = dt.NewRow
                            Dim strItem As String = Col.Item(intcnt).ToString
                            Dim strSplit As String() = strItem.Split("~")
                            dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
                            dblAssValue = Format(Math.Round((CDec(strSplit(0).ToString)), 2), "F")
                            dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                            dr("Amount") = Format(Math.Round(((dblAssValue * CDec(strSplit(1).ToString)) / 100), 2), "F")
                            dr("TaxID") = CInt(strSplit(2).ToString)
                            dr("PurchaseOrderTaxID") = 0
                            dr("ICURRENT_AMD") = "I"
                            dt.Rows.Add(dr)
                            dt.AcceptChanges()
                        Next
                    Else
                        For intcnt = 1 To Col.Count
                            dr = dt.NewRow
                            Dim strItem As String = Col.Item(intcnt).ToString
                            Dim strSplit As String() = strItem.Split("~")
                            dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
                            dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")
                            dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                            dr("Amount") = Format(Math.Round(((dblAssValue / 100) * CDec(strSplit(1).ToString)), 2), "F")
                            dr("TaxID") = CInt(strSplit(2).ToString)
                            dr("PurchaseOrderTaxID") = 0
                            dr("ICURRENT_AMD") = "I"
                            dt.Rows.Add(dr)
                            dt.AcceptChanges()
                        Next
                    End If
                    HttpContext.Current.Session("purOrdtax" & "_" & GID) = dt
                Else

                    If cbovat.SelectedValue <> "-1" Then

                        For intcnt = 0 To dtPurOrd.Rows.Count - 1
                            If (Not IsDBNull(dtPurOrd.Rows(intcnt)("Amount"))) Then
                                decAmt = decAmt + dtPurOrd.Rows(intcnt)("Amount")
                            End If
                        Next

                        dt.Rows.Clear()
                        dr = dt.NewRow
                        Dim ds As New DataSet
                        Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
                        ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")
                        dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                        If chkExcTax.Checked = True Then
                            dblAssValue = Format(Math.Round(decAmt, 2), "F")
                        Else
                            dblAssValue = Format(Math.Round(decAmt / (1 + (dr("%") / 100)), 2), "F")
                        End If

                        dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                        dr("Amount") = Format(Math.Round(((dblAssValue / 100) * dr("%")), 2), "F")
                        dr("TaxID") = cbovat.SelectedValue
                        dr("PurchaseOrderTaxID") = 0
                        dr("ICURRENT_AMD") = "I"
                        dt.Rows.Add(dr)
                        dt.AcceptChanges()
                        HttpContext.Current.Session("purOrdtax" & "_" & GID) = dt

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
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
End Class
