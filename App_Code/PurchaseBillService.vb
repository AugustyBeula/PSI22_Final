Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class PurchaseBillService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    'Dim dbac As New DBAccess.DBAccess()
    Dim dbac As New ClsDBAccess.ClsDBAccess
    Dim strResult As String
    Dim lngSearchList As New SearchList
    Dim Guidid As String = ""
    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Try
            Dim strretval As String = ""

            If strparam = "" Then
                Return ""
            End If
            Dim strUomCtrl As String
            Dim dt As System.Data.DataTable
            Dim dttax As System.Data.DataTable
            Dim STRDATA As String, ardata As New ArrayList
            Dim arsql As New ArrayList
            Dim qtysplit() As String = strparam.Split("^")
            strparam = qtysplit(0)
            strUomCtrl = qtysplit(2)
            Guidid = qtysplit(3)
            Dim j As Integer
            Dim totalqty As Double = 0
            Dim totalamt As Double = 0
            Dim totaltaxamt As Double = 0
            Dim intVat As Boolean
            Dim intGST As Boolean
            Dim dblNonTaxabletotothamt As Double
            Dim dblOtherTaxValue As Double
            '   Threading.Thread.Sleep(5000)
            Dim dbltotalamt As Double = 0
            Dim dbltotothamt As Double = 0
            Dim dbltotgrandamt As Double = 0
            Dim dblamtother As Double = 0
            Dim dblamtitem As Double = 0
            Dim dblamttax As Double = 0
            Dim dbltottaxamt As Double = 0
            Dim dblAmountItem As Double
            Dim dblWOTItemAmt As Double
            Dim dblItemtotalamt As Double
            Dim dblTaxAmt As Double
            Dim dbltotalItemAmount As Double
            Dim dblTaxabletotothamt As Double

            Dim dbltototexamt As Double = 0
            Dim amtExtot As Double = 0
            Dim amtCostPrice As Double = 0
            Dim TaxXtra As Boolean

            Dim strResPurUp As String

            Dim astrVat() As String = strparam.Split("~")
            Dim astrVat2() As String = astrVat(14).Split("$")
            intVat = CInt(astrVat2(2))
            intGST = dbac.fn_StrRetVal(strparam, "IsGst")
            'Get the status for the Field TaxXtra
            Dim astrXtra() As String = strparam.Split("~")
            Dim astrXtra2() As String = astrXtra(18).Split("$")
            TaxXtra = CInt(astrXtra2(2))

            dt = CType(HttpContext.Current.Session("SessPurBill" & "_" & Guidid), System.Data.DataTable)

            Dim arDr() As Data.DataRow
            arDr = dbac.fn_UpdateDetail_Dt_DX(dt)

            dttax = CType(HttpContext.Current.Session("PurBillTax" & "_" & Guidid), System.Data.DataTable)

            'For j = 0 To arDr.Length - 1
            '    totalqty += arDr(j)("Qty")
            '    totalamt += arDr(j)("Amount")
            'Next
            For j = 0 To dt.Rows.Count - 1
                totalqty += CDec(dt.Rows(j)("Qty"))
                dbltotalamt = CDec(dt.Rows(j)("Qty")) * CDbl(dt.Rows(j)("Rate"))
                'If intVat = True Then
                '    dblAmountItem = dbltotalamt / (1 + (CDbl(dt.Rows(j)("TaxPercent")) / 100))
                'Else
                '    dblAmountItem = dbltotalamt / (1 + (CDbl(dttax.Rows(0)("%")) / 100))
                'End If

                'Calcluate the amount based Taxtra 
                If TaxXtra = True Then
                    If intVat = True Or intGST = True Then
                        dblAmountItem = dbltotalamt
                    Else
                        dblAmountItem = dbltotalamt
                    End If
                Else

                    If intVat = True Or intGST = True Then
                        dblAmountItem = dbltotalamt / (1 + (CDbl(dt.Rows(j)("TaxPercent")) / 100))
                    Else
                        dblAmountItem = dbltotalamt / (1 + (CDbl(dttax.Rows(0)("%")) / 100))
                    End If
                End If

                dblWOTItemAmt += dblAmountItem
            Next



            For j = 0 To dttax.Rows.Count - 1
                'dbltottaxamt += (dttax.Rows(j)("Ass.Value") / 100) * dttax.Rows(j)("%")
                dbltottaxamt += dttax.Rows(j)("Amount")
                If dttax.Rows(j)("TaxTypeID") <> 3 Then
                    dbltotalItemAmount += dttax.Rows(j)("Ass.Value")
                End If
            Next


            '  Dim CurrentDate = Format(Now, "dd-MMM-yyyy")

            Dim dtother As System.Data.DataTable

            dtother = CType(HttpContext.Current.Session("PurBill_OthCharge" & "_" & Guidid), System.Data.DataTable)

            Dim intj As Integer


            Dim Dvother() As Data.DataRow
            Dvother = dtother.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
            If (Not HttpContext.Current.Session("PurBill_OthCharge" & "_" & Guidid) Is Nothing) Then
                For intj = 0 To Dvother.Length - 1
                    If Dvother(intj)("OtherAmount") <> 0 Then
                        dbltotothamt += CDbl(Dvother(intj)("OtherAmount"))
                    End If
                    If CDbl(Dvother(intj)("TaxPercent")) = "0" Or CDbl(Dvother(intj)("TaxPercent")) = "0.00" Then
                        dblNonTaxabletotothamt += CDbl(Dvother(intj)("OtherAmount"))
                    End If
                    If CDbl(Dvother(intj)("TaxPercent")) <> "0" Or CDbl(Dvother(intj)("TaxPercent")) <> "0.00" Then
                        dblTaxabletotothamt += CDbl(Dvother(intj)("OtherAmount"))
                    End If
                Next
            End If

            'Get the OtherExpenses table values and Calcluate the Total Expense
            Dim dtothrExpense As System.Data.DataTable
            dtothrExpense = CType(HttpContext.Current.Session("PurBill_OthExpenses" & "_" & Guidid), System.Data.DataTable)

            Dim inti As Integer

            Dim DvotherExp() As Data.DataRow
            DvotherExp = dtothrExpense.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
            If (Not HttpContext.Current.Session("PurBill_OthExpenses" & "_" & Guidid) Is Nothing) Then
                For inti = 0 To DvotherExp.Length - 1
                    If DvotherExp(inti)("OtherAmount") <> 0 Then
                        dbltototexamt += CDbl(DvotherExp(inti)("OtherAmount"))
                    End If
                Next
            End If


            'dbltotgrandamt = dblWOTItemAmt + dbltotothamt + dbltottaxamt
            dbltotgrandamt = dbltotalItemAmount + dblNonTaxabletotothamt + dbltottaxamt

            strparam = dbac.fn_StrReplace(strparam, "BranchID", HttpContext.Current.Session("BranchID"))
            strparam = dbac.fn_StrReplace(strparam, "TotalQuantity", totalqty)
            'strparam = dbac.fn_StrReplace(strparam, "TotalAmount", dblWOTItemAmt) @TotalExpensesAmount
            strparam = dbac.fn_StrReplace(strparam, "TotalAmount", (dbltotalItemAmount - dblTaxabletotothamt))
            strparam = dbac.fn_StrReplace(strparam, "TotalTaxAmount", dbltottaxamt)
            strparam = dbac.fn_StrReplace(strparam, "TotalOtherAmount", dbltotothamt)
            strparam = dbac.fn_StrReplace(strparam, "GrandTotalAmount", dbltotgrandamt) 'totalamt + totaltaxamt + dbltotothamt)
            strparam = dbac.fn_StrReplace(strparam, "CreatedOn", dbac.fn_LocalDtTime(HttpContext.Current.Session("offset")))
            strparam = dbac.fn_StrReplace(strparam, "Created_ExecutiveID", HttpContext.Current.Session("empid"))
            strparam = dbac.fn_StrReplace(strparam, "UpdatedOn", "")
            strparam = dbac.fn_StrReplace(strparam, "Updated_ExecutiveID", "")
            strparam &= dbac.fn_concat("TotalExpensesAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dbltototexamt, 0)
            If CDbl(Math.Round(dbltotgrandamt, 2)) <= 0 Then
                strretval = "Grand Total Amount should be greater than zero"
            End If

            If strretval <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASEBILL, "", "", 1, strretval)
                Return strretval
            End If


            ardata.Add(strparam)
            arsql.Add("SP_00381_IU_tmDCPurchaseBills")

            For intj = 0 To Dvother.Length - 1
                dblOtherTaxValue = 0
                STRDATA = dbac.fn_concat("DCPurchaseBillOtherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                STRDATA &= dbac.fn_concat("DCPurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                Dim strOtherID() As String = Dvother(intj)("OtherCharges_Id").ToString.Split("/")
                STRDATA &= dbac.fn_concat("OtherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strOtherID(0), 1)
                STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dvother(intj)("OtherAmount"), 1)
                Dim strOtherTaxID() As String = Dvother(intj)("Tax_Id").ToString.Split("/")

                If strOtherTaxID(0) <> "-1" Then
                    STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strOtherTaxID(0), 1)
                Else
                    STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                End If

                If strOtherTaxID(0) <> "-1" Then
                    dblOtherTaxValue = Format((Dvother(intj)("OtherAmount") / 100) * Dvother(intj)("TaxPercent"), "F")
                End If
                STRDATA &= dbac.fn_concat("TaxValue", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dblOtherTaxValue, 0)

                ardata.Add(STRDATA)
                arsql.Add("SP_00383_IU_txDCPurchaseBills_Other")
            Next

            For intj = 0 To DvotherExp.Length - 1
                STRDATA = dbac.fn_concat("DCPurchaseBillExpenseID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                STRDATA &= dbac.fn_concat("DCPurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                STRDATA &= dbac.fn_concat("OtherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, DvotherExp(intj)("OtherCharges_Id"), 1)
                STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DvotherExp(intj)("OtherAmount"), 0)
                ardata.Add(STRDATA)
                arsql.Add("USP_00383_IU_txDCPurchaseBills_Expenses")
            Next

            Dim i As Int16

            Dim amtitm As Decimal
            Dim amtoth As Decimal
            Dim amttaxtot As Decimal = 0
            Dim intIndex As Integer
            Dim strError As String = ""
            For intIndex = 0 To arDr.Length - 1
                If CDbl(arDr(intIndex)("Rate")) <= 0 Or CStr(arDr(intIndex)("Rate")) = "" Then
                    strError &= "DC : " & arDr(intIndex)("DCNo") & " - " & arDr(intIndex)("DCNoDCPurItem_PurDetailId") & " - Rate Should be > 0" & Chr(13)
                End If
                If strUomCtrl = "1" Then
                    If CDbl(arDr(intIndex)("BaseQty")) <= 0 Or CStr(arDr(intIndex)("BaseQty")) = "" Then
                        strError &= "DC : " & arDr(intIndex)("DCNo") & " - " & arDr(intIndex)("DCPurItem_PurDetailId") & " - BaseQty Should be > 0" & Chr(13)
                    End If
                    If CDbl(arDr(intIndex)("BaseRate")) <= 0 Or CStr(arDr(intIndex)("BaseRate")) = "" Then
                        strError &= "DC : " & arDr(intIndex)("DCNo") & " - " & arDr(intIndex)("DCPurItem_PurDetailId") & " - BaseRate Should be > 0" & Chr(13)
                    End If
                End If
            Next
            If strError <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASEBILL, "", "", 1, strError)
                Return strError
            End If

            If totalqty <= 0 Then
                strretval = "Caution: It seems you have double clicked, here after kindly click once."
            End If
            If strretval <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASEBILL, "", "", 1, strretval)
                Return strretval
            End If

            For i = 0 To arDr.Length - 1

                'If intVat = True Then
                '    dblItemtotalamt = CDbl(dt.Rows(i)("Amount")) / (1 + (CDbl(dt.Rows(i)("TaxPercent")) / 100))
                '    amttaxtot = (dblItemtotalamt / 100) * dt.Rows(i)("TaxPercent")
                'Else
                '    dblItemtotalamt = CDbl(dt.Rows(i)("Amount")) / (1 + (CDbl(dttax.Rows(0)("%")) / 100))
                '    amttaxtot = (dblItemtotalamt / 100) * dttax.Rows(0)("%")
                'End If
                'Calcluate TaxAmt, AMount based TaxXtra field
                If TaxXtra = True Then
                    If intVat = True Or intGST = True Then
                        dblItemtotalamt = CDbl(dt.Rows(i)("Amount"))
                        amttaxtot = (dblItemtotalamt / 100) * dt.Rows(i)("TaxPercent")
                    Else
                        dblItemtotalamt = CDbl(dt.Rows(i)("Amount"))
                        amttaxtot = (dblItemtotalamt / 100) * dttax.Rows(0)("%")
                    End If
                Else
                    If intVat = True Or intGST = True Then
                        dblItemtotalamt = CDbl(dt.Rows(i)("Amount")) / (1 + (CDbl(dt.Rows(i)("TaxPercent")) / 100))
                        amttaxtot = (dblItemtotalamt / 100) * dt.Rows(i)("TaxPercent")
                    Else
                        dblItemtotalamt = CDbl(dt.Rows(i)("Amount")) / (1 + (CDbl(dttax.Rows(0)("%")) / 100))
                        amttaxtot = (dblItemtotalamt / 100) * dttax.Rows(0)("%")
                    End If
                End If


                Dim StrDiscountpercent As Double
                Dim StrDiscountAmount As Double
                Dim StrItemRate As Double
                If IsDBNull(arDr(i)("DiscountPercent")) Then
                    StrDiscountpercent = 0
                Else
                    StrDiscountpercent = arDr(i)("DiscountPercent")
                End If
                If IsDBNull(arDr(i)("DiscountAmount")) Then
                    StrDiscountAmount = 0
                Else
                    StrDiscountAmount = arDr(i)("DiscountAmount")
                End If


                If IsDBNull(arDr(i)("ItemRate")) Then
                    StrItemRate = 0
                Else
                    StrItemRate = arDr(i)("ItemRate")
                End If

                    'dblamtother = ((dblItemtotalamt * dbltotothamt) / dblWOTItemAmt)
                    'dblamtitem = dblItemtotalamt + dblamtother + dblTaxAmt

                    ' If totalamt <> 0 Then


                    amtoth = ((dblItemtotalamt * dbltotothamt) / dblWOTItemAmt)
                'amtitm = dblItemtotalamt + dblamtother + dblTaxAmt 
                    amtitm = dblItemtotalamt + amttaxtot + amtoth
                    amtExtot = ((dblItemtotalamt * dbltototexamt) / dblWOTItemAmt)
                amtCostPrice = ((dblItemtotalamt + amttaxtot + amtExtot + amtoth) / CDbl(arDr(i)("BaseQty")))

                    'amtitm = (arDr(i)("Amount") + (arDr(i)("Amount") * dbltotothamt) / totalamt) + amttaxtot
                    'amtoth = ((arDr(i)("Amount") * dbltotothamt) / totalamt)
                    'End If
                    Dim strit() As String = arDr(i)("DCPurItem_PurDetailId_Id").ToString.Split(",")

                    STRDATA = dbac.fn_concat("DCPurchaseBillDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                    STRDATA &= dbac.fn_concat("DCPurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                    STRDATA &= dbac.fn_concat("DCPurchaseID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, arDr(i)("DCPurchaseID"), 1)
                    STRDATA &= dbac.fn_concat("DCPurchaseDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strit(0), 1)
                    STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, arDr(i)("ItemId"), 1)
                    STRDATA &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, arDr(i)("BaseRate"), 1)
                    STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, arDr(i)("BaseQty"), 1)
                    STRDATA &= dbac.fn_concat("Amount_Item", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dblItemtotalamt, 1) 'dt.Rows(i)("Amount"), 1)

                If intVat = 1 Or intGST = True Then
                    STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amttaxtot, 1) '((arDr(i)("Rate") * arDr(i)("Qty")) / 100) * arDr(i)("TaxPercent"), 1)
                Else
                    STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amttaxtot, 1) ' ((arDr(i)("Rate") * arDr(i)("Qty")) / 100) * dttax.Rows(0)("%"), 1)
                End If

                    STRDATA &= dbac.fn_concat("Amount_Other", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amtoth, 1)
                    STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amtitm, 1)
                    STRDATA &= dbac.fn_concat("Quantity_Returned", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 1)
                    STRDATA &= dbac.fn_concat("RateType", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, arDr(i)("RateType"), 1)
                    STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, arDr(i)("TaxID"), 1)

                    STRDATA &= dbac.fn_concat("Trans_Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, arDr(i)("Qty"), 1)
                    STRDATA &= dbac.fn_concat("Trans_Rate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, arDr(i)("Rate"), 1)
                    STRDATA &= dbac.fn_concat("Trans_UOMID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, arDr(i)("UOMID"), 1)
                STRDATA &= dbac.fn_concat("Trans_Scale", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, arDr(i)("Uomscale"), 1)
                    STRDATA &= dbac.fn_concat("CostPrice", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amtCostPrice, 1)
                STRDATA &= dbac.fn_concat("Amount_Expenses", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amtExtot, 1)
                STRDATA &= dbac.fn_concat("CommdityID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, arDr(i)("CommodityID"), 1)
                STRDATA &= dbac.fn_concat("DiscountPercentage", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, StrDiscountpercent, 1)
                STRDATA &= dbac.fn_concat("DiscountAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, StrDiscountAmount, 1)
                STRDATA &= dbac.fn_concat("itemRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, StrItemRate, 0)
                    ardata.Add(STRDATA)
                    arsql.Add("SP_00382_IU_txDCPurchaseBills")
            Next

            For i = 0 To dttax.Rows.Count - 1
                STRDATA = dbac.fn_concat("DCPurchaseBillTaxID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                STRDATA &= dbac.fn_concat("DCPurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dttax.Rows(i)("TaxID"), 1)
                STRDATA &= dbac.fn_concat("Percent", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dttax.Rows(i)("%"), 1)
                STRDATA &= dbac.fn_concat("Value", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dttax.Rows(i)("Ass.Value"), 1)
                STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, (dttax.Rows(i)("Ass.Value") / 100) * dttax.Rows(i)("%"), 1) 'dttax.Rows(i)("Amount"), 0)
                STRDATA &= dbac.fn_concat("TaxTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dttax.Rows(i)("TaxTypeID"), 0)
                ardata.Add(STRDATA)
                arsql.Add("SP_00384_IU_txDCPurchaseBills_Tax")

            Next
            ' If qtysplit(1) = "0" Then

            Dim hiddcdate As Date
            Dim astrpodate() As String = astrVat(4).Split("$")
            hiddcdate = CDate(astrpodate(2))

            Dim ChkResult As String = CheckQtyBeforeInsertUpdate(0, qtysplit(1), hiddcdate, strUomCtrl)
            If ChkResult <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASEBILL, "", "", 1, ChkResult)
                Return ChkResult
            End If
            '    End If


            'FA_Voucher
            STRDATA = dbac.fn_concat("DCPurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 0)
            ardata.Add(STRDATA)
            arsql.Add("SP_01403_RaiseFA_DCPurchaseBill")

            'umai Updating Category id
            strResPurUp = dbac.fn_concat("PurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "autonumid", 0)
            ardata.Add(strResPurUp)
            arsql.Add("SP_U_tmPurchaseBill")


            strResult = dbac.fn_InsMasDet_RetAutos(arsql, ardata)
            ' If strResult <> "-1" Then sb_SessClear()
            If strResult.IndexOf(":") >= 1 Then
                Dim strTraIDNOSplit() As String = strResult.Split(":")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.PURCHASEBILL, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
                sb_SessClear()
            Else
                Return strResult
            End If

            If strResult = "-1" Then
                Return strResult
            Else
                Return strResult
            End If

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Guidid = strparam
        sb_SessClear()
        HttpContext.Current.Session("PurchaseBillflag") = Nothing
        Return ""
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Dim strReturn As String
        Dim strTraNo() As String = strparam.Split("^")
        strparam = strTraNo(0)
        Guidid = strTraNo(1)
        Dim ardata As New ArrayList
        Dim arsql As New ArrayList
        Try
            HttpContext.Current.Session("PurchaseBillflag") = Nothing
            ardata.Add(strparam)
            arsql.Add("SP_00385_D_tmDCPurchaseBills")

            strReturn = dbac.fn_sp_Execute_Del(arsql, ardata)
            If strReturn = "1" And strReturn <> "-1" Then
                Dim strTraID As String = dbac.fn_StrRetVal(strparam, "DCPurchaseBillID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.PURCHASEBILL, strTraID, strTraNo(1), 3)
                Return strReturn
            End If
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Try
            If strparam = "" Then
                Return ""
            End If

            Dim dt As System.Data.DataTable
            Dim STRDATA As String, ardata As New ArrayList
            Dim arsql As New ArrayList

            Dim strretval As String = ""

            Dim intVat As Boolean
            Dim intGST As Boolean
            Dim dblNonTaxabletotothamt As Double
            Dim dblTaxabletotothamt As Double
            Dim dblOtherTaxValue As Double

            Dim totalqty As Decimal = 0
            Dim dbltotalamt As Double = 0
            Dim dbltotothamt As Double = 0
            Dim dbltotgrandamt As Double = 0
            Dim dblamtother As Double = 0
            Dim dblamtitem As Double = 0
            Dim dblamttax As Double = 0
            Dim dbltottaxamt As Double = 0

            Dim dbltotExamt As Double = 0
            Dim amtExtot As Double = 0
            Dim amtCostPrice As Double = 0
            Dim TaxXtra As Boolean

            Dim dblAmountItem As Double
            Dim dblWOTItemAmt As Double
            Dim dblItemtotalamt As Double
            Dim dblTaxAmt As Double
            Dim dbltotalItemAmount As Double
            Dim strUomCtrl As String
            '     Threading.Thread.Sleep(5000)
            Dim strResPurUp As String

            Dim strTraID As String = dbac.fn_StrRetVal(strparam, "DCPurchaseBillID")
            Dim DvTax() As Data.DataRow, totaltaxamt As Decimal

            Dim qtysplit() As String = strparam.Split("^")
            strparam = qtysplit(0)
            strUomCtrl = qtysplit(3)
            Guidid = qtysplit(4)

            Dim strparamdel As String
            Dim inti As Int16
            Dim strsplit As String()

            If (Not HttpContext.Current.Session("SessPurBillID" & "_" & Guidid) Is Nothing) Then
                strparamdel = CType(HttpContext.Current.Session("SessPurBillID" & "_" & Guidid), String)
                If strparamdel.Trim <> "" Then
                    strsplit = strparamdel.Split(",")
                    For inti = 0 To UBound(strsplit)
                        strparamdel = dbac.fn_concat("DCPurchaseBillDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplit(inti), 0)
                        ardata.Add(strparamdel)
                        arsql.Add("SP_00386_D_txDCPurchaseBills")
                    Next
                End If
            End If

            If (Not HttpContext.Current.Session("PurBill_OthCharge" & "_" & Guidid) Is Nothing) Then
                strparamdel = CType(HttpContext.Current.Session("PurBill_OthChargeID" & "_" & Guidid), String)
                If Not strparamdel Is Nothing Then
                    If strparamdel.Trim <> "" Then
                        strsplit = strparamdel.Split(",")
                        For inti = 0 To UBound(strsplit)
                            strparamdel = dbac.fn_concat("DCPurchaseBillOtherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplit(inti), 0)
                            ardata.Add(strparamdel)
                            arsql.Add("SP_00387_D_txDCPurchaseBills_Other")
                        Next
                    End If
                End If
            End If

            If (Not HttpContext.Current.Session("PurBill_OthExpensesID" & "_" & Guidid) Is Nothing) Then
                strparamdel = CType(HttpContext.Current.Session("PurBill_OthExpensesID" & "_" & Guidid), String)
                If Not strparamdel Is Nothing Then
                    If strparamdel.Trim <> "" Then
                        strsplit = strparamdel.Split(",")
                        For inti = 0 To UBound(strsplit)
                            strparamdel = dbac.fn_concat("DCPurchaseBillExpenseID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplit(inti), 0)
                            ardata.Add(strparamdel)
                            arsql.Add("USP_10440_D_DCPurBillOtherExpenses")
                        Next
                    End If
                End If
            End If

            strsplit = strparam.Split("~")

            Dim astrVat() As String = strparam.Split("~")
            Dim astrVat2() As String = astrVat(14).Split("$")
            intVat = CInt(astrVat2(2))
            intGST = dbac.fn_StrRetVal(strparam, "IsGST")
            'Get TaxXtra field
            Dim astrXtra() As String = strparam.Split("~")
            Dim astrXtra2() As String = astrXtra(18).Split("$")
            TaxXtra = CInt(astrXtra2(2))

            Dim j As Integer
            Dim totalamt As Double = 0


            dt = CType(HttpContext.Current.Session("SessPurBill" & "_" & Guidid), System.Data.DataTable)

            Dim arDr() As Data.DataRow
            arDr = dbac.fn_UpdateDetail_Dt_DX(dt)


            Dim dttax As Data.DataTable = CType(HttpContext.Current.Session("PurBillTax" & "_" & Guidid), System.Data.DataTable)

            DvTax = dttax.Select("ICURRENT_AMD='I' OR ICURRENT_AMD='U' OR ICURRENT_AMD='N'")

            'For j = 0 To arDr.Length - 1
            '    totalqty += arDr(j)("Qty")
            '    totalamt += arDr(j)("Amount")
            'Next

            For j = 0 To arDr.Length - 1
                'totalqty += CDec(dt.Rows(intj)("Qty"))
                'dbltotalamt += CDec(dt.Rows(intj)("Qty")) * CDbl(dt.Rows(intj)("Rate"))
                totalqty += CDec(arDr(j)("Qty"))
                dbltotalamt = CDec(arDr(j)("Qty")) * CDbl(arDr(j)("Rate"))
                'If intVat = True Then
                '    dblAmountItem = dbltotalamt / (1 + (CDbl(arDr(j)("TaxPercent")) / 100))
                'Else
                '    dblAmountItem = dbltotalamt / (1 + (CDbl(DvTax(0)("%")) / 100))
                'End If
                'Calcluate Amt based TaxXtra
                If TaxXtra = True Then
                    If intVat = True Or intGST = True Then
                        dblAmountItem = dbltotalamt
                    Else
                        dblAmountItem = dbltotalamt
                    End If
                Else
                    If intVat = True Or intGST = True Then
                        dblAmountItem = dbltotalamt / (1 + (CDbl(arDr(j)("TaxPercent")) / 100))
                    Else
                        dblAmountItem = dbltotalamt / (1 + (CDbl(DvTax(0)("%")) / 100))
                    End If
                End If

                    dblWOTItemAmt += dblAmountItem
            Next

            'For j = 0 To dt.Rows.Count - 1
            '    totalqty += dt.Rows(j)("Qty")
            '    totalamt += dt.Rows(j)("Amount")
            'Next
            '   Dim CurrentDate = Format(Now, "dd-MMM-yyyy")

            Dim i As Int16

            'DvTax = dttax.Select("ICURRENT_AMD='D' AND DCPurchaseBillTaxID<>0")

            'For i = 0 To DvTax.Length - 1
            '    STRDATA = dbac.fn_concat("DCPurchaseBillTaxID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, DvTax(i)("DCPurchaseBillTaxID"), 0)
            '    ardata.Add(STRDATA)
            '    arsql.Add("SP_00388_D_txDCPurchaseBills_Tax")
            'Next

            'DvTax = dttax.Select("ICURRENT_AMD='I' OR ICURRENT_AMD='U' OR ICURRENT_AMD='N'")

            'For j = 0 To DvTax.Length - 1
            '    dbltottaxamt += (DvTax(j)("Ass.Value") / 100) * DvTax(j)("%")
            'Next


            If (Not HttpContext.Current.Session("PurBillTax" & "_" & Guidid) Is Nothing) Then
                DvTax = dttax.Select("ICURRENT_AMD='D'")

                If DvTax.Length > 0 Then
                    For inti = 0 To DvTax.Length - 1
                        STRDATA = dbac.fn_concat("DCPurchaseBillTaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, DvTax(inti)("DCPurchaseBillTaxID"), 0)
                        ardata.Add(STRDATA)
                        arsql.Add("SP_00388_D_txDCPurchaseBills_Tax")
                    Next
                End If
            End If

            'If (Not HttpContext.Current.Session("PurBillTax") Is Nothing) Then
            DvTax = dbac.fn_UpdateDetail_Dt_DX(dttax)
            For j = 0 To DvTax.Length - 1
                'dbltottaxamt += (DvTax(j)("Ass.Value") / 100) * DvTax(j)("%")
                dbltottaxamt += DvTax(j)("Amount")
                If DvTax(j)("TaxTypeID") <> 3 Then
                    dbltotalItemAmount += DvTax(j)("Ass.Value")
                End If
            Next
            'End If


            For i = 0 To DvTax.Length - 1
                STRDATA = dbac.fn_concat("DCPurchaseBillTaxID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, DvTax(i)("DCPurchaseBillTaxID"), 1)
                STRDATA &= strsplit(0) & "~"
                STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, DvTax(i)("TaxID"), 1)
                STRDATA &= dbac.fn_concat("Percent", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, DvTax(i)("%"), 1)
                STRDATA &= dbac.fn_concat("Value", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, DvTax(i)("Ass.Value"), 1)
                STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DvTax(i)("Amount"), 1)
                STRDATA &= dbac.fn_concat("TaxTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, DvTax(i)("TaxTypeID"), 0)

                ardata.Add(STRDATA)
                arsql.Add("SP_00384_IU_txDCPurchaseBills_Tax")
            Next

            Dim dtother As New Data.DataTable, intj As Integer

            dtother = CType(HttpContext.Current.Session("PurBill_OthCharge" & "_" & Guidid), System.Data.DataTable)
            Dim Dvother1() As Data.DataRow

            Dvother1 = dbac.fn_UpdateDetail_Dt_DX(dtother)
            If (Not HttpContext.Current.Session("PurBill_OthCharge" & "_" & Guidid) Is Nothing) Then
                For intj = 0 To Dvother1.Length - 1
                    If Dvother1(intj)("OtherAmount") <> 0 Then
                        dbltotothamt += CDbl(Dvother1(intj)("OtherAmount"))
                    End If
                    If CDbl(Dvother1(intj)("TaxPercent")) = "0" Or CDbl(Dvother1(intj)("TaxPercent")) = "0.00" Then
                        dblNonTaxabletotothamt += CDbl(Dvother1(intj)("OtherAmount"))
                    End If
                    If CDbl(Dvother1(intj)("TaxPercent")) <> "0" Or CDbl(Dvother1(intj)("TaxPercent")) <> "0.00" Then
                        dblTaxabletotothamt += CDbl(Dvother1(intj)("OtherAmount"))
                    End If
                Next
            End If

            Dim Dvother() As Data.DataRow

            Dvother = dbac.fn_UpdateDetail_Dt_DX(dtother)

            For inti = 0 To Dvother.Length - 1
                dblOtherTaxValue = 0
                STRDATA = dbac.fn_concat("DCPurchaseBillOtherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dvother(inti)("DCPurchaseBillOtherID"), 1)
                STRDATA &= strsplit(0) & "~"
                Dim strOtherID() As String = Dvother(inti)("OtherCharges_Id").ToString.Split("/")
                STRDATA &= dbac.fn_concat("OtherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strOtherID(0), 1)
                STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dvother(inti)("OtherAmount"), 1)
                Dim strOtherTaxID() As String = Dvother(inti)("Tax_Id").ToString.Split("/")

                If strOtherTaxID(0) <> "-1" Then
                    STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strOtherTaxID(0), 1)
                Else
                    STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                End If

                If strOtherTaxID(0) <> "-1" Then
                    dblOtherTaxValue = Format((Dvother(inti)("OtherAmount") / 100) * Dvother(inti)("TaxPercent"), "F")
                End If
                STRDATA &= dbac.fn_concat("TaxValue", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dblOtherTaxValue, 0)
                ardata.Add(STRDATA)
                arsql.Add("SP_00383_IU_txDCPurchaseBills_Other")
            Next

            'Update Purchasebill Other Expenses
            Dim dtotherex As New Data.DataTable

            dtotherex = CType(HttpContext.Current.Session("PurBill_OthExpenses" & "_" & Guidid), System.Data.DataTable)
            Dim DvotherEx1() As Data.DataRow

            DvotherEx1 = dbac.fn_UpdateDetail_Dt_DX(dtotherex)
            If (Not HttpContext.Current.Session("PurBill_OthExpenses" & "_" & Guidid) Is Nothing) Then
                For intj = 0 To DvotherEx1.Length - 1
                    If DvotherEx1(intj)("OtherAmount") <> 0 Then
                        dbltotExamt += CDbl(DvotherEx1(intj)("OtherAmount"))
                    End If
                Next
            End If

            'Get the Expenses Amoubt  and Calcluate Total
            Dim DvotherEx() As Data.DataRow
            DvotherEx = dbac.fn_UpdateDetail_Dt_DX(dtotherex)

            For inti = 0 To DvotherEx.Length - 1
                STRDATA = dbac.fn_concat("DCPurchaseBillExpenseID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, DvotherEx(inti)("DCPurchaseBillExpenseID"), 1)
                STRDATA &= strsplit(0) & "~"
                STRDATA &= dbac.fn_concat("OtherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, DvotherEx(inti)("OtherCharges_Id"), 1)
                STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DvotherEx(inti)("OtherAmount"), 0)
                ardata.Add(STRDATA)
                arsql.Add("USP_00383_IU_txDCPurchaseBills_Expenses")
            Next

            'dbltotgrandamt = dblWOTItemAmt + dbltotothamt + dbltottaxamt
            dbltotgrandamt = dbltotalItemAmount + dblNonTaxabletotothamt + dbltottaxamt
            strparam = dbac.fn_StrReplace(strparam, "BranchID", HttpContext.Current.Session("BranchID"))
            strparam = dbac.fn_StrReplace(strparam, "TotalQuantity", totalqty)
            'strparam = dbac.fn_StrReplace(strparam, "TotalAmount", dblWOTItemAmt) 'totalamt)
            strparam = dbac.fn_StrReplace(strparam, "TotalAmount", (dbltotalItemAmount - dblTaxabletotothamt)) 'totalamt)
            strparam = dbac.fn_StrReplace(strparam, "TotalTaxAmount", dbltottaxamt) 'totaltaxamt)
            strparam = dbac.fn_StrReplace(strparam, "TotalOtherAmount", dbltotothamt)
            strparam = dbac.fn_StrReplace(strparam, "GrandTotalAmount", dbltotgrandamt) 'totalamt + totaltaxamt + dbltotothamt)
            strparam = dbac.fn_StrReplace(strparam, "CreatedOn", "")
            strparam = dbac.fn_StrReplace(strparam, "Created_ExecutiveID", "")
            strparam = dbac.fn_StrReplace(strparam, "UpdatedOn", dbac.fn_LocalDtTime(HttpContext.Current.Session("offset")))
            strparam = dbac.fn_StrReplace(strparam, "Updated_ExecutiveID", HttpContext.Current.Session("empid"))
            strparam &= dbac.fn_concat("TotalExpensesAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dbltotExamt, 0)


            If CDbl(Math.Round(dbltotgrandamt, 2)) <= 0 Then
                strretval = "Grand Total Amount should be greater than zero"
            End If

            If strretval <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASEBILL, strTraID, qtysplit(2), 2, strretval)
                Return strretval
            End If

            Dim Dv() As Data.DataRow

            Dv = dbac.fn_UpdateDetail_Dt_DX(dt)

            Dim amtitm As Decimal
            Dim amtoth As Decimal
            Dim amttaxtot As Decimal
            Dim intIndex As Integer
            Dim strError As String = ""
            For intIndex = 0 To arDr.Length - 1
                If CDbl(arDr(intIndex)("Rate")) <= 0 Or CStr(arDr(intIndex)("Rate")) = "" Then
                    strError &= "DC : " & arDr(intIndex)("DCNo") & " - " & arDr(intIndex)("DCPurItem_PurDetailId") & " - Rate Should be >0" & Chr(13)
                End If
                If strUomCtrl = "1" Then
                    If CDbl(arDr(intIndex)("BaseQty")) <= 0 Or CStr(arDr(intIndex)("BaseQty")) = "" Then
                        strError &= "DC : " & arDr(intIndex)("DCNo") & " - " & arDr(intIndex)("DCPurItem_PurDetailId") & " - BaseQty Should be > 0" & Chr(13)
                    End If
                    If CDbl(arDr(intIndex)("BaseRate")) <= 0 Or CStr(arDr(intIndex)("BaseRate")) = "" Then
                        strError &= "DC : " & arDr(intIndex)("DCNo") & " - " & arDr(intIndex)("DCPurItem_PurDetailId") & " - BaseRate Should be > 0" & Chr(13)
                    End If
                End If
            Next
            If strError <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASEBILL, strTraID, qtysplit(2), 2, strError)
                Return strError
            End If

            If totalqty <= 0 Then
                strretval = "Caution: It seems you have double clicked, here after kindly click once."
            End If
            If strretval <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASEBILL, strTraID, qtysplit(2), 2, strretval)
                Return strretval
            End If


            For i = 0 To Dv.Length - 1

                'If intVat = True Then
                '    dblItemtotalamt = CDbl(Dv(i)("Amount")) / (1 + (CDbl(Dv(i)("TaxPercent")) / 100))
                '    amttaxtot = (dblItemtotalamt / 100) * Dv(i)("TaxPercent")
                'Else
                '    dblItemtotalamt = CDbl(Dv(i)("Amount")) / (1 + (CDbl(dttax.Rows(0)("%")) / 100))
                '    amttaxtot = (dblItemtotalamt / 100) * dttax.Rows(0)("%")
                'End If

                ' Calcluate the TotTax and Amt base on TaxXtra
                If TaxXtra = True Then
                    If intVat = True Or intGST = True Then
                        dblItemtotalamt = CDbl(Dv(i)("Amount"))
                        amttaxtot = (dblItemtotalamt / 100) * Dv(i)("TaxPercent")
                    Else
                        dblItemtotalamt = CDbl(Dv(i)("Amount"))
                        amttaxtot = (dblItemtotalamt / 100) * dttax.Rows(0)("%")
                    End If
                Else
                    If intVat = True Or intGST = True Then
                        dblItemtotalamt = CDbl(Dv(i)("Amount")) / (1 + (CDbl(Dv(i)("TaxPercent")) / 100))
                        amttaxtot = (dblItemtotalamt / 100) * Dv(i)("TaxPercent")
                    Else
                        dblItemtotalamt = CDbl(Dv(i)("Amount")) / (1 + (CDbl(dttax.Rows(0)("%")) / 100))
                        amttaxtot = (dblItemtotalamt / 100) * dttax.Rows(0)("%")
                    End If
                End If


                Dim StrDiscountpercent As Double
                Dim StrDiscountAmount As Double
                Dim StrItemRate As Double
                If IsDBNull(arDr(i)("DiscountPercent")) Then
                    StrDiscountpercent = 0
                Else
                    StrDiscountpercent = arDr(i)("DiscountPercent")
                End If
                If IsDBNull(arDr(i)("DiscountAmount")) Then
                    StrDiscountAmount = 0
                Else
                    StrDiscountAmount = arDr(i)("DiscountAmount")
                End If


                If IsDBNull(arDr(i)("ItemRate")) Then
                    StrItemRate = 0
                Else
                    StrItemRate = arDr(i)("ItemRate")
                End If


                'If totalamt <> 0 Then
                'dbltotAmtExp = ((dblItemtotalamt * dbltototheexamt) / dblWOTItemAmt)
                'dblCostPrice = ((dblItemtotalamt + dblTaxAmt + dbltotAmtExp) / dt.Rows(inti)("TransQty"))

                amtoth = ((dblItemtotalamt * dbltotothamt) / dblWOTItemAmt)
                amtitm = dblItemtotalamt + amtoth + amttaxtot
                amtExtot = ((dblItemtotalamt * dbltotExamt) / dblWOTItemAmt)
                amtCostPrice = ((dblItemtotalamt + amttaxtot + amtExtot + amtoth) / CDbl(Dv(i)("BaseQty")))
                'amtitm = Dv(i)("Amount") + ((Dv(i)("Amount") * dbltotothamt) / totalamt) + amttaxtot
                'amtoth = ((Dv(i)("Amount") * dbltotothamt) / totalamt)
                'End If

                Dim strit() As String = Dv(i)("DCPurItem_PurDetailId_Id").ToString.Split(",")

                STRDATA = dbac.fn_concat("DCPurchaseBillDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(i)("DCPurBillDetailId"), 1)
                STRDATA &= strsplit(0) & "~"
                STRDATA &= dbac.fn_concat("DCPurchaseID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(i)("DCPurchaseID"), 1)
                STRDATA &= dbac.fn_concat("DCPurchaseDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strit(0), 1)
                STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(i)("ItemId"), 1)
                STRDATA &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("BaseRate"), 1)
                STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("BaseQty"), 1)
                STRDATA &= dbac.fn_concat("Amount_Item", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dblItemtotalamt, 1) 'Dv(i)("Amount"), 1)

                If intVat = 1 Or intGST = True Then
                    STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amttaxtot, 1) '((Dv(i)("Rate") * Dv(i)("Qty")) / 100) * Dv(i)("TaxPercent"), 1)
                Else
                    STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amttaxtot, 1) '((Dv(i)("Rate") * Dv(i)("Qty")) / 100) * DvTax(0)("%"), 1)
                End If

                STRDATA &= dbac.fn_concat("Amount_Other", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amtoth, 1)
                STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amtitm, 1)
                STRDATA &= dbac.fn_concat("Quantity_Returned", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 1)
                STRDATA &= dbac.fn_concat("RateType", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Dv(i)("RateType"), 1)
                STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(i)("TaxID"), 1)

                STRDATA &= dbac.fn_concat("Trans_Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("Qty"), 1)
                STRDATA &= dbac.fn_concat("Trans_Rate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("Rate"), 1)
                STRDATA &= dbac.fn_concat("Trans_UOMID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(i)("UOMID"), 1)
                STRDATA &= dbac.fn_concat("Trans_Scale", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("Uomscale"), 1)
                STRDATA &= dbac.fn_concat("CostPrice", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amtCostPrice, 1)
                STRDATA &= dbac.fn_concat("Amount_Expenses", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amtExtot, 1)
                STRDATA &= dbac.fn_concat("CommdityID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(i)("CommodityID"), 1)
                STRDATA &= dbac.fn_concat("DiscountPercentage", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, StrDiscountpercent, 1)
                STRDATA &= dbac.fn_concat("DiscountAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, StrDiscountAmount, 1)
                STRDATA &= dbac.fn_concat("itemRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, StrItemRate, 0)

                ardata.Add(STRDATA)
                arsql.Add("SP_00382_IU_txDCPurchaseBills")
            Next


            ardata.Add(strparam)
            arsql.Add("SP_00381_IU_tmDCPurchaseBills")

            Dim hiddcdate As Date

            Dim intDCID As Int64
            Dim strDCID() As String = strsplit(0).Split("$")
            intDCID = CInt(strDCID(2))
            Dim astrdcdate() As String = strsplit(4).Split("$")
            hiddcdate = CDate(astrdcdate(2))



            '  If qtysplit(1) = "0" Then
            Dim ChkResult As String = CheckQtyBeforeInsertUpdate(intDCID, qtysplit(1), hiddcdate, strUomCtrl)
            If ChkResult <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASEBILL, strTraID, qtysplit(2), 2, ChkResult)
                Return ChkResult
            End If
            ' End If
            ' Checking for Purchase Bill Amount should be >= Payment Amount

            Dim strVoucherID As String = dbac.fn_StrRetVal(strparam, "DCPurchaseBillID")
            Dim strGrandTotalAmountPay As Double = CDbl(dblWOTItemAmt + dbltottaxamt + dbltotothamt) 'totalamt + totaltaxamt + dbltotothamt)
            Dim chkPaymentAmountResult As String = checkPaymentAmountResult(strVoucherID, strGrandTotalAmountPay)
            If chkPaymentAmountResult <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASEBILL, strTraID, qtysplit(2), 2, chkPaymentAmountResult)
                Return chkPaymentAmountResult
            End If
            'umai Updating Category id
            strResPurUp = dbac.fn_concat("PurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intDCID, 0)
            ardata.Add(strResPurUp)
            arsql.Add("SP_U_tmPurchaseBill")

            'FA_Voucher
            STRDATA = dbac.fn_concat("DCPurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 0)
            ardata.Add(STRDATA)
            arsql.Add("SP_01403_RaiseFA_DCPurchaseBill")

            strResult = dbac.fn_sp_Execute(arsql, ardata)

            If strResult = "1" And strResult <> "-1" Then

                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.PURCHASEBILL, strTraID, qtysplit(2), 2) ' qtysplit(1) is VoucherNo
                sb_SessClear()
            End If
            Return strResult

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    Public Function checkPaymentAmountResult(ByVal strVoucherID As String, ByVal strGrandTotal As Double) As String
        Try
            Dim dsPayment As New DataSet
            Dim strchkResult As String = ""
            Dim strParamData As String = ""
            strParamData = dbac.fn_concat("DCPurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 0)
            dsPayment = dbac.fn_sp_DataSetTblNm("sp_10260_s_DCPurBillPayment", strParamData, "RetPayment")

            If Not dsPayment Is Nothing Then
                If dsPayment.Tables.Count > 0 Then
                    If dsPayment.Tables("RetPayment").Rows.Count > 0 Then
                        If CDbl(strGrandTotal) < CDbl(dsPayment.Tables("RetPayment").Rows(0)("PaidAmount")) Then
                            strchkResult = "Purchase Bill Amount should be >= Payment Amount ( RS.  " & dsPayment.Tables("RetPayment").Rows(0)("PaidAmount") & " )"
                        End If
                    End If
                End If
            End If
           
            Return strchkResult

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return ""
    End Function
    Sub sb_SessClear()
        HttpContext.Current.Session("SessPurBillID" & "_" & Guidid) = Nothing
        'HttpContext.Current.Session("PurchaseBillflag") = Nothing
        If Not (Session("PurBillTax" & "_" & Guidid) Is Nothing) Then
            Dim dt As Data.DataTable
            dt = CType(Session("PurBillTax" & "_" & Guidid), Data.DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("PurBillTax" & "_" & Guidid) = dt
        End If
        If Not (Session("SessPurBill" & "_" & Guidid) Is Nothing) Then
            Dim dt As Data.DataTable
            dt = CType(Session("SessPurBill" & "_" & Guidid), Data.DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessPurBill" & "_" & Guidid) = dt
        End If
        If Not (Session("PurBill_OthCharge" & "_" & Guidid) Is Nothing) Then
            Dim dt As Data.DataTable
            dt = CType(Session("PurBill_OthCharge" & "_" & Guidid), Data.DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("PurBill_OthCharge" & "_" & Guidid) = dt
        End If

        If Not (Session("PurBill_OthExpenses" & "_" & Guidid) Is Nothing) Then
            Dim dt As Data.DataTable
            dt = CType(Session("PurBill_OthExpenses" & "_" & Guidid), Data.DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("PurBill_OthExpenses" & "_" & Guidid) = dt
        End If
    End Sub
    Private Function CheckQtyBeforeInsertUpdate(ByVal strDCPurchaseBillID As String, ByVal qtysplit As String, ByVal hiddate As Date, ByVal strUomCtrl As String) As String
        Try
            Dim ds As New System.Data.DataSet, dt As System.Data.DataTable
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList
            Dim strparam As String = ""
            Dim strdata As String
            Dim strMessage As String = ""
            dt = CType(HttpContext.Current.Session("SessPurBill" & "_" & Guidid), System.Data.DataTable)
            Dim Dvaq() As Data.DataRow
            Dim intCnt As Integer

            'Dvaq = dbac.fn_UpdateDetail_Dt_X(dt)
            Dvaq = dbac.fn_UpdateDetail_Dt_NDX(dt)
            'shanthi

            If strDCPurchaseBillID <> "0" Then
                For intCnt = 0 To Dvaq.Length - 1
                    ds = Nothing
                    strdata = dbac.fn_concat("DCPurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDCPurchaseBillID, 1)
                    strdata &= dbac.fn_concat("itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intCnt)("itemid"), 0)
                    ds = dbac.fn_sp_DataSetTblNm("sp_00393_S_PRQty", strdata, "QtyRec")
                    If (Not ds Is Nothing) Then
                        If ds.Tables("QtyRec").Rows.Count > 0 Then
                            If Dvaq(intCnt)("Qty") < ds.Tables("QtyRec").Rows(0)("QtyReturned") Then
                                strMessage &= Chr(13) & "DC : " & Dvaq(intCnt)("DCNo") & " - " & Dvaq(intCnt)("DCPurItem_PurDetailId") & " : Qty should be >= " & Math.Round(ds.Tables("QtyRec").Rows(0)("QtyReturned"), CInt(Dvaq(intCnt)("Uomscale")))
                            End If
                            If strUomCtrl = "1" Then
                                If Dvaq(intCnt)("BaseQty") < ds.Tables("QtyRec").Rows(0)("BaseQtyReturned") Then
                                    strMessage &= Chr(13) & "DC : " & Dvaq(intCnt)("DCNo") & " - " & Dvaq(intCnt)("DCPurItem_PurDetailId") & " : BaseQty should be >= " & Math.Round(ds.Tables("QtyRec").Rows(0)("BaseQtyReturned"), CInt(Dvaq(intCnt)("Baseuomscale")))
                                End If
                            End If
                        End If
                    End If
                Next
                If (strMessage.Length > 0) Then
                    Return strMessage & " (PurRtn Qty) "
                End If
            End If
            If (strMessage.Length > 0) Then
                Return strMessage
            End If


            For intCnt = 0 To Dvaq.Length - 1

                Dim strit() As String = Dvaq(intCnt)("DCPurItem_PurDetailId_Id").ToString.Split(",")

                strparam = dbac.fn_concat("DCPurchaseDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strit(0), 1)
                strparam &= dbac.fn_concat("CurrentDCPurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDCPurchaseBillID, 0)

                astrData.Add(strparam)
                astrSql.Add("sp_00392_S_PurchaseBillQty")
                astrNme.Add(CStr(intCnt))
            Next

            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
            '   If qtysplit = "0" Then
            If Not ds Is Nothing Then
                For intCnt = 0 To Dvaq.Length - 1
                    If ds.Tables(CStr(intCnt)).Rows.Count > 0 Then
                        If Dvaq(intCnt)("Qty") > ds.Tables(CStr(intCnt)).Rows(0)("MaxQty") Or Dvaq(intCnt)("Qty") < ds.Tables(CStr(intCnt)).Rows(0)("MinQty") Then
                            strMessage &= Chr(13) & "DC : " & Dvaq(intCnt)("DCNo") & " - " & Dvaq(intCnt)("DCPurItem_PurDetailId") & " : Qty should be <= " & Math.Round(ds.Tables(CStr(intCnt)).Rows(0)("MaxQty"), CInt(Dvaq(intCnt)("Uomscale")))
                        End If
                        If strUomCtrl = "1" Then
                            If Dvaq(intCnt)("BaseQty") > ds.Tables(CStr(intCnt)).Rows(0)("MaxBaseQty") Or Dvaq(intCnt)("BaseQty") < ds.Tables(CStr(intCnt)).Rows(0)("MinBaseQty") Then
                                strMessage &= Chr(13) & "DC : " & Dvaq(intCnt)("DCNo") & " - " & Dvaq(intCnt)("DCPurItem_PurDetailId") & " : BaseQty should be <= " & Math.Round(ds.Tables(CStr(intCnt)).Rows(0)("MaxBaseQty"), CInt(Dvaq(intCnt)("Baseuomscale")))
                            End If
                        End If
                    End If
                Next
            Else
                Return "Error! Qty Checking - Data Doesnt Exists in DataBase"
            End If
            If (strMessage.Length > 0) Then
                Return strMessage & " (Unbilled Qty)"
            End If
            '   End If



            '  shanthi 12-jan-2009 Date Checking Voucher Date > = DC Date
            Dim strdate As Date
            Dim arsqldate As New ArrayList
            Dim arstrdate As New ArrayList

            'Dvaq = dbac.fn_UpdateDetail_Dt_X(dt)
            With dt.DefaultView
                .Sort = "DCPurchaseID"

                Dim strpoid As String = ""

                For intCnt = 0 To .Count - 1
                    ds = Nothing
                    If strpoid <> CStr(.Item(intCnt)("DCPurchaseID")) Then
                        strdata = dbac.fn_concat("DCPurchaseID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, .Item(intCnt)("DCPurchaseID"), 0)
                        arstrdate.Add(strdata)
                        arsqldate.Add("sp_00370_S_DCDate")
                        strpoid = CStr(.Item(intCnt)("DCPurchaseID"))
                    End If
                Next

                strpoid = ""

                ds = dbac.fn_sp_DataSet(arsqldate, arstrdate)
                Dim IntIndex As Integer = 0
                For intCnt = 0 To .Count - 1
                    If strpoid <> CStr(.Item(intCnt)("DCPurchaseID")) Then
                        If hiddate < CDate(ds.Tables(CStr(IntIndex)).Rows(0)("DCDate")) Then
                            strMessage &= CStr(.Item(intCnt)("DCNO")) & "/ " & Format(CDate(CStr(ds.Tables(CStr(IntIndex)).Rows(0)("DCDate"))), "dd-MMM-yyyy") & ","
                        End If
                        IntIndex = IntIndex + 1
                        strpoid = CStr(.Item(intCnt)("DCPurchaseID"))
                    End If
                Next
            End With
            If (strMessage.Length > 0) Then
                Return "Voucher Date Should be > = DC Purchase Date (DC :  " & Left(strMessage, strMessage.Length - 1) & " )"
            End If

            '   shanthi 12-jan-2009 Date Checking Voucher Date > = DC Date

        Catch ex As Exception
            Return ex.Message
        End Try

    End Function
    <WebMethod(EnableSession:=True)> _
      Public Function GetDCItemData(ByVal SearchText As String, ByVal strDCNO As String, ByVal strSupID As String, ByVal strCurrPBID As String) As String
        Try
            Dim dt As New DataTable
            Dim ds As New DataSet
            Dim arsql, ardata As New ArrayList
            Dim strparam As String = ""

            If Not strDCNO.IndexOf("/") = -1 Then
                Dim stryearpo() As String
                stryearpo = strDCNO.Split("/")

                strparam = dbac.fn_concat("No", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, stryearpo(0), 1)
                strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("BranchID"), 1)
                strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeSmallInt, stryearpo(1), 1)
                strparam &= dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strSupID, 1)
                strparam &= dbac.fn_concat("CurrentDCPurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strCurrPBID, 1)
                strparam &= dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, SearchText, 0)
            Else
                strparam = dbac.fn_concat("No", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDCNO, 1)
                strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("BranchID"), 1)
                strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("FinYear"), 1)
                strparam &= dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strSupID, 1)
                strparam &= dbac.fn_concat("CurrentDCPurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strCurrPBID, 1)
                strparam &= dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, SearchText, 0)
            End If

            ds = dbac.fn_sp_DataSetTblNm("sp_00390_S_DCPurItems", strparam, "DCP")

            If Not ds Is Nothing Then
                Dim cv As New ConvertDtToStr, ret As String
                ret = cv.ConvertDtToStr(ds.Tables("DCP"), "ItemCode", "DCPurchaseDetailIDWIT")
                Return ret
            Else
                Return "This " & strDCNO & " Does not belong to this supplier"
            End If


        Catch ex As Exception
            Return ex.Message
        End Try

    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function GetDCItem_ItemsData(ByVal strDCNOID As String, ByVal CurrDate As String, ByVal strCurrPBID As String) As String

        Try
            Dim DCNo As String = ""
            Dim DCPurchaseID As String = ""
            Dim DCPurItem_PurDetailId As String = ""
            Dim DCPurItem_PurDetailId_id As String = ""
            Dim ItemName As String = ""
            Dim ItemId As String = ""
            Dim DCPurBillDetailId As String = ""
            Dim Rate As String = ""
            Dim BaseRate As String = ""
            Dim Qty As String = ""
            Dim RetQty As String = ""
            Dim BaseQty As String = ""
            Dim UOM As String = ""
            Dim BaseUOM As String = ""
            Dim UOMId As String = ""
            Dim BaseUOMID As String = ""
            Dim Amount As String = ""
            Dim TaxPercent As String = ""
            Dim TaxID As String = ""
            Dim AllowDeletion As String = ""
            Dim TransScale As String = ""
            Dim BaseScale As String = ""
            Dim RateType As String = ""
            Dim intIsservice As Int16
            Dim intCommodityID As Integer
            Dim strCommoditycode As String = ""


            Dim ds As DataSet = New DataSet()
            Dim strpar As String

            Dim strit() As String = strDCNOID.Split(",")
            strpar = dbac.fn_concat("DCPurchaseDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strit(0), 1)
            strpar &= dbac.fn_concat("CurrentDCPurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strCurrPBID, 1)
            strpar &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            strpar &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CurrDate, 0)

            ds = dbac.fn_sp_DataSet("sp_00391_S_DCPurItemsDet", strpar)

            If Not ds Is Nothing Then
                If (ds.Tables(0).Rows.Count > 0) Then
                    DCNo = ""
                    DCPurchaseID = ds.Tables(0).Rows(0)("DCPurchaseID")
                    DCPurItem_PurDetailId = ds.Tables(0).Rows(0)("PartNumber")
                    DCPurItem_PurDetailId_id = strDCNOID
                    ItemName = ds.Tables(0).Rows(0)("ItemDesc")
                    ItemId = ds.Tables(0).Rows(0)("itemid")
                    DCPurBillDetailId = 0
                    Rate = ds.Tables(0).Rows(0)("rate")
                    RetQty = ds.Tables(0).Rows(0)("RetQty")
                    BaseRate = ds.Tables(0).Rows(0)("BaseRate")
                    BaseQty = ds.Tables(0).Rows(0)("BaseQty")
                    Qty = ds.Tables(0).Rows(0)("Quantity")
                    UOM = ds.Tables(0).Rows(0)("UOM")
                    BaseUOM = ds.Tables(0).Rows(0)("BaseUOM")
                    UOMId = ds.Tables(0).Rows(0)("TransUOMID")
                    BaseUOMID = ds.Tables(0).Rows(0)("BaseUOMID")
                    Amount = CDec(Rate) * CDec(Qty)
                    TaxPercent = ds.Tables(0).Rows(0)("TaxPercent")
                    TaxID = ds.Tables(0).Rows(0)("TaxID")
                    AllowDeletion = 0
                    TransScale = ds.Tables(0).Rows(0)("Uomscale")
                    BaseScale = ds.Tables(0).Rows(0)("Baseuomscale")
                    If Not IsDBNull(ds.Tables(0).Rows(0)("RateType")) Then
                        RateType = ds.Tables(0).Rows(0)("RateType")
                    Else
                        RateType = 0
                    End If
                    intIsservice = ds.Tables(0).Rows(0)("IsService")
                    intCommodityID = ds.Tables(0).Rows(0)("CommodityID")
                    strCommoditycode = ds.Tables(0).Rows(0)("Commoditycode")
                End If
            End If

            Dim ret As String
            ret = DCNo & "^" & _
            DCPurchaseID & "^" & _
            DCPurItem_PurDetailId & "^" & _
            DCPurItem_PurDetailId_id & "^" & _
            ItemName & "^" & _
            ItemId & "^" & _
            DCPurBillDetailId & "^" & _
            Rate & "^" & _
            BaseRate & "^" & _
            Qty & "^" & _
            BaseQty & "^" & _
            UOM & "^" & _
            BaseUOM & "^" & _
            UOMId & "^" & _
            BaseUOMID & "^" & _
            Amount & "^" & _
            TaxPercent & "^" & _
            TaxID & "^" & _
            AllowDeletion & "^" & _
            TransScale & "^" & _
            BaseScale & "^" & _
            RateType & "^" & _
            RetQty & "^" & _
            intIsservice & "^" & _
            intCommodityID & "^" & _
            strCommoditycode
            Return ret



        Catch ex As Exception
            Return ex.Message
        End Try

    End Function


    '<WebMethod(EnableSession:=True)> _
    'Public Function GetTax_Items(ByVal strTaxID As String) As String

    '    Try 
    '        Dim TaxPercent As String = ""
    '        Dim TaxID As String = ""
    '        Dim ds As DataSet = New DataSet()
    '        Dim strpar As String

    '        strpar = dbac.fn_concat("Tax", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strTaxID, 0)
    '        ds = dbac.fn_sp_DataSet("USP_TaxSearch", strpar)

    '        If Not ds Is Nothing Then
    '            If (ds.Tables(0).Rows.Count > 0) Then
    '                TaxPercent = ds.Tables(0).Rows(0)("TaxPercent")
    '                TaxID = ds.Tables(0).Rows(0)("TaxID")
    '            End If

    '        End If

    '        Dim ret As String
    '        ret = TaxPercent & "^" & TaxID
    '        Return ret
    '    Catch ex As Exception
    '        Return ex.Message
    '    End Try

    'End Function


    <WebMethod(EnableSession:=True)> _
    Public Function GetDCNO(ByVal strDCNO As String, ByVal strSupID As String, ByVal strCurrPBID As String, ByVal strDate As String) As String
        Try
            Dim dt As New DataTable
            Dim cv As New ConvertDtToStr
            Dim ret As String = ""
            Dim ds As New DataSet
            Dim arsql, ardata As New ArrayList
            Dim strparam As String = ""

            If Not strDCNO.IndexOf("/") = -1 Then
                Dim stryearpo() As String
                stryearpo = strDCNO.Split("/")

                strparam = dbac.fn_concat("No", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, stryearpo(0), 1)
                strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("BranchID"), 1)
                strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeSmallInt, stryearpo(1), 1)
                strparam &= dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strSupID, 1)
                strparam &= dbac.fn_concat("CurrentDCPurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strCurrPBID, 1)
                strparam &= dbac.fn_concat("VDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strDate, 0)
            Else
                strparam = dbac.fn_concat("No", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDCNO.Trim, 1)
                strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("BranchID"), 1)
                strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("FinYear"), 1)
                strparam &= dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strSupID, 1)
                strparam &= dbac.fn_concat("CurrentDCPurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strCurrPBID, 1)
                strparam &= dbac.fn_concat("VDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strDate, 0)
            End If
            ds = dbac.fn_sp_DataSetTblNm("sp_00390_S_DCPNOS", strparam, "DCP")
            If Not ds Is Nothing Then
                ret = cv.ConvertDtToStr(ds.Tables("DCP"), "DCNO", "DCPurchaseID")
                If ret = "" Then
                    ret = "This Number is Not belong to this Supplier"
                End If
            End If
            Return ret
        Catch ex As Exception
            Return "This Number is Not belong to this Supplier"
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function GetTax(ByVal searchtest As String, ByVal Taxtype As Integer) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        Dim strparam As String = ""
        strparam = dbac.fn_concat("Name", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
        strparam &= dbac.fn_concat("Taxtype", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Taxtype, 0)
        astrData.Add(strparam)
        astrSql.Add("USP_TaxSearch")
        astrtblnm.Add("AG")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("ag"), "TaxPercent", "TaxID")
        Return ret
    End Function
    <WebMethod(EnableSession:=True)> _
Public Function GetHSN(ByVal searchtest As String) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        Dim strparam As String = ""
        strparam = dbac.fn_concat("Name", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
        strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 0)
        astrData.Add(strparam)
        astrSql.Add("USP_CommoditySearch")
        astrtblnm.Add("AG")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("ag"), "Commoditycode", "CommodityID")
        Return ret
    End Function
End Class
