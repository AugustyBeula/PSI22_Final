Imports Microsoft.VisualBasic
Imports System.Data
Public Class Grid_PurchaseReturn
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
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    End Sub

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

    '  Public Sub sb_LoadItems(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label, ByVal txtChangeIndex As TextBox, ByVal cbo_against As Integer, ByVal hid_Supplier As Integer, ByVal hid_pr As Integer, ByVal AMDVC As UserControl) ' ByVal hidRightsRate As String, ByVal hidRightsQty As String)
    Public Sub sb_LoadItems(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label, ByVal txtChangeIndex As TextBox, ByVal cbo_against As DropDownList, ByVal hid_Supplier As HtmlInputHidden, ByVal hid_pr As String, ByVal AMDVC As UserControl)
        Try
            'Dim ds As DataSet = New DataSet()
            'Dim txt_Itemid As HiddenField
            'Dim txtItem As TextBox
            Dim txt_Rate As TextBox
            'Dim txt_uom As TextBox
            'Dim txt_uomid As HiddenField
            'Dim txt_Amount As TextBox
            Dim txt_Qty As TextBox
            'Dim txtPartnumber As TextBox
            'Dim txtUOMScale As HiddenField
            'Dim txttaxid As HiddenField
            'Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            'txtItem = CType(headerRow.FindControl("txt_Item"), TextBox)
            'txt_Itemid = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
            'txt_Rate = CType(headerRow.FindControl("txt_Rate"), TextBox)
            'txt_uom = CType(headerRow.FindControl("txt_uom"), TextBox)
            'txt_uomid = CType(headerRow.FindControl("txt_uomid"), HiddenField)
            'txt_Qty = CType(headerRow.FindControl("txt_Qty"), TextBox)
            'txt_Amount = CType(headerRow.FindControl("txt_amount"), TextBox)
            'txtPartnumber = CType(headerRow.FindControl("txt_Item_DetailId"), TextBox)
            'txtUOMScale = CType(headerRow.FindControl("txt_UOMScale"), HiddenField)
            'txttaxid = CType(headerRow.FindControl("txt_taxid"), HiddenField)


            'Dim txtNO As Usr_Ctrl_SearchListVer2

            'Dim ddItems As DropDownList
            'txtNO = CType(headerRow.FindControl("txt_NO"), Usr_Ctrl_SearchListVer2)
            ''ddItems = CType(headerRow.FindControl("dd_Item_DetailId"), DropDownList)
            'ddItems = CType(headerRow.FindControl("dd_Item_DetailId"), DropDownList)
            ''Dim cbo_against As DropDownList = CType(Me.Parent.FindControl("cboAgainst"), DropDownList)

            'If (txtChangeIndex.Text = "1") Then

            'End If
            'Dim dt As New DataTable
            ''Dim ds As New DataSet
            'Dim strparam As String = ""
            'strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, txtNO.UsrCtrlText, 1)
            'strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchId"), 1)
            'strparam &= dbac.fn_concat("year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("Finyear"), 1)
            'strparam &= dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_Supplier.Value, 1)
            'strparam &= dbac.fn_concat("PurchaseReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_pr, 0)
            'If (txtChangeIndex.Text = "1") Then
            '    If cbo_against.SelectedValue = 2 Then
            '        If cbo_against.SelectedItem.Value = 2 Then
            '            ds = dbac.fn_sp_DataSetTblNm("sp_00422_S_PurReceiptItems", strparam, "Items")
            '            If Not ds Is Nothing Then
            '                If (ds.Tables("items").Rows.Count > 0) Then
            '                    'dbac.sb_SelectInAssign(ddItems, "Name", "PurchaseReceiptDetailID", ds.Tables(0))
            '                    'shan
            '                    dbac.sb_SelectInAssign(ddItems, "itemcode", "PurchaseReceiptDetailID", ds.Tables("Items"))
            '                    'shan
            '                    '  ddItems.Attributes.Remove("disabled")
            '                    txtNO.Attributes.Add("disabled", True)
            '                    'assign it"
            '                End If
            '                If ds.Tables("items").Rows.Count = 1 Then
            '                    dbac.sb_SelectInList(ddItems, ds.Tables("items").Rows(0)("PurchaseReceiptDetailID"))
            '                    txtChangeIndex.Text = "2"
            '                End If
            '            End If
            '        End If
            '    End If
            '    ' ElseIf cbo_against.SelectedValue = 1 Then
            '    If cbo_against.SelectedItem.Value = 1 Then
            '        ds = dbac.fn_sp_DataSetTblNm("sp_00423_S_PurBillItems", strparam, "ItemsPB")
            '        txtChangeIndex.Text = "-1"
            '        If Not ds Is Nothing Then
            '            If (ds.Tables("itemsPB").Rows.Count > 0) Then
            '                dbac.sb_SelectInAssign(ddItems, "itemcode", "DCPurchaseBillDetailID", ds.Tables(0))
            '                ' ddItems.Attributes.Remove("disabled")
            '                txtNO.Attributes.Add("disabled", True)
            '                'assign it"
            '            End If
            '            If ds.Tables("itemsPB").Rows.Count = 1 Then
            '                dbac.sb_SelectInList(ddItems, ds.Tables("itemsPB").Rows(0)("DCPurchaseBillDetailID"))
            '                txtChangeIndex.Text = "2"
            '            End If
            '        End If
            '    End If
            'End If
            'If (txtChangeIndex.Text = "2") Then
            '    Dim txt_taxpercent As HiddenField
            '    Dim txt_taxid As HiddenField
            '    Dim txtDetailId As HiddenField
            '    Dim txt_ID As HiddenField
            '    strparam = ""
            '    txtDetailId = CType(headerRow.FindControl("txt_DetailId"), HiddenField)
            '    txt_taxpercent = CType(headerRow.FindControl("txt_taxpercent"), HiddenField)
            '    txt_taxid = CType(headerRow.FindControl("txt_taxid"), HiddenField)
            '    'error
            '    ' txt_returnableqty = CType(headerRow.FindControl("txt_returnableqty"), HiddenField)
            '    'error
            '    txt_ID = CType(headerRow.FindControl("txt_ID"), HiddenField)
            '    txtDetailId.Value = ddItems.SelectedItem.Value


            '    Dim strdata As String = ddItems.SelectedItem.Value
            '    Dim strsplit() As String
            '    strsplit = strdata.Split(":")

            '    ' Dim ds As DataSet = New DataSet()
            '    If cbo_against.SelectedItem.Value = 2 Then
            '        'strparam = dbac.fn_concat("PurchaseReceiptDetailId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddItems.SelectedItem.Value, 1)
            '        strparam = dbac.fn_concat("PurchaseReceiptDetailId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(1), 1)
            '        strparam &= dbac.fn_concat("PurchaseReturnid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_pr, 0)
            '        ds = dbac.fn_sp_DataSet("sp_00416_S_PurReceiptItemsDet", strparam)

            '    ElseIf cbo_against.SelectedItem.Value = 1 Then
            '        'strparam = dbac.fn_concat("DCPurchaseBillDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddItems.SelectedItem.Value, 1)
            '        strparam = dbac.fn_concat("DCPurchaseBillDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(1), 1)
            '        strparam &= dbac.fn_concat("PurchaseReturnid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_pr, 0)
            '        ds = dbac.fn_sp_DataSet("sp_00419_S_PurBillItemsDet", strparam)
            '    End If
            '    txtChangeIndex.Text = "-1"

            '    If Not ds Is Nothing Then
            '        If (ds.Tables(0).Rows.Count > 0) Then
            '            txtItem.Text = ds.Tables(0).Rows(0)("Name")
            '            '  txtItem.Text = ds.Tables(0).Rows(0)("partnumber")
            '            txt_Itemid.Value = ds.Tables(0).Rows(0)("itemid")
            '            txt_Rate.Text = ds.Tables(0).Rows(0)("rate")
            '            txt_uom.Text = ds.Tables(0).Rows(0)("uomname")
            '            txt_uomid.Value = ds.Tables(0).Rows(0)("uomid")
            '            txt_Qty.Text = ds.Tables(0).Rows(0)("quantity")
            '            txt_Amount.Text = ds.Tables(0).Rows(0)("rate") * ds.Tables(0).Rows(0)("quantity") ' ds.Tables(0).Rows(0)("amount")
            '            txt_taxpercent.Value = ds.Tables(0).Rows(0)("TaxPercent")
            '            txt_taxid.Value = ds.Tables(0).Rows(0)("TaxId")
            '            txt_ID.Value = ds.Tables(0).Rows(0)("ReceiptID")
            '            'error
            '            '   txt_returnableqty.Value = ds.Tables(0).Rows(0)("returnableQty")
            '            'error
            Dim hidRightsRate As HiddenField

            hidRightsRate = AMDVC.FindControl("hid_Rate")

            Dim hidRightsQty As HiddenField
            hidRightsQty = AMDVC.FindControl("hid_Qty")

            If (hidRightsRate.Value.ToLower = "y") Then
                txt_Rate.Attributes.Remove("disabled")
            Else
                txt_Rate.Attributes.Add("disabled", True)
            End If
            If (hidRightsQty.Value.ToLower = "y") Then
                txt_Qty.Attributes.Remove("disabled")
            Else
                txt_Qty.Attributes.Add("disabled", True)
            End If
            '        End If
            '    End If
            ' End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Sub sb_AferRowAdd(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label, ByVal cboAgainst As DropDownList)

    End Sub
    ' Sub sb_BeforeRowEdit(ByVal intRow As Int16, ByRef Cancel As Boolean, ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label, ByVal cbo_against As Integer, ByVal hid_Supplier As String, ByVal hid_pr As String, ByVal hidRightsRate As String, ByVal hidRightsQty As String, ByVal txtChangeIndex As TextBox)
    Public Sub BeforeRowEdit(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        'Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        'Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        'Dim usrAMDVC As UserControl
        'usrAMDVC = Me.ParentObj.FindControl("AMDVC")
        ''  hidRightsQty = usrAMDVC.FindControl("hid_Qty")
        'Dim hidRightsRate As HiddenField = usrAMDVC.FindControl("hid_Rate")
        ''CType(ParentObj.Parent.FindControl("hidRightsRate"), HiddenField)
        'Dim hidRightsQty As HiddenField = usrAMDVC.FindControl("hid_Qty")
        ''CType(ParentObj.Parent.FindControl("hidRightsQty"), HiddenField)
        'Dim hid_Supplier As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidSupplierID"), HtmlInputHidden)
        'Dim hid_pr As HiddenField = CType(ParentObj.Parent.FindControl("hidpr"), HiddenField)
        'Dim cbo_against As DropDownList = CType(ParentObj.Parent.FindControl("cboagainst"), DropDownList)

        'Dim dbac As New DBAccess.DBAccess
        'Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        'Dim txt_Rate As TextBox
        'Dim txt_Qty As TextBox
        'Dim txtNO As TextBox

        'Dim ddItems As DropDownList

        ''txt_Rate = CType(headerRow.FindControl("txt_Rate"), TextBox)
        ''txt_Qty = CType(headerRow.FindControl("txt_Qty"), TextBox)

        ''If (hidRightsRate.ToString = "y") Then
        ''    txt_Rate.Attributes.Remove("disabled")
        ''Else
        ''    txt_Rate.Attributes.Add("disabled", True)
        ''End If
        ' ''  If (hidRightsQty.ToLower = "y") Then
        ''If (hidRightsQty.ToString = "y") Then
        ''    txt_Qty.Attributes.Remove("disabled")
        ''Else
        ''    txt_Qty.Attributes.Add("disabled", True)
        ''End If

        'Dim ddItemDetailId As DropDownList
        'Dim strparam As String = ""
        'Dim ds As DataSet = New DataSet
        'Dim dtPurRet As DataTable = CType(HttpContext.Current.Session("SessPurRet"), DataTable)
        'Dim dt As New DataTable

        'ddItemDetailId = CType(headerRow.FindControl("dd_Item_DetailId"), DropDownList)
        'ddItems = CType(headerRow.FindControl("dd_Item_DetailId"), DropDownList)
        'ddItemDetailId.Items.Clear()
        ''If Not dtPurRet.Rows(intRow)("NO").ToString.IndexOf("/") = -1 Then
        ''    Dim stryearpo() As String
        ''    stryearpo = dtPurRet.Rows(intRow)("NO").ToString.Split("/")
        ''    strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, stryearpo(0), 1)
        ''Else
        ''    strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtPurRet.Rows(intRow)("NO"), 1)
        ''End If
        ''strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("Branchid"), 1)
        ''strparam &= dbac.fn_concat("year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("Finyear"), 1)
        ''strparam &= dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_Supplier.Value, 1)
        ''strparam &= dbac.fn_concat("PurchaseReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_pr.Value, 0)

        ''dt = fn_GetItems("sp_00416_S_PurReceiptItemsDet", "@PurchaseReceiptDetailid", dtPurRet.Rows(intRow)("Item_Detailid_id"))
        ''dbac.sb_SelectInAssign(ddItemDetailId, "Name", "PurchaseReceiptDetailID", dt)

        ''  strparam = dbac.fn_concat("PurchaseReceiptDetailid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_pr, 0)

        ''If cbo_against = "2" Then
        ''    ds = dbac.fn_sp_DataSetTblNm("sp_00416_S_PurReceiptItemsDet", strparam, "PurRet")
        ''    dbac.sb_SelectInAssign(ddItemDetailId, "Name", "PurchaseReceiptDetailID", ds.Tables("PurRet"))
        ''ElseIf cbo_against = "1" Then
        ''    ' ds = dbac.fn_sp_DataSetTblNm("sp_00418_S_PurBillItems", strparam, "PurRetPB")
        ''    ds = dbac.fn_sp_DataSetTblNm("sp_00419_S_PurBillItemsDet", strparam, "PurRetPB")
        ''    dbac.sb_SelectInAssign(ddItemDetailId, "Name", "PurchaseReceiptDetailID", ds.Tables("PurRetPB"))
        ''End If

        'If cbo_against.SelectedItem.Value = 2 Then
        '    ds = dbac.fn_sp_DataSetTblNm("sp_00422_S_PurReceiptItems", strparam, "Items")
        '    ddItems.Items.Clear()
        '    If Not ds Is Nothing Then
        '        If (ds.Tables("items").Rows.Count > 0) Then
        '            ' dbac.sb_SelectInAssign(ddItems, "Name", "PurchaseReceiptDetailID", ds.Tables(0))
        '            dbac.sb_SelectInAssign(ddItems, "itemcode", "PurchaseReceiptDetailID", ds.Tables(0))
        '            'bharathi
        '            dbac.sb_SelectIn_AddList(ddItems, dtPurRet.Rows(intRow)("Item_DetailId"), dtPurRet.Rows(intRow)("Item_DetailId_id"))
        '            ''bharathi
        '            'ddItems.Attributes.Remove("disabled")
        '            'txtNO.Attributes.Add("disabled", True)
        '            'assign it"
        '        Else
        '            dbac.sb_SelectIn_AddList(ddItems, dtPurRet.Rows(intRow)("Item_DetailId"), dtPurRet.Rows(intRow)("Item_DetailId_id"))
        '        End If
        '    Else
        '        dbac.sb_SelectIn_AddList(ddItems, dtPurRet.Rows(intRow)("Item_DetailId"), dtPurRet.Rows(intRow)("Item_DetailId_id"))
        '    End If

        '    ' ElseIf cbo_against.SelectedValue = 1 Then
        'ElseIf cbo_against.SelectedItem.Value = 1 Then
        '    ds = dbac.fn_sp_DataSetTblNm("sp_00423_S_PurBillItems", strparam, "ItemsPB")

        '    ' txtChangeIndex.Text = "-1"
        '    If Not ds Is Nothing Then
        '        If (ds.Tables("itemsPB").Rows.Count > 0) Then
        '            'dbac.sb_SelectInAssign(ddItems, "Name", "DCPurchaseBillDetailID", ds.Tables(0))
        '            dbac.sb_SelectInAssign(ddItems, "itemcode", "DCPurchaseBillDetailID", ds.Tables(0))
        '            dbac.sb_SelectIn_AddList(ddItems, dtPurRet.Rows(intRow)("Item_DetailId"), dtPurRet.Rows(intRow)("Item_DetailId_id"))
        '            'ddItems.Attributes.Remove("disabled")
        '            'txtNO.Attributes.Add("disabled", True)
        '            'assign it"
        '        Else
        '            dbac.sb_SelectIn_AddList(ddItems, dtPurRet.Rows(intRow)("Item_DetailId"), dtPurRet.Rows(intRow)("Item_DetailId_id"))
        '        End If
        '    Else
        '        dbac.sb_SelectIn_AddList(ddItems, dtPurRet.Rows(intRow)("Item_DetailId"), dtPurRet.Rows(intRow)("Item_DetailId_id"))
        '    End If
        'End If
        Try

            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim dtPurRet As DataTable = CType(HttpContext.Current.Session("SessPurRet" & "_" & GID), DataTable)
            If RepNull(dtPurRet.Rows(intRow)("SerialNoType")) <> "0" Then
                sb_SerialBeforeRowEdit(intRow)
            End If

            Dim pnlSerialNo As Panel = CType(ParentObj.Parent.FindControl("pnlSerialNo"), Panel)
            Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
            pnlSerialNo.Style.Add("Display", "None")
            upnlSerialNo.Update()

            objGridGen.sb_FocusTxt("txt_Qty", ParentObj, usrctrlSecondLevel)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    ' Sub sb_AferGridLoad(ByVal GVIdeaGrid As GridView, ByVal Purchaseid As Int16, ByVal lblerrmsg As Label, ByVal cbo_against As Integer)
    Sub sb_AferGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Dim strparam As String
        Dim ds As New DataSet
        Dim dttax As DataTable
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim dbac As New DBAccess.DBAccess

            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim btn_Item As Button = CType(headerRow.FindControl("btn_Item"), Button)
            Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
            Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
            '  Dim Purchaseid As HiddenField = CType(headerRow.FindControl("Purchaseid"), HiddenField)

            '  btn_Item.Attributes.Add("onclick", "fnOpenPopUp()")
            txtqty.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            txt_Rate.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            Dim cbo_against As DropDownList = CType(Me.ParentObj.FindControl("cboAgainst"), DropDownList)
            Dim dt As New DataTable
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            dt = CType(HttpContext.Current.Session("SessPurRet" & "_" & GID), DataTable)
            Dim dtPurRetSNo As New DataTable
            Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)
            Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
            If (HttpContext.Current.Request.QueryString("id") <> "0" And HttpContext.Current.Request.QueryString("id") <> Nothing) Then
                ' Dim strparam As String = ""
                Dim ArSQL As ArrayList = New ArrayList()
                Dim ArParam As ArrayList = New ArrayList()
                Dim ArTblNm As ArrayList = New ArrayList
                strparam = dbac.fn_concat("PurchaseReturnid", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Request.QueryString("id"), 1)
                strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 0)
                If (HttpContext.Current.Session("PurchaseReturnflag") <> Nothing) Then
                    ' ds = dbac.fn_sp_DataSetTblNm("SP_00415_S_PurRetItemDet", strparam, "PurRet")
                    ds = dbac.fn_sp_DataSetTblNm("SP_00416_S_PurRetItemDet", strparam, "PurRet")
                    If cbo_against.SelectedItem.Value = 2 Then
                        dt = ds.Tables("PurRet1")
                        dttax = ds.Tables("PurRet4")
                    ElseIf cbo_against.SelectedItem.Value = 1 Then
                        dt = ds.Tables("PurRet2")
                        dttax = ds.Tables("PurRet4")
                    End If
                    dtPurRetSNo = ds.Tables("PurRet5")
                    If dt.Rows.Count > 0 Then
                        HttpContext.Current.Session("SessPurRet" & "_" & GID) = dt
                        usrctrlSecondLevel.GridViewDataBind("SessPurRet" & "_" & GID)
                        objGridGen.sbSelectMaxUomScale("SessPurRet" & "_" & GID, usrctrThirdLevel)
                        HttpContext.Current.Session("PurReturnTax" & "_" & GID) = dttax
                    End If
                    If dtPurRetSNo.Rows.Count > 0 Then
                        HttpContext.Current.Session("DT_PurRetSNoSummary" & "_" & GID) = dtPurRetSNo
                        sb_SerialAfterGridLoad()
                    End If
                End If
            End If
            If (HttpContext.Current.Request.QueryString("id") <> "0" And HttpContext.Current.Request.QueryString("id") <> "" And HttpContext.Current.Session("PurchaseReturnflag") <> Nothing) Then
                objGridGen.sb_FocusDDL("txt_NO", ParentObj, usrctrlSecondLevel)
            End If
            LoadTaxGrid()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
        HideCol()
        'Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
        'txtqty.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
        'Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
        'txt_Rate.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
        'Dim ds As DataSet
        'Dim strparam As String
        'If (Purchaseid <> "0") Then
        '    strparam = ""
        '    strparam = dbac.fn_concat("PurchaseReturnid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("id"), 0)
        '    Dim cbo_against As DropDownList = CType(Me.Parent.FindControl("cboAgainst"), DropDownList)
    End Sub
    'Public Sub LoadTaxGrid(ByVal gvtax As GridView, ByVal chkvat As CheckBox, ByVal cbovat As DropDownList, ByVal hidpr As Integer, ByVal pnltax As UpdatePanel)
    Sub LoadTaxGrid()
        Try
            'Dim chkvat As CheckBox = CType(ParentObj.Parent.FindControl("chkVat"), CheckBox)
            'Dim cbovat As DropDownList = CType(ParentObj.Parent.FindControl("cboTax"), DropDownList)
            'Dim gvtax As GridView = CType(ParentObj.Parent.FindControl("gvtax"), GridView)
            'Dim pnltax As UpdatePanel = CType(ParentObj.Parent.FindControl("pnltax"), UpdatePanel)
            'Dim hidpr As HiddenField = CType(ParentObj.Parent.FindControl("hidpr"), HiddenField)
            'Dim dtPurBill As DataTable = CType(HttpContext.Current.Session("SessPurRet"), DataTable)
            Dim chkvat As CheckBox = CType(ParentObj.Parent.FindControl("chkVat"), CheckBox)
            Dim cbovat As DropDownList = CType(ParentObj.Parent.FindControl("cboTax"), DropDownList)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim dtPurBill As DataTable = CType(HttpContext.Current.Session("SessPurRet" & "_" & GID), DataTable)
            Dim gvtax As GridView = CType(ParentObj.Parent.FindControl("gvtax"), GridView)
            Dim pnltax As UpdatePanel = CType(ParentObj.Parent.FindControl("pnltax"), UpdatePanel)
            Dim hidpb As HiddenField = CType(ParentObj.Parent.FindControl("hidpr"), HiddenField)
            Dim cboGSTScheme As DropDownList = CType(ParentObj.Parent.FindControl("cboGSTScheme"), DropDownList)
            Dim chkGST As CheckBox = CType(ParentObj.Parent.FindControl("chkGST"), CheckBox)
            Dim hidSupplierStateID As HiddenField = CType(ParentObj.Parent.FindControl("hidSupplierStateID"), HiddenField)
            Dim IntGSTEmunCount As Integer
            Dim IntGSTEmun As Integer
            Dim dtOtherChgTax As DataTable = CType(HttpContext.Current.Session("PurRtn_OthCharge" & "_" & GID), DataTable)
            Dim cboAgainst As DropDownList = CType(ParentObj.Parent.FindControl("cboAgainst"), DropDownList)

            If cboAgainst.SelectedValue = 2 Then
                If cboGSTScheme.SelectedValue = 1 Or cboGSTScheme.SelectedValue = 5 Then
                    Dim dblAssValue As Double = "0.00"
                    Dim strCurrentMode As String = "ICURRENT_AMD='X'"
                    Dim i As Int16
                    If (dtPurBill.Rows.Count >= 1) Then
                        Dim drDel() As DataRow
                        drDel = dtPurBill.Select(strCurrentMode)
                        If (drDel.Length >= 1) Then
                            For i = 0 To drDel.Length - 1
                                Dim delIndex As Int16 = dtPurBill.Rows.IndexOf(drDel(i))
                                dtPurBill.Rows(delIndex).Delete()
                            Next
                        End If
                    End If
                    dtPurBill.AcceptChanges()

                    Dim dt As New DataTable
                    Dim dtSess As New DataTable
                    Dim dr As DataRow
                    Dim intcnt As Int16 = 0
                    Dim decAmt As Decimal
                    Dim Col As New Collection

                    dt.Columns.Add("TaxType", GetType(String))
                    dt.Columns.Add("%", GetType(Decimal))
                    dt.Columns.Add("Ass.Value", GetType(Decimal))
                    dt.Columns.Add("Amount", GetType(Decimal))
                    dt.Columns.Add("TaxID", GetType(Integer))
                    dt.Columns.Add("TaxTypeID", GetType(Integer))
                    dt.Columns.Add("PurchaseReturnTaxID", GetType(Integer))
                    dt.Columns.Add("ClassificationID", GetType(Integer))
                    dt.Columns.Add("ICURRENT_AMD", GetType(Char))

                    If hidpb.Value <> "0" Then

                        If chkGST.Checked = True Or chkvat.Checked = True Then

                            If chkGST.Checked = True Then
                                If cboGSTScheme.SelectedValue <> "5" Then
                                    If hidSupplierStateID.Value = HttpContext.Current.Session("BranchStateID") Then
                                        IntGSTEmunCount = 2
                                        IntGSTEmun = 2
                                    Else
                                        IntGSTEmunCount = 1
                                        IntGSTEmun = 3
                                    End If
                                Else
                                    IntGSTEmunCount = 1
                                    IntGSTEmun = 3
                                End If
                            Else
                                IntGSTEmunCount = 1
                                IntGSTEmun = 1
                            End If

                            Dim Dv() As Data.DataRow

                            Dv = dtPurBill.Select("ICURRENT_AMD<>'D'")
                            For intcnt = 0 To Dv.Length - 1
                                ' If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
                                If Col.Contains(CStr(Dv(intcnt)("TaxID"))) = False Then
                                    Col.Add(Dv(intcnt)("Amount") & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID") & "~" & Dv(intcnt)("ClassificationID"), CStr(Dv(intcnt)("TaxID")))
                                Else
                                    Dim strItem As String = Col.Item(CStr(Dv(intcnt)("TaxID")))
                                    Dim strSplit As String() = strItem.Split("~")
                                    dblAssValue = Format(Math.Round(CDec(Dv(intcnt)("Amount")), 2), "F")
                                    decAmt = dblAssValue + CDec(strSplit(0).ToString)
                                    Col.Remove(CStr(Dv(intcnt)("TaxID")))
                                    Col.Add(decAmt & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID") & "~" & Dv(intcnt)("ClassificationID"), CStr(Dv(intcnt)("TaxID")))
                                End If
                                ' End If
                            Next

                            If Not dtOtherChgTax Is Nothing Then
                                Dim DvOther() As Data.DataRow
                                DvOther = dbac.fn_UpdateDetail_Dt_DX(dtOtherChgTax)
                                For intcnt = 0 To DvOther.Length - 1
                                    Dim strTaxID() As String = DvOther(intcnt)("Tax_Id").ToString.Split("/")
                                    If strTaxID(0) <> "-1" Then
                                        If strTaxID(0) <> "" Then
                                            If Col.Contains(CStr(strTaxID(0))) = False Then
                                                Col.Add(DvOther(intcnt)("OtherAmount") & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0) & "~" & 1, CStr(strTaxID(0)))
                                            Else
                                                Dim strItem As String = Col.Item(CStr(strTaxID(0)))
                                                Dim strSplit As String() = strItem.Split("~")
                                                decAmt = DvOther(intcnt)("OtherAmount") + CDec(strSplit(0).ToString)
                                                Col.Remove(CStr(strTaxID(0)))
                                                Col.Add(decAmt & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0) & "~" & 1, CStr(strTaxID(0)))
                                            End If
                                        End If
                                    End If
                                Next
                            End If

                            Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("PurReturnTax" & "_" & GID), DataTable)
                            Dim intj As Integer

                            For intj = 0 To dtPurBillTax.Rows.Count - 1
                                If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
                                    dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                    dtPurBillTax.AcceptChanges()
                                Else
                                    Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                                    Dim strSplit As String() = strItem.Split("~")
                                    'dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")
                                    dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                    dtPurBillTax.Rows(intj)("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F") 'Format(CDec(strSplit(0).ToString), "F")
                                    If IntGSTEmunCount = 2 Then
                                        dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString / 2), 2), "F")
                                    Else
                                        dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString), 2), "F")
                                    End If
                                    dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                                    dtPurBillTax.AcceptChanges()
                                End If

                            Next

                            'For intj = 0 To dtPurBillTax.Rows.Count - 1
                            '    If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
                            '        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                            '        dtPurBillTax.AcceptChanges()
                            '    Else
                            '        Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                            '        Dim strSplit As String() = strItem.Split("~")
                            '        dtPurBillTax.Rows(intj)("Ass.Value") = Format(CDec(strSplit(0).ToString), "F")
                            '        dtPurBillTax.Rows(intj)("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                            '        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                            '        dtPurBillTax.AcceptChanges()
                            '    End If

                            'Next

                            For intcnt = 1 To Col.Count

                                Dim strItem As String = Col.Item(intcnt).ToString
                                Dim strSplit As String() = strItem.Split("~")
                                Dim DvTaxAdd() As Data.DataRow


                                DvTaxAdd = dtPurBillTax.Select("TaxID=" & CInt(strSplit(2).ToString))

                                If strSplit(3) = 1 Then
                                    For inti As Integer = 0 To IntGSTEmunCount - 1
                                        If DvTaxAdd.Length = 0 Then
                                            'dr = dtPurBillTax.NewRow
                                            'dr("%") = CDec(strSplit(1).ToString)
                                            'dr("Ass.Value") = Format(CDec(strSplit(0).ToString), "F")
                                            'dr("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                                            'dr("TaxID") = CInt(strSplit(2).ToString)                                

                                            dr = dtPurBillTax.NewRow
                                            'dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")
                                            dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                            dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                            If IntGSTEmun = 2 Then
                                                dr("%") = CDec(strSplit(1).ToString / 2)
                                                dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString / 2), 2), "F")
                                                If inti = 1 Then
                                                    dr("TaxTypeID") = ModuleEnum.GSTEnum.CGST
                                                    dr("TaxType") = ModuleEnum.GSTEnum.CGST.ToString
                                                Else
                                                    dr("TaxTypeID") = ModuleEnum.GSTEnum.SGST
                                                    dr("TaxType") = ModuleEnum.GSTEnum.SGST.ToString
                                                End If
                                            ElseIf IntGSTEmun = 3 Then
                                                dr("%") = CDec(strSplit(1).ToString)
                                                dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString), 2), "F")
                                                dr("TaxTypeID") = ModuleEnum.GSTEnum.IGST
                                                dr("TaxType") = ModuleEnum.GSTEnum.IGST.ToString
                                            ElseIf IntGSTEmun = 1 Then
                                                dr("%") = CDec(strSplit(1).ToString)
                                                dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString), 2), "F")
                                                dr("TaxTypeID") = ModuleEnum.GSTEnum.IsVat
                                                dr("TaxType") = ModuleEnum.GSTEnum.IsVat.ToString
                                            End If


                                            dr("TaxID") = CInt(strSplit(2).ToString)
                                            dr("PurchaseReturnTaxID") = 0
                                            dr("ClassificationID") = CInt(strSplit(3).ToString)
                                            dr("ICURRENT_AMD") = "I"
                                            dtPurBillTax.Rows.Add(dr)
                                            dtPurBillTax.AcceptChanges()
                                        End If
                                    Next
                                Else
                                    For inti As Integer = 0 To IntGSTEmunCount - 1
                                        If DvTaxAdd.Length = 0 Then
                                            dr = dtPurBillTax.NewRow
                                            dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                            dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                            dr("%") = CDec(strSplit(1).ToString)
                                            dr("Amount") = "0.00"
                                            If strSplit(3).ToString = "2" Then
                                                dr("TaxTypeID") = ModuleEnum.GSTEnum.NonGST
                                                dr("TaxType") = ModuleEnum.GSTEnum.NonGST.ToString
                                            Else
                                                dr("TaxTypeID") = ModuleEnum.GSTEnum.GSTExempted
                                                dr("TaxType") = ModuleEnum.GSTEnum.GSTExempted.ToString
                                            End If
                                            dr("TaxID") = CInt(strSplit(2).ToString)
                                            dr("PurchaseReturnTaxID") = 0
                                            dr("ClassificationID") = CInt(strSplit(3).ToString)
                                            dr("ICURRENT_AMD") = "I"
                                            dtPurBillTax.Rows.Add(dr)
                                            dtPurBillTax.AcceptChanges()
                                        End If
                                    Next
                                End If

   
                            Next

                            dt = dtPurBillTax
                            HttpContext.Current.Session("PurReturnTax" & "_" & GID) = dtPurBillTax


                        Else

                            If cbovat.SelectedValue <> "-1" Then

                                Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("PurReturnTax" & "_" & GID), DataTable)
                                Dim intj As Integer

                                For intj = 0 To dtPurBillTax.Rows.Count - 1
                                    dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                    dtPurBillTax.AcceptChanges()
                                Next

                                'Dim Dv As New Data.DataView
                                'Dv = dtPurBill.DefaultView

                                'Dv.RowFilter = "ICURRENT_AMD<>'D'"
                                Dim Dv() As Data.DataRow
                                Dv = dtPurBill.Select("ICURRENT_AMD<>'D'AND ICURRENT_AMD<>'X'")

                                For intcnt = 0 To Dv.Length - 1
                                    'If Not IsDBNull(Dv(intcnt)("Amount")) Then
                                    decAmt = decAmt + Dv(intcnt)("Amount")
                                    ' End If
                                Next


                                dr = dtPurBillTax.NewRow
                                Dim ds As New DataSet
                                Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
                                ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

                                'dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                                'dr("Ass.Value") = Format(decAmt, "F")
                                'dr("Amount") = Format(((decAmt / 100) * dr("%")), "F")
                                'dr("TaxID") = cbovat.SelectedValue
                                dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                                dblAssValue = Format(Math.Round(decAmt / (1 + (dr("%") / 100)), 2), "F")
                                dr("Ass.Value") = dblAssValue
                                dr("Amount") = Format(Math.Round((dblAssValue / 100) * dr("%"), 2), "F")
                                dr("TaxID") = cbovat.SelectedValue
                                dr("PurchaseReturnTaxID") = 0
                                dr("ClassificationID") = 0
                                dr("ICURRENT_AMD") = "I"
                                dtPurBillTax.Rows.Add(dr)
                                dtPurBillTax.AcceptChanges()
                                HttpContext.Current.Session("PurReturnTax" & "_" & GID) = dtPurBillTax
                                dt = dtPurBillTax

                            End If
                        End If

                    Else

                        If chkGST.Checked = True Or chkvat.Checked = True Then

                            If chkGST.Checked = True Then
                                If cboGSTScheme.SelectedValue <> "5" Then
                                    If hidSupplierStateID.Value = HttpContext.Current.Session("BranchStateID") Then
                                        IntGSTEmunCount = 2
                                        IntGSTEmun = 2
                                    Else
                                        IntGSTEmunCount = 1
                                        IntGSTEmun = 3
                                    End If
                                Else
                                    IntGSTEmunCount = 1
                                    IntGSTEmun = 3
                                End If
                            Else
                                IntGSTEmunCount = 1
                                IntGSTEmun = 1
                            End If

                                For intcnt = 0 To dtPurBill.Rows.Count - 1
                                    If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
                                        If Col.Contains(CStr(dtPurBill.Rows(intcnt)("TaxID"))) = False Then
                                            Col.Add(dtPurBill.Rows(intcnt)("Amount") & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID") & "~" & dtPurBill.Rows(intcnt)("ClassificationID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                        Else
                                            Dim strItem As String = Col.Item(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                            Dim strSplit As String() = strItem.Split("~")
                                            dblAssValue = Format(Math.Round(CDec(dtPurBill.Rows(intcnt)("Amount")), 2), "F")
                                            decAmt = dblAssValue + CDec(strSplit(0).ToString)
                                            Col.Remove(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                            Col.Add(decAmt & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID") & "~" & dtPurBill.Rows(intcnt)("ClassificationID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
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
                                                    Col.Add(DvOther(intcnt)("OtherAmount") & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0) & "~" & 1, CStr(strTaxID(0)))
                                                Else
                                                    Dim strItem As String = Col.Item(CStr(strTaxID(0)))
                                                    Dim strSplit As String() = strItem.Split("~")
                                                    decAmt = DvOther(intcnt)("OtherAmount") + CDec(strSplit(0).ToString)
                                                    Col.Remove(CStr(strTaxID(0)))
                                                    Col.Add(decAmt & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0) & "~" & 1, CStr(strTaxID(0)))
                                                End If
                                            End If
                                        End If
                                    Next
                                End If

                                dt.Rows.Clear()
                                For intcnt = 1 To Col.Count
                                    For inti As Integer = 0 To IntGSTEmunCount - 1
                                        'dr = dt.NewRow
                                        'Dim strItem As String = Col.Item(intcnt).ToString
                                        'Dim strSplit As String() = strItem.Split("~")
                                        'dr("%") = CDec(strSplit(1).ToString)
                                        'dr("Ass.Value") = Format(CDec(strSplit(0).ToString), "F")
                                        'dr("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                                        'dr("TaxID") = CInt(strSplit(2).ToString)
                                        dr = dt.NewRow
                                        Dim strItem As String = Col.Item(intcnt).ToString
                                        Dim strSplit As String() = strItem.Split("~")

                                        'dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")
                                        dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                        dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                        If strSplit(3) = 1 Then
                                            If IntGSTEmun = 3 Then
                                                dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
                                                dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString), 2), "F")
                                                dr("TaxTypeID") = ModuleEnum.GSTEnum.IGST
                                                dr("TaxType") = ModuleEnum.GSTEnum.IGST.ToString
                                            ElseIf IntGSTEmun = 2 Then
                                                If inti = 0 Then
                                                    dr("%") = Format(Math.Round(CDec(strSplit(1).ToString / 2), 2), "F")
                                                    dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString / 2), 2), "F")
                                                    dr("TaxTypeID") = ModuleEnum.GSTEnum.CGST
                                                    dr("TaxType") = ModuleEnum.GSTEnum.CGST.ToString
                                                Else
                                                    dr("%") = Format(Math.Round(CDec(strSplit(1).ToString / 2), 2), "F")
                                                    dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString / 2), 2), "F")
                                                    dr("TaxTypeID") = ModuleEnum.GSTEnum.SGST
                                                    dr("TaxType") = ModuleEnum.GSTEnum.SGST.ToString
                                                End If
                                            ElseIf IntGSTEmun = 1 Then
                                                dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
                                                dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString), 2), "F")
                                                dr("TaxTypeID") = ModuleEnum.GSTEnum.IsVat
                                                dr("TaxType") = ModuleEnum.GSTEnum.IsVat.ToString
                                            End If
                                        Else
                                            dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
                                            dr("Amount") = "0.00"
                                            If strSplit(3).ToString = "2" Then
                                                dr("TaxTypeID") = ModuleEnum.GSTEnum.NonGST
                                                dr("TaxType") = ModuleEnum.GSTEnum.NonGST.ToString
                                            Else
                                                dr("TaxTypeID") = ModuleEnum.GSTEnum.GSTExempted
                                                dr("TaxType") = ModuleEnum.GSTEnum.GSTExempted.ToString
                                            End If
                                        End If
                                        dr("TaxID") = CInt(strSplit(2).ToString)
                                        dr("PurchaseReturnTaxID") = 0
                                        dr("ClassificationID") = CInt(strSplit(3).ToString)
                                        dr("ICURRENT_AMD") = "I"
                                        dt.Rows.Add(dr)
                                        dt.AcceptChanges()
                                    Next
                                Next

                            HttpContext.Current.Session("PurReturnTax" & "_" & GID) = dt

                        Else

                            If cbovat.SelectedValue <> "-1" Then

                                For intcnt = 0 To dtPurBill.Rows.Count - 1
                                    If Not IsDBNull(dtPurBill.Rows(intcnt)("Amount")) Then
                                        decAmt = decAmt + dtPurBill.Rows(intcnt)("Amount")
                                    End If
                                Next

                                dt.Rows.Clear()
                                dr = dt.NewRow
                                Dim ds As New DataSet
                                Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
                                ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

                                'dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                                'dr("Ass.Value") = Format(decAmt, "F")
                                'dr("Amount") = Format(((decAmt / 100) * dr("%")), "F")
                                'dr("TaxID") = cbovat.SelectedValue
                                dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                                dblAssValue = Format(Math.Round(decAmt / (1 + (dr("%") / 100)), 2), "F")
                                dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                dr("Amount") = Format(Math.Round((dblAssValue / 100) * dr("%"), 2), "F")
                                dr("TaxID") = cbovat.SelectedValue
                                dr("PurchaseReturnTaxID") = 0
                                dr("ClassificationID") = 0
                                dr("ICURRENT_AMD") = "I"
                                dt.Rows.Add(dr)
                                dt.AcceptChanges()
                                HttpContext.Current.Session("PurReturnTax" & "_" & GID) = dt

                            End If
                        End If
                    End If

                    Dim DVFin As New DataView
                    DVFin = dt.DefaultView
                    DVFin.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U'"
                    gvtax.DataSource = DVFin
                    gvtax.DataBind()
                    pnltax.Update()
                    'CalculateTotals()
                End If
            Else
                Dim dblAssValue As Double = "0.00"
                Dim strCurrentMode As String = "ICURRENT_AMD='X'"
                Dim i As Int16
                If (dtPurBill.Rows.Count >= 1) Then
                    Dim drDel() As DataRow
                    drDel = dtPurBill.Select(strCurrentMode)
                    If (drDel.Length >= 1) Then
                        For i = 0 To drDel.Length - 1
                            Dim delIndex As Int16 = dtPurBill.Rows.IndexOf(drDel(i))
                            dtPurBill.Rows(delIndex).Delete()
                        Next
                    End If
                End If
                dtPurBill.AcceptChanges()

                Dim dt As New DataTable
                Dim dtSess As New DataTable
                Dim dr As DataRow
                Dim intcnt As Int16 = 0
                Dim decAmt As Decimal
                Dim Col As New Collection

                dt.Columns.Add("TaxType", GetType(String))
                dt.Columns.Add("%", GetType(Decimal))
                dt.Columns.Add("Ass.Value", GetType(Decimal))
                dt.Columns.Add("Amount", GetType(Decimal))
                dt.Columns.Add("TaxID", GetType(Integer))
                dt.Columns.Add("TaxTypeID", GetType(Integer))
                dt.Columns.Add("PurchaseReturnTaxID", GetType(Integer))
                dt.Columns.Add("ClassificationID", GetType(Integer))
                dt.Columns.Add("ICURRENT_AMD", GetType(Char))

                If hidpb.Value <> "0" Then

                    If chkGST.Checked = True Or chkvat.Checked = True Then

                        If chkGST.Checked = True Then
                            If hidSupplierStateID.Value = HttpContext.Current.Session("BranchStateID") Then
                                IntGSTEmunCount = 2
                                IntGSTEmun = 2
                            Else
                                IntGSTEmunCount = 1
                                IntGSTEmun = 3
                            End If
                        Else
                            IntGSTEmunCount = 1
                            IntGSTEmun = 1
                        End If

                    Dim Dv() As Data.DataRow

                    Dv = dtPurBill.Select("ICURRENT_AMD<>'D'")
                    For intcnt = 0 To Dv.Length - 1
                        ' If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
                        If Col.Contains(CStr(Dv(intcnt)("TaxID"))) = False Then
                            Col.Add(Dv(intcnt)("Amount") & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID") & "~" & Dv(intcnt)("ClassificationID"), CStr(Dv(intcnt)("TaxID")))
                        Else
                            Dim strItem As String = Col.Item(CStr(Dv(intcnt)("TaxID")))
                            Dim strSplit As String() = strItem.Split("~")
                            dblAssValue = Format(Math.Round(CDec(Dv(intcnt)("Amount")), 2), "F")
                            decAmt = dblAssValue + CDec(strSplit(0).ToString)
                            Col.Remove(CStr(Dv(intcnt)("TaxID")))
                            Col.Add(decAmt & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID") & "~" & Dv(intcnt)("ClassificationID"), CStr(Dv(intcnt)("TaxID")))
                        End If
                        ' End If
                    Next

                    If Not dtOtherChgTax Is Nothing Then
                        Dim DvOther() As Data.DataRow
                        DvOther = dbac.fn_UpdateDetail_Dt_DX(dtOtherChgTax)
                        For intcnt = 0 To DvOther.Length - 1
                            Dim strTaxID() As String = DvOther(intcnt)("Tax_Id").ToString.Split("/")
                            If strTaxID(0) <> "-1" Then
                                If strTaxID(0) <> "" Then
                                    If Col.Contains(CStr(strTaxID(0))) = False Then
                                        Col.Add(DvOther(intcnt)("OtherAmount") & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0) & "~" & 1, CStr(strTaxID(0)))
                                    Else
                                        Dim strItem As String = Col.Item(CStr(strTaxID(0)))
                                        Dim strSplit As String() = strItem.Split("~")
                                        decAmt = DvOther(intcnt)("OtherAmount") + CDec(strSplit(0).ToString)
                                        Col.Remove(CStr(strTaxID(0)))
                                        Col.Add(decAmt & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0) & "~" & 1, CStr(strTaxID(0)))
                                    End If
                                End If
                            End If
                        Next
                    End If

                        Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("PurReturnTax" & "_" & GID), DataTable)
                    Dim intj As Integer

                    For intj = 0 To dtPurBillTax.Rows.Count - 1
                        If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
                            dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                            dtPurBillTax.AcceptChanges()
                        Else
                            Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                            Dim strSplit As String() = strItem.Split("~")
                            'dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")
                            dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                            dtPurBillTax.Rows(intj)("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F") 'Format(CDec(strSplit(0).ToString), "F")
                            If IntGSTEmunCount = 2 Then
                                dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString / 2), 2), "F")
                            Else
                                dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString), 2), "F")
                            End If
                            dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                            dtPurBillTax.AcceptChanges()
                        End If

                    Next

                    'For intj = 0 To dtPurBillTax.Rows.Count - 1
                    '    If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
                    '        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                    '        dtPurBillTax.AcceptChanges()
                    '    Else
                    '        Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                    '        Dim strSplit As String() = strItem.Split("~")
                    '        dtPurBillTax.Rows(intj)("Ass.Value") = Format(CDec(strSplit(0).ToString), "F")
                    '        dtPurBillTax.Rows(intj)("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                    '        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                    '        dtPurBillTax.AcceptChanges()
                    '    End If

                    'Next

                    For intcnt = 1 To Col.Count

                        Dim strItem As String = Col.Item(intcnt).ToString
                        Dim strSplit As String() = strItem.Split("~")
                        Dim DvTaxAdd() As Data.DataRow


                        DvTaxAdd = dtPurBillTax.Select("TaxID=" & CInt(strSplit(2).ToString))

                        If strSplit(3) = 1 Then
                            For inti As Integer = 0 To IntGSTEmunCount - 1
                                If DvTaxAdd.Length = 0 Then
                                    'dr = dtPurBillTax.NewRow
                                    'dr("%") = CDec(strSplit(1).ToString)
                                    'dr("Ass.Value") = Format(CDec(strSplit(0).ToString), "F")
                                    'dr("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                                    'dr("TaxID") = CInt(strSplit(2).ToString)                                

                                    dr = dtPurBillTax.NewRow
                                    'dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")
                                    dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                    dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                    If IntGSTEmun = 2 Then
                                        dr("%") = CDec(strSplit(1).ToString / 2)
                                        dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString / 2), 2), "F")
                                        If inti = 1 Then
                                            dr("TaxTypeID") = ModuleEnum.GSTEnum.CGST
                                            dr("TaxType") = ModuleEnum.GSTEnum.CGST.ToString
                                        Else
                                            dr("TaxTypeID") = ModuleEnum.GSTEnum.SGST
                                            dr("TaxType") = ModuleEnum.GSTEnum.SGST.ToString
                                        End If
                                    ElseIf IntGSTEmun = 3 Then
                                        dr("%") = CDec(strSplit(1).ToString)
                                        dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString), 2), "F")
                                        dr("TaxTypeID") = ModuleEnum.GSTEnum.IGST
                                        dr("TaxType") = ModuleEnum.GSTEnum.IGST.ToString
                                    ElseIf IntGSTEmun = 1 Then
                                        dr("%") = CDec(strSplit(1).ToString)
                                        dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString), 2), "F")
                                        dr("TaxTypeID") = ModuleEnum.GSTEnum.IsVat
                                        dr("TaxType") = ModuleEnum.GSTEnum.IsVat.ToString
                                    End If


                                    dr("TaxID") = CInt(strSplit(2).ToString)
                                        dr("PurchaseReturnTaxID") = 0
                                        dr("ClassificationID") = CInt(strSplit(3).ToString)
                                    dr("ICURRENT_AMD") = "I"
                                    dtPurBillTax.Rows.Add(dr)
                                    dtPurBillTax.AcceptChanges()
                                    End If
                                Next
                            Else
                                For inti As Integer = 0 To IntGSTEmunCount - 1
                                    If DvTaxAdd.Length = 0 Then
                                        dr = dtPurBillTax.NewRow
                                        dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                        dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                                        dr("%") = CDec(strSplit(1).ToString)
                                        dr("Amount") = "0.00"
                                        If strSplit(3).ToString = "2" Then
                                            dr("TaxTypeID") = ModuleEnum.GSTEnum.NonGST
                                            dr("TaxType") = ModuleEnum.GSTEnum.NonGST.ToString
                                        Else
                                            dr("TaxTypeID") = ModuleEnum.GSTEnum.GSTExempted
                                            dr("TaxType") = ModuleEnum.GSTEnum.GSTExempted.ToString
                                        End If
                                        dr("TaxID") = CInt(strSplit(2).ToString)
                                        dr("PurchaseReturnTaxID") = 0
                                        dr("ClassificationID") = CInt(strSplit(3).ToString)
                                        dr("ICURRENT_AMD") = "I"
                                        dtPurBillTax.Rows.Add(dr)
                                        dtPurBillTax.AcceptChanges()
                                    End If
                                Next
                            End If


                    Next

                        dt = dtPurBillTax
                        HttpContext.Current.Session("PurReturnTax" & "_" & GID) = dtPurBillTax


                    Else

                        If cbovat.SelectedValue <> "-1" Then

                            Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("PurReturnTax" & "_" & GID), DataTable)
                            Dim intj As Integer

                            For intj = 0 To dtPurBillTax.Rows.Count - 1
                                dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                dtPurBillTax.AcceptChanges()
                            Next

                            'Dim Dv As New Data.DataView
                            'Dv = dtPurBill.DefaultView

                            'Dv.RowFilter = "ICURRENT_AMD<>'D'"
                            Dim Dv() As Data.DataRow
                            Dv = dtPurBill.Select("ICURRENT_AMD<>'D'AND ICURRENT_AMD<>'X'")

                            For intcnt = 0 To Dv.Length - 1
                                'If Not IsDBNull(Dv(intcnt)("Amount")) Then
                                decAmt = decAmt + Dv(intcnt)("Amount")
                                ' End If
                            Next


                            dr = dtPurBillTax.NewRow
                            Dim ds As New DataSet
                            Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
                            ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

                            'dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                            'dr("Ass.Value") = Format(decAmt, "F")
                            'dr("Amount") = Format(((decAmt / 100) * dr("%")), "F")
                            'dr("TaxID") = cbovat.SelectedValue
                            dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                            dblAssValue = Format(Math.Round(decAmt / (1 + (dr("%") / 100)), 2), "F")
                            dr("Ass.Value") = dblAssValue
                            dr("Amount") = Format(Math.Round((dblAssValue / 100) * dr("%"), 2), "F")
                            dr("TaxID") = cbovat.SelectedValue
                            dr("PurchaseReturnTaxID") = 0
                            dr("ClassificationID") = 0
                            dr("ICURRENT_AMD") = "I"
                            dtPurBillTax.Rows.Add(dr)
                            dtPurBillTax.AcceptChanges()
                            HttpContext.Current.Session("PurReturnTax" & "_" & GID) = dtPurBillTax
                            dt = dtPurBillTax

                        End If
                End If

                Else

                    If chkGST.Checked = True Or chkvat.Checked = True Then

                        If chkGST.Checked = True Then
                            If hidSupplierStateID.Value = HttpContext.Current.Session("BranchStateID") Then
                                IntGSTEmunCount = 2
                                IntGSTEmun = 2
                            Else
                                IntGSTEmunCount = 1
                                IntGSTEmun = 3
                            End If
                        Else
                            IntGSTEmunCount = 1
                            IntGSTEmun = 1
                        End If

                    For intcnt = 0 To dtPurBill.Rows.Count - 1
                        If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
                            If Col.Contains(CStr(dtPurBill.Rows(intcnt)("TaxID"))) = False Then
                                Col.Add(dtPurBill.Rows(intcnt)("Amount") & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID") & "~" & dtPurBill.Rows(intcnt)("ClassificationID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                            Else
                                Dim strItem As String = Col.Item(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                Dim strSplit As String() = strItem.Split("~")
                                dblAssValue = Format(Math.Round(CDec(dtPurBill.Rows(intcnt)("Amount")), 2), "F")
                                decAmt = dblAssValue + CDec(strSplit(0).ToString)
                                Col.Remove(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                Col.Add(decAmt & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID") & "~" & dtPurBill.Rows(intcnt)("ClassificationID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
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
                                        Col.Add(DvOther(intcnt)("OtherAmount") & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0) & "~" & 1, CStr(strTaxID(0)))
                                    Else
                                        Dim strItem As String = Col.Item(CStr(strTaxID(0)))
                                        Dim strSplit As String() = strItem.Split("~")
                                        decAmt = DvOther(intcnt)("OtherAmount") + CDec(strSplit(0).ToString)
                                        Col.Remove(CStr(strTaxID(0)))
                                        Col.Add(decAmt & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0) & "~" & 1, CStr(strTaxID(0)))
                                    End If
                                End If
                            End If
                        Next
                    End If

                    dt.Rows.Clear()
                    For intcnt = 1 To Col.Count
                        For inti As Integer = 0 To IntGSTEmunCount - 1
                            'dr = dt.NewRow
                            'Dim strItem As String = Col.Item(intcnt).ToString
                            'Dim strSplit As String() = strItem.Split("~")
                            'dr("%") = CDec(strSplit(1).ToString)
                            'dr("Ass.Value") = Format(CDec(strSplit(0).ToString), "F")
                            'dr("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                            'dr("TaxID") = CInt(strSplit(2).ToString)
                            dr = dt.NewRow
                            Dim strItem As String = Col.Item(intcnt).ToString
                            Dim strSplit As String() = strItem.Split("~")

                            'dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString) / (1 + (CDec(strSplit(1).ToString) / 100)), 2), "F")
                            dblAssValue = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                            dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                            If strSplit(3) = 1 Then
                                If IntGSTEmun = 3 Then
                                    dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
                                    dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString), 2), "F")
                                    dr("TaxTypeID") = ModuleEnum.GSTEnum.IGST
                                    dr("TaxType") = ModuleEnum.GSTEnum.IGST.ToString
                                ElseIf IntGSTEmun = 2 Then
                                    If inti = 0 Then
                                        dr("%") = Format(Math.Round(CDec(strSplit(1).ToString / 2), 2), "F")
                                        dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString / 2), 2), "F")
                                        dr("TaxTypeID") = ModuleEnum.GSTEnum.CGST
                                        dr("TaxType") = ModuleEnum.GSTEnum.CGST.ToString
                                    Else
                                        dr("%") = Format(Math.Round(CDec(strSplit(1).ToString / 2), 2), "F")
                                        dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString / 2), 2), "F")
                                        dr("TaxTypeID") = ModuleEnum.GSTEnum.SGST
                                        dr("TaxType") = ModuleEnum.GSTEnum.SGST.ToString
                                    End If
                                ElseIf IntGSTEmun = 1 Then
                                    dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
                                    dr("Amount") = Format(Math.Round((dblAssValue / 100) * CDec(strSplit(1).ToString), 2), "F")
                                    dr("TaxTypeID") = ModuleEnum.GSTEnum.IsVat
                                    dr("TaxType") = ModuleEnum.GSTEnum.IsVat.ToString
                                End If
                            Else
                                dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
                                dr("Amount") = "0.00"
                                If strSplit(3).ToString = "2" Then
                                    dr("TaxTypeID") = ModuleEnum.GSTEnum.NonGST
                                    dr("TaxType") = ModuleEnum.GSTEnum.NonGST.ToString
                                Else
                                    dr("TaxTypeID") = ModuleEnum.GSTEnum.GSTExempted
                                    dr("TaxType") = ModuleEnum.GSTEnum.GSTExempted.ToString
                                End If
                            End If
                            dr("TaxID") = CInt(strSplit(2).ToString)
                            dr("PurchaseReturnTaxID") = 0
                            dr("ClassificationID") = CInt(strSplit(3).ToString)
                            dr("ICURRENT_AMD") = "I"
                            dt.Rows.Add(dr)
                            dt.AcceptChanges()
                        Next
                    Next

                        HttpContext.Current.Session("PurReturnTax" & "_" & GID) = dt

                    Else

                    If cbovat.SelectedValue <> "-1" Then

                        For intcnt = 0 To dtPurBill.Rows.Count - 1
                            If Not IsDBNull(dtPurBill.Rows(intcnt)("Amount")) Then
                                decAmt = decAmt + dtPurBill.Rows(intcnt)("Amount")
                            End If
                        Next

                        dt.Rows.Clear()
                        dr = dt.NewRow
                        Dim ds As New DataSet
                        Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
                        ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

                        'dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                        'dr("Ass.Value") = Format(decAmt, "F")
                        'dr("Amount") = Format(((decAmt / 100) * dr("%")), "F")
                        'dr("TaxID") = cbovat.SelectedValue
                        dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                        dblAssValue = Format(Math.Round(decAmt / (1 + (dr("%") / 100)), 2), "F")
                        dr("Ass.Value") = Format(Math.Round(dblAssValue, 2), "F")
                        dr("Amount") = Format(Math.Round((dblAssValue / 100) * dr("%"), 2), "F")
                        dr("TaxID") = cbovat.SelectedValue
                        dr("PurchaseReturnTaxID") = 0
                        dr("ClassificationID") = 0
                        dr("ICURRENT_AMD") = "I"
                        dt.Rows.Add(dr)
                            dt.AcceptChanges()
                            HttpContext.Current.Session("PurReturnTax" & "_" & GID) = dt

                        End If
                    End If
                End If

                Dim DVFin As New DataView
                DVFin = dt.DefaultView
                DVFin.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U'"
                gvtax.DataSource = DVFin
                gvtax.DataBind()
                pnltax.Update()
                'CalculateTotals()
            End If
            CalculateTotals()
        Catch ex As Exception
            Dim lbex As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub

    'Public Sub LoadTaxGrid(ByVal gvtax As GridView, ByVal chkvat As CheckBox, ByVal cbovat As DropDownList, ByVal hidpr As Integer, ByRef pnltax As UpdatePanel)

    '    Try

    'Dim dtPurBill As DataTable = CType(HttpContext.Current.Session("SessPurRet"), DataTable)

    'Dim dt As New DataTable
    'Dim dtSess As New DataTable
    'Dim dr As DataRow
    'Dim intcnt As Int16 = 0
    'Dim decAmt As Decimal
    'Dim Col As New Collection

    'dt.Columns.Add("%", GetType(Decimal))
    'dt.Columns.Add("Ass.Value", GetType(Decimal))
    'dt.Columns.Add("Amount", GetType(Decimal))
    'dt.Columns.Add("TaxID", GetType(Integer))
    'dt.Columns.Add("PurchaseReturnTaxID", GetType(Integer))
    'dt.Columns.Add("ICURRENT_AMD", GetType(Char))
    'Dim Dv As New Data.DataView
    'Dv = dtPurBill.DefaultView
    'If hidpr <> "0" Then
    '    If chkvat.Checked = True Then
    '        Dv.RowFilter = "ICURRENT_AMD<>'D'"
    '        Dv.RowFilter = " ICURRENT_AMD<>'X'"
    '        For intcnt = 0 To Dv.Count - 1
    '            If Col.Contains(CStr(Dv(intcnt)("TaxID"))) = False Then
    '                Col.Add(Dv(intcnt)("Amount") & "~" & Dv(intcnt)("TaxPre") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
    '            Else
    '                Dim strItem As String = Col.Item(CStr(Dv(intcnt)("TaxID")))
    '                Dim strSplit As String() = strItem.Split("~")
    '                decAmt = Dv(intcnt)("Amount") + CDec(strSplit(0).ToString)
    '                Col.Remove(CStr(Dv(intcnt)("TaxID")))
    '                Col.Add(decAmt & "~" & Dv(intcnt)("TaxPre") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
    '            End If
    '        Next

    '        Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("PurReturnTax"), DataTable)
    '        Dim intj As Integer

    '        For intj = 0 To dtPurBillTax.Rows.Count - 1
    '            If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
    '                dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
    '                dtPurBillTax.AcceptChanges()
    '            Else
    '                Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
    '                Dim strSplit As String() = strItem.Split("~")
    '                dtPurBillTax.Rows(intj)("Ass.Value") = CDec(strSplit(0).ToString)
    '                dtPurBillTax.Rows(intj)("Amount") = CDec(strSplit(0).ToString) + ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString))
    '                dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
    '                dtPurBillTax.AcceptChanges()
    '            End If

    '        Next

    '        For intcnt = 1 To Col.Count

    '            Dim strItem As String = Col.Item(intcnt).ToString
    '            Dim strSplit As String() = strItem.Split("~")
    '            Dim DvTaxAdd As New Data.DataView

    '            DvTaxAdd = dtPurBillTax.DefaultView
    '            DvTaxAdd.RowFilter = "TaxID=" & CInt(strSplit(2).ToString)

    '            If DvTaxAdd.Count = 0 Then
    '                dr = dtPurBillTax.NewRow
    '                dr("%") = CDec(strSplit(1).ToString)
    '                dr("Ass.Value") = CDec(strSplit(0).ToString)
    '                dr("Amount") = CDec(strSplit(0).ToString) + ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString))
    '                dr("TaxID") = CInt(strSplit(2).ToString)
    '                dr("PurchaseReturnTaxID") = 0
    '                dr("ICURRENT_AMD") = "I"
    '                dtPurBillTax.Rows.Add(dr)
    '                dtPurBillTax.AcceptChanges()
    '            End If

    '        Next

    '        dt = dtPurBillTax
    '        HttpContext.Current.Session("PurReturnTax") = dtPurBillTax


    '    Else

    '        If cbovat.SelectedValue <> "-1" Then

    '            Dv.RowFilter = "ICURRENT_AMD<>'D'"
    '            Dv.RowFilter = "ICURRENT_AMD<>'X'"
    '            Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("PurReturnTax"), DataTable)
    '            Dim intj As Integer

    '            For intj = 0 To dtPurBillTax.Rows.Count - 1
    '                dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
    '                dtPurBillTax.AcceptChanges()
    '            Next

    '            Dim Dv As New Data.DataView
    '            Dv = dtPurBill.DefaultView

    '            Dv.RowFilter = "ICURRENT_AMD<>'D'"

    '            For intcnt = 0 To Dv.Count - 1
    '                decAmt = decAmt + Dv(intcnt)("Amount")
    '            Next


    '            dr = dtPurBillTax.NewRow
    '            Dim ds As New DataSet
    '            Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
    '            ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

    '            dr("%") = ds.Tables("Tax").Rows(0)("Tax")
    '            dr("Ass.Value") = decAmt
    '            dr("Amount") = decAmt + ((decAmt / 100) * dr("%"))
    '            dr("TaxID") = cbovat.SelectedValue
    '            dr("PurchaseReturnTaxID") = 0
    '            dr("ICURRENT_AMD") = "I"
    '            dtPurBillTax.Rows.Add(dr)
    '            dtPurBillTax.AcceptChanges()
    '            HttpContext.Current.Session("PurReturnTax") = dtPurBillTax
    '            dt = dtPurBillTax

    '        End If
    '    End If

    'Else

    '    If chkvat.Checked = True Then

    '        For intcnt = 0 To dtPurBill.Rows.Count - 1
    '            If Col.Contains(CStr(dtPurBill.Rows(intcnt)("TaxID"))) = False Then
    '                Col.Add(dtPurBill.Rows(intcnt)("Amount") & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
    '            Else
    '                Dim strItem As String = Col.Item(CStr(dtPurBill.Rows(intcnt)("TaxID")))
    '                Dim strSplit As String() = strItem.Split("~")
    '                decAmt = dtPurBill.Rows(intcnt)("Amount") + CDec(strSplit(0).ToString)
    '                Col.Remove(CStr(dtPurBill.Rows(intcnt)("TaxID")))
    '                Col.Add(decAmt & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
    '            End If
    '        Next

    '        dt.Rows.Clear()
    '        For intcnt = 1 To Col.Count
    '            dr = dt.NewRow
    '            Dim strItem As String = Col.Item(intcnt).ToString
    '            Dim strSplit As String() = strItem.Split("~")
    '            dr("%") = CDec(strSplit(1).ToString)
    '            dr("Ass.Value") = CDec(strSplit(0).ToString)
    '            dr("Amount") = CDec(strSplit(0).ToString) + ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString))
    '            dr("TaxID") = CInt(strSplit(2).ToString)
    '            dr("PurchaseReturnTaxID") = 0
    '            dr("ICURRENT_AMD") = "I"
    '            dt.Rows.Add(dr)
    '            dt.AcceptChanges()
    '        Next

    '        HttpContext.Current.Session("PurReturnTax") = dt

    '    Else

    '        If cbovat.SelectedValue <> "-1" Then

    '            For intcnt = 0 To dtPurBill.Rows.Count - 1
    '                If (Not IsDBNull(dtPurBill.Rows(intcnt)("Amount"))) Then
    '                    decAmt = decAmt + dtPurBill.Rows(intcnt)("Amount")
    '                End If
    '            Next

    '            dt.Rows.Clear()
    '            dr = dt.NewRow
    '            Dim ds As New DataSet
    '            Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
    '            ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

    '            dr("%") = ds.Tables("Tax").Rows(0)("Tax")
    '            dr("Ass.Value") = decAmt
    '            dr("Amount") = decAmt + ((decAmt / 100) * dr("%"))
    '            dr("TaxID") = cbovat.SelectedValue
    '            dr("PurchaseReturnTaxID") = 0
    '            dr("ICURRENT_AMD") = "I"
    '            dt.Rows.Add(dr)
    '            dt.AcceptChanges()
    '            HttpContext.Current.Session("PurReturnTax") = dt

    '        End If
    '    End If
    'End If


    'Dim DVFin As New DataView
    'DVFin = dt.DefaultView
    'DVFin.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U'"
    'gvtax.DataSource = DVFin
    'gvtax.DataBind()
    'pnltax.Update()

    'CalculateTotals()
    '    Catch ex As Exception

    '    End Try
    'End Sub


    'Public Sub LoadTaxGrid(ByVal gvtax As GridView, ByVal chkvat As String, ByVal Taxid As String, ByVal hidpr As String)

    'Try
    '    'Dim chkvat As CheckBox = CType(Me.Parent.FindControl("chkVat"), CheckBox)
    '    'Dim cbovat As DropDownList = CType(Me.Parent.FindControl("cboTax"), DropDownList)
    '    Dim dtPurBill As DataTable = CType(HttpContext.Current.Session("SessPurRet"), DataTable)
    '    'Dim gvtax As GridView = CType(Me.Parent.FindControl("gvtax"), GridView)
    '    'Dim pnltax As UpdatePanel = CType(Me.Parent.FindControl("pnltax"), UpdatePanel)
    '    'Dim hidpr As HiddenField = CType(Me.Parent.FindControl("hidpr"), HiddenField)

    '    Dim dt As New DataTable
    '    Dim dtSess As New DataTable
    '    Dim dr As DataRow
    '    Dim intcnt As Int16 = 0
    '    Dim decAmt As Decimal
    '    Dim Col As New Collection

    '    dt.Columns.Add("%", GetType(Decimal))
    '    dt.Columns.Add("Ass.Value", GetType(Decimal))
    '    dt.Columns.Add("Amount", GetType(Decimal))
    '    dt.Columns.Add("TaxID", GetType(Integer))
    '    dt.Columns.Add("PurchaseReturnTaxID", GetType(Integer))
    '    dt.Columns.Add("ICURRENT_AMD", GetType(Char))

    '    If hidpr <> "0" Then

    '        If chkvat = True Then

    '            Dim Dv As New Data.DataView

    '            Dv = dtPurBill.DefaultView

    '            Dv.RowFilter = "ICURRENT_AMD<>'D' and ICURRENT_AMD<>'X' "
    '            For intcnt = 0 To Dv.Count - 1
    '                If Col.Contains(CStr(Dv(intcnt)("TaxID"))) = False Then
    '                    Col.Add(Dv(intcnt)("Amount") & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
    '                Else
    '                    Dim strItem As String = Col.Item(CStr(Dv(intcnt)("TaxID")))
    '                    Dim strSplit As String() = strItem.Split("~")
    '                    decAmt = Dv(intcnt)("Amount") + CDec(strItem(0).ToString)
    '                    Col.Remove(CStr(Dv(intcnt)("TaxID")))
    '                    Col.Add(decAmt & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
    '                End If
    '            Next

    '            Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("SessPurRet"), DataTable)
    '            Dim intj As Integer

    '            For intj = 0 To dtPurBillTax.Rows.Count - 1
    '                If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
    '                    dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
    '                    dtPurBillTax.AcceptChanges()
    '                Else
    '                    Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
    '                    Dim strSplit As String() = strItem.Split("~")
    '                    dtPurBillTax.Rows(intj)("Ass.Value") = CDec(strSplit(0).ToString)
    '                    dtPurBillTax.Rows(intj)("Amount") = CDec(strSplit(0).ToString) + ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString))
    '                    dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
    '                    dtPurBillTax.AcceptChanges()
    '                End If

    '            Next

    '            For intcnt = 1 To Col.Count

    '                Dim strItem As String = Col.Item(intcnt).ToString
    '                Dim strSplit As String() = strItem.Split("~")
    '                Dim DvTaxAdd As New Data.DataView

    '                DvTaxAdd = dtPurBillTax.DefaultView
    '                DvTaxAdd.RowFilter = "TaxID=" & CInt(strSplit(2).ToString)

    '                If DvTaxAdd.Count = 0 Then
    '                    dr = dtPurBillTax.NewRow
    '                    dr("%") = CDec(strSplit(1).ToString)
    '                    dr("Ass.Value") = CDec(strSplit(0).ToString)
    '                    dr("Amount") = CDec(strSplit(0).ToString) + ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString))
    '                    dr("TaxID") = CInt(strSplit(2).ToString)
    '                    dr("PurchaseReturnTaxID") = 0
    '                    dr("ICURRENT_AMD") = "I"
    '                    dtPurBillTax.Rows.Add(dr)
    '                    dtPurBillTax.AcceptChanges()
    '                End If

    '            Next

    '            dt = dtPurBillTax
    '            HttpContext.Current.Session("PurBillTax") = dtPurBillTax


    '        Else

    '            If chkvat <> "-1" Then

    '                Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("SessPurRet"), DataTable)
    '                Dim intj As Integer

    '                For intj = 0 To dtPurBillTax.Rows.Count - 1
    '                    dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
    '                    dtPurBillTax.AcceptChanges()
    '                Next

    '                Dim Dv As New Data.DataView
    '                Dv = dtPurBill.DefaultView

    '                Dv.RowFilter = "ICURRENT_AMD<>'D'"

    '                For intcnt = 0 To Dv.Count - 1
    '                    decAmt = decAmt + Dv(intcnt)("Amount")
    '                Next


    '                dr = dtPurBillTax.NewRow
    '                Dim ds As New DataSet
    '                Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, chkvat, 0)
    '                ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

    '                dr("%") = ds.Tables("Tax").Rows(0)("Tax")
    '                dr("Ass.Value") = decAmt
    '                dr("Amount") = decAmt + ((decAmt / 100) * dr("%"))
    '                dr("TaxID") = chkvat
    '                dr("PurchaseReturnTaxID") = 0
    '                dr("ICURRENT_AMD") = "I"
    '                dtPurBillTax.Rows.Add(dr)
    '                dtPurBillTax.AcceptChanges()
    '                HttpContext.Current.Session("PurReturnTax") = dtPurBillTax
    '                dt = dtPurBillTax

    '            End If
    '        End If

    '    Else

    '        If chkvat = True Then

    '            For intcnt = 0 To dtPurBill.Rows.Count - 1
    '                If Col.Contains(CStr(dtPurBill.Rows(intcnt)("TaxID"))) = False Then
    '                    Col.Add(dtPurBill.Rows(intcnt)("Amount") & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
    '                Else
    '                    Dim strItem As String = Col.Item(CStr(dtPurBill.Rows(intcnt)("TaxID")))
    '                    Dim strSplit As String() = strItem.Split("~")
    '                    decAmt = dtPurBill.Rows(intcnt)("Amount") + CDec(strItem(0).ToString)
    '                    Col.Remove(CStr(dtPurBill.Rows(intcnt)("TaxID")))
    '                    Col.Add(decAmt & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
    '                End If
    '            Next

    '            dt.Rows.Clear()
    '            For intcnt = 1 To Col.Count
    '                dr = dt.NewRow
    '                Dim strItem As String = Col.Item(intcnt).ToString
    '                Dim strSplit As String() = strItem.Split("~")
    '                dr("%") = CDec(strSplit(1).ToString)
    '                dr("Ass.Value") = CDec(strSplit(0).ToString)
    '                dr("Amount") = CDec(strSplit(0).ToString) + ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString))
    '                dr("TaxID") = CInt(strSplit(2).ToString)
    '                dr("PurchaseReturnTaxID") = 0
    '                dr("ICURRENT_AMD") = "I"
    '                dt.Rows.Add(dr)
    '                dt.AcceptChanges()
    '            Next

    '            HttpContext.Current.Session("PurReturnTax") = dt

    '        Else

    '            If chkvat <> "-1" Then

    '                For intcnt = 0 To dtPurBill.Rows.Count - 1
    '                    decAmt = decAmt + dtPurBill.Rows(intcnt)("Amount")
    '                Next

    '                dt.Rows.Clear()
    '                dr = dt.NewRow
    '                Dim ds As New DataSet
    '                Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, chkvat, 0)
    '                ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

    '                '   dr("%") = ds.Tables("Tax").Rows(0)("Tax")
    '                dr("Ass.Value") = decAmt
    '                'dr("Amount") = decAmt + ((decAmt / 100) * dr("%"))
    '                dr("TaxID") = chkvat
    '                dr("PurchaseReturnTaxID") = 0
    '                dr("ICURRENT_AMD") = "I"
    '                dt.Rows.Add(dr)
    '                dt.AcceptChanges()
    '                HttpContext.Current.Session("PurReturnTax") = dt

    '            End If
    '        End If
    '    End If

    '    Dim DVFin As New DataView
    '    DVFin = dt.DefaultView
    '    DVFin.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U'"
    '    gvtax.DataSource = DVFin
    '    gvtax.DataBind()
    '    'pnltax.Update()

    '    '    End If  

    'Catch ex As Exception

    'End Try

    'End Sub
    '  Sub sb_beforerowadd(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label, ByRef Cancel As Boolean)
    Sub BeforeRowAdd(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd
        Try
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)

            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg1 As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtitemid As HiddenField = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
            Dim txt_ID As HiddenField = CType(headerRow.FindControl("txt_ID"), HiddenField)
            Dim txt_DetailID As HiddenField = CType(headerRow.FindControl("txt_DetailId"), HiddenField)
            'Dim txtPOID As HiddenField = CType(headerRow.FindControl("txt_POID"), HiddenField)

            Dim txtSno As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_NO"), Usr_Ctrl_SearchListVer2)
            Dim cboAgainst As DropDownList = CType(ParentObj.Parent.FindControl("cboAgainst"), DropDownList)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim dt As DataTable = CType(HttpContext.Current.Session("SessPurRet" & "_" & GID), DataTable)
            Dim dritem() As DataRow
            Dim drsno() As DataRow
            Dim drpno() As DataRow
            Dim lbl As New Label

            'umai 27-Oct-2014
            Dim intIndex As Integer
            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If GVIdeaGrid.Rows(intIndex).Cells(5).Text = txt_DetailID.Value Then
                    Cancel = False
                    lblerrmsg1.Text = "Item - Duplication"
                    Exit For
                Else
                    Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
                    If txt_SerialNoType.Value <> 0 Then
                        sb_SerialBeforeRowAdd(intRow)
                    End If
                End If
            Next

            'If dt.Rows.Count > 0 Then
            '    drsno = dt.Select("Item_DetailId_id=" & txt_DetailID.Value & " and  ItemId=" & txtitemid.Value)

            '    'dritem = dt.Select("ItemId=" & txtitemid.Value)
            '    'drsno = dt.Select("NO=" & txtSno.UsrCtrlText)
            '    'drpno = dt.Select("POID=" & txtPOID.Value)
            '    If (drsno.Length >= 1) Then 'And drpno.Length >= 1
            '        Cancel = False
            '        lblerrmsg1.Text = "Item - Duplication"
            '    Else
            '        Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
            '        If txt_SerialNoType.Value <> 0 Then
            '            sb_SerialBeforeRowAdd(intRow)
            '        End If
            '    End If
            'Else
            '    Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
            '    If txt_SerialNoType.Value <> 0 Then
            '        sb_SerialBeforeRowAdd(intRow)
            '    End If
            'End If
            '  LoadTaxGrid()
        Catch ex As Exception
            ' lbl.Text = ex.Message
        End Try
    End Sub
    Public Sub CalculateTotals()
        Try
            Dim dbltotothamt As Double, totalamt As Double, totaltaxamt As Double, j As Integer
            'Dim Dvaq() As DataRow
            Dim Dvaq As DataView
            Dim DvaqOther() As DataRow
            Dim dblTaxabletotothamt As Double
            Dim dblnonTaxabletotothamt As Double
            Dim dbltotalAmt As Double

            'If Not HttpContext.Current.Session("SessPurRet") Is Nothing Then
            '    Dim dt As DataTable
            '    dt = CType(HttpContext.Current.Session("SessPurRet"), DataTable)
            '    If Not dt Is Nothing Then
            '        If dt.Rows.Count > 0 Then
            '            Dvaq = dt.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
            '            '   Dvaq.RowFilter = "ICURRENT_AMD<>'D'" ' AND ICURRENT_AMD<>'X'"
            '            For j = 0 To Dvaq.Length - 1
            '                If Not IsDBNull(Dvaq(j)("Amount")) Then
            '                    totalamt += Dvaq(j)("Amount")
            '                End If
            '            Next
            '        End If
            '    End If
            'End If


            ''If Not HttpContext.Current.Session("SessPurRet") Is Nothing Then
            ''    Dim dt As New DataTable
            ''    dt = CType(HttpContext.Current.Session("SessPurRet"), DataTable)
            ''    If Not dt Is Nothing Then
            ''        If dt.Rows.Count > 0 Then
            ''            Dvaq = dt.DefaultView
            ''            Dvaq.RowFilter = "ICURRENT_AMD<>'D'" ' AND ICURRENT_AMD<>'X'"
            ''            For j = 0 To Dvaq.Count - 1
            ''                If Not IsDBNull(Dvaq(j)("Amount")) Then
            ''                    totalamt += Dvaq(j)("Amount")
            ''                End If
            ''            Next
            ''        End If
            ''    End If
            ''End If


            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim dttax As DataTable = CType(HttpContext.Current.Session("PurReturnTax" & "_" & GID), System.Data.DataTable)

            'If Not HttpContext.Current.Session("PurReturnTax") Is Nothing Then
            '    Dvaq = dttax.Select("ICURRENT_AMD='I' OR ICURRENT_AMD='U' OR ICURRENT_AMD='N'")

            '    For j = 0 To Dvaq.Length - 1
            '        totaltaxamt += (Dvaq(j)("Ass.Value") / 100) * Dvaq(j)("%")
            '    Next
            'End If

            If Not HttpContext.Current.Session("SessPurRet" & "_" & GID) Is Nothing Then
                Dim dt As New DataTable
                dt = CType(HttpContext.Current.Session("SessPurRet" & "_" & GID), DataTable)
                If Not dt Is Nothing Then
                    If dt.Rows.Count > 0 Then
                        Dvaq = dt.DefaultView
                        Dvaq.RowFilter = "ICURRENT_AMD<>'D'" ' AND ICURRENT_AMD<>'X'"
                        For j = 0 To Dvaq.Count - 1
                            If Not IsDBNull(Dvaq(j)("Amount")) Then
                                totalamt += Dvaq(j)("Amount")
                            End If
                        Next
                    End If
                End If
            End If

            If Not HttpContext.Current.Session("PurReturnTax" & "_" & GID) Is Nothing Then
                Dvaq = dttax.DefaultView
                Dvaq.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U' OR ICURRENT_AMD='N'"
                For j = 0 To Dvaq.Count - 1
                    'Amount
                    totaltaxamt += (Dvaq(j)("Ass.Value") / 100) * Dvaq(j)("%")
                Next
            End If


            Dim dtother As System.Data.DataTable

            dtother = CType(HttpContext.Current.Session("PurRtn_OthCharge" & "_" & GID), System.Data.DataTable)

            Dim intj As Integer
            If (Not HttpContext.Current.Session("PurRtn_OthCharge" & "_" & GID) Is Nothing) Then
                DvaqOther = dbac.fn_UpdateDetail_Dt_DX(dtother)
                For intj = 0 To DvaqOther.Length - 1
                    If Not IsDBNull(DvaqOther(intj)("OtherAmount")) Then
                        If CDbl(DvaqOther(intj)("TaxPercent")) <> "0" Or CDbl(DvaqOther(intj)("TaxPercent")) <> "0.00" Then
                            dblTaxabletotothamt += CDbl(DvaqOther(intj)("OtherAmount"))
                        Else
                            dblnonTaxabletotothamt += CDbl(DvaqOther(intj)("OtherAmount"))
                        End If
                    End If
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
            drtot("Description") = "Taxable Other Amount"
            drtot("Amount") = Format(dblTaxabletotothamt, "F")
            dttot.Rows.Add(drtot)

            drtot = dttot.NewRow
            drtot("Description") = "NonTaxable Other Amount"
            drtot("Amount") = Format(dblnonTaxabletotothamt, "F")
            dttot.Rows.Add(drtot)

            drtot = dttot.NewRow
            drtot("Description") = "Total Tax Amount"
            drtot("Amount") = Format(totaltaxamt, "F")
            dttot.Rows.Add(drtot)

            'drtot = dttot.NewRow
            'drtot("Description") = "Total Other Amount"
            'drtot("Amount") = Format(dbltotothamt, "F")
            'dttot.Rows.Add(drtot)

            drtot = dttot.NewRow
            drtot("Description") = "Grand Total Amount"
            'drtot("Amount") = Format(dbltotothamt + totaltaxamt + totalamt, "F")
            drtot("Amount") = Format(dblnonTaxabletotothamt + dblTaxabletotothamt + totaltaxamt + totalamt, "F")
            dttot.Rows.Add(drtot)
            dttot.AcceptChanges()

            gvtotal.DataSource = dttot
            gvtotal.DataBind()

            pnlGridTotal.Update()

        Catch ex As Exception
            'lblerrmsg1.Text = ex.Message
        End Try
    End Sub


    Public Sub AfterColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate

    End Sub


    Public Sub AfterRowAdd(ByVal intRowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowAdd
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        LoadTaxGrid()
        objGridGen.sb_FocusDDL("txt_NO", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessPurRet" & "_" & GID, usrctrThirdLevel)
        CalculateTotals()
        HideCol()
        Dim lbex As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        lbex.Text = ""
    End Sub

    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        LoadTaxGrid()
        CalculateTotals()
        objGridGen.sb_FocusDDL("txt_NO", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessPurRet" & "_" & GID, usrctrThirdLevel)
        HideCol()
    End Sub

    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit
        Try
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)

            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg1 As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
            If txt_SerialNoType.Value <> 0 Then
                sb_SerialAfterRowEdit(intRow)
            End If

            Dim txt_uomid As HiddenField = CType(headerRow.FindControl("txt_uomid"), HiddenField)
            Dim txt_Baseuomid As HiddenField = CType(headerRow.FindControl("txt_BaseUomId"), HiddenField)
            Dim inti As Integer
            HideCol()
            If txt_uomid.Value = txt_Baseuomid.Value Then
                headerRow.Cells(headerRow.Cells.Count - 12).Enabled = False
                GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 12).Enabled = False
            Else
                headerRow.Cells(headerRow.Cells.Count - 12).Enabled = True
                GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 12).Enabled = True
            End If
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        LoadTaxGrid()
        objGridGen.sb_FocusDDL("txt_NO", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessPurRet" & "_" & GID, usrctrThirdLevel)
        HideCol()
    End Sub

    Public Sub BeforeColumnEdit(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit

    End Sub

    Public Sub BeforeColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate

    End Sub

    Public Sub BeforeRowDelete(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Try
            Dim lbex As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim dtPurRet As DataTable = CType(HttpContext.Current.Session("SessPurRet" & "_" & GID), DataTable)
            Dim cbostock As DropDownList = CType(ParentObj.Parent.FindControl("cboStockPoint"), DropDownList)
            Dim hiddate As HtmlInputHidden = CType(ParentObj.Parent.FindControl("HidDate"), HtmlInputHidden)
            If Not IsDBNull(dtPurRet.Rows(intRow)("AllowDeletion")) Then
                If dtPurRet.Rows(intRow)("AllowDeletion") = 0 Then
                    Cancel = True
                    If CInt(dtPurRet.Rows(intRow)("SerialNoType")) <> 0 Then
                        sb_SerialBeforeRowDelete(intRow)
                    End If
                Else
                    Cancel = False
                    '   lbex.Text = "This Item is already referred"
                End If
            End If
            LoadTaxGrid()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowUpdate(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate
        Try
            LoadTaxGrid()
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
            If txt_SerialNoType.Value <> 0 Then
                sb_SerialBeforeRowUpdate(intRow)
            End If
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear
        objGridGen.sb_FocusDDL("txt_NO", ParentObj, usrctrlSecondLevel)
        sb_SerialControlClear()
    End Sub

    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        Return "SessPurRet" & "_" & GID
    End Function

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
    End Sub

    Public Sub GridFill() Implements ITIdeaGRIDEvents.GridFill
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        LoadTaxGrid()
        CalculateTotals()
        Dim cboAgainst As DropDownList = CType(Me.ParentObj.FindControl("cboAgainst"), DropDownList)
        '''   objGridGen.sb_FocusDDL("txt_NO", ParentObj, usrctrlSecondLevel)
        '        objGridGen.sb_FocusTxt("txt_NO", ParentObj, usrctrlSecondLevel)
        If cboAgainst.SelectedItem.Value = "1" Then
            objGridGen.sb_FocusDDL("txt_NO", ParentObj, usrctrlSecondLevel)
        Else
            objGridGen.sb_FocusDDL("txt_NO", ParentObj, usrctrlSecondLevel)
        End If
        objGridGen.sbSelectMaxUomScale("SessPurRet" & "_" & GID, usrctrThirdLevel)
    End Sub

    Public Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown
        LoadTaxGrid()
    End Sub

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol
        Try
            Dim inti As Integer
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim hidMultiUomController As HiddenField = CType(Me.ParentObj.FindControl("hidMultiUomController"), HiddenField)

            If hidMultiUomController.Value = "0" Then
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 17).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 17).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 17).FooterStyle.CssClass = "hiddencol"

                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 18).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 18).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 18).FooterStyle.CssClass = "hiddencol"

                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 19).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 19).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 19).FooterStyle.CssClass = "hiddencol"

            Else

                'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 11).HeaderStyle.CssClass = "viscol"
                'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 11).ItemStyle.CssClass = "viscol"
                'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 11).FooterStyle.CssClass = "viscol"

                'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 12).HeaderStyle.CssClass = "viscol"
                'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 12).ItemStyle.CssClass = "viscol"
                'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 12).FooterStyle.CssClass = "viscol"

                'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 13).HeaderStyle.CssClass = "viscol"
                'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 13).ItemStyle.CssClass = "viscol"
                'GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 13).FooterStyle.CssClass = "viscol"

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

        Dim dtSerialNO As DataTable = CType(HttpContext.Current.Session("DT_PurRetSNoSummary" & "_" & GID), DataTable)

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

            dtSnoSummary = CType(HttpContext.Current.Session("DT_PurRetSNoSummary" & "_" & GID), DataTable)
            Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
            Dim dtSerialNo As New DataTable
            dtSerialNo = CType(HttpContext.Current.Session("DT_PurRetSerialNo" & "_" & GID), DataTable)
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
            HttpContext.Current.Session("DT_PurRetSerialNo" & "_" & GID) = dtSerialNo
            grdSerialNo.DataSource = dtSerialNo
            grdSerialNo.DataBind()
            upnlSerialNo.Update()
            'Serial No Summary
            HttpContext.Current.Session("DT_PurRetSNoSummary" & "_" & GID) = dtSnoSummary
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

        Dim dtDC As DataTable = CType(HttpContext.Current.Session("SessPurRet" & "_" & GID), DataTable)
        Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
        Dim dtSnoSummary As New DataTable
        dtSnoSummary = CType(HttpContext.Current.Session("DT_PurRetSNoSummary" & "_" & GID), DataTable)
        Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
        Dim dtSerialNo As New DataTable
        dtSerialNo = CType(HttpContext.Current.Session("DT_PurRetSerialNo" & "_" & GID), DataTable)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)

        For intIndex = dtSnoSummary.Rows.Count - 1 To 0 Step -1
            If dtSnoSummary.Rows(intIndex)("VoucherDetailID") = dtDC.Rows(intRow)("Item_DetailId_id") Then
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
        HttpContext.Current.Session("DT_PurRetSNoSummary" & "_" & GID) = dtSnoSummary
        grdSNOSummary.DataSource = dtSnoSummary
        grdSNOSummary.DataBind()
        upnlSNOSummary.Update()
    End Sub

    Public Sub sb_SerialBeforeRowEdit(ByVal intRow As Short)
        Dim dtPurRet As DataTable
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        dtPurRet = CType(HttpContext.Current.Session("SessPurRet" & "_" & GID), DataTable)
        Dim hidid As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidid"), HtmlInputHidden)
        Dim HidSerialType As HiddenField = CType(ParentObj.Parent.FindControl("HidSerialType"), HiddenField)
        Dim intIndex As Integer
        Dim dtSerialNo As DataTable = CType(HttpContext.Current.Session("DT_PurRetSerialNo" & "_" & GID), DataTable)
        dtSerialNo.Rows.Clear()
        dtSerialNo.AcceptChanges()
        Dim dtSNoSummary As DataTable = CType(HttpContext.Current.Session("DT_PurRetSNoSummary" & "_" & GID), DataTable)
        Dim HidAllowedSoQty As HiddenField = CType(ParentObj.Parent.FindControl("HidAllowedSoQty"), HiddenField)
        Dim HidSoPack As HiddenField = CType(ParentObj.Parent.FindControl("HidSoPack"), HiddenField)
        Dim hid_RowEdit As HiddenField = CType(ParentObj.Parent.FindControl("hid_RowEdit"), HiddenField)
        Dim HidSerialFlag As HiddenField = CType(ParentObj.Parent.FindControl("HidSerialFlag"), HiddenField)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim pnlHidden As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlHidden"), UpdatePanel)

        Dim dblQuantity As Double

        Try

            For intIndex = 0 To dtSNoSummary.Rows.Count - 1
                If dtSNoSummary.Rows(intIndex)("VoucherDetailID") = RepNull(dtPurRet.Rows(intRow)("Item_DetailId_id")) And RepNull(dtSNoSummary.Rows(intIndex)("ItemID")) = RepNull(dtPurRet.Rows(intRow)("ItemId")) Then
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
            HttpContext.Current.Session("DT_PurRetSerialNo" & "_" & GID) = dtSerialNo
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

            dtSnoSummary = CType(HttpContext.Current.Session("DT_PurRetSNoSummary" & "_" & GID), DataTable)
            Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
            Dim dtSerialNo As New DataTable
            dtSerialNo = CType(HttpContext.Current.Session("DT_PurRetSerialNo" & "_" & GID), DataTable)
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
            HttpContext.Current.Session("DT_PurRetSerialNo" & "_" & GID) = dtSerialNo
            grdSerialNo.DataSource = dtSerialNo
            grdSerialNo.DataBind()
            upnlSerialNo.Update()

            'Serial No Summary
            If Not HttpContext.Current.Session("serialPurRetSummDelFlag" & "_" & GID) Is Nothing Then


                Dim strDelID As String
                If Not HttpContext.Current.Session("DT_PurReturnSerialNoID" & "_" & GID) Is Nothing Then
                    strDelID = HttpContext.Current.Session("DT_PurReturnSerialNoID" & "_" & GID)
                End If

                Dim strDel As String = HttpContext.Current.Session("serialPurRetSummDelFlag" & "_" & GID)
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
                                HttpContext.Current.Session("DT_PurReturnSerialNoID" & "_" & GID) = strDelID
                            End If

                            dtSnoSummary.Rows(inti).Delete()
                            Exit For

                            'dtSnoSummary.Rows(inti).Delete()
                            'dtSnoSummary.AcceptChanges()
                            'Exit For
                        End If
                    Next
                Next
                dtSnoSummary.AcceptChanges()
            End If
            HttpContext.Current.Session("serialPurRetSummDelFlag" & "_" & GID) = Nothing
            HttpContext.Current.Session("DT_PurRetSNoSummary" & "_" & GID) = dtSnoSummary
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

        dtSerialNo = CType(HttpContext.Current.Session("DT_PurRetSerialNo" & "_" & GID), DataTable)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim pnlSerialNo As Panel = CType(ParentObj.Parent.FindControl("pnlSerialNo"), Panel)

        If Not dtSerialNo Is Nothing Then
            dtSerialNo.Rows.Clear()
            dtSerialNo.AcceptChanges()
        End If
        lblQtyErrMsg.Text = ""
        HttpContext.Current.Session("DT_PurRetSerialNo" & "_" & GID) = dtSerialNo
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
End Class
