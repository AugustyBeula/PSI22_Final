Imports System.Data
Imports Microsoft.VisualBasic
Public Class Deliveryreturn
    Dim dbac As New DBAccess.DBAccess
    Dim ds As DataSet = New DataSet()
    Dim strparam As String = ""
    Dim intRow As Int16
    Dim ParentObj As System.Web.UI.Control
    Public Sub sb_LoadItems(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label, ByVal txtChangeIndex As TextBox, ByVal hidcid As HtmlInputHidden)
        Try
            Dim hidid As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidid"), HtmlInputHidden)
            Dim txt_Itemid As HiddenField
            Dim txtItem As TextBox
            Dim txt_Rate As TextBox
            Dim txt_uom As TextBox
            Dim txt_uomid As HiddenField
            Dim txt_Amount As TextBox
            Dim txt_Qty As TextBox
            Dim txtPartnumber As TextBox
            Dim txtUOMScale As HiddenField
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim AMDVC As UserControl

            AMDVC = ParentObj.Parent.FindControl("AMDVC")
            txtItem = CType(headerRow.FindControl("txt_Item"), TextBox)
            txt_Itemid = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
            txt_Rate = CType(headerRow.FindControl("txt_Rate"), TextBox)
            txt_uom = CType(headerRow.FindControl("txt_uom"), TextBox)
            txt_uomid = CType(headerRow.FindControl("txt_uomid"), HiddenField)
            txt_Qty = CType(headerRow.FindControl("txt_Qty"), TextBox)
            txt_Amount = CType(headerRow.FindControl("txt_amount"), TextBox)
            'txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
            txtUOMScale = CType(headerRow.FindControl("txt_UOMScale"), HiddenField)
            Dim txtDCSalesId As HiddenField
            Dim txtDCSalesNo As TextBox
            Dim ddDCSaleItems As DropDownList
            Dim txtDCSItemDetailIdId As HiddenField
            txtDCSalesId = CType(headerRow.FindControl("txt_DCSID"), HiddenField)
            txtDCSalesNo = CType(headerRow.FindControl("txt_DCSNO"), TextBox)
            ddDCSaleItems = CType(headerRow.FindControl("dd_DCSItem_DetailId"), DropDownList)
            If (txtChangeIndex.Text = "1") Then
                Dim strdata As String
                Dim strsplit() As String
                strdata = txtDCSalesNo.Text
                strsplit = strdata.Split("/")
                strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(0), 1)
                If InStr(txtDCSalesNo.Text, "/") Then
                    strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(1), 1)
                Else
                    strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                End If
                strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidcid.Value, 1)
                strparam &= dbac.fn_concat("Cu_DCSaleReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidid.Value, 0)
                ds = dbac.fn_sp_DataSetTblNm("sp_00506_S_DCSalesItems", strparam, "DCSReturn")


                'strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, txtDCSalesNo.Text, 1)
                'strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                'strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                'strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidcid.Value, 0)
                'ds = dbac.fn_sp_DataSetTblNm("sp_00506_S_SalesOrderItems", strparam, "dcreturn")
                txtChangeIndex.Text = "-1"
                If Not ds Is Nothing Then
                    txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
                    dbac.sb_SelectInAssign(ddDCSaleItems, "Name", "DCSaleDetailID", ds.Tables("DCSReturn"))
                    If (ds.Tables("DCSReturn").Rows.Count > 0) Then
                        'txtDCSalesId.Value = ds.Tables("DCSReturn").Rows(0)("DCsaleid")
                        ddDCSaleItems.Attributes.Remove("disabled")
                        txtItem.Attributes.Add("disabled", True)
                    End If
                    If ds.Tables("DCSReturn").Rows.Count = 1 Then
                        dbac.sb_SelectInList(ddDCSaleItems, ds.Tables("DCSReturn").Rows(0)("DCSaleDetailID"))
                        txtChangeIndex.Text = "2"
                    End If
                End If
            End If

            If (txtChangeIndex.Text = "2") Then
                txtDCSItemDetailIdId = CType(headerRow.FindControl("txt_DCSItem_DetailId_Id"), HiddenField)
                txtDCSItemDetailIdId.Value = ddDCSaleItems.SelectedItem.Value

                Dim strdata As String = ddDCSaleItems.SelectedItem.Value
                Dim strsplit() As String
                strsplit = strdata.Split(":")
                strparam = dbac.fn_concat("DCsaleDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplit(1), 1)
                strparam &= dbac.fn_concat("CU_DCsaleReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidid.Value, 0)
                ds = dbac.fn_sp_DataSet("sp_00507_S_DCSItemsDet", strparam)
                txtChangeIndex.Text = "-1"
                If Not ds Is Nothing Then
                    If (ds.Tables(0).Rows.Count > 0) Then
                        txtDCSalesId.Value = ds.Tables(0).Rows(0)("DCSaleID")
                        txtItem.Text = ds.Tables(0).Rows(0)("Items")
                        txt_Itemid.Value = ds.Tables(0).Rows(0)("itemid")
                        txt_Rate.Text = ds.Tables(0).Rows(0)("SaleRate")
                        txt_uom.Text = ds.Tables(0).Rows(0)("uomname")
                        txtUOMScale.Value = ds.Tables(0).Rows(0)("UOMSacle")
                        txt_uomid.Value = ds.Tables(0).Rows(0)("uomid")
                        txt_Qty.Text = ds.Tables(0).Rows(0)("Qty")
                        txt_Amount.Text = ds.Tables(0).Rows(0)("amount")
                    End If
                End If
            End If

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
                txt_Qty.Focus()
            End If
            If (hidRightsRate.Value.ToLower = "y") Then
                txt_Rate.Focus()
            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Sub sb_AferGridLoad(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label, ByVal hidid As HtmlInputHidden)
        Try
            Dim dbac As New DBAccess.DBAccess
            Dim inti As Int16
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim btn_Item As Button = CType(headerRow.FindControl("btn_InvNo"), Button)
            Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
            Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
            Dim cbostock As DropDownList = CType(ParentObj.Parent.FindControl("cboStockPoint"), DropDownList)
            Dim hiddate As HtmlInputHidden = CType(ParentObj.Parent.FindControl("HidDate"), HtmlInputHidden)
            'btn_Item.Attributes.Add("onclick", "fnOpenPopUp()")
            txtqty.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            txt_Rate.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim strparam As String = ""
            btn_Item.Attributes.Add("Onclick", "return fnOpenPopUp();")

            Dim dt As DataTable
            dt = CType(HttpContext.Current.Session("SessDCSalesRet"), DataTable)
            If (hidid.Value <> "0" And hidid.Value <> Nothing) Then
                If (HttpContext.Current.Session("deliveryreturnflage") <> Nothing) Then
                    Dim ds As DataSet
                    strparam = dbac.fn_concat("DCSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidid.Value, 0)
                    ArSQL.Add("SP_00504_S_tmDeliveryreturn")
                    ArTblNm.Add("TMDelRet")
                    ArParam.Add(strparam)
                    ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
                    dt = ds.Tables("TMDelRet1")
                    HttpContext.Current.Session("SessDCSalesRet") = dt
                    GVIdeaGrid.DataSource = HttpContext.Current.Session("SessDCSalesRet")
                    GVIdeaGrid.DataBind()
                End If
                For inti = 0 To dt.Rows.Count - 1
                    strparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                    strparam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbostock.SelectedItem.Value, 1)
                    strparam &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, hiddate.Value, 1)
                    strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                    strparam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                    strparam &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("ItemId"), 0)
                    ArParam.Add(strparam)
                    'ArSQL.Add("sp_S_stock")
                    ArSQL.Add("sp_00841_S_Stock")
                    ArTblNm.Add("Stock" & CStr(inti))
                Next

                ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
                Dim i As Integer, bolAllowDelete As Boolean

                For i = 0 To dt.Rows.Count - 1
                    If dt.Rows(i)("AllowDeletion") = 1 Then
                        bolAllowDelete = False
                        Exit For
                    Else
                        bolAllowDelete = True
                    End If
                    If ds.Tables("Stock" & CStr(i)).Rows(0)("STOCK") > dt.Rows(i)("Qty") Then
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
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control)
        ParentObj = varParentObj
    End Sub
    Sub sb_BeforeRowEdit(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label, ByVal introw As Int16)
        Dim dtDCret As DataTable = CType(HttpContext.Current.Session("SessDCSalesRet"), DataTable)

        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim ddItems As DropDownList
        Dim hidcid As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidcid"), HtmlInputHidden)
        Dim hidid As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidid"), HtmlInputHidden)
        ddItems = CType(headerRow.FindControl("dd_DCSItem_DetailId"), DropDownList)
        ddItems.Items.Clear()
        Dim usrAMDVC As UserControl
        Dim hidRightsRate As HiddenField
        usrAMDVC = ParentObj.Parent.FindControl("AMDVC")
        hidRightsRate = usrAMDVC.FindControl("hid_Rate")

        strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtDCret.Rows(introw)("DCSaleNo"), 1)
        strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
        strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
        strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidcid.Value, 1)
        strparam &= dbac.fn_concat("Cu_DCSaleReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidid.Value, 0)
        ds = dbac.fn_sp_DataSetTblNm("sp_00506_S_DCSalesItems", strparam, "DCSReturn")
        'strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtDCret.Rows(intRow)("DCSaleNO"), 0)
        'ds = dbac.fn_sp_DataSet("sp_00178_S_SalesOrderItems", strparam)
        If Not ds Is Nothing Then
            If ds.Tables(0).Rows.Count > 0 Then
                dbac.sb_SelectInAssign(ddItems, "Name", "DCSaleDetailID", ds.Tables("DCSReturn"))
                dbac.sb_SelectInAssign(ddItems, "Name", "DCSaleDetailID", ds.Tables("DCSReturn"))
                'dbac.sb_SelectInList(ddDCPurItemPurDetailId1, ds.Tables("DCPRetItems").Rows(intRow)("DCPurchaseDetailID"))
                dbac.sb_SelectIn_AddList(ddItems, dtDCret.Rows(introw)("DCSItem_DetailId"), dtDCret.Rows(introw)("DCSItem_DetailId_id"))

                Dim txt_Rate As TextBox
                Dim txt_Qty As TextBox
                txt_Rate = CType(headerRow.FindControl("txt_Rate"), TextBox)
                txt_Qty = CType(headerRow.FindControl("txt_Qty"), TextBox)

                If (hidRightsRate.Value.ToLower = "y") Then
                    txt_Rate.Attributes.Remove("disabled")
                Else
                    txt_Rate.Attributes.Add("disabled", True)
                End If
            Else
                dbac.sb_SelectIn_AddList(ddItems, dtDCret.Rows(introw)("DCSItem_DetailId"), dtDCret.Rows(introw)("DCSItem_DetailId_id"))
            End If
        Else
            dbac.sb_SelectIn_AddList(ddItems, dtDCret.Rows(introw)("DCSItem_DetailId"), dtDCret.Rows(introw)("DCSItem_DetailId_id"))
        End If
    End Sub
    Sub sb_beforerowadd(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label, ByRef Cancel As Boolean)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim txtitemid As HiddenField = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
        Dim txtSno As TextBox = CType(headerRow.FindControl("txt_DCSNO"), TextBox)
        Dim dt As DataTable = CType(HttpContext.Current.Session("SessDCSalesRet"), DataTable)
        Dim dritem() As DataRow
        Dim drsno() As DataRow
        If dt.Rows.Count > 0 Then
            dritem = dt.Select("ItemId=" & txtitemid.Value)
            drsno = dt.Select("DCSaleNo=" & txtSno.Text)
            If (dritem.Length >= 1 And drsno.Length >= 1) Then
                Cancel = False
            End If
        End If
    End Sub
    Sub BeforeRowDelete(ByVal intRow As Int16, ByRef Cancel As Boolean)
        Dim dtDC As DataTable = CType(HttpContext.Current.Session("SessDCSalesRet"), DataTable)
        'If Not IsDBNull(dtDC.Rows(intRow)("AllowDeletion")) Then
        '    If dtDC.Rows(intRow)("AllowDeletion") = 0 Then
        '        Cancel = True
        '    Else
        '        Cancel = False
        '    End If
        'End If
        Dim cbostock As DropDownList = CType(ParentObj.Parent.FindControl("cboStockPoint"), DropDownList)
        Dim hiddate As HtmlInputHidden = CType(ParentObj.Parent.FindControl("HidDate"), HtmlInputHidden)
        Dim ArParam, ArSQL, ArTblNm As New ArrayList
        strparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
        strparam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbostock.SelectedItem.Value, 1)
        strparam &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, hiddate.Value, 1)
        strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
        strparam = dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        strparam &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtDC.Rows(intRow)("ItemId"), 0)
        ArParam.Add(strparam)
        'ArSQL.Add("sp_S_stock")
        ArSQL.Add("sp_00841_S_Stock")
        ArTblNm.Add("Stock")
        ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

        If Not IsDBNull(dtDC.Rows(intRow)("AllowDeletion")) Then
            If dtDC.Rows(intRow)("AllowDeletion") = 0 Then
                If ds.Tables("Stock").Rows(intRow)("Stock") < dtDC.Rows(intRow)("Qty") Then
                    Cancel = True
                Else
                    Cancel = False
                End If
            Else
                Cancel = False
            End If
        End If
    End Sub
    
End Class
