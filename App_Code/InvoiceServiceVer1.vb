Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
Imports System.IO

<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class InvoiceServiceVer1
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    'Dim dbac As New DBAccess.DBAccess()
    Dim dbac As New ClsDBAccess.ClsDBAccess
    Dim strResult As String
    Dim strError As String = ""
    Dim IsOnlineSalesOrder As String = ""
    Dim lngSearchList As New SearchList
    Dim Guidid As String = ""
    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Dim dt As System.Data.DataTable
        Dim dsForm17 As New DataSet
        Dim dttax As System.Data.DataTable
        Dim STRDATA As String, ardata As New ArrayList, ardataDET As New ArrayList
        Dim strDate As String
        Dim arsql As New ArrayList
        Dim arsqlDET As New ArrayList

        Dim strretval As String = ""
        Dim strCustomerID As String = "0"
        Dim strProformaInvoiceID As String = "0"
        Dim strResult1 As String
        Dim intSalesID As Integer
        Dim intSalesDetailID As Integer
        Dim strSalesNoID As String
        Dim strDBResult As String = ""
        Dim drSno() As DataRow
        Dim dtSnoSummary As DataTable
        Dim strErrMsgSerialNo As String = ""
        Dim strDetData As String = ""
        Dim strCategoryId As String = ""
        Dim dblTaxOtherCharge As Double = 0

        Dim intGSTBillType As Integer
        Dim subtot As Decimal

        Try
            If strparam = "" Then
                Return ""
            End If

            Dim qtysplit() As String = strparam.Split("^")
            strparam = qtysplit(0)
            Guidid = qtysplit(2) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            IsOnlineSalesOrder = dbac.fn_StrRetVal(strparam, "SaleType")
            strCustomerID = dbac.fn_StrRetVal(strparam, "CustomerID")
            strProformaInvoiceID = dbac.fn_StrRetVal(strparam, "ProformaInvoiceID")
            intGSTBillType = dbac.fn_StrRetVal(strparam, "GStBillType")
            Dim j As Integer
            Dim totalqty As Double = 0
            Dim totalamt As Double = 0
            Dim totaltaxamt As Double = 0
            Dim intVat As Integer
            Dim intGST As Integer

            Dim dblOtherTaxValue As Double = "0.00"

            Dim astrVat() As String = strparam.Split("~")
            Dim astrVat2() As String = astrVat(9).Split("$")
            intVat = CInt(astrVat2(2))
            intGST = dbac.fn_StrRetVal(strparam, "isGST")




            Dim intAgainst As Integer

            Dim astrAgainst() As String = strparam.Split("~")
            Dim astrAgainst2() As String = astrVat(8).Split("$")
            intAgainst = CInt(astrAgainst2(2))

            Dim astrDate() As String = astrVat(4).Split("$")
            strDate = astrDate(2)

            Dim strStockPointID() As String = astrVat(12).Split("$")
            Dim lngStockPointID As Long
            If intAgainst = 1 Or intAgainst = 2 Then
                lngStockPointID = CLng(strStockPointID(2))
            Else
                lngStockPointID = 0
            End If

            'strError = "Sample"
            'If strError > "" Then
            '    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.INVOICE, 0, 0, 1, strError)
            '    'dbac.fn_Event_Log(ModuleRights.ModuleEnumtype.INVOICE, 0, 0, 1, strError)
            '    Return strError
            'End If

            If IsOnlineSalesOrder = 2 Then
                Dim strCData As String
                Dim dsC As New DataSet

                strCData = dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strCustomerID, 0)
                dsC = dbac.fn_sp_DataSetTblNm("USP_10103_s_CustomerCreApp", strCData, "CustApp")
                If Not dsC Is Nothing Then
                    If dsC.Tables("CustApp").Rows.Count > 0 Then
                    Else
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.INVOICE, "", "", 1, "This Customer not approval for Credit Invoice")
                        Return "This Customer not approval for Credit Invoice"
                    End If
                Else
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.INVOICE, "", "", 1, "This Customer not approval for Credit Invoice")
                    Return "This Customer not approval for Credit Invoice"
                End If
            End If

            dt = CType(HttpContext.Current.Session("SessSI" & "_" & Guidid), System.Data.DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24


            If intAgainst = 1 Or intAgainst = 2 Then
                dtSnoSummary = CType(HttpContext.Current.Session("DT_InvoiceSNoSummary" & "_" & Guidid), DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                drSno = dbac.fn_UpdateDetail_Dt_DX(dtSnoSummary)

                strErrMsgSerialNo = fnSerialNoHandling(intAgainst)

                If strErrMsgSerialNo <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.INVOICE, "", "", 1, strErrMsgSerialNo)
                    Return strErrMsgSerialNo
                End If

            End If

            Dim Dvaq() As Data.DataRow
            If (Not dt Is Nothing) Then
                Dvaq = dt.Select("ICURRENT_AMD<>'X'")
                For j = 0 To Dvaq.Length - 1
                    totalqty += Dvaq(j)("Qty")
                    If intGSTBillType <> 1 And intGSTBillType <> 3 And intGSTBillType <> 5 Then
                        totalamt += Dvaq(j)("Amount")
                    End If
                    'totalamt += Dvaq(j)("Amount")
                Next
            End If

            dttax = CType(HttpContext.Current.Session("InvTax" & "_" & Guidid), System.Data.DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            If (Not dttax Is Nothing) Then
                Dvaq = dttax.Select("ICURRENT_AMD='I' OR ICURRENT_AMD='U'")
                For j = 0 To Dvaq.Length - 1
                    'totaltaxamt += (Dvaq(j)("Ass.Value") / 100) * Dvaq(j)("%")
                    If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                        totaltaxamt += Dvaq(j)("Amount")
                    Else
                        totaltaxamt = 0
                    End If

                    If (Dvaq(j)("TaxTypeID") <> 3) Then
                        totalamt += Dvaq(j)("Ass.Value")
                    End If

                Next
            End If
            Dim CurrentDate As String = Format(Now, "dd-MMM-yyyy")

            Dim dtother As System.Data.DataTable

            dtother = CType(HttpContext.Current.Session("DT_OthCharge" & "_" & Guidid), System.Data.DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24

            Dim intj As Integer, dbltotothamt As Double, dvaqoth() As DataRow

            If (Not HttpContext.Current.Session("DT_OthCharge" & "_" & Guidid) Is Nothing) Then ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                dvaqoth = dtother.Select("ICURRENT_AMD<>'X'")
                For intj = 0 To dvaqoth.Length - 1
                    Dim strTaxableID() As String = dvaqoth(intj)("OtherCharges_Id").ToString.Split("/")
                    If strTaxableID(1) = 1 Then
                        dblTaxOtherCharge += Format(CDbl(dvaqoth(intj)("OtherAmount")), "F")
                    End If
                    dbltotothamt += CDbl(dvaqoth(intj)("OtherAmount"))
                    'dbltotothamt += CDbl(dvaqoth(intj)("OtherAmount"))
                Next
            End If

            Dim dtlcg As System.Data.DataTable

            dtlcg = CType(HttpContext.Current.Session("InvLabChg" & "_" & Guidid), System.Data.DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            Dim totalSeramt As Decimal, totalSerTaxAmt As Decimal, totalSBCTaxAmt As Decimal, totalKKCTaxAmt As Decimal

            If (Not HttpContext.Current.Session("InvLabChg" & "_" & Guidid) Is Nothing) Then ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                Dim drlcg() As DataRow = dtlcg.Select("ICURRENT_AMD<>'X'")
                For intj = 0 To drlcg.Length - 1
                    totalSeramt += CDbl(drlcg(intj)("Amount_Item"))
                    totalSerTaxAmt += CDbl(drlcg(intj)("Amount_Tax"))
                    totalSBCTaxAmt += CDbl(drlcg(intj)("SwachhB_Cess_Amount"))
                    totalKKCTaxAmt += CDbl(drlcg(intj)("Krishi_Kalyan_Cess_Amount"))
                Next
            End If


            'Customer Form17 Checking.

            'Dim strCustomerID As String = dbac.fn_StrRetVal(strparam, "CustomerID")
            Dim strForm17 As Integer = dbac.fn_StrRetVal(strparam, "Form17")
            STRDATA = dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strCustomerID, 1)
            STRDATA &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            STRDATA &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strDate, 0)
            dsForm17 = dbac.fn_sp_DataSetTblNm("SP_02211_S_CustomersBranchForm17", STRDATA, "TabForm17")

            If dsForm17.Tables("TabForm17").Rows.Count > 0 Then
                If strForm17 <> CInt(dsForm17.Tables("TabForm17").Rows(0)("AppliedForm")) Then
                    If CDate(dsForm17.Tables("TabForm17").Rows(0)("Form17_AppliedForm")) > CDate(strDate) Then
                        'Return "Form17 is not Applicable for this Date : " & strDate & ". Form17 Applicable from date is " & dsForm17.Tables("TabForm17").Rows(0)("Form17_AppliedForm") & ". If you want to change the date reraise Invoice."
                        strError = "Form17 is not Applicable for this Date : " & strDate & ". Form17 Applicable from date is " & dsForm17.Tables("TabForm17").Rows(0)("Form17_AppliedForm") & ". If you want to change the date reraise Invoice."
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.INVOICE, "", "", 1, strError)
                        Return strError
                    ElseIf CDate(dsForm17.Tables("TabForm17").Rows(0)("Form17_AppliedForm")) <= CDate(strDate) Then
                        'Return "Form17 is should Applicable for this Date : " & strDate & ". Form17 Applicable from date is " & dsForm17.Tables("TabForm17").Rows(0)("Form17_AppliedForm") & ". If you want to change the date reraise Invoice."
                        strError = "Form17 is should Applicable for this Date : " & strDate & ". Form17 Applicable from date is " & dsForm17.Tables("TabForm17").Rows(0)("Form17_AppliedForm") & ". If you want to change the date reraise Invoice."
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.INVOICE, "", "", 1, strError)
                        Return strError
                    End If
                End If
            End If



            Dim i As Int16
            Dim Dv() As Data.DataRow
            If (Not dt Is Nothing) Then
                Dv = dbac.fn_UpdateDetail_Dt_DX(dt)
            End If

            Dim amtitm As Decimal = 0
            Dim amtoth As Decimal = 0
            Dim amttottax As Decimal
            Dim bolAdded As Boolean = False

            Dim intIndex As Integer
            Dim arCdata As New ArrayList
            Dim arCsql As New ArrayList
            Dim arCTName As New ArrayList
            Dim dsStock As New DataSet
            Dim dsCostPrice As New DataSet
            Dim StockPointID As String = dbac.fn_StrRetVal(strparam, "StockPointID")


            Dim dvCostPrice() As DataRow
            'dvCostPrice = dbac.fn_UpdateDetail_Dt_DX(dt)

            dvCostPrice = dbac.fn_UpdateDetail_Dt_DX(dt) 'For Service = 1 Stock No Need to check

            For intIndex = 0 To dvCostPrice.Length - 1
                'If (dvCostPrice(intIndex)("isService") = 0) Then
                STRDATA = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("branchid"), 1)
                STRDATA &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, StockPointID, 1)
                STRDATA &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                STRDATA &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("FinYear"), 1)
                STRDATA &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                STRDATA &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvCostPrice(intIndex)("ItemID"), 1)
                STRDATA &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                STRDATA &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.INVOICE, 1)
                STRDATA &= dbac.fn_concat("Optional_Voucher", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)

                arCdata.Add(STRDATA)
                arCsql.Add("sp_00841_S_Stock")
                arCTName.Add("stock" & CStr(intIndex))
                'End If
            Next


            dsStock = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)

            For intIndex = 0 To dvCostPrice.Length - 1
                'If (dvCostPrice(intIndex)("isService") = 0) Then
                STRDATA = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
                STRDATA &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, StockPointID, 1)
                STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvCostPrice(intIndex)("ItemId"), 1)
                STRDATA &= dbac.fn_concat("SalQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dvCostPrice(intIndex)("Qty"), 1)
                If dsStock.Tables("stock" & CStr(intIndex)).Rows.Count > 0 Then
                    STRDATA &= dbac.fn_concat("StockQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dsStock.Tables("stock" & CStr(intIndex)).Rows(0)("Stock"), 0)
                Else
                    STRDATA &= dbac.fn_concat("StockQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 0)
                End If

                arCdata.Add(STRDATA)
                arCsql.Add("SP_10262_S_CostPriceValue")
                arCTName.Add("CostRate" & CStr(intIndex))
                'End If
            Next
            dsCostPrice = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)


            Dim strVoucherID As String = dbac.fn_StrRetVal(strparam, "SaleID")
            'Dim StockPointID As String = dbac.fn_StrRetVal(strparam, "StockPointID")
            Dim strAsonDate As String = dbac.fn_StrRetVal(strparam, "Date")
            Dim strAgainst As String = dbac.fn_StrRetVal(strparam, "Against")

            Dim strChkStock As String = CheckStockOverAll(strVoucherID, StockPointID, strAsonDate, strAgainst)
            If strChkStock <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.INVOICE, "", "", 1, strChkStock)
                Return strChkStock
            End If

            Dim ChkResult As String = CheckReturnQty(CInt(strAgainst), CLng(strVoucherID), qtysplit(1))
            If ChkResult <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.INVOICE, "", "", 1, ChkResult)
                Return ChkResult
            End If

            'Govind 28-Dec-2010 "To Consider Online Sale Order Pending Qty"
            Dim dsOLSaleOrderType As DataSet
            Dim intIsOnlineBranch As Integer = HttpContext.Current.Session("IsOnlineSales" & "_" & Guidid) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            If strAgainst = 2 Then
                STRDATA = dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvCostPrice(0)("ID"), 0)
                dsOLSaleOrderType = dbac.fn_sp_DataSetTblNm("SP_OL_00702_S_OnlineSaleOrder", STRDATA, "OLSaleOrderType")

                If Not dsOLSaleOrderType.Tables("OLSaleOrderType") Is Nothing Then
                    If dsOLSaleOrderType.Tables("OLSaleOrderType").Rows.Count > 0 Then
                        If intIsOnlineBranch = 1 And dsOLSaleOrderType.Tables("OLSaleOrderType").Rows(0)("Type") <> 2 Then
                            Dim strRtn As String = fnCheckStock_WithOLSOPendingQty(strAsonDate, strVoucherID)
                            If strRtn <> "" Then
                                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.INVOICE, "", "", 1, strRtn)
                                Return strRtn
                            End If
                        End If
                    End If
                End If
            ElseIf strAgainst = 1 Then
                If intIsOnlineBranch = 1 Then
                    Dim strRtn As String = fnCheckStock_WithOLSOPendingQty(strAsonDate, strVoucherID)
                    If strRtn <> "" Then
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.INVOICE, "", "", 1, strRtn)
                        Return strRtn
                    End If
                End If

            End If

            strparam = dbac.fn_StrReplace(strparam, "BranchID", HttpContext.Current.Session("BranchID"))
            strparam = dbac.fn_StrReplace(strparam, "TotalQuantity", totalqty)
            If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                strparam = dbac.fn_StrReplace(strparam, "TotalAmount", (totalamt - dblTaxOtherCharge))
            Else
                strparam = dbac.fn_StrReplace(strparam, "TotalAmount", totalamt)
            End If
            strparam = dbac.fn_StrReplace(strparam, "TotalServiceAmount", Format(Math.Round(totalSeramt, 2), "F"))
            strparam = dbac.fn_StrReplace(strparam, "TotalServiceTaxAmount", Format(Math.Round(totalSerTaxAmt, 2), "F"))
            strparam = dbac.fn_StrReplace(strparam, "TotalSwachhBCessTaxAmount", Format(Math.Round(totalSBCTaxAmt, 2), "F"))
            strparam = dbac.fn_StrReplace(strparam, "TotalKrishiKalyanCessTaxAmount", Format(Math.Round(totalKKCTaxAmt, 2), "F"))
            strparam = dbac.fn_StrReplace(strparam, "TotalTaxAmount", totaltaxamt)
            If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                strparam = dbac.fn_StrReplace(strparam, "SubTotalAmount", Format(Math.Round(dbltotothamt, 2) + Math.Round(totaltaxamt, 2) + Math.Round(totalamt, 2) + Math.Round(totalSeramt, 2) + Math.Round(totalSerTaxAmt, 2) + Math.Round(totalSBCTaxAmt, 2) + Math.Round(totalKKCTaxAmt, 2) - Math.Round(dblTaxOtherCharge, 2), "F"))
                subtot = Format(Math.Round(dbltotothamt, 2) + Math.Round(totaltaxamt, 2) + Math.Round(totalamt, 2) + Math.Round(totalSeramt, 2) + Math.Round(totalSerTaxAmt, 2) + Math.Round(totalSBCTaxAmt, 2) + Math.Round(totalKKCTaxAmt, 2) - Math.Round(dblTaxOtherCharge, 2), "F")
            Else
                strparam = dbac.fn_StrReplace(strparam, "SubTotalAmount", Format(Math.Round(dbltotothamt, 2) + Math.Round(totaltaxamt, 2) + Math.Round(totalamt, 2) + Math.Round(totalSeramt, 2) + Math.Round(totalSerTaxAmt, 2) + Math.Round(totalSBCTaxAmt, 2) + Math.Round(totalKKCTaxAmt, 2), "F"))
                subtot = Format(Math.Round(dbltotothamt, 2) + Math.Round(totaltaxamt, 2) + Math.Round(totalamt, 2) + Math.Round(totalSeramt, 2) + Math.Round(totalSerTaxAmt, 2) + Math.Round(totalSBCTaxAmt, 2) + Math.Round(totalKKCTaxAmt, 2), "F")
            End If

            Dim strTot As String = CStr(subtot)
            Dim strTotSplit() As String = strTot.Split(".")
            'If strTotSplit.Length > 1 Then
            '    If CDbl(strTotSplit(1)) > 50 Then
            '        strparam = dbac.fn_StrReplace(strparam, "RoundOff", Format(Math.Abs(Math.Ceiling(subtot) - (subtot)), "F"))
            '    Else
            '        strparam = dbac.fn_StrReplace(strparam, "RoundOff", Format(Math.Abs(Math.Floor(subtot) - (subtot)), "F"))
            '    End If
            'Else
            '    strparam = dbac.fn_StrReplace(strparam, "RoundOff", Format(Math.Abs((subtot) - (subtot)), "F"))
            'End If
            Dim GTAmount As Double
            If strTotSplit.Length > 1 Then
                If CDbl(strTotSplit(1)) >= 50 Then
                    strparam = dbac.fn_StrReplace(strparam, "RoundOff", Format((Math.Ceiling(subtot) - (subtot)), "F"))
                Else
                    strparam = dbac.fn_StrReplace(strparam, "RoundOff", Format((Math.Floor(subtot) - (subtot)), "F"))
                End If
            Else
                strparam = dbac.fn_StrReplace(strparam, "RoundOff", Format(((subtot) - (subtot)), "F"))
            End If
            strparam = dbac.fn_StrReplace(strparam, "TotalOtherAmount", dbltotothamt)
            If strTotSplit.Length > 1 Then
                If CDbl(strTotSplit(1)) >= 50 Then
                    strparam = dbac.fn_StrReplace(strparam, "GrandTotalAmount", Format(Math.Ceiling(subtot), "F"))
                    GTAmount = Format(Math.Ceiling(subtot), "F")
                Else
                    strparam = dbac.fn_StrReplace(strparam, "GrandTotalAmount", Format(Math.Floor(subtot), "F"))
                    GTAmount = Format(Math.Floor(subtot), "F")
                End If
            Else
                strparam = dbac.fn_StrReplace(strparam, "GrandTotalAmount", Format(subtot, "F"))
                GTAmount = Format(subtot, "F")
            End If

            'Dim dsBalAmt As New DataSet
            'Dim strBalAmtParam As String = ""
            'strBalAmtParam = dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 0)
            'dsBalAmt = dbac.fn_sp_DataSetTblNm("USP_20194_s_Sales_BalAmount", strBalAmtParam, "SalBalAmt")
            'If Not dsBalAmt Is Nothing Then
            '    If dsBalAmt.Tables("SalBalAmt").Rows.Count > 0 Then
            '        If CDbl(subtot) < CDbl(dsBalAmt.Tables("SalBalAmt").Rows(0)("BalAmount")) Then
            '            Return "Cannot be Update this Voucher, already referred in FA - Amount( " & CDbl(dsBalAmt.Tables("SalBalAmt").Rows(0)("BalAmount")) & ")"
            '        End If
            '    End If
            'End If

            strparam = dbac.fn_StrReplace(strparam, "CreatedOn", CurrentDate)
            strparam = dbac.fn_StrReplace(strparam, "Created_ExecutiveID", HttpContext.Current.Session("empid"))
            strparam = dbac.fn_StrReplace(strparam, "UpdatedOn", "")
            strparam = dbac.fn_StrReplace(strparam, "Updated_ExecutiveID", "")

            'ardata.Add(strparam)
            'arsql.Add("SP_00481_IU_tmSales")

            Dim dblcollecamt As Double
            Dim dtColl As New DataTable
            dtColl = HttpContext.Current.Session("dtCollectionPlan" & "_" & Guidid)
            If Not dtColl Is Nothing Then
                If dtColl.Rows.Count > 0 Then
                    For intR As Integer = 0 To dtColl.Rows.Count - 1
                        dblcollecamt = dblcollecamt + dtColl.Rows(intR)("Amount")
                    Next
                End If
            End If
            'If dblcollecamt >= Format(Math.Floor(subtot), "F") Then
            '    Return "Grand total (" + Format(Math.Floor(subtot), "F") + ") >= Collection plan amount (" + Format(dblcollecamt, "F") + ")"
            'ElseIf dblcollecamt < CDbl(Math.Round(subtot, 2)) Then
            '    strResult &= "Grand total (" + Format(Math.Floor(subtot), "F") + ") < Collection plan amount (" + Format(dblcollecamt, "F") + ")" & Chr(13)
            'Else

            'End If



            If dblcollecamt > GTAmount Then
                Return "Grand total (" & GTAmount & ") >= Collection plan amount (" & Format(dblcollecamt, "F") & ")"
            ElseIf dblcollecamt < GTAmount Then
                strResult &= "Grand total (" & GTAmount & ") > Collection plan amount (" & Format(dblcollecamt, "F") & ")" & Chr(13)
            Else

            End If




            dbac.OpenDatabase()
            dbac.BeginDBTransaction()

            '<-- SESSION_VICKY - 17-Sep-2024 
            'sabari-11-july-24
            'Dim maxRetries As Integer = 3
            'Dim retryDelay As Integer = 2000 ' milliseconds
            'Dim retryCount As Integer = 0
            'While retryCount < maxRetries
            '    Try
            '        strResult1 = dbac.fn_sp_ExecuteScalar("SP_00481_IU_tmSales", strparam)
            '        Exit While ' Exit loop if save is successful
            '    Catch ex As IOException
            '        retryCount += 1
            '        System.Threading.Thread.Sleep(retryDelay)
            '    End Try
            'End While

            'Dim astrResult() As String = strResult1.Split(":")
            'intSalesID = CInt(astrResult(0))
            'strSalesNoID = CInt(astrResult(1))

            ardata.Add(strparam)
            arsql.Add("SP_00481_IU_tmSales")
            ' SESSION_VICKY - 17-Sep-2024  -->

            If CDbl(Math.Round(subtot, 2)) <= 0 Then
                strretval = "Grand Total Amount should be greater than zero"
            End If


            If strretval <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.INVOICE, "", "", 1, strretval)
                dbac.RollbackDBTransaction()
                Return strretval
            End If


            For intj = 0 To dvaqoth.Length - 1
                STRDATA = dbac.fn_concat("SaleOtherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                'STRDATA &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSalesID, 1) ' SESSION_VICKY - 17-Sep-2024
                STRDATA &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1) ' SESSION_VICKY - 17-Sep-2024
                Dim strOtherID() As String = dvaqoth(intj)("OtherCharges_Id").ToString.Split("/")
                STRDATA &= dbac.fn_concat("OtherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strOtherID(0), 1)
                STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dvaqoth(intj)("OtherAmount"), 1)
                Dim strOtherTaxID() As String = dvaqoth(intj)("Tax_Id").ToString.Split("/")

                If strOtherTaxID(0) <> "-1" Then
                    STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strOtherTaxID(0), 1)
                Else
                    STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                End If
                dblOtherTaxValue = 0
                If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                    If strOtherTaxID(0) <> "-1" Then
                        dblOtherTaxValue = Format((dvaqoth(intj)("OtherAmount") / 100) * dvaqoth(intj)("TaxPercent"), "F")
                    End If
                Else
                    dblOtherTaxValue = 0
                End If

                STRDATA &= dbac.fn_concat("TaxAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dblOtherTaxValue, 0)

                '<-- SESSION_VICKY - 17-Sep-2024
                ardata.Add(STRDATA)
                arsql.Add("SP_00483_IU_txSales_Other")
                'strDBResult = dbac.fn_sp_ExecuteScalar("SP_00483_IU_txSales_Other", STRDATA)
                ' SESSION_VICKY - 17-Sep-2024 -->
            Next



            For i = 0 To Dv.Length - 1

                If intVat = 1 Or intGST = 1 Then
                    If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                        amttottax = (Dv(i)("SaleRate") * Dv(i)("Qty") / 100) * Dv(i)("TaxPercent")
                    Else
                        amttottax = 0
                    End If
                Else
                    amttottax = ((Dv(i)("SaleRate") * Dv(i)("Qty")) / 100) * Dvaq(0)("%")
                End If
                amtoth = 0
                amtitm = 0
                If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                    If (totalamt - dblTaxOtherCharge) <> 0 Then
                        amtitm = Dv(i)("Amount") + ((Dv(i)("Amount") * dbltotothamt) / (totalamt - dblTaxOtherCharge)) + amttottax
                        amtoth = ((Dv(i)("Amount") * dbltotothamt) / (totalamt - dblTaxOtherCharge))
                    End If
                Else
                    If (totalamt) <> 0 Then
                        amtitm = Dv(i)("Amount") + ((Dv(i)("Amount") * dbltotothamt) / (totalamt)) + amttottax
                        amtoth = ((Dv(i)("Amount") * dbltotothamt) / (totalamt))
                    End If
                End If

                STRDATA = dbac.fn_concat("SaleDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                'STRDATA &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSalesID, 1) ' SESSION_VICKY - 17-Sep-2024
                STRDATA &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1) ' SESSION_VICKY - 17-Sep-2024
                'Nathan Changes for 7-Oct-2008
                'Dim strDetID() As String = Dv(i)("Item_Detailid_ID").ToString.Split(",")
                Dim strDetID As String = Dv(i)("Item_Detailid_ID")

                'Rate & Item Discount & Customer Discount Checking

                If intAgainst = 1 Then

                    If Dv(i)("FixedRate") = 0 Then
                        strError &= Dv(i)("PartNumber") & " - Fixed Rate Should be >0" & Chr(13)
                    End If
                    If CDbl(Dv(i)("IDisPer")) > 0 And CDbl(Dv(i)("CDisPer")) > 0 Then
                        strError &= Dv(i)("PartNumber") & " - Give any one discount" & Chr(13)
                    End If

                    If Dv(i)("isService") = 0 Then
                        If CDbl(Dv(i)("FixedRate")) <= CDbl(dsCostPrice.Tables("CostRate" & CStr(i)).Rows(0)("CostPrice")) Then
                            strResult &= Dv(i)("PartNumber") & " - Fixed Rate Should be > Cost Price ( " & dsCostPrice.Tables("CostRate" & CStr(i)).Rows(0)("CostPrice") & " )" & Chr(13)
                        End If
                    End If

                ElseIf intAgainst = 2 Then

                    If Dv(i)("FixedRate") = 0 Then
                        strError &= "So No - " & Dv(i)("NO") & " - " & Dv(i)("Item_DetailId") & " - Fixed Rate  Should be >0" & Chr(13)
                    End If
                    If CDbl(Dv(i)("IDisPer")) > 0 And CDbl(Dv(i)("CDisPer")) > 0 Then
                        strError &= "So No - " & Dv(i)("NO") & " - " & Dv(i)("Item_DetailId") & " - Give any one discount" & Chr(13)
                    End If
                    If Dv(i)("isService") = 0 Then
                        If CDbl(Dv(i)("FixedRate")) <= CDbl(dsCostPrice.Tables("CostRate" & CStr(i)).Rows(0)("CostPrice")) Then
                            strResult &= "So No - " & Dv(i)("NO") & " - " & Dv(i)("Item_DetailId") & "  - Fixed Rate Should be > Cost Price ( " & dsCostPrice.Tables("CostRate" & CStr(i)).Rows(0)("CostPrice") & " )" & Chr(13)
                        End If
                    End If
                ElseIf intAgainst = 3 Then

                    If Dv(i)("FixedRate") = 0 Then
                        strError &= "DC Sales No - " & Dv(i)("NO") & " - " & Dv(i)("Item_DetailId") & " - Fixed Rate Should be >0" & Chr(13)
                    End If
                    If CDbl(Dv(i)("IDisPer")) > 0 And CDbl(Dv(i)("CDisPer")) > 0 Then
                        strError &= "DC Sales No - " & Dv(i)("NO") & " - " & Dv(i)("Item_DetailId") & " - Give any one discount" & Chr(13)
                    End If
                    If Dv(i)("isService") = 0 Then
                        If CDbl(Dv(i)("FixedRate")) <= CDbl(dsCostPrice.Tables("CostRate" & CStr(i)).Rows(0)("CostPrice")) Then
                            strResult &= "DC Sales No - " & Dv(i)("NO") & " - " & Dv(i)("Item_DetailId") & " - Fixed Rate Should be > Cost Price ( " & dsCostPrice.Tables("CostRate" & CStr(i)).Rows(0)("CostPrice") & " )" & Chr(13)
                        End If
                    End If
                ElseIf intAgainst = 4 Then

                    If Dv(i)("FixedRate") = 0 Then
                        strError &= "Job No - " & Dv(i)("NO") & " - " & Dv(i)("Item_DetailId") & " - Fixed Rate Should be >0" & Chr(13)
                    End If
                    If CDbl(Dv(i)("IDisPer")) > 0 And CDbl(Dv(i)("CDisPer")) > 0 Then
                        strError &= "Job No - " & Dv(i)("NO") & " - " & Dv(i)("Item_DetailId") & " - Give any one discount" & Chr(13)
                    End If
                    If Dv(i)("isService") = 0 Then
                        If CDbl(Dv(i)("FixedRate")) <= CDbl(dsCostPrice.Tables("CostRate" & CStr(i)).Rows(0)("CostPrice")) Then
                            strResult &= "Job No - " & Dv(i)("NO") & " - " & Dv(i)("Item_DetailId") & " - Fixed Rate Should be > Cost Price ( " & dsCostPrice.Tables("CostRate" & CStr(i)).Rows(0)("CostPrice") & " )" & Chr(13)
                        End If
                    End If
                End If



                Select Case intAgainst

                    Case 1
                        STRDATA &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleDeliveryID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleDeliveryDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("JobSparesID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                    Case 2
                        STRDATA &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(i)("ID"), 1)
                        STRDATA &= dbac.fn_concat("SaleOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDetID, 1)
                        STRDATA &= dbac.fn_concat("SaleDeliveryID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleDeliveryDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("JobSparesID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)

                    Case 3
                        STRDATA &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleDeliveryID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(i)("ID"), 1)
                        STRDATA &= dbac.fn_concat("SaleDeliveryDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDetID, 1)
                        STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("JobSparesID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                    Case 4
                        STRDATA &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleDeliveryID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleDeliveryDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(i)("ID"), 1)
                        STRDATA &= dbac.fn_concat("JobSparesID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDetID, 1)


                End Select

                STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(i)("ItemId"), 1)
                STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(i)("TaxID"), 1)
                STRDATA &= dbac.fn_concat("FixedRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("FixedRate"), 1)
                STRDATA &= dbac.fn_concat("ItemRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("Rate"), 1)
                STRDATA &= dbac.fn_concat("ItemDiscount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("IDisPer"), 1)
                STRDATA &= dbac.fn_concat("CustomerDiscount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("CDisPer"), 1)
                STRDATA &= dbac.fn_concat("SaleRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("SaleRate"), 1)
                STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("Qty"), 1)
                STRDATA &= dbac.fn_concat("Amount_Item", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("Amount"), 1)
                If intVat = 1 Or intGST = 1 Then
                    If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                        STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, ((Dv(i)("SaleRate") * Dv(i)("Qty")) / 100) * Dv(i)("TaxPercent"), 1)
                    Else
                        STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 1)
                    End If
                Else
                    STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, ((Dv(i)("SaleRate") * Dv(i)("Qty")) / 100) * Dvaq(0)("%"), 1)
                End If
                STRDATA &= dbac.fn_concat("Amount_Other", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amtoth, 1)
                STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amtitm, 1)
                STRDATA &= dbac.fn_concat("Quantity_Returned", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 1)
                STRDATA &= dbac.fn_concat("RateType", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Dv(i)("RateType"), 1)
                STRDATA &= dbac.fn_concat("CostPrice", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dsCostPrice.Tables("CostRate" & CStr(i)).Rows(0)("CostPrice"), 1)
                STRDATA &= dbac.fn_concat("Packing", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, IIf(IsDBNull(Dv(i)("PKG")), 0, Dv(i)("PKG")), 1)
                STRDATA &= dbac.fn_concat("ItemDescription", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, IIf(IsDBNull(Dv(i)("ItemDescription")), "", Dv(i)("ItemDescription")), 1)
                STRDATA &= dbac.fn_concat("CommodityID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(i)("CommodityID"), 0)

                '<-- SESSION_VICKY - 17-Sep-2024
                ardata.Add(STRDATA)
                arsql.Add("SP_00482_IU_txSales")

                'strDBResult = dbac.fn_sp_ExecuteScalar("SP_00482_IU_txSales", STRDATA)
                'intSalesDetailID = Val(strDBResult)
                ' SESSION_VICKY - 17-Sep-2024 -->

                Dim dQty As Double
                dQty = Dv(i)("Qty")
                If intAgainst = 1 Or intAgainst = 2 Then


                    If drSno.Length > 0 Then
                        Dim dSerialQty As Double = 0
                        strDetData = ""
                        If intAgainst = 1 Then
                            For intj = 0 To drSno.Length - 1
                                If Dv(i)("ItemId") = drSno(intj)("ItemID") Then
                                    strDetData = dbac.fn_concat("VoucherSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(intj)("VoucherSerialID"), 1)
                                    'strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSalesID, 1) ' SESSION_VICKY - 17-Sep-2024
                                    strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1) ' SESSION_VICKY - 17-Sep-2024
                                    'strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSalesDetailID, 1) ' SESSION_VICKY - 17-Sep-2024
                                    strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "Detautonumid", 1) ' SESSION_VICKY - 17-Sep-2024
                                    strDetData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intj)("ItemID"), 1)
                                    strDetData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drSno(intj)("SerialNo"), 1)
                                    strDetData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("Quantity"), 1)
                                    strDetData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.INVOICE, 1)
                                    strDetData &= dbac.fn_concat("EHSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("EHSerialID"), 1)
                                    strDetData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                    strDetData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Val(StockPointID), 0)
                                    dSerialQty = dSerialQty + drSno(intj)("Quantity")

                                    '< SESSION_VICKY - 17-Sep-2024
                                    ardataDET.Add(strDetData)
                                    arsqlDET.Add("SP_02506_IU_InvoiceSno")
                                    'strDBResult = dbac.fn_sp_ExecuteScalar("SP_02506_IU_InvoiceSno", strDetData)
                                    'strResult = dbac.fn_sp_ExecuteScalar("SP_02508_IU_InvoiceSNo", strDetData)
                                    ' SESSION_VICKY - 17-Sep-2024 -->
                                End If
                            Next
                        ElseIf intAgainst = 2 Then
                            For intj = 0 To drSno.Length - 1
                                If strDetID = drSno(intj)("VoucherDetailID") And Dv(i)("ItemId") = drSno(intj)("ItemID") Then
                                    strDetData = dbac.fn_concat("VoucherSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(intj)("VoucherSerialID"), 1)
                                    'strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSalesID, 1) ' SESSION_VICKY - 17-Sep-2024
                                    strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1) ' SESSION_VICKY - 17-Sep-2024
                                    'strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSalesDetailID, 1) ' SESSION_VICKY - 17-Sep-2024
                                    strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "Detautonumid", 1) ' SESSION_VICKY - 17-Sep-2024
                                    strDetData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intj)("ItemID"), 1)
                                    strDetData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drSno(intj)("SerialNo"), 1)
                                    strDetData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("Quantity"), 1)
                                    strDetData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.INVOICE, 1)
                                    strDetData &= dbac.fn_concat("EHSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("EHSerialID"), 1)
                                    strDetData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                    strDetData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Val(StockPointID), 0)
                                    dSerialQty = dSerialQty + drSno(intj)("Quantity")

                                    '< SESSION_VICKY - 17-Sep-2024
                                    ardataDET.Add(strDetData)
                                    arsqlDET.Add("SP_02506_IU_InvoiceSno")
                                    'strDBResult = dbac.fn_sp_ExecuteScalar("SP_02506_IU_InvoiceSno", strDetData)
                                    'strResult = dbac.fn_sp_ExecuteScalar("SP_02508_IU_InvoiceSNo", strDetData)
                                    ' SESSION_VICKY - 17-Sep-2024 -->
                                    

                                End If
                            Next
                        End If

                        If (dQty <> dSerialQty And Val(Dv(i)("SerialNoType")) <> 3 And Val(Dv(i)("SerialNoType")) <> 0) Then
                            strretval = "Serial No Qty does not match for " & CStr(Dv(i)("PartNumber")) & "."
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.INVOICE, "", "", 1, strretval)
                            dbac.RollbackDBTransaction()
                            Return strretval
                        End If
                    End If
                End If




                'Update SaleID to Job table Ramakrishnan 05-Feb-2011
                If intAgainst = 4 Then
                    STRDATA = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CInt(Dv(i)("ID")), 1)
                    'STRDATA &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSalesID, 0) ' SESSION_VICKY - 17-Sep-2024
                    STRDATA &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 0) ' SESSION_VICKY - 17-Sep-2024

                    '<-- SESSION_VICKY - 17-Sep-2024
                    ardata.Add(STRDATA)
                    arsql.Add("USP_10904_U_UpdateSaleID")
                    'strDBResult = dbac.fn_sp_ExecuteScalar("USP_10904_U_UpdateSaleID", STRDATA)
                    ' SESSION_VICKY - 17-Sep-2024 -->
                End If
            Next

            If (Session("isSupervisor") = False) Then
                strError = strError + strResult
            End If
            If strError <> "" Then
                dbac.RollbackDBTransaction()
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.INVOICE, "", "", 1, strError)
                Return strError
            End If


            If (Not dttax Is Nothing) Then
                For i = 0 To dttax.Rows.Count - 1
                    STRDATA = dbac.fn_concat("SaleTaxID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                    'STRDATA &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSalesID, 1) ' SESSION_VICKY - 17-Sep-2024
                    STRDATA &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1) ' SESSION_VICKY - 17-Sep-2024
                    STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dttax.Rows(i)("TaxID"), 1)
                    STRDATA &= dbac.fn_concat("Percent", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dttax.Rows(i)("%"), 1)
                    STRDATA &= dbac.fn_concat("Value", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dttax.Rows(i)("Ass.Value"), 1)
                    STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dttax.Rows(i)("Amount"), 1)
                    STRDATA &= dbac.fn_concat("TaxTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dttax.Rows(i)("TaxTypeID"), 0)

                    '<-- SESSION_VICKY - 17-Sep-2024
                    ardata.Add(STRDATA)
                    arsql.Add("SP_00484_IU_txSales_Tax")
                    'strDBResult = dbac.fn_sp_ExecuteScalar("SP_00484_IU_txSales_Tax", STRDATA)
                    ' SESSION_VICKY - 17-Sep-2024 -->
                Next
            End If


            If intAgainst = 4 Then


                Dim DTLC As DataTable = CType(HttpContext.Current.Session("InvLabChg" & "_" & Guidid), DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                Dim DRLC() As DataRow
                If DTLC.Rows.Count > 0 Then
                    DRLC = DTLC.Select("SaleServiceDetailID=0 AND ICURRENT_AMD<>'X'")


                    For i = 0 To DRLC.Length - 1
                        STRDATA = dbac.fn_concat("SaleServiceDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                        'STRDATA &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSalesID, 1) ' SESSION_VICKY - 17-Sep-2024
                        STRDATA &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1) ' SESSION_VICKY - 17-Sep-2024
                        STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, DRLC(i)("JobID"), 1)
                        STRDATA &= dbac.fn_concat("JobServiceID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, DRLC(i)("JobServiceID"), 1)
                        STRDATA &= dbac.fn_concat("Description", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, DRLC(i)("Description"), 1)
                        STRDATA &= dbac.fn_concat("Amount_Item", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DRLC(i)("Amount_Item"), 1)
                        STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DRLC(i)("Amount_Tax"), 1)
                        STRDATA &= dbac.fn_concat("SwachhB_Cess_Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DRLC(i)("SwachhB_Cess_Amount"), 1)
                        STRDATA &= dbac.fn_concat("Krishi_Kalyan_Cess_Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DRLC(i)("Krishi_Kalyan_Cess_Amount"), 1)
                        STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DRLC(i)("Amount"), 0)

                        '<-- SESSION_VICKY - 17-Sep-2024
                        ardata.Add(STRDATA)
                        arsql.Add("SP_00501_ID_txSales_Service")
                        'strDBResult = dbac.fn_sp_ExecuteScalar("SP_00501_ID_txSales_Service", STRDATA)
                        ' SESSION_VICKY - 17-Sep-2024 -->

                        'Update SaleID to Job table Ramakrishnan 05-Feb-2011
                        STRDATA = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, DRLC(i)("JobID"), 1)
                        'STRDATA &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSalesID, 0) ' SESSION_VICKY - 17-Sep-2024
                        STRDATA &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 0) ' SESSION_VICKY - 17-Sep-2024

                        '<-- SESSION_VICKY - 17-Sep-2024
                        ardata.Add(STRDATA)
                        arsql.Add("USP_10904_U_UpdateSaleID")
                        'strDBResult = dbac.fn_sp_ExecuteScalar("USP_10904_U_UpdateSaleID", STRDATA)
                        ' SESSION_VICKY - 17-Sep-2024 -->

                    Next
                End If
            ElseIf intAgainst = 1 Or intAgainst = 5 Then
                Dim DTLC As DataTable = CType(HttpContext.Current.Session("InvLabChg" & "_" & Guidid), DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                Dim DRLC() As DataRow
                If DTLC.Rows.Count > 0 Then
                    DRLC = DTLC.Select("SaleServiceDetailID=0 AND ICURRENT_AMD<>'X'")


                    For i = 0 To DRLC.Length - 1
                        STRDATA = dbac.fn_concat("SaleServiceDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                        'STRDATA &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSalesID, 1) ' SESSION_VICKY - 17-Sep-2024
                        STRDATA &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1) ' SESSION_VICKY - 17-Sep-2024
                        STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("JobServiceID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("Description", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, DRLC(i)("Description"), 1)
                        STRDATA &= dbac.fn_concat("Amount_Item", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DRLC(i)("Amount_Item"), 1)
                        STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DRLC(i)("Amount_Tax"), 1)
                        STRDATA &= dbac.fn_concat("SwachhB_Cess_Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DRLC(i)("SwachhB_Cess_Amount"), 1)
                        STRDATA &= dbac.fn_concat("Krishi_Kalyan_Cess_Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DRLC(i)("Krishi_Kalyan_Cess_Amount"), 1)
                        STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DRLC(i)("Amount"), 0)

                        '<-- SESSION_VICKY - 17-Sep-2024
                        ardata.Add(STRDATA)
                        arsql.Add("SP_00501_ID_txSales_Service")
                        'strDBResult = dbac.fn_sp_ExecuteScalar("SP_00501_ID_txSales_Service", STRDATA)
                        ' SESSION_VICKY - 17-Sep-2024 -->

                    Next
                End If
            End If


            Dim dtCollectionPlan As New DataTable
            dtCollectionPlan = HttpContext.Current.Session("dtCollectionPlan" & "_" & Guidid) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            If Not dtCollectionPlan Is Nothing Then
                If dtCollectionPlan.Rows.Count > 0 Then
                    For rowi As Integer = 0 To dtCollectionPlan.Rows.Count - 1
                        strparam = ""
                        If dtCollectionPlan.Rows(rowi)("Mode") = "I" Then
                            'strparam &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSalesID, 1) ' SESSION_VICKY - 17-Sep-2024
                            strparam &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1) ' SESSION_VICKY - 17-Sep-2024
                            strparam &= dbac.fn_concat("CollectionPlanID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtCollectionPlan.Rows(rowi)("CollectionPlanID"), 1)
                            strparam &= dbac.fn_concat("CollectionType", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtCollectionPlan.Rows(rowi)("CollectionType"), 1)
                            strparam &= dbac.fn_concat("DueDate", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dtCollectionPlan.Rows(rowi)("DueDate"), 1)
                            strparam &= dbac.fn_concat("Percent", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, IIf(IsDBNull(dtCollectionPlan.Rows(rowi)("CollectionPercent")), "", dtCollectionPlan.Rows(rowi)("CollectionPercent")), 1)
                            strparam &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dtCollectionPlan.Rows(rowi)("Amount"), 0)

                            '<-- SESSION_VICKY - 17-Sep-2024
                            ardata.Add(strparam)
                            arsql.Add("USP_10069_I_txSales_CollectionPlan")
                            'strDBResult = dbac.fn_sp_ExecuteScalar("USP_10069_I_txSales_CollectionPlan", strparam)
                        End If
                        'If Not Val(strDBResult) > 0 Then
                        '    dbac.RollbackDBTransaction()
                        '    Return strDBResult
                        'End If
                        ' SESSION_VICKY - 17-Sep-2024 -->
                    Next
                End If
            End If

            If totalqty <= 0 Then
                If totalSeramt <= 0 Then
                    strretval = "Caution: It seems you have double clicked, here after kindly click once."
                End If
            End If
            If strretval <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.INVOICE, "", "", 1, strretval)
                dbac.RollbackDBTransaction()
                Return strretval
            End If




            'ProformaInvoice RaiseInvoice
            If strProformaInvoiceID = "" Then
                strProformaInvoiceID = "0"
            End If
            If CInt(strProformaInvoiceID) > 0 Then
                STRDATA = dbac.fn_concat("ProformaInvoiceID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strProformaInvoiceID, 0)

                '<-- SESSION_VICKY - 17-Sep-2024
                ardata.Add(STRDATA)
                arsql.Add("USP_10104_s_PInvnoRaise")
                'strDBResult = dbac.fn_sp_ExecuteScalar("USP_10104_s_PInvnoRaise", STRDATA)
                ' SESSION_VICKY - 17-Sep-2024 -->
            End If

            'FA_Voucher 
            '<-- SESSION_VICKY - 17-Sep-2024
            'STRDATA = dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSalesID, 0) 'SESSION_VICKY - 17-Sep-2024
            STRDATA = dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 0) 'SESSION_VICKY - 17-Sep-2024
            ardata.Add(STRDATA)
            arsql.Add("SP_01402_RaiseFA_Sales")
            'strDBResult = dbac.fn_sp_ExecuteScalar("SP_01402_RaiseFA_Sales", STRDATA)

            'update Categoryid for tmSales
            'strCategoryId = dbac.fn_sp_ExecuteScalar("SP_U_tmSales", dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intSalesID, 0)) 'SESSION_VICKY - 17-Sep-2024
            STRDATA = dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "autonumid", 0) 'SESSION_VICKY - 17-Sep-2024
            ardata.Add(STRDATA)
            arsql.Add("SP_U_tmSales")

            'strDBResult &= dbac.fn_InsMasDet_RetAutos(arsql, ardata)
            strResult1 = dbac.fn_InsMasDet_RetAutos11MDD_Session(arsql, arsqlDET, ardata, ardataDET, "Invoice", dtSnoSummary)
            Dim strTraIDNOSplit() As String = strResult1.Split(":")
            '<-- SESSION_VICKY - 17-Sep-2024

            If strResult1.IndexOf(":") >= 1 Then
                dbac.CommitDBTransaction()

                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.INVOICE, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
                sb_SessClear()
                strResult1 = strTraIDNOSplit(0) & ":" & strTraIDNOSplit(1) 'SESSION_VICKY - 17-Sep-2024
            Else
                dbac.RollbackDBTransaction()
                Return strResult1
            End If

            If strResult <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.INVOICE, "", "", 1, strResult)
            End If

            Return strResult1 & ":" & strResult

        Catch ex As Exception
            dbac.RollbackDBTransaction()
            Return ex.Message
        End Try
    End Function
    Public Function CheckStockOverAll(ByVal strVoucherID As String, ByVal strStockPointID As String, ByVal strDate As String, ByVal strAgainst As String) As String
        Try
            Dim dt As DataTable
            Dim ds As New System.Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList
            Dim strparam As String = ""
            Dim Dvaq() As Data.DataRow
            Dim intCnt As Integer
            Dim strMessage As String = ""
            Dim strdata As String = ""
            strMessage = ""
            dt = CType(HttpContext.Current.Session("SessSI" & "_" & Guidid), DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            '  Threading.Thread.Sleep(3000)
            'Insert Mode Stock Checking 
            Dvaq = dbac.fn_UpdateDetail_Dt_DX(dt)

            'Over all Stock Checking  - WithOut Date(Current Stock)

            For intCnt = 0 To Dvaq.Length - 1
                If (Dvaq(intCnt)("isService") = 0) Then
                    strdata = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                    strdata &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 1)
                    strdata &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                    strdata &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                    strdata &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                    strdata &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intCnt)("ItemId"), 1)
                    strdata &= dbac.fn_concat("VoucherModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                    strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.INVOICE, 0)

                    astrData.Add(strdata)
                    astrSql.Add("sp_00841_S_Stock")
                    astrNme.Add("stockWithOut" & CStr(intCnt))
                End If
            Next

            'AsOn Date Stock Checking  - With Date(Current Stock)
            For intCnt = 0 To Dvaq.Length - 1
                If (Dvaq(intCnt)("isService") = 0) Then
                    strdata = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                    strdata &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 1)
                    strdata &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, strDate, 1)
                    strdata &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                    strdata &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                    strdata &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intCnt)("ItemId"), 1)
                    strdata &= dbac.fn_concat("VoucherModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                    strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.INVOICE, 0)

                    astrData.Add(strdata)
                    astrSql.Add("sp_00841_S_Stock")
                    astrNme.Add("stockWith" & CStr(intCnt))
                End If
            Next
            If (astrSql.Count > 0) Then
                ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                If Not ds Is Nothing Then
                    strMessage = ""
                    'Over All Stock Checking
                    If CDate(strDate) <> CDate(dbac.fn_LocalDt(HttpContext.Current.Session("offset"))) Then
                        For intCnt = 0 To Dvaq.Length - 1

                            If Dvaq(intCnt)("isservice") = 0 Then

                                If strAgainst = 2 Then

                                    If ds.Tables("stockWithOut" & CStr(intCnt)).Rows.Count > 0 Then
                                        If CDbl(ds.Tables("stockWithOut" & CStr(intCnt)).Rows(0)("Stock")) = 0 Then
                                            strMessage &= "SONO - " & Dvaq(intCnt)("NO") & " - " & Dvaq(intCnt)("Item_DetailId") & " - Stock Not Available " & Chr(13)
                                        ElseIf CDbl(Dvaq(intCnt)("Qty")) > ds.Tables("stockWithOut" & CStr(intCnt)).Rows(0)("Stock") Then
                                            strMessage &= "SONO - " & Dvaq(intCnt)("NO") & " - " & Dvaq(intCnt)("Item_DetailId") & " - Qty Should be < =" & ds.Tables("stockWithOut" & CStr(intCnt)).Rows(0)("Stock") & "(Current Stock)" & Chr(13)
                                        End If
                                    Else
                                        strMessage &= "SONO - " & Dvaq(intCnt)("NO") & " - " & Dvaq(intCnt)("Item_DetailId") & " - Stock Not Available " & Chr(13)
                                    End If

                                ElseIf strAgainst = 1 Then

                                    If ds.Tables("stockWithOut" & CStr(intCnt)).Rows.Count > 0 Then
                                        If CDbl(ds.Tables("stockWithOut" & CStr(intCnt)).Rows(0)("Stock")) = 0 Then
                                            strMessage &= Dvaq(intCnt)("PartNumber") & " - Stock Not Available " & Chr(13)
                                        ElseIf CDbl(Dvaq(intCnt)("Qty")) > ds.Tables("stockWithOut" & CStr(intCnt)).Rows(0)("Stock") Then
                                            strMessage &= Dvaq(intCnt)("PartNumber") & " - Qty Should be < =" & ds.Tables("stockWithOut" & CStr(intCnt)).Rows(0)("Stock") & "(Current Stock)" & Chr(13)
                                        End If
                                    Else
                                        strMessage &= Dvaq(intCnt)("PartNumber") & " - Stock Not Available " & Chr(13)
                                    End If

                                End If
                            End If
                        Next

                        If strMessage <> "" Then
                            Return strMessage
                        End If
                    End If

                    'Date wise Stock Checking
                    For intCnt = 0 To Dvaq.Length - 1
                        If (Dvaq(intCnt)("isservice") = 0) Then
                            If strAgainst = 2 Then

                                If ds.Tables("stockWith" & CStr(intCnt)).Rows.Count > 0 Then
                                    If CDbl(Dvaq(intCnt)("Qty")) > ds.Tables("stockWith" & CStr(intCnt)).Rows(0)("Stock") Then
                                        strMessage &= "SONO - " & Dvaq(intCnt)("NO") & " - " & Dvaq(intCnt)("Item_DetailId") & " - No Stock Available as on " & strDate & "(Overall Stock = " & ds.Tables("stockWithOut" & CStr(intCnt)).Rows(0)("Stock") & ")" & Chr(13)
                                    End If
                                Else
                                    strMessage &= "SONO - " & Dvaq(intCnt)("NO") & " - " & Dvaq(intCnt)("Item_DetailId") & " - No Stock Available as on " & strDate & Chr(13)
                                End If

                            ElseIf strAgainst = 1 Then

                                If ds.Tables("stockWith" & CStr(intCnt)).Rows.Count > 0 Then
                                    If CDbl(Dvaq(intCnt)("Qty")) > ds.Tables("stockWith" & CStr(intCnt)).Rows(0)("Stock") Then
                                        strMessage &= Dvaq(intCnt)("PartNumber") & " - No Stock Available as on " & strDate & "(Overall Stock = " & ds.Tables("stockWithOut" & CStr(intCnt)).Rows(0)("Stock") & ")" & Chr(13)
                                    End If
                                Else
                                    strMessage &= Dvaq(intCnt)("PartNumber") & " - No Stock Available as on " & strDate & Chr(13)
                                End If
                            End If
                        End If
                    Next

                    If strMessage <> "" Then
                        Return strMessage
                    End If

                End If
            End If

            Return strMessage

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        sb_SessClear()
        Return ""
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Dim strResult As String
        Dim ardata As New ArrayList
        Dim arsql As New ArrayList
        Dim strReturn As String
        Dim strTraNo() As String = strparam.Split("^")
        strparam = strTraNo(0)
        Guidid = strTraNo(2) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
        Dim strparamdel As String
        Dim inti As Integer
        Dim strTraID As String = dbac.fn_StrRetVal(strparam, "SaleID")
        Try

            dbac.OpenDatabase()
            dbac.BeginDBTransaction()

            If Not HttpContext.Current.Session("DT_InvoiceSNoSummary" & "_" & Guidid) Is Nothing Then ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                Dim drSerialDelete() As DataRow
                Dim dtSerialDelete As DataTable = CType(HttpContext.Current.Session("DT_InvoiceSNoSummary" & "_" & Guidid), DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                drSerialDelete = dbac.fn_UpdateDetail_Dt_X(dtSerialDelete)
                For inti = 0 To drSerialDelete.Length - 1
                    If drSerialDelete(inti)("HSerialID") > 0 Then
                        strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSerialDelete(inti)("HSerialID"), 1)
                        strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txSales_SerialNos", 0)
                        strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel)
                        If Not String.IsNullOrEmpty(strResult) Then
                            If strResult.Contains("already deleted") Then
                                Return strResult
                            End If
                        End If
                    End If
                Next
            End If
            If Val(strResult) > 0 Or strResult Is Nothing Then
                dbac.CommitDBTransaction()
                ardata.Add(strparam)
                arsql.Add("SP_00491_D_Sales")
                strReturn = dbac.fn_sp_Execute_Del(arsql, ardata)
                If strReturn = "1" And strReturn <> "-1" Then
                    dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.INVOICE, strTraID, strTraNo(1), 3)
                    sb_SessClear()
                End If
            Else
                dbac.RollbackDBTransaction()
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.INVOICE, strTraID, strTraNo(1), 3, strResult)
                Return strResult
            End If
            Return strReturn
        Catch ex As Exception
            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.INVOICE, strTraID, strTraNo(1), 3, ex.Message)
            dbac.RollbackDBTransaction()
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Dim strretval As String = ""
        Dim dt As System.Data.DataTable
        Dim dsForm17 As New DataSet
        Dim STRDATA As String, ardata As New ArrayList, ardataDET As New ArrayList
        Dim arsql As New ArrayList
        Dim arsqlDET As New ArrayList
        Dim strCustomerID As String = "0"
        Dim strProformaInvoiceID As String = "0"

        Dim dblOtherTaxValue As Double = 0
        Dim dblTaxOtherCharge As Double = 0

        Dim strResult1 As String
        Dim intSalesID As Integer
        Dim intSalesDetailID As Integer
        Dim strSalesNoID As String
        Dim strDBResult As String = ""
        Dim drSno() As DataRow
        Dim dtSnoSummary As DataTable
        Dim strErrMsgSerialNo As String = ""
        Dim strDetData As String = ""
        Dim strCategoryId As String = ""

        Dim intGSTBillType As Integer
        Dim subtot As Decimal

        Dim strJobParam As String
        Dim strECancelResult As String


        Try
            If strparam = "" Then
                Return ""
            End If
            Dim qtysplit() As String = strparam.Split("^")
            strparam = qtysplit(0)
            Guidid = qtysplit(3) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            IsOnlineSalesOrder = dbac.fn_StrRetVal(strparam, "SaleType")
            strCustomerID = dbac.fn_StrRetVal(strparam, "CustomerID")
            strProformaInvoiceID = dbac.fn_StrRetVal(strparam, "ProformaInvoiceID")
            intGSTBillType = dbac.fn_StrRetVal(strparam, "GStBillType")

            dt = CType(HttpContext.Current.Session("SessSI" & "_" & Guidid), System.Data.DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            Dim Dvaq() As Data.DataRow
            Dvaq = dbac.fn_UpdateDetail_Dt_DX(dt)
            Dim strTraID As String = dbac.fn_StrRetVal(strparam, "SaleID")

             Dim EInvCancelled As String = dbac.fn_StrRetVal(strparam, "Cancelled")

            Dim strparamdel As String
            Dim inti As Int16
            Dim strsplit As String()

            strsplit = strparam.Split("~")

            If IsOnlineSalesOrder = 2 Then
                Dim strCData As String
                Dim dsC As New DataSet

                strCData = dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strCustomerID, 0)
                dsC = dbac.fn_sp_DataSetTblNm("USP_10103_s_CustomerCreApp", strCData, "CustApp")
                If Not dsC Is Nothing Then
                    If dsC.Tables("CustApp").Rows.Count > 0 Then
                    Else
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.INVOICE, strTraID, qtysplit(2), 2, "This Customer not approval for Credit Invoice")
                        Return "This Customer not approval for Credit Invoice"
                    End If
                Else
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.INVOICE, strTraID, qtysplit(2), 2, "This Customer not approval for Credit Invoice")
                    Return "This Customer not approval for Credit Invoice"
                End If
            End If

            Dim intIndex As Integer
            Dim arCdata As New ArrayList
            Dim arCsql As New ArrayList
            Dim arCTName As New ArrayList
            Dim dsStock As New DataSet
            Dim dsCostPrice As New DataSet
            Dim StockPointID As String = dbac.fn_StrRetVal(strparam, "StockPointID")
            Dim strVoucherID As String = dbac.fn_StrRetVal(strparam, "SaleID")
            Dim dvCostPrice() As DataRow
            dvCostPrice = dbac.fn_UpdateDetail_Dt_DX(dt)
            For intIndex = 0 To dvCostPrice.Length - 1
                'If dvCostPrice(intIndex)("isservice") = 0 Then
                STRDATA = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("branchid"), 1)
                STRDATA &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, StockPointID, 1)
                STRDATA &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                STRDATA &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("FinYear"), 1)
                STRDATA &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                STRDATA &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvCostPrice(intIndex)("ItemID"), 1)
                STRDATA &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                STRDATA &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.INVOICE, 1)
                STRDATA &= dbac.fn_concat("Optional_Voucher", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)

                arCdata.Add(STRDATA)
                arCsql.Add("sp_00841_S_Stock")
                arCTName.Add("stock" & CStr(intIndex))
                'End If
            Next

            dsStock = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)

            For intIndex = 0 To dvCostPrice.Length - 1
                'If dvCostPrice(intIndex)("isservice") = 0 Then
                STRDATA = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
                STRDATA &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, StockPointID, 1)
                STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvCostPrice(intIndex)("ItemId"), 1)
                STRDATA &= dbac.fn_concat("SalQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dvCostPrice(intIndex)("Qty"), 1)
                If dsStock.Tables("stock" & CStr(intIndex)).Rows.Count > 0 Then
                    STRDATA &= dbac.fn_concat("StockQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dsStock.Tables("stock" & CStr(intIndex)).Rows(0)("Stock"), 0)
                Else
                    STRDATA &= dbac.fn_concat("StockQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 0)
                End If

                arCdata.Add(STRDATA)
                arCsql.Add("SP_10262_S_CostPriceValue")
                arCTName.Add("CostRate" & CStr(intIndex))
                'End If
            Next
            dsCostPrice = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)

            Dim dttax As System.Data.DataTable
            Dim i As Int16
            Dim j As Integer
            Dim totalqty As Double = 0
            Dim totalamt As Double = 0
            Dim totaltaxamt As Double = 0
            Dim intVat As Integer
            Dim intGST As Integer

            Dim astrVat() As String = strparam.Split("~")
            Dim astrVat2() As String = astrVat(9).Split("$")
            intVat = CInt(astrVat2(2))
            intGST = dbac.fn_StrRetVal(strparam, "isGST")

            Dim intAgainst As Integer

            Dim astrAgainst() As String = strparam.Split("~")
            Dim astrAgainst2() As String = astrVat(8).Split("$")
            intAgainst = CInt(astrAgainst2(2))

            Dim astrDate() As String = astrVat(4).Split("$")
            Dim strDate As String = astrDate(2)

            Dim strStockPointID() As String = astrVat(12).Split("$")
            Dim lngStockPointID As Long
            If intAgainst = 1 Or intAgainst = 2 Then
                lngStockPointID = CLng(strStockPointID(2))
            Else
                lngStockPointID = 0
            End If
            'Customer Form17 Checking.

            'Dim strCustomerID As String = dbac.fn_StrRetVal(strparam, "CustomerID")
            Dim strForm17 As Integer = dbac.fn_StrRetVal(strparam, "Form17")
            STRDATA = dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strCustomerID, 1)
            STRDATA &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            STRDATA &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strDate, 0)
            dsForm17 = dbac.fn_sp_DataSetTblNm("SP_02211_S_CustomersBranchForm17", STRDATA, "TabForm17")

            If dsForm17.Tables("TabForm17").Rows.Count > 0 Then
                If strForm17 <> CInt(dsForm17.Tables("TabForm17").Rows(0)("AppliedForm")) Then
                    If CDate(dsForm17.Tables("TabForm17").Rows(0)("Form17_AppliedForm")) > CDate(strDate) Then
                        'Return "Form17 is not Applicable for this Date : " & strDate & ". Form17 Applicable from date is " & dsForm17.Tables("TabForm17").Rows(0)("Form17_AppliedForm") & ". If you want to change the date delete and reraise Invoice."
                        strError = "Form17 is not Applicable for this Date : " & strDate & ". Form17 Applicable from date is " & dsForm17.Tables("TabForm17").Rows(0)("Form17_AppliedForm") & ". If you want to change the date delete and reraise Invoice."
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.INVOICE, strTraID, qtysplit(2), 2, strError)
                        Return strError
                    ElseIf CDate(dsForm17.Tables("TabForm17").Rows(0)("Form17_AppliedForm")) <= CDate(strDate) Then
                        'Return "Form17 is should Applicable for this Date : " & strDate & ". Form17 Applicable from date is " & dsForm17.Tables("TabForm17").Rows(0)("Form17_AppliedForm") & ". If you want to change the date delete and reraise Invoice."
                        strError = "Form17 is should Applicable for this Date : " & strDate & ". Form17 Applicable from date is " & dsForm17.Tables("TabForm17").Rows(0)("Form17_AppliedForm") & ". If you want to change the date delete and reraise Invoice."
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.INVOICE, strTraID, qtysplit(2), 2, strError)
                        Return strError
                    End If
                End If
            End If



            If intAgainst = 1 Or intAgainst = 2 Then
                dtSnoSummary = CType(HttpContext.Current.Session("DT_InvoiceSNoSummary" & "_" & Guidid), DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                drSno = dbac.fn_UpdateDetail_Dt_DX(dtSnoSummary)

                strErrMsgSerialNo = fnSerialNoHandling(intAgainst)

                If strErrMsgSerialNo <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.INVOICE, strTraID, qtysplit(2), 2, strErrMsgSerialNo)
                    Return strErrMsgSerialNo
                End If

            End If


            For j = 0 To Dvaq.Length - 1
                totalqty += Dvaq(j)("Qty")
                'totalamt += Dvaq(j)("Amount")
                If intGSTBillType <> 1 And intGSTBillType <> 3 And intGSTBillType <> 5 Then
                    totalamt += Dvaq(j)("Amount")
                End If
            Next

            Dim Dvaqt() As Data.DataRow
            Dim DvTax() As Data.DataRow


            Dim Dv() As Data.DataRow

            Dv = dbac.fn_UpdateDetail_Dt_DX(dt)


            Dim CurrentDate As String = Format(Now, "dd-MMM-yyyy")

            Dim dtother As System.Data.DataTable

            dtother = CType(HttpContext.Current.Session("DT_OthCharge" & "_" & Guidid), System.Data.DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24

            Dim intj As Integer, dbltotothamt As Double

            Dim Dvother() As Data.DataRow

            If (Not HttpContext.Current.Session("DT_OthCharge" & "_" & Guidid) Is Nothing) Then ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                Dvother = dbac.fn_UpdateDetail_Dt_DX(dtother)
                For intj = 0 To Dvother.Length - 1
                    'dbltotothamt += CDbl(Dvother(intj)("OtherAmount"))
                    Dim strTaxableID() As String = Dvother(intj)("OtherCharges_Id").ToString.Split("/")
                    If strTaxableID(1) = 1 Then
                        dblTaxOtherCharge += Format(CDbl(Dvother(intj)("OtherAmount")), "F")
                    End If
                    dbltotothamt += CDbl(Dvother(intj)("OtherAmount"))
                Next
            End If

            Dim dtlcg As System.Data.DataTable

            dtlcg = CType(HttpContext.Current.Session("InvLabChg" & "_" & Guidid), System.Data.DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            Dim totalSeramt As Decimal, totalSerTaxAmt As Decimal, totalSBCTaxAmt As Decimal, totalKKCTaxAmt As Decimal

            If (Not HttpContext.Current.Session("InvLabChg" & "_" & Guidid) Is Nothing) Then ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                Dim drlcg() As DataRow = dtlcg.Select("ICURRENT_AMD<>'X'")
                For intj = 0 To drlcg.Length - 1
                    totalSeramt += CDbl(drlcg(intj)("Amount_Item"))
                    totalSerTaxAmt += CDbl(drlcg(intj)("Amount_Tax"))
                    totalSBCTaxAmt += CDbl(drlcg(intj)("SwachhB_Cess_Amount"))
                    totalKKCTaxAmt += CDbl(drlcg(intj)("Krishi_Kalyan_Cess_Amount"))
                Next
            End If
            If Not HttpContext.Current.Session("InvTax" & "_" & Guidid) Is Nothing Then ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                dttax = CType(HttpContext.Current.Session("InvTax" & "_" & Guidid), System.Data.DataTable)
                Dvaqt = dttax.Select("ICURRENT_AMD='I' OR ICURRENT_AMD='U' OR ICURRENT_AMD='N'")
                For j = 0 To Dvaqt.Length - 1
                    If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                        totaltaxamt += Dvaqt(j)("Amount")
                    Else
                        totaltaxamt = 0
                    End If
                    If (Dvaqt(j)("TaxTypeID") <> 3) Then
                        totalamt += Dvaqt(j)("Ass.Value")
                    End If
                Next
            End If

            strparam = dbac.fn_StrReplace(strparam, "BranchID", HttpContext.Current.Session("BranchID"))
            strparam = dbac.fn_StrReplace(strparam, "TotalQuantity", totalqty)
            If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                strparam = dbac.fn_StrReplace(strparam, "TotalAmount", (totalamt - dblTaxOtherCharge))
            Else
                strparam = dbac.fn_StrReplace(strparam, "TotalAmount", (totalamt))
            End If

            strparam = dbac.fn_StrReplace(strparam, "TotalServiceAmount", Format(Math.Round(totalSeramt, 2), "F"))
            strparam = dbac.fn_StrReplace(strparam, "TotalServiceTaxAmount", Format(Math.Round(totalSerTaxAmt, 2), "F"))
            strparam = dbac.fn_StrReplace(strparam, "TotalSwachhBCessTaxAmount", Format(Math.Round(totalSBCTaxAmt, 2), "F"))
            strparam = dbac.fn_StrReplace(strparam, "TotalKrishiKalyanCessTaxAmount", Format(Math.Round(totalKKCTaxAmt, 2), "F"))
            strparam = dbac.fn_StrReplace(strparam, "TotalTaxAmount", totaltaxamt)
            If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                strparam = dbac.fn_StrReplace(strparam, "SubTotalAmount", Format(Math.Round(dbltotothamt, 2) + Math.Round(totaltaxamt, 2) + Math.Round(totalamt, 2) + Math.Round(totalSeramt, 2) + Math.Round(totalSerTaxAmt, 2) + Math.Round(totalSBCTaxAmt, 2) + Math.Round(totalKKCTaxAmt, 2) - Math.Round(dblTaxOtherCharge, 2), "F"))
                subtot = Format(Math.Round(dbltotothamt, 2) + Math.Round(totaltaxamt, 2) + Math.Round(totalamt, 2) + Math.Round(totalSeramt, 2) + Math.Round(totalSerTaxAmt, 2) + Math.Round(totalSBCTaxAmt, 2) + Math.Round(totalKKCTaxAmt, 2) - Math.Round(dblTaxOtherCharge, 2), "F")
            Else
                strparam = dbac.fn_StrReplace(strparam, "SubTotalAmount", Format(Math.Round(dbltotothamt, 2) + Math.Round(totaltaxamt, 2) + Math.Round(totalamt, 2) + Math.Round(totalSeramt, 2) + Math.Round(totalSerTaxAmt, 2) + Math.Round(totalSBCTaxAmt, 2) + Math.Round(totalKKCTaxAmt, 2), "F"))
                subtot = Format(Math.Round(dbltotothamt, 2) + Math.Round(totaltaxamt, 2) + Math.Round(totalamt, 2) + Math.Round(totalSeramt, 2) + Math.Round(totalSerTaxAmt, 2) + Math.Round(totalSBCTaxAmt, 2) + Math.Round(totalKKCTaxAmt, 2), "F")
            End If
            Dim strTot As String = CStr(subtot)
            Dim strTotSplit() As String = strTot.Split(".")
            If strTotSplit.Length > 1 Then
                If CDbl(strTotSplit(1)) >= 50 Then
                    strparam = dbac.fn_StrReplace(strparam, "RoundOff", Format(Math.Ceiling(subtot) - (subtot), "F"))
                Else
                    strparam = dbac.fn_StrReplace(strparam, "RoundOff", Format(Math.Floor(subtot) - (subtot), "F"))
                End If
            Else
                strparam = dbac.fn_StrReplace(strparam, "RoundOff", Format((subtot) - (subtot), "F"))
            End If
            strparam = dbac.fn_StrReplace(strparam, "TotalOtherAmount", dbltotothamt)

            Dim GTAmount As Double
            If strTotSplit.Length > 1 Then
                If CDbl(strTotSplit(1)) >= 50 Then
                    strparam = dbac.fn_StrReplace(strparam, "GrandTotalAmount", Format(Math.Ceiling(subtot), "F"))
                    GTAmount = Format(Math.Ceiling(subtot), "F")
                Else
                    strparam = dbac.fn_StrReplace(strparam, "GrandTotalAmount", Format(Math.Floor(subtot), "F"))
                    GTAmount = Format(Math.Floor(subtot), "F")
                End If
            Else
                strparam = dbac.fn_StrReplace(strparam, "GrandTotalAmount", Format(subtot, "F"))
                GTAmount = Format(subtot, "F")
            End If
            strparam = dbac.fn_StrReplace(strparam, "CreatedOn", "")
            strparam = dbac.fn_StrReplace(strparam, "Created_ExecutiveID", "")
            strparam = dbac.fn_StrReplace(strparam, "UpdatedOn", CurrentDate)
            strparam = dbac.fn_StrReplace(strparam, "Updated_ExecutiveID", HttpContext.Current.Session("empid"))

            Dim strCurrentSaleID() As String = strsplit(0).Split("$")
            Dim strAsonDate As String = dbac.fn_StrRetVal(strparam, "Date")
            Dim strAgainst As String = dbac.fn_StrRetVal(strparam, "Against")

            Dim strChkStock As String = CheckStockOverAll(strVoucherID, StockPointID, strAsonDate, strAgainst)
            If strChkStock <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.INVOICE, strTraID, qtysplit(2), 2, strChkStock)
                Return strChkStock
            End If

            Dim ChkResult As String = CheckReturnQty(intAgainst, CLng(strCurrentSaleID(2)), qtysplit(1))
            If ChkResult <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.INVOICE, strTraID, qtysplit(2), 2, ChkResult)
                Return ChkResult
            End If
            'End If

            'Dim strVoucherID As String = dbac.fn_StrRetVal(strparam, "SaleID")
            Dim strGrandTotalAmountRec As Double = Format(Math.Ceiling(subtot), "F")
            Dim chkReceivedAmountResult As String = checkReceivedAmountResult(strVoucherID, strGrandTotalAmountRec)
            If chkReceivedAmountResult <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.INVOICE, strTraID, qtysplit(2), 2, chkReceivedAmountResult)
                Return chkReceivedAmountResult
            End If

            Dim dblcollecamt As Double
            Dim dtColl As New DataTable
            dtColl = HttpContext.Current.Session("dtCollectionPlan" & "_" & Guidid) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            If Not dtColl Is Nothing Then
                If dtColl.Rows.Count > 0 Then
                    For intR As Integer = 0 To dtColl.Rows.Count - 1
                        dblcollecamt = dblcollecamt + dtColl.Rows(intR)("Amount")
                    Next
                End If
            End If
            'If dblcollecamt >= Format(Math.Floor(subtot), "F") Then
            If dblcollecamt > GTAmount Then
                Return "Grand total (" & GTAmount & ") >= Collection plan amount (" & Format(dblcollecamt, "F") & ")"
            ElseIf dblcollecamt < GTAmount Then
                strResult &= "Grand total (" & GTAmount & ") > Collection plan amount (" & Format(dblcollecamt, "F") & ")" & Chr(13)
            Else

            End If


            'Govind 28-Dec-2010 "To Consider Online Sale Order Pending Qty"
            Dim dsOLSaleOrderType As DataSet
            Dim intIsOnlineBranch As Integer = HttpContext.Current.Session("IsOnlineSales" & "_" & Guidid) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            Dim strParameter As String = ""
            If (strAgainst = 2 And Dv.Length > 0) Then
                strParameter = dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(0)("ID"), 0)
                dsOLSaleOrderType = dbac.fn_sp_DataSetTblNm("SP_OL_00702_S_OnlineSaleOrder", strParameter, "OLSaleOrderType")

                If Not dsOLSaleOrderType Is Nothing Then
                    If dsOLSaleOrderType.Tables("OLSaleOrderType").Rows.Count > 0 Then
                        If intIsOnlineBranch = 1 And dsOLSaleOrderType.Tables("OLSaleOrderType").Rows(0)("Type") <> 2 Then
                            Dim strRtn As String = fnCheckStock_WithOLSOPendingQty(strAsonDate, strVoucherID)
                            If strRtn <> "" Then
                                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.INVOICE, strTraID, qtysplit(2), 2, strRtn)
                                Return strRtn
                            End If
                        End If
                    End If
                End If
            ElseIf (strAgainst = 1 And Dv.Length > 0) Then
                If intIsOnlineBranch = 1 Then
                    Dim strRtn As String = fnCheckStock_WithOLSOPendingQty(strAsonDate, strVoucherID)
                    If strRtn <> "" Then
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.INVOICE, strTraID, qtysplit(2), 2, strRtn)
                        Return strRtn
                    End If
                End If
            End If


            dbac.OpenDatabase()
            dbac.BeginDBTransaction()

            ' <-- SESSION_VICKY - 18-Sep-2024
            ardata.Add(strparam)
            arsql.Add("SP_00481_IU_tmSales")
            'strResult1 = dbac.fn_sp_ExecuteScalar("SP_00481_IU_tmSales", strparam)
            'intSalesID = strResult1
            ' SESSION_VICKY - 18-Sep-2024 -->

            'serialNo Handling Table Deletion Item Qty Wise
            If (Not HttpContext.Current.Session("DT_InvoiceSerialNoID" & "_" & Guidid) Is Nothing) Then ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                strparamdel = CType(HttpContext.Current.Session("DT_InvoiceSerialNoID" & "_" & Guidid), String)
                If strparamdel <> "" Then
                    strsplit = strparamdel.Split(",")
                    For inti = 0 To UBound(strsplit)
                        strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplit(inti), 1)
                        strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txSales_SerialNos", 0)

                        ' <-- SESSION_VICKY - 18-Sep-2024
                        ardata.Add(strparamdel)
                        arsql.Add("Usp_00003_D_SerialHistory")
                        'strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel)
                        ' SESSION_VICKY - 18-Sep-2024 -->
                    Next
                End If
            End If

            If (Not HttpContext.Current.Session("DT_InvoiceSNoSummary" & "_" & Guidid) Is Nothing) Then ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                Dim drSerialDelete() As DataRow
                Dim dtSerialDelete As DataTable = CType(HttpContext.Current.Session("DT_InvoiceSNoSummary" & "_" & Guidid), DataTable)
                drSerialDelete = dtSerialDelete.Select("ICURRENT_AMD='D'")
                For inti = 0 To drSerialDelete.Length - 1
                    strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSerialDelete(inti)("HSerialID"), 1)
                    strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txSales_SerialNos", 0)

                    ' <-- SESSION_VICKY - 18-Sep-2024
                    ardata.Add(strparamdel)
                    arsql.Add("Usp_00003_D_SerialHistory")
                    'strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel)
                    ' SESSION_VICKY - 18-Sep-2024 -->
                Next
            End If
            'serialNo Handling Table Deletion


            If (Not HttpContext.Current.Session("SessSIID" & "_" & Guidid) Is Nothing) Then ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                strparamdel = CType(HttpContext.Current.Session("SessSIID" & "_" & Guidid), String)
                If strparamdel.Trim <> "" Then
                    strsplit = strparamdel.Split(",")
                    For inti = 0 To UBound(strsplit)
                        strparamdel = dbac.fn_concat("SaleDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplit(inti), 0)
                        ' <-- SESSION_VICKY - 18-Sep-2024
                        ardata.Add(strparamdel)
                        arsql.Add("SP_00490_D_txSales")
                        'strDBResult = dbac.fn_sp_ExecuteScalar("SP_00490_D_txSales", strparamdel)
                        ' SESSION_VICKY - 18-Sep-2024 -->
                    Next
                End If
            End If

            If (Not HttpContext.Current.Session("DT_OthDelete" & "_" & Guidid) Is Nothing) Then ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                strparamdel = CType(HttpContext.Current.Session("DT_OthDelete" & "_" & Guidid), String)
                If strparamdel.Trim <> "" Then
                    strsplit = strparamdel.Split(",")
                    For inti = 0 To UBound(strsplit)
                        strparamdel = dbac.fn_concat("SaleOtherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplit(inti), 0)

                        ' <-- SESSION_VICKY - 18-Sep-2024
                        ardata.Add(strparamdel)
                        arsql.Add("SP_00489_D_txSales_Other")
                        'strDBResult = dbac.fn_sp_ExecuteScalar("SP_00489_D_txSales_Other", strparamdel)
                        ' SESSION_VICKY - 18-Sep-2024 -->
                    Next
                End If
            End If

            If intGSTBillType <> 1 And intGSTBillType <> 3 And intGSTBillType <> 5 Then
                strparamdel = dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 0)
                strDBResult = dbac.fn_sp_ExecuteScalar("SP_20371_D_SalesInvoiceTax", strparamdel)
            End If

            If (Not HttpContext.Current.Session("InvLabChgDel" & "_" & Guidid) Is Nothing) Then ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                strparamdel = CType(HttpContext.Current.Session("InvLabChgDel" & "_" & Guidid), String)
                If strparamdel.Trim <> "" Then
                    strsplit = strparamdel.Split(",")
                    For inti = 0 To UBound(strsplit)
                        strparamdel = dbac.fn_concat("SaleServiceDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplit(inti), 0)

                        ' <-- SESSION_VICKY - 18-Sep-2024
                        ardata.Add(strparamdel)
                        arsql.Add("SP_00501_ID_txSales_Service")
                        'strDBResult = dbac.fn_sp_ExecuteScalar("SP_00501_ID_txSales_Service", strparamdel)
                        ' SESSION_VICKY - 18-Sep-2024 -->
                    Next
                End If
            End If

            If Not HttpContext.Current.Session("InvTax" & "_" & Guidid) Is Nothing Then ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                dttax = CType(HttpContext.Current.Session("InvTax" & "_" & Guidid), System.Data.DataTable)
                DvTax = dttax.Select("ICURRENT_AMD='D' AND SaleTaxID<>0")
                For i = 0 To DvTax.Length - 1
                    STRDATA = dbac.fn_concat("SaleTaxID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, DvTax(i)("SaleTaxID"), 0)

                    ' <-- SESSION_VICKY - 18-Sep-2024
                    ardata.Add(STRDATA)
                    arsql.Add("SP_00488_D_txSales_Tax")
                    'strDBResult = dbac.fn_sp_ExecuteScalar("SP_00488_D_txSales_Tax", STRDATA)
                    ' SESSION_VICKY - 18-Sep-2024 -->
                Next
            End If

            If CDbl(Math.Round(subtot, 2)) <= 0 Then
                strretval = "Grand Total Amount should be greater than zero"
            End If

            If strretval <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.INVOICE, strTraID, qtysplit(2), 2, strretval)
                dbac.RollbackDBTransaction()
                Return strretval
            End If

            Dvother = dbac.fn_UpdateDetail_Dt_DX(dtother)

            For intj = 0 To Dvother.Length - 1
                STRDATA = dbac.fn_concat("SaleOtherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dvother(intj)("SaleOtherId"), 1)
                'STRDATA &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSalesID, 1) ' SESSION_VICKY - 18-Sep-2024
                STRDATA &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1) ' SESSION_VICKY - 18-Sep-2024
                'STRDATA &= strsplit(0) & "~"
                Dim strOtherID() As String = Dvother(intj)("OtherCharges_Id").ToString.Split("/")
                STRDATA &= dbac.fn_concat("OtherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strOtherID(0), 1)
                'STRDATA &= dbac.fn_concat("OtherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dvother(intj)("OtherCharges_Id"), 1)
                STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dvother(intj)("OtherAmount"), 1)
                Dim strOtherTaxID() As String = Dvother(intj)("Tax_Id").ToString.Split("/")

                If strOtherTaxID(0) <> "-1" Then
                    STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strOtherTaxID(0), 1)
                Else
                    STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                End If

                'If dvaqoth(intj)("percent") <> "0" Then
                '    STRDATA &= dbac.fn_concat("percent", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dvaqoth(intj)("percent"), 1)
                'Else
                '    STRDATA &= dbac.fn_concat("percent", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, "", 1)
                'End If
                dblOtherTaxValue = 0
                If strOtherTaxID(0) <> "-1" Then
                    dblOtherTaxValue = Format((Dvother(intj)("OtherAmount") / 100) * Dvother(intj)("TaxPercent"), "F")
                End If
                If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                    STRDATA &= dbac.fn_concat("TaxValue", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dblOtherTaxValue, 0)
                Else
                    STRDATA &= dbac.fn_concat("TaxValue", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 0)
                End If

                ' <-- SESSION_VICKY - 18-Sep-2024
                ardata.Add(STRDATA)
                arsql.Add("SP_00483_IU_txSales_Other")
                'strDBResult = dbac.fn_sp_ExecuteScalar("SP_00483_IU_txSales_Other", STRDATA)
                '  SESSION_VICKY - 18-Sep-2024 -->
            Next


            Dim amtitm As Decimal = 0
            Dim amtoth As Decimal = 0
            Dim amttottax As Decimal

            For i = 0 To Dv.Length - 1

                'If Dv(i)("FixedRate") = 0 Then Return "Fixed Rate is Zero"

                If intVat = 1 Or intGST = 1 Then
                    If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                        amttottax = (Dv(i)("SaleRate") * Dv(i)("Qty") / 100) * Dv(i)("TaxPercent")
                    Else
                        amttottax = 0
                    End If
                Else
                    amttottax = ((Dv(i)("SaleRate") * Dv(i)("Qty")) / 100) * Dvaqt(0)("%")
                End If
                amtoth = 0
                amtitm = 0
                If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                    If (totalamt - dblTaxOtherCharge) <> 0 Then
                        amtitm = Dv(i)("Amount") + ((Dv(i)("Amount") * dbltotothamt) / (totalamt - dblTaxOtherCharge)) + amttottax
                        amtoth = ((Dv(i)("Amount") * dbltotothamt) / (totalamt - dblTaxOtherCharge))
                    End If
                Else
                    If (totalamt) <> 0 Then
                        amtitm = Dv(i)("Amount") + ((Dv(i)("Amount") * dbltotothamt) / (totalamt)) + amttottax
                        amtoth = ((Dv(i)("Amount") * dbltotothamt) / (totalamt))
                    End If
                End If

                STRDATA = dbac.fn_concat("SaleDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(i)("InvDetailID"), 1)
                'STRDATA &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSalesID, 1) ' SESSION_VICKY - 18-Sep-2024
                STRDATA &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1) ' SESSION_VICKY - 18-Sep-2024
                'STRDATA &= strsplit(0) & "~"
                'Nathan Changes for 7-Oct-2008
                'Dim strDetID() As String = Dv(i)("Item_Detailid_ID").ToString.Split(",")
                Dim strDetID As String = Dv(i)("Item_Detailid_ID")

                'If CDbl(Dv(i)("IDisPer")) > 0 And CDbl(Dv(i)("CDisPer")) > 0 Then
                '    strError &= Dv(i)("PartNumber") & " Given any one discount" & Chr(13)
                'End If
                'If strError <> "" Then
                '    Return strError
                'End If
                'Rate & Item Discount & Customer Discount Checking

                If intAgainst = 1 Then

                    If Dv(i)("FixedRate") = 0 Then
                        strError &= Dv(i)("PartNumber") & " - Fixed Rate Should be >0"
                    End If
                    If CDbl(Dv(i)("IDisPer")) > 0 And CDbl(Dv(i)("CDisPer")) > 0 Then
                        strError &= Dv(i)("PartNumber") & " - Give any one discount" & Chr(13)
                    End If
                    If Dv(i)("isService") = 0 Then
                        If CDbl(Dv(i)("FixedRate")) < CDbl(dsCostPrice.Tables("CostRate" & CStr(i)).Rows(0)("CostPrice")) Then
                            strResult &= Dv(i)("PartNumber") & " - Fixed Rate Should be > Cost Price ( " & dsCostPrice.Tables("CostRate" & CStr(i)).Rows(0)("CostPrice") & " )" & Chr(13)
                        End If
                    End If

                ElseIf intAgainst = 2 Then

                    If Dv(i)("FixedRate") = 0 Then
                        strError &= "So No - " & Dv(i)("NO") & " - " & Dv(i)("Item_DetailId") & " - Fixed Rate Should be >0"
                    End If
                    If CDbl(Dv(i)("IDisPer")) > 0 And CDbl(Dv(i)("CDisPer")) > 0 Then
                        strError &= "So No - " & Dv(i)("NO") & " - " & Dv(i)("Item_DetailId") & " - Give any one discount" & Chr(13)
                    End If

                    If Dv(i)("isService") = 0 Then
                        If CDbl(Dv(i)("FixedRate")) < CDbl(dsCostPrice.Tables("CostRate" & CStr(i)).Rows(0)("CostPrice")) Then
                            strResult &= "So No - " & Dv(i)("NO") & " - " & Dv(i)("Item_DetailId") & " - Fixed Rate Should be > Cost Price ( " & dsCostPrice.Tables("CostRate" & CStr(i)).Rows(0)("CostPrice") & " )" & Chr(13)
                        End If
                    End If

                ElseIf intAgainst = 3 Then

                    If Dv(i)("FixedRate") = 0 Then
                        strError &= "DC Sales No - " & Dv(i)("NO") & " - " & Dv(i)("Item_DetailId") & " - Fixed Rate Should be >0"
                    End If
                    If CDbl(Dv(i)("IDisPer")) > 0 And CDbl(Dv(i)("CDisPer")) > 0 Then
                        strError &= "DC Sales No - " & Dv(i)("NO") & " - " & Dv(i)("Item_DetailId") & " - Give any one discount" & Chr(13)
                    End If

                    If Dv(i)("isService") = 0 Then
                        If CDbl(Dv(i)("FixedRate")) < CDbl(dsCostPrice.Tables("CostRate" & CStr(i)).Rows(0)("CostPrice")) Then
                            strResult &= "DC Sales No - " & Dv(i)("NO") & " - " & Dv(i)("Item_DetailId") & " - Fixed Rate Should be > Cost Price ( " & dsCostPrice.Tables("CostRate" & CStr(i)).Rows(0)("CostPrice") & " )" & Chr(13)
                        End If
                    End If

                ElseIf intAgainst = 4 Then

                    If Dv(i)("FixedRate") = 0 Then
                        strError &= "Job No - " & Dv(i)("NO") & " - " & Dv(i)("Item_DetailId") & " - Fixed Rate Should be >0"
                    End If
                    If CDbl(Dv(i)("IDisPer")) > 0 And CDbl(Dv(i)("CDisPer")) > 0 Then
                        strError &= "Job No - " & Dv(i)("NO") & " - " & Dv(i)("Item_DetailId") & " - Give any one discount" & Chr(13)
                    End If

                    If Dv(i)("isService") = 0 Then
                        If CDbl(Dv(i)("FixedRate")) < CDbl(dsCostPrice.Tables("CostRate" & CStr(i)).Rows(0)("CostPrice")) Then
                            strResult &= "Job No - " & Dv(i)("NO") & " - " & Dv(i)("Item_DetailId") & " - Fixed Rate Should be > Cost Price ( " & dsCostPrice.Tables("CostRate" & CStr(i)).Rows(0)("CostPrice") & " )" & Chr(13)
                        End If
                    End If

                End If


                Select Case intAgainst

                    Case 1
                        STRDATA &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleDeliveryID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleDeliveryDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("JobSparesID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)

                    Case 2
                        STRDATA &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(i)("ID"), 1)
                        STRDATA &= dbac.fn_concat("SaleOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDetID, 1)
                        STRDATA &= dbac.fn_concat("SaleDeliveryID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleDeliveryDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("JobSparesID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)

                    Case 3
                        STRDATA &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleDeliveryID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(i)("ID"), 1)
                        STRDATA &= dbac.fn_concat("SaleDeliveryDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDetID, 1)
                        STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("JobSparesID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)

                    Case 4
                        STRDATA &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleDeliveryID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleDeliveryDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(i)("ID"), 1)
                        STRDATA &= dbac.fn_concat("JobSparesID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDetID, 1)

                End Select


                STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(i)("ItemId"), 1)
                STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(i)("TaxID"), 1)
                STRDATA &= dbac.fn_concat("FixedRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("FixedRate"), 1)
                STRDATA &= dbac.fn_concat("ItemRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("Rate"), 1)
                STRDATA &= dbac.fn_concat("ItemDiscount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("IDisPer"), 1)
                STRDATA &= dbac.fn_concat("CustomerDiscount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("CDisPer"), 1)
                STRDATA &= dbac.fn_concat("SaleRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("SaleRate"), 1)
                STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("Qty"), 1)
                STRDATA &= dbac.fn_concat("Amount_Item", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("Amount"), 1)
                If intVat = 1 Or intGST = 1 Then
                    If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                        STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, ((Dv(i)("SaleRate") * Dv(i)("Qty")) / 100) * Dv(i)("TaxPercent"), 1)
                    Else
                        STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 1)
                    End If
                Else
                    STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, ((Dv(i)("SaleRate") * Dv(i)("Qty")) / 100) * Dvaqt(0)("%"), 1)
                End If
                STRDATA &= dbac.fn_concat("Amount_Other", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amtoth, 1)
                STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amtitm, 1)
                STRDATA &= dbac.fn_concat("Quantity_Returned", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 1)
                STRDATA &= dbac.fn_concat("RateType", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Dv(i)("RateType"), 1)
                STRDATA &= dbac.fn_concat("CostPrice", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dsCostPrice.Tables("CostRate" & CStr(i)).Rows(0)("CostPrice"), 1)
                STRDATA &= dbac.fn_concat("Packing", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("PKG"), 1)
                STRDATA &= dbac.fn_concat("ItemDescription", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, IIf(IsDBNull(Dv(i)("ItemDescription")), "", Dv(i)("ItemDescription")), 1)
                STRDATA &= dbac.fn_concat("CommodityID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(i)("CommodityID"), 0)


                ' <-- SESSION_VICKY - 18-Sep-2024
                ardata.Add(STRDATA)
                arsql.Add("SP_00482_IU_txSales")

                'strDBResult = dbac.fn_sp_ExecuteScalar("SP_00482_IU_txSales", STRDATA)
                'intSalesDetailID = Val(strDBResult)
                ' SESSION_VICKY - 18-Sep-2024 -->

                Dim dQty As Double
                dQty = Dv(i)("Qty")


                If intAgainst = 1 Or intAgainst = 2 Then

                    If drSno.Length > 0 Then
                        Dim dSerialQty As Double = 0
                        strDetData = ""
                        If intAgainst = 1 Then
                            For intj = 0 To drSno.Length - 1
                                If Dv(i)("ItemId") = drSno(intj)("ItemID") Then
                                    strDetData = dbac.fn_concat("VoucherSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(intj)("VoucherSerialID"), 1)
                                    'strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSalesID, 1) ' SESSION_VICKY - 18-Sep-2024
                                    strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1) ' SESSION_VICKY - 18-Sep-2024
                                    'strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSalesDetailID, 1) ' SESSION_VICKY - 18-Sep-2024
                                    strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "Detautonumid", 1) ' SESSION_VICKY - 18-Sep-2024
                                    strDetData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intj)("ItemID"), 1)
                                    strDetData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drSno(intj)("SerialNo"), 1)
                                    strDetData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("Quantity"), 1)
                                    strDetData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.INVOICE, 1)
                                    strDetData &= dbac.fn_concat("EHSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("EHSerialID"), 1)
                                    strDetData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                    strDetData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Val(StockPointID), 0)
                                    dSerialQty = dSerialQty + drSno(intj)("Quantity")

                                    ' <-- SESSION_VICKY - 18-Sep-2024
                                    ardataDET.Add(strDetData)
                                    arsqlDET.Add("SP_02506_IU_InvoiceSno")
                                    'strDBResult = dbac.fn_sp_ExecuteScalar("SP_02506_IU_InvoiceSno", strDetData)
                                    ''strResult = dbac.fn_sp_ExecuteScalar("SP_02508_IU_InvoiceSNo", strDetData)
                                    ' SESSION_VICKY - 18-Sep-2024 -->
                                End If
                            Next
                        ElseIf intAgainst = 2 Then
                            For intj = 0 To drSno.Length - 1
                                If strDetID = drSno(intj)("VoucherDetailID") And Dv(i)("ItemId") = drSno(intj)("ItemID") Then
                                    strDetData = dbac.fn_concat("VoucherSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(intj)("VoucherSerialID"), 1)
                                    'strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSalesID, 1) ' SESSION_VICKY - 18-Sep-2024
                                    strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1) ' SESSION_VICKY - 18-Sep-2024
                                    'strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSalesDetailID, 1) ' SESSION_VICKY - 18-Sep-2024
                                    strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "Detautonumid", 1) ' SESSION_VICKY - 18-Sep-2024
                                    strDetData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intj)("ItemID"), 1)
                                    strDetData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drSno(intj)("SerialNo"), 1)
                                    strDetData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("Quantity"), 1)
                                    strDetData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.INVOICE, 1)
                                    strDetData &= dbac.fn_concat("EHSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("EHSerialID"), 1)
                                    strDetData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                    strDetData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Val(StockPointID), 0)
                                    dSerialQty = dSerialQty + drSno(intj)("Quantity")

                                    ' <-- SESSION_VICKY - 18-Sep-2024
                                    ardataDET.Add(strDetData)
                                    arsqlDET.Add("SP_02506_IU_InvoiceSno")
                                    'strDBResult = dbac.fn_sp_ExecuteScalar("SP_02506_IU_InvoiceSno", strDetData)
                                    ''strResult = dbac.fn_sp_ExecuteScalar("SP_02508_IU_InvoiceSNo", strDetData)
                                    ' SESSION_VICKY - 18-Sep-2024 -->
                                End If
                            Next
                        End If

                        If (dQty <> dSerialQty And Val(Dv(i)("SerialNoType")) <> 3 And Val(Dv(i)("SerialNoType")) <> 0) Then
                            strretval = "Serial No Qty does not match for " & CStr(Dv(i)("PartNumber")) & "."
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.INVOICE, strTraID, qtysplit(2), 2, strretval)
                            dbac.RollbackDBTransaction()
                            Return strretval
                        End If
                    End If
                End If




                'Update SaleID to Job table Ramakrishnan 05-Feb-2011
                If intAgainst = 4 Then
                    STRDATA = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CInt(Dv(i)("ID")), 1)
                    'STRDATA &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSalesID, 0) ' SESSION_VICKY - 18-Sep-2024
                    STRDATA &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 0) ' SESSION_VICKY - 18-Sep-2024

                    'STRDATA &= strsplit(0)

                    ' <-- SESSION_VICKY - 18-Sep-2024
                    ardata.Add(STRDATA)
                    arsql.Add("USP_10904_U_UpdateSaleID")
                    'strDBResult = dbac.fn_sp_ExecuteScalar("USP_10904_U_UpdateSaleID", STRDATA)
                    ' SESSION_VICKY - 18-Sep-2024 -->

                End If
            Next

            If (Session("isSupervisor") = False) Then
                strError = strError + strResult
            End If
            If strError <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.INVOICE, strTraID, qtysplit(2), 2, strError)
                dbac.RollbackDBTransaction()
                Return strError
            End If

            If Not HttpContext.Current.Session("InvTax" & "_" & Guidid) Is Nothing Then ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                For i = 0 To Dvaqt.Length - 1
                    STRDATA = dbac.fn_concat("SaleTaxID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dvaqt(i)("SaleTaxID"), 1)
                    'STRDATA &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSalesID, 1) ' SESSION_VICKY - 18-Sep-2024
                    STRDATA &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1) ' SESSION_VICKY - 18-Sep-2024
                    'STRDATA &= strsplit(0) & "~"
                    STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dvaqt(i)("TaxID"), 1)
                    STRDATA &= dbac.fn_concat("Percent", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dvaqt(i)("%"), 1)
                    STRDATA &= dbac.fn_concat("Value", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dvaqt(i)("Ass.Value"), 1)
                    STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dvaqt(i)("Amount"), 1)
                    STRDATA &= dbac.fn_concat("TaxTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dvaqt(i)("TaxTypeID"), 0)

                    ' <-- SESSION_VICKY - 18-Sep-2024
                    ardata.Add(STRDATA)
                    arsql.Add("SP_00484_IU_txSales_Tax")
                    'strDBResult = dbac.fn_sp_ExecuteScalar("SP_00484_IU_txSales_Tax", STRDATA)
                    ' SESSION_VICKY - 18-Sep-2024 -->
                Next

            End If

            Dim DTLC As DataTable = CType(HttpContext.Current.Session("InvLabChg" & "_" & Guidid), DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            Dim DRLC() As DataRow


            If intAgainst = 4 Then
                DRLC = DTLC.Select("SaleServiceDetailID=0 AND ICURRENT_AMD<>'X'")
                For i = 0 To DRLC.Length - 1
                    STRDATA = dbac.fn_concat("SaleServiceDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                    'STRDATA &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSalesID, 1) ' SESSION_VICKY - 18-Sep-2024
                    STRDATA &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1) ' SESSION_VICKY - 18-Sep-2024
                    'STRDATA &= strsplit(0) & "~"
                    STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, DRLC(i)("JobID"), 1)
                    STRDATA &= dbac.fn_concat("JobServiceID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, DRLC(i)("JobServiceID"), 1)
                    STRDATA &= dbac.fn_concat("Description", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, DRLC(i)("Description"), 1)
                    STRDATA &= dbac.fn_concat("Amount_Item", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DRLC(i)("Amount_Item"), 1)
                    STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DRLC(i)("Amount_Tax"), 1)
                    STRDATA &= dbac.fn_concat("SwachhB_Cess_Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DRLC(i)("SwachhB_Cess_Amount"), 1)
                    STRDATA &= dbac.fn_concat("Krishi_Kalyan_Cess_Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DRLC(i)("Krishi_Kalyan_Cess_Amount"), 1)
                    STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DRLC(i)("Amount"), 0)

                    ' <-- SESSION_VICKY - 18-Sep-2024 
                    ardata.Add(STRDATA)
                    arsql.Add("SP_00501_ID_txSales_Service")
                    'strDBResult = dbac.fn_sp_ExecuteScalar("SP_00501_ID_txSales_Service", STRDATA)
                    ' SESSION_VICKY - 18-Sep-2024 -->

                    'Update SaleID to Job table Ramakrishnan 05-Feb-2011
                    strJobParam &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CInt(DRLC(i)("JobID")), 1)
                    'strJobParam &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSalesID, 0) ' SESSION_VICKY - 18-Sep-2024
                    strJobParam &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 0) ' SESSION_VICKY - 18-Sep-2024
                    'STRDATA &= strsplit(0)

                    ' <-- SESSION_VICKY - 18-Sep-2024
                    ardata.Add(strJobParam)
                    arsql.Add("USP_10904_U_UpdateSaleID")
                    'strDBResult = dbac.fn_sp_ExecuteScalar("USP_10904_U_UpdateSaleID", strJobParam)
                    ' SESSION_VICKY - 18-Sep-2024 -->
                Next
            ElseIf intAgainst = 1 Or intAgainst = 5 Then
                DRLC = dbac.fn_UpdateDetail_Dt_NDX(DTLC)
                For i = 0 To DRLC.Length - 1
                    STRDATA = dbac.fn_concat("SaleServiceDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, DRLC(i)("SaleServiceDetailID"), 1)
                    'STRDATA &= strsplit(0) & "~"
                    'STRDATA &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSalesID, 1) ' SESSION_VICKY - 18-Sep-2024
                    STRDATA &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1) ' SESSION_VICKY - 18-Sep-2024
                    STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                    STRDATA &= dbac.fn_concat("JobServiceID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                    STRDATA &= dbac.fn_concat("Description", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, DRLC(i)("Description"), 1)
                    STRDATA &= dbac.fn_concat("Amount_Item", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DRLC(i)("Amount_Item"), 1)
                    STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DRLC(i)("Amount_Tax"), 1)
                    STRDATA &= dbac.fn_concat("SwachhB_Cess_Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DRLC(i)("SwachhB_Cess_Amount"), 1)
                    STRDATA &= dbac.fn_concat("Krishi_Kalyan_Cess_Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DRLC(i)("Krishi_Kalyan_Cess_Amount"), 1)
                    STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DRLC(i)("Amount"), 0)

                    ' <-- SESSION_VICKY - 18-Sep-2024
                    ardata.Add(STRDATA)
                    arsql.Add("SP_00504_IU_txSales_Service")
                    'strDBResult = dbac.fn_sp_ExecuteScalar("SP_00504_IU_txSales_Service", STRDATA)
                    ' SESSION_VICKY - 18-Sep-2024 -->
                Next

            End If


            Dim dtCollectionPlan As New DataTable
            dtCollectionPlan = HttpContext.Current.Session("dtCollectionPlan" & "_" & Guidid) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            If Not dtCollectionPlan Is Nothing Then
                If dtCollectionPlan.Rows.Count > 0 Then
                    For rowi As Integer = 0 To dtCollectionPlan.Rows.Count - 1
                        strparam = ""
                        If dtCollectionPlan.Rows(rowi)("Mode") = "I" Then
                            'strparam &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSalesID, 1) ' SESSION_VICKY - 18-Sep-2024
                            strparam &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1) ' SESSION_VICKY - 18-Sep-2024
                            strparam &= dbac.fn_concat("CollectionPlanID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtCollectionPlan.Rows(rowi)("CollectionPlanID"), 1)
                            strparam &= dbac.fn_concat("CollectionType", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtCollectionPlan.Rows(rowi)("CollectionType"), 1)
                            strparam &= dbac.fn_concat("DueDate", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dtCollectionPlan.Rows(rowi)("DueDate"), 1)
                            strparam &= dbac.fn_concat("Percent", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dtCollectionPlan.Rows(rowi)("CollectionPercent"), 1)
                            strparam &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dtCollectionPlan.Rows(rowi)("Amount"), 0)

                            ' <-- SESSION_VICKY - 18-Sep-2024
                            ardata.Add(strparam)
                            arsql.Add("USP_10069_I_txSales_CollectionPlan")
                            'strDBResult = dbac.fn_sp_ExecuteScalar("USP_10069_I_txSales_CollectionPlan", strparam)
                            ' SESSION_VICKY - 18-Sep-2024 -->

                        End If
                        If dtCollectionPlan.Rows(rowi)("Mode") = "U" Then
                            strparam &= dbac.fn_concat("SaleCollectionPlanID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtCollectionPlan.Rows(rowi)("SaleCollectionPlanID"), 1)
                            strparam &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtCollectionPlan.Rows(rowi)("SaleID"), 1)
                            strparam &= dbac.fn_concat("CollectionPlanID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtCollectionPlan.Rows(rowi)("CollectionPlanID"), 1)
                            strparam &= dbac.fn_concat("CollectionType", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtCollectionPlan.Rows(rowi)("CollectionType"), 1)
                            strparam &= dbac.fn_concat("DueDate", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dtCollectionPlan.Rows(rowi)("DueDate"), 1)
                            strparam &= dbac.fn_concat("CollectionPercent", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dtCollectionPlan.Rows(rowi)("CollectionPercent"), 1)
                            strparam &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dtCollectionPlan.Rows(rowi)("Amount"), 0)

                            ' <-- SESSION_VICKY - 18-Sep-2024
                            ardata.Add(strparam)
                            arsql.Add("USP_10070_U_txSales_CollectionPlan")
                            'strDBResult = dbac.fn_sp_ExecuteScalar("USP_10070_U_txSales_CollectionPlan", strparam)
                            ' SESSION_VICKY - 18-Sep-2024 -->

                        End If
                        ' <-- SESSION_VICKY - 18-Sep-2024
                        'If Not Val(strDBResult) > 0 Then
                        '    dbac.RollbackDBTransaction()
                        '    Return strDBResult
                        'End If
                        ' SESSION_VICKY - 18-Sep-2024 -->
                    Next
                End If
            End If

            If Not HttpContext.Current.Session("DelCollectionPlantable" & "_" & Guidid) Is Nothing Then ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                Dim delCollectionPlan As String = ""
                delCollectionPlan = HttpContext.Current.Session("DelCollectionPlantable" & "_" & Guidid)
                Dim IntSplit As Integer
                Dim SplitStr() As String
                SplitStr = delCollectionPlan.Split(",")
                For IntSplit = 0 To SplitStr.Length - 1
                    strparam = ""
                    strparam &= dbac.fn_concat("SaleCollectionPlanID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, SplitStr(IntSplit), 0)

                    ' <-- SESSION_VICKY - 18-Sep-2024
                    ardata.Add(strparam)
                    arsql.Add("USP_10071_D_txSales_CollectionPlan")
                    'strDBResult = dbac.fn_sp_ExecuteScalar("USP_10071_D_txSales_CollectionPlan", strparam)
                    ' SESSION_VICKY - 18-Sep-2024 -->
                Next

            End If


            If totalqty <= 0 Then
                If totalSeramt <= 0 Then
                    strretval = "Caution: It seems you have double clicked, here after kindly click once."
                End If
            End If
            If strretval <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.INVOICE, strTraID, qtysplit(2), 2, strretval)
                dbac.RollbackDBTransaction()
                Return strretval
            End If



            'ProformaInvoice RaiseInvoice
            If strProformaInvoiceID = "" Then
                strProformaInvoiceID = "0"
            End If

            If CInt(strProformaInvoiceID) > 0 Then
                STRDATA = dbac.fn_concat("ProformaInvoiceID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strProformaInvoiceID, 0)

                ' <-- SESSION_VICKY - 18-Sep-2024
                ardata.Add(STRDATA)
                arsql.Add("USP_10104_s_PInvnoRaise")
                'strDBResult = dbac.fn_sp_ExecuteScalar("USP_10104_s_PInvnoRaise", STRDATA)
                ' SESSION_VICKY - 18-Sep-2024 -->
            End If

            ''FA_Voucher 
            STRDATA = dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 0)

            ' <-- SESSION_VICKY - 18-Sep-2024
            ardata.Add(STRDATA)
            arsql.Add("SP_01402_RaiseFA_Sales")
            'strDBResult = dbac.fn_sp_ExecuteScalar("SP_01402_RaiseFA_Sales", STRDATA)


            ''Updating categoryid for tmSales
            'strCategoryId = dbac.fn_sp_ExecuteScalar("SP_U_tmSales", dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intSalesID, 0))
            strCategoryId = dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strVoucherID, 0)
            ardata.Add(strCategoryId)
            arsql.Add("SP_U_tmSales")

            If EInvCancelled = 1 Then
                strCategoryId = dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strVoucherID, 0)
                ardata.Add(strCategoryId)
                arsql.Add("USP_50061_ID_CancelEInvoice")
            End If
            ''strDBResult &= dbac.fn_sp_Execute(arsql, ardata)

            strResult1 = dbac.fn_InsMasDet_RetAutos11MDD_Session(arsql, arsqlDET, ardata, ardataDET, "Invoice", dtSnoSummary)
            Dim strTraIDNOSplit() As String = strResult1.Split(":")
            strResult1 = strTraIDNOSplit(0)
            ' SESSION_VICKY - 18-Sep-2024 -->




            If (strResult1 <> "-1" Or strResult1 <> "-100" And Val(intSalesID) > 0) Then
                'dbac.CommitDBTransaction()

                'If EInvCancelled = 1 Then
                '    STRDATA = dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strTraID, 0)
                '    strECancelResult = dbac.fn_sp_ExecuteScalar("USP_50061_ID_CancelEInvoice", STRDATA)
                'End If

                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.INVOICE, strTraID, qtysplit(2), 2) 'qtysplit(2) is voucherNo
                sb_SessClear()
                HttpContext.Current.Session("EinvupdateStatus") = 0
            End If
            'Else
            '    dbac.RollbackDBTransaction()
            'End If

            If strResult <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.INVOICE, strTraID, qtysplit(2), 2, strResult)
            End If

            strDBResult = strResult1 & ":" & strResult
            Return strDBResult

        Catch ex As Exception
            dbac.RollbackDBTransaction()
            If ex.Message.Contains("Already Exists") Then
                Return ex.Message
            Else
                Return "-1"
            End If
        End Try
    End Function
    Public Function checkReceivedAmountResult(ByVal strVoucherID As String, ByVal strGrandTotal As Double) As String
        Try
            Dim dsReceipt As New DataSet
            Dim strchkResult As String = ""
            Dim strParamData As String = ""
            strParamData = dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 0)
            'dsReceipt = dbac.fn_sp_DataSetTblNm("sp_10262_s_InvoiceReceipt", strParamData, "Receipt")
            dsReceipt = dbac.fn_sp_DataSetTblNm("USP_20194_s_Sales_ReceivedAmount", strParamData, "Receipt")
            If Not dsReceipt Is Nothing Then
                If dsReceipt.Tables.Count > 0 Then
                    If dsReceipt.Tables("Receipt").Rows.Count > 0 Then
                        If CDbl(strGrandTotal) < CDbl(dsReceipt.Tables("Receipt").Rows(0)("ReceivedAmount")) Then
                            strchkResult = "Cannot be Update this Voucher, already referred in FA - Amount( " & CDbl(dsReceipt.Tables("Receipt").Rows(0)("ReceivedAmount")) & ")"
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
        ''----FOR SESSION HANDLING- 'Sabari-5-july-24

        HttpContext.Current.Session("SessSIID" & "_" & Guidid) = Nothing
        HttpContext.Current.Session("DT_OthDelete" & "_" & Guidid) = Nothing
        HttpContext.Current.Session("InvLabChgDel" & "_" & Guidid) = Nothing
        If Not (Session("InvLabChg" & "_" & Guidid) Is Nothing) Then
            Dim dt As Data.DataTable
            dt = CType(Session("InvLabChg" & "_" & Guidid), Data.DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("InvLabChg" & "_" & Guidid) = dt
        End If
        If Not (Session("InvTax" & "_" & Guidid) Is Nothing) Then
            Dim dt As Data.DataTable
            dt = CType(Session("InvTax" & "_" & Guidid), Data.DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("InvTax" & "_" & Guidid) = dt
        End If
        If Not (Session("SessSI" & "_" & Guidid) Is Nothing) Then
            Dim dt As Data.DataTable
            dt = CType(Session("SessSI" & "_" & Guidid), Data.DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessSI" & "_" & Guidid) = dt
        End If

        If Not (Session("DT_OthCharge" & "_" & Guidid) Is Nothing) Then
            Dim dt As Data.DataTable
            dt = CType(Session("DT_OthCharge" & "_" & Guidid), Data.DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("DT_OthCharge" & "_" & Guidid) = dt
        End If


        HttpContext.Current.Session("serialInvSummDelFlag" & "_" & Guidid) = Nothing
        HttpContext.Current.Session("DT_InvoiceSerialNoID" & "_" & Guidid) = Nothing

        If Not (Session("DT_InvoiceSerialNo" & "_" & Guidid) Is Nothing) Then
            Dim dtSno As DataTable
            dtSno = CType(Session("DT_InvoiceSerialNo" & "_" & Guidid), DataTable)
            dtSno.Rows.Clear()
            dtSno.AcceptChanges()
            Session("DT_InvoiceSerialNo" & "_" & Guidid) = dtSno
        End If

        If Not (Session("DT_InvoiceSNoSummary" & "_" & Guidid) Is Nothing) Then
            Dim dtSnoSummary As DataTable
            dtSnoSummary = CType(Session("DT_InvoiceSNoSummary" & "_" & Guidid), DataTable)
            dtSnoSummary.Rows.Clear()
            dtSnoSummary.AcceptChanges()
            Session("DT_InvoiceSNoSummary" & "_" & Guidid) = dtSnoSummary
        End If
        If Not (Session("dtCollectionPlan" & "_" & Guidid) Is Nothing) Then
            Dim dtCollectionPlan As Data.DataTable
            dtCollectionPlan = CType(Session("dtCollectionPlan" & "_" & Guidid), Data.DataTable)
            dtCollectionPlan.Rows.Clear()
            dtCollectionPlan.AcceptChanges()
            Session("dtCollectionPlan" & "_" & Guidid) = dtCollectionPlan
        End If
        HttpContext.Current.Session("DelCollectionPlantable" & "_" & Guidid) = Nothing


    End Sub

    Private Function CheckCancelledDCSaleQtyUpdate(ByVal intAgainst As Integer) As String
        Try
            Dim ds As New System.Data.DataSet, dt As System.Data.DataTable
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList
            Dim strparam As String = ""
            Dim strdata As String
            Dim strMessage As String = ""
            Dim strResult As String = ""
            dt = CType(HttpContext.Current.Session("SessSI"), System.Data.DataTable)
            Dim Dvaq() As Data.DataRow
            Dim intCnt As Integer
            Dim inti As Integer
            Dim strparamdel As String

            Dvaq = dbac.fn_UpdateDetail_Dt_DX(dt)

            If intAgainst = 3 Then
                For intCnt = 0 To Dvaq.Length - 1
                    Dim strparamdata As String
                    strdata = dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intCnt)("SaleID"), 0)
                    strResult = dbac.fn_sp_ExecuteScalar("USP_50064_U_DCSaleQty", strdata)
                Next
            ElseIf intAgainst = 2 Then
                For intCnt = 0 To Dvaq.Length - 1
                    Dim strparamdata As String
                    strdata = dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intCnt)("SaleID"), 0)
                    strResult = dbac.fn_sp_ExecuteScalar("USP_50074_U_SOQty", strdata)
                Next
            End If

            If Not HttpContext.Current.Session("DT_InvoiceSNoSummary") Is Nothing Then
                Dim drSerialDelete() As DataRow
                Dim dtSerialDelete As DataTable = CType(HttpContext.Current.Session("DT_InvoiceSNoSummary"), DataTable)
                'drSerialDelete = dtSerialDelete.Select("ICURRENT_AMD='D'")
                drSerialDelete = dbac.fn_UpdateDetail_Dt_X(dtSerialDelete)

                For inti = 0 To drSerialDelete.Length - 1
                    If drSerialDelete(inti)("HSerialID") > 0 Then
                        strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSerialDelete(inti)("HSerialID"), 1)
                        strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txSales_SerialNos", 0)
                        strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel)
                    End If
                Next
            End If

        Catch ex As Exception
            Return ex.Message
        End Try

    End Function

    Private Function CheckReturnQty(ByVal intAgainst As Integer, ByVal CurrentSaleID As Long, ByVal strQtyOverride As String) As String

        Dim astrSql As New ArrayList
        Dim astrData As New ArrayList
        Dim astrTN As New ArrayList

        Dim astrSqlS As New ArrayList
        Dim astrDataS As New ArrayList
        Dim astrTNS As New ArrayList

        Dim strmessage As String = ""

        Dim strparam As String = ""

        Dim dsq As New System.Data.DataSet, dt As System.Data.DataTable

        dt = CType(HttpContext.Current.Session("SessSI" & "_" & Guidid), System.Data.DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24

        Dim dr() As Data.DataRow = dbac.fn_UpdateDetail_Dt_NDX(dt)

        Dim intCnt As Integer

        For intCnt = 0 To dr.Length - 1
            If dr(intCnt)("isservice") = 0 Then
                Select Case intAgainst
                    Case 1 ' Direct
                        strparam = dbac.fn_concat("SaleDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dr(intCnt)("InvDetailId"), 0)
                        astrSql.Add("SP_00499_S_GetDRRetQty")
                        astrData.Add(strparam)
                        astrTN.Add(CStr(intCnt))

                    Case 2 ' Sales Order
                        'Nathan Changes for 7-Oct-2008
                        'Dim strSodID() As String = dr(intCnt)("Item_DetailId_id").ToString.Split(",")
                        Dim strSodID As String = dr(intCnt)("Item_DetailId_id")
                        strparam = dbac.fn_concat("SaleOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strSodID, 1)
                        strparam &= dbac.fn_concat("CurrentSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CurrentSaleID, 0)
                        astrSql.Add("SP_00497_S_GetSOAllowableQty")
                        astrData.Add(strparam)
                        astrTN.Add(CStr(intCnt))

                    Case 3 ' DC Sales
                        'Nathan Changes for 7-Oct-2008
                        'Dim strDCID() As String = dr(intCnt)("Item_DetailId_id").ToString.Split(",")
                        Dim strDCID As String = dr(intCnt)("Item_DetailId_id")
                        strparam = dbac.fn_concat("SaleDeliveryDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDCID, 1)
                        strparam &= dbac.fn_concat("CurrentSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CurrentSaleID, 0)
                        astrSql.Add("SP_00498_S_GetDCAllowableQty")
                        astrData.Add(strparam)
                        astrTN.Add(CStr(intCnt))

                End Select
            End If
        Next

        dsq = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrTN)

        If Not dsq Is Nothing Then
            For intCnt = 0 To dr.Length - 1
                If dr(intCnt)("isservice") = 0 Then
                    Select Case intAgainst
                        Case 1 ' Direct

                            If dr(intCnt)("Qty") < dsq.Tables(CStr(intCnt)).Rows(0)("QtyRet") Then
                                strmessage += dr(intCnt)("PartNumber") & " - Qty Should be <= " & dsq.Tables(CStr(intCnt)).Rows(0)("QtyRet") & " (return Qty)" & Chr(13)
                            End If

                        Case 2 ' Sales Order
                            If strQtyOverride = 0 And CDbl(dsq.Tables(CStr(intCnt)).Rows(0)("MinQty")) > 0 Then
                                strmessage &= "So NO - " & dr(intCnt)("NO") & " - " & dr(intCnt)("Item_DetailId") & "  - Qty Should be >= " & dsq.Tables(CStr(intCnt)).Rows(0)("MinQty") & "(Return Qty)  "
                            ElseIf strQtyOverride = 0 And dr(intCnt)("Qty") > dsq.Tables(CStr(intCnt)).Rows(0)("MaxQty") Then
                                strmessage &= "<= " & dsq.Tables(CStr(intCnt)).Rows(0)("MaxQty") & "(Pending Sales Order Qty)" & Chr(13)
                                'ElseIf (strQtyOverride = 1 And dr(intCnt)("Qty") > dsq.Tables(CStr(intCnt)).Rows(0)("MaxQty")) Or dr(intCnt)("Qty") < dsq.Tables(CStr(intCnt)).Rows(0)("MinQty") Then
                                '   strmessage += "So NO - " & dr(intCnt)("NO") & " - " & dr(intCnt)("Item_DetailId") & "  - Qty Should be   >=" & dsq.Tables(CStr(intCnt)).Rows(0)("MinQty")
                            ElseIf (strQtyOverride = 0 And dr(intCnt)("Qty") > dsq.Tables(CStr(intCnt)).Rows(0)("MaxQty")) Or dr(intCnt)("Qty") < dsq.Tables(CStr(intCnt)).Rows(0)("MinQty") Then
                                strmessage += "So NO - " & dr(intCnt)("NO") & " - " & dr(intCnt)("Item_DetailId") & "  - Qty Should be   >=" & dsq.Tables(CStr(intCnt)).Rows(0)("MinQty") & " (Referred Qty) Or <= " & dsq.Tables(CStr(intCnt)).Rows(0)("MaxQty") & " (Sales Order Qty)" & Chr(13)
                            End If
                            'If strQtyOverride = 0 Then

                            'If  dr(intCnt)("Qty") > dsq.Tables(CStr(intCnt)).Rows(0)("MaxQty") Or dr(intCnt)("Qty") < dsq.Tables(CStr(intCnt)).Rows(0)("MinQty") Then
                            '    strmessage += "So NO - " & dr(intCnt)("NO") & " - " & dr(intCnt)("Item_DetailId") & "  - Qty Should be  "

                            '    If strQtyOverride = 0 And CDbl(dsq.Tables(CStr(intCnt)).Rows(0)("MinQty")) > 0 Then
                            '        strmessage &= " >= " & dsq.Tables(CStr(intCnt)).Rows(0)("MinQty") & "(Return Qty)  "
                            '    End If
                            '    If strQtyOverride = 0 And dr(intCnt)("Qty") > dsq.Tables(CStr(intCnt)).Rows(0)("MaxQty") Then
                            '        strmessage &= "<= " & dsq.Tables(CStr(intCnt)).Rows(0)("MaxQty") & "(Pending Sales Order Qty)" & Chr(13)
                            '    End If

                            '    ' & " - Qty Should be >= " & dsq.Tables(CStr(intCnt)).Rows(0)("MinQty") & "(Return Qty) OR <= " & dsq.Tables(CStr(intCnt)).Rows(0)("MaxQty") & "(Pending Order Qty)" & Chr(13)
                            'End If
                            ' End If

                            If IsOnlineSalesOrder = "4" Then

                                If dr(intCnt)("Qty") > dsq.Tables(CStr(intCnt)).Rows(0)("MaxQty") Or dr(intCnt)("Qty") < dsq.Tables(CStr(intCnt)).Rows(0)("MinQty") Then
                                    strmessage += "So NO - " & dr(intCnt)("NO") & " - " & dr(intCnt)("Item_DetailId") & "  - Qty Should be  "

                                    If CDbl(dsq.Tables(CStr(intCnt)).Rows(0)("MinQty")) > 0 Then
                                        strmessage &= " >= " & dsq.Tables(CStr(intCnt)).Rows(0)("MinQty") & "(Return Qty)  "
                                    End If

                                    If dr(intCnt)("Qty") > dsq.Tables(CStr(intCnt)).Rows(0)("MaxQty") Then
                                        strmessage &= "<= " & dsq.Tables(CStr(intCnt)).Rows(0)("MaxQty") & "(Pending Sales Order Qty)" & Chr(13)
                                    End If

                                    ' & " - Qty Should be >= " & dsq.Tables(CStr(intCnt)).Rows(0)("MinQty") & "(Return Qty) OR <= " & dsq.Tables(CStr(intCnt)).Rows(0)("MaxQty") & "(Pending Order Qty)" & Chr(13)
                                End If
                            End If

                        Case 3 ' DC Sales

                            If dsq.Tables(CStr(intCnt)).Rows.Count > 0 Then
                                If dr(intCnt)("Qty") > dsq.Tables(CStr(intCnt)).Rows(0)("MaxQty") Or dr(intCnt)("Qty") < dsq.Tables(CStr(intCnt)).Rows(0)("MinQty") Then

                                    strmessage += "DC Sales NO - " & dr(intCnt)("NO") & " - " & dr(intCnt)("Item_DetailId") & " - Qty Should be "

                                    If CDbl(dsq.Tables(CStr(intCnt)).Rows(0)("MinQty")) > 0 Then
                                        strmessage += "  >= " & dsq.Tables(CStr(intCnt)).Rows(0)("MinQty") & "(Returned Qty)  "
                                    End If

                                    If dr(intCnt)("Qty") > dsq.Tables(CStr(intCnt)).Rows(0)("MaxQty") Then
                                        strmessage += " <= " & dsq.Tables(CStr(intCnt)).Rows(0)("MaxQty") & "(Pending DC Sales Qty)" & Chr(13)
                                    End If
                                    ' 
                                End If
                            ElseIf dsq.Tables(CStr(intCnt)).Rows.Count = 0 Then
                                strmessage += "DC Sales NO - " & dr(intCnt)("NO") & " - " & dr(intCnt)("Item_DetailId") & " - Stock Not Available" & Chr(13)
                            End If

                        Case 4 ' Job No

                    End Select
                End If
            Next
        End If
        Return strmessage

    End Function
    Private Function CheckQtyBeforeInsertUpdate(ByVal intAgainst As Integer, ByVal StockPointID As Long, ByVal AsOnDate As String, ByVal CurrentSaleID As Long) As String

        Dim astrSql As New ArrayList
        Dim astrData As New ArrayList
        Dim astrTN As New ArrayList

        Dim astrSqlS As New ArrayList
        Dim astrDataS As New ArrayList
        Dim astrTNS As New ArrayList

        Dim strmessage As String = ""

        Dim strparam As String = ""

        Dim dsq As New System.Data.DataSet, dt As System.Data.DataTable

        dt = CType(HttpContext.Current.Session("SessSI" & "_" & Guidid), System.Data.DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24

        Dim dr() As Data.DataRow = dbac.fn_UpdateDetail_Dt_NDX(dt)

        Dim intCnt As Integer

        For intCnt = 0 To dr.Length - 1

            Select Case intAgainst
                Case 1 ' Direct

                    strparam = dbac.fn_concat("SaleDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dr(intCnt)("InvDetailId"), 0)

                    astrSql.Add("SP_00499_S_GetDRRetQty")
                    astrData.Add(strparam)
                    astrTN.Add(CStr(intCnt))

                    strparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("BranchID"), 1)
                    strparam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, StockPointID, 1)
                    strparam &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, AsOnDate, 1)
                    strparam &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                    strparam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                    strparam &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dr(intCnt)("ItemID"), 1)
                    strparam &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CurrentSaleID, 1)
                    strparam &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ModuleRights.ModuleEnumtype.INVOICE, 0)

                    astrSql.Add("sp_00841_S_Stock")
                    astrData.Add(strparam)
                    astrTN.Add("S" & CStr(intCnt))

                Case 2 ' Sales Order
                    'Nathan Changes for 7-Oct-2008
                    'Dim strSodID() As String = dr(intCnt)("Item_DetailId_id").ToString.Split(",")
                    Dim strSodID As String = dr(intCnt)("Item_DetailId_id")

                    strparam = dbac.fn_concat("SaleOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strSodID, 1)
                    strparam &= dbac.fn_concat("CurrentSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CurrentSaleID, 0)

                    astrSql.Add("SP_00497_S_GetSOAllowableQty")
                    astrData.Add(strparam)
                    astrTN.Add(CStr(intCnt))

                    strparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                    strparam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, StockPointID, 1)
                    strparam &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, AsOnDate, 1)
                    strparam &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                    strparam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                    strparam &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dr(intCnt)("ItemID"), 1)
                    strparam &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CurrentSaleID, 1)
                    strparam &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ModuleRights.ModuleEnumtype.INVOICE, 0)

                    astrSql.Add("sp_00841_S_Stock")
                    astrData.Add(strparam)
                    astrTN.Add("S" & CStr(intCnt))

                Case 3 ' DC Sales
                    'Nathan Changes for 7-Oct-2008
                    'Dim strDCID() As String = dr(intCnt)("Item_DetailId_id").ToString.Split(",")
                    Dim strDCID As String = dr(intCnt)("Item_DetailId_id")

                    strparam = dbac.fn_concat("SaleDeliveryDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDCID, 1)
                    strparam &= dbac.fn_concat("CurrentSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CurrentSaleID, 0)

                    astrSql.Add("SP_00498_S_GetDCAllowableQty")
                    astrData.Add(strparam)
                    astrTN.Add(CStr(intCnt))

                Case 4 ' Job No

            End Select
        Next

        dsq = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrTN)

        If Not dsq Is Nothing Then
            For intCnt = 0 To dr.Length - 1
                Select Case intAgainst
                    Case 1 ' Direct

                        If dsq.Tables(CStr(intCnt)).Rows.Count > 0 And dsq.Tables("S" & CStr(intCnt)).Rows.Count > 0 Then
                            If dr(intCnt)("Qty") < dsq.Tables(CStr(intCnt)).Rows(0)("QtyRet") Or dr(intCnt)("Qty") > dsq.Tables("S" & CStr(intCnt)).Rows(0)("Stock") Then
                                If dr(intCnt)("Qty") > dsq.Tables("S" & CStr(intCnt)).Rows(0)("Stock") Then
                                    strmessage += dr(intCnt)("PartNumber") & " - Qty Should be <= " & dsq.Tables("S" & CStr(intCnt)).Rows(0)("Stock") & " (Current Stock)" & Chr(13)
                                Else
                                    strmessage += dr(intCnt)("PartNumber") & " - Qty Should be <= " & dsq.Tables(CStr(intCnt)).Rows(0)("QtyRet") & " (return Qty)" & Chr(13)
                                End If
                            End If
                        ElseIf dsq.Tables("S" & CStr(intCnt)).Rows.Count = 0 Then
                            strmessage += dr(intCnt)("PartNumber") & " - Stock Not Available" & Chr(13)
                        ElseIf dsq.Tables(CStr(intCnt)).Rows.Count = 0 Then
                            strmessage += dr(intCnt)("PartNumber") & " - Stock Not Available" & Chr(13)
                        End If

                    Case 2 ' Sales Order

                        If dsq.Tables(CStr(intCnt)).Rows.Count > 0 And dsq.Tables("S" & CStr(intCnt)).Rows.Count > 0 Then
                            If dr(intCnt)("Qty") > dsq.Tables(CStr(intCnt)).Rows(0)("MaxQty") Or dr(intCnt)("Qty") < dsq.Tables(CStr(intCnt)).Rows(0)("MinQty") Or dr(intCnt)("Qty") > dsq.Tables("S" & CStr(intCnt)).Rows(0)("Stock") Then
                                If dr(intCnt)("Qty") > dsq.Tables("S" & CStr(intCnt)).Rows(0)("Stock") Then
                                    strmessage += "So No - " & dr(intCnt)("NO") & " - " & dr(intCnt)("Item_DetailId") & " - Qty Should be <=  " & dsq.Tables("S" & CStr(intCnt)).Rows(0)("Stock") & " (Current Stock)" & Chr(13)
                                Else
                                    strmessage += "So No -  " & dr(intCnt)("NO") & " - " & dr(intCnt)("Item_DetailId") & " - Qty Should be between (" & dsq.Tables(CStr(intCnt)).Rows(0)("MinQty") & ") and (" & dsq.Tables(CStr(intCnt)).Rows(0)("MaxQty") & ")" & Chr(13)
                                End If
                            End If
                        ElseIf dsq.Tables("S" & CStr(intCnt)).Rows.Count = 0 Then
                            strmessage += "So No - " & dr(intCnt)("NO") & " - " & dr(intCnt)("Item_DetailId") & " - Stock Not Available" & Chr(13)
                        ElseIf dsq.Tables(CStr(intCnt)).Rows.Count = 0 Then
                            strmessage += "So No - " & dr(intCnt)("NO") & " - " & dr(intCnt)("Item_DetailId") & " - Stock Not Available" & Chr(13)
                        End If
                    Case 3 ' DC Sales

                        If dsq.Tables(CStr(intCnt)).Rows.Count > 0 Then
                            If dr(intCnt)("Qty") > dsq.Tables(CStr(intCnt)).Rows(0)("MaxQty") Or dr(intCnt)("Qty") < dsq.Tables(CStr(intCnt)).Rows(0)("MinQty") Then
                                strmessage += "DC Sales NO  " & dr(intCnt)("No") & " - " & dr(intCnt)("Item_DetailId") & " - Qty should be between (" & dsq.Tables(CStr(intCnt)).Rows(0)("MinQty") & ") and (" & dsq.Tables(CStr(intCnt)).Rows(0)("MaxQty") & ")" & Chr(13)
                            End If
                        ElseIf dsq.Tables(CStr(intCnt)).Rows.Count = 0 Then
                            strmessage += "DC Sales NO  " & dr(intCnt)("No") & " - " & dr(intCnt)("Item_DetailId") & " - Stock Not Available" & Chr(13)
                        End If

                    Case 4 ' Job No

                End Select
            Next
        End If
        Return strmessage
    End Function
    Private Function CheckStock(ByVal intAgainst As Integer, ByVal StockPointID As Long, ByVal AsOnDate As String, ByVal CurrentSaleID As Long) As String

        Dim astrSql As New ArrayList
        Dim astrData As New ArrayList
        Dim astrTN As New ArrayList

        Dim astrSqlS As New ArrayList
        Dim astrDataS As New ArrayList
        Dim astrTNS As New ArrayList
        Dim strmessage As String = ""
        Dim strparam As String = ""

        Dim dsq As New System.Data.DataSet, dt As System.Data.DataTable

        dt = CType(HttpContext.Current.Session("SessSI" & "_" & Guidid), System.Data.DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24

        Dim dr() As Data.DataRow = dbac.fn_UpdateDetail_Dt_NDX(dt)

        Dim intCnt As Integer

        For intCnt = 0 To dr.Length - 1

            Select Case intAgainst
                Case 1 ' Direct


                    strparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                    strparam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, StockPointID, 1)
                    strparam &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, AsOnDate, 1)
                    strparam &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                    strparam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                    strparam &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dr(intCnt)("ItemID"), 1)
                    strparam &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CurrentSaleID, 1)
                    strparam &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ModuleRights.ModuleEnumtype.INVOICE, 0)

                    astrSql.Add("sp_00841_S_Stock")
                    astrData.Add(strparam)
                    astrTN.Add("S" & CStr(intCnt))

                Case 2 ' Sales Order

                    strparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                    strparam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, StockPointID, 1)
                    strparam &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, AsOnDate, 1)
                    strparam &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                    strparam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                    strparam &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dr(intCnt)("ItemID"), 1)
                    strparam &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CurrentSaleID, 1)
                    strparam &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ModuleRights.ModuleEnumtype.INVOICE, 0)

                    astrSql.Add("sp_00841_S_Stock")
                    astrData.Add(strparam)
                    astrTN.Add("S" & CStr(intCnt))

            End Select
        Next

        dsq = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrTN)

        If Not dsq Is Nothing Then
            For intCnt = 0 To dr.Length - 1
                Select Case intAgainst
                    Case 1 ' Direct

                        If dsq.Tables("S" & CStr(intCnt)).Rows.Count > 0 Then
                            If dr(intCnt)("Qty") > dsq.Tables("S" & CStr(intCnt)).Rows(0)("Stock") Then
                                strmessage += dr(intCnt)("PartNumber") & " - Qty Should be <=  " & dsq.Tables("S" & CStr(intCnt)).Rows(0)("Stock") & " (Current Stock)" & Chr(13)
                            End If
                        ElseIf dsq.Tables("S" & CStr(intCnt)).Rows.Count = 0 Then
                            strmessage += dr(intCnt)("PartNumber") & " - Stock Not Available" & Chr(13)
                        End If

                    Case 2 ' Sales Order
                        If dsq.Tables("S" & CStr(intCnt)).Rows.Count > 0 Then
                            If dr(intCnt)("Qty") > dsq.Tables("S" & CStr(intCnt)).Rows(0)("Stock") Then
                                strmessage += "SO NO " & dr(intCnt)("NO") & " - " & dr(intCnt)("Item_DetailId") & " - Qty Should be <= " & dsq.Tables("S" & CStr(intCnt)).Rows(0)("Stock") & " (Current Stock)" & Chr(13)
                            End If
                        ElseIf dsq.Tables("S" & CStr(intCnt)).Rows.Count = 0 Then
                            strmessage += "Stock for " & dr(intCnt)("Item_DetailId") & " and SONO  " & dr(intCnt)("No") & " - Stock Not Available" & Chr(13)
                        End If

                End Select
            Next
        End If
        Return strmessage
    End Function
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
    <WebMethod(EnableSession:=True)> _
    Public Function GetItemDetData(ByVal searchitem As String, ByVal CustomerID As String, ByVal CurDate As String, ByVal VatYN As String, ByVal TaxID As String, ByVal strCustomerTypeID As String) As String
        Try
            Dim ds As Data.DataSet, strparam As String
            Dim Rate As Double = 0, Salerate As Double = 0, Idisc As Double = 0, Cdisc As Double = 0, Fixedrate As Double = 0, ItemId As Integer = 0, UOM As String = "", UOMID As Integer = 0, UOMScale As Integer = 0, Qty As Double = 0, Amount As Double = 0, Item As String = "", vat As Double = 0, vtaxid As String = ""
            Dim retstring As String = "", RateType As Integer
            Dim strSerialNoType As String
            Dim strSerialNoName As String = ""
            Dim intService As Integer
            Dim strItemDesc As String
            Dim strPartNO As String
            Dim IntCommodityID As Integer
            Dim dblCommodityCode As String = ""

            strparam = dbac.fn_concat("itemcode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchitem, 1)
            strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CustomerID, 1)
            strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CurDate, 1)
            strparam &= dbac.fn_concat("CustomerTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strCustomerTypeID, 0)

            ds = dbac.fn_sp_DataSet("sp_00494_S_ItemsDet", strparam)

            If Not ds Is Nothing Then
                If (ds.Tables(0).Rows.Count > 0) Then
                    vat = RepNull(ds.Tables(0).Rows(0)("TaxPercent"))
                    vtaxid = RepNull(ds.Tables(0).Rows(0)("TaxID"))
                    'Nathan 21-Dec-2013 CST Related Changes
                    'If VatYN = 1 Then
                    If VatYN = 2 Then
                        Rate = RepNull(ds.Tables(0).Rows(0)("fixedrate"))
                    Else
                        Rate = RepNull(ds.Tables(0).Rows(0)("fixedrate")) / (1 + (RepNull(ds.Tables(0).Rows(0)("TaxPercent") / 100)))
                        'Else
                        '    Dim ds3 As New DataSet
                        '    Dim strparam2 As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, TaxID, 0)
                        '    ds3 = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam2, "Tax")
                        '    If Not ds3 Is Nothing Then
                        '        If ds3.Tables("Tax").Rows.Count > 0 Then
                        '            Rate = RepNull(ds.Tables(0).Rows(0)("fixedrate")) / (1 + (RepNull(ds3.Tables("Tax").Rows(0)("Tax") / 100)))
                        '        End If
                        '    End If
                    End If
                    RateType = ds.Tables(0).Rows(0)("RateType")
                    If ds.Tables(0).Rows(0)("RateType") = 1 Then
                        Salerate = Rate
                        Idisc = 0
                        Cdisc = 0
                    Else
                        Salerate = CDec(Rate) - ((CDec(Rate) / 100) * ds.Tables(0).Rows(0)("idisper")) - ((CDec(Rate) / 100) * ds.Tables(0).Rows(0)("cdisper"))
                        Idisc = RepNull(ds.Tables(0).Rows(0)("idisper"))
                        Cdisc = RepNull(ds.Tables(0).Rows(0)("cdisper"))
                    End If

                    Fixedrate = RepNull(ds.Tables(0).Rows(0)("FixedRate"))
                    ItemId = RepNull(ds.Tables(0).Rows(0)("itemid"))
                    UOM = RepNull(ds.Tables(0).Rows(0)("uomname"))
                    UOMID = RepNull(ds.Tables(0).Rows(0)("uomid"))
                    UOMScale = RepNull(ds.Tables(0).Rows(0)("Scale"))
                    Qty = 0
                    Amount = 0
                    Item = RepNull(ds.Tables(0).Rows(0)("itemname"))
                    strSerialNoType = RepNull(ds.Tables(0).Rows(0)("SerialNoType"))
                    strSerialNoName = RepNull(ds.Tables(0).Rows(0)("SerialNoName"))
                    intService = ds.Tables(0).Rows(0)("IsService")
                    strItemDesc = ds.Tables(0).Rows(0)("ItemDescription")
                    strPartNO = ds.Tables(0).Rows(0)("PartNumber")
                    IntCommodityID = ds.Tables(0).Rows(0)("CommodityID")
                    dblCommodityCode = ds.Tables(0).Rows(0)("Commoditycode")
                End If

            End If

            retstring = Rate & "^" & Salerate & "^" & Idisc & "^" & Cdisc & "^" & Fixedrate & "^" & ItemId & "^" & UOM & "^" & UOMID & "^" & UOMScale & "^" & Qty & "^" & Amount & "^" & Item & "^" & vat & "^" & vtaxid & "^" & RateType & "^" & strSerialNoType & "^" & strSerialNoName & "^" & intService & "^" & strItemDesc & "^" & strPartNO & "^" & IntCommodityID & "^" & dblCommodityCode


            Return retstring

        Catch ex As Exception
            Return ""
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function GetExeData(ByVal searchtest As String) As String

        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        astrData.Add(dbac.fn_concat("ExecutiveName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1) & dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 0))
        astrSql.Add("SP_00505_S_ExecutivesBranch")
        astrtblnm.Add("AG")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("AG"), "Name", "ExecutiveID")
        Return ret


    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function GetCustData(ByVal searchtest As String, ByVal strDate As String) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        Dim strParam As String = ""
        strParam = dbac.fn_concat("CustomerName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
        strParam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
        strParam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strDate, 0)
        astrData.Add(strParam)
        astrSql.Add("SP_00506_S_CustomersBranch")
        astrtblnm.Add("AG")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("ag"), "Name", "CustomerID")
        Return ret
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function GetItemData(ByVal searchtest As String) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        astrData.Add(dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
        astrSql.Add("SP_ItemSearch")
        astrtblnm.Add("AG")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("ag"), "PartNumber", "itemid")
        Return ret
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function GetSONo(ByVal searchtest As String, ByVal CustomerID As String, ByVal CurSaleID As String, ByVal strAgainsBill As String, ByVal STRDATE As String) As String
        Dim ds As Data.DataSet
        Dim strParam As String = ""
        Dim cv As New ConvertDtToStr
        Dim ret As String = ""
        If strAgainsBill = "2" Then
            strParam = dbac.fn_concat("No", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
            strParam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, STRDATE, 1)
            strParam &= dbac.fn_concat("BranchID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            strParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("FinYear"), 1)
            strParam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CustomerID, 1)
            strParam &= dbac.fn_concat("CurrentSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CurSaleID, 0)
            ds = dbac.fn_sp_DataSetTblNm("sp_00492_S_SalesOrderNo", strParam, "SONo")
            ret = cv.ConvertDtToStr(ds.Tables("SONo"), "Sno", "SaleOrderID")
        ElseIf strAgainsBill = "3" Then
            strParam = dbac.fn_concat("No", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
            strParam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, STRDATE, 1)
            strParam &= dbac.fn_concat("BranchID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            strParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("FinYear"), 1)
            strParam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CustomerID, 1)
            strParam &= dbac.fn_concat("CurrentSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CurSaleID, 0)
            ds = dbac.fn_sp_DataSetTblNm("sp_00486_S_DCSalesNo", strParam, "DCNo")
            ret = cv.ConvertDtToStr(ds.Tables("DCNo"), "Dcno", "DCSaleID")
        ElseIf strAgainsBill = "4" Then

        End If
        Return ret


    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function GetPNo(ByVal searchtest As String, ByVal SaleOrderID As String, ByVal CurSaleID As String, ByVal strAgainsBill As String) As String
        Dim ds As Data.DataSet
        Dim strParam As String = ""
        Dim cv As New ConvertDtToStr
        Dim ret As String = ""
        If strAgainsBill = "2" Then
            strParam = dbac.fn_concat("PartNumber", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
            strParam &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, SaleOrderID, 1)
            strParam &= dbac.fn_concat("CurrentSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CurSaleID, 0)
            ds = dbac.fn_sp_DataSetTblNm("sp_00487_S_SOPartNo", strParam, "SOPartNo")
            ret = cv.ConvertDtToStr(ds.Tables("SOPartNo"), "ItemCode", "SaleOrderDetailID")
        ElseIf strAgainsBill = "3" Then
            strParam = dbac.fn_concat("PartNumber", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
            strParam &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, SaleOrderID, 1)
            strParam &= dbac.fn_concat("CurrentSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CurSaleID, 0)
            ds = dbac.fn_sp_DataSetTblNm("sp_00487_S_DCPartNo", strParam, "DCPartNo")
            ret = cv.ConvertDtToStr(ds.Tables("DCPartNo"), "ItemCode", "DCSaleDetailID")
        ElseIf strAgainsBill = "4" Then

        End If
        Return ret
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function GetSoData(ByVal strParam As String) As String
        Dim strSaleOrderDetailID As String = ""
        Dim strItemID As String
        Dim strPartNumber As String
        Dim strName As String
        Dim strFixedRate As String
        Dim strIsSORate As String
        Dim strQuantity As String
        Dim strAmount As String
        Dim strIDisc As String
        Dim strCDisc As String
        Dim strUOMID As String
        Dim strUOMName As String
        Dim strTaxPercent As String
        Dim strTaxID As String
        Dim strScale As String
        Dim strRateType As String
        Dim strAmountVat As String
        Dim strRate As String
        Dim strSaleRate As String
        Dim strSerialNoType As String
        Dim strSerialNoName As String = ""
        Dim retstring As String = ""
        Dim intisservice As Integer
        Dim strItemDesc As String
        Dim IntCommodityID As Integer
        Dim dblCommodityCode As String = ""

        Dim strParamSplit() As String = strParam.Split("^")
        strParam = strParamSplit(0)
        Dim strISVat As String = strParamSplit(1)
        Dim strCbotax As String = strParamSplit(2)
        Dim ds As Data.DataSet
        ds = dbac.fn_sp_DataSetTblNm("sp_00493_S_SOItemsDets", strParam, "SOItemDet")

        If Not ds Is Nothing Then
            If ds.Tables("SOItemDet").Rows.Count > 0 Then

                strAmountVat = RepNull(ds.Tables("SOItemDet").Rows(0)("TaxPercent"))
                strTaxID = RepNull(ds.Tables("SOItemDet").Rows(0)("TaxID"))

                'Nathan 21-Dec-2013 CST Related Changes
                'If strISVat = 1 Then
                If strISVat = 2 Then
                    strRate = RepNull(ds.Tables("SOItemDet").Rows(0)("FixedRate"))
                Else
                    strRate = RepNull(ds.Tables("SOItemDet").Rows(0)("FixedRate")) / (1 + (RepNull(ds.Tables("SOItemDet").Rows(0)("TaxPercent") / 100)))
                    'Else
                    '    Dim ds2 As New DataSet
                    '    Dim strparam2 As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strCbotax, 0)
                    '    ds2 = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam2, "Tax")
                    '    If Not ds2 Is Nothing Then
                    '        If ds2.Tables("Tax").Rows.Count > 0 Then
                    '            strRate = RepNull(ds.Tables("SOItemDet").Rows(0)("FixedRate")) / (1 + (RepNull(ds2.Tables("Tax").Rows(0)("Tax") / 100)))
                    '        End If
                    '    End If
                End If
                strRateType = ds.Tables(0).Rows(0)("RateType")

                If ds.Tables("SOItemDet").Rows(0)("IsSORate") = 0 And ds.Tables("SOItemDet").Rows(0)("RateType") = 1 Then
                    strSaleRate = strRate
                    strIDisc = 0
                    strCDisc = 0
                Else
                    strSaleRate = CDec(strRate) - ((CDec(strRate) / 100) * RepNull(ds.Tables("SOItemDet").Rows(0)("idisc"))) - ((CDec(strRate) / 100) * RepNull(ds.Tables("SOItemDet").Rows(0)("cdisc")))
                    strIDisc = RepNull(ds.Tables("SOItemDet").Rows(0)("idisc"))
                    strCDisc = RepNull(ds.Tables("SOItemDet").Rows(0)("cdisc"))
                End If

                strName = RepNull(ds.Tables(0).Rows(0)("ItemDesc"))
                strFixedRate = RepNull(ds.Tables(0).Rows(0)("fixedrate"))
                strPartNumber = RepNull(ds.Tables(0).Rows(0)("partnumber"))
                strItemID = RepNull(ds.Tables(0).Rows(0)("itemid"))
                strUOMName = RepNull(ds.Tables(0).Rows(0)("uomname"))
                strUOMID = RepNull(ds.Tables(0).Rows(0)("uomid"))
                strQuantity = RepNull(ds.Tables(0).Rows(0)("quantity"))
                strAmount = CDec(strSaleRate) * RepNull(ds.Tables(0).Rows(0)("quantity"))
                strScale = RepNull(ds.Tables(0).Rows(0)("Scale"))
                strSerialNoType = RepNull(ds.Tables(0).Rows(0)("SerialNoType"))
                strSerialNoName = RepNull(ds.Tables(0).Rows(0)("SerialNoName"))
                intisservice = RepNull(ds.Tables(0).Rows(0)("IsService"))
                strItemDesc = ds.Tables(0).Rows(0)("ItemDescription")
                IntCommodityID = ds.Tables(0).Rows(0)("CommodityID")
                dblCommodityCode = ds.Tables(0).Rows(0)("Commoditycode")

            End If
        End If
        '& "," & strPartNumber
        retstring = strAmountVat & "^" & strTaxID & "^" & strRate & "^" & strRateType & "^" & strSaleRate & "^" & strIDisc & "^" & strCDisc & "^" & strName & "^" & strFixedRate & "^" & strItemID & "^" & strUOMName & "^" & strUOMID & "^" & strQuantity & "^" & strAmount & "^" & strScale & "^" & strSerialNoType & "^" & strSerialNoName & "^" & intisservice & "^" & strItemDesc & "^" & strPartNumber & "^" & IntCommodityID & "^" & dblCommodityCode
        Return retstring
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function GetDCSalData(ByVal strParam As String) As String
        Dim strSaleOrderDetailID As String = ""
        Dim strItemID As String
        Dim strPartNumber As String
        Dim strName As String
        Dim strFixedRate As String
        Dim strIsSORate As String
        Dim strQuantity As String
        Dim strAmount As String
        Dim strIDisc As String
        Dim strCDisc As String
        Dim strUOMID As String
        Dim strUOMName As String
        Dim strTaxPercent As String
        Dim strTaxID As String
        Dim strScale As String
        Dim strRateType As String
        Dim strAmountVat As String
        Dim strRate As String
        Dim strSaleRate As String
        Dim strSerialNoType As String
        Dim intIsService As Integer
        Dim strItemDesc As String
        Dim strSerialNoName As String = ""
        Dim retstring As String = ""
        Dim IntCommodityID As Integer
        Dim dblCommodityCode As String = ""
        Dim strParamSplit() As String = strParam.Split("^")
        strParam = strParamSplit(0)
        Dim strISVat As String = strParamSplit(1)
        Dim strCbotax As String = strParamSplit(2)
        Dim ds As Data.DataSet
        strParam = dbac.fn_StrReplace(strParam, "BranchID", HttpContext.Current.Session("BranchID"))
        ds = dbac.fn_sp_DataSetTblNm("sp_00487_S_DCItemsDets", strParam, "DCSItemDet")

        If Not ds Is Nothing Then
            If ds.Tables("DCSItemDet").Rows.Count > 0 Then

                strAmountVat = RepNull(ds.Tables("DCSItemDet").Rows(0)("TaxPercent"))
                strTaxID = RepNull(ds.Tables("DCSItemDet").Rows(0)("TaxID"))
                'Nathan 21-Dec-2013 CST Related Changes
                'If strISVat = 1 Then
                If strISVat = 2 Then
                    strRate = RepNull(ds.Tables("DCSItemDet").Rows(0)("itemrate"))
                Else
                    strRate = RepNull(ds.Tables("DCSItemDet").Rows(0)("itemrate")) / (1 + (RepNull(ds.Tables("DCSItemDet").Rows(0)("TaxPercent") / 100)))
                    'Else
                    '    Dim ds2 As New DataSet
                    '    Dim strparam2 As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strCbotax, 0)
                    '    ds2 = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam2, "Tax")
                    '    If Not ds2 Is Nothing Then
                    '        If ds2.Tables("Tax").Rows.Count > 0 Then
                    '            strRate = RepNull(ds.Tables("DCSItemDet").Rows(0)("itemrate")) / (1 + (RepNull(ds2.Tables("Tax").Rows(0)("Tax") / 100)))
                    '        End If
                    '    End If
                End If
                strRateType = RepNull(ds.Tables("DCSItemDet").Rows(0)("RateType"))
                strFixedRate = RepNull(ds.Tables("DCSItemDet").Rows(0)("itemrate"))
                If ds.Tables("DCSItemDet").Rows(0)("RateType") = 1 Then
                    strIDisc = 0
                    strCDisc = 0
                    strSaleRate = CDec(strRate)
                Else
                    strSaleRate = CDec(strRate) - ((CDec(strRate) / 100) * RepNull(ds.Tables("DCSItemDet").Rows(0)("idisc"))) - ((CDec(strRate) / 100) * RepNull(ds.Tables("DCSItemDet").Rows(0)("cdisc")))
                    strIDisc = RepNull(ds.Tables("DCSItemDet").Rows(0)("idisc"))
                    strCDisc = RepNull(ds.Tables("DCSItemDet").Rows(0)("cdisc"))
                End If
                strAmount = RepNull(ds.Tables("DCSItemDet").Rows(0)("quantity")) * CDec(strSaleRate)

                strPartNumber = RepNull(ds.Tables("DCSItemDet").Rows(0)("partnumber"))
                strItemID = RepNull(ds.Tables("DCSItemDet").Rows(0)("itemid"))
                strUOMName = RepNull(ds.Tables("DCSItemDet").Rows(0)("uomname"))
                strUOMID = RepNull(ds.Tables("DCSItemDet").Rows(0)("uomid"))
                strQuantity = RepNull(ds.Tables("DCSItemDet").Rows(0)("quantity"))
                strScale = RepNull(ds.Tables("DCSItemDet").Rows(0)("Scale"))
                strName = RepNull(ds.Tables("DCSItemDet").Rows(0)("ItemDesc"))
                strSerialNoType = RepNull(ds.Tables(0).Rows(0)("SerialNoType"))
                strSerialNoName = RepNull(ds.Tables(0).Rows(0)("SerialNoName"))
                intIsService = RepNull(ds.Tables(0).Rows(0)("IsService"))
                strItemDesc = ds.Tables(0).Rows(0)("ItemDescription")
                IntCommodityID = ds.Tables(0).Rows(0)("CommodityID")
                dblCommodityCode = ds.Tables(0).Rows(0)("Commoditycode")
            End If
        End If
        retstring = strAmountVat & "^" & strTaxID & "^" & strRate & "^" & strRateType & "^" & strSaleRate & "^" & strIDisc & "^" & strCDisc & "^" & strName & "^" & strFixedRate & "^" & strItemID & "^" & strUOMName & "^" & strUOMID & "^" & strQuantity & "^" & strAmount & "^" & strScale & "^" & strSerialNoType & "^" & strSerialNoName & "^" & intIsService & "^" & strItemDesc & "^" & strPartNumber & "^" & IntCommodityID & "^" & dblCommodityCode
        Return retstring
        Return retstring
    End Function
    <WebMethod(enableSession:=True)> _
    Public Function GetCustomerAddress(ByVal strParam As String) As String
        Dim strAdd1 As String = ""
        Dim strAdd2 As String = ""
        Dim strCity As String = ""
        Dim strPincode As String = ""
        Dim intStateID As Integer
        Dim intGSTApplicable As Integer
        Dim intGSTBillType As Integer
        Dim intCountryID As Integer
        Dim intIdeatecInchargeID As Integer
        Dim strIdeatecIncharge As String
        Dim strGSTNo As String = ""

        Dim ds2 As New DataSet
        ds2 = dbac.fn_sp_DataSetTblNm("SP_02211_S_CustomerAddress", strParam, "CustAddress")
        If Not ds2 Is Nothing Then
            If ds2.Tables("CustAddress").Rows.Count > 0 Then
                strAdd1 = RepNull(ds2.Tables("CustAddress").Rows(0)("Address1"))
                strAdd2 = RepNull(ds2.Tables("CustAddress").Rows(0)("Address2"))
                strCity = RepNull(ds2.Tables("CustAddress").Rows(0)("City"))
                strPincode = RepNull(ds2.Tables("CustAddress").Rows(0)("Pincode"))
                intStateID = RepNull(ds2.Tables("CustAddress").Rows(0)("StateID"))
                intGSTApplicable = RepNull(ds2.Tables("CustAddress").Rows(0)("GSTApplicable"))
                intGSTBillType = RepNull(ds2.Tables("CustAddress").Rows(0)("GSTBillType"))
                intCountryID = RepNull(ds2.Tables("CustAddress").Rows(0)("CountryID"))
                intIdeatecInchargeID = RepNull(ds2.Tables("CustAddress").Rows(0)("IdeatecInchargeID"))
                strIdeatecIncharge = ds2.Tables("CustAddress").Rows(0)("IdeatecIncharge")
                strGSTNo = ds2.Tables("CustAddress").Rows(0)("GSTNo")
            End If
        End If
        Return strAdd1 & "^" & strAdd2 & "^" & strCity & "^" & strPincode & "^" & intStateID & "^" & intGSTApplicable & "^" & intGSTBillType & "^" & intCountryID & "^" & intIdeatecInchargeID & "^" & strIdeatecIncharge & "^" & strGSTNo
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function sb_FixedrateTax(ByVal strParam As String) As String
        Dim strParamsplit() As String = strParam.Split("#")
        Dim ds2 As New DataSet
        Dim strparam2 As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strParamsplit(0), 0)
        ds2 = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam2, "Tax")
        If Not ds2 Is Nothing Then
            If ds2.Tables("Tax").Rows.Count > 0 Then
                Return CDbl(strParamsplit(1)) / CDbl((1 + (ds2.Tables("Tax").Rows(0)("Tax") / 100)))
            End If
        End If
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnExecutives(ByVal searchtest As String) As String
        Try
            Dim ds As Data.DataSet
            Dim strData As String = ""
            Dim ret As String = ""
            strData = dbac.fn_concat("BranchID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            strData &= dbac.fn_concat("ExecutiveName ", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_01500_S_Executives", strData, "Executive")
            Dim cv As New ConvertDtToStr
            ret = cv.ConvertDtToStr(ds.Tables("Executive"), "Name", "ExecutiveID")

            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnCheckStock_WithOLSOPendingQty(ByVal strAsOnDate As String, ByVal strVoucherID As String) As String
        Dim strParams As String
        Dim strErrMsg As String = ""

        Dim dt As DataTable
        Dim drRow() As DataRow
        Dim dsStock As DataSet

        Dim arData As New ArrayList
        Dim arSQL As New ArrayList
        Dim arTblNm As New ArrayList

        dt = CType(HttpContext.Current.Session("SessSI" & "_" & Guidid), DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
        drRow = dbac.fn_UpdateDetail_Dt_DX(dt)
        If drRow.Length > 0 Then
            For intI As Integer = 0 To drRow.Length - 1
                If drRow(intI)("isservice") = 0 Then
                    strParams = dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strAsOnDate, 1)
                    strParams &= dbac.fn_concat("FYear ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
                    strParams &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drRow(intI)("ItemID"), 1)
                    strParams &= dbac.fn_concat("skipROL", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1) 'IsBook = 1 -->Not To consider Re OrderLevel
                    strParams &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                    strParams &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.INVOICE, 0)

                    arData.Add(strParams)
                    arSQL.Add("SP_OL_00002_S_CheckStockAvail")
                    arTblNm.Add("Stock" & CStr(intI))
                End If
            Next
            dsStock = dbac.fn_sp_DataSetTblNm(arSQL, arData, arTblNm)

            If Not dsStock Is Nothing Then
                For intLoop As Integer = 0 To drRow.Length - 1
                    If drRow(intLoop)("isservice") = 0 Then
                        If dsStock.Tables("Stock" & CStr(intLoop)).Rows.Count > 0 Then
                            If Val(drRow(intLoop)("Qty")) > dsStock.Tables("Stock" & CStr(intLoop)).Rows(0)("Stock") Then
                                'strErrMsg = "Part Num :: Few Qty in Reservation, you can use up to XX uom \n"
                                'strErrMsg &= drRow(intLoop)("PartNumber") & " - Qty Should be < =" & dsStock.Tables("Stock" & CStr(intLoop)).Rows(0)("Stock") & "(Current Stock)" & Chr(13)
                                strErrMsg &= drRow(intLoop)("PartNumber") & " already referred in Online Sales, So Check your current branch stock " & Chr(13)
                            End If
                        Else
                            strErrMsg &= "No Stock Available \n"
                        End If
                    End If
                Next
            End If
        End If
        Return strErrMsg
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnProformaInvoiceNO(ByVal searchtest As String, ByVal strCustomerID As String, ByVal strAgainstID As String) As String
        Try
            Dim ds As Data.DataSet
            Dim strData As String = ""
            Dim ret As String = ""
            strData = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            strData &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
            strData &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strCustomerID, 1)
            strData &= dbac.fn_concat("AgainstID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strAgainstID, 1)
            strData &= dbac.fn_concat("ProInvNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0)
            ds = dbac.fn_sp_DataSetTblNm("USP_10101_S_ProformaInvoiceNo", strData, "ProInvNo")
            Dim cv As New ConvertDtToStr
            ret = cv.ConvertDtToStr(ds.Tables("ProInvNo"), "No", "ProformaInvoiceID")
            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try

    End Function


    <WebMethod(EnableSession:=True)> _
    Public Function fnSerialNoHandling(ByVal intAgainst As Integer) As String
        Try
            Dim dsSerial As New DataSet
            Dim intIndexi As Integer
            Dim intIndexj As Integer
            Dim bolSer As Boolean = False
            Dim strErrMsg As String = ""
            Dim strData As String = ""
            Dim arSql As New ArrayList
            Dim arData As New ArrayList
            Dim arTabNme As New ArrayList

            Dim dtInvoice As DataTable
            dtInvoice = CType(HttpContext.Current.Session("SessSI" & "_" & Guidid), DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            Dim dtSerialnoSummary As DataTable = CType(HttpContext.Current.Session("DT_InvoiceSNoSummary" & "_" & Guidid), System.Data.DataTable)
            'SerialNoType
            Dim drINV() As DataRow
            drINV = dtInvoice.Select("SerialNoType <>" & 0 & " AND ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
            For intIndexi = 0 To drINV.Length - 1
                For intIndexj = 0 To dtSerialnoSummary.Rows.Count - 1
                    If CInt(drINV(intIndexi)("ItemId")) = CInt(dtSerialnoSummary.Rows(intIndexj)("ItemId")) Then
                        bolSer = True
                        Exit For
                    End If
                Next
                If bolSer = False Then
                    If intAgainst = 1 Then
                        strErrMsg &= "This " & drINV(intIndexi)("partNumber") & " Should be Serial No " & Chr(13)
                    Else
                        strErrMsg &= "This " & drINV(intIndexi)("NO") & "-" & drINV(intIndexi)("partNumber") & " Should be Serial No " & Chr(13)
                    End If

                End If
                bolSer = False
            Next

            If strErrMsg <> "" Then
                Return strErrMsg
            Else
                Return ""
            End If

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function GetSoDelData(ByVal strParam As String) As String
        Dim strSaleOrderDetailID As String = ""
        Dim strDeliveryAddress As String
        Dim strExecutiveID As String
        Dim strExecutiveName As String
        Dim retstring As String = ""

        Dim ds As Data.DataSet
        ds = dbac.fn_sp_DataSetTblNm("SP_20376_S_SaleOrderExecutive", strParam, "SODelDet")

        If Not ds Is Nothing Then
            If Not ds.Tables("SODelDet") Is Nothing Then
                If ds.Tables("SODelDet").Rows.Count > 0 Then
                    strDeliveryAddress = ds.Tables("SODelDet").Rows(0)("DeliveryAddress")
                    strExecutiveID = ds.Tables("SODelDet").Rows(0)("ExecutiveID")
                    strExecutiveName = ds.Tables("SODelDet").Rows(0)("ExecutiveName")
                End If
            End If
        End If
        '& "," & strPartNumber
        retstring = strDeliveryAddress & "^" & strExecutiveID & "^" & strExecutiveName
        Return retstring
    End Function




    <WebMethod(EnableSession:=True)> _
    Public Function fnGetItemList(ByVal searchtest As String, ByVal SaleOrderID As String, ByVal CurSaleID As String, ByVal strAgainsBill As String) As String
        Dim ds As Data.DataSet
        Dim strParam As String = ""
        Dim cv As New ConvertDtToStr
        Dim ret As String = ""
        If strAgainsBill = "2" Then
            strParam = dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
            strParam &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, SaleOrderID, 1)
            strParam &= dbac.fn_concat("CurrentSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CurSaleID, 0)
            ds = dbac.fn_sp_DataSetTblNm("sp_00487_S_SOItemName", strParam, "SOPartNo")
            ret = cv.ConvertDtToStr(ds.Tables("SOPartNo"), "ItemCode", "SaleOrderDetailID")
        ElseIf strAgainsBill = "3" Then
            strParam = dbac.fn_concat("PartNumber", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
            strParam &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, SaleOrderID, 1)
            strParam &= dbac.fn_concat("CurrentSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CurSaleID, 0)
            ds = dbac.fn_sp_DataSetTblNm("sp_00487_S_DCItemName", strParam, "DCPartNo")
            ret = cv.ConvertDtToStr(ds.Tables("DCPartNo"), "ItemCode", "DCSaleDetailID")
        ElseIf strAgainsBill = "1" Then
            strParam = dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_ItemSearchItemName", strParam, "ag")
            ret = cv.ConvertDtToStr(ds.Tables("ag"), "PartNumber", "itemid")
        End If
        Return ret
    End Function


    <WebMethod(EnableSession:=True)> _
    Public Function GetDataIdeatechIncharge(ByVal searchtest As String) As String
        Try
            Dim ds As Data.DataSet
            Dim strData As String = ""
            Dim ret As String = ""
            strData = dbac.fn_concat("BranchID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            strData &= dbac.fn_concat("ExecutiveName ", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_01213_S_Executives", strData, "Executive")
            Dim cv As New ConvertDtToStr
            ret = cv.ConvertDtToStr(ds.Tables("Executive"), "Name", "ExecutiveID")

            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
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


