Imports Microsoft.VisualBasic
Imports System.Data
Public Class Grid_OnBeHalfReceipt
    Implements ITIdeaGRIDEvents
    Dim ds As New DataSet
    Dim dt As New DataTable
    Dim dbac As New DBAccess.DBAccess
    Dim ParentObj As Object
    Dim objSL As Object
    Dim lblerrmsg1 As Label
    Dim usrctrThirdLevel As New UserControl
    Dim usrctrFirstLevel As New UserControl
    Dim usrctrlSecondLevel As New usrctrl_IdeaGridVer21
    Dim lblerrmsg As Label
    Dim objGridGen As New GridGen
    Public Sub sb_LoadItems(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label, ByVal customerid As String)
    End Sub
    Sub sb_AferGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Try
            Dim intAgainst As Integer
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim dbac As New DBAccess.DBAccess
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim dt As DataTable = CType(HttpContext.Current.Session("SessOnBehalfReceipt" + "_" + GID), DataTable)
            Dim dtReceiptGrid As DataTable = CType(HttpContext.Current.Session("SessReceipt" + "_" + GID), DataTable)
            Dim hid_Receiptid As String = HttpContext.Current.Request.QueryString("ID")
            Dim cboAgainst As DropDownList = CType(ParentObj.Parent.FindControl("cboAgainst"), DropDownList)
            Dim txtAmount As TextBox = CType(headerRow.FindControl("txt_Amount"), TextBox)
            txtAmount.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            Dim dvReceiptGrid() As DataRow
            If (hid_Receiptid <> Nothing And hid_Receiptid <> "0" And HttpContext.Current.Session("Receiptflag") <> Nothing) Then
                Dim ds As DataSet
                Dim strParam As String = ""
                strParam = dbac.fn_concat("ReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_Receiptid, 1)
                strParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 0)

                ds = dbac.fn_sp_DataSet("SP_01096_S_Receipts", strParam)
                If Not ds Is Nothing Then
                    If ds.Tables(1).Rows.Count > 0 Then
                        dtReceiptGrid = ds.Tables(1)
                    End If
                    
                    If ds.Tables(2).Rows.Count > 0 Then
                        dt = ds.Tables(2)
                        intAgainst = ds.Tables(0).Rows(0)("Against")
                        chktotalamt()
                        Dim i As Integer
                        Dim bolAllowDelete As Boolean = True
                        Dim arSQL As New ArrayList
                        Dim arData As New ArrayList
                        Dim arTblName As New ArrayList
                        Dim dsOnBeSelDel As New DataSet
                        For i = 0 To dt.Rows.Count - 1
                            strParam = dbac.fn_concat("ReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(i)("ReceiptID"), 1)
                            strParam &= dbac.fn_concat("OtherBranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("OtherBranchID"), 0)
                            arData.Add(strParam)
                            arSQL.Add("SP_02208_S_OnBeReceiptsDelFlg")
                            arTblName.Add("OnBeSelDel" & CStr(i))
                        Next
                        dsOnBeSelDel = dbac.fn_sp_DataSetTblNm(arSQL, arData, arTblName)

                        For i = 0 To dt.Rows.Count - 1
                            dt.Rows(i)("AllowDeletion") = dsOnBeSelDel.Tables("OnBeSelDel" & CStr(i)).Rows(0)("AllSelDelFlg")
                            dt.AcceptChanges()
                        Next

                        HttpContext.Current.Session("SessOnBehalfReceipt" + "_" + GID) = dt
                        usrctrlSecondLevel.GridViewDataBind("SessOnBehalfReceipt" + "_" + GID)
                        chktotalamt()
                        For i = 0 To dt.Rows.Count - 1
                            If dt.Rows(i)("AllowDeletion") = 1 Then
                                bolAllowDelete = False
                                Exit For
                            Else
                                bolAllowDelete = True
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

            If (hid_Receiptid <> "0" And HttpContext.Current.Session("Receiptflag") <> Nothing) Then
                objGridGen.sb_FocusDDL("usrctrl_OtherBranch", ParentObj, usrctrlSecondLevel)
                If intAgainst = 2 Then
                    objGridGen.sb_FocuscboParent("cboAgainst", ParentObj, usrctrlSecondLevel)
                Else
                    dvReceiptGrid = dbac.fn_UpdateDetail_Dt_X(dtReceiptGrid)

                    If dvReceiptGrid.Length >= 1 Then
                        objGridGen.sb_FocusDDLParent("ExecutiveSearch", ParentObj, usrctrlSecondLevel)
                    Else
                        objGridGen.sb_FocusDDLParent("usrctrlCustomer", ParentObj, usrctrlSecondLevel)
                    End If

                End If
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    End Sub
    Sub BeforeRowAdd(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd
        Dim usrctrl As New UserControl
        usrctrl = CType(ParentObj.FindControl("FIFTHLEVEL"), UserControl)
        Dim usrctrl1 As New UserControl
        usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
        Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
        Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
        Dim hid_total As HiddenField = CType(ParentObj.FindControl("hidtotal"), HiddenField)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim TOTALAMT As Double = 0
        hid_total.Value = "0"
        Dim txtOtherBranchID As HiddenField = CType(headerRow.FindControl("txt_OtherBranchID"), HiddenField)
        Dim txtBranchAmount As TextBox = CType(headerRow.FindControl("txt_Amount"), TextBox)
        Dim dt As DataTable = CType(HttpContext.Current.Session("SessOnBehalfReceipt" + "_" + GID), DataTable)
        Dim dritem() As DataRow

        'Umai 29-oct-2014 Avoid duplication
        Dim intIndex As Integer
        If dt.Rows.Count > 0 Then
            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If GVIdeaGrid.Rows(intIndex).Cells(2).Text = txtOtherBranchID.Value Then
                    Cancel = False
                    lblerrmsg.Text = "Branch - Duplication"
                    chktotalamt()
                    hid_total.Value = Val(hid_total.Value) + Val(txtBranchAmount.Text) + dt.Rows(0)("Amount")
                    Exit For
                End If
            Next
        Else
            hid_total.Value = Val(hid_total.Value) + Val(txtBranchAmount.Text)
        End If

        'If dt.Rows.Count > 0 Then
        '    dritem = dt.Select("OtherBranchID=" & txtOtherBranchID.Value)
        '    If (dritem.Length >= 1) Then
        '        Cancel = False
        '        lblerrmsg.Text = "Branch - Duplication"
        '        chktotalamt()
        '    End If

        '    hid_total.Value = Val(hid_total.Value) + Val(txtBranchAmount.Text) + dt.Rows(0)("Amount")
        '    'TOTALAMT = Val(hid_total) + Val(txtCurrCollected.Text) + dt.Rows(0)("CurrCollected")
        '    'hid_total.Value = TOTALAMT.ToString
        'Else
        '    hid_total.Value = Val(hid_total.Value) + Val(txtBranchAmount.Text)
        'End If

    End Sub
    'Sub BeforeRowEdit(ByVal intRow As Int16, ByRef Cancel As Boolean, ByVal lblerrmsg As Label)
    '   Try
    '    Cancel = True

    '    '    Dim GVIdeaGrid As GridView
    '    Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
    '    GVIdeaGrid = CType(headerRow.FindControl("GV_IdeaGrid"), GridView)


    '    Dim hidRightsRate As HiddenField
    '    Dim txt_Rate As TextBox
    '    Dim amdvc As Object
    '    amdvc = ParentObj.Parent.FindControl("AMDVC")
    '    hidRightsRate = amdvc.FindControl("hid_Rate")
    '    txt_Rate = CType(headerRow.FindControl("txt_Rate"), TextBox)

    '    If (hidRightsRate.Value.ToLower = "y") Then
    '    Else
    '        txt_Rate.Attributes.Remove("disabled")
    '        txt_Rate.Attributes.Add("disabled", True)
    '    End If


    '    Catch ex As Exception
    '        lblerrmsg.Text = ex.Message
    '    End Try
    'End Sub

    Sub chktotalamt()
        Dim usrctrl As New UserControl
        usrctrl = CType(ParentObj.FindControl("FIFTHLEVEL"), UserControl)
        Dim usrctrl1 As New UserControl
        usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
        Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
        Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)

        ' ByVal GVIdeaGrid As GridView, ByVal hid_total As HiddenField
        'Dim hid_total As HiddenField = CType(usrctrThirdLevel.FindControl("hidtotal"), HiddenField)
        Dim hid_total As HiddenField = CType(ParentObj.FindControl("hidtotal"), HiddenField)
        Dim hid_OnBeGridtot As HiddenField = CType(ParentObj.FindControl("hid_OnBeGridtot"), HiddenField)
        Dim txtOpeningAmount As TextBox = CType(ParentObj.FindControl("txtOpeningAmount"), TextBox)
        Dim udpOpAmount As UpdatePanel = CType(ParentObj.FindControl("udpOpAmount"), UpdatePanel)
        Dim hid_Gridtotal As HiddenField = CType(ParentObj.Parent.FindControl("hid_Gridtotal"), HiddenField)
        Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim i As Integer
        Dim total As String
        total = "0"
        Dim txtBranchAmount As TextBox = CType(headerRow.FindControl("txt_Amount"), TextBox)
        Dim txtUnJsutAmt As TextBox = CType(ParentObj.Parent.FindControl("txtUnAdjAmt"), TextBox)

        Dim txtAmt As TextBox = CType(ParentObj.Parent.FindControl("txtAmount"), TextBox)

        Dim pnlUnAdjAmount As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlUnAdjAmount"), UpdatePanel)
        Dim cboAgainst As DropDownList = CType(ParentObj.Parent.FindControl("cboAgainst"), DropDownList)
        Dim dtOnBehalf As DataTable = CType(HttpContext.Current.Session("SessOnBehalfReceipt" + "_" + GID), DataTable)
        Dim dt As DataTable = CType(HttpContext.Current.Session("SessReceipt" + "_" + GID), DataTable)

        If dtOnBehalf.Rows.Count > 0 Then
            For i = 0 To dtOnBehalf.Rows.Count - 1
                If Not IsDBNull(dtOnBehalf.Rows(i)("Amount")) Then
                    total = CDbl(total) + CDbl(dtOnBehalf.Rows(i)("Amount"))
                Else
                    total = total + 0
                End If
            Next
        End If

        If hid_OnBeGridtot.Value = "" Then
            hid_OnBeGridtot.Value = "0"
        End If
        'If total > 0 Then
        hid_OnBeGridtot.Value = CDbl(total)
        ' End If

        udpOpAmount.Update()
        If txtAmt.Text = "" Then
            txtAmt.Text = "0"
        End If
        If txtOpeningAmount.Text = "" Then
            txtOpeningAmount.Text = "0"
        End If

        If hid_total.Value = "" Then
            hid_total.Value = "0"
        End If

        If hid_OnBeGridtot.Value = "" Then
            hid_OnBeGridtot.Value = 0
        End If

        If hid_Gridtotal.Value = "" Then
            hid_Gridtotal.Value = "0"
        End If

        If cboAgainst.SelectedValue = "2" And hid_total.Value = "0" And hid_OnBeGridtot.Value = "0" Then
            txtUnJsutAmt.Text = Format(CDbl(txtAmt.Text), "F")
        Else
            If (hid_total.Value <> "") Then
                txtUnJsutAmt.Text = Format(CDbl(txtAmt.Text) - (CDbl(hid_Gridtotal.Value) + CDbl(hid_OnBeGridtot.Value)), "F")
            End If

        End If

        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                If Not IsDBNull(dt.Rows(i)("CurrCollected")) Then
                    total = CDbl(total) + CDbl(dt.Rows(i)("CurrCollected"))
                Else
                    total = total + 0
                End If
            Next
        End If



        ' txtUnJsutAmt.Text = Format(CDbl(txtAmt.Text) - (CDbl(total) + CDbl(txtOpeningAmount.Text)), "F")
        hid_total.Value = CDbl(total)
        pnlUnAdjAmount.Update()
        If txtAmt.Text = "0" Then
            txtAmt.Text = ""
        End If
        '   txtUnJsutAmt.Attributes.Add("OnChange", "return fn_Unadjst();")
    End Sub

    Public Sub AfterColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate

    End Sub



    Public Sub AfterRowAdd(ByVal intRowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowAdd

        objGridGen.sb_FocusDDL("usrctrl_OtherBranch", ParentObj, usrctrlSecondLevel)
        '   objGridGen.sbSelectMaxUomScale("SessOnBehalfReceipt", usrctrThirdLevel)
        chktotalamt()
    End Sub

    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        objGridGen.sb_FocusDDL("usrctrl_OtherBranch", ParentObj, usrctrlSecondLevel)
        '  objGridGen.sbSelectMaxUomScale("SessOnBehalfReceipt", usrctrThirdLevel)
        chktotalamt()
    End Sub

    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit

    End Sub

    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate

        objGridGen.sb_FocusDDL("usrctrl_OtherBranch", ParentObj, usrctrlSecondLevel)
        '  objGridGen.sbSelectMaxUomScale("SessOnBehalfReceipt", usrctrThirdLevel)
    End Sub

    Public Sub BeforeColumnEdit(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit

    End Sub

    Public Sub BeforeColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate

    End Sub



    Public Sub BeforeRowDelete(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Dim usrctrl As New UserControl
        usrctrl = CType(ParentObj.FindControl("FIFTHLEVEL"), UserControl)
        Dim usrctrl1 As New UserControl
        Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
        Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
        Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
        Dim dt As DataTable = CType(HttpContext.Current.Session("SessOnBehalfReceipt" + "_" + GID), DataTable)
        If CInt(dt.Rows(intRow)("AllowDeletion")) >= 1 Then
            lblerrmsg.Text = dt.Rows(intRow)("OtherBranch") & " : " & "cannot be removed, already referred"
            Cancel = False
        Else
            Cancel = True
            objGridGen.sb_FocusDDL("usrctrl_OtherBranch", ParentObj, usrctrlSecondLevel)
        End If
    End Sub

    Public Sub BeforeRowEdit(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Try
            Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            'ControlClear(Cancel = True)
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("FIFTHLEVEL"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim dt As DataTable = CType(HttpContext.Current.Session("SessOnBehalfReceipt" + "_" + GID), DataTable)

            If CInt(dt.Rows(intRow)("AllowDeletion")) >= 1 Then
                lblerrmsg.Text = dt.Rows(intRow)("OtherBranch") & " : " & "cannot be Selected, already referred"
                Cancel = False
            Else
                Cancel = True
                Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
                Dim txtAmount As TextBox = CType(headerRow.FindControl("txt_Amount"), TextBox)
                txtAmount.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
                Dim hid_total As HiddenField = CType(ParentObj.FindControl("hidtotal"), HiddenField)
                Dim pnlUnAdjAmount As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlUnAdjAmount"), UpdatePanel)
                hid_total.Value = CDbl(hid_total.Value) - CDbl(dt.Rows(intRow)("Amount"))
                pnlUnAdjAmount.Update()
                objGridGen.sb_FocusTxt("txt_Amount", ParentObj, usrctrlSecondLevel)
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
        
    End Sub

    Public Sub BeforeRowUpdate(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate

    End Sub

    Public Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear
        Cancel = True
        objGridGen.sb_FocusDDL("usrctrl_OtherBranch", ParentObj, usrctrlSecondLevel)
        chktotalamt()
    End Sub

    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Return "SessOnBehalfReceipt" + "_" + GID
    End Function

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("FIFTHLEVEL"), UserControl)
        usrctrFirstLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
    End Sub

    Public Sub GridFill() Implements ITIdeaGRIDEvents.GridFill
        chktotalamt()
        objGridGen.sb_FocusDDL("usrctrl_OtherBranch", ParentObj, usrctrlSecondLevel)
    End Sub

    Public Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown

    End Sub

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol

    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub
End Class
