Imports Microsoft.VisualBasic
Imports System.Data
Public Class DCPurchaseReturn
    Implements ITIdeaGRIDEvents
    Dim dbac As New DBAccess.DBAccess
    Dim ParentObj As System.Web.UI.Control
    Dim ds As DataSet = New DataSet()
    Dim strparam As String = ""
    Dim intRow As Int16
    Dim lblerrmsg As New Label
    Dim objSL As Object
    Dim lblerrmsg1 As Label
    Dim usrctrThirdLevel As New UserControl
    Dim usrctrlSecondLevel As New usrctrl_IdeaGridVer21
    Dim objGridGen As New GridGen

    Function fn_GetItems(ByVal strSQL As String, ByVal strParamNm As String, ByVal strParamVal As String) As DataTable
        Try
            Dim dbac As New DBAccess.DBAccess
            Dim ds As DataSet = New DataSet()
            ds = dbac.fn_sp_DataSet(strSQL, dbac.fn_concat(strParamNm, DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strParamVal, 0))
            If Not ds Is Nothing Then
                Return ds.Tables(0)
            Else
                Return Nothing
            End If
        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    Sub sb_AferRowAdd(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label, ByVal cboAgainst As DropDownList)

    End Sub

    Public Sub BeforeRowEdit(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Dim usrAMDVC As UserControl
        usrAMDVC = Me.ParentObj.FindControl("AMDVC")
        Dim hidRightsRate As HiddenField = usrAMDVC.FindControl("hid_Rate")
        Dim hidRightsQty As HiddenField = usrAMDVC.FindControl("hid_Qty")
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        'Dim ddDCPurItemPurDetailId1 As DropDownList
        'Dim hid_SupplierID As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidSid"), HtmlInputHidden)
        'Dim hidid As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidid"), HtmlInputHidden)

        'ddDCPurItemPurDetailId1 = CType(headerRow.FindControl("dd_DCPurItem_PurDetailId"), DropDownList)
        'ddDCPurItemPurDetailId1.Items.Clear()

        'Dim dtDCret As DataTable = CType(HttpContext.Current.Session("SessPurReturn"), DataTable)

        'strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtDCret.Rows(intRow)("DCPurchaseNo"), 1)
        'strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
        'strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
        'strparam &= dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_SupplierID.Value, 1)
        'strparam &= dbac.fn_concat("DCPurchaseReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidid.Value, 0)
        'ds = dbac.fn_sp_DataSetTblNm("sp_00376_S_DCPurReturnItems", strparam, "DCPRetItems")
        Dim txt_Rate As TextBox
        Dim txt_Qty As TextBox
        txt_Rate = CType(headerRow.FindControl("txt_Rate"), TextBox)
        txt_Qty = CType(headerRow.FindControl("txt_Qty"), TextBox)
        If (hidRightsRate.Value.ToLower = "y") Then
            ' txt_Rate.Attributes.Remove("disabled")
            objGridGen.sb_FocusTxt("txt_Rate", ParentObj, usrctrlSecondLevel)
        Else
            'txt_Rate.Attributes.Add("disabled", True)
            'txt_Rate.CssClass = "txtbox_bold"
            objGridGen.sb_FocusTxt("txt_Qty", ParentObj, usrctrlSecondLevel)
        End If

        Dim dtDCPurRet As DataTable = CType(HttpContext.Current.Session("SessPurReturn" & "_" & GID), DataTable)
        If RepNull(dtDCPurRet.Rows(intRow)("SerialNoType")) <> "0" Then
            sb_SerialBeforeRowEdit(intRow)
        End If

        Dim pnlSerialNo As Panel = CType(ParentObj.Parent.FindControl("pnlSerialNo"), Panel)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        pnlSerialNo.Style.Add("Display", "None")
        upnlSerialNo.Update()

        'If Not ds Is Nothing Then
        '    If ds.Tables(0).Rows.Count > 0 Then
        '        ddDCPurItemPurDetailId1.Items.Clear()
        '        dbac.sb_SelectInAssign(ddDCPurItemPurDetailId1, "itemcode", "DCPurchaseDetailID", ds.Tables("DCPRetItems"))
        '        dbac.sb_SelectIn_AddList(ddDCPurItemPurDetailId1, dtDCret.Rows(intRow)("DCPurItem_PurDetailId"), dtDCret.Rows(intRow)("DCPurItem_PurDetailId_id"))
        '    Else
        '        dbac.sb_SelectIn_AddList(ddDCPurItemPurDetailId1, dtDCret.Rows(intRow)("DCPurItem_PurDetailId"), dtDCret.Rows(intRow)("DCPurItem_PurDetailId_id"))
        '    End If
        'Else
        '    dbac.sb_SelectIn_AddList(ddDCPurItemPurDetailId1, dtDCret.Rows(intRow)("DCPurItem_PurDetailId"), dtDCret.Rows(intRow)("DCPurItem_PurDetailId_id"))
        'End If
        '    If (HttpContext.Current.Request.QueryString("id") <> "0" And HttpContext.Current.Session("Dcpurretflag") <> Nothing) Then

        '    End If
    End Sub

    Sub sb_AferGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Dim strparam As String
        Dim ds As New DataSet
        Dim intIndex As Integer
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim dbac As New DBAccess.DBAccess

            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
            txtqty.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
            txt_Rate.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            Dim btn_Item As Button = CType(headerRow.FindControl("btn_item"), Button)

            'Dim StockPointID As DropDownList = CType(ParentObj.Parent.FindControl("cboStockPoint"), DropDownList)
            'Dim AsOnDate As TextBox = CType(ParentObj.Parent.FindControl("txtreqdt"), TextBox)

            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()

            Dim dtDCPurRetSNo As New DataTable
            Dim dt As DataTable
            dt = CType(HttpContext.Current.Session("SessPurReturn" & "_" & GID), DataTable)
            If (HttpContext.Current.Request.QueryString("id") <> "0" And HttpContext.Current.Request.QueryString("id") <> Nothing) Then
                If (HttpContext.Current.Session("Dcpurretflag") <> Nothing) Then
                    '  Dim ds As New DataSet
                    strparam = dbac.fn_concat("DCPurchaseReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Request.QueryString("id"), 1)
                    strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 0)
                    ds = dbac.fn_sp_DataSetTblNm("SP_00373_S_MTPurret", strparam, "PurReturn")
                    dt = ds.Tables("PurReturn1")
                    dtDCPurRetSNo = ds.Tables("PurReturn2")
                    HttpContext.Current.Session("SessPurReturn" & "_" & GID) = dt
                    GVIdeaGrid.DataSource = HttpContext.Current.Session("SessPurReturn" & "_" & GID)
                    usrctrlSecondLevel.GridViewDataBind("SessPurReturn" & "_" & GID)
                    objGridGen.sbSelectMaxUomScale("SessPurReturn" & "_" & GID, usrctrThirdLevel)

                    If dtDCPurRetSNo.Rows.Count > 0 Then
                        HttpContext.Current.Session("DT_DCPurRetSNoSummary" & "_" & GID) = dtDCPurRetSNo
                        sb_SerialAfterGridLoad()
                    End If
                End If

                ' Allow Delete Checking
                'If dt.Rows.Count > 0 Then
                '    Dim dsAllowDel As DataSet
                '    Dim astrData As New ArrayList
                '    Dim astrSql As New ArrayList
                '    Dim astrNme As New ArrayList

                '    strparam = ""
                '    For intIndex = 0 To dt.Rows.Count - 1
                '        strParam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                '        strParam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, StockPointID.SelectedValue, 1)
                '        strParam &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, AsOnDate.Text, 1)
                '        strParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                '        strParam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                '        strParam &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(intIndex)("itemID"), 0)
                '        astrData.Add(strParam)
                '        astrSql.Add("sp_00841_S_Stock")
                '        astrNme.Add("Stock" & CInt(intIndex))
                '    Next
                '    dsAllowDel = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                '    For intIndex = 0 To dt.Rows.Count - 1
                '        If dt.Rows(intIndex)("Qty") > dsAllowDel.Tables("stock" & CInt(intIndex)).Rows(0)("Stock") Then
                '            dt.Rows(intIndex)("AllowDeletion") = "1"
                '        End If
                '    Next
                '    dt.AcceptChanges()
                'End If

            End If

            'Dim bolAllowDelete As Boolean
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
            If (HttpContext.Current.Request.QueryString("id") <> "0" And HttpContext.Current.Session("Dcpurretflag") <> Nothing And HttpContext.Current.Request.QueryString("id") <> Nothing) Then
                objGridGen.sb_FocusDDL("txt_DCPurchaseNo", ParentObj, usrctrlSecondLevel)
            End If
            HideCol()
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
            Dim lblerrmsg1 As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)

            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtitemid As HiddenField = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
            Dim txt_DCPurchaseID As HiddenField = CType(headerRow.FindControl("txt_DCPurchaseID"), HiddenField)
            Dim txtSno As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_DCPurchaseNo"), Usr_Ctrl_SearchListVer2)
            Dim txt_PORefNO As TextBox = CType(headerRow.FindControl("txt_PORef"), TextBox)

            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim dt As DataTable = CType(HttpContext.Current.Session("SessPurReturn" & "_" & GID), DataTable)
            Dim dritem() As DataRow
            Dim drsno() As DataRow
            Dim lbl As New Label
            Dim inti As Int16

            Dim txt_DetailId As HiddenField = CType(headerRow.FindControl("txt_DetailId"), HiddenField)


            'Umai 27-Oct-2014
            Dim intIndex As Integer
            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                'If txt_PORefNO.Text = "" And txt_PORefNO.Text = "0" Then
                If GVIdeaGrid.Rows(intIndex).Cells(5).Text = txt_DetailId.Value Then
                    Cancel = False
                    lblerrmsg1.Text = "Item - Duplication"
                    Exit For
                Else
                    Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
                    If txt_SerialNoType.Value <> 0 Then
                        sb_SerialBeforeRowAdd(intRow)
                    End If
                End If
                'Else
                '    If GVIdeaGrid.Rows(intIndex).Cells(5).Text = txt_DetailId.Value And GVIdeaGrid.Rows(intIndex).Cells(3).Text = txt_PORefNO.Text Then
                '        Cancel = False
                '        lblerrmsg1.Text = "Item - Duplication"
                '        Exit For
                '    Else
                '        Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
                '        If txt_SerialNoType.Value <> 0 Then
                '            sb_SerialBeforeRowAdd(intRow)
                '        End If
                '    End If
                'End If
            Next

            'If dt.Rows.Count > 0 Then
            '    For inti = 0 To dt.Rows.Count - 1
            '        If dt.Rows.Count > 0 Then
            '            'dritem = dt.Select("ItemId=" & txtitemid.Value)
            '            If txt_PORefNO.Text = "" And txt_PORefNO.Text = "0" Then
            '                drsno = dt.Select("DCPurchaseID=" & txt_DCPurchaseID.Value & " and  ItemId=" & txtitemid.Value)
            '            Else
            '                drsno = dt.Select("DCPurchaseID=" & txt_DCPurchaseID.Value & " and  ItemId=" & txtitemid.Value & " AND PORef=" & txt_PORefNO.Text)
            '            End If
            '            If (drsno.Length >= 1) Then
            '                Cancel = False
            '                lblerrmsg1.Text = "Item - Duplication"
            '                Exit For
            '            Else
            '                Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
            '                If txt_SerialNoType.Value <> 0 Then
            '                    sb_SerialBeforeRowAdd(intRow)
            '                End If
            '            End If
            '        Else
            '            Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
            '            If txt_SerialNoType.Value <> 0 Then
            '                sb_SerialBeforeRowAdd(intRow)
            '            End If
            '        End If
            '    Next
            'Else
            '    Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
            '    If txt_SerialNoType.Value <> 0 Then
            '        sb_SerialBeforeRowAdd(intRow)
            '    End If
            'End If
            
        Catch ex As Exception
            ' lbl.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate

    End Sub

    Public Sub AfterRowAdd(ByVal intRowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowAdd
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        HideCol()
        objGridGen.sb_FocusDDL("txt_DCPurchaseNo", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessPurReturn" & "_" & GID, usrctrThirdLevel)

    End Sub

    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        HideCol()
        objGridGen.sb_FocusDDL("txt_DCPurchaseNo", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessPurReturn" & "_" & GID, usrctrThirdLevel)

    End Sub

    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit
        Try
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            Dim lblerrmsg1 As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            HideCol()
            Dim txt_uomid As HiddenField = CType(headerRow.FindControl("txt_uomid"), HiddenField)
            Dim txt_Baseuomid As HiddenField = CType(headerRow.FindControl("txt_BaseUomId"), HiddenField)

            If txt_uomid.Value = txt_Baseuomid.Value Then
                headerRow.Cells(headerRow.Cells.Count - 8).Enabled = False
                GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 8).Enabled = False
            Else
                headerRow.Cells(headerRow.Cells.Count - 8).Enabled = True
                GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 8).Enabled = True
            End If
            Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)

            If txt_SerialNoType.Value <> 0 Then
                sb_SerialAfterRowEdit(intRow)
            End If
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        objGridGen.sb_FocusDDL("txt_DCPurchaseNo", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessPurReturn" & "_" & GID, usrctrThirdLevel)

    End Sub

    Public Sub BeforeColumnEdit(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit

    End Sub

    Public Sub BeforeColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate

    End Sub

    Public Sub BeforeRowDelete(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim dtDC As DataTable = CType(HttpContext.Current.Session("SessPurReturn" & "_" & GID), DataTable)
            Dim cbostock As DropDownList = CType(ParentObj.Parent.FindControl("cboStockPoint"), DropDownList)
            Dim hiddate As HtmlInputHidden = CType(ParentObj.Parent.FindControl("HidDate"), HtmlInputHidden)
            If Not IsDBNull(dtDC.Rows(intRow)("AllowDeletion")) Then
                If dtDC.Rows(intRow)("AllowDeletion") = 0 Then
                    Cancel = True

                    If CInt(dtDC.Rows(intRow)("SerialNoType")) <> 0 Then
                        sb_SerialBeforeRowDelete(intRow)
                    End If

                Else
                    Cancel = False
                End If
            End If

            'Dim ArParam, ArSQL, ArTblNm As New ArrayList
            'strparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            'strparam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbostock.SelectedItem.Value, 1)
            'strparam &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, hiddate.Value, 1)
            'strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 0)
            'ArParam.Add(strparam)
            'ArSQL.Add("sp_00841_S_Stock")
            'ArTblNm.Add("Stock")
            'ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            'If Not IsDBNull(dtDC.Rows(intRow)("AllowDeletion")) Then
            '    If dtDC.Rows(intRow)("AllowDeletion") = 0 Then
            '        If ds.Tables("Stock").Rows(intRow)("Stock") < dtDC.Rows(intRow)("Qty") Then
            '            Cancel = True
            '            If CInt(dtDC.Rows(intRow)("SerialNoType")) <> 0 Then
            '                sb_SerialBeforeRowDelete(intRow)
            '            End If
            '        Else
            '            Cancel = False
            '        End If
            '    Else
            '        Cancel = False
            '    End If
            'End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowUpdate(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
            If txt_SerialNoType.Value <> 0 Then
                sb_SerialBeforeRowUpdate(intRow)
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear
        HideCol()
        objGridGen.sb_FocusDDL("txt_DCPurchaseNo", ParentObj, usrctrlSecondLevel)
        sb_SerialControlClear()
    End Sub

    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        Return "SessPurReturn" & "_" & GID
    End Function

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
    End Sub

    Public Sub GridFill() Implements ITIdeaGRIDEvents.GridFill
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        HideCol()
        '  objGridGen.sb_FocusTxt("txt_NO", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessPurReturn" & "_" & GID, usrctrThirdLevel)

        objGridGen.sb_FocusDDL("txt_DCPurchaseNo", ParentObj, usrctrlSecondLevel)

    End Sub

    Public Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown

    End Sub

    Public Sub sb_LoadItems(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label, ByVal hid_SupplierID As HtmlInputHidden, ByVal txtChangeIndex As TextBox, ByVal hidid As HtmlInputHidden, ByVal AMDVC As UserControl)
        Try
            'Dim txt_DCPurchaseNo As Usr_Ctrl_SearchListVer2
            'Dim txt_DcPurchaseId As HiddenField
            'Dim txt_Itemid As HiddenField
            'Dim txt_Item As TextBox
            'Dim txt_Rate As TextBox
            'Dim txt_uom As TextBox
            'Dim txt_uomid As HiddenField
            'Dim txt_Amount As TextBox
            'Dim txt_Qty As TextBox

            ''  Dim txtPartnumber As TextBox
            'Dim txtUOMScale As HiddenField
            'Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            'txt_DCPurchaseNo = CType(headerRow.FindControl("txt_DCPurchaseNo"), Usr_Ctrl_SearchListVer2)
            'txt_DcPurchaseId = CType(headerRow.FindControl("txt_DCPurchaseID"), HiddenField)
            'txt_Item = CType(headerRow.FindControl("txt_Item"), TextBox)
            'txt_Itemid = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
            'txt_Rate = CType(headerRow.FindControl("txt_Rate"), TextBox)
            'txt_uom = CType(headerRow.FindControl("txt_uom"), TextBox)
            'txt_uomid = CType(headerRow.FindControl("txt_uomid"), HiddenField)
            'txt_Qty = CType(headerRow.FindControl("txt_Qty"), TextBox)
            'txt_Amount = CType(headerRow.FindControl("txt_amount"), TextBox)
            ''     txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)


            'txtUOMScale = CType(headerRow.FindControl("txt_UOMScale"), HiddenField)
            'Dim txtDCPurchaseNo As Usr_Ctrl_SearchListVer2
            'Dim txtDCPurDetailId As HiddenField
            'Dim ddDCPurItemPurDetailId As DropDownList

            'txtDCPurchaseNo = CType(headerRow.FindControl("txt_DCPurchaseNo"), Usr_Ctrl_SearchListVer2)
            ''  ddDCPurItemPurDetailId = CType(headerRow.FindControl("dd_DCPurItem_PurDetailId"), DropDownList)
            'txtDCPurDetailId = CType(headerRow.FindControl("txt_DetailId"), HiddenField)

            'If (txtChangeIndex.Text = "1") Then
            '    Dim ds As New DataSet
            '    Dim strparam As String
            '    Dim strdata As String
            '    Dim strsplit() As String
            '    strdata = txt_DCPurchaseNo.UsrCtrlText
            '    strsplit = strdata.Split("/")
            '    strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(0), 1)
            '    strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            '    If InStr(txt_DCPurchaseNo.UsrCtrlText, "/") Then
            '        strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(1), 1)
            '    Else
            '        strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
            '    End If
            '    strparam &= dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_SupplierID.Value, 1)
            '    strparam &= dbac.fn_concat("DCPurchaseReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidid.Value, 0)
            '    ds = dbac.fn_sp_DataSetTblNm("sp_00376_S_DCPurReturnItems", strparam, "DCPRetItems")
            '    txtChangeIndex.Text = "-1"
            '    'If Not ds Is Nothing Then
            '    '    'dbac.sb_SelectInAssign(ddDCPurItemPurDetailId, "Name", "DCPurchaseDetailID", ds.Tables("DCPRetItems"))
            '    '    'Bharathi 
            '    '    dbac.sb_SelectInAssign(ddDCPurItemPurDetailId, "itemcode", "DCPurchaseDetailID", ds.Tables("DCPRetItems"))
            '    '    'Bharathi 
            '    '    If (ds.Tables(0).Rows.Count > 0) Then
            '    '        Dim hidDcPurID As HiddenField = CType(headerRow.FindControl("txt_DCPurchaseID"), HiddenField)
            '    '        'hidDcPurID.Value = ds.Tables(0).Rows(0)("DCPurchaseID")
            '    '        ddDCPurItemPurDetailId.Attributes.Remove("disabled")
            '    '        ddDCPurItemPurDetailId.Focus()
            '    '        '  txtPartnumber.Attributes.Add("disabled", True)
            '    '    End If
            '    '    If ds.Tables(0).Rows.Count = 1 Then
            '    '        dbac.sb_SelectInList(ddDCPurItemPurDetailId, ds.Tables(0).Rows(0)("DCPurchaseDetailID"))
            '    '        '' ddDCPurItemPurDetailId.Attributes.Add("onclick", "fnSelectItem(2);")
            '    '        'txtChangeIndex.Text = "2"
            '    '    End If

            '    'End If
            'End If


        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol
        Try
            Dim inti As Integer
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim hidMultiUomController As HiddenField = CType(Me.ParentObj.FindControl("hidMultiUomController"), HiddenField)

            If hidMultiUomController.Value = "0" Then
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 9).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 9).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 9).FooterStyle.CssClass = "hiddencol"

                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).FooterStyle.CssClass = "hiddencol"

                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 7).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 7).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 7).FooterStyle.CssClass = "hiddencol"

            Else

                'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 9).HeaderStyle.CssClass = "viscol"
                'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 9).ItemStyle.CssClass = "viscol"
                'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 9).FooterStyle.CssClass = "viscol"

                'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).HeaderStyle.CssClass = "viscol"
                'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).ItemStyle.CssClass = "viscol"
                'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).FooterStyle.CssClass = "viscol"

                'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 7).HeaderStyle.CssClass = "viscol"
                'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 7).ItemStyle.CssClass = "viscol"
                'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 7).FooterStyle.CssClass = "viscol"

            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub
    'SerialNo Handle 
    Public Sub sb_SerialAfterGridLoad()
        Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)
        Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        Dim dtSerialNO As DataTable = CType(HttpContext.Current.Session("DT_DCPurRetSNoSummary" & "_" & GID), DataTable)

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
            Dim intIndex As Integer
            Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
            Dim dtSnoSummary As New DataTable
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            dtSnoSummary = CType(HttpContext.Current.Session("DT_DCPurRetSNoSummary" & "_" & GID), DataTable)
            Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
            Dim dtSerialNo As New DataTable
            dtSerialNo = CType(HttpContext.Current.Session("DT_DCPurRetSerialNo" & "_" & GID), DataTable)
            Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
            Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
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
            HttpContext.Current.Session("DT_DCPurRetSerialNo" & "_" & GID) = dtSerialNo
            grdSerialNo.DataSource = dtSerialNo
            grdSerialNo.DataBind()
            upnlSerialNo.Update()
            'Serial No Summary
            HttpContext.Current.Session("DT_DCPurRetSNoSummary" & "_" & GID) = dtSnoSummary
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

        Dim dtDC As DataTable = CType(HttpContext.Current.Session("SessPurReturn" & "_" & GID), DataTable)
        Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
        Dim dtSnoSummary As New DataTable
        dtSnoSummary = CType(HttpContext.Current.Session("DT_DCPurRetSNoSummary" & "_" & GID), DataTable)
        Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
        Dim dtSerialNo As New DataTable
        dtSerialNo = CType(HttpContext.Current.Session("DT_DCPurRetSerialNo" & "_" & GID), DataTable)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)

        For intIndex = dtSnoSummary.Rows.Count - 1 To 0 Step -1
            If dtSnoSummary.Rows(intIndex)("VoucherDetailID") = dtDC.Rows(intRow)("DCPurItem_PurDetailId_id") Then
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
        HttpContext.Current.Session("DT_DCPurRetSNoSummary" & "_" & GID) = dtSnoSummary
        grdSNOSummary.DataSource = dtSnoSummary
        grdSNOSummary.DataBind()
        upnlSNOSummary.Update()
    End Sub

    Public Sub sb_SerialBeforeRowEdit(ByVal intRow As Short)
        Dim dtDCPurRet As DataTable
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        dtDCPurRet = CType(HttpContext.Current.Session("SessPurReturn" & "_" & GID), DataTable)
        Dim hidid As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidid"), HtmlInputHidden)
        Dim HidSerialType As HiddenField = CType(ParentObj.Parent.FindControl("HidSerialType"), HiddenField)
        Dim intIndex As Integer
        Dim dtSerialNo As DataTable = CType(HttpContext.Current.Session("DT_DCPurRetSerialNo" & "_" & GID), DataTable)
        dtSerialNo.Rows.Clear()
        dtSerialNo.AcceptChanges()
        Dim dtSNoSummary As DataTable = CType(HttpContext.Current.Session("DT_DCPurRetSNoSummary" & "_" & GID), DataTable)
        Dim HidAllowedSoQty As HiddenField = CType(ParentObj.Parent.FindControl("HidAllowedSoQty"), HiddenField)
        Dim HidSoPack As HiddenField = CType(ParentObj.Parent.FindControl("HidSoPack"), HiddenField)
        Dim hid_RowEdit As HiddenField = CType(ParentObj.Parent.FindControl("hid_RowEdit"), HiddenField)
        Dim HidSerialFlag As HiddenField = CType(ParentObj.Parent.FindControl("HidSerialFlag"), HiddenField)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim pnlHidden As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlHidden"), UpdatePanel)

        Dim dblQuantity As Double

        Try

            For intIndex = 0 To dtSNoSummary.Rows.Count - 1
                If dtSNoSummary.Rows(intIndex)("VoucherDetailID") = RepNull(dtDCPurRet.Rows(intRow)("DCPurItem_PurDetailId_id")) And RepNull(dtSNoSummary.Rows(intIndex)("ItemID")) = RepNull(dtDCPurRet.Rows(intRow)("ItemId")) Then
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
            HttpContext.Current.Session("DT_DCPurRetSerialNo" & "_" & GID) = dtSerialNo
            HidAllowedSoQty.Value = dblQuantity
            HidSoPack.Value = dtSerialNo.Rows.Count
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
            Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
            Dim dtSnoSummary As New DataTable
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            dtSnoSummary = CType(HttpContext.Current.Session("DT_DCPurRetSNoSummary" & "_" & GID), DataTable)
            Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
            Dim dtSerialNo As New DataTable
            dtSerialNo = CType(HttpContext.Current.Session("DT_DCPurRetSerialNo" & "_" & GID), DataTable)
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
                                ' ''If dtSnoSummary.Rows(intIndexJ)("VoucherDetailID") = dtSerialNo.Rows(intIndex)("VoucherDetailID") And dtSnoSummary.Rows(intIndexJ)("SerialNo") = dtSerialNo.Rows(intIndex)("SerialNo") Then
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
                        If Val(dtSerialNo.Rows(intIndex)("Quantity")) > 0 And dtSerialNo.Rows(intIndex)("SerialNo") <> "" Then
                            dtSnoSummary.ImportRow(dtSerialNo.Rows(intIndex))
                        End If
                    End If
                Next
                dtSnoSummary.AcceptChanges()
            End If
            dtSerialNo.Rows.Clear()
            dtSerialNo.AcceptChanges()
            'Serial No Row Item
            HttpContext.Current.Session("DT_DCPurRetSerialNo" & "_" & GID) = dtSerialNo
            grdSerialNo.DataSource = dtSerialNo
            grdSerialNo.DataBind()
            upnlSerialNo.Update()

            'Serial No Summary
            If Not HttpContext.Current.Session("serialDCPurRetSummDelFlag" & "_" & GID) Is Nothing Then
                Dim strDelID As String
                If Not HttpContext.Current.Session("DT_SalesDCPurRetSerialNoID" & "_" & GID) Is Nothing Then
                    strDelID = HttpContext.Current.Session("DT_SalesDCPurRetSerialNoID" & "_" & GID)
                End If

                Dim strDel As String = HttpContext.Current.Session("serialDCPurRetSummDelFlag" & "_" & GID)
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
                                HttpContext.Current.Session("DT_SalesDCPurRetSerialNoID" & "_" & GID) = strDelID
                            End If


                            dtSnoSummary.Rows(inti).Delete()
                            dtSnoSummary.AcceptChanges()
                            Exit For
                        End If
                    Next
                Next
                dtSnoSummary.AcceptChanges()
            End If

            HttpContext.Current.Session("serialDCPurRetSummDelFlag" & "_" & GID) = Nothing
            HttpContext.Current.Session("DT_DCPurRetSNoSummary" & "_" & GID) = dtSnoSummary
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

        dtSerialNo = CType(HttpContext.Current.Session("DT_DCPurRetSerialNo" & "_" & GID), DataTable)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim pnlSerialNo As Panel = CType(ParentObj.Parent.FindControl("pnlSerialNo"), Panel)


        If Not dtSerialNo Is Nothing Then
            dtSerialNo.Rows.Clear()
            dtSerialNo.AcceptChanges()
        End If
        lblQtyErrMsg.Text = ""
        HttpContext.Current.Session("DT_DCPurRetSerialNo" & "_" & GID) = dtSerialNo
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
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    End Sub
End Class
