Imports System.Xml
Imports System.Data
Partial Class Usr_Ctrl_FA_Grid
    Inherits System.Web.UI.UserControl
    Dim DBAC As New DBAccess.DBAccess
    Dim strCurrentMode As String = "ICURRENT_AMD='X'"
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        GRID1_Load(sender, e)
    End Sub
    Public Sub test()
        Me.SECONDLEVEL.bolHeaderFlag = False
        Me.SECONDLEVEL.GridView_DataBind()
        Me.SECONDLEVEL.GridHeader()
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        GVIdeaGrid.FooterRow.Visible = False
        GVIdeaGrid.Rows(0).Visible = False
    End Sub
    Public Sub sb_ctrlEnable()
        Dim gvbtnAdd As Button = CType(SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
        Dim gvbtnUpdate As Button = CType(SECONDLEVEL.FindControl("GridView_btnUpdate"), Button)
        Dim gvbtnClear As Button = CType(SECONDLEVEL.FindControl("btnClear"), Button)
        gvbtnAdd.Visible = True
        gvbtnUpdate.Visible = False
        gvbtnClear.Visible = True
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Dim intIndex As Int16
        For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
            GVIdeaGrid.Rows(intIndex).Cells(GVIdeaGrid.Columns.Count - 1).CssClass = "viscol"
            GVIdeaGrid.Rows(intIndex).Cells(GVIdeaGrid.Columns.Count - 2).CssClass = "viscol"
        Next
        GVIdeaGrid.HeaderRow.Cells(GVIdeaGrid.Columns.Count - 1).CssClass = "viscol"
        GVIdeaGrid.FooterRow.Cells(GVIdeaGrid.Columns.Count - 1).CssClass = "viscol"
        GVIdeaGrid.HeaderRow.Cells(GVIdeaGrid.Columns.Count - 2).CssClass = "viscol"
        GVIdeaGrid.FooterRow.Cells(GVIdeaGrid.Columns.Count - 2).CssClass = "viscol"
        gvbtnAdd.CssClass = "btn"
        gvbtnUpdate.CssClass = "btn"
        gvbtnClear.CssClass = "btn"
    End Sub
    Public Sub sb_ctrlDisable()
        Dim gvbtnAdd As Button = CType(SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
        Dim gvbtnUpdate As Button = CType(SECONDLEVEL.FindControl("GridView_btnUpdate"), Button)
        Dim gvbtnClear As Button = CType(SECONDLEVEL.FindControl("btnClear"), Button)
        gvbtnAdd.CssClass = "hiddencol"
        gvbtnUpdate.CssClass = "hiddencol"
        gvbtnClear.CssClass = "hiddencol"

        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Dim intIndex As Int16
        For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
            GVIdeaGrid.Rows(intIndex).Cells(GVIdeaGrid.Columns.Count - 1).CssClass = "hiddencol"
            GVIdeaGrid.Rows(intIndex).Cells(GVIdeaGrid.Columns.Count - 2).CssClass = "hiddencol"
        Next
        GVIdeaGrid.HeaderRow.Cells(GVIdeaGrid.Columns.Count - 1).CssClass = "hiddencol"
        GVIdeaGrid.FooterRow.Cells(GVIdeaGrid.Columns.Count - 1).CssClass = "hiddencol"
        GVIdeaGrid.HeaderRow.Cells(GVIdeaGrid.Columns.Count - 2).CssClass = "hiddencol"
        GVIdeaGrid.FooterRow.Cells(GVIdeaGrid.Columns.Count - 2).CssClass = "hiddencol"
    End Sub
    Protected Sub GRID1_Load(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim IntGeneralIndex As Int16
            IntGeneralIndex = Session("FAIndex")
            Select Case IntGeneralIndex
                Case 1
                    Session("tagNm") = "GD_OpeningLedger"
                    Page.RegisterStartupScript("OpeningLedger", "  <script language='JavaScript' src='../js/Grid_OpeningLedger.js' type='text/javascript' ></script>")
                Case 2
                    Session("tagNm") = "GD_Voucher"
                    Page.RegisterStartupScript("Voucher Types", "  <script language='JavaScript' src='../js/Grid_Voucher.js' type='text/javascript' ></script>")
                Case 3
                    Session("tagNM") = "GD_CustomerRate"
                    Page.RegisterStartupScript("CustRate", "  <script language='JavaScript' src='../js/Grid_CustRate.js' type='text/javascript' ></script>")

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
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            If (GVIdeaGrid.Rows.Count >= 1) Then
                Me.SECONDLEVEL.GridHeader()
            End If
            DBAC = New DBAccess.DBAccess()
            Dim lbl As Label = Me.SECONDLEVEL.FindControl("lblerrmsg")
            Dim IntGeneralIndex As Int16
            IntGeneralIndex = Session("FAIndex")
            Select Case IntGeneralIndex
                Case 1
                    Dim GridOpeningLedger As Grid_OpeningLedger = New Grid_OpeningLedger
                    GridOpeningLedger.GetParentObj(Me.Parent)
                    Dim hid_id As HtmlInputHidden = CType(Me.Parent.FindControl("hidid"), HtmlInputHidden)
                    '                    GridOpeningLedger.sb_LoadItems(GVIdeaGrid, hid_id.Value, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    'sb_FocusTxt("txt_Amount")
                Case 2
                    Dim GridVoucher As Grid_Voucher = New Grid_Voucher
                    GridVoucher.GetParentObj(Me.Parent)
                    Dim cbo_DelvType As DropDownList = CType(Me.Parent.FindControl("cboDelvType"), DropDownList)
                    '                    GridVoucher.sb_LoadItems(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), txtChangeIndex)
                    Dim ddACType As DropDownList = CType(headerRow.FindControl("dd_ACTypeId"), DropDownList)
                    Dim txtCredit As TextBox = CType(headerRow.FindControl("txt_Credit"), TextBox)
                    Dim txtDebit As TextBox = CType(headerRow.FindControl("txt_Debit"), TextBox)
                    If txtDebit.Text > "0" Or txtCredit.Text > "0" Then
                        sb_FocusBtn("GridView_btnAdd")
                    Else
                        If ddACType.SelectedValue = 1 Then
                            sb_FocusTxt("txt_Credit")
                        Else
                            sb_FocusTxt("txt_Debit")
                        End If
                    End If
                Case 3
                    Dim GridCustRate As Grid_CustRate = New Grid_CustRate
                    GridCustRate.GetParentObj(Me.Parent)
                    GridCustRate.sb_LoadItems(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), txtChangeIndex)
            End Select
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
            Dim IntGeneralIndex As Int16
            IntGeneralIndex = Session("FAIndex")
            Select Case IntGeneralIndex
                Case 1
                    Dim GridOpeningLedger As Grid_OpeningLedger = New Grid_OpeningLedger
                    GridOpeningLedger.GetParentObj(Me.Parent)
                    Dim hid_id As HtmlInputHidden = CType(Me.Parent.FindControl("hidid"), HtmlInputHidden)
                    '                    GridOpeningLedger.sb_AferGridLoad(GVIdeaGrid, hid_id.Value, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        SECONDLEVEL.GridViewDataBind("SessOpenLed")
                    End If
                    loaddropdown(GVIdeaGrid)
                Case 2
                    Dim GridVoucher As Grid_Voucher = New Grid_Voucher
                    GridVoucher.GetParentObj(Me.Parent)
                    Dim hid_id As HtmlInputHidden = CType(Me.Parent.FindControl("hidid"), HtmlInputHidden)
                    '                    GridVoucher.sb_AferGridLoad(GVIdeaGrid, hid_id.Value, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        SECONDLEVEL.GridViewDataBind("SessVOCType")
                    End If
                    loaddropdown(GVIdeaGrid)
                Case 3
                    Dim GridCustRate As Grid_CustRate = New Grid_CustRate
                    GridCustRate.GetParentObj(Me.Parent)
                    '                    GridCustRate.sb_AferGridLoad(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        SECONDLEVEL.GridViewDataBind("SessCustRate")
                        sb_FocusDDL("txt_PartNumber")
                        sb_CssDDLClear("txt_PartNumber")
                    End If
            End Select
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try

    End Sub
    Sub AfterRowAdd(ByVal intRowIndex As Int16)
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim lbl As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            Dim IntGeneralIndex As Int16
            IntGeneralIndex = Session("FAIndex")
            Select Case IntGeneralIndex
                Case 1
                    Dim GridOpeningLedger As Grid_OpeningLedger = New Grid_OpeningLedger
                    GridOpeningLedger.GetParentObj(Me.Parent)
                    ' GridOpeningLedger.sb_AferRowAdd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                    loaddropdown(GVIdeaGrid)
                    sb_FocusDDL("txt_Ledger")
                    sb_CssDDLClear("txt_Ledger")
                Case 2
                    Dim GridVoucher As Grid_Voucher = New Grid_Voucher
                    GridVoucher.GetParentObj(Me.Parent)
                    ' Dim hiddiv As HtmlInputHidden = CType(Me.Parent.FindControl("hiddiv"), HtmlInputHidden)
                    '                    GridVoucher.sb_AferRowAdd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), intRowIndex) ', hiddiv)
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                    sb_FocusDDL("txt_LedgerName")
                    sb_CssDDLClear("txt_LedgerName")

                Case 3
                    sb_FocusDDL("txt_PartNumber")
                    sb_CssDDLClear("txt_PartNumber")
                    'Dim GridCustItemRate As Grid_CustRate = New Grid_CustRate
                    'GridCustItemRate.GetParentObj(Me.Parent)
                    '' Dim hiddiv As HtmlInputHidden = CType(Me.Parent.FindControl("hiddiv"), HtmlInputHidden)
                    'GridCustItemRate.sb_AferRowAdd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), intRowIndex) ', hiddiv)
            End Select
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub

    Sub BeforeRowAdd(ByVal intRow As Int16, ByRef Cancel As Boolean)
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim lbl As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            Cancel = True
            Dim IntGeneralIndex As Int16
            IntGeneralIndex = Session("FAIndex")
            Select Case IntGeneralIndex
                Case 1
                    Dim GridOpeningLedger As Grid_OpeningLedger = New Grid_OpeningLedger
                    GridOpeningLedger.GetParentObj(Me.Parent)
                    '                    GridOpeningLedger.sb_beforerowadd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
                Case 2
                    Dim GridVoucher As Grid_Voucher = New Grid_Voucher
                    GridVoucher.GetParentObj(Me.Parent)
                    '                    GridVoucher.sb_beforerowadd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
                Case 3
                    Dim GridCustomer As Grid_CustRate = New Grid_CustRate
                    GridCustomer.GetParentObj(Me.Parent)
                    '                    GridCustomer.sb_beforerowadd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)

            End Select
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Sub BeforeRowEdit(ByVal intRow As Int16, ByRef Cancel As Boolean)
        Try
            Cancel = True
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)

            Dim IntGeneralIndex As Int16
            IntGeneralIndex = Session("FAIndex")
            Select Case IntGeneralIndex

                Case 1
                    Dim GridOpeningLedger As Grid_OpeningLedger = New Grid_OpeningLedger
                    GridOpeningLedger.GetParentObj(Me.Parent)
                    '                    GridOpeningLedger.BeforeRowEdit(intRow, Cancel, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                    sb_FocusTxt("txt_Amount")
                    sb_CssDDL("txt_Ledger")
                Case 2
                    Dim GridVoucher As Grid_Voucher = New Grid_Voucher
                    GridVoucher.GetParentObj(Me.Parent)
                    '                    GridVoucher.sb_BeforeRowEdit(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), intRow, Cancel)
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                    Dim ddACType As DropDownList = CType(GVIdeaGrid.FindControl("dd_ACTypeId"), DropDownList)
                    If ddACType.SelectedValue = 1 Then
                        sb_FocusTxt("txt_Credit")
                    Else
                        sb_FocusTxt("txt_Debit")
                    End If
                    sb_CssDDL("txt_LedgerName")
                Case 3
                    sb_FocusTxt("txt_NCustRate")
                    sb_CssDDL("txt_PartNumber")
            End Select

        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub

    Sub BeforeRowUpdate(ByVal intRow As Int16, ByRef Cancel As Boolean)
        Cancel = True
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Cancel = True
        Dim IntGeneralIndex As Int16
        IntGeneralIndex = Session("FAIndex")
        Select Case IntGeneralIndex

        End Select
    End Sub
    Sub AfterRowUpdate(ByVal intRow As Int16)
        Dim IntGeneralIndex As Int16
        IntGeneralIndex = Session("FAIndex")
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Select Case IntGeneralIndex
            Case 3
                sb_FocusDDL("txt_PartNumber")
                ' sb_CssDDL("txt_PartNumber")
        End Select
    End Sub
    Sub AfterRowEdit(ByVal intRow As Int16)
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)

            Dim IntGeneralIndex As Int16
            IntGeneralIndex = Session("FAIndex")
            Select Case IntGeneralIndex
                Case 2
                    Dim GridVoucher As Grid_Voucher = New Grid_Voucher
                    GridVoucher.GetParentObj(Me.Parent)
                    '                    GridVoucher.sb_AferRowEdit(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), intRow)
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
            End Select
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Sub BeforeRowDelete(ByVal intRow As Int16, ByRef Cancel As Boolean)
        Try
            Cancel = True
            Dim IntGeneralIndex As Int16
            IntGeneralIndex = Session("FAIndex")
            Select Case IntGeneralIndex
                Case 2
                    Dim dt As DataTable = CType(HttpContext.Current.Session("SessVOCType"), DataTable)
                    If dt.Rows(intRow)("AllowDeletion") = 0 Then
                        Cancel = True
                    Else
                        Cancel = False
                    End If
            End Select
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Sub AfterRowDelete(ByVal RowIndex As Short)
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)

            Dim IntGeneralIndex As Int16
            IntGeneralIndex = Session("FAIndex")
            Select Case IntGeneralIndex
                Case 1
                    sb_FocusDDL("txt_Amount")
                Case 2
                    Dim GridVoucher As Grid_Voucher = New Grid_Voucher
                    GridVoucher.GetParentObj(Me.Parent)
                    '                    GridVoucher.sb_AferRowDelete(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), RowIndex)
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
            End Select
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
        Cancel = True
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Try
            Dim IntGeneralIndex As Int16
            IntGeneralIndex = Session("FAIndex")
            Select Case IntGeneralIndex
                Case 1
                    Cancel = False
                    Dim GridOpeningLed As Grid_OpeningLedger = New Grid_OpeningLedger
                    GridOpeningLed.GetParentObj(Me.Parent)
                    '                    GridOpeningLed.sb_ControlClear(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
                    sb_FocusDDL("txt_Ledger")
                    sb_CssDDLClear("txt_Ledger")
                Case 2
                    Cancel = False
                    Dim GridVoucher As Grid_Voucher = New Grid_Voucher
                    GridVoucher.GetParentObj(Me.Parent)
                    '                    GridVoucher.sb_ControlClear(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
                    loaddropdown(GVIdeaGrid)
                    sb_FocusDDL("txt_LedgerName")
                    sb_CssDDLClear("txt_LedgerName")
                Case 3
                    sb_CssDDLClear("txt_PartNumber")
                    sb_FocusDDL("txt_PartNumber")
            End Select
        Catch ex As Exception

        End Try
    End Sub
    Sub sbSelectMaxUomScale(ByVal SessDtNm As String)
        Try

            Dim dtuom As New DataTable
            If (Not Session(SessDtNm) Is Nothing) Then
                dtuom = CType(Session(SessDtNm), DataTable)
                If (dtuom.Rows.Count > 0) Then
                    Dim aruom(dtuom.Rows.Count) As Int16
                    Dim lindex As Int16
                    For lindex = 0 To dtuom.Rows.Count - 1

                        If IsColumnExists(dtuom, "uomscale") Then
                            If (Not IsDBNull(dtuom.Rows(lindex)("uomscale"))) Then
                                aruom(lindex) = dtuom.Rows(lindex)("uomscale")
                            Else
                                aruom(lindex) = 0
                            End If
                        Else
                            If (Not IsDBNull(dtuom.Rows(lindex)("scale"))) Then
                                aruom(lindex) = dtuom.Rows(lindex)("scale")
                            Else
                                aruom(lindex) = 0
                            End If
                        End If
                    Next
                    Array.Sort(aruom)
                    Array.Reverse(aruom)
                    hidMaxUomScale.Value = aruom(0)
                Else
                    hidMaxUomScale.Value = "0"
                End If
            Else
                hidMaxUomScale.Value = "0"
                'End If
            End If

        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try


    End Sub

    Function IsColumnExists(ByVal Dt As DataTable, ByVal ColumnName As String) As Boolean
        Try

            Dim strName As String
            strName = Dt.Columns(ColumnName).ColumnName
            Return True
        Catch ex As Exception
            Return False
        End Try

    End Function
    Public Sub gridFill()

        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerrow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim dt As DataTable
            dt = Nothing
            Dim IntGeneralIndex As Int16
            IntGeneralIndex = Session("FAIndex")
            Select Case IntGeneralIndex
                Case 1
                    Dim GridOpeningLedger As Grid_OpeningLedger = New Grid_OpeningLedger
                    GridOpeningLedger.GetParentObj(Me.Parent)
                    '                    GridOpeningLedger.sbgridFill(Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    dt = CType(Session("SessOpenLed"), DataTable)
                Case 2
                    Dim GridVoucher As Grid_Voucher = New Grid_Voucher
                    GridVoucher.GetParentObj(Me.Parent)
                    '                    GridVoucher.sbgridFill(Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    dt = CType(Session("SessVOCType"), DataTable)
                Case 3
                    dt = CType(Session("SessCustRate"), DataTable)
            End Select
            If (dt.Rows.Count = 0 Or dt Is Nothing) Then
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
            Select Case IntGeneralIndex
                Case 1
                    loaddropdown(GVIdeaGrid)
                Case 2
                    loaddropdown(GVIdeaGrid)
                    'Case 3
                    '    Dim btnItem As Button = CType(GVIdeaGrid.HeaderRow.FindControl("btn_Item"), Button)
                    '    btnItem.CssClass = "hiddencol"
                    '    Dim intIndex As Int16
                    '    sb_ctrlDisable()
                    '    For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                    '        GVIdeaGrid.Rows(intIndex).Cells(GVIdeaGrid.Columns.Count - 3).CssClass = "hiddencol"
                    '        GVIdeaGrid.Rows(intIndex).Cells(GVIdeaGrid.Columns.Count - 4).CssClass = "hiddencol"
                    '    Next
                    '    GVIdeaGrid.HeaderRow.Cells(GVIdeaGrid.Columns.Count - 3).CssClass = "hiddencol"
                    '    GVIdeaGrid.FooterRow.Cells(GVIdeaGrid.Columns.Count - 3).CssClass = "hiddencol"
                    '    GVIdeaGrid.HeaderRow.Cells(GVIdeaGrid.Columns.Count - 4).CssClass = "hiddencol"
                    '    GVIdeaGrid.FooterRow.Cells(GVIdeaGrid.Columns.Count - 4).CssClass = "hiddencol"

            End Select


        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Public Sub CustRateDisable()
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Dim btnItem As Button = CType(GVIdeaGrid.HeaderRow.FindControl("btn_Item"), Button)
        btnItem.CssClass = "hiddencol"
        Dim intIndex As Int16
        sb_ctrlDisable()
        For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
            GVIdeaGrid.Rows(intIndex).Cells(GVIdeaGrid.Columns.Count - 3).CssClass = "hiddencol"
            GVIdeaGrid.Rows(intIndex).Cells(GVIdeaGrid.Columns.Count - 4).CssClass = "hiddencol"
        Next
        GVIdeaGrid.HeaderRow.Cells(GVIdeaGrid.Columns.Count - 3).CssClass = "hiddencol"
        GVIdeaGrid.FooterRow.Cells(GVIdeaGrid.Columns.Count - 3).CssClass = "hiddencol"
        GVIdeaGrid.HeaderRow.Cells(GVIdeaGrid.Columns.Count - 4).CssClass = "hiddencol"
        GVIdeaGrid.FooterRow.Cells(GVIdeaGrid.Columns.Count - 4).CssClass = "hiddencol"
    End Sub
    Public Sub DisabledGrid()
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        SECONDLEVEL.bolAfterGridLoadCancel = True
        Dim GVbtnAdd As Button = CType(Me.SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
        Dim GVbtnClear As Button = CType(Me.SECONDLEVEL.FindControl("btnClear"), Button)
        Dim gridJobDetail As Grid_JobDetail = New Grid_JobDetail
        gridJobDetail.GetParentObj(Me.Parent)
        gridJobDetail.sb_disabledGrid(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), GVbtnAdd, GVbtnClear)
    End Sub

    Public Sub loaddropdown(ByVal GVIdeaGrid As GridView)
        Dim ds As New DataSet
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim strparam As String
        Dim IntGeneralIndex As Int16
        IntGeneralIndex = Session("FAIndex")
        Select Case IntGeneralIndex

            Case 1
                Dim dt As DataTable
                Dim ddVType As DropDownList = CType(headerRow.FindControl("dd_LedType"), DropDownList)
                Dim ddVType_ID As HiddenField = CType(headerRow.FindControl("dd_LedType_Id"), HiddenField)
                Dim lstACT As New ListItem
                lstACT = New ListItem("CR", 1)
                ddVType.Items.Add(lstACT)
                lstACT = New ListItem("DB", 2)
                ddVType.Items.Add(lstACT)
                ddVType_ID.Value = 1
                dt = CType(Session("SessOpenLed"), DataTable)
            Case 2
                Dim dt As DataTable
                Dim ddACType As DropDownList = CType(headerRow.FindControl("dd_ACTypeId"), DropDownList)
                Dim ddACType_ID As HiddenField = CType(headerRow.FindControl("dd_ACType_Id"), HiddenField)
                Dim hid_Debit As HtmlInputHidden = CType(Me.Parent.FindControl("hidDebit"), HtmlInputHidden)
                Dim hid_Credit As HtmlInputHidden = CType(Me.Parent.FindControl("hidCredit"), HtmlInputHidden)
                Dim uplhid As UpdatePanel = CType(Me.Parent.FindControl("UpdatePanelHidden"), UpdatePanel)
                Dim txtDebit As TextBox = CType(headerRow.FindControl("txt_Debit"), TextBox)
                Dim txtCredit As TextBox = CType(headerRow.FindControl("txt_Credit"), TextBox)
                Dim inti As Int16
                Dim intACType As Int16 = 0
                Dim intAmount As Double = 0
                Dim intCRAmt, intDRAmt As Double
                Dim lstACT As New ListItem
                ddACType.Style.Add("disabled", "none")
                lstACT = New ListItem("CR", 1)
                ddACType.Items.Add(lstACT)
                lstACT = New ListItem("DB", 2)
                ddACType.Items.Add(lstACT)
                ddACType.SelectedValue = 1
                ddACType_ID.Value = 1
                dt = CType(Session("SessVOCType"), DataTable)
                If dt.Rows.Count >= 1 Then
                    If Not IsDBNull(dt.Rows(dt.Rows.Count - 1).Item("ACType_id")) Then
                        intACType = CInt(dt.Rows(dt.Rows.Count - 1).Item("ACType_id"))
                    End If
                    For inti = 0 To dt.Rows.Count - 1
                        If Not IsDBNull(dt.Rows(inti).Item("Credit")) Then
                            intCRAmt += CDbl(dt.Rows(inti).Item("Credit"))
                        End If
                        If Not IsDBNull(dt.Rows(inti).Item("Debit")) Then
                            intDRAmt += CDbl(dt.Rows(inti).Item("Debit"))
                        End If
                    Next
                    hid_Debit.Value = intDRAmt
                    hid_Credit.Value = intCRAmt
                    uplhid.Update()
                    intAmount = intCRAmt - intDRAmt
                    If intACType = 1 Then
                        If hid_Credit.Value >= hid_Debit.Value Then
                            ddACType.SelectedIndex = 1
                            ddACType_ID.Value = 2
                            If intAmount < 0 Then
                                txtDebit.Text = intAmount * -1
                            Else
                                txtDebit.Text = intAmount
                            End If
                        Else
                            ddACType.SelectedIndex = 0
                            ddACType_ID.Value = 1
                            If intAmount < 0 Then
                                txtCredit.Text = intAmount * -1
                            Else
                                txtCredit.Text = intAmount
                            End If
                        End If
                    Else
                        If hid_Debit.Value >= hid_Credit.Value Then
                            ddACType.SelectedIndex = 0
                            ddACType_ID.Value = 1
                            If intAmount < 0 Then
                                txtCredit.Text = intAmount * -1
                            Else
                                txtCredit.Text = intAmount
                            End If
                        Else
                            ddACType.SelectedIndex = 1
                            ddACType_ID.Value = 2
                            If intAmount < 0 Then
                                txtDebit.Text = intAmount * -1
                            Else
                                txtDebit.Text = intAmount
                            End If
                        End If
                    End If
                End If
        End Select
    End Sub

    Sub sb_FocusTxt(ByVal StrctrlNm As String)
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim txt_Ctrl As TextBox = CType(headerRow.FindControl(StrctrlNm), TextBox)
        Dim scr As ScriptManager = Me.Parent.FindControl("scriptmanager1")
        scr.SetFocus(txt_Ctrl)
    End Sub
    Sub sb_FocusDDL(ByVal StrctrlNm As String)
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim usrSL As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl(StrctrlNm), Usr_Ctrl_SearchListVer2)
        Dim pn As TextBox = CType(usrSL.FindControl("txtsearch"), TextBox)
        Dim scr As ScriptManager = Me.Parent.FindControl("scriptmanager1")
        scr.SetFocus(pn)
    End Sub
    Sub sb_CssDDL(ByVal StrctrlNm As String)
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim usrSL As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl(StrctrlNm), Usr_Ctrl_SearchListVer2)
        Dim pn As TextBox = CType(usrSL.FindControl("txtsearch"), TextBox)
        pn.CssClass = "txtbox_bold"
    End Sub
    Sub sb_CssDDLClear(ByVal StrctrlNm As String)
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim usrSL As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl(StrctrlNm), Usr_Ctrl_SearchListVer2)
        Dim pn As TextBox = CType(usrSL.FindControl("txtsearch"), TextBox)
        pn.CssClass = "txtbox"
    End Sub
    Sub sb_FocusBtn(ByVal StrctrlNm As String)
        Dim btn_Ctrl As Button = CType(Me.SECONDLEVEL.FindControl(StrctrlNm), Button)
        Dim scrScriptManger As ScriptManager = Me.Parent.FindControl("scriptmanager1")
        scrScriptManger.SetFocus(btn_Ctrl)
    End Sub
End Class
