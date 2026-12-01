Imports Microsoft.VisualBasic
Imports System.Data
Public Class Grid_StockIn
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
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    End Sub
    Public Sub sb_LoadItems(ByVal GVIdeaGrid As GridView, ByRef lblerrmsg As Label, ByVal txtChangeIndex As TextBox)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

        Try
            'Dim txt_Partnumber As TextBox
            'Dim txt_Item As TextBox
            'Dim txt_Itemid As HiddenField
            'Dim txt_StockInSPID As HiddenField
            'Dim txt_Qty As TextBox
            'Dim txt_uom As TextBox
            'Dim txt_uomid As HiddenField
            'Dim txt_UOMScale As HiddenField
            'Dim txt_DelFlg As HiddenField
            'Dim txt_StockOUTSPID As HiddenField


            'Dim AMDVC As UserControl
            'AMDVC = ParentObj.Parent.FindControl("AMDVC")


            'txt_Partnumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
            'txt_Item = CType(headerRow.FindControl("txt_Item"), TextBox)
            'txt_Itemid = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
            'txt_StockInSPID = CType(headerRow.FindControl("txt_StockInSPID"), HiddenField)
            'txt_Qty = CType(headerRow.FindControl("txt_Qty"), TextBox)
            'txt_uom = CType(headerRow.FindControl("txt_uom"), TextBox)
            'txt_uomid = CType(headerRow.FindControl("txt_uomid"), HiddenField)
            'txt_UOMScale = CType(headerRow.FindControl("txt_UOMScale"), HiddenField)
            'txt_DelFlg = CType(headerRow.FindControl("txt_DelFlg"), HiddenField)
            'txt_StockOUTSPID = CType(headerRow.FindControl("txt_StockOUTSPID"), HiddenField)

            'strparam = dbac.fn_concat("itemcode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txt_Partnumber.Text, 0)
            'ds = dbac.fn_sp_DataSetTblNm("sp_00830_S_ItemsDet", strparam, "stockitemdet")

            'If Not ds Is Nothing Then
            '    If (ds.Tables("stockitemdet").Rows.Count > 0) Then
            '        txt_Item.Text = ds.Tables("stockitemdet").Rows(0)("itemname")
            '        txt_Itemid.Value = ds.Tables("stockitemdet").Rows(0)("itemid")
            '        txt_Qty.Text = "0"
            '        txt_uom.Text = ds.Tables("stockitemdet").Rows(0)("UOMName")
            '        txt_uomid.Value = ds.Tables("stockitemdet").Rows(0)("UOMId")
            '        txt_UOMScale.Value = ds.Tables("stockitemdet").Rows(0)("uomscale")
            '    End If
            'End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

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
            objGridGen.sb_FocusTxt("txt_PartNumber", ParentObj, usrctrlSecondLevel)
            objGridGen.sbSelectMaxUomScale("SessSPST" + "_" + GID, usrctrThirdLevel)
            Dim gvbtnAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
            gvbtnAdd.Visible = False
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub AfterRowAdd(ByVal intRowIndex As Int16) Implements ITIdeaGRIDEvents.AfterRowAdd
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
            btnGridAdd.Style.Add("display", "none")
            objGridGen.sb_FocusTxt("txt_PartNumber", ParentObj, usrctrlSecondLevel)
            objGridGen.sbSelectMaxUomScale("SessSPST" + "_" + GID, usrctrThirdLevel)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            objGridGen.sb_FocusTxt("txt_PartNumber", ParentObj, usrctrlSecondLevel)
            objGridGen.sbSelectMaxUomScale("SessSPST" + "_" + GID, usrctrThirdLevel)
            Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
            btnGridAdd.Style.Add("display", "none")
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
            dt = CType(HttpContext.Current.Session("SessSPST" + "_" + GID), DataTable)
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
            Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
            btnGridAdd.Style.Add("display", "none")
            objGridGen.sb_FocusTxt("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Dim dtAdhocSNo As New DataTable
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Dim dt As DataTable
        Dim sidate As TextBox = CType(ParentObj.Parent.FindControl("txtreqdt"), TextBox)
        Dim cboStockPoint As DropDownList = CType(ParentObj.Parent.FindControl("cboStockPoint"), DropDownList)
        Dim intIndex As Integer
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrNme As New ArrayList
        ' Dim dtAdhocSNo As New DataTable
        Dim StrSQL As String = "" '
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
            btnGridAdd.Style.Add("display", "none")
            Dim hid_sisp As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidsisp"), HtmlInputHidden)
            Dim hid_sosp As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidsosp"), HtmlInputHidden)
            Dim dbac As New DBAccess.DBAccess
            dt = CType(HttpContext.Current.Session("SessSPST" + "_" + GID), DataTable)
            If hid_sosp.Value <> 0 Then
                If Not HttpContext.Current.Request.QueryString("inid") Is Nothing Then
                    StrSQL = "SP_S_StockOutDetails"
                ElseIf Not HttpContext.Current.Request.QueryString("id") Is Nothing Then
                    StrSQL = "SP_00821_StockOutDetails"
                End If

                ' If (hid_sisp.Value <> "0" And hid_sisp.Value <> Nothing) Then
                'If (HttpContext.Current.Session("Supplierflag") <> Nothing) Then
                strparam = dbac.fn_concat("StockOutSPID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_sosp.Value, 0)
                ds = dbac.fn_sp_DataSet(StrSQL, strparam)
                HttpContext.Current.Session("SessSPST" + "_" + GID) = ds.Tables(1)
                usrctrlSecondLevel.GridViewDataBind("SessSPST" + "_" + GID)
                ' GVIdeaGrid.DataSource = HttpContext.Current.Session("SessSPST")
                ' GVIdeaGrid.DataBind()
                If Not ds.Tables(2) Is Nothing Then
                    If ds.Tables(2).Rows.Count > 0 Then
                        dtAdhocSNo = ds.Tables(2)
                    End If
                End If
            ElseIf hid_sisp.Value <> 0 Then
                btnGridAdd.Attributes.Add("onclick", "return fnGridValidate();")
                If Not HttpContext.Current.Request.QueryString("inid") Is Nothing Then
                    StrSQL = "SP_StockInDetails"
                ElseIf Not HttpContext.Current.Request.QueryString("id") Is Nothing Then
                    StrSQL = "SP_00824_StockInDetails"
                End If
                ' If (hid_sisp.Value <> "0" And hid_sisp.Value <> Nothing) Then
                'If (HttpContext.Current.Session("Supplierflag") <> Nothing) Then
                strparam = dbac.fn_concat("StockInSPID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_sisp.Value, 0)
                ds = dbac.fn_sp_DataSet(StrSQL, strparam)
                HttpContext.Current.Session("SessSPST" + "_" + GID) = ds.Tables(1)
                usrctrlSecondLevel.GridViewDataBind("SessSPST" + "_" + GID)
                If Not ds.Tables(2) Is Nothing Then
                    If ds.Tables(2).Rows.Count > 0 Then
                        dtAdhocSNo = ds.Tables(2)
                    End If
                End If
                'GVIdeaGrid.DataSource = HttpContext.Current.Session("SessSPST")
                ' GVIdeaGrid.DataBind()
            End If
            'End If


            If (GVIdeaGrid.Rows.Count >= 1) Then
                usrctrlSecondLevel.GridHeader()
            End If
            If hid_sisp.Value <> "0" Then
                objGridGen.sb_FocusTxt("txt_PartNumber", ParentObj, usrctrlSecondLevel)
            End If
            objGridGen.sbSelectMaxUomScale("SessSPST" + "_" + GID, usrctrThirdLevel)
            Dim txt_Qty As TextBox
            txt_Qty = CType(headerRow.FindControl("txt_Qty"), TextBox)
            Dim hidRightsQty As HiddenField = CType(ParentObj.Parent.FindControl("hidqtyoverridable"), HiddenField)

            If (hidRightsQty.Value.ToLower = "y") Then
                txt_Qty.Attributes.Remove("disabled")
            Else
                txt_Qty.Attributes.Add("disabled", True)
            End If


            If Not dtAdhocSNo Is Nothing Then
                If dtAdhocSNo.Rows.Count > 0 Then
                    HttpContext.Current.Session("DT_StockInSPSNoSummary" + "_" + GID) = dtAdhocSNo
                    sb_SerialAfterGridLoad()
                End If
            End If
            'Stock Checking While Row Deletion
            ' Dim intIndex As Integer

            dt = CType(HttpContext.Current.Session("SessSPST" + "_" + GID), DataTable)
            If hid_sisp.Value <> "0" Then
                If dt.Rows.Count > 0 Then
                    Dim dsAllowDel As DataSet
                    'Dim astrData As New ArrayList
                    'Dim astrSql As New ArrayList
                    'Dim astrNme As New ArrayList

                    For intIndex = 0 To dt.Rows.Count - 1
                        strparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                        strparam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboStockPoint.SelectedItem.Value, 1)
                        strparam &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDt(HttpContext.Current.Session("timeoffset")), 1)
                        strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                        strparam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                        strparam &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(intIndex)("itemID"), 0)
                        'strparam &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_sisp.Value, 1)
                        'strparam &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.STOCKINSP, 0)

                        astrData.Add(strparam)
                        astrSql.Add("sp_00841_S_Stock")
                        astrNme.Add("Stock" & CInt(intIndex))
                    Next
                    dsAllowDel = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                    For intIndex = 0 To dt.Rows.Count - 1
                        If dsAllowDel.Tables("stock" & CInt(intIndex)).Rows.Count > 0 Then
                            If dt.Rows(intIndex)("qty") > dsAllowDel.Tables("stock" & CInt(intIndex)).Rows(0)("Stock") Then
                                dt.Rows(intIndex)("AllowDeletion") = "1"
                            End If
                        Else
                            dt.Rows(intIndex)("AllowDeletion") = "1"
                        End If


                    Next
                    dt.AcceptChanges()


                    '  End If

                    'Stock Checking While Row Deletion
                    '    ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                    Dim i As Integer, bolAllowDelete As Boolean


                    For i = 0 To dt.Rows.Count - 1
                        If dt.Rows(i)("AllowDeletion") = 1 Then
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
                End If
            End If


        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub



    Sub BeforeRowAdd(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd
        Try
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)

            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim txtitemid As HiddenField = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
            Dim dt As DataTable = CType(HttpContext.Current.Session("SessSPST" + "_" + GID), DataTable)
            Dim dritem() As DataRow
            'Umai 29-oct-2014 Avoid duplication
            Dim intIndex As Integer
            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If GVIdeaGrid.Rows(intIndex).Cells(3).Text = txtitemid.Value Then
                    Cancel = False
                    lblerrmsg.Text = "Item - Duplication"
                    Exit For
                End If
            Next


            'If dt.Rows.Count > 0 Then
            '    dritem = dt.Select("ItemId=" & txtitemid.Value)
            '    If (dritem.Length >= 1) Then
            '        Cancel = False
            '        lblerrmsg.Text = "Item - Duplication"
            '    End If
            'End If

        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub
    Sub BeforeRowEdit(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_Qty As TextBox
            txt_Qty = CType(headerRow.FindControl("txt_Qty"), TextBox)
            objGridGen.sb_FocusTxt("txt_Qty", ParentObj, usrctrlSecondLevel)
            Dim hidRightsQty As HiddenField = CType(ParentObj.Parent.FindControl("hidqtyoverridable"), HiddenField)

            If (hidRightsQty.Value.ToLower = "y") Then
                txt_Qty.Attributes.Remove("disabled")
            Else
                txt_Qty.Attributes.Add("disabled", True)
            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Return "SessSPST" + "_" + GID
    End Function
    Sub sb_GridFill() Implements ITIdeaGRIDEvents.GridFill
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
            btnGridAdd.Style.Add("display", "none")
            objGridGen.sbSelectMaxUomScale("SessSPST" + "_" + GID, usrctrThirdLevel)
            objGridGen.sb_FocusTxt("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown
        loadDropdown()
    End Sub

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol

    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub
    Public Sub sb_SerialAfterGridLoad()
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)
        Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
        Dim dtSerialNO As DataTable = CType(HttpContext.Current.Session("DT_StockInSPSNoSummary" + "_" + GID), DataTable)
        grdSNOSummary.DataSource = dtSerialNO
        grdSNOSummary.DataBind()
        upnlSNOSummary.Update()
    End Sub

End Class
