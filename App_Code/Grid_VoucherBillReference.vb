Imports Microsoft.VisualBasic
Imports System.Data

Public Class Grid_VoucherBillReference
    Implements ITIdeaBillRefGridEvents
    Dim objGridGen As New GridGen
    Dim dbac As New DBAccess.DBAccess
    Dim ParentObj As System.Web.UI.Control
    Dim usrctrThirdLevel As New UserControl
    Dim usrctrlSecondLevel As New usrctrl_IdeaGridVer21
    Dim dt As New DataTable

    Public Sub grdBillRefGrid_RowCommand() Implements ITIdeaBillRefGridEvents.grdBillRefGrid_RowCommand
        Dim intI As Integer

        Dim grdBillReference As GridView = CType(Me.ParentObj.FindControl("grdBillReference"), GridView)
        Dim HidLedgerID As HiddenField = CType(Me.ParentObj.FindControl("HidLedgerID"), HiddenField)
        Dim HidVoucherTypeID As HiddenField = CType(Me.ParentObj.FindControl("HidVoucherTypeID"), HiddenField)
        Dim hid_RefRowEdit As HiddenField = CType(Me.ParentObj.FindControl("hid_RefRowEdit"), HiddenField)
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim txt_LedgerName As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_LedgerName"), Usr_Ctrl_SearchListVer2)

        Dim hidGUID As HiddenField = CType(Me.ParentObj.FindControl("hidGUID"), HiddenField) ''''''--------FOR SESSION HANDLING - VIGNESHKANNAN -@ 05-Jul-2024---------''''''
        Dim GUID As String = hidGUID.Value
        Try
            Dim dtBillReference As New DataTable
            Dim dr As DataRow
            Dim intIndex As Integer
            dtBillReference = CType(HttpContext.Current.Session("DT_BillReference" + "_" + Guid), System.Data.DataTable)
            For intIndex = 0 To dtBillReference.Rows.Count - 1
                If dtBillReference.Rows(intIndex)("ICURRENT_AMD") <> "D" Then
                    Dim txtAmount As TextBox = CType(grdBillReference.Rows(intIndex).FindControl("txtAmount"), TextBox)
                    Dim txtParticularsName As TextBox = CType(grdBillReference.Rows(intIndex).FindControl("txtParticularsName"), TextBox)
                    Dim txtParticularsID As TextBox = CType(grdBillReference.Rows(intIndex).FindControl("txtParticularsID"), TextBox)
                    Dim ddlRefAgainst As DropDownList = CType(grdBillReference.Rows(intIndex).FindControl("ddlRefAgainst"), DropDownList)
                    Dim txtExtVoucherTypeID As TextBox = CType(grdBillReference.Rows(intIndex).FindControl("txtExtVoucherTypeID"), TextBox)
                    Dim txtExtVoucherID As TextBox = CType(grdBillReference.Rows(intIndex).FindControl("txtExtVoucherID"), TextBox)


                    dtBillReference.Rows(intIndex)("FA_VoucherBRID") = grdBillReference.Rows(intIndex).Cells(0).Text
                    dtBillReference.Rows(intIndex)("VoucherID") = grdBillReference.Rows(intIndex).Cells(1).Text
                    dtBillReference.Rows(intIndex)("VoucherDetailID") = grdBillReference.Rows(intIndex).Cells(2).Text
                    dtBillReference.Rows(intIndex)("Ext_VoucherTypeID") = RepZero(txtExtVoucherTypeID.Text)
                    dtBillReference.Rows(intIndex)("Ext_VoucherID") = RepZero(txtExtVoucherID.Text)
                    dtBillReference.Rows(intIndex)("LedgerID") = grdBillReference.Rows(intIndex).Cells(5).Text
                    dtBillReference.Rows(intIndex)("FA_RefAgainst") = ddlRefAgainst.SelectedValue
                    dtBillReference.Rows(intIndex)("ParticularsID") = txtParticularsID.Text
                    dtBillReference.Rows(intIndex)("ParticularsName") = txtParticularsName.Text
                    dtBillReference.Rows(intIndex)("Amount") = txtAmount.Text
                    dtBillReference.Rows(intIndex)("AllowDeletion") = grdBillReference.Rows(intIndex).Cells(11).Text
                    dtBillReference.Rows(intIndex)("ICURRENT_AMD") = grdBillReference.Rows(intIndex).Cells(12).Text
                End If
            Next

            If Not HttpContext.Current.Session("DT_BillReference" + "_" + Guid) Is Nothing Then
                dr = dtBillReference.NewRow
                dr("FA_VoucherBRID") = "0"
                dr("VoucherID") = dtBillReference.Rows(0)("VoucherID")
                dr("VoucherDetailID") = dtBillReference.Rows(0)("VoucherDetailID")
                dr("Ext_VoucherTypeID") = ""
                dr("Ext_VoucherID") = ""
                dr("LedgerID") = HidLedgerID.Value
                dr("FA_RefAgainst") = "0"
                dr("ParticularsID") = ""
                dr("ParticularsName") = ""
                dr("Amount") = ""
                dr("AllowDeletion") = "0"
                dr("ICURRENT_AMD") = "I"

                dtBillReference.Rows.Add(dr)
                dtBillReference.AcceptChanges()
                HttpContext.Current.Session("DT_BillReference" + "_" + Guid) = dtBillReference
                dtBillReference.AcceptChanges()
                grdBillReference.DataSource = dtBillReference
                grdBillReference.DataBind()

                For intI = 0 To grdBillReference.Rows.Count - 1
                    Dim txtAmount As TextBox = CType(grdBillReference.Rows(intI).FindControl("txtAmount"), TextBox)
                    Dim txtParticularsName As TextBox = CType(grdBillReference.Rows(intI).FindControl("txtParticularsName"), TextBox)
                    Dim UsrCtrlBillReference As Usr_Ctrl_SearchListVer2 = CType(grdBillReference.Rows(intI).FindControl("UsrCtrlBillReference"), Usr_Ctrl_SearchListVer2)
                    Dim txtBillReferenceList As TextBox = CType(UsrCtrlBillReference.FindControl("txtsearch"), TextBox)
                    Dim txtParticularsID As TextBox = CType(grdBillReference.Rows(intI).FindControl("txtParticularsID"), TextBox)
                    Dim ddlRefAgainst As DropDownList = CType(grdBillReference.Rows(intI).FindControl("ddlRefAgainst"), DropDownList)
                    Dim txtExtVoucherTypeID As TextBox = CType(grdBillReference.Rows(intI).FindControl("txtExtVoucherTypeID"), TextBox)
                    Dim txtExtVoucherID As TextBox = CType(grdBillReference.Rows(intI).FindControl("txtExtVoucherID"), TextBox)

                    If Not IsDBNull(dtBillReference.Rows(intI)("Amount")) Then
                        txtAmount.Text = dtBillReference.Rows(intI)("Amount")
                        txtExtVoucherTypeID.Text = RepZero(dtBillReference.Rows(intI)("Ext_VoucherTypeID"))
                        txtExtVoucherID.Text = RepZero(dtBillReference.Rows(intI)("Ext_VoucherID"))
                        txtParticularsName.Text = dtBillReference.Rows(intI)("ParticularsName")
                        txtParticularsID.Text = dtBillReference.Rows(intI)("ParticularsID")
                        UsrCtrlBillReference.UsrCtrlText = dtBillReference.Rows(intI)("ParticularsName")
                        UsrCtrlBillReference.UsrCtrlValue = dtBillReference.Rows(intI)("ParticularsID")
                        ddlRefAgainst.SelectedValue = dtBillReference.Rows(intI)("FA_RefAgainst")

                        If grdBillReference.Rows(intI).Cells(12).Text <> "I" Then
                            ddlRefAgainst.Enabled = False
                            UsrCtrlBillReference.UsrCtrlEnabled = False
                        End If
                        UsrCtrlBillReference.UsrCtrl_AcceptChanges()
                    End If
                Next

                'Dim ddlRefAgainst1 As DropDownList = CType(grdBillReference.Rows(intI).FindControl("ddlRefAgainst"), DropDownList)
                'ddlRefAgainst1.Focus()

            End If
            txt_LedgerName.CtrlEnabled(False)
        Catch ex As Exception

        End Try
    End Sub

    Public Sub grdBillRefGrid_RowDeleting(ByVal intind As Integer) Implements ITIdeaBillRefGridEvents.grdBillRefGrid_RowDeleting
        Dim lblRefErrMsg As Label = CType(Me.ParentObj.FindControl("lblRefErrMsg"), Label)
        Dim hidOtherBillRefDelete As HiddenField = CType(Me.ParentObj.FindControl("hidOtherBillRefDelete"), HiddenField)
        Dim grdBillReference As GridView = CType(Me.ParentObj.FindControl("grdBillReference"), GridView)
        Dim UpnlBillReference As UpdatePanel = CType(Me.ParentObj.FindControl("UpnlBillReference"), UpdatePanel)

        Dim hidGUID As HiddenField = CType(Me.ParentObj.FindControl("hidGUID"), HiddenField) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
        Dim GUID As String = hidGUID.Value

        Dim intI As Integer
        Dim intIndex As Integer

        Try

            CtrlEnabled()

            Dim dtSno As New DataTable
            dt = CType(HttpContext.Current.Session("DT_BillReference" + "_" + Guid), System.Data.DataTable)

            For intIndex = 0 To dt.Rows.Count - 1
                If dt.Rows(intIndex)("ICURRENT_AMD") <> "D" Then
                    Dim txtAmount As TextBox = CType(grdBillReference.Rows(intIndex).FindControl("txtAmount"), TextBox)
                    Dim txtParticularsName As TextBox = CType(grdBillReference.Rows(intIndex).FindControl("txtParticularsName"), TextBox)
                    Dim txtParticularsID As TextBox = CType(grdBillReference.Rows(intIndex).FindControl("txtParticularsID"), TextBox)
                    Dim ddlRefAgainst As DropDownList = CType(grdBillReference.Rows(intIndex).FindControl("ddlRefAgainst"), DropDownList)
                    Dim txtExtVoucherTypeID As TextBox = CType(grdBillReference.Rows(intIndex).FindControl("txtExtVoucherTypeID"), TextBox)
                    Dim txtExtVoucherID As TextBox = CType(grdBillReference.Rows(intIndex).FindControl("txtExtVoucherID"), TextBox)

                    dt.Rows(intIndex)("FA_VoucherBRID") = grdBillReference.Rows(intIndex).Cells(0).Text
                    dt.Rows(intIndex)("VoucherID") = grdBillReference.Rows(intIndex).Cells(1).Text
                    dt.Rows(intIndex)("VoucherDetailID") = grdBillReference.Rows(intIndex).Cells(2).Text
                    dt.Rows(intIndex)("Ext_VoucherTypeID") = RepZero(txtExtVoucherTypeID.Text)
                    dt.Rows(intIndex)("Ext_VoucherID") = RepZero(txtExtVoucherID.Text)
                    dt.Rows(intIndex)("LedgerID") = grdBillReference.Rows(intIndex).Cells(5).Text
                    dt.Rows(intIndex)("FA_RefAgainst") = ddlRefAgainst.SelectedValue
                    dt.Rows(intIndex)("ParticularsID") = txtParticularsID.Text
                    dt.Rows(intIndex)("ParticularsName") = txtParticularsName.Text
                    dt.Rows(intIndex)("Amount") = txtAmount.Text
                    dt.Rows(intIndex)("AllowDeletion") = grdBillReference.Rows(intIndex).Cells(11).Text
                    dt.Rows(intIndex)("ICURRENT_AMD") = grdBillReference.Rows(intIndex).Cells(12).Text

                End If
            Next

            dt.AcceptChanges()
            HttpContext.Current.Session("DT_BillReference" + "_" + Guid) = dt
            dt.AcceptChanges()

            If Not HttpContext.Current.Session("SessDelVoucherBillRefID" + "_" + GUID) Is Nothing Then
                hidOtherBillRefDelete.Value = HttpContext.Current.Session("SessDelVoucherBillRefID" + "_" + GUID)
            End If

            If dt.Rows(intind)("AllowDeletion") = 1 Then
                lblRefErrMsg.Text = "Cannot Delete this Particulars"
                UpnlBillReference.Update()
            Else

                If (RepNull(dt.Rows(intind)("FA_VoucherBRID")) <> "" And RepNull(dt.Rows(intind)("FA_VoucherBRID")) <> "0") Then
                    If hidOtherBillRefDelete.Value = "" Then
                        hidOtherBillRefDelete.Value = CType(dt.Rows(intind)("FA_VoucherBRID"), String)
                    Else
                        hidOtherBillRefDelete.Value &= "," & CType(dt.Rows(intind)("FA_VoucherBRID"), String)
                    End If
                    HttpContext.Current.Session("SessDelVoucherBillRefID" + "_" + GUID) = hidOtherBillRefDelete.Value
                End If

                Dim strdcSummFlag As String
                strdcSummFlag = HttpContext.Current.Session("BillRefSummDelFlag")

                If dt.Rows(intind)("ICURRENT_AMD") <> "I" Then
                    If strdcSummFlag = "" Then
                        strdcSummFlag = dt.Rows(intind)("ParticularsID") 'dt.Rows(intind)("VoucherDetailID") & "," & dt.Rows(intind)("LedgerID") & "," & dt.Rows(intind)("HSerialID")
                    Else
                        strdcSummFlag = strdcSummFlag & "," & dt.Rows(intind)("ParticularsID")
                    End If
                End If

                HttpContext.Current.Session("BillRefSummDelFlag") = strdcSummFlag

                dt.Rows(intind).Delete()
                dt.AcceptChanges()
                HttpContext.Current.Session("DT_BillReference" + "_" + Guid) = dt
                grdBillReference.DataSource = dt
                grdBillReference.DataBind()
            End If

            For intI = 0 To grdBillReference.Rows.Count - 1
                Dim txtAmount As TextBox = CType(grdBillReference.Rows(intI).FindControl("txtAmount"), TextBox)
                Dim txtParticularsName As TextBox = CType(grdBillReference.Rows(intI).FindControl("txtParticularsName"), TextBox)
                Dim txtParticularsID As TextBox = CType(grdBillReference.Rows(intI).FindControl("txtParticularsID"), TextBox)
                Dim UsrCtrlBillReference As Usr_Ctrl_SearchListVer2 = CType(grdBillReference.Rows(intI).FindControl("UsrCtrlBillReference"), Usr_Ctrl_SearchListVer2)
                Dim ddlRefAgainst As DropDownList = CType(grdBillReference.Rows(intI).FindControl("ddlRefAgainst"), DropDownList)
                Dim txtExtVoucherTypeID As TextBox = CType(grdBillReference.Rows(intI).FindControl("txtExtVoucherTypeID"), TextBox)
                Dim txtExtVoucherID As TextBox = CType(grdBillReference.Rows(intI).FindControl("txtExtVoucherID"), TextBox)

                If Not IsDBNull(dt.Rows(intI)("Amount")) Then
                    txtAmount.Text = dt.Rows(intI)("Amount")
                    txtExtVoucherTypeID.Text = RepZero(dt.Rows(intI)("Ext_VoucherTypeID"))
                    txtExtVoucherID.Text = RepZero(dt.Rows(intI)("Ext_VoucherID"))
                    txtParticularsName.Text = dt.Rows(intI)("ParticularsName")
                    txtParticularsID.Text = dt.Rows(intI)("ParticularsID")
                    ddlRefAgainst.SelectedValue = dt.Rows(intI)("FA_RefAgainst")
                    UsrCtrlBillReference.UsrCtrlText = dt.Rows(intI)("ParticularsName")
                    UsrCtrlBillReference.UsrCtrlValue = dt.Rows(intI)("ParticularsID")

                    If grdBillReference.Rows(intI).Cells(12).Text <> "I" Then
                        ddlRefAgainst.Enabled = False
                        UsrCtrlBillReference.UsrCtrlEnabled = False
                    End If

                    UsrCtrlBillReference.UsrCtrl_AcceptChanges()
                End If
            Next

        Catch ex As Exception

        End Try
    End Sub

    Public Sub sb_GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaBillRefGridEvents.sb_GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
    End Sub

    Public Sub sb_GridSessionAdd() Implements ITIdeaBillRefGridEvents.sb_GridSessionAdd
        Dim grdBillReference As GridView = CType(Me.ParentObj.FindControl("grdBillReference"), GridView)
        Dim lblRefErrMsg As Label = CType(Me.ParentObj.FindControl("lblRefErrMsg"), Label)
        Dim HidBillRefDbCrAmt As HiddenField = CType(Me.ParentObj.FindControl("HidBillRefDbCrAmt"), HiddenField)
        Dim HidAllowedDbCr As HiddenField = CType(Me.ParentObj.FindControl("HidAllowedDbCr"), HiddenField)
        Dim pnlBillReference As Panel = CType(Me.ParentObj.FindControl("pnlBillReference"), Panel)
        Dim UpnlBillReference As UpdatePanel = CType(Me.ParentObj.FindControl("UpnlBillReference"), UpdatePanel)
        Dim blValidate As Boolean = False
        Dim hidGUID As HiddenField = CType(Me.ParentObj.FindControl("hidGUID"), HiddenField) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
        Dim GUID As String = hidGUID.Value

        Try
            Dim dtBillReference As DataTable = CType(HttpContext.Current.Session("DT_BillReference" + "_" + GUID), DataTable)
            Dim dtBillRefSummary As DataTable = CType(HttpContext.Current.Session("DT_BillRefSummary" + "_" + GUID), DataTable)
            Dim intIndex As Integer
            Dim intIndexJ As Integer
            Dim dblTotalAmt As Double = 0
            Dim strErrorMsg As String = ""
            Dim strTempErrorMsg As String = ""
            Dim strOpenErrorMsg As String = ""

            CtrlEnabled()

            For intIndex = 0 To grdBillReference.Rows.Count - 1
                Dim txtParticularsName As TextBox = CType(grdBillReference.Rows(intIndex).FindControl("txtParticularsName"), TextBox)
                Dim txtParticularsID As TextBox = CType(grdBillReference.Rows(intIndex).FindControl("txtParticularsID"), TextBox)
                Dim txtAmount As TextBox = CType(grdBillReference.Rows(intIndex).FindControl("txtAmount"), TextBox)
                Dim ddlRefAgainst As DropDownList = CType(grdBillReference.Rows(intIndex).FindControl("ddlRefAgainst"), DropDownList)

                Dim dsBillAgOpening As New DataSet
                ' Ledger Agains Opening checking
                If ddlRefAgainst.SelectedItem.Value = 3 Then
                    Dim strData As String = ""
                    Dim strLedgerID As String = grdBillReference.Rows(intIndex).Cells(5).Text

                    strData = dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strLedgerID, 0)
                    dsBillAgOpening = dbac.fn_sp_DataSetTblNm("USP_20301_S_BillRefAgnOpening", strData, "BillAgOpening")
                    If Not dsBillAgOpening Is Nothing Then
                        If dsBillAgOpening.Tables("BillAgOpening").Rows.Count > 0 Then
                            If CDbl(txtAmount.Text) > CDbl(dsBillAgOpening.Tables("BillAgOpening").Rows(0)("BalOpeningAmount")) Then
                                strOpenErrorMsg &= "Amount( " & txtAmount.Text & " ) should be <= Opening Balance( " & dsBillAgOpening.Tables("BillAgOpening").Rows(0)("BalOpeningAmount") & " )"
                            End If
                        Else
                            strOpenErrorMsg &= " Opening Balance not Existing this Ledger"
                        End If
                    Else
                        strOpenErrorMsg &= " Opening Balance not Existing this Ledger"
                    End If
                    
                End If


                '''''''''''''''''
                ddlRefAgainst.SelectedValue = ddlRefAgainst.SelectedValue

                Dim UsrCtrlBillReference As Usr_Ctrl_SearchListVer2 = CType(grdBillReference.Rows(intIndex).FindControl("UsrCtrlBillReference"), Usr_Ctrl_SearchListVer2)
                UsrCtrlBillReference.UsrCtrlText = txtParticularsName.Text
                UsrCtrlBillReference.UsrCtrlValue = txtParticularsID.Text
                UsrCtrlBillReference.UsrCtrl_AcceptChanges()
                '''''''''''''''''''''''''''

                '''''''''''''''''''''''''''''''''''''''''''''''''''''''''
                If strTempErrorMsg = "" Then
                    If UsrCtrlBillReference.UsrCtrlText = "" Then
                        blValidate = True
                    End If

                    If txtAmount.Text = "" Then
                        'strTempErrorMsg &= ParticularsName.Text & " Amount should not be Empty" & Chr(13)
                        blValidate = True
                    End If
                End If

                dblTotalAmt = dblTotalAmt + IIf(txtAmount.Text = "", 0, txtAmount.Text)
                '''''''''''''''''''''''''''''''''''''''''''''''''''

                If grdBillReference.Rows(intIndex).Cells(12).Text <> "I" Then
                    ddlRefAgainst.Enabled = False
                    UsrCtrlBillReference.UsrCtrlEnabled = False
                End If
                UsrCtrlBillReference.UsrCtrl_AcceptChanges()

                For intIndexJ = intIndex + 1 To grdBillReference.Rows.Count - 1
                    Dim txtParticularsNameJ As TextBox = CType(grdBillReference.Rows(intIndexJ).FindControl("txtParticularsName"), TextBox)
                    If txtParticularsName.Text = txtParticularsNameJ.Text Then
                        strErrorMsg = strErrorMsg & txtParticularsName.Text & Chr(13)
                    End If
                Next

            Next

            If strOpenErrorMsg <> "" Then
                lblRefErrMsg.Text = strOpenErrorMsg
                Exit Sub
            End If

            HidBillRefDbCrAmt.Value = dblTotalAmt
            If CDbl(HidAllowedDbCr.Value) <> CDbl(HidBillRefDbCrAmt.Value) Then
                blValidate = True
                Exit Sub
            End If

            If blValidate = True Then
                Exit Sub
            End If

            If strErrorMsg <> "" Then
                lblRefErrMsg.Text = "Same Particulars for this Active Grid Details " & strErrorMsg
                Exit Sub
            End If

            If dtBillRefSummary.Rows.Count > 0 Then

                For intIndex = 0 To grdBillReference.Rows.Count - 1
                    Dim UsrCtrlBillReference As Usr_Ctrl_SearchListVer2 = CType(grdBillReference.Rows(intIndex).FindControl("UsrCtrlBillReference"), Usr_Ctrl_SearchListVer2)
                    Dim ddlRefAgainst As DropDownList = CType(grdBillReference.Rows(intIndex).FindControl("ddlRefAgainst"), DropDownList)
                    Dim strLedgerID As String = grdBillReference.Rows(intIndex).Cells(5).Text
                    Dim txtParticularsName As TextBox = CType(grdBillReference.Rows(intIndex).FindControl("txtParticularsName"), TextBox)
                    Dim txtParticularsID As TextBox = CType(grdBillReference.Rows(intIndex).FindControl("txtParticularsID"), TextBox)

                    If dtBillReference.Rows(intIndex)("ICURRENT_AMD") = "I" Then
                        
                        Dim strParName As String
                        strParName = txtParticularsName.Text
                        Dim drRefSumm() As DataRow
                        drRefSumm = dtBillRefSummary.Select("ParticularsID = '" & txtParticularsID.Text & "' AND ParticularsName = '" & txtParticularsName.Text & "' AND LedgerID = '" & strLedgerID & "'")
                        'drRefSumm = dtBillRefSummary.Select("ParticularsName=" & strParName)
                        If drRefSumm.Length > 0 Then
                            strErrorMsg = strErrorMsg & txtParticularsName.Text & Chr(13)
                        End If

                        ' ''For intIndexJ = 0 To dtBillRefSummary.Rows.Count - 1
                        ' ''    Dim txtCostCentreJ As String = dtBillRefSummary.Rows(intIndexJ)("ParticularsName")
                        ' ''    If ParticularsName.Text = txtCostCentreJ And txtParticularsID.Text = dtBillRefSummary.Rows(intIndexJ)("ParticularsID") Then
                        ' ''        strErrorMsg = strErrorMsg & ParticularsName.Text & Chr(13)
                        ' ''    End If
                        ' ''Next
                    Else
                        'Dim txtParticularsName As TextBox = CType(grdBillReference.Rows(intIndex).FindControl("txtParticularsName"), TextBox)
                        'Dim txtParticularsID As TextBox = CType(grdBillReference.Rows(intIndex).FindControl("txtParticularsID"), TextBox)


                        Dim drRefSumm() As DataRow
                        drRefSumm = dtBillRefSummary.Select("VoucherDetailID <> " & dtBillReference.Rows(intIndex)("VoucherDetailID") & " AND ParticularsID = '" & txtParticularsID.Text & "' AND ParticularsName = '" & txtParticularsName.Text & "' AND LedgerID = '" & strLedgerID & "'")
                        'drRefSumm = dtBillRefSummary.Select("ParticularsName=" & strParName)
                        If drRefSumm.Length > 0 Then
                            strErrorMsg = strErrorMsg & txtParticularsName.Text & Chr(13)
                        End If


                        ' ''For intIndexJ = 0 To dtBillRefSummary.Rows.Count - 1
                        ' ''    Dim txtParticularsNameJ As String = dtBillRefSummary.Rows(intIndexJ)("ParticularsName")
                        ' ''    If dtBillRefSummary.Rows(intIndexJ)("VoucherDetailID") <> dtBillReference.Rows(intIndex)("VoucherDetailID") Then
                        ' ''        If txtParticularsName.Text = txtParticularsNameJ And txtParticularsID.Text = dtBillRefSummary.Rows(intIndexJ)("ParticularsID") And strLedgerID = dtBillRefSummary.Rows(intIndexJ)("LedgerID") Then
                        ' ''            strErrorMsg = strErrorMsg & txtParticularsName.Text & Chr(13)
                        ' ''        End If
                        ' ''    End If
                        ' ''Next
                    End If

                    If grdBillReference.Rows(intIndex).Cells(12).Text <> "I" Then
                        ddlRefAgainst.Enabled = False
                        UsrCtrlBillReference.UsrCtrlEnabled = False
                    End If
                    UsrCtrlBillReference.UsrCtrl_AcceptChanges()
                Next

                If strErrorMsg <> "" Then
                    lblRefErrMsg.Text = "Particulars Duplication - " & strErrorMsg
                    Exit Sub
                End If
            End If

            ' ''Dim strTempErrorMsg As String = ""
            ' ''For intIndex = 0 To grdBillReference.Rows.Count - 1
            ' ''    Dim ParticularsName As TextBox = CType(grdBillReference.Rows(intIndex).FindControl("ParticularsName"), TextBox)
            ' ''    Dim txtAmount As TextBox = CType(grdBillReference.Rows(intIndex).FindControl("txtAmount"), TextBox)
            ' ''    Dim UsrCtrlBillReference As Usr_Ctrl_SearchListVer2 = CType(grdBillReference.Rows(intIndex).FindControl("UsrCtrlBillReference"), Usr_Ctrl_SearchListVer2)
            ' ''    If UsrCtrlBillReference.UsrCtrlText = "" Then
            ' ''        strErrorMsg = "CostCentre should not be Emty"
            ' ''        Exit For
            ' ''    End If

            ' ''    If txtAmount.Text = "" Then
            ' ''        strTempErrorMsg &= ParticularsName.Text & " Amount should not be Empty" & Chr(13)
            ' ''        Exit For
            ' ''    End If
            ' ''Next

            ' ''If strErrorMsg <> "" Then
            ' ''    lblRefErrMsg.Text = strErrorMsg
            ' ''    Exit Sub
            ' ''End If

            ' ''For intIndex = 0 To grdBillReference.Rows.Count - 1
            ' ''    Dim ParticularsName As TextBox = CType(grdBillReference.Rows(intIndex).FindControl("ParticularsName"), TextBox)
            ' ''    Dim txtAmount As TextBox = CType(grdBillReference.Rows(intIndex).FindControl("txtAmount"), TextBox)
            ' ''    If txtAmount.Text = "" Then
            ' ''        strErrorMsg &= ParticularsName.Text & " Amount should not be Emty" & Chr(13)
            ' ''    End If
            ' ''Next

            ' ''If strErrorMsg <> "" Then
            ' ''    lblRefErrMsg.Text = strErrorMsg
            ' ''    Exit Sub
            ' ''End If

            intIndexJ = 0
            For intIndex = 0 To dtBillReference.Rows.Count - 1
                If dtBillReference.Rows(intIndex)("ICURRENT_AMD") <> "D" Then
                    Dim UsrCtrlBillReference As Usr_Ctrl_SearchListVer2 = CType(grdBillReference.Rows(intIndexJ).FindControl("UsrCtrlBillReference"), Usr_Ctrl_SearchListVer2)
                    Dim txtAmount As TextBox = CType(grdBillReference.Rows(intIndexJ).FindControl("txtAmount"), TextBox)
                    Dim txtParticularsName As TextBox = CType(grdBillReference.Rows(intIndexJ).FindControl("txtParticularsName"), TextBox)
                    Dim txtParticularsID As TextBox = CType(grdBillReference.Rows(intIndexJ).FindControl("txtParticularsID"), TextBox)
                    Dim ddlRefAgainst As DropDownList = CType(grdBillReference.Rows(intIndexJ).FindControl("ddlRefAgainst"), DropDownList)
                    Dim txtExtVoucherTypeID As TextBox = CType(grdBillReference.Rows(intIndexJ).FindControl("txtExtVoucherTypeID"), TextBox)
                    Dim txtExtVoucherID As TextBox = CType(grdBillReference.Rows(intIndexJ).FindControl("txtExtVoucherID"), TextBox)

                    dtBillReference.Rows(intIndex)("FA_VoucherBRID") = grdBillReference.Rows(intIndexJ).Cells(0).Text
                    dtBillReference.Rows(intIndex)("VoucherID") = grdBillReference.Rows(intIndexJ).Cells(1).Text
                    dtBillReference.Rows(intIndex)("VoucherDetailID") = grdBillReference.Rows(intIndexJ).Cells(2).Text
                    dtBillReference.Rows(intIndex)("Ext_VoucherTypeID") = RepZero(txtExtVoucherTypeID.Text)
                    dtBillReference.Rows(intIndex)("Ext_VoucherID") = RepZero(txtExtVoucherID.Text)
                    dtBillReference.Rows(intIndex)("LedgerID") = grdBillReference.Rows(intIndexJ).Cells(5).Text
                    dtBillReference.Rows(intIndex)("FA_RefAgainst") = ddlRefAgainst.SelectedValue
                    dtBillReference.Rows(intIndex)("ParticularsID") = txtParticularsID.Text
                    dtBillReference.Rows(intIndex)("ParticularsName") = txtParticularsName.Text
                    dtBillReference.Rows(intIndex)("Amount") = txtAmount.Text
                    If txtAmount.Text = "" Then
                        txtAmount.Text = "0"
                    End If
                    dblTotalAmt = dblTotalAmt + txtAmount.Text
                    dtBillReference.Rows(intIndex)("AllowDeletion") = grdBillReference.Rows(intIndexJ).Cells(11).Text
                    dtBillReference.Rows(intIndex)("ICURRENT_AMD") = grdBillReference.Rows(intIndexJ).Cells(12).Text
                    ddlRefAgainst.SelectedValue = dtBillReference.Rows(intIndex)("FA_RefAgainst")

                    UsrCtrlBillReference.UsrCtrlText = txtParticularsName.Text
                    UsrCtrlBillReference.UsrCtrlValue = txtParticularsID.Text

                    If grdBillReference.Rows(intIndex).Cells(12).Text <> "I" Then
                        ddlRefAgainst.Enabled = False
                        UsrCtrlBillReference.UsrCtrlEnabled = False
                    End If

                    UsrCtrlBillReference.UsrCtrl_AcceptChanges()

                    intIndexJ = intIndexJ + 1
                End If
            Next
            'HidBillRefDbCrAmt.Value = dblTotalAmt
            dtBillReference.AcceptChanges()
            HttpContext.Current.Session("DT_BillReference" + "_" + GUID) = dtBillReference

            If (strErrorMsg <> "" Or strTempErrorMsg <> "") Then
                lblRefErrMsg.Text = strErrorMsg
                UpnlBillReference.Update()
                Exit Sub
            End If

            ' ''pnlBillReference.Style.Add("display", "none")
            ' ''UpnlBillReference.Update()

            lblRefErrMsg.Text = ""
            pnlBillReference.Style.Add("Display", "None")
            UpnlBillReference.Update()

            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtDebit As TextBox = CType(headerRow.FindControl("txt_Debit"), TextBox)
            Dim txtCredit As TextBox = CType(headerRow.FindControl("txt_Credit"), TextBox)

            If txtDebit.Text <> "" Then
                objGridGen.sb_FocusTxt("txt_Debit", ParentObj, usrctrlSecondLevel)
                'txtDebit.Enabled = True
                'txtCredit.Enabled = False
            Else
                objGridGen.sb_FocusTxt("txt_Credit", ParentObj, usrctrlSecondLevel)
                'txtDebit.Enabled = False
                'txtCredit.Enabled = True
            End If

        Catch ex As Exception
            lblRefErrMsg.Text = ex.Message
        End Try
    End Sub

    Public Sub sb_LoadGrid() Implements ITIdeaBillRefGridEvents.sb_LoadGrid
        Dim HidBillRefDbCrAmt As HiddenField = CType(Me.ParentObj.FindControl("HidBillRefDbCrAmt"), HiddenField)
        Dim HidLedgerID As HiddenField = CType(Me.ParentObj.FindControl("HidLedgerID"), HiddenField)
        Dim HidVoucherTypeID As HiddenField = CType(Me.ParentObj.FindControl("HidVoucherTypeID"), HiddenField)
        Dim grdBillReference As GridView = CType(Me.ParentObj.FindControl("grdBillReference"), GridView)
        Dim pnlBillReference As Panel = CType(Me.ParentObj.FindControl("pnlBillReference"), Panel)
        Dim UpnlBillReference As UpdatePanel = CType(Me.ParentObj.FindControl("UpnlBillReference"), UpdatePanel)
        Dim lblRefErrMsg As Label = CType(Me.ParentObj.FindControl("lblRefErrMsg"), Label)
        lblRefErrMsg.Text = ""

        Dim hidGUID As HiddenField = CType(Me.ParentObj.FindControl("hidGUID"), HiddenField) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
        Dim GUID As String = hidGUID.Value

        Dim intI As Integer
        Try
            Dim intIndex As Integer
            Dim dtBillReference As DataTable = CType(HttpContext.Current.Session("DT_BillReference" + "_" + Guid), DataTable)
            Dim dr As DataRow

            If dtBillReference.Rows.Count > 0 Then

                If RepZero(dtBillReference.Rows(0)("LedgerID")) <> RepZero(HidLedgerID.Value) Then
                    dtBillReference.Rows.Clear()
                    dtBillReference.AcceptChanges()
                End If

                If dtBillReference.Rows.Count = 0 Then

                    'For intIndex = dtBillReference.Rows.Count To CInt(intCountOffSNo) - 1
                    dr = dtBillReference.NewRow
                    dr("FA_VoucherBRID") = "0"
                    dr("VoucherID") = "0"
                    dr("VoucherDetailID") = "0"
                    dr("Ext_VoucherTypeID") = ""
                    dr("Ext_VoucherID") = ""
                    dr("LedgerID") = HidLedgerID.Value
                    dr("FA_RefAgainst") = "0"
                    dr("ParticularsID") = ""
                    dr("ParticularsName") = ""
                    dr("Amount") = ""
                    dr("AllowDeletion") = "0"
                    dr("ICURRENT_AMD") = "I"
                    dtBillReference.Rows.Add(dr)
                    'Next
                End If

                dtBillReference.AcceptChanges()
                HttpContext.Current.Session("DT_BillReference" + "_" + Guid) = dtBillReference

                Dim dtBillRefTot As New DataTable
                dtBillRefTot = dtBillReference.Copy()
                For intI = 0 To dtBillRefTot.Rows.Count - 1
                    If dtBillRefTot.Rows(intI)("ICURRENT_AMD") = "D" Then
                        dtBillRefTot.Rows(intI).Delete()
                    End If
                Next
                dtBillRefTot.AcceptChanges()
                grdBillReference.DataSource = dtBillRefTot
                grdBillReference.DataBind()

                For intI = 0 To grdBillReference.Rows.Count - 1
                    Dim txtAmount As TextBox = CType(grdBillReference.Rows(intI).FindControl("txtAmount"), TextBox)
                    Dim txtExtVoucherTypeID As TextBox = CType(grdBillReference.Rows(intI).FindControl("txtExtVoucherTypeID"), TextBox)
                    Dim txtExtVoucherID As TextBox = CType(grdBillReference.Rows(intI).FindControl("txtExtVoucherID"), TextBox)
                    Dim txtParticularsName As TextBox = CType(grdBillReference.Rows(intI).FindControl("txtParticularsName"), TextBox)
                    Dim UsrCtrlBillReference As Usr_Ctrl_SearchListVer2 = CType(grdBillReference.Rows(intI).FindControl("UsrCtrlBillReference"), Usr_Ctrl_SearchListVer2)
                    Dim txtBillReferenceList As TextBox = CType(UsrCtrlBillReference.FindControl("txtsearch"), TextBox)
                    Dim txtParticularsID As TextBox = CType(grdBillReference.Rows(intI).FindControl("txtParticularsID"), TextBox)
                    Dim ddlRefAgainst As DropDownList = CType(grdBillReference.Rows(intI).FindControl("ddlRefAgainst"), DropDownList)

                    If Not IsDBNull(dtBillRefTot.Rows(intI)("Amount")) Then
                        txtAmount.Text = dtBillRefTot.Rows(intI)("Amount")
                        txtExtVoucherTypeID.Text = RepZero(dtBillRefTot.Rows(intI)("Ext_VoucherTypeID"))
                        txtExtVoucherID.Text = RepZero(dtBillRefTot.Rows(intI)("Ext_VoucherID"))
                        txtParticularsName.Text = dtBillRefTot.Rows(intI)("ParticularsName")
                        UsrCtrlBillReference.UsrCtrlText = dtBillRefTot.Rows(intI)("ParticularsName")
                        UsrCtrlBillReference.UsrCtrlValue = RepNull(dtBillRefTot.Rows(intI)("ParticularsID"))
                        txtParticularsID.Text = RepNull(dtBillRefTot.Rows(intI)("ParticularsID"))
                        ddlRefAgainst.SelectedValue = dtBillRefTot.Rows(intI)("FA_RefAgainst")
                        UsrCtrlBillReference.UsrCtrl_AcceptChanges()
                    End If

                    If grdBillReference.Rows(intI).Cells(12).Text <> "I" Then
                        ddlRefAgainst.Enabled = False
                        UsrCtrlBillReference.UsrCtrlEnabled = False
                    End If
                    UsrCtrlBillReference.UsrCtrl_AcceptChanges()
                Next

                If lblRefErrMsg.Text <> "" Then
                    pnlBillReference.Style.Add("display", "table-cell")
                    UpnlBillReference.Update()
                    Exit Sub
                End If

            Else
                'For intIndex = 0 To CInt(intCountOffSNo) - 1
                dr = dtBillReference.NewRow
                dr("FA_VoucherBRID") = "0"
                dr("VoucherID") = "0"
                dr("VoucherDetailID") = "0"
                dr("Ext_VoucherTypeID") = ""
                dr("Ext_VoucherID") = ""
                dr("LedgerID") = HidLedgerID.Value
                dr("FA_RefAgainst") = "0"
                dr("ParticularsID") = ""
                dr("ParticularsName") = ""
                dr("Amount") = ""
                dr("AllowDeletion") = "0"
                dr("ICURRENT_AMD") = "I"


                dtBillReference.Rows.Add(dr)
                'Next

                dtBillReference.AcceptChanges()
                HttpContext.Current.Session("DT_BillReference" + "_" + Guid) = dtBillReference
                grdBillReference.DataSource = dtBillReference
                grdBillReference.DataBind()
                For intI = 0 To grdBillReference.Rows.Count - 1
                    Dim txtAmount As TextBox = CType(grdBillReference.Rows(intI).FindControl("txtAmount"), TextBox)
                    If Not IsDBNull(dtBillReference.Rows(intI)("Amount")) Then
                        txtAmount.Text = dtBillReference.Rows(intI)("Amount")
                    End If
                Next
            End If

            pnlBillReference.Style.Add("display", "table-cell")

            Dim txtParticularName As TextBox = CType(grdBillReference.Rows(0).FindControl("txtParticularsName"), TextBox)
            Dim txtParticularID As TextBox = CType(grdBillReference.Rows(0).FindControl("txtParticularsID"), TextBox)
            Dim ddlBRefAgainst As DropDownList = CType(grdBillReference.Rows(0).FindControl("ddlRefAgainst"), DropDownList)
            Dim UsrCtrlBillReference1 As Usr_Ctrl_SearchListVer2 = CType(grdBillReference.Rows(0).FindControl("UsrCtrlBillReference"), Usr_Ctrl_SearchListVer2)
            If ddlBRefAgainst.SelectedValue = 2 Then
                UsrCtrlBillReference1.ListHeight = 170
            ElseIf ddlBRefAgainst.SelectedValue = 3 Then
                UsrCtrlBillReference1.ListHeight = 170
            Else
                UsrCtrlBillReference1.ListHeight = 0
                Dim txt As TextBox = UsrCtrlBillReference1.FindControl("txtsearch")
                txt.ToolTip = ""
            End If

            UpnlBillReference.Update()

            CtrlEnabled()
        Catch ex As Exception
            lblRefErrMsg.Text = ex.Message
        End Try
    End Sub

    Public Sub sb_LoadGridCol() Implements ITIdeaBillRefGridEvents.sb_LoadGridCol
        Try
            Dim hidGUID As HiddenField = CType(Me.ParentObj.FindControl("hidGUID"), HiddenField) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
            Dim GUID As String = hidGUID.Value

            If (HttpContext.Current.Session("DT_BillReference" + "_" + Guid) Is Nothing) Then
                Dim dtSNo As New DataTable()
                Dim FA_VoucherBRID As New DataColumn("FA_VoucherBRID")
                Dim VoucherID As New DataColumn("VoucherID")
                Dim VoucherDetailID As New DataColumn("VoucherDetailID")
                Dim Ext_VoucherTypeID As New DataColumn("Ext_VoucherTypeID")
                Dim Ext_VoucherID As New DataColumn("Ext_VoucherID")
                Dim LedgerID As New DataColumn("LedgerID")
                Dim FA_RefAgainst As New DataColumn("FA_RefAgainst")
                Dim ParticularsID As New DataColumn("ParticularsID")
                Dim ParticularsName As New DataColumn("ParticularsName")
                Dim Amount As New DataColumn("Amount")
                Dim AllowDeletion As New DataColumn("AllowDeletion")
                Dim ICURRENT_AMD As New DataColumn("ICURRENT_AMD")
                dtSNo.Columns.Add(FA_VoucherBRID)
                dtSNo.Columns.Add(VoucherID)
                dtSNo.Columns.Add(VoucherDetailID)
                dtSNo.Columns.Add(Ext_VoucherTypeID)
                dtSNo.Columns.Add(Ext_VoucherID)
                dtSNo.Columns.Add(LedgerID)
                dtSNo.Columns.Add(FA_RefAgainst)
                dtSNo.Columns.Add(ParticularsID)
                dtSNo.Columns.Add(ParticularsName)
                dtSNo.Columns.Add(Amount)
                dtSNo.Columns.Add(AllowDeletion)
                dtSNo.Columns.Add(ICURRENT_AMD)
                HttpContext.Current.Session("DT_BillReference" + "_" + Guid) = dtSNo
            End If
            If (HttpContext.Current.Session("DT_BillRefSummary" + "_" + Guid) Is Nothing) Then
                Dim dtBillRefSummary As New DataTable()
                Dim FA_VoucherBRIDS As New DataColumn("FA_VoucherBRID")
                Dim VoucherIDS As New DataColumn("VoucherID")
                Dim VoucherDetailIDS As New DataColumn("VoucherDetailID")
                Dim Ext_VoucherTypeIDS As New DataColumn("Ext_VoucherTypeID")
                Dim Ext_VoucherIDS As New DataColumn("Ext_VoucherID")
                Dim LedgerIDS As New DataColumn("LedgerID")
                Dim FA_RefAgainstS As New DataColumn("FA_RefAgainst")
                Dim ParticularsIDS As New DataColumn("ParticularsID")
                Dim ParticularsNameS As New DataColumn("ParticularsName")
                Dim AmountS As New DataColumn("Amount")
                Dim AllowDeletionS As New DataColumn("AllowDeletion")
                Dim ICURRENT_AMDS As New DataColumn("ICURRENT_AMD")
                dtBillRefSummary.Columns.Add(FA_VoucherBRIDS)
                dtBillRefSummary.Columns.Add(VoucherIDS)
                dtBillRefSummary.Columns.Add(VoucherDetailIDS)
                dtBillRefSummary.Columns.Add(Ext_VoucherTypeIDS)
                dtBillRefSummary.Columns.Add(Ext_VoucherIDS)
                dtBillRefSummary.Columns.Add(LedgerIDS)
                dtBillRefSummary.Columns.Add(FA_RefAgainstS)
                dtBillRefSummary.Columns.Add(ParticularsIDS)
                dtBillRefSummary.Columns.Add(ParticularsNameS)
                dtBillRefSummary.Columns.Add(AmountS)
                dtBillRefSummary.Columns.Add(AllowDeletionS)
                dtBillRefSummary.Columns.Add(ICURRENT_AMDS)
                HttpContext.Current.Session("DT_BillRefSummary" + "_" + Guid) = dtBillRefSummary
            End If
        Catch ex As Exception

        End Try

    End Sub
    Private Function RepNull(ByVal DtField As Object)
        Try
            If IsDBNull(DtField) Then
                DtField = ""
                Return DtField
            Else
                Return DtField
            End If

        Catch ex As Exception
            Return DtField = 0
        End Try
    End Function
    Private Function RepZero(ByVal DtField As Object)
        Try
            If (IsDBNull(DtField) Or (DtField) = "") Then
                DtField = 0
                Return DtField
            Else
                Return DtField
            End If

        Catch ex As Exception
            Return DtField = 0
        End Try
    End Function

    Private Sub CtrlEnabled()
        Dim lblRefErrMsg As Label = CType(Me.ParentObj.FindControl("lblRefErrMsg"), Label)
        Try
            Dim hid_RefRowEdit As HiddenField = CType(Me.ParentObj.FindControl("hid_RefRowEdit"), HiddenField)
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_LedgerName As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_LedgerName"), Usr_Ctrl_SearchListVer2)

            If (hid_RefRowEdit.Value = "1") Then
                txt_LedgerName.CtrlEnabled(False)
            End If
        Catch ex As Exception
            lblRefErrMsg.Text = ex.Message
        End Try

    End Sub
End Class
