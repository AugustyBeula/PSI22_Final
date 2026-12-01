Imports Microsoft.VisualBasic
Imports System.Data
Public Class Grid_ItemPricing
    Dim ParentObj As System.Web.UI.Control

    Public Sub sb_LoadItems(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label, ByVal itemdate As String)

        Try

            Dim ds1 As DataSet = New DataSet()
            Dim strRet As String = ""
            Dim strparam As String = ""
            'If (Session("PhysicalIndexPopup") = True) Then
            '    Dim gv As GridView
            '    gv = CType(Me..FindControl("GV_IdeaGrid"), GridView)
            '    gv.DataSource = CType(Session("SessItem"), DataTable)
            '    gv.DataBind()
            '    UpdatePanel1.Update()
            '    Session("PhysicalIndexPopup") = False
            '    Exit Sub
            'End If
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim dbac As New DBAccess.DBAccess



            Dim PartNumber As TextBox = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
            Dim txtItemName As TextBox = CType(headerRow.FindControl("txt_ItemName"), TextBox)
            Dim txtItemID As HiddenField = CType(headerRow.FindControl("txt_ItemID"), HiddenField)
            Dim txtPurRate As TextBox = CType(headerRow.FindControl("txt_PurRate"), TextBox)
            Dim txtPurDate As TextBox = CType(headerRow.FindControl("txt_PurDate"), TextBox)
            Dim txtNewPurRate As TextBox = CType(headerRow.FindControl("txt_NewPurRate"), TextBox)
            Dim txtSalesRate As TextBox = CType(headerRow.FindControl("txt_SalesRate"), TextBox)
            Dim txtSalesDate As TextBox = CType(headerRow.FindControl("txt_SalesDate"), TextBox)
            Dim txtNewSalesRate As TextBox = CType(headerRow.FindControl("txt_NewSalesRate"), TextBox)
            Dim txtStockRate As TextBox = CType(headerRow.FindControl("txt_StockRate"), TextBox)
            Dim txt_StockDate As TextBox = CType(headerRow.FindControl("txt_StockDate"), TextBox)
            Dim txt_NewStockRate As TextBox = CType(headerRow.FindControl("txt_NewStockRate"), TextBox)
            Dim hidBranchID As HiddenField = CType(headerRow.FindControl("txt_BranchID"), HiddenField)
            Dim txtItemRateId As HiddenField = CType(headerRow.FindControl("txt_ItemRateId"), HiddenField)
            Dim txtdate As TextBox = CType(ParentObj.Parent.FindControl("txtreqdt"), TextBox)


            Dim strdate As DateTime
            strparam = dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, PartNumber.Text, 1)
            strparam &= dbac.fn_concat("CurrentDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtdate.Text, 1) ' HttpContext.Current.Session("offset"), 1)
            strparam &= dbac.fn_concat("branchid", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, HttpContext.Current.Session("branchid"), 0)


            ds1 = dbac.fn_sp_DataSet("SP_00153_s_tmItemRates", strparam)

            Dim strdt As String = dbac.fn_LocalDt(HttpContext.Current.Session("offset"))
            If Not ds1 Is Nothing Then

                If (ds1.Tables(0).Rows.Count > 0) Then
                    hidBranchID.Value = HttpContext.Current.Session("BranchID")

                    'If Not IsDBNull(ds1.Tables(0).Rows(0)("itemrateid")) Then
                    '    txtItemRateId.Value = ds1.Tables(0).Rows(0)("itemrateid")
                    'End If

                    If Not IsDBNull(ds1.Tables(0).Rows(0)("Name")) Then
                        txtItemName.Text = ds1.Tables(0).Rows(0)("Name")
                    End If
                    If Not IsDBNull(ds1.Tables(0).Rows(0)("ItemId")) Then
                        txtItemID.Value = ds1.Tables(0).Rows(0)("ItemId")
                    End If
                    If Not IsDBNull(ds1.Tables(0).Rows(0)("PurRate")) Then
                        Dim arpurrate() As String
                        If (ds1.Tables(0).Rows(0)("PurRate").ToString.IndexOf("$") > -1) Then
                            arpurrate = ds1.Tables(0).Rows(0)("PurRate").ToString.Split("$")
                            txtPurRate.Text = arpurrate(0)
                            txtPurDate.Text = arpurrate(1)
                            'If (txtPurDate.Text = txtreqdt.Text) Then
                            '    txtItemRateId.Value = ds1.Tables(0).Rows(0)("itemrateid")
                            'End If
                        Else
                            txtPurRate.Text = 0
                            txtPurDate.Text = strdt
                        End If
                    Else
                        txtPurRate.Text = 0
                        txtPurDate.Text = strdt
                    End If

                    If itemdate = txtPurDate.Text Then
                        txtItemRateId.Value = ds1.Tables(0).Rows(0)("itemrateid")
                    Else
                        txtItemRateId.Value = 0
                    End If

                    'If Not IsDBNull(ds.Tables(0).Rows(0)("Date")) Then
                    '    strdate = ds.Tables(0).Rows(0)("Date")
                    '    txtPurDate.Text = Format(strdate, "dd-MMM-yy")
                    'End If
                    If Not IsDBNull(ds1.Tables(0).Rows(0)("SaleRate")) Then
                        Dim arsalerate() As String
                        If (ds1.Tables(0).Rows(0)("SaleRate").ToString.IndexOf("$") > -1) Then
                            arsalerate = ds1.Tables(0).Rows(0)("SaleRate").ToString.Split("$")
                            txtSalesRate.Text = arsalerate(0)
                            txtSalesDate.Text = arsalerate(1)
                            'If (txtSalesDate.Text = txtreqdt.Text) Then
                            '    txtItemRateId.Value = ds1.Tables(0).Rows(0)("itemrateid")
                            'End If
                        Else
                            txtSalesRate.Text = 0
                            txtSalesDate.Text = strdt
                        End If
                    Else
                        txtSalesRate.Text = 0
                        txtSalesDate.Text = strdt
                    End If



                    'If Not IsDBNull(ds.Tables(0).Rows(0)("Date")) Then
                    '    txtSalesDate.Text = Format(strdate, "dd-MMM-yy")
                    'End If

                    If Not IsDBNull(ds1.Tables(0).Rows(0)("StockRate")) Then
                        '   txtStockRate.Text = ds.Tables(0).Rows(0)("StockRate")
                        Dim arstockrate() As String
                        If (ds1.Tables(0).Rows(0)("StockRate").ToString.IndexOf("$") > -1) Then
                            arstockrate = ds1.Tables(0).Rows(0)("StockRate").ToString.Split("$")
                            txtStockRate.Text = arstockrate(0)
                            txt_StockDate.Text = arstockrate(1)
                            'If (txt_StockDate.Text = txtreqdt.Text) Then
                            '    txtItemRateId.Value = ds1.Tables(0).Rows(0)("itemrateid")
                            'End If
                        Else
                            txtStockRate.Text = 0
                            txt_StockDate.Text = strdt
                        End If
                    Else
                        txtStockRate.Text = 0
                        txt_StockDate.Text = strdt
                    End If
                    'If Not IsDBNull(ds.Tables(0).Rows(0)("Date")) Then
                    '    txt_StockDate.Text = Format(strdate, "dd-MMM-yy")
                    'End If

                End If
            End If


        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub sb_AferGridLoad(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label)
        Try
            ', ByVal branchid As Integer
            Dim dbac As New DBAccess.DBAccess
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim btn_Item As Button = CType(headerRow.FindControl("btn_Item"), Button)
            Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
            Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
            Dim dt As New DataTable
            Dim strparam As String
            Dim ds As New DataSet
            ' If (Purchaseid <> "0" And Purchaseid <> Nothing) Then
            '  Dim ds As DataSet
            ' ds = dbac.fn_sp_DataSet("SP_00165_S_tmPurchaseOrder", dbac.fn_concat("PurchaseOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Purchaseid, 0))
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim hidBranchCommon As HiddenField = CType(ParentObj.Parent.FindControl("hidBranchCommon"), HiddenField)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            If HttpContext.Current.Session("ItemPricingflag") <> Nothing And HttpContext.Current.Request.QueryString("id") <> "" Then
                Dim strsplitDateSPB() As String = HttpContext.Current.Request.QueryString("id").ToString.Split("~")
                If hidBranchCommon.Value <> "1" Then
                    strparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplitDateSPB(0), 1) 'HttpContext.Current.Session("branchid"), 1)
                Else
                    strparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1) 'HttpContext.Current.Session("branchid"), 1)
                End If
                strparam &= dbac.fn_concat("date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strsplitDateSPB(1), 0) 'HttpContext.Current.Request.QueryString("id"), 0)
                ArSQL.Add("SP_00155_S_ItemPricing")
                ArParam.Add(strparam)
                ArTblNm.Add("ITP")
                ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
                dt = ds.Tables("ITP")
                HttpContext.Current.Session("SessItem" + "_" + GID) = dt
            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control)
        ParentObj = varParentObj
    End Sub

    Sub sb_beforerowadd(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label, ByRef Cancel As Boolean)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim txtitemid As HiddenField = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
        Dim dt As DataTable = CType(HttpContext.Current.Session("SessItem" + "_" + GID), DataTable)
        Dim dritem() As DataRow
        'Umai 31-oct-2014 Avoid duplication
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
    End Sub
    Sub sb_RateoverrideRights(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label)
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim hid_PurRight As HiddenField = CType(ParentObj.Parent.FindControl("hidPurRate"), HiddenField)
        Dim hid_SalRight As HiddenField = CType(ParentObj.Parent.FindControl("hidSaleRate"), HiddenField)
        Dim hid_StockRight As HiddenField = CType(ParentObj.Parent.FindControl("hidStockRate"), HiddenField)
        Dim strPurRight() As String = hid_PurRight.Value.ToString.Split("_")
        Dim strSaleRight() As String = hid_SalRight.Value.ToString.Split("_")
        Dim strStockRight() As String = hid_StockRight.Value.ToString.Split("_")

        Dim intIndex As Integer
        Dim intCount As Integer
        For intIndex = 0 To 2
            intCount = GVIdeaGrid.Columns.Count - (14 + intIndex)
            If strPurRight.Length > 1 Then
                If strPurRight(6).ToLower = "y" Then
                    GVIdeaGrid.Columns(intCount).HeaderStyle.CssClass = "viscol"
                    GVIdeaGrid.Columns(intCount).ItemStyle.CssClass = "viscol"
                    GVIdeaGrid.Columns(intCount).FooterStyle.CssClass = "viscol"
                End If

            Else
                GVIdeaGrid.Columns(intCount).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(intCount).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(intCount).FooterStyle.CssClass = "hiddencol"
            End If
        Next
        For intIndex = 0 To 2
            intCount = GVIdeaGrid.Columns.Count - (10 + intIndex)
            If strSaleRight.Length > 1 Then
                If strSaleRight(6).ToLower = "y" Then
                    GVIdeaGrid.Columns(intCount).HeaderStyle.CssClass = "viscol"
                    GVIdeaGrid.Columns(intCount).ItemStyle.CssClass = "viscol"
                    GVIdeaGrid.Columns(intCount).FooterStyle.CssClass = "viscol"
                End If
            Else
                GVIdeaGrid.Columns(intCount).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(intCount).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(intCount).FooterStyle.CssClass = "hiddencol"
            End If
        Next
        'For intIndex = 0 To 2
        '    intCount = GVIdeaGrid.Columns.Count - (6 + intIndex)
        '    If strStockRight.Length > 1 Then
        '        If strStockRight(6).ToLower = "y" Then
        '            GVIdeaGrid.Columns(intCount).HeaderStyle.CssClass = "viscol"
        '            GVIdeaGrid.Columns(intCount).ItemStyle.CssClass = "viscol"
        '            GVIdeaGrid.Columns(intCount).FooterStyle.CssClass = "viscol"
        '        End If
        '    Else
        '        GVIdeaGrid.Columns(intCount).HeaderStyle.CssClass = "hiddencol"
        '        GVIdeaGrid.Columns(intCount).ItemStyle.CssClass = "hiddencol"
        '        GVIdeaGrid.Columns(intCount).FooterStyle.CssClass = "hiddencol"
        '    End If
        'Next
    End Sub
End Class
