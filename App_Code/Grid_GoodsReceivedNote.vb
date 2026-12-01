Imports Microsoft.VisualBasic
Imports System.Data
Imports System.Web.UI.CssClassPropertyAttribute

Public Class Grid_GoodsReceivedNote
    Implements ITIdeaGRIDEvents
    Dim dbac As New DBAccess.DBAccess
    Dim ParentObj As New System.Web.UI.Control
    Dim objGridGen As New GridGen
    Dim usrctrThirdLevel As New UserControl
    Dim usrctrlSecondLevel As New usrctrl_IdeaGridVer21
    Dim lblerrmsg As New Label
    Dim blnRowClear As Boolean = True

    Public Sub AfterColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate

    End Sub
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    End Sub
    Public Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim dbac As New DBAccess.DBAccess
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim btn_Item As Button = CType(headerRow.FindControl("btn_Item"), Button)
            Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
            'Dim hid_spiss As HtmlInputHidden = CType(headerRow.FindControl("hidspiss"), HtmlInputHidden)
            Dim dt As New DataTable
            Dim upnlSNOSummary As UpdatePanel = CType(Me.ParentObj.FindControl("upnlSNOSummary"), UpdatePanel)
            Dim grdSNOSummary As GridView = CType(Me.ParentObj.FindControl("grdSNOSummary"), GridView)

            Dim cboStockPoint As DropDownList = CType(Me.ParentObj.FindControl("cboStockPoint"), DropDownList)
            Dim GRdate As TextBox = CType(Me.ParentObj.Parent.FindControl("txtreqdt"), TextBox)
            Dim dtSno As New DataTable

            If (HttpContext.Current.Request.QueryString("id") <> "0" And HttpContext.Current.Request.QueryString("id") <> Nothing And HttpContext.Current.Session("FGNflag") <> Nothing) Then
                Dim ds As DataSet
                ds = dbac.fn_sp_DataSet("SP_10519_S_FinishedGoodsNotes", dbac.fn_concat("FGNID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Request.QueryString("id"), 0))
                dt = ds.Tables(1)

                If Not ds.Tables(2) Is Nothing Then
                    If ds.Tables(2).Rows.Count > 0 Then
                        dtSno = ds.Tables(2)
                    End If
                End If

                'Stock Checking While Row Deletion
                Dim cboReceivedType As DropDownList = CType(ParentObj.Parent.FindControl("cboReceivedType"), DropDownList)

                If cboReceivedType.SelectedValue <> 2 Then
                    Dim intIndex As Integer
                    If dt.Rows.Count > 0 Then
                        Dim dsAllowDel As DataSet
                        Dim astrData As New ArrayList
                        Dim astrSql As New ArrayList
                        Dim astrNme As New ArrayList
                        Dim strparam As String = ""

                        For intIndex = 0 To dt.Rows.Count - 1
                            strparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                            strparam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboStockPoint.SelectedItem.Value, 1)
                            strparam &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, GRdate.Text, 1)
                            strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                            strparam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                            strparam &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(intIndex)("ItemID"), 1)
                            strparam &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                            strparam &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.GOODSRECEIVEDNOTE, 1)
                            strparam &= dbac.fn_concat("Optional_Voucher", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)

                            astrData.Add(strparam)
                            astrSql.Add("sp_00841_S_Stock")
                            astrNme.Add("Stock" & CInt(intIndex))
                        Next
                        dsAllowDel = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                        For intIndex = 0 To dt.Rows.Count - 1
                            If dt.Rows(intIndex)("Qty") > dsAllowDel.Tables("stock" & CInt(intIndex)).Rows(0)("Stock") Then
                                dt.Rows(intIndex)("AllowDeletion") = "1"
                            End If
                        Next
                        dt.AcceptChanges()
                    End If

                End If

                'SerialNo Delete Button Locked handling
                If Not (dt Is Nothing And dtSno Is Nothing) Then
                    If dt.Rows.Count > 0 And dtSno.Rows.Count > 0 Then
                        For i As Integer = 0 To dt.Rows.Count - 1
                            For j As Integer = 0 To dtSno.Rows.Count - 1
                                If dtSno.Rows(j)("VoucherLineID") = dt.Rows(i)("GRNDetailID") Then
                                    If dtSno.Rows(j)("AllowDeletion") = 1 Then
                                        dt.Rows(i)("AllowDeletion") = 1
                                    End If
                                End If
                            Next
                        Next
                    End If
                End If

                'SerialNo Delete Button Locked handling

                dt.AcceptChanges()

                HttpContext.Current.Session("SessGRN" + "_" + GID) = dt
                usrctrlSecondLevel.GridViewDataBind("SessGRN" + "_" + GID)
                objGridGen.sbSelectMaxUomScale("SessGRN" + "_" + GID, usrctrThirdLevel)
                If Not dtSno Is Nothing Then
                    If dtSno.Rows.Count > 0 Then
                        grdSNOSummary.DataSource = dtSno
                        grdSNOSummary.DataBind()
                        upnlSNOSummary.Update()
                        HttpContext.Current.Session("DT_GRNSnoSummary" + "_" + GID) = dtSno
                    End If
                End If

                sbCalcSummaryGrid()

                Dim bolAllowDelete As Boolean

                For intLoop As Integer = 0 To dt.Rows.Count - 1
                    If dt.Rows(intLoop)("AllowDeletion") = 1 Then
                        bolAllowDelete = False
                        Exit For
                    Else
                        bolAllowDelete = True
                    End If
                Next

                If Not bolAllowDelete Then
                    Dim amdvc As Object, btnDelete As HtmlInputButton
                    amdvc = ParentObj.Parent.FindControl("AMDVC")
                    btnDelete = CType(amdvc.findcontrol("btnDel"), HtmlInputButton)
                    btnDelete.Disabled = True
                End If
                HideCol()
                objGridGen.sb_FocusDDL("txt_JobNo", ParentObj, usrctrlSecondLevel)
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowAdd(ByVal intRowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowAdd
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sbSelectMaxUomScale("SessGRN" + "_" + GID, usrctrThirdLevel)
        HideCol()
        sbCalcSummaryGrid()

        Dim dt As DataTable = CType(HttpContext.Current.Session("SessGRN" + "_" + GID), DataTable)

        If Not dt Is Nothing Then
            If dt.Rows.Count = 1 Then
                dt.Rows(intRowIndex)("RowNo") = 1
            ElseIf dt.Rows.Count > 1 Then
                dt.Rows(intRowIndex)("RowNo") = Val(dt.Rows(intRowIndex - 1)("RowNo")) + 1
            End If
            dt.AcceptChanges()
            HttpContext.Current.Session("SessGRN" + "_" + GID) = dt
            'usrctrlSecondLevel.GridViewDataBind("SessGRN")
        End If

        If Val(fnIIsDBNull(dt.Rows(intRowIndex)("SerialNoType"), 0)) <> 0 Then
            sb_FillSnoSummary(intRowIndex)
        End If
    End Sub

    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sbSelectMaxUomScale("SessGRN" + "_" + GID, usrctrThirdLevel)
        objGridGen.sb_FocusTxt("txt_Barcode", ParentObj, usrctrlSecondLevel)
        HideCol()
        sbCalcSummaryGrid()

        Dim dt As DataTable = CType(HttpContext.Current.Session("SessGRN" + "_" + GID), DataTable)
        Dim DT_GRNSnoSummary As DataTable = CType(HttpContext.Current.Session("DT_GRNSnoSummary" + "_" + GID), DataTable)

        'If Val(fnIIsDBNull(dt.Rows(RowIndex)("SerialNoType"), 0)) <> "0" Then
        '    sb_FillSnoSummary(RowIndex)
        'End If
        'If Not dt Is Nothing Then
        '    If dt.Rows.Count > 0 Then
        '        If dt.Rows(RowIndex)("ICURRENT_AMD") = "D" Then
        '            If Not DT_GRNSnoSummary Is Nothing Then
        '                If DT_GRNSnoSummary.Rows.Count > 0 Then
        '                    For intLoop As Integer = 0 To DT_GRNSnoSummary.Rows.Count - 1
        '                        If dt.Rows(RowIndex)("RowNo") = DT_GRNSnoSummary.Rows(intLoop)("RowNo") Then
        '                            DT_GRNSnoSummary.Rows(intLoop)("ICURRENT_AMD") = "D"
        '                            DT_GRNSnoSummary.AcceptChanges()
        '                        End If
        '                    Next
        '                    HttpContext.Current.Session("DT_GRNSnoSummary") = DT_GRNSnoSummary
        '                End If
        '            End If
        '        End If
        '    End If
        'End If

    End Sub

    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        sbCalcSummaryGrid()
        Dim dt As DataTable = CType(HttpContext.Current.Session("SessGRN"), DataTable)
    End Sub

    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sbSelectMaxUomScale("SessGRN" + "_" + GID, usrctrThirdLevel)
        objGridGen.sb_FocusTxt("txt_Barcode", ParentObj, usrctrlSecondLevel)
        HideCol()
        sbCalcSummaryGrid()
        Dim dt As DataTable = CType(HttpContext.Current.Session("SessGRN" + "_" + GID), DataTable)
        If fnIIsDBNull(dt.Rows(intRow)("SerialNoType"), 0) <> 0 Then
            sb_FillSnoSummary(intRow)
        End If
    End Sub

    Public Sub BeforeColumnEdit(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit

    End Sub

    Public Sub BeforeColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate

    End Sub

    Public Sub BeforeRowAdd(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd
        Try
            Dim usrCtrl As New UserControl
            Dim usrCtrl1 As New UserControl
            Dim GVIdeaGrid As GridView
            Dim headerRow As GridViewRow
            Dim dt As DataTable
            Dim hidJobDetailID As HiddenField
            Dim txtQty As TextBox
            Dim strErrMsg As String = ""
            lblerrmsg.Text = ""

            usrCtrl = CType(ParentObj.FindControl("Thirdlevel"), UserControl)
            usrCtrl1 = CType(usrCtrl.FindControl("Secondlevel"), UserControl)
            GVIdeaGrid = CType(usrCtrl1.FindControl("GV_IdeaGrid"), GridView)
            headerRow = GVIdeaGrid.HeaderRow
            lblerrmsg = CType(usrCtrl1.FindControl("lblerrmsg"), Label)
            hidJobDetailID = CType(headerRow.FindControl("txt_JobDetID"), HiddenField)
            txtQty = CType(headerRow.FindControl("txt_Qty"), TextBox)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim cboReceivedType As DropDownList = CType(ParentObj.Parent.FindControl("cboReceivedType"), DropDownList)
            Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
            Dim txt_Pack As TextBox = CType(headerRow.FindControl("txt_Pack"), TextBox)
            Dim txt_SerialNo As TextBox = CType(headerRow.FindControl("txt_SerialNo"), TextBox)
            Dim txt_Barcode As TextBox = CType(headerRow.FindControl("txt_Barcode"), TextBox)
            Dim hidID As HiddenField = CType(ParentObj.Parent.FindControl("hidID"), HiddenField)
            Dim txt_JobID As HiddenField = CType(headerRow.FindControl("txt_JobID"), HiddenField)
            Dim txt_JobDetID As HiddenField = CType(headerRow.FindControl("txt_JobDetID"), HiddenField)

            dt = CType(HttpContext.Current.Session("SessGRN" + "_" + GID), DataTable)
            dt.AcceptChanges()


            ' ''If cboReceivedType.SelectedValue <> 2 Then
            ' ''   strErrMsg = fnJobItemQty_Validation(hidJobDetailID.Value, txtQty.Text)
            ' ''End If


            If strErrMsg <> "" Then
                lblerrmsg.Text = strErrMsg
                Cancel = False
                blnRowClear = False
            End If

            Dim strsplit() As String
            If txt_Barcode.Text <> "" Then
                strsplit = txt_Barcode.Text.Split("/")
                If strsplit.Length > 1 Then
                    If (strsplit(0).Trim <> txt_JobID.Value Or strsplit(1).Trim <> txt_JobDetID.Value) Then
                        Cancel = False
                        lblerrmsg.Text = "Invalid - Barcode"
                    End If
                Else
                    Cancel = False
                    lblerrmsg.Text = "Invalid - Barcode"
                End If
            Else
                Cancel = False
                lblerrmsg.Text = "Invalid - Barcode"
            End If
            'Umai 31-oct-2014 Avoid duplication
            Dim intIndex As Integer
            If ConfigurationManager.AppSettings("ItemDuplication") <> 1 Then
                For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                    If GVIdeaGrid.Rows(intIndex).Cells(7).Text = hidJobDetailID.Value Then
                        lblerrmsg.Text = "Item Duplication"
                        Cancel = False
                        Exit For
                    End If
                Next
            End If


            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If cboReceivedType.SelectedValue = "1" Then
                    If (txt_SerialNoType.Value = "1" Or txt_SerialNoType.Value = "2") Then
                        If GVIdeaGrid.Rows(intIndex).Cells(1).Text = txt_Barcode.Text And GVIdeaGrid.Rows(intIndex).Cells(22).Text = txt_SerialNo.Text Then
                            lblerrmsg.Text = "Item Duplication"
                            Cancel = False
                            Exit For
                        End If
                    Else
                        If GVIdeaGrid.Rows(intIndex).Cells(1).Text = txt_Barcode.Text Then
                            lblerrmsg.Text = "Item Duplication"
                            Cancel = False
                            Exit For
                        End If
                    End If
                Else
                    If GVIdeaGrid.Rows(intIndex).Cells(1).Text = txt_Barcode.Text Then
                        lblerrmsg.Text = "Item Duplication"
                        Cancel = False
                        Exit For
                    End If
                End If
            Next



            'Dim dr() As DataRow
            'If Not dt Is Nothing Then
            '    'If dt.Rows.Count = 0 Then
            '    '    'If dt.Rows.Count = 1 Then
            '    '    dt.Rows(intRow)("RowNo") = 1
            '    '    'ElseIf dt.Rows.Count > 1 Then
            '    '    '    dt.Rows(intRowIndex)("RowNo") = Val(dt.Rows(intRowIndex - 1)("RowNo")) + 1
            '    '    'End If

            '    'End If
            '    If dt.Rows.Count > 0 Then
            '        'If hidID.Value > 0 Then
            '        '    dt.Rows(intRow)("RowNo") = Val(dt.Rows(intRow)("RowNo")) + 1
            '        'Else
            '        'dt.Rows(intRow - 1)("RowNo") = Val(dt.Rows(intRow - 1)("RowNo")) + 1
            '        'End If
            '        'dt.Rows(intRow - 1)("RowNo") = Val(dt.Rows(intRow - 1)("RowNo")) + 1

            '        If ConfigurationManager.AppSettings("ItemDuplication") <> 1 Then
            '            dr = dt.Select("JobDetID =" & hidJobDetailID.Value)
            '            If dr.Length >= 1 Then
            '                lblerrmsg.Text = "Item Duplication"
            '                Cancel = False
            '                Exit Sub
            '            End If
            '        End If

            '        '''dr = dt.Select("Barcode = '" & txt_Barcode.Text & "' AND SerialNoType = '1' OR SerialNoType = '2' " & " AND SerialNo = '" & txt_SerialNo.Text & "'")
            '        If cboReceivedType.SelectedValue = "1" Then
            '            If (txt_SerialNoType.Value = "1" Or txt_SerialNoType.Value = "2") Then
            '                dr = dt.Select("Barcode = '" & txt_Barcode.Text & "' AND SerialNo = '" & txt_SerialNo.Text & "'")
            '            Else
            '                dr = dt.Select("Barcode = '" & txt_Barcode.Text & "'")
            '            End If
            '        Else
            '            dr = dt.Select("Barcode = '" & txt_Barcode.Text & "'")
            '        End If

            '        If dr.Length >= 1 Then
            '            lblerrmsg.Text = "Item Duplication"
            '            Cancel = False
            '        End If
            '    End If

            'End If

            If cboReceivedType.SelectedValue = 2 Then
                objGridGen.sb_FocusDDL("txt_JobNo", ParentObj, usrctrlSecondLevel)
            Else
                objGridGen.sb_FocusTxt("txt_Barcode", ParentObj, usrctrlSecondLevel)
            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub BeforeRowDelete(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Try
            Dim usrCtrl As New UserControl
            Dim usrCtrl1 As New UserControl
            usrCtrl = CType(ParentObj.FindControl("Thirdlevel"), UserControl)
            usrCtrl1 = CType(usrCtrl.FindControl("Secondlevel"), UserControl)
            lblerrmsg = CType(usrCtrl1.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ""
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim dtSno As DataTable
            Dim drRow As DataRow

            Dim dt As DataTable = CType(HttpContext.Current.Session("SessGRN" + "_" + GID), DataTable)
            Dim DT_GRNSnoSummary As DataTable = CType(HttpContext.Current.Session("DT_GRNSnoSummary" + "_" + GID), DataTable)

            Dim upnlSNOSummary As UpdatePanel = CType(Me.ParentObj.FindControl("upnlSNOSummary"), UpdatePanel)
            Dim grdSNOSummary As GridView = CType(Me.ParentObj.FindControl("grdSNOSummary"), GridView)

            Cancel = True

            If Not dt Is Nothing Then

                If dt.Rows.Count > 0 Then

                    Dim dr() As DataRow = dbac.fn_UpdateDetail_Dt_X(dt)

                    If dr.Length > 0 Then
                        If dr(intRow)("AllowDeletion") = 1 Then
                            Cancel = False
                            lblerrmsg.Text = "Item - Already Refered"
                            Exit Sub

                        Else
                            If Not DT_GRNSnoSummary Is Nothing Then
                                If DT_GRNSnoSummary.Rows.Count > 0 Then
                                    For intLoop As Integer = 0 To DT_GRNSnoSummary.Rows.Count - 1
                                        If dr(intRow)("RowNo") = DT_GRNSnoSummary.Rows(intLoop)("RowNo") Then
                                            DT_GRNSnoSummary.Rows(intLoop)("ICURRENT_AMD") = "D"
                                            DT_GRNSnoSummary.AcceptChanges()
                                        End If
                                    Next
                                    HttpContext.Current.Session("DT_GRNSnoSummary" + "_" + GID) = DT_GRNSnoSummary
                                    grdSNOSummary.DataSource = DT_GRNSnoSummary
                                    grdSNOSummary.DataBind()
                                    upnlSNOSummary.Update()
                                End If
                            End If
                        End If
                    End If
                End If
            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowEdit(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit

        Try
            Dim usrCtrl As New UserControl
            Dim usrCtrl1 As New UserControl
            Dim GVIdeaGrid As GridView
            Dim headerRow As GridViewRow
            Dim hidSerialNoType As HiddenField
            Dim txtQty As TextBox
            Dim txt_SerialNo As TextBox
            Dim strErrMsg As String = ""
            Dim cboReceivedType As DropDownList = CType(ParentObj.Parent.FindControl("cboReceivedType"), DropDownList)
            lblerrmsg.Text = ""
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            usrCtrl = CType(ParentObj.FindControl("Thirdlevel"), UserControl)
            usrCtrl1 = CType(usrCtrl.FindControl("Secondlevel"), UserControl)
            GVIdeaGrid = CType(usrCtrl1.FindControl("GV_IdeaGrid"), GridView)
            headerRow = GVIdeaGrid.HeaderRow
            lblerrmsg = CType(usrCtrl1.FindControl("lblerrmsg"), Label)
            txtQty = CType(headerRow.FindControl("txt_Qty"), TextBox)
            txt_SerialNo = CType(headerRow.FindControl("txt_SerialNo"), TextBox)
            hidSerialNoType = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)

            Dim dt As DataTable = CType(HttpContext.Current.Session("SessGRN" + "_" + GID), DataTable)
            If (dt.Rows(intRow)("SerialNoType").ToString = 1 And cboReceivedType.SelectedValue = "1") Then
                txtQty.Enabled = False
            Else
                txtQty.Enabled = True
            End If

            If (dt.Rows(intRow)("SerialNoType").ToString = 1 Or dt.Rows(intRow)("SerialNoType").ToString = 2) Then
                txt_SerialNo.Enabled = True
            ElseIf dt.Rows(intRow)("SerialNoType").ToString = 3 Then
                txt_SerialNo.Enabled = False
            Else
                txt_SerialNo.Enabled = False
            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub

    Public Sub BeforeRowUpdate(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate
        Dim usrCtrl As New UserControl
        Dim usrCtrl1 As New UserControl
        Dim GVIdeaGrid As GridView
        Dim headerRow As GridViewRow
        Dim dt As DataTable
        Dim hidJobDetailID As HiddenField
        Dim txtQty As TextBox
        Dim strErrMsg As String = ""
        Dim cboReceivedType As DropDownList = CType(ParentObj.Parent.FindControl("cboReceivedType"), DropDownList)

        usrCtrl = CType(ParentObj.FindControl("Thirdlevel"), UserControl)
        usrCtrl1 = CType(usrCtrl.FindControl("Secondlevel"), UserControl)
        GVIdeaGrid = CType(usrCtrl1.FindControl("GV_IdeaGrid"), GridView)
        headerRow = GVIdeaGrid.HeaderRow
        lblerrmsg = CType(usrCtrl1.FindControl("lblerrmsg"), Label)
        hidJobDetailID = CType(headerRow.FindControl("txt_JobDetID"), HiddenField)
        txtQty = CType(headerRow.FindControl("txt_Qty"), TextBox)
        hidJobDetailID = CType(headerRow.FindControl("txt_JobDetID"), HiddenField)
        txtQty = CType(headerRow.FindControl("txt_Qty"), TextBox)

        Dim txt_Barcode As TextBox = CType(headerRow.FindControl("txt_Barcode"), TextBox)
        Dim txt_JobID As HiddenField = CType(headerRow.FindControl("txt_JobID"), HiddenField)
        Dim txt_JobDetID As HiddenField = CType(headerRow.FindControl("txt_JobDetID"), HiddenField)

        Dim strsplit() As String
        If txt_Barcode.Text <> "" Then
            strsplit = txt_Barcode.Text.Split("/")
            If strsplit.Length > 1 Then
                If (strsplit(0).Trim <> txt_JobID.Value Or strsplit(1).Trim <> txt_JobDetID.Value) Then
                    Cancel = False
                    lblerrmsg.Text = "Invalid - Barcode"
                End If
            Else
                Cancel = False
                lblerrmsg.Text = "Invalid - Barcode"
            End If
        Else
            Cancel = False
            lblerrmsg.Text = "Invalid - Barcode"
        End If


        ' ''If cboReceivedType.SelectedValue <> 2 Then
        ' ''    strErrMsg = fnJobItemQty_Validation(hidJobDetailID.Value, txtQty.Text)
        ' ''End If


        If strErrMsg <> "" Then
            lblerrmsg.Text = strErrMsg

            Dim ucJobNo As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_JobNo"), Usr_Ctrl_SearchListVer2)
            Dim ucPartNumber As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_PartNumber"), Usr_Ctrl_SearchListVer2)
            Dim ucTransUOM As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_uom"), Usr_Ctrl_SearchListVer2)
            ucJobNo.UsrCtrlEnabled = False
            ucJobNo.UsrCtrlText = ucJobNo.UsrCtrlText
            ucJobNo.UsrCtrlValue = ucJobNo.UsrCtrlValue
            ucJobNo.UsrCtrl_AcceptChanges()

            ucPartNumber.UsrCtrlEnabled = False
            ucPartNumber.UsrCtrlText = ucPartNumber.UsrCtrlText
            ucPartNumber.UsrCtrlValue = ucPartNumber.UsrCtrlValue
            ucPartNumber.UsrCtrl_AcceptChanges()

            ucTransUOM.UsrCtrlEnabled = False
            ucTransUOM.UsrCtrlText = ucTransUOM.UsrCtrlText
            ucTransUOM.UsrCtrlValue = ucTransUOM.UsrCtrlValue
            ucTransUOM.UsrCtrl_AcceptChanges()

            Cancel = False
        End If

    End Sub

    Public Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear

        If blnRowClear = False Then
            Cancel = False
        Else
            Cancel = True
        End If
        blnRowClear = True

        HideCol()
        objGridGen.sb_FocusTxt("txt_Barcode", ParentObj, usrctrlSecondLevel)
    End Sub

    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Return "SessGRN" + "_" + GID
    End Function

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("SECONDLEVEL"), usrctrl_IdeaGridVer21)
    End Sub

    Public Sub GridFill() Implements ITIdeaGRIDEvents.GridFill
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sbSelectMaxUomScale("SessGRN" + "_" + GID, usrctrThirdLevel)
        objGridGen.sb_FocusTxt("txt_Barcode", ParentObj, usrctrlSecondLevel)
        HideCol()
    End Sub

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol
        Try
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            Dim GV_AddBtn As New Button
            GV_AddBtn = CType(usrctrl1.FindControl("GridView_btnAdd"), Button)

            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim cboReceivedType As DropDownList = CType(ParentObj.Parent.FindControl("cboReceivedType"), DropDownList)

            If cboReceivedType.SelectedValue = 2 Then

                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 7).HeaderStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 7).ItemStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 7).FooterStyle.CssClass = "viscol"

                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).FooterStyle.CssClass = "hiddencol"

                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 9).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 9).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 9).FooterStyle.CssClass = "hiddencol"

                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 29).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 29).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 29).FooterStyle.CssClass = "hiddencol"

            Else

                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 7).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 7).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 7).FooterStyle.CssClass = "hiddencol"

                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).HeaderStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).ItemStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).FooterStyle.CssClass = "viscol"

                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 9).HeaderStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 9).ItemStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 9).FooterStyle.CssClass = "viscol"

                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 29).HeaderStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 29).ItemStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 29).FooterStyle.CssClass = "viscol"

            End If

            'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).HeaderStyle.CssClass = "hiddencol"
            'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).ItemStyle.CssClass = "hiddencol"
            'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).FooterStyle.CssClass = "hiddencol"

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown
        loadDropdown()
    End Sub

    Private Sub sbCalcSummaryGrid()
        Dim dtSummaryGrid As DataTable
        Dim dtGRNGrid As DataTable
        Dim intloop As Integer
        Dim drGRNRow() As DataRow
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            dtSummaryGrid = CType(HttpContext.Current.Session("DT_GRN_SummaryGrid" + "_" + GID), DataTable)
            Dim grdSummaryGrid As GridView = CType(ParentObj.Parent.FindControl("grdSummaryGrid"), GridView)
            Dim pnlSummaryGrid As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlSummaryGrid"), UpdatePanel)

            dtGRNGrid = CType(HttpContext.Current.Session("SessGRN" + "_" + GID), DataTable)
            dtSummaryGrid.Rows.Clear()
            For intloop = 0 To dtGRNGrid.Rows.Count - 1
                drGRNRow = dtSummaryGrid.Select("JobID=" & fnIIsDBNull(dtGRNGrid.Rows(intloop)("JobID"), 0) & " and JobDetID=" & fnIIsDBNull(dtGRNGrid.Rows(intloop)("JobDetID"), 0))
                If drGRNRow.Length > 0 Then
                    drGRNRow(0)("Qty") = Val(fnIIsDBNull(drGRNRow(0)("Qty"), 0)) + Val(fnIIsDBNull(dtGRNGrid.Rows(intloop)("Qty"), 0))
                    drGRNRow(0)("Pack") = Val(fnIIsDBNull(drGRNRow(0)("Pack"), 0)) + Val(fnIIsDBNull(dtGRNGrid.Rows(intloop)("Pack"), 0))
                Else
                    Dim drRow As DataRow
                    drRow = dtSummaryGrid.NewRow
                    drRow("JobID") = dtGRNGrid.Rows(intloop)("JobID")
                    drRow("JobNo") = dtGRNGrid.Rows(intloop)("JobNo")
                    drRow("JobDetID") = dtGRNGrid.Rows(intloop)("JobDetID")
                    drRow("PartNumber") = dtGRNGrid.Rows(intloop)("PartNumber")
                    drRow("ItemId") = dtGRNGrid.Rows(intloop)("ItemId")
                    drRow("Item") = dtGRNGrid.Rows(intloop)("Item")
                    drRow("Qty") = dtGRNGrid.Rows(intloop)("Qty")
                    drRow("Pack") = dtGRNGrid.Rows(intloop)("Pack")
                    drRow("UOM") = dtGRNGrid.Rows(intloop)("UOM")
                    dtSummaryGrid.Rows.Add(drRow)
                    dtSummaryGrid.AcceptChanges()
                End If
            Next

            HttpContext.Current.Session("DT_GRN_SummaryGrid" + "_" + GID) = dtSummaryGrid
            grdSummaryGrid.DataSource = dtSummaryGrid
            grdSummaryGrid.DataBind()
            pnlSummaryGrid.Update()
        Catch ex As Exception

        End Try
    End Sub
    Private Function fnIIsDBNull(ByVal objField As Object, Optional ByVal objReturn As Object = "") As Object
        Try
            If IsDBNull(objField) Then
                Return objReturn
            Else
                Return objField
            End If
        Catch ex As Exception
            Return objReturn
        End Try
    End Function
    Private Function fnJobItemQty_Validation(ByVal jobDetailID As Integer, ByVal qty As String) As String
        Try
            Dim strParam As String
            Dim strReturn As String = ""
            Dim dsJobItemQty As DataSet
            Dim hidqtyoverride As HiddenField

            hidqtyoverride = CType(ParentObj.FindControl("hidqtyoverride"), HiddenField)

            strParam = dbac.fn_concat("JobDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, jobDetailID, 0)
            dsJobItemQty = dbac.fn_sp_DataSetTblNm("SP_10516_S_JobItemQty", strParam, "JobItemQty")

            If Not dsJobItemQty Is Nothing Then
                If dsJobItemQty.Tables("JobItemQty").Rows.Count > 0 Then
                    If hidqtyoverride.Value = 0 Then
                        If CDbl(qty) > dsJobItemQty.Tables("JobItemQty").Rows(0)("Trans_Quantity") Then
                            strReturn = "Qty exceeds Job Qty " & dsJobItemQty.Tables("JobItemQty").Rows(0)("Trans_Quantity")
                        End If
                    End If
                End If
            End If
            Return strReturn
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    Private Sub sb_FillSnoSummary(ByVal intRowIndex As Integer)
        Dim dtSno As New DataTable
        Dim drRow As DataRow
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim DT_GRNSnoSummary As DataTable = CType(HttpContext.Current.Session("DT_GRNSnoSummary" + "_" + GID), DataTable)
        Dim dt As DataTable = CType(HttpContext.Current.Session("SessGRN" + "_" + GID), DataTable)

        Dim upnlSNOSummary As UpdatePanel = CType(Me.ParentObj.FindControl("upnlSNOSummary"), UpdatePanel)
        Dim grdSNOSummary As GridView = CType(Me.ParentObj.FindControl("grdSNOSummary"), GridView)

        Dim hidid As HiddenField = CType(Me.ParentObj.FindControl("hidid"), HiddenField)
        Dim cboAgainst As DropDownList = CType(Me.ParentObj.FindControl("cboAgainst"), DropDownList)
        Dim strSNO As String

        If hidid.Value = "0" Then

            If Not DT_GRNSnoSummary Is Nothing Then
                If DT_GRNSnoSummary.Rows.Count > 0 Then
                    DT_GRNSnoSummary.Rows.Clear()
                End If
            End If

            If Not dt Is Nothing Then
                If dt.Rows.Count > 0 Then
                    For intLoop As Integer = 0 To dt.Rows.Count - 1
                        If Val(fnIIsDBNull(dt.Rows(intLoop)("SerialNoType"), 0)) <> 0 Then
                            drRow = DT_GRNSnoSummary.NewRow
                            drRow("VoucherSerialID") = 0
                            drRow("VoucherDetailID") = fnIIsDBNull(dt.Rows(intLoop)("JobDetID"))
                            drRow("VoucherID") = 0
                            drRow("VoucherLineID") = 0
                            drRow("ItemID") = dt.Rows(intLoop)("ItemID")
                            drRow("SerialNo") = fnIIsDBNull(dt.Rows(intLoop)("SerialNo"))
                            drRow("Quantity") = CDbl(fnIIsDBNull(dt.Rows(intLoop)("Qty"), 0))
                            drRow("HSerialID") = 0
                            drRow("AllowDeletion") = 0
                            drRow("ICURRENT_AMD") = fnIIsDBNull(dt.Rows(intLoop)("ICURRENT_AMD"))
                            drRow("RowNo") = Val(dt.Rows(intLoop)("RowNo"))
                            'Umai 13-Feb-2015
                            drRow("PartNumber") = dt.Rows(intLoop)("PartNumber")
                            DT_GRNSnoSummary.Rows.Add(drRow)
                            DT_GRNSnoSummary.AcceptChanges()
                        End If
                    Next
                End If
            End If
        Else


            If Not dt Is Nothing Then
                If dt.Rows.Count > 0 Then
                    Dim intIndex As Integer
                    Dim intIndexJ As Integer

                    For intIndexJ = 0 To DT_GRNSnoSummary.Rows.Count - 1
                        For intIndex = 0 To dt.Rows.Count - 1
                            If dt.Rows(intIndex)("ICURRENT_AMD") <> "I" And dt.Rows(intIndex)("ICURRENT_AMD") <> "N" Then
                                If DT_GRNSnoSummary.Rows(intIndexJ)("VoucherDetailID") > 0 Then
                                    If DT_GRNSnoSummary.Rows(intIndexJ)("VoucherDetailID") = dt.Rows(intIndex)("JobDetID") And DT_GRNSnoSummary.Rows(intIndexJ)("VoucherLineID") = dt.Rows(intIndex)("GRNDetailID") Then
                                        DT_GRNSnoSummary.Rows(intIndexJ)("SerialNo") = dt.Rows(intIndex)("SerialNo")
                                        DT_GRNSnoSummary.Rows(intIndexJ)("Quantity") = dt.Rows(intIndex)("Qty")
                                        DT_GRNSnoSummary.Rows(intIndexJ)("ICURRENT_AMD") = dt.Rows(intIndex)("ICURRENT_AMD")
                                        DT_GRNSnoSummary.Rows(intIndexJ)("RowNo") = Val(dt.Rows(intIndex)("RowNo"))
                                    End If
                                Else
                                    If DT_GRNSnoSummary.Rows(intIndexJ)("VoucherDetailID") = dt.Rows(intIndex)("JobDetID") And DT_GRNSnoSummary.Rows(intIndexJ)("SerialNo") = dt.Rows(intIndex)("SerialNo") Then
                                        DT_GRNSnoSummary.Rows(intIndexJ)("SerialNo") = dt.Rows(intIndex)("SerialNo")
                                        DT_GRNSnoSummary.Rows(intIndexJ)("Quantity") = dt.Rows(intIndex)("Qty")
                                        DT_GRNSnoSummary.Rows(intIndexJ)("ICURRENT_AMD") = dt.Rows(intIndex)("ICURRENT_AMD")
                                        DT_GRNSnoSummary.Rows(intIndexJ)("RowNo") = Val(dt.Rows(intIndex)("RowNo"))
                                    End If
                                End If
                            End If
                        Next
                    Next

                    For intIndex = 0 To dt.Rows.Count - 1
                        If dt.Rows(intIndex)("ICURRENT_AMD") = "I" And intRowIndex = intIndex Then
                            drRow = DT_GRNSnoSummary.NewRow
                            drRow("VoucherSerialID") = 0
                            drRow("VoucherDetailID") = 0
                            drRow("VoucherID") = 0
                            drRow("VoucherLineID") = 0
                            drRow("ItemID") = dt.Rows(intRowIndex)("ItemID")
                            drRow("SerialNo") = fnIIsDBNull(dt.Rows(intRowIndex)("SerialNo"))
                            drRow("Quantity") = CDbl(fnIIsDBNull(dt.Rows(intRowIndex)("Qty"), 0))
                            drRow("HSerialID") = 0
                            drRow("AllowDeletion") = 0
                            drRow("ICURRENT_AMD") = "I"
                            drRow("RowNo") = Val(dt.Rows(intIndex)("RowNo"))
                            'umai 13-feb-2015
                            drRow("PartNumber") = dt.Rows(intRowIndex)("PartNumber")
                            DT_GRNSnoSummary.Rows.Add(drRow)
                            DT_GRNSnoSummary.AcceptChanges()
                        End If
                    Next
                End If
            End If
        End If

        HttpContext.Current.Session("DT_GRNSnoSummary" + "_" + GID) = DT_GRNSnoSummary
        grdSNOSummary.DataSource = HttpContext.Current.Session("DT_GRNSnoSummary" + "_" + GID)
        grdSNOSummary.DataBind()
        upnlSNOSummary.Update()
    End Sub
    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub
End Class
