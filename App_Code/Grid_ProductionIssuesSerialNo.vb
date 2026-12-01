Imports Microsoft.VisualBasic
Imports System.Object
Imports System.Data
Imports System.Xml
Public Class Grid_ProductionIssuesSerialNo
    Implements ITIdeaSerialNoEvents
    Dim dt As New DataTable
    Dim ParentObj As System.Web.UI.Control
    Dim objGridGen As New GridGen
    Dim usrctrThirdLevel As New UserControl
    Dim usrctrlSecondLevel As New usrctrl_IdeaGridVer21
    Shared serialSummaryDelFlag As String
    Public Sub grdSerialNo_RowCommand() Implements ITIdeaSerialNoEvents.grdSerialNo_RowCommand
        Dim intI As Integer
        Dim grdSerialNo As GridView = CType(Me.ParentObj.FindControl("grdSerialNo"), GridView)
        Dim HidSODetailID As HiddenField = CType(Me.ParentObj.FindControl("HidSODetailID"), HiddenField)
        Dim HidItemID As HiddenField = CType(Me.ParentObj.FindControl("HidItemID"), HiddenField)
        Dim HidSerialType As HiddenField = CType(Me.ParentObj.FindControl("HidSerialType"), HiddenField)
        Dim HidPartNumber As HiddenField = CType(Me.ParentObj.FindControl("HidPartNumber"), HiddenField)
        Try
            Dim dtSerialNo As New DataTable
            Dim dr As DataRow
            Dim intIndex As Integer
            Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            dtSerialNo = CType(HttpContext.Current.Session("DT_PIssuesSerialNo" + "_" + GID), System.Data.DataTable)
            For intIndex = 0 To dtSerialNo.Rows.Count - 1
                If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") <> "D" Then
                    Dim txtQuantity As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("txtQuantity"), TextBox)
                    Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("txtSerialNo"), TextBox)
                    Dim txtEHSerialID As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("txtEHSerialID"), TextBox)
                    Dim HidQuantity As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("HidQuantity"), TextBox)
                    dtSerialNo.Rows(intIndex)("VoucherSerialID") = grdSerialNo.Rows(intIndex).Cells(0).Text
                    dtSerialNo.Rows(intIndex)("VoucherDetailID") = grdSerialNo.Rows(intIndex).Cells(1).Text
                    dtSerialNo.Rows(intIndex)("VoucherID") = grdSerialNo.Rows(intIndex).Cells(2).Text
                    dtSerialNo.Rows(intIndex)("VoucherLineID") = grdSerialNo.Rows(intIndex).Cells(3).Text
                    dtSerialNo.Rows(intIndex)("ItemID") = grdSerialNo.Rows(intIndex).Cells(4).Text
                    dtSerialNo.Rows(intIndex)("SerialNo") = txtSerialNo.Text
                    dtSerialNo.Rows(intIndex)("Quantity") = txtQuantity.Text
                    dtSerialNo.Rows(intIndex)("EHSerialID") = txtEHSerialID.Text
                    dtSerialNo.Rows(intIndex)("HSerialID") = grdSerialNo.Rows(intIndex).Cells(9).Text
                    dtSerialNo.Rows(intIndex)("AllowDeletion") = grdSerialNo.Rows(intIndex).Cells(10).Text
                    dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = grdSerialNo.Rows(intIndex).Cells(11).Text
                    dtSerialNo.Rows(intIndex)("PartNumber") = grdSerialNo.Rows(intIndex).Cells(12).Text
                    dtSerialNo.Rows(intIndex)("HidQuantity") = HidQuantity.Text
                End If
            Next
            If Not HttpContext.Current.Session("DT_PIssuesSerialNo" + "_" + GID) Is Nothing Then
                dr = dtSerialNo.NewRow
                dr("VoucherSerialID") = "0"
                dr("VoucherDetailID") = HidSODetailID.Value
                dr("VoucherID") = dtSerialNo.Rows(0)("VoucherID")
                dr("VoucherLineID") = dtSerialNo.Rows(0)("VoucherLineID")
                dr("ItemID") = HidItemID.Value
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
                dr("AllowDeletion") = "0"
                dr("ICURRENT_AMD") = "I"
                dr("PartNumber") = HidPartNumber.Value
                dtSerialNo.Rows.Add(dr)
                dtSerialNo.AcceptChanges()
                HttpContext.Current.Session("DT_PIssuesSerialNo" + "_" + GID) = dtSerialNo
                dtSerialNo.AcceptChanges()
                grdSerialNo.DataSource = dtSerialNo
                grdSerialNo.DataBind()
                For intI = 0 To grdSerialNo.Rows.Count - 1
                    Dim txtQuantity As TextBox = CType(grdSerialNo.Rows(intI).FindControl("txtQuantity"), TextBox)
                    Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(intI).FindControl("txtSerialNo"), TextBox)
                    Dim UsrCtrlSerialNo As Usr_Ctrl_SearchListVer2 = CType(grdSerialNo.Rows(intI).FindControl("UsrCtrlSerialNo"), Usr_Ctrl_SearchListVer2)
                    Dim txtSerialNoList As TextBox = CType(UsrCtrlSerialNo.FindControl("txtsearch"), TextBox)
                    Dim txtEHSerialID As TextBox = CType(grdSerialNo.Rows(intI).FindControl("txtEHSerialID"), TextBox)
                    Dim HidQuantity As TextBox = CType(grdSerialNo.Rows(intI).FindControl("HidQuantity"), TextBox)
                    If Not IsDBNull(dtSerialNo.Rows(intI)("Quantity")) Then
                        txtQuantity.Text = dtSerialNo.Rows(intI)("Quantity")
                        HidQuantity.Text = dtSerialNo.Rows(intI)("HidQuantity")
                        txtSerialNo.Text = dtSerialNo.Rows(intI)("SerialNo")
                        txtEHSerialID.Text = dtSerialNo.Rows(intI)("EHSerialID")
                        UsrCtrlSerialNo.UsrCtrlText = dtSerialNo.Rows(intI)("SerialNo")
                        UsrCtrlSerialNo.UsrCtrlValue = dtSerialNo.Rows(intI)("EHSerialID")
                        If CInt(dtSerialNo.Rows(intI)("HSerialID")) > 0 Then
                            UsrCtrlSerialNo.UsrCtrlEnabled = False
                        End If
                        UsrCtrlSerialNo.UsrCtrl_AcceptChanges()
                        'txtSerialNoList.Text = dtSerialNo.Rows(intI)("SerialNo")
                        'UsrCtrlSerialNo.UsrCtrl_AcceptChanges()
                        If CInt(HidSerialType.Value) <> 3 Then
                            txtQuantity.Enabled = False
                        End If
                    End If
                    'If dtSerialNo.Rows(intI)("ICURRENT_AMD") = "I" Then
                    '    txtSerialNo.Enabled = True
                    'Else
                    '    txtSerialNo.Enabled = False
                    'End If
                Next
            End If
        Catch ex As Exception

        End Try
    End Sub

    Public Sub sb_GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaSerialNoEvents.sb_GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
    End Sub

    Public Sub sb_grdSerialNo_RowDeleting(ByVal intind As Integer) Implements ITIdeaSerialNoEvents.sb_grdSerialNo_RowDeleting
        Dim lblQtyErrMsg As Label = CType(Me.ParentObj.FindControl("lblQtyErrMsg"), Label)
        Dim hidOtherDelete As HiddenField = CType(Me.ParentObj.FindControl("hidOtherDelete"), HiddenField)
        Dim grdSerialNo As GridView = CType(Me.ParentObj.FindControl("grdSerialNo"), GridView)
        Dim HidSerialType As HiddenField = CType(Me.ParentObj.FindControl("HidSerialType"), HiddenField)
        Dim upnlSerialNo As UpdatePanel = CType(Me.ParentObj.FindControl("upnlSerialNo"), UpdatePanel)
        Dim intI As Integer
        Dim intIndex As Integer
        Dim strSummaryDelFalg As String = ""
        Try
            Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim dtSno As New DataTable
            dt = CType(HttpContext.Current.Session("DT_PIssuesSerialNo" + "_" + GID), System.Data.DataTable)
            dt.Rows(intind)("ICURRENT_AMD") = "D"
            For intIndex = 0 To dt.Rows.Count - 1
                If dt.Rows(intIndex)("ICURRENT_AMD") <> "D" Then
                    Dim txtQuantity As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("txtQuantity"), TextBox)
                    Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("txtSerialNo"), TextBox)
                    Dim txtEHSerialID As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("txtEHSerialID"), TextBox)
                    Dim HidQuantity As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("HidQuantity"), TextBox)
                    dt.Rows(intIndex)("VoucherSerialID") = grdSerialNo.Rows(intIndex).Cells(0).Text
                    dt.Rows(intIndex)("VoucherDetailID") = grdSerialNo.Rows(intIndex).Cells(1).Text
                    dt.Rows(intIndex)("VoucherID") = grdSerialNo.Rows(intIndex).Cells(2).Text
                    dt.Rows(intIndex)("VoucherLineID") = grdSerialNo.Rows(intIndex).Cells(3).Text
                    dt.Rows(intIndex)("ItemID") = grdSerialNo.Rows(intIndex).Cells(4).Text
                    dt.Rows(intIndex)("SerialNo") = txtSerialNo.Text
                    dt.Rows(intIndex)("Quantity") = txtQuantity.Text
                    dt.Rows(intIndex)("EHSerialID") = txtEHSerialID.Text
                    dt.Rows(intIndex)("HSerialID") = grdSerialNo.Rows(intIndex).Cells(9).Text
                    dt.Rows(intI)("AllowDeletion") = grdSerialNo.Rows(intI).Cells(10).Text
                    dt.Rows(intIndex)("ICURRENT_AMD") = grdSerialNo.Rows(intIndex).Cells(11).Text
                    dt.Rows(intIndex)("PartNumber") = grdSerialNo.Rows(intIndex).Cells(12).Text
                    dt.Rows(intIndex)("HidQuantity") = HidQuantity.Text
                Else
                    dt.Rows(intIndex)("EHSerialID") = 0
                End If
            Next
            dt.AcceptChanges()
            HttpContext.Current.Session("DT_PIssuesSerialNo" + "_" + GID) = dt
            dt.AcceptChanges()

            If Not HttpContext.Current.Session("DT_PIssuesSerialNoID" + "_" + GID) Is Nothing Then
                hidOtherDelete.Value = HttpContext.Current.Session("DT_PIssuesSerialNoID" + "_" + GID)
            End If
            If dt.Rows(intind)("AllowDeletion") = 1 Then
                lblQtyErrMsg.Text = "Cannot Delete this SerialNO"
                upnlSerialNo.Update()
            Else
                If dt.Rows(intind)("VoucherSerialID") <> 0 Then
                    If hidOtherDelete.Value = "" Then
                        hidOtherDelete.Value = CType(dt.Rows(intind)("HSerialID"), String)
                    Else
                        hidOtherDelete.Value &= "," & CType(dt.Rows(intind)("HSerialID"), String)
                    End If
                    'hidOtherDelete.Value += CType(dt.Rows(intind)("VoucherSerialID"), String) & ","
                    HttpContext.Current.Session("DT_PIssuesSerialNoID" + "_" + GID) = hidOtherDelete.Value
                End If

                strSummaryDelFalg = HttpContext.Current.Session("serialSummaryDelFlag" + "_" + GID)

                If strSummaryDelFalg = "" Then
                    strSummaryDelFalg = dt.Rows(intind)("EHSerialID") 'dt.Rows(intind)("VoucherDetailID") & "," & dt.Rows(intind)("ItemID") & "," & dt.Rows(intind)("HSerialID")
                Else
                    strSummaryDelFalg = strSummaryDelFalg & "," & dt.Rows(intind)("EHSerialID")
                End If

                HttpContext.Current.Session("serialSummaryDelFlag" + "_" + GID) = strSummaryDelFalg
                If (dt.Rows(intind)("ICURRENT_AMD") = "D") Then
                    dt.Rows(intind).Delete()
                End If

                dt.AcceptChanges()
                HttpContext.Current.Session("DT_PIssuesSerialNo" + "_" + GID) = dt
                grdSerialNo.DataSource = dt
                grdSerialNo.DataBind()
            End If

            If strSummaryDelFalg = "" Then
                HttpContext.Current.Session("DT_PIssuesSerialNoID" + "_" + GID) = Nothing
            End If

            For intI = 0 To grdSerialNo.Rows.Count - 1
                Dim txtQuantity As TextBox = CType(grdSerialNo.Rows(intI).FindControl("txtQuantity"), TextBox)
                Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(intI).FindControl("txtSerialNo"), TextBox)
                Dim txtEHSerialID As TextBox = CType(grdSerialNo.Rows(intI).FindControl("txtEHSerialID"), TextBox)
                Dim UsrCtrlSerialNo As Usr_Ctrl_SearchListVer2 = CType(grdSerialNo.Rows(intI).FindControl("UsrCtrlSerialNo"), Usr_Ctrl_SearchListVer2)
                Dim HidQuantity As TextBox = CType(grdSerialNo.Rows(intI).FindControl("HidQuantity"), TextBox)
                If Not IsDBNull(dt.Rows(intI)("Quantity")) Then
                    txtQuantity.Text = dt.Rows(intI)("Quantity")
                    HidQuantity.Text = dt.Rows(intI)("HidQuantity")
                    txtSerialNo.Text = dt.Rows(intI)("SerialNo")
                    txtEHSerialID.Text = dt.Rows(intI)("EHSerialID")
                    UsrCtrlSerialNo.UsrCtrlText = dt.Rows(intI)("SerialNo")
                    UsrCtrlSerialNo.UsrCtrlValue = dt.Rows(intI)("EHSerialID")
                    If CInt(dt.Rows(intI)("HSerialID")) > 0 Then
                        UsrCtrlSerialNo.UsrCtrlEnabled = False
                    End If
                    UsrCtrlSerialNo.UsrCtrl_AcceptChanges()
                    If CInt(HidSerialType.Value) <> 3 Then
                        txtQuantity.Enabled = False
                    End If
                End If
            Next
        Catch ex As Exception

        End Try
    End Sub

    Public Sub sb_LoadSerialNo() Implements ITIdeaSerialNoEvents.sb_LoadSerialNo
        Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        If (HttpContext.Current.Session("DT_PIssuesSerialNo" + "_" + GID) Is Nothing) Then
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
            Dim ICURRENT_AMD As New DataColumn("ICURRENT_AMD")
            Dim PartNumber As New DataColumn("PartNumber")
            Dim HidQuantity As New DataColumn("HidQuantity")
            dtSNo.Columns.Add(VoucherSerialID)
            dtSNo.Columns.Add(VoucherDetailID)
            dtSNo.Columns.Add(VoucherID)
            dtSNo.Columns.Add(VoucherLineID)
            dtSNo.Columns.Add(ItemID)
            dtSNo.Columns.Add(SerialNo)
            dtSNo.Columns.Add(Quantity)
            dtSNo.Columns.Add(HSerialID)
            dtSNo.Columns.Add(EHSerialID)
            dtSNo.Columns.Add(AllowDeletion)
            dtSNo.Columns.Add(ICURRENT_AMD)
            dtSNo.Columns.Add(PartNumber)
            dtSNo.Columns.Add(HidQuantity)
            HttpContext.Current.Session("DT_PIssuesSerialNo" + "_" + GID) = dtSNo
        End If
        If (HttpContext.Current.Session("DT_PIssuesSNoSummary" + "_" + GID) Is Nothing) Then
            Dim dtSNoSummary As New DataTable()
            Dim VoucherSerialIDS As New DataColumn("VoucherSerialID")
            Dim VoucherDetailIDS As New DataColumn("VoucherDetailID")
            Dim VoucherIDS As New DataColumn("VoucherID")
            Dim VoucherLineIDS As New DataColumn("VoucherLineID")
            Dim ItemIDS As New DataColumn("ItemID")
            Dim SerialNoS As New DataColumn("SerialNo")
            Dim QuantityS As New DataColumn("Quantity")
            Dim HSerialIDS As New DataColumn("HSerialID")
            Dim EHSerialIDS As New DataColumn("EHSerialID")
            Dim AllowDeletionS As New DataColumn("AllowDeletion")
            Dim ICURRENT_AMDS As New DataColumn("ICURRENT_AMD")
            Dim PartNumber As New DataColumn("PartNumber")
            Dim HidQuantity As New DataColumn("HidQuantity")
            dtSNoSummary.Columns.Add(VoucherSerialIDS)
            dtSNoSummary.Columns.Add(VoucherDetailIDS)
            dtSNoSummary.Columns.Add(VoucherIDS)
            dtSNoSummary.Columns.Add(VoucherLineIDS)
            dtSNoSummary.Columns.Add(ItemIDS)
            dtSNoSummary.Columns.Add(SerialNoS)
            dtSNoSummary.Columns.Add(QuantityS)
            dtSNoSummary.Columns.Add(HSerialIDS)
            dtSNoSummary.Columns.Add(EHSerialIDS)
            dtSNoSummary.Columns.Add(AllowDeletionS)
            dtSNoSummary.Columns.Add(ICURRENT_AMDS)
            dtSNoSummary.Columns.Add(PartNumber)
            dtSNoSummary.Columns.Add(HidQuantity)
            HttpContext.Current.Session("DT_PIssuesSNoSummary" + "_" + GID) = dtSNoSummary
        End If
    End Sub

    Public Sub sb_SerialNo() Implements ITIdeaSerialNoEvents.sb_SerialNo
        Dim HidSerialType As HiddenField = CType(Me.ParentObj.FindControl("HidSerialType"), HiddenField)
        Dim HidSoQty As HiddenField = CType(Me.ParentObj.FindControl("HidSoQty"), HiddenField)
        Dim HidSoPack As HiddenField = CType(Me.ParentObj.FindControl("HidSoPack"), HiddenField)
        Dim HidSODetailID As HiddenField = CType(Me.ParentObj.FindControl("HidSODetailID"), HiddenField)
        Dim HidItemID As HiddenField = CType(Me.ParentObj.FindControl("HidItemID"), HiddenField)
        Dim HidSoScale As HiddenField = CType(Me.ParentObj.FindControl("HidSoScale"), HiddenField)
        Dim grdSerialNo As GridView = CType(Me.ParentObj.FindControl("grdSerialNo"), GridView)
        Dim HidSNoType As HiddenField = CType(Me.ParentObj.FindControl("HidSNoType"), HiddenField)
        Dim pnlSerialNo As Panel = CType(Me.ParentObj.FindControl("pnlSerialNo"), Panel)
        Dim upnlSerialNo As UpdatePanel = CType(Me.ParentObj.FindControl("upnlSerialNo"), UpdatePanel)
        Dim HidUpdateMod As HiddenField = CType(Me.ParentObj.FindControl("HidUpdateMod"), HiddenField)
        Dim UpnlHidden As UpdatePanel = CType(Me.ParentObj.FindControl("UpnlHidden"), UpdatePanel)
        Dim lblQtyErrMsg As Label = CType(Me.ParentObj.FindControl("lblQtyErrMsg"), Label)
        Dim HidPartNumber As HiddenField = CType(Me.ParentObj.FindControl("HidPartNumber"), HiddenField)
        lblQtyErrMsg.Text = ""
        Dim intI As Integer
        Try
            Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim intIndex As Integer
            Dim dtSerialNo As DataTable = CType(HttpContext.Current.Session("DT_PIssuesSerialNo" + "_" + GID), DataTable)
            Dim dr As DataRow
            Dim intCountOffSNo As Integer
            If CInt(HidSerialType.Value) = 1 Then
                intCountOffSNo = CInt(HidSoQty.Value)
            ElseIf CInt(HidSerialType.Value) = 2 Then
                intCountOffSNo = CInt(HidSoPack.Value)
            ElseIf CInt(HidSerialType.Value) = 3 Then
                intCountOffSNo = 1
            End If
            'If CInt(HidSoScale.Value) = 0 Then
            '    intCountOffSNo = CInt(HidSoQty.Value)
            'Else
            '    intCountOffSNo = CInt(HidSoPack.Value)
            'End If

            If HidUpdateMod.Value = "0" Then
                dtSerialNo.Rows.Clear()
                dtSerialNo.AcceptChanges()
                HttpContext.Current.Session("DT_PIssuesSerialNo" + "_" + GID) = dtSerialNo
            End If

            If Not dtSerialNo Is Nothing Then
                If dtSerialNo.Rows.Count > 0 Then
                    If CInt(dtSerialNo.Rows(0)("ItemID")) <> CInt(HidItemID.Value) Then
                        dtSerialNo.Rows.Clear()
                        dtSerialNo.AcceptChanges()
                    End If
                    If dtSerialNo.Rows.Count > CInt(intCountOffSNo) Then
                        'For intIndex = dtSerialNo.Rows.Count - 1 To CInt(intCountOffSNo) Step -1
                        '    If CInt(dtSerialNo.Rows(intIndex)("VoucherSerialID")) = 0 Then
                        '        dtSerialNo.Rows.RemoveAt(intIndex)
                        '    Else
                        '        dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = "D"
                        '    End If
                        'Next
                    Else
                        For intIndex = dtSerialNo.Rows.Count To CInt(intCountOffSNo) - 1
                            dr = dtSerialNo.NewRow
                            dr("VoucherSerialID") = "0"
                            dr("VoucherDetailID") = HidSODetailID.Value
                            dr("VoucherID") = "0"
                            dr("VoucherLineID") = "0"
                            dr("ItemID") = HidItemID.Value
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
                            dr("AllowDeletion") = "0"
                            dr("ICURRENT_AMD") = "I"
                            dr("PartNumber") = HidPartNumber.Value
                            dtSerialNo.Rows.Add(dr)
                        Next
                    End If
                    dtSerialNo.AcceptChanges()
                    HttpContext.Current.Session("DT_PIssuesSerialNo" + "_" + GID) = dtSerialNo
                    Dim dtSnoTot As New DataTable
                    dtSnoTot = dtSerialNo.Copy()
                    For intI = 0 To dtSnoTot.Rows.Count - 1
                        If dtSnoTot.Rows(intI)("ICURRENT_AMD") = "D" Then
                            dtSnoTot.Rows(intI).Delete()
                        End If
                    Next
                    dtSnoTot.AcceptChanges()
                    grdSerialNo.DataSource = dtSnoTot
                    grdSerialNo.DataBind()
                    'grdSerialNo.DataSource = dtSerialNo
                    'grdSerialNo.DataBind()
                    For intI = 0 To grdSerialNo.Rows.Count - 1
                        Dim txtQuantity As TextBox = CType(grdSerialNo.Rows(intI).FindControl("txtQuantity"), TextBox)
                        Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(intI).FindControl("txtSerialNo"), TextBox)
                        Dim UsrCtrlSerialNo As Usr_Ctrl_SearchListVer2 = CType(grdSerialNo.Rows(intI).FindControl("UsrCtrlSerialNo"), Usr_Ctrl_SearchListVer2)
                        Dim txtSerialNoList As TextBox = CType(UsrCtrlSerialNo.FindControl("txtsearch"), TextBox)
                        Dim txtEHSerialID As TextBox = CType(grdSerialNo.Rows(intI).FindControl("txtEHSerialID"), TextBox)
                        Dim HidQuantity As TextBox = CType(grdSerialNo.Rows(intI).FindControl("HidQuantity"), TextBox)
                        If Not IsDBNull(dtSnoTot.Rows(intI)("Quantity")) Then
                            txtQuantity.Text = dtSnoTot.Rows(intI)("Quantity")
                            HidQuantity.Text = dtSnoTot.Rows(intI)("HidQuantity")
                            txtSerialNo.Text = dtSnoTot.Rows(intI)("SerialNo")
                            'txtSerialNoList.Text = dtSnoTot.Rows(intI)("SerialNo")
                            UsrCtrlSerialNo.UsrCtrlText = dtSnoTot.Rows(intI)("SerialNo")
                            UsrCtrlSerialNo.UsrCtrlValue = dtSnoTot.Rows(intI)("EHSerialID")
                            txtEHSerialID.Text = dtSnoTot.Rows(intI)("EHSerialID")
                            If CInt(dtSnoTot.Rows(intI)("HSerialID")) > 0 Then
                                UsrCtrlSerialNo.UsrCtrlEnabled = False
                            ElseIf grdSerialNo.Rows(intI).Cells(11).Text <> "I" Then
                                UsrCtrlSerialNo.UsrCtrlEnabled = False
                            End If
                            UsrCtrlSerialNo.UsrCtrl_AcceptChanges()
                            If CInt(HidSNoType.Value) <> 3 Then
                                txtQuantity.Enabled = False
                            End If
                        End If
                    Next
                Else
                    For intIndex = 0 To CInt(intCountOffSNo) - 1
                        dr = dtSerialNo.NewRow
                        dr("VoucherSerialID") = "0"
                        dr("VoucherDetailID") = HidSODetailID.Value
                        dr("VoucherID") = "0"
                        dr("VoucherLineID") = "0"
                        dr("ItemID") = HidItemID.Value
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
                        dr("AllowDeletion") = "0"
                        dr("ICURRENT_AMD") = "I"
                        dr("PartNumber") = HidPartNumber.Value
                        dtSerialNo.Rows.Add(dr)
                    Next
                    dtSerialNo.AcceptChanges()
                    HttpContext.Current.Session("DT_PIssuesSerialNo" + "_" + GID) = dtSerialNo
                    grdSerialNo.DataSource = dtSerialNo
                    grdSerialNo.DataBind()
                    For intI = 0 To grdSerialNo.Rows.Count - 1
                        Dim txtQuantity As TextBox = CType(grdSerialNo.Rows(intI).FindControl("txtQuantity"), TextBox)
                        Dim HidQuantity As TextBox = CType(grdSerialNo.Rows(intI).FindControl("HidQuantity"), TextBox)
                        Dim UsrCtrlSerialNo As Usr_Ctrl_SearchListVer2 = CType(grdSerialNo.Rows(intI).FindControl("UsrCtrlSerialNo"), Usr_Ctrl_SearchListVer2)
                        If Not IsDBNull(dtSerialNo.Rows(intI)("Quantity")) Then
                            txtQuantity.Text = dtSerialNo.Rows(intI)("Quantity")
                            HidQuantity.Text = dtSerialNo.Rows(intI)("HidQuantity")
                            'If CInt(HidSoScale.Value) = 0 Then

                            If CInt(dtSerialNo.Rows(intI)("HSerialID")) > 0 Then
                                UsrCtrlSerialNo.UsrCtrlEnabled = False
                            ElseIf grdSerialNo.Rows(intI).Cells(11).Text <> "I" Then
                                UsrCtrlSerialNo.UsrCtrlEnabled = False
                            End If
                            If CInt(HidSerialType.Value) <> 3 Then
                                txtQuantity.Enabled = False
                            End If
                        End If
                    Next
                End If
            End If
            pnlSerialNo.Style.Add("display", "table-cell")
            upnlSerialNo.Update()
        Catch ex As Exception

        End Try
    End Sub

    Public Sub sb_SNoSessionAdd() Implements ITIdeaSerialNoEvents.sb_SNoSessionAdd
        Dim grdSerialNo As GridView = CType(Me.ParentObj.FindControl("grdSerialNo"), GridView)
        Dim lblQtyErrMsg As Label = CType(Me.ParentObj.FindControl("lblQtyErrMsg"), Label)
        Dim HidAllowedSoQty As HiddenField = CType(Me.ParentObj.FindControl("HidAllowedSoQty"), HiddenField)
        Dim HidPackCount As HiddenField = CType(Me.ParentObj.FindControl("HidPackCount"), HiddenField)
        Dim pnlSerialNo As Panel = CType(Me.ParentObj.FindControl("pnlSerialNo"), Panel)
        Dim upnlSerialNo As UpdatePanel = CType(Me.ParentObj.FindControl("upnlSerialNo"), UpdatePanel)
        Dim HidSerialType As HiddenField = CType(Me.ParentObj.FindControl("HidSerialType"), HiddenField)
        Dim HidUpdateMod As HiddenField = CType(Me.ParentObj.FindControl("HidUpdateMod"), HiddenField)
        Dim UpnlHidden As UpdatePanel = CType(Me.ParentObj.FindControl("UpnlHidden"), UpdatePanel)
        Dim HidSerialFlag As HiddenField = CType(Me.ParentObj.FindControl("HidSNoFlag"), HiddenField)

        Try
            Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim dtSerialNo As DataTable = CType(HttpContext.Current.Session("DT_PIssuesSerialNo" + "_" + GID), DataTable)
            Dim dtSNoSummary As DataTable = CType(HttpContext.Current.Session("DT_PIssuesSNoSummary" + "_" + GID), DataTable)
            Dim intIndex As Integer
            Dim intIndexJ As Integer
            Dim dblTotalQty As Double = 0
            Dim strErrorMsg As String = ""
            lblQtyErrMsg.Text = ""
            'Assigning value to usercontrol serial no 19-Jan-2015 Umai 
            For intIndex = 0 To grdSerialNo.Rows.Count - 1

                Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("txtSerialNo"), TextBox)
                Dim txtEHSerialID As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("txtEHSerialID"), TextBox)
                '''''''''''''''''
                Dim UsrCtrlSerialNo As Usr_Ctrl_SearchListVer2 = CType(grdSerialNo.Rows(intIndex).FindControl("UsrCtrlSerialNo"), Usr_Ctrl_SearchListVer2)
                If txtEHSerialID.Text <> "" Then
                    UsrCtrlSerialNo.UsrCtrlText = txtSerialNo.Text
                    UsrCtrlSerialNo.UsrCtrlValue = txtEHSerialID.Text
                End If
                If CInt(grdSerialNo.Rows(intIndex).Cells(9).Text) > 0 Then
                    UsrCtrlSerialNo.UsrCtrlEnabled = False
                ElseIf grdSerialNo.Rows(intIndex).Cells(11).Text <> "I" Then
                    UsrCtrlSerialNo.UsrCtrlEnabled = False
                End If
                UsrCtrlSerialNo.UsrCtrl_AcceptChanges()

                '''''''''''''''''''''''''''

                For intIndexJ = intIndex + 1 To grdSerialNo.Rows.Count - 1
                    Dim txtSerialNoJ As TextBox = CType(grdSerialNo.Rows(intIndexJ).FindControl("txtSerialNo"), TextBox)
                    If (Trim(txtSerialNo.Text) = Trim(txtSerialNoJ.Text) And Trim(txtSerialNo.Text) <> "") Then
                        strErrorMsg = strErrorMsg & txtSerialNo.Text & Chr(13)
                        Dim UsrCtrlSerialNo1 As Usr_Ctrl_SearchListVer2 = CType(grdSerialNo.Rows(intIndexJ).FindControl("UsrCtrlSerialNo"), Usr_Ctrl_SearchListVer2)
                        Dim txtQuantity1 As TextBox = CType(grdSerialNo.Rows(intIndexJ).FindControl("txtQuantity"), TextBox)
                        Dim HidQuantity1 As TextBox = CType(grdSerialNo.Rows(intIndexJ).FindControl("HidQuantity"), TextBox)
                        Dim txtSerialNo1 As TextBox = CType(grdSerialNo.Rows(intIndexJ).FindControl("txtSerialNo"), TextBox)
                        Dim txtEHSerialID1 As TextBox = CType(grdSerialNo.Rows(intIndexJ).FindControl("txtEHSerialID"), TextBox)
                        dtSerialNo.Rows(intIndexJ - 1)("VoucherSerialID") = grdSerialNo.Rows(intIndexJ).Cells(0).Text
                        dtSerialNo.Rows(intIndexJ - 1)("VoucherDetailID") = grdSerialNo.Rows(intIndexJ).Cells(1).Text
                        dtSerialNo.Rows(intIndexJ - 1)("VoucherID") = grdSerialNo.Rows(intIndexJ).Cells(2).Text
                        dtSerialNo.Rows(intIndexJ - 1)("VoucherLineID") = grdSerialNo.Rows(intIndexJ).Cells(3).Text
                        dtSerialNo.Rows(intIndexJ - 1)("ItemID") = grdSerialNo.Rows(intIndexJ).Cells(4).Text
                        dtSerialNo.Rows(intIndexJ - 1)("SerialNo") = txtSerialNoJ.Text
                        dtSerialNo.Rows(intIndexJ - 1)("Quantity") = txtQuantity1.Text
                        dblTotalQty = dblTotalQty + txtQuantity1.Text
                        dtSerialNo.Rows(intIndexJ - 1)("EHSerialID") = txtEHSerialID1.Text
                        dtSerialNo.Rows(intIndexJ - 1)("HSerialID") = grdSerialNo.Rows(intIndexJ).Cells(9).Text
                        dtSerialNo.Rows(intIndexJ - 1)("AllowDeletion") = grdSerialNo.Rows(intIndexJ).Cells(10).Text
                        dtSerialNo.Rows(intIndexJ - 1)("ICURRENT_AMD") = grdSerialNo.Rows(intIndexJ).Cells(11).Text
                        dtSerialNo.Rows(intIndexJ - 1)("PartNumber") = grdSerialNo.Rows(intIndexJ).Cells(12).Text
                        dtSerialNo.Rows(intIndexJ - 1)("HidQuantity") = HidQuantity1.Text

                        txtSerialNoJ.Text = ""
                    Else
                        'Dim UsrCtrlSerialNo1 As Usr_Ctrl_SearchListVer2 = CType(grdSerialNo.Rows(intIndexJ).FindControl("UsrCtrlSerialNo"), Usr_Ctrl_SearchListVer2)
                        'Dim txtQuantity1 As TextBox = CType(grdSerialNo.Rows(intIndexJ).FindControl("txtQuantity"), TextBox)
                        'Dim HidQuantity1 As TextBox = CType(grdSerialNo.Rows(intIndexJ).FindControl("HidQuantity"), TextBox)
                        'Dim txtSerialNo1 As TextBox = CType(grdSerialNo.Rows(intIndexJ).FindControl("txtSerialNo"), TextBox)
                        'Dim txtEHSerialID1 As TextBox = CType(grdSerialNo.Rows(intIndexJ).FindControl("txtEHSerialID"), TextBox)
                        'dtSerialNo.Rows(intIndex)("VoucherSerialID") = grdSerialNo.Rows(intIndexJ).Cells(0).Text
                        'dtSerialNo.Rows(intIndex)("VoucherDetailID") = grdSerialNo.Rows(intIndexJ).Cells(1).Text
                        'dtSerialNo.Rows(intIndex)("VoucherID") = grdSerialNo.Rows(intIndexJ).Cells(2).Text
                        'dtSerialNo.Rows(intIndex)("VoucherLineID") = grdSerialNo.Rows(intIndexJ).Cells(3).Text
                        'dtSerialNo.Rows(intIndex)("ItemID") = grdSerialNo.Rows(intIndexJ).Cells(4).Text

                        'dtSerialNo.Rows(intIndex)("Quantity") = txtQuantity1.Text
                        'dblTotalQty = dblTotalQty + txtQuantity1.Text
                        'dtSerialNo.Rows(intIndex)("EHSerialID") = txtEHSerialID.Text
                        'dtSerialNo.Rows(intIndex)("HSerialID") = grdSerialNo.Rows(intIndexJ).Cells(9).Text
                        'dtSerialNo.Rows(intIndex)("AllowDeletion") = grdSerialNo.Rows(intIndexJ).Cells(10).Text
                        'dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = grdSerialNo.Rows(intIndexJ).Cells(11).Text
                        'dtSerialNo.Rows(intIndex)("PartNumber") = grdSerialNo.Rows(intIndexJ).Cells(12).Text
                        'dtSerialNo.Rows(intIndex)("HidQuantity") = HidQuantity1.Text

                    End If
                Next
            Next
            dtSerialNo.AcceptChanges()
            HttpContext.Current.Session("DT_PIssuesSerialNo" + "_" + GID) = dtSerialNo
            If strErrorMsg <> "" Then
                HidSerialFlag.Value = ""
                lblQtyErrMsg.Text = "Same Serial No for this Active Grid Details " & strErrorMsg
                ' Exit Sub
            End If

            'For intIndex = 0 To grdSerialNo.Rows.Count - 1
            '    Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("txtSerialNo"), TextBox)
            '    For intIndexJ = intIndex + 1 To grdSerialNo.Rows.Count - 1
            '        Dim txtSerialNoJ As TextBox = CType(grdSerialNo.Rows(intIndexJ).FindControl("txtSerialNo"), TextBox)
            '        If txtSerialNo.Text = txtSerialNoJ.Text Then
            '            strErrorMsg = strErrorMsg & txtSerialNo.Text & Chr(13)
            '        End If
            '    Next
            'Next
            'If strErrorMsg <> "" Then
            '    HidSerialFlag.Value = ""
            '    lblQtyErrMsg.Text = "Same Serial No for this Active Grid Details" & strErrorMsg
            '    Exit Sub
            'End If

            If dtSNoSummary.Rows.Count > 0 Then
                For intIndex = 0 To grdSerialNo.Rows.Count - 1
                    If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = "I" Then
                        Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("txtSerialNo"), TextBox)
                        For intIndexJ = 0 To dtSNoSummary.Rows.Count - 1
                            Dim txtSerialNoJ As String = dtSNoSummary.Rows(intIndexJ)("SerialNo")
                            If txtSerialNo.Text = txtSerialNoJ And grdSerialNo.Rows(intIndex).Cells(4).Text = dtSNoSummary.Rows(intIndexJ)("ItemID") Then
                                strErrorMsg = strErrorMsg & txtSerialNo.Text & Chr(13)
                            End If
                        Next
                    Else
                        Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("txtSerialNo"), TextBox)
                        For intIndexJ = 0 To dtSNoSummary.Rows.Count - 1
                            Dim txtSerialNoJ As String = dtSNoSummary.Rows(intIndexJ)("SerialNo")
                            If dtSNoSummary.Rows(intIndexJ)("VoucherDetailID") <> dtSerialNo.Rows(intIndex)("VoucherDetailID") Then
                                If txtSerialNo.Text = txtSerialNoJ And grdSerialNo.Rows(intIndex).Cells(4).Text = dtSNoSummary.Rows(intIndexJ)("ItemID") Then
                                    strErrorMsg = strErrorMsg & txtSerialNo.Text & Chr(13)
                                End If
                            End If
                        Next
                    End If
                Next
                If strErrorMsg <> "" Then
                    HidSerialFlag.Value = ""
                    lblQtyErrMsg.Text = "Same Serial No for " & strErrorMsg
                    Exit Sub
                End If
            End If
            'Already serial no validation checked umai 17-Jan-2015
            'For intIndex = 0 To grdSerialNo.Rows.Count - 1
            '    Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("txtSerialNo"), TextBox)
            '    If txtSerialNo.Text = "" Then
            '        strErrorMsg = "SerialNo should not be Emty"
            '    End If
            'Next
            If strErrorMsg <> "" Then
                lblQtyErrMsg.Text = strErrorMsg
                Exit Sub
            End If
            For intIndex = 0 To grdSerialNo.Rows.Count - 1
                Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("txtSerialNo"), TextBox)
                Dim txtQuantity As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("txtQuantity"), TextBox)
                Dim HidQuantity As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("HidQuantity"), TextBox)
                If txtQuantity.Text = "" Then
                    strErrorMsg &= txtSerialNo.Text & " Quantity should not be Empty" & Chr(13)
                End If
            Next
            If strErrorMsg <> "" Then
                lblQtyErrMsg.Text = strErrorMsg
                Exit Sub
            End If
            intIndexJ = 0
            For intIndex = 0 To dtSerialNo.Rows.Count - 1
                If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") <> "D" Then
                    Dim UsrCtrlSerialNo As Usr_Ctrl_SearchListVer2 = CType(grdSerialNo.Rows(intIndexJ).FindControl("UsrCtrlSerialNo"), Usr_Ctrl_SearchListVer2)
                    Dim txtQuantity As TextBox = CType(grdSerialNo.Rows(intIndexJ).FindControl("txtQuantity"), TextBox)
                    Dim HidQuantity As TextBox = CType(grdSerialNo.Rows(intIndexJ).FindControl("HidQuantity"), TextBox)
                    Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(intIndexJ).FindControl("txtSerialNo"), TextBox)
                    Dim txtEHSerialID As TextBox = CType(grdSerialNo.Rows(intIndexJ).FindControl("txtEHSerialID"), TextBox)
                    dtSerialNo.Rows(intIndex)("VoucherSerialID") = grdSerialNo.Rows(intIndexJ).Cells(0).Text
                    dtSerialNo.Rows(intIndex)("VoucherDetailID") = grdSerialNo.Rows(intIndexJ).Cells(1).Text
                    dtSerialNo.Rows(intIndex)("VoucherID") = grdSerialNo.Rows(intIndexJ).Cells(2).Text
                    dtSerialNo.Rows(intIndex)("VoucherLineID") = grdSerialNo.Rows(intIndexJ).Cells(3).Text
                    dtSerialNo.Rows(intIndex)("ItemID") = grdSerialNo.Rows(intIndexJ).Cells(4).Text
                    dtSerialNo.Rows(intIndex)("SerialNo") = txtSerialNo.Text
                    dtSerialNo.Rows(intIndex)("Quantity") = txtQuantity.Text
                    dblTotalQty = dblTotalQty + txtQuantity.Text
                    dtSerialNo.Rows(intIndex)("EHSerialID") = txtEHSerialID.Text
                    dtSerialNo.Rows(intIndex)("HSerialID") = grdSerialNo.Rows(intIndexJ).Cells(9).Text
                    dtSerialNo.Rows(intIndex)("AllowDeletion") = grdSerialNo.Rows(intIndexJ).Cells(10).Text
                    dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = grdSerialNo.Rows(intIndexJ).Cells(11).Text
                    dtSerialNo.Rows(intIndex)("PartNumber") = grdSerialNo.Rows(intIndexJ).Cells(12).Text
                    dtSerialNo.Rows(intIndex)("HidQuantity") = HidQuantity.Text

                    'Assigning User Control Value umai
                    If txtEHSerialID.Text <> "" Then
                        UsrCtrlSerialNo.UsrCtrlText = txtSerialNo.Text
                        UsrCtrlSerialNo.UsrCtrlValue = txtEHSerialID.Text
                    End If

                    If CInt(grdSerialNo.Rows(intIndexJ).Cells(9).Text) > 0 Then
                        UsrCtrlSerialNo.UsrCtrlEnabled = False
                    ElseIf grdSerialNo.Rows(intIndex).Cells(11).Text <> "I" Then
                        UsrCtrlSerialNo.UsrCtrlEnabled = False
                    End If
                    UsrCtrlSerialNo.UsrCtrl_AcceptChanges()
                    intIndexJ = intIndexJ + 1
                End If
            Next
            HidAllowedSoQty.Value = dblTotalQty
            'If CInt(HidSerialType.Value) = 2 Then
            If CInt(HidSerialType.Value) <> 0 Then
                HidPackCount.Value = dtSerialNo.Rows.Count
            End If
            dtSerialNo.AcceptChanges()
            HttpContext.Current.Session("DT_PIssuesSerialNo" + "_" + GID) = dtSerialNo


            If (strErrorMsg <> "" Or HidSerialFlag.Value = "") Then
                upnlSerialNo.Update()
                Exit Sub
            End If

            pnlSerialNo.Style.Add("display", "none")
            lblQtyErrMsg.Text = ""
            upnlSerialNo.Update()
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            'Umai changed txt_pkg id 17-Jan-2015 
            Dim txt_Packing As TextBox = CType(headerRow.FindControl("txt_PKG"), TextBox)
            objGridGen.sb_FocusTxt("txt_PKG", ParentObj, usrctrlSecondLevel)
            HidUpdateMod.Value = "1"
            UpnlHidden.Update()

        Catch ex As Exception

        End Try
    End Sub
End Class
