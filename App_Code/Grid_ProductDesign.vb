Imports Microsoft.VisualBasic
Imports System.Data

Public Class Grid_ProductDesign
    Implements ITIdeaGRIDEvents
    Dim dbac As New DBAccess.DBAccess
    Dim lblerrmsg1 As Label
    Dim ds As New DataSet
    Dim dt As New DataTable
    Dim strparam As String
    Dim ParentObj As Object
    Dim objSL As Object
    Dim usrctrThirdLevel As New UserControl
    Dim usrctrlSecondLevel As New usrctrl_IdeaGridVer21
    Dim lblerrmsg As Label
    Dim objGridGen As New GridGen
    Dim intRow As Int16

    Public Sub sb_LoadItems(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label, ByVal txtChangeIndex As TextBox)
        Try

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    End Sub
    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        Try
            ParentObj = varParentObj
            usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub GetParentObjCal(ByRef varParentObj As System.Web.UI.Control)
        Try
            ParentObj = varParentObj
            usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Sub AfterRowUpdate(ByVal intRow As Int16) Implements ITIdeaGRIDEvents.AfterRowUpdate
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            objGridGen.sb_FocusDDL("txt_ItemStage", ParentObj, usrctrlSecondLevel)
            objGridGen.sbSelectMaxUomScale("SessAMF" + "_" + GID, usrctrThirdLevel)

            sbCalculateTargetQty()

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub AfterRowAdd(ByVal intRowIndex As Int16) Implements ITIdeaGRIDEvents.AfterRowAdd
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            objGridGen.sb_FocusDDL("txt_ItemStage", ParentObj, usrctrlSecondLevel)
            objGridGen.sbSelectMaxUomScale("SessAMF" + "_" + GID, usrctrThirdLevel)

            sbCalculateTargetQty()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Private Sub sbCalculateTargetQty()
        Dim cSL As New SearchList
        Dim cboUOM As DropDownList = CType(ParentObj.FindControl("cboUOM"), DropDownList)
        Dim txtSPGravity As TextBox = CType(ParentObj.FindControl("txtSPGravity"), TextBox)
        Dim pnlSPGravity As UpdatePanel = CType(ParentObj.FindControl("pnlSPGravity"), UpdatePanel)

        Dim txtTargetQty As TextBox = CType(ParentObj.FindControl("txtTargetQty"), TextBox)
        Dim pnlTargetQty As UpdatePanel = CType(ParentObj.FindControl("pnlTargetQty"), UpdatePanel)

        Dim hidBaseItemUOMID As HiddenField = CType(ParentObj.FindControl("hidBaseItemUOMID"), HiddenField)
        Dim hidBaseItemSPGravity As HiddenField = CType(ParentObj.FindControl("hidBaseItemSPGravity"), HiddenField)

        'Dim hidBaseTransQty As TextBox = CType(ParentObj.FindControl("hidBaseTransQty"), TextBox)
        Dim hidBaseTransQty As HiddenField = CType(ParentObj.FindControl("hidBaseTransQty"), HiddenField)

        Dim pnlPartNumber As UpdatePanel = CType(ParentObj.FindControl("pnlPartNumber"), UpdatePanel)
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim dt As DataTable
        Dim dblQty, dblTransQty, dblSPGravity As Double
        Dim intLoop As Integer
        Dim intUOMID As Integer = cboUOM.SelectedValue
        Dim intBaseUOMID As Integer = hidBaseItemUOMID.Value
        Dim strConvUOMResult As String = ""
        Dim strSplit() As String
        Dim drRow() As DataRow

        dt = CType(HttpContext.Current.Session("SessAMF" + "_" + GID), DataTable)
        drRow = dbac.fn_UpdateDetail_Dt_X(dt)

        If hidBaseItemUOMID.Value <> "1" And hidBaseItemUOMID.Value <> "2" Then
            Exit Sub
        End If

        For intLoop = 0 To drRow.Length - 1
            dblQty += drRow(intLoop)("Qty")

            If intUOMID = Enum_UOMs.uKgs Then
                strConvUOMResult = cSL.GetConvUOMResult(1, drRow(intLoop)("Qty"), 0, drRow(intLoop)("SPGravity"))
            ElseIf intUOMID = Enum_UOMs.uLtrs Then
                strConvUOMResult = cSL.GetConvUOMResult(2, drRow(intLoop)("Qty"), 0, drRow(intLoop)("SPGravity"))
            End If

            strSplit = Split(strConvUOMResult, "^")
            If strSplit.Length > 0 Then
                dblTransQty += Val(strSplit(0))
            End If
        Next

        If dblTransQty <> 0 And dblQty <> 0 Then
            If intUOMID = Enum_UOMs.uKgs Then
                dblSPGravity = dblQty / dblTransQty
            ElseIf intUOMID = Enum_UOMs.uLtrs Then
                dblSPGravity = dblTransQty / dblQty
            End If
        End If

        txtSPGravity.Text = IIf(dblSPGravity = 0, "", Format(dblSPGravity, "0.000"))
        pnlSPGravity.Update()

        txtTargetQty.Text = IIf(dblQty = 0, "", dblQty)

        strConvUOMResult = ""

        If txtTargetQty.Text <> "" Then
            If intUOMID = intBaseUOMID Then
                hidBaseTransQty.Value = dblQty
            Else
                If intUOMID = Enum_UOMs.uKgs Then
                    strConvUOMResult = cSL.GetConvUOMResult(1, txtTargetQty.Text, 0, dblSPGravity)
                ElseIf intUOMID = Enum_UOMs.uLtrs Then
                    strConvUOMResult = cSL.GetConvUOMResult(2, txtTargetQty.Text, 0, dblSPGravity)
                End If

                strSplit = Split(strConvUOMResult, "^")
                If strSplit.Length > 0 Then
                    hidBaseTransQty.Value = Val(strSplit(0))
                End If

            End If
        Else
            hidBaseTransQty.Value = ""
        End If

        pnlTargetQty.Update()
    End Sub

    Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            objGridGen.sb_FocusDDL("txt_ItemStage", ParentObj, usrctrlSecondLevel)
            objGridGen.sbSelectMaxUomScale("SessAMF" + "_" + GID, usrctrThirdLevel)

            sbCalculateTargetQty()

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub AfterColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate
        Try

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub AfterRowEdit(ByVal intRow As Int16) Implements ITIdeaGRIDEvents.AfterRowEdit
        Try

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub BeforeRowUpdate(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate

        Try
            Cancel = True
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub
    Sub BeforeRowDelete(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Try
            Cancel = True
            Dim dt As DataTable
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            dt = CType(HttpContext.Current.Session("SessAMF" + "_" + GID), DataTable)
            If dt.Rows(intRow)("AllowDeletion") = 1 Then
                Cancel = False
            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub BeforeColumnEdit(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit
        Try

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub BeforeColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate
        Try

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear
        Try

            'objGridGen.sb_FocusDDL("txt_ItemStage", ParentObj, usrctrlSecondLevel)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim dt As New DataTable
            Dim dbac As New DBAccess.DBAccess
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim btn_Item As Button = CType(headerRow.FindControl("btn_Item"), Button)
            Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
            Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim txt_TransUOM As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_TransUOM"), Usr_Ctrl_SearchListVer2)
            txt_TransUOM.UsrCtrlEnabled = False
            txt_TransUOM.UsrCtrl_AcceptChanges()

            Dim i As Integer
            Dim bolAllowDelete As Boolean = True
            Dim bolAllowUpdate As Boolean = True
            'Dim hid_RateOverRide As HiddenField = CType(ParentObj.parent.findControl("hidreateoverride"), HiddenField)
            Dim hid_RateOverRide As HiddenField = CType(ParentObj.Parent.FindControl("hidreateoverride"), HiddenField)

            ' ''If Not HttpContext.Current.Session("SeessTempProdDe") Is Nothing Then
            ' ''    Dim dtTemp As New DataTable
            ' ''    dtTemp = CType(HttpContext.Current.Session("SeessTempProdDe"), DataTable)
            ' ''    HttpContext.Current.Session("SessAMF") = dtTemp
            ' ''End If

            Dim usrAMDVC As UserControl
            If (HttpContext.Current.Session("ProductDesignflag") <> Nothing And HttpContext.Current.Request.QueryString("id") <> "0" And HttpContext.Current.Request.QueryString("id") <> Nothing) Then
                Dim ds As DataSet

                ds = dbac.fn_sp_DataSet("SP_02212_S_ProductDesign", dbac.fn_concat("DesignID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Request.QueryString("id"), 0))
                dt = ds.Tables(1)
                HttpContext.Current.Session("SessAMF" + "_" + GID) = dt
                usrctrlSecondLevel.GridViewDataBind("SessAMF" + "_" + GID)
                objGridGen.sb_FocusDDL("txt_ItemStage", ParentObj, usrctrlSecondLevel)
                objGridGen.sbSelectMaxUomScale("SessAMF", usrctrThirdLevel)

                If CType(ds.Tables(0).Rows(0)("Approved"), Boolean) = True Then
                    '    GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).HeaderStyle.CssClass = "hiddencol"
                    '    GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).ItemStyle.CssClass = "hiddencol"
                    '    GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).FooterStyle.CssClass = "hiddencol"
                    '    GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).HeaderStyle.CssClass = "hiddencol"
                    '    GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).ItemStyle.CssClass = "hiddencol"
                    '    GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).FooterStyle.CssClass = "hiddencol"

                    '    Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
                    '    Dim btnGridUpdate As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnUpdate"), Button)
                    '    Dim btnGridClear As Button = CType(usrctrlSecondLevel.FindControl("btnClear"), Button)

                    '    btnGridAdd.Style.Add("display", "none")
                    '    btnGridUpdate.Style.Add("display", "none")
                    '    btnGridClear.Style.Add("display", "none")

                    ShowGridCols(False)
                End If

                For i = 0 To dt.Rows.Count - 1
                    If dt.Rows(i)("AllowDeletion") = 1 Then
                        bolAllowDelete = False
                        Exit For
                    Else
                        bolAllowDelete = True
                    End If
                Next

                usrAMDVC = ParentObj.FindControl("AMDVC")
                If Not bolAllowDelete Then
                    Dim btnDelete As HtmlInputButton
                    btnDelete = CType(usrAMDVC.FindControl("btnDel"), HtmlInputButton)
                    btnDelete.Disabled = True
                End If


                If Not bolAllowUpdate Then
                    Dim btnUpdate As HtmlInputButton
                    btnUpdate = CType(usrAMDVC.FindControl("btnMod"), HtmlInputButton)
                    btnUpdate.Disabled = True
                End If

                If Not bolAllowDelete Then
                    Dim btnDelete As HtmlInputButton
                    btnDelete = CType(usrAMDVC.FindControl("btnDel"), HtmlInputButton)
                    btnDelete.Disabled = True
                End If
                ' Update button lock, when the Quantity fully updated in Stock in SP
            End If


        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub

    Sub BeforeRowAdd(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd
        Try
            Cancel = True
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim txtitemid As HiddenField = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
            Dim txtItemStageId As HiddenField = CType(headerRow.FindControl("txt_ItemStageId"), HiddenField)

            Dim dt As DataTable = CType(HttpContext.Current.Session("SessAMF" + "_" + GID), DataTable)

            Dim dtStageDet As DataTable
            Dim drSatge() As DataRow
            dtStageDet = CType(HttpContext.Current.Session("SessProdDesStage"), DataTable)
            drSatge = dtStageDet.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")

            Dim dritem() As DataRow

            'Umai 30-oct-2014 Avoid duplication
            Dim intIndex As Integer
            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If GVIdeaGrid.Rows(intIndex).Cells(2).Text = txtItemStageId.Value And GVIdeaGrid.Rows(intIndex).Cells(5).Text = txtitemid.Value Then
                    Cancel = False
                    lblerrmsg.Text = "Item - Duplication"
                    Exit For
                End If
            Next

            'If dt.Rows.Count > 0 Then
            '    'Ramakrishnan 30-Jan-2012
            '    dritem = dt.Select("ItemStage_Id= " & txtItemStageId.Value & " AND ItemId = " & txtitemid.Value)
            '    If (dritem.Length >= 1) Then
            '        Cancel = False
            '        lblerrmsg.Text = "Item - Duplication"
            '    End If
            'End If
         

            'Dim j As Integer
            'If drSatge.Length > 0 Then
            '    drSatge = dtStageDet.Select("Stage_Id= " & txtItemStageId.Value)
            '    If drSatge.Length = 0 Then
            '        Cancel = False
            '        lblerrmsg.Text = "stages mismatched"
            '    End If
            '    'Else
            '    '    Cancel = False
            '    '    lblerrmsg.Text = "Can't Add - Add Stage details first"
            'End If

        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub
    Sub BeforeRowEdit(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Try
            Cancel = True
            'Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            'Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            'Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            'Dim hidRightsRate As HiddenField
            'Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
            ''Dim amdvc As Object
            ''amdvc = ParentObj.Parent.FindControl("AMDVC")
            ''hidRightsRate = amdvc.FindControl("hid_Rate")
            ''txt_Rate = CType(headerRow.FindControl("txt_Rate"), TextBox)

            ''If (hidRightsRate.Value.ToLower = "y") Then
            ''    objGridGen.sb_FocusTxt("txt_Rate", ParentObj, usrctrlSecondLevel)
            ''Else
            ''    txt_Rate.Attributes.Remove("disabled")
            ''    txt_Rate.Attributes.Add("disabled", True)
            ''    txt_Rate.CssClass = "txtbox_bold"
            ''    objGridGen.sb_FocusTxt("txt_Qty", ParentObj, usrctrlSecondLevel)
            ''End If
            'Dim hid_RateOverRide As HiddenField = CType(ParentObj.Parent.FindControl("hidreateoverride"), HiddenField)
            'If hid_RateOverRide.Value = 1 Then
            '    'txt_Rate.CssClass = "txtbox"
            '    objGridGen.sb_FocusTxt("txt_Rate", ParentObj, usrctrlSecondLevel)
            'Else
            '    txt_Rate.Attributes.Remove("disabled")
            '    txt_Rate.Attributes.Add("disabled", True)
            '    txt_Rate.CssClass = "txtbox_bold"
            '    objGridGen.sb_FocusTxt("txt_Qty", ParentObj, usrctrlSecondLevel)
            'End If


            'objGridGen.sb_FocusTxt("txt_Rate", ParentObj, usrctrlSecondLevel)

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Return "SessAMF" + "_" + GID
    End Function
    Sub sb_GridFill() Implements ITIdeaGRIDEvents.GridFill
        Try

            'objGridGen.sbSelectMaxUomScale("SessAMF", usrctrThirdLevel)

            ''  If HttpContext.Current.Request.QueryString("id") <> "0" And HttpContext.Current.Request.QueryString("id") <> "" And HttpContext.Current.Request.QueryString("StockOutSPflag") <> Nothing Then
            'objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
            ''   End If

            'Dim usrctrl As New UserControl
            'usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            'Dim usrctrl1 As New UserControl
            'usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            'Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            'Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            'Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            'Dim inti As Integer
            'If GVIdeaGrid.Rows.Count >= 1 Then
            '    For inti = 0 To GVIdeaGrid.Rows.Count - 1
            '        If GVIdeaGrid.Rows(inti).Cells(GVIdeaGrid.Columns.Count - 9).Text <> "&nbsp;" Then
            '            If GVIdeaGrid.Rows(inti).Cells(GVIdeaGrid.Columns.Count - 9).Text <= 0 Then
            '                GVIdeaGrid.Rows(inti).Cells(GVIdeaGrid.Columns.Count - 9).CssClass = "usrchange_ratezerored"
            '            End If
            '        End If
            '    Next
            'End If

            ShowGridCols(True)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown
        loadDropdown()
    End Sub

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol

    End Sub

    Private Sub ShowGridCols(ByVal bolCols As Boolean)
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        'Dim hidid As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidid"), HtmlInputHidden)

        Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
        Dim btnGridClear As Button = CType(usrctrlSecondLevel.FindControl("btnClear"), Button)
        Dim usrSL As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_PartNumber"), Usr_Ctrl_SearchListVer2)
        Dim btn_Item As Button = CType(headerRow.FindControl("btn_Item"), Button)
        Dim usrStage As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_ItemStage"), Usr_Ctrl_SearchListVer2)


        If bolCols Then
            btnGridAdd.CssClass = "viscol"
            btnGridClear.CssClass = "viscol"
            usrSL.UsrCtrlEnabled = False
            usrStage.UsrCtrlEnabled = False
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).HeaderStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).ItemStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).FooterStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).HeaderStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).ItemStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).FooterStyle.CssClass = "viscol"
        Else
            btnGridAdd.CssClass = "hiddencol"
            btnGridClear.CssClass = "hiddencol"
            usrSL.UsrCtrlEnabled = False
            usrStage.UsrCtrlEnabled = False
            'btn_Item.CssClass = "hiddencol"
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).HeaderStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).ItemStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).FooterStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).HeaderStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).ItemStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).FooterStyle.CssClass = "hiddencol"
        End If
    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub
End Class
