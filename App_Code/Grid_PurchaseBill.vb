Imports Microsoft.VisualBasic
Imports System.Data
Public Class Grid_PurchaseBill
    Dim dbac As New DBAccess.DBAccess
    Dim ParentObj As Object
    Dim objSL As Object
    Dim lblerrmsg1 As Label
    Public Sub sb_LoadItems(ByVal GVIdeaGrid As GridView, ByRef lblerrmsg As Label, ByVal txtChangeIndex As TextBox)

        Try

            Dim txt_Itemid As HiddenField
            Dim txtItem As TextBox
            Dim txt_Rate As TextBox
            Dim txt_uom As TextBox
            Dim txt_uomid As HiddenField
            Dim txt_Amount As TextBox
            Dim txt_Qty As TextBox
            ' Dim txtPartnumber As TextBox
            Dim txtUOMScale As HiddenField
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            lblerrmsg1 = lblerrmsg

            txtItem = CType(headerRow.FindControl("txt_Item"), TextBox)
            txt_Itemid = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
            txt_Rate = CType(headerRow.FindControl("txt_Rate"), TextBox)
            txt_uom = CType(headerRow.FindControl("txt_uom"), TextBox)
            txt_uomid = CType(headerRow.FindControl("txt_uomid"), HiddenField)
            txt_Qty = CType(headerRow.FindControl("txt_Qty"), TextBox)
            txt_Amount = CType(headerRow.FindControl("txt_amount"), TextBox)
            'txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
            txtUOMScale = CType(headerRow.FindControl("txt_UOMScale"), HiddenField)

            Dim txtDCPurchaseID As TextBox
            Dim ddDCPurItems As DropDownList
            Dim strparam As String
            Dim txtDCNO As TextBox = CType(headerRow.FindControl("txt_DCNO"), TextBox)
            Dim hid_SupplierID As HiddenField = CType(Me.ParentObj.Parent.FindControl("hidsupplier"), HiddenField)
            Dim hidpb As HiddenField = CType(Me.ParentObj.Parent.FindControl("hidpb"), HiddenField)

            Dim hidreateoverride As HiddenField = CType(ParentObj.Parent.FindControl("hidreateoverride"), HiddenField)
            If hidreateoverride.Value = "0" Then txt_Rate.Attributes.Add("disabled", True)

            If Not txtDCNO.Text.IndexOf("/") = -1 Then
                Dim stryearpo() As String
                stryearpo = txtDCNO.Text.Split("/")

                strparam = dbac.fn_concat("NO", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, stryearpo(0), 1)
                strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, stryearpo(1), 1)
                strparam &= dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hid_SupplierID.Value, 1)
                strparam &= dbac.fn_concat("CurrentDCPurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidpb.Value, 0)
            Else
                strparam = dbac.fn_concat("NO", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, txtDCNO.Text, 1)
                strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                strparam &= dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hid_SupplierID.Value, 1)
                strparam &= dbac.fn_concat("CurrentDCPurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidpb.Value, 0)

            End If
            txtDCPurchaseID = CType(headerRow.FindControl("txt_DCPurchaseID"), TextBox)
            ddDCPurItems = CType(headerRow.FindControl("dd_DCPurItem_PurDetailId"), DropDownList)
            If (txtChangeIndex.Text = "1") Then
                Dim dt As New DataTable
                Dim ds As DataSet
                ds = dbac.fn_sp_DataSetTblNm("sp_00390_S_DCPurItems", strparam, "DCP")
                txtChangeIndex.Text = "-1"
                If Not ds Is Nothing Then
                    dt = ds.Tables("DCP")
                    If dt.Rows.Count > 0 Then
                        txtDCPurchaseID.Text = dt.Rows(0)("DCPurchaseID")
                        txtDCNO.Attributes.Add("disabled", True)
                    Else
                        lblerrmsg.Text = "Purchase bill for all items in this DC NO is received"
                    End If
                    If Not dt Is Nothing Then
                        dbac.sb_SelectInAssign(ddDCPurItems, "ItemCode", "DCPurchaseDetailIDWIT", dt)
                        ddDCPurItems.Attributes.Remove("disabled")
                        If dt.Rows.Count = 1 Then
                            dbac.sb_SelectInList(ddDCPurItems, dt.Rows(0)("DCPurchaseDetailIDWIT"))
                            txtChangeIndex.Text = "2"
                        End If
                    End If
                Else
                    lblerrmsg.Text = "This DC No does not belong to this supplier"
                End If
            End If
            If (txtChangeIndex.Text = "2") Then
                Dim ds As DataSet = New DataSet()
                Dim strpar As String
                Dim txtdate As TextBox = CType(ParentObj.Parent.FindControl("txtDate"), TextBox)
                Dim strit() As String = ddDCPurItems.SelectedItem.Value.ToString.Split(",")
                strpar = dbac.fn_concat("DCPurchaseDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strit(0), 1)
                strpar &= dbac.fn_concat("CurrentDCPurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidpb.Value, 1)
                strpar &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                strpar &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtdate.Text, 0)

                ds = dbac.fn_sp_DataSet("sp_00391_S_DCPurItemsDet", strpar)
                txtChangeIndex.Text = "-1"
                If Not ds Is Nothing Then
                    If (ds.Tables(0).Rows.Count > 0) Then
                        Dim txtDCPurItem_PurDetailId_id As HiddenField
                        txtDCPurItem_PurDetailId_id = CType(headerRow.FindControl("txt_DCPurItem_PurDetailId"), HiddenField)
                        txtDCPurItem_PurDetailId_id.Value = ddDCPurItems.SelectedItem.Value
                        'txtPartnumber.Text = ds.Tables(0).Rows(0)("partnumber")
                        txtItem.Text = ds.Tables(0).Rows(0)("ItemDesc")
                        txt_Itemid.Value = ds.Tables(0).Rows(0)("itemid")
                        txt_Rate.Text = ds.Tables(0).Rows(0)("rate")
                        txt_uom.Text = ds.Tables(0).Rows(0)("uomname")
                        txt_uomid.Value = ds.Tables(0).Rows(0)("uomid")
                        txt_Qty.Text = ds.Tables(0).Rows(0)("maxqty")
                        txt_Amount.Text = ds.Tables(0).Rows(0)("rate") * ds.Tables(0).Rows(0)("maxqty")
                        
                        Dim txt_taxpercent As HiddenField = CType(headerRow.FindControl("txt_TaxPercent"), HiddenField)
                        txt_taxpercent.Value = ds.Tables(0).Rows(0)("TaxPercent")
                        Dim txt_taxid As HiddenField = CType(headerRow.FindControl("txt_TaxID"), HiddenField)
                        txt_taxid.Value = ds.Tables(0).Rows(0)("TaxID")
                        Dim txt_Scale As HiddenField = CType(headerRow.FindControl("txt_Scale"), HiddenField)
                        txt_Scale.Value = ds.Tables(0).Rows(0)("Scale")
                        Dim txt_AllowDeletion As HiddenField = CType(headerRow.FindControl("txt_AllowDeletion"), HiddenField)
                        txt_AllowDeletion.Value = 0

                    End If

                End If

            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub sb_BeforeRowEdit(ByVal intRow As Int16, ByRef Cancel As Boolean, ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label)
        Try
            Cancel = True
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim ddDCPurItemPurDetailId As DropDownList
            Dim dtPurBill As DataTable = CType(HttpContext.Current.Session("SessPurBill"), DataTable)
            Dim dt As New DataTable
            ddDCPurItemPurDetailId = CType(headerRow.FindControl("dd_DCPurItem_PurDetailId"), DropDownList)

            
            If IsDBNull(dtPurBill.Rows(intRow)("TaxID")) Then
                lblerrmsg.Text = "Please assign branch details for this item in item master and try again"
                Cancel = False
            End If

            Dim ds As New DataSet
            Dim arsql, ardata As New ArrayList
            Dim strparam As String
            Dim hid_SupplierID As HiddenField = CType(ParentObj.Parent.FindControl("hidsupplier"), HiddenField)
            Dim hidpb As HiddenField = CType(Me.ParentObj.Parent.FindControl("hidpb"), HiddenField)
            If Not dtPurBill.Rows(intRow)("DCNO").ToString.IndexOf("/") = -1 Then
                Dim stryearpo() As String
                stryearpo = dtPurBill.Rows(intRow)("DCNO").ToString.Split("/")
                strparam = dbac.fn_concat("NO", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, stryearpo(0), 1)
                strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, stryearpo(1), 1)
                strparam &= dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hid_SupplierID.Value, 1)
                strparam &= dbac.fn_concat("CurrentDCPurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidpb.Value, 0)
            Else
                strparam = dbac.fn_concat("NO", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtPurBill.Rows(intRow)("DCNO"), 1)
                strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                strparam &= dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hid_SupplierID.Value, 1)
                strparam &= dbac.fn_concat("CurrentDCPurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidpb.Value, 0)

            End If


            ds = dbac.fn_sp_DataSetTblNm("sp_00390_S_DCPurItems", strparam, "DCP")


            If Not ds Is Nothing Then
                dt = ds.Tables("DCP")

                If dt.Rows.Count > 0 And dt.Rows.Count = dtPurBill.Rows.Count Then
                    dbac.sb_SelectInAssign(ddDCPurItemPurDetailId, "ItemCode", "DCPurchaseDetailIDWIT", dt)
                Else
                    ddDCPurItemPurDetailId.Items.Clear()
                    Dim lst As New ListItem(dtPurBill.Rows(intRow)("DCPurItem_PurDetailId"), dtPurBill.Rows(intRow)("DCPurItem_PurDetailId_id"))
                    ddDCPurItemPurDetailId.Items.Add(lst)
                End If
                ddDCPurItemPurDetailId.Attributes.Add("disabled", True)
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


            Dim chkvat As CheckBox = CType(ParentObj.Parent.FindControl("chkIsVat"), CheckBox)
            Dim cbovat As DropDownList = CType(ParentObj.Parent.FindControl("cboTax"), DropDownList)
            Dim dtPurBill As DataTable = CType(HttpContext.Current.Session("SessPurBill"), DataTable)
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
            dt.Columns.Add("DCPurchaseBillTaxID", GetType(Integer))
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

                    Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("PurBillTax"), DataTable)
                    Dim intj As Integer

                    For intj = 0 To dtPurBillTax.Rows.Count - 1
                        If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
                            dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                            dtPurBillTax.AcceptChanges()
                        Else
                            Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                            Dim strSplit As String() = strItem.Split("~")
                            dtPurBillTax.Rows(intj)("Ass.Value") = Format(CDec(strSplit(0).ToString), "F")
                            dtPurBillTax.Rows(intj)("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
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
                            dr("Ass.Value") = Format(CDec(strSplit(0).ToString), "F")
                            dr("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                            dr("TaxID") = CInt(strSplit(2).ToString)
                            dr("DCPurchaseBillTaxID") = 0
                            dr("ICURRENT_AMD") = "I"
                            dtPurBillTax.Rows.Add(dr)
                            dtPurBillTax.AcceptChanges()
                        End If

                    Next

                    dt = dtPurBillTax
                    HttpContext.Current.Session("PurBillTax") = dtPurBillTax


                Else

                    If cbovat.SelectedValue <> "-1" Then

                        Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("PurBillTax"), DataTable)
                        Dim intj As Integer

                        For intj = 0 To dtPurBillTax.Rows.Count - 1
                            dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                            dtPurBillTax.AcceptChanges()
                        Next

                        Dim Dv As New Data.DataView
                        Dv = dtPurBill.DefaultView

                        Dv.RowFilter = "ICURRENT_AMD<>'D'"

                        For intcnt = 0 To Dv.Count - 1
                            If Not IsDBNull(Dv(intcnt)("Amount")) Then
                                decAmt = decAmt + Dv(intcnt)("Amount")
                            End If
                        Next


                        dr = dtPurBillTax.NewRow
                        Dim ds As New DataSet
                        Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
                        ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

                        dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                        dr("Ass.Value") = Format(decAmt, "F")
                        dr("Amount") = Format(((decAmt / 100) * dr("%")), "F")
                        dr("TaxID") = cbovat.SelectedValue
                        dr("DCPurchaseBillTaxID") = 0
                        dr("ICURRENT_AMD") = "I"
                        dtPurBillTax.Rows.Add(dr)
                        dtPurBillTax.AcceptChanges()
                        HttpContext.Current.Session("PurBillTax") = dtPurBillTax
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
                        dr("Ass.Value") = Format(CDec(strSplit(0).ToString), "F")
                        dr("Amount") = Format(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), "F")
                        dr("TaxID") = CInt(strSplit(2).ToString)
                        dr("DCPurchaseBillTaxID") = 0
                        dr("ICURRENT_AMD") = "I"
                        dt.Rows.Add(dr)
                        dt.AcceptChanges()
                    Next

                    HttpContext.Current.Session("PurBillTax") = dt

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
                        dr("Ass.Value") = Format(decAmt, "F")
                        dr("Amount") = Format(((decAmt / 100) * dr("%")), "F")
                        dr("TaxID") = cbovat.SelectedValue
                        dr("DCPurchaseBillTaxID") = 0
                        dr("ICURRENT_AMD") = "I"
                        dt.Rows.Add(dr)
                        dt.AcceptChanges()
                        HttpContext.Current.Session("PurBillTax") = dt

                    End If
                End If
            End If

            Dim DVFin As New DataView
            DVFin = dt.DefaultView
            DVFin.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U'"
            gvtax.DataSource = DVFin
            gvtax.DataBind()
            pnltax.Update()
            CalculateTotals()
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try

    End Sub
    Public Sub CalculateTotals()

        Try

            Dim dbltotothamt As Double, totalamt As Double, totaltaxamt As Double, j As Integer
            Dim Dvaq() As DataRow


            If Not HttpContext.Current.Session("SessPurBill") Is Nothing Then
                Dim dt As New DataTable
                dt = CType(HttpContext.Current.Session("SessPurBill"), DataTable)
                If Not dt Is Nothing Then
                    If dt.Rows.Count > 0 Then

                        Dvaq = dt.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
                        For j = 0 To Dvaq.Length - 1
                            If Not IsDBNull(Dvaq(j)("Amount")) Then
                                totalamt += Dvaq(j)("Amount")
                            End If
                        Next
                    End If
                End If
            End If

            Dim dttax As DataTable = CType(HttpContext.Current.Session("PurBillTax"), System.Data.DataTable)

            If Not HttpContext.Current.Session("PurBillTax") Is Nothing Then

                Dvaq = dttax.Select("ICURRENT_AMD='I' OR ICURRENT_AMD='U' OR ICURRENT_AMD='N'")
                For j = 0 To Dvaq.Length - 1
                    totaltaxamt += (Dvaq(j)("Ass.Value") / 100) * Dvaq(j)("%")
                Next
            End If


            Dim dtother As System.Data.DataTable

            dtother = CType(HttpContext.Current.Session("DT_OthCharge"), System.Data.DataTable)

            Dim intj As Integer

            If (Not HttpContext.Current.Session("DT_OthCharge") Is Nothing) Then
                For intj = 0 To dtother.Rows.Count - 1
                    dbltotothamt += CDbl(dtother.Rows(intj)("OtherAmount"))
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
            drtot("Description") = "Total Tax Amount"
            drtot("Amount") = Format(totaltaxamt, "F")
            dttot.Rows.Add(drtot)
            drtot = dttot.NewRow
            drtot("Description") = "Total Other Amount"
            drtot("Amount") = Format(dbltotothamt, "F")
            dttot.Rows.Add(drtot)
            drtot = dttot.NewRow
            drtot("Description") = "Grand Total Amount"
            drtot("Amount") = Format(dbltotothamt + totaltaxamt + totalamt, "F")
            dttot.Rows.Add(drtot)
            dttot.AcceptChanges()

            gvtotal.DataSource = dttot
            gvtotal.DataBind()

            pnlGridTotal.Update()

        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub
    Sub sb_AferGridLoad(ByVal GVIdeaGrid As GridView, ByVal ID As String, ByVal lbl As Label, ByRef secondlevel As Object)

        Try

        
            Dim dt As DataTable
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
            txtqty.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
            txt_Rate.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            lblerrmsg1 = lbl

            If ID <> "0" Then
                Dim ds As DataSet
                ds = dbac.fn_sp_DataSet("SP_00389_S_DCPurchaseBills", dbac.fn_concat("DCPurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ID, 0))
                dt = ds.Tables(1)
                HttpContext.Current.Session("SessPurBill") = dt
                secondlevel.GridViewDataBind("SessPurBill")

                Dim i As Integer, bolAllowDelete As Boolean

                For i = 0 To dt.Rows.Count - 1
                    If dt.Rows(i)("AllowDeletion") = 1 Then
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
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub
    Sub BeforeRowDelete(ByVal intRow As Int16, ByRef Cancel As Boolean)
        Try
     
            Dim dtDC As DataTable = CType(HttpContext.Current.Session("SessPurBill"), DataTable)
            If dtDC.Rows(intRow)("AllowDeletion") = 0 Then
                Cancel = True
            Else
                Cancel = False
 
            End If
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub
    Sub BeforeRowAdd(ByVal intRow As Int16, ByRef Cancel As Boolean, ByVal Ideagrid As GridView, ByVal lbl As Label)
        Dim headerRow As GridViewRow = Ideagrid.HeaderRow
        Dim txtitemid As HiddenField = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
        Dim txt_DCNO As TextBox = CType(headerRow.FindControl("txt_DCNO"), TextBox)
        Dim dtPurBill As DataTable = CType(HttpContext.Current.Session("SessPurBill"), DataTable)
        Dim dr() As DataRow
        dr = dtPurBill.Select("ItemId=" & txtitemid.Value & " AND DCNO=" & txt_DCNO.Text)
        If (dr.Length >= 1) Then
            Cancel = False
            lbl.Text = "Item - Duplication"
        End If
    End Sub
End Class
