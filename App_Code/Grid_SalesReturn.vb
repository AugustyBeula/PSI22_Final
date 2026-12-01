Imports Microsoft.VisualBasic
Imports System.Data
Public Class Grid_SalesReturn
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
            Dim cboInvoiceType As DropDownList = CType(ParentObj.Parent.FindControl("cboInvoiceType"), DropDownList)
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)

            ' ''If Not HttpContext.Current.Session("Test") Is Nothing Then
            ' ''    HttpContext.Current.Session("SessSalesRet") = HttpContext.Current.Session("Test")
            ' ''End If

            Dim dt As New DataTable
            dt = CType(HttpContext.Current.Session("SessSalesRet" + "_" + GID), DataTable)
            Dim dttax As New DataTable
            dttax = CType(HttpContext.Current.Session("SalReturnTax" + "_" + GID), DataTable)
            Dim intIndex As Integer
            Dim IntK As Integer
            Dim txtDate As TextBox = CType(ParentObj.Parent.FindControl("txtDate"), TextBox)
            Dim strStockPointID As String
            Dim ID As String = HttpContext.Current.Request.QueryString("ID")
            Dim dtSalRetSNo As New DataTable
            Dim hidEInvoice As HiddenField = CType(ParentObj.Parent.FindControl("hidEInvoice"), HiddenField)

            If Not ID Is Nothing Then
                If (ID <> "0") Then
                    Dim ds As DataSet
                    Dim astrData As New ArrayList
                    Dim astrSql As New ArrayList
                    Dim astrNme As New ArrayList
                    Dim strParam As String = ""
                    strParam = dbac.fn_concat("SaleReturnid", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ID, 1)
                    strParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 0)

                    astrData.Add(strParam)
                    astrSql.Add("SP_00465_S_SalRetItemDet")
                    astrNme.Add("SalRet")

                    ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                    If Not ds Is Nothing Then
                        dt = ds.Tables("SalRet1")
                        dttax = ds.Tables("SalRet3")
                        dtSalRetSNo = ds.Tables("SalRet4")
                        strStockPointID = ds.Tables("SalRet").Rows(0)("StockPointID")
                        HttpContext.Current.Session("SessSalesRet" + "_" + GID) = dt
                        HttpContext.Current.Session("SalReturnTax" + "_" + GID) = dttax
                        usrctrlSecondLevel.GridViewDataBind("SessSalesRet" + "_" + GID)
                        'objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
                        'objGridGen.sb_FocusTxt("txt_Qty", ParentObj, usrctrlSecondLevel)
                    End If

                    If Not dtSalRetSNo Is Nothing Then
                        If dtSalRetSNo.Rows.Count > 0 Then
                            HttpContext.Current.Session("DT_SalesRetSNoSummary" + "_" + GID) = dtSalRetSNo
                            sb_SerialAfterGridLoad()

                            For intIndex = 0 To dt.Rows.Count - 1
                                For IntK = 0 To dtSalRetSNo.Rows.Count - 1
                                    If dt.Rows(intIndex)("itemID") = dtSalRetSNo.Rows(IntK)("itemID") Then
                                        If dtSalRetSNo.Rows(IntK)("AllowDeletion") = "1" Then
                                            dt.Rows(intIndex)("AllowDeletion") = "1"
                                        End If
                                    End If
                                Next
                            Next
                            dt.AcceptChanges()
                        End If
                    End If

                    ' Allow Delete Checking


                    If dt.Rows.Count > 0 Then
                        Dim dsAllowDel As DataSet
                        strParam = ""
                        For intIndex = 0 To dt.Rows.Count - 1
                            strParam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                            strParam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 1)
                            strParam &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1) 'txtDate.Text, 1)
                            strParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                            strParam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                            strParam &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(intIndex)("itemID"), 0)
                            'strParam &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ID, 1)
                            'strParam &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.SALESRETURN, 0)
                            astrData.Add(strParam)
                            astrSql.Add("sp_00841_S_Stock")
                            astrNme.Add("Stock" & CInt(intIndex))
                        Next
                        dsAllowDel = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                        For intIndex = 0 To dt.Rows.Count - 1
                            If CLng(dt.Rows(intIndex)("Qty")) > CLng(dsAllowDel.Tables("stock" & CInt(intIndex)).Rows(0)("Stock")) Then
                                dt.Rows(intIndex)("AllowDeletion") = "1"
                            End If
                        Next
                        dt.AcceptChanges()
                    End If
                    If HttpContext.Current.Session("IsOnlineSales") <> 0 Then
                        fnNegativeStock_WithOLSOPendingQty(dbac.fn_LocalDtTime(HttpContext.Current.Session("offset")), ID)
                    End If
                    HideCol(GVIdeaGrid)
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
            Dim amdvc As Object
            amdvc = ParentObj.Parent.FindControl("AMDVC")
            If bolAllowDelete = False Then
                Dim btnDelete As HtmlInputButton
                btnDelete = CType(amdvc.findcontrol("btnDel"), HtmlInputButton)
                btnDelete.Disabled = True
            End If

            'Dim hidRightsRate As HiddenField
            'hidRightsRate = amdvc.FindControl("hid_Rate")

            'If (hidRightsRate.Value.ToLower = "y") Then
            '    txt_Rate.Attributes.Remove("disabled")
            'Else
            '    txt_Rate.Attributes.Remove("disabled")
            '    txt_Rate.Attributes.Add("disabled", True)
            'End If

            ' ''Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
            ' ''btnGridAdd.Style.Add("display", "none")
            objGridGen.sbSelectMaxUomScale("SessSalesRet" + "_" + GID, usrctrThirdLevel)
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowAdd(ByVal intRowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowAdd
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            ' ''Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
            ' ''btnGridAdd.Style.Add("display", "none")
            Dim dtSalesRet As DataTable = CType(HttpContext.Current.Session("SessSalesRet" + "_" + GID), DataTable)
            'objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
            objGridGen.sbSelectMaxUomScale("SessSalesRet" + "_" + GID, usrctrThirdLevel)
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        ' ''Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
        ' ''btnGridAdd.Style.Add("display", "none")
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        'objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessSalesRet" + "_" + GID, usrctrThirdLevel)
    End Sub

    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit
        ''Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
        ''btnGridAdd.Style.Add("display", "none")
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

        Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
        If txt_SerialNoType.Value <> 0 Then
            sb_SerialAfterRowEdit(intRow)
        End If

        LoadTaxGrid()
        CalculateTotals()
        objGridGen.sb_FocusTxt("txt_Qty", ParentObj, usrctrlSecondLevel)
    End Sub

    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate
        LoadTaxGrid()
        CalculateTotals()
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        ' ''Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
        ' ''btnGridAdd.Style.Add("display", "none")

        'objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessSalesRet" + "_" + GID, usrctrThirdLevel)
    End Sub

    Public Sub BeforeColumnEdit(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit

    End Sub

    Public Sub BeforeColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate

    End Sub

    Public Sub BeforeRowAdd(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim txt_Item As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_Item"), Usr_Ctrl_SearchListVer2)
            Dim txt_Itemid As HiddenField = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
            Dim txt_SaleDetailID As HiddenField = CType(headerRow.FindControl("txt_SaleDetailID"), HiddenField)
            Dim dtSalesRet As DataTable = CType(HttpContext.Current.Session("SessSalesRet" + "_" + GID), DataTable)
            Dim dr() As DataRow
            'dr = dtSalesRet.Select("ItemID=" & txt_Item.UsrCtrlValue)

            'Umai 29-oct-2014 Avoid duplication
            Dim intIndex As Integer
            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If GVIdeaGrid.Rows(intIndex).Cells(6).Text = txt_SaleDetailID.Value Then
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
            Dim hidEInvoice As HiddenField = CType(ParentObj.Parent.FindControl("hidEInvoice"), HiddenField)

            Dim ID As String = HttpContext.Current.Request.QueryString("ID")
            If hidEInvoice.Value = "1" Then
                If Not ID Is Nothing Then
                    If (ID <> "0") Then
                        HttpContext.Current.Session("EinvupdateStatus") = 1
                    End If
                End If
            End If
            'dr = dtSalesRet.Select("SaleDetailID=" & txt_SaleDetailID.Value & " and ItemID=" & txt_Itemid.Value)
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
        dt = CType(HttpContext.Current.Session("SessSalesRet" + "_" + GID), DataTable)

        If dt.Rows(intRow)("AllowDeletion") = 1 Then
            lbex.Text = dt.Rows(intRow)("PartNumber") & " : " & "cannot be removed, already referred "
            Cancel = False
        Else
            If CInt(dt.Rows(intRow)("SerialNoType")) <> 0 Then
                sb_SerialBeforeRowDelete(intRow)
            End If
        End If
        Dim hidEInvoice As HiddenField = CType(ParentObj.Parent.FindControl("hidEInvoice"), HiddenField)

        Dim ID As String = HttpContext.Current.Request.QueryString("ID")
        If hidEInvoice.Value = "1" Then
            If Not ID Is Nothing Then
                If (ID <> "0") Then
                    HttpContext.Current.Session("EinvupdateStatus") = 1
                End If
            End If
        End If
    End Sub

    Public Sub BeforeRowEdit(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Try
            Cancel = True
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            lblerrmsg = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            GVIdeaGrid = CType(headerRow.FindControl("GV_IdeaGrid"), GridView)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            'Dim dtSaleRetID As DataTable = CType(HttpContext.Current.Session("SessSalesRet"), DataTable)


            ' ''Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
            ' ''Dim txt_Qty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
            ' ''Dim txtNO As TextBox
            ' ''Dim ddItems As TextBox
            ' ''Dim ddItemDetailId As TextBox
            ' ''Dim amdvc As Object
            ' ''amdvc = ParentObj.Parent.FindControl("AMDVC")
            ' ''Dim hidRightsRate As HiddenField = amdvc.FindControl("hid_Rate")
            ' ''Dim hidRightsQty As HiddenField = amdvc.FindControl("hid_Qty")
            ' ''Dim hid_Customer As HiddenField = CType(ParentObj.Parent.FindControl("hidCustomer"), HiddenField)
            ' ''Dim hid_sr As HiddenField = CType(ParentObj.Parent.FindControl("hidsr"), HiddenField)


            ' ''ddItemDetailId = CType(headerRow.FindControl("dd_InvItem_DetailId"), TextBox)
            ' ''Dim txtPartnumber As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("DDL_PN"), Usr_Ctrl_SearchListVer2)

            '' '' ''txtPartnumber.UsrCtrlText = ds.Tables(0).Rows(0)("partnumber")
            '' '' ''txtPartnumber.UsrCtrl_AcceptChanges()


            '' ''If (hidRightsRate.Value.ToLower = "y") Then
            '' ''    txt_Rate.Attributes.Remove("disabled")
            '' ''Else
            '' ''    txt_Rate.Attributes.Remove("disabled")
            '' ''    txt_Rate.Attributes.Add("disabled", True)
            '' ''End If


            '' ''If (hidRightsQty.Value = "y") Then
            '' ''    txt_Qty.Attributes.Remove("disabled")
            '' ''Else
            '' ''    txt_Qty.Attributes.Add("disabled", True)
            '' ''End If
            ' ''Dim strparam As String = ""
            ' ''Dim ds As DataSet = New DataSet
            ' ''Dim dtPurRet As DataTable = CType(HttpContext.Current.Session("SessSalesRet"), DataTable)
            ' ''Dim dt As New DataTable
            ' ''If Not dtPurRet.Rows(intRow)("NO").ToString.IndexOf("/") = -1 Then
            ' ''    Dim stryearpo() As String
            ' ''    stryearpo = dtPurRet.Rows(intRow)("NO").ToString.Split("/")
            ' ''    strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, stryearpo(0), 1)
            ' ''Else
            ' ''    strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtPurRet.Rows(intRow)("NO"), 1)
            ' ''End If
            ' ''strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("Branchid"), 1)
            ' ''strparam &= dbac.fn_concat("year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("Finyear"), 1)
            ' ''strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_Customer.Value, 1)
            ' ''strparam &= dbac.fn_concat("SaleReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_sr.Value, 0)
            ' ''ds = dbac.fn_sp_DataSetTblNm("sp_00471_S_SaleReceiptItems", strparam, "Items")


            ' ''If Not ds Is Nothing Then
            ' ''    If (ds.Tables("items").Rows.Count > 0) Then
            ' ''        ddItemDetailId.Text = dtPurRet.Rows(intRow)("Item")
            ' ''        txtPartnumber.UsrCtrlText = ds.Tables(0).Rows(0)("Item")
            ' ''        txtPartnumber.UsrCtrl_AcceptChanges()

            ' ''    Else
            ' ''        ddItemDetailId.Text = dtPurRet.Rows(intRow)("Item")
            ' ''    End If
            ' ''Else
            ' ''    ddItemDetailId.Text = dtPurRet.Rows(intRow)("Item")
            ' ''End If
            ' ''LoadTaxGrid()
            ' ''CalculateTotals()

            Dim dtSalesRet As DataTable = CType(HttpContext.Current.Session("SessSalesRet" + "_" + GID), DataTable)
            If CInt(dtSalesRet.Rows(intRow)("SerialNoType")) <> 0 Then
                sb_SerialBeforeRowEdit(intRow)
            End If

            objGridGen.sb_FocusTxt("txt_Qty", ParentObj, usrctrlSecondLevel)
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
        LoadTaxGrid()
        CalculateTotals()

        Dim ID As String = HttpContext.Current.Request.QueryString("ID")
        Dim hidEInvoice As HiddenField = CType(ParentObj.Parent.FindControl("hidEInvoice"), HiddenField)
        If hidEInvoice.Value = "1" Then
            If Not ID Is Nothing Then
                If (ID <> "0") Then
                    HttpContext.Current.Session("EinvupdateStatus") = 1
                End If
            End If
        End If
    End Sub

    Public Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear

        sb_SerialControlClear()
        LoadTaxGrid()
        CalculateTotals()
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        'objGridGen.sb_FocusTxt("txt_Qty", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessSalesRet" + "_" + GID, usrctrThirdLevel)
        Dim pnlCtrl As UpdatePanel = CType(ParentObj.Parent.FindControl("UpdatePanelCtrl"), UpdatePanel)
        Dim AMDVC As Object
        AMDVC = ParentObj.Parent.FindControl("AMDVC")
        CType(AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ""
        pnlCtrl.Update()
    End Sub

    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Return "SessSalesRet" + "_" + GID

    End Function

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
    End Sub

    Public Sub GridFill() Implements ITIdeaGRIDEvents.GridFill
        Dim cboInvoiceType As DropDownList = CType(ParentObj.Parent.FindControl("cboInvoiceType"), DropDownList)
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        LoadTaxGrid()
        CalculateTotals()
        HideCol(GVIdeaGrid)
        objGridGen.sb_FocuscboParent("cboInvoiceType", ParentObj, usrctrlSecondLevel)
        'objGridGen.sb_FocusTxt("txt_Partnumber", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessSalesRet" + "_" + GID, usrctrThirdLevel)
    End Sub

    Public Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown

    End Sub

    Public Sub LoadTaxGrid()
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim isvat As CheckBox = CType(ParentObj.Parent.FindControl("chkVat"), CheckBox)
            Dim cboTax As DropDownList = CType(ParentObj.Parent.FindControl("cboTax"), DropDownList)
            Dim gvtax As GridView = CType(ParentObj.Parent.FindControl("gvtax"), GridView)
            Dim pnltax As UpdatePanel = CType(ParentObj.Parent.FindControl("pnltax"), UpdatePanel)
            Dim hidsr As HiddenField = CType(ParentObj.Parent.FindControl("hidsr"), HiddenField)
            Dim dtSaleRet As DataTable = CType(HttpContext.Current.Session("SessSalesRet" + "_" + GID), DataTable)
  
            Dim chkGST As CheckBox = CType(ParentObj.Parent.FindControl("chkisGST"), CheckBox)
            Dim hidCustomerStateID As HiddenField = CType(ParentObj.Parent.FindControl("hidCustomerStateID"), HiddenField)
            Dim intSameState As Integer

            Dim cboGSTBillType As DropDownList = CType(ParentObj.Parent.FindControl("cboGSTBillType"), DropDownList)

            Dim dblAssValue As Double = "0.00"

            Dim strCurrentMode As String = "ICURRENT_AMD='X'"

            Dim dtOtherChgTax As DataTable = CType(HttpContext.Current.Session("SalReturnOthCharge" + "_" + GID), DataTable)

            Dim drPRetOther() As DataRow
            Dim dt As New DataTable
            Dim dtSess As New DataTable
            Dim dr As DataRow
            Dim intcnt As Int16 = 0
            Dim intcnt1 As Int16 = 0
            Dim decAmt As Decimal
            Dim Col As New Collection

            dt.Columns.Add("TaxType", GetType(String))
            dt.Columns.Add("%", GetType(Decimal))
            dt.Columns.Add("Ass.Value", GetType(Decimal))
            dt.Columns.Add("Amount", GetType(Decimal))
            dt.Columns.Add("TaxID", GetType(Integer))
            dt.Columns.Add("TaxTypeID", GetType(Integer))
            dt.Columns.Add("SalesReturnTaxID", GetType(Integer))
            dt.Columns.Add("ICURRENT_AMD", GetType(Char))
            If (cboGSTBillType.SelectedValue = 1 Or cboGSTBillType.SelectedValue = 3 Or cboGSTBillType.SelectedValue = 5) Then
                If Not HttpContext.Current.Session("SalReturnOthCharge" + "_" + GID) Is Nothing Then
                    drPRetOther = dbac.fn_UpdateDetail_Dt_X(dtOtherChgTax)
                End If

                Dim i As Int16
                If (dtSaleRet.Rows.Count >= 1) Then
                    Dim drDel() As DataRow
                    drDel = dtSaleRet.Select(strCurrentMode)
                    If (drDel.Length >= 1) Then
                        For i = 0 To drDel.Length - 1
                            Dim delIndex As Int16 = dtSaleRet.Rows.IndexOf(drDel(i))
                            dtSaleRet.Rows(delIndex).Delete()
                        Next
                    End If
                End If
                dtSaleRet.AcceptChanges()


                If hidsr.Value <> "0" And hidsr.Value <> "" Then
                    If chkGST.Checked = True Then
                        If cboGSTBillType.SelectedValue = 1 Then
                            If CInt(hidCustomerStateID.Value) = CInt(HttpContext.Current.Session("BranchStateID")) Then
                                intSameState = 2
                            Else
                                intSameState = 1
                            End If
                        Else
                            intSameState = 1
                        End If

                        Dim Dv() As Data.DataRow
                        Dv = dtSaleRet.Select("ICURRENT_AMD<>'D'")
                        For intcnt = 0 To Dv.Length - 1
                            If Col.Contains(CStr(Dv(intcnt)("TaxID"))) = False Then
                                Col.Add(Dv(intcnt)("Amount") & "~" & Dv(intcnt)("VatPer") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                            Else
                                Dim strItem As String = Col.Item(CStr(Dv(intcnt)("TaxID")))
                                Dim strSplit As String() = strItem.Split("~")
                                decAmt = Dv(intcnt)("Amount") + CDec(strSplit(0).ToString)
                                Col.Remove(CStr(Dv(intcnt)("TaxID")))
                                Col.Add(decAmt & "~" & Dv(intcnt)("VatPer") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                            End If
                        Next

                        If Not dtOtherChgTax Is Nothing Then
                            Dim DvOther() As Data.DataRow
                            DvOther = dbac.fn_UpdateDetail_Dt_DX(dtOtherChgTax)
                            For intcnt = 0 To DvOther.Length - 1
                                Dim strTaxID() As String = DvOther(intcnt)("Tax_Id").ToString.Split("/")

                                If strTaxID(0) <> "-1" Then
                                    If strTaxID(0) <> "" Then
                                        If Col.Contains(CStr(strTaxID(0))) = False Then
                                            Col.Add(DvOther(intcnt)("OtherAmount") & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0), CStr(strTaxID(0)))
                                        Else
                                            Dim strItem As String = Col.Item(CStr(strTaxID(0)))
                                            Dim strSplit As String() = strItem.Split("~")
                                            decAmt = DvOther(intcnt)("OtherAmount") + CDec(strSplit(0).ToString)
                                            decAmt = Math.Round(CDbl(decAmt), 2)
                                            Col.Remove(CStr(strTaxID(0)))
                                            Col.Add(decAmt & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0), CStr(strTaxID(0)))
                                        End If
                                    End If
                                End If
                            Next
                        End If

                        Dim dtSaleRetTax As DataTable
                        'If Not HttpContext.Current.Session("SalReturnTax") Is Nothing Then
                        dtSaleRetTax = CType(HttpContext.Current.Session("SalReturnTax" + "_" + GID), DataTable)

                        Dim intj As Integer

                        For intj = 0 To dtSaleRetTax.Rows.Count - 1
                            If Col.Contains(CStr(dtSaleRetTax.Rows(intj)("TaxID"))) = False Then
                                dtSaleRetTax.Rows(intj)("ICURRENT_AMD") = "D"
                                dtSaleRetTax.AcceptChanges()
                            Else
                                If dtSaleRetTax.Rows(intj)("TaxTypeID") = 1 And intSameState = 1 Then
                                    Dim strItem As String = Col.Item(CStr(dtSaleRetTax.Rows(intj)("TaxID"))).ToString
                                    Dim strSplit As String() = strItem.Split("~")
                                    dtSaleRetTax.Rows(intj)("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                    If intSameState = 1 Then
                                        dtSaleRetTax.Rows(intj)("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * (CDec(strSplit(1).ToString))), 2), "F")
                                    Else
                                        dtSaleRetTax.Rows(intj)("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * (CDec(strSplit(1).ToString) / 2)), 2), "F")
                                    End If
                                    dtSaleRetTax.Rows(intj)("ICURRENT_AMD") = "U"
                                    dtSaleRetTax.AcceptChanges()
                                ElseIf (dtSaleRetTax.Rows(intj)("TaxTypeID") = 2 Or dtSaleRetTax.Rows(intj)("TaxTypeID") = 3) And intSameState = 2 Then
                                    Dim strItem As String = Col.Item(CStr(dtSaleRetTax.Rows(intj)("TaxID"))).ToString
                                    Dim strSplit As String() = strItem.Split("~")
                                    dtSaleRetTax.Rows(intj)("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                    If intSameState = 1 Then
                                        dtSaleRetTax.Rows(intj)("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * (CDec(strSplit(1).ToString))), 2), "F")
                                    Else
                                        dtSaleRetTax.Rows(intj)("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * (CDec(strSplit(1).ToString) / 2)), 2), "F")
                                    End If
                                    dtSaleRetTax.Rows(intj)("ICURRENT_AMD") = "U"
                                    dtSaleRetTax.AcceptChanges()
                                Else
                                    dtSaleRetTax.Rows(intj)("ICURRENT_AMD") = "D"
                                    dtSaleRetTax.AcceptChanges()
                                End If
                                'Dim strItem As String = Col.Item(CStr(dtSaleRetTax.Rows(intj)("TaxID"))).ToString
                                'Dim strSplit As String() = strItem.Split("~")
                                'dtSaleRetTax.Rows(intj)("Ass.Value") = Format(CDec(strSplit(0).ToString), "F")
                                'dtSaleRetTax.Rows(intj)("Amount") = Format((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString), "F")
                                'dtSaleRetTax.Rows(intj)("ICURRENT_AMD") = "U"
                                'dtSaleRetTax.AcceptChanges()
                            End If
                        Next



                        For intcnt = 1 To Col.Count
                            Dim strItem As String = Col.Item(intcnt).ToString
                            Dim strSplit As String() = strItem.Split("~")
                            Dim DvTaxAdd() As Data.DataRow
                            If intSameState = 1 Then
                                DvTaxAdd = dtSaleRetTax.Select("TaxID=" & CInt(strSplit(2).ToString) & "AND TaxTypeId=1")
                            Else
                                DvTaxAdd = dtSaleRetTax.Select("TaxID=" & CInt(strSplit(2).ToString) & "AND (Taxtypeid=2 or Taxtypeid =3)")
                            End If
                            For intcnt1 = 1 To intSameState
                                If DvTaxAdd.Length = 0 Then
                                    dr = dtSaleRetTax.NewRow
                                    'dr("%") = CDec(strSplit(1).ToString)
                                    dr("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                    'dr("Amount") = Format(Math.Round((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString), 2), "F")
                                    dr("TaxID") = CInt(strSplit(2).ToString)
                                    If intSameState = 1 Then   'For applying GST Within Same or Different state Umai 24-Jun-2017
                                        dr("%") = CDec(strSplit(1).ToString)
                                        dr("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), 2), "F")
                                        dr("TaxTypeID") = ModuleEnum.GSTEnum.IGST
                                        dr("TaxType") = ModuleEnum.GSTEnum.IGST.ToString
                                    Else
                                        dr("%") = Format(Math.Round((CDec(strSplit(1).ToString) / 2), 2), "F")
                                        dr("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * (CDec(strSplit(1).ToString) / 2)), 2), "F")
                                        If intcnt1 = 1 Then
                                            dr("TaxTypeID") = ModuleEnum.GSTEnum.CGST
                                            dr("TaxType") = ModuleEnum.GSTEnum.CGST.ToString
                                        Else
                                            dr("TaxTypeID") = ModuleEnum.GSTEnum.SGST
                                            dr("TaxType") = ModuleEnum.GSTEnum.SGST.ToString
                                        End If
                                    End If
                                    dr("SalesReturnTaxID") = 0
                                    dr("ICURRENT_AMD") = "I"
                                    dtSaleRetTax.Rows.Add(dr)
                                    dtSaleRetTax.AcceptChanges()
                                End If
                            Next
                        Next
                        dt = dtSaleRetTax
                        HttpContext.Current.Session("SalReturnTax" + "_" + GID) = dtSaleRetTax
                    Else
                        If isvat.Checked = True Then
                            Dim Dv() As Data.DataRow
                            Dv = dtSaleRet.Select("ICURRENT_AMD<>'D'")
                            For intcnt = 0 To Dv.Length - 1
                                If Col.Contains(CStr(Dv(intcnt)("TaxID"))) = False Then
                                    Col.Add(Dv(intcnt)("Amount") & "~" & Dv(intcnt)("VatPer") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                                Else
                                    Dim strItem As String = Col.Item(CStr(Dv(intcnt)("TaxID")))
                                    Dim strSplit As String() = strItem.Split("~")
                                    decAmt = Dv(intcnt)("Amount") + CDec(strSplit(0).ToString)
                                    Col.Remove(CStr(Dv(intcnt)("TaxID")))
                                    Col.Add(decAmt & "~" & Dv(intcnt)("VatPer") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                                End If
                            Next

                            If Not dtOtherChgTax Is Nothing Then
                                Dim DvOther() As Data.DataRow
                                DvOther = dbac.fn_UpdateDetail_Dt_DX(dtOtherChgTax)
                                For intcnt = 0 To DvOther.Length - 1
                                    Dim strTaxID() As String = DvOther(intcnt)("Tax_Id").ToString.Split("/")

                                    If strTaxID(0) <> "-1" Then
                                        If strTaxID(0) <> "" Then
                                            If Col.Contains(CStr(strTaxID(0))) = False Then
                                                Col.Add(DvOther(intcnt)("OtherAmount") & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0), CStr(strTaxID(0)))
                                            Else
                                                Dim strItem As String = Col.Item(CStr(strTaxID(0)))
                                                Dim strSplit As String() = strItem.Split("~")
                                                decAmt = DvOther(intcnt)("OtherAmount") + CDec(strSplit(0).ToString)
                                                decAmt = Math.Round(CDbl(decAmt), 2)
                                                Col.Remove(CStr(strTaxID(0)))
                                                Col.Add(decAmt & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0), CStr(strTaxID(0)))
                                            End If
                                        End If
                                    End If
                                Next
                            End If

                            Dim dtSaleRetTax As DataTable
                            'If Not HttpContext.Current.Session("SalReturnTax") Is Nothing Then
                            dtSaleRetTax = CType(HttpContext.Current.Session("SalReturnTax" + "_" + GID), DataTable)

                            Dim intj As Integer

                            For intj = 0 To dtSaleRetTax.Rows.Count - 1
                                If Col.Contains(CStr(dtSaleRetTax.Rows(intj)("TaxID"))) = False Then
                                    dtSaleRetTax.Rows(intj)("ICURRENT_AMD") = "D"
                                    dtSaleRetTax.AcceptChanges()
                                Else
                                    If dtSaleRetTax.Rows(intj)("TaxTypeID") = 4 Then
                                        Dim strItem As String = Col.Item(CStr(dtSaleRetTax.Rows(intj)("TaxID"))).ToString
                                        Dim strSplit As String() = strItem.Split("~")
                                        dtSaleRetTax.Rows(intj)("Ass.Value") = Format(CDec(strSplit(0).ToString), "F")
                                        dtSaleRetTax.Rows(intj)("Amount") = Format((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString), "F")
                                        dtSaleRetTax.Rows(intj)("ICURRENT_AMD") = "U"
                                        dtSaleRetTax.AcceptChanges()

                                    Else
                                        dtSaleRetTax.Rows(intj)("ICURRENT_AMD") = "D"
                                        dtSaleRetTax.AcceptChanges()
                                    End If
                                End If
                            Next
                            '
                            For intcnt = 1 To Col.Count
                                Dim strItem As String = Col.Item(intcnt).ToString
                                Dim strSplit As String() = strItem.Split("~")
                                Dim DvTaxAdd() As Data.DataRow
                                DvTaxAdd = dtSaleRetTax.Select("TaxID=" & CInt(strSplit(2).ToString))
                                If DvTaxAdd.Length = 0 Then
                                    dr = dtSaleRetTax.NewRow
                                    dr("%") = CDec(strSplit(1).ToString)
                                    dr("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                    dr("Amount") = Format(Math.Round((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString), 2), "F")
                                    dr("TaxID") = CInt(strSplit(2).ToString)
                                    dr("TaxTypeID") = ModuleEnum.GSTEnum.IsVat
                                    dr("TaxType") = ModuleEnum.GSTEnum.IsVat.ToString
                                    dr("SalesReturnTaxID") = 0
                                    dr("ICURRENT_AMD") = "I"
                                    dtSaleRetTax.Rows.Add(dr)
                                    dtSaleRetTax.AcceptChanges()
                                End If
                            Next
                            dt = dtSaleRetTax
                            HttpContext.Current.Session("SalReturnTax" + "_" + GID) = dtSaleRetTax

                        Else
                            If cboTax.Text <> "-1" Then
                                Dim dtSaleRetTax As DataTable = CType(HttpContext.Current.Session("SalReturnTax" + "_" + GID), DataTable)
                                Dim intj As Integer
                                For intj = 0 To dtSaleRetTax.Rows.Count - 1
                                    dtSaleRetTax.Rows(intj)("ICURRENT_AMD") = "D"
                                    dtSaleRetTax.AcceptChanges()
                                Next
                                Dim Dv() As Data.DataRow
                                Dv = dtSaleRet.Select("ICURRENT_AMD<>'D'")
                                For intcnt = 0 To Dv.Length - 1
                                    decAmt = decAmt + Dv(intcnt)("Amount")
                                Next

                                'Other Charges Grid
                                If Not dtOtherChgTax Is Nothing Then
                                    Dim DvOther() As Data.DataRow
                                    DvOther = dbac.fn_UpdateDetail_Dt_DX(dtOtherChgTax)
                                    For intcnt = 0 To DvOther.Length - 1
                                        Dim strTaxID() As String = DvOther(intcnt)("Tax_Id").ToString.Split("/")

                                        If strTaxID(0) <> "-1" Then
                                            If Not IsDBNull(DvOther(intcnt)("OtherAmount")) Then
                                                decAmt = decAmt + DvOther(intcnt)("OtherAmount")
                                            End If
                                        End If
                                    Next
                                End If

                                dr = dtSaleRetTax.NewRow
                                Dim ds As New DataSet
                                Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboTax.Text, 0)
                                ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")
                                dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                                dr("Ass.Value") = Format(Math.Round(decAmt, 2), "F")
                                dr("Amount") = Format(Math.Round((decAmt / 100) * dr("%"), 2), "F")
                                dr("TaxID") = cboTax.Text
                                dr("TaxType") = ModuleEnum.GSTEnum.NonVat.ToString
                                dr("TaxTypeID") = ModuleEnum.GSTEnum.NonVat
                                dr("SalesReturnTaxID") = 0
                                dr("ICURRENT_AMD") = "I"
                                dtSaleRetTax.Rows.Add(dr)
                                dtSaleRetTax.AcceptChanges()
                                HttpContext.Current.Session("SalReturnTax" + "_" + GID) = dtSaleRetTax
                                dt = dtSaleRetTax

                            End If
                        End If
                    End If

                        'End If
                    Else
                        If chkGST.Checked = True Then
                        If cboGSTBillType.SelectedValue = 1 Then
                            If CInt(hidCustomerStateID.Value) = CInt(HttpContext.Current.Session("BranchStateID")) Then
                                intSameState = 2
                            Else
                                intSameState = 1
                            End If
                        Else
                            intSameState = 1
                        End If
                        For intcnt = 0 To dtSaleRet.Rows.Count - 1
                            If Not IsDBNull(dtSaleRet.Rows(intcnt)("TaxID")) Then
                                If Col.Contains(CStr(dtSaleRet.Rows(intcnt)("TaxID"))) = False Then
                                    Col.Add(dtSaleRet.Rows(intcnt)("Amount") & "~" & dtSaleRet.Rows(intcnt)("VatPer") & "~" & dtSaleRet.Rows(intcnt)("TaxID"), CStr(dtSaleRet.Rows(intcnt)("TaxID")))
                                Else
                                    Dim strItem As String = Col.Item(CStr(dtSaleRet.Rows(intcnt)("TaxID")))
                                    Dim strSplit As String() = strItem.Split("~")
                                    decAmt = dtSaleRet.Rows(intcnt)("Amount") + CDec(strSplit(0).ToString)
                                    Col.Remove(CStr(dtSaleRet.Rows(intcnt)("TaxID")))
                                    Col.Add(decAmt & "~" & dtSaleRet.Rows(intcnt)("VatPer") & "~" & dtSaleRet.Rows(intcnt)("TaxID"), CStr(dtSaleRet.Rows(intcnt)("TaxID")))
                                End If
                            End If
                        Next

                        If Not dtOtherChgTax Is Nothing Then
                            Dim DvOther() As Data.DataRow
                            DvOther = dtOtherChgTax.Select("ICURRENT_AMD<>'X'")

                            For intcnt = 0 To DvOther.Length - 1
                                Dim strTaxID() As String = DvOther(intcnt)("Tax_Id").ToString.Split("/")

                                If strTaxID(0) <> "-1" Then
                                    If strTaxID(0) <> "" Then
                                        If Col.Contains(CStr(strTaxID(0))) = False Then
                                            Col.Add(DvOther(intcnt)("OtherAmount") & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0), CStr(strTaxID(0)))
                                        Else
                                            Dim strItem As String = Col.Item(CStr(strTaxID(0)))
                                            Dim strSplit As String() = strItem.Split("~")
                                            decAmt = DvOther(intcnt)("OtherAmount") + CDec(strSplit(0).ToString)
                                            decAmt = Math.Round(CDbl(decAmt), 2)
                                            Col.Remove(CStr(strTaxID(0)))
                                            Col.Add(decAmt & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0), CStr(strTaxID(0)))
                                        End If
                                    End If
                                End If
                            Next
                        End If


                        dt.Rows.Clear()
                        For intcnt = 1 To Col.Count
                            For intcnt1 = 1 To intSameState
                                dr = dt.NewRow
                                Dim strItem As String = Col.Item(intcnt).ToString
                                Dim strSplit As String() = strItem.Split("~")
                                ' dr("%") = CDec(strSplit(1).ToString)
                                dr("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                dr("TaxID") = CInt(strSplit(2).ToString)
                                'dr("Amount") = Format((CDbl(dr("Ass.Value")) - (((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)))), "F")
                                If intSameState = 1 Then   'For applying GST Within Same or Different state Umai 24-Jun-2017
                                    dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
                                    dr("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), 2), "F")
                                    dr("TaxTypeID") = ModuleEnum.GSTEnum.IGST
                                    dr("TaxType") = ModuleEnum.GSTEnum.IGST.ToString
                                Else
                                    dr("%") = Format(Math.Round((CDec(strSplit(1).ToString) / 2), 2), "F")
                                    dr("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * (CDec(strSplit(1).ToString) / 2)), 2), "F")
                                    If intcnt1 = 1 Then
                                        dr("TaxTypeID") = ModuleEnum.GSTEnum.CGST
                                        dr("TaxType") = ModuleEnum.GSTEnum.CGST.ToString
                                    Else
                                        dr("TaxTypeID") = ModuleEnum.GSTEnum.SGST
                                        dr("TaxType") = ModuleEnum.GSTEnum.SGST.ToString
                                    End If
                                End If
                                'dr("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), 2), "F")
                                dr("SalesReturnTaxID") = 0
                                dr("ICURRENT_AMD") = "I"
                                dt.Rows.Add(dr)
                                dt.AcceptChanges()
                            Next
                        Next

                        HttpContext.Current.Session("SalReturnTax" + "_" + GID) = dt
                    Else
                        If isvat.Checked = True Then
                            'For intcnt = 0 To dtSaleRet.Rows.Count - 1
                            '    If Not IsDBNull(dtSaleRet.Rows(intcnt)("TaxID")) Then 'shan
                            '        If Col.Contains(CStr(dtSaleRet.Rows(intcnt)("TaxID"))) = False Then
                            '            Col.Add(dtSaleRet.Rows(intcnt)("Amount") & "~" & dtSaleRet.Rows(intcnt)("VatPer") & "~" & dtSaleRet.Rows(intcnt)("TaxID"), CStr(dtSaleRet.Rows(intcnt)("TaxID")))
                            '            '    End If
                            '        Else
                            '            '    If Not IsDBNull(dtSaleRet.Rows(intcnt)("TaxID")) Then
                            '            Dim strItem As String = Col.Item(CStr(dtSaleRet.Rows(intcnt)("TaxID")))
                            '            Dim strSplit As String() = strItem.Split("~")
                            '            decAmt = Format(dtSaleRet.Rows(intcnt)("Amount") + CDec(strItem(0).ToString), "F")
                            '            Col.Remove(CStr(dtSaleRet.Rows(intcnt)("TaxID")))
                            '            Col.Add(decAmt & "~" & dtSaleRet.Rows(intcnt)("VatPer") & "~" & dtSaleRet.Rows(intcnt)("TaxID"), CStr(dtSaleRet.Rows(intcnt)("TaxID")))
                            '        End If
                            '    End If
                            'Next

                            For intcnt = 0 To dtSaleRet.Rows.Count - 1
                                If Not IsDBNull(dtSaleRet.Rows(intcnt)("TaxID")) Then
                                    If Col.Contains(CStr(dtSaleRet.Rows(intcnt)("TaxID"))) = False Then
                                        Col.Add(dtSaleRet.Rows(intcnt)("Amount") & "~" & dtSaleRet.Rows(intcnt)("VatPer") & "~" & dtSaleRet.Rows(intcnt)("TaxID"), CStr(dtSaleRet.Rows(intcnt)("TaxID")))
                                    Else
                                        Dim strItem As String = Col.Item(CStr(dtSaleRet.Rows(intcnt)("TaxID")))
                                        Dim strSplit As String() = strItem.Split("~")
                                        decAmt = dtSaleRet.Rows(intcnt)("Amount") + CDec(strSplit(0).ToString)
                                        Col.Remove(CStr(dtSaleRet.Rows(intcnt)("TaxID")))
                                        Col.Add(decAmt & "~" & dtSaleRet.Rows(intcnt)("VatPer") & "~" & dtSaleRet.Rows(intcnt)("TaxID"), CStr(dtSaleRet.Rows(intcnt)("TaxID")))
                                    End If
                                End If
                            Next


                            If Not dtOtherChgTax Is Nothing Then
                                Dim DvOther() As Data.DataRow
                                DvOther = dtOtherChgTax.Select("ICURRENT_AMD<>'X'")

                                For intcnt = 0 To DvOther.Length - 1
                                    Dim strTaxID() As String = DvOther(intcnt)("Tax_Id").ToString.Split("/")

                                    If strTaxID(0) <> "-1" Then
                                        If strTaxID(0) <> "" Then
                                            If Col.Contains(CStr(strTaxID(0))) = False Then
                                                Col.Add(DvOther(intcnt)("OtherAmount") & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0), CStr(strTaxID(0)))
                                            Else
                                                Dim strItem As String = Col.Item(CStr(strTaxID(0)))
                                                Dim strSplit As String() = strItem.Split("~")
                                                decAmt = DvOther(intcnt)("OtherAmount") + CDec(strSplit(0).ToString)
                                                decAmt = Math.Round(CDbl(decAmt), 2)
                                                Col.Remove(CStr(strTaxID(0)))
                                                Col.Add(decAmt & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0), CStr(strTaxID(0)))
                                            End If
                                        End If
                                    End If
                                Next
                            End If

                            dt.Rows.Clear()
                            For intcnt = 1 To Col.Count
                                dr = dt.NewRow
                                Dim strItem As String = Col.Item(intcnt).ToString
                                Dim strSplit As String() = strItem.Split("~")
                                dr("%") = CDec(strSplit(1).ToString)
                                dr("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                dr("TaxType") = ModuleEnum.GSTEnum.IsVat.ToString
                                dr("TaxTypeID") = ModuleEnum.GSTEnum.IsVat
                                'dr("Amount") = Format((CDbl(dr("Ass.Value")) - (((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)))), "F")
                                dr("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), 2), "F")
                                dr("TaxID") = CInt(strSplit(2).ToString)
                                dr("SalesReturnTaxID") = 0
                                dr("ICURRENT_AMD") = "I"
                                dt.Rows.Add(dr)
                                dt.AcceptChanges()
                            Next

                            HttpContext.Current.Session("SalReturnTax" + "_" + GID) = dt
                        Else
                            ' If isvat.Checked <> False Then
                            If cboTax.Text <> "-1" Then

                                dt.Rows.Clear()
                                dr = dt.NewRow
                                Dim ds As New DataSet
                                Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboTax.Text, 0)
                                ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

                                dr("%") = ds.Tables("Tax").Rows(0)("Tax")

                                If Not dtSaleRet Is Nothing Then
                                    If dtSaleRet.Rows.Count > 0 Then
                                        If Not IsDBNull(dtSaleRet.Rows(intcnt)("Amount")) Then 'shan
                                            For intcnt = 0 To dtSaleRet.Rows.Count - 1
                                                decAmt = decAmt + dtSaleRet.Rows(intcnt)("Amount")
                                            Next
                                        End If
                                    End If
                                End If

                                'If Not dtOtherChgTax Is Nothing Then
                                '    Dim DvOther() As Data.DataRow
                                '    DvOther = dtOtherChgTax.Select("ICURRENT_AMD<>'X'")

                                '    For intcnt = 0 To DvOther.Length - 1
                                '        Dim strTaxID() As String = DvOther(intcnt)("Tax_Id").ToString.Split("/")

                                '        If strTaxID(0) <> "-1" Then
                                '            If strTaxID(0) <> "" Then
                                '                If Col.Contains(CStr(strTaxID(0))) = False Then
                                '                    Col.Add(DvOther(intcnt)("OtherAmount") & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0), CStr(strTaxID(0)))
                                '                Else
                                '                    Dim strItem As String = Col.Item(CStr(strTaxID(0)))
                                '                    Dim strSplit As String() = strItem.Split("~")
                                '                    decAmt = DvOther(intcnt)("OtherAmount") + CDec(strSplit(0).ToString)
                                '                    decAmt = Math.Round(CDbl(decAmt), 2)
                                '                    Col.Remove(CStr(strTaxID(0)))
                                '                    Col.Add(decAmt & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0), CStr(strTaxID(0)))
                                '                End If
                                '            End If
                                '        End If
                                '    Next
                                'End If

                                If Not dtOtherChgTax Is Nothing Then
                                    Dim DvOther() As Data.DataRow
                                    DvOther = dtOtherChgTax.Select("ICURRENT_AMD<>'X'")
                                    For intcnt = 0 To DvOther.Length - 1
                                        Dim strTaxID() As String = DvOther(intcnt)("Tax_Id").ToString.Split("/")

                                        If strTaxID(0) <> "-1" Then
                                            If Not IsDBNull(DvOther(intcnt)("OtherAmount")) Then
                                                decAmt = decAmt + DvOther(intcnt)("OtherAmount")
                                            End If
                                        End If
                                    Next
                                End If

                                'dt.Rows.Clear()
                                'dr = dt.NewRow
                                'Dim ds As New DataSet
                                'Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboTax.Text, 0)
                                'ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

                                'dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                                dr("Ass.Value") = Format(Math.Round(decAmt, 2), "F")
                                dr("TaxType") = ModuleEnum.GSTEnum.NonVat.ToString
                                dr("TaxTypeID") = ModuleEnum.GSTEnum.NonVat
                                dr("Amount") = Format(Math.Round((decAmt / 100) * dr("%"), 2), "F")
                                dr("TaxID") = cboTax.Text
                                dr("SalesReturnTaxID") = 0
                                dr("ICURRENT_AMD") = "I"
                                dt.Rows.Add(dr)
                                dt.AcceptChanges()
                                HttpContext.Current.Session("SalReturnTax" + "_" + GID) = dt

                            End If
                        End If
                    End If
                    End If


                Dim DVFin As New DataView
                DVFin = dt.DefaultView
                DVFin.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U'"
                'dbac.fn_UpdateDetail_Dt_NDX(dt)
                Dim lblTax As Label = CType(ParentObj.Parent.FindControl("lblTax"), Label)
                Dim upnlTax As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlTax"), UpdatePanel)
                If DVFin.Count > 0 Then
                    lblTax.Style.Add("display", "block")
                    upnlTax.Update()
                Else
                    lblTax.Style.Add("display", "none")
                    upnlTax.Update()
                End If
                gvtax.DataSource = DVFin
                gvtax.DataBind()

                pnltax.Update()
            End If
            CalculateTotals()
        Catch ex As Exception
            'lblerrmsg.Text = ex.Message
        End Try

    End Sub
    Public Sub CalculateTotals()
        Try
            Dim hidCustomerStateID As HiddenField = CType(ParentObj.Parent.FindControl("hidCustomerStateID"), HiddenField)
            Dim intSameState As Integer
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            If CInt(hidCustomerStateID.Value) = CInt(HttpContext.Current.Session("BranchStateID")) Then
                intSameState = 2
            Else
                intSameState = 1
            End If
            Dim dbltotothamt As Double, totalamt As Double, totaltaxamt As Double, j As Integer
            Dim dbltotgrandamt As Double
            Dim Dvaq() As Data.DataRow
            Dim dt As DataTable = CType(HttpContext.Current.Session("SessSalesRet" + "_" + GID), System.Data.DataTable)
            Dim dblTaxOtherCharge As Double = 0
            'If Not HttpContext.Current.Session("SessSalesRet") Is Nothing Then
            '    Dim dt As DataTable
            '    dt = CType(HttpContext.Current.Session("SessSalesRet"), DataTable)
            '    If Not dt Is Nothing Then
            '        If dt.Rows.Count > 0 Then
            '            'Dvaq = dt.DefaultView
            '            'Dvaq.RowFilter = "ICURRENT_AMD<>'D'"
            '            dbac.fn_UpdateDetail_Dt_DX(dt)
            '            For j = 0 To dt.Rows.Count - 1
            '                If Not IsDBNull(dt.Rows(j)("Amount")) Then
            '                    totalamt += dt.Rows(j)("Amount")
            '                End If
            '            Next
            '        End If
            '    End If
            'End If
            If Not HttpContext.Current.Session("SessSalesRet" + "_" + GID) Is Nothing Then

                Dvaq = dt.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")

                For j = 0 To Dvaq.Length - 1
                    totalamt += Dvaq(j)("Amount")
                Next
            End If


            Dim dttax As DataTable = CType(HttpContext.Current.Session("SalReturnTax" + "_" + GID), System.Data.DataTable)

            'If Not HttpContext.Current.Session("SalReturnTax") Is Nothing Then
            '    'Dvaq = dttax.DefaultView
            '    'Dvaq.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U' OR ICURRENT_AMD='N'"
            '    Dim drTax() As DataRow
            '    drTax = dbac.fn_UpdateDetail_Dt_NDX(dttax)
            '    For j = 0 To drTax.Length - 1
            '        totalamt += drTax(j)("Ass.Value")
            '        totaltaxamt += drTax(j)("Amount")
            '    Next
            'End If
            If Not HttpContext.Current.Session("SalReturnTax" + "_" + GID) Is Nothing Then

                Dvaq = dttax.Select("ICURRENT_AMD='I' OR ICURRENT_AMD='U' OR ICURRENT_AMD='N'")
                For j = 0 To Dvaq.Length - 1
                    If intSameState = 1 Then
                        'totalamt += Dvaq(j)("Ass.Value")
                        totaltaxamt += Dvaq(j)("Amount")
                    Else
                        If (Dvaq(j)("TaxTypeID") <> 3) Then
                            'totalamt += Dvaq(j)("Ass.Value")
                        End If
                        totaltaxamt += Dvaq(j)("Amount")
                    End If

                Next
            End If

            Dim dtother As System.Data.DataTable
            dtother = CType(HttpContext.Current.Session("SalReturnOthCharge" + "_" + GID), System.Data.DataTable)
            Dim intj As Integer
            'Dim drOther() As DataRow
            'If (Not HttpContext.Current.Session("SalReturnOthCharge") Is Nothing) Then
            '    drOther = dbac.fn_UpdateDetail_Dt_DX(dtother)
            '    For intj = 0 To drOther.Length - 1
            '        dbltotothamt += CDbl(drOther(intj)("OtherAmount"))
            '    Next
            'End If



            If (Not HttpContext.Current.Session("SalReturnOthCharge" + "_" + GID) Is Nothing) Then
                Dvaq = dtother.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
                For intj = 0 To Dvaq.Length - 1
                    Dim strTaxableID() As String = Dvaq(intj)("OtherCharges_Id").ToString.Split("/")
                    If strTaxableID(1) = 1 Then
                        dblTaxOtherCharge += Format(CDbl(Dvaq(intj)("OtherAmount")), "F")
                    Else
                        dbltotothamt += Format(CDbl(Dvaq(intj)("OtherAmount")), "F")
                    End If

                    'For intj = 0 To Dvaq.Length - 1
                    '    dbltotothamt += CDbl(Dvaq(intj)("OtherAmount"))
                Next
            End If

            Dim pnlGridTotal As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlGridTotal"), UpdatePanel)
            Dim gvtotal As GridView = CType(ParentObj.Parent.FindControl("gvtotal"), GridView)

            Dim dttot As New DataTable()
            Dim drtot As DataRow
            Dim Description As New DataColumn("Description")
            Dim Amount As New DataColumn("Amount")

            dttot.Columns.Add(Description)
            dttot.Columns.Add(Amount)
            drtot = dttot.NewRow
            drtot("Description") = "Total Amount"
            drtot("Amount") = Format(totalamt, "F")
            dttot.Rows.Add(drtot)

            drtot = dttot.NewRow
            drtot("Description") = "Total Taxable Other Amount"
            drtot("Amount") = Format(dblTaxOtherCharge, "F")
            dttot.Rows.Add(drtot)

            drtot = dttot.NewRow
            drtot("Description") = "Total Tax Amount"
            drtot("Amount") = Format(totaltaxamt, "F")
            dttot.Rows.Add(drtot)

            drtot = dttot.NewRow
            drtot("Description") = "Total Non Taxable Other Amount"
            drtot("Amount") = Format(dbltotothamt, "F")
            dttot.Rows.Add(drtot)

            'drtot = dttot.NewRow
            'drtot("Description") = "Total Other Amount"
            'drtot("Amount") = Format(dbltotothamt, "F")
            'dttot.Rows.Add(drtot)
            'drtot = dttot.NewRow

           



            'dbltotgrandamt = Math.Round(dbltotothamt, 2) + Math.Round(totaltaxamt, 2) + Math.Round(totalamt, 2) + Math.Round(dblTaxOtherCharge, 2)
            'drtot = dttot.NewRow
            'drtot("Description") = "Grand Total Amount"

            'dbltotgrandamt = Format(dbltotothamt + totaltaxamt + totalamt, "F")


            'Nathan
            ''Dim strdbltotgrandamt As String = CStr(dbltotgrandamt)
            ''Dim strGrandTotalSplit() As String = strdbltotgrandamt.Split(".")
            ''If strGrandTotalSplit.Length > 1 Then
            ''    If CDbl(strGrandTotalSplit(1)) > 50 Then
            ''        drtot("Amount") = Format(Math.Ceiling(dbltotgrandamt), "F")
            ''    Else
            ''        drtot("Amount") = Format(Math.Floor(dbltotgrandamt), "F")
            ''    End If
            ''Else



            Dim dbltamt As Double = 0
            dbltamt = Math.Round(dbltotothamt, 2) + Math.Round(totaltaxamt, 2) + Math.Round(totalamt, 2) + Math.Round(dblTaxOtherCharge, 2)

            drtot = dttot.NewRow
            drtot("Description") = "Sub Total Amount"
            drtot("Amount") = Format(dbltamt, "F")
            dttot.Rows.Add(drtot)
            Dim tot As Decimal = Format(dbltamt, "F")
            drtot = dttot.NewRow
            drtot("Description") = "Round Off"
            Dim strTot As String = CStr(tot)
            Dim strTotSplit() As String = strTot.Split(".")
            If strTotSplit.Length > 1 Then
                If CDbl(strTotSplit(1)) >= 50 Then
                    drtot("Amount") = Format(Math.Ceiling(tot) - (tot), "F")
                Else
                    drtot("Amount") = Format(Math.Floor(tot) - (tot), "F")
                End If
            Else
                drtot("Amount") = 0
            End If
            dttot.Rows.Add(drtot)
            drtot = dttot.NewRow
            drtot("Description") = "Grand Total Amount"
            If strTotSplit.Length > 1 Then
                If CDbl(strTotSplit(1)) >= 50 Then
                    drtot("Amount") = Format(Math.Ceiling(tot), "F")
                Else
                    drtot("Amount") = Format(Math.Floor(tot), "F")
                End If
            Else
                drtot("Amount") = Format(tot, "F")
            End If

            'hidGrandTotalAmount.Value = drtot("Amount")
            'lblGrandTotalAmount.Text = hidGrandTotalAmount.Value
            'pnlHidden.Update()
            'drtot("Amount") = Format(dbltotgrandamt, "F")
            ' ''End If
            'Nathan
            dttot.Rows.Add(drtot)
            dttot.AcceptChanges()
            gvtotal.DataSource = dttot
            gvtotal.DataBind()
            pnlGridTotal.Update()
        Catch ex As Exception
            'lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Sub HideCol(ByVal GVIdeaGrid As GridView)
        Try
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim chkvat As CheckBox = CType(ParentObj.Parent.FindControl("chkVat"), CheckBox)
            Dim chkIsGST As CheckBox = CType(ParentObj.Parent.FindControl("chkIsGST"), CheckBox)
            Dim inti As Integer

            'If chkvat.Checked = False Then
            '    headerRow.Cells(headerRow.Cells.Count - 5).Style.Add("display", "none")
            '    GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 5).Style.Add("display", "none")
            '    For inti = 0 To GVIdeaGrid.Rows.Count - 1
            '        GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 5).Style.Add("display", "none")
            '    Next
            'Else
            '    headerRow.Cells(headerRow.Cells.Count - 5).Style.Add("display", "block")
            '    GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 5).Style.Add("display", "block")
            '    For inti = 0 To GVIdeaGrid.Rows.Count - 1
            '        GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 5).Style.Add("display", "block")
            '    Next
            'End If

            If chkvat.Checked = True Or chkIsGST.Checked = True Then
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 11).HeaderStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 11).ItemStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 11).FooterStyle.CssClass = "viscol"
            Else
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 11).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 11).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 11).FooterStyle.CssClass = "hiddencol"
            End If
            Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
            Dim btnGridClear As Button = CType(usrctrlSecondLevel.FindControl("btnClear"), Button)
            Dim hidIRN As HiddenField = CType(ParentObj.Parent.FindControl("hidIRN"), HiddenField)
            Dim hidEInvoice As HiddenField = CType(ParentObj.Parent.FindControl("hidEInvoice"), HiddenField)

            If hidEInvoice.Value = "1" Then
                If hidIRN.Value <> "" Then
                    btnGridAdd.Style.Add("display", "none")
                    btnGridClear.Style.Add("display", "none")

                    headerRow.Cells(headerRow.Cells.Count - 1).Style.Add("display", "none")
                    GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 1).Style.Add("display", "none")
                    For inti = 0 To GVIdeaGrid.Rows.Count - 1
                        GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 1).Style.Add("display", "none")
                    Next

                    headerRow.Cells(headerRow.Cells.Count - 2).Style.Add("display", "none")
                    GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 2).Style.Add("display", "none")
                    For inti = 0 To GVIdeaGrid.Rows.Count - 1
                        GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 2).Style.Add("display", "none")
                    Next
                Else
                    btnGridAdd.Style.Add("display", "table-cell")
                    btnGridClear.Style.Add("display", "table-cell")

                    headerRow.Cells(headerRow.Cells.Count - 1).Style.Add("display", "table-cell")
                    GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 1).Style.Add("display", "table-cell")
                    For inti = 0 To GVIdeaGrid.Rows.Count - 1
                        GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 1).Style.Add("display", "table-cell")
                    Next

                    headerRow.Cells(headerRow.Cells.Count - 2).Style.Add("display", "table-cell")
                    GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 2).Style.Add("display", "table-cell")
                    For inti = 0 To GVIdeaGrid.Rows.Count - 1
                        GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 2).Style.Add("display", "table-cell")
                    Next
                End If
            End If
        Catch ex As Exception
            '  lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub HideCol1() Implements ITIdeaGRIDEvents.HideCol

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
        dt = CType(HttpContext.Current.Session("SessSalesRet" + "_" + GID), DataTable)

        If dt.Rows.Count > 0 Then
            For intI As Integer = 0 To dt.Rows.Count - 1
                strParams = dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strAsOnDate, 1)
                strParams &= dbac.fn_concat("FYear ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                strParams &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dt.Rows(intI)("ItemID"), 1)
                strParams &= dbac.fn_concat("IsBook", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1) 'IsBook = 1 -->Not To consider Re OrderLevel
                strParams &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                strParams &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.SALESRETURN, 0)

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
        Dim dtSerialNO As DataTable = CType(HttpContext.Current.Session("DT_SalesRetSNoSummary" + "_" + GID), DataTable)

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
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
            Dim dtSnoSummary As New DataTable
            dtSnoSummary = CType(HttpContext.Current.Session("DT_SalesRetSNoSummary" + "_" + GID), DataTable)
            Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
            Dim dtSerialNo As New DataTable
            dtSerialNo = CType(HttpContext.Current.Session("DT_SalesRetSerialNo" + "_" + GID), DataTable)
            Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
            Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)

            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtitemid As HiddenField = CType(headerRow.FindControl("txt_Itemid"), HiddenField)


            If dtSerialNo.Rows.Count > 0 Then
                For intIndex = 0 To dtSerialNo.Rows.Count - 1
                    If Val(dtSerialNo.Rows(intIndex)("Quantity")) > 0 And dtSerialNo.Rows(intIndex)("SerialNo") <> "" And RepNull(dtSerialNo.Rows(intIndex)("ItemID")) = RepNull(txtitemid.Value) Then
                        dtSnoSummary.ImportRow(dtSerialNo.Rows(intIndex))
                    End If
                Next
                dtSnoSummary.AcceptChanges()
            End If

            dtSerialNo.Rows.Clear()
            dtSerialNo.AcceptChanges()
            'Serial No Row Item
            HttpContext.Current.Session("DT_SalesRetSerialNo" + "_" + GID) = dtSerialNo
            grdSerialNo.DataSource = dtSerialNo
            grdSerialNo.DataBind()
            upnlSerialNo.Update()
            'Serial No Summary
            HttpContext.Current.Session("DT_SalesRetSNoSummary" + "_" + GID) = dtSnoSummary
            grdSNOSummary.DataSource = dtSnoSummary
            grdSNOSummary.DataBind()
            grdSNOSummary.Style.Add("display", "block")
            upnlSNOSummary.Update()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub

    Public Sub sb_SerialBeforeRowDelete(ByVal intRow As Short)
        Dim intIndex As Integer
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim dtDC As DataTable = CType(HttpContext.Current.Session("SessSalesRet" + "_" + GID), DataTable)
        Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
        Dim dtSnoSummary As New DataTable
        dtSnoSummary = CType(HttpContext.Current.Session("DT_SalesRetSNoSummary" + "_" + GID), DataTable)
        Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
        Dim dtSerialNo As New DataTable
        dtSerialNo = CType(HttpContext.Current.Session("DT_SalesRetSerialNo" + "_" + GID), DataTable)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)

        For intIndex = dtSnoSummary.Rows.Count - 1 To 0 Step -1
            If dtSnoSummary.Rows(intIndex)("VoucherDetailID") = dtDC.Rows(intRow)("SaleDetailID") Then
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
        HttpContext.Current.Session("DT_SalesRetSNoSummary" + "_" + GID) = dtSnoSummary
        grdSNOSummary.DataSource = dtSnoSummary
        grdSNOSummary.DataBind()
        upnlSNOSummary.Update()
    End Sub

    Public Sub sb_SerialBeforeRowEdit(ByVal intRow As Short)
        Dim dtDCret As New DataTable
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        dtDCret = CType(HttpContext.Current.Session("SessSalesRet" + "_" + GID), DataTable)
        Dim hidid As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidid"), HtmlInputHidden)
        Dim HidSerialType As HiddenField = CType(ParentObj.Parent.FindControl("HidSerialType"), HiddenField)
        Dim intIndex As Integer
        Dim dtSerialNo As DataTable = CType(HttpContext.Current.Session("DT_SalesRetSerialNo" + "_" + GID), DataTable)
        dtSerialNo.Rows.Clear()
        dtSerialNo.AcceptChanges()
        Dim dtSNoSummary As DataTable = CType(HttpContext.Current.Session("DT_SalesRetSNoSummary" + "_" + GID), DataTable)
        Dim HidAllowedInvQty As HiddenField = CType(ParentObj.Parent.FindControl("HidAllowedInvQty"), HiddenField)
        Dim HidInvPack As HiddenField = CType(ParentObj.Parent.FindControl("HidInvPack"), HiddenField)
        Dim hid_RowEdit As HiddenField = CType(ParentObj.Parent.FindControl("hid_RowEdit"), HiddenField)
        Dim HidSerialFlag As HiddenField = CType(ParentObj.Parent.FindControl("HidSerialFlag"), HiddenField)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim pnlHidden As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlHidden"), UpdatePanel)
        Dim dblQuantity As Double

        Try

            For intIndex = 0 To dtSNoSummary.Rows.Count - 1
                If dtSNoSummary.Rows(intIndex)("VoucherDetailID") = RepNull(dtDCret.Rows(intRow)("SaleDetailID")) And RepNull(dtSNoSummary.Rows(intIndex)("ItemID")) = RepNull(dtDCret.Rows(intRow)("ItemId")) Then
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
            HttpContext.Current.Session("DT_SalesRetSerialNo" + "_" + GID) = dtSerialNo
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
            dtSnoSummary = CType(HttpContext.Current.Session("DT_SalesRetSNoSummary" + "_" + GID), DataTable)
            Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
            Dim dtSerialNo As New DataTable
            dtSerialNo = CType(HttpContext.Current.Session("DT_SalesRetSerialNo" + "_" + GID), DataTable)
            Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
            Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)
            Dim dtSalRet As New DataTable
            dtSalRet = CType(HttpContext.Current.Session("SessSalesRet" + "_" + GID), DataTable)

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
                        If Val(dtSerialNo.Rows(intIndex)("Quantity")) > 0 And dtSerialNo.Rows(intIndex)("SerialNo") <> "" And RepNull(dtSerialNo.Rows(intIndex)("ItemID")) = RepNull(dtSalRet.Rows(intRow)("ItemId")) Then
                            dtSnoSummary.ImportRow(dtSerialNo.Rows(intIndex))
                        End If
                    End If
                Next
                dtSnoSummary.AcceptChanges()
            End If
            dtSerialNo.Rows.Clear()
            dtSerialNo.AcceptChanges()
            'Serial No Row Item
            HttpContext.Current.Session("DT_SalesRetSerialNo" + "_" + GID) = dtSerialNo
            grdSerialNo.DataSource = dtSerialNo
            grdSerialNo.DataBind()
            upnlSerialNo.Update()

            'Serial No Summary
            If Not HttpContext.Current.Session("SalesRetserialSummDelFlag" + "_" + GID) Is Nothing Then
                Dim strDelID As String = ""
                If Not HttpContext.Current.Session("DT_SalesRetSerialNoID" + "_" + GID) Is Nothing Then
                    strDelID = HttpContext.Current.Session("DT_SalesRetSerialNoID" + "_" + GID)
                End If

                Dim strDel As String = HttpContext.Current.Session("SalesRetserialSummDelFlag" + "_" + GID)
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
                                HttpContext.Current.Session("DT_SalesRetSerialNoID" + "_" + GID) = strDelID
                            End If

                            dtSnoSummary.Rows(inti).Delete()
                            dtSnoSummary.AcceptChanges()
                            Exit For
                        End If
                    Next
                Next
                dtSnoSummary.AcceptChanges()
            End If
            HttpContext.Current.Session("SalesRetserialSummDelFlag" + "_" + GID) = Nothing
            HttpContext.Current.Session("DT_SalesRetSNoSummary" + "_" + GID) = dtSnoSummary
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
        dtSerialNo = CType(HttpContext.Current.Session("DT_SalesRetSerialNo"), DataTable)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim pnlSerialNo As Panel = CType(ParentObj.Parent.FindControl("pnlSerialNo"), Panel)
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        If Not dtSerialNo Is Nothing Then
            dtSerialNo.Rows.Clear()
            dtSerialNo.AcceptChanges()
        End If
        lblQtyErrMsg.Text = ""
        HttpContext.Current.Session("DT_SalesRetSerialNo" + "_" + GID) = dtSerialNo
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
