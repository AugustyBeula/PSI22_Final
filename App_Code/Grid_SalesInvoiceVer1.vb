Imports Microsoft.VisualBasic
Imports System.Data

Public Class Grid_SalesInvoiceVer1
    Dim dbac As New DBAccess.DBAccess
    Dim ParentObj As System.Web.UI.Control
    Dim lblerrmsg1 As Label
    Public Sub sb_LoadItems(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label, ByVal txtChangeIndex As TextBox)
        Try
            Dim ds As DataSet = New DataSet()
            Dim txt_Itemid As HiddenField
            Dim txtItem As Usr_Ctrl_SearchListVer2
            Dim txt_Rate As TextBox
            Dim txt_uom As TextBox
            Dim txt_uomid As HiddenField
            Dim txt_Amount As TextBox
            Dim txt_Qty As TextBox
            Dim txt_RT As HiddenField
            'Dim txtPartnumber As TextBox
            Dim txtUOMScale As HiddenField
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim ddagainst As DropDownList = CType(ParentObj.Parent.FindControl("cboBillAgainst"), DropDownList)

            Dim cboTax As DropDownList = CType(ParentObj.Parent.FindControl("cboTax"), DropDownList)
            Dim chkIsVat As CheckBox = CType(ParentObj.Parent.FindControl("chkIsVat"), CheckBox)

            If chkIsVat.Checked = False And cboTax.SelectedValue = "-1" Then
                lblerrmsg.Text = "Select tax frist and try again"
                Exit Sub
            End If
            Dim hid_cID As HiddenField = CType(ParentObj.Parent.FindControl("hidcustomerid"), HiddenField)

            If hid_cID.Value = "" Then
                lblerrmsg.Text = "Select Customer and try again"
                Exit Sub
            End If
            lblerrmsg1 = lblerrmsg

            txtItem = CType(headerRow.FindControl("txt_Item"), Usr_Ctrl_SearchListVer2)
            txt_Itemid = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
            txt_Rate = CType(headerRow.FindControl("txt_Rate"), TextBox)
            txt_uom = CType(headerRow.FindControl("txt_uom"), TextBox)
            txt_uomid = CType(headerRow.FindControl("txt_uomid"), HiddenField)
            txt_RT = CType(headerRow.FindControl("txt_RT"), HiddenField)
            txt_Qty = CType(headerRow.FindControl("txt_Qty"), TextBox)
            txt_Amount = CType(headerRow.FindControl("txt_amount"), TextBox)
            '  txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
            Dim txtPartnumber As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("DDL_PN"), Usr_Ctrl_SearchListVer2)

            txtUOMScale = CType(headerRow.FindControl("txt_UOMScale"), HiddenField)

            Dim txtSaleRate As TextBox = CType(headerRow.FindControl("txt_SaleRate"), TextBox)
            Dim txtFixedRate As TextBox = CType(headerRow.FindControl("txt_FixedRate"), TextBox)
            Dim txtidisc As TextBox = CType(headerRow.FindControl("txt_IDisPer"), TextBox)
            Dim txtcdisc As TextBox = CType(headerRow.FindControl("txt_CDisPer"), TextBox)

            Dim hidreateoverride As HiddenField = CType(ParentObj.Parent.FindControl("hidreateoverride"), HiddenField)
            If hidreateoverride.Value = "0" Then
                txt_Rate.Attributes.Add("disabled", True)
                txtSaleRate.Attributes.Add("disabled", True)
                txtFixedRate.Attributes.Add("disabled", True)
                txtidisc.Attributes.Add("disabled", True)
                txtcdisc.Attributes.Add("disabled", True)
            End If

            Dim txtId As HiddenField
            Dim txtNo As TextBox
            Dim ddItems As DropDownList
            Dim txtItemDetailIdId As HiddenField
            txtId = CType(headerRow.FindControl("txt_ID"), HiddenField)
            txtNo = CType(headerRow.FindControl("txt_NO"), TextBox)
            'Nathan
            ddItems = CType(headerRow.FindControl("dd_Item_DetailId"), DropDownList)
            Dim strparam As String
            Dim dt As New DataTable

            If ddagainst.SelectedValue = "4" Then
                txt_Qty.Attributes.Add("disabled", True)
            End If

            If (txtChangeIndex.Text = "1") Then

                If ddagainst.SelectedValue = "3" Then
                    Dim hid_SupplierID As HiddenField = CType(ParentObj.Parent.FindControl("hidcustomerid"), HiddenField)


                    If Not txtNo.Text.IndexOf("/") = -1 Then
                        Dim stryearpo() As String
                        stryearpo = txtNo.Text.Split("/")
                        strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, stryearpo(0), 1)
                        strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                        strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, stryearpo(1), 1)
                    Else
                        strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, txtNo.Text, 1)
                        strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                        strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                    End If

                    Dim hidin As HiddenField = CType(ParentObj.Parent.FindControl("hidpb"), HiddenField)
                    strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hid_SupplierID.Value, 1)
                    strparam &= dbac.fn_concat("CurrentSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidin.Value, 0)

                    ds = dbac.fn_sp_DataSetTblNm("sp_00486_S_DCSalesItems", strparam, "SOD")

                    If Not ds Is Nothing Then
                        dt = ds.Tables("SOD")
                        txtChangeIndex.Text = "-1"
                        If dt.Rows.Count > 0 Then
                            'txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
                            'dbac.sb_SelectInAssign(ddItems, "Name", "DCsaleDetailID", dt)
                            dbac.sb_SelectInAssign(ddItems, "ItemCode", "DCsaleDetailID", dt)

                            If (dt.Rows.Count > 0) Then
                                txtId.Value = dt.Rows(0)("DCsaleid")
                                ddItems.Attributes.Remove("disabled")
                                txtPartnumber.Attributes.Add("disabled", True)
                                txtNo.Attributes.Add("disabled", True)
                                If dt.Rows.Count = 1 Then
                                    txtChangeIndex.Text = "2"
                                    dbac.sb_SelectInList(ddItems, dt.Rows(0)("DCsaleDetailID"))
                                End If
                            End If
                        Else
                            lblerrmsg.Text = "All items for this DC Sales are billed."
                        End If
                    Else
                        lblerrmsg.Text = "DC Sales No : " & txtNo.Text & " does not belong to this Customer."
                    End If


                ElseIf ddagainst.SelectedValue = "2" Then

                    Dim hid_SupplierID As HiddenField = CType(ParentObj.Parent.FindControl("hidcustomerid"), HiddenField)

                    If Not txtNo.Text.IndexOf("/") = -1 Then
                        Dim stryearpo() As String
                        stryearpo = txtNo.Text.Split("/")
                        strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, stryearpo(0), 1)
                        strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                        strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, stryearpo(1), 1)
                    Else
                        strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, txtNo.Text, 1)
                        strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                        strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                    End If

                    Dim hidin As HiddenField = CType(ParentObj.Parent.FindControl("hidpb"), HiddenField)
                    strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hid_SupplierID.Value, 1)
                    strparam &= dbac.fn_concat("CurrentSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidin.Value, 0)

                    ds = dbac.fn_sp_DataSetTblNm("sp_00492_S_SalesOrderItems", strparam, "SOD")

                    txtChangeIndex.Text = "-1"

                    If Not ds Is Nothing Then
                        dt = ds.Tables("SOD")
                        If dt.Rows.Count > 0 Then
                            'txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
                            dbac.sb_SelectInAssign(ddItems, "ItemCode", "saleorderDetailID", dt)
                            If (dt.Rows.Count > 0) Then
                                txtId.Value = dt.Rows(0)("saleorderid")
                                ddItems.Attributes.Remove("disabled")
                                txtPartnumber.Attributes.Add("disabled", True)
                                txtNo.Attributes.Add("disabled", True)
                                If dt.Rows.Count = 1 Then
                                    txtChangeIndex.Text = "2"
                                    dbac.sb_SelectInList(ddItems, dt.Rows(0)("SaleOrderDetailID"))
                                End If

                            End If
                        Else
                            lblerrmsg.Text = "All items for this Sales Order are billed."
                        End If
                    Else
                        lblerrmsg.Text = "Sales Order No : " & txtNo.Text & " does not belong to this Customer."
                    End If
                End If
            End If

            If (txtChangeIndex.Text = "2") Then

                If ddagainst.SelectedValue = "3" Then
                    txtItemDetailIdId = CType(headerRow.FindControl("txt_Item_DetailId_Id"), HiddenField)
                    txtItemDetailIdId.Value = ddItems.SelectedItem.Value
                    Dim strID() As String = ddItems.SelectedItem.Value.Split(",")
                    Dim hidin As HiddenField = CType(ParentObj.Parent.FindControl("hidpb"), HiddenField)
                    ds = dbac.fn_sp_DataSet("sp_00487_S_DCItemsDet", dbac.fn_concat("DCSaleDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strID(1), 1) & _
                    dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1) & _
                    dbac.fn_concat("CurrentSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidin.Value, 0))
                    txtChangeIndex.Text = "-1"
                    If Not ds Is Nothing Then
                        If (ds.Tables(0).Rows.Count > 0) Then

                            Dim txt_AmountVat As TextBox = CType(headerRow.FindControl("txt_AmountVat"), TextBox)
                            Dim txt_Taxid As HiddenField = CType(headerRow.FindControl("txt_Taxid"), HiddenField)
                            Dim txt_UOMScale As HiddenField = CType(headerRow.FindControl("txt_UOMScale"), HiddenField)
                            Dim chkvat As CheckBox = CType(ParentObj.Parent.FindControl("chkIsVat"), CheckBox)
                            Dim cbovat As DropDownList = CType(ParentObj.Parent.FindControl("cboTax"), DropDownList)


                            txt_AmountVat.Text = RepNull(ds.Tables(0).Rows(0)("TaxPercent"))
                            txt_Taxid.Value = RepNull(ds.Tables(0).Rows(0)("TaxID"))

                            If chkvat.Checked = True Then
                                txt_Rate.Text = ds.Tables(0).Rows(0)("itemrate") / (1 + (RepNull(ds.Tables(0).Rows(0)("TaxPercent") / 100)))
                            Else
                                Dim ds2 As New DataSet
                                Dim strparam2 As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, cbovat.SelectedValue, 0)
                                ds2 = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam2, "Tax")
                                If Not ds2 Is Nothing Then
                                    If ds2.Tables("Tax").Rows.Count > 0 Then
                                        txt_Rate.Text = ds.Tables(0).Rows(0)("itemrate") / (1 + (RepNull(ds2.Tables("Tax").Rows(0)("Tax") / 100)))
                                    End If
                                End If
                            End If

                            txtFixedRate.Text = ds.Tables(0).Rows(0)("itemrate")
                            txtSaleRate.Text = CDec(txt_Rate.Text) - ((CDec(txt_Rate.Text) / 100) * ds.Tables(0).Rows(0)("idisc")) - ((CDec(txt_Rate.Text) / 100) * ds.Tables(0).Rows(0)("cdisc"))
                            txt_Amount.Text = ds.Tables(0).Rows(0)("quantity") * CDec(txtSaleRate.Text)
                            txtidisc.Text = ds.Tables(0).Rows(0)("idisc")
                            txtcdisc.Text = ds.Tables(0).Rows(0)("cdisc")
                            txtPartnumber.UsrCtrlText = ds.Tables(0).Rows(0)("partnumber")
                            txtPartnumber.UsrCtrl_AcceptChanges()
                            txt_Itemid.Value = ds.Tables(0).Rows(0)("itemid")
                            txt_uom.Text = ds.Tables(0).Rows(0)("uomname")
                            txt_uomid.Value = ds.Tables(0).Rows(0)("uomid")
                            txt_Qty.Text = ds.Tables(0).Rows(0)("quantity")
                            txt_UOMScale.Value = ds.Tables(0).Rows(0)("Scale")
                            txtItem.UsrCtrlText = ds.Tables(0).Rows(0)("ItemDesc")
                            txtItem.UsrCtrl_AcceptChanges()

                        End If
                    End If
                ElseIf ddagainst.SelectedValue = "2" Then

                    txtItemDetailIdId = CType(headerRow.FindControl("txt_Item_DetailId_Id"), HiddenField)
                    txtItemDetailIdId.Value = ddItems.SelectedItem.Value
                    Dim strID() As String = ddItems.SelectedItem.Value.Split(",")
                    Dim txtdate As TextBox = CType(ParentObj.Parent.FindControl("txtDate"), TextBox)
                    Dim hidin As HiddenField = CType(ParentObj.Parent.FindControl("hidpb"), HiddenField)
                    ds = dbac.fn_sp_DataSet("sp_00493_S_SOItemsDet", _
                    dbac.fn_concat("SaleOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strID(1), 1) & _
                    dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtdate.Text, 1) & _
                    dbac.fn_concat("CurrentSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidin.Value, 0))
                    txtChangeIndex.Text = "-1"

                    Dim chkvat As CheckBox = CType(ParentObj.Parent.FindControl("chkIsVat"), CheckBox)
                    Dim cbovat As DropDownList = CType(ParentObj.Parent.FindControl("cboTax"), DropDownList)


                    If Not ds Is Nothing Then
                        If (ds.Tables(0).Rows.Count > 0) Then

                            Dim txt_AmountVat As TextBox = CType(headerRow.FindControl("txt_AmountVat"), TextBox)
                            Dim txt_Taxid As HiddenField = CType(headerRow.FindControl("txt_Taxid"), HiddenField)
                            Dim txt_UOMScale As HiddenField = CType(headerRow.FindControl("txt_UOMScale"), HiddenField)

                            txt_AmountVat.Text = RepNull(ds.Tables(0).Rows(0)("TaxPercent"))
                            txt_Taxid.Value = RepNull(ds.Tables(0).Rows(0)("TaxID"))


                            If chkvat.Checked = True Then
                                txt_Rate.Text = ds.Tables(0).Rows(0)("fixedrate") / (1 + (RepNull(ds.Tables(0).Rows(0)("TaxPercent") / 100)))
                            Else
                                Dim ds2 As New DataSet
                                Dim strparam2 As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, cbovat.SelectedValue, 0)
                                ds2 = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam2, "Tax")
                                If Not ds2 Is Nothing Then
                                    If ds2.Tables("Tax").Rows.Count > 0 Then
                                        txt_Rate.Text = ds.Tables(0).Rows(0)("fixedrate") / (1 + (RepNull(ds2.Tables("Tax").Rows(0)("Tax") / 100)))
                                    End If
                                End If
                            End If

                            txt_RT.Value = ds.Tables(0).Rows(0)("RateType")

                            If ds.Tables(0).Rows(0)("IsSORate") = 0 And ds.Tables(0).Rows(0)("RateType") = 1 Then
                                txtSaleRate.Text = txt_Rate.Text
                                txtidisc.Text = 0
                                txtcdisc.Text = 0
                            Else
                                txtSaleRate.Text = CDec(txt_Rate.Text) - ((CDec(txt_Rate.Text) / 100) * ds.Tables(0).Rows(0)("idisc")) - ((CDec(txt_Rate.Text) / 100) * ds.Tables(0).Rows(0)("cdisc"))
                                txtidisc.Text = ds.Tables(0).Rows(0)("idisc")
                                txtcdisc.Text = ds.Tables(0).Rows(0)("cdisc")
                            End If

                            txtItem.UsrCtrlText = ds.Tables(0).Rows(0)("ItemDesc")
                            txtItem.UsrCtrl_AcceptChanges()
                            txtFixedRate.Text = ds.Tables(0).Rows(0)("fixedrate")
                            txtPartnumber.UsrCtrlText = ds.Tables(0).Rows(0)("partnumber")
                            txtPartnumber.UsrCtrl_AcceptChanges()
                            txt_Itemid.Value = ds.Tables(0).Rows(0)("itemid")
                            txt_uom.Text = ds.Tables(0).Rows(0)("uomname")
                            txt_uomid.Value = ds.Tables(0).Rows(0)("uomid")
                            txt_Qty.Text = ds.Tables(0).Rows(0)("quantity")
                            txt_Amount.Text = CDec(txtSaleRate.Text) * ds.Tables(0).Rows(0)("quantity")
                            txt_UOMScale.Value = ds.Tables(0).Rows(0)("Scale")
                        End If
                    End If
                End If
            End If
            If (txtChangeIndex.Text = "3") Then
                If ddagainst.SelectedValue = "1" Then
                    Dim hid_SupplierID As HiddenField = CType(ParentObj.Parent.FindControl("hidcustomerid"), HiddenField)
                    Dim txtdate As TextBox = CType(ParentObj.Parent.FindControl("txtDate"), TextBox)
                    txtItemDetailIdId = CType(headerRow.FindControl("txt_Item_DetailId_Id"), HiddenField)
                    Dim chkvat As CheckBox = CType(ParentObj.Parent.FindControl("chkIsVat"), CheckBox)
                    Dim cbovat As DropDownList = CType(ParentObj.Parent.FindControl("cboTax"), DropDownList)

                    txtItemDetailIdId.Value = -1

                    strparam = dbac.fn_concat("itemcode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtPartnumber.UsrCtrlText, 1)
                    strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hid_SupplierID.Value, 1)
                    strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                    strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtdate.Text, 0)

                    ds = dbac.fn_sp_DataSet("sp_00494_S_ItemsDet", strparam)
                    txtChangeIndex.Text = "-1"
                    If Not ds Is Nothing Then
                        If (ds.Tables(0).Rows.Count > 0) Then
                            dbac.sb_SelectInAssign(ddItems, "PartNumber", "DetailID", ds.Tables(0))
                            dbac.sb_SelectInList(ddItems, ds.Tables(0).Rows(0)("DetailID"))
                            ddItems.Attributes.Add("disabled", True)

                            Dim txt_AmountVat As TextBox = CType(headerRow.FindControl("txt_AmountVat"), TextBox)
                            Dim txt_Taxid As HiddenField = CType(headerRow.FindControl("txt_Taxid"), HiddenField)
                            Dim txt_UOMScale As HiddenField = CType(headerRow.FindControl("txt_UOMScale"), HiddenField)


                            txt_AmountVat.Text = ds.Tables(0).Rows(0)("TaxPercent")
                            txt_Taxid.Value = RepNull(ds.Tables(0).Rows(0)("TaxID"))




                            If chkvat.Checked = True Then
                                txt_Rate.Text = ds.Tables(0).Rows(0)("fixedrate") / (1 + (RepNull(ds.Tables(0).Rows(0)("TaxPercent") / 100)))
                            Else
                                Dim ds2 As New DataSet
                                Dim strparam2 As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
                                ds2 = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam2, "Tax")
                                If Not ds2 Is Nothing Then
                                    If ds2.Tables("Tax").Rows.Count > 0 Then
                                        txt_Rate.Text = ds.Tables(0).Rows(0)("fixedrate") / (1 + (RepNull(ds2.Tables("Tax").Rows(0)("Tax") / 100)))
                                    End If
                                End If
                            End If

                            If ds.Tables(0).Rows(0)("RateType") = 1 Then
                                txt_Rate.BackColor = Drawing.Color.Yellow
                                txtSaleRate.Text = txt_Rate.Text
                                txtidisc.Text = 0
                                txtcdisc.Text = 0
                            Else
                                txt_Rate.BackColor = Drawing.Color.White
                                txtSaleRate.Text = CDec(txt_Rate.Text) - ((CDec(txt_Rate.Text) / 100) * ds.Tables(0).Rows(0)("idisper")) - ((CDec(txt_Rate.Text) / 100) * ds.Tables(0).Rows(0)("cdisper"))
                                txtidisc.Text = ds.Tables(0).Rows(0)("idisper")
                                txtcdisc.Text = ds.Tables(0).Rows(0)("cdisper")
                            End If

                            txtFixedRate.Text = ds.Tables(0).Rows(0)("FixedRate")
                            txt_Itemid.Value = ds.Tables(0).Rows(0)("itemid")
                            txt_uom.Text = ds.Tables(0).Rows(0)("uomname")
                            txt_uomid.Value = ds.Tables(0).Rows(0)("uomid")
                            txt_UOMScale.Value = ds.Tables(0).Rows(0)("Scale")
                            txt_Qty.Text = 0
                            txt_Amount.Text = 0
                            txtItem.UsrCtrlText = ds.Tables(0).Rows(0)("itemname")
                            txtItem.UsrCtrl_AcceptChanges()
                            txt_RT.Value = ds.Tables(0).Rows(0)("RateType")
                        Else
                            lblerrmsg.Text = "The entered code is invalid."
                        End If

                    End If
                End If
            End If
            HideCol(GVIdeaGrid)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Sub sb_BeforeRowEdit(ByVal intRow As Int16, ByRef Cancel As Boolean, ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label)
        Try
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
            Dim txtSaleRate As TextBox = CType(headerRow.FindControl("txt_SaleRate"), TextBox)
            Dim txtFixedRate As TextBox = CType(headerRow.FindControl("txt_FixedRate"), TextBox)
            Dim txtidisc As TextBox = CType(headerRow.FindControl("txt_IDisPer"), TextBox)
            Dim txtcdisc As TextBox = CType(headerRow.FindControl("txt_CDisPer"), TextBox)
            ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim hidreateoverride As HiddenField = CType(ParentObj.Parent.FindControl("hidreateoverride"), HiddenField)
            If hidreateoverride.Value = "0" Then
                txt_Rate.Attributes.Add("disabled", True)
                txtSaleRate.Attributes.Add("disabled", True)
                txtFixedRate.Attributes.Add("disabled", True)
                txtidisc.Attributes.Add("disabled", True)
                txtcdisc.Attributes.Add("disabled", True)
            End If

            Cancel = True

            Dim ddItems As DropDownList
            Dim dtInv As DataTable = CType(HttpContext.Current.Session("SessSI" + "_" + GID), DataTable)
            Dim dt As New DataTable
            ddItems = CType(headerRow.FindControl("dd_Item_DetailId"), DropDownList)
            ddItems.Items.Clear()

            Dim ddagainst As DropDownList = CType(ParentObj.Parent.FindControl("cboBillAgainst"), DropDownList)
            If ddagainst.SelectedValue = "4" Then
                ddItems.Items.Clear()
                dbac.sb_SelectIn_AddList(ddItems, dtInv.Rows(intRow)("Item_DetailId"), dtInv.Rows(intRow)("Item_DetailId_id"))
                ddItems.Attributes.Add("disabled", True)
                Dim txt_Qty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
                txt_Qty.Attributes.Add("disabled", True)
            ElseIf ddagainst.SelectedValue = "3" Then
                Dim strparam As String, ds As DataSet
                Dim hid_SupplierID As HiddenField = CType(ParentObj.Parent.FindControl("hidcustomerid"), HiddenField)

                If Not dtInv.Rows(intRow)("No").ToString.IndexOf("/") = -1 Then
                    Dim stryearpo() As String
                    stryearpo = dtInv.Rows(intRow)("No").ToString.Split("/")
                    strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, stryearpo(0), 1)
                    strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                    strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, stryearpo(1), 1)
                Else
                    strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtInv.Rows(intRow)("No"), 1)
                    strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                    strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                End If

                Dim hidin As HiddenField = CType(ParentObj.Parent.FindControl("hidpb"), HiddenField)
                strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hid_SupplierID.Value, 1)
                strparam &= dbac.fn_concat("CurrentSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidin.Value, 0)

                ds = dbac.fn_sp_DataSetTblNm("sp_00486_S_DCSalesItems", strparam, "DCS")

                If Not ds Is Nothing Then
                    dt = ds.Tables("DCS")

                    If dt.Rows.Count > 0 And dt.Rows.Count = dtInv.Rows.Count Then
                        dbac.sb_SelectInAssign(ddItems, "ItemCode", "DCSaleDetailID", dt)
                    Else
                        ddItems.Items.Clear()
                        dbac.sb_SelectIn_AddList(ddItems, dtInv.Rows(intRow)("Item_DetailId"), dtInv.Rows(intRow)("Item_DetailId_id"))
                    End If
                    ddItems.Attributes.Add("disabled", True)
                Else
                    ddItems.Items.Clear()
                    dbac.sb_SelectIn_AddList(ddItems, dtInv.Rows(intRow)("Item_DetailId"), dtInv.Rows(intRow)("Item_DetailId_id"))
                    ddItems.Attributes.Add("disabled", True)
                End If


            ElseIf ddagainst.SelectedValue = "2" Then

                Dim strparam As String, ds As DataSet
                Dim hid_SupplierID As HiddenField = CType(ParentObj.Parent.FindControl("hidcustomerid"), HiddenField)




                If Not dtInv.Rows(intRow)("No").ToString.IndexOf("/") = -1 Then
                    Dim stryearpo() As String
                    stryearpo = dtInv.Rows(intRow)("No").ToString.Split("/")
                    strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, stryearpo(0), 1)
                    strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                    strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, stryearpo(1), 1)
                Else
                    strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtInv.Rows(intRow)("No"), 1)
                    strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                    strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                End If

                Dim hidin As HiddenField = CType(ParentObj.Parent.FindControl("hidpb"), HiddenField)
                strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hid_SupplierID.Value, 1)
                strparam &= dbac.fn_concat("CurrentSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidin.Value, 0)

                ds = dbac.fn_sp_DataSetTblNm("sp_00492_S_SalesOrderItems", strparam, "DCS")
                dt = ds.Tables("DCS")

                If Not ds Is Nothing Then
                    dt = ds.Tables("DCS")

                    If dt.Rows.Count > 0 And dt.Rows.Count = dtInv.Rows.Count Then
                        dbac.sb_SelectInAssign(ddItems, "ItemCode", "SaleOrderDetailID", dt)
                    Else
                        ddItems.Items.Clear()
                        dbac.sb_SelectIn_AddList(ddItems, dtInv.Rows(intRow)("Item_DetailId"), dtInv.Rows(intRow)("Item_DetailId_id"))

                    End If
                    ddItems.Attributes.Add("disabled", True)
                Else
                    ddItems.Items.Clear()
                    dbac.sb_SelectIn_AddList(ddItems, dtInv.Rows(intRow)("Item_DetailId"), dtInv.Rows(intRow)("Item_DetailId_id"))
                End If

            ElseIf ddagainst.SelectedValue = "1" Then

                dtInv.Rows(intRow)("Item_DetailID_id") = dtInv.Rows(intRow)("ItemID") & ",0"
                dtInv.Rows(intRow)("No") = 0
                dtInv.Rows(intRow)("ID") = 0
                dtInv.AcceptChanges()
                HttpContext.Current.Session("SessSI" + "_" + GID) = dtInv

                ddItems.Items.Clear()
                dbac.sb_SelectIn_AddList(ddItems, dtInv.Rows(intRow)("Item_DetailId"), dtInv.Rows(intRow)("Item_DetailId_id"))
                ddItems.Attributes.Add("disabled", True)

            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control)
        ParentObj = varParentObj
    End Sub

    Sub LoadTaxGrid()



        Try
            ''---FOR SESSION HANDLING----'Sabari-5-july-24

            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim dtPurBill As DataTable
            dtPurBill = New DataTable
            Dim chkvat As CheckBox = CType(ParentObj.Parent.FindControl("chkIsVat"), CheckBox)
            Dim cbovat As DropDownList = CType(ParentObj.Parent.FindControl("cboTax"), DropDownList)
            dtPurBill = CType(HttpContext.Current.Session("SessSI" + "_" + GID), DataTable)
            Dim gvtax As GridView = CType(ParentObj.Parent.FindControl("gvtax"), GridView)
            Dim pnltax As UpdatePanel = CType(ParentObj.Parent.FindControl("pnltax"), UpdatePanel)
            Dim hidpb As HiddenField = CType(ParentObj.Parent.FindControl("hidpb"), HiddenField)
           

            Dim dt As New DataTable
            Dim dtSess As New DataTable
            Dim dr As DataRow
            Dim intcnt As Int16 = 0
            Dim decAmt As Decimal
            Dim Col As New Collection

            dt.Columns.Add("%", GetType(Decimal))
            dt.Columns.Add("Ass.Value", GetType(Decimal))
            dt.Columns.Add("Amount", GetType(Decimal))
            dt.Columns.Add("TaxID", GetType(Integer))
            dt.Columns.Add("SaleTaxID", GetType(Integer))
            dt.Columns.Add("ICURRENT_AMD", GetType(Char))

            If hidpb.Value <> "0" Then

                If chkvat.Checked = True Then

                    Dim Dv() As Data.DataRow
                    Dv = dtPurBill.Select("ICURRENT_AMD<>'D'")
                    For intcnt = 0 To Dv.Length - 1
                        If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
                            If Col.Contains(CStr(Dv(intcnt)("TaxID"))) = False Then
                                Col.Add(Dv(intcnt)("Amount") & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                            Else
                                Dim strItem As String = Col.Item(CStr(Dv(intcnt)("TaxID")))
                                Dim strSplit As String() = strItem.Split("~")
                                decAmt = Dv(intcnt)("Amount") + CDec(strSplit(0).ToString)
                                Col.Remove(CStr(Dv(intcnt)("TaxID")))
                                Col.Add(decAmt & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                            End If
                        End If
                    Next

                    Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("InvTax" + "_" + GID), DataTable)
                    Dim intj As Integer

                    For intj = 0 To dtPurBillTax.Rows.Count - 1
                        If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
                            dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                            dtPurBillTax.AcceptChanges()
                        Else
                            Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                            Dim strSplit As String() = strItem.Split("~")
                            dtPurBillTax.Rows(intj)("Ass.Value") = CDec(strSplit(0).ToString)
                            dtPurBillTax.Rows(intj)("Amount") = ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString))
                            dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                            dtPurBillTax.AcceptChanges()
                        End If

                    Next

                    For intcnt = 1 To Col.Count

                        Dim strItem As String = Col.Item(intcnt).ToString
                        Dim strSplit As String() = strItem.Split("~")
                        Dim DvTaxAdd() As Data.DataRow


                        DvTaxAdd = dtPurBillTax.Select("TaxID=" & CInt(strSplit(2).ToString))

                        If DvTaxAdd.Length = 0 Then
                            dr = dtPurBillTax.NewRow
                            dr("%") = CDec(strSplit(1).ToString)
                            dr("Ass.Value") = CDec(strSplit(0).ToString)
                            dr("Amount") = ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString))
                            dr("TaxID") = CInt(strSplit(2).ToString)
                            dr("SaleTaxID") = 0
                            dr("ICURRENT_AMD") = "I"
                            dtPurBillTax.Rows.Add(dr)
                            dtPurBillTax.AcceptChanges()
                        End If

                    Next

                    dt = dtPurBillTax
                    HttpContext.Current.Session("InvTax" + "_" + GID) = dtPurBillTax


                Else

                    If cbovat.SelectedValue <> "-1" Then

                        Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("InvTax" + "_" + GID), DataTable)
                        Dim intj As Integer

                        For intj = 0 To dtPurBillTax.Rows.Count - 1
                            dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                            dtPurBillTax.AcceptChanges()
                        Next

                        Dim Dv() As DataRow
                        Dv = dtPurBill.Select("ICURRENT_AMD<>'D'")

                        For intcnt = 0 To Dv.Length - 1
                            If Not IsDBNull(Dv(intcnt)("Amount")) Then
                                decAmt = decAmt + Dv(intcnt)("Amount")
                            End If
                        Next


                        dr = dtPurBillTax.NewRow
                        Dim ds As New DataSet
                        Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
                        ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

                        dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                        dr("Ass.Value") = decAmt
                        dr("Amount") = ((decAmt / 100) * dr("%"))
                        dr("TaxID") = cbovat.SelectedValue
                        dr("SaleTaxID") = 0
                        dr("ICURRENT_AMD") = "I"
                        dtPurBillTax.Rows.Add(dr)
                        dtPurBillTax.AcceptChanges()
                        HttpContext.Current.Session("InvTax" + "_" + GID) = dtPurBillTax
                        dt = dtPurBillTax

                    End If
                End If

            Else

                If chkvat.Checked = True Then

                    For intcnt = 0 To dtPurBill.Rows.Count - 1
                        If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
                            If Col.Contains(CStr(dtPurBill.Rows(intcnt)("TaxID"))) = False Then
                                Col.Add(dtPurBill.Rows(intcnt)("Amount") & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                            Else
                                Dim strItem As String = Col.Item(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                Dim strSplit As String() = strItem.Split("~")
                                decAmt = dtPurBill.Rows(intcnt)("Amount") + CDec(strSplit(0).ToString)
                                Col.Remove(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                                Col.Add(decAmt & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                            End If
                        End If
                    Next

                    dt.Rows.Clear()
                    For intcnt = 1 To Col.Count
                        dr = dt.NewRow
                        Dim strItem As String = Col.Item(intcnt).ToString
                        Dim strSplit As String() = strItem.Split("~")
                        dr("%") = CDec(strSplit(1).ToString)
                        dr("Ass.Value") = CDec(strSplit(0).ToString)
                        dr("Amount") = ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString))
                        dr("TaxID") = CInt(strSplit(2).ToString)
                        dr("SaleTaxID") = 0
                        dr("ICURRENT_AMD") = "I"
                        dt.Rows.Add(dr)
                        dt.AcceptChanges()
                    Next

                    HttpContext.Current.Session("InvTax" + "_" + GID) = dt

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

                        dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                        dr("Ass.Value") = decAmt
                        dr("Amount") = ((decAmt / 100) * dr("%"))
                        dr("TaxID") = cbovat.SelectedValue
                        dr("SaleTaxID") = 0
                        dr("ICURRENT_AMD") = "I"
                        dt.Rows.Add(dr)
                        dt.AcceptChanges()
                        HttpContext.Current.Session("InvTax" + "_" + GID) = dt

                    End If
                End If
            End If

            Dim DVFin As DataView
            DVFin = dt.DefaultView
            DVFin.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U'"
            Dim upnltaxsum As UpdatePanel = CType(ParentObj.Parent.FindControl("upnltaxsum"), UpdatePanel)
            Dim pnltaxsum As Panel = CType(ParentObj.Parent.FindControl("pnltaxsum"), Panel)
            'Redesigned pages (e.g. TN_InvoiceV1) dropped the pnltaxsum/upnltaxsum
            'toggle heading in favour of a static Tax Summary card, so guard for Nothing.
            If pnltaxsum IsNot Nothing Then
                If DVFin.Count > 0 Then
                    pnltaxsum.Style.Add("display", "table-cell")
                Else
                    pnltaxsum.Style.Add("display", "none")
                End If
                If upnltaxsum IsNot Nothing Then upnltaxsum.Update()
            End If
            gvtax.DataSource = DVFin
            gvtax.DataBind()
            pnltax.Update()
            CalculateTotals()
        Catch ex As Exception
            CType(ParentObj.Parent.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try

    End Sub
    Public Sub CalculateTotals()

        Try
            ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            LoadServiceTaxPercent()

            Dim dbltotothamt As Double, totalamt As Double, totaltaxamt As Double, j As Integer
            Dim dt As DataTable = CType(HttpContext.Current.Session("SessSI" + "_" + GID), System.Data.DataTable)
            Dim Dvaq() As Data.DataRow

            If Not HttpContext.Current.Session("SessSI" + "_" + GID) Is Nothing Then


                Dvaq = dt.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")

                For j = 0 To Dvaq.Length - 1
                    totalamt += Dvaq(j)("Amount")
                Next
            End If

            Dim dttax As DataTable = CType(HttpContext.Current.Session("InvTax" + "_" + GID), System.Data.DataTable)

            If Not HttpContext.Current.Session("InvTax" + "_" + GID) Is Nothing Then

                Dvaq = dttax.Select("ICURRENT_AMD='I' OR ICURRENT_AMD='U' OR ICURRENT_AMD='N'")
                For j = 0 To Dvaq.Length - 1
                    totaltaxamt += (Dvaq(j)("Ass.Value") / 100) * Dvaq(j)("%")
                Next
            End If


            Dim dtother As System.Data.DataTable

            dtother = CType(HttpContext.Current.Session("DT_OthCharge" + "_" + GID), System.Data.DataTable)


            Dim intj As Integer

            If (Not HttpContext.Current.Session("DT_OthCharge" + "_" + GID) Is Nothing) Then
                Dvaq = dtother.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
                For intj = 0 To Dvaq.Length - 1
                    dbltotothamt += CDbl(Dvaq(intj)("OtherAmount"))
                Next
            End If


            Dim dtlcg As System.Data.DataTable

            dtlcg = CType(HttpContext.Current.Session("InvLabChg" + "_" + GID), System.Data.DataTable)
            Dim totalSeramt As Decimal, totalSerTaxAmt As Decimal, totalSBCTaxAmt As Decimal, totalKKCTaxAmt As Decimal


            If (Not HttpContext.Current.Session("InvLabChg" + "_" + GID) Is Nothing) Then
                Dvaq = dtlcg.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
                For intj = 0 To Dvaq.Length - 1
                    totalSeramt += CDbl(Dvaq(intj)("Amount_Item"))
                    totalSerTaxAmt += CDbl(Dvaq(intj)("Amount_Tax"))
                    totalSBCTaxAmt += CDbl(Dvaq(intj)("SwachhB_Cess_Amount"))
                    totalKKCTaxAmt += CDbl(Dvaq(intj)("Krishi_Kalyan_Cess_Amount"))

                Next
                Dim lblLabour As Label = CType(ParentObj.Parent.FindControl("lblLabour"), Label)
                Dim pnllblLabour As UpdatePanel = CType(ParentObj.Parent.FindControl("pnllblLabour"), UpdatePanel)

                If Dvaq.Length > 0 Then
                    lblLabour.Style.Add("display", "table-cell")
                Else
                    lblLabour.Style.Add("display", "none")
                End If

                pnllblLabour.Update()
            End If


            Dim pnlGridTotal As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlGridTotal"), UpdatePanel)
            Dim gvtotal As GridView = CType(ParentObj.Parent.FindControl("gvtotal"), GridView)
            Dim hidSwachhB_Cess_Per As HiddenField = CType(ParentObj.Parent.FindControl("hidswacchtaxpercent"), HiddenField)
            Dim hidKrishiK_Cess_Per As HiddenField = CType(ParentObj.Parent.FindControl("hidKrishitaxPercent"), HiddenField)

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
            drtot("Description") = "Total Tax Amount"
            drtot("Amount") = Format(totaltaxamt, "F")
            dttot.Rows.Add(drtot)

            drtot = dttot.NewRow
            drtot("Description") = "Total Other Amount"
            drtot("Amount") = Format(dbltotothamt, "F")
            dttot.Rows.Add(drtot)

            Dim ddagainst As DropDownList = CType(ParentObj.Parent.FindControl("cboBillAgainst"), DropDownList)
            If ddagainst.SelectedValue = "4" Or ddagainst.SelectedValue = "1" Or ddagainst.SelectedValue = "5" Then
                drtot = dttot.NewRow
                drtot("Description") = "Total Labour Charges"
                drtot("Amount") = Format(totalSeramt, "F")
                dttot.Rows.Add(drtot)

                Dim hidservicetaxyesno As HiddenField = CType(ParentObj.Parent.FindControl("hidservicetaxyesno"), HiddenField)

                If hidservicetaxyesno.Value = "yes" Then
                    drtot = dttot.NewRow
                    drtot("Description") = "Total Service Tax Amount"
                    drtot("Amount") = Format(totalSerTaxAmt, "F")
                    dttot.Rows.Add(drtot)
                    drtot = dttot.NewRow
                    drtot("Description") = "Total SwachhBCess Tax Amount"
                    drtot("Amount") = Format(totalSBCTaxAmt, "F")
                    dttot.Rows.Add(drtot)
                    drtot = dttot.NewRow
                    drtot("Description") = "Total KrishiKCess Tax Amount"
                    drtot("Amount") = Format(totalKKCTaxAmt, "F")
                    dttot.Rows.Add(drtot)
                End If
            End If

           

            Dim dbltamt As Double = 0
            dbltamt = Math.Round(dbltotothamt, 2) + Math.Round(totaltaxamt, 2) + Math.Round(totalamt, 2) + Math.Round(totalSeramt, 2) + Math.Round(totalSerTaxAmt, 2) + Math.Round(totalSBCTaxAmt, 2) + Math.Round(totalKKCTaxAmt, 2)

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

            'drtot("Amount") = Format(Math.Ceiling(tot) - (tot), "F")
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

            'drtot("Amount") = Format(Math.Ceiling(tot), "F")
            dttot.Rows.Add(drtot)

            dttot.AcceptChanges()

            gvtotal.DataSource = dttot
            gvtotal.DataBind()

            If hidSwachhB_Cess_Per.Value = 0 Then
                gvtotal.Rows(5).Visible = False
            End If
            If hidKrishiK_Cess_Per.Value = 0 Then
                gvtotal.Rows(6).Visible = False
            End If

            pnlGridTotal.Update()



        Catch ex As Exception
            CType(ParentObj.Parent.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Sub sb_AferGridLoad(ByVal GVIdeaGrid As GridView, ByVal ID As String, ByVal lbl As Label, ByRef secondlevel As Object)
        Dim dt As DataTable
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
        txtqty.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
        Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
        txt_Rate.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")

        Dim txt_IDisPer As TextBox = CType(headerRow.FindControl("txt_IDisPer"), TextBox)
        txt_IDisPer.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
        Dim txt_SaleRate As TextBox = CType(headerRow.FindControl("txt_SaleRate"), TextBox)
        txt_SaleRate.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
        Dim txt_CDisPer As TextBox = CType(headerRow.FindControl("txt_CDisPer"), TextBox)
        txt_CDisPer.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")

        ''----FOR SESSION HANDLING- 'Sabari-5-july-24
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        If ID <> "0" Then

            Dim ds As DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList


            astrData.Add(dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ID, 0))
            astrSql.Add("SP_00485_S_Sales")
            astrNme.Add("SelPI")


            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)


            dt = ds.Tables("SelPI1")

            Dim i As Integer

            For i = 0 To dt.Rows.Count - 1
                If dt.Rows(i)("AllowDeletion") = 1 Then
                    Dim amdvc As Object, btnDelete As HtmlInputButton
                    amdvc = ParentObj.Parent.FindControl("AMDVC")
                    btnDelete = CType(amdvc.findcontrol("btnDel"), HtmlInputButton)
                    btnDelete.Disabled = True
                    Exit For
                End If
            Next

            HttpContext.Current.Session("SessSI" + "_" + GID) = dt
            If dt.Rows.Count > 0 Then
                secondlevel.GridViewDataBind("SessSI" + "_" + GID)
            End If
        End If
        HideCol(GVIdeaGrid)
        Dim cboVoucherType As DropDownList = CType(ParentObj.Parent.FindControl("cboSaleType"), DropDownList)
        Dim btnGridAdd As Button = CType(secondlevel.FindControl("GridView_btnAdd"), Button)
        Dim btnGridClear As Button = CType(secondlevel.FindControl("btnClear"), Button)


        If cboVoucherType.SelectedValue = 2 Then
            btnGridAdd.Style.Add("display", "none")
            btnGridClear.Style.Add("display", "none")
        Else
            btnGridAdd.Style.Add("display", "table-cell")
            btnGridClear.Style.Add("display", "table-cell")
        End If
    End Sub
    Sub BeforeRowDelete(ByVal intRow As Int16, ByRef Cancel As Boolean)

        ''----FOR SESSION HANDLING- 'Sabari-5-july-24
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim dtDC As DataTable = CType(HttpContext.Current.Session("SessSI" + "_" + GID), DataTable)
        If dtDC.Rows(intRow)("AllowDeletion") = 0 Then
            Cancel = True
        Else
            Cancel = False
        End If
        LoadServiceTaxPercent()

    End Sub
    Sub BeforeRowAdd(ByVal intRow As Int16, ByRef Cancel As Boolean, ByVal Ideagrid As GridView, ByVal lbl As Label)
        Dim headerRow As GridViewRow = Ideagrid.HeaderRow
        Dim ddagainst As DropDownList = CType(ParentObj.Parent.FindControl("cboBillAgainst"), DropDownList)
        Dim ddItems As DropDownList = CType(headerRow.FindControl("dd_Item_DetailId"), DropDownList)
        If ddagainst.SelectedValue = "1" Then
            ddItems.Items.Add("Select")
            ddItems.SelectedValue = "Select"
        End If



        ''----FOR SESSION HANDLING- 'Sabari-5-july-24
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim txtitemid As HiddenField = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
        Dim txt_NO As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("DDL_NO"), Usr_Ctrl_SearchListVer2)
        Dim txtsearchtxt As TextBox = CType(txt_NO.FindControl("txtsearch"), TextBox)

        Dim dtPurBill As DataTable = CType(HttpContext.Current.Session("SessSI" + "_" + GID), DataTable)
        Dim dr() As DataRow
        dr = dtPurBill.Select("ItemId=" & txtitemid.Value & " AND NO=" & txtsearchtxt.Text)
        If (dr.Length >= 1) Then
            Cancel = False
            lbl.Text = "Item - Duplication"
        End If
    End Sub
    Sub HideCol(ByVal GVIdeaGrid As GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim cboagainst As DropDownList = CType(ParentObj.Parent.FindControl("cboBillAgainst"), DropDownList)
        Dim chkvat As CheckBox = CType(ParentObj.Parent.FindControl("chkIsVat"), CheckBox)
        Dim inti As Integer

        Dim txtPartnumber As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("DDL_PN"), Usr_Ctrl_SearchListVer2)


        If cboagainst.SelectedValue = 1 Then

            headerRow.Cells(1).Style.Add("display", "none")
            GVIdeaGrid.FooterRow.Cells(1).Style.Add("display", "none")
            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                GVIdeaGrid.Rows(inti).Cells(1).Style.Add("display", "none")
            Next

            'For inti = 0 To GVIdeaGrid.Rows.Count - 1
            '    If GVIdeaGrid.Rows(inti).Cells(22). = "1" Then
            '        GVIdeaGrid.Rows(inti).Cells(10).Style.Add("backgroundColor", "yellow")
            '    End If
            'Next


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

            headerRow.Cells(1).Style.Add("display", "table-cell")
            GVIdeaGrid.FooterRow.Cells(1).Style.Add("display", "table-cell")
            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                GVIdeaGrid.Rows(inti).Cells(1).Style.Add("display", "table-cell")
            Next
        End If

        If chkvat.Checked = False Then
            headerRow.Cells(headerRow.Cells.Count - 9).Style.Add("display", "none")
            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 9).Style.Add("display", "none")
            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 9).Style.Add("display", "none")
            Next
        Else
            headerRow.Cells(headerRow.Cells.Count - 9).Style.Add("display", "table-cell")
            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 9).Style.Add("display", "table-cell")
            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 9).Style.Add("display", "table-cell")
            Next
        End If
        LoadServiceTaxPercent()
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
    Public Sub FillLaborCharge()
        Try
            ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim GVLabor As GridView = CType(ParentObj.Parent.FindControl("gvLabour"), GridView)
            Dim pnlLabour As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlLabour"), UpdatePanel)
            Dim dtlcg As System.Data.DataTable
            dtlcg = CType(HttpContext.Current.Session("InvLabChg" + "_" + GID), System.Data.DataTable)
            Dim totalSeramt As Decimal, totalSerTaxAmt As Decimal, totalamt As Decimal, intj As Integer
            If (Not HttpContext.Current.Session("InvLabChg" + "_" + GID) Is Nothing) Then
                For intj = 0 To dtlcg.Rows.Count - 1
                    totalSeramt += CDec(dtlcg.Rows(intj)("Amount_Item"))
                    totalSerTaxAmt += CDec(dtlcg.Rows(intj)("Amount_Tax"))
                    totalamt += CDec(dtlcg.Rows(intj)("Amount"))
                Next
            End If
            Dim hidin As HiddenField = CType(ParentObj.Parent.FindControl("hidpb"), HiddenField)
            If hidin.Value <> "0" Then
                If (Not HttpContext.Current.Session("InvLabChg" + "_" + GID) Is Nothing) Then
                    For intj = 0 To dtlcg.Rows.Count - 1
                        dtlcg.Rows(intj)("SNO") = intj + 1
                    Next
                End If
                dtlcg.AcceptChanges()
                HttpContext.Current.Session("InvLabChg" + "_" + GID) = dtlcg
            End If
            GVLabor.Columns(2).FooterText = "Total"
            GVLabor.Columns(3).FooterText = Format(totalSeramt, "F")
            If GVLabor.Columns(4).Visible = True Then
                GVLabor.Columns(4).FooterText = Format(totalSerTaxAmt, "F")
            End If
            GVLabor.Columns(5).FooterText = Format(totalamt, "F")
            GVLabor.DataSource = CType(HttpContext.Current.Session("InvLabChg" + "_" + GID), DataTable)
            GVLabor.DataBind()
            pnlLabour.Update()
        Catch ex As Exception
        End Try
    End Sub
    Public Sub LoadServiceTaxPercent()

        Try

            Dim sp As HiddenField = CType(ParentObj.Parent.FindControl("hidservicetaxpercent"), HiddenField)
            Dim obj As Object, FLEVEL As Object
            FLEVEL = ParentObj.Parent.FindControl("FOURTHLEVEL")
            obj = FLEVEL.FindControl("SECONDLEVEL")
            Dim GVIdeaGrid2 As GridView
            GVIdeaGrid2 = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            If Not GVIdeaGrid2.HeaderRow Is Nothing Then
                Dim headerRow2 As GridViewRow = GVIdeaGrid2.HeaderRow
                'Dim lblsp As Label = headerRow2.Cells(4).Controls(0)
                'Nathan 3-Mar-2009
                'lblsp.Text = "Service Tax @ " & sp.Value & "%"
            End If

        Catch ex As Exception

        End Try


    End Sub
End Class
