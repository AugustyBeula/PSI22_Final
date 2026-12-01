Imports System.Xml
Imports System.Data

Partial Class Usr_Ctrl_PaymentsReceiptsGRID
    Inherits System.Web.UI.UserControl
    Dim DBAC As New DBAccess.DBAccess
    Dim strCurrentMode As String = "ICURRENT_AMD='X'"
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        GRID1_Load(sender, e)
    End Sub
    Public Sub sb_ctrlEnable()
        Dim gvbtnAdd As Button = CType(SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
        Dim gvbtnUpdate As Button = CType(SECONDLEVEL.FindControl("GridView_btnUpdate"), Button)
        gvbtnAdd.Visible = True
        gvbtnUpdate.Visible = False
    End Sub
    Public Sub EmptyGridload()
        Me.SECONDLEVEL.bolHeaderFlag = False
        Me.SECONDLEVEL.GridView_DataBind()
        Me.SECONDLEVEL.GridHeader()
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        GVIdeaGrid.FooterRow.Visible = False
        GVIdeaGrid.Rows(0).Visible = False
    End Sub
    Public Enum PaymentsReceipts
        Payments = 1
        Receipts = 2
    End Enum

    Protected Sub GRID1_Load(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim IntPayRecIndex As Int16
            IntPayRecIndex = Session("PayRecIndex")
            Select Case IntPayRecIndex
                Case PaymentsReceipts.Receipts
                    Session("tagNm") = "GD_Receipts"
                    Page.RegisterStartupScript("Receipts", "  <script language='JavaScript' src='../js/Grid_Receipts.js' type='text/javascript' ></script>")
                Case PaymentsReceipts.Payments
                    Session("tagNm") = "GD_Payment"
                    Page.RegisterStartupScript("Payment", "  <script language='JavaScript' src='../js/Grid_Payment.js' type='text/javascript' ></script>")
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
            Dim IntPayRecIndex As Int16
            IntPayRecIndex = Session("PayRecIndex")
            Select Case IntPayRecIndex
                Case PaymentsReceipts.Receipts
                    Dim GridReceipts As Grid_Receipts = New Grid_Receipts
                    GridReceipts.GetParentObj(Me.Parent)
                    Dim customerid As HiddenField = CType(Me.Parent.FindControl("hidCustomerid"), HiddenField)
                    Dim hidReceiptid As HtmlInputHidden = CType(Me.Parent.FindControl("hidReceiptid"), HtmlInputHidden)
                    GridReceipts.sb_LoadItems(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), customerid.Value)
                Case PaymentsReceipts.Payments
                    Dim GridPayments As Grid_Payments = New Grid_Payments
                    GridPayments.GetParentObj(Me.Parent)
                    '                    GridPayments.sb_LoadItems(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"))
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
            Dim IntPayRecIndex As Int16
            IntPayRecIndex = Session("PayRecIndex")
            Select Case IntPayRecIndex
                Case PaymentsReceipts.Receipts
                    Dim GridReceipts As Grid_Receipts = New Grid_Receipts
                    GridReceipts.GetParentObj(Me.Parent)
                    Dim usrAMDVC As UserControl
                    Dim dtrep As New DataTable
                    usrAMDVC = Me.Parent.FindControl("AMDVC")
                    Dim hid_Receiptid As HtmlInputHidden = CType(Me.Parent.FindControl("hidReceiptid"), HtmlInputHidden)
                    Dim cbo_Against As DropDownList = CType(Me.Parent.FindControl("cboAgainst"), DropDownList)
                    '  GridReceipts.sb_AferGridLoad(GVIdeaGrid, hid_Receiptid.Value, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        If cbo_Against.SelectedValue = 1 Then
                            SECONDLEVEL.GridViewDataBind("SessReceipt")
                            sb_FocusTxt("txt_BillNo")
                        Else
                            EmptyGridload()
                            sb_FocusTxt("txt_BillNo")
                        End If
                    End If
                Case PaymentsReceipts.Payments
                    Dim GridPayments As Grid_Payments = New Grid_Payments
                    GridPayments.GetParentObj(Me.Parent)
                    Dim dtPay As New DataTable
                    Dim branchid As HtmlInputHidden = CType(Me.Parent.FindControl("hidbranchid"), HtmlInputHidden)
                    Dim cbo_Against As DropDownList = CType(Me.Parent.FindControl("cboAgainst"), DropDownList)
                    '                    GridPayments.sb_AferGridLoad(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        If cbo_Against.SelectedValue = 1 Then
                            SECONDLEVEL.GridViewDataBind("SessPayment")
                        Else
                            EmptyGridload()
                        End If
                        loaddropdown(GVIdeaGrid)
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
            Dim IntPayRecIndex As Int16
            IntPayRecIndex = Session("PayRecIndex")
            Select Case IntPayRecIndex
                Case PaymentsReceipts.Receipts
                    Dim GridReceipts As Grid_Receipts = New Grid_Receipts
                    GridReceipts.GetParentObj(Me.Parent)
                    Dim hid_total As HiddenField = CType(Me.Parent.FindControl("hidtotal"), HiddenField)
                    '   GridReceipts.chktotalamt(GVIdeaGrid, hid_total)
                    sb_FocusTxt("txt_BillNo")
                Case PaymentsReceipts.Payments
                    Dim GridPayments As Grid_Payments = New Grid_Payments
                    GridPayments.GetParentObj(Me.Parent)
                    '                    GridPayments.chktotalamt(GVIdeaGrid)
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
            Dim IntPayRecIndex As Int16
            IntPayRecIndex = Session("PayRecIndex")
            Select Case IntPayRecIndex
                Case PaymentsReceipts.Receipts
                    Dim GridReceipts As Grid_Receipts = New Grid_Receipts
                    GridReceipts.GetParentObj(Me.Parent)
                    Dim hid_total As HiddenField = CType(Me.Parent.FindControl("hidtotal"), HiddenField)
                    '   GridReceipts.sb_beforerowadd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel, hid_total.Value)
                Case PaymentsReceipts.Payments
                    Dim GridPayments As Grid_Payments = New Grid_Payments
                    GridPayments.GetParentObj(Me.Parent)
                    '                    GridPayments.sb_beforerowadd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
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

            Dim IntPayRecIndex As Int16
            IntPayRecIndex = Session("PayRecIndex")
            Select Case IntPayRecIndex
                Case PaymentsReceipts.Receipts
                    sb_FocusTxt("txt_CurrCollected")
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
        Dim IntPayRecIndex As Int16
        IntPayRecIndex = Session("PayRecIndex")
        Select Case IntPayRecIndex
            Case PaymentsReceipts.Receipts
                Dim GridReceipts As Grid_Receipts = New Grid_Receipts
                GridReceipts.GetParentObj(Me.Parent)
                Dim hid_total As HiddenField = CType(Me.Parent.FindControl("hidtotal"), HiddenField)
                '  GridReceipts.chktotalamt(GVIdeaGrid, hid_total)
            Case PaymentsReceipts.Payments
                Dim GridPayments As Grid_Payments = New Grid_Payments
                GridPayments.GetParentObj(Me.Parent)
                '                GridPayments.chktotalamt(GVIdeaGrid)
        End Select
    End Sub
    Sub AfterRowUpdate(ByVal intRow As Int16)

        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)

        Dim IntPayRecIndex As Int16
        IntPayRecIndex = Session("PayRecIndex")
        Select Case IntPayRecIndex
            Case PaymentsReceipts.Receipts
                Dim GridReceipts As Grid_Receipts = New Grid_Receipts
                GridReceipts.GetParentObj(Me.Parent)
                Dim hid_total As HiddenField = CType(Me.Parent.FindControl("hidtotal"), HiddenField)
                '  GridReceipts.chktotalamt(GVIdeaGrid, hid_total)
                sb_FocusTxt("txt_BillNo")
            Case PaymentsReceipts.Payments
                Dim GridPayments As Grid_Payments = New Grid_Payments
                GridPayments.GetParentObj(Me.Parent)
                '                GridPayments.chktotalamt(GVIdeaGrid)
        End Select
    End Sub
    Sub AfterRowEdit(ByVal intRow As Int16)
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)

            Dim IntPayRecIndex As Int16
            IntPayRecIndex = Session("PayRecIndex")
            Select Case IntPayRecIndex

            End Select
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Sub BeforeRowDelete(ByVal intRow As Int16, ByRef Cancel As Boolean)
        Try
            Cancel = True
            Dim IntPayRecIndex As Int16
            IntPayRecIndex = Session("PayRecIndex")
            Select Case IntPayRecIndex
                Case PaymentsReceipts.Payments
                    Dim dt As DataTable = CType(HttpContext.Current.Session("SessPayment"), DataTable)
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

            Dim IntPayRecIndex As Int16
            IntPayRecIndex = Session("PayRecIndex")
            Select Case IntPayRecIndex
                Case PaymentsReceipts.Receipts
                    Dim GridReceipts As Grid_Receipts = New Grid_Receipts
                    GridReceipts.GetParentObj(Me.Parent)
                    Dim hid_total As HiddenField = CType(Me.Parent.FindControl("hidtotal"), HiddenField)
                    '    GridReceipts.chktotalamt(GVIdeaGrid, hid_total)
                    sb_FocusTxt("txt_BillNo")
                Case PaymentsReceipts.Payments
                    Dim GridPayments As Grid_Payments = New Grid_Payments
                    GridPayments.GetParentObj(Me.Parent)
                    '                    GridPayments.chktotalamt(GVIdeaGrid)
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
            Dim IntPayRecIndex As Int16
            IntPayRecIndex = Session("PayRecIndex")
            Select Case IntPayRecIndex
                Case PaymentsReceipts.Payments
                    Cancel = False
                    Dim GridPayments As Grid_Payments = New Grid_Payments
                    GridPayments.GetParentObj(Me.Parent)
                    '                    GridPayments.sb_ControlClear(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
                    loaddropdown(GVIdeaGrid)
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
            Dim strDTName As String = ""
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerrow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim dt As DataTable
            dt = Nothing
            Dim IntPayRecIndex As Int16
            IntPayRecIndex = Session("PayRecIndex")
            Select Case IntPayRecIndex
                Case PaymentsReceipts.Receipts
                    dt = CType(Session("SessReceipt"), DataTable)
                    Dim GridReceipts As Grid_Receipts = New Grid_Receipts
                    GridReceipts.GetParentObj(Me.Parent)
                    Dim hid_total As HiddenField = CType(Me.Parent.FindControl("hidtotal"), HiddenField)
                    ' GridReceipts.chktotalamt(GVIdeaGrid, hid_total)
                    strDTName = "SessReceipt"


                Case PaymentsReceipts.Payments
                    dt = CType(Session("SessPayment"), DataTable)
                    Dim GridPayments As Grid_Payments = New Grid_Payments
                    GridPayments.GetParentObj(Me.Parent)
                    '                    GridPayments.chktotalamt(GVIdeaGrid)
                    sb_FocusTxt("txt_BillNo")
                    strDTName = "SessPayment"


            End Select
            If (dt.Rows.Count = 0 Or dt Is Nothing) Then
                Me.SECONDLEVEL.bolHeaderFlag = False
                Me.SECONDLEVEL.GridView_DataBind()
                Me.SECONDLEVEL.GridHeader()
                GVIdeaGrid.FooterRow.Visible = False
                GVIdeaGrid.Rows(0).Visible = False
            Else
                Me.SECONDLEVEL.GridViewDataBind(strDTName)
                If (GVIdeaGrid.Rows.Count >= 1) Then
                    Me.SECONDLEVEL.GridHeader()
                End If
            End If


          

            Select Case IntPayRecIndex
                Case PaymentsReceipts.Receipts
                    '  loaddropdown(GVIdeaGrid)
                    Dim GridReceipts As Grid_Receipts = New Grid_Receipts
                    GridReceipts.GetParentObj(Me.Parent)
                    Dim hid_total As HiddenField = CType(Me.Parent.FindControl("hidtotal"), HiddenField)
                    '   GridReceipts.chktotalamt(GVIdeaGrid, hid_total)
                    sb_FocusTxt("txt_BillNo")
                    strDTName = "SessReceipt"
                  
            End Select
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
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
    Public Sub DisabledGridAdd()
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Dim btnGridAdd As Button = CType(Me.SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
        Dim cbotype As DropDownList = CType(Parent.FindControl("cboType"), DropDownList)
        If cbotype.SelectedValue = 2 Then
            GVIdeaGrid.Columns(3).HeaderStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(3).ItemStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(3).FooterStyle.CssClass = "viscol"
        Else
            GVIdeaGrid.Columns(3).HeaderStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(3).ItemStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(3).FooterStyle.CssClass = "hiddencol"
        End If
        If cbotype.SelectedValue = 1 Then
            btnGridAdd.Style.Add("display", "none")
        Else
            btnGridAdd.Style.Add("display", "table-cell")
        End If
    End Sub

    Public Sub loaddropdown(ByVal GVIdeaGrid As GridView)
        Dim ds As New DataSet
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim IntPayRecIndex As Int16
        IntPayRecIndex = Session("PayRecIndex")
        Select Case IntPayRecIndex
            Case PaymentsReceipts.Payments
                Dim dt As DataTable
                Dim ddVType As DropDownList = CType(headerRow.FindControl("dd_VTypeId"), DropDownList)
                Dim ddVType_ID As HiddenField = CType(headerRow.FindControl("dd_VType_Id"), HiddenField)
                Dim lstACT As New ListItem
                dt = CType(Session("SessPayment"), DataTable)
                lstACT = New ListItem("PurBill", 1)
                ddVType.Items.Add(lstACT)
                lstACT = New ListItem("PurReceipt", 2)
                ddVType.Items.Add(lstACT)
                ddVType_ID.Value = 1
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
End Class
