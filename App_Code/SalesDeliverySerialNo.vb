Imports Microsoft.VisualBasic
Imports System.Object
Imports System.Data
Public Class SalesDeliverySerialNo
    Implements ITIdeaSerialNoEvents
    Dim dt As New DataTable
    Dim objGridGen As New GridGen
    Dim ParentObj As System.Web.UI.Control
    Dim usrctrThirdLevel As New UserControl
    Dim usrctrlSecondLevel As New usrctrl_IdeaGridVer21
    Shared serialDCSummDelFlag As String
    Dim dbac As New DBAccess.DBAccess
    Public Sub grdSerialNo_RowCommand() Implements ITIdeaSerialNoEvents.grdSerialNo_RowCommand

        Dim intI As Integer
        Dim grdSerialNo As GridView = CType(Me.ParentObj.FindControl("grdSerialNo"), GridView)
        Dim HidSODetailID As HiddenField = CType(Me.ParentObj.FindControl("HidSODetailID"), HiddenField)
        Dim HidItemID As HiddenField = CType(Me.ParentObj.FindControl("HidItemID"), HiddenField)
        Dim HidSerialType As HiddenField = CType(Me.ParentObj.FindControl("HidSerialType"), HiddenField)
        Dim HidPartNumber As HiddenField = CType(Me.ParentObj.FindControl("HidPartNumber"), HiddenField)
        Dim hidGID As HiddenField = CType(ParentObj.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Try
            Dim dtSerialNo As New DataTable
            Dim dr As DataRow
            Dim intIndex As Integer
            dtSerialNo = CType(HttpContext.Current.Session("DT_SalesDCSerialNo" + "_" + GID), System.Data.DataTable)
            For intIndex = 0 To dtSerialNo.Rows.Count - 1
                If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") <> "D" Then
                    Dim txtQuantity As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("txtQuantity"), TextBox)
                    Dim HidQuantity As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("HidQuantity"), TextBox)
                    Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("txtSerialNo"), TextBox)
                    Dim txtEHSerialID As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("txtEHSerialID"), TextBox)
                    dtSerialNo.Rows(intIndex)("VoucherSerialID") = grdSerialNo.Rows(intIndex).Cells(0).Text
                    dtSerialNo.Rows(intIndex)("VoucherDetailID") = grdSerialNo.Rows(intIndex).Cells(1).Text
                    dtSerialNo.Rows(intIndex)("VoucherID") = grdSerialNo.Rows(intIndex).Cells(2).Text
                    dtSerialNo.Rows(intIndex)("VoucherLineID") = grdSerialNo.Rows(intIndex).Cells(3).Text
                    dtSerialNo.Rows(intIndex)("ItemID") = grdSerialNo.Rows(intIndex).Cells(4).Text
                    dtSerialNo.Rows(intIndex)("SerialNo") = txtSerialNo.Text
                    dtSerialNo.Rows(intIndex)("Quantity") = IIf(txtQuantity.Text = "", 0, txtQuantity.Text)
                    dtSerialNo.Rows(intIndex)("EHSerialID") = txtEHSerialID.Text
                    dtSerialNo.Rows(intIndex)("HSerialID") = grdSerialNo.Rows(intIndex).Cells(9).Text
                    dtSerialNo.Rows(intIndex)("AllowDeletion") = grdSerialNo.Rows(intIndex).Cells(10).Text
                    dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = grdSerialNo.Rows(intIndex).Cells(11).Text
                    dtSerialNo.Rows(intIndex)("PartNumber") = grdSerialNo.Rows(intIndex).Cells(12).Text
                    dtSerialNo.Rows(intIndex)("HidQuantity") = HidQuantity.Text
                End If
            Next


            If Not HttpContext.Current.Session("DT_SalesDCSerialNo" + "_" + GID) Is Nothing Then
                dr = dtSerialNo.NewRow
                dr("VoucherSerialID") = "0"
                dr("VoucherDetailID") = HidSODetailID.Value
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
                dr("AllowDeletion") = "0"
                dr("ICURRENT_AMD") = "I"
                dtSerialNo.Rows.Add(dr)
                dtSerialNo.AcceptChanges()
                HttpContext.Current.Session("DT_SalesDCSerialNo" + "_" + GID) = dtSerialNo
                dtSerialNo.AcceptChanges()
                grdSerialNo.DataSource = dtSerialNo
                grdSerialNo.DataBind()

                For intI = 0 To grdSerialNo.Rows.Count - 1
                    Dim txtQuantity As TextBox = CType(grdSerialNo.Rows(intI).FindControl("txtQuantity"), TextBox)
                    Dim HidQuantity As TextBox = CType(grdSerialNo.Rows(intI).FindControl("HidQuantity"), TextBox)
                    Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(intI).FindControl("txtSerialNo"), TextBox)
                    Dim UsrCtrlSerialNo As Usr_Ctrl_SearchListVer2 = CType(grdSerialNo.Rows(intI).FindControl("UsrCtrlSerialNo"), Usr_Ctrl_SearchListVer2)
                    Dim txtSerialNoList As TextBox = CType(UsrCtrlSerialNo.FindControl("txtsearch"), TextBox)
                    Dim txtEHSerialID As TextBox = CType(grdSerialNo.Rows(intI).FindControl("txtEHSerialID"), TextBox)

                    If Not IsDBNull(dtSerialNo.Rows(intI)("Quantity")) Then
                        txtQuantity.Text = dtSerialNo.Rows(intI)("Quantity")
                        HidQuantity.Text = dtSerialNo.Rows(intI)("HidQuantity")
                        txtSerialNo.Text = dtSerialNo.Rows(intI)("SerialNo")
                        txtEHSerialID.Text = dtSerialNo.Rows(intI)("EHSerialID")
                        If txtEHSerialID.Text <> "" Then
                            UsrCtrlSerialNo.UsrCtrlText = dtSerialNo.Rows(intI)("SerialNo")
                            UsrCtrlSerialNo.UsrCtrlValue = dtSerialNo.Rows(intI)("EHSerialID")
                        End If

                        If CInt(dtSerialNo.Rows(intI)("HSerialID")) > 0 Then
                            UsrCtrlSerialNo.UsrCtrlEnabled = False
                        ElseIf grdSerialNo.Rows(intI).Cells(11).Text <> "I" Then
                            UsrCtrlSerialNo.UsrCtrlEnabled = False
                        End If
                        UsrCtrlSerialNo.UsrCtrl_AcceptChanges()
                        'txtSerialNoList.Text = dtSerialNo.Rows(intI)("SerialNo")
                        'UsrCtrlSerialNo.UsrCtrl_AcceptChanges()
                        If CInt(HidSerialType.Value) <> 3 Then
                            txtQuantity.Enabled = False
                        End If
                    End If
                Next
            End If
            HideCol()
        Catch ex As Exception

        End Try

    End Sub

    Public Sub sb_GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaSerialNoEvents.sb_GetParentObj
        
        Try
            ParentObj = varParentObj
            usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
        Catch ex As Exception
        End Try
    End Sub

    Public Sub sb_grdSerialNo_RowDeleting(ByVal intind As Integer) Implements ITIdeaSerialNoEvents.sb_grdSerialNo_RowDeleting
        Dim lblQtyErrMsg As Label = CType(Me.ParentObj.FindControl("lblQtyErrMsg"), Label)
        Dim upnlSerialNo As UpdatePanel = CType(Me.ParentObj.FindControl("upnlSerialNo"), UpdatePanel)
        Dim hidOtherDelete As HiddenField = CType(Me.ParentObj.FindControl("hidOtherDelete"), HiddenField)
        Dim grdSerialNo As GridView = CType(Me.ParentObj.FindControl("grdSerialNo"), GridView)
        Dim HidSerialType As HiddenField = CType(Me.ParentObj.FindControl("HidSerialType"), HiddenField)
        Dim intI, intIndex As Integer
        lblQtyErrMsg.Text = ""
        Dim serialPRecSummDelFlag As String = ""
        Dim hidGID As HiddenField = CType(ParentObj.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Try
            Dim dtSno As New DataTable
            dt = CType(HttpContext.Current.Session("DT_SalesDCSerialNo" + "_" + GID), System.Data.DataTable)

            For intIndex = 0 To dt.Rows.Count - 1
                If dt.Rows(intIndex)("ICURRENT_AMD") <> "D" Then
                    Dim txtQuantity As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("txtQuantity"), TextBox)
                    Dim HidQuantity As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("HidQuantity"), TextBox)
                    Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("txtSerialNo"), TextBox)
                    Dim txtEHSerialID As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("txtEHSerialID"), TextBox)
                    dt.Rows(intIndex)("VoucherSerialID") = grdSerialNo.Rows(intIndex).Cells(0).Text
                    dt.Rows(intIndex)("VoucherDetailID") = grdSerialNo.Rows(intIndex).Cells(1).Text
                    dt.Rows(intIndex)("VoucherID") = grdSerialNo.Rows(intIndex).Cells(2).Text
                    dt.Rows(intIndex)("VoucherLineID") = grdSerialNo.Rows(intIndex).Cells(3).Text
                    dt.Rows(intIndex)("ItemID") = grdSerialNo.Rows(intIndex).Cells(4).Text
                    dt.Rows(intIndex)("SerialNo") = txtSerialNo.Text
                    dt.Rows(intIndex)("Quantity") = txtQuantity.Text
                    dt.Rows(intIndex)("EHSerialID") = txtEHSerialID.Text
                    dt.Rows(intIndex)("HSerialID") = grdSerialNo.Rows(intIndex).Cells(9).Text
                    dt.Rows(intIndex)("ICURRENT_AMD") = grdSerialNo.Rows(intIndex).Cells(11).Text
                    dt.Rows(intIndex)("PartNumber") = grdSerialNo.Rows(intIndex).Cells(12).Text
                    dt.Rows(intIndex)("HidQuantity") = HidQuantity.Text
                End If
            Next

            dt.AcceptChanges()
            HttpContext.Current.Session("DT_SalesDCSerialNo" + "_" + GID) = dt

            '' ''If Not HttpContext.Current.Session("DT_SalesDCSerialNoID") Is Nothing Then
            '' ''    hidOtherDelete.Value = HttpContext.Current.Session("DT_SalesDCSerialNoID")
            '' ''End If

            If Not HttpContext.Current.Session("serialDCSummDelFlag" + "_" + GID) Is Nothing Then
                serialPRecSummDelFlag = HttpContext.Current.Session("serialDCSummDelFlag" + "_" + GID)
            Else
                serialPRecSummDelFlag = ""
            End If

            If dt.Rows(intind)("AllowDeletion") = 1 Then
                lblQtyErrMsg.Text = "Cannot Delete this SerialNO"
                upnlSerialNo.Update()
            Else
                '' ''If dt.Rows(intind)("VoucherSerialID") <> 0 Then

                '' ''    If hidOtherDelete.Value = "" Then
                '' ''        hidOtherDelete.Value = CType(dt.Rows(intind)("HSerialID"), String)
                '' ''    Else
                '' ''        hidOtherDelete.Value &= "," & CType(dt.Rows(intind)("HSerialID"), String)
                '' ''    End If
                '' ''    HttpContext.Current.Session("DT_SalesDCSerialNoID") = hidOtherDelete.Value
                '' ''End If

                Dim strdcSummFlag As String
                strdcSummFlag = HttpContext.Current.Session("serialDCSummDelFlag" + "_" + GID)

                If strdcSummFlag = "" Then
                    strdcSummFlag = dt.Rows(intind)("EHSerialID") 'dt.Rows(intind)("VoucherDetailID") & "," & dt.Rows(intind)("ItemID") & "," & dt.Rows(intind)("HSerialID")
                Else
                    strdcSummFlag = strdcSummFlag & "," & dt.Rows(intind)("EHSerialID")
                End If

                HttpContext.Current.Session("serialDCSummDelFlag" + "_" + GID) = strdcSummFlag

                dt.Rows(intind).Delete()
                dt.AcceptChanges()
                HttpContext.Current.Session("DT_SalesDCSerialNo" + "_" + GID) = dt
                grdSerialNo.DataSource = dt
                grdSerialNo.DataBind()
            End If

            For intI = 0 To grdSerialNo.Rows.Count - 1
                Dim txtQuantity As TextBox = CType(grdSerialNo.Rows(intI).FindControl("txtQuantity"), TextBox)
                Dim HidQuantity As TextBox = CType(grdSerialNo.Rows(intI).FindControl("HidQuantity"), TextBox)
                Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(intI).FindControl("txtSerialNo"), TextBox)
                Dim txtEHSerialID As TextBox = CType(grdSerialNo.Rows(intI).FindControl("txtEHSerialID"), TextBox)
                Dim UsrCtrlSerialNo As Usr_Ctrl_SearchListVer2 = CType(grdSerialNo.Rows(intI).FindControl("UsrCtrlSerialNo"), Usr_Ctrl_SearchListVer2)
                Dim txtSerialNoList As TextBox = CType(UsrCtrlSerialNo.FindControl("txtsearch"), TextBox)
                If Not IsDBNull(dt.Rows(intI)("Quantity")) Then
                    txtQuantity.Text = dt.Rows(intI)("Quantity")
                    HidQuantity.Text = dt.Rows(intI)("HidQuantity")
                    ''If txtQuantity.Text = "" Then
                    ''    txtQuantity.Text = "0"
                    ''End If
                    ''dblTotalQty = dblTotalQty + txtQuantity.Text

                    txtSerialNo.Text = dt.Rows(intI)("SerialNo")
                    txtEHSerialID.Text = dt.Rows(intI)("EHSerialID")
                    If txtEHSerialID.Text <> "" Then
                        UsrCtrlSerialNo.UsrCtrlText = dt.Rows(intI)("SerialNo")
                        UsrCtrlSerialNo.UsrCtrlValue = dt.Rows(intI)("EHSerialID")
                    End If

                    If CInt(dt.Rows(intI)("HSerialID")) > 0 Then
                        UsrCtrlSerialNo.UsrCtrlEnabled = False
                    ElseIf grdSerialNo.Rows(intI).Cells(11).Text <> "I" Then
                        UsrCtrlSerialNo.UsrCtrlEnabled = False
                    End If
                    UsrCtrlSerialNo.UsrCtrl_AcceptChanges()


                    If CInt(dt.Rows(intI)("EHSerialID")) <= 0 Then
                        txtSerialNoList.Style.Add("color", "red")
                    End If


                    If CInt(HidSerialType.Value) <> 3 Then
                        txtQuantity.Enabled = False
                    End If
                End If
            Next

            ''HidAllowedSoQty.Value = dblTotalQty
            HideCol()
        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub

    Public Sub sb_LoadSerialNo() Implements ITIdeaSerialNoEvents.sb_LoadSerialNo
        Dim hidGID As HiddenField = CType(ParentObj.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        If (HttpContext.Current.Session("DT_SalesDCSerialNo" + "_" + GID) Is Nothing) Then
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
            HttpContext.Current.Session("DT_SalesDCSerialNo" + "_" + GID) = dtSNo
            'Else
            '    Dim dtDCSer As DataTable = CType(HttpContext.Current.Session("DT_SalesDCSerialNo"), DataTable)
            '    dtDCSer.Rows.Clear()
            '    dtDCSer.AcceptChanges()
            '    HttpContext.Current.Session("DT_SalesDCSerialNo") = dtDCSer
        End If
        If (HttpContext.Current.Session("DT_SalesDeliverySNoSummary" + "_" + GID) Is Nothing) Then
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
            HttpContext.Current.Session("DT_SalesDeliverySNoSummary" + "_" + GID) = dtSNoSummary
            'Else
            '    Dim dtDCSuSer As DataTable = CType(HttpContext.Current.Session("DT_SalesDeliverySNoSummary"), DataTable)
            '    dtDCSuSer.Rows.Clear()
            '    dtDCSuSer.AcceptChanges()
            '    HttpContext.Current.Session("DT_SalesDCSerialNo") = dtDCSuSer
        End If
    End Sub

    Public Sub sb_SerialNo() Implements ITIdeaSerialNoEvents.sb_SerialNo
        Dim hidGID As HiddenField = CType(ParentObj.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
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
        Dim lblQtyErrMsg As Label = CType(Me.ParentObj.FindControl("lblQtyErrMsg"), Label)
        Dim cboStockPoint As DropDownList = CType(Me.ParentObj.FindControl("cboStockPoint"), DropDownList)
        Dim HidPartNumber As HiddenField = CType(Me.ParentObj.FindControl("HidPartNumber"), HiddenField)

        lblQtyErrMsg.Text = ""

        Dim dsSerialNO As New DataSet

        Dim intI As Integer
        Try
            Dim intIndex As Integer
            Dim dtSerialNo As DataTable = CType(HttpContext.Current.Session("DT_SalesDCSerialNo" + "_" + GID), DataTable)
            Dim dr As DataRow
            Dim intCountOffSNo As Integer

            Dim SerialNoAry() As String
            If Not HttpContext.Current.Session("DT_SalesDCSerialNoAry" + "_" + GID) Is Nothing Then
                SerialNoAry = HttpContext.Current.Session("DT_SalesDCSerialNoAry" + "_" + GID)
                Dim strSerialNo As String = ""
                Dim strParam As String = ""

                For intIndex = 0 To SerialNoAry.Length - 1
                    If strSerialNo = "" Then
                        strSerialNo = SerialNoAry(intIndex)
                    Else
                        strSerialNo &= "," & SerialNoAry(intIndex)
                    End If
                Next
                'strSerialNo &= "'''"


                strParam = dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strSerialNo, 1)
                strParam &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HidItemID.Value, 1)
                strParam &= dbac.fn_concat("SerialNo_Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HidSerialType.Value, 1)
                strParam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                strParam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboStockPoint.SelectedValue, 0)

                dsSerialNO = dbac.fn_sp_DataSetTblNm("USP_00900_S_ImportSerialNoList", strParam, "SerialNo")

            End If

            If CInt(HidSerialType.Value) = 1 Then
                intCountOffSNo = CInt(HidSoQty.Value)
            ElseIf CInt(HidSerialType.Value) = 2 Then
                intCountOffSNo = CInt(HidSoPack.Value)
            ElseIf CInt(HidSerialType.Value) = 3 Then
                intCountOffSNo = 1
            End If


            If Not SerialNoAry Is Nothing Then
                If SerialNoAry.Length > 0 Then
                    intCountOffSNo = SerialNoAry.Length
                End If
            End If


            If dtSerialNo.Rows.Count > 0 Then

                If CInt(dtSerialNo.Rows(0)("ItemID")) <> CInt(HidItemID.Value) Then
                    dtSerialNo.Rows.Clear()
                    dtSerialNo.AcceptChanges()
                End If

                If dtSerialNo.Rows.Count > CInt(intCountOffSNo) Then

                    'lblQtyErrMsg.Text = "Qty & Sum of SerialNo Qty must be Equal"
                    ' ''upnlSerialNo.Update()
                    ' ''Exit Sub
                    ' ''For intIndex = dtSerialNo.Rows.Count - 1 To CInt(intCountOffSNo) Step -1
                    ' ''If CInt(dtSerialNo.Rows(intIndex)("VoucherSerialID")) = 0 Then
                    ' ''    dtSerialNo.Rows.RemoveAt(intIndex)
                    ' ''Else
                    ' ''    dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = "D"
                    ' ''End If
                    ' ''Next
                Else
                    Dim intIndexK As Integer = 0
                    For intIndex = dtSerialNo.Rows.Count To CInt(intCountOffSNo) - 1

                        dr = dtSerialNo.NewRow
                        dr("VoucherSerialID") = "0"
                        dr("VoucherDetailID") = HidSODetailID.Value
                        dr("VoucherID") = "0"
                        'Assigning voucherline id for serial no item during updation umai 19-dec-2014
                        'dr("VoucherLineID") = "0"
                        dr("VoucherLineID") = dtSerialNo.Rows(0)("VoucherLineID")
                        dr("ItemID") = HidItemID.Value
                        dr("PartNumber") = HidPartNumber.Value

                        If Not SerialNoAry Is Nothing Then
                            If SerialNoAry.Length > 0 Then
                                If Not dsSerialNO Is Nothing Then
                                    If dsSerialNO.Tables("SerialNo").Rows.Count > 0 And dsSerialNO.Tables("SerialNo").Rows.Count > intIndexK Then
                                        If SerialNoAry(intIndex) = dsSerialNO.Tables("SerialNo").Rows(intIndexK)("SerialNo") Then
                                            dr("SerialNo") = dsSerialNO.Tables("SerialNo").Rows(intIndexK)("SerialNo")
                                            dr("Quantity") = dsSerialNO.Tables("SerialNo").Rows(intIndexK)("BalQuantity")
                                            dr("EHSerialID") = dsSerialNO.Tables("SerialNo").Rows(intIndexK)("HSerialID")
                                            intIndexK = intIndexK + 1
                                        Else
                                            dr("SerialNo") = SerialNoAry(intIndex)
                                            If CInt(HidSerialType.Value) = 1 Then
                                                dr("Quantity") = "1"
                                                dr("HidQuantity") = "1"
                                            Else
                                                dr("Quantity") = ""
                                                dr("HidQuantity") = ""
                                            End If
                                            dr("EHSerialID") = "0"
                                        End If
                                    Else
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
                                            dr("HidQuantity") = "1"
                                        Else
                                            dr("Quantity") = ""
                                            dr("HidQuantity") = ""
                                        End If
                                        dr("EHSerialID") = "0"
                                    End If
                                Else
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
                                        dr("HidQuantity") = "1"
                                    Else
                                        dr("Quantity") = ""
                                        dr("HidQuantity") = ""
                                    End If
                                    dr("EHSerialID") = "0"
                                End If
                            Else
                                dr("SerialNo") = ""
                                If CInt(HidSerialType.Value) = 1 Then
                                    dr("Quantity") = "1"
                                    dr("HidQuantity") = "1"
                                Else
                                    dr("Quantity") = ""
                                    dr("HidQuantity") = ""
                                End If
                                dr("EHSerialID") = "0"
                            End If
                        Else
                            dr("SerialNo") = ""
                            If CInt(HidSerialType.Value) = 1 Then
                                dr("Quantity") = "1"
                                dr("HidQuantity") = "1"
                            Else
                                dr("Quantity") = ""
                                dr("HidQuantity") = ""
                            End If
                            dr("EHSerialID") = "0"
                        End If

                        dr("HSerialID") = "0"
                        dr("AllowDeletion") = "0"
                        dr("ICURRENT_AMD") = "I"
                        dtSerialNo.Rows.Add(dr)
                    Next
                End If

                dtSerialNo.AcceptChanges()
                HttpContext.Current.Session("DT_SalesDCSerialNo" + "_" + GID) = dtSerialNo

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

                For intI = 0 To grdSerialNo.Rows.Count - 1
                    Dim txtQuantity As TextBox = CType(grdSerialNo.Rows(intI).FindControl("txtQuantity"), TextBox)
                    Dim HidQuantity As TextBox = CType(grdSerialNo.Rows(intI).FindControl("HidQuantity"), TextBox)
                    Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(intI).FindControl("txtSerialNo"), TextBox)

                    Dim UsrCtrlSerialNo As Usr_Ctrl_SearchListVer2 = CType(grdSerialNo.Rows(intI).FindControl("UsrCtrlSerialNo"), Usr_Ctrl_SearchListVer2)
                    Dim txtSerialNoList As TextBox = CType(UsrCtrlSerialNo.FindControl("txtsearch"), TextBox)
                    Dim txtEHSerialID As TextBox = CType(grdSerialNo.Rows(intI).FindControl("txtEHSerialID"), TextBox)

                    If Not IsDBNull(dtSnoTot.Rows(intI)("Quantity")) Then
                        txtQuantity.Text = dtSnoTot.Rows(intI)("Quantity")
                        txtSerialNo.Text = dtSnoTot.Rows(intI)("SerialNo")
                        'txtSerialNoList.Text = dtSnoTot.Rows(intI)("SerialNo")
                        If Not IsDBNull(dtSnoTot.Rows(intI)("HidQuantity")) Then
                            HidQuantity.Text = dtSnoTot.Rows(intI)("HidQuantity")
                        End If
                        If Not IsDBNull(dtSnoTot.Rows(intI)("EHSerialID")) Then
                            UsrCtrlSerialNo.UsrCtrlText = dtSnoTot.Rows(intI)("SerialNo")
                            UsrCtrlSerialNo.UsrCtrlValue = dtSnoTot.Rows(intI)("EHSerialID")
                        End If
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

                If lblQtyErrMsg.Text <> "" Then
                    pnlSerialNo.Style.Add("display", "table-cell")
                    upnlSerialNo.Update()
                    Exit Sub
                End If

            Else
                Dim intIndexK As Integer = 0

                For intIndex = 0 To CInt(intCountOffSNo) - 1
                    dr = dtSerialNo.NewRow
                    dr("VoucherSerialID") = "0"
                    dr("VoucherDetailID") = HidSODetailID.Value
                    dr("VoucherID") = "0"
                    dr("VoucherLineID") = "0"
                    dr("ItemID") = HidItemID.Value
                    dr("PartNumber") = HidPartNumber.Value


                    If Not SerialNoAry Is Nothing Then
                        If SerialNoAry.Length > 0 Then
                            If Not dsSerialNO Is Nothing Then
                                If dsSerialNO.Tables("SerialNo").Rows.Count > 0 And dsSerialNO.Tables("SerialNo").Rows.Count > intIndexK Then
                                    If SerialNoAry(intIndex) = dsSerialNO.Tables("SerialNo").Rows(intIndexK)("SerialNo") Then
                                        dr("SerialNo") = dsSerialNO.Tables("SerialNo").Rows(intIndexK)("SerialNo")
                                        dr("Quantity") = dsSerialNO.Tables("SerialNo").Rows(intIndexK)("BalQuantity")
                                        dr("EHSerialID") = dsSerialNO.Tables("SerialNo").Rows(intIndexK)("HSerialID")
                                        intIndexK = intIndexK + 1
                                    Else
                                        dr("SerialNo") = SerialNoAry(intIndex)
                                        If CInt(HidSerialType.Value) = 1 Then
                                            dr("Quantity") = "1"
                                            dr("HidQuantity") = "1"
                                        Else
                                            dr("Quantity") = ""
                                            dr("HidQuantity") = ""
                                        End If
                                        dr("EHSerialID") = "0"
                                    End If
                                Else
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
                                        dr("HidQuantity") = "1"
                                    Else
                                        dr("Quantity") = ""
                                        dr("HidQuantity") = ""
                                    End If
                                    dr("EHSerialID") = "0"
                                End If
                            Else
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
                                    dr("HidQuantity") = "1"
                                Else
                                    dr("Quantity") = ""
                                    dr("HidQuantity") = ""
                                End If
                                dr("EHSerialID") = "0"
                            End If
                        Else
                            dr("SerialNo") = ""
                            If CInt(HidSerialType.Value) = 1 Then
                                dr("Quantity") = "1"
                                dr("HidQuantity") = "1"
                            Else
                                dr("Quantity") = ""
                                dr("HidQuantity") = ""
                            End If
                            dr("EHSerialID") = "0"
                        End If
                    Else
                        dr("SerialNo") = ""
                        If CInt(HidSerialType.Value) = 1 Then
                            dr("Quantity") = "1"
                            dr("HidQuantity") = "1"
                        Else
                            dr("Quantity") = ""
                            dr("HidQuantity") = ""
                        End If
                        dr("EHSerialID") = "0"
                    End If

                    dr("HSerialID") = "0"
                    dr("AllowDeletion") = "0"
                    dr("ICURRENT_AMD") = "I"
                    dtSerialNo.Rows.Add(dr)
                Next
                dtSerialNo.AcceptChanges()
                HttpContext.Current.Session("DT_SalesDCSerialNo" + "_" + GID) = dtSerialNo
                grdSerialNo.DataSource = dtSerialNo
                grdSerialNo.DataBind()
                For intI = 0 To grdSerialNo.Rows.Count - 1
                    Dim txtQuantity As TextBox = CType(grdSerialNo.Rows(intI).FindControl("txtQuantity"), TextBox)

                    Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(intI).FindControl("txtSerialNo"), TextBox)
                    Dim UsrCtrlSerialNo As Usr_Ctrl_SearchListVer2 = CType(grdSerialNo.Rows(intI).FindControl("UsrCtrlSerialNo"), Usr_Ctrl_SearchListVer2)
                    Dim txtSerialNoList As TextBox = CType(UsrCtrlSerialNo.FindControl("txtsearch"), TextBox)
                    Dim txtEHSerialID As TextBox = CType(grdSerialNo.Rows(intI).FindControl("txtEHSerialID"), TextBox)

                    If Not IsDBNull(dtSerialNo.Rows(intI)("SerialNo")) Then
                        txtSerialNo.Text = dtSerialNo.Rows(intI)("SerialNo")
                    End If

                    If Not IsDBNull(dtSerialNo.Rows(intI)("EHSerialID")) Then
                        UsrCtrlSerialNo.UsrCtrlText = dtSerialNo.Rows(intI)("SerialNo")
                        UsrCtrlSerialNo.UsrCtrlValue = dtSerialNo.Rows(intI)("EHSerialID")
                    End If
                    txtEHSerialID.Text = dtSerialNo.Rows(intI)("EHSerialID")
                    If CInt(dtSerialNo.Rows(intI)("HSerialID")) > 0 Then
                        UsrCtrlSerialNo.UsrCtrlEnabled = False
                    ElseIf grdSerialNo.Rows(intI).Cells(11).Text <> "I" Then
                        UsrCtrlSerialNo.UsrCtrlEnabled = False
                    End If
                    If CInt(dtSerialNo.Rows(intI)("EHSerialID")) <= 0 Then
                        'txtSerialNoList.BackColor = Drawing.Color.Red
                        txtSerialNoList.Style.Add("color", "red")
                        'Else
                        '    txtSerialNoList.BackColor = Drawing.Color.White
                    End If
                    UsrCtrlSerialNo.UsrCtrl_AcceptChanges()


                    If Not IsDBNull(dtSerialNo.Rows(intI)("Quantity")) Then
                        txtQuantity.Text = dtSerialNo.Rows(intI)("Quantity")
                        If CInt(HidSNoType.Value) <> 3 Then
                            txtQuantity.Enabled = False
                        End If
                    End If
                Next
            End If


            ''Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            ''Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            ''Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            ''Dim txtPartnumber As Usr_Ctrl_SearchListVer2
            ''Dim txtSONo As Usr_Ctrl_SearchListVer2
            ''Dim ddSOItems As Usr_Ctrl_SearchListVer2
            ''txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), Usr_Ctrl_SearchListVer2)
            ''txtSONo = CType(headerRow.FindControl("txt_SONo"), Usr_Ctrl_SearchListVer2)
            ''ddSOItems = CType(headerRow.FindControl("dd_SOItem_SODetailId"), Usr_Ctrl_SearchListVer2)

            ''txtPartnumber.UsrCtrlText = txtPartnumber.UsrCtrlText
            ''txtPartnumber.UsrCtrlValue = txtPartnumber.UsrCtrlValue

            ''txtPartnumber.UsrCtrlEnabled = False
            ''txtPartnumber.UsrCtrl_AcceptChanges()

            HideCol()
            HttpContext.Current.Session("DT_SalesDCSerialNoAry" + "_" + GID) = Nothing
            pnlSerialNo.Style.Add("display", "table-cell")
            upnlSerialNo.Update()

        Catch ex As Exception

        End Try
    End Sub

    Public Sub sb_SNoSessionAdd() Implements ITIdeaSerialNoEvents.sb_SNoSessionAdd
        Dim lblQtyErrMsg As Label = CType(Me.ParentObj.FindControl("lblQtyErrMsg"), Label)
        Dim grdSerialNo As GridView = CType(Me.ParentObj.FindControl("grdSerialNo"), GridView)
        Dim HidAllowedSoQty As HiddenField = CType(Me.ParentObj.FindControl("HidAllowedSoQty"), HiddenField)
        Dim HidSoPack As HiddenField = CType(Me.ParentObj.FindControl("HidSoPack"), HiddenField)
        Dim pnlSerialNo As Panel = CType(Me.ParentObj.FindControl("pnlSerialNo"), Panel)
        Dim upnlSerialNo As UpdatePanel = CType(Me.ParentObj.FindControl("upnlSerialNo"), UpdatePanel)
        Dim HidSerialFlag As HiddenField = CType(Me.ParentObj.FindControl("HidSerialFlag"), HiddenField)
        Dim HidSerialType As HiddenField = CType(Me.ParentObj.FindControl("HidSerialType"), HiddenField)
        Dim hidGID As HiddenField = CType(ParentObj.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Try
            Dim dtSerialNo As DataTable = CType(HttpContext.Current.Session("DT_SalesDCSerialNo" + "_" + GID), DataTable)
            Dim dtSNoSummary As DataTable = CType(HttpContext.Current.Session("DT_SalesDeliverySNoSummary" + "_" + GID), DataTable)
            Dim intIndex As Integer
            Dim intIndexJ As Integer
            Dim dblTotalQty As Double = 0
            Dim strErrorMsg As String = ""
            lblQtyErrMsg.Text = ""

            HideCol()

            ' ''sathish
            ' ''Dim HidSerialType As HiddenField = CType(Me.ParentObj.FindControl("HidSerialType"), HiddenField)
            ' ''Dim HidSoQty As HiddenField = CType(Me.ParentObj.FindControl("HidSoQty"), HiddenField)
            ' ''Dim HidSoPack As HiddenField = CType(Me.ParentObj.FindControl("HidSoPack"), HiddenField)

            ' ''Dim intCountOffSNo As Integer

            ' ''If CInt(HidSerialType.Value) = 1 Then
            ' ''    intCountOffSNo = CInt(HidSoQty.Value)
            ' ''ElseIf CInt(HidSerialType.Value) = 2 Then
            ' ''    intCountOffSNo = CInt(HidSoPack.Value)
            ' ''ElseIf CInt(HidSerialType.Value) = 3 Then
            ' ''    intCountOffSNo = 1
            ' ''End If

            ' ''If dtSerialNo.Rows.Count > 0 Then

            ' ''    If dtSerialNo.Rows.Count > CInt(intCountOffSNo) Then
            ' ''        lblQtyErrMsg.Text = "Qty & Sum of SerialNo Qty must be Equal"
            ' ''    End If

            ' ''    If lblQtyErrMsg.Text <> "" Then
            ' ''        pnlSerialNo.Style.Add("display", "table-cell")
            ' ''        upnlSerialNo.Update()
            ' ''        Exit Sub
            ' ''    End If

            ' ''End If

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
                    End If
                Next
            Next

            If strErrorMsg <> "" Then
                HidSerialFlag.Value = ""
                lblQtyErrMsg.Text = "Same Serial No for this Active Grid Details " & strErrorMsg
                Exit Sub
            End If


            If dtSNoSummary.Rows.Count > 0 Then
                For intIndex = 0 To grdSerialNo.Rows.Count - 1

                    Dim UsrCtrlSerialNo As Usr_Ctrl_SearchListVer2 = CType(grdSerialNo.Rows(intIndex).FindControl("UsrCtrlSerialNo"), Usr_Ctrl_SearchListVer2)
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

                    If grdSerialNo.Rows(intIndex).Cells(11).Text <> "I" Then
                        UsrCtrlSerialNo.UsrCtrlEnabled = False
                    End If
                    UsrCtrlSerialNo.UsrCtrl_AcceptChanges()

                Next

                If strErrorMsg <> "" Then
                    HidSerialFlag.Value = ""
                    lblQtyErrMsg.Text = "Same Serial No for " & strErrorMsg
                    Exit Sub
                End If
            End If

            'Dim strTempErrorMsg As String = ""

            'For intIndex = 0 To grdSerialNo.Rows.Count - 1

            '    Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("txtSerialNo"), TextBox)
            '    Dim txtQuantity As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("txtQuantity"), TextBox)

            '    ''If txtSerialNo.Text = "" Then
            '    ''    strTempErrorMsg = "SerialNo should not be Empty"
            '    ''    Exit For
            '    ''End If

            '    Dim UsrCtrlSerialNo As Usr_Ctrl_SearchListVer2 = CType(grdSerialNo.Rows(intIndex).FindControl("UsrCtrlSerialNo"), Usr_Ctrl_SearchListVer2)
            '    If UsrCtrlSerialNo.UsrCtrlValue = "" Then
            '        strErrorMsg = "SerialNo should not be Emty"
            '        Exit For
            '    End If

            '    If txtQuantity.Text = "" Then
            '        strTempErrorMsg &= txtSerialNo.Text & " Quantity should not be Empty" & Chr(13)
            '        Exit For
            '    End If

            'Next

           
            ''''sathish
            ' ''For intIndex = 0 To grdSerialNo.Rows.Count - 1
            ' ''    Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("txtSerialNo"), TextBox)
            ' ''    Dim txtQuantity As TextBox = CType(grdSerialNo.Rows(intIndex).FindControl("txtQuantity"), TextBox)
            ' ''    If txtQuantity.Text = "" Then
            ' ''        strErrorMsg &= txtSerialNo.Text & " Quantity should not be Empty" & Chr(13)
            ' ''    End If
            ' ''Next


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
                    If txtQuantity.Text = "" Then
                        txtQuantity.Text = "0"
                    End If
                    dblTotalQty = dblTotalQty + txtQuantity.Text
                    dtSerialNo.Rows(intIndex)("EHSerialID") = txtEHSerialID.Text
                    dtSerialNo.Rows(intIndex)("HSerialID") = grdSerialNo.Rows(intIndexJ).Cells(9).Text
                    dtSerialNo.Rows(intIndex)("AllowDeletion") = grdSerialNo.Rows(intIndexJ).Cells(10).Text
                    dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = grdSerialNo.Rows(intIndexJ).Cells(11).Text
                    dtSerialNo.Rows(intIndex)("PartNumber") = grdSerialNo.Rows(intIndexJ).Cells(12).Text
                    dtSerialNo.Rows(intIndex)("HidQuantity") = HidQuantity.Text
                    If HidQuantity.Text = "" Then
                        HidQuantity.Text = "0"
                    End If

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

            'Avoid pkg mismatching 29-Nov-2014 umai 
            If CInt(HidSerialType.Value <> 0) Then
                'HidPackCount.Value = dtSerialNo.Rows.Count
                HidSoPack.Value = dtSerialNo.Rows.Count
                'pnlSerialHidden.Update()
            End If

            HidAllowedSoQty.Value = dblTotalQty
            dtSerialNo.AcceptChanges()
            HttpContext.Current.Session("DT_SalesDCSerialNo" + "_" + GID) = dtSerialNo

            If (strErrorMsg <> "" Or HidSerialFlag.Value = "") Then
                lblQtyErrMsg.Text = strErrorMsg
                upnlSerialNo.Update()
                Exit Sub
            End If

            pnlSerialNo.Style.Add("display", "none")
            lblQtyErrMsg.Text = ""
            upnlSerialNo.Update()

            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_Packing As TextBox = CType(headerRow.FindControl("txt_Packing"), TextBox)

            objGridGen.sb_FocusTxt("txt_Packing", ParentObj, usrctrlSecondLevel)
        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub
    Public Sub HideCol()
        Try
            Dim hidGID As HiddenField = CType(ParentObj.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_Packing As TextBox = CType(headerRow.FindControl("txt_Packing"), TextBox)

            Dim txtPartnumber As Usr_Ctrl_SearchListVer2
            Dim txtSONo As Usr_Ctrl_SearchListVer2
            Dim txt_Item As Usr_Ctrl_SearchListVer2
            Dim ddSOItems As Usr_Ctrl_SearchListVer2
            txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), Usr_Ctrl_SearchListVer2)
            txt_Item = CType(headerRow.FindControl("txt_Item"), Usr_Ctrl_SearchListVer2)
            txtSONo = CType(headerRow.FindControl("txt_SONo"), Usr_Ctrl_SearchListVer2)
            ddSOItems = CType(headerRow.FindControl("dd_SOItem_SODetailId"), Usr_Ctrl_SearchListVer2)

            txtPartnumber.UsrCtrlText = txtPartnumber.UsrCtrlText
            txtPartnumber.UsrCtrlValue = txtPartnumber.UsrCtrlValue
            txtPartnumber.UsrCtrlEnabled = False
            txtPartnumber.UsrCtrl_AcceptChanges()

            txt_Item.UsrCtrlText = txt_Item.UsrCtrlText
            txt_Item.UsrCtrlValue = txt_Item.UsrCtrlValue
            txt_Item.UsrCtrlEnabled = False
            txt_Item.UsrCtrl_AcceptChanges()

            txtSONo.UsrCtrlText = txtSONo.UsrCtrlText
            txtSONo.UsrCtrlValue = txtSONo.UsrCtrlValue
            txtSONo.UsrCtrlEnabled = False
            txtSONo.UsrCtrl_AcceptChanges()

            ddSOItems.UsrCtrlText = ddSOItems.UsrCtrlText
            ddSOItems.UsrCtrlValue = ddSOItems.UsrCtrlValue
            ddSOItems.UsrCtrlEnabled = False
            ddSOItems.UsrCtrl_AcceptChanges()

        Catch ex As Exception

        End Try
    End Sub
End Class
