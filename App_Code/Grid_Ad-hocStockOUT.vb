Imports Microsoft.VisualBasic
Imports System.Data
Public Class Grid_Ad_hocStockOUT
    Implements ITIdeaGRIDEvents
    Dim dbac As New DBAccess.DBAccess
    Dim ParentObj As Object
    Dim objSL As Object
    Dim lblerrmsg1 As Label
    Dim usrctrThirdLevel As New UserControl
    Dim usrctrlSecondLevel As New usrctrl_IdeaGridVer21
    Dim lblerrmsg As Label
    Dim objGridGen As New GridGen
    Public Sub AfterColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate
        Try

        Catch ex As Exception
            lblerrmsg.Text = ""
        End Try
    End Sub
    Public Sub loadtaxDropdown() Implements ITIdeaGRIDEvents.loadTaxDropDown

    End Sub
    Public Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim dt As New DataTable
            Dim inti As Integer
            Dim dtAdhocStkOutSNo As New DataTable
            Dim dbac As New DBAccess.DBAccess
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim btn_Item As Button = CType(headerRow.FindControl("btn_Item"), Button)
            Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
            Dim btnGridClear As Button = CType(usrctrlSecondLevel.FindControl("btnClear"), Button)

            'dt = CType(HttpContext.Current.Session("SessAdhocStockOUT"), DataTable)

            Dim ID As String = HttpContext.Current.Request.QueryString("ID")
            If Not ID Is Nothing Then
                Dim ds As DataSet
                If (ID <> "0") Then

                    Dim astrData As New ArrayList
                    Dim astrSql As New ArrayList
                    Dim astrNme As New ArrayList

                    astrData.Add(dbac.fn_concat("AdhocStockOutID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ID, 0))
                    astrSql.Add("SP_01245_S_AdhocSOUT")
                    astrNme.Add("AdhocSOUT")

                    ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                    If Not ds Is Nothing Then
                        dt = ds.Tables("AdhocSOUT1")
                        HttpContext.Current.Session("SessAdhocStockOUT" + "_" + GID) = dt
                        usrctrlSecondLevel.GridViewDataBind("SessAdhocStockOUT" + "_" + GID)
                        objGridGen.sbSelectMaxUomScale("SessAdhocStockOUT" + "_" + GID, usrctrThirdLevel)
                        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)

                        If Not ds.Tables("AdhocSOUT2") Is Nothing Then
                            dtAdhocStkOutSNo = ds.Tables("AdhocSOUT2")
                        End If
                    End If
                End If




                If dtAdhocStkOutSNo.Rows.Count > 0 Then
                    HttpContext.Current.Session("SessAdhocStkOutSerialNoSummary" + "_" + GID) = dtAdhocStkOutSNo
                    sb_SerialAfterGridLoad()
                End If

                Dim i As Integer, bolAllowDelete, bolAllowUpdate As Boolean

                For i = 0 To dt.Rows.Count - 1
                    If dt.Rows(i)("AllowDeletion") = 1 Then
                        bolAllowDelete = False
                        Exit For
                    Else
                        bolAllowDelete = True
                    End If
                Next

                Dim usrAMDVC As UserControl
                usrAMDVC = ParentObj.FindControl("AMDVC")
                If Not bolAllowDelete Then
                    Dim btnDelete As HtmlInputButton
                    btnDelete = CType(usrAMDVC.FindControl("btnDel"), HtmlInputButton)
                    btnDelete.Disabled = True
                End If

                '' Update button lock, when the Quantity fully updated in Stock in SP 
                'Dim Dvaq() As Data.DataRow
                'Dim intCnt As Integer
                'Dvaq = dbac.fn_UpdateDetail_Dt_X(dt)
                'Dim strdata As String
                'bolAllowUpdate = True
                'If HttpContext.Current.Request.QueryString("id") <> "0" Then
                '    For intCnt = 0 To Dvaq.Length - 1
                '        If (Dvaq(intCnt)("StockOutSPDetailID") <> "0") Then
                '            strdata = dbac.fn_concat("StockOutSPID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Request.QueryString("id"), 1)
                '            strdata &= dbac.fn_concat("itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intCnt)("itemid"), 0)
                '            'astrData.Add(strdata)
                '            'astrSql.Add("sp_00809_s_SOSPQty_Rec")
                '            'astrNme.Add("QtyRec")
                '            'ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                '            ds = Nothing
                '            ds = dbac.fn_sp_DataSetTblNm("sp_00809_s_SOSPQty_Rec", strdata, "QtyRec")
                '            If (Not ds Is Nothing) Then
                '                If Dvaq(intCnt)("Qty") > 0 Then
                '                    If CInt(Dvaq(intCnt)("Qty")) = CInt(ds.Tables("QtyRec").Rows(0)("Quantity_Received")) Then
                '                        bolAllowUpdate = False
                '                        If bolAllowDelete <> False Then
                '                            bolAllowDelete = False
                '                        End If
                '                    End If
                '                End If
                '            Else
                '                bolAllowUpdate = True
                '                If bolAllowDelete <> False Then
                '                    bolAllowDelete = True
                '                End If
                '            End If
                '        End If
                '    Next
                'End If

                'If Not bolAllowUpdate Then
                '    Dim btnUpdate As HtmlInputButton
                '    btnUpdate = CType(usrAMDVC.FindControl("btnMod"), HtmlInputButton)
                '    btnUpdate.Disabled = True
                '    HideCol()
                'End If
                'If Not bolAllowDelete Then
                '    Dim btnDelete As HtmlInputButton
                '    btnDelete = CType(usrAMDVC.FindControl("btnDel"), HtmlInputButton)
                '    btnDelete.Disabled = True
                'End If
                '' Update button lock, when the Quantity fully updated in Stock in SP

            End If

            'If (GVIdeaGrid.Rows.Count >= 1) Then
            '    usrctrlSecondLevel.GridHeader()
            'End If

            'Dim intIndex As Integer, bolAllowDelete As Boolean
            'For intIndex = 0 To dt.Rows.Count - 1
            '    If Not IsDBNull(dt.Rows(intIndex)("AllowDeletion")) Then
            '        If dt.Rows(intIndex)("AllowDeletion") = 1 Then
            '            bolAllowDelete = False
            '            Exit For
            '        Else
            '            bolAllowDelete = True
            '        End If
            '    End If
            'Next

     
            'Dim amdvc As Object
            'amdvc = ParentObj.Parent.FindControl("AMDVC")
            'If bolAllowDelete = False Then
            '    Dim btnDelete As HtmlInputButton
            '    btnDelete = CType(amdvc.findcontrol("btnDel"), HtmlInputButton)
            '    btnDelete.Disabled = True
            'End If

            'Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
            Dim cbotype As DropDownList = CType(ParentObj.Parent.FindControl("cboType"), DropDownList)

            If cbotype.SelectedValue = 2 Then
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 11).HeaderStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 11).ItemStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 11).FooterStyle.CssClass = "viscol"
            Else
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 11).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 11).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 11).FooterStyle.CssClass = "hiddencol"
            End If
            'If cbotype.SelectedValue = 1 Then
            '    btnGridAdd.Style.Add("display", "none")
            'Else
            '    btnGridAdd.Style.Add("display", "table-cell")
            'End If

            'sb_hidcoll(GVIdeaGrid, cboAgainst)

            'objGridGen.sbSelectMaxUomScale("SessAdhocStockOUT", usrctrThirdLevel)
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub
    Public Sub sb_SerialAfterGridLoad()
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)
        Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
        Dim dtSerialNO As DataTable = CType(HttpContext.Current.Session("SessAdhocStkOutSerialNoSummary" + "_" + GID), DataTable)

        Try
            grdSNOSummary.DataSource = dtSerialNO
            grdSNOSummary.DataBind()
            upnlSNOSummary.Update()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub
    Public Sub sb_SerialAfterRowEdit(ByVal intRow As Short)
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim HidSerialType As HiddenField = CType(ParentObj.Parent.FindControl("HidSerialType"), HiddenField)
        Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
        Dim uplHidden As UpdatePanel = CType(ParentObj.Parent.FindControl("uplHidden"), UpdatePanel)

        Try
            HidSerialType.Value = txt_SerialNoType.Value
            uplHidden.Update()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub AfterRowAdd(ByVal intRowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowAdd
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
            objGridGen.sbSelectMaxUomScale("SessAdhocStockOUT" + "_" + GID, usrctrThirdLevel)
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
            objGridGen.sbSelectMaxUomScale("SessAdhocStockOUT" + "_" + GID, usrctrThirdLevel)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
            Dim hid_RateOverRide As HiddenField = CType(ParentObj.Parent.FindControl("hidreateoverride"), HiddenField)
            Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
            If hid_RateOverRide.Value = 1 Then
                'txt_Rate.CssClass = "txtbox"
                objGridGen.sb_FocusTxt("txt_Rate", ParentObj, usrctrlSecondLevel)
            Else
                txt_Rate.Attributes.Remove("disabled")
                txt_Rate.Attributes.Add("disabled", True)
                txt_Rate.CssClass = "txtbox_bold"
                objGridGen.sb_FocusTxt("txt_Qty", ParentObj, usrctrlSecondLevel)
            End If

            If txt_SerialNoType.Value <> 0 Then
                sb_SerialAfterRowEdit(intRow)
            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
            objGridGen.sbSelectMaxUomScale("SessAdhocStockOUT" + "_" + GID, usrctrThirdLevel)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeColumnEdit(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit
        Try

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate
        Try

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowAdd(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd
        Try
            Dim usrctrl As New UserControl
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)

            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim txtitemid As HiddenField = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
            Dim dt As DataTable = CType(HttpContext.Current.Session("SessAdhocStockOUT" + "_" + GID), DataTable)
            Dim dritem() As DataRow
            If dt.Rows.Count > 0 Then
                dritem = dt.Select("ItemId=" & txtitemid.Value)
                If (dritem.Length >= 1) Then
                    Cancel = False
                    lblerrmsg.Text = "Item - Duplication"
                    Exit Sub
                End If
            End If


            Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
            If txt_SerialNoType.Value <> 0 Then
                sb_SerialBeforeRowAdd(intRow)
            End If

        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub
    Public Sub sb_SerialBeforeRowAdd(ByVal intRow As Short)

        Try
            Dim intIndex As Integer
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
            Dim dtSnoSummary As New DataTable
            dtSnoSummary = CType(HttpContext.Current.Session("SessAdhocStkOutSerialNoSummary" + "_" + GID), DataTable)
            Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
            Dim dtSerialNo As New DataTable
            dtSerialNo = CType(HttpContext.Current.Session("SessAdhocStkOutSerialNo" + "_" + GID), DataTable)
            Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
            Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_Itemid As HiddenField = CType(headerRow.FindControl("txt_Itemid"), HiddenField)


            If dtSerialNo.Rows.Count > 0 Then
                For intIndex = 0 To dtSerialNo.Rows.Count - 1
                    If Val(dtSerialNo.Rows(intIndex)("Quantity")) > 0 And dtSerialNo.Rows(intIndex)("SerialNo") <> "" And RepNull(dtSerialNo.Rows(intIndex)("ItemID")) = RepNull(txt_Itemid.Value) Then
                        dtSnoSummary.ImportRow(dtSerialNo.Rows(intIndex))
                    End If
                Next
                dtSnoSummary.AcceptChanges()
            End If

            dtSerialNo.Rows.Clear()
            dtSerialNo.AcceptChanges()
            'Serial No Row Item
            HttpContext.Current.Session("SessAdhocStkOutSerialNo" + "_" + GID) = dtSerialNo
            grdSerialNo.DataSource = dtSerialNo
            grdSerialNo.DataBind()
            upnlSerialNo.Update()
            'Serial No Summary
            HttpContext.Current.Session("SessAdhocStkOutSerialNoSummary" + "_" + GID) = dtSnoSummary
            grdSNOSummary.DataSource = dtSnoSummary
            grdSNOSummary.DataBind()
            grdSNOSummary.Style.Add("display", "table-cell")

            upnlSNOSummary.Update()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub
    Public Sub sb_SerialBeforeRowDelete(ByVal intRow As Short)
        Dim intIndex As Integer
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
        Dim dtSnoSummary As New DataTable
        dtSnoSummary = CType(HttpContext.Current.Session("SessAdhocStkOutSerialNoSummary" + "_" + GID), DataTable)
        Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
        Dim dtAdhocStkOut As DataTable = CType(HttpContext.Current.Session("SessAdhocStockOUT" + "_" + GID), DataTable)

        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)

        For intIndex = dtSnoSummary.Rows.Count - 1 To 0 Step -1
            ' ''If dtSnoSummary.Rows(intIndex)("VoucherDetailID") = dtAdhocStk.Rows(intRow)("AdhocStockInDetailID") Then
            ''''If dtSnoSummary.Rows(intIndex)("VoucherDetailID") = RepNull(dtStkOutB.Rows(intRow)("VoucherDetailID")) And RepNull(dtSnoSummary.Rows(intIndex)("ItemId")) = RepNull(dtStkOutB.Rows(intRow)("ItemId")) Then
            ' ''If dtSnoSummary.Rows(intIndex)("VoucherDetailID") = RepNull(dtStkOutB.Rows(intRow)("RQItem_RQDetailId_id")) And RepNull(dtSnoSummary.Rows(intIndex)("ItemId")) = RepNull(dtStkOutB.Rows(intRow)("ItemId")) Then
            If RepNull(dtSnoSummary.Rows(intIndex)("ItemID")) = RepNull(dtAdhocStkOut.Rows(intRow)("ItemId")) Then
                If dtSnoSummary.Rows(intIndex)("VoucherSerialID") = 0 Then
                    dtSnoSummary.Rows(intIndex).Delete()
                    dtSnoSummary.AcceptChanges()
                Else
                    dtSnoSummary.Rows(intIndex)("ICURRENT_AMD") = "D"
                    dtSnoSummary.AcceptChanges()
                End If
            End If
        Next
        'Serial No Summary
        HttpContext.Current.Session("SessAdhocStkOutSerialNoSummary" + "_" + GID) = dtSnoSummary
        grdSNOSummary.DataSource = dtSnoSummary
        grdSNOSummary.DataBind()
        upnlSNOSummary.Update()
    End Sub
    Public Sub BeforeRowDelete(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Cancel = True
        Dim dt As DataTable
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        dt = CType(HttpContext.Current.Session("SessAdhocStockOUT" + "_" + GID), DataTable)
        If dt.Rows(intRow)("AllowDeletion") = 1 Then
            Cancel = False
        Else
            Cancel = True
            If CInt(dt.Rows(intRow)("SerialNoType")) <> 0 Then
                sb_SerialBeforeRowDelete(intRow)
            End If
        End If
    End Sub

    Public Sub BeforeRowEdit(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Try
            objGridGen.sb_FocusTxt("txt_Qty", ParentObj, usrctrlSecondLevel)
            Cancel = True
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim dtAdhocstkOut As DataTable = CType(HttpContext.Current.Session("SessAdhocStockOUT" + "_" + GID), DataTable)
            Dim hid_RateOverRide As HiddenField = CType(ParentObj.Parent.FindControl("hidreateoverride"), HiddenField)

        
            If RepNull(dtAdhocstkOut.Rows(intRow)("SerialNoType")) <> "0" Then
                sb_SerialBeforeRowEdit(intRow)
            End If
            Dim txt_PartNumber As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_PartNumber"), Usr_Ctrl_SearchListVer2)
            Dim txt_Item As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_Item"), Usr_Ctrl_SearchListVer2)

            txt_PartNumber.CtrlEnabled(False)
            txt_Item.CtrlEnabled(False)

            Dim pnlSerialNo As Panel = CType(ParentObj.Parent.FindControl("pnlSerialNo"), Panel)
            Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)

            pnlSerialNo.Style.Add("Display", "None")
            upnlSerialNo.Update()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub sb_SerialBeforeRowEdit(ByVal intRow As Short)
        Dim hidid As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidid"), HtmlInputHidden)
        Dim HidSerialType As HiddenField = CType(ParentObj.Parent.FindControl("HidSerialType"), HiddenField)
        Dim intIndex As Integer
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim dtSerialNo As DataTable = CType(HttpContext.Current.Session("SessAdhocStkOutSerialNo" + "_" + GID), DataTable)
        dtSerialNo.Rows.Clear()
        dtSerialNo.AcceptChanges()
        Dim dtSNoSummary As DataTable = CType(HttpContext.Current.Session("SessAdhocStkOutSerialNoSummary" + "_" + GID), DataTable)
        Dim HidAllowedSNQty As HiddenField = CType(ParentObj.Parent.FindControl("HidAllowedSNQty"), HiddenField)
        Dim hidAdhocStkOutPack As HiddenField = CType(ParentObj.Parent.FindControl("hidAdhocStkOutPack"), HiddenField)
        Dim hid_RowEdit As HiddenField = CType(ParentObj.Parent.FindControl("hid_RowEdit"), HiddenField)
        Dim HidSerialFlag As HiddenField = CType(ParentObj.Parent.FindControl("HidSerialFlag"), HiddenField)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim uplHidden As UpdatePanel = CType(ParentObj.Parent.FindControl("uplHidden"), UpdatePanel)
        Dim dtAdhocStkOut As DataTable = CType(HttpContext.Current.Session("SessAdhocStockOUT" + "_" + GID), DataTable)
        Dim hid_RowStatus As HiddenField = CType(ParentObj.Parent.FindControl("hid_RowStatus"), HiddenField)
        'Dim hid_RowEdit As HiddenField = CType(ParentObj.Parent.FindControl("hid_RowEdit"), HiddenField)
        Dim dblQuantity As Double

        Try

            For intIndex = 0 To dtSNoSummary.Rows.Count - 1
                '''If dtSNoSummary.Rows(intIndex)("VoucherDetailID") = RepNull(dtStkOutB.Rows(intRow)("RQItem_RQDetailId_id")) And RepNull(dtSNoSummary.Rows(intIndex)("ItemID")) = RepNull(dtStkOutB.Rows(intRow)("ItemId")) Then
                If RepNull(dtSNoSummary.Rows(intIndex)("ItemID")) = RepNull(dtAdhocStkOut.Rows(intRow)("ItemId")) Then
                    dtSerialNo.ImportRow(dtSNoSummary.Rows(intIndex))
                End If
            Next
            dtSerialNo.AcceptChanges()
            For intIndex = 0 To dtSerialNo.Rows.Count - 1
                If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") <> "D" Then
                    dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = "U"
                    dblQuantity = dblQuantity + dtSerialNo.Rows(intIndex)("Quantity")
                End If
            Next
            dtSerialNo.AcceptChanges()
            HttpContext.Current.Session("SessAdhocStkOutSerialNo" + "_" + GID) = dtSerialNo
            HidAllowedSNQty.Value = dblQuantity
            hidAdhocStkOutPack.Value = dtSerialNo.Rows.Count
            HidSerialFlag.Value = 1
            hid_RowEdit.Value = "1"
            hid_RowStatus.Value = "1"
            upnlSerialNo.Update()
            uplHidden.Update()
            HttpContext.Current.Session("SessAdhocStkOutSerialNoTempID" + "_" + GID) = Nothing
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Sub sb_hidcoll(ByVal GVIdeaGrid As GridView, ByVal cboAgainst As DropDownList)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        'Dim cboAgainst As DropDownList = CType(Me.ParentObj.FindControl("cboAgainst"), DropDownList)
        If cboAgainst.SelectedItem.Value = "1" Then
            GVIdeaGrid.Columns(1).HeaderStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(1).ItemStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(1).FooterStyle.CssClass = "hiddencol"
            'GVIdeaGrid.Columns(2).HeaderStyle.CssClass = "hiddencol"
            'GVIdeaGrid.Columns(2).ItemStyle.CssClass = "hiddencol"
            'GVIdeaGrid.Columns(2).FooterStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(3).HeaderStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(3).ItemStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(3).FooterStyle.CssClass = "hiddencol"
            'GVIdeaGrid.Columns(4).HeaderStyle.CssClass = "hiddencol"
            'GVIdeaGrid.Columns(4).ItemStyle.CssClass = "hiddencol"
            'GVIdeaGrid.Columns(4).FooterStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(5).HeaderStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(5).ItemStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(5).FooterStyle.CssClass = "viscol"
        Else
            GVIdeaGrid.Columns(1).HeaderStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(1).ItemStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(1).FooterStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(3).HeaderStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(3).ItemStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(3).FooterStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(5).HeaderStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(5).ItemStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(5).FooterStyle.CssClass = "hiddencol"
        End If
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
    Public Sub BeforeRowUpdate(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate
        Try
            Cancel = True
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
            If txt_SerialNoType.Value <> 0 Then
                sb_SerialBeforeRowUpdate(intRow)
            End If

            Dim txt_PartNumber As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_PartNumber"), Usr_Ctrl_SearchListVer2)
            Dim txt_Item As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_Item"), Usr_Ctrl_SearchListVer2)

            txt_PartNumber.CtrlEnabled(False)
            txt_Item.CtrlEnabled(False)
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub
    Public Sub sb_SerialBeforeRowUpdate(ByVal intRow As Short)
        Try
            Dim intIndex As Integer
            Dim intIndexJ As Integer
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
            Dim dtSnoSummary As New DataTable
            dtSnoSummary = CType(HttpContext.Current.Session("SessAdhocStkOutSerialNoSummary" + "_" + GID), DataTable)
            Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
            Dim dtSerialNo As New DataTable
            dtSerialNo = CType(HttpContext.Current.Session("SessAdhocStkOutSerialNo" + "_" + GID), DataTable)

            Dim dtAdSO As New DataTable
            dtAdSO = CType(HttpContext.Current.Session("SessAdhocStockOUT" + "_" + GID), DataTable)
            Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
            Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)

            If dtSerialNo.Rows.Count > 0 Then

                For intIndexJ = 0 To dtSnoSummary.Rows.Count - 1
                    For intIndex = 0 To dtSerialNo.Rows.Count - 1
                        If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") <> "I" Then
                            If dtSnoSummary.Rows(intIndexJ)("VoucherSerialID") > 0 Then
                                If dtSnoSummary.Rows(intIndexJ)("VoucherSerialID") = dtSerialNo.Rows(intIndex)("VoucherSerialID") Then
                                    dtSnoSummary.Rows(intIndexJ)("SerialNo") = dtSerialNo.Rows(intIndex)("SerialNo")
                                    dtSnoSummary.Rows(intIndexJ)("Quantity") = dtSerialNo.Rows(intIndex)("Quantity")
                                    dtSnoSummary.Rows(intIndexJ)("ICURRENT_AMD") = dtSerialNo.Rows(intIndex)("ICURRENT_AMD")
                                End If
                            Else
                                If dtSnoSummary.Rows(intIndexJ)("VoucherDetailID") = dtSerialNo.Rows(intIndex)("VoucherDetailID") And dtSnoSummary.Rows(intIndexJ)("SerialNo") = dtSerialNo.Rows(intIndex)("SerialNo") And dtSnoSummary.Rows(intIndexJ)("ItemID") = dtSerialNo.Rows(intIndex)("ItemID") Then
                                    dtSnoSummary.Rows(intIndexJ)("SerialNo") = dtSerialNo.Rows(intIndex)("SerialNo")
                                    dtSnoSummary.Rows(intIndexJ)("Quantity") = dtSerialNo.Rows(intIndex)("Quantity")
                                    dtSnoSummary.Rows(intIndexJ)("ICURRENT_AMD") = dtSerialNo.Rows(intIndex)("ICURRENT_AMD")
                                End If
                            End If
                        End If
                    Next
                Next

                If Not HttpContext.Current.Session("SessAdhocStkOutSerialNoTempID" + "_" + GID) Is Nothing Then
                    If Not HttpContext.Current.Session("SessAdhocStkOutSerialNoID" + "_" + GID) Is Nothing Then
                        HttpContext.Current.Session("SessAdhocStkOutSerialNoID" + "_" + GID) &= "," & HttpContext.Current.Session("SessAdhocStkOutSerialNoTempID" + "_" + GID)
                        HttpContext.Current.Session("SessAdhocStkOutSerialNoTempID" + "_" + GID) = Nothing
                    Else
                        HttpContext.Current.Session("SessAdhocStkOutSerialNoID" + "_" + GID) = HttpContext.Current.Session("SessAdhocStkOutSerialNoTempID" + "_" + GID)
                        HttpContext.Current.Session("SessAdhocStkOutSerialNoTempID" + "_" + GID) = Nothing
                    End If
                End If

                For intIndex = 0 To dtSerialNo.Rows.Count - 1
                    If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = "I" Then
                        If Val(dtSerialNo.Rows(intIndex)("Quantity")) > 0 And dtSerialNo.Rows(intIndex)("SerialNo") <> "" And RepNull(dtSerialNo.Rows(intIndex)("ItemID")) = RepNull(dtAdSO.Rows(intRow)("ItemId")) Then
                            dtSnoSummary.ImportRow(dtSerialNo.Rows(intIndex))
                        End If
                    End If
                Next
                dtSnoSummary.AcceptChanges()
            End If
            dtSerialNo.Rows.Clear()
            dtSerialNo.AcceptChanges()
            'Serial No Row Item
            HttpContext.Current.Session("SessAdhocStkOutSerialNo" + "_" + GID) = dtSerialNo
            grdSerialNo.DataSource = dtSerialNo
            grdSerialNo.DataBind()
            upnlSerialNo.Update()

            'Serial No Summary
            If Not HttpContext.Current.Session("SessAdhocStkOutSummDelFlag" + "_" + GID) Is Nothing Then

                Dim strDelID As String = ""
                If Not HttpContext.Current.Session("SessAdhocStkOutSerialNoID" + "_" + GID) Is Nothing Then
                    strDelID = HttpContext.Current.Session("SessAdhocStkOutSerialNoID" + "_" + GID)
                End If

                Dim strDel As String = HttpContext.Current.Session("SessAdhocStkOutSummDelFlag" + "_" + GID)
                Dim strDelSummaryFlag() As String = strDel.Split(",")

                Dim inti, intJ, intk As Integer
                intk = dtSnoSummary.Rows.Count - 1
                For inti = intk To 0 Step -1
                    For intJ = 0 To strDelSummaryFlag.Length - 1
                        If CInt(dtSnoSummary.Rows(inti)("EHSerialID")) = CInt(strDelSummaryFlag(intJ)) Then

                            If dtSnoSummary.Rows(inti)("VoucherSerialID") <> 0 Then
                                If strDelID = "" Then
                                    strDelID = CType(dtSnoSummary.Rows(inti)("HSerialID"), String)
                                Else
                                    strDelID &= "," & CType(dtSnoSummary.Rows(inti)("HSerialID"), String)
                                End If
                                HttpContext.Current.Session("SessAdhocStkOutSerialNoID" + "_" + GID) = strDelID
                            End If

                            dtSnoSummary.Rows(inti).Delete()
                            dtSnoSummary.AcceptChanges()
                            Exit For
                        End If
                    Next
                Next
                dtSnoSummary.AcceptChanges()
            End If
            HttpContext.Current.Session("SessAdhocStkOutSummDelFlag" + "_" + GID) = Nothing
            HttpContext.Current.Session("SessAdhocStkOutSerialNoSummary" + "_" + GID) = dtSnoSummary
            grdSNOSummary.DataSource = dtSnoSummary
            grdSNOSummary.DataBind()
            upnlSNOSummary.Update()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub
    Public Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear
        Try
            sb_SerialControlClear()
            objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub sb_SerialControlClear()
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
        Dim lblQtyErrMsg As Label = CType(Me.ParentObj.FindControl("lblQtyErrMsg"), Label)
        Dim hid_RowEdit As HiddenField = CType(ParentObj.Parent.FindControl("hid_RowEdit"), HiddenField)
        Dim dtSerialNo As New DataTable
        dtSerialNo = CType(HttpContext.Current.Session("SessAdhocStkOutSerialNo" + "_" + GID), DataTable)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim pnlSerialNo As Panel = CType(ParentObj.Parent.FindControl("pnlSerialNo"), Panel)
        If Not dtSerialNo Is Nothing Then
            dtSerialNo.Rows.Clear()
            dtSerialNo.AcceptChanges()
        End If
        hid_RowEdit.Value = "0"
        lblQtyErrMsg.Text = ""
        HttpContext.Current.Session("SessAdhocStkOutSerialNo" + "_" + GID) = dtSerialNo
        grdSerialNo.DataSource = dtSerialNo
        grdSerialNo.DataBind()
        pnlSerialNo.Style.Add("display", "none")
        upnlSerialNo.Update()

    End Sub
    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Return "SessAdhocStockOUT" + "_" + GID
    End Function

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
    Public Sub GridFill() Implements ITIdeaGRIDEvents.GridFill
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim cbotype As DropDownList = CType(ParentObj.Parent.FindControl("cboType"), DropDownList)
            Dim hid_ID As HiddenField = CType(ParentObj.Parent.FindControl("hid_ID"), HiddenField)
            DisabledGridAdd(cbotype)
            If hid_ID.Value <> "0" And HttpContext.Current.Session("AdhocStockOutflag") <> Nothing Then
                objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
            End If
            objGridGen.sbSelectMaxUomScale("SessAdhocStockOUT" + "_" + GID, usrctrThirdLevel)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown
        loadDropdown()
    End Sub

    Public Sub DisabledGridAdd(ByVal cbotype As DropDownList)
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)

            If cbotype.SelectedValue = 2 Then
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 11).HeaderStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 11).ItemStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 11).FooterStyle.CssClass = "viscol"
            Else
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 11).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 11).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 11).FooterStyle.CssClass = "hiddencol"
            End If
            'If cbotype.SelectedValue = 1 Then
            '    btnGridAdd.Style.Add("display", "none")
            'Else
            '    btnGridAdd.Style.Add("display", "table-cell")
            'End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).HeaderStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).ItemStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).FooterStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).HeaderStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).ItemStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).FooterStyle.CssClass = "hiddencol"

            Dim hidid As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidid"), HtmlInputHidden)

            If hidid.Value <> "0" Then
                Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
                'btnGridAdd.Style.Add("display", "hiddencol")
                btnGridAdd.CssClass = "hiddencol"

                Dim btnGridClear As Button = CType(usrctrlSecondLevel.FindControl("btnClear"), Button)
                'btnGridClear.Style.Add("display", "hiddencol")
                btnGridClear.CssClass = "hiddencol"

                Dim usrSL As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_PartNumber"), Usr_Ctrl_SearchListVer2)
                usrSL.UsrCtrlEnabled = False

                ' ''Dim btn_Item As Button = CType(headerRow.FindControl("btn_Item"), Button)
                ' ''btn_Item.CssClass = "hiddencol"

            End If
            'GVIdeaGrid.Enabled = False
            'headerRow.Enabled = False
        Catch ex As Exception

        End Try
    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub
End Class
