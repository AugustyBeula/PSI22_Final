Imports Microsoft.VisualBasic
Imports System.Data
Public Class Grid_Deliveryreturn
    Implements ITIdeaGRIDEvents
    Dim dbac As New DBAccess.DBAccess
    Dim ParentObj As Object
    Dim objSL As Object
    Dim lblerrmsg1 As Label
    Dim usrctrThirdLevel As New UserControl
    Dim usrctrlSecondLevel As New usrctrl_IdeaGridVer21
    Dim lblerrmsg As Label
    Dim objGridGen As New GridGen
    Dim intIndex As Integer
    Dim ds As New DataSet

    Public Sub AfterColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate

    End Sub
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    End Sub
    Public Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim dt As New DataTable
            dt = CType(HttpContext.Current.Session("SessDCSalesRet" + "_" + GID), DataTable)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
            Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
            Dim ID As String = HttpContext.Current.Request.QueryString("ID")
            Dim dtSalRetSNo As New DataTable
            If Not ID Is Nothing Then
                If (HttpContext.Current.Session("deliveryreturnflage") <> Nothing) Then
                    If (ID <> "0") Then
                        Dim astrData As New ArrayList
                        Dim astrSql As New ArrayList
                        Dim astrNme As New ArrayList
                        Dim strParam As String = ""
                        strParam = dbac.fn_concat("DCSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ID, 1)
                        strParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 0)
                        astrData.Add(strParam)
                        astrSql.Add("SP_00504_S_tmDeliveryreturn")
                        astrNme.Add("TMDelRet")

                        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                        If Not ds Is Nothing Then
                            dt = ds.Tables("TMDelRet1")
                            dtSalRetSNo = ds.Tables("TMDelRet2")
                            HttpContext.Current.Session("SessDCSalesRet" + "_" + GID) = dt
                            usrctrlSecondLevel.GridViewDataBind("SessDCSalesRet" + "_" + GID)
                            objGridGen.sb_FocusDDL("txt_BillNo", ParentObj, usrctrlSecondLevel)
                        End If
                        If HttpContext.Current.Session("IsOnlineSales") <> 0 Then
                            fnNegativeStock_WithOLSOPendingQty(dbac.fn_LocalDtTime(HttpContext.Current.Session("offset")), ID)
                        End If

                        If Not dtSalRetSNo Is Nothing Then
                            If dtSalRetSNo.Rows.Count > 0 Then
                                HttpContext.Current.Session("DT_DCSalesRetSNoSummary" + "_" + GID) = dtSalRetSNo
                                sb_SerialAfterGridLoad()
                            End If
                        End If
                    End If
                End If

                ' Allow Delete Checking
                If Not ds Is Nothing Then
                    If ds.Tables.Count > 0 Then
                        If ds.Tables("TMDelRet").Rows.Count > 0 Then
                            If dt.Rows.Count > 0 Then
                                Dim dsAllowDel As DataSet
                                Dim astrData As New ArrayList
                                Dim astrSql As New ArrayList
                                Dim astrNme As New ArrayList
                                Dim strParam As String = ""
                                For intIndex = 0 To dt.Rows.Count - 1
                                    strParam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                                    strParam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ds.Tables("TMDelRet").Rows(0)("StockPointID"), 1)
                                    strParam &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDt(HttpContext.Current.Session("timeoffset")), 1)
                                    strParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                                    strParam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                                    strParam &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(intIndex)("itemID"), 0)
                                    astrData.Add(strParam)
                                    astrSql.Add("sp_00841_S_Stock")
                                    astrNme.Add("Stock" & CInt(intIndex))
                                Next
                                dsAllowDel = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                                For intIndex = 0 To dt.Rows.Count - 1
                                    If CDbl(dt.Rows(intIndex)("Qty")) > CDbl(dsAllowDel.Tables("stock" & CInt(intIndex)).Rows(0)("Stock")) Then
                                        dt.Rows(intIndex)("AllowDeletion") = "1"
                                    End If
                                Next
                                dt.AcceptChanges()
                            End If
                        End If
                    End If
                End If
            End If

            If (GVIdeaGrid.Rows.Count >= 1) Then
                usrctrlSecondLevel.GridHeader()
            End If

            Dim bolAllowDelete As Boolean

            For intIndex = 0 To dt.Rows.Count - 1
                If Not IsDBNull(dt.Rows(intIndex)("AllowDeletion")) Then
                    If dt.Rows(intIndex)("AllowDeletion") = 1 Then
                        bolAllowDelete = False
                        Exit For
                    Else
                        bolAllowDelete = True
                    End If
                End If
            Next


            REM for serial no already reffered
            If bolAllowDelete = True Then
                If Not dtSalRetSNo Is Nothing Then
                    If dtSalRetSNo.Rows.Count > 0 Then
                        For intIndex = 0 To dtSalRetSNo.Rows.Count - 1
                            If Not IsDBNull(dtSalRetSNo.Rows(intIndex)("AllowDeletion")) Then
                                If dtSalRetSNo.Rows(intIndex)("AllowDeletion") = 1 Then
                                    bolAllowDelete = False
                                    Exit For
                                Else
                                    bolAllowDelete = True
                                End If
                            End If
                        Next
                    End If
                End If
            End If

            Dim amdvc As Object
            amdvc = ParentObj.Parent.FindControl("AMDVC")
            If bolAllowDelete = False Then
                Dim btnDelete As HtmlInputButton
                btnDelete = CType(amdvc.findcontrol("btnDel"), HtmlInputButton)
                btnDelete.Disabled = True
            End If

            Dim hidRightsRate As HiddenField
            hidRightsRate = amdvc.FindControl("hid_Rate")

            If (hidRightsRate.Value.ToLower = "y") Then
                ' txt_Rate.Attributes.Remove("disabled")
            Else
                txt_Rate.Attributes.Remove("disabled")
                txt_Rate.Attributes.Add("disabled", True)
            End If

            objGridGen.sbSelectMaxUomScale("SessDCSalesRet" + "_" + GID, usrctrThirdLevel)
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowAdd(ByVal intRowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowAdd
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            objGridGen.sb_FocusDDL("txt_BillNo", ParentObj, usrctrlSecondLevel)
            objGridGen.sbSelectMaxUomScale("SessDCSalesRet" + "_" + GID, usrctrThirdLevel)
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sb_FocusDDL("txt_BillNo", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessDCSalesRet" + "_" + GID, usrctrThirdLevel)
    End Sub

    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)

            If txt_SerialNoType.Value <> 0 Then
                sb_SerialAfterRowEdit(intRow)
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sb_FocusDDL("txt_BillNo", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessDCSalesRet" + "_" + GID, usrctrThirdLevel)
    End Sub

    Public Sub BeforeColumnEdit(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit

    End Sub

    Public Sub BeforeColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate

    End Sub

    Public Sub BeforeRowAdd(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd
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
            Dim txtItemID As HiddenField = CType(headerRow.FindControl("txt_ItemID"), HiddenField)
            Dim txtDCSaleID As HiddenField = CType(headerRow.FindControl("txt_DCSID"), HiddenField)
            Dim txt_SORefNO As TextBox = CType(headerRow.FindControl("txt_SORef"), TextBox)
            Dim dtAdhocSIN As DataTable = CType(HttpContext.Current.Session("SessDCSalesRet" + "_" + GID), DataTable)
            Dim dr() As DataRow

            Dim txtDetailID As HiddenField = CType(headerRow.FindControl("txt_DCSItem_DetailId_Id"), HiddenField)

            'Umai 29-oct-2014 Avoid duplication
            Dim intIndex As Integer
            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If GVIdeaGrid.Rows(intIndex).Cells(5).Text = txtDetailID.Value Then
                    Cancel = False
                    lblerrmsg.Text = "Item - Duplication"
                    Exit For
                Else
                    Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
                    If txt_SerialNoType.Value <> 0 Then
                        sb_SerialBeforeRowAdd(intRow)
                    End If
                End If
            Next

            'If txt_SORefNO.Text = "" And txt_SORefNO.Text = "0" Then
            '    dr = dtAdhocSIN.Select("DCSaleID=" & txtDCSaleID.Value & " and ItemID=" & txtItemID.Value)
            'Else
            '    dr = dtAdhocSIN.Select("DCSaleID=" & txtDCSaleID.Value & " and ItemID=" & txtItemID.Value & " AND SORef=" & txt_SORefNO.Text)
            'End If

            'If (dr.Length >= 1) Then
            '    Cancel = False
            '    lblerrmsg.Text = "Item - Duplication"
            'Else
            '    Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
            '    If txt_SerialNoType.Value <> 0 Then
            '        sb_SerialBeforeRowAdd(intRow)
            '    End If
            'End If
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowDelete(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Cancel = True
        Dim dt As DataTable
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim lbex As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        dt = CType(HttpContext.Current.Session("SessDCSalesRet" + "_" + GID), DataTable)
        If dt.Rows(intRow)("AllowDeletion") = 1 Then
            lbex.Text = dt.Rows(intRow)("PartNumber") & " : " & "cannot be removed, already referred "
            Cancel = False
        Else
            If CInt(dt.Rows(intRow)("SerialNoType")) <> 0 Then
                sb_SerialBeforeRowDelete(intRow)
            End If
        End If
    End Sub

    Public Sub BeforeRowEdit(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Try
            Cancel = True
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            lblerrmsg = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            GVIdeaGrid = CType(headerRow.FindControl("GV_IdeaGrid"), GridView)
            Dim dtDelRet As DataTable = CType(HttpContext.Current.Session("SessDCSalesRet" + "_" + GID), DataTable)
            Dim hidRightsRate As HiddenField
            Dim txt_Rate As TextBox
            Dim amdvc As Object
            amdvc = ParentObj.Parent.FindControl("AMDVC")
            hidRightsRate = amdvc.FindControl("hid_Rate")
            txt_Rate = CType(headerRow.FindControl("txt_Rate"), TextBox)

            If (hidRightsRate.Value.ToLower = "y") Then
            Else
                txt_Rate.Attributes.Remove("disabled")
                txt_Rate.Attributes.Add("disabled", True)
            End If

            If CInt(dtDelRet.Rows(intRow)("SerialNoType")) <> 0 Then
                sb_SerialBeforeRowEdit(intRow)
            End If

            Dim pnlSerialNo As Panel = CType(ParentObj.Parent.FindControl("pnlSerialNo"), Panel)
            Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
            pnlSerialNo.Style.Add("Display", "None")
            upnlSerialNo.Update()


            If (hidRightsRate.Value.ToLower = "y") Then
                objGridGen.sb_FocusTxt("txt_Qty", ParentObj, usrctrlSecondLevel)
            Else
                objGridGen.sb_FocusTxt("txt_Rate", ParentObj, usrctrlSecondLevel)
            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowUpdate(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate
        Cancel = True
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

        Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
        If txt_SerialNoType.Value <> 0 Then
            sb_SerialBeforeRowUpdate(intRow)
        End If
    End Sub

    Public Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear
        sb_SerialControlClear()
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sb_FocusDDL("txt_BillNo", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessDCSalesRet" + "_" + GID, usrctrThirdLevel)
    End Sub

    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Return "SessDCSalesRet" + "_" + GID
    End Function

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
    End Sub

    Public Sub GridFill() Implements ITIdeaGRIDEvents.GridFill
        'Dim cbotype As DropDownList = CType(ParentObj.Parent.FindControl("cboType"), DropDownList)
        'Dim hid_ID As HiddenField = CType(ParentObj.Parent.FindControl("hid_ID"), HiddenField)
        'If hid_ID.Value <> "0" And HttpContext.Current.Session("AdhocStockINflag") <> Nothing Then
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sb_FocusDDL("txt_BillNo", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessDCSalesRet" + "_" + GID, usrctrThirdLevel)
        'End If
    End Sub

    Public Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown

    End Sub

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol

    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub

    Public Sub fnNegativeStock_WithOLSOPendingQty(ByVal strAsOnDate As String, ByVal strVoucherID As String)
        Dim strParams As String
        Dim strErrMsg As String = ""

        Dim dt As DataTable
        Dim dsStock As DataSet

        Dim arData As New ArrayList
        Dim arSQL As New ArrayList
        Dim arTblNm As New ArrayList
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        dt = CType(HttpContext.Current.Session("SessDCSalesRet" + "_" + GID), DataTable)

        If dt.Rows.Count > 0 Then
            For intI As Integer = 0 To dt.Rows.Count - 1
                strParams = dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strAsOnDate, 1)
                strParams &= dbac.fn_concat("FYear ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                strParams &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dt.Rows(intI)("ItemID"), 1)
                strParams &= dbac.fn_concat("IsBook", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1) 'IsBook = 1 -->Not To consider Re OrderLevel
                strParams &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                strParams &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.DELIVERYRETURN, 0)

                arData.Add(strParams)
                arSQL.Add("SP_OL_00002_S_CheckStockAvail")
                arTblNm.Add("Stock" & CStr(intI))
            Next
            dsStock = dbac.fn_sp_DataSetTblNm(arSQL, arData, arTblNm)
            If Not dsStock Is Nothing Then
                For intLoop As Integer = 0 To dt.Rows.Count - 1
                    If dsStock.Tables("Stock" & CStr(intLoop)).Rows.Count > 0 Then
                        If CDbl(dsStock.Tables("Stock" & CStr(intLoop)).Rows(0)("Stock")) < 0 Then
                            dt.Rows(intLoop)("AllowDeletion") = 1
                        End If
                    End If
                Next
                dt.AcceptChanges()
            End If
        End If
    End Sub
    REM SerialNo Handle  --- Start
    Public Sub sb_SerialAfterGridLoad()
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)
        Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
        Dim dtSerialNO As DataTable = CType(HttpContext.Current.Session("DT_DCSalesRetSNoSummary" + "_" + GID), DataTable)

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
        Dim pnlHidden As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlHidden"), UpdatePanel)

        Try
            HidSerialType.Value = txt_SerialNoType.Value
            pnlHidden.Update()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub sb_SerialBeforeRowAdd(ByVal intRow As Short)

        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim intIndex As Integer
            Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
            Dim dtSnoSummary As New DataTable
            dtSnoSummary = CType(HttpContext.Current.Session("DT_DCSalesRetSNoSummary" + "_" + GID), DataTable)
            Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
            Dim dtSerialNo As New DataTable
            dtSerialNo = CType(HttpContext.Current.Session("DT_DCSalesRetSerialNo" + "_" + GID), DataTable)
            Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
            Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)


            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtItemID As HiddenField = CType(headerRow.FindControl("txt_ItemID"), HiddenField)

            If dtSerialNo.Rows.Count > 0 Then
                For intIndex = 0 To dtSerialNo.Rows.Count - 1
                    If Val(dtSerialNo.Rows(intIndex)("Quantity")) > 0 And dtSerialNo.Rows(intIndex)("SerialNo") <> "" And RepNull(dtSerialNo.Rows(intIndex)("ItemID")) = RepNull(txtItemID.Value) Then
                        dtSnoSummary.ImportRow(dtSerialNo.Rows(intIndex))
                    End If
                Next
                dtSnoSummary.AcceptChanges()
            End If

            dtSerialNo.Rows.Clear()
            dtSerialNo.AcceptChanges()
            'Serial No Row Item
            HttpContext.Current.Session("DT_DCSalesRetSerialNo" + "_" + GID) = dtSerialNo
            grdSerialNo.DataSource = dtSerialNo
            grdSerialNo.DataBind()
            upnlSerialNo.Update()
            'Serial No Summary
            HttpContext.Current.Session("DT_DCSalesRetSNoSummary" + "_" + GID) = dtSnoSummary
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
        Dim dtDC As DataTable = CType(HttpContext.Current.Session("SessDCSalesRet" + "_" + GID), DataTable)
        Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
        Dim dtSnoSummary As New DataTable
        dtSnoSummary = CType(HttpContext.Current.Session("DT_DCSalesRetSNoSummary" + "_" + GID), DataTable)
        Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
        Dim dtSerialNo As New DataTable
        dtSerialNo = CType(HttpContext.Current.Session("DT_DCSalesRetSerialNo" + "_" + GID), DataTable)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)

        For intIndex = dtSnoSummary.Rows.Count - 1 To 0 Step -1
            If dtSnoSummary.Rows(intIndex)("VoucherDetailID") = dtDC.Rows(intRow)("DCSItem_DetailId_id") Then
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
        HttpContext.Current.Session("DT_DCSalesRetSNoSummary" + "_" + GID) = dtSnoSummary
        grdSNOSummary.DataSource = dtSnoSummary
        grdSNOSummary.DataBind()
        upnlSNOSummary.Update()
    End Sub

    Public Sub sb_SerialBeforeRowEdit(ByVal intRow As Short)
        Dim dtDCret As New DataTable
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        dtDCret = CType(HttpContext.Current.Session("SessDCSalesRet" + "_" + GID), DataTable)
        Dim hidid As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidid"), HtmlInputHidden)
        Dim HidSerialType As HiddenField = CType(ParentObj.Parent.FindControl("HidSerialType"), HiddenField)
        Dim intIndex As Integer
        Dim dtSerialNo As DataTable = CType(HttpContext.Current.Session("DT_DCSalesRetSerialNo" + "_" + GID), DataTable)
        dtSerialNo.Rows.Clear()
        dtSerialNo.AcceptChanges()
        Dim dtSNoSummary As DataTable = CType(HttpContext.Current.Session("DT_DCSalesRetSNoSummary" + "_" + GID), DataTable)
        Dim HidAllowedInvQty As HiddenField = CType(ParentObj.Parent.FindControl("HidAllowedInvQty"), HiddenField)
        Dim HidInvPack As HiddenField = CType(ParentObj.Parent.FindControl("HidInvPack"), HiddenField)
        Dim hid_RowEdit As HiddenField = CType(ParentObj.Parent.FindControl("hid_RowEdit"), HiddenField)
        Dim HidSerialFlag As HiddenField = CType(ParentObj.Parent.FindControl("HidSerialFlag"), HiddenField)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim pnlHidden As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlHidden"), UpdatePanel)
        Dim dblQuantity As Double

        Try

            For intIndex = 0 To dtSNoSummary.Rows.Count - 1
                If dtSNoSummary.Rows(intIndex)("VoucherDetailID") = RepNull(dtDCret.Rows(intRow)("DCSItem_DetailId_id")) And RepNull(dtSNoSummary.Rows(intIndex)("ItemID")) = RepNull(dtDCret.Rows(intRow)("ItemId")) Then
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
            HttpContext.Current.Session("DT_DCSalesRetSerialNo" + "_" + GID) = dtSerialNo
            HidAllowedInvQty.Value = dblQuantity
            HidInvPack.Value = dtSerialNo.Rows.Count
            HidSerialFlag.Value = "1"
            hid_RowEdit.Value = "1"
            upnlSerialNo.Update()
            pnlHidden.Update()

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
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
            dtSnoSummary = CType(HttpContext.Current.Session("DT_DCSalesRetSNoSummary" + "_" + GID), DataTable)
            Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
            Dim dtSerialNo As New DataTable
            dtSerialNo = CType(HttpContext.Current.Session("DT_DCSalesRetSerialNo" + "_" + GID), DataTable)
            Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
            Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)
            Dim dtDCret As New DataTable
            dtDCret = CType(HttpContext.Current.Session("SessDCSalesRet" + "_" + GID), DataTable)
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

                For intIndex = 0 To dtSerialNo.Rows.Count - 1
                    If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = "I" Then
                        If Val(dtSerialNo.Rows(intIndex)("Quantity")) > 0 And dtSerialNo.Rows(intIndex)("SerialNo") <> "" And RepNull(dtSerialNo.Rows(intIndex)("ItemID")) = RepNull(dtDCret.Rows(intRow)("ItemId")) Then
                            dtSnoSummary.ImportRow(dtSerialNo.Rows(intIndex))
                        End If
                    End If
                Next
                dtSnoSummary.AcceptChanges()
            End If
            dtSerialNo.Rows.Clear()
            dtSerialNo.AcceptChanges()
            'Serial No Row Item
            HttpContext.Current.Session("DT_DCSalesRetSerialNo" + "_" + GID) = dtSerialNo
            grdSerialNo.DataSource = dtSerialNo
            grdSerialNo.DataBind()
            upnlSerialNo.Update()

            'Serial No Summary
            If Not HttpContext.Current.Session("DCSalesRetSerialSummDelFlag" + "_" + GID) Is Nothing Then

                Dim strDelID As String = ""
                If Not HttpContext.Current.Session("DT_DCSalesRetSerialNoID" + "_" + GID) Is Nothing Then
                    strDelID = HttpContext.Current.Session("DT_DCSalesRetSerialNoID" + "_" + GID)
                End If

                Dim strDel As String = HttpContext.Current.Session("DCSalesRetSerialSummDelFlag" + "_" + GID)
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
                                HttpContext.Current.Session("DT_DCSalesRetSerialNoID" + "_" + GID) = strDelID
                            End If

                            dtSnoSummary.Rows(inti).Delete()
                            dtSnoSummary.AcceptChanges()
                            Exit For
                        End If
                    Next
                Next
                dtSnoSummary.AcceptChanges()
            End If
            HttpContext.Current.Session("DCSalesRetSerialSummDelFlag" + "_" + GID) = Nothing
            HttpContext.Current.Session("DT_DCSalesRetSNoSummary" + "_" + GID) = dtSnoSummary
            grdSNOSummary.DataSource = dtSnoSummary
            grdSNOSummary.DataBind()
            upnlSNOSummary.Update()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub

    Public Sub sb_SerialControlClear()
        Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
        Dim lblQtyErrMsg As Label = CType(Me.ParentObj.FindControl("lblQtyErrMsg"), Label)
        Dim dtSerialNo As New DataTable
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        dtSerialNo = CType(HttpContext.Current.Session("DT_DCSalesRetSerialNo" + "_" + GID), DataTable)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim pnlSerialNo As Panel = CType(ParentObj.Parent.FindControl("pnlSerialNo"), Panel)
        If Not dtSerialNo Is Nothing Then
            dtSerialNo.Rows.Clear()
            dtSerialNo.AcceptChanges()
        End If
        lblQtyErrMsg.Text = ""
        HttpContext.Current.Session("DT_DCSalesRetSerialNo" + "_" + GID) = dtSerialNo
        grdSerialNo.DataSource = dtSerialNo
        grdSerialNo.DataBind()
        pnlSerialNo.Style.Add("display", "none")
        upnlSerialNo.Update()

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
    REM SerialNo Handle  --- End
End Class
