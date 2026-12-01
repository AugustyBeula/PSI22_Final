
Imports Microsoft.VisualBasic
Imports System.Object
Imports System.Data

Public Class OpeningST_SerialNO
    Implements ITIdeaSerialNoEvents
    Dim dt As New DataTable
    Dim ParentObj As System.Web.UI.Control

    Public Sub grdSerialNo_RowCommand() Implements ITIdeaSerialNoEvents.grdSerialNo_RowCommand
        Dim lblQtyErrMsg As Label = CType(Me.ParentObj.FindControl("lblQtyErrMsg"), Label)
        Dim grdOpeningSTSNo As GridView = CType(Me.ParentObj.FindControl("grdOpeningSTSNo"), GridView)
        'Dim HidPODetailID As HiddenField = CType(Me.ParentObj.FindControl("HidPODetailID"), HiddenField)
        Dim HidItemID As HiddenField = CType(Me.ParentObj.FindControl("HidItemID"), HiddenField)
        Dim HidSerialType As HiddenField = CType(Me.ParentObj.FindControl("HidSerialType"), HiddenField)
        Dim bolNewRowFlag As Boolean
        Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Try
            Dim inti As Integer
            Dim dtSerialNo As New DataTable
            Dim dr As DataRow
            Dim intIndex As Integer
            dtSerialNo = CType(HttpContext.Current.Session("DT_OpeningSTSNo" + "_" + GID), System.Data.DataTable)
            For intIndex = 0 To dtSerialNo.Rows.Count - 1
                If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") <> "D" Then
                    Dim txtQuantity As TextBox = CType(grdOpeningSTSNo.Rows(intIndex).FindControl("txtQuantity"), TextBox)
                    Dim txtSerialNo As TextBox = CType(grdOpeningSTSNo.Rows(intIndex).FindControl("txtSerialNo"), TextBox)
                    dtSerialNo.Rows(intIndex)("VoucherSerialID") = grdOpeningSTSNo.Rows(intIndex).Cells(0).Text
                    dtSerialNo.Rows(intIndex)("VoucherID") = grdOpeningSTSNo.Rows(intIndex).Cells(1).Text
                    dtSerialNo.Rows(intIndex)("VoucherLineID") = grdOpeningSTSNo.Rows(intIndex).Cells(2).Text
                    dtSerialNo.Rows(intIndex)("ItemID") = grdOpeningSTSNo.Rows(intIndex).Cells(3).Text
                    dtSerialNo.Rows(intIndex)("SerialNo") = txtSerialNo.Text
                    dtSerialNo.Rows(intIndex)("Quantity") = txtQuantity.Text
                    dtSerialNo.Rows(intIndex)("HSerialID") = grdOpeningSTSNo.Rows(intIndex).Cells(6).Text
                    dtSerialNo.Rows(intIndex)("AllowDeletion") = grdOpeningSTSNo.Rows(intIndex).Cells(7).Text
                    dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = grdOpeningSTSNo.Rows(intIndex).Cells(8).Text
                    bolNewRowFlag = True

                    If txtSerialNo.Text = "" Then
                        lblQtyErrMsg.Text = "SerialNo should not be Emty"
                        Exit Sub
                    Else
                        lblQtyErrMsg.Text = ""
                    End If
                End If
            Next


            If Not HttpContext.Current.Session("DT_OpeningSTSNo" + "_" + GID) Is Nothing Then
                dr = dtSerialNo.NewRow
                dr("VoucherSerialID") = "0"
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
                dtSerialNo.Rows.Add(dr)
                dtSerialNo.AcceptChanges()
                HttpContext.Current.Session("DT_OpeningSTSNo" + "_" + GID) = dtSerialNo
                dtSerialNo.AcceptChanges()
                grdOpeningSTSNo.DataSource = dtSerialNo
                grdOpeningSTSNo.DataBind()

                For inti = 0 To grdOpeningSTSNo.Rows.Count - 1
                    Dim txtQuantity As TextBox = CType(grdOpeningSTSNo.Rows(inti).FindControl("txtQuantity"), TextBox)
                    Dim txtSerialNo As TextBox = CType(grdOpeningSTSNo.Rows(inti).FindControl("txtSerialNo"), TextBox)

                    If Not IsDBNull(dtSerialNo.Rows(inti)("Quantity")) Then
                        txtQuantity.Text = dtSerialNo.Rows(inti)("Quantity")
                        txtSerialNo.Text = dtSerialNo.Rows(inti)("SerialNo")
                        If CInt(HidSerialType.Value) = 1 Then
                            txtQuantity.Enabled = False
                        End If
                    End If
                    'If dtSerialNo.Rows(inti)("HSerialID") <> 0 Then
                    '    txtSerialNo.Enabled = False
                    'ElseIf dtSerialNo.Rows(inti)("ICURRENT_AMD") = "I" Then
                    '    txtSerialNo.Enabled = False
                    'Else
                    '    txtSerialNo.Enabled = True
                    'End If
                    If dtSerialNo.Rows(inti)("ICURRENT_AMD") = "I" Then
                        txtSerialNo.Enabled = True
                    Else
                        txtSerialNo.Enabled = False
                    End If
                    'If grdOpeningSTSNo.Rows(inti).Cells(9).Text = "I" And txtQuantity.Text = "" Then
                    '    txtSerialNo.Enabled = True
                    'ElseIf (Not HttpContext.Current.Session("Openingstockflag") Is Nothing) Then
                    '    txtSerialNo.Enabled = True
                    'ElseIf ((bolNewRowFlag = False And CInt(HidSerialType.Value) = 1) Or txtSerialNo.Text = "") Then
                    '    txtSerialNo.Enabled = True
                    'ElseIf bolNewRowFlag = True Then
                    '    txtSerialNo.Enabled = False
                    'End If
                Next
            End If
            SerialNo_HideCol()
        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub

    Public Sub sb_GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaSerialNoEvents.sb_GetParentObj
        ParentObj = varParentObj
    End Sub

    Public Sub sb_grdSerialNo_RowDeleting(ByVal intind As Integer) Implements ITIdeaSerialNoEvents.sb_grdSerialNo_RowDeleting
        Dim lblQtyErrMsg As Label = CType(Me.ParentObj.FindControl("lblQtyErrMsg"), Label)
        Dim hidOtherDelete As HtmlInputHidden = CType(Me.ParentObj.FindControl("hidOtherDelete"), HtmlInputHidden)
        Dim upnlOpeningSTNo As UpdatePanel = CType(Me.ParentObj.FindControl("upnlOpeningSTNo"), UpdatePanel)
        Dim grdOpeningSTSNo As GridView = CType(Me.ParentObj.FindControl("grdOpeningSTSNo"), GridView)
        Dim HidSerialType As HiddenField = CType(Me.ParentObj.FindControl("HidSerialType"), HiddenField)
        Dim bolNewRowFlag As Boolean
        Dim serialSummaryDelFlag As String = ""
        Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Try
            Dim inti As Integer
            Dim dtSno As New DataTable
            
            dtSno = CType(HttpContext.Current.Session("DT_OpeningSTSNo" + "_" + GID), System.Data.DataTable)
            For inti = 0 To dtSno.Rows.Count - 1
                If dtSno.Rows(inti)("ICURRENT_AMD") <> "D" Then
                    Dim txtQuantity As TextBox = CType(grdOpeningSTSNo.Rows(inti).FindControl("txtQuantity"), TextBox)
                    Dim txtSerialNo As TextBox = CType(grdOpeningSTSNo.Rows(inti).FindControl("txtSerialNo"), TextBox)
                    dtSno.Rows(inti)("VoucherSerialID") = grdOpeningSTSNo.Rows(inti).Cells(0).Text
                    dtSno.Rows(inti)("VoucherID") = grdOpeningSTSNo.Rows(inti).Cells(1).Text
                    dtSno.Rows(inti)("VoucherLineID") = grdOpeningSTSNo.Rows(inti).Cells(2).Text
                    dtSno.Rows(inti)("ItemID") = grdOpeningSTSNo.Rows(inti).Cells(3).Text
                    dtSno.Rows(inti)("SerialNo") = txtSerialNo.Text
                    dtSno.Rows(inti)("Quantity") = txtQuantity.Text
                    dtSno.Rows(inti)("HSerialID") = grdOpeningSTSNo.Rows(inti).Cells(6).Text
                    dtSno.Rows(inti)("AllowDeletion") = grdOpeningSTSNo.Rows(inti).Cells(7).Text
                    dtSno.Rows(inti)("ICURRENT_AMD") = grdOpeningSTSNo.Rows(inti).Cells(8).Text
                    bolNewRowFlag = True

                   

                End If
            Next
            dtSno.AcceptChanges()
            HttpContext.Current.Session("DT_OpeningSTSNo" + "_" + GID) = dtSno
            dtSno.AcceptChanges()
            'grdOpeningSTSNo.DataSource = dtSno
            'grdOpeningSTSNo.DataBind()

            If Not HttpContext.Current.Session("DT_OpeningSTSNoID" + "_" + GID) Is Nothing Then
                hidOtherDelete.Value = HttpContext.Current.Session("DT_OpeningSTSNoID" + "_" + GID)
            End If

            'If Not HttpContext.Current.Session("OpStockSummaryDelFlag") Is Nothing Then
            '    serialSummaryDelFlag = HttpContext.Current.Session("OpStockSummaryDelFlag")
            'Else
            '    serialSummaryDelFlag = ""
            'End If

            If dtSno.Rows(intind)("AllowDeletion") = 1 Then
                lblQtyErrMsg.Text = "Cannot Delete this SerialNO"
                upnlOpeningSTNo.Update()
            Else
                lblQtyErrMsg.Text = ""
                If dtSno.Rows(intind)("ItemID") <> 0 Then
                    If hidOtherDelete.Value = "" Then
                        hidOtherDelete.Value = CType(dtSno.Rows(intind)("HSerialID"), String)
                    Else
                        hidOtherDelete.Value &= "," & CType(dtSno.Rows(intind)("HSerialID"), String)
                    End If
                    HttpContext.Current.Session("DT_OpeningSTSNoID" + "_" + GID) = hidOtherDelete.Value
                End If
                serialSummaryDelFlag = HttpContext.Current.Session("OpStockSummaryDelFlag" + "_" + GID)
                If serialSummaryDelFlag = "" Then
                    serialSummaryDelFlag = dtSno.Rows(intind)("SerialNo").ToString
                Else
                    serialSummaryDelFlag = serialSummaryDelFlag & "," & dtSno.Rows(intind)("SerialNo").ToString
                End If

                HttpContext.Current.Session("OpStockSummaryDelFlag" + "_" + GID) = serialSummaryDelFlag

                dtSno.Rows(intind).Delete()
                dtSno.AcceptChanges()
                HttpContext.Current.Session("DT_OpeningSTSNo" + "_" + GID) = dtSno
                grdOpeningSTSNo.DataSource = dtSno
                grdOpeningSTSNo.DataBind()
            End If

            If serialSummaryDelFlag = "" Then
                HttpContext.Current.Session("DT_OpeningSTSNoID" + "_" + GID) = Nothing
            End If

            For inti = 0 To grdOpeningSTSNo.Rows.Count - 1
                Dim txtQuantity As TextBox = CType(grdOpeningSTSNo.Rows(inti).FindControl("txtQuantity"), TextBox)
                Dim txtSerialNo As TextBox = CType(grdOpeningSTSNo.Rows(inti).FindControl("txtSerialNo"), TextBox)
                If Not IsDBNull(dtSno.Rows(inti)("Quantity")) Then
                    txtQuantity.Text = dtSno.Rows(inti)("Quantity")
                    txtSerialNo.Text = dtSno.Rows(inti)("SerialNo")
                    If CInt(HidSerialType.Value) = 1 Then
                        txtQuantity.Enabled = False
                    End If
                End If

                'If grdOpeningSTSNo.Rows(inti).Cells(8).Text = "I" And txtQuantity.Text = "" Then
                '    txtSerialNo.Enabled = True
                '    'ElseIf (Not HttpContext.Current.Session("Openingstockflag") Is Nothing) Then
                '    '    txtSerialNo.Enabled = True
                'ElseIf ((bolNewRowFlag = False And CInt(HidSerialType.Value) = 1) Or txtSerialNo.Text = "") Then
                '    txtSerialNo.Enabled = True
                'ElseIf bolNewRowFlag = True Then
                '    txtSerialNo.Enabled = False
                'End If

                If grdOpeningSTSNo.Rows(inti).Cells(8).Text = "I" Then
                    txtSerialNo.Enabled = True
                Else
                    txtSerialNo.Enabled = False
                End If
            Next
            SerialNo_HideCol()
        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub

    Public Sub sb_LoadSerialNo() Implements ITIdeaSerialNoEvents.sb_LoadSerialNo
        Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        If (HttpContext.Current.Session("DT_OpeningSTSNo" + "_" + GID) Is Nothing) Then
            Dim dtOpeningSTSNo As New DataTable()
            'Dim Sno As New DataColumn("Sno")
            Dim VoucherSerialID As New DataColumn("VoucherSerialID")
            Dim VoucherID As New DataColumn("VoucherID")
            Dim VoucherLineID As New DataColumn("VoucherLineID")
            Dim ItemID As New DataColumn("ItemID")
            Dim SerialNo As New DataColumn("SerialNo")
            Dim Quantity As New DataColumn("Quantity")
            Dim HSerialID As New DataColumn("HSerialID")
            Dim AllowDeletion As New DataColumn("AllowDeletion")
            Dim ICURRENT_AMD As New DataColumn("ICURRENT_AMD")
            'dtSNo.Columns.Add(Sno)
            dtOpeningSTSNo.Columns.Add(VoucherSerialID)
            dtOpeningSTSNo.Columns.Add(VoucherID)
            dtOpeningSTSNo.Columns.Add(VoucherLineID)
            dtOpeningSTSNo.Columns.Add(ItemID)
            dtOpeningSTSNo.Columns.Add(SerialNo)
            dtOpeningSTSNo.Columns.Add(Quantity)
            dtOpeningSTSNo.Columns.Add(HSerialID)
            dtOpeningSTSNo.Columns.Add(AllowDeletion)
            dtOpeningSTSNo.Columns.Add(ICURRENT_AMD)
            HttpContext.Current.Session("DT_OpeningSTSNo" + "_" + GID) = dtOpeningSTSNo
        End If

        If (HttpContext.Current.Session("DT_OpeningSTSNoSummary" + "_" + GID) Is Nothing) Then
            Dim dtOpeningSTSNoSummary As New DataTable()
            'Dim SnoS As New DataColumn("Sno")
            Dim VoucherSerialIDS As New DataColumn("VoucherSerialID")
            Dim VoucherIDS As New DataColumn("VoucherID")
            Dim VoucherLineIDS As New DataColumn("VoucherLineID")
            Dim ItemIDS As New DataColumn("ItemID")
            Dim SerialNoS As New DataColumn("SerialNo")
            Dim QuantityS As New DataColumn("Quantity")
            Dim HSerialIDS As New DataColumn("HSerialID")
            Dim AllowDeletionS As New DataColumn("AllowDeletion")
            Dim ICURRENT_AMDS As New DataColumn("ICURRENT_AMD")
            'dtSNoSummary.Columns.Add(SnoS)
            dtOpeningSTSNoSummary.Columns.Add(VoucherSerialIDS)
            dtOpeningSTSNoSummary.Columns.Add(VoucherIDS)
            dtOpeningSTSNoSummary.Columns.Add(VoucherLineIDS)
            dtOpeningSTSNoSummary.Columns.Add(ItemIDS)
            dtOpeningSTSNoSummary.Columns.Add(SerialNoS)
            dtOpeningSTSNoSummary.Columns.Add(QuantityS)
            dtOpeningSTSNoSummary.Columns.Add(HSerialIDS)
            dtOpeningSTSNoSummary.Columns.Add(AllowDeletionS)
            dtOpeningSTSNoSummary.Columns.Add(ICURRENT_AMDS)
            HttpContext.Current.Session("DT_OpeningSTSNoSummary" + "_" + GID) = dtOpeningSTSNoSummary
        End If
        
    End Sub

    Public Sub sb_SerialNo() Implements ITIdeaSerialNoEvents.sb_SerialNo
        Dim lblErrMsg As Label = CType(Me.ParentObj.FindControl("lblQtyErrMsg"), Label)
        Try
            Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim lblQtyErrMsg As Label = CType(Me.ParentObj.FindControl("lblQtyErrMsg"), Label)
            Dim upnlOpeningSTNo As UpdatePanel = CType(Me.ParentObj.FindControl("upnlOpeningSTNo"), UpdatePanel)
            Dim HidSerialType As HiddenField = CType(Me.ParentObj.FindControl("HidSerialType"), HiddenField)
            Dim HidSoQty As HiddenField = CType(Me.ParentObj.FindControl("HidSoQty"), HiddenField)
            Dim HidSoPack As HiddenField = CType(Me.ParentObj.FindControl("HidSoPack"), HiddenField)
            'Dim HidPODetailID As HiddenField = CType(Me.ParentObj.FindControl("HidPODetailID"), HiddenField)
            Dim HidItemID As HiddenField = CType(Me.ParentObj.FindControl("HidItemID"), HiddenField)
            Dim grdOpeningSTSNo As GridView = CType(Me.ParentObj.FindControl("grdOpeningSTSNo"), GridView)
            Dim bolNewRowFlag As Boolean
            lblQtyErrMsg.Text = ""

            Dim inti As Integer
            Dim intIndex As Integer
            Dim dtOpeningSTSNo As DataTable = CType(HttpContext.Current.Session("DT_OpeningSTSNo" + "_" + GID), DataTable)
            Dim dr As DataRow
            Dim intCountOffSNo As Integer

            Dim SerialNoAry() As String
            Dim HidPartNumber As HiddenField = CType(Me.ParentObj.FindControl("HidPartNumber"), HiddenField)
            If Not HttpContext.Current.Session("OpeningStockSNoAry" + "_" + GID) Is Nothing Then
                SerialNoAry = HttpContext.Current.Session("OpeningStockSNoAry" + "_" + GID)
            End If

            If CInt(HidSerialType.Value) = 1 Then
                intCountOffSNo = CInt(HidSoQty.Value)
            ElseIf CInt(HidSerialType.Value) = 2 Then
                intCountOffSNo = CInt(HidSoPack.Value)
            ElseIf CInt(HidSerialType.Value) = 3 Then
                intCountOffSNo = 1
            End If

            If dtOpeningSTSNo.Rows.Count > 0 Then
                For inti = 0 To dtOpeningSTSNo.Rows.Count - 1
                    If dtOpeningSTSNo.Rows(inti)("ICURRENT_AMD") = "D" Then
                        dtOpeningSTSNo.Rows(inti).Delete()
                    End If

                    If dtOpeningSTSNo.Rows(inti)("ItemID") <> HidItemID.Value Then
                        dtOpeningSTSNo.Rows(inti).Delete()
                    End If

                Next
                bolNewRowFlag = True
                dtOpeningSTSNo.AcceptChanges()
            End If

            If Not SerialNoAry Is Nothing Then
                If SerialNoAry.Length > 0 Then
                    intCountOffSNo = SerialNoAry.Length
                End If
            End If

            If dtOpeningSTSNo.Rows.Count > 0 Then
                'If CInt(dtOpeningSTSNo.Rows(0)("ItemID")) <> CInt(HidItemID.Value) Then
                '    dtOpeningSTSNo.Rows.Clear()
                '    dtOpeningSTSNo.AcceptChanges()
                'End If
                If dtOpeningSTSNo.Rows.Count > CInt(intCountOffSNo) Then
                    'For intIndex = dtOpeningSTSNo.Rows.Count - 1 To CInt(intCountOffSNo) Step -1
                    '    If CInt(dtOpeningSTSNo.Rows(intIndex)("VoucherSerialID")) = 0 Then
                    '        dtOpeningSTSNo.Rows.RemoveAt(intIndex)
                    '    Else
                    '        dtOpeningSTSNo.Rows(intIndex)("ICURRENT_AMD") = "D"
                    '    End If
                    'Next
                Else
                    For intIndex = dtOpeningSTSNo.Rows.Count To CInt(intCountOffSNo) - 1
                        dr = dtOpeningSTSNo.NewRow
                        dr("VoucherSerialID") = "0"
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
                        dtOpeningSTSNo.Rows.Add(dr)
                    Next
                End If
                dtOpeningSTSNo.AcceptChanges()

                If Not SerialNoAry Is Nothing Then
                    If SerialNoAry.Length > 0 Then
                        For intIndex = 0 To SerialNoAry.Length - 1
                            dtOpeningSTSNo.Rows(intIndex)("SerialNo") = SerialNoAry(intIndex)
                        Next
                    End If
                End If

                HttpContext.Current.Session("DT_OpeningSTSNo" + "_" + GID) = dtOpeningSTSNo

                Dim dtSnoTot As New DataTable
                dtSnoTot = dtOpeningSTSNo.Copy()
                For inti = 0 To dtSnoTot.Rows.Count - 1
                    If dtSnoTot.Rows(inti)("ICURRENT_AMD") = "D" Then
                        dtSnoTot.Rows(inti).Delete()
                    End If
                Next
                dtSnoTot.AcceptChanges()
                grdOpeningSTSNo.DataSource = dtSnoTot
                grdOpeningSTSNo.DataBind()
                For inti = 0 To grdOpeningSTSNo.Rows.Count - 1
                    Dim txtQuantity As TextBox = CType(grdOpeningSTSNo.Rows(inti).FindControl("txtQuantity"), TextBox)
                    Dim txtSerialNo As TextBox = CType(grdOpeningSTSNo.Rows(inti).FindControl("txtSerialNo"), TextBox)
                    If Not IsDBNull(dtSnoTot.Rows(inti)("Quantity")) Then
                        txtQuantity.Text = dtSnoTot.Rows(inti)("Quantity")
                        txtSerialNo.Text = dtSnoTot.Rows(inti)("SerialNo")
                        'txtSerialNo.Enabled = False
                        If CInt(HidSerialType.Value) = 1 Then
                            txtQuantity.Enabled = False
                        End If
                    End If
                    ''If grdOpeningSTSNo.Rows(inti).Cells(9).Text = "I" And txtQuantity.Text = "" Then
                    ''    txtSerialNo.Enabled = True
                    ''    'ElseIf (Not HttpContext.Current.Session("Openingstockflag") Is Nothing) Then
                    ''    '    txtSerialNo.Enabled = True
                    ''ElseIf ((bolNewRowFlag = False And CInt(HidSerialType.Value) = 1) Or txtSerialNo.Text = "") Then
                    ''    txtSerialNo.Enabled = True
                    ''ElseIf bolNewRowFlag = True Then
                    ''    txtSerialNo.Enabled = False
                    ''End If

                    If grdOpeningSTSNo.Rows(inti).Cells(8).Text = "I" Then
                        txtSerialNo.Enabled = True
                    Else
                        txtSerialNo.Enabled = False
                    End If

                Next
            Else
                For intIndex = 0 To CInt(intCountOffSNo) - 1
                    dr = dtOpeningSTSNo.NewRow
                    dr("VoucherSerialID") = "0"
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
                    dtOpeningSTSNo.Rows.Add(dr)
                Next
                dtOpeningSTSNo.AcceptChanges()
                HttpContext.Current.Session("DT_OpeningSTSNo" + "_" + GID) = dtOpeningSTSNo
                grdOpeningSTSNo.DataSource = dtOpeningSTSNo
                grdOpeningSTSNo.DataBind()

                For inti = 0 To grdOpeningSTSNo.Rows.Count - 1
                    Dim txtQuantity As TextBox = CType(grdOpeningSTSNo.Rows(inti).FindControl("txtQuantity"), TextBox)
                    Dim txtSerialNo As TextBox = CType(grdOpeningSTSNo.Rows(inti).FindControl("txtSerialNo"), TextBox)

                    If Not IsDBNull(dtOpeningSTSNo.Rows(inti)("SerialNo")) Then
                        txtSerialNo.Text = dtOpeningSTSNo.Rows(inti)("SerialNo")
                    End If

                    If Not IsDBNull(dtOpeningSTSNo.Rows(inti)("Quantity")) Then
                        txtQuantity.Text = dtOpeningSTSNo.Rows(inti)("Quantity")
                        If CInt(HidSerialType.Value) = 1 Then
                            txtQuantity.Enabled = False
                        End If
                    End If


                    'If grdOpeningSTSNo.Rows(inti).Cells(9).Text = "I" And txtQuantity.Text = "" Then
                    '    txtSerialNo.Enabled = True
                    '    'ElseIf (Not HttpContext.Current.Session("Openingstockflag") Is Nothing) Then
                    '    '    txtSerialNo.Enabled = True
                    'ElseIf ((bolNewRowFlag = False And CInt(HidSerialType.Value) = 1) Or txtSerialNo.Text = "") Then
                    '    txtSerialNo.Enabled = True
                    'ElseIf bolNewRowFlag = True Then
                    '    txtSerialNo.Enabled = False
                    'End If

                    If grdOpeningSTSNo.Rows(inti).Cells(8).Text = "I" Then
                        txtSerialNo.Enabled = True
                    Else
                        txtSerialNo.Enabled = False
                    End If
                Next
            End If
            HttpContext.Current.Session("OpeningStockSNoAry" + "_" + GID) = Nothing

            SerialNo_HideCol()

            lblQtyErrMsg.Text = ""
            upnlOpeningSTNo.Update()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Public Sub sb_SNoSessionAdd() Implements ITIdeaSerialNoEvents.sb_SNoSessionAdd
        Dim lblErrMsg As Label = CType(Me.ParentObj.FindControl("lblQtyErrMsg"), Label)
        Try
            Dim HidUpdateMod As HiddenField = CType(Me.ParentObj.FindControl("HidUpdateMod"), HiddenField)
            Dim pnlHidden As UpdatePanel = CType(Me.ParentObj.FindControl("pnlHidden"), UpdatePanel)
            Dim upnlOpeningSTNo As UpdatePanel = CType(Me.ParentObj.FindControl("upnlOpeningSTNo"), UpdatePanel)
            Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim HidSerialType As HiddenField = CType(Me.ParentObj.FindControl("HidSerialType"), HiddenField)
            Dim hidSNOGridDisplayFlag As HiddenField = CType(Me.ParentObj.FindControl("hidSNOGridDisplayFlag"), HiddenField)
            Dim HidPackCount As HiddenField = CType(Me.ParentObj.FindControl("HidPackCount"), HiddenField)
            Dim HidAllowedSoQty As HiddenField = CType(Me.ParentObj.FindControl("HidAllowedSoQty"), HiddenField)
            Dim grdOpeningSTSNo As GridView = CType(Me.ParentObj.FindControl("grdOpeningSTSNo"), GridView)

            Dim dtSerialNo As DataTable = CType(HttpContext.Current.Session("DT_OpeningSTSNo" + "_" + GID), DataTable)
            Dim dtSNoSummary As DataTable = CType(HttpContext.Current.Session("DT_OpeningSTSNoSummary" + "_" + GID), DataTable)
            Dim intIndex As Integer
            Dim intIndexJ As Integer
            Dim dblTotalQty As Double = 0
            Dim strErrorMsg As String = ""

            For intIndex = 0 To grdOpeningSTSNo.Rows.Count - 1
                Dim txtSerialNo As TextBox = CType(grdOpeningSTSNo.Rows(intIndex).FindControl("txtSerialNo"), TextBox)
                For intIndexJ = intIndex + 1 To grdOpeningSTSNo.Rows.Count - 1
                    Dim txtSerialNoJ As TextBox = CType(grdOpeningSTSNo.Rows(intIndexJ).FindControl("txtSerialNo"), TextBox)
                    If txtSerialNo.Text = txtSerialNoJ.Text Then
                        strErrorMsg = strErrorMsg & txtSerialNo.Text & Chr(13)
                    End If
                Next
            Next
            If strErrorMsg <> "" Then
                lblErrMsg.Text = "Same Serial No for this Active Grid Details" & strErrorMsg
                hidSNOGridDisplayFlag.Value = "1"
                upnlOpeningSTNo.Update()
                Exit Sub
            Else
                lblErrMsg.Text = ""
            End If



            If dtSNoSummary.Rows.Count > 0 Then
                For intIndex = 0 To grdOpeningSTSNo.Rows.Count - 1
                    If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = "I" Then
                        Dim txtSerialNo As TextBox = CType(grdOpeningSTSNo.Rows(intIndex).FindControl("txtSerialNo"), TextBox)
                        For intIndexJ = 0 To dtSNoSummary.Rows.Count - 1
                            Dim txtSerialNoJ As String = dtSNoSummary.Rows(intIndexJ)("SerialNo")
                            If txtSerialNo.Text = txtSerialNoJ And grdOpeningSTSNo.Rows(intIndex).Cells(3).Text = dtSNoSummary.Rows(intIndexJ)("ItemID") Then
                                strErrorMsg = strErrorMsg & txtSerialNo.Text & Chr(13)
                            End If
                        Next
                    Else
                        Dim txtSerialNo As TextBox = CType(grdOpeningSTSNo.Rows(intIndex).FindControl("txtSerialNo"), TextBox)
                        For intIndexJ = 0 To dtSNoSummary.Rows.Count - 1
                            Dim txtSerialNoJ As String = dtSNoSummary.Rows(intIndexJ)("SerialNo")
                            If dtSNoSummary.Rows(intIndexJ)("VoucherLineID") <> dtSerialNo.Rows(intIndex)("VoucherLineID") Then
                                If txtSerialNo.Text = txtSerialNoJ And grdOpeningSTSNo.Rows(intIndex).Cells(3).Text = dtSNoSummary.Rows(intIndexJ)("ItemID") Then
                                    strErrorMsg = strErrorMsg & txtSerialNo.Text & Chr(13)
                                End If
                            End If
                        Next
                    End If
                Next

                If strErrorMsg <> "" Then
                    lblErrMsg.Text = "Same Serial No for " & strErrorMsg
                    hidSNOGridDisplayFlag.Value = "1"
                    upnlOpeningSTNo.Update()
                    Exit Sub
                Else
                    lblErrMsg.Text = ""
                End If
            End If


            For intIndex = 0 To grdOpeningSTSNo.Rows.Count - 1
                Dim txtSerialNo As TextBox = CType(grdOpeningSTSNo.Rows(intIndex).FindControl("txtSerialNo"), TextBox)
                If txtSerialNo.Text = "" Then
                    strErrorMsg = "SerialNo should not be Emty"
                End If
            Next

            If strErrorMsg <> "" Then
                lblErrMsg.Text = strErrorMsg
                hidSNOGridDisplayFlag.Value = "1"
                upnlOpeningSTNo.Update()
                Exit Sub
            Else
                lblErrMsg.Text = ""
            End If

            For intIndex = 0 To grdOpeningSTSNo.Rows.Count - 1
                Dim txtSerialNo As TextBox = CType(grdOpeningSTSNo.Rows(intIndex).FindControl("txtSerialNo"), TextBox)
                Dim txtQuantity As TextBox = CType(grdOpeningSTSNo.Rows(intIndex).FindControl("txtQuantity"), TextBox)
                If txtQuantity.Text = "" Then
                    strErrorMsg &= txtSerialNo.Text & " Quantity should not be Emty" & Chr(13)
                End If
            Next

            If strErrorMsg <> "" Then
                lblErrMsg.Text = strErrorMsg
                hidSNOGridDisplayFlag.Value = "1"
                upnlOpeningSTNo.Update()
                Exit Sub
            Else
                lblErrMsg.Text = ""
            End If

            intIndexJ = 0
            For intIndex = 0 To dtSerialNo.Rows.Count - 1
                If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") <> "D" Then
                    Dim txtQuantity As TextBox = CType(grdOpeningSTSNo.Rows(intIndexJ).FindControl("txtQuantity"), TextBox)
                    Dim txtSerialNo As TextBox = CType(grdOpeningSTSNo.Rows(intIndexJ).FindControl("txtSerialNo"), TextBox)
                    dtSerialNo.Rows(intIndex)("VoucherSerialID") = grdOpeningSTSNo.Rows(intIndexJ).Cells(0).Text
                    dtSerialNo.Rows(intIndex)("VoucherID") = grdOpeningSTSNo.Rows(intIndexJ).Cells(1).Text
                    dtSerialNo.Rows(intIndex)("VoucherLineID") = grdOpeningSTSNo.Rows(intIndexJ).Cells(2).Text
                    dtSerialNo.Rows(intIndex)("ItemID") = grdOpeningSTSNo.Rows(intIndexJ).Cells(3).Text
                    dtSerialNo.Rows(intIndex)("SerialNo") = txtSerialNo.Text
                    dtSerialNo.Rows(intIndex)("Quantity") = txtQuantity.Text
                    dblTotalQty = dblTotalQty + txtQuantity.Text
                    dtSerialNo.Rows(intIndex)("HSerialID") = grdOpeningSTSNo.Rows(intIndexJ).Cells(6).Text
                    dtSerialNo.Rows(intIndex)("AllowDeletion") = grdOpeningSTSNo.Rows(intIndexJ).Cells(7).Text
                    dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = grdOpeningSTSNo.Rows(intIndexJ).Cells(8).Text
                    intIndexJ = intIndexJ + 1
                End If
            Next

            If CInt(HidSerialType.Value) = 2 Then
                HidPackCount.Value = dtSerialNo.Rows.Count
            End If
            HidUpdateMod.Value = "1"
            pnlHidden.Update()
            HidAllowedSoQty.Value = dblTotalQty
            dtSerialNo.AcceptChanges()
            HttpContext.Current.Session("DT_OpeningSTSNo" + "_" + GID) = dtSerialNo
            SerialNo_HideCol()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Public Sub SerialNo_HideCol()
        Dim lblErrMsg As Label = CType(Me.ParentObj.FindControl("lblQtyErrMsg"), Label)
        Try
            Dim grdOpeningSTSNo As GridView = CType(Me.ParentObj.FindControl("grdOpeningSTSNo"), GridView)

            Dim inti As Integer

            grdOpeningSTSNo.HeaderRow.Cells(0).Style.Add("display", "none")
            grdOpeningSTSNo.HeaderRow.Cells(1).Style.Add("display", "none")
            grdOpeningSTSNo.HeaderRow.Cells(2).Style.Add("display", "none")
            grdOpeningSTSNo.HeaderRow.Cells(3).Style.Add("display", "none")
            grdOpeningSTSNo.HeaderRow.Cells(6).Style.Add("display", "none")
            grdOpeningSTSNo.HeaderRow.Cells(7).Style.Add("display", "none")
            grdOpeningSTSNo.HeaderRow.Cells(8).Style.Add("display", "none")

            For inti = 0 To grdOpeningSTSNo.Rows.Count - 1
                grdOpeningSTSNo.Rows(inti).Cells(0).Style.Add("display", "none")
                grdOpeningSTSNo.Rows(inti).Cells(1).Style.Add("display", "none")
                grdOpeningSTSNo.Rows(inti).Cells(2).Style.Add("display", "none")
                grdOpeningSTSNo.Rows(inti).Cells(3).Style.Add("display", "none")
                grdOpeningSTSNo.Rows(inti).Cells(6).Style.Add("display", "none")
                grdOpeningSTSNo.Rows(inti).Cells(7).Style.Add("display", "none")
                grdOpeningSTSNo.Rows(inti).Cells(8).Style.Add("display", "none")
            Next

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
End Class
