Imports Microsoft.VisualBasic
Imports System.Data

Public Class Grid_VoucherCostCentre
    Implements ITIdeaSubGridEvents
    Dim objGridGen As New GridGen
    Dim dbac As New DBAccess.DBAccess
    Dim ParentObj As System.Web.UI.Control
    Dim usrctrThirdLevel As New UserControl
    Dim usrctrlSecondLevel As New usrctrl_IdeaGridVer21
    Dim dt As New DataTable
    Public Sub grdSubGrid_RowCommand() Implements ITIdeaSubGridEvents.grdSubGrid_RowCommand
        Dim intI As Integer
        Dim grdCostCentre As GridView = CType(Me.ParentObj.FindControl("grdCostCentre"), GridView)
        Dim HidLedgerID As HiddenField = CType(Me.ParentObj.FindControl("HidLedgerID"), HiddenField)


        Dim hid_RowEdit As HiddenField = CType(Me.ParentObj.FindControl("hid_RowEdit"), HiddenField)
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim txt_LedgerName As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_LedgerName"), Usr_Ctrl_SearchListVer2)

        Dim hidGUID As HiddenField = CType(Me.ParentObj.FindControl("hidGUID"), HiddenField) ''''''--------FOR SESSION HANDLING - VIGNESHKANNAN -@ 05-Jul-2024---------''''''
        Dim GUID As String = hidGUID.Value

        Try
            Dim dtCostCentre As New DataTable
            Dim dr As DataRow
            Dim intIndex As Integer
            dtCostCentre = CType(HttpContext.Current.Session("DT_VoucherCostCentre" + "_" + GUID), System.Data.DataTable)
            For intIndex = 0 To dtCostCentre.Rows.Count - 1
                If dtCostCentre.Rows(intIndex)("ICURRENT_AMD") <> "D" Then
                    Dim txtAmount As TextBox = CType(grdCostCentre.Rows(intIndex).FindControl("txtAmount"), TextBox)
                    Dim txtCostCentre As TextBox = CType(grdCostCentre.Rows(intIndex).FindControl("txtCostCentre"), TextBox)
                    Dim txtCostCentreID As TextBox = CType(grdCostCentre.Rows(intIndex).FindControl("txtCostCentreID"), TextBox)
                    dtCostCentre.Rows(intIndex)("CCDetailID") = grdCostCentre.Rows(intIndex).Cells(0).Text
                    dtCostCentre.Rows(intIndex)("VoucherID") = grdCostCentre.Rows(intIndex).Cells(1).Text
                    dtCostCentre.Rows(intIndex)("VoucherDetailID") = grdCostCentre.Rows(intIndex).Cells(2).Text
                    dtCostCentre.Rows(intIndex)("LedgerID") = grdCostCentre.Rows(intIndex).Cells(3).Text
                    dtCostCentre.Rows(intIndex)("CostCentreID") = txtCostCentreID.Text
                    dtCostCentre.Rows(intIndex)("CostCentreName") = txtCostCentre.Text
                    dtCostCentre.Rows(intIndex)("Amount") = txtAmount.Text
                    dtCostCentre.Rows(intIndex)("AllowDeletion") = grdCostCentre.Rows(intIndex).Cells(8).Text
                    dtCostCentre.Rows(intIndex)("ICURRENT_AMD") = grdCostCentre.Rows(intIndex).Cells(9).Text
                End If
            Next

            If Not HttpContext.Current.Session("DT_VoucherCostCentre" + "_" + GUID) Is Nothing Then
                dr = dtCostCentre.NewRow
                dr("CCDetailID") = "0"
                dr("VoucherID") = dtCostCentre.Rows(0)("VoucherID")
                dr("VoucherDetailID") = dtCostCentre.Rows(0)("VoucherDetailID")
                dr("LedgerID") = HidLedgerID.Value
                dr("CostCentreID") = "0"
                dr("CostCentreName") = ""
                dr("Amount") = ""
                dr("AllowDeletion") = "0"
                dr("ICURRENT_AMD") = "I"


                dtCostCentre.Rows.Add(dr)
                dtCostCentre.AcceptChanges()
                HttpContext.Current.Session("DT_VoucherCostCentre" + "_" + GUID) = dtCostCentre
                dtCostCentre.AcceptChanges()
                grdCostCentre.DataSource = dtCostCentre
                grdCostCentre.DataBind()

                For intI = 0 To grdCostCentre.Rows.Count - 1
                    Dim txtAmount As TextBox = CType(grdCostCentre.Rows(intI).FindControl("txtAmount"), TextBox)
                    Dim txtCostCentre As TextBox = CType(grdCostCentre.Rows(intI).FindControl("txtCostCentre"), TextBox)
                    Dim UsrCtrlCostCentre As Usr_Ctrl_SearchListVer2 = CType(grdCostCentre.Rows(intI).FindControl("UsrCtrlCostCentre"), Usr_Ctrl_SearchListVer2)
                    Dim txtCostCentreList As TextBox = CType(UsrCtrlCostCentre.FindControl("txtsearch"), TextBox)
                    Dim txtCostCentreID As TextBox = CType(grdCostCentre.Rows(intI).FindControl("txtCostCentreID"), TextBox)

                    If Not IsDBNull(dtCostCentre.Rows(intI)("Amount")) Then
                        txtAmount.Text = dtCostCentre.Rows(intI)("Amount")
                        txtCostCentre.Text = dtCostCentre.Rows(intI)("CostCentreName")
                        txtCostCentreID.Text = dtCostCentre.Rows(intI)("CostCentreID")

                        UsrCtrlCostCentre.UsrCtrlText = dtCostCentre.Rows(intI)("CostCentreName")
                        UsrCtrlCostCentre.UsrCtrlValue = dtCostCentre.Rows(intI)("CostCentreID")

                        If grdCostCentre.Rows(intI).Cells(9).Text <> "I" Then
                            UsrCtrlCostCentre.UsrCtrlEnabled = False
                        End If

                        UsrCtrlCostCentre.UsrCtrl_AcceptChanges()
                    End If
                Next
            End If
            txt_LedgerName.CtrlEnabled(False)
        Catch ex As Exception

        End Try
    End Sub

    Public Sub sb_GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaSubGridEvents.sb_GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
    End Sub

    Public Sub grdSubGrid_RowDeleting(ByVal intind As Integer) Implements ITIdeaSubGridEvents.grdSubGrid_RowDeleting
        Dim lblQtyErrMsg As Label = CType(Me.ParentObj.FindControl("lblQtyErrMsg"), Label)
        Dim hidOtherDelete As HiddenField = CType(Me.ParentObj.FindControl("hidOtherDelete"), HiddenField)
        Dim grdCostCentre As GridView = CType(Me.ParentObj.FindControl("grdCostCentre"), GridView)
        Dim UpnlCostCentre As UpdatePanel = CType(Me.ParentObj.FindControl("UpnlCostCentre"), UpdatePanel)
        Dim hidGUID As HiddenField = CType(Me.ParentObj.FindControl("hidGUID"), HiddenField) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
        Dim GUID As String = hidGUID.Value

        Dim intI As Integer
        Dim intIndex As Integer

        Try

            CtrlEnabled()

            Dim dtSno As New DataTable
            dt = CType(HttpContext.Current.Session("DT_VoucherCostCentre" + "_" + GUID), System.Data.DataTable)

            For intIndex = 0 To dt.Rows.Count - 1
                If dt.Rows(intIndex)("ICURRENT_AMD") <> "D" Then
                    Dim txtAmount As TextBox = CType(grdCostCentre.Rows(intIndex).FindControl("txtAmount"), TextBox)
                    Dim txtCostCentre As TextBox = CType(grdCostCentre.Rows(intIndex).FindControl("txtCostCentre"), TextBox)
                    Dim txtCostCentreID As TextBox = CType(grdCostCentre.Rows(intIndex).FindControl("txtCostCentreID"), TextBox)

                    dt.Rows(intIndex)("CCDetailID") = grdCostCentre.Rows(intIndex).Cells(0).Text
                    dt.Rows(intIndex)("VoucherID") = grdCostCentre.Rows(intIndex).Cells(1).Text
                    dt.Rows(intIndex)("VoucherDetailID") = grdCostCentre.Rows(intIndex).Cells(2).Text
                    dt.Rows(intIndex)("LedgerID") = grdCostCentre.Rows(intIndex).Cells(3).Text
                    dt.Rows(intIndex)("CostCentreID") = txtCostCentreID.Text
                    dt.Rows(intIndex)("CostCentreName") = txtCostCentre.Text
                    dt.Rows(intIndex)("Amount") = txtAmount.Text
                    dt.Rows(intI)("AllowDeletion") = grdCostCentre.Rows(intI).Cells(8).Text
                    dt.Rows(intIndex)("ICURRENT_AMD") = grdCostCentre.Rows(intIndex).Cells(9).Text

                End If
            Next

            dt.AcceptChanges()
            HttpContext.Current.Session("DT_VoucherCostCentre" + "_" + GUID) = dt
            dt.AcceptChanges()

            If Not HttpContext.Current.Session("SessDelVoucherCostCentreID" + "_" + GUID) Is Nothing Then
                hidOtherDelete.Value = HttpContext.Current.Session("SessDelVoucherCostCentreID" + "_" + GUID)
            End If

            If dt.Rows(intind)("AllowDeletion") = 1 Then
                lblQtyErrMsg.Text = "Cannot Delete this CostCentre"
                UpnlCostCentre.Update()
            Else

                If (RepNull(dt.Rows(intind)("CCDetailID")) <> "" And RepNull(dt.Rows(intind)("CCDetailID")) <> "0") Then
                    If hidOtherDelete.Value = "" Then
                        hidOtherDelete.Value = CType(dt.Rows(intind)("CCDetailID"), String)
                    Else
                        hidOtherDelete.Value &= "," & CType(dt.Rows(intind)("CCDetailID"), String)
                    End If
                    HttpContext.Current.Session("SessDelVoucherCostCentreID" + "_" + GUID) = hidOtherDelete.Value
                End If

                Dim strdcSummFlag As String
                strdcSummFlag = HttpContext.Current.Session("CostCentreSummDelFlag")

                If dt.Rows(intind)("ICURRENT_AMD") <> "I" Then
                    If strdcSummFlag = "" Then
                        strdcSummFlag = dt.Rows(intind)("CostCentreID") 'dt.Rows(intind)("VoucherDetailID") & "," & dt.Rows(intind)("LedgerID") & "," & dt.Rows(intind)("HSerialID")
                    Else
                        strdcSummFlag = strdcSummFlag & "," & dt.Rows(intind)("CostCentreID")
                    End If
                End If

                HttpContext.Current.Session("CostCentreSummDelFlag") = strdcSummFlag

                dt.Rows(intind).Delete()
                dt.AcceptChanges()
                HttpContext.Current.Session("DT_VoucherCostCentre" + "_" + GUID) = dt
                grdCostCentre.DataSource = dt
                grdCostCentre.DataBind()
            End If

            For intI = 0 To grdCostCentre.Rows.Count - 1
                Dim txtAmount As TextBox = CType(grdCostCentre.Rows(intI).FindControl("txtAmount"), TextBox)
                Dim txtCostCentre As TextBox = CType(grdCostCentre.Rows(intI).FindControl("txtCostCentre"), TextBox)
                Dim txtCostCentreID As TextBox = CType(grdCostCentre.Rows(intI).FindControl("txtCostCentreID"), TextBox)
                Dim UsrCtrlCostCentre As Usr_Ctrl_SearchListVer2 = CType(grdCostCentre.Rows(intI).FindControl("UsrCtrlCostCentre"), Usr_Ctrl_SearchListVer2)

                If Not IsDBNull(dt.Rows(intI)("Amount")) Then
                    txtAmount.Text = dt.Rows(intI)("Amount")
                    txtCostCentre.Text = dt.Rows(intI)("CostCentreName")
                    txtCostCentreID.Text = dt.Rows(intI)("CostCentreID")

                    UsrCtrlCostCentre.UsrCtrlText = dt.Rows(intI)("CostCentreName")
                    UsrCtrlCostCentre.UsrCtrlValue = dt.Rows(intI)("CostCentreID")

                    If grdCostCentre.Rows(intI).Cells(9).Text <> "I" Then
                        UsrCtrlCostCentre.UsrCtrlEnabled = False
                    End If

                    UsrCtrlCostCentre.UsrCtrl_AcceptChanges()
                End If
            Next

        Catch ex As Exception

        End Try
    End Sub

    Public Sub sb_GridSessionAdd() Implements ITIdeaSubGridEvents.sb_GridSessionAdd
        Dim grdCostCentre As GridView = CType(Me.ParentObj.FindControl("grdCostCentre"), GridView)
        Dim lblQtyErrMsg As Label = CType(Me.ParentObj.FindControl("lblQtyErrMsg"), Label)
        Dim HidCostDbCrAmt As HiddenField = CType(Me.ParentObj.FindControl("HidCostDbCrAmt"), HiddenField)
        Dim HidAllowedDbCr As HiddenField = CType(Me.ParentObj.FindControl("HidAllowedDbCr"), HiddenField)
        Dim pnlCostCentre As Panel = CType(Me.ParentObj.FindControl("pnlCostCentre"), Panel)
        Dim UpnlCostCentre As UpdatePanel = CType(Me.ParentObj.FindControl("UpnlCostCentre"), UpdatePanel)
        Dim blValidate As Boolean = False

        Dim hidGUID As HiddenField = CType(Me.ParentObj.FindControl("hidGUID"), HiddenField) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
        Dim GUID As String = hidGUID.Value

        Try
            Dim dtCostCentre As DataTable = CType(HttpContext.Current.Session("DT_VoucherCostCentre" + "_" + GUID), DataTable)
            Dim dtCostSummary As DataTable = CType(HttpContext.Current.Session("DT_VoucherCostSummary" + "_" + GUID), DataTable)
            Dim intIndex As Integer
            Dim intIndexJ As Integer
            Dim dblTotalAmt As Double = 0
            Dim strErrorMsg As String = ""
            Dim strTempErrorMsg As String = ""

            CtrlEnabled()

            For intIndex = 0 To grdCostCentre.Rows.Count - 1
                Dim txtCostCentre As TextBox = CType(grdCostCentre.Rows(intIndex).FindControl("txtCostCentre"), TextBox)
                Dim txtCostCentreID As TextBox = CType(grdCostCentre.Rows(intIndex).FindControl("txtCostCentreID"), TextBox)
                Dim txtAmount As TextBox = CType(grdCostCentre.Rows(intIndex).FindControl("txtAmount"), TextBox)

                '''''''''''''''''
                Dim UsrCtrlCostCentre As Usr_Ctrl_SearchListVer2 = CType(grdCostCentre.Rows(intIndex).FindControl("UsrCtrlCostCentre"), Usr_Ctrl_SearchListVer2)
                UsrCtrlCostCentre.UsrCtrlText = txtCostCentre.Text
                UsrCtrlCostCentre.UsrCtrlValue = txtCostCentreID.Text
                UsrCtrlCostCentre.UsrCtrl_AcceptChanges()
                '''''''''''''''''''''''''''

                '''''''''''''''''''''''''''''''''''''''''''''''''''''''''
                If strTempErrorMsg = "" Then
                    If UsrCtrlCostCentre.UsrCtrlText = "" Then
                        'strTempErrorMsg = "CostCentre should not be Emty"
                        blValidate = True
                    End If

                    If txtAmount.Text = "" Then
                        'strTempErrorMsg &= txtCostCentre.Text & " Amount should not be Empty" & Chr(13)
                        blValidate = True
                    End If
                End If

                dblTotalAmt = dblTotalAmt + IIf(txtAmount.Text = "", 0, txtAmount.Text)
                '''''''''''''''''''''''''''''''''''''''''''''''''''

                If grdCostCentre.Rows(intIndex).Cells(9).Text <> "I" Then
                    UsrCtrlCostCentre.UsrCtrlEnabled = False
                End If
                UsrCtrlCostCentre.UsrCtrl_AcceptChanges()

                For intIndexJ = intIndex + 1 To grdCostCentre.Rows.Count - 1
                    Dim txtCostCentreJ As TextBox = CType(grdCostCentre.Rows(intIndexJ).FindControl("txtCostCentre"), TextBox)
                    If txtCostCentre.Text = txtCostCentreJ.Text Then
                        strErrorMsg = strErrorMsg & txtCostCentre.Text & Chr(13)
                    End If
                Next

            Next

            HidCostDbCrAmt.Value = dblTotalAmt

            If CDbl(HidAllowedDbCr.Value) <> CDbl(HidCostDbCrAmt.Value) Then
                blValidate = True
                Exit Sub
            End If

            If blValidate = True Then
                Exit Sub
            End If

            If strErrorMsg <> "" Then
                lblQtyErrMsg.Text = "Same CostCentre for this Active Grid Details " & strErrorMsg
                Exit Sub
            End If

            If dtCostSummary.Rows.Count > 0 Then

                For intIndex = 0 To grdCostCentre.Rows.Count - 1
                    Dim UsrCtrlCostCentre As Usr_Ctrl_SearchListVer2 = CType(grdCostCentre.Rows(intIndex).FindControl("UsrCtrlCostCentre"), Usr_Ctrl_SearchListVer2)
                    If dtCostCentre.Rows(intIndex)("ICURRENT_AMD") = "I" Then
                        Dim txtCostCentre As TextBox = CType(grdCostCentre.Rows(intIndex).FindControl("txtCostCentre"), TextBox)
                        Dim txtCostCentreID As TextBox = CType(grdCostCentre.Rows(intIndex).FindControl("txtCostCentreID"), TextBox)

                        Dim drCstSumm() As DataRow
                        drCstSumm = dtCostSummary.Select("CostCentreID = " & txtCostCentreID.Text)
                        If drCstSumm.Length > 0 Then
                            strErrorMsg = strErrorMsg & txtCostCentre.Text & Chr(13)
                        End If

                        ' ''For intIndexJ = 0 To dtCostSummary.Rows.Count - 1
                        ' ''    Dim txtCostCentreJ As String = dtCostSummary.Rows(intIndexJ)("CostCentreName")
                        ' ''    If txtCostCentre.Text = txtCostCentreJ And txtCostCentreID.Text = dtCostSummary.Rows(intIndexJ)("CostCentreID") Then
                        ' ''        strErrorMsg = strErrorMsg & txtCostCentre.Text & Chr(13)
                        ' ''    End If
                        ' ''Next
                    Else
                        Dim txtCostCentre As TextBox = CType(grdCostCentre.Rows(intIndex).FindControl("txtCostCentre"), TextBox)
                        Dim txtCostCentreID As TextBox = CType(grdCostCentre.Rows(intIndex).FindControl("txtCostCentreID"), TextBox)
                        For intIndexJ = 0 To dtCostSummary.Rows.Count - 1
                            Dim txtCostCentreJ As String = dtCostSummary.Rows(intIndexJ)("CostCentreName")
                            If dtCostSummary.Rows(intIndexJ)("VoucherDetailID") <> dtCostCentre.Rows(intIndex)("VoucherDetailID") Then
                                If txtCostCentre.Text = txtCostCentreJ And txtCostCentreID.Text = dtCostSummary.Rows(intIndexJ)("CostCentreID") Then
                                    strErrorMsg = strErrorMsg & txtCostCentre.Text & Chr(13)
                                End If
                            End If
                        Next
                    End If

                    If grdCostCentre.Rows(intIndex).Cells(8).Text <> "I" Then
                        UsrCtrlCostCentre.UsrCtrlEnabled = False
                    End If
                    UsrCtrlCostCentre.UsrCtrl_AcceptChanges()
                Next

                If strErrorMsg <> "" Then
                    lblQtyErrMsg.Text = "CostCentre Duplication - " & strErrorMsg
                    Exit Sub
                End If
            End If

            ' ''Dim strTempErrorMsg As String = ""
            ' ''For intIndex = 0 To grdCostCentre.Rows.Count - 1
            ' ''    Dim txtCostCentre As TextBox = CType(grdCostCentre.Rows(intIndex).FindControl("txtCostCentre"), TextBox)
            ' ''    Dim txtAmount As TextBox = CType(grdCostCentre.Rows(intIndex).FindControl("txtAmount"), TextBox)
            ' ''    Dim UsrCtrlCostCentre As Usr_Ctrl_SearchListVer2 = CType(grdCostCentre.Rows(intIndex).FindControl("UsrCtrlCostCentre"), Usr_Ctrl_SearchListVer2)
            ' ''    If UsrCtrlCostCentre.UsrCtrlText = "" Then
            ' ''        strErrorMsg = "CostCentre should not be Emty"
            ' ''        Exit For
            ' ''    End If

            ' ''    If txtAmount.Text = "" Then
            ' ''        strTempErrorMsg &= txtCostCentre.Text & " Amount should not be Empty" & Chr(13)
            ' ''        Exit For
            ' ''    End If
            ' ''Next

            ' ''If strErrorMsg <> "" Then
            ' ''    lblQtyErrMsg.Text = strErrorMsg
            ' ''    Exit Sub
            ' ''End If

            ' ''For intIndex = 0 To grdCostCentre.Rows.Count - 1
            ' ''    Dim txtCostCentre As TextBox = CType(grdCostCentre.Rows(intIndex).FindControl("txtCostCentre"), TextBox)
            ' ''    Dim txtAmount As TextBox = CType(grdCostCentre.Rows(intIndex).FindControl("txtAmount"), TextBox)
            ' ''    If txtAmount.Text = "" Then
            ' ''        strErrorMsg &= txtCostCentre.Text & " Amount should not be Emty" & Chr(13)
            ' ''    End If
            ' ''Next

            ' ''If strErrorMsg <> "" Then
            ' ''    lblQtyErrMsg.Text = strErrorMsg
            ' ''    Exit Sub
            ' ''End If

            intIndexJ = 0
            For intIndex = 0 To dtCostCentre.Rows.Count - 1
                If dtCostCentre.Rows(intIndex)("ICURRENT_AMD") <> "D" Then
                    Dim UsrCtrlCostCentre As Usr_Ctrl_SearchListVer2 = CType(grdCostCentre.Rows(intIndexJ).FindControl("UsrCtrlCostCentre"), Usr_Ctrl_SearchListVer2)
                    Dim txtAmount As TextBox = CType(grdCostCentre.Rows(intIndexJ).FindControl("txtAmount"), TextBox)
                    Dim txtCostCentre As TextBox = CType(grdCostCentre.Rows(intIndexJ).FindControl("txtCostCentre"), TextBox)
                    Dim txtCostCentreID As TextBox = CType(grdCostCentre.Rows(intIndexJ).FindControl("txtCostCentreID"), TextBox)
                    dtCostCentre.Rows(intIndex)("CCDetailID") = grdCostCentre.Rows(intIndexJ).Cells(0).Text
                    dtCostCentre.Rows(intIndex)("VoucherID") = grdCostCentre.Rows(intIndexJ).Cells(1).Text
                    dtCostCentre.Rows(intIndex)("VoucherDetailID") = grdCostCentre.Rows(intIndexJ).Cells(2).Text
                    dtCostCentre.Rows(intIndex)("LedgerID") = grdCostCentre.Rows(intIndexJ).Cells(3).Text
                    dtCostCentre.Rows(intIndex)("CostCentreID") = txtCostCentreID.Text
                    dtCostCentre.Rows(intIndex)("CostCentreName") = txtCostCentre.Text
                    dtCostCentre.Rows(intIndex)("Amount") = txtAmount.Text
                    If txtAmount.Text = "" Then
                        txtAmount.Text = "0"
                    End If
                    dblTotalAmt = dblTotalAmt + txtAmount.Text
                    dtCostCentre.Rows(intIndex)("AllowDeletion") = grdCostCentre.Rows(intIndexJ).Cells(8).Text
                    dtCostCentre.Rows(intIndex)("ICURRENT_AMD") = grdCostCentre.Rows(intIndexJ).Cells(9).Text

                    UsrCtrlCostCentre.UsrCtrlText = txtCostCentre.Text
                    UsrCtrlCostCentre.UsrCtrlValue = txtCostCentreID.Text

                    If grdCostCentre.Rows(intIndex).Cells(9).Text <> "I" Then
                        UsrCtrlCostCentre.UsrCtrlEnabled = False
                    End If

                    UsrCtrlCostCentre.UsrCtrl_AcceptChanges()

                    intIndexJ = intIndexJ + 1
                End If
            Next
            'HidCostDbCrAmt.Value = dblTotalAmt
            dtCostCentre.AcceptChanges()
            HttpContext.Current.Session("DT_VoucherCostCentre" + "_" + GUID) = dtCostCentre

            If (strErrorMsg <> "" Or strTempErrorMsg <> "") Then
                lblQtyErrMsg.Text = strErrorMsg
                UpnlCostCentre.Update()
                Exit Sub
            End If

            pnlCostCentre.Style.Add("display", "none")
            lblQtyErrMsg.Text = ""
            UpnlCostCentre.Update()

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
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub

    Public Sub sb_LoadGrid() Implements ITIdeaSubGridEvents.sb_LoadGrid
        Dim HidCostDbCrAmt As HiddenField = CType(Me.ParentObj.FindControl("HidCostDbCrAmt"), HiddenField)
        Dim HidLedgerID As HiddenField = CType(Me.ParentObj.FindControl("HidLedgerID"), HiddenField)
        Dim grdCostCentre As GridView = CType(Me.ParentObj.FindControl("grdCostCentre"), GridView)
        Dim pnlCostCentre As Panel = CType(Me.ParentObj.FindControl("pnlCostCentre"), Panel)
        Dim UpnlCostCentre As UpdatePanel = CType(Me.ParentObj.FindControl("UpnlCostCentre"), UpdatePanel)
        Dim lblQtyErrMsg As Label = CType(Me.ParentObj.FindControl("lblQtyErrMsg"), Label)
        lblQtyErrMsg.Text = ""

        Dim hidGUID As HiddenField = CType(Me.ParentObj.FindControl("hidGUID"), HiddenField) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
        Dim GUID As String = hidGUID.Value

        Dim intI As Integer
        Try
            Dim intIndex As Integer
            Dim dtCostCentre As DataTable = CType(HttpContext.Current.Session("DT_VoucherCostCentre" + "_" + GUID), DataTable)
            Dim dr As DataRow

            If dtCostCentre.Rows.Count > 0 Then

                If CInt(dtCostCentre.Rows(0)("LedgerID")) <> RepNull(HidLedgerID.Value) Then
                    dtCostCentre.Rows.Clear()
                    dtCostCentre.AcceptChanges()
                End If

                If dtCostCentre.Rows.Count = 0 Then

                    'For intIndex = dtCostCentre.Rows.Count To CInt(intCountOffSNo) - 1
                    dr = dtCostCentre.NewRow
                    dr("CCDetailID") = "0"
                    dr("VoucherID") = "0"
                    dr("VoucherDetailID") = "0"
                    dr("LedgerID") = HidLedgerID.Value
                    dr("CostCentreID") = "0"
                    dr("CostCentreName") = ""
                    dr("Amount") = ""
                    dr("AllowDeletion") = "0"
                    dr("ICURRENT_AMD") = "I"
                    dtCostCentre.Rows.Add(dr)
                    'Next
                End If

                dtCostCentre.AcceptChanges()
                HttpContext.Current.Session("DT_VoucherCostCentre" + "_" + GUID) = dtCostCentre

                Dim dtSnoTot As New DataTable
                dtSnoTot = dtCostCentre.Copy()
                For intI = 0 To dtSnoTot.Rows.Count - 1
                    If dtSnoTot.Rows(intI)("ICURRENT_AMD") = "D" Then
                        dtSnoTot.Rows(intI).Delete()
                    End If
                Next
                dtSnoTot.AcceptChanges()
                grdCostCentre.DataSource = dtSnoTot
                grdCostCentre.DataBind()

                For intI = 0 To grdCostCentre.Rows.Count - 1
                    Dim txtAmount As TextBox = CType(grdCostCentre.Rows(intI).FindControl("txtAmount"), TextBox)
                    Dim txtCostCentre As TextBox = CType(grdCostCentre.Rows(intI).FindControl("txtCostCentre"), TextBox)

                    Dim UsrCtrlCostCentre As Usr_Ctrl_SearchListVer2 = CType(grdCostCentre.Rows(intI).FindControl("UsrCtrlCostCentre"), Usr_Ctrl_SearchListVer2)
                    Dim txtCostCentreList As TextBox = CType(UsrCtrlCostCentre.FindControl("txtsearch"), TextBox)
                    Dim txtCostCentreID As TextBox = CType(grdCostCentre.Rows(intI).FindControl("txtCostCentreID"), TextBox)

                    If Not IsDBNull(dtSnoTot.Rows(intI)("Amount")) Then
                        txtAmount.Text = dtSnoTot.Rows(intI)("Amount")
                        txtCostCentre.Text = dtSnoTot.Rows(intI)("CostCentreName")
                        UsrCtrlCostCentre.UsrCtrlText = dtSnoTot.Rows(intI)("CostCentreName")
                        UsrCtrlCostCentre.UsrCtrlValue = dtSnoTot.Rows(intI)("CostCentreID")
                        txtCostCentreID.Text = dtSnoTot.Rows(intI)("CostCentreID")
                        UsrCtrlCostCentre.UsrCtrl_AcceptChanges()
                    End If

                    If grdCostCentre.Rows(intI).Cells(9).Text <> "I" Then
                        UsrCtrlCostCentre.UsrCtrlEnabled = False
                    End If
                    UsrCtrlCostCentre.UsrCtrl_AcceptChanges()
                Next

                If lblQtyErrMsg.Text <> "" Then
                    pnlCostCentre.Style.Add("display", "table-cell")
                    UpnlCostCentre.Update()
                    Exit Sub
                End If

            Else
                'For intIndex = 0 To CInt(intCountOffSNo) - 1
                dr = dtCostCentre.NewRow
                dr("CCDetailID") = "0"
                dr("VoucherID") = "0"
                dr("VoucherDetailID") = "0"
                dr("LedgerID") = HidLedgerID.Value
                dr("CostCentreID") = "0"
                dr("CostCentreName") = ""
                dr("Amount") = ""
                dr("AllowDeletion") = "0"
                dr("ICURRENT_AMD") = "I"


                dtCostCentre.Rows.Add(dr)
                'Next

                dtCostCentre.AcceptChanges()
                HttpContext.Current.Session("DT_VoucherCostCentre" + "_" + GUID) = dtCostCentre
                grdCostCentre.DataSource = dtCostCentre
                grdCostCentre.DataBind()
                For intI = 0 To grdCostCentre.Rows.Count - 1
                    Dim txtAmount As TextBox = CType(grdCostCentre.Rows(intI).FindControl("txtAmount"), TextBox)
                    If Not IsDBNull(dtCostCentre.Rows(intI)("Amount")) Then
                        txtAmount.Text = dtCostCentre.Rows(intI)("Amount")
                    End If
                Next
            End If

            pnlCostCentre.Style.Add("display", "table-cell")
            UpnlCostCentre.Update()

            CtrlEnabled()
        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub

    Public Sub sb_LoadGridCol() Implements ITIdeaSubGridEvents.sb_LoadGridCol
        Try
            Dim hidGUID As HiddenField = CType(Me.ParentObj.FindControl("hidGUID"), HiddenField) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
            Dim GUID As String = hidGUID.Value

            If (HttpContext.Current.Session("DT_VoucherCostCentre" + "_" + GUID) Is Nothing) Then
                Dim dtSNo As New DataTable()
                Dim CCDetailID As New DataColumn("CCDetailID")
                Dim VoucherID As New DataColumn("VoucherID")
                Dim VoucherDetailID As New DataColumn("VoucherDetailID")
                Dim LedgerID As New DataColumn("LedgerID")
                Dim CostCentreID As New DataColumn("CostCentreID")
                Dim CostCentreName As New DataColumn("CostCentreName")
                Dim Amount As New DataColumn("Amount")
                Dim AllowDeletion As New DataColumn("AllowDeletion")
                Dim ICURRENT_AMD As New DataColumn("ICURRENT_AMD")
                dtSNo.Columns.Add(CCDetailID)
                dtSNo.Columns.Add(VoucherID)
                dtSNo.Columns.Add(VoucherDetailID)
                dtSNo.Columns.Add(LedgerID)
                dtSNo.Columns.Add(CostCentreID)
                dtSNo.Columns.Add(CostCentreName)
                dtSNo.Columns.Add(Amount)
                dtSNo.Columns.Add(AllowDeletion)
                dtSNo.Columns.Add(ICURRENT_AMD)
                HttpContext.Current.Session("DT_VoucherCostCentre" + "_" + GUID) = dtSNo
            End If
            If (HttpContext.Current.Session("DT_VoucherCostSummary" + "_" + GUID) Is Nothing) Then
                Dim dtCostSummary As New DataTable()
                Dim CCDetailIDS As New DataColumn("CCDetailID")
                Dim VoucherIDS As New DataColumn("VoucherID")
                Dim VoucherDetailIDS As New DataColumn("VoucherDetailID")
                Dim LedgerIDS As New DataColumn("LedgerID")
                Dim CostCentreIDS As New DataColumn("CostCentreID")
                Dim CostCentreNameS As New DataColumn("CostCentreName")
                Dim AmountS As New DataColumn("Amount")
                Dim AllowDeletionS As New DataColumn("AllowDeletion")
                Dim ICURRENT_AMDS As New DataColumn("ICURRENT_AMD")
                dtCostSummary.Columns.Add(CCDetailIDS)
                dtCostSummary.Columns.Add(VoucherIDS)
                dtCostSummary.Columns.Add(VoucherDetailIDS)
                dtCostSummary.Columns.Add(LedgerIDS)
                dtCostSummary.Columns.Add(CostCentreIDS)
                dtCostSummary.Columns.Add(CostCentreNameS)
                dtCostSummary.Columns.Add(AmountS)
                dtCostSummary.Columns.Add(AllowDeletionS)
                dtCostSummary.Columns.Add(ICURRENT_AMDS)
                HttpContext.Current.Session("DT_VoucherCostSummary" + "_" + GUID) = dtCostSummary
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

    Private Sub CtrlEnabled()
        Dim lblQtyErrMsg As Label = CType(Me.ParentObj.FindControl("lblQtyErrMsg"), Label)
        Try
            Dim hid_RowEdit As HiddenField = CType(Me.ParentObj.FindControl("hid_RowEdit"), HiddenField)
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_LedgerName As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_LedgerName"), Usr_Ctrl_SearchListVer2)

            If hid_RowEdit.Value = "1" Then
                txt_LedgerName.CtrlEnabled(False)
            End If
        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
        
    End Sub
End Class
