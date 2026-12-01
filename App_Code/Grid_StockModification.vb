Imports Microsoft.VisualBasic
Imports System.Data
Public Class Grid_StockModification
    'Dim dbac As New DBAccess.DBAccess
    'Dim ParentObj As Object
    'Dim objSL As Object
    'Dim lblerrmsg1 As Label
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

    End Sub
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    End Sub

    Public Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Try
            Dim intIndex As Integer
            Dim ds As New DataSet
            Dim dtPurReceiptSNo As DataTable
            Dim bolAuthorized As Integer
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim dt As New DataTable
            dt = CType(HttpContext.Current.Session("SessStkMod" + "_" + GID), DataTable)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            'Dim StockPointID As Integer = ConfigurationManager.AppSettings("StockPointID")
            Dim StockPointID As DropDownList = CType(ParentObj.Parent.FindControl("cboStockPoint"), DropDownList)

            'If Not HttpContext.Current.Session("SeessReAssignProdIssue") Is Nothing Then
            '    Dim dtTemp As New DataTable
            '    dtTemp = CType(HttpContext.Current.Session("SeessReAssignProdIssue"), DataTable)
            '    HttpContext.Current.Session("SessStkMod") = dtTemp
            'End If


            ' ''If Not HttpContext.Current.Session("SessStkModTemp") Is Nothing Then
            ' ''    Dim dtTemp As New DataTable
            ' ''    dtTemp = CType(HttpContext.Current.Session("SessStkModTemp"), DataTable)
            ' ''    HttpContext.Current.Session("SessStkMod") = dtTemp
            ' ''End If



            Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
            txt_Rate.Style.Add("disabled", "table-cell")

            Dim AsOnDate As TextBox = CType(ParentObj.Parent.FindControl("txtAsOnDate"), TextBox)
            Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
            Dim ID As String = HttpContext.Current.Request.QueryString("ID")
            If Not ID Is Nothing Then
                If (ID <> "0" And HttpContext.Current.Session("StkModflag") <> Nothing) Then

                    Dim astrData As New ArrayList
                    Dim astrSql As New ArrayList
                    Dim astrNme As New ArrayList

                    astrData.Add(dbac.fn_concat("StockModificationID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ID, 0))
                    astrSql.Add("SP_01226_S_StockMod")
                    astrNme.Add("STKM")


                    ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

                    If Not ds Is Nothing Then
                        dt = ds.Tables("STKM1")
                        HttpContext.Current.Session("SessStkMod" + "_" + GID) = dt
                        usrctrlSecondLevel.GridViewDataBind("SessStkMod" + "_" + GID)
                        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)

                        If Not IsDBNull(ds.Tables("STKM").Rows(0)("Authorized")) Then
                            bolAuthorized = ds.Tables("STKM").Rows(0)("Authorized")
                        End If

                        dtPurReceiptSNo = ds.Tables("STKM2")
                        If Not dtPurReceiptSNo Is Nothing Then
                            If dtPurReceiptSNo.Rows.Count > 0 Then
                                HttpContext.Current.Session("DT_STModifySNoSummary" + "_" + GID) = dtPurReceiptSNo
                                sb_SerialAfterGridLoad()
                            End If
                        End If

                    End If
                    If HttpContext.Current.Session("IsOnlineSales") <> 0 Then
                        fnNegativeStock_WithOLSOPendingQty(dbac.fn_LocalDtTime(HttpContext.Current.Session("offset")), ID)
                    End If
                End If

                If Not ds Is Nothing Then
                    If ds.Tables.Count > 0 Then
                        If ds.Tables("STKM").Rows(0)("Authorized") <> "1" Then
                            If dt.Rows.Count > 0 Then
                                Dim dsAllowDel As DataSet
                                Dim astrData As New ArrayList
                                Dim astrSql As New ArrayList
                                Dim astrNme As New ArrayList
                                Dim strParam As String = ""
                                For intIndex = 0 To dt.Rows.Count - 1
                                    strParam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                                    strParam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, StockPointID.SelectedValue, 1)
                                    strParam &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, AsOnDate.Text, 1)
                                    strParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                                    strParam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                                    strParam &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(intIndex)("itemID"), 1)
                                    strParam &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ID, 1)
                                    strParam &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.STOCKMODIFICATION, 0)
                                    astrData.Add(strParam)
                                    astrSql.Add("sp_00841_S_Stock")
                                    astrNme.Add("Stock" & CInt(intIndex))
                                Next
                                dsAllowDel = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                                ''For intIndex = 0 To dt.Rows.Count - 1
                                ''    If Not dsAllowDel.Tables("stock" & CInt(intIndex)) Is Nothing Then
                                ''        If dsAllowDel.Tables("stock" & CInt(intIndex)).Rows.Count > 0 Then
                                ''            'If dsAllowDel.Tables("stock" & CInt(intIndex)).Rows(0)("Stock") <= 0 Then
                                ''            '    dt.Rows(intIndex)("AllowDeletion") = "1"
                                ''            dt.Rows(intIndex)("ReservedStock") = CDbl(dsAllowDel.Tables("stock" & CInt(intIndex)).Rows(0)("ReservedStock"))
                                ''        Else
                                ''            dt.Rows(intIndex)("ReservedStock") = "0"
                                ''            'End If
                                ''        End If
                                ''    End If

                                ''Next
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
            If Not ds Is Nothing Then
                If ds.Tables.Count > 0 Then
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
                End If
            End If
            Dim amdvc As Object
            amdvc = ParentObj.Parent.FindControl("AMDVC")
            If bolAllowDelete = False Then
                Dim btnDelete As HtmlInputButton
                'btnDelete = CType(amdvc.findcontrol("btnDel"), HtmlInputButton)
                'btnDelete.Disabled = True
            End If
            If bolAuthorized = 1 Then
                btnGridAdd.Style.Add("display", "none")
            Else
                btnGridAdd.Style.Add("display", "table-cell")
            End If
            objGridGen.sbSelectMaxUomScale("SessStkMod" + "_" + GID, usrctrThirdLevel)
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowAdd(ByVal intRowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowAdd
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
            objGridGen.sbSelectMaxUomScale("SessStkMod" + "_" + GID, usrctrThirdLevel)
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessStkMod" + "_" + GID, usrctrThirdLevel)
    End Sub

    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit
        Dim ds As New DataSet
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim intVoucherID As HiddenField = CType(ParentObj.Parent.FindControl("hidSMNo"), HiddenField)
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        lblerrmsg = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        GVIdeaGrid = CType(headerRow.FindControl("GV_IdeaGrid"), GridView)
        Dim txtCurStock As TextBox = CType(headerRow.FindControl("txt_CurStock"), TextBox)
        Dim txtModTo As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
        Dim txtModQty As TextBox = CType(headerRow.FindControl("txt_ModQty"), TextBox)
        Dim lblQtyError As Label = CType(ParentObj.Parent.FindControl("lblQtyError"), Label)
        Dim pnlQtyErr As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlQtyErr"), UpdatePanel)
        Dim dtAdhocID As DataTable = CType(HttpContext.Current.Session("SessStkMod" + "_" + GID), DataTable)
        Dim StockPointID As DropDownList = CType(ParentObj.Parent.FindControl("cboStockPoint"), DropDownList)
        'As DropDownList = CType(ParentObj.Parent.FindControl("cboStockPoint"), DropDownList)
        Dim AsOnDate As TextBox = CType(ParentObj.Parent.FindControl("txtAsOnDate"), TextBox)
        Dim strparam As String
        strparam = ""
        strparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
        strparam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, StockPointID.SelectedValue, 1)
        strparam &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDtTime(HttpContext.Current.Session("offset")), 1) 'AsOnDate.Text, 1)
        strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
        strparam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        strparam &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtAdhocID.Rows(intRow)("itemID"), 1)
        strparam &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intVoucherID.Value, 1)
        strparam &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.STOCKMODIFICATION, 1)
        strparam &= dbac.fn_concat("Optional_Voucher", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)
        ds = dbac.fn_sp_DataSet("sp_00841_S_Stock", strparam)
        Dim lngCurGridStock As Long
        If dtAdhocID.Rows(intRow)("ModQty") < 0 Then
            lngCurGridStock = CDbl(dtAdhocID.Rows(intRow)("Qty")) + Math.Abs(CDbl(dtAdhocID.Rows(intRow)("ModQty")))
        Else
            lngCurGridStock = CDbl(dtAdhocID.Rows(intRow)("Qty")) - CDbl(dtAdhocID.Rows(intRow)("ModQty"))
        End If

        If Not ds.Tables(0) Is Nothing Then
            If ds.Tables(0).Rows.Count > 0 Then
                If CDbl(ds.Tables(0).Rows(0)("Stock")) <> lngCurGridStock Then
                    txtModQty.Text = ""
                    txtModTo.Text = ""
                    txtCurStock.Text = CDbl(ds.Tables(0).Rows(0)("Stock"))
                    lblQtyError.Text = "Current Stock is different from the Existing Stock Qty"
                    pnlQtyErr.Update()
                Else
                    lblQtyError.Text = ""
                    pnlQtyErr.Update()
                End If
            Else
                'lblQtyError.Text = "Current Stock is different from the Existing Stock Qty"
                'pnlQtyErr.Update()
            End If
        Else
            lblQtyError.Text = "Current Stock is different from the Existing Stock Qty"
            pnlQtyErr.Update()
        End If
        Dim txt_SerialNoType As TextBox = CType(headerRow.FindControl("txt_SerialNoType"), TextBox)

        If txt_SerialNoType.Text <> 0 Then
            sb_SerialAfterRowEdit(intRow)
        End If
        objGridGen.sb_FocusTxt("txt_Qty", ParentObj, usrctrlSecondLevel)
    End Sub

    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessStkMod" + "_" + GID, usrctrThirdLevel)
    End Sub

    Public Sub BeforeColumnEdit(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit

    End Sub

    Public Sub BeforeColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate

    End Sub

    Public Sub BeforeRowAdd(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)


            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)

            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtItemID As HiddenField = CType(headerRow.FindControl("txt_ItemID"), HiddenField)
            Dim DTStkMod As DataTable = CType(HttpContext.Current.Session("SessStkMod" + "_" + GID), DataTable)

            Dim txt_SerialNoType As TextBox = CType(headerRow.FindControl("txt_SerialNoType"), TextBox)

            Dim dr() As DataRow

            'Umai 29-oct-2014 Avoid duplication
            Dim intIndex As Integer
            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If GVIdeaGrid.Rows(intIndex).Cells(3).Text = txtItemID.Value Then
                    Cancel = False
                    lblerrmsg.Text = "Item - Duplication"
                    Exit For
                Else
                    If txt_SerialNoType.Text <> 0 Then
                        sb_SerialBeforeRowAdd(intRow)
                    End If
                End If
            Next


            'dr = DTStkMod.Select("ItemID=" & txtItemID.Value)
            'If (dr.Length >= 1) Then
            '    Cancel = False
            '    lblerrmsg.Text = "Item - Duplication"
            'Else
            '    If txt_SerialNoType.Text <> 0 Then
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
        dt = CType(HttpContext.Current.Session("SessStkMod" + "_" + GID), DataTable)
        If dt.Rows(intRow)("AllowDeletion") = 0 Then
            If CInt(dt.Rows(intRow)("SerialNoType")) <> 0 Then
                sb_SerialBeforeRowDelete(intRow)
            End If
        End If
        If dt.Rows(intRow)("AllowDeletion") = 1 Then
            Cancel = False
        End If
    End Sub

    Public Sub BeforeRowEdit(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Try
            Cancel = True
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim dt As DataTable
            dt = CType(HttpContext.Current.Session("SessStkMod" + "_" + GID), DataTable)
            Dim chkAuthorized As CheckBox = CType(ParentObj.Parent.FindControl("chkAuthorized"), CheckBox)
            If chkAuthorized.Checked = True Then
                If dt.Rows(intRow)("AllowDeletion") = 1 Then
                    Cancel = False
                Else
                    If CInt(dt.Rows(intRow)("SerialNoType")) <> 0 Then
                        sb_SerialBeforeRowEdit(intRow)
                    End If
                End If
            Else
                If CInt(dt.Rows(intRow)("SerialNoType")) <> 0 Then
                    sb_SerialBeforeRowEdit(intRow)
                End If
            End If
            

            objGridGen.sb_FocusTxt("txt_ModQty", ParentObj, usrctrlSecondLevel)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowUpdate(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Cancel = True
        Dim txt_SerialNoType As TextBox = CType(headerRow.FindControl("txt_SerialNoType"), TextBox)
        If txt_SerialNoType.Text <> 0 Then
            sb_SerialBeforeRowUpdate(intRow)
        End If
    End Sub

    Public Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear
        Dim lblQtyError As Label = CType(ParentObj.Parent.FindControl("lblQtyError"), Label)
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim pnlQtyErr As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlQtyErr"), UpdatePanel)
        lblQtyError.Text = ""
        pnlQtyErr.Update()
        sb_SerialControlClear()
        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessStkMod" + "_" + GID, usrctrThirdLevel)
    End Sub

    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Return "SessStkMod" + "_" + GID
    End Function

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)

    End Sub

    Public Sub GridFill() Implements ITIdeaGRIDEvents.GridFill
        Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        btnGridAdd.Style.Add("display", "table-cell")
        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessStkMod" + "_" + GID, usrctrThirdLevel)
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
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        Dim arData As New ArrayList
        Dim arSQL As New ArrayList
        Dim arTblNm As New ArrayList

        dt = CType(HttpContext.Current.Session("SessStkMod" + "_" + GID), DataTable)

        If dt.Rows.Count > 0 Then
            For intI As Integer = 0 To dt.Rows.Count - 1
                strParams = dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strAsOnDate, 1)
                strParams &= dbac.fn_concat("FYear ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                strParams &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dt.Rows(intI)("ItemID"), 1)
                strParams &= dbac.fn_concat("IsBook", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1) 'IsBook = 1 -->Not To consider Re OrderLevel
                strParams &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                strParams &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.STOCKMODIFICATION, 0)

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

    Public Sub sb_SerialAfterGridLoad()
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)
        Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
        Dim dtSerialNO As DataTable = CType(HttpContext.Current.Session("DT_STModifySNoSummary" + "_" + GID), DataTable)
        grdSNOSummary.DataSource = dtSerialNO
        grdSNOSummary.DataBind()
        upnlSNOSummary.Update()

    End Sub

    Public Sub sb_SerialAfterRowEdit(ByVal intRow As Short)
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim HidSerialType As HiddenField = CType(ParentObj.Parent.FindControl("HidSerialType"), HiddenField)
        Dim txt_SerialNoType As TextBox = CType(headerRow.FindControl("txt_SerialNoType"), TextBox)
        Dim pnlHidden As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlHidden"), UpdatePanel)
        ''HidSerialType.Value = txt_SerialNoType.Value
        HidSerialType.Value = txt_SerialNoType.Text
        pnlHidden.Update()
    End Sub

    Public Sub sb_SerialBeforeRowAdd(ByVal intRow As Short)
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim intIndex As Integer
        Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
        Dim dtSnoSummary As New DataTable
        dtSnoSummary = CType(HttpContext.Current.Session("DT_STModifySNoSummary" + "_" + GID), DataTable)
        Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
        Dim dtSerialNo As New DataTable
        Dim dtSerialNo_Minus As New DataTable

        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)

        Dim Hid_SNoType As HiddenField = CType(Me.ParentObj.FindControl("Hid_SNoType"), HiddenField)
        Dim M_grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("M_grdSerialNo"), GridView)
        Dim M_upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("M_upnlSerialNo"), UpdatePanel)

        If Hid_SNoType.Value = 1 Then
            dtSerialNo_Minus = CType(HttpContext.Current.Session("DT_STModificationSerialNo_Minus" + "_" + GID), DataTable)
            If dtSerialNo_Minus.Rows.Count > 0 Then
                For intIndex = 0 To dtSerialNo_Minus.Rows.Count - 1
                    If Val(dtSerialNo_Minus.Rows(intIndex)("Quantity")) > 0 And dtSerialNo_Minus.Rows(intIndex)("SerialNo") <> "" Then
                        dtSnoSummary.ImportRow(dtSerialNo_Minus.Rows(intIndex))
                    End If
                Next
                dtSnoSummary.AcceptChanges()
            End If

            dtSerialNo_Minus.Rows.Clear()
            dtSerialNo_Minus.AcceptChanges()
            'Serial No Row Item
            HttpContext.Current.Session("DT_STModificationSerialNo_Minus" + "_" + GID) = dtSerialNo_Minus
            M_grdSerialNo.DataSource = dtSerialNo_Minus
            M_grdSerialNo.DataBind()
            M_upnlSerialNo.Update()
            'Serial No Summary
            HttpContext.Current.Session("DT_STModifySNoSummary" + "_" + GID) = dtSnoSummary
            grdSNOSummary.DataSource = dtSnoSummary
            grdSNOSummary.DataBind()
            upnlSNOSummary.Update()
        Else
            dtSerialNo = CType(HttpContext.Current.Session("DT_STModificationSerialNo" + "_" + GID), DataTable)
            If dtSerialNo.Rows.Count > 0 Then
                For intIndex = 0 To dtSerialNo.Rows.Count - 1
                    If Val(dtSerialNo.Rows(intIndex)("Quantity")) > 0 And dtSerialNo.Rows(intIndex)("SerialNo") <> "" Then
                        dtSnoSummary.ImportRow(dtSerialNo.Rows(intIndex))
                    End If
                Next
                dtSnoSummary.AcceptChanges()
            End If

            dtSerialNo.Rows.Clear()
            dtSerialNo.AcceptChanges()
            'Serial No Row Item
            HttpContext.Current.Session("DT_STModificationSerialNo" + "_" + GID) = dtSerialNo
            grdSerialNo.DataSource = dtSerialNo
            grdSerialNo.DataBind()
            upnlSerialNo.Update()
            'Serial No Summary
            HttpContext.Current.Session("DT_STModifySNoSummary" + "_" + GID) = dtSnoSummary
            grdSNOSummary.DataSource = dtSnoSummary
            grdSNOSummary.DataBind()
            upnlSNOSummary.Update()
        End If

    End Sub

    Public Sub sb_SerialBeforeRowDelete(ByVal intRow As Short)
        Dim intIndex As Integer
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim dtStkMod As DataTable = CType(HttpContext.Current.Session("SessStkMod" + "_" + GID), DataTable)
        Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
        Dim dtSnoSummary As New DataTable
        dtSnoSummary = CType(HttpContext.Current.Session("DT_STModifySNoSummary" + "_" + GID), DataTable)
        Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
        Dim dtSerialNo As New DataTable

        Dim dtSerialNo_Minus As New DataTable
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)

        Dim Hid_SNoType As HiddenField = CType(Me.ParentObj.FindControl("Hid_SNoType"), HiddenField)
        Dim M_grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("M_grdSerialNo"), GridView)
        Dim M_upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("M_upnlSerialNo"), UpdatePanel)

        'If Hid_SNoType.Value = 1 Then
        '    dtSerialNo_Minus = CType(HttpContext.Current.Session("DT_STModificationSerialNo_Minus"), DataTable)
        '    For intIndex = dtSnoSummary.Rows.Count - 1 To 0 Step -1
        '        If dtSnoSummary.Rows(intIndex)("VoucherLineID") = dtStkMod.Rows(intRow)("SMDetailID") And RepNull(dtSnoSummary.Rows(intIndex)("ItemID")) = RepNull(dtStkMod.Rows(intRow)("ItemId")) Then
        '            If dtSnoSummary.Rows(intIndex)("VoucherSerialID") = 0 Then
        '                dtSnoSummary.Rows(intIndex).Delete()
        '                dtSnoSummary.AcceptChanges()
        '            Else
        '                dtSnoSummary.Rows(intIndex)("ICURRENT_AMD") = "D"
        '                dtSnoSummary.AcceptChanges()
        '            End If
        '        End If
        '    Next
        '    'Serial No Summary
        '    HttpContext.Current.Session("DT_STModifySNoSummary") = dtSnoSummary
        '    grdSNOSummary.DataSource = dtSnoSummary
        '    grdSNOSummary.DataBind()
        '    upnlSNOSummary.Update()
        'Else
        '    dtSerialNo = CType(HttpContext.Current.Session("DT_STModificationSerialNo"), DataTable)
        For intIndex = dtSnoSummary.Rows.Count - 1 To 0 Step -1
            If dtSnoSummary.Rows(intIndex)("VoucherLineID") = dtStkMod.Rows(intRow)("SMDetailID") And RepNull(dtSnoSummary.Rows(intIndex)("ItemID")) = RepNull(dtStkMod.Rows(intRow)("ItemId")) Then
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
        HttpContext.Current.Session("DT_STModifySNoSummary" + "_" + GID) = dtSnoSummary
        grdSNOSummary.DataSource = dtSnoSummary
        grdSNOSummary.DataBind()
        upnlSNOSummary.Update()
        'End If

    End Sub

    Public Sub sb_SerialBeforeRowEdit(ByVal intRow As Short)
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim dtStkMod As DataTable = CType(HttpContext.Current.Session("SessStkMod" + "_" + GID), DataTable)
        Dim hidid As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidid"), HtmlInputHidden)
        Dim HidSerialType As HiddenField = CType(ParentObj.Parent.FindControl("HidSerialType"), HiddenField)
        Dim intIndex As Integer
        Dim dtSerialNo As DataTable

        'dtSerialNo.Rows.Clear()
        'dtSerialNo.AcceptChanges()
        Dim dtSNoSummary As DataTable = CType(HttpContext.Current.Session("DT_STModifySNoSummary" + "_" + GID), DataTable)

        Dim HidAllowedPOQty As HiddenField = CType(ParentObj.Parent.FindControl("HidAllowedPOQty"), HiddenField)
        Dim M_HidAllowedPOQty As HiddenField = CType(ParentObj.Parent.FindControl("M_HidAllowedPOQty"), HiddenField)

        Dim HidSerialFlag As HiddenField = CType(ParentObj.Parent.FindControl("HidSerialFlag"), HiddenField)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim pnlHidden As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlHidden"), UpdatePanel)
        Dim hid_RowEdit As HiddenField = CType(ParentObj.Parent.FindControl("hid_RowEdit"), HiddenField)
        Dim HidPOPack As HiddenField = CType(ParentObj.Parent.FindControl("HidPOPack"), HiddenField)
        Dim dblQuantity As Double

        Dim Hid_SNoType As HiddenField = CType(Me.ParentObj.FindControl("Hid_SNoType"), HiddenField)
        Dim M_grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("M_grdSerialNo"), GridView)
        Dim M_upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("M_upnlSerialNo"), UpdatePanel)

        Dim dtSerialNo_Minus As DataTable

        If Not dtSNoSummary Is Nothing Then
            If dtSNoSummary.Rows.Count > 0 Then
                dtSerialNo_Minus = CType(HttpContext.Current.Session("DT_STModificationSerialNo_Minus" + "_" + GID), DataTable)
                dtSerialNo_Minus.Rows.Clear()
                dtSerialNo_Minus.AcceptChanges()

                dtSerialNo = CType(HttpContext.Current.Session("DT_STModificationSerialNo" + "_" + GID), DataTable)
                dtSerialNo.Rows.Clear()
                dtSerialNo.AcceptChanges()

                For intIndex = 0 To dtSNoSummary.Rows.Count - 1
                    If RepNull(dtSNoSummary.Rows(intIndex)("VoucherLineID")) = RepNull(dtStkMod.Rows(intRow)("SMDetailID")) And RepNull(dtSNoSummary.Rows(intIndex)("ItemID")) = RepNull(dtStkMod.Rows(intRow)("ItemId")) Then
                        Hid_SNoType.Value = dtSNoSummary.Rows(intIndex)("SNO_Type")
                        If Hid_SNoType.Value = 1 Then
                            dtSerialNo_Minus.ImportRow(dtSNoSummary.Rows(intIndex))
                        Else
                            dtSerialNo.ImportRow(dtSNoSummary.Rows(intIndex))
                        End If

                    End If
                Next
                If Hid_SNoType.Value = 1 Then
                    dtSerialNo_Minus.AcceptChanges()
                    For intIndex = 0 To dtSerialNo_Minus.Rows.Count - 1
                        If dtSerialNo_Minus.Rows(intIndex)("ICURRENT_AMD") <> "D" Then
                            dtSerialNo_Minus.Rows(intIndex)("ICURRENT_AMD") = "U"
                            dblQuantity = dblQuantity + dtSerialNo_Minus.Rows(intIndex)("Quantity")
                        End If
                    Next
                    dtSerialNo_Minus.AcceptChanges()
                    HttpContext.Current.Session("DT_STModificationSerialNo_Minus" + "_" + GID) = dtSerialNo_Minus
                    M_HidAllowedPOQty.Value = dblQuantity
                    M_upnlSerialNo.Update()
                    HidSerialFlag.Value = 1
                    M_upnlSerialNo.Update()
                Else
                    dtSerialNo.AcceptChanges()
                    For intIndex = 0 To dtSerialNo.Rows.Count - 1
                        If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") <> "D" Then
                            dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = "U"
                            dblQuantity = dblQuantity + dtSerialNo.Rows(intIndex)("Quantity")
                        End If
                    Next

                    dtSerialNo.AcceptChanges()
                    HttpContext.Current.Session("DT_STModificationSerialNo" + "_" + GID) = dtSerialNo
                    HidAllowedPOQty.Value = dblQuantity
                    upnlSerialNo.Update()
                    HidPOPack.Value = dtSerialNo.Rows.Count

                    'HidPOPack.Value = "3"
                    HidSerialFlag.Value = "1"
                    hid_RowEdit.Value = "1"
                    'pnlHidden.Update()
                    upnlSerialNo.Update()
                End If
            End If
        End If


        'If Not dtSNoSummary Is Nothing Then
        '    If dtSNoSummary.Rows.Count > 0 Then
        '        Hid_SNoType.Value = dtSNoSummary.Rows(intRow)("SNO_Type")

        '        If Hid_SNoType.Value = 1 Then
        '            dtSerialNo_Minus = CType(HttpContext.Current.Session("DT_STModificationSerialNo_Minus"), DataTable)
        '            dtSerialNo_Minus.Rows.Clear()
        '            dtSerialNo_Minus.AcceptChanges()
        '            For intIndex = 0 To dtSNoSummary.Rows.Count - 1
        '                If RepNull(dtSNoSummary.Rows(intIndex)("VoucherLineID")) = RepNull(dtStkMod.Rows(intRow)("SMDetailID")) And RepNull(dtSNoSummary.Rows(intIndex)("ItemID")) = RepNull(dtStkMod.Rows(intRow)("ItemId")) Then
        '                    dtSerialNo_Minus.ImportRow(dtSNoSummary.Rows(intIndex))
        '                End If
        '            Next
        '            dtSerialNo_Minus.AcceptChanges()
        '            For intIndex = 0 To dtSerialNo_Minus.Rows.Count - 1
        '                If dtSerialNo_Minus.Rows(intIndex)("ICURRENT_AMD") <> "D" Then
        '                    dtSerialNo_Minus.Rows(intIndex)("ICURRENT_AMD") = "U"
        '                    dblQuantity = dblQuantity + dtSerialNo_Minus.Rows(intIndex)("Quantity")
        '                End If
        '            Next
        '            dtSerialNo_Minus.AcceptChanges()
        '            HttpContext.Current.Session("DT_STModificationSerialNo_Minus") = dtSerialNo_Minus
        '            M_HidAllowedPOQty.Value = dblQuantity
        '            M_upnlSerialNo.Update()
        '            HidSerialFlag.Value = 1
        '            M_upnlSerialNo.Update()

        '        Else
        '            dtSerialNo = CType(HttpContext.Current.Session("DT_STModificationSerialNo"), DataTable)
        '            dtSerialNo.Rows.Clear()
        '            dtSerialNo.AcceptChanges()
        '            For intIndex = 0 To dtSNoSummary.Rows.Count - 1
        '                If dtSNoSummary.Rows(intIndex)("VoucherLineID") = dtStkMod.Rows(intRow)("SMDetailID") And dtSNoSummary.Rows(intIndex)("ItemID") = dtStkMod.Rows(intRow)("ItemId") Then
        '                    dtSerialNo.ImportRow(dtSNoSummary.Rows(intIndex))
        '                End If
        '            Next
        '            dtSerialNo.AcceptChanges()
        '            For intIndex = 0 To dtSerialNo.Rows.Count - 1
        '                If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") <> "D" Then
        '                    dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = "U"
        '                    dblQuantity = dblQuantity + dtSerialNo.Rows(intIndex)("Quantity")
        '                End If
        '            Next

        '            dtSerialNo.AcceptChanges()
        '            HttpContext.Current.Session("DT_STModificationSerialNo") = dtSerialNo
        '            HidAllowedPOQty.Value = dblQuantity
        '            upnlSerialNo.Update()
        '            HidPOPack.Value = dtSerialNo.Rows.Count

        '            'HidPOPack.Value = "3"
        '            HidSerialFlag.Value = "1"
        '            hid_RowEdit.Value = "1"
        '            'pnlHidden.Update()
        '            upnlSerialNo.Update()
        '        End If

        '    End If
        'End If
    End Sub

    Public Sub sb_SerialBeforeRowUpdate(ByVal intRow As Short)
        Dim intIndex As Integer
        Dim intIndexJ As Integer
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
        Dim dtStkMod As DataTable = CType(HttpContext.Current.Session("SessStkMod" + "_" + GID), DataTable)
        Dim dtSnoSummary As DataTable
        dtSnoSummary = CType(HttpContext.Current.Session("DT_STModifySNoSummary" + "_" + GID), DataTable)
        Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)

        Dim Hid_SNoType As HiddenField = CType(Me.ParentObj.FindControl("Hid_SNoType"), HiddenField)
        Dim M_grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("M_grdSerialNo"), GridView)
        Dim M_upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("M_upnlSerialNo"), UpdatePanel)
        Dim dtSerialNo_Minus As New DataTable

        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)

        If Hid_SNoType.Value = 1 Then
            dtSerialNo_Minus = CType(HttpContext.Current.Session("DT_STModificationSerialNo_Minus" + "_" + GID), DataTable)

            If dtSerialNo_Minus.Rows.Count > 0 Then

                For intIndexJ = 0 To dtSnoSummary.Rows.Count - 1
                    For intIndex = 0 To dtSerialNo_Minus.Rows.Count - 1
                        If dtSerialNo_Minus.Rows(intIndex)("ICURRENT_AMD") <> "I" Then
                            If dtSnoSummary.Rows(intIndexJ)("VoucherSerialID") > 0 Then
                                If dtSnoSummary.Rows(intIndexJ)("VoucherSerialID") = dtSerialNo_Minus.Rows(intIndex)("VoucherSerialID") Then
                                    dtSnoSummary.Rows(intIndexJ)("SerialNo") = dtSerialNo_Minus.Rows(intIndex)("SerialNo")
                                    dtSnoSummary.Rows(intIndexJ)("Quantity") = dtSerialNo_Minus.Rows(intIndex)("Quantity")
                                    dtSnoSummary.Rows(intIndexJ)("ICURRENT_AMD") = dtSerialNo_Minus.Rows(intIndex)("ICURRENT_AMD")
                                End If
                            Else
                                If dtSnoSummary.Rows(intIndexJ)("VoucherLineID") = dtSerialNo_Minus.Rows(intIndex)("VoucherLineID") And dtSnoSummary.Rows(intIndexJ)("SerialNo") = dtSerialNo_Minus.Rows(intIndex)("SerialNo") And dtSnoSummary.Rows(intIndexJ)("ItemID") = dtSerialNo_Minus.Rows(intIndex)("ItemID") Then
                                    dtSnoSummary.Rows(intIndexJ)("SerialNo") = dtSerialNo_Minus.Rows(intIndex)("SerialNo")
                                    dtSnoSummary.Rows(intIndexJ)("Quantity") = dtSerialNo_Minus.Rows(intIndex)("Quantity")
                                    dtSnoSummary.Rows(intIndexJ)("ICURRENT_AMD") = dtSerialNo_Minus.Rows(intIndex)("ICURRENT_AMD")
                                End If
                            End If
                        End If
                    Next
                Next

                For intIndex = 0 To dtSerialNo_Minus.Rows.Count - 1
                    ''If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = "I" Then
                    ''    dtSnoSummary.ImportRow(dtSerialNo.Rows(intIndex))
                    ''End If
                    If dtSerialNo_Minus.Rows(intIndex)("ICURRENT_AMD") = "I" Then
                        If Val(dtSerialNo_Minus.Rows(intIndex)("Quantity")) > 0 And dtSerialNo_Minus.Rows(intIndex)("SerialNo") <> "" And RepNull(dtSerialNo_Minus.Rows(intIndex)("ItemID")) = RepNull(dtStkMod.Rows(intRow)("ItemId")) Then
                            dtSnoSummary.ImportRow(dtSerialNo_Minus.Rows(intIndex))
                            dtSnoSummary.AcceptChanges()
                        End If
                    End If
                Next
                dtSnoSummary.AcceptChanges()
            End If
            dtSerialNo_Minus.Rows.Clear()
            dtSerialNo_Minus.AcceptChanges()
            'Serial No Row Item
            HttpContext.Current.Session("DT_STModificationSerialNo_Minus" + "_" + GID) = dtSerialNo_Minus
            M_grdSerialNo.DataSource = dtSerialNo_Minus
            M_grdSerialNo.DataBind()
            M_upnlSerialNo.Update()

            'Serial No Summary
            If Not HttpContext.Current.Session("STModificationSummaryDelFlag" + "_" + GID) Is Nothing Then

                Dim strDelID As String = ""
                If Not HttpContext.Current.Session("DT_STModificationSerialNoID" + "_" + GID) Is Nothing Then
                    strDelID = HttpContext.Current.Session("DT_STModificationSerialNoID" + "_" + GID)
                End If

                Dim strDel As String = HttpContext.Current.Session("STModificationSummaryDelFlag" + "_" + GID)
                Dim strDelSummaryFlag() As String
                If strDel <> "" Then
                    strDelSummaryFlag = strDel.Split(",")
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
                                    HttpContext.Current.Session("DT_STModificationSerialNoID" + "_" + GID) = strDelID
                                End If

                                dtSnoSummary.Rows(inti).Delete()
                                dtSnoSummary.AcceptChanges()
                                Exit For
                            End If
                        Next
                    Next
                    dtSnoSummary.AcceptChanges()
                End If
            End If
            HttpContext.Current.Session("STModificationSummaryDelFlag" + "_" + GID) = Nothing
            HttpContext.Current.Session("DT_STModifySNoSummary" + "_" + GID) = dtSnoSummary
            grdSNOSummary.DataSource = dtSnoSummary
            grdSNOSummary.DataBind()
            upnlSNOSummary.Update()

        Else
            Dim dtSerialNo As New DataTable
            dtSerialNo = CType(HttpContext.Current.Session("DT_STModificationSerialNo" + "_" + GID), DataTable)
            If dtSerialNo.Rows.Count > 0 Then
                For intIndexJ = 0 To dtSnoSummary.Rows.Count - 1
                    For intIndex = 0 To dtSerialNo.Rows.Count - 1
                        If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") <> "I" Then
                            If dtSnoSummary.Rows(intIndexJ)("VoucherSerialID") > 0 Then
                                If dtSnoSummary.Rows(intIndexJ)("VoucherSerialID") = dtSerialNo.Rows(intIndex)("VoucherSerialID") Then
                                    dtSnoSummary.Rows(intIndexJ)("VoucherLineID") = dtSerialNo.Rows(intIndex)("VoucherLineID")
                                    dtSnoSummary.Rows(intIndexJ)("SerialNo") = dtSerialNo.Rows(intIndex)("SerialNo")
                                    dtSnoSummary.Rows(intIndexJ)("Quantity") = dtSerialNo.Rows(intIndex)("Quantity")
                                    dtSnoSummary.Rows(intIndexJ)("ICURRENT_AMD") = dtSerialNo.Rows(intIndex)("ICURRENT_AMD")
                                End If
                            Else
                                If dtSnoSummary.Rows(intIndexJ)("VoucherLineID") = dtSerialNo.Rows(intIndex)("VoucherLineID") And dtSnoSummary.Rows(intIndexJ)("SerialNo") = dtSerialNo.Rows(intIndex)("SerialNo") And dtSnoSummary.Rows(intIndexJ)("ItemID") = dtSerialNo.Rows(intIndex)("ItemID") Then
                                    dtSnoSummary.Rows(intIndexJ)("SerialNo") = dtSerialNo.Rows(intIndex)("SerialNo")
                                    dtSnoSummary.Rows(intIndexJ)("Quantity") = dtSerialNo.Rows(intIndex)("Quantity")
                                    dtSnoSummary.Rows(intIndexJ)("ICURRENT_AMD") = dtSerialNo.Rows(intIndex)("ICURRENT_AMD")
                                End If
                            End If
                        End If
                    Next
                Next

                For intIndex = 0 To dtSerialNo.Rows.Count - 1
                    ' ''If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = "I" Then
                    ' ''    dtSnoSummary.ImportRow(dtSerialNo.Rows(intIndex))
                    ' ''End If
                    If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = "I" Then
                        If Val(dtSerialNo.Rows(intIndex)("Quantity")) > 0 And dtSerialNo.Rows(intIndex)("SerialNo") <> "" And RepNull(dtSerialNo.Rows(intIndex)("ItemID")) = RepNull(dtStkMod.Rows(intRow)("ItemId")) Then
                            dtSnoSummary.ImportRow(dtSerialNo.Rows(intIndex))
                            dtSnoSummary.AcceptChanges()
                        End If
                    End If
                Next
                dtSnoSummary.AcceptChanges()
            End If
            dtSerialNo.Rows.Clear()
            dtSerialNo.AcceptChanges()
            'Serial No Row Item
            HttpContext.Current.Session("DT_STModificationSerialNo" + "_" + GID) = dtSerialNo
            grdSerialNo.DataSource = dtSerialNo
            grdSerialNo.DataBind()
            upnlSerialNo.Update()
            'Serial No Summary
            If Not HttpContext.Current.Session("STModificationSummaryDelFlag" + "_" + GID) Is Nothing Then

                Dim strDelID As String = ""
                If Not HttpContext.Current.Session("DT_STModificationSerialNoID" + "_" + GID) Is Nothing Then
                    strDelID = HttpContext.Current.Session("DT_STModificationSerialNoID" + "_" + GID)
                End If

                Dim strDel As String = HttpContext.Current.Session("STModificationSummaryDelFlag" + "_" + GID)
                Dim strDelSummaryFlag() As String = strDel.Split(",")

                Dim inti, intJ, intk As Integer
                intk = dtSnoSummary.Rows.Count - 1
                For inti = intk To 0 Step -1
                    For intJ = 0 To strDelSummaryFlag.Length - 1
                        ' ''If Trim(dtSnoSummary.Rows(inti)("SerialNo")) = Trim(strDelSummaryFlag(intJ)) Then
                        If Trim(dtSnoSummary.Rows(inti)("SerialNo")) = Trim(strDelSummaryFlag(intJ)) And dtSnoSummary.Rows(inti)("ItemID") = dtStkMod.Rows(intRow)("ItemId") Then

                            If dtSnoSummary.Rows(inti)("VoucherSerialID") <> 0 Then
                                If strDelID = "" Then
                                    strDelID = CType(dtSnoSummary.Rows(inti)("HSerialID"), String)
                                Else
                                    strDelID &= "," & CType(dtSnoSummary.Rows(inti)("HSerialID"), String)
                                End If
                                HttpContext.Current.Session("DT_STModificationSerialNoID" + "_" + GID) = strDelID
                            End If

                            dtSnoSummary.Rows(inti).Delete()
                            Exit For
                        End If
                    Next
                Next
                dtSnoSummary.AcceptChanges()
            End If

            HttpContext.Current.Session("STModificationSummaryDelFlag" + "_" + GID) = Nothing
            HttpContext.Current.Session("DT_STModifySNoSummary" + "_" + GID) = dtSnoSummary
            grdSNOSummary.DataSource = dtSnoSummary
            grdSNOSummary.DataBind()
            upnlSNOSummary.Update()
        End If
    End Sub

    Public Sub sb_SerialControlClear()
        Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
        Dim M_grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("M_grdSerialNo"), GridView)
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim dtSerialNo As New DataTable
        Dim dtSerialNo_Minus As New DataTable
        dtSerialNo = CType(HttpContext.Current.Session("DT_STModificationSerialNo" + "_" + GID), DataTable)
        dtSerialNo_Minus = CType(HttpContext.Current.Session("DT_STModificationSerialNo_Minus" + "_" + GID), DataTable)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim M_upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("M_upnlSerialNo"), UpdatePanel)
        Dim pnlSerialNo As Panel = CType(ParentObj.Parent.FindControl("pnlSerialNo"), Panel)
        Dim M_pnlSerialNo As Panel = CType(ParentObj.Parent.FindControl("M_pnlSerialNo"), Panel)

        If Not dtSerialNo Is Nothing Then
            dtSerialNo.Rows.Clear()
            dtSerialNo.AcceptChanges()
            HttpContext.Current.Session("DT_STModificationSerialNo" + "_" + GID) = dtSerialNo
            grdSerialNo.DataSource = dtSerialNo
            grdSerialNo.DataBind()
            pnlSerialNo.Style.Add("display", "none")
            upnlSerialNo.Update()
        End If

        If Not dtSerialNo_Minus Is Nothing Then
            dtSerialNo_Minus.Rows.Clear()
            dtSerialNo_Minus.AcceptChanges()
            HttpContext.Current.Session("DT_STModificationSerialNo_Minus" + "_" + GID) = dtSerialNo_Minus
            M_grdSerialNo.DataSource = dtSerialNo_Minus
            M_grdSerialNo.DataBind()
            M_pnlSerialNo.Style.Add("display", "none")
            M_upnlSerialNo.Update()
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
End Class
