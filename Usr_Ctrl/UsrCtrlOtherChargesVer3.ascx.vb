Imports System.Data
Partial Class Usr_Ctrl_UsrCtrlOtherChargesVer3
    Inherits System.Web.UI.UserControl

    Dim DBAC As New DBAccess.DBAccess
    Dim strCurrentMode As String = "ICURRENT_AMD='X'"
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        GRID1_Load(sender, e)
    End Sub
    Public Sub sb_ctrlEnable()
        Try
            Dim gvbtnAdd As Button = CType(SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
            Dim gvbtnUpdate As Button = CType(SECONDLEVEL.FindControl("GridView_btnUpdate"), Button)
            gvbtnAdd.Visible = True
            gvbtnUpdate.Visible = False
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
        'Try
        '    Dim gvbtnAdd As Button = CType(SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
        '    Dim gvbtnUpdate As Button = CType(SECONDLEVEL.FindControl("GridView_btnUpdate"), Button)
        '    Dim gvbtnClear As Button = CType(SECONDLEVEL.FindControl("btnClear"), Button)
        '    gvbtnAdd.Visible = True
        '    gvbtnUpdate.Visible = False
        '    gvbtnClear.Visible = True
        '    Dim GVIdeaGrid As GridView
        '    GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        '    Dim intIndex As Int16
        '    For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
        '        GVIdeaGrid.Rows(intIndex).Cells(GVIdeaGrid.Columns.Count - 1).CssClass = "viscol"
        '        GVIdeaGrid.Rows(intIndex).Cells(GVIdeaGrid.Columns.Count - 2).CssClass = "viscol"
        '    Next
        '    GVIdeaGrid.HeaderRow.Cells(GVIdeaGrid.Columns.Count - 1).CssClass = "viscol"
        '    GVIdeaGrid.FooterRow.Cells(GVIdeaGrid.Columns.Count - 1).CssClass = "viscol"
        '    GVIdeaGrid.HeaderRow.Cells(GVIdeaGrid.Columns.Count - 2).CssClass = "viscol"
        '    GVIdeaGrid.FooterRow.Cells(GVIdeaGrid.Columns.Count - 2).CssClass = "viscol"
        '    gvbtnAdd.CssClass = "btn"
        '    gvbtnUpdate.CssClass = "btn"
        '    gvbtnClear.CssClass = "btn"
        'Catch ex As Exception
        '    Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
        '    lbex.Text = ex.Message
        'End Try

    End Sub
    Enum OtherChargesGridType
        PROFORMAINVOICE = 2
        SALERETURNOTHER = 9
        QUOTATION = 8
        RECEIPTOTHERCHARGES = 4
        PURRTNOTHERCHARGES = 5
        PURCHASEBILL = 3
    End Enum

    Protected Sub GRID1_Load(ByVal sender As Object, ByVal e As System.EventArgs)
        Try

            Dim intOtherChargeIndex As Int16
            intOtherChargeIndex = Session("OtherChargesIndex")


            Select Case intOtherChargeIndex
                Case OtherChargesGridType.QUOTATION
                    Session("tagNm") = "QuotOtherCharges"
                    Page.RegisterStartupScript("OtherChargesQty", "  <script language='JavaScript' src='../js/OtherChargesGridVer1.js' type='text/javascript' ></script>")
                Case OtherChargesGridType.PROFORMAINVOICE
                    Session("tagNm") = "ProformaOtherCharges"
                    Page.RegisterStartupScript("ProformaOtherCharges", "  <script language='JavaScript' src='../js/OtherChargesGridVer1.js' type='text/javascript' ></script>")
                Case OtherChargesGridType.RECEIPTOTHERCHARGES
                    Session("tagNm") = "GD_ReceiptOtherCharges"
                    Page.RegisterStartupScript("ReceiptOtherCharges", "  <script language='JavaScript' src='../js/OtherChargesGridVer1.js' type='text/javascript' ></script>")
                Case OtherChargesGridType.PURRTNOTHERCHARGES
                    Session("tagNm") = "GD_PurchaseReturnOtherCharges"
                    Page.RegisterStartupScript("PurchaseReturnOtherCharges", "  <script language='JavaScript' src='../js/OtherChargesGridVer1.js' type='text/javascript' ></script>")
                Case OtherChargesGridType.PURCHASEBILL
                    Session("tagNm") = "GD_PurBillOtherCharges"
                    Page.RegisterStartupScript("GD_PurBillOtherCharges", "  <script language='JavaScript' src='../js/SalRetOtherCharges.js' type='text/javascript' ></script>")

                Case OtherChargesGridType.SALERETURNOTHER
                    Session("tagNm") = "GD_SalRetOtherCharges"
                    Page.RegisterStartupScript("SalRetOtherCharge", "  <script language='JavaScript' src='../js/SalRetOtherCharges.js' type='text/javascript' ></script>")

                    'Case OtherChargesGridType.QUOTATION
                    '    Session("tagNm") = "QuotOtherCharges"
                    '    Page.RegisterStartupScript("OtherChargesQty", "  <script language='JavaScript' src='../js/OtherChargesGridVer1.js' type='text/javascript' ></script>")

            End Select

            SECONDLEVEL.bolAfterGridLoadCancel = True

            AddHandler SECONDLEVEL.AfterGridStaticRowLoad, AddressOf Me.AfterGridLoad

            AddHandler SECONDLEVEL.AfterRowAdd, AddressOf Me.AfterRowAdd
            AddHandler SECONDLEVEL.BeforeRowAdd, AddressOf Me.BeforeRowAdd

            AddHandler SECONDLEVEL.AfterRowUpdate, AddressOf Me.AfterRowUpdate

            AddHandler SECONDLEVEL.BeforeRowUpdate, AddressOf Me.BeforeRowUpdate


            AddHandler SECONDLEVEL.BeforeRowEdit, AddressOf Me.BeforeRowEdit
            AddHandler SECONDLEVEL.AfterRowEdit, AddressOf Me.AfterRowEdit

            AddHandler SECONDLEVEL.BeforeRowDelete, AddressOf Me.BeforeRowDelete
            AddHandler SECONDLEVEL.BeforeColumnUpdate, AddressOf Me.BeforeColumnUpdate
            AddHandler SECONDLEVEL.AfterColumnUpdate, AddressOf Me.AfterColumnUpdate
            AddHandler SECONDLEVEL.ControlClear, AddressOf Me.ControlClear
            AddHandler SECONDLEVEL.BeforeColumnEdit, AddressOf Me.BeforeColumnEdit
            AddHandler SECONDLEVEL.AfterRowDelete, AddressOf Me.AfterRowDelete
        Catch ex As Exception

            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub

    Sub sb_LoadItems(ByVal sender As Object, ByVal e As EventArgs) Handles HiddenSecondLevel.ValueChanged
        Try

        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub

    Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean)
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            SECONDLEVEL.bolAfterGridLoadCancel = True
            Dim GVbtnAdd As Button = CType(Me.SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
            'GVbtnAdd.Attributes.Add("onclick", "return fnGridValidate();")
            GVbtnAdd.Attributes.Add("onclick", "return fnGridValidateOtherCharges();")
            Dim lbl As Label = Me.SECONDLEVEL.FindControl("lblerrmsg")

            Dim intOtherChargeIndex As Int16
            intOtherChargeIndex = Session("OtherChargesIndex")


            Select Case intOtherChargeIndex

                Case OtherChargesGridType.QUOTATION
                    Dim ds As DataSet
                    Dim astrData As New ArrayList
                    Dim astrSql As New ArrayList
                    Dim astrNme As New ArrayList

                    Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
                    Dim txtAmount As TextBox = CType(headerRow.FindControl("txt_Amount"), TextBox)
                    'txtAmount.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")

                    astrData.Add(DBAC.fn_concat("QuotationID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Request.QueryString("id"), 0))
                    astrSql.Add("SP_01207_S_Quotation")
                    astrNme.Add("QUOT")

                    ds = DBAC.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

                    If Not ds Is Nothing Then
                        Session("Quot_OthCharge") = ds.Tables("QUOT2")
                        If ds.Tables("QUOT2").Rows.Count > 0 Then
                            SECONDLEVEL.GridViewDataBind("Quot_OthCharge")
                        End If
                    End If
                Case OtherChargesGridType.PROFORMAINVOICE
                    Dim ds As DataSet
                    Dim astrData As New ArrayList
                    Dim astrSql As New ArrayList
                    Dim astrNme As New ArrayList

                    Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
                    Dim txtAmount As TextBox = CType(headerRow.FindControl("txt_Amount"), TextBox)
                    'txtAmount.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")

                    astrData.Add(DBAC.fn_concat("ProformaInvoiceID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Request.QueryString("id"), 0))
                    astrSql.Add("SP_00444_S_ProformaInvoices")
                    astrNme.Add("SelPI")

                    ds = DBAC.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

                    If Not ds Is Nothing Then
                        Session("Proforma_OthCharge") = ds.Tables("SelPI2")
                        If ds.Tables("SelPI2").Rows.Count > 0 Then
                            SECONDLEVEL.GridViewDataBind("Proforma_OthCharge")
                        End If
                    End If


                Case OtherChargesGridType.PURRTNOTHERCHARGES
                    Dim ds As DataSet
                    Dim astrData As New ArrayList
                    Dim astrSql As New ArrayList
                    Dim astrNme As New ArrayList

                    Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
                    Dim txtAmount As TextBox = CType(headerRow.FindControl("txt_Amount"), TextBox)
                    'txtAmount.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")

                    astrData.Add(DBAC.fn_concat("PurchaseReturnid", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Request.QueryString("id"), 0))
                    astrSql.Add("SP_00415_S_PurRetItemDet")
                    astrNme.Add("PurRet")

                    ds = DBAC.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

                    If Not ds Is Nothing Then
                        Session("PurRtn_OthCharge") = ds.Tables("PurRet3")
                        If ds.Tables("PurRet3").Rows.Count > 0 Then
                            SECONDLEVEL.GridViewDataBind("PurRtn_OthCharge")
                        End If
                    End If

                Case OtherChargesGridType.SALERETURNOTHER
                    Dim ds As DataSet
                    Dim astrData As New ArrayList
                    Dim astrSql As New ArrayList
                    Dim astrNme As New ArrayList

                    Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
                    Dim txtAmount As TextBox = CType(headerRow.FindControl("txt_Amount"), TextBox)
                    ' txtAmount.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")

                    astrData.Add(DBAC.fn_concat("SaleReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Request.QueryString("id"), 0))
                    astrSql.Add("SP_00465_S_SalRetItemDet")
                    astrNme.Add("SalRet")

                    ds = DBAC.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

                    If Not ds Is Nothing Then
                        Session("SalesReturnOthCharge") = ds.Tables("SalRet2")
                        If ds.Tables("SalRet2").Rows.Count > 0 Then
                            SECONDLEVEL.GridViewDataBind("SalesReturnOthCharge")
                        End If
                    End If
                    Dim btnGridAdd As Button = CType(SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
                    btnGridAdd.Style.Add("display", "none")

            End Select

            If Page.IsPostBack Then Exit Sub
            loadDropdown()

        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try

    End Sub


    Sub AfterRowAdd(ByVal intRowIndex As Int16)
        Try
            Dim intOtherChargeIndex As Int16
            intOtherChargeIndex = Session("OtherChargesIndex")


            Select Case intOtherChargeIndex
                Case OtherChargesGridType.QUOTATION
                    Dim grdquot As New Grid_Quotation
                    grdquot.GetParentObj(Me.Parent)
                    grdquot.CalculateTotals()
                    loadDropdown()
                    sb_Focusdd("dd_OtherCharges")
                Case OtherChargesGridType.PROFORMAINVOICE
                    Dim grdpro As New Grid_Proforma
                    grdpro.GetParentObj(Me.Parent)
                    grdpro.CalculateTotals()
                    loadDropdown()
                    sb_Focusdd("dd_OtherCharges")
                Case OtherChargesGridType.PURRTNOTHERCHARGES
                    Dim grdpurrtn As New Grid_PurchaseReturn
                    grdpurrtn.GetParentObj(Me.Parent)
                    grdpurrtn.CalculateTotals()
                    loadDropdown()
                    sb_Focusdd("dd_OtherCharges")
                Case OtherChargesGridType.SALERETURNOTHER
                    Dim GridSalesReturn As New Grid_SalesReturn
                    GridSalesReturn.GetParentObj(Me.Parent)
                    GridSalesReturn.CalculateTotals()
                    loadDropdown()
                    sb_Focusdd("dd_OtherCharges")
                    Dim btnGridAdd As Button = CType(SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
                    btnGridAdd.Style.Add("display", "none")
            End Select

        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub


    Sub BeforeRowAdd(ByVal intRow As Int16, ByRef Cancel As Boolean)
        Try
            Cancel = True
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim txtDesc As HiddenField = CType(headerRow.FindControl("txt_OtherCharges"), HiddenField)
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)

            Dim intOtherChargeIndex As Int16
            intOtherChargeIndex = Session("OtherChargesIndex")
            Dim dt As New DataTable

            Select Case intOtherChargeIndex

                Case OtherChargesGridType.QUOTATION
                    dt = CType(HttpContext.Current.Session("Quot_OthCharge"), System.Data.DataTable)
                    Dim dr() As DataRow
                    'Umai 29-oct-2014 Avoid duplication
                    Dim intIndex As Integer
                    For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                        If GVIdeaGrid.Rows(intIndex).Cells(2).Text = txtDesc.Value Then
                            Cancel = False
                            lbex.Text = "Other Charges - Duplication"
                            Exit For
                        End If
                    Next

                    'dr = dt.Select("OtherCharges_Id=" & txtDesc.Value)
                    'If (dr.Length >= 1) Then
                    '    Cancel = False
                    '    lbex.Text = "Other Charges - Duplication"
                    'End If
                Case OtherChargesGridType.PROFORMAINVOICE
                    dt = CType(HttpContext.Current.Session("Proforma_OthCharge"), System.Data.DataTable)
                    Dim dr() As DataRow
                    dr = dt.Select("OtherCharges_Id=" & txtDesc.Value)
                    If (dr.Length >= 1) Then
                        Cancel = False
                        lbex.Text = "Other Charges - Duplication"
                    End If
                Case OtherChargesGridType.PURRTNOTHERCHARGES
                    dt = CType(HttpContext.Current.Session("PurRetOtherCharges"), System.Data.DataTable)
                    Dim dr() As DataRow
                    dr = dt.Select("OtherCharges_Id=" & txtDesc.Value)
                    If (dr.Length >= 1) Then
                        Cancel = False
                        lbex.Text = "Other Charges - Duplication"
                    End If
                Case OtherChargesGridType.SALERETURNOTHER
                    dt = CType(HttpContext.Current.Session("SalesReturnOthCharge"), System.Data.DataTable)
                    Dim dr() As DataRow
                    dr = dt.Select("OtherCharges_Id=" & txtDesc.Value)
                    If (dr.Length >= 1) Then
                        Cancel = False
                        lbex.Text = "Other Charges - Duplication"
                    End If
            End Select


        Catch ex As Exception
            Dim lbex2 As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex2.Text = ex.Message
        End Try
    End Sub
    Sub BeforeRowEdit(ByVal intRow As Int16, ByRef Cancel As Boolean)
        Try
            Cancel = True
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim intOtherChargeIndex As Int16
            intOtherChargeIndex = Session("OtherChargesIndex")

            Select Case intOtherChargeIndex
                Case OtherChargesGridType.QUOTATION
                    Dim txtAmount As TextBox = CType(headerRow.FindControl("txt_Amount"), TextBox)
                    'txtAmount.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
                    sb_FocusTxt("txt_Amount")
                    loadDropdown()
                Case OtherChargesGridType.SALERETURNOTHER
                    Dim txtAmount As TextBox = CType(headerRow.FindControl("txt_Amount"), TextBox)
                    'txtAmount.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
                    sb_FocusTxt("txt_Amount")
                    loadDropdown()

            End Select

        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub

    Sub BeforeRowUpdate(ByVal intRow As Int16, ByRef Cancel As Boolean)
        Dim intSaleIndex As Int16
        intSaleIndex = Session("OtherChargesIndex")
        Dim dt As New DataTable
        Try
            Cancel = True
          
 
        Catch ex As Exception
            Dim lbex2 As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex2.Text = ex.Message
        End Try
    End Sub
    Sub AfterRowUpdate(ByVal intRow As Int16)
        Dim intOtherChargeIndex As Int16
        intOtherChargeIndex = Session("OtherChargesIndex")
        Dim dt As New DataTable
        Try
            Select Case intOtherChargeIndex
                Case OtherChargesGridType.QUOTATION
                    Dim grdquot As New Grid_Quotation
                    grdquot.GetParentObj(Me.Parent)
                    grdquot.CalculateTotals()
                    sb_Focusdd("dd_OtherCharges")
                    loadDropdown()
                Case OtherChargesGridType.PROFORMAINVOICE
                    Dim grdprof As New Grid_Proforma
                    grdprof.GetParentObj(Me.Parent)
                    grdprof.CalculateTotals()
                    sb_Focusdd("dd_OtherCharges")
                    loadDropdown()
                Case OtherChargesGridType.PURRTNOTHERCHARGES

                    Dim grdpurrtn As New Grid_PurchaseReturn
                    grdpurrtn.GetParentObj(Me.Parent)
                    grdpurrtn.CalculateTotals()
                    sb_Focusdd("dd_OtherCharges")
                    loadDropdown()
                Case OtherChargesGridType.SALERETURNOTHER
                    Dim GridSalesReturn As New Grid_SalesReturn
                    GridSalesReturn.GetParentObj(Me.Parent)
                    GridSalesReturn.CalculateTotals()
                    sb_Focusdd("dd_OtherCharges")
                    loadDropdown()

            End Select
        Catch ex As Exception
            Dim lbex2 As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex2.Text = ex.Message
        End Try
    End Sub
    Sub AfterRowEdit(ByVal intRow As Int16)
        Dim intOtherChargeIndex As Int16
        intOtherChargeIndex = Session("OtherChargesIndex")
        Dim dt As New DataTable
        Try
            Select Case intOtherChargeIndex
                Case OtherChargesGridType.QUOTATION
                    Dim grdquot As New Grid_Quotation
                    grdquot.GetParentObj(Me.Parent)
                    grdquot.CalculateTotals()
                    sb_Focusdd("dd_OtherCharges")
                    loadDropdown()
                Case OtherChargesGridType.PROFORMAINVOICE
                    Dim grdprof As New Grid_Proforma
                    grdprof.GetParentObj(Me.Parent)
                    grdprof.CalculateTotals()
                    sb_Focusdd("dd_OtherCharges")
                    loadDropdown()

                Case OtherChargesGridType.PURRTNOTHERCHARGES
                    Dim grdpurrtn As New Grid_PurchaseReturn
                    grdpurrtn.GetParentObj(Me.Parent)
                    grdpurrtn.CalculateTotals()
                    sb_Focusdd("dd_OtherCharges")
                    loadDropdown()
                Case OtherChargesGridType.SALERETURNOTHER
                    Dim GridSalesReturn As New Grid_SalesReturn
                    GridSalesReturn.GetParentObj(Me.Parent)
                    GridSalesReturn.CalculateTotals()
                    loadDropdown()
                    sb_Focusdd("txt_Amount")
            End Select
        Catch ex As Exception
            Dim lbex2 As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex2.Text = ex.Message
        End Try

    End Sub
    Sub BeforeRowDelete(ByVal intRow As Int16, ByRef Cancel As Boolean)
        Try
            Cancel = True

        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Sub AfterRowDelete(ByVal RowIndex As Short)

        Dim intOtherChargeIndex As Int16
        intOtherChargeIndex = Session("OtherChargesIndex")

        Try
            Select Case intOtherChargeIndex
                Case OtherChargesGridType.QUOTATION
                    Dim grdQuot As New Grid_Quotation
                    grdQuot.GetParentObj(Me.Parent)
                    grdQuot.CalculateTotals()
                    sb_Focusdd("dd_OtherCharges")
                    loadDropdown()
                Case OtherChargesGridType.PROFORMAINVOICE
                    Dim grdprof As New Grid_Proforma
                    grdprof.GetParentObj(Me.Parent)
                    grdprof.CalculateTotals()
                    sb_Focusdd("dd_OtherCharges")
                    loadDropdown()


                Case OtherChargesGridType.PURRTNOTHERCHARGES
                    Dim grdpurrtn As New Grid_PurchaseReturn
                    grdpurrtn.GetParentObj(Me.Parent)
                    grdpurrtn.CalculateTotals()
                    sb_Focusdd("dd_OtherCharges")
                    loadDropdown()

                Case OtherChargesGridType.SALERETURNOTHER
                    Dim GridSalesReturn As New Grid_SalesReturn
                    GridSalesReturn.GetParentObj(Me.Parent)
                    GridSalesReturn.CalculateTotals()
                    sb_Focusdd("dd_OtherCharges")
                    loadDropdown()

            End Select
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Sub BeforeColumnEdit(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String)

    End Sub
    Sub BeforeColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String)

        Try

        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Sub AfterColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByVal Value As String)

    End Sub
    Sub ControlClear(ByRef Cancel As Boolean)
        Cancel = False
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Dim headerrow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim intOtherChargeIndex As Int16
        intOtherChargeIndex = Session("OtherChargesIndex")
        Select Case intOtherChargeIndex
            Case OtherChargesGridType.QUOTATION
                Dim ddOtherCharges As DropDownList = CType(headerrow.FindControl("dd_OtherCharges"), DropDownList)
                Dim txtOtherCharges As HiddenField = CType(headerrow.FindControl("txt_OtherCharges"), HiddenField)
                Dim txtAmount As TextBox = CType(headerrow.FindControl("txt_Amount"), TextBox)
                Dim txtid As HiddenField = CType(headerrow.FindControl("txt_id"), HiddenField)
                txtOtherCharges.Value = "0"
                txtAmount.Text = ""
                txtid.Value = "0"
                ddOtherCharges.Enabled = True
                ddOtherCharges.CssClass = "txtbox"
                sb_Focusdd("dd_OtherCharges")
                loadDropdown()
                LoadServiceTaxPercent()
            Case OtherChargesGridType.SALERETURNOTHER
                Dim ddOtherCharges As DropDownList = CType(headerrow.FindControl("dd_OtherCharges"), DropDownList)
                Dim txtOtherCharges As HiddenField = CType(headerrow.FindControl("txt_OtherCharges"), HiddenField)
                Dim txtAmount As TextBox = CType(headerrow.FindControl("txt_Amount"), TextBox)
                Dim txtid As HiddenField = CType(headerrow.FindControl("txt_id"), HiddenField)
                txtOtherCharges.Value = "0"
                txtAmount.Text = ""
                txtid.Value = "0"
                ddOtherCharges.Enabled = True
                ddOtherCharges.CssClass = "txtbox"
                sb_Focusdd("dd_OtherCharges")
                loadDropdown()
                LoadServiceTaxPercent()
                Dim btnGridAdd As Button = CType(SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
                btnGridAdd.Style.Add("display", "none")
        End Select
      
    End Sub

    Public Sub gridFill()

        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerrow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim strDTName As String = ""
            Dim dt As DataTable
            dt = Nothing
          
            Dim intOtherChargeIndex As Int16
            intOtherChargeIndex = Session("OtherChargesIndex")


            Select Case intOtherChargeIndex
                Case OtherChargesGridType.PROFORMAINVOICE
                    dt = CType(Session("SessPI"), DataTable)
                    strDTName = "SessPI"
                Case OtherChargesGridType.PURRTNOTHERCHARGES
                    dt = CType(Session("SessPurRet"), DataTable)
                    strDTName = "SessPurRet"
                Case OtherChargesGridType.SALERETURNOTHER
                    dt = CType(Session("SalesReturnOthCharge"), DataTable)
                    strDTName = "SalesReturnOthCharge"
                    Dim GridSalesReturn As New Grid_SalesReturn
                    GridSalesReturn.GetParentObj(Me.Parent)
                    GridSalesReturn.CalculateTotals()

            End Select
            'If (dt.Rows.Count = 0 Or dt Is Nothing) Then
            '    Me.SECONDLEVEL.bolHeaderFlag = False
            '    Me.SECONDLEVEL.GridView_DataBind()
            '    Me.SECONDLEVEL.GridHeader()
            '    GVIdeaGrid.FooterRow.Visible = False
            '    GVIdeaGrid.Rows(0).Visible = False
            'Else
            '    GVIdeaGrid.DataSource = dt
            '    GVIdeaGrid.DataBind()
            '    If (GVIdeaGrid.Rows.Count >= 1) Then
            '        Me.SECONDLEVEL.GridHeader()
            '    End If
            'End If
            If (dt.Rows.Count = 0 Or dt Is Nothing) Then
                Me.SECONDLEVEL.bolHeaderFlag = False
                Me.SECONDLEVEL.GridView_DataBind()
                Me.SECONDLEVEL.GridHeader()
                GVIdeaGrid.FooterRow.Visible = False
                GVIdeaGrid.Rows(0).Visible = False
            Else
                Me.SECONDLEVEL.GridViewDataBind(strDTName)
                GVIdeaGrid.DataBind()
                If (GVIdeaGrid.Rows.Count >= 1) Then
                    Me.SECONDLEVEL.GridHeader()
                End If
            End If

            loadDropdown()

        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Sub sb_FocusTxt(ByVal StrctrlNm As String)
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim txt_Ctrl As TextBox = CType(headerRow.FindControl(StrctrlNm), TextBox)
        Dim scr As ScriptManager = Me.Parent.FindControl("scriptmanager1")
        scr.SetFocus(txt_Ctrl)
    End Sub
    Sub sb_Focusdd(ByVal StrctrlNm As String)
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim txt_Ctrl As DropDownList = CType(headerRow.FindControl(StrctrlNm), DropDownList)
        Dim scr As ScriptManager = Me.Parent.FindControl("scriptmanager1")
        scr.SetFocus(txt_Ctrl)
    End Sub
    Sub sb_FocusDDL(ByVal StrctrlNm As String)
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim usrSL As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl(StrctrlNm), Usr_Ctrl_SearchListVer2)
            Dim pn As TextBox = CType(usrSL.FindControl("txtsearch"), TextBox)
            Dim scr As ScriptManager = Me.Parent.FindControl("scriptmanager1")
            scr.SetFocus(pn)
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try

    End Sub
    Public Sub loadDropdown()
        Try

            Dim ds2 As DataSet = New System.Data.DataSet()
            Dim strparam As String = ""
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim AlTabname As ArrayList = New ArrayList

            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_Ctrl As DropDownList = CType(headerRow.FindControl("dd_OtherCharges"), DropDownList)


            ArSQL.Add("sp_00411_s_OtherCharges")
            AlTabname.Add("OthCharge")
            ArParam.Add(strparam)
            ds2 = DBAC.fn_sp_DataSetTblNm(ArSQL, ArParam, AlTabname)
            If Not ds2 Is Nothing Then
                If (ds2.Tables(0).Rows.Count > 0) Then
                    DBAC.sb_SelectInAssign_SI(txt_Ctrl, "Name", "OtherChargeID", ds2.Tables("OthCharge"))
                End If
            End If
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Public Sub LoadServiceTaxPercent()

        Try
            Dim sp As HiddenField = CType(Me.Parent.FindControl("hidservicetaxpercent"), HiddenField)
            Dim obj As Object, FLEVEL As Object
            FLEVEL = Me.Parent.FindControl("FOURTHLEVEL")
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

End Class
