Imports Microsoft.VisualBasic
Imports System.Object
Imports System.Data

Public Class Grid_StockModificationSerialNo
    Implements ITIdeaSerialNoEvents
    Dim dt As New DataTable
    Dim objGridGen As New GridGen
    Dim ParentObj As System.Web.UI.Control
    Dim usrctrThirdLevel As New UserControl
    Dim usrctrlSecondLevel As New usrctrl_IdeaGridVer21
    Shared serialInvSummDelFlag As String

    Public Sub grdSerialNo_RowCommand() Implements ITIdeaSerialNoEvents.grdSerialNo_RowCommand

        Dim lblQtyErrMsg As Label = CType(Me.ParentObj.FindControl("lblQtyErrMsg"), Label)
        Dim M_lblQtyErrMsg As Label = CType(Me.ParentObj.FindControl("M_lblQtyErrMsg"), Label)
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim grdSerialNo As GridView = CType(Me.ParentObj.FindControl("grdSerialNo"), GridView)
        Dim HidPODetailID As HiddenField = CType(Me.ParentObj.FindControl("HidPODetailID"), HiddenField)
        Dim HidItemID As HiddenField = CType(Me.ParentObj.FindControl("HidItemID"), HiddenField)
        Dim HidSerialType As HiddenField = CType(Me.ParentObj.FindControl("HidSerialType"), HiddenField)
        Dim HidPartNumber As HiddenField = CType(Me.ParentObj.FindControl("HidPartNumber"), HiddenField)

        Dim Hid_SNoType As HiddenField = CType(Me.ParentObj.FindControl("Hid_SNoType"), HiddenField)
        Dim M_grdSerialNo As GridView = CType(Me.ParentObj.FindControl("M_grdSerialNo"), GridView)
        Dim M_pnlSerialNo As Panel = CType(Me.ParentObj.FindControl("M_pnlSerialNo"), Panel)
        Dim M_upnlSerialNo As UpdatePanel = CType(Me.ParentObj.FindControl("M_upnlSerialNo"), UpdatePanel)


        Dim bolNewRowFlag As Boolean

        Try
            Dim inti As Integer
            Dim dtSerialNo As New DataTable
            Dim dr As DataRow
            Dim intIndex As Integer

            If Hid_SNoType.Value = 1 Then
                dtSerialNo = CType(HttpContext.Current.Session("DT_STModificationSerialNo_Minus" + "_" + GID), System.Data.DataTable)
                For intIndex = 0 To dtSerialNo.Rows.Count - 1
                    If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") <> "D" Then
                        Dim txtQuantity As TextBox = CType(M_grdSerialNo.Rows(intIndex).FindControl("M_txtQuantity"), TextBox)
                        Dim HidQuantity As TextBox = CType(M_grdSerialNo.Rows(intIndex).FindControl("M_HidQuantity"), TextBox)
                        Dim txtSerialNo As TextBox = CType(M_grdSerialNo.Rows(intIndex).FindControl("M_txtSerialNo"), TextBox)
                        Dim txtEHSerialID As TextBox = CType(M_grdSerialNo.Rows(intIndex).FindControl("txtEHSerialID"), TextBox)
                        dtSerialNo.Rows(intIndex)("VoucherSerialID") = M_grdSerialNo.Rows(intIndex).Cells(0).Text
                        dtSerialNo.Rows(intIndex)("VoucherDetailID") = M_grdSerialNo.Rows(intIndex).Cells(1).Text
                        dtSerialNo.Rows(intIndex)("VoucherID") = M_grdSerialNo.Rows(intIndex).Cells(2).Text
                        dtSerialNo.Rows(intIndex)("VoucherLineID") = M_grdSerialNo.Rows(intIndex).Cells(3).Text
                        dtSerialNo.Rows(intIndex)("ItemID") = M_grdSerialNo.Rows(intIndex).Cells(4).Text
                        dtSerialNo.Rows(intIndex)("SerialNo") = txtSerialNo.Text
                        dtSerialNo.Rows(intIndex)("Quantity") = txtQuantity.Text
                        dtSerialNo.Rows(intIndex)("EHSerialID") = txtEHSerialID.Text
                        dtSerialNo.Rows(intIndex)("HSerialID") = M_grdSerialNo.Rows(intIndex).Cells(9).Text
                        dtSerialNo.Rows(intIndex)("SNO_Type") = M_grdSerialNo.Rows(intIndex).Cells(10).Text
                        dtSerialNo.Rows(intIndex)("AllowDeletion") = M_grdSerialNo.Rows(intIndex).Cells(11).Text
                        dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = M_grdSerialNo.Rows(intIndex).Cells(12).Text
                        dtSerialNo.Rows(intIndex)("HidQuantity") = HidQuantity.Text
                        dtSerialNo.Rows(intIndex)("PartNumber") = M_grdSerialNo.Rows(intIndex).Cells(14).Text
                    End If
                Next

                If Not HttpContext.Current.Session("DT_STModificationSerialNo_Minus" + "_" + GID) Is Nothing Then
                    dr = dtSerialNo.NewRow
                    dr("VoucherSerialID") = "0"
                    dr("VoucherDetailID") = HidPODetailID.Value
                    dr("VoucherID") = dtSerialNo.Rows(0)("VoucherID")
                    dr("VoucherLineID") = dtSerialNo.Rows(0)("VoucherLineID")
                    dr("ItemID") = HidItemID.Value
                    dr("PartNumber") = HidPartNumber.Value
                    dr("SerialNo") = ""
                    If CInt(HidSerialType.Value) = 1 Then
                        dr("Quantity") = "1"
                        dr("HidQuantity") = "1"
                    Else
                        dr("Quantity") = ""
                        dr("HidQuantity") = ""
                    End If
                    dr("EHSerialID") = "0"
                    dr("HSerialID") = "0"
                    dr("SNO_Type") = "1"
                    dr("AllowDeletion") = "0"
                    dr("ICURRENT_AMD") = "I"
                    dtSerialNo.Rows.Add(dr)
                    dtSerialNo.AcceptChanges()
                    HttpContext.Current.Session("DT_STModificationSerialNo_Minus" + "_" + GID) = dtSerialNo
                    dtSerialNo.AcceptChanges()
                    M_grdSerialNo.DataSource = dtSerialNo
                    M_grdSerialNo.DataBind()

                    For inti = 0 To M_grdSerialNo.Rows.Count - 1
                        Dim txtQuantity As TextBox = CType(M_grdSerialNo.Rows(inti).FindControl("M_txtQuantity"), TextBox)
                        Dim HidQuantity As TextBox = CType(M_grdSerialNo.Rows(inti).FindControl("M_HidQuantity"), TextBox)
                        Dim txtSerialNo As TextBox = CType(M_grdSerialNo.Rows(inti).FindControl("M_txtSerialNo"), TextBox)
                        Dim UsrCtrlSerialNo As Usr_Ctrl_SearchListVer2 = CType(M_grdSerialNo.Rows(inti).FindControl("UsrCtrlSerialNo"), Usr_Ctrl_SearchListVer2)
                        Dim txtSerialNoList As TextBox = CType(UsrCtrlSerialNo.FindControl("txtsearch"), TextBox)
                        Dim txtEHSerialID As TextBox = CType(M_grdSerialNo.Rows(inti).FindControl("txtEHSerialID"), TextBox)

                        If Not IsDBNull(dtSerialNo.Rows(inti)("Quantity")) Then
                            txtQuantity.Text = dtSerialNo.Rows(inti)("Quantity")
                            HidQuantity.Text = dtSerialNo.Rows(inti)("HidQuantity")
                            txtSerialNo.Text = dtSerialNo.Rows(inti)("SerialNo")
                            txtEHSerialID.Text = dtSerialNo.Rows(inti)("EHSerialID")

                            UsrCtrlSerialNo.UsrCtrlText = dtSerialNo.Rows(inti)("SerialNo")
                            UsrCtrlSerialNo.UsrCtrlValue = dtSerialNo.Rows(inti)("EHSerialID")

                            If CInt(dtSerialNo.Rows(inti)("HSerialID")) > 0 Then
                                UsrCtrlSerialNo.UsrCtrlEnabled = False
                            ElseIf M_grdSerialNo.Rows(inti).Cells(12).Text <> "I" Then
                                UsrCtrlSerialNo.UsrCtrlEnabled = False
                            End If
                            UsrCtrlSerialNo.UsrCtrl_AcceptChanges()

                            If CInt(HidSerialType.Value) <> 3 Then
                                txtQuantity.Enabled = False
                            End If
                        End If
                    Next
                End If
            Else
                dtSerialNo = CType(HttpContext.Current.Session("DT_STModificationSerialNo" + "_" + GID), System.Data.DataTable)
                For intIndex = 0 To dtSerialNo.Rows.Count - 1
                    If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") <> "D" Then
                        Dim txtQuantity As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("txtQuantity"), TextBox)
                        Dim HidQuantity As TextBox = CType(grdSerialNo.Rows(inti).FindControl("HidQuantity"), TextBox)
                        Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("txtSerialNo"), TextBox)
                        dtSerialNo.Rows(intIndex)("VoucherSerialID") = grdSerialNo.Rows(intIndex).Cells(0).Text
                        dtSerialNo.Rows(intIndex)("VoucherDetailID") = grdSerialNo.Rows(intIndex).Cells(1).Text
                        dtSerialNo.Rows(intIndex)("VoucherID") = grdSerialNo.Rows(intIndex).Cells(2).Text
                        dtSerialNo.Rows(intIndex)("VoucherLineID") = grdSerialNo.Rows(intIndex).Cells(3).Text
                        dtSerialNo.Rows(intIndex)("ItemID") = grdSerialNo.Rows(intIndex).Cells(4).Text
                        dtSerialNo.Rows(intIndex)("SerialNo") = Trim(txtSerialNo.Text)
                        dtSerialNo.Rows(intIndex)("Quantity") = txtQuantity.Text
                        dtSerialNo.Rows(intIndex)("HidQuantity") = HidQuantity.Text
                        dtSerialNo.Rows(intIndex)("HSerialID") = grdSerialNo.Rows(intIndex).Cells(7).Text
                        dtSerialNo.Rows(intIndex)("SNO_Type") = grdSerialNo.Rows(intIndex).Cells(8).Text
                        dtSerialNo.Rows(intIndex)("AllowDeletion") = grdSerialNo.Rows(intIndex).Cells(9).Text
                        dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = grdSerialNo.Rows(intIndex).Cells(10).Text
                        dtSerialNo.Rows(intIndex)("PartNumber") = grdSerialNo.Rows(intIndex).Cells(12).Text
                        bolNewRowFlag = True

                        If txtSerialNo.Text = "" Then
                            lblQtyErrMsg.Text = "SerialNo should not be Emty"
                            Exit Sub
                        Else
                            lblQtyErrMsg.Text = ""
                        End If
                    End If
                Next


                If Not HttpContext.Current.Session("DT_STModificationSerialNo" + "_" + GID) Is Nothing Then
                    dr = dtSerialNo.NewRow
                    dr("VoucherSerialID") = "0"
                    dr("VoucherDetailID") = HidPODetailID.Value
                    dr("VoucherID") = dtSerialNo.Rows(0)("VoucherID")
                    dr("VoucherLineID") = dtSerialNo.Rows(0)("VoucherLineID")
                    dr("ItemID") = HidItemID.Value
                    dr("PartNumber") = HidPartNumber.Value
                    dr("SerialNo") = ""
                    If CInt(HidSerialType.Value) = 1 Then
                        dr("Quantity") = "1"
                        dr("HidQuantity") = "1"
                    Else
                        dr("Quantity") = ""
                        dr("HidQuantity") = ""
                    End If

                    dr("HSerialID") = "0"
                    dr("SNO_Type") = "0"
                    dr("AllowDeletion") = "0"
                    dr("ICURRENT_AMD") = "I"
                    dtSerialNo.Rows.Add(dr)
                    dtSerialNo.AcceptChanges()
                    HttpContext.Current.Session("DT_STModificationSerialNo" + "_" + GID) = dtSerialNo
                    dtSerialNo.AcceptChanges()
                    grdSerialNo.DataSource = dtSerialNo
                    grdSerialNo.DataBind()


                    For inti = 0 To grdSerialNo.Rows.Count - 1
                        Dim txtQuantity As TextBox = CType(grdSerialNo.Rows(inti).FindControl("txtQuantity"), TextBox)
                        Dim HidQuantity As TextBox = CType(grdSerialNo.Rows(inti).FindControl("HidQuantity"), TextBox)
                        Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(inti).FindControl("txtSerialNo"), TextBox)
                        Dim lngVoucherSerialID As Long = grdSerialNo.Rows(inti).Cells(0).Text
                        If Not IsDBNull(dtSerialNo.Rows(inti)("Quantity")) Then
                            txtQuantity.Text = dtSerialNo.Rows(inti)("Quantity")
                            HidQuantity.Text = dtSerialNo.Rows(inti)("HidQuantity")
                            txtSerialNo.Text = dtSerialNo.Rows(inti)("SerialNo")
                            If CInt(HidSerialType.Value) = 1 Then
                                txtQuantity.Enabled = False
                            End If
                        End If

                        ' ''If Val(lngVoucherSerialID) <> 0 Then
                        ' ''    txtSerialNo.Enabled = False
                        ' ''Else
                        ' ''    txtSerialNo.Enabled = True
                        ' ''End If


                        If grdSerialNo.Rows(inti).Cells(10).Text = "I" Then
                            txtSerialNo.Enabled = True
                        Else
                            txtSerialNo.Enabled = False
                        End If

                        ' ''If grdSerialNo.Rows(inti).Cells(9).Text = "I" And txtQuantity.Text = "" Then
                        ' ''    txtSerialNo.Enabled = True
                        ' ''ElseIf (Not HttpContext.Current.Session("purreceipttflag") Is Nothing) Then
                        ' ''    txtSerialNo.Enabled = True
                        ' ''ElseIf ((bolNewRowFlag = False And CInt(HidSerialType.Value) = 1) Or txtSerialNo.Text = "") Then
                        ' ''    txtSerialNo.Enabled = True
                        ' ''ElseIf bolNewRowFlag = True Then
                        ' ''    txtSerialNo.Enabled = False
                        ' ''End If

                    Next
                End If
            End If
            HideCol()
        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub

    Public Sub sb_GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaSerialNoEvents.sb_GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
    End Sub

    Public Sub sb_grdSerialNo_RowDeleting(ByVal intind As Integer) Implements ITIdeaSerialNoEvents.sb_grdSerialNo_RowDeleting
        Dim lblQtyErrMsg As Label = CType(Me.ParentObj.FindControl("lblQtyErrMsg"), Label)
        Dim M_lblQtyErrMsg As Label = CType(Me.ParentObj.FindControl("M_lblQtyErrMsg"), Label)
        Dim hidOtherDelete As HtmlInputHidden = CType(Me.ParentObj.FindControl("hidOtherDelete"), HtmlInputHidden)
        Dim upnlSerialNo As UpdatePanel = CType(Me.ParentObj.FindControl("upnlSerialNo"), UpdatePanel)
        Dim grdSerialNo As GridView = CType(Me.ParentObj.FindControl("grdSerialNo"), GridView)
        Dim HidSerialType As HiddenField = CType(Me.ParentObj.FindControl("HidSerialType"), HiddenField)

        Dim Hid_SNoType As HiddenField = CType(Me.ParentObj.FindControl("Hid_SNoType"), HiddenField)
        Dim M_grdSerialNo As GridView = CType(Me.ParentObj.FindControl("M_grdSerialNo"), GridView)
        Dim M_pnlSerialNo As Panel = CType(Me.ParentObj.FindControl("M_pnlSerialNo"), Panel)
        Dim M_upnlSerialNo As UpdatePanel = CType(Me.ParentObj.FindControl("M_upnlSerialNo"), UpdatePanel)
        Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim serialPRecSummDelFlag As String = ""

        Try
            Dim inti, intIndex As Integer
            Dim dtSno As New DataTable

            If Hid_SNoType.Value = 1 Then
                dt = CType(HttpContext.Current.Session("DT_STModificationSerialNo_Minus" + "_" + GID), System.Data.DataTable)

                For intIndex = 0 To dt.Rows.Count - 1
                    If dt.Rows(intIndex)("ICURRENT_AMD") <> "D" Then
                        Dim txtQuantity As TextBox = CType(M_grdSerialNo.Rows(intIndex).FindControl("M_txtQuantity"), TextBox)
                        Dim HidQuantity As TextBox = CType(M_grdSerialNo.Rows(intIndex).FindControl("M_HidQuantity"), TextBox)
                        Dim txtSerialNo As TextBox = CType(M_grdSerialNo.Rows(intIndex).FindControl("M_txtSerialNo"), TextBox)
                        Dim txtEHSerialID As TextBox = CType(M_grdSerialNo.Rows(intIndex).FindControl("txtEHSerialID"), TextBox)
                        dt.Rows(intIndex)("VoucherSerialID") = M_grdSerialNo.Rows(intIndex).Cells(0).Text
                        dt.Rows(intIndex)("VoucherDetailID") = M_grdSerialNo.Rows(intIndex).Cells(1).Text
                        dt.Rows(intIndex)("VoucherID") = M_grdSerialNo.Rows(intIndex).Cells(2).Text
                        dt.Rows(intIndex)("VoucherLineID") = M_grdSerialNo.Rows(intIndex).Cells(3).Text
                        dt.Rows(intIndex)("ItemID") = M_grdSerialNo.Rows(intIndex).Cells(4).Text
                        dt.Rows(intIndex)("SerialNo") = txtSerialNo.Text
                        dt.Rows(intIndex)("Quantity") = txtQuantity.Text
                        dt.Rows(intIndex)("EHSerialID") = txtEHSerialID.Text
                        dt.Rows(intIndex)("HSerialID") = M_grdSerialNo.Rows(intIndex).Cells(9).Text
                        dt.Rows(inti)("SNO_Type") = M_grdSerialNo.Rows(inti).Cells(10).Text
                        dt.Rows(inti)("AllowDeletion") = M_grdSerialNo.Rows(inti).Cells(11).Text
                        dt.Rows(intIndex)("ICURRENT_AMD") = M_grdSerialNo.Rows(intIndex).Cells(12).Text
                        dt.Rows(intIndex)("HidQuantity") = HidQuantity.Text
                        dt.Rows(intIndex)("PartNumber") = M_grdSerialNo.Rows(intIndex).Cells(14).Text
                    End If
                Next

                dt.AcceptChanges()
                HttpContext.Current.Session("DT_STModificationSerialNo_Minus" + "_" + GID) = dt
                dt.AcceptChanges()

                ' ''If Not HttpContext.Current.Session("DT_STModificationSerialNoID") Is Nothing Then
                ' ''    hidOtherDelete.Value = HttpContext.Current.Session("DT_STModificationSerialNoID")
                ' ''End If

                If dt.Rows(intind)("AllowDeletion") = 1 Then
                    M_lblQtyErrMsg.Text = "Cannot Delete this SerialNO"
                    M_upnlSerialNo.Update()
                Else

                    ' ''If dt.Rows(intind)("VoucherSerialID") <> 0 Then
                    ' ''    If hidOtherDelete.Value = "" Then
                    ' ''        hidOtherDelete.Value = CType(dt.Rows(intind)("HSerialID"), String)
                    ' ''    Else
                    ' ''        hidOtherDelete.Value &= "," & CType(dt.Rows(intind)("HSerialID"), String)
                    ' ''    End If
                    ' ''    'hidOtherDelete.Value += CType(dt.Rows(intind)("VoucherSerialID"), String) & ","
                    ' ''    HttpContext.Current.Session("DT_STModificationSerialNoID") = hidOtherDelete.Value
                    ' ''End If


                    Dim strdcSummFlag As String
                    strdcSummFlag = HttpContext.Current.Session("STModificationSummaryDelFlag" + "_" + GID)

                    If strdcSummFlag = "" Then
                        strdcSummFlag = dt.Rows(intind)("EHSerialID") 'dt.Rows(intind)("VoucherDetailID") & "," & dt.Rows(intind)("ItemID") & "," & dt.Rows(intind)("HSerialID")
                    Else
                        strdcSummFlag = strdcSummFlag & "," & dt.Rows(intind)("EHSerialID")
                    End If

                    HttpContext.Current.Session("STModificationSummaryDelFlag" + "_" + GID) = strdcSummFlag

                    dt.Rows(intind).Delete()
                    dt.AcceptChanges()
                    HttpContext.Current.Session("DT_STModificationSerialNo_Minus" + "_" + GID) = dt
                    M_grdSerialNo.DataSource = dt
                    M_grdSerialNo.DataBind()
                End If

                For inti = 0 To M_grdSerialNo.Rows.Count - 1
                    Dim txtQuantity As TextBox = CType(M_grdSerialNo.Rows(inti).FindControl("M_txtQuantity"), TextBox)
                    Dim HidQuantity As TextBox = CType(M_grdSerialNo.Rows(inti).FindControl("M_HidQuantity"), TextBox)
                    Dim txtSerialNo As TextBox = CType(M_grdSerialNo.Rows(inti).FindControl("M_txtSerialNo"), TextBox)
                    Dim txtEHSerialID As TextBox = CType(M_grdSerialNo.Rows(inti).FindControl("txtEHSerialID"), TextBox)
                    Dim UsrCtrlSerialNo As Usr_Ctrl_SearchListVer2 = CType(M_grdSerialNo.Rows(inti).FindControl("UsrCtrlSerialNo"), Usr_Ctrl_SearchListVer2)

                    If Not IsDBNull(dt.Rows(inti)("Quantity")) Then
                        txtQuantity.Text = dt.Rows(inti)("Quantity")
                        HidQuantity.Text = dt.Rows(inti)("HidQuantity")
                        txtSerialNo.Text = dt.Rows(inti)("SerialNo")
                        txtEHSerialID.Text = dt.Rows(inti)("EHSerialID")

                        UsrCtrlSerialNo.UsrCtrlText = dt.Rows(inti)("SerialNo")
                        UsrCtrlSerialNo.UsrCtrlValue = dt.Rows(inti)("EHSerialID")

                        If CInt(dt.Rows(inti)("HSerialID")) > 0 Then
                            UsrCtrlSerialNo.UsrCtrlEnabled = False
                        ElseIf M_grdSerialNo.Rows(inti).Cells(12).Text <> "I" Then
                            UsrCtrlSerialNo.UsrCtrlEnabled = False
                        End If
                        UsrCtrlSerialNo.UsrCtrl_AcceptChanges()

                        If CInt(HidSerialType.Value) <> 3 Then
                            txtQuantity.Enabled = False
                        End If
                    End If
                Next

            Else
                dt = CType(HttpContext.Current.Session("DT_STModificationSerialNo" + "_" + GID), System.Data.DataTable)

                For inti = 0 To dt.Rows.Count - 1
                    If dt.Rows(inti)("ICURRENT_AMD") <> "D" Then
                        Dim txtQuantity As TextBox = CType(grdSerialNo.Rows(inti).FindControl("txtQuantity"), TextBox)
                        Dim HidQuantity As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("HidQuantity"), TextBox)
                        Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(inti).FindControl("txtSerialNo"), TextBox)
                        dt.Rows(inti)("VoucherSerialID") = grdSerialNo.Rows(inti).Cells(0).Text
                        dt.Rows(inti)("VoucherDetailID") = grdSerialNo.Rows(inti).Cells(1).Text
                        dt.Rows(inti)("VoucherID") = grdSerialNo.Rows(inti).Cells(2).Text
                        dt.Rows(inti)("VoucherLineID") = grdSerialNo.Rows(inti).Cells(3).Text
                        dt.Rows(inti)("ItemID") = grdSerialNo.Rows(inti).Cells(4).Text
                        dt.Rows(inti)("SerialNo") = Trim(txtSerialNo.Text)
                        dt.Rows(inti)("Quantity") = txtQuantity.Text
                        dt.Rows(inti)("HidQuantity") = HidQuantity.Text
                        dt.Rows(inti)("HSerialID") = grdSerialNo.Rows(inti).Cells(7).Text
                        dt.Rows(inti)("SNO_Type") = grdSerialNo.Rows(inti).Cells(8).Text
                        dt.Rows(inti)("AllowDeletion") = grdSerialNo.Rows(inti).Cells(9).Text
                        dt.Rows(inti)("ICURRENT_AMD") = grdSerialNo.Rows(inti).Cells(10).Text
                        dt.Rows(inti)("PartNumber") = grdSerialNo.Rows(inti).Cells(12).Text
                    End If
                Next
                dt.AcceptChanges()
                HttpContext.Current.Session("DT_STModificationSerialNo" + "_" + GID) = dt
                dt.AcceptChanges()

                If Not HttpContext.Current.Session("DT_STModificationSerialNoID" + "_" + GID) Is Nothing Then
                    hidOtherDelete.Value = HttpContext.Current.Session("DT_STModificationSerialNoID" + "_" + GID)
                End If

                If Not HttpContext.Current.Session("STModificationSummaryDelFlag" + "_" + GID) Is Nothing Then
                    serialPRecSummDelFlag = HttpContext.Current.Session("STModificationSummaryDelFlag" + "_" + GID)
                Else
                    serialPRecSummDelFlag = ""
                End If

                If dt.Rows(intind)("AllowDeletion") = 1 Then
                    lblQtyErrMsg.Text = "Cannot Delete, Already referred"
                    upnlSerialNo.Update()
                Else
                    lblQtyErrMsg.Text = ""
                    upnlSerialNo.Update()

                    If dt.Rows(intind)("VoucherSerialID") <> 0 Then

                        If hidOtherDelete.Value = "" Then
                            hidOtherDelete.Value = CType(dt.Rows(intind)("HSerialID"), String)
                        Else
                            hidOtherDelete.Value &= "," & CType(dt.Rows(intind)("HSerialID"), String)
                        End If
                        HttpContext.Current.Session("DT_STModificationSerialNoID" + "_" + GID) = hidOtherDelete.Value
                    End If

                    ' ''If serialPRecSummDelFlag = "" Then
                    ' ''    serialPRecSummDelFlag = dt.Rows(intind)("SerialNo").ToString  'dt.Rows(intind)("VoucherDetailID") & "," & dt.Rows(intind)("ItemID") & "," & dt.Rows(intind)("HSerialID")
                    ' ''Else
                    ' ''    serialPRecSummDelFlag = serialPRecSummDelFlag & "," & dt.Rows(intind)("SerialNo").ToString
                    ' ''End If

                    Dim strPRSummFlag As String = ""
                    strPRSummFlag = HttpContext.Current.Session("STModificationSummaryDelFlag" + "_" + GID)

                    If strPRSummFlag = "" Then
                        strPRSummFlag = dt.Rows(intind)("SerialNo").ToString  'dt.Rows(intind)("VoucherDetailID") & "," & dt.Rows(intind)("ItemID") & "," & dt.Rows(intind)("HSerialID")
                    Else
                        strPRSummFlag = strPRSummFlag & "," & dt.Rows(intind)("SerialNo").ToString
                    End If

                    HttpContext.Current.Session("STModificationSummaryDelFlag" + "_" + GID) = strPRSummFlag

                    dt.Rows(intind).Delete()
                    dt.AcceptChanges()
                    HttpContext.Current.Session("DT_STModificationSerialNo" + "_" + GID) = dt
                    grdSerialNo.DataSource = dt
                    grdSerialNo.DataBind()
                End If

                If HttpContext.Current.Session("STModificationSummaryDelFlag" + "_" + GID) Is Nothing Then
                    HttpContext.Current.Session("DT_STModificationSerialNoID" + "_" + GID) = Nothing
                End If

                For inti = 0 To grdSerialNo.Rows.Count - 1
                    Dim txtQuantity As TextBox = CType(grdSerialNo.Rows(inti).FindControl("txtQuantity"), TextBox)
                    Dim HidQuantity As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("HidQuantity"), TextBox)
                    Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(inti).FindControl("txtSerialNo"), TextBox)
                    Dim lngVoucherSerialID As Long = grdSerialNo.Rows(inti).Cells(0).Text
                    If Not IsDBNull(dt.Rows(inti)("Quantity")) Then
                        txtQuantity.Text = dt.Rows(inti)("Quantity")
                        HidQuantity.Text = dt.Rows(inti)("HidQuantity")
                        txtSerialNo.Text = dt.Rows(inti)("SerialNo")
                        If CInt(HidSerialType.Value) = 1 Then
                            txtQuantity.Enabled = False
                        End If
                    End If

                    If grdSerialNo.Rows(inti).Cells(10).Text = "I" Then
                        txtSerialNo.Enabled = True
                    Else
                        txtSerialNo.Enabled = False
                    End If

                    ' ''If Val(lngVoucherSerialID) <> 0 Then
                    ''txtSerialNo.Enabled = False
                    ' ''Else
                    ' ''txtSerialNo.Enabled = True
                    ' ''End If

                    'If (Not HttpContext.Current.Session("purreceipttflag") Is Nothing) Then
                    '    txtSerialNo.Enabled = True
                    'Else
                    '    txtSerialNo.Enabled = False
                    'End If

                Next
            End If
            HideCol()
        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub

    Public Sub sb_LoadSerialNo() Implements ITIdeaSerialNoEvents.sb_LoadSerialNo
        Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        If (HttpContext.Current.Session("DT_STModificationSerialNo" + "_" + GID) Is Nothing) Then
            Dim dtSNo As New DataTable()
            'Dim Sno As New DataColumn("Sno")
            Dim VoucherSerialID As New DataColumn("VoucherSerialID")
            Dim VoucherDetailID As New DataColumn("VoucherDetailID")
            Dim VoucherID As New DataColumn("VoucherID")
            Dim VoucherLineID As New DataColumn("VoucherLineID")
            Dim ItemID As New DataColumn("ItemID")
            Dim SerialNo As New DataColumn("SerialNo")
            Dim Quantity As New DataColumn("Quantity")
            Dim HSerialID As New DataColumn("HSerialID")
            Dim AllowDeletion As New DataColumn("AllowDeletion")
            Dim SNO_Type As New DataColumn("SNO_Type")
            Dim ICURRENT_AMD As New DataColumn("ICURRENT_AMD")
            Dim PartNumber As New DataColumn("PartNumber")
            Dim HidQuantity As New DataColumn("HidQuantity")
            'dtSNo.Columns.Add(Sno)
            dtSNo.Columns.Add(VoucherSerialID)
            dtSNo.Columns.Add(VoucherDetailID)
            dtSNo.Columns.Add(VoucherID)
            dtSNo.Columns.Add(VoucherLineID)
            dtSNo.Columns.Add(ItemID)
            dtSNo.Columns.Add(SerialNo)
            dtSNo.Columns.Add(Quantity)
            dtSNo.Columns.Add(HSerialID)
            dtSNo.Columns.Add(SNO_Type)
            dtSNo.Columns.Add(AllowDeletion)
            dtSNo.Columns.Add(ICURRENT_AMD)
            dtSNo.Columns.Add(HidQuantity)
            dtSNo.Columns.Add(PartNumber)
            HttpContext.Current.Session("DT_STModificationSerialNo" + "_" + GID) = dtSNo
        End If

        If (HttpContext.Current.Session("DT_STModificationSerialNo_Minus" + "_" + GID) Is Nothing) Then
            Dim dtSNo As New DataTable()
            Dim VoucherSerialID As New DataColumn("VoucherSerialID")
            Dim VoucherDetailID As New DataColumn("VoucherDetailID")
            Dim VoucherID As New DataColumn("VoucherID")
            Dim VoucherLineID As New DataColumn("VoucherLineID")
            Dim ItemID As New DataColumn("ItemID")
            Dim SerialNo As New DataColumn("SerialNo")
            Dim Quantity As New DataColumn("Quantity")
            Dim HSerialID As New DataColumn("HSerialID")
            Dim EHSerialID As New DataColumn("EHSerialID")
            Dim AllowDeletion As New DataColumn("AllowDeletion")
            Dim SNO_Type As New DataColumn("SNO_Type")
            Dim ICURRENT_AMD As New DataColumn("ICURRENT_AMD")
            Dim HidQuantity As New DataColumn("HidQuantity")
            Dim PartNumber As New DataColumn("PartNumber")
            dtSNo.Columns.Add(VoucherSerialID)
            dtSNo.Columns.Add(VoucherDetailID)
            dtSNo.Columns.Add(VoucherID)
            dtSNo.Columns.Add(VoucherLineID)
            dtSNo.Columns.Add(ItemID)
            dtSNo.Columns.Add(SerialNo)
            dtSNo.Columns.Add(Quantity)
            dtSNo.Columns.Add(HSerialID)
            dtSNo.Columns.Add(EHSerialID)
            dtSNo.Columns.Add(SNO_Type)
            dtSNo.Columns.Add(AllowDeletion)
            dtSNo.Columns.Add(ICURRENT_AMD)
            dtSNo.Columns.Add(HidQuantity)
            dtSNo.Columns.Add(PartNumber)
            HttpContext.Current.Session("DT_STModificationSerialNo_Minus" + "_" + GID) = dtSNo
        End If

        If (HttpContext.Current.Session("DT_STModifySNoSummary" + "_" + GID) Is Nothing) Then
            Dim dtSNoSummary As New DataTable()
            'Dim SnoS As New DataColumn("Sno")
            Dim VoucherSerialIDS As New DataColumn("VoucherSerialID")
            Dim VoucherDetailIDS As New DataColumn("VoucherDetailID")
            Dim VoucherIDS As New DataColumn("VoucherID")
            Dim VoucherLineIDS As New DataColumn("VoucherLineID")
            Dim ItemIDS As New DataColumn("ItemID")
            Dim SerialNoS As New DataColumn("SerialNo")
            Dim QuantityS As New DataColumn("Quantity")
            Dim HSerialIDS As New DataColumn("HSerialID")
            Dim EHSerialID As New DataColumn("EHSerialID")
            Dim AllowDeletionS As New DataColumn("AllowDeletion")
            Dim SNO_Type As New DataColumn("SNO_Type")
            Dim ICURRENT_AMDS As New DataColumn("ICURRENT_AMD")
            Dim HidQuantity As New DataColumn("HidQuantity")
            Dim PartNumber As New DataColumn("PartNumber")
            'dtSNoSummary.Columns.Add(SnoS)
            dtSNoSummary.Columns.Add(VoucherSerialIDS)
            dtSNoSummary.Columns.Add(VoucherDetailIDS)
            dtSNoSummary.Columns.Add(VoucherIDS)
            dtSNoSummary.Columns.Add(VoucherLineIDS)
            dtSNoSummary.Columns.Add(ItemIDS)
            dtSNoSummary.Columns.Add(SerialNoS)
            dtSNoSummary.Columns.Add(QuantityS)
            dtSNoSummary.Columns.Add(HSerialIDS)
            dtSNoSummary.Columns.Add(EHSerialID)
            dtSNoSummary.Columns.Add(SNO_Type)
            dtSNoSummary.Columns.Add(AllowDeletionS)
            dtSNoSummary.Columns.Add(ICURRENT_AMDS)
            dtSNoSummary.Columns.Add(HidQuantity)
            dtSNoSummary.Columns.Add(PartNumber)
            HttpContext.Current.Session("DT_STModifySNoSummary" + "_" + GID) = dtSNoSummary
        End If

    End Sub

    Public Sub sb_SerialNo() Implements ITIdeaSerialNoEvents.sb_SerialNo

        Dim lblQtyErrMsg As Label = CType(Me.ParentObj.FindControl("lblQtyErrMsg"), Label)
        Dim M_lblQtyErrMsg As Label = CType(Me.ParentObj.FindControl("M_lblQtyErrMsg"), Label)
        Try
            Dim Hid_SNoType As HiddenField = CType(Me.ParentObj.FindControl("Hid_SNoType"), HiddenField)
            Dim M_grdSerialNo As GridView = CType(Me.ParentObj.FindControl("M_grdSerialNo"), GridView)
            Dim M_pnlSerialNo As Panel = CType(Me.ParentObj.FindControl("M_pnlSerialNo"), Panel)
            Dim M_upnlSerialNo As UpdatePanel = CType(Me.ParentObj.FindControl("M_upnlSerialNo"), UpdatePanel)

            Dim HidSerialType As HiddenField = CType(Me.ParentObj.FindControl("HidSerialType"), HiddenField)
            Dim HidPOQty As HiddenField = CType(Me.ParentObj.FindControl("HidPOQty"), HiddenField)
            Dim HidPOPack As HiddenField = CType(Me.ParentObj.FindControl("HidPOPack"), HiddenField)
            Dim HidPODetailID As HiddenField = CType(Me.ParentObj.FindControl("HidPODetailID"), HiddenField)
            Dim HidItemID As HiddenField = CType(Me.ParentObj.FindControl("HidItemID"), HiddenField)
            Dim HidPartNumber As HiddenField = CType(Me.ParentObj.FindControl("HidPartNumber"), HiddenField)
            Dim grdSerialNo As GridView = CType(Me.ParentObj.FindControl("grdSerialNo"), GridView)
            Dim hidpb As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidid"), HtmlInputHidden)
            Dim bolNewRowFlag As Boolean
            Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            lblQtyErrMsg.Text = ""
            M_lblQtyErrMsg.Text = ""

            Dim inti As Integer
            Dim intIndex As Integer

            Dim dtSerialNo As DataTable
            Dim dr As DataRow
            Dim intCountOffSNo As Integer
            HideCol()
            If Hid_SNoType.Value = 1 Then

                dtSerialNo = CType(HttpContext.Current.Session("DT_STModificationSerialNo_Minus" + "_" + GID), DataTable)
                If CInt(HidSerialType.Value) = 1 Then
                    intCountOffSNo = Math.Abs(CInt(HidPOQty.Value))
                ElseIf CInt(HidSerialType.Value) = 2 Then
                    intCountOffSNo = CInt(HidPOPack.Value)
                ElseIf CInt(HidSerialType.Value) = 3 Then
                    intCountOffSNo = 1
                End If

                If dtSerialNo.Rows.Count > 0 Then

                    If CInt(dtSerialNo.Rows(0)("ItemID")) <> CInt(HidItemID.Value) Then
                        dtSerialNo.Rows.Clear()
                        dtSerialNo.AcceptChanges()
                    End If

                    If dtSerialNo.Rows.Count > CInt(intCountOffSNo) Then

                        ' ''For intIndex = dtSerialNo.Rows.Count - 1 To CInt(intCountOffSNo) Step -1
                        ' ''    If CInt(dtSerialNo.Rows(intIndex)("VoucherSerialID")) = 0 Then
                        ' ''        dtSerialNo.Rows.RemoveAt(intIndex)
                        ' ''    Else
                        ' ''        dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = "D"
                        ' ''    End If
                        ' ''Next

                    Else
                        For intIndex = dtSerialNo.Rows.Count To CInt(intCountOffSNo) - 1

                            dr = dtSerialNo.NewRow
                            dr("VoucherSerialID") = "0"
                            dr("VoucherDetailID") = HidPODetailID.Value
                            dr("VoucherID") = "0"
                            dr("VoucherLineID") = "0"
                            dr("ItemID") = HidItemID.Value
                            dr("PartNumber") = HidPartNumber.Value
                            dr("SerialNo") = ""
                            '' ''If CInt(HidSoScale.Value) = 0 Then
                            '' ''    dr("Quantity") = "1"
                            '' ''Else
                            '' ''    dr("Quantity") = ""
                            '' ''End If


                            If CInt(HidSerialType.Value) = 1 Then
                                dr("Quantity") = "1"
                                dr("HidQuantity") = "1"
                            Else
                                dr("Quantity") = ""
                                dr("HidQuantity") = ""
                            End If
                            dr("EHSerialID") = "0"
                            dr("HSerialID") = "0"
                            dr("SNO_Type") = "1"
                            dr("AllowDeletion") = "0"
                            dr("ICURRENT_AMD") = "I"
                            dr("ICURRENT_AMD") = "I"
                            dtSerialNo.Rows.Add(dr)
                        Next
                    End If
                    dtSerialNo.AcceptChanges()
                    HttpContext.Current.Session("DT_STModificationSerialNo_Minus" + "_" + GID) = dtSerialNo

                    Dim dtSnoTot As New DataTable
                    dtSnoTot = dtSerialNo.Copy()
                    For inti = 0 To dtSnoTot.Rows.Count - 1
                        If dtSnoTot.Rows(inti)("ICURRENT_AMD") = "D" Then
                            dtSnoTot.Rows(inti).Delete()
                        End If
                    Next
                    dtSnoTot.AcceptChanges()
                    M_grdSerialNo.DataSource = dtSnoTot
                    M_grdSerialNo.DataBind()

                    For inti = 0 To M_grdSerialNo.Rows.Count - 1
                        Dim txtQuantity As TextBox = CType(M_grdSerialNo.Rows(inti).FindControl("M_txtQuantity"), TextBox)
                        Dim HidQuantity As TextBox = CType(M_grdSerialNo.Rows(inti).FindControl("M_HidQuantity"), TextBox)
                        Dim txtSerialNo As TextBox = CType(M_grdSerialNo.Rows(inti).FindControl("M_txtSerialNo"), TextBox)

                        Dim UsrCtrlSerialNo As Usr_Ctrl_SearchListVer2 = CType(M_grdSerialNo.Rows(inti).FindControl("UsrCtrlSerialNo"), Usr_Ctrl_SearchListVer2)
                        Dim txtSerialNoList As TextBox = CType(UsrCtrlSerialNo.FindControl("txtsearch"), TextBox)
                        Dim txtEHSerialID As TextBox = CType(M_grdSerialNo.Rows(inti).FindControl("txtEHSerialID"), TextBox)

                        If Not IsDBNull(dtSnoTot.Rows(inti)("Quantity")) Then
                            txtQuantity.Text = dtSnoTot.Rows(inti)("Quantity")
                            HidQuantity.Text = dtSnoTot.Rows(inti)("HidQuantity")
                            txtSerialNo.Text = dtSnoTot.Rows(inti)("SerialNo")
                            UsrCtrlSerialNo.UsrCtrlText = dtSnoTot.Rows(inti)("SerialNo")
                            UsrCtrlSerialNo.UsrCtrlValue = dtSnoTot.Rows(inti)("EHSerialID")
                            txtEHSerialID.Text = dtSnoTot.Rows(inti)("EHSerialID")
                            If CInt(dtSnoTot.Rows(inti)("HSerialID")) > 0 Then
                                UsrCtrlSerialNo.UsrCtrlEnabled = False
                            ElseIf M_grdSerialNo.Rows(inti).Cells(12).Text <> "I" Then
                                UsrCtrlSerialNo.UsrCtrlEnabled = False
                            End If
                            UsrCtrlSerialNo.UsrCtrl_AcceptChanges()
                            If CInt(HidSerialType.Value) <> 3 Then
                                txtQuantity.Enabled = False
                            End If
                        End If
                    Next

                    If lblQtyErrMsg.Text <> "" Then
                        M_pnlSerialNo.Style.Add("display", "table-cell")
                        M_upnlSerialNo.Update()
                        Exit Sub
                    End If

                Else
                    For intIndex = 0 To CInt(intCountOffSNo) - 1
                        dr = dtSerialNo.NewRow
                        dr("VoucherSerialID") = "0"
                        dr("VoucherDetailID") = HidPODetailID.Value
                        dr("VoucherID") = "0"
                        dr("VoucherLineID") = "0"
                        dr("ItemID") = HidItemID.Value
                        dr("PartNumber") = HidPartNumber.Value
                        dr("SerialNo") = ""
                        ' ''If CInt(HidSoScale.Value) = 0 Then
                        ' ''    dr("Quantity") = "1"
                        ' ''Else
                        ' ''    dr("Quantity") = ""
                        ' ''End If

                        If CInt(HidSerialType.Value) = 1 Then
                            dr("Quantity") = "1"
                            dr("HidQuantity") = "1"
                        Else
                            dr("Quantity") = ""
                            dr("HidQuantity") = ""
                        End If

                        dr("EHSerialID") = "0"
                        dr("HSerialID") = "0"
                        dr("SNO_Type") = "1"
                        dr("AllowDeletion") = "0"
                        dr("ICURRENT_AMD") = "I"
                        dtSerialNo.Rows.Add(dr)
                    Next

                    dtSerialNo.AcceptChanges()
                    HttpContext.Current.Session("DT_STModificationSerialNo_Minus" + "_" + GID) = dtSerialNo
                    M_grdSerialNo.DataSource = dtSerialNo
                    M_grdSerialNo.DataBind()
                    For inti = 0 To M_grdSerialNo.Rows.Count - 1
                        Dim txtQuantity As TextBox = CType(M_grdSerialNo.Rows(inti).FindControl("M_txtQuantity"), TextBox)
                        Dim HidQuantity As TextBox = CType(M_grdSerialNo.Rows(inti).FindControl("M_HidQuantity"), TextBox)
                        If Not IsDBNull(dtSerialNo.Rows(inti)("Quantity")) Then
                            txtQuantity.Text = dtSerialNo.Rows(inti)("Quantity")
                            HidQuantity.Text = dtSerialNo.Rows(inti)("HidQuantity")
                            'If CInt(HidSoScale.Value) = 0 Then
                            If CInt(HidSerialType.Value) <> 3 Then
                                txtQuantity.Enabled = False
                            End If
                        End If
                    Next
                End If

            Else
                dtSerialNo = CType(HttpContext.Current.Session("DT_STModificationSerialNo" + "_" + GID), DataTable)
                If CInt(HidSerialType.Value) = 1 Then
                    intCountOffSNo = CInt(HidPOQty.Value)
                ElseIf CInt(HidSerialType.Value) = 2 Then
                    intCountOffSNo = CInt(HidPOPack.Value)
                ElseIf CInt(HidSerialType.Value) = 3 Then
                    intCountOffSNo = 1
                End If


                If dtSerialNo.Rows.Count > 0 Then
                    For inti = 0 To dtSerialNo.Rows.Count - 1
                        If dtSerialNo.Rows(inti)("ICURRENT_AMD") = "D" Then
                            dtSerialNo.Rows(inti).Delete()
                        End If

                        If dtSerialNo.Rows(inti)("ItemID") <> HidItemID.Value Then
                            dtSerialNo.Rows(inti).Delete()
                        End If
                    Next
                    bolNewRowFlag = True
                    dtSerialNo.AcceptChanges()
                End If

                If dtSerialNo.Rows.Count > 0 Then
                    If dtSerialNo.Rows.Count > CInt(intCountOffSNo) Then
                        ' ''For intIndex = dtSerialNo.Rows.Count - 1 To CInt(intCountOffSNo) Step -1
                        ' ''    If CInt(dtSerialNo.Rows(intIndex)("VoucherSerialID")) = 0 Then
                        ' ''        dtSerialNo.Rows.RemoveAt(intIndex)
                        ' ''    Else
                        ' ''        dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = "D"
                        ' ''    End If
                        ' ''Next
                    Else
                        For intIndex = dtSerialNo.Rows.Count To CInt(intCountOffSNo) - 1
                            dr = dtSerialNo.NewRow
                            dr("VoucherSerialID") = "0"
                            dr("VoucherDetailID") = HidPODetailID.Value
                            dr("VoucherID") = "0"
                            dr("VoucherLineID") = "0"
                            dr("ItemID") = HidItemID.Value
                            dr("PartNumber") = HidPartNumber.Value
                            dr("SerialNo") = ""
                            If CInt(HidSerialType.Value) = 1 Then
                                dr("Quantity") = "1"
                                dr("HidQuantity") = "1"
                            Else
                                dr("Quantity") = ""
                                dr("HidQuantity") = ""
                            End If
                            dr("HSerialID") = "0"
                            dr("SNO_Type") = "0"
                            dr("AllowDeletion") = "0"
                            dr("ICURRENT_AMD") = "I"
                            dtSerialNo.Rows.Add(dr)
                        Next
                    End If
                    dtSerialNo.AcceptChanges()
                    HttpContext.Current.Session("DT_STModificationSerialNo" + "_" + GID) = dtSerialNo

                    Dim dtSnoTot As New DataTable
                    dtSnoTot = dtSerialNo.Copy()
                    For inti = 0 To dtSnoTot.Rows.Count - 1
                        If dtSnoTot.Rows(inti)("ICURRENT_AMD") = "D" Then
                            dtSnoTot.Rows(inti).Delete()
                        End If
                    Next
                    dtSnoTot.AcceptChanges()
                    grdSerialNo.DataSource = dtSnoTot
                    grdSerialNo.DataBind()

                    For inti = 0 To grdSerialNo.Rows.Count - 1
                        Dim txtQuantity As TextBox = CType(grdSerialNo.Rows(inti).FindControl("txtQuantity"), TextBox)
                        Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(inti).FindControl("txtSerialNo"), TextBox)
                        Dim lngVoucherSerialID As Long = grdSerialNo.Rows(inti).Cells(0).Text

                        If Not IsDBNull(dtSnoTot.Rows(inti)("Quantity")) Then
                            txtQuantity.Text = dtSnoTot.Rows(inti)("Quantity")
                            txtSerialNo.Text = dtSnoTot.Rows(inti)("SerialNo")
                            If CInt(HidSerialType.Value) = 1 Then
                                txtQuantity.Enabled = False
                            End If
                        End If


                        ' ''If grdSerialNo.Rows(inti).Cells(9).Text = "I" And txtQuantity.Text = "" Then
                        ' ''    txtSerialNo.Enabled = True
                        ' ''ElseIf (Not HttpContext.Current.Session("purreceipttflag") Is Nothing) Then
                        ' ''    txtSerialNo.Enabled = True
                        ' ''ElseIf ((bolNewRowFlag = False And CInt(HidSerialType.Value) = 1) Or txtSerialNo.Text = "") Then
                        ' ''    txtSerialNo.Enabled = True
                        ' ''ElseIf bolNewRowFlag = True Then
                        ' ''    txtSerialNo.Enabled = False
                        ' ''End If

                        ' ''If Val(lngVoucherSerialID) <> 0 Then
                        If grdSerialNo.Rows(inti).Cells(10).Text = "I" Then
                            txtSerialNo.Enabled = True
                        Else
                            txtSerialNo.Enabled = False
                        End If

                    Next

                Else
                    For intIndex = 0 To CInt(intCountOffSNo) - 1
                        dr = dtSerialNo.NewRow
                        dr("VoucherSerialID") = "0"
                        dr("VoucherDetailID") = HidPODetailID.Value
                        dr("VoucherID") = "0"
                        dr("VoucherLineID") = "0"
                        dr("ItemID") = HidItemID.Value
                        dr("PartNumber") = HidPartNumber.Value
                        dr("SerialNo") = ""
                        If CInt(HidSerialType.Value) = 1 Then
                            dr("Quantity") = "1"
                            dr("HidQuantity") = "1"
                        Else
                            dr("Quantity") = ""
                            dr("HidQuantity") = ""
                        End If
                        dr("HSerialID") = "0"
                        dr("SNO_Type") = "0"
                        dr("AllowDeletion") = "0"
                        dr("ICURRENT_AMD") = "I"
                        dtSerialNo.Rows.Add(dr)
                    Next
                    dtSerialNo.AcceptChanges()


                    HttpContext.Current.Session("DT_STModificationSerialNo" + "_" + GID) = dtSerialNo
                    grdSerialNo.DataSource = dtSerialNo
                    grdSerialNo.DataBind()

                    For inti = 0 To grdSerialNo.Rows.Count - 1
                        Dim txtQuantity As TextBox = CType(grdSerialNo.Rows(inti).FindControl("txtQuantity"), TextBox)
                        Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(inti).FindControl("txtSerialNo"), TextBox)
                        If Not IsDBNull(dtSerialNo.Rows(inti)("Quantity")) Then
                            txtQuantity.Text = dtSerialNo.Rows(inti)("Quantity")
                            If CInt(HidSerialType.Value) = 1 Then
                                txtQuantity.Enabled = False
                            End If
                        End If

                        ' ''If grdSerialNo.Rows(inti).Cells(9).Text = "I" Then
                        ' ''    txtSerialNo.Enabled = True
                        ' ''ElseIf (Not HttpContext.Current.Session("purreceipttflag") Is Nothing) Then
                        ' ''    txtSerialNo.Enabled = True
                        ' ''ElseIf ((bolNewRowFlag = False And CInt(HidSerialType.Value) = 1) Or txtSerialNo.Text = "") Then
                        ' ''    txtSerialNo.Enabled = True
                        ' ''ElseIf bolNewRowFlag = True Then
                        ' ''    txtSerialNo.Enabled = False
                        ' ''End If

                        If grdSerialNo.Rows(inti).Cells(10).Text = "I" Then
                            txtSerialNo.Enabled = True
                        Else
                            txtSerialNo.Enabled = False
                        End If

                    Next
                End If
            End If
        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub

    Public Sub sb_SNoSessionAdd() Implements ITIdeaSerialNoEvents.sb_SNoSessionAdd
        Dim lblQtyErrMsg As Label = CType(Me.ParentObj.FindControl("lblQtyErrMsg"), Label)
        Dim M_lblQtyErrMsg As Label = CType(Me.ParentObj.FindControl("M_lblQtyErrMsg"), Label)
        Try
            Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
        
            Dim HidSerialType As HiddenField = CType(Me.ParentObj.FindControl("HidSerialType"), HiddenField)
            Dim HidPackCount As HiddenField = CType(Me.ParentObj.FindControl("HidPackCount"), HiddenField)

            Dim HidAllowedPOQty As HiddenField = CType(Me.ParentObj.FindControl("HidAllowedPOQty"), HiddenField)
            Dim M_HidAllowedPOQty As HiddenField = CType(Me.ParentObj.FindControl("M_HidAllowedPOQty"), HiddenField)

            Dim HidPOPack As HiddenField = CType(Me.ParentObj.FindControl("HidPOPack"), HiddenField)
            Dim grdSerialNo As GridView = CType(Me.ParentObj.FindControl("grdSerialNo"), GridView)
            Dim pnlSerialNo As Panel = CType(Me.ParentObj.FindControl("pnlSerialNo"), Panel)
            Dim upnlSerialNo As UpdatePanel = CType(Me.ParentObj.FindControl("upnlSerialNo"), UpdatePanel)
            'Dim pnlHidden As UpdatePanel = CType(Me.ParentObj.FindControl("pnlHidden"), UpdatePanel)

            Dim Hid_SNoType As HiddenField = CType(Me.ParentObj.FindControl("Hid_SNoType"), HiddenField)
            Dim M_grdSerialNo As GridView = CType(Me.ParentObj.FindControl("M_grdSerialNo"), GridView)
            Dim M_pnlSerialNo As Panel = CType(Me.ParentObj.FindControl("M_pnlSerialNo"), Panel)
            Dim M_upnlSerialNo As UpdatePanel = CType(Me.ParentObj.FindControl("M_upnlSerialNo"), UpdatePanel)

            HideCol()
            If Hid_SNoType.Value = 1 Then
                Dim dtSerialNo As DataTable = CType(HttpContext.Current.Session("DT_STModificationSerialNo_Minus" + "_" + GID), DataTable)
                Dim dtSNoSummary As DataTable = CType(HttpContext.Current.Session("DT_STModifySNoSummary" + "_" + GID), DataTable)
                Dim intIndex As Integer
                Dim intIndexJ As Integer
                Dim dblTotalQty As Double = 0
                Dim strErrorMsg As String = ""

                For intIndex = 0 To M_grdSerialNo.Rows.Count - 1
                    Dim txtSerialNo As TextBox = CType(M_grdSerialNo.Rows(intIndex).FindControl("M_txtSerialNo"), TextBox)
                    Dim txtEHSerialID As TextBox = CType(M_grdSerialNo.Rows(intIndex).FindControl("txtEHSerialID"), TextBox)

                    '''''''''''''''''
                    Dim UsrCtrlSerialNo As Usr_Ctrl_SearchListVer2 = CType(M_grdSerialNo.Rows(intIndex).FindControl("UsrCtrlSerialNo"), Usr_Ctrl_SearchListVer2)
                    UsrCtrlSerialNo.UsrCtrlText = txtSerialNo.Text
                    UsrCtrlSerialNo.UsrCtrlValue = txtEHSerialID.Text
                    If CInt(M_grdSerialNo.Rows(intIndex).Cells(10).Text) > 0 Then
                        UsrCtrlSerialNo.UsrCtrlEnabled = False
                    ElseIf M_grdSerialNo.Rows(intIndex).Cells(12).Text <> "I" Then
                        UsrCtrlSerialNo.UsrCtrlEnabled = False
                    End If
                    UsrCtrlSerialNo.UsrCtrl_AcceptChanges()
                    '''''''''''''''''''''''''''

                    For intIndexJ = intIndex + 1 To M_grdSerialNo.Rows.Count - 1
                        Dim txtSerialNoJ As TextBox = CType(M_grdSerialNo.Rows(intIndexJ).FindControl("M_txtSerialNo"), TextBox)
                        If txtSerialNo.Text = txtSerialNoJ.Text Then
                            strErrorMsg = strErrorMsg & txtSerialNo.Text & Chr(13)
                        End If
                    Next
                Next

                If strErrorMsg <> "" Then
                    M_lblQtyErrMsg.Text = "Same Serial No for this Active Grid Details " & strErrorMsg
                    Exit Sub
                End If

                If dtSNoSummary.Rows.Count > 0 Then
                    For intIndex = 0 To M_grdSerialNo.Rows.Count - 1
                        Dim UsrCtrlSerialNo As Usr_Ctrl_SearchListVer2 = CType(M_grdSerialNo.Rows(intIndex).FindControl("UsrCtrlSerialNo"), Usr_Ctrl_SearchListVer2)
                        If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = "I" Then
                            Dim txtSerialNo As TextBox = CType(M_grdSerialNo.Rows(intIndex).FindControl("M_txtSerialNo"), TextBox)
                            For intIndexJ = 0 To dtSNoSummary.Rows.Count - 1
                                Dim txtSerialNoJ As String = dtSNoSummary.Rows(intIndexJ)("SerialNo")
                                If txtSerialNo.Text = txtSerialNoJ And M_grdSerialNo.Rows(intIndex).Cells(4).Text = dtSNoSummary.Rows(intIndexJ)("ItemID") Then
                                    strErrorMsg = strErrorMsg & txtSerialNo.Text & Chr(13)
                                End If
                            Next
                        Else
                            Dim txtSerialNo As TextBox = CType(M_grdSerialNo.Rows(intIndex).FindControl("txtSerialNo"), TextBox)
                            For intIndexJ = 0 To dtSNoSummary.Rows.Count - 1
                                Dim txtSerialNoJ As String = dtSNoSummary.Rows(intIndexJ)("SerialNo")
                                If dtSNoSummary.Rows(intIndexJ)("VoucherDetailID") <> dtSerialNo.Rows(intIndex)("VoucherDetailID") Then
                                    If txtSerialNo.Text = txtSerialNoJ And grdSerialNo.Rows(intIndex).Cells(4).Text = dtSNoSummary.Rows(intIndexJ)("ItemID") Then
                                        strErrorMsg = strErrorMsg & txtSerialNo.Text & Chr(13)
                                    End If
                                End If
                            Next
                        End If

                        If M_grdSerialNo.Rows(intIndex).Cells(12).Text <> "I" Then
                            UsrCtrlSerialNo.UsrCtrlEnabled = False
                        End If
                        UsrCtrlSerialNo.UsrCtrl_AcceptChanges()
                    Next

                    If strErrorMsg <> "" Then
                        M_lblQtyErrMsg.Text = "Same Serial No for " & strErrorMsg
                        Exit Sub
                    End If
                End If

                Dim strTempErrorMsg As String = ""
                For intIndex = 0 To M_grdSerialNo.Rows.Count - 1
                    Dim txtSerialNo As TextBox = CType(M_grdSerialNo.Rows(intIndex).FindControl("M_txtSerialNo"), TextBox)
                    Dim txtQuantity As TextBox = CType(M_grdSerialNo.Rows(intIndex).FindControl("M_txtQuantity"), TextBox)
                    Dim HidQuantity As TextBox = CType(M_grdSerialNo.Rows(intIndex).FindControl("M_HidQuantity"), TextBox)
                    Dim UsrCtrlSerialNo As Usr_Ctrl_SearchListVer2 = CType(M_grdSerialNo.Rows(intIndex).FindControl("UsrCtrlSerialNo"), Usr_Ctrl_SearchListVer2)
                    If UsrCtrlSerialNo.UsrCtrlText = "" Then
                        strErrorMsg = "SerialNo should not be Emty"
                        Exit For
                    End If

                    If txtQuantity.Text = "" Then
                        strTempErrorMsg &= txtSerialNo.Text & " Quantity should not be Empty" & Chr(13)
                        Exit For
                    End If
                Next

                ' ''If strErrorMsg <> "" Then
                ' ''    lblQtyErrMsg.Text = strErrorMsg
                ' ''    Exit Sub
                ' ''End If

                ' ''For intIndex = 0 To grdSerialNo.Rows.Count - 1
                ' ''    Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("txtSerialNo"), TextBox)
                ' ''    Dim txtQuantity As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("txtQuantity"), TextBox)
                ' ''    If txtQuantity.Text = "" Then
                ' ''        strErrorMsg &= txtSerialNo.Text & " Quantity should not be Emty" & Chr(13)
                ' ''    End If
                ' ''Next

                ' ''If strErrorMsg <> "" Then
                ' ''    lblQtyErrMsg.Text = strErrorMsg
                ' ''    Exit Sub
                ' ''End If

                intIndexJ = 0
                For intIndex = 0 To dtSerialNo.Rows.Count - 1
                    If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") <> "D" Then
                        Dim UsrCtrlSerialNo As Usr_Ctrl_SearchListVer2 = CType(M_grdSerialNo.Rows(intIndexJ).FindControl("UsrCtrlSerialNo"), Usr_Ctrl_SearchListVer2)
                        Dim txtQuantity As TextBox = CType(M_grdSerialNo.Rows(intIndexJ).FindControl("M_txtQuantity"), TextBox)
                        Dim HidQuantity As TextBox = CType(M_grdSerialNo.Rows(intIndexJ).FindControl("M_HidQuantity"), TextBox)
                        Dim txtSerialNo As TextBox = CType(M_grdSerialNo.Rows(intIndexJ).FindControl("M_txtSerialNo"), TextBox)
                        Dim txtEHSerialID As TextBox = CType(M_grdSerialNo.Rows(intIndexJ).FindControl("txtEHSerialID"), TextBox)
                        dtSerialNo.Rows(intIndex)("VoucherSerialID") = M_grdSerialNo.Rows(intIndexJ).Cells(0).Text
                        dtSerialNo.Rows(intIndex)("VoucherDetailID") = M_grdSerialNo.Rows(intIndexJ).Cells(1).Text
                        dtSerialNo.Rows(intIndex)("VoucherID") = M_grdSerialNo.Rows(intIndexJ).Cells(2).Text
                        dtSerialNo.Rows(intIndex)("VoucherLineID") = M_grdSerialNo.Rows(intIndexJ).Cells(3).Text
                        dtSerialNo.Rows(intIndex)("ItemID") = M_grdSerialNo.Rows(intIndexJ).Cells(4).Text
                        dtSerialNo.Rows(intIndex)("SerialNo") = txtSerialNo.Text
                        dtSerialNo.Rows(intIndex)("Quantity") = txtQuantity.Text
                        dtSerialNo.Rows(intIndex)("HidQuantity") = HidQuantity.Text
                        If txtQuantity.Text = "" Then
                            txtQuantity.Text = "0"
                        End If

                        If HidQuantity.Text = "" Then
                            HidQuantity.Text = "0"
                        End If

                        dblTotalQty = dblTotalQty + txtQuantity.Text
                        dtSerialNo.Rows(intIndex)("EHSerialID") = txtEHSerialID.Text
                        dtSerialNo.Rows(intIndex)("HSerialID") = M_grdSerialNo.Rows(intIndexJ).Cells(9).Text
                        dtSerialNo.Rows(intIndex)("SNO_Type") = M_grdSerialNo.Rows(intIndexJ).Cells(10).Text
                        dtSerialNo.Rows(intIndex)("AllowDeletion") = M_grdSerialNo.Rows(intIndexJ).Cells(11).Text
                        dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = M_grdSerialNo.Rows(intIndexJ).Cells(12).Text
                        dtSerialNo.Rows(intIndex)("PartNumber") = M_grdSerialNo.Rows(intIndexJ).Cells(14).Text

                        UsrCtrlSerialNo.UsrCtrlText = txtSerialNo.Text
                        UsrCtrlSerialNo.UsrCtrlValue = txtEHSerialID.Text
                        If CInt(M_grdSerialNo.Rows(intIndexJ).Cells(10).Text) > 0 Then
                            UsrCtrlSerialNo.UsrCtrlEnabled = False
                        ElseIf M_grdSerialNo.Rows(intIndex).Cells(12).Text <> "I" Then
                            UsrCtrlSerialNo.UsrCtrlEnabled = False
                        End If
                        UsrCtrlSerialNo.UsrCtrl_AcceptChanges()

                        intIndexJ = intIndexJ + 1
                    End If
                Next
                M_HidAllowedPOQty.Value = dblTotalQty
                M_upnlSerialNo.Update()
                dtSerialNo.AcceptChanges()
                HttpContext.Current.Session("DT_STModificationSerialNo_Minus" + "_" + GID) = dtSerialNo

                If (strErrorMsg <> "" Or strTempErrorMsg <> "") Then
                    M_lblQtyErrMsg.Text = strErrorMsg
                    M_upnlSerialNo.Update()
                    Exit Sub
                End If

                M_pnlSerialNo.Style.Add("display", "none")
                M_lblQtyErrMsg.Text = ""
                M_upnlSerialNo.Update()

                Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
                Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
                Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
                Dim txt_Packing As TextBox = CType(headerRow.FindControl("txt_PKG"), TextBox)

                objGridGen.sb_FocusTxt("txt_PKG", ParentObj, usrctrlSecondLevel)
            Else
                Dim dtSerialNo As DataTable = CType(HttpContext.Current.Session("DT_STModificationSerialNo" + "_" + GID), DataTable)
                Dim dtSNoSummary As DataTable = CType(HttpContext.Current.Session("DT_STModifySNoSummary" + "_" + GID), DataTable)
                Dim intIndex As Integer
                Dim intIndexJ As Integer
                Dim dblTotalQty As Double = 0
                Dim strErrorMsg As String = ""

                For intIndex = 0 To grdSerialNo.Rows.Count - 1
                    Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("txtSerialNo"), TextBox)
                    For intIndexJ = intIndex + 1 To grdSerialNo.Rows.Count - 1
                        Dim txtSerialNoJ As TextBox = CType(grdSerialNo.Rows(intIndexJ).FindControl("txtSerialNo"), TextBox)
                        If txtSerialNo.Text = txtSerialNoJ.Text Then
                            strErrorMsg = strErrorMsg & txtSerialNo.Text & Chr(13)
                        End If
                    Next

                    If grdSerialNo.Rows(intIndex).Cells(10).Text = "I" Then
                        txtSerialNo.Enabled = True
                    Else
                        txtSerialNo.Enabled = False
                    End If

                Next
                If strErrorMsg <> "" Then
                    lblQtyErrMsg.Text = "Same Serial No for this Active Grid Details " & strErrorMsg
                    Exit Sub
                Else
                    lblQtyErrMsg.Text = ""
                End If

                If dtSNoSummary.Rows.Count > 0 Then
                    For intIndex = 0 To grdSerialNo.Rows.Count - 1
                        Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("txtSerialNo"), TextBox)
                        If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = "I" Then
                            For intIndexJ = 0 To dtSNoSummary.Rows.Count - 1
                                Dim txtSerialNoJ As String = dtSNoSummary.Rows(intIndexJ)("SerialNo")
                                If txtSerialNo.Text = txtSerialNoJ And grdSerialNo.Rows(intIndex).Cells(4).Text = dtSNoSummary.Rows(intIndexJ)("ItemID") Then
                                    strErrorMsg = strErrorMsg & txtSerialNo.Text & Chr(13)
                                End If
                            Next
                        Else
                            For intIndexJ = 0 To dtSNoSummary.Rows.Count - 1
                                Dim txtSerialNoJ As String = dtSNoSummary.Rows(intIndexJ)("SerialNo")
                                If dtSNoSummary.Rows(intIndexJ)("VoucherDetailID") <> dtSerialNo.Rows(intIndex)("VoucherDetailID") Then
                                    If txtSerialNo.Text = txtSerialNoJ And grdSerialNo.Rows(intIndex).Cells(4).Text = dtSNoSummary.Rows(intIndexJ)("ItemID") Then
                                        strErrorMsg = strErrorMsg & txtSerialNo.Text & Chr(13)
                                    End If
                                End If
                            Next
                        End If

                        If grdSerialNo.Rows(intIndex).Cells(10).Text = "I" Then
                            txtSerialNo.Enabled = True
                        Else
                            txtSerialNo.Enabled = False
                        End If
                    Next

                    If strErrorMsg <> "" Then
                        lblQtyErrMsg.Text = "Same Serial No for " & strErrorMsg
                        Exit Sub
                    Else
                        lblQtyErrMsg.Text = ""
                    End If
                End If

                For intIndex = 0 To grdSerialNo.Rows.Count - 1
                    Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("txtSerialNo"), TextBox)
                    If txtSerialNo.Text = "" Then
                        strErrorMsg = "SerialNo should not be Emty"
                    End If
                Next

                If strErrorMsg <> "" Then
                    lblQtyErrMsg.Text = strErrorMsg
                    Exit Sub
                Else
                    lblQtyErrMsg.Text = ""
                End If

                For intIndex = 0 To grdSerialNo.Rows.Count - 1
                    Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("txtSerialNo"), TextBox)
                    Dim txtQuantity As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("txtQuantity"), TextBox)
                    If txtQuantity.Text = "" Then
                        strErrorMsg &= txtSerialNo.Text & " Quantity should not be Emty" & Chr(13)
                    End If
                Next

                If strErrorMsg <> "" Then
                    lblQtyErrMsg.Text = strErrorMsg
                    Exit Sub
                Else
                    lblQtyErrMsg.Text = ""
                End If

                intIndexJ = 0
                For intIndex = 0 To dtSerialNo.Rows.Count - 1
                    If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") <> "D" Then
                        Dim txtQuantity As TextBox = CType(grdSerialNo.Rows(intIndexJ).FindControl("txtQuantity"), TextBox)
                        Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(intIndexJ).FindControl("txtSerialNo"), TextBox)
                        Dim HidQuantity As TextBox = CType(grdSerialNo.Rows(intIndexJ).FindControl("HidQuantity"), TextBox)

                        dtSerialNo.Rows(intIndex)("VoucherSerialID") = grdSerialNo.Rows(intIndexJ).Cells(0).Text
                        dtSerialNo.Rows(intIndex)("VoucherDetailID") = grdSerialNo.Rows(intIndexJ).Cells(1).Text
                        dtSerialNo.Rows(intIndex)("VoucherID") = grdSerialNo.Rows(intIndexJ).Cells(2).Text
                        dtSerialNo.Rows(intIndex)("VoucherLineID") = grdSerialNo.Rows(intIndexJ).Cells(3).Text
                        dtSerialNo.Rows(intIndex)("ItemID") = grdSerialNo.Rows(intIndexJ).Cells(4).Text
                        dtSerialNo.Rows(intIndex)("SerialNo") = Trim(txtSerialNo.Text)
                        dtSerialNo.Rows(intIndex)("Quantity") = txtQuantity.Text
                        dtSerialNo.Rows(intIndex)("HidQuantity") = txtQuantity.Text
                        dblTotalQty = dblTotalQty + txtQuantity.Text
                        dtSerialNo.Rows(intIndex)("HSerialID") = grdSerialNo.Rows(intIndexJ).Cells(7).Text
                        dtSerialNo.Rows(intIndex)("SNO_Type") = grdSerialNo.Rows(intIndexJ).Cells(8).Text
                        dtSerialNo.Rows(intIndex)("AllowDeletion") = grdSerialNo.Rows(intIndexJ).Cells(9).Text
                        dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = grdSerialNo.Rows(intIndexJ).Cells(10).Text
                        dtSerialNo.Rows(intIndex)("PartNumber") = grdSerialNo.Rows(intIndexJ).Cells(12).Text
                        intIndexJ = intIndexJ + 1
                    End If
                Next

                'If CInt(HidSerialType.Value) = 2 Then
                If CInt(HidSerialType.Value) <> 0 Then
                    HidPackCount.Value = dtSerialNo.Rows.Count
                    HidPOPack.Value = dtSerialNo.Rows.Count
                    'pnlHidden.Update()
                End If

                HidAllowedPOQty.Value = dblTotalQty
                upnlSerialNo.Update()
                dtSerialNo.AcceptChanges()
                HttpContext.Current.Session("DT_STModificationSerialNo" + "_" + GID) = dtSerialNo

                Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
                Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
                Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
                Dim txt_AssValue As TextBox = CType(headerRow.FindControl("txt_AssValue"), TextBox)
                'objGridGen.sb_FocusTxt("txt_AssValue", ParentObj, usrctrlSecondLevel)
            End If


        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub
    Public Sub HideCol()
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim txtPartnumber As Usr_Ctrl_SearchListVer2
            Dim txt_Item As Usr_Ctrl_SearchListVer2

            txtPartnumber = CType(headerRow.FindControl("txt_PartNumber"), Usr_Ctrl_SearchListVer2)
            txt_Item = CType(headerRow.FindControl("txt_Item"), Usr_Ctrl_SearchListVer2)

            txtPartnumber.UsrCtrlText = txtPartnumber.UsrCtrlText
            txtPartnumber.UsrCtrlValue = txtPartnumber.UsrCtrlValue
            txtPartnumber.UsrCtrlEnabled = False
            txtPartnumber.UsrCtrl_AcceptChanges()

            txt_Item.UsrCtrlText = txt_Item.UsrCtrlText
            txt_Item.UsrCtrlValue = txt_Item.UsrCtrlValue
            txt_Item.UsrCtrlEnabled = False
            txt_Item.UsrCtrl_AcceptChanges()

        Catch ex As Exception

        End Try
    End Sub
End Class
