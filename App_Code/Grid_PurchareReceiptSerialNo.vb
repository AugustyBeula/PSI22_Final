Imports Microsoft.VisualBasic
Imports System.Object
Imports System.Data
Public Class Grid_PurchareReceiptSerialNo
    Implements ITIdeaSerialNoEvents
    Dim dt As New DataTable
    Dim objGridGen As New GridGen
    Dim ParentObj As System.Web.UI.Control
    Dim usrctrThirdLevel As New UserControl
    Dim usrctrlSecondLevel As New usrctrl_IdeaGridVer21

    Public Sub grdSerialNo_RowCommand() Implements ITIdeaSerialNoEvents.grdSerialNo_RowCommand

        Dim lblQtyErrMsg As Label = CType(Me.ParentObj.FindControl("lblQtyErrMsg"), Label)
        Dim grdSerialNo As GridView = CType(Me.ParentObj.FindControl("grdSerialNo"), GridView)
        Dim HidPODetailID As HiddenField = CType(Me.ParentObj.FindControl("HidPODetailID"), HiddenField)
        Dim HidItemID As HiddenField = CType(Me.ParentObj.FindControl("HidItemID"), HiddenField)
        Dim HidSerialType As HiddenField = CType(Me.ParentObj.FindControl("HidSerialType"), HiddenField)

        Dim bolNewRowFlag As Boolean

        Dim HidPartNumber As HiddenField = CType(Me.ParentObj.FindControl("HidPartNumber"), HiddenField)

        Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        Try
            HideCol()
            Dim inti As Integer
            Dim dtSerialNo As New DataTable
            Dim dr As DataRow
            Dim intIndex As Integer
            dtSerialNo = CType(HttpContext.Current.Session("DT_PurReceiptSerialNo" & "_" & GID), System.Data.DataTable)
            For intIndex = 0 To dtSerialNo.Rows.Count - 1
                If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") <> "D" Then
                    Dim txtQuantity As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("txtQuantity"), TextBox)
                    Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("txtSerialNo"), TextBox)
                    dtSerialNo.Rows(intIndex)("VoucherSerialID") = grdSerialNo.Rows(intIndex).Cells(0).Text
                    dtSerialNo.Rows(intIndex)("VoucherDetailID") = grdSerialNo.Rows(intIndex).Cells(1).Text
                    dtSerialNo.Rows(intIndex)("VoucherID") = grdSerialNo.Rows(intIndex).Cells(2).Text
                    dtSerialNo.Rows(intIndex)("VoucherLineID") = grdSerialNo.Rows(intIndex).Cells(3).Text
                    dtSerialNo.Rows(intIndex)("ItemID") = grdSerialNo.Rows(intIndex).Cells(4).Text
                    dtSerialNo.Rows(intIndex)("SerialNo") = Trim(txtSerialNo.Text)
                    dtSerialNo.Rows(intIndex)("Quantity") = txtQuantity.Text
                    dtSerialNo.Rows(intIndex)("HSerialID") = grdSerialNo.Rows(intIndex).Cells(7).Text
                    dtSerialNo.Rows(intIndex)("AllowDeletion") = grdSerialNo.Rows(intIndex).Cells(8).Text
                    dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = grdSerialNo.Rows(intIndex).Cells(9).Text
                    dtSerialNo.Rows(intIndex)("PartNumber") = grdSerialNo.Rows(intIndex).Cells(10).Text
                    bolNewRowFlag = True

                    If txtSerialNo.Text = "" Then
                        lblQtyErrMsg.Text = "SerialNo should not be Emty"
                        Exit Sub
                    Else
                        lblQtyErrMsg.Text = ""
                    End If
                End If
            Next


            If Not HttpContext.Current.Session("DT_PurReceiptSerialNo" & "_" & GID) Is Nothing Then
                dr = dtSerialNo.NewRow
                dr("VoucherSerialID") = "0"
                dr("VoucherDetailID") = HidPODetailID.Value
                dr("VoucherID") = dtSerialNo.Rows(0)("VoucherID")
                dr("VoucherLineID") = dtSerialNo.Rows(0)("VoucherLineID")
                dr("ItemID") = HidItemID.Value
                dr("SerialNo") = ""
                If CInt(HidSerialType.Value) = 1 Then
                    dr("Quantity") = "1"
                Else
                    dr("Quantity") = ""
                End If

                dr("HSerialID") = "0"
                dr("AllowDeletion") = "0"
                dr("ICURRENT_AMD") = "I"
                dr("PartNumber") = HidPartNumber.Value
                dtSerialNo.Rows.Add(dr)
                dtSerialNo.AcceptChanges()
                HttpContext.Current.Session("DT_PurReceiptSerialNo" & "_" & GID) = dtSerialNo
                dtSerialNo.AcceptChanges()
                grdSerialNo.DataSource = dtSerialNo
                grdSerialNo.DataBind()


                For inti = 0 To grdSerialNo.Rows.Count - 1
                    Dim txtQuantity As TextBox = CType(grdSerialNo.Rows(inti).FindControl("txtQuantity"), TextBox)
                    Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(inti).FindControl("txtSerialNo"), TextBox)
                    Dim lngVoucherSerialID As Long = grdSerialNo.Rows(inti).Cells(0).Text
                    If Not IsDBNull(dtSerialNo.Rows(inti)("Quantity")) Then
                        txtQuantity.Text = dtSerialNo.Rows(inti)("Quantity")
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


                    If grdSerialNo.Rows(inti).Cells(9).Text = "I" Then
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
        Dim hidOtherDelete As HtmlInputHidden = CType(Me.ParentObj.FindControl("hidOtherDelete"), HtmlInputHidden)
        Dim upnlSerialNo As UpdatePanel = CType(Me.ParentObj.FindControl("upnlSerialNo"), UpdatePanel)
        Dim grdSerialNo As GridView = CType(Me.ParentObj.FindControl("grdSerialNo"), GridView)
        Dim HidSerialType As HiddenField = CType(Me.ParentObj.FindControl("HidSerialType"), HiddenField)
        Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        Dim serialPRecSummDelFlag As String = ""

        Try
            HideCol()
            Dim inti As Integer
            Dim dtSno As New DataTable
            dt = CType(HttpContext.Current.Session("DT_PurReceiptSerialNo" & "_" & GID), System.Data.DataTable)

            For inti = 0 To dt.Rows.Count - 1
                If dt.Rows(inti)("ICURRENT_AMD") <> "D" Then
                    Dim txtQuantity As TextBox = CType(grdSerialNo.Rows(inti).FindControl("txtQuantity"), TextBox)
                    Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(inti).FindControl("txtSerialNo"), TextBox)
                    dt.Rows(inti)("VoucherSerialID") = grdSerialNo.Rows(inti).Cells(0).Text
                    If grdSerialNo.Rows(inti).Cells(1).Text = "&nbsp;" Then
                        dt.Rows(inti)("VoucherDetailID") = "0"
                    Else
                        dt.Rows(inti)("VoucherDetailID") = grdSerialNo.Rows(inti).Cells(1).Text
                    End If
                    dt.Rows(inti)("VoucherID") = grdSerialNo.Rows(inti).Cells(2).Text
                    dt.Rows(inti)("VoucherLineID") = grdSerialNo.Rows(inti).Cells(3).Text
                    dt.Rows(inti)("ItemID") = grdSerialNo.Rows(inti).Cells(4).Text
                    dt.Rows(inti)("SerialNo") = Trim(txtSerialNo.Text)
                    dt.Rows(inti)("Quantity") = txtQuantity.Text
                    dt.Rows(inti)("HSerialID") = grdSerialNo.Rows(inti).Cells(7).Text
                    dt.Rows(inti)("AllowDeletion") = grdSerialNo.Rows(inti).Cells(8).Text
                    dt.Rows(inti)("ICURRENT_AMD") = grdSerialNo.Rows(inti).Cells(9).Text
                    dt.Rows(inti)("PartNumber") = grdSerialNo.Rows(inti).Cells(10).Text
                End If
            Next
            dt.AcceptChanges()
            HttpContext.Current.Session("DT_PurReceiptSerialNo" & "_" & GID) = dt
            dt.AcceptChanges()

            ''If Not HttpContext.Current.Session("DT_PurReceiptSerialNoID") Is Nothing Then
            ''    hidOtherDelete.Value = HttpContext.Current.Session("DT_PurReceiptSerialNoID")
            ''End If

            If Not HttpContext.Current.Session("PurserialSummaryDelFlag" & "_" & GID) Is Nothing Then
                serialPRecSummDelFlag = HttpContext.Current.Session("PurserialSummaryDelFlag" & "_" & GID)
            Else
                serialPRecSummDelFlag = ""
            End If

            If dt.Rows(intind)("AllowDeletion") = 1 Then
                lblQtyErrMsg.Text = "Cannot Delete, Already referred"
                upnlSerialNo.Update()
            Else
                lblQtyErrMsg.Text = ""
                upnlSerialNo.Update()

                ''If dt.Rows(intind)("VoucherSerialID") <> 0 Then

                ''    If hidOtherDelete.Value = "" Then
                ''        hidOtherDelete.Value = CType(dt.Rows(intind)("HSerialID"), String)
                ''    Else
                ''        hidOtherDelete.Value &= "," & CType(dt.Rows(intind)("HSerialID"), String)
                ''    End If
                ''    HttpContext.Current.Session("DT_PurReceiptSerialNoID") = hidOtherDelete.Value
                ''End If

                ' ''If serialPRecSummDelFlag = "" Then
                ' ''    serialPRecSummDelFlag = dt.Rows(intind)("SerialNo").ToString  'dt.Rows(intind)("VoucherDetailID") & "," & dt.Rows(intind)("ItemID") & "," & dt.Rows(intind)("HSerialID")
                ' ''Else
                ' ''    serialPRecSummDelFlag = serialPRecSummDelFlag & "," & dt.Rows(intind)("SerialNo").ToString
                ' ''End If

                Dim strPRSummFlag As String = ""
                strPRSummFlag = HttpContext.Current.Session("PurserialSummaryDelFlag" & "_" & GID)

                If strPRSummFlag = "" Then
                    strPRSummFlag = dt.Rows(intind)("SerialNo").ToString  'dt.Rows(intind)("VoucherDetailID") & "," & dt.Rows(intind)("ItemID") & "," & dt.Rows(intind)("HSerialID")
                Else
                    strPRSummFlag = strPRSummFlag & "," & dt.Rows(intind)("SerialNo").ToString
                End If

                HttpContext.Current.Session("PurserialSummaryDelFlag" & "_" & GID) = strPRSummFlag

                dt.Rows(intind).Delete()
                dt.AcceptChanges()
                HttpContext.Current.Session("DT_PurReceiptSerialNo" & "_" & GID) = dt
                grdSerialNo.DataSource = dt
                grdSerialNo.DataBind()
            End If

            ''If HttpContext.Current.Session("PurserialSummaryDelFlag") Is Nothing Then
            ''    HttpContext.Current.Session("DT_PurReceiptSerialNoID") = Nothing
            ''End If

            For inti = 0 To grdSerialNo.Rows.Count - 1
                Dim txtQuantity As TextBox = CType(grdSerialNo.Rows(inti).FindControl("txtQuantity"), TextBox)
                Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(inti).FindControl("txtSerialNo"), TextBox)
                Dim lngVoucherSerialID As Long = grdSerialNo.Rows(inti).Cells(0).Text
                If Not IsDBNull(dt.Rows(inti)("Quantity")) Then
                    txtQuantity.Text = dt.Rows(inti)("Quantity")
                    txtSerialNo.Text = dt.Rows(inti)("SerialNo")
                    If CInt(HidSerialType.Value) = 1 Then
                        txtQuantity.Enabled = False
                    End If
                End If

                If grdSerialNo.Rows(inti).Cells(9).Text = "I" Then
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

        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub

    Public Sub sb_LoadSerialNo() Implements ITIdeaSerialNoEvents.sb_LoadSerialNo
        Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        If (HttpContext.Current.Session("DT_PurReceiptSerialNo" & "_" & GID) Is Nothing) Then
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
            Dim ICURRENT_AMD As New DataColumn("ICURRENT_AMD")
            Dim PartNumber As New DataColumn("PartNumber")
            'dtSNo.Columns.Add(Sno)
            dtSNo.Columns.Add(VoucherSerialID)
            dtSNo.Columns.Add(VoucherDetailID)
            dtSNo.Columns.Add(VoucherID)
            dtSNo.Columns.Add(VoucherLineID)
            dtSNo.Columns.Add(ItemID)
            dtSNo.Columns.Add(SerialNo)
            dtSNo.Columns.Add(Quantity)
            dtSNo.Columns.Add(HSerialID)
            dtSNo.Columns.Add(AllowDeletion)
            dtSNo.Columns.Add(ICURRENT_AMD)
            dtSNo.Columns.Add(PartNumber)
            HttpContext.Current.Session("DT_PurReceiptSerialNo" & "_" & GID) = dtSNo
        End If

        If (HttpContext.Current.Session("DT_PurReceiptSNoSummary" & "_" & GID) Is Nothing) Then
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
            Dim AllowDeletionS As New DataColumn("AllowDeletion")
            Dim ICURRENT_AMDS As New DataColumn("ICURRENT_AMD")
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
            dtSNoSummary.Columns.Add(AllowDeletionS)
            dtSNoSummary.Columns.Add(ICURRENT_AMDS)
            dtSNoSummary.Columns.Add(PartNumber)
            HttpContext.Current.Session("DT_PurReceiptSNoSummary" & "_" & GID) = dtSNoSummary
        End If

    End Sub

    Public Sub sb_SerialNo() Implements ITIdeaSerialNoEvents.sb_SerialNo

        Dim lblQtyErrMsg As Label = CType(Me.ParentObj.FindControl("lblQtyErrMsg"), Label)
        Try
            HideCol()
            Dim HidSerialType As HiddenField = CType(Me.ParentObj.FindControl("HidSerialType"), HiddenField)
            Dim HidPOQty As HiddenField = CType(Me.ParentObj.FindControl("HidPOQty"), HiddenField)
            Dim HidPOPack As HiddenField = CType(Me.ParentObj.FindControl("HidPOPack"), HiddenField)
            Dim HidPODetailID As HiddenField = CType(Me.ParentObj.FindControl("HidPODetailID"), HiddenField)
            Dim HidItemID As HiddenField = CType(Me.ParentObj.FindControl("HidItemID"), HiddenField)
            Dim grdSerialNo As GridView = CType(Me.ParentObj.FindControl("grdSerialNo"), GridView)
            Dim hidpb As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidid"), HtmlInputHidden)
            Dim HidPartNumber As HiddenField = CType(Me.ParentObj.FindControl("HidPartNumber"), HiddenField)
            Dim bolNewRowFlag As Boolean
            lblQtyErrMsg.Text = ""
            Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim inti As Integer
            Dim intIndex As Integer
            Dim dtSerialNo As DataTable = CType(HttpContext.Current.Session("DT_PurReceiptSerialNo" & "_" & GID), DataTable)
            Dim dr As DataRow
            Dim intCountOffSNo As Integer

            Dim SerialNoAry() As String
            If Not HttpContext.Current.Session("PurReciptSNoAry" & "_" & GID) Is Nothing Then
                SerialNoAry = HttpContext.Current.Session("PurReciptSNoAry" & "_" & GID)
            End If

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

            If Not SerialNoAry Is Nothing Then
                If SerialNoAry.Length > 0 Then
                    intCountOffSNo = SerialNoAry.Length
                End If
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
                        'dr("SerialNo") = ""
                        If Not SerialNoAry Is Nothing Then
                            If SerialNoAry.Length > 0 Then
                                dr("SerialNo") = SerialNoAry(intIndex)
                            Else
                                dr("SerialNo") = ""
                            End If
                        Else
                            dr("SerialNo") = ""
                        End If

                        If CInt(HidSerialType.Value) = 1 Then
                            dr("Quantity") = "1"
                        Else
                            dr("Quantity") = ""
                        End If
                        dr("HSerialID") = "0"
                        dr("AllowDeletion") = "0"
                        dr("ICURRENT_AMD") = "I"
                        dr("PartNumber") = HidPartNumber.Value
                        dtSerialNo.Rows.Add(dr)
                    Next
                End If
                dtSerialNo.AcceptChanges()
                If Not SerialNoAry Is Nothing Then
                    If SerialNoAry.Length > 0 Then
                        For intIndex = 0 To SerialNoAry.Length - 1
                            dtSerialNo.Rows(intIndex)("SerialNo") = SerialNoAry(intIndex)
                        Next
                    End If
                End If
                dtSerialNo.AcceptChanges()
                HttpContext.Current.Session("DT_PurReceiptSerialNo" & "_" & GID) = dtSerialNo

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
                    If grdSerialNo.Rows(inti).Cells(9).Text = "I" Then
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
                    'dr("SerialNo") = ""
                    If Not SerialNoAry Is Nothing Then
                        If SerialNoAry.Length > 0 Then
                            dr("SerialNo") = SerialNoAry(intIndex)
                        Else
                            dr("SerialNo") = ""
                        End If
                    Else
                        dr("SerialNo") = ""
                    End If
                    If CInt(HidSerialType.Value) = 1 Then
                        dr("Quantity") = "1"
                    Else
                        dr("Quantity") = ""
                    End If
                    dr("HSerialID") = "0"
                    dr("AllowDeletion") = "0"
                    dr("ICURRENT_AMD") = "I"
                    dr("PartNumber") = HidPartNumber.Value
                    dtSerialNo.Rows.Add(dr)
                Next
                dtSerialNo.AcceptChanges()
                HttpContext.Current.Session("DT_PurReceiptSerialNo" & "_" & GID) = dtSerialNo
                grdSerialNo.DataSource = dtSerialNo
                grdSerialNo.DataBind()
                For inti = 0 To grdSerialNo.Rows.Count - 1
                    Dim txtQuantity As TextBox = CType(grdSerialNo.Rows(inti).FindControl("txtQuantity"), TextBox)
                    Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(inti).FindControl("txtSerialNo"), TextBox)
                    If Not IsDBNull(dtSerialNo.Rows(inti)("SerialNo")) Then
                        txtSerialNo.Text = dtSerialNo.Rows(inti)("SerialNo")
                    End If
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


                    If grdSerialNo.Rows(inti).Cells(9).Text = "I" Then
                        txtSerialNo.Enabled = True
                    Else
                        txtSerialNo.Enabled = False
                    End If

                Next

            End If
            HttpContext.Current.Session("PurReciptSNoAry" & "_" & GID) = Nothing
        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub

    Public Sub sb_SNoSessionAdd() Implements ITIdeaSerialNoEvents.sb_SNoSessionAdd
        Dim lblQtyErrMsg As Label = CType(Me.ParentObj.FindControl("lblQtyErrMsg"), Label)
        Try
            HideCol()
            Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim HidSerialType As HiddenField = CType(Me.ParentObj.FindControl("HidSerialType"), HiddenField)
            Dim HidPackCount As HiddenField = CType(Me.ParentObj.FindControl("HidPackCount"), HiddenField)
            Dim HidAllowedPOQty As HiddenField = CType(Me.ParentObj.FindControl("HidAllowedPOQty"), HiddenField)
            Dim HidPOPack As HiddenField = CType(Me.ParentObj.FindControl("HidPOPack"), HiddenField)
            Dim grdSerialNo As GridView = CType(Me.ParentObj.FindControl("grdSerialNo"), GridView)
            Dim pnlHidden As UpdatePanel = CType(Me.ParentObj.FindControl("pnlHidden"), UpdatePanel)
            Dim dtSerialNo As DataTable = CType(HttpContext.Current.Session("DT_PurReceiptSerialNo" & "_" & GID), DataTable)
            Dim dtSNoSummary As DataTable = CType(HttpContext.Current.Session("DT_PurReceiptSNoSummary" & "_" & GID), DataTable)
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

                If grdSerialNo.Rows(intIndex).Cells(9).Text = "I" Then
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
                            If dtSNoSummary.Rows(intIndexJ)("VoucherLineID") <> dtSerialNo.Rows(intIndex)("VoucherLineID") Then
                                If txtSerialNo.Text = txtSerialNoJ And grdSerialNo.Rows(intIndex).Cells(4).Text = dtSNoSummary.Rows(intIndexJ)("ItemID") Then
                                    strErrorMsg = strErrorMsg & txtSerialNo.Text & Chr(13)
                                End If
                            End If
                        Next
                    End If

                    If grdSerialNo.Rows(intIndex).Cells(9).Text = "I" Then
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
                    dtSerialNo.Rows(intIndex)("VoucherSerialID") = grdSerialNo.Rows(intIndexJ).Cells(0).Text
                    If grdSerialNo.Rows(intIndexJ).Cells(1).Text = "&nbsp;" Then
                        dtSerialNo.Rows(intIndex)("VoucherDetailID") = "0"
                    Else
                        dtSerialNo.Rows(intIndex)("VoucherDetailID") = grdSerialNo.Rows(intIndexJ).Cells(1).Text
                    End If

                    dtSerialNo.Rows(intIndex)("VoucherID") = grdSerialNo.Rows(intIndexJ).Cells(2).Text
                    dtSerialNo.Rows(intIndex)("VoucherLineID") = grdSerialNo.Rows(intIndexJ).Cells(3).Text
                    dtSerialNo.Rows(intIndex)("ItemID") = grdSerialNo.Rows(intIndexJ).Cells(4).Text
                    dtSerialNo.Rows(intIndex)("SerialNo") = Trim(txtSerialNo.Text)
                    dtSerialNo.Rows(intIndex)("Quantity") = txtQuantity.Text
                    dblTotalQty = dblTotalQty + txtQuantity.Text
                    dtSerialNo.Rows(intIndex)("HSerialID") = grdSerialNo.Rows(intIndexJ).Cells(7).Text
                    dtSerialNo.Rows(intIndex)("AllowDeletion") = grdSerialNo.Rows(intIndexJ).Cells(8).Text
                    dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = grdSerialNo.Rows(intIndexJ).Cells(9).Text
                    dtSerialNo.Rows(intIndex)("PartNumber") = grdSerialNo.Rows(intIndexJ).Cells(10).Text
                    intIndexJ = intIndexJ + 1
                End If
            Next

            'If CInt(HidSerialType.Value) = 2 Then
            If CInt(HidSerialType.Value) <> 0 Then
                HidPackCount.Value = dtSerialNo.Rows.Count
                HidPOPack.Value = dtSerialNo.Rows.Count
                pnlHidden.Update()
            End If
            'End If

            HidAllowedPOQty.Value = dblTotalQty
            dtSerialNo.AcceptChanges()
            HttpContext.Current.Session("DT_PurReceiptSerialNo" & "_" & GID) = dtSerialNo

            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_AssValue As TextBox = CType(headerRow.FindControl("txt_AssValue"), TextBox)
            'objGridGen.sb_FocusTxt("txt_AssValue", ParentObj, usrctrlSecondLevel)

        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub
    Public Sub HideCol()
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_Packing As TextBox = CType(headerRow.FindControl("txt_Packing"), TextBox)

            Dim txtPartnumber As Usr_Ctrl_SearchListVer2
            Dim txt_PONo As Usr_Ctrl_SearchListVer2
            Dim dd_POItem_PODetailId As Usr_Ctrl_SearchListVer2
            Dim txt_Item As Usr_Ctrl_SearchListVer2
            txt_PONo = CType(headerRow.FindControl("txt_PONo"), Usr_Ctrl_SearchListVer2)
            dd_POItem_PODetailId = CType(headerRow.FindControl("dd_POItem_PODetailId"), Usr_Ctrl_SearchListVer2)
            'txt_Item = CType(headerRow.FindControl("txt_Item"), Usr_Ctrl_SearchListVer2)

            txt_PONo.UsrCtrlText = txt_PONo.UsrCtrlText
            txt_PONo.UsrCtrlValue = txt_PONo.UsrCtrlValue
            txt_PONo.UsrCtrlEnabled = False
            txt_PONo.UsrCtrl_AcceptChanges()

            dd_POItem_PODetailId.UsrCtrlText = dd_POItem_PODetailId.UsrCtrlText
            dd_POItem_PODetailId.UsrCtrlValue = dd_POItem_PODetailId.UsrCtrlValue
            dd_POItem_PODetailId.UsrCtrlEnabled = False
            dd_POItem_PODetailId.UsrCtrl_AcceptChanges()

            'txt_Item.UsrCtrlText = txt_Item.UsrCtrlText
            'txt_Item.UsrCtrlValue = txt_Item.UsrCtrlValue
            'txt_Item.UsrCtrlEnabled = False
            'txt_Item.UsrCtrl_AcceptChanges()

        Catch ex As Exception

        End Try
    End Sub
End Class
