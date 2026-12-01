Imports Microsoft.VisualBasic
Imports System.Data
Public Class Grid_DCPurchase
    Implements ITIdeaGRIDEvents
    Dim dbac As New DBAccess.DBAccess
    Dim ParentObj As Object
    Dim objSL As Object
    Dim lblerrmsg1 As Label
    Dim usrctrThirdLevel As Object
    Dim usrctrlSecondLevel As Object
    Dim lblerrmsg As Label
    Dim objGridGen As New GridGen
    Public Sub sb_LoadItems(ByVal GVIdeaGrid As GridView, ByRef lblerrmsg As Label, ByVal txtChangeIndex As TextBox)
        Try
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub AfterColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate
    End Sub
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    End Sub
    Public Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Try
            Dim bolAllowDelete As Boolean
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()

            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)

            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            'HideCol(GVIdeaGrid)
            Dim dt As DataTable
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow()

            Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
            txtqty.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")

            Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
            txt_Rate.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")

            Dim hidreateoverride As HiddenField = CType(ParentObj.Parent.FindControl("hidreateoverride"), HiddenField)
            If hidreateoverride.Value = "0" Then txt_Rate.Attributes.Add("disabled", True)

            Dim hidqtyoverridable As HiddenField = CType(ParentObj.Parent.FindControl("hidqtyoverridable"), HiddenField)
            If hidqtyoverridable.Value = "0" Then txtqty.Attributes.Add("disabled", True)

            Dim prdate As TextBox = CType(ParentObj.Parent.FindControl("txtDate"), TextBox)
            Dim cbostock As DropDownList = CType(ParentObj.Parent.FindControl("ddstockpoint"), DropDownList)
            Dim dtDCPurSNo As DataTable

            Dim id As String = HttpContext.Current.Request.QueryString("id")
            If (id <> "0") And Not HttpContext.Current.Session("DCPurchaseflag") Is Nothing Then
                Dim ds As DataSet

                Dim strparam As String = ""
                strparam = dbac.fn_concat("DCPurchaseID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, id, 1)
                strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("FinYear"), 0)

                ds = dbac.fn_sp_DataSet("SP_00367_S_DCPurchase", strparam)
                dt = ds.Tables(1)
                dtDCPurSNo = ds.Tables(2)
                HttpContext.Current.Session("SessDC" & "_" & GID) = dt
                usrctrlSecondLevel.GridViewDataBind("SessDC" & "_" & GID)

                If Not dtDCPurSNo Is Nothing Then
                    If dtDCPurSNo.Rows.Count > 0 Then
                        HttpContext.Current.Session("DT_DCPurchaseSNoSummary" & "_" & GID) = dtDCPurSNo
                        If Not dtDCPurSNo Is Nothing Then
                            If dtDCPurSNo.Rows.Count > 0 Then
                                Dim intI As Integer
                                For intI = 0 To dtDCPurSNo.Rows.Count - 1
                                    If dtDCPurSNo.Rows(intI)("AllowDeletion") = 1 Then
                                        bolAllowDelete = True
                                        Exit For
                                    End If
                                Next
                            End If
                        End If
                        sb_SerialAfterGridLoad()
                    End If
                End If

                'Stock Checking While Row Deletion
                Dim intIndex As Integer
                If dt.Rows.Count > 0 Then
                    Dim dsAllowDel As DataSet
                    Dim astrData As New ArrayList
                    Dim astrSql As New ArrayList
                    Dim astrNme As New ArrayList


                    For intIndex = 0 To dt.Rows.Count - 1
                        strparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                        strparam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbostock.SelectedItem.Value, 1)
                        strparam &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, prdate.Text, 1)
                        strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                        strparam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                        strparam &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(intIndex)("itemID"), 1)
                        strparam &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                        strparam &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.DCPURCHASE, 1)
                        strparam &= dbac.fn_concat("Optional_Voucher", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)
                        astrData.Add(strparam)
                        astrSql.Add("sp_00841_S_Stock")
                        astrNme.Add("Stock" & CInt(intIndex))

                        strparam = dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(intIndex)("itemID"), 0)
                        astrData.Add(strparam)
                        astrSql.Add("USP_00061_S_ServiceItemStatus")
                        astrNme.Add("Service" & CInt(intIndex))

                    Next
                    dsAllowDel = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                    For intIndex = 0 To dt.Rows.Count - 1
                        If dsAllowDel.Tables(0).Rows.Count > 0 Then
                            If dsAllowDel.Tables("Service" & CInt(intIndex)).Rows(0)("IsService") = 0 Then
                                If dt.Rows(intIndex)("BaseQty") > dsAllowDel.Tables("stock" & CInt(intIndex)).Rows(0)("Stock") Then
                                    dt.Rows(intIndex)("DelFlg") = "1"
                                End If
                            End If
                        End If
                    Next
                    dt.AcceptChanges()
                End If

                'Stock Checking While Row Deletion


                ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
                Dim i As Integer

                If HttpContext.Current.Session("IsOnlineSales" & "_" & GID) <> 0 Then
                    fnNegativeStock_WithOLSOPendingQty(dbac.fn_LocalDtTime(HttpContext.Current.Session("offset")), id)
                End If

                For i = 0 To dt.Rows.Count - 1
                    If dt.Rows(i)("DelFlg") = 1 Then
                        bolAllowDelete = False
                        Exit For
                    Else
                        bolAllowDelete = True
                    End If
                Next
                'For i = 0 To dt.Rows.Count - 1
                '    If dt.Rows(i)("DelFlg") = 1 Then
                '        Dim amdvc As Object, btnDelete As HtmlInputButton
                '        amdvc = ParentObj.Parent.FindControl("AMDVC")
                '        btnDelete = CType(amdvc.findcontrol("btnDel"), HtmlInputButton)
                '        btnDelete.Disabled = True
                '        Exit For
                '    End If
                'Next
                If Not bolAllowDelete Then
                    Dim amdvc As Object, btnDelete As HtmlInputButton
                    amdvc = ParentObj.Parent.FindControl("AMDVC")
                    btnDelete = CType(amdvc.findcontrol("btnDel"), HtmlInputButton)
                    btnDelete.Disabled = True
                End If

                FocusNOPN()

            End If
            objGridGen.sbSelectMaxUomScale("SessDC" & "_" & GID, usrctrThirdLevel)
            objGridGen.sbSelectMaxBaseUomScale("SessDC" & "_" & GID, usrctrThirdLevel)
            HideCol()
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowAdd(ByVal intRowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowAdd
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        HideCol()
        objGridGen.sbSelectMaxUomScale("SessDC" & "_" & GID, usrctrThirdLevel)
        objGridGen.sbSelectMaxBaseUomScale("SessDC" & "_" & GID, usrctrThirdLevel)
        FocusNOPN()
        Dim lbex As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        lbex.Text = ""
    End Sub

    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        objGridGen.sbSelectMaxUomScale("SessDC" & "_" & GID, usrctrThirdLevel)
        objGridGen.sbSelectMaxBaseUomScale("SessDC" & "_" & GID, usrctrThirdLevel)
        FocusNOPN()
        HideCol()
  
    End Sub

    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow()
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            objGridGen.sbSelectMaxUomScale("SessDC" & "_" & GID, usrctrThirdLevel)
            objGridGen.sbSelectMaxBaseUomScale("SessDC" & "_" & GID, usrctrThirdLevel)
            Dim hidreateoverride As HiddenField = CType(ParentObj.Parent.FindControl("hidreateoverride"), HiddenField)
            Dim txt_uomid As HiddenField = CType(headerRow.FindControl("txt_uomid"), HiddenField)
            Dim txt_Baseuomid As HiddenField = CType(headerRow.FindControl("txt_Baseuomid"), HiddenField)

            Dim txtBaseQty As TextBox = CType(headerRow.FindControl("txt_BaseQty"), TextBox)

            'If txtuomid.Value <> txtBaseuomid.Value Then
            '    txtBaseQty.Enabled = True
            'End If
        
            Dim inti As Integer

            If hidreateoverride.Value = "0" Then
                objGridGen.sb_FocusTxt("txt_Qty", ParentObj, usrctrlSecondLevel)
            Else
                objGridGen.sb_FocusTxt("txt_Rate", ParentObj, usrctrlSecondLevel)
            End If
            HideCol()
            Dim id As String = HttpContext.Current.Request.QueryString("id")
            If Not id Is Nothing And Not HttpContext.Current.Session("DCPurchaseflag") Is Nothing Then
                'If id <> "0" Then
                If HttpContext.Current.Session("DCPurchaseflag") <> Nothing And id <> "0" Then
                    headerRow.Cells(headerRow.Cells.Count - 16).Enabled = False
                    GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 16).Enabled = False
                End If
            End If

            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            Dim lblerrmsg1 As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)

            If txt_SerialNoType.Value <> 0 Then
                sb_SerialAfterRowEdit(intRow)
            End If
            headerRow.Cells(headerRow.Cells.Count - 20).Enabled = False
            If txt_uomid.Value = txt_Baseuomid.Value Then
                txtBaseQty.Enabled = False
                headerRow.Cells(headerRow.Cells.Count - 10).Enabled = False
                GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 10).Enabled = False
                For inti = 0 To GVIdeaGrid.Rows.Count - 1
                    headerRow.Cells(headerRow.Cells.Count - 10).Enabled = False
                    GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 10).Enabled = False
                Next
            Else

                txtBaseQty.Enabled = True
                headerRow.Cells(headerRow.Cells.Count - 10).Enabled = True
                GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 10).Enabled = True
                For inti = 0 To GVIdeaGrid.Rows.Count - 1
                    headerRow.Cells(headerRow.Cells.Count - 10).Enabled = True
                    GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 10).Enabled = True
                Next
            End If
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate
        Dim GVIdeaGrid As GridView
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        GVIdeaGrid = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        objGridGen.sbSelectMaxUomScale("SessDC" & "_" & GID, usrctrThirdLevel)
        objGridGen.sbSelectMaxBaseUomScale("SessDC" & "_" & GID, usrctrThirdLevel)
        FocusNOPN()
        HideCol()
    End Sub

    Public Sub BeforeColumnEdit(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit
    End Sub

    Public Sub BeforeColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate
    End Sub

    Public Sub BeforeRowAdd(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd
        Dim lbex As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)

            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim txtitemid As HiddenField = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
            Dim txt_DCPurchaseID As TextBox = CType(headerRow.FindControl("txt_POID"), TextBox)

            Dim txt_PODetailId As HiddenField = CType(headerRow.FindControl("txt_POItem_PODetailId"), HiddenField)

            Dim ddlpn As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_PONO"), Usr_Ctrl_SearchListVer2)
            Dim txtPONO As TextBox = CType(ddlpn.FindControl("txtsearch"), TextBox)
            Dim dtPurBill As DataTable = CType(HttpContext.Current.Session("SessDC" & "_" & GID), DataTable)
            Dim dr() As DataRow
            Dim cboagainst As DropDownList = CType(ParentObj.Parent.FindControl("cboAgainst"), DropDownList)

            'umai 27-Oct-2014
            Dim intIndex As Integer
            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If cboagainst.SelectedValue = "1" Then
                    If GVIdeaGrid.Rows(intIndex).Cells(6).Text = txtitemid.Value Then
                        Cancel = False
                        lbex.Text = "Item - Duplication"
                        Exit For
                    Else
                        Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
                        If txt_SerialNoType.Value <> 0 Then
                            sb_SerialBeforeRowAdd(intRow)
                        End If
                    End If
                Else
                    If GVIdeaGrid.Rows(intIndex).Cells(4).Text = txt_PODetailId.Value Then
                        Cancel = False
                        lbex.Text = "Item - Duplication"
                        Exit For
                    Else
                        Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
                        If txt_SerialNoType.Value <> 0 Then
                            sb_SerialBeforeRowAdd(intRow)
                        End If
                    End If

                End If

            Next

            'If cboagainst.SelectedValue = 1 Then
            '    dr = dtPurBill.Select("ItemId=" & txtitemid.Value)
            'Else
            '    Dim sr() As String = txtPONO.Text.Split("/")
            '    dr = dtPurBill.Select("ItemId=" & txtitemid.Value & " AND POID=" & txt_DCPurchaseID.Text)
            'End If

            'If (dr.Length >= 1) Then
            '    Cancel = False
            '    lbex.Text = "Item - Duplication"
            'Else
            '    Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
            '    If txt_SerialNoType.Value <> 0 Then
            '        sb_SerialBeforeRowAdd(intRow)
            '    End If
            'End If

        Catch ex As Exception
            lbex.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowDelete(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Dim lbex As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim dtDC As DataTable = CType(HttpContext.Current.Session("SessDC" & "_" & GID), DataTable)

            If Not IsDBNull(dtDC.Rows(intRow)("Delflg")) Then
                If dtDC.Rows(intRow)("Delflg") = 0 Then
                    Cancel = True
                    If CInt(dtDC.Rows(intRow)("SerialNoType")) <> 0 Then
                        sb_SerialBeforeRowDelete(intRow)
                    End If
                Else
                    Cancel = False
                    Dim inti As Int16
                    For inti = 0 To dtDC.Rows.Count - 1
                        If dtDC.Rows(intRow)("Delflg") = 1 Then
                            lbex.Text = dtDC.Rows(intRow)("PartNumber") & " : " & "cannot be removed, already referred in Pur.Bill/DcPur Rtn"
                        End If
                    Next

                    'lbex.Text = "This Item is already referred"
                End If
            End If
        Catch ex As Exception

            lbex.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowEdit(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Try
            Cancel = True
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            'Dim usrAMDVC As UserControl
            'usrAMDVC = Me.ParentObj.FindControl("AMDVC")
            'Dim hidRightsRate As HiddenField = usrAMDVC.FindControl("hid_Rate")
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            'Dim ddPOItems As DropDownList
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim dtDC As DataTable = CType(HttpContext.Current.Session("SessDC" & "_" & GID), DataTable)
            'Dim dt As New DataTable
            'ddPOItems = CType(headerRow.FindControl("dd_POItem_PODetailId"), DropDownList)

            Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
            Dim txt_Qty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
           

            Dim hidreateoverride As HiddenField = CType(ParentObj.Parent.FindControl("hidreateoverride"), HiddenField)
            Dim hidqtyoverridable As HiddenField = CType(ParentObj.Parent.FindControl("hidqtyoverridable"), HiddenField)
            If hidreateoverride.Value = "0" Then
                'If (hidRightsRate.Value.ToLower = "y") Then
                txt_Rate.Attributes.Add("disabled", True)
                'End If
            End If

            If hidqtyoverridable.Value = "0" Then
                txt_Qty.Attributes.Add("disabled", True)
            End If

            
            'if(txtuomid.value != txtBaseuomid.value)
            '    {
            '        txtBaseQty.disabled=false;


            Dim cboagainst As DropDownList = CType(ParentObj.Parent.FindControl("cboAgainst"), DropDownList)

            If cboagainst.SelectedValue = 1 And (Not (dtDC.Rows(intRow)("ICURRENT_AMD") = "X")) Then
                dtDC.Rows(intRow)("PONo") = 0
                dtDC.Rows(intRow)("POID") = 0
                dtDC.Rows(intRow)("POItem_PODetailid_id") = "0,0"
                dtDC.AcceptChanges()
                HttpContext.Current.Session("SessDC" & "_" & GID) = dtDC
            End If

            'If (dtDC.Rows(intRow)(0) <> "0") Then

            '    ddPOItems.Items.Clear()

            '    Dim ds As New DataSet
            '    Dim arsql, ardata As New ArrayList
            '    Dim strparam As String
            '    Dim hid_SupplierID As HiddenField = CType(ParentObj.Parent.FindControl("hidsupplier"), HiddenField)
            '    Dim hiddc As HiddenField = CType(ParentObj.Parent.FindControl("hiddc"), HiddenField)


            '    If Not dtDC.Rows(intRow)("PONo").ToString.IndexOf("/") = -1 Then
            '        Dim stryearpo() As String
            '        stryearpo = dtDC.Rows(intRow)("PONo").ToString.Split("/")

            '        strparam = dbac.fn_concat("No", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, stryearpo(0), 1)
            '        strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("BranchID"), 1)
            '        strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, stryearpo(1), 1)
            '        strparam &= dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hid_SupplierID.Value, 1)
            '        strparam &= dbac.fn_concat("CurrentDCPurchaseID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hiddc.Value, 0)
            '    Else
            '        strparam = dbac.fn_concat("No", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtDC.Rows(intRow)("PONo"), 1)
            '        strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("BranchID"), 1)
            '        strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("FinYear"), 1)
            '        strparam &= dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hid_SupplierID.Value, 1)
            '        strparam &= dbac.fn_concat("CurrentDCPurchaseID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hiddc.Value, 0)
            '    End If



            '    ds = dbac.fn_sp_DataSetTblNm("sp_00371_S_PurOrderItems", strparam, "DCP")
            '    If Not ds Is Nothing Then
            '        dt = ds.Tables("DCP")
            '        If dt.Rows.Count > 0 And dt.Rows.Count = dtDC.Rows.Count Then
            '            dbac.sb_SelectInAssign(ddPOItems, "PartNumber", "PurchaseOrderDetailID", dt)
            '        Else
            '            ddPOItems.Items.Clear()
            '            Dim lst As New ListItem(dtDC.Rows(intRow)("POItem_PODetailId"), dtDC.Rows(intRow)("POItem_PODetailId_Id"))
            '            ddPOItems.Items.Add(lst)
            '        End If
            '        ddPOItems.Attributes.Add("disabled", True)
            '    End If

            'Else
            '    ddPOItems.Items.Clear()
            '    Dim lst As New ListItem(dtDC.Rows(intRow)("POItem_PODetailId"), dtDC.Rows(intRow)("POItem_PODetailId_Id"))
            '    ddPOItems.Items.Add(lst)
            'End If

            If CInt(dtDC.Rows(intRow)("SerialNoType")) <> 0 Then
                sb_SerialBeforeRowEdit(intRow)
            End If

            If hidreateoverride.Value = "0" Then
                objGridGen.sb_FocusTxt("txt_Qty", ParentObj, usrctrlSecondLevel)
            Else
                objGridGen.sb_FocusTxt("txt_Rate", ParentObj, usrctrlSecondLevel)
            End If

        Catch ex As Exception
            Dim lbex As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowUpdate(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate
        Cancel = True
        Dim usrctrl As New UserControl
        usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        Dim usrctrl1 As New UserControl
        usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
        Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

        Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
        If txt_SerialNoType.Value <> 0 Then
            sb_SerialBeforeRowUpdate(intRow)
        End If
    End Sub

    Public Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear
        Cancel = True
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        sb_SerialControlClear()
        objGridGen.sbSelectMaxUomScale("SessDC" & "_" & GID, usrctrThirdLevel)
        objGridGen.sbSelectMaxBaseUomScale("SessDC" & "_" & GID, usrctrThirdLevel)
        FocusNOPN()
    End Sub

    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        Return "SessDC" & "_" & GID
    End Function

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), Object)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), Object)
    End Sub

    Public Sub GridFill() Implements ITIdeaGRIDEvents.GridFill

        Try

            'Dim GVIdeaGrid As GridView
            'GVIdeaGrid = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            'Dim headerrow As GridViewRow = GVIdeaGrid.HeaderRow
            'Dim dt As DataTable
            'dt = Nothing
            'dt = CType(HttpContext.Current.Session("sessPI"), DataTable)

            'If (dt.Rows.Count = 0 Or dt Is Nothing) Then
            '    usrctrlSecondLevel.bolHeaderFlag = False
            '    usrctrlSecondLevel.GridView_DataBind()
            '    usrctrlSecondLevel.GridHeader()
            '    GVIdeaGrid.FooterRow.Visible = False
            '    GVIdeaGrid.Rows(0).Visible = False
            'Else
            '    GVIdeaGrid.DataSource = dt
            '    GVIdeaGrid.DataBind()
            '    If (GVIdeaGrid.Rows.Count >= 1) Then
            '        usrctrlSecondLevel.GridHeader()
            '    End If
            'End If
            'loadDropdown()

            'objGridGen.sb_FocusDDL("DDL_NO", ParentObj, usrctrlSecondLevel)

            'objGridGen.sbSelectMaxUomTransScale("SessDC", usrctrThirdLevel)
            'FocusNOPN()

            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            objGridGen.sbSelectMaxUomScale("SessDC" & "_" & GID, usrctrThirdLevel)
            HideCol()
            FocusNOPN()

        Catch ex As Exception
            Dim lbex As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub

    Public Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown

    End Sub

    Private Sub FocusQty()

        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim txt_Qty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
        Dim sm As ScriptManager = CType(ParentObj.Parent.FindControl("scriptmanager1"), ScriptManager)
        sm.SetFocus(txt_Qty)

    End Sub
    Private Sub FocusNOPN()


        Dim cboagainst As DropDownList = CType(ParentObj.Parent.FindControl("cboAgainst"), DropDownList)

        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

        If cboagainst.SelectedValue = 2 Then
            Dim ddlpn As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_PONO"), Usr_Ctrl_SearchListVer2)
            Dim txt_s As TextBox = CType(ddlpn.FindControl("txtsearch"), TextBox)
            Dim sm As ScriptManager = CType(ParentObj.Parent.FindControl("scriptmanager1"), ScriptManager)
            sm.SetFocus(txt_s)
        Else
            Dim ddlpn As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("DDL_PN"), Usr_Ctrl_SearchListVer2)
            Dim txt_s As TextBox = CType(ddlpn.FindControl("txtsearch"), TextBox)
            Dim sm As ScriptManager = CType(ParentObj.Parent.FindControl("scriptmanager1"), ScriptManager)
            sm.SetFocus(txt_s)
        End If
    End Sub

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim cboagainst As DropDownList = CType(ParentObj.Parent.FindControl("cboAgainst"), DropDownList)
        Dim hidMultiUomController As HiddenField = CType(ParentObj.Parent.FindControl("hidMultiUomController"), HiddenField)
        Dim inti As Integer

        If cboagainst.SelectedValue = 1 Then
            headerRow.Cells(1).Style.Add("display", "none")
            GVIdeaGrid.FooterRow.Cells(1).Style.Add("display", "none")
            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                GVIdeaGrid.Rows(inti).Cells(1).Style.Add("display", "none")
            Next

            headerRow.Cells(3).Style.Add("display", "none")
            GVIdeaGrid.FooterRow.Cells(3).Style.Add("display", "none")
            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                GVIdeaGrid.Rows(inti).Cells(3).Style.Add("display", "none")
            Next

            headerRow.Cells(5).Style.Add("display", "table-cell")
            GVIdeaGrid.FooterRow.Cells(5).Style.Add("display", "table-cell")
            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                GVIdeaGrid.Rows(inti).Cells(5).Style.Add("display", "table-cell")
            Next
        Else
            headerRow.Cells(1).Style.Add("display", "table-cell")
            GVIdeaGrid.FooterRow.Cells(1).Style.Add("display", "table-cell")
            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                GVIdeaGrid.Rows(inti).Cells(1).Style.Add("display", "table-cell")
            Next

            headerRow.Cells(5).Style.Add("display", "none")
            GVIdeaGrid.FooterRow.Cells(5).Style.Add("display", "none")
            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                GVIdeaGrid.Rows(inti).Cells(5).Style.Add("display", "none")
            Next

            headerRow.Cells(3).Style.Add("display", "table-cell")
            GVIdeaGrid.FooterRow.Cells(3).Style.Add("display", "table-cell")
            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                GVIdeaGrid.Rows(inti).Cells(3).Style.Add("display", "table-cell")
            Next
        End If

        If hidMultiUomController.Value = "0" Then
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 12).HeaderStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 12).ItemStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 12).FooterStyle.CssClass = "hiddencol"

            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 13).HeaderStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 13).ItemStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 13).FooterStyle.CssClass = "hiddencol"

            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 14).HeaderStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 14).ItemStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 14).FooterStyle.CssClass = "hiddencol"

            headerRow.Cells(headerRow.Cells.Count - 20).Enabled = False
            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 20).Enabled = False

        Else
            'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).HeaderStyle.CssClass = "viscol"
            'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).ItemStyle.CssClass = "viscol"
            'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).FooterStyle.CssClass = "viscol"

            'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 9).HeaderStyle.CssClass = "viscol"
            'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 9).ItemStyle.CssClass = "viscol"
            'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 9).FooterStyle.CssClass = "viscol"

            'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 10).HeaderStyle.CssClass = "viscol"
            'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 10).ItemStyle.CssClass = "viscol"
            'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 10).FooterStyle.CssClass = "viscol"

            'headerRow.Cells(headerRow.Cells.Count - 16).Enabled = True
            'GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 16).Enabled = True


            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 12).HeaderStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 12).ItemStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 12).FooterStyle.CssClass = "viscol"

            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 13).HeaderStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 13).ItemStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 13).FooterStyle.CssClass = "viscol"

            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 14).HeaderStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 14).ItemStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 14).FooterStyle.CssClass = "viscol"

            headerRow.Cells(headerRow.Cells.Count - 20).Enabled = True
            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 20).Enabled = True

        End If
        If cboagainst.SelectedValue = 2 Then
            headerRow.Cells(headerRow.Cells.Count - 20).Enabled = False
            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 20).Enabled = False
            headerRow.Cells(headerRow.Cells.Count - 22).Enabled = True
            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 22).Enabled = True
            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                headerRow.Cells(headerRow.Cells.Count - 20).Enabled = False
                GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 20).Enabled = False
                headerRow.Cells(headerRow.Cells.Count - 22).Enabled = True
                GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 22).Enabled = True
            Next
        End If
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

        dt = CType(HttpContext.Current.Session("SessDC" & "_" & GID), DataTable)

        If dt.Rows.Count > 0 Then
            For intI As Integer = 0 To dt.Rows.Count - 1
                strParams = dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strAsOnDate, 1)
                strParams &= dbac.fn_concat("FYear ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                strParams &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dt.Rows(intI)("ItemID"), 1)
                strParams &= dbac.fn_concat("IsBook", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1) 'IsBook = 1 -->Not To consider Re OrderLevel
                strParams &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                strParams &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.DCPURCHASE, 0)

                arData.Add(strParams)
                arSQL.Add("SP_OL_00002_S_CheckStockAvail")
                arTblNm.Add("Stock" & CStr(intI))
            Next
            dsStock = dbac.fn_sp_DataSetTblNm(arSQL, arData, arTblNm)
            If Not dsStock Is Nothing Then
                For intLoop As Integer = 0 To dt.Rows.Count - 1
                    If dsStock.Tables("Stock" & CStr(intLoop)).Rows.Count > 0 Then
                        If CDbl(dsStock.Tables("Stock" & CStr(intLoop)).Rows(0)("Stock")) < 0 Then
                            dt.Rows(intLoop)("DelFlg") = 1
                        End If
                    End If
                Next
                dt.AcceptChanges()
            End If
        End If
    End Sub

    REM SerialNo Handle  --- Start
    Public Sub sb_SerialAfterGridLoad()
        Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)
        Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        Dim dtSerialNO As DataTable = CType(HttpContext.Current.Session("DT_DCPurchaseSNoSummary" & "_" & GID), DataTable)
        grdSNOSummary.DataSource = dtSerialNO
        grdSNOSummary.DataBind()
        upnlSNOSummary.Update()

    End Sub

    Public Sub sb_SerialAfterRowEdit(ByVal intRow As Short)
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim HidSerialType As HiddenField = CType(ParentObj.Parent.FindControl("HidSerialType"), HiddenField)
        ''Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)

        Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
        Dim pnlSerialHidden As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlSerialHidden"), UpdatePanel)
        
        ''HidSerialType.Value = txt_SerialNoType.Value
        HidSerialType.Value = txt_SerialNoType.Value
        pnlSerialHidden.Update()
       
    End Sub

    Public Sub sb_SerialBeforeRowAdd(ByVal intRow As Short)
        Dim intIndex As Integer
        Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
        Dim dtSnoSummary As New DataTable
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        dtSnoSummary = CType(HttpContext.Current.Session("DT_DCPurchaseSNoSummary" & "_" & GID), DataTable)
        Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
        Dim dtSerialNo As New DataTable
        dtSerialNo = CType(HttpContext.Current.Session("DT_DCPurchaseSerialNo" & "_" & GID), DataTable)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)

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
        HttpContext.Current.Session("DT_DCPurchaseSerialNo" & "_" & GID) = dtSerialNo
        grdSerialNo.DataSource = dtSerialNo
        grdSerialNo.DataBind()
        upnlSerialNo.Update()
        'Serial No Summary
        HttpContext.Current.Session("DT_DCPurchaseSNoSummary" & "_" & GID) = dtSnoSummary
        grdSNOSummary.DataSource = dtSnoSummary
        grdSNOSummary.DataBind()
        upnlSNOSummary.Update()
    End Sub

    Public Sub sb_SerialBeforeRowDelete(ByVal intRow As Short)
        Dim intIndex As Integer
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        Dim dtDC As DataTable = CType(HttpContext.Current.Session("sessdc" & "_" & GID), DataTable)
        Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
        Dim dtSnoSummary As New DataTable
        dtSnoSummary = CType(HttpContext.Current.Session("DT_DCPurchaseSNoSummary" & "_" & GID), DataTable)
        Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
        Dim dtSerialNo As New DataTable
        dtSerialNo = CType(HttpContext.Current.Session("DT_DCPurchaseSerialNo" & "_" & GID), DataTable)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)
        Dim cboAgainst As DropDownList = CType(ParentObj.Parent.FindControl("cboAgainst"), DropDownList)

        For intIndex = dtSnoSummary.Rows.Count - 1 To 0 Step -1
            If cboAgainst.SelectedValue = 1 Then
                If dtSnoSummary.Rows(intIndex)("ItemID") = dtDC.Rows(intRow)("ItemID") Then
                    If dtSnoSummary.Rows(intIndex)("VoucherSerialID") = 0 Then
                        dtSnoSummary.Rows(intIndex).Delete()
                        dtSnoSummary.AcceptChanges()
                    Else
                        dtSnoSummary.Rows(intIndex)("ICURRENT_AMD") = "D"
                        dtSnoSummary.AcceptChanges()
                    End If
                End If
            ElseIf cboAgainst.SelectedValue = 2 Then
                If dtSnoSummary.Rows(intIndex)("VoucherDetailID") = dtDC.Rows(intRow)("DCPurDetailId") And dtSnoSummary.Rows(intIndex)("ItemID") = dtDC.Rows(intRow)("ItemID") Then
                    If dtSnoSummary.Rows(intIndex)("VoucherSerialID") = 0 Then
                        dtSnoSummary.Rows(intIndex).Delete()
                        dtSnoSummary.AcceptChanges()
                    Else
                        dtSnoSummary.Rows(intIndex)("ICURRENT_AMD") = "D"
                        dtSnoSummary.AcceptChanges()
                    End If
                End If
            End If
        Next
        'Serial No Summary
        HttpContext.Current.Session("DT_DCPurchaseSNoSummary" & "_" & GID) = dtSnoSummary
        grdSNOSummary.DataSource = dtSnoSummary
        grdSNOSummary.DataBind()
        upnlSNOSummary.Update()
    End Sub

    Public Sub sb_SerialBeforeRowEdit(ByVal intRow As Short)
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        Dim dtDCret As DataTable = CType(HttpContext.Current.Session("sessdc" & "_" & GID), DataTable)
        Dim hidid As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidid"), HtmlInputHidden)
        Dim HidSerialType As HiddenField = CType(ParentObj.Parent.FindControl("HidSerialType"), HiddenField)
        Dim intIndex As Integer
        Dim dtSerialNo As DataTable = CType(HttpContext.Current.Session("DT_DCPurchaseSerialNo" & "_" & GID), DataTable)
        dtSerialNo.Rows.Clear()
        dtSerialNo.AcceptChanges()
        Dim dtSNoSummary As DataTable = CType(HttpContext.Current.Session("DT_DCPurchaseSNoSummary" & "_" & GID), DataTable)
        Dim HidAllowedPOQty As HiddenField = CType(ParentObj.Parent.FindControl("HidAllowedPOQty"), HiddenField)
        Dim HidSerialFlag As HiddenField = CType(ParentObj.Parent.FindControl("HidSerialFlag"), HiddenField)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim pnlSerialHidden As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlSerialHidden"), UpdatePanel)
        Dim hid_RowEdit As HiddenField = CType(ParentObj.Parent.FindControl("hid_RowEdit"), HiddenField)

        Dim hid_RowStatus As HiddenField = CType(ParentObj.Parent.FindControl("hid_RowStatus"), HiddenField)

        Dim HidPOPack As HiddenField = CType(ParentObj.Parent.FindControl("HidPOPack"), HiddenField)
        Dim dblQuantity As Double

        For intIndex = 0 To dtSNoSummary.Rows.Count - 1
            If dtSNoSummary.Rows(intIndex)("VoucherDetailID") = dtDCret.Rows(intRow)("PODetailId") And dtSNoSummary.Rows(intIndex)("ItemID") = dtDCret.Rows(intRow)("ItemId") Then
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
        HttpContext.Current.Session("DT_DCPurchaseSerialNo" & "_" & GID) = dtSerialNo
        HidAllowedPOQty.Value = dblQuantity
        HidPOPack.Value = dtSerialNo.Rows.Count

        'HidPOPack.Value = "3"
        HidSerialFlag.Value = "1"
        hid_RowEdit.Value = "1"
        hid_RowStatus.Value = "1"
        pnlSerialHidden.Update()
        upnlSerialNo.Update()

    End Sub

    Public Sub sb_SerialBeforeRowUpdate(ByVal intRow As Short)
        Dim intIndex As Integer
        Dim intIndexJ As Integer
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        Dim dtDC As DataTable = CType(HttpContext.Current.Session("sessdc" & "_" & GID), DataTable)
        Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
        'Dim dtSnoSummary As New DataTable
        Dim dtSnoSummary As DataTable
        dtSnoSummary = CType(HttpContext.Current.Session("DT_DCPurchaseSNoSummary" & "_" & GID), DataTable)
        Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
        Dim dtSerialNo As New DataTable
        dtSerialNo = CType(HttpContext.Current.Session("DT_DCPurchaseSerialNo" & "_" & GID), DataTable)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)

        If dtSerialNo.Rows.Count > 0 Then

            For intIndexJ = 0 To dtSnoSummary.Rows.Count - 1
                For intIndex = 0 To dtSerialNo.Rows.Count - 1
                    If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") <> "I" Then
                        If dtSnoSummary.Rows(intIndexJ)("VoucherSerialID") > 0 Then
                            If dtSnoSummary.Rows(intIndexJ)("VoucherSerialID") = dtSerialNo.Rows(intIndex)("VoucherSerialID") Then
                                dtSnoSummary.Rows(intIndexJ)("VoucherDetailID") = dtSerialNo.Rows(intIndex)("VoucherDetailID")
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
        HttpContext.Current.Session("DT_DCPurchaseSerialNo" & "_" & GID) = dtSerialNo
        grdSerialNo.DataSource = dtSerialNo
        grdSerialNo.DataBind()
        upnlSerialNo.Update()
        'Serial No Summary
        If Not HttpContext.Current.Session("DCPurserialSummaryDelFlag" & "_" & GID) Is Nothing Then
            Dim strDelID As String
            Dim strDel As String = HttpContext.Current.Session("DCPurserialSummaryDelFlag" & "_" & GID)
            Dim strDelSummaryFlag() As String = strDel.Split(",")

            If Not HttpContext.Current.Session("DT_DCPurchaseSerialNoID" & "_" & GID) Is Nothing Then
                strDelID = HttpContext.Current.Session("DT_DCPurchaseSerialNoID" & "_" & GID)
            End If

            Dim inti, intJ, intk As Integer
            intk = dtSnoSummary.Rows.Count - 1
            For inti = intk To 0 Step -1
                For intJ = 0 To strDelSummaryFlag.Length - 1
                    ' ''If Trim(dtSnoSummary.Rows(inti)("SerialNo")) = Trim(strDelSummaryFlag(intJ)) Then
                    If Trim(dtSnoSummary.Rows(inti)("SerialNo")) = Trim(strDelSummaryFlag(intJ)) And dtSnoSummary.Rows(inti)("ItemID") = dtDC.Rows(intRow)("ItemId") Then

                        If dtSnoSummary.Rows(inti)("VoucherSerialID") <> 0 Then
                            If strDelID = "" Then
                                strDelID = CType(dtSnoSummary.Rows(inti)("HSerialID"), String)
                            Else
                                strDelID &= "," & CType(dtSnoSummary.Rows(inti)("HSerialID"), String)
                            End If
                            HttpContext.Current.Session("DT_DCPurchaseSerialNoID" & "_" & GID) = strDelID
                        End If

                        dtSnoSummary.Rows(inti).Delete()
                        Exit For
                    End If
                Next
            Next
            dtSnoSummary.AcceptChanges()
        End If

        HttpContext.Current.Session("DCPurserialSummaryDelFlag" & "_" & GID) = Nothing
        HttpContext.Current.Session("DT_DCPurchaseSNoSummary" & "_" & GID) = dtSnoSummary
        grdSNOSummary.DataSource = dtSnoSummary
        grdSNOSummary.DataBind()
        upnlSNOSummary.Update()
    End Sub

    Public Sub sb_SerialControlClear()
        Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
        Dim dtSerialNo As New DataTable
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        dtSerialNo = CType(HttpContext.Current.Session("DT_DCPurchaseSerialNo" & "_" & GID), DataTable)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim pnlSerialNo As Panel = CType(ParentObj.Parent.FindControl("pnlSerialNo"), Panel)

        If Not dtSerialNo Is Nothing Then
            dtSerialNo.Rows.Clear()
            dtSerialNo.AcceptChanges()
            HttpContext.Current.Session("DT_DCPurchaseSerialNo" & "_" & GID) = dtSerialNo
            grdSerialNo.DataSource = dtSerialNo
            grdSerialNo.DataBind()
            pnlSerialNo.Style.Add("display", "none")
            upnlSerialNo.Update()
        End If
    End Sub
    REM SerialNo Handle  --- End
End Class
