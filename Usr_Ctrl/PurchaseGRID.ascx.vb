Imports System.Data
Imports System.Xml
Partial Class Usr_Ctrl_PurchaseGRID
    Inherits System.Web.UI.UserControl
    Dim DBAC As New DBAccess.DBAccess
    Dim strCurrentMode As String = "ICURRENT_AMD='X'"
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            IdeaGrid_Load(sender, e)
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Public Sub DisabledGridAdd()
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim btnGridAdd As Button = CType(Me.SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
            Dim cbotype As DropDownList = CType(Parent.FindControl("cboType"), DropDownList)

            If cbotype.SelectedValue = 2 Then
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).HeaderStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).ItemStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).FooterStyle.CssClass = "viscol"
            Else
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).FooterStyle.CssClass = "hiddencol"
            End If
            If cbotype.SelectedValue = 1 Then
                btnGridAdd.Style.Add("display", "none")
            Else
                btnGridAdd.Style.Add("display", "table-cell")
            End If
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub

    Public Sub sb_ctrlDisable()
        Try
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
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Public Sub sb_ctrlEnableCSS()
        Try
            Dim gvbtnAdd As Button = CType(SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
            Dim gvbtnClear As Button = CType(SECONDLEVEL.FindControl("btnClear"), Button)
            gvbtnAdd.CssClass = "btnusrctrl"
            gvbtnClear.CssClass = "btnusrctrl"
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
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
    End Sub
    Public Sub EmptyGridload()
        Try
            Me.SECONDLEVEL.bolHeaderFlag = False
            Me.SECONDLEVEL.GridView_DataBind()
            Me.SECONDLEVEL.GridHeader()
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            GVIdeaGrid.FooterRow.Visible = False
            GVIdeaGrid.Rows(0).Visible = False
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Enum PurchaseGridtype
        PURCHASEORDER = 1
        PURCHASERECEIPT = 4

    End Enum
    Protected Sub IdeaGrid_Load(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim IntPurchaseIndex As Int16
            IntPurchaseIndex = Session("PurchaseIndex")
            Select Case IntPurchaseIndex
                Case PurchaseGridtype.PURCHASEORDER
                    Session("tagNm") = "GD_PurchaseOrder"
                    Page.RegisterStartupScript("Purchase Order", "  <script language='JavaScript' src='../js/Grid_POVer8.js' type='text/javascript' ></script>")
                Case PurchaseGridtype.PURCHASERECEIPT
                    Session("tagNm") = "GD_PurchaseReceipt"
                    Page.RegisterStartupScript("Purchase Receipt", "  <script language='JavaScript' src='../js/Grid_PurchaseReceipt.js' type='text/javascript' ></script>")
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
            SECONDLEVEL.bolAfterGridLoadCancel = True

            Dim lbl As Label = Me.SECONDLEVEL.FindControl("lblerrmsg")
            Dim IntPurchaseIndex As Int16
            IntPurchaseIndex = Session("PurchaseIndex")
            Select Case IntPurchaseIndex  ' Purchase Receipt
                Case PurchaseGridtype.PURCHASERECEIPT
                    Dim cboAgainst As DropDownList = CType(Me.Parent.FindControl("cboAgainst"), DropDownList)
                    Dim txtDate As TextBox = CType(Me.Parent.FindControl("txtDate"), TextBox)
                    Dim hid_id As HtmlInputHidden = CType(Me.Parent.FindControl("Hidid"), HtmlInputHidden)
                    Dim hid_SupplierID As HtmlInputHidden = CType(Me.Parent.FindControl("hidSid"), HtmlInputHidden)
                    Dim gridPurReceipt As PurchaseReceipt = New PurchaseReceipt
                    gridPurReceipt.GetParentObj(Me.Parent)
                    gridPurReceipt.sb_LoadItems(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), hid_SupplierID, txtChangeIndex, hid_id, cboAgainst, Me.Parent.FindControl("AMDVC"), txtDate)
            End Select
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Sub sb_GridVisible()
        Try
            Dim cbotype As DropDownList = CType(Parent.FindControl("cboType"), DropDownList)
            Dim pnlgrid As UpdatePanel = CType(Parent.FindControl("pnlgrid"), UpdatePanel)
            If cbotype.SelectedValue = "-1" Then
                SECONDLEVEL.Visible = False
                pnlgrid.Update()
            Else
                SECONDLEVEL.Visible = True
                pnlgrid.Update()
            End If
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub

    Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean)
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            SECONDLEVEL.bolAfterGridLoadCancel = True

            Dim lbl As Label = Me.SECONDLEVEL.FindControl("lblerrmsg")
            Dim IntPurchaseIndex As Int16
            IntPurchaseIndex = Session("PurchaseIndex")
            Select Case IntPurchaseIndex
                Case PurchaseGridtype.PURCHASEORDER
                    Dim gridPurchaseorder As Grid_PurchaseOrder = New Grid_PurchaseOrder
                    gridPurchaseorder.GetParentObj(Me.Parent)
                    '      gridPurchaseorder.sb_AferGridLoad(GVIdeaGrid, Request.QueryString("id"), Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    '     '         '       If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                    SECONDLEVEL.GridViewDataBind("SessPO")
                    '     End If
                    sbSelectMaxUomScale("SessPO")

                Case PurchaseGridtype.PURCHASERECEIPT
                    Dim hidid As HtmlInputHidden = CType(Me.Parent.FindControl("hidid"), HtmlInputHidden)
                    Dim cboAgainst As DropDownList = CType(Me.Parent.FindControl("cboAgainst"), DropDownList)
                    Dim gridPurReceipt As PurchaseReceipt = New PurchaseReceipt
                    gridPurReceipt.GetParentObj(Me.Parent)
                    '    gridPurReceipt.sb_AferGridLoad(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), hidid, cboAgainst)
                    '   If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                    'SECONDLEVEL.GridViewDataBind("SessPurReceipt")
                    'If cboAgainst.SelectedValue = 1 Then
                    ' sb_FocusDDL("txt_PartNumber")
                    ' Else
                    ' sb_FocusTxt("txt_PONo")
                    'End If
                    'End If
                    sbSelectMaxUomScale("SessPurReceipt")
                    LoadTaxGrid()
                    Dim purchasehidcoll As New PurchaseReceipt
                    purchasehidcoll.sb_hidcoll(GVIdeaGrid, cboAgainst)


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
            Dim intPurchaseIndex As Int16
            intPurchaseIndex = Session("PurchaseIndex")
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Select Case intPurchaseIndex
                Case PurchaseGridtype.PURCHASEORDER
                    sbSelectMaxUomScale("SessPO")
                    sb_FocusDDL("txt_PartNumber")
                Case PurchaseGridtype.PURCHASERECEIPT
                    Dim cboAgainst As DropDownList = CType(Me.Parent.FindControl("cboAgainst"), DropDownList)
                    Dim gridPurReceipt As PurchaseReceipt = New PurchaseReceipt
                    gridPurReceipt.GetParentObj(Me.Parent)
                    gridPurReceipt.sb_AferRowAdd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), cboAgainst)
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                    sbSelectMaxUomScale("SessPurReceipt")
                    sb_FocusDDL("txt_PartNumber")
                    LoadTaxGrid()
            End Select


        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub

    Sub BeforeRowAdd(ByVal intRow As Int16, ByRef Cancel As Boolean)
        Try
            Dim GVIdeaGrid As GridView
            Dim ds As New DataSet
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim lbl As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            Cancel = True
            Dim IntPurchaseIndex As Int16
            IntPurchaseIndex = Session("PurchaseIndex")
            Select Case IntPurchaseIndex
                Case PurchaseGridtype.PURCHASEORDER
                    Dim gridpurchaseorder As Grid_PurchaseOrder = New Grid_PurchaseOrder
                    '              gridpurchaseorder.sb_beforerowadd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
                Case PurchaseGridtype.PURCHASERECEIPT

                    'Dim gridPurReceipt As PurchaseReceipt = New PurchaseReceipt
                    'gridPurReceipt.GetParentObj(Me.Parent)
                    'Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
                    'Dim ddPOItems As DropDownList = CType(headerRow.FindControl("dd_POItem_PODetailId"), DropDownList)
                    'gridPurReceipt.sb_beforerowadd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
                    'If (GVIdeaGrid.Rows.Count >= 1) Then
                    '    Me.SECONDLEVEL.GridHeader()
                    'End If
                    'If Cancel = False Then
                    '    lbl.Text = "Item - Duplication"
                    'End If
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
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim IntPurchaseIndex As Int16
            IntPurchaseIndex = Session("PurchaseIndex")
            Select Case IntPurchaseIndex
                Case PurchaseGridtype.PURCHASEORDER
                    Dim gridpurchaseorder As Grid_PurchaseOrder = New Grid_PurchaseOrder
                    gridpurchaseorder.GetParentObj(Me.Parent)
                    '             gridpurchaseorder.BeforeRowEdit(intRow, Cancel, Me.SECONDLEVEL.FindControl("lblerrmsg"), GVIdeaGrid)
                    sb_FocusTxt("txt_Qty")
                Case PurchaseGridtype.PURCHASERECEIPT  ' Purchase Receipt
                    'Dim gridPurReceipt As PurchaseReceipt = New PurchaseReceipt
                    'gridPurReceipt.GetParentObj(Me.Parent)
                    'Dim usrAMDVC As UserControl
                    'Dim hidRightsRate As HiddenField
                    'Dim hidRightsQty As HiddenField
                    'usrAMDVC = Parent.FindControl("AMDVC")
                    'hidRightsRate = usrAMDVC.FindControl("hid_Rate")
                    'hidRightsQty = usrAMDVC.FindControl("hid_Qty")
                    'gridPurReceipt.sb_BeforeRowEdit(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), intRow, hidRightsRate, hidRightsQty)
                    'If (GVIdeaGrid.Rows.Count >= 1) Then
                    '    Me.SECONDLEVEL.GridHeader()
                    'End If
                    'sb_FocusTxt("txt_Qty")
            End Select

        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try


    End Sub

    Sub BeforeRowUpdate(ByVal intRow As Int16, ByRef Cancel As Boolean)
        Try
            Cancel = True
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim IntPurchaseIndex As Int16
            IntPurchaseIndex = Session("PurchaseIndex")
            Select Case IntPurchaseIndex
                Case PurchaseGridtype.PURCHASEORDER
                   
            End Select
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Sub AfterRowUpdate(ByVal intRow As Int16)
        Try
           
            Dim IntPurchaseIndex As Int16
            IntPurchaseIndex = Session("PurchaseIndex")
            Select Case IntPurchaseIndex
                Case PurchaseGridtype.PURCHASEORDER
                    sb_FocusDDL("txt_PartNumber")
                Case PurchaseGridtype.PURCHASERECEIPT
                    LoadTaxGrid()
            End Select

        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Sub AfterRowEdit(ByVal intRow As Int16)
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim IntPurchaseIndex As Int16
            IntPurchaseIndex = Session("PurchaseIndex")
            Select Case IntPurchaseIndex
                Case PurchaseGridtype.PURCHASEORDER
                  

            End Select
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Sub BeforeRowDelete(ByVal intRow As Int16, ByRef Cancel As Boolean)
        Try
            Cancel = True
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)

            Dim IntPurchaseIndex As Int16
            IntPurchaseIndex = Session("PurchaseIndex")
            Select Case IntPurchaseIndex
                Case PurchaseGridtype.PURCHASEORDER
                    Dim dt As DataTable = CType(HttpContext.Current.Session("SessPO"), DataTable)
                    If dt.Rows(intRow)("AllowDeletion") = 0 Then
                        Cancel = True
                    Else
                        Cancel = False
                    End If
                Case PurchaseGridtype.PURCHASERECEIPT  'Purchase Receipt
                    Dim dt As DataTable = CType(HttpContext.Current.Session("SessPurReceipt"), DataTable)
                    Dim PurchaseReceipt As New PurchaseReceipt
                    PurchaseReceipt.GetParentObj(Me.Parent)
                    PurchaseReceipt.BeforeRowDelete(intRow, Cancel)
                    LoadTaxGrid()
            End Select

        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try


    End Sub
    Sub AfterRowDelete(ByVal RowIndex As Short)
        Try
            Dim IntPurchaseIndex As Int16
            IntPurchaseIndex = Session("PurchaseIndex")
            Select Case IntPurchaseIndex
                Case PurchaseGridtype.PURCHASEORDER
                    sbSelectMaxUomScale("SessPO")
                    sb_FocusDDL("txt_PartNumber")
                Case PurchaseGridtype.PURCHASERECEIPT  'Purchase Receipt
                    Dim gridPurReceipt As PurchaseReceipt = New PurchaseReceipt
                    gridPurReceipt.GetParentObj(Me.Parent)
                    LoadTaxGrid()
                    gridPurReceipt.CalculateTotals()
                    sbSelectMaxUomScale("SessPurReceipt")
                    sb_FocusDDL("txt_PartNumber")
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
        Try
            Cancel = True
            Dim IntPurchaseIndex As Int16
            IntPurchaseIndex = Session("PurchaseIndex")
            Select Case IntPurchaseIndex
                Case PurchaseGridtype.PURCHASEORDER
                    sb_FocusDDL("txt_PartNumber")
                Case PurchaseGridtype.PURCHASERECEIPT
                    sb_FocusDDL("txt_PartNumber")


            End Select
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Public Sub gridFill()

        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerrow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim dt As DataTable = Nothing
            Dim strDTName As String = ""
            Dim IntPurchaseIndex As Int16
            IntPurchaseIndex = Session("PurchaseIndex")
            Select Case IntPurchaseIndex
                Case PurchaseGridtype.PURCHASEORDER
                    dt = CType(Session("SessPO"), DataTable)
                    sb_FocusDDL("txt_PartNumber")
                Case PurchaseGridtype.PURCHASERECEIPT
                    dt = CType(Session("SessPurReceipt"), DataTable)
                    sb_FocusDDL("txt_PartNumber")
            End Select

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
            Select Case IntPurchaseIndex
                Case PurchaseGridtype.PURCHASEORDER
                Case PurchaseGridtype.PURCHASERECEIPT
                    Dim cboAgainst As DropDownList = CType(Me.Parent.FindControl("cboAgainst"), DropDownList)
                    If cboAgainst.SelectedValue = 1 Then
                        sb_FocusDDL("txt_PartNumber")
                    Else
                        sb_FocusTxt("txt_PONo")
                    End If
                    Dim gridPurReceipt As PurchaseReceipt = New PurchaseReceipt
                    gridPurReceipt.GetParentObj(Me.Parent)
                    LoadTaxGrid()
                    sbSelectMaxUomScale("SessPurReceipt")
            End Select

        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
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
    Public Sub ExchangeRateDisable()
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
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
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Public Sub DisabledGrid()
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            SECONDLEVEL.bolAfterGridLoadCancel = True
            Dim GVbtnAdd As Button = CType(Me.SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
            Dim GVbtnClear As Button = CType(Me.SECONDLEVEL.FindControl("btnClear"), Button)
            Dim gridJobDetail As Grid_JobDetail = New Grid_JobDetail
            gridJobDetail.GetParentObj(Me.Parent)
            gridJobDetail.sb_disabledGrid(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), GVbtnAdd, GVbtnClear)
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub

    Public Sub loaddropdown(ByVal GVIdeaGrid As GridView)
        Try
            Dim ds As New DataSet
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim strparam As String
            Dim IntPurchaseIndex As Int16
            IntPurchaseIndex = Session("PurchaseIndex")
            Select Case IntPurchaseIndex
                Case PurchaseGridtype.PURCHASEORDER

            End Select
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

    Sub sb_FocusTxt(ByVal StrctrlNm As String)
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_Ctrl As TextBox = CType(headerRow.FindControl(StrctrlNm), TextBox)
            Dim scr As ScriptManager = Me.Parent.FindControl("scriptmanager1")
            scr.SetFocus(txt_Ctrl)
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try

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
    Sub sb_CssDDL(ByVal StrctrlNm As String)
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim usrSL As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl(StrctrlNm), Usr_Ctrl_SearchListVer2)
            Dim pn As TextBox = CType(usrSL.FindControl("txtsearch"), TextBox)
            pn.CssClass = "txtbox_bold"
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try

    End Sub
    Sub sb_CssDDLClear(ByVal StrctrlNm As String)
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim usrSL As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl(StrctrlNm), Usr_Ctrl_SearchListVer2)
            Dim pn As TextBox = CType(usrSL.FindControl("txtsearch"), TextBox)
            pn.CssClass = "txtbox"
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try

    End Sub
    Sub sb_FocusBtn(ByVal StrctrlNm As String)
        Try
            Dim btn_Ctrl As Button = CType(Me.SECONDLEVEL.FindControl(StrctrlNm), Button)
            Dim scrScriptManger As ScriptManager = Me.Parent.FindControl("scriptmanager1")
            scrScriptManger.SetFocus(btn_Ctrl)
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Public Sub LoadTaxGrid()
        Try
            Dim intPurchaseIndex As Int16
            intPurchaseIndex = Session("purchaseindex")
            Select Case intPurchaseIndex
                Case 3
                    Dim Grid_PurchaseBill As New Grid_PurchaseBill
                    Grid_PurchaseBill.GetParentObj(Me.Parent)
                    Grid_PurchaseBill.LoadTaxGrid()
                Case 4
                    'Dim gridPURReceipt As PurchaseReceipt = New PurchaseReceipt
                    'gridPURReceipt.GetParentObj(Me.Parent)
                    'Dim chkvat As CheckBox = CType(Me.Parent.FindControl("chkVat"), CheckBox)
                    'Dim cbovat As DropDownList = CType(Me.Parent.FindControl("cboTax"), DropDownList)
                    'Dim dtSaleRet As DataTable = CType(Session("SessPurReceipt"), DataTable)
                    'Dim gvtax As GridView = CType(Me.Parent.FindControl("gvtax"), GridView)
                    'Dim pnltax As UpdatePanel = CType(Me.Parent.FindControl("pnltax"), UpdatePanel)
                    'Dim hidid As HtmlInputHidden = CType(Me.Parent.FindControl("hidid"), HtmlInputHidden)
                    'gridPURReceipt.LoadTaxGrid(gvtax, chkvat, cbovat, hidid, pnltax)
                Case 5
                    Dim gridPurchasereturn As Grid_PurchaseReturn = New Grid_PurchaseReturn
                    Dim chkvat As CheckBox = CType(Me.Parent.FindControl("chkVat"), CheckBox)
                    Dim cbovat As DropDownList = CType(Me.Parent.FindControl("cboTax"), DropDownList)
                    Dim dtPurBill As DataTable = CType(Session("SessPurRet"), DataTable)
                    Dim gvtax As GridView = CType(Me.Parent.FindControl("gvtax"), GridView)
                    Dim pnltax As UpdatePanel = CType(Me.Parent.FindControl("pnltax"), UpdatePanel)
                    Dim hidpr As HiddenField = CType(Me.Parent.FindControl("hidpr"), HiddenField)
                    'gridPurchasereturn.GetParentObj(Me.Parent)
                    'gridPurchasereturn.LoadTaxGrid(gvtax, chkvat, cbovat, hidpr.Value, pnltax)
                    'gridPurchasereturn.CalculateTotals()
            End Select
            Dim intSaleIndex As Int16
            intSaleIndex = Session("SalesIndex")
            Select Case intSaleIndex
                Case 5
                    Dim gridSalesreturn As Grid_SalesReturn = New Grid_SalesReturn
                    Dim chkvat As CheckBox = CType(Me.Parent.FindControl("chkVat"), CheckBox)
                    Dim cbovat As DropDownList = CType(Me.Parent.FindControl("cboTax"), DropDownList)
                    Dim dtSaleRet As DataTable = CType(Session("SessSalesRet"), DataTable)
                    Dim gvtax As GridView = CType(Me.Parent.FindControl("gvtax"), GridView)
                    Dim pnltax As UpdatePanel = CType(Me.Parent.FindControl("pnltax"), UpdatePanel)
                    Dim hidsr As HiddenField = CType(Me.Parent.FindControl("hidsr"), HiddenField)
                    gridSalesreturn.GetParentObj(Me.Parent)
                    '                    gridSalesreturn.LoadTaxGrid(gvtax, chkvat.Checked, cbovat.Text, hidsr.Value, pnltax)
                    gridSalesreturn.CalculateTotals()
                Case 4
                    Dim salesinv As Grid_SalesInvoice = New Grid_SalesInvoice
                    salesinv.GetParentObj(Me.Parent)
                    salesinv.LoadTaxGrid()
                Case 7
                    Dim grdpro As New Grid_Proforma
                    grdpro.GetParentObj(Me.Parent)
                    grdpro.CalculateTotals()
                Case 8
                    Dim grdquot As New Grid_Quotation
                    grdquot.GetParentObj(Me.Parent)
                    grdquot.CalculateTotals()
            End Select
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
End Class
