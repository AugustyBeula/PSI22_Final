Imports Microsoft.VisualBasic
Imports System.Data
Public Class Grid_Payments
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

            dt = CType(HttpContext.Current.Session("SessPayment" & "_" & GID), DataTable)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim btn_Item As Button = CType(headerRow.FindControl("btn_Item"), Button)
            Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
            Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
            Dim ddVType As DropDownList = CType(headerRow.FindControl("dd_VTypeId"), DropDownList)
            Dim ddVType_id As HiddenField = CType(headerRow.FindControl("dd_VType_Id"), HiddenField)

            Dim ID As String = HttpContext.Current.Request.QueryString("ID")
            If Not ID Is Nothing Then
                If (ID <> "0" And Not HttpContext.Current.Session("Paymentflag") Is Nothing) Then
                    Dim ds As DataSet
                    Dim astrData As New ArrayList
                    Dim astrSql As New ArrayList
                    Dim astrNme As New ArrayList

                    astrData.Add(dbac.fn_concat("ReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ID, 0))
                    astrSql.Add("SP_01116_S_Payments")
                    astrNme.Add("Pay")

                    ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                    If Not ds Is Nothing Then
                        If ds.Tables("Pay1").Rows.Count > 0 Then
                            dt = ds.Tables("Pay1")
                            HttpContext.Current.Session("SessPayment" & "_" & GID) = dt
                            usrctrlSecondLevel.GridViewDataBind("SessPayment" & "_" & GID)
                            'objGridGen.sb_FocusDDL("txt_BillNo", ParentObj, usrctrlSecondLevel)
                            objGridGen.sb_Focusdd("dd_VTypeId", ParentObj, usrctrlSecondLevel)
                            'loadDropdown()
                        End If
                    End If
                    If dt.Rows.Count > 1 Then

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
                    End If
                End If
            End If

            If (GVIdeaGrid.Rows.Count >= 1) Then
                usrctrlSecondLevel.GridHeader()
            End If



            loadDropdown()

            ''Dim lstACT As New ListItem
            ''lstACT = New ListItem("PurBill", 1)
            ''ddVType.Items.Add(lstACT)
            ''lstACT = New ListItem("PurReceipt", 2)
            ''ddVType.Items.Add(lstACT)
            ''ddVType_id.Value = "1"
            'objGridGen.sbSelectMaxUomScale("SessPayment", usrctrThirdLevel)
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowAdd(ByVal intRowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowAdd
        Try
            chktotalamt()
            loadDropdown()
            objGridGen.sb_Focusdd("dd_VTypeId", ParentObj, usrctrlSecondLevel)
            'objGridGen.sb_FocusDDL("txt_BillNo", ParentObj, usrctrlSecondLevel)
            'objGridGen.sbSelectMaxUomScale("SessPayment", usrctrThirdLevel)
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        chktotalamt()
        objGridGen.sb_Focusdd("dd_VTypeId", ParentObj, usrctrlSecondLevel)
        'objGridGen.sb_FocusDDL("txt_BillNo", ParentObj, usrctrlSecondLevel)
        'objGridGen.sbSelectMaxUomScale("SessPayment", usrctrThirdLevel)

    End Sub

    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit

    End Sub

    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate
        chktotalamt()
        objGridGen.sb_Focusdd("dd_VTypeId", ParentObj, usrctrlSecondLevel)
        'objGridGen.sb_FocusDDL("txt_BillNo", ParentObj, usrctrlSecondLevel)
        'objGridGen.sbSelectMaxUomScale("SessPayment", usrctrThirdLevel)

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
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim txtBillNoID As HiddenField = CType(headerRow.FindControl("txt_BillNoID"), HiddenField)
            Dim txtCurrPayment As TextBox = CType(headerRow.FindControl("txt_CurrPayment"), TextBox)
            Dim hid_total As HiddenField = CType(ParentObj.Parent.FindControl("hid_Total"), HiddenField)
            Dim txt_UnAdjAmt As TextBox = CType(ParentObj.Parent.FindControl("txtUnAdjAmt"), TextBox)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim dtPayment As DataTable = CType(HttpContext.Current.Session("SessPayment" & "_" & GID), DataTable)
            Dim dr() As DataRow
            If dtPayment.Rows.Count > 0 Then
                dr = dtPayment.Select("BillNo_ID=" & txtBillNoID.Value)
                If (dr.Length >= 1) Then
                    Cancel = False
                    lblerrmsg.Text = "Bill - Duplication"
                End If
                hid_total.Value = Val(hid_total.Value) + Val(txtCurrPayment.Text) + dtPayment.Rows(0)("CurrPayment")
            Else
                hid_total.Value = Val(hid_total.Value) + Val(txtCurrPayment.Text)
            End If
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowDelete(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Cancel = True
        Dim dt As DataTable
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        dt = CType(HttpContext.Current.Session("SessPayment" & "_" & GID), DataTable)
        If dt.Rows(intRow)("AllowDeletion") = 1 Then
            Cancel = False
        End If
    End Sub

    Public Sub BeforeRowEdit(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Try
            Cancel = True
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim dtAdhocID As DataTable = CType(HttpContext.Current.Session("SessPayment" & "_" & GID), DataTable)
            objGridGen.sb_FocusTxt("txt_CurrPayment", ParentObj, usrctrlSecondLevel)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowUpdate(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate
        Cancel = True
    End Sub

    Public Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear
        Try
            Cancel = False
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim ddVType As DropDownList
            Dim ddVType_id As HiddenField
            Dim txtBillNoID As HiddenField
            Dim txtBillAmount As TextBox
            Dim txtPrevPayment As TextBox
            Dim txtPrevBalance As TextBox
            Dim txtCurrPayment As TextBox
            Dim txtNewBalance As TextBox
            Dim txtPaymentDetailId As HiddenField
            Dim txtDelFlg As HiddenField
            Dim txtAdjustmentdate As TextBox

            Dim dbac As New DBAccess.DBAccess
            ddVType = CType(headerRow.FindControl("dd_VTypeId"), DropDownList)
            ddVType_id = CType(headerRow.FindControl("dd_VType_Id"), HiddenField)
            Dim txtBillNo As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_BillNo"), Usr_Ctrl_SearchListVer2)
            'txtBillNo = CType(headerRow.FindControl("txt_BillNo"), TextBox)
            txtBillNoID = CType(headerRow.FindControl("txt_BillNoID"), HiddenField)
            txtBillAmount = CType(headerRow.FindControl("txt_BillAmount"), TextBox)
            txtPrevPayment = CType(headerRow.FindControl("txt_PrevPayment"), TextBox)
            txtPrevBalance = CType(headerRow.FindControl("txt_PrevBalance"), TextBox)
            txtCurrPayment = CType(headerRow.FindControl("txt_CurrPayment"), TextBox)
            txtNewBalance = CType(headerRow.FindControl("txt_NewBalance"), TextBox)
            txtPaymentDetailId = CType(headerRow.FindControl("txt_PaymentDetailId"), HiddenField)
            txtAdjustmentdate = CType(headerRow.FindControl("txt_Adjustmentdate"), TextBox)
            txtDelFlg = CType(headerRow.FindControl("txt_DelFlg"), HiddenField)
            ddVType.CssClass = "txtbox"
            ddVType.Enabled = True
            txtBillNo.UsrCtrlText = ""
            txtBillNo.UsrCtrlValue = ""
            txtBillNo.UsrCtrl_AcceptChanges()
            txtBillNoID.Value = "0"
            txtBillAmount.Text = ""
            txtPrevPayment.Text = ""
            txtPrevBalance.Text = ""
            txtCurrPayment.Text = ""
            txtNewBalance.Text = ""
            txtPaymentDetailId.Value = "0"
            txtAdjustmentdate.Text = HttpContext.Current.Session("timeoffset")
            loadDropdown()
            objGridGen.sb_Focusdd("dd_VTypeId", ParentObj, usrctrlSecondLevel)
            'objGridGen.sb_FocusDDL("txt_BillNo", ParentObj, usrctrlSecondLevel)
            'objGridGen.sbSelectMaxUomScale("SessPayment", usrctrThirdLevel)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        Return "SessPayment" & "_" & GID
    End Function

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)

    End Sub

    Public Sub GridFill() Implements ITIdeaGRIDEvents.GridFill
        chktotalamt()
        loadDropdown()
        objGridGen.sb_Focusdd("dd_VTypeId", ParentObj, usrctrlSecondLevel)
        'objGridGen.sb_FocusDDL("txt_BillNo", ParentObj, usrctrlSecondLevel)
        'objGridGen.sbSelectMaxUomScale("SessPayment", usrctrThirdLevel)
    End Sub

    Public Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown

        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim dt As DataTable
        Dim ddVType As DropDownList = CType(headerRow.FindControl("dd_VTypeId"), DropDownList)
        Dim ddVType_ID As HiddenField = CType(headerRow.FindControl("dd_VType_Id"), HiddenField)
        Dim lstACT As New ListItem
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        dt = CType(HttpContext.Current.Session("SessPayment" & "_" & GID), DataTable)

        ddVType.Items.Clear()

        lstACT = New ListItem("PurBill", 1)
        ddVType.Items.Add(lstACT)
        lstACT = New ListItem("PurReceipt", 2)
        ddVType.Items.Add(lstACT)
        ddVType_ID.Value = 1


    End Sub

    Sub chktotalamt()

        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

        Dim hid_total As HiddenField = CType(ParentObj.Parent.FindControl("hid_Total"), HiddenField)
        Dim hid_Gridtotal As HiddenField = CType(ParentObj.Parent.FindControl("hid_Gridtotal"), HiddenField)

        Dim i As Integer
        Dim total As Double
        total = 0
        Dim txtCurrCollected As TextBox = CType(headerRow.FindControl("txt_CurrPayment"), TextBox)
        Dim txtUnJsutAmt As TextBox = CType(ParentObj.Parent.FindControl("txtUnAdjAmt"), TextBox)

        Dim txtAmt As TextBox = CType(ParentObj.Parent.FindControl("txtAmount"), TextBox)
        Dim txtOpeningAmount As TextBox = CType(ParentObj.Parent.FindControl("txtOpeningAmount"), TextBox)
        Dim pnlUnadjAmount As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlUnadjAmount"), UpdatePanel)

        Dim udpOpAmount As UpdatePanel = CType(ParentObj.Parent.FindControl("udpOpAmount"), UpdatePanel)
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        Dim dt As DataTable = CType(HttpContext.Current.Session("SessPayment" & "_" & GID), DataTable)

        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                If Not IsDBNull(dt.Rows(i)("CurrPayment")) Then
                    total = CDbl(total) + CDbl(dt.Rows(i)("CurrPayment"))
                Else
                    total = 0
                End If
            Next
        End If

        If txtAmt.Text = "" Then
            txtAmt.Text = "0"
        End If
        If txtOpeningAmount.Text = "" Then
            txtOpeningAmount.Text = "0"
        End If
        txtUnJsutAmt.Text = Format(CDbl(txtAmt.Text) - (CDbl(txtOpeningAmount.Text) + CDbl(total)), "F")
        hid_total.Value = CDbl(total)
        hid_Gridtotal.Value = CDbl(total)
        pnlUnadjAmount.Update()
        udpOpAmount.Update()
        If txtAmt.Text = "0" Then
            txtAmt.Text = ""
        End If
    End Sub

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol

    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub
End Class
