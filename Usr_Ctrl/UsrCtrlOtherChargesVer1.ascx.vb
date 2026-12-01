Imports System.Data
Partial Class Usr_Ctrl_UsrCtrlOtherChargesVer1
    Inherits System.Web.UI.UserControl
    Dim DBAC As New DBAccess.DBAccess
    Dim strCurrentMode As String = "ICURRENT_AMD='X'"
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        GRID1_Load(sender, e)

    End Sub

    Protected Sub GRID1_Load(ByVal sender As Object, ByVal e As System.EventArgs)
        Try


            Select Case Session("SalesIndex")
                Case 4
                    Session("tagNm") = "InvOtherChargesVer1"
                    Page.RegisterStartupScript("OtherCharges", "  <script language='JavaScript' src='../js/GRID_InvoiceOtherCharges.js?v=1' type='text/javascript' ></script>")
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
            GVbtnAdd.Attributes.Add("onclick", "return fnGridValidate();")
            Dim lbl As Label = Me.SECONDLEVEL.FindControl("lblerrmsg")
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim intI As Integer
            Dim intSaleIndex As Int16
            intSaleIndex = Session("SalesIndex")

            ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            Dim hidGID As HiddenField = CType(Parent.FindControl("hidGID"), HiddenField)

            Dim GID As String = hidGID.Value
            Select Case intSaleIndex
                Case 4
                    Dim ds As DataSet
                    Dim astrData As New ArrayList
                    Dim astrSql As New ArrayList
                    Dim astrNme As New ArrayList
                    Dim strParam As String = ""

                    Dim txtAmount As TextBox = CType(headerRow.FindControl("txt_Amount"), TextBox)
                    'txtAmount.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")

                    strParam = DBAC.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Request.QueryString("id"), 1)
                    strParam &= DBAC.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 0)

                    astrData.Add(strParam)
                    astrSql.Add("SP_00485_S_Sales")
                    astrNme.Add("SelPI")

                    ds = DBAC.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

                    If Not ds Is Nothing Then
                        Session("DT_OthCharge" + "_" + GID) = ds.Tables("SelPI2")      ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                        If ds.Tables("SelPI2").Rows.Count > 0 Then
                            SECONDLEVEL.GridViewDataBind("DT_OthCharge" + "_" + GID)      ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                        End If
                    End If

            End Select

            If Page.IsPostBack Then Exit Sub
            CalculateTotals()
            loadDropdown()
            loadtaxdropdown()


            If Not HttpContext.Current.Request.QueryString("VoucherFinYear") Is Nothing Then
                If HttpContext.Current.Request.QueryString("VoucherFinYear") <> HttpContext.Current.Session("Finyear") Then
                    headerRow.Cells(headerRow.Cells.Count - 1).Style.Add("display", "none")
                    GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 1).Style.Add("display", "none")
                    headerRow.Cells(headerRow.Cells.Count - 2).Style.Add("display", "none")
                    GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 2).Style.Add("display", "none")
                    For inti = 0 To GVIdeaGrid.Rows.Count - 1
                        GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 1).Style.Add("display", "none")
                        GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 2).Style.Add("display", "none")
                    Next
                End If
            End If


        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try

    End Sub
    Sub AfterRowAdd(ByVal intRowIndex As Int16)
        Try
            Dim inv As New Grid_SalesInvoiceVer1
            inv.GetParentObj(Me.Parent)
            inv.CalculateTotals()
            loadDropdown()
            loadtaxdropdown()
            LoadTaxGrid()
            sb_Focusdd("dd_OtherCharges")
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
            ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            Dim hidGID As HiddenField = CType(Parent.FindControl("hidGID"), HiddenField)

            Dim GID As String = hidGID.Value
            Dim intSaleIndex As Int16
            intSaleIndex = Session("SalesIndex")
            Dim dtPurBill As DataTable

            Select Case intSaleIndex
                Case 4
                    dtPurBill = CType(HttpContext.Current.Session("DT_OthCharge" + "_" + GID), DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            End Select

            Dim dr() As DataRow
            ''Umai 29-oct-2014 Avoid duplication
            'Dim intIndex As Integer
            'For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
            '    If GVIdeaGrid.Rows(intIndex).Cells(2).Text = txtDesc.Value Then
            '        Cancel = False
            '        lbex.Text = "Other Charges - Duplication"
            '        Exit For
            '    End If
            'Next


            dr = dtPurBill.Select("OtherCharges_Id='" & txtDesc.Value & "'")
            If (dr.Length >= 1) Then
                Cancel = False
                lbex.Text = "Other Charges - Duplication"
            End If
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

            Dim txtAmount As TextBox = CType(headerRow.FindControl("txt_Amount"), TextBox)
            'txtAmount.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            sb_FocusTxt("txt_Amount")

            loadDropdown()

        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub

    Sub BeforeRowUpdate(ByVal intRow As Int16, ByRef Cancel As Boolean)
        Try
            Cancel = True

        Catch ex As Exception
            Dim lbex2 As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex2.Text = ex.Message
        End Try
    End Sub
    Sub AfterRowUpdate(ByVal intRow As Int16)
        Dim inv As New Grid_SalesInvoiceVer1
        inv.GetParentObj(Me.Parent)
        inv.CalculateTotals()
        loadDropdown()
        loadtaxdropdown()
        LoadTaxGrid()
        sb_Focusdd("dd_OtherCharges")
        loadDropdown()
    End Sub
    Sub AfterRowEdit(ByVal intRow As Int16)
        Dim inv As New Grid_SalesInvoiceVer1
        inv.GetParentObj(Me.Parent)
        inv.CalculateTotals()
        'loadtaxdropdown()
        LoadTaxGrid()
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
        Try
            Dim inv As New Grid_SalesInvoiceVer1
            inv.GetParentObj(Me.Parent)
            inv.CalculateTotals()
            sb_Focusdd("dd_OtherCharges")
            loadDropdown()
            loadtaxdropdown()
            LoadTaxGrid()
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Sub BeforeColumnEdit(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String)

    End Sub
    Sub BeforeColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String)

    End Sub
    Sub AfterColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByVal Value As String)

    End Sub
    Sub ControlClear(ByRef Cancel As Boolean)
        Cancel = False
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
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
        sb_Focusdd("dd_OtherCharges")
        loadDropdown()
        LoadServiceTaxPercent()
        loadtaxdropdown()
    End Sub

    Public Sub gridFill()

        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerrow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim dt As DataTable
            dt = Nothing
            ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            Dim hidGID As HiddenField = CType(Parent.FindControl("hidGID"), HiddenField)

            Dim GID As String = hidGID.Value
            dt = CType(Session("DT_OthCharge" + "_" + GID), DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            Dim inv As New Grid_SalesInvoiceVer1
            inv.GetParentObj(Me.Parent)
            inv.CalculateTotals()
            Dim dr() As DataRow
            dr = dt.Select("ICURRENT_AMD='X'")
            If (dt.Rows.Count = 0 Or dt Is Nothing Or dr.Length = 1) Then
                Me.SECONDLEVEL.bolHeaderFlag = False
                Me.SECONDLEVEL.GridView_DataBind()
                Me.SECONDLEVEL.GridHeader()
                GVIdeaGrid.FooterRow.Visible = False
                GVIdeaGrid.Rows(0).Visible = False
            Else
                GVIdeaGrid.DataSource = dt
                GVIdeaGrid.DataBind()
                If (GVIdeaGrid.Rows.Count >= 1) Then
                    Me.SECONDLEVEL.GridHeader()
                End If
            End If
            loadDropdown()
            loadtaxdropdown()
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


            ArSQL.Add("sp_00411_s_OtherChargesTax")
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
    Public Sub loadtaxdropdown()
        Try
            Dim ds2 As DataSet = New System.Data.DataSet()
            Dim strparam As String = ""
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim AlTabname As ArrayList = New ArrayList

            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_Ctrl As DropDownList = CType(headerRow.FindControl("dd_Tax"), DropDownList)
            Dim ISVat As CheckBox = CType(Me.Parent.FindControl("chkIsvat"), CheckBox)
            Dim cbotax As DropDownList = CType(Me.Parent.FindControl("cboTax"), DropDownList)
            Dim txtTaxID As HiddenField = CType(headerRow.FindControl("txt_Tax"), HiddenField)
            Dim txtTaxPercent As HiddenField = CType(headerRow.FindControl("txt_TaxPercent"), HiddenField)
            Dim ISGST As CheckBox = CType(Me.Parent.FindControl("chkisGST"), CheckBox)


            txt_Ctrl.Enabled = True
            txt_Ctrl.CssClass = "txtbox"

            ArSQL.Add("sp_00400_s_OtherchargeTax")
            AlTabname.Add("OthChargeTax")
            If ISGST.Checked = True Then
                strparam = DBAC.fn_concat("ISVat", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 3, 0)
            ElseIf ISVat.Checked = True Then
                strparam = DBAC.fn_concat("ISVat", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 0)
            Else
                strparam = DBAC.fn_concat("ISVat", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 0, 0)
            End If
            ArParam.Add(strparam)
            ds2 = DBAC.fn_sp_DataSetTblNm(ArSQL, ArParam, AlTabname)
            If Not ds2 Is Nothing Then
                If (ds2.Tables(0).Rows.Count > 0) Then
                    DBAC.sb_SelectInAssign_SI(txt_Ctrl, "Name", "TaxID", ds2.Tables("OthChargeTax"))
                End If
            End If
            'If ISVat.Checked = False Then
            '    dbac.sb_SelectIn_AddList(txt_Ctrl, cbotax.SelectedItem.Text, cbotax.SelectedItem.Value & "/" & 0)
            '    txt_Ctrl.Enabled = False
            '    txt_Ctrl.CssClass = "txtbox_bold"
            'End If
            If ISVat.Checked = False Then

                Dim ds As New DataSet
                strparam = DBAC.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbotax.SelectedValue, 0)
                ds = DBAC.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

                'txt_Ctrl.SelectedValue = cbotax.SelectedValue
                If ds.Tables("Tax").Rows.Count > 0 Then
                    DBAC.sb_SelectIn_AddList(txt_Ctrl, ds.Tables("Tax").Rows(0)("Name"), CStr(ds.Tables("Tax").Rows(0)("TaxID") & "/" & ds.Tables("Tax").Rows(0)("Tax")))
                    txtTaxPercent.Value = ds.Tables("Tax").Rows(0)("Tax")
                    txt_Ctrl.Enabled = False
                    txt_Ctrl.CssClass = "txtbox_bold"
                End If
            End If

            If txt_Ctrl.SelectedIndex = 1 Then
                Dim strsplit() As String = txt_Ctrl.SelectedValue.ToString.Split("/")
                txtTaxID.Value = txt_Ctrl.SelectedValue 'strsplit(0)
                txtTaxPercent.Value = strsplit(1)
            End If

            'Dim uptpnl As UpdatePanel = CType(usrctrThirdLevel.FindControl("UpdatePanelSecond"), UpdatePanel)
            'uptpnl.Update()
        Catch ex As Exception
            'Dim lbex As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            'lbex.Text = ex.Message
        End Try
    End Sub
    Public Sub CalculateTotals()

        Try
            Dim hidCustomerStateID As HiddenField = CType(Me.Parent.FindControl("hidCustomerStateID"), HiddenField)
            Dim intSameState As Integer
            ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            Dim hidGID As HiddenField = CType(Me.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            If CInt(hidCustomerStateID.Value) = CInt(HttpContext.Current.Session("BranchStateID")) Then
                intSameState = 2
            Else
                intSameState = 1
            End If

            LoadServiceTaxPercent()

            Dim dbltotothamt As Double, totalamt As Double, totaltaxamt As Double, j As Integer
            Dim dt As DataTable = CType(HttpContext.Current.Session("SessSI" + "_" + GID), System.Data.DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            Dim Dvaq() As Data.DataRow
            Dim dblTaxOtherCharge As Double = 0

            If Not HttpContext.Current.Session("SessSI" + "_" + GID) Is Nothing Then ''----FOR SESSION HANDLING- 'Sabari-5-july-24


                Dvaq = dt.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")

                For j = 0 To Dvaq.Length - 1
                    totalamt += Dvaq(j)("Amount")
                Next
            End If

            Dim dttax As DataTable = CType(HttpContext.Current.Session("InvTax" + "_" + GID), System.Data.DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24

            If Not HttpContext.Current.Session("InvTax" + "_" + GID) Is Nothing Then ''----FOR SESSION HANDLING- 'Sabari-5-july-24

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

            dtother = CType(HttpContext.Current.Session("DT_OthCharge" + "_" + GID), System.Data.DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24


            Dim intj As Integer

            If (Not HttpContext.Current.Session("DT_OthCharge" + "_" + GID) Is Nothing) Then ''----FOR SESSION HANDLING- 'Sabari-5-july-24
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


            Dim dtlcg As System.Data.DataTable

            dtlcg = CType(HttpContext.Current.Session("InvLabChg" + "_" + GID), System.Data.DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            Dim totalSeramt As Decimal, totalSerTaxAmt As Decimal, totalSBCTaxAmt As Decimal, totalKKCTaxAmt As Decimal

            If (Not HttpContext.Current.Session("InvLabChg" + "_" + GID) Is Nothing) Then ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                Dvaq = dtlcg.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
                For intj = 0 To Dvaq.Length - 1
                    totalSeramt += CDbl(Dvaq(intj)("Amount_Item"))
                    totalSerTaxAmt += CDbl(Dvaq(intj)("Amount_Tax"))
                    totalSBCTaxAmt += CDbl(Dvaq(intj)("SwachhB_Cess_Amount"))
                    totalKKCTaxAmt += CDbl(Dvaq(intj)("Krishi_Kalyan_Cess_Amount"))
                Next
                Dim lblLabour As Label = CType(Me.Parent.FindControl("lblLabour"), Label)
                Dim pnllblLabour As UpdatePanel = CType(Me.Parent.FindControl("pnllblLabour"), UpdatePanel)

                If Dvaq.Length > 0 Then
                    lblLabour.Style.Add("display", "table-cell")
                Else
                    lblLabour.Style.Add("display", "none")
                End If

                pnllblLabour.Update()
            End If


            Dim pnlGridTotal As UpdatePanel = CType(Me.Parent.FindControl("pnlGridTotal"), UpdatePanel)
            Dim gvtotal As GridView = CType(Me.Parent.FindControl("gvtotal"), GridView)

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
            'drtot("Description") = "Total Tax Amount"
            'drtot("Amount") = Format(totaltaxamt, "F")
            'dttot.Rows.Add(drtot)

            'drtot = dttot.NewRow
            'drtot("Description") = "Total Other Amount"
            'drtot("Amount") = Format(dbltotothamt, "F")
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

            Dim ddagainst As DropDownList = CType(Me.Parent.FindControl("cboBillAgainst"), DropDownList)
            If ddagainst.SelectedValue = "4" Or ddagainst.SelectedValue = "1" Or ddagainst.SelectedValue = "5" Then
                drtot = dttot.NewRow
                drtot("Description") = "Total Labour Charges"
                drtot("Amount") = Format(totalSeramt, "F")
                dttot.Rows.Add(drtot)

                Dim hidservicetaxyesno As HiddenField = CType(Me.Parent.FindControl("hidservicetaxyesno"), HiddenField)

                If hidservicetaxyesno.Value = "yes" Then
                    drtot = dttot.NewRow
                    drtot("Description") = "Total Service Tax Amount"
                    drtot("Amount") = Format(totalSerTaxAmt, "F")
                    dttot.Rows.Add(drtot)
                    drtot = dttot.NewRow
                    drtot("Description") = "Total SwachhBCess Tax Amount"
                    drtot("Amount") = Format(totalSBCTaxAmt, "F")
                    dttot.Rows.Add(drtot)
                    drtot = dttot.NewRow
                    drtot("Description") = "Total KrishiKCess Tax Amount"
                    drtot("Amount") = Format(totalKKCTaxAmt, "F")
                    dttot.Rows.Add(drtot)
                End If
            End If

            Dim dbltamt As Double = 0
            dbltamt = Math.Round(dbltotothamt, 2) + Math.Round(totaltaxamt, 2) + Math.Round(totalamt, 2) + Math.Round(totalSeramt, 2) + Math.Round(totalSerTaxAmt, 2) + Math.Round(totalSBCTaxAmt, 2) + Math.Round(totalKKCTaxAmt, 2) + Math.Round(dblTaxOtherCharge, 2)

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

            Dim lblGrandTotalAmount As Label = CType(Me.Parent.FindControl("lblGrandTotalAmount"), Label)
            Dim hidGrandTotalAmount As HiddenField = CType(Me.Parent.FindControl("hidGrandTotalAmount"), HiddenField)
            Dim pnlHidden As UpdatePanel = CType(Me.Parent.FindControl("pnlHidden"), UpdatePanel)

            hidGrandTotalAmount.Value = drtot("Amount")
            lblGrandTotalAmount.Text = hidGrandTotalAmount.Value
            pnlHidden.Update()

            dttot.Rows.Add(drtot)
            dttot.AcceptChanges()
            gvtotal.DataSource = dttot
            gvtotal.DataBind()
            pnlGridTotal.Update()

        Catch ex As Exception
            CType(Me.Parent.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub LoadTaxGrid()
        Try
            Dim hidGID As HiddenField = CType(Me.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim dtPurBill As New DataTable
            Dim chkvat As CheckBox = CType(Me.Parent.FindControl("chkIsVat"), CheckBox)
            Dim cbovat As DropDownList = CType(Me.Parent.FindControl("cboTax"), DropDownList)
            dtPurBill = CType(HttpContext.Current.Session("SessSI" + "_" + GID), DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            Dim gvtax As GridView = CType(Me.Parent.FindControl("gvtax"), GridView)
            Dim pnltax As UpdatePanel = CType(Me.Parent.FindControl("pnltax"), UpdatePanel)
            Dim hidpb As HiddenField = CType(Me.Parent.FindControl("hidpb"), HiddenField)

            Dim chkGST As CheckBox = CType(Me.Parent.FindControl("chkisGST"), CheckBox)
            Dim hidCustomerStateID As HiddenField = CType(Me.Parent.FindControl("hidCustomerStateID"), HiddenField)
            Dim intSameState As Integer

            Dim cboGSTBillType As DropDownList = CType(Parent.FindControl("cboGSTBillType"), DropDownList)

            Dim dtOtherChgTax As DataTable = CType(HttpContext.Current.Session("DT_OthCharge" + "_" + GID), DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24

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
            dt.Columns.Add("SaleTaxID", GetType(Integer))
            dt.Columns.Add("ICURRENT_AMD", GetType(Char))

            If cboGSTBillType.SelectedValue = 1 Or cboGSTBillType.SelectedValue = 3 Or cboGSTBillType.SelectedValue = 5 Then
                If hidpb.Value <> "0" Then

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
                            DvOther = DBAC.fn_UpdateDetail_Dt_DX(dtOtherChgTax)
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

                        Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("InvTax" + "_" + GID), DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                        Dim intj As Integer
                        If Not dtPurBillTax Is Nothing Then

                            For intj = 0 To dtPurBillTax.Rows.Count - 1
                                If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
                                    dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                    dtPurBillTax.AcceptChanges()
                                Else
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
                                        'dr("%") = CDec(strSplit(1).ToString)
                                        dr("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                        'dr("Amount") = ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString))
                                        dr("TaxID") = CInt(strSplit(2).ToString)
                                        'dr("TaxID") = CInt(strSplit(2).ToString) 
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
                                        dr("SaleTaxID") = 0
                                        dr("ICURRENT_AMD") = "I"
                                        dtPurBillTax.Rows.Add(dr)
                                        dtPurBillTax.AcceptChanges()
                                    End If
                                Next
                            Next

                            dt = dtPurBillTax
                            HttpContext.Current.Session("InvTax" + "_" + GID) = dtPurBillTax ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                        Else
                            taxLoadtext()
                        End If
                    Else
                        If chkvat.Checked = True Then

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
                                DvOther = DBAC.fn_UpdateDetail_Dt_DX(dtOtherChgTax)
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

                            Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("InvTax" + "_" + GID), DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                            Dim intj As Integer
                            If Not dtPurBillTax Is Nothing Then

                                'For intj = 0 To dtPurBillTax.Rows.Count - 1
                                '    If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
                                '        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                '        dtPurBillTax.AcceptChanges()
                                '    Else
                                '        Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                                '        Dim strSplit As String() = strItem.Split("~")
                                '        dtPurBillTax.Rows(intj)("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                '        dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), 2), "F")
                                '        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                                '        dtPurBillTax.AcceptChanges()
                                '    End If

                                'Next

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
                                        dr("SaleTaxID") = 0
                                        dr("ICURRENT_AMD") = "I"
                                        dtPurBillTax.Rows.Add(dr)
                                        dtPurBillTax.AcceptChanges()
                                    End If

                                Next

                                dt = dtPurBillTax
                                HttpContext.Current.Session("InvTax" + "_" + GID) = dtPurBillTax ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                            Else
                                taxLoadtext()
                            End If

                        Else

                            If cbovat.SelectedValue <> "-1" Then

                                Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("InvTax" + "_" + GID), DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                                Dim intj As Integer
                                If Not dtPurBillTax Is Nothing Then


                                    For intj = 0 To dtPurBillTax.Rows.Count - 1
                                        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                        dtPurBillTax.AcceptChanges()
                                    Next

                                    Dim Dv() As DataRow
                                    Dv = dtPurBill.Select("ICURRENT_AMD<>'D'")

                                    For intcnt = 0 To Dv.Length - 1
                                        If Not IsDBNull(Dv(intcnt)("Amount")) Then
                                            decAmt = decAmt + Dv(intcnt)("Amount")
                                        End If
                                    Next

                                    'Other Charges Grid
                                    If Not dtOtherChgTax Is Nothing Then
                                        Dim DvOther() As Data.DataRow
                                        DvOther = DBAC.fn_UpdateDetail_Dt_DX(dtOtherChgTax)
                                        For intcnt = 0 To DvOther.Length - 1
                                            Dim strTaxID() As String = DvOther(intcnt)("Tax_Id").ToString.Split("/")

                                            If strTaxID(0) <> "-1" Then
                                                If Not IsDBNull(DvOther(intcnt)("OtherAmount")) Then
                                                    decAmt = decAmt + DvOther(intcnt)("OtherAmount")
                                                End If
                                            End If
                                        Next
                                    End If


                                    dr = dtPurBillTax.NewRow
                                    Dim ds As New DataSet
                                    Dim strparam As String = DBAC.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
                                    ds = DBAC.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

                                    dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                                    dr("Ass.Value") = Format(Math.Round(decAmt, 2), "F")
                                    dr("Amount") = Format(Math.Round(((decAmt / 100) * dr("%")), 2), "F")
                                    dr("TaxID") = cbovat.SelectedValue
                                    dr("TaxType") = ModuleEnum.GSTEnum.NonVat.ToString
                                    dr("TaxTypeID") = ModuleEnum.GSTEnum.NonVat
                                    dr("SaleTaxID") = 0
                                    dr("ICURRENT_AMD") = "I"
                                    dtPurBillTax.Rows.Add(dr)
                                    dtPurBillTax.AcceptChanges()
                                    HttpContext.Current.Session("InvTax" + "_" + GID) = dtPurBillTax ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                                    dt = dtPurBillTax
                                Else
                                    taxLoadtext()
                                End If
                            End If
                        End If
                    End If


                Else
                    taxLoadtext()
                    dt = HttpContext.Current.Session("InvTax" + "_" + GID) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                End If

                Dim DVFin As DataView
                DVFin = dt.DefaultView
                DVFin.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U'"
                Dim upnltaxsum As UpdatePanel = CType(Me.Parent.FindControl("upnltaxsum"), UpdatePanel)
                Dim pnltaxsum As Panel = CType(Me.Parent.FindControl("pnltaxsum"), Panel)
                'Redesigned pages (e.g. TN_InvoiceV1) dropped the pnltaxsum/upnltaxsum
                'toggle heading in favour of a static Tax Summary card, so guard for Nothing.
                If pnltaxsum IsNot Nothing Then
                    If DVFin.Count > 0 Then
                        pnltaxsum.Style.Add("display", "table-cell")
                    Else
                        pnltaxsum.Style.Add("display", "none")
                    End If
                    If upnltaxsum IsNot Nothing Then upnltaxsum.Update()
                End If
                gvtax.DataSource = DVFin
                gvtax.DataBind()
                pnltax.Update()
            End If
            CalculateTotals()
        Catch ex As Exception
            CType(Me.Parent.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try

    End Sub
    Public Sub taxLoadtext()
        Dim hidGID As HiddenField = CType(Me.Parent.FindControl("hidGID"), HiddenField) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
        Dim GID As String = hidGID.Value
        Dim dtPurBill As New DataTable
        Dim chkvat As CheckBox = CType(Me.Parent.FindControl("chkIsVat"), CheckBox)
        Dim cbovat As DropDownList = CType(Me.Parent.FindControl("cboTax"), DropDownList)
        dtPurBill = CType(HttpContext.Current.Session("SessSI" + "_" + GID), DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
        Dim gvtax As GridView = CType(Me.Parent.FindControl("gvtax"), GridView)
        Dim pnltax As UpdatePanel = CType(Me.Parent.FindControl("pnltax"), UpdatePanel)
        Dim hidpb As HiddenField = CType(Me.Parent.FindControl("hidpb"), HiddenField)

        Dim chkGST As CheckBox = CType(Me.Parent.FindControl("chkisGST"), CheckBox)
        Dim cboGSTBillType As DropDownList = CType(Me.Parent.FindControl("cboGSTBillType"), DropDownList)
        Dim hidCustomerStateID As HiddenField = CType(Me.Parent.FindControl("hidCustomerStateID"), HiddenField)
        Dim intSameState As Integer

        Dim dtOtherChgTax As DataTable = CType(HttpContext.Current.Session("DT_OthCharge" + "_" + GID), DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24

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
        dt.Columns.Add("SaleTaxID", GetType(Integer))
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
                    'dr("%") = CDec(strSplit(1).ToString)
                    dr("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                    'dr("Amount") = ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString))
                    dr("TaxID") = CInt(strSplit(2).ToString)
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
                    dr("SaleTaxID") = 0
                    dr("ICURRENT_AMD") = "I"
                    dt.Rows.Add(dr)
                    dt.AcceptChanges()
                Next
            Next
            HttpContext.Current.Session("InvTax" + "_" + GID) = dt ''----FOR SESSION HANDLING- 'Sabari-5-july-24
        Else
            If chkvat.Checked = True Then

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
                            If Not IsDBNull(DvOther(intcnt)("OtherAmount")) Then
                                decAmt = decAmt + DvOther(intcnt)("OtherAmount")
                            End If
                        End If
                    Next
                End If

                dt.Rows.Clear()
                For intcnt = 1 To Col.Count
                    dr = dt.NewRow
                    Dim strItem As String = Col.Item(intcnt).ToString
                    Dim strSplit As String() = strItem.Split("~")
                    dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
                    dr("TaxType") = ModuleEnum.GSTEnum.IsVat.ToString
                    dr("TaxTypeID") = ModuleEnum.GSTEnum.IsVat
                    dr("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                    dr("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), 2), "F")
                    dr("TaxID") = CInt(strSplit(2).ToString)
                    dr("SaleTaxID") = 0
                    dr("ICURRENT_AMD") = "I"
                    dt.Rows.Add(dr)
                    dt.AcceptChanges()
                Next

                HttpContext.Current.Session("InvTax" + "_" + GID) = dt ''----FOR SESSION HANDLING- 'Sabari-5-july-24

            Else

                If cbovat.SelectedValue <> "-1" Then

                    For intcnt = 0 To dtPurBill.Rows.Count - 1
                        If Not IsDBNull(dtPurBill.Rows(intcnt)("Amount")) Then
                            decAmt = decAmt + dtPurBill.Rows(intcnt)("Amount")
                        End If
                    Next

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

                    dt.Rows.Clear()
                    dr = dt.NewRow
                    Dim ds As New DataSet
                    Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
                    ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

                    dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                    dr("TaxType") = ModuleEnum.GSTEnum.NONVAT.ToString
                    dr("TaxTypeID") = ModuleEnum.GSTEnum.NONVAT
                    dr("Ass.Value") = decAmt
                    dr("Amount") = Format(Math.Round(((decAmt / 100) * dr("%")), 2), "F")
                    dr("TaxID") = cbovat.SelectedValue
                    dr("SaleTaxID") = 0
                    dr("ICURRENT_AMD") = "I"
                    dt.Rows.Add(dr)
                    dt.AcceptChanges()
                    HttpContext.Current.Session("InvTax" + "_" + GID) = dt ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                End If
            End If
        End If

    End Sub
End Class
