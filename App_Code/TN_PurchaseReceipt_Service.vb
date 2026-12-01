Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    <System.Web.Script.Services.ScriptService()> _
Public Class TN_PurchaseReceipt_Service
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    Dim dbac As New ClsDBAccess.ClsDBAccess
    Dim inti As Int16
    Dim intj As Integer
    Dim ds As New DataSet
    Dim strResult As String = ""
    Dim dt, dtother, dttax, dtothrExpense As System.Data.DataTable
    Dim arDr() As Data.DataRow
    Dim strRetval1 As String = ""
    Dim strError As String = ""
    Dim lngSearchList As New SearchList
    Dim Guidid As String = ""
    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Try
            If strparam = "" Then
                Return ""
            End If
            'SerialNo Declaration

            Dim strErrMsgSerialNo As String = ""
            Dim intPurReceiptID As Long
            Dim strPurReceiptNoID As String = ""
            Dim strResult1 As String = ""
            Dim strDetData As String = ""

            Dim STRDATA As String, ardata As New ArrayList
            Dim ardatadet As New ArrayList
            Dim arsql As New ArrayList
            Dim arsqldet As New ArrayList
            Dim intVat As Boolean
            Dim intGST As Boolean
            Dim totalqty As Decimal = 0
            Dim dbltotalamt As Double = 0
            Dim dbltotothamt As Double = 0
            Dim dbltotgrandamt As Double = 0
            Dim dblamtother As Double = 0
            Dim dblamtitem As Double = 0
            Dim dblamttax As Double = 0
            Dim dbltottaxamt As Double = 0
            Dim dblOtherTaxValue As Double = "0.00"
            Dim dblNonTaxabletotothamt As Double = 0
            Dim dblTaxabletotothamt As Double = 0

            Dim dbltototheexamt As Double = 0
            Dim dbltotAmtExp As Double = 0
            Dim dblCostPrice As Double = 0
            Dim taxExtra As Boolean

            Dim dblAmountItem As Double
            Dim dblWOTItemAmt As Double
            Dim dblItemtotalamt As Double
            Dim dbltotalItemAmount As Double
            Dim dblTaxAmt As Double
            Dim strretval As String = ""
            Dim strE1Sales As String
            Dim strUomCtrl As String
            Dim dsPurDetID As New DataSet

            Dim strResPurUp As Long

            Dim qtysplit() As String = strparam.Split("^")
            'strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            strparam = qtysplit(0)
            strE1Sales = qtysplit(2)
            strUomCtrl = qtysplit(3)
            Guidid = qtysplit(4)
            Dim strPurchaseVoucherType As String = dbac.fn_StrRetVal(strparam, "PurchaseType")
            Dim strDate As String = dbac.fn_StrRetVal(strparam, "PRDate")
            Dim intStockPointID As Integer = dbac.fn_StrRetVal(strparam, "StockPointID")

            Dim stocksplit() As String = strparam.Split("~")
            Dim strstockparam As String
            strstockparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            strstockparam &= stocksplit(7) '& "~" & stocksplit(2) & "~" & stocksplit(1)

            Dim astrVat() As String = strparam.Split("~")
            Dim astrVat2() As String = astrVat(14).Split("$")
            Dim astrVat3() As String = astrVat(22).Split("$")
            intVat = astrVat2(2)
            intGST = astrVat3(2)
            'Get the TaxXtra Fild
            Dim astrXtr() As String = strparam.Split("~")
            Dim astrXtr2() As String = astrVat(19).Split("$")
            taxExtra = astrXtr2(2)
            Dim intGSTScheme As Integer = dbac.fn_StrRetVal(strparam, "GSTScheme")

            dt = CType(HttpContext.Current.Session("SessPurReceipt" & "_" & Guidid), System.Data.DataTable)
            dtother = CType(HttpContext.Current.Session("PurRep_OthCharge" & "_" & Guidid), System.Data.DataTable)
            dttax = CType(HttpContext.Current.Session("purRectax" & "_" & Guidid), System.Data.DataTable)
            dtothrExpense = CType(HttpContext.Current.Session("PurRep_OthExpenses" & "_" & Guidid), System.Data.DataTable)

            'SerialNo DataTable
            Dim dtSnoSummary As DataTable = CType(HttpContext.Current.Session("DT_PurReceiptSNoSummary" & "_" & Guidid), DataTable)
            Dim drSno() As DataRow
            drSno = dbac.fn_UpdateDetail_Dt_DX(dtSnoSummary)

            strErrMsgSerialNo = fnSerialNoHandling()
            If strErrMsgSerialNo <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERECEIPT, "", "", 1, strErrMsgSerialNo)
                Return strErrMsgSerialNo
            End If


            If (Not HttpContext.Current.Session("SessPurReceipt" & "_" & Guidid) Is Nothing) Then
                For intj = 0 To dt.Rows.Count - 1
                    totalqty += CDec(dt.Rows(intj)("Qty"))
                    dbltotalamt = CDec(dt.Rows(intj)("Qty")) * CDbl(dt.Rows(intj)("Rate"))
                    'If intVat = True Then
                    '    dblAmountItem = dbltotalamt / (1 + (CDbl(dt.Rows(intj)("TaxPercent")) / 100))
                    'Else
                    '    dblAmountItem = dbltotalamt / (1 + (CDbl(dttax.Rows(0)("%")) / 100))
                    'End If

                    'Calc Amount based TaxXtra field
                    If taxExtra = True Then
                        If intVat = True Or intGST = True Then
                            dblAmountItem = dbltotalamt
                        Else
                            dblAmountItem = dbltotalamt
                        End If

                    Else
                        If intGSTScheme = 1 Or intGSTScheme = 5 Then
                            If intVat = True Or intGST = True Then
                                dblAmountItem = dbltotalamt / (1 + (CDbl(dt.Rows(intj)("TaxPercent")) / 100))
                            Else
                                dblAmountItem = dbltotalamt / (1 + (CDbl(dttax.Rows(0)("%")) / 100))
                            End If
                        Else
                            If intVat = True Or intGST = True Then
                                dblAmountItem = dbltotalamt
                            Else
                                dblAmountItem = dbltotalamt
                            End If
                        End If
                    End If

                    dblWOTItemAmt += dblAmountItem
                Next

                If strPurchaseVoucherType = 2 Then
                    If CDbl(dttax.Rows(0)("%")) > 0 Then
                        strError = "Tax Percent should be 0"
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERECEIPT, "", "", 1, strError)
                        Return strError
                    End If
                End If


                If (Not HttpContext.Current.Session("SessPurReceipt" & "_" & Guidid) Is Nothing) Then
                    dt = CType(HttpContext.Current.Session("SessPurReceipt" & "_" & Guidid), System.Data.DataTable)
                    If dt.Rows.Count > 0 Then
                        arDr = dbac.fn_UpdateDetail_Dt_DX(dt)
                        For intj = 0 To arDr.Length - 1
                            If CDbl(arDr(intj)("Rate")) <= 0 Or CStr(arDr(intj)("Rate")) = "" Then
                                'strRetval1 &= "Rate Should be Greater than Zero for Item " & arDr(intj)("Partnumber") & Chr(13)
                                strRetval1 &= "PONO :" & arDr(intj)("PONO") & " - " & arDr(intj)("Partnumber") & " - " & "  Rate Should be > 0 " & Chr(13)
                            End If
                            If strUomCtrl = "1" Then
                                If CDbl(arDr(intj)("BaseRate")) <= 0 Or CStr(arDr(intj)("BaseRate")) = "" Then
                                    strRetval1 &= "PONO :" & arDr(intj)("PONO") & " - " & arDr(intj)("Partnumber") & " - " & "  BaseRate Should be > 0 " & Chr(13)
                                End If
                                If CDbl(arDr(intj)("BaseQty")) <= 0 Or CStr(arDr(intj)("BaseQty")) = "" Then
                                    strRetval1 &= "PONO :" & arDr(intj)("PONO") & " - " & arDr(intj)("Partnumber") & " - " & "  BaseQty Should be > 0 " & Chr(13)
                                End If
                            End If
                        Next
                        If strRetval1 <> "" Then
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERECEIPT, "", "", 1, strRetval1)
                            Return strRetval1
                        End If
                    End If
                End If

                Dim Dvother() As Data.DataRow
                Dvother = dtother.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
                If (Not HttpContext.Current.Session("PurRep_OthCharge" & "_" & Guidid) Is Nothing) Then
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

                'If (Not HttpContext.Current.Session("PurRep_OthCharge") Is Nothing) Then
                '    For intj = 0 To dtother.Rows.Count - 1
                '        If dtother.Rows(intj)("OtherAmount") > 0 Then
                '            dbltotothamt += CDbl(dtother.Rows(intj)("OtherAmount"))
                '        End If
                '    Next
                'End If


                If (Not HttpContext.Current.Session("purRectax" & "_" & Guidid) Is Nothing) Then
                    For intj = 0 To dttax.Rows.Count - 1
                        'dbltottaxamt += (dttax.Rows(intj)("Ass.Value") / 100) * dttax.Rows(intj)("%")
                        dbltottaxamt += dttax.Rows(intj)("Amount")
                        If dttax.Rows(intj)("TaxTypeID") <> 3 Then
                            dbltotalItemAmount += dttax.Rows(intj)("Ass.Value")
                        End If

                    Next
                End If

                'Calc Amt & Tax base TaxXtra
                Dim DvotherExp() As Data.DataRow
                DvotherExp = dtothrExpense.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
                If (Not HttpContext.Current.Session("PurRep_OthExpenses" & "_" & Guidid) Is Nothing) Then
                    For intj = 0 To DvotherExp.Length - 1
                        If DvotherExp(intj)("OtherAmount") <> 0 Then
                            dbltototheexamt += CDbl(DvotherExp(intj)("OtherAmount"))
                        End If
                    Next
                End If

                'dbltotgrandamt = dblWOTItemAmt + dbltotothamt + dbltottaxamt
                'dbltotgrandamt = dbltotalItemAmount + dblNonTaxabletotothamt + dbltottaxamt '+ dbltototheexamt
                If intGSTScheme <> 2 And intGSTScheme <> 3 And intGSTScheme <> 4 Then
                    dbltotgrandamt = dbltotalItemAmount + dblNonTaxabletotothamt + dbltottaxamt '+ dbltototheexamt
                    strparam = dbac.fn_StrReplace(strparam, "TotalAmount", dbltotalItemAmount - dblTaxabletotothamt)
                Else
                    dbltotgrandamt = dblWOTItemAmt + dblNonTaxabletotothamt + dbltottaxamt + dblTaxabletotothamt '+ dbltototheexamt
                    strparam = dbac.fn_StrReplace(strparam, "TotalAmount", dblWOTItemAmt)
                End If
                strparam = dbac.fn_StrReplace(strparam, "BranchID", HttpContext.Current.Session("BranchID"))
                strparam = dbac.fn_StrReplace(strparam, "TotalQuantity", totalqty)
                'strparam = dbac.fn_StrReplace(strparam, "TotalAmount", dblWOTItemAmt)
                'strparam = dbac.fn_StrReplace(strparam, "TotalAmount", dbltotalItemAmount - dblTaxabletotothamt)
                strparam = dbac.fn_StrReplace(strparam, "TotalTaxAmount", dbltottaxamt)
                strparam = dbac.fn_StrReplace(strparam, "TotalOtherAmount", dbltotothamt)
                strparam = dbac.fn_StrReplace(strparam, "GrandTotalAmount", dbltotgrandamt)

                'strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))
                'strparam = strparam.Replace("totqty", totalqty)
                'strparam = strparam.Replace("totamt", dbltotalamt)
                'strparam = strparam.Replace("tottaxamt", dbltottaxamt)
                'strparam = strparam.Replace("totothamt", dbltotothamt)
                'strparam = strparam.Replace("grandamt", dbltotgrandamt)
                strparam &= dbac.fn_concat("CreatedExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 1)
                strparam &= dbac.fn_concat("TotalExpensesAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dbltototheexamt, 0)


                If strPurchaseVoucherType = 1 Then
                    Dim intAgainst As Integer

                    Dim hidpodate As Date
                    Dim astrAgainst() As String = strparam.Split("~")
                    Dim astrAgainst2() As String = astrAgainst(16).Split("$")
                    intAgainst = CInt(astrAgainst2(2))
                    Dim astrpodate() As String = astrAgainst(2).Split("$")
                    hidpodate = CDate(astrpodate(2))

                    Dim strPurRecId As String = dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 0)
                    Dim ChkResult As String = CheckQtyBeforeInsertUpdate(strPurRecId, strstockparam, intAgainst, qtysplit(1), "I", stocksplit(7) & "~", hidpodate, strUomCtrl)
                    If ChkResult <> "" Then
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERECEIPT, "", "", 1, ChkResult)
                        Return ChkResult
                    End If

                End If


                dbac.OpenDatabase()
                dbac.BeginDBTransaction()



                '      strResult1 = dbac.fn_sp_ExecuteScalar("SP_00392_I_MasPurReceipt", strparam)

                'Dim astrResult() As String = strResult1.Split(":")
                'intPurReceiptID = Convert.ToInt16(astrResult(0))
                'strPurReceiptNoID = Convert.ToInt16(astrResult(1))

                ardata.Add(strparam)
                arsql.Add("SP_00392_I_MasPurReceipt")


                If CDbl(Math.Round(CDbl(dbltotgrandamt), 2)) <= 0 Then
                    strretval = "Grand Total Amount should be greater than zero"
                End If


                If strretval <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERECEIPT, "", "", 1, strretval)
                    Return strretval
                End If

                For intj = 0 To Dvother.Length - 1
                    dblOtherTaxValue = 0
                    'If (Not HttpContext.Current.Session("PurRep_OthCharge") Is Nothing) Then
                    'For intj = 0 To dtother.Rows.Count - 1
                    STRDATA = dbac.fn_concat("PurchaseReceiptOtherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                    STRDATA &= dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                    Dim strOtherID() As String = Dvother(intj)("OtherCharges_Id").ToString.Split("/")
                    STRDATA &= dbac.fn_concat("OtherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strOtherID(0), 1)
                    STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dvother(intj)("OtherAmount"), 1)
                    Dim strOtherTaxID() As String = Dvother(intj)("Tax_Id").ToString.Split("/")

                    If strOtherTaxID(0) <> "-1" Then
                        STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strOtherTaxID(0), 1)
                    Else
                        STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                    End If

                    'If strOtherTaxID(0) <> "-1" Then
                    '    dblOtherTaxValue = Format((Dvother(intj)("OtherAmount") / 100) * Dvother(intj)("TaxPercent"), "F")
                    'End If
                    If intGSTScheme <> 2 And intGSTScheme <> 3 And intGSTScheme <> 4 Then
                        If strOtherTaxID(0) <> "-1" Then
                            dblOtherTaxValue = Format((Dvother(intj)("OtherAmount") / 100) * Dvother(intj)("TaxPercent"), "F")
                        End If
                    Else
                        dblOtherTaxValue = 0
                    End If

                    STRDATA &= dbac.fn_concat("TaxValue", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dblOtherTaxValue, 0)

                    '  strResult = dbac.fn_sp_ExecuteScalar("SP_00403_IU_PurRecOtherCharge", STRDATA)

                    ardata.Add(STRDATA)
                    arsql.Add("SP_00403_IU_PurRecOtherCharge")
                Next
                'Calcluate AmtExpense
                For intj = 0 To DvotherExp.Length - 1
                    'If (Not HttpContext.Current.Session("PurRep_OthCharge") Is Nothing) Then
                    'For intj = 0 To dtother.Rows.Count - 1
                    STRDATA = dbac.fn_concat("PurChaseReceiptExpenseID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                    '   STRDATA &= dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intPurReceiptID, 1)autonumid
                    STRDATA &= dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)

                    STRDATA &= dbac.fn_concat("OtherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, DvotherExp(intj)("OtherCharges_Id"), 1)
                    STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DvotherExp(intj)("OtherAmount"), 0)
                    ' strResult = dbac.fn_sp_ExecuteScalar("USP_00403_IU_PurRecOtherExpenses", STRDATA)
                    ardata.Add(STRDATA)
                    arsql.Add("USP_00403_IU_PurRecOtherExpenses")
                Next

                ' End If
                If (Not HttpContext.Current.Session("purRectax" & "_" & Guidid) Is Nothing) Then
                    For inti = 0 To dttax.Rows.Count - 1
                        STRDATA = dbac.fn_concat("PurchaseReceiptTaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                        'STRDATA &= dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intPurReceiptID, 1)
                        STRDATA &= dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)

                        STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dttax.Rows(inti)("TaxID"), 1)
                        STRDATA &= dbac.fn_concat("Percent", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dttax.Rows(inti)("%"), 1)
                        STRDATA &= dbac.fn_concat("Value", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Math.Round(CDbl(dttax.Rows(inti)("Ass.Value")), 2), 1)
                        'STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Math.Round((CDbl(dttax.Rows(inti)("Ass.Value")) / 100) * CDbl(dttax.Rows(inti)("%")), 2), 1)
                        STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Math.Round(CDbl(dttax.Rows(inti)("Amount")), 2), 1)
                        STRDATA &= dbac.fn_concat("TaxTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dttax.Rows(inti)("TaxTypeID"), 1)
                        STRDATA &= dbac.fn_concat("ClassificationID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dttax.Rows(inti)("ClassificationID"), 0)
                        '  strResult = dbac.fn_sp_ExecuteScalar("SP_00404_IU_txPurReceipt_Tax", STRDATA)
                        ardata.Add(STRDATA)
                        arsql.Add("SP_00404_IU_txPurReceipt_Tax")
                    Next
                End If
                'Dim Dv As New Data.DataView
                'Dv = dt.DefaultView
                'Dv.RowFilter = "ICURRENT_AMD<>'D'"

                If totalqty <= 0 Then
                    strretval = "Caution: It seems you have double clicked, here after kindly click once."
                End If
                If strretval <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERECEIPT, "", "", 1, strretval)
                    Return strretval
                End If

                For inti = 0 To dt.Rows.Count - 1
                    Dim strID As String, strDetID As String
                    If IsDBNull(dt.Rows(inti)("POID")) Then
                        strID = ""
                    ElseIf CStr(dt.Rows(inti)("POID")) = "0" Or CStr(dt.Rows(inti)("POID")) = "" Then
                        strID = ""
                    Else
                        strID = dt.Rows(inti)("POID")
                    End If
                    If IsDBNull(dt.Rows(inti)("POItem_PODetailId_id")) Then
                        strDetID = ""
                    ElseIf CStr(dt.Rows(inti)("POItem_PODetailId_id")) = "-1" Or CStr(dt.Rows(inti)("POItem_PODetailId_id")) = "0" Then
                        strDetID = ""
                    Else
                        Dim strparamdata As String
                        Dim strsplit() As String
                        strparamdata = dt.Rows(inti)("POItem_PODetailId_id")
                        strsplit = strparamdata.Split(":")
                        'strDetID = strsplit(1)
                        strDetID = strsplit(0)
                    End If

                    'Calc Amt and Tax& Amt Based on TaxXtra
                    If taxExtra = True Then
                        If intGSTScheme = 1 Or intGSTScheme = 5 Then
                            If intVat = True Or intGST = True Then
                                dblItemtotalamt = CDbl(dt.Rows(inti)("Amount"))
                                dblTaxAmt = (dblItemtotalamt / 100) * dt.Rows(inti)("TaxPercent")
                            Else
                                dblItemtotalamt = CDbl(dt.Rows(inti)("Amount"))
                                dblTaxAmt = (dblItemtotalamt / 100) * dttax.Rows(0)("%")
                            End If
                        Else
                            If intVat = True Or intGST = True Then
                                dblItemtotalamt = CDbl(dt.Rows(inti)("Amount"))
                                dblTaxAmt = 0
                            Else
                                dblItemtotalamt = CDbl(dt.Rows(inti)("Amount"))
                                dblTaxAmt = 0
                            End If
                        End If
                    Else
                        If intGSTScheme = 1 Or intGSTScheme = 5 Then
                            If intVat = True Or intGST = True Then
                                dblItemtotalamt = CDbl(dt.Rows(inti)("Amount")) / (1 + (CDbl(dt.Rows(inti)("TaxPercent")) / 100))
                                dblTaxAmt = (dblItemtotalamt / 100) * dt.Rows(inti)("TaxPercent")
                            Else
                                dblItemtotalamt = CDbl(dt.Rows(inti)("Amount")) / (1 + (CDbl(dttax.Rows(0)("%")) / 100))
                                dblTaxAmt = (dblItemtotalamt / 100) * dttax.Rows(0)("%")
                            End If
                        Else
                            If intVat = True Or intGST = True Then
                                dblItemtotalamt = CDbl(dt.Rows(inti)("Amount"))
                                dblTaxAmt = 0
                            Else
                                dblItemtotalamt = CDbl(dt.Rows(inti)("Amount"))
                                dblTaxAmt = 0
                            End If
                        End If

                    End If

                    'If intVat = True Then
                    '    dblItemtotalamt = CDbl(dt.Rows(inti)("Amount")) / (1 + (CDbl(dt.Rows(inti)("TaxPercent")) / 100))
                    '    dblTaxAmt = (dblItemtotalamt / 100) * dt.Rows(inti)("TaxPercent")
                    'Else
                    '    dblItemtotalamt = CDbl(dt.Rows(inti)("Amount")) / (1 + (CDbl(dttax.Rows(0)("%")) / 100))
                    '    dblTaxAmt = (dblItemtotalamt / 100) * dttax.Rows(0)("%")
                    'End If

                    dblamtother = ((dblItemtotalamt * dbltotothamt) / dblWOTItemAmt)

                    dbltotAmtExp = ((dblItemtotalamt * dbltototheexamt) / dblWOTItemAmt)
                    'dblCostPrice = ((dblItemtotalamt + dblTaxAmt + dbltotAmtExp + dblamtother) / CDbl(dt.Rows(inti)("BaseQty")))
                    'CostPrice Should be calculated excluding tax 21-Sep-2017 Umai
                    dblCostPrice = ((dblItemtotalamt + dbltotAmtExp + dblamtother) / CDbl(dt.Rows(inti)("BaseQty")))
                    dblamtitem = dblItemtotalamt + dblamtother + dblTaxAmt '+ dbltotAmtExp

                    Dim strDiscountPercent As Double
                    Dim StrDiscountAmount As Double
                    If IsDBNull(dt.Rows(inti)("DiscountPercent")) Then
                        strDiscountPercent = 0
                    Else
                        strDiscountPercent = dt.Rows(inti)("DiscountPercent")
                    End If
                    If IsDBNull(dt.Rows(inti)("DiscountAmount")) Then
                        StrDiscountAmount = 0
                    Else
                        StrDiscountAmount = dt.Rows(inti)("DiscountAmount")
                    End If

                    Dim strItemRate As Double
                    If IsDBNull(dt.Rows(inti)("ItemRate")) Then
                        strItemRate = 0
                    Else
                        strItemRate = dt.Rows(inti)("ItemRate")
                    End If


                    STRDATA = dbac.fn_concat("PurchaseReceiptDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                    'shan dt.Rows(inti)("PurReceiptDetailid")
                    'STRDATA &= dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intPurReceiptID, 1)
                    STRDATA &= dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)


                    STRDATA &= dbac.fn_concat("PurchaseOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strID, 1)
                    STRDATA &= dbac.fn_concat("PurchaseOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strDetID, 1)
                    STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("ItemId"), 1)
                    STRDATA &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(inti)("Rate"), 1)
                    STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("BaseQty"), 1)
                    STRDATA &= dbac.fn_concat("Amount_Item", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dblItemtotalamt, 1)
                    ' STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dblTaxAmt, 1)
                    If intGSTScheme <> 2 And intGSTScheme <> 3 And intGSTScheme <> 4 Then
                        STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dblTaxAmt, 1)
                    Else
                        STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 1)
                    End If
                    'STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, ((dt.Rows(inti)("Rate") * dt.Rows(inti)("Qty")) / 100) * dt.Rows(inti)("TaxPercent"), 1)
                    STRDATA &= dbac.fn_concat("Amount_Other", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dblamtother, 1)
                    STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dblamtitem, 1)
                    STRDATA &= dbac.fn_concat("RateType", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, dt.Rows(inti)("RateType"), 1)
                    STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("TaxID"), 1)

                    STRDATA &= dbac.fn_concat("Trans_Scale ", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("Uomscale"), 1)
                    STRDATA &= dbac.fn_concat("Trans_UOMID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("UOMID"), 1)
                    STRDATA &= dbac.fn_concat("Trans_Quantity ", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("Qty"), 1)
                    STRDATA &= dbac.fn_concat("Trans_Rate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(inti)("BaseRate"), 1)
                    STRDATA &= dbac.fn_concat("Amount_Expenses", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dbltotAmtExp, 1)
                    STRDATA &= dbac.fn_concat("CostPrice", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dblCostPrice, 1)
                    STRDATA &= dbac.fn_concat("Packing", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("Packing"), 1)
                    STRDATA &= dbac.fn_concat("CommodityID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("CommodityID"), 1)
                    STRDATA &= dbac.fn_concat("DiscountPercent", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, strDiscountPercent, 1)
                    STRDATA &= dbac.fn_concat("DiscountAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, StrDiscountAmount, 1)
                    STRDATA &= dbac.fn_concat("ItemRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, strItemRate, 0)
                    ardata.Add(STRDATA)
                    arsql.Add("SP_00393_IU_TraPurReceipt")

                    '  strResult = dbac.fn_sp_ExecuteScalar("SP_00393_IU_TraPurReceipt", STRDATA)

                    Dim intPurReceiptDetailID As Integer
                    intPurReceiptDetailID = Val(strResult)
                    Dim dQty As Double
                    dQty = dt.Rows(inti)("Qty")

                    If drSno.Length > 0 Then
                        Dim dSerialQty As Double = 0
                        If strDetID = "" Then
                            strDetID = 0
                        End If
                        For intj = 0 To drSno.Length - 1
                            If strDetID = drSno(intj)("VoucherDetailID") And dt.Rows(inti)("ItemId") = drSno(intj)("ItemID") Then
                                strDetData = dbac.fn_concat("VoucherSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(intj)("VoucherSerialID"), 1)
                                'strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intPurReceiptID, 1)
                                strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)

                                strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "Detautonumid", 1)
                                strDetData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intj)("ItemID"), 1)
                                strDetData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drSno(intj)("SerialNo"), 1)
                                strDetData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("Quantity"), 1)
                                strDetData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.PURCHASERECEIPT, 1)
                                strDetData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                strDetData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intStockPointID, 0)
                                dSerialQty = dSerialQty + drSno(intj)("Quantity")
                                '  strResult = dbac.fn_sp_ExecuteScalar("SP_02505_IU_PurReceiptSNo", strDetData)


                                '< SESSION_VICKY - 17-Sep-2024
                                ardatadet.Add(strDetData)
                                arsqldet.Add("SP_02505_IU_PurReceiptSNo")
                            End If
                        Next

                        If (dQty <> dSerialQty And Val(dt.Rows(inti)("SerialNoType")) <> 3 And Val(dt.Rows(inti)("SerialNoType")) <> 0) Then
                            strretval = "Serial No Qty does not match for " & CStr(dt.Rows(inti)("PartNumber")) & "."
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERECEIPT, "", "", 1, strretval)
                            dbac.RollbackDBTransaction()
                            Return strretval
                        End If
                    End If
                Next
            End If
            Dim strResultE1 As String = ""
            Dim intInvSaleID As Integer
            Dim strInvSaleNoID As Integer

            If strPurchaseVoucherType = 1 Then
                'FA_Voucher
                STRDATA = dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 0)

                '   strResult = dbac.fn_sp_ExecuteScalar("SP_01401_RaiseFA_PurchaseReceipt", STRDATA)

                ardata.Add(STRDATA)
                arsql.Add("SP_01401_RaiseFA_PurchaseReceipt")

                'strResult = dbac.fn_InsMasDet_RetAutos(arsql, ardata)

                'strResPurUp = dbac.fn_sp_ExecuteScalar("SP_U_tmPurchaseReceipts", dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intPurReceiptID, 0))
                STRDATA = dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 0)
                ardata.Add(STRDATA)
                arsql.Add("SP_U_tmPurchaseReceipts")
                strResult1 = dbac.fn_InsMasDet_RetAutos11MDD_Session(arsql, arsqldet, ardata, ardatadet, "PurchaseReceipt",dtSnoSummary)


                If strResult1.IndexOf(":") >= 1 Then
                    dbac.CommitDBTransaction()
                    Dim strTraIDNOSplit() As String = strResult1.Split(":")
                    dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.PURCHASERECEIPT, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
                    sb_SessClear()
                Else
                    dbac.RollbackDBTransaction()
                    Return strResult
                End If

            Else
                STRDATA = dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 0)
                ardata.Add(STRDATA)
                arsql.Add("SP_01410_RaiseFA_E1PurchaseReceipt")
                ' strResult = dbac.fn_sp_ExecuteScalar("SP_01410_RaiseFA_E1PurchaseReceipt", STRDATA)

                'strResult = dbac.fn_InsMasDet_RetAutos(arsql, ardata)
                Dim strTraIDNOSplit() As String
                If strResult1.IndexOf(":") >= 1 Then
                    dbac.CommitDBTransaction()
                    strTraIDNOSplit = strResult1.Split(":")
                    dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.PURCHASERECEIPT, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
                Else
                    dbac.RollbackDBTransaction()
                    Return strResult
                End If

                arsql.Clear()
                ardata.Clear()
                dsPurDetID = dbac.fn_sp_DataSetTblNm("SP_02215_S_E1PurchaseDetID", dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strTraIDNOSplit(0), 0), "PurDetID")

                dbac.OpenDatabase()
                dbac.BeginDBTransaction()

                If Not HttpContext.Current.Session("E1Sales" & "_" & Guidid) Is Nothing Then
                    Dim dblTotalQty As Double = 0
                    Dim dblTotalAmount As Double = 0
                    Dim intIndex As Integer
                    Dim dtE1Sales As DataTable = CType(HttpContext.Current.Session("E1Sales" & "_" & Guidid), DataTable)
                    If dtE1Sales.Rows.Count >= 1 Then
                        For intIndex = 0 To dtE1Sales.Rows.Count - 1
                            dblTotalQty += CDbl(dtE1Sales.Rows(intIndex)("Qty"))
                            dblTotalAmount += Format(CDec(dtE1Sales.Rows(intIndex)("Qty")) * CDec(dtE1Sales.Rows(intIndex)("Rate")), "F")
                        Next
                    End If
                    'Dim strSubRound() As String = dblTotalAmount.ToString.Split(".")
                    Dim dblSubRound As Double = Format(Math.Abs(CDbl(dblTotalAmount) - Math.Floor(CDbl(dblTotalAmount))), "F")
                    Dim dblRoundOff As Double
                    Dim dblsubTotal As Double
                    Dim dblRoundCheckval As Double = 0.5
                    'If strSubRound.Length > 1 Then
                    If dblSubRound > dblRoundCheckval Then
                        dblRoundOff = Format(Math.Abs(Math.Ceiling(dblTotalAmount) - (dblTotalAmount)), "F")
                        dblsubTotal = Format(Math.Abs(Math.Ceiling(dblTotalAmount)), "F")
                    Else
                        dblRoundOff = Format(Math.Abs(Math.Floor(dblTotalAmount) - (dblTotalAmount)), "F")
                        dblsubTotal = Format(Math.Abs(Math.Floor(dblTotalAmount)), "F")
                    End If
                    'Else
                    '    dblRoundOff = Format(Math.Abs((dblTotalAmount) - (dblTotalAmount)), "F")
                    '    dblsubTotal = Format(Math.Abs(dblTotalAmount), "F")
                    'End If

                    Dim strCustomerID As String = dbac.fn_StrRetVal(strE1Sales, "CustomerID")
                    Dim strSalesType As String = dbac.fn_StrRetVal(strE1Sales, "InvoiceType")
                    Dim strTaxID As String = dbac.fn_StrRetVal(strparam, "TaxID")
                    Dim strStockPoint As String = dbac.fn_StrRetVal(strparam, "StockPointID")
                    Dim strExecutiveID As String = dbac.fn_StrRetVal(strE1Sales, "ExecutiveID")

                    STRDATA = dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                    STRDATA &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                    STRDATA &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                    STRDATA &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strDate, 1)
                    STRDATA &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strCustomerID, 1)
                    STRDATA &= dbac.fn_concat("SaleType", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, strSalesType, 1)
                    STRDATA &= dbac.fn_concat("Against", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1)
                    STRDATA &= dbac.fn_concat("IsVat", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, False, 1)
                    STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strTaxID, 1)
                    STRDATA &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPoint, 1)
                    STRDATA &= dbac.fn_concat("SaleExecutive", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strExecutiveID, 1)
                    STRDATA &= dbac.fn_concat("TotalQuantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dblTotalQty, 1)
                    STRDATA &= dbac.fn_concat("TotalAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dblTotalAmount, 1)
                    STRDATA &= dbac.fn_concat("TotalServiceAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 1)
                    STRDATA &= dbac.fn_concat("TotalServiceTaxAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 1)
                    STRDATA &= dbac.fn_concat("TotalTaxAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 1)
                    STRDATA &= dbac.fn_concat("TotalOtherAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 1)
                    STRDATA &= dbac.fn_concat("SubTotalAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dblTotalAmount, 1)
                    STRDATA &= dbac.fn_concat("RoundOff", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dblRoundOff, 1)
                    STRDATA &= dbac.fn_concat("GrandTotalAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Format(dblsubTotal, "F"), 1)
                    STRDATA &= dbac.fn_concat("CreatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                    STRDATA &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 1)
                    STRDATA &= dbac.fn_concat("Form17", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, False, 1)
                    STRDATA &= dbac.fn_concat("SaleVoucherType", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 2, 1)
                    STRDATA &= dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strTraIDNOSplit(0), 0)
                    ardata.Add(STRDATA)
                    arsql.Add("SP_02214_IU_tmE1Sales")
                    ' strResultE1 = dbac.fn_sp_ExecuteScalar("SP_02214_IU_tmE1Sales", STRDATA)

                    Dim astrResult() As String = strResultE1.Split(":")
                    intInvSaleID = CInt(astrResult(0))
                    strInvSaleNoID = CInt(astrResult(1))


                    For intIndex = 0 To dtE1Sales.Rows.Count - 1
                        STRDATA = dbac.fn_concat("SaleDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                        STRDATA &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intInvSaleID, 1)
                        STRDATA &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleDeliveryID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleDeliveryDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("JobSparesID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtE1Sales.Rows(intIndex)("ItemId"), 1)
                        STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtE1Sales.Rows(intIndex)("TaxID"), 1)
                        STRDATA &= dbac.fn_concat("FixedRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dtE1Sales.Rows(intIndex)("Rate"), 1)
                        STRDATA &= dbac.fn_concat("ItemRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dtE1Sales.Rows(intIndex)("Rate"), 1)
                        STRDATA &= dbac.fn_concat("ItemDiscount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 1)
                        STRDATA &= dbac.fn_concat("CustomerDiscount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 1)
                        STRDATA &= dbac.fn_concat("SaleRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dtE1Sales.Rows(intIndex)("Rate"), 1)
                        STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dtE1Sales.Rows(intIndex)("Qty"), 1)
                        STRDATA &= dbac.fn_concat("Amount_Item", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dtE1Sales.Rows(intIndex)("Amount"), 1)
                        STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 1)
                        STRDATA &= dbac.fn_concat("Amount_Other", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 1)
                        STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dtE1Sales.Rows(intIndex)("Amount"), 1)
                        STRDATA &= dbac.fn_concat("Quantity_Returned", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 1)
                        STRDATA &= dbac.fn_concat("RateType", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, dtE1Sales.Rows(intIndex)("RateType"), 1)
                        STRDATA &= dbac.fn_concat("CostPrice", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dtE1Sales.Rows(intIndex)("CostPrice"), 1)
                        STRDATA &= dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, strTraIDNOSplit(0), 1)
                        STRDATA &= dbac.fn_concat("PurchaseReceiptDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dsPurDetID.Tables("PurDetID").Rows(intIndex)("PurchaseReceiptDetailID"), 0)
                        ardata.Add(STRDATA)
                        arsql.Add("SP_02216_IU_E1txSales")
                        ' strResult = dbac.fn_sp_ExecuteScalar("SP_02216_IU_E1txSales", STRDATA)

                        Dim intInvoiceDetailID As Integer
                        intInvoiceDetailID = Val(strResult)
                        Dim strDetID As Integer = CInt(dsPurDetID.Tables("PurDetID").Rows(intIndex)("PurchaseReceiptDetailID"))


                        If dsPurDetID.Tables("PurDetID1").Rows.Count > 0 Then
                            For intj = 0 To dsPurDetID.Tables("PurDetID1").Rows.Count - 1
                                If strDetID = dsPurDetID.Tables("PurDetID1").Rows(intj)("VoucherDetailID") And dtE1Sales.Rows(intIndex)("ItemId") = dsPurDetID.Tables("PurDetID1").Rows(intj)("ItemID") Then
                                    strDetData = dbac.fn_concat("VoucherSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                                    strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intInvSaleID, 1)
                                    strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intInvoiceDetailID, 1)
                                    strDetData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dsPurDetID.Tables("PurDetID1").Rows(intj)("ItemID"), 1)
                                    strDetData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dsPurDetID.Tables("PurDetID1").Rows(intj)("SerialNo"), 1)
                                    strDetData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dsPurDetID.Tables("PurDetID1").Rows(intj)("Quantity"), 1)
                                    strDetData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.INVOICE, 1)
                                    strDetData &= dbac.fn_concat("EHSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dsPurDetID.Tables("PurDetID1").Rows(intj)("EHSerialID"), 1)
                                    strDetData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                    strDetData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Val(strStockPoint), 0)
                                    '     strResult = dbac.fn_sp_ExecuteScalar("SP_02506_IU_InvoiceSno", strDetData)

                                    ardata.Add(strDetData)
                                    arsql.Add("SP_02506_IU_InvoiceSno")
                                    'strResult = dbac.fn_sp_ExecuteScalar("SP_02508_IU_InvoiceSNo", strDetData)
                                End If
                            Next
                        End If

                    Next


                    For intIndex = 0 To dttax.Rows.Count - 1
                        STRDATA = dbac.fn_concat("SaleTaxID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                        STRDATA &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intInvSaleID, 1)
                        STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dttax.Rows(intIndex)("TaxID"), 1)
                        STRDATA &= dbac.fn_concat("Percent", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dttax.Rows(intIndex)("%"), 1)
                        STRDATA &= dbac.fn_concat("Value", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Format(dblTotalAmount, "F"), 1)
                        STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Format(dblTotalAmount * CDbl(dttax.Rows(intIndex)("%")), "F"), 0)
                        ardata.Add(STRDATA)
                        arsql.Add("SP_00484_IU_txSales_Tax")
                        '  strResult = dbac.fn_sp_ExecuteScalar("SP_00484_IU_txSales_Tax", STRDATA)
                    Next

                    'FA_Voucher 
                    STRDATA = dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intInvSaleID, 0)
                    ardata.Add(STRDATA)
                    arsql.Add("SP_01411_RaiseFA_E1Sales")
                    ' strResult = dbac.fn_sp_ExecuteScalar("SP_01411_RaiseFA_E1Sales", STRDATA)
                End If
                'strResultE1 = dbac.fn_InsMasDet_RetAutos(arsql, ardata)

                'strResPurUp = dbac.fn_sp_ExecuteScalar("SP_U_tmPurchaseReceipts", dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intPurReceiptID, 0))

                STRDATA = dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 0)
                ardata.Add(STRDATA)
                arsql.Add("SP_U_tmPurchaseReceipts")

                strResult1 = dbac.fn_InsMasDet_RetAutos11MDD_Session(arsql, arsqldet, ardata, ardatadet, "PurchaseReceipt", dtSnoSummary)



                If strResultE1 <> "" Then
                    Dim strE1TraIDNOSplit() As String
                    If strResultE1.IndexOf(":") >= 1 Then
                        dbac.CommitDBTransaction()
                        sb_SessClear()
                        strE1TraIDNOSplit = strResultE1.Split(":")
                        dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.INVOICE, strE1TraIDNOSplit(0), strE1TraIDNOSplit(1), 1)
                    Else
                        dbac.RollbackDBTransaction()
                        strResult = (dbac.fn_sp_Execute("sp_00399_D_PurchaseReceipt", dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strTraIDNOSplit(0), 0)))
                        dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.PURCHASERECEIPT, strTraIDNOSplit(0), strTraIDNOSplit(1), 4)
                        Return strResultE1
                    End If
                End If
            End If

            Return strResult1
        Catch ex As Exception
            dbac.RollbackDBTransaction()
            If ex.Message = "-100" Then
                Return ex.Message
            Else
                Return "-1"
            End If
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Try
            Guidid = strparam
            sb_SessClear()
            If Not (Session("Bankflag") Is Nothing) Then
                Session("Bankflag") = Nothing
            End If
            Return "1"
        Catch ex As Exception
            Return "-1"
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Dim strResult As String
        Dim strReturn As String
        Dim strTraNo() As String = strparam.Split("^")
        strparam = strTraNo(0)
        Guidid = strTraNo(5)
        Dim arSql As New ArrayList
        Dim arData As New ArrayList
        'PurchaseReceiptID
        Try

            dbac.OpenDatabase()
            dbac.BeginDBTransaction()
            Dim strTraID As String = dbac.fn_StrRetVal(strparam, "PurchaseReceiptID")

            If Not HttpContext.Current.Session("DT_PurReceiptSNoSummary" & "_" & Guidid) Is Nothing Then
                Dim strparamdel As String = ""
                Dim drSerialDelete() As DataRow
                Dim dtSerialDelete As DataTable = CType(HttpContext.Current.Session("DT_PurReceiptSNoSummary" & "_" & Guidid), DataTable)
                'drSerialDelete = dtSerialDelete.Select("ICURRENT_AMD='D'")
                If Not dtSerialDelete Is Nothing Then
                    If dtSerialDelete.Rows.Count > 0 Then
                        For inti = 0 To dtSerialDelete.Rows.Count - 1
                            strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtSerialDelete.Rows(inti)("HSerialID"), 1)
                            strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txPurchaseReceipts_SerialNos", 0)
                            strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel)
                            If Not String.IsNullOrEmpty(strResult) Then
                                If strResult.Contains("already deleted") Then
                                    Return strResult
                                End If
                            End If
                        Next
                    End If
                End If
            End If

            If Val(strResult) >= 1 Or strResult Is Nothing Then
                dbac.CommitDBTransaction()
                If strTraNo(2) = "1" Then
                    strReturn = (dbac.fn_sp_Execute("SP_00399_D_PURCHASERECEIPT", strparam))
                    If strReturn = "1" And strReturn <> "-1" Then
                        dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.PURCHASERECEIPT, strTraID, strTraNo(1), 3)
                    End If
                End If
                If strTraNo(2) = "2" Then
                    arSql.Add("SP_00399_D_PURCHASERECEIPT")
                    arData.Add(strparam)
                    arSql.Add("SP_00491_D_Sales")
                    arData.Add(dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strTraNo(3), 0))

                    strReturn = (dbac.fn_sp_Execute(arSql, arData))
                    If strReturn = "1" And strReturn <> "-1" Then
                        dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.PURCHASERECEIPT, strTraID, strTraNo(1), 3)
                        dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.INVOICE, strTraNo(3), strTraNo(4), 3)
                        sb_SessClear()
                    End If
                End If
            Else
                dbac.RollbackDBTransaction()
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERECEIPT, strTraID, strTraNo(1), 3, strResult)
                Return strResult
            End If

            Return strReturn
        Catch ex As Exception
            dbac.RollbackDBTransaction()
            If ex.Message = "-100" Then
                Return ex.Message
            ElseIf ex.Message.Contains("already deleted") Then
                Return ex.Message
            Else
                Return "-1"
            End If
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Try
            If strparam = "" Then
                Return ""
            End If
            Dim strUomCtrl As String
            Dim intVat As Boolean
            Dim intGST As Boolean
            Dim dtother As System.Data.DataTable
            Dim STRDATA As String, ardata As New ArrayList
            Dim arsql As New ArrayList
            Dim arTabNam As New ArrayList
            Dim strparamdel As String
            Dim strsplit() As String
            Dim strE1Sales As String
            Dim dsPurDetID As New DataSet
            Dim qtysplit() As String = strparam.Split("^")
            strparam = qtysplit(0)
            strparam = qtysplit(0)
            strE1Sales = qtysplit(3)
            strUomCtrl = qtysplit(4)
            Guidid = qtysplit(5)

            Dim DvTax() As Data.DataRow
            Dim RightsSP() As String = qtysplit(1).Split("#")
            Dim totalqty As Decimal = 0
            Dim dbltotalamt As Double = 0
            Dim dbltotothamt As Double = 0
            Dim dbltotgrandamt As Double = 0
            Dim dblamtother As Double = 0
            Dim dblamtitem As Double = 0
            Dim dblamttax As Double = 0
            Dim dbltottaxamt As Double = 0
            Dim dblOtherTaxValue As Double = "0.00"
            Dim dblNonTaxabletotothamt As Double = 0
            Dim dblTaxabletotothamt As Double = 0

            Dim dbltototheexamt As Double = 0
            Dim dbltotAmtExp As Double = 0
            Dim dblCostPrice As Double = 0
            Dim taxExtra As Boolean

            Dim stocksplit() As String = strparam.Split("~")
            Dim strstockparam As String
            Dim dblAmountItem As Double
            Dim dblWOTItemAmt As Double
            Dim dblItemtotalamt As Double
            Dim dbltotalItemAmount As Double
            Dim dblTaxAmt As Double
            Dim strretval As String = ""

            Dim strResPurUp As Integer

            Dim intGSTScheme As Integer = dbac.fn_StrRetVal(strparam, "GSTScheme")
           
            Dim strPurchaseVoucherType As String = dbac.fn_StrRetVal(strparam, "PurchaseType")
            Dim strDate As String = dbac.fn_StrRetVal(strparam, "PRDate")

            Dim strTraID As String = dbac.fn_StrRetVal(strparam, "PurchaseReceiptID")
            ' strstockparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            strstockparam = stocksplit(7) '& "~" & stocksplit(2) & "~" & stocksplit(1)

            Dim astrVat() As String = strparam.Split("~")
            Dim astrVat2() As String = astrVat(14).Split("$")
            Dim astrVat3() As String = astrVat(21).Split("$")
            intVat = astrVat2(2)
            intGST = astrVat3(2)

            'Get TaxXtra Field
            Dim astrXtr() As String = strparam.Split("~")
            Dim astrXtr2() As String = astrVat(19).Split("$")
            taxExtra = astrXtr2(2)

            Dim stragains() As String = astrVat(16).Split("$")
            Dim strdataagains = stragains(2)

            If strPurchaseVoucherType = 2 Then
                If CDbl(DvTax(0)("%")) > 0 Then
                    strError = "Tax Percent should be 0"
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERECEIPT, strTraID, qtysplit(2), 2, strError)
                    Return strError
                End If
            End If

            If (Not HttpContext.Current.Session("SessPurReceipt" & "_" & Guidid) Is Nothing) Then
                dt = CType(HttpContext.Current.Session("SessPurReceipt" & "_" & Guidid), System.Data.DataTable)
                If dt.Rows.Count > 0 Then
                    arDr = dbac.fn_UpdateDetail_Dt_DX(dt)
                    For intj = 0 To arDr.Length - 1
                        If CDbl(arDr(intj)("Rate")) <= 0 Or CStr(arDr(intj)("Rate")) = "" Then
                            'strRetval1 &= "Rate Should be Greater than Zero for Item " & arDr(intj)("Partnumber") & Chr(13)
                            strRetval1 &= "PONO :" & arDr(intj)("PONO") & " - " & arDr(intj)("Partnumber") & " - " & "  Rate Should be > 0 " & Chr(13)
                        End If
                        If strUomCtrl = "1" Then
                            If CDbl(arDr(intj)("BaseRate")) <= 0 Or CStr(arDr(intj)("BaseRate")) = "" Then
                                'strRetval1 &= "BaseRate Should be Greater than Zero for Item " & arDr(intj)("Partnumber") & Chr(13)
                                strRetval1 &= "PONO :" & arDr(intj)("PONO") & " - " & arDr(intj)("Partnumber") & " - " & "  BaseRate Should be > 0 " & Chr(13)
                            End If
                            If CDbl(arDr(intj)("BaseQty")) <= 0 Or CStr(arDr(intj)("BaseQty")) = "" Then
                                'strRetval1 &= "BaseQty Should be Greater than Zero for Item " & arDr(intj)("Partnumber") & Chr(13)
                                strRetval1 &= "PONO :" & arDr(intj)("PONO") & " - " & arDr(intj)("Partnumber") & " - " & "  BaseQty Should be > 0 " & Chr(13)
                            End If
                        End If
                    Next
                    If strRetval1 <> "" Then
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERECEIPT, strTraID, qtysplit(2), 2, strRetval1)
                        Return strRetval1
                    End If
                End If
            End If

            Dim strResult1 As String = ""
            Dim strErrMsgSerialNo As String = ""

            'SerialNo DataTable
            Dim dtSnoSummary As DataTable = CType(HttpContext.Current.Session("DT_PurReceiptSNoSummary" & "_" & Guidid), DataTable)
            Dim drSno() As DataRow
            drSno = dbac.fn_UpdateDetail_Dt_DX(dtSnoSummary)

            strErrMsgSerialNo = fnSerialNoHandling()
            If strErrMsgSerialNo <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERECEIPT, strTraID, qtysplit(2), 2, strErrMsgSerialNo)
                Return strErrMsgSerialNo
            End If

            Dim strVoucherID As String = dbac.fn_StrRetVal(strparam, "PurchaseReceiptID")
            Dim strStockPointID As String = dbac.fn_StrRetVal(strparam, "StockPointID")
            Dim intStockPointID As Integer = dbac.fn_StrRetVal(strparam, "StockPointID")
            Dim strAgainst As String = dbac.fn_StrRetVal(strparam, "Against")
            Dim arstrparam As String() = strparam.Split("~")

            If strPurchaseVoucherType = 1 Then

                Dim intAgainst As Int16
                Dim astrAgainst() As String = strparam.Split("~")
                Dim astrAgainst2() As String = astrAgainst(16).Split("$")
                '  intAgainst = CInt(astrAgainst2(2))
                intAgainst = strdataagains


                Dim hidpodate As Date
                Dim strStockPoint As String = dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, RightsSP(1), 1)
                Dim strDCPSplit() As String = arstrparam(0).Split("$")
                Dim astrpodate() As String = arstrparam(2).Split("$")
                hidpodate = CDate(astrpodate(2))



               

                If strAgainst = 2 Then
                    Dim chkNevStockResult As String = CheckQtyBeforeInsertUpdateNevStock(strVoucherID, strStockPointID, strDate)
                    If chkNevStockResult <> "" Then
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERECEIPT, strTraID, qtysplit(2), 2, chkNevStockResult)
                        Return chkNevStockResult
                    End If
                End If



                Dim ChkResult As String = CheckQtyBeforeInsertUpdate(arstrparam(0), strstockparam, intAgainst, RightsSP(0), "U", strStockPoint, hidpodate, strUomCtrl)
                '  Dim ChkResult As String = CheckQtyBeforeInsertUpdate(strDCPSplit(2), strstockparam, intAgainst, RightsSP(0), "U", strStockPoint)
                If ChkResult <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERECEIPT, strTraID, qtysplit(2), 2, ChkResult)
                    Return ChkResult
                End If

                'Govind 03-Jan-2011
                If HttpContext.Current.Session("IsOnlineSales" & "_" & Guidid) = 1 And Val(strVoucherID) > 0 Then
                    Dim strRtn As String = fnNegativeStock_WithOLSOPendingQty(dbac.fn_LocalDt(HttpContext.Current.Session("offset")), Val(strVoucherID), strStockPointID)
                    If strRtn <> "" Then
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERECEIPT, strTraID, qtysplit(2), 2, strRtn)
                        Return strRtn
                    End If
                End If

                ' Checking for Purchase Bill Amount should be >= Payment Amount

              
            End If

            'Item Wise
            Dim DSSno As New DataSet
            If (Not HttpContext.Current.Session("DT_PurReceiptSNoSummary" & "_" & Guidid) Is Nothing) Then
                Dim strErrorSoMsg As String = ""
                Dim drSerialDelete() As DataRow
                Dim dtSerialDelete As DataTable = CType(HttpContext.Current.Session("DT_PurReceiptSNoSummary" & "_" & Guidid), DataTable)
                drSerialDelete = dtSerialDelete.Select("ICURRENT_AMD='D'")
                For inti = 0 To drSerialDelete.Length - 1
                    strparamdel = dbac.fn_concat("PurchaseReceiptSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSerialDelete(inti)("VoucherSerialID"), 0)
                    arsql.Add("SP_02510_S_PurReceiptSNo")
                    ardata.Add(strparamdel)
                    arTabNam.Add(CStr("serno" & inti))
                Next
                If arsql.Count > 0 Then
                    DSSno = dbac.fn_sp_DataSetTblNm(arsql, ardata, arTabNam)
                    If Not DSSno Is Nothing Then
                        inti = 0
                        For inti = 0 To DSSno.Tables(CStr("serno" & inti)).Rows.Count - 1
                            If CInt(DSSno.Tables(CStr("serno" & inti)).Rows(inti)("NextHSerialID")) > 0 Then
                                strErrorSoMsg &= "This SerialNo " & DSSno.Tables(CStr("serno" & inti)).Rows(inti)("SerialNo") & " Refered" & Chr(13)
                            End If
                        Next
                    End If
                End If
                If strErrorSoMsg <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERECEIPT, strTraID, qtysplit(2), 2, strErrorSoMsg)
                    Return strErrorSoMsg
                End If

            End If
            'serialNo Handling Table Deletion



            

            dt = CType(HttpContext.Current.Session("SessPurReceipt" & "_" & Guidid), System.Data.DataTable)
            dtother = CType(HttpContext.Current.Session("PurRep_OthCharge" & "_" & Guidid), System.Data.DataTable)
            Dim dttax As Data.DataTable = CType(HttpContext.Current.Session("purRectax" & "_" & Guidid), System.Data.DataTable)
            dtothrExpense = CType(HttpContext.Current.Session("PurRep_OthExpenses" & "_" & Guidid), System.Data.DataTable)
            If (Not HttpContext.Current.Session("SessPurReceipt" & "_" & Guidid) Is Nothing) Then

                If (Not HttpContext.Current.Session("purRectax" & "_" & Guidid) Is Nothing) Then
                    DvTax = dbac.fn_UpdateDetail_Dt_DX(dttax)
                End If
                strsplit = strparam.Split("~")
                arDr = dbac.fn_UpdateDetail_Dt_DX(dt)
                For intj = 0 To arDr.Length - 1
                    'totalqty += CDec(dt.Rows(intj)("Qty"))
                    'dbltotalamt += CDec(dt.Rows(intj)("Qty")) * CDbl(dt.Rows(intj)("Rate"))
                    totalqty += CDec(arDr(intj)("Qty"))
                    dbltotalamt = CDec(arDr(intj)("Qty")) * CDbl(arDr(intj)("Rate"))

                    'If intVat = True Then
                    '    dblAmountItem = dbltotalamt / (1 + (CDbl(arDr(intj)("TaxPercent")) / 100))
                    'Else
                    '    dblAmountItem = dbltotalamt / (1 + (CDbl(DvTax(0)("%")) / 100))
                    'End If

                    'Calc Total Amount 
                    If taxExtra = True Then
                        If intVat = True Or intGST = True Then
                            'dblItemtotalamt = CDbl(arDr(intj)("Amount"))
                            dblAmountItem = dbltotalamt
                        Else
                            dblAmountItem = dbltotalamt
                        End If
                    Else
                        If intGSTScheme = 1 Or intGSTScheme = 5 Then
                            If intVat = True Or intGST = True Then
                                dblAmountItem = dbltotalamt / (1 + (CDbl(arDr(intj)("TaxPercent")) / 100))
                            Else
                                dblAmountItem = dbltotalamt / (1 + (CDbl(DvTax(0)("%")) / 100))
                            End If
                        Else
                            If intVat = True Or intGST = True Then
                                dblAmountItem = dbltotalamt
                            Else
                                dblAmountItem = dbltotalamt
                            End If
                        End If

                    End If
                    dblWOTItemAmt += dblAmountItem
                Next



                'If (Not HttpContext.Current.Session("PurRep_OthCharge") Is Nothing) Then
                '    For intj = 0 To dtother.Rows.Count - 1
                '        dbltotothamt += CDbl(dtother.Rows(intj)("OtherAmount"))
                '    Next
                'End If
                Dim Dvother() As Data.DataRow
                Dvother = dtother.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
                If (Not HttpContext.Current.Session("PurRep_OthCharge" & "_" & Guidid) Is Nothing) Then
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
                'Calcluate Taotal Expenses Amount
                Dim DvotherExp() As Data.DataRow
                DvotherExp = dtothrExpense.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
                If (Not HttpContext.Current.Session("PurRep_OthExpenses" & "_" & Guidid) Is Nothing) Then
                    For intj = 0 To DvotherExp.Length - 1
                        If DvotherExp(intj)("OtherAmount") <> 0 Then
                            dbltototheexamt += CDbl(DvotherExp(intj)("OtherAmount"))
                        End If
                    Next
                End If


                If (Not HttpContext.Current.Session("purRectax" & "_" & Guidid) Is Nothing) Then
                    DvTax = dbac.fn_UpdateDetail_Dt_NDX(dttax)
                    For intj = 0 To DvTax.Length - 1
                        'dbltottaxamt += (DvTax(intj)("Ass.Value") / 100) * DvTax(intj)("%")
                        dbltottaxamt += DvTax(intj)("Amount")
                        If DvTax(intj)("TaxTypeID") <> 3 Then
                            dbltotalItemAmount += DvTax(intj)("Ass.Value")
                        End If

                    Next
                End If

                'dbltotgrandamt = dblWOTItemAmt + dbltotothamt + dbltottaxamt
                If intGSTScheme <> 2 And intGSTScheme <> 3 And intGSTScheme <> 4 Then
                    dbltotgrandamt = dbltotalItemAmount + dblNonTaxabletotothamt + dbltottaxamt '+ dbltototheexamt
                    strparam = dbac.fn_StrReplace(strparam, "TotalAmount", dbltotalItemAmount - dblTaxabletotothamt)
                Else
                    dbltotgrandamt = dblWOTItemAmt + dblNonTaxabletotothamt + dbltottaxamt + dblTaxabletotothamt '+ dbltototheexamt
                    strparam = dbac.fn_StrReplace(strparam, "TotalAmount", dblWOTItemAmt)
                End If
                'dbltotgrandamt = dbltotalItemAmount + dblNonTaxabletotothamt + dbltottaxamt '+ dbltototheexamt
                strparam = dbac.fn_StrReplace(strparam, "TotalQuantity", totalqty)
                'strparam = dbac.fn_StrReplace(strparam, "TotalAmount", dblWOTItemAmt)
                'strparam = dbac.fn_StrReplace(strparam, "TotalAmount", dbltotalItemAmount - dblTaxabletotothamt)
                strparam = dbac.fn_StrReplace(strparam, "TotalTaxAmount", dbltottaxamt)
                strparam = dbac.fn_StrReplace(strparam, "TotalOtherAmount", dbltotothamt)
                strparam = dbac.fn_StrReplace(strparam, "GrandTotalAmount", dbltotgrandamt)
                strparam &= dbac.fn_concat("UpdatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDtTime(Session("offset")), 1)
                strparam &= dbac.fn_concat("Updated_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 1)
                strparam &= dbac.fn_concat("TotalExpensesAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dbltototheexamt, 0)

                'shanmuga
                If strPurchaseVoucherType = 1 Then
                    Dim strGrandTotalAmountPay As Double = CDbl(dbltotgrandamt)
                    Dim chkPaymentAmountResult As String = checkPaymentAmountResult(strVoucherID, strGrandTotalAmountPay)
                    If chkPaymentAmountResult <> "" Then
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERECEIPT, strTraID, qtysplit(2), 2, chkPaymentAmountResult)
                        Return chkPaymentAmountResult
                    End If
                End If

                dbac.OpenDatabase()
                dbac.BeginDBTransaction()

                'DvTax = dttax.DefaultView
                If (Not HttpContext.Current.Session("purRectax" & "_" & Guidid) Is Nothing) Then
                    DvTax = dttax.Select("ICURRENT_AMD='D'")


                    If DvTax.Length > 0 Then
                        For inti = 0 To DvTax.Length - 1
                            STRDATA = dbac.fn_concat("PurchaseReceiptTaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, DvTax(inti)("PurchaseReceiptTaxID"), 0)
                            strResult = dbac.fn_sp_ExecuteScalar("SP_00405_D_txPurReceipt_Tax", STRDATA)
                            'ardata.Add(STRDATA)
                            'arsql.Add("SP_00405_D_txPurReceipt_Tax")
                        Next
                    End If
                End If


                'serialNo Handling Table Deletion Item Qty Wise
                If (Not HttpContext.Current.Session("DT_PurReceiptSerialNoID" & "_" & Guidid) Is Nothing) Then
                    strparamdel = CType(HttpContext.Current.Session("DT_PurReceiptSerialNoID" & "_" & Guidid), String)
                    If strparamdel <> "" Then
                        strsplit = strparamdel.Split(",")
                        For inti = 0 To UBound(strsplit)
                            strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplit(inti), 1)
                            strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txPurchaseReceipts_SerialNos", 0)
                            strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel)
                        Next
                    End If
                End If


                If (Not HttpContext.Current.Session("DT_PurReceiptSNoSummary" & "_" & Guidid) Is Nothing) Then
                    Dim drSerialDelete() As DataRow
                    Dim dtSerialDelete As DataTable = CType(HttpContext.Current.Session("DT_PurReceiptSNoSummary" & "_" & Guidid), DataTable)
                    drSerialDelete = dtSerialDelete.Select("ICURRENT_AMD='D'")
                    For inti = 0 To drSerialDelete.Length - 1
                        strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSerialDelete(inti)("HSerialID"), 1)
                        strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txPurchaseReceipts_SerialNos", 0)
                        strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel)
                    Next
                End If


                If (Not HttpContext.Current.Session("SessPurReceipt" & "_" & Guidid) Is Nothing) Then
                    strparamdel = CType(HttpContext.Current.Session("SessPurReceiptID" & "_" & Guidid), String)
                    If strparamdel <> "" Then
                        strsplit = strparamdel.Split(",")
                        For inti = 0 To UBound(strsplit)
                            strparamdel = dbac.fn_concat("PurchaseReceiptOtherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(inti), 0)
                            strResult = dbac.fn_sp_ExecuteScalar("SP_00398_D_TraPurreceipt", strparamdel)
                            'ardata.Add(strparamdel)
                            'arsql.Add("SP_00398_D_TraPurreceipt")
                        Next
                    End If
                End If

                If (Not HttpContext.Current.Session("PurRep_OthCharge" & "_" & Guidid) Is Nothing) Then
                    strparamdel = CType(HttpContext.Current.Session("PurRep_OthChargeID" & "_" & Guidid), String)
                    If strparamdel <> "" Then
                        strsplit = strparamdel.Split(",")
                        For inti = 0 To UBound(strsplit)
                            strparamdel = dbac.fn_concat("PurchaseReceiptDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplit(inti), 0)
                            strResult = dbac.fn_sp_ExecuteScalar("SP_00406_D_purrecothcharge", strparamdel)
                            'ardata.Add(strparamdel)
                            'arsql.Add("SP_00406_D_purrecothcharge")
                        Next
                    End If
                End If

                If (Not HttpContext.Current.Session("PurRep_OthExpensesID" & "_" & Guidid) Is Nothing) Then
                    strparamdel = CType(HttpContext.Current.Session("PurRep_OthExpensesID" & "_" & Guidid), String)
                    If strparamdel <> "" Then
                        strsplit = strparamdel.Split(",")
                        For inti = 0 To UBound(strsplit)
                            strparamdel = dbac.fn_concat("PurChaseReceiptExpenseID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplit(inti), 0)
                            strResult = dbac.fn_sp_ExecuteScalar("USP_10439_D_PurReceiptOtherExpenses", strparamdel)

                            'ardata.Add(strparamdel)
                            'arsql.Add("USP_10439_D_PurReceiptOtherExpenses")
                        Next
                    End If
                End If


                strResult1 = dbac.fn_sp_ExecuteScalar("SP_00397_U_MasPurreceipt", strparam)

                'ardata.Add(strparam)
                'arsql.Add("SP_00397_U_MasPurreceipt")

                If CDbl(Math.Round(CDbl(dbltotgrandamt), 2)) <= 0 Then
                    strretval = "Grand Total Amount should be greater than zero"
                End If

                If strretval <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERECEIPT, strTraID, qtysplit(2), 2, strretval)
                    Return strretval
                End If


                'Dvother = dtother.DefaultView
                'Dvother = dbac.fn_UpdateDetail(dtother)
                'If (Not HttpContext.Current.Session("PurRep_OthCharge") Is Nothing) Then
                'If Dvother.Count > 0 Then
                'For inti = 0 To Dvother.Count - 1
                For inti = 0 To Dvother.Length - 1
                    dblOtherTaxValue = 0
                    STRDATA = dbac.fn_concat("PurchaseReceiptOtherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvother(inti)("PurchaseReceiptOtherID"), 1)
                    'STRDATA &= strsplit(0) & "~"
                    STRDATA &= arstrparam(0) & "~"
                    Dim strOtherID() As String = Dvother(inti)("OtherCharges_Id").ToString.Split("/")
                    STRDATA &= dbac.fn_concat("OtherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strOtherID(0), 1)
                    STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dvother(inti)("OtherAmount"), 1)
                    Dim strOtherTaxID() As String = Dvother(inti)("Tax_Id").ToString.Split("/")

                    If strOtherTaxID(0) <> "-1" Then
                        STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strOtherTaxID(0), 1)
                    Else
                        STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                    End If

                    'If strOtherTaxID(0) <> "-1" Then
                    '    dblOtherTaxValue = Format((Dvother(inti)("OtherAmount") / 100) * Dvother(inti)("TaxPercent"), "F")
                    'End If
                    If intGSTScheme <> 2 And intGSTScheme <> 3 And intGSTScheme <> 4 Then
                        If strOtherTaxID(0) <> "-1" Then
                            dblOtherTaxValue = Format((Dvother(inti)("OtherAmount") / 100) * Dvother(inti)("TaxPercent"), "F")
                        End If
                    Else
                        dblOtherTaxValue = 0
                    End If

                    STRDATA &= dbac.fn_concat("TaxValue", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dblOtherTaxValue, 0)

                    strResult = dbac.fn_sp_ExecuteScalar("SP_00403_IU_PurRecOtherCharge", STRDATA)
                    If Not String.IsNullOrEmpty(strResult) Then
                        If strResult.Contains("Already Exists") Then
                            dbac.RollbackDBTransaction()
                            Return strResult
                        End If
                    End If
                    'ardata.Add(STRDATA)
                    'arsql.Add("SP_00403_IU_PurRecOtherCharge")
                Next

                For intj = 0 To DvotherExp.Length - 1
                    'If (Not HttpContext.Current.Session("PurRep_OthCharge") Is Nothing) Then
                    'For intj = 0 To dtother.Rows.Count - 1
                    STRDATA = dbac.fn_concat("PurChaseReceiptExpenseID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, DvotherExp(intj)("PurChaseReceiptExpenseID"), 1)
                    'STRDATA &= strsplit(0) & "~"
                    STRDATA &= arstrparam(0) & "~"
                    STRDATA &= dbac.fn_concat("OtherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, DvotherExp(intj)("OtherCharges_Id"), 1)
                    STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DvotherExp(intj)("OtherAmount"), 0)
                    strResult = dbac.fn_sp_ExecuteScalar("USP_00403_IU_PurRecOtherExpenses", STRDATA)
                    If Not String.IsNullOrEmpty(strResult) Then
                        If strResult.Contains("Already Exists") Then
                            dbac.RollbackDBTransaction()
                            Return strResult
                        End If
                    End If
                    'ardata.Add(STRDATA)
                    'arsql.Add("USP_00403_IU_PurRecOtherExpenses")
                Next

            End If
            '  End If


            dttax = CType(HttpContext.Current.Session("purRectax" & "_" & Guidid), System.Data.DataTable)

            'DvTax.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U'"
            If (Not HttpContext.Current.Session("purRectax" & "_" & Guidid) Is Nothing) Then
                DvTax = dbac.fn_UpdateDetail_Dt_NDX(dttax)
                If DvTax.Length > 0 Then
                    For inti = 0 To DvTax.Length - 1
                        STRDATA = dbac.fn_concat("PurchaseReceiptTaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, DvTax(inti)("PurchaseReceiptTaxID"), 1)
                        'STRDATA &= strsplit(0) & "~"
                        STRDATA &= arstrparam(0) & "~"
                        STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, DvTax(inti)("TaxID"), 1)
                        STRDATA &= dbac.fn_concat("Percent", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, DvTax(inti)("%"), 1)
                        STRDATA &= dbac.fn_concat("Value", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Math.Round(CDbl(DvTax(inti)("Ass.Value")), 2), 1)
                        STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Math.Round(CDbl(DvTax(inti)("Amount")), 2), 1)
                        STRDATA &= dbac.fn_concat("TaxTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, DvTax(inti)("TaxTypeID"), 1)
                        STRDATA &= dbac.fn_concat("ClassificationID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, DvTax(inti)("ClassificationID"), 0)
                        strResult = dbac.fn_sp_ExecuteScalar("SP_00404_IU_txPurReceipt_Tax", STRDATA)
                        'ardata.Add(STRDATA)
                        'arsql.Add("SP_00404_IU_txPurReceipt_Tax")
                    Next
                End If
            End If
            'Dim Dv As New Data.DataView
            'Dv = dt.DefaultView
            'Dv = dbac.fn_UpdateDetail(dt)

            Dim Dv() As Data.DataRow
            Dv = dbac.fn_UpdateDetail_Dt_DX(dt)

            If totalqty <= 0 Then
                strretval = "Caution: It seems you have double clicked, here after kindly click once."
            End If
            If strretval <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERECEIPT, strTraID, qtysplit(2), 2, strretval)
                Return strretval
            End If

            For inti = 0 To Dv.Length - 1
                Dim strID As String, strDetID As String
                If strdataagains = 2 Then
                    If IsDBNull(Dv(inti)("POID")) Then
                        strID = ""
                    ElseIf CStr(Dv(inti)("POID")) = "0" Or CStr(Dv(inti)("POID")) = "" Then
                        strID = ""
                    Else
                        strID = Dv(inti)("POID")
                    End If

                    If IsDBNull(Dv(inti)("POItem_PODetailId_id")) Then
                        strDetID = ""
                    ElseIf CStr(Dv(inti)("POItem_PODetailId_id")) = "-1" Or CStr(Dv(inti)("POItem_PODetailId_id")) = "" Then
                        strDetID = ""
                    Else
                        Dim strparamdata As String
                        Dim strparamsplit() As String
                        strparamdata = Dv(inti)("POItem_PODetailId_id")
                        strparamsplit = strparamdata.Split(":")
                        strDetID = strparamsplit(0)
                    End If
                Else
                    strDetID = ""
                End If

                'Calcluate Tax and Amt base on TaxXtra
                'If taxExtra = True Then
                '    If intVat = True Or intGST = True Then
                '        dblItemtotalamt = CDbl(Dv(inti)("Amount"))
                '        dblTaxAmt = (dblItemtotalamt / 100) * Dv(inti)("TaxPercent")
                '    Else
                '        dblItemtotalamt = CDbl(Dv(inti)("Amount"))
                '        dblTaxAmt = (dblItemtotalamt / 100) * DvTax(0)("%")
                '    End If
                'Else
                '    If intVat = True Or intGST = True Then
                '        dblItemtotalamt = CDbl(Dv(inti)("Amount")) / (1 + (CDbl(Dv(inti)("TaxPercent")) / 100))
                '        dblTaxAmt = (dblItemtotalamt / 100) * Dv(inti)("TaxPercent")
                '    Else
                '        dblItemtotalamt = CDbl(Dv(inti)("Amount")) / (1 + (CDbl(DvTax(0)("%")) / 100))
                '        dblTaxAmt = (dblItemtotalamt / 100) * DvTax(0)("%")
                '    End If
                'End If

                If taxExtra = True Then
                    If intGSTScheme = 1 Or intGSTScheme = 5 Then
                        If intVat = True Or intGST = True Then
                            dblItemtotalamt = CDbl(Dv(inti)("Amount"))
                            dblTaxAmt = (dblItemtotalamt / 100) * Dv(inti)("TaxPercent")
                        Else
                            dblItemtotalamt = CDbl(Dv(inti)("Amount"))
                            dblTaxAmt = (dblItemtotalamt / 100) * DvTax(0)("%")
                        End If
                    Else
                        If intVat = True Or intGST = True Then
                            dblItemtotalamt = CDbl(Dv(inti)("Amount"))
                            dblTaxAmt = 0
                        Else
                            dblItemtotalamt = CDbl(Dv(inti)("Amount"))
                            dblTaxAmt = 0
                        End If
                    End If

                Else
                    If intGSTScheme = 1 Or intGSTScheme = 5 Then
                        If intVat = True Or intGST = True Then
                            dblItemtotalamt = CDbl(Dv(inti)("Amount")) / (1 + (CDbl(Dv(inti)("TaxPercent")) / 100))
                            dblTaxAmt = (dblItemtotalamt / 100) * Dv(inti)("TaxPercent")
                        Else
                            dblItemtotalamt = CDbl(Dv(inti)("Amount")) / (1 + (CDbl(DvTax(0)("%")) / 100))
                            dblTaxAmt = (dblItemtotalamt / 100) * DvTax(0)("%")
                        End If
                    Else
                        If intVat = True Or intGST = True Then
                            dblItemtotalamt = CDbl(Dv(inti)("Amount"))
                            dblTaxAmt = 0
                        Else
                            dblItemtotalamt = CDbl(Dv(inti)("Amount"))
                            dblTaxAmt = 0
                        End If
                    End If

                End If

                dblamtother = ((dblItemtotalamt * dbltotothamt) / dblWOTItemAmt)
                'dblamtitem = dblItemtotalamt + dblamtother + dblTaxAmt

                dbltotAmtExp = ((dblItemtotalamt * dbltototheexamt) / dblWOTItemAmt)
                'dblCostPrice = ((dblItemtotalamt + dblTaxAmt + dbltotAmtExp + dblamtother) / Dv(inti)("BaseQty"))
                'CostPrice Should be calculated excluding tax 21-Sep-2017 Umai
                dblCostPrice = ((dblItemtotalamt + dbltotAmtExp + dblamtother) / Dv(inti)("BaseQty"))
                dblamtitem = dblItemtotalamt + dblamtother + dblTaxAmt '+ dbltotAmtExp

                Dim strDiscountPercent As Double
                Dim strDiscountAmount As Double
                If IsDBNull(Dv(inti)("DiscountPercent")) Then
                    strDiscountPercent = 0
                Else
                    strDiscountPercent = Dv(inti)("DiscountPercent")
                End If
                If IsDBNull(Dv(inti)("DiscountAmount")) Then
                    strDiscountAmount = 0
                Else
                    strDiscountAmount = Dv(inti)("DiscountAmount")
                End If
                Dim strItemRate As Double
                If IsDBNull(Dv(inti)("ItemRate")) Then
                    strItemRate = 0
                Else
                    strItemRate = Dv(inti)("ItemRate")
                End If


                STRDATA = dbac.fn_concat("PurchaseReceiptDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(inti)("PurReceiptDetailid"), 1)
                STRDATA &= arstrparam(0) & "~"
                STRDATA &= dbac.fn_concat("PurchaseOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strID, 1)
                STRDATA &= dbac.fn_concat("PurchaseOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strDetID, 1)
                STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(inti)("ItemId"), 1)
                STRDATA &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(inti)("Rate"), 1)
                STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(inti)("BaseQty"), 1)
                STRDATA &= dbac.fn_concat("Amount_Item", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Math.Round(CDbl(dblItemtotalamt), 2), 1)

                'STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Math.Round(CDbl(dblTaxAmt), 2), 1)
                If intGSTScheme <> 2 And intGSTScheme <> 3 And intGSTScheme <> 4 Then
                    STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Math.Round(CDbl(dblTaxAmt), 2), 1)
                Else
                    STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 1)
                End If

                STRDATA &= dbac.fn_concat("Amount_Other", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Math.Round(CDbl(dblamtother), 2), 1)
                STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Math.Round(CDbl(dblamtitem), 2), 1)
                STRDATA &= dbac.fn_concat("RateType", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Dv(inti)("RateType"), 1)
                STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(inti)("TaxID"), 1)

                STRDATA &= dbac.fn_concat("Trans_Scale ", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(inti)("Uomscale"), 1)
                STRDATA &= dbac.fn_concat("Trans_UOMID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(inti)("UOMID"), 1)
                STRDATA &= dbac.fn_concat("Trans_Quantity ", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(inti)("Qty"), 1)
                STRDATA &= dbac.fn_concat("Trans_Rate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(inti)("BaseRate"), 1)
                STRDATA &= dbac.fn_concat("Amount_Expenses", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dbltotAmtExp, 1)
                STRDATA &= dbac.fn_concat("CostPrice", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dblCostPrice, 1)
                STRDATA &= dbac.fn_concat("Packing", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(inti)("Packing"), 1)
                STRDATA &= dbac.fn_concat("CommodityID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(inti)("CommodityID"), 1)
                STRDATA &= dbac.fn_concat("DiscountPercent", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, strDiscountPercent, 1)
                STRDATA &= dbac.fn_concat("DiscountAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, strDiscountAmount, 1)
                STRDATA &= dbac.fn_concat("ItemRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, strItemRate, 0)

                strResult = dbac.fn_sp_ExecuteScalar("SP_00393_IU_TraPurReceipt", STRDATA)

                'ardata.Add(STRDATA)
                'arsql.Add("SP_00393_IU_TraPurReceipt")



                Dim intPurReceiptDetailID As Integer
                If Not IsNumeric(strResult) Then
                    dbac.RollbackDBTransaction()
                    Return strResult

                End If
                intPurReceiptDetailID = Val(strResult)
                Dim dQty As Double
                dQty = Dv(inti)("Qty")

                Dim strDetData As String = ""
                If drSno.Length > 0 Then
                    Dim dSerialQty As Double = 0
                    If strAgainst = 1 Then
                        For intj = 0 To drSno.Length - 1
                            If Dv(inti)("ItemId") = drSno(intj)("ItemID") Then
                                strDetData = dbac.fn_concat("VoucherSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(intj)("VoucherSerialID"), 1)
                                strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                                strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intPurReceiptDetailID, 1)
                                strDetData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intj)("ItemID"), 1)
                                strDetData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drSno(intj)("SerialNo"), 1)
                                strDetData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("Quantity"), 1)
                                strDetData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.PURCHASERECEIPT, 1)
                                strDetData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                strDetData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intStockPointID, 0)
                                dSerialQty = dSerialQty + drSno(intj)("Quantity")
                                strResult = dbac.fn_sp_ExecuteScalar("SP_02505_IU_PurReceiptSNo", strDetData)
                                If Not IsNumeric(strResult) Then
                                    dbac.RollbackDBTransaction()
                                    Return strResult

                                End If
                            End If
                        Next
                    Else
                        For intj = 0 To drSno.Length - 1
                            If strDetID = drSno(intj)("VoucherDetailID") And Dv(inti)("ItemId") = drSno(intj)("ItemID") Then
                                strDetData = dbac.fn_concat("VoucherSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(intj)("VoucherSerialID"), 1)
                                strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                                strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intPurReceiptDetailID, 1)
                                strDetData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intj)("ItemID"), 1)
                                strDetData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drSno(intj)("SerialNo"), 1)
                                strDetData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("Quantity"), 1)
                                strDetData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.PURCHASERECEIPT, 1)
                                strDetData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                strDetData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intStockPointID, 0)
                                dSerialQty = dSerialQty + drSno(intj)("Quantity")
                                strResult = dbac.fn_sp_ExecuteScalar("SP_02505_IU_PurReceiptSNo", strDetData)

                                If Not IsNumeric(strResult) Then
                                    dbac.RollbackDBTransaction()
                                    Return strResult

                                End If
                            End If
                        Next
                    End If
                    If (dQty <> dSerialQty And Val(Dv(inti)("SerialNoType")) <> 3 And Val(Dv(inti)("SerialNoType")) <> 0) Then
                        strretval = "Serial No Qty does not match for " & CStr(Dv(inti)("PartNumber")) & "."
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERECEIPT, strTraID, qtysplit(2), 2, strretval)
                        dbac.RollbackDBTransaction()
                        Return strretval
                    End If
                End If

            Next
            ' End If

            Dim strResultE1 As String = ""

            If strPurchaseVoucherType = 1 Then

                'FA_Voucher
                STRDATA = dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 0)
                strResult = dbac.fn_sp_ExecuteScalar("SP_01401_RaiseFA_PurchaseReceipt", STRDATA)

                strResPurUp = dbac.fn_sp_ExecuteScalar("SP_U_tmPurchaseReceipts", dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strVoucherID, 0))

                'ardata.Add(STRDATA)
                'arsql.Add("SP_01401_RaiseFA_PurchaseReceipt")

                'strResult = dbac.fn_sp_Execute(arsql, ardata)

                If Val(strResult1) > 0 And (strResult <> "-1" Or strResult <> "-100") Then
                    dbac.CommitDBTransaction()
                    dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.PURCHASERECEIPT, strTraID, qtysplit(2), 2) 'qtysplit(2) is VoucherNO
                    sb_SessClear()
                Else
                    dbac.RollbackDBTransaction()
                    Return strResult1
                End If
            Else

                STRDATA = dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strTraID, 0)
                ardata.Add(STRDATA)
                arsql.Add("SP_01410_RaiseFA_E1PurchaseReceipt")

                strResult = dbac.fn_sp_Execute(arsql, ardata)
                If strResult = "1" And (strResult <> "-1" Or strResult <> "-100") Then
                    dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.PURCHASERECEIPT, strTraID, qtysplit(2), 2) 'qtysplit(2) is VoucherNO
                Else
                    Return strResult
                End If
                arsql.Clear()
                ardata.Clear()
                dsPurDetID = dbac.fn_sp_DataSetTblNm("SP_02215_S_E1PurchaseDetID", dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strTraID, 0), "PurDetID")

                Dim strCustomerID As String = dbac.fn_StrRetVal(strE1Sales, "CustomerID")
                Dim strSalesType As String = dbac.fn_StrRetVal(strE1Sales, "InvoiceType")
                Dim strTaxID As String = dbac.fn_StrRetVal(strparam, "TaxID")
                Dim strStockPoint As String = dbac.fn_StrRetVal(strparam, "StockPointID")
                Dim strExecutiveID As String = dbac.fn_StrRetVal(strE1Sales, "ExecutiveID")
                Dim strSaleID As String = dbac.fn_StrRetVal(strE1Sales, "SaleID")
                Dim strSaleNO As String = dbac.fn_StrRetVal(strE1Sales, "SaleNo")
                Dim strSaleTaxID As String = dbac.fn_StrRetVal(strE1Sales, "SaleTaxID")


                If (Not HttpContext.Current.Session("SessE1SalDetailID" & "_" & Guidid) Is Nothing) Then
                    strparamdel = CType(HttpContext.Current.Session("SessE1SalDetailID" & "_" & Guidid), String)
                    If strparamdel <> "" Then
                        strsplit = strparamdel.Split(",")
                        For inti = 0 To UBound(strsplit)
                            strparamdel = dbac.fn_concat("PurchaseReceiptDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplit(inti), 0)
                            ardata.Add(strparamdel)
                            arsql.Add("SP_00490_D_E1txSales")
                        Next
                    End If
                End If

                If Not HttpContext.Current.Session("E1Sales" & "_" & Guidid) Is Nothing Then
                    Dim dblTotalQty As Double = 0
                    Dim dblTotalAmount As Double = 0
                    Dim intIndex As Integer
                    Dim dtE1Sales As DataTable = CType(HttpContext.Current.Session("E1Sales" & "_" & Guidid), DataTable)
                    If dtE1Sales.Rows.Count >= 1 Then
                        For intIndex = 0 To dtE1Sales.Rows.Count - 1
                            dblTotalQty += CDbl(dtE1Sales.Rows(intIndex)("Qty"))
                            dblTotalAmount += CDbl(dtE1Sales.Rows(intIndex)("Qty")) * CDbl(dtE1Sales.Rows(intIndex)("Rate"))
                        Next
                    End If
                    Dim strSubRound() As String = dblTotalAmount.ToString.Split(".")
                    Dim dblRoundOff As Double
                    Dim dblsubTotal As Double
                    If strSubRound.Length > 1 Then
                        If CDbl(strSubRound(1)) > 50 Then
                            dblRoundOff = Format(Math.Abs(Math.Ceiling(dblTotalAmount) - (dblTotalAmount)), "F")
                            dblsubTotal = Format(Math.Abs(Math.Ceiling(dblTotalAmount)), "F")
                        Else
                            dblRoundOff = Format(Math.Abs(Math.Floor(dblTotalAmount) - (dblTotalAmount)), "F")
                            dblsubTotal = Format(Math.Abs(Math.Floor(dblTotalAmount)), "F")
                        End If
                    Else
                        dblRoundOff = Format(Math.Abs((dblTotalAmount) - (dblTotalAmount)), "F")
                        dblsubTotal = Format(Math.Abs(dblTotalAmount), "F")
                    End If

                    STRDATA = dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strSaleID, 1)
                    STRDATA &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                    STRDATA &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                    STRDATA &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strDate, 1)
                    STRDATA &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strCustomerID, 1)
                    STRDATA &= dbac.fn_concat("SaleType", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, strSalesType, 1)
                    STRDATA &= dbac.fn_concat("Against", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1)
                    STRDATA &= dbac.fn_concat("IsVat", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, False, 1)
                    STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strTaxID, 1)
                    STRDATA &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPoint, 1)
                    STRDATA &= dbac.fn_concat("SaleExecutive", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strExecutiveID, 1)
                    STRDATA &= dbac.fn_concat("TotalQuantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dblTotalQty, 1)
                    STRDATA &= dbac.fn_concat("TotalAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dblTotalAmount, 1)
                    STRDATA &= dbac.fn_concat("TotalServiceAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 1)
                    STRDATA &= dbac.fn_concat("TotalServiceTaxAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 1)
                    STRDATA &= dbac.fn_concat("TotalTaxAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 1)
                    STRDATA &= dbac.fn_concat("TotalOtherAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 1)
                    STRDATA &= dbac.fn_concat("SubTotalAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dblTotalAmount, 1)
                    STRDATA &= dbac.fn_concat("RoundOff", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dblRoundOff, 1)
                    STRDATA &= dbac.fn_concat("GrandTotalAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Format(Math.Ceiling(dblsubTotal), "F"), 1)
                    STRDATA &= dbac.fn_concat("CreatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                    STRDATA &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 1)
                    STRDATA &= dbac.fn_concat("Form17", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, False, 1)
                    STRDATA &= dbac.fn_concat("SaleVoucherType", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 2, 1)
                    STRDATA &= dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strTraID, 0)
                    ardata.Add(STRDATA)
                    arsql.Add("SP_02214_IU_tmE1Sales")

                    For intIndex = 0 To dtE1Sales.Rows.Count - 1
                        STRDATA = dbac.fn_concat("SaleDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtE1Sales.Rows(intIndex)("SalesDetailID"), 1)
                        STRDATA &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strSaleID, 1)
                        STRDATA &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleDeliveryID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleDeliveryDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("JobSparesID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtE1Sales.Rows(intIndex)("ItemId"), 1)
                        STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtE1Sales.Rows(intIndex)("TaxID"), 1)
                        STRDATA &= dbac.fn_concat("FixedRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dtE1Sales.Rows(intIndex)("Rate"), 1)
                        STRDATA &= dbac.fn_concat("ItemRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dtE1Sales.Rows(intIndex)("Rate"), 1)
                        STRDATA &= dbac.fn_concat("ItemDiscount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 1)
                        STRDATA &= dbac.fn_concat("CustomerDiscount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 1)
                        STRDATA &= dbac.fn_concat("SaleRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dtE1Sales.Rows(intIndex)("Rate"), 1)
                        STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dtE1Sales.Rows(intIndex)("Qty"), 1)
                        STRDATA &= dbac.fn_concat("Amount_Item", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dtE1Sales.Rows(intIndex)("Amount"), 1)
                        STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 1)
                        STRDATA &= dbac.fn_concat("Amount_Other", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 1)
                        STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dtE1Sales.Rows(intIndex)("Amount"), 1)
                        STRDATA &= dbac.fn_concat("Quantity_Returned", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 1)
                        STRDATA &= dbac.fn_concat("RateType", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, dtE1Sales.Rows(intIndex)("RateType"), 1)
                        STRDATA &= dbac.fn_concat("CostPrice", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dtE1Sales.Rows(intIndex)("CostPrice"), 1)
                        STRDATA &= dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strTraID, 1)
                        STRDATA &= dbac.fn_concat("PurchaseReceiptDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dsPurDetID.Tables("PurDetID").Rows(intIndex)("PurchaseReceiptDetailID"), 0)
                        ardata.Add(STRDATA)
                        arsql.Add("SP_02216_IU_E1txSales")
                    Next

                    For intIndex = 0 To dttax.Rows.Count - 1
                        STRDATA = dbac.fn_concat("SaleTaxID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strSaleTaxID, 1)
                        STRDATA &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strSaleID, 1)
                        STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dttax.Rows(intIndex)("TaxID"), 1)
                        STRDATA &= dbac.fn_concat("Percent", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dttax.Rows(intIndex)("%"), 1)
                        STRDATA &= dbac.fn_concat("Value", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Format(dblTotalAmount, "F"), 1)
                        STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Format(dblTotalAmount * CDbl(dttax.Rows(intIndex)("%")), "F"), 0)
                        ardata.Add(STRDATA)
                        arsql.Add("SP_00484_IU_txSales_Tax")
                    Next

                    'FA_Voucher 
                    STRDATA = dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strSaleID, 0)
                    ardata.Add(STRDATA)
                    arsql.Add("SP_01411_RaiseFA_E1Sales")

                    STRDATA = dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strVoucherID, 0)
                    ardata.Add(STRDATA)
                    arsql.Add("SP_U_tmPurchaseReceipts")


                    strResultE1 = dbac.fn_sp_Execute(arsql, ardata)

                    If strResultE1 <> "" Then
                        If strResultE1 = "1" And (strResultE1 <> "-1" Or strResultE1 <> "-100") Then
                            dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.INVOICE, strSaleID, strSaleNO, 2)
                            sb_SessClear()
                        Else
                            ardata.Clear()
                            arsql.Clear()
                            For intIndex = 0 To dtE1Sales.Rows.Count - 1
                                If CInt(dsPurDetID.Tables("PurDetID").Rows(intIndex)("ItemID")) = CInt(dtE1Sales.Rows(intIndex)("ItemID")) Then
                                    If CInt(dtE1Sales.Rows(intIndex)("SalesDetailID")) = 0 Then
                                        strparamdel = dbac.fn_concat("PurchaseReceiptDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dsPurDetID.Tables("PurDetID").Rows(intIndex)("PurchaseReceiptDetailID"), 0)
                                        ardata.Add(strparamdel)
                                        arsql.Add("SP_00398_D_TraPurreceipt")
                                    End If
                                End If
                            Next
                            strResult = (dbac.fn_sp_Execute(arsql, ardata))
                            Return strResultE1
                        End If
                        'Else
                        '    strResult = (dbac.fn_sp_Execute("sp_00399_D_PurchaseReceipt", strTraID))
                        '    dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.PURCHASERECEIPT, strTraID, qtysplit(2), 4)
                        '    Return strResultE1
                    End If
                End If
            End If
            Return strResult1
        Catch ex As Exception
            dbac.RollbackDBTransaction()
            If ex.Message.Contains("Already Exists") Then
                Return ex.Message
            ElseIf ex.Message = "-100" Then
                Return ex.Message
            Else
                Return "-1"
            End If
            'Return strResult
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return "-1"
    End Function

    Public Function checkPaymentAmountResult(ByVal strVoucherID As String, ByVal strGrandTotal As Double) As String
        Try
            Dim dsPayment As New DataSet
            Dim strchkResult As String = ""
            Dim strParamData As String = ""
            strParamData = dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 0)
            dsPayment = dbac.fn_sp_DataSetTblNm("sp_10261_s_PurchaseReceiptPayment", strParamData, "RetPayment")

            If Not dsPayment Is Nothing Then
                If dsPayment.Tables.Count > 0 Then
                    If dsPayment.Tables("RetPayment").Rows.Count > 0 Then
                        If CDbl(strGrandTotal) < CDbl(dsPayment.Tables("RetPayment").Rows(0)("PaidAmount")) Then
                            strchkResult = "Purchase Receipt Amount should be >= Payment Amount ( RS. " & dsPayment.Tables("RetPayment").Rows(0)("PaidAmount") & " )"
                        End If
                    End If
                End If
            End If
          
            Return strchkResult

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    Sub sb_SessClear()
        Try
            Dim dt As DataTable
            HttpContext.Current.Session("SessPurReceiptID" & "_" & Guidid) = Nothing
            'HttpContext.Current.Session("purreceipttflag") = Nothing
            If Not (Session("SessPurReceipt" & "_" & Guidid) Is Nothing) Then
                dt = CType(Session("SessPurReceipt" & "_" & Guidid), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessPurReceipt" & "_" & Guidid) = dt
            End If
            If Not (Session("PurRep_OthCharge" & "_" & Guidid) Is Nothing) Then
                dt = CType(Session("PurRep_OthCharge" & "_" & Guidid), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("PurRep_OthCharge" & "_" & Guidid) = dt
            End If
            If Not (Session("purRectax" & "_" & Guidid) Is Nothing) Then
                dt = CType(Session("purRectax" & "_" & Guidid), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("purRectax" & "_" & Guidid) = dt
            End If
            If Not (Session("PurRep_OthExpenses" & "_" & Guidid) Is Nothing) Then
                dt = CType(Session("PurRep_OthExpenses" & "_" & Guidid), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("PurRep_OthExpenses" & "_" & Guidid) = dt
            End If

            Session("DT_PurReceiptSerialNoID" & "_" & Guidid) = Nothing
            Session("PurserialSummaryDelFlag" & "_" & Guidid) = Nothing

            If Not (Session("DT_PurReceiptSerialNo" & "_" & Guidid) Is Nothing) Then
                dt = CType(Session("DT_PurReceiptSerialNo" & "_" & Guidid), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("DT_PurReceiptSerialNo" & "_" & Guidid) = dt
            End If

            If Not (Session("DT_PurReceiptSNoSummary" & "_" & Guidid) Is Nothing) Then
                dt = CType(Session("DT_PurReceiptSNoSummary" & "_" & Guidid), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("DT_PurReceiptSNoSummary" & "_" & Guidid) = dt
            End If
            'If Not (Session("PurRep_OthExpenses") Is Nothing) Then
            '    Dim dt As DataTable
            '    dt = CType(Session("PurRep_OthExpenses"), DataTable)
            '    dt.Rows.Clear()
            '    dt.AcceptChanges()
            '    Session("PurRep_OthExpenses") = dt
            'End If
        Catch ex As Exception
            Return
        End Try
    End Sub

    Private Function CheckQtyBeforeInsertUpdate(ByVal strDCPurReturnID As String, ByVal stockparam As String, ByVal intAgainst As Int16, ByVal qtysplit As String, ByVal strmode As String, ByVal strstockpoint As String, ByVal hiddate As Date, ByVal strUomCtrl As String) As String
        Try
            Dim ds As New System.Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList
            Dim strparam As String = ""
            Dim strdata As String

            Dim strNewSP As String = ""
            Dim strOldSP As String = ""
            Dim strOld(), strOldData(), strNew(), strNewData() As String



            strDCPurReturnID = strDCPurReturnID & "~"
            ' Checking for Deleted Items in Session
            Dim dsDelItems As New System.Data.DataSet
            Dim dsStock As New System.Data.DataSet
            Dim intCnt As Int16

            Dim Dvaq() As Data.DataRow
            Dvaq = dbac.fn_UpdateDetail_Dt_X(dt)

            Dim strMessage As String = ""

            If (strmode.ToLower = "u") Then

                strOldData = strstockpoint.Split("~")
                strNewData = stockparam.Split("~")

                strOld = strOldData(0).Split("$")
                strNew = strNewData(0).Split("$")

                strNewSP = strNew(2)
                strOldSP = strOld(2)

                Dim strparamdel As String
                Dim StrPurRecDelID() As String
                Dim intIndex As Int16
                If (Not HttpContext.Current.Session("SessPurReceiptID" & "_" & Guidid) Is Nothing) Then
                    strparamdel = CType(HttpContext.Current.Session("SessPurReceiptID" & "_" & Guidid), String)
                    If strparamdel.Trim <> "" Then
                        StrPurRecDelID = strparamdel.Split(",")
                        For intIndex = 0 To UBound(StrPurRecDelID)
                            If StrPurRecDelID(intIndex) <> "" Then
                                astrSql.Add("SP_00532_S_ItemDet")
                                strdata = dbac.fn_concat("PurRecDetId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, StrPurRecDelID(intIndex), 0)
                                astrData.Add(strdata)
                                astrNme.Add("ItemDet" & intIndex)
                            End If
                        Next
                        If (astrSql.Count > 0) Then
                            dsDelItems = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

                            astrSql.Clear()
                            astrData.Clear()
                            astrNme.Clear()

                            For intIndex = 0 To UBound(StrPurRecDelID)
                                If StrPurRecDelID(intIndex) <> "" Then
                                    If (dsDelItems.Tables("ItemDet" & intIndex).Rows.Count > 0) Then
                                        strdata = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                        strdata &= strstockpoint   'dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, stockpointid, 1)
                                        strdata &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                                        strdata &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                                        strdata &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                                        strdata &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dsDelItems.Tables("ItemDet" & intIndex).Rows(0)("ItemId"), 1)
                                        strdata &= strDCPurReturnID
                                        'strdata &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDCPurchaseID, 1)
                                        strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.PURCHASERECEIPT, 1)
                                        strdata &= dbac.fn_concat("Optional_Voucher", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)
                                        astrData.Add(strdata)
                                        'astrSql.Add("SP_S_stock")
                                        astrSql.Add("sp_00841_S_Stock")
                                        astrNme.Add("stock" & CStr(intIndex))
                                    End If
                                End If
                            Next
                            If (astrSql.Count > 0) Then
                                dsStock = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                                astrSql.Clear()
                                astrData.Clear()
                                astrNme.Clear()
                                If Not dsStock Is Nothing Then
                                    strMessage = ""
                                    For intIndex = 0 To UBound(StrPurRecDelID)
                                        If StrPurRecDelID(intIndex) <> "" Then
                                            If dsStock.Tables("stock" & CStr(intIndex)).Rows.Count > 0 And dsDelItems.Tables("ItemDet" & intIndex).Rows.Count > 0 Then
                                                If dsStock.Tables("stock" & CStr(intIndex)).Rows(0)("stock") < 0 Then
                                                    'strMessage &= " Stock for " & dsDelItems.Tables("ItemDet" & intIndex).Rows(0)("POItem_PODetailId") & " (deleted) must be > " & dsDelItems.Tables("ItemDet" & intIndex).Rows(0)("Quantity") & Chr(13)
                                                    strMessage &= Chr(13) & dsDelItems.Tables("ItemDet" & intIndex).Rows(0)("POItem_PODetailId") & " :" & " Qty should be > = " & Math.Abs(CDbl(dsDelItems.Tables("ItemDet" & intIndex).Rows(0)("Quantity")))
                                                End If
                                            End If
                                        End If
                                    Next
                                    If (strMessage.Trim <> "") Then
                                        HttpContext.Current.Session("SessPurReceiptID" & "_" & Guidid) = Nothing
                                        Return ModuleEnum.ModuleError.RELOAD & ",Reload the Voucher and Try Again " & Chr(13) & strMessage
                                    End If
                                Else
                                    HttpContext.Current.Session("SessPurReceiptID" & "_" & Guidid) = Nothing
                                    Return ModuleEnum.ModuleError.RELOAD & ",Reload the Voucher and Try Again"
                                End If
                            End If
                        End If
                    End If
                End If

                'Checking for Deleted Items in Session

                'Dvaq = dbac.fn_UpdateDetail_Dt_X(dt)
                Dvaq = dbac.fn_UpdateDetail_Dt_NDX(dt)
                'Stock  Checking for Items in Interface in Update Mode
                For intCnt = 0 To Dvaq.Length - 1
                    strdata = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                    strdata &= strstockpoint
                    strdata &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                    strdata &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                    strdata &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                    strdata &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intCnt)("ItemId"), 1)
                    strdata &= strDCPurReturnID
                    strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.PURCHASERECEIPT, 1)
                    strdata &= dbac.fn_concat("Optional_Voucher", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)
                    astrData.Add(strdata)
                    'astrSql.Add("SP_S_stock")
                    astrSql.Add("sp_00841_S_Stock")
                    astrNme.Add("stock" & CStr(intCnt))
                Next
                ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                If Not ds Is Nothing Then
                    strMessage = ""
                    For intCnt = 0 To Dvaq.Length - 1
                        If ds.Tables("stock" & CStr(intCnt)).Rows.Count > 0 Then
                            If (strOldSP = strNewSP) Then
                                If Dvaq(intCnt)("BaseQty") + ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock") < 0 Then
                                    strMessage &= Chr(13) & Dvaq(intCnt)("PartNumber") & " :" & " Qty should be > = " & Math.Round(Math.Abs(CDbl(ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock"))), CInt(Dvaq(intCnt)("Baseuomscale")))
                                End If
                            Else
                                If ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock") < 0 Then
                                    strMessage &= Chr(13) & Dvaq(intCnt)("PartNumber") & " :" & " Qty should be > = " & Math.Round(Math.Abs(CDbl(ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock"))), CInt(Dvaq(intCnt)("Baseuomscale")))
                                End If
                            End If
                        End If
                'shanthi
                ''If strMessage = "" Then
                ''    If ds.Tables("stock" & CStr(intCnt)).Rows.Count > 0 Then
                ''        If Dvaq(intCnt)("Qty") > ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock") Then
                ''            strMessage &= "Purchase Receipt Qty for " & Dvaq(intCnt)("PartNumber") & " should be < " & Dvaq(intCnt)("Qty") & "  Current Stock ->  " & ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock") & Chr(13)
                ''        End If
                ''    Else
                ''        strMessage &= "No Stock for " & Dvaq(intCnt)("PartNumber") & Chr(13)
                ''    End If
                ''End If
                'shanthi
                    Next
                    If (strMessage.Length > 0) Then
                        Return strMessage & " (To avoid -ve stock) "
                    End If
                End If

            End If

            strdata = ""

            'Dvaq = dbac.fn_UpdateDetail_Dt_X(dt)
            Dvaq = dbac.fn_UpdateDetail_Dt_NDX(dt)

            'If intAgainst = 2 Then
            'If qtysplit = "0" Then
            strDCPurReturnID = strDCPurReturnID.Substring(0, strDCPurReturnID.Length - 1)
            For intCnt = 0 To Dvaq.Length - 1
                'Dim strDCPSplit() As String = strDCPurReturnID.Split("~")
                Dim strit() As String = Dvaq(intCnt)("POItem_PODetailId_id").ToString.Split(":")
                strparam = dbac.fn_concat("PurchaseOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strit(0), 1)
                strparam &= strDCPurReturnID 'dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strDCPurReturnID, 0)
                astrData.Add(strparam)
                astrSql.Add("SP_00531_S_PurReceiptQtynew")
                astrNme.Add(CStr(intCnt))
            Next
            'End If
            'End If
            'If (strmode.ToLower = "u") Then
            '    For intCnt = 0 To Dvaq.Length - 1
            '        strdata = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
            '        strdata &= strstockpoint   'dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, stockpointid, 1)
            '        strdata &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
            '        strdata &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
            '        strdata &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            '        strdata &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intCnt)("ItemId"), 1)
            '        strdata &= strDCPurReturnID
            '        'strdata &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDCPurchaseID, 1)
            '        strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.PURCHASERECEIPT, 0)

            '        astrData.Add(strdata)
            '        astrSql.Add("SP_S_stock")
            '        astrNme.Add("stock" & CStr(intCnt))
            '    Next
            'End If
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
            'If (strmode.ToLower = "u") Then
            '    If Not ds Is Nothing Then
            '        strMessage = ""
            '        For intCnt = 0 To Dvaq.Length - 1
            '            If ds.Tables("stock" & CStr(intCnt)).Rows.Count > 0 Then
            '                If Dvaq(intCnt)("Qty") + ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock") < 0 Then
            '                    strMessage &= " Stock for " & Dvaq(intCnt)("PartNumber") & " should be Greater than " & Dvaq(intCnt)("Qty") & Chr(13)
            '                End If
            '            End If
            '        Next
            '        If (strMessage.Length > 0) Then
            '            Return strMessage
            '        End If
            '    End If
            'End If
            If Not ds Is Nothing Then
                strMessage = ""
                If intAgainst = 2 Then
                    If qtysplit = "0" Then
                        For intCnt = 0 To Dvaq.Length - 1
                            If ds.Tables(CStr(intCnt)).Rows.Count > 0 Then
                                If CDbl(Dvaq(intCnt)("Qty")) > CDbl(ds.Tables(CStr(intCnt)).Rows(0)("MaxQty")) Then
                                    strMessage &= Chr(13) & "PONO :" & Dvaq(intCnt)("PONO") & " - " & Dvaq(intCnt)("POItem_PODetailId") & " - " & " Qty should be <= " & Math.Round(CDbl(ds.Tables(CStr(intCnt)).Rows(0)("MaxQty")), CInt(Dvaq(intCnt)("uomscale")))
                                End If
                            End If
                            If strUomCtrl = "1" Then
                                If ds.Tables(CStr(intCnt)).Rows.Count > 0 Then
                                    If CDbl(Dvaq(intCnt)("BaseQty")) > CDbl(ds.Tables(CStr(intCnt)).Rows(0)("MaxBaseQty")) Then
                                        strMessage &= Chr(13) & "PONO :" & Dvaq(intCnt)("PONO") & " - " & Dvaq(intCnt)("POItem_PODetailId") & " : " & " BaseQty should be <= " & Math.Round(CDbl(ds.Tables(CStr(intCnt)).Rows(0)("MaxBaseQty")), CInt(Dvaq(intCnt)("Baseuomscale")))
                                    End If
                                End If
                            End If
                        Next
                    End If
                End If
                If (strMessage.Length > 0) Then
                    Return strMessage & " (Bal.Receivable Qty) "
                End If
            Else
                Return "Error! Qty Checking - Data Doesnt Exists in DataBase"
            End If


            'shanthi
            If strDCPurReturnID <> "0" Then
                'If intAgainst = 2 Then
                '    If qtysplit = "0" Then
                Dim purchasereceiptid, purchasereceipt
                purchasereceipt = strDCPurReturnID.Split("~")
                purchasereceiptid = purchasereceipt(0).Split("$")
                For intCnt = 0 To Dvaq.Length - 1
                    If purchasereceiptid(2) <> "0" Then
                        ds = Nothing
                        strdata = dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, purchasereceiptid(2), 1)
                        strdata &= dbac.fn_concat("itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intCnt)("itemid"), 0)
                        ds = dbac.fn_sp_DataSetTblNm("sp_00862_S_PRQty", strdata, "QtyRec")
                        If (Not ds Is Nothing) Then
                            If ds.Tables("QtyRec").Rows.Count > 0 Then
                                If Dvaq(intCnt)("Qty") < ds.Tables("QtyRec").Rows(0)("MinQty") Then
                                    strMessage &= Chr(13) & "PONO :" & Dvaq(intCnt)("PONO") & " - " & Dvaq(intCnt)("PartNumber") & " - Qty should be >= " & Math.Round(CDbl(ds.Tables("QtyRec").Rows(0)("MinQty")), CInt(Dvaq(intCnt)("uomscale")))
                                End If
                            End If
                            If strUomCtrl = "1" Then
                                If ds.Tables("QtyRec").Rows.Count > 0 Then
                                    If Dvaq(intCnt)("BaseQty") < ds.Tables("QtyRec").Rows(0)("MinBaseQty") Then
                                        strMessage &= Chr(13) & "PONO :" & Dvaq(intCnt)("PONO") & " - " & Dvaq(intCnt)("PartNumber") & " - BaseQty should be >= " & Math.Round(CDbl(ds.Tables("QtyRec").Rows(0)("MinBaseQty")), CInt(Dvaq(intCnt)("Baseuomscale")))
                                    End If
                                End If
                            End If
                        End If
                    End If
                Next
                'End If
                'End If
                If (strMessage.Length > 0) Then
                    Return strMessage & " (PurRtn Qty) "
                End If
            End If
            'shanthi

            '  shanthi 12-jan-2009 Date Checking Voucher Date > = PO Date
            ' ''If intAgainst = 2 Then
            ' ''    Dim arsqldate As New ArrayList
            ' ''    Dim arstrdate As New ArrayList

            ' ''    Dvaq = dbac.fn_UpdateDetail_Dt_X(dt)

            ' ''    Dim strpoid As String = ""

            ' ''    For intCnt = 0 To Dvaq.Length - 1
            ' ''        ds = Nothing
            ' ''        If strpoid <> CStr(Dvaq(intCnt)("POId")) Then
            ' ''            strdata = dbac.fn_concat("POID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intCnt)("POId"), 0)
            ' ''            arstrdate.Add(strdata)
            ' ''            arsqldate.Add("sp_00370_S_PODate")
            ' ''            strpoid = CStr(Dvaq(intCnt)("POId"))
            ' ''        End If
            ' ''    Next
            ' ''    strpoid = ""
            ' ''    ds = dbac.fn_sp_DataSet(arsqldate, arstrdate)

            ' ''    Dim intIndex As Integer = 0
            ' ''    For intCnt = 0 To Dvaq.Length - 1
            ' ''        If strpoid <> CStr(Dvaq(intCnt)("POId")) Then
            ' ''            If hiddate < CDate(ds.Tables(CStr(intIndex)).Rows(0)("PODate")) Then
            ' ''                strMessage &= CStr(Dvaq(intCnt)("PONO")) & "/" & Format(CDate(CStr(ds.Tables(CStr(intIndex)).Rows(0)("PODate"))), "dd-MMM-yyyy") & ","
            ' ''            End If
            ' ''            intIndex = intIndex + 1
            ' ''            strpoid = CStr(Dvaq(intCnt)("POId"))
            ' ''        End If
            ' ''    Next

            ' ''Dim dtDate As New DataTable()

            ' ''Dim PODate As New DataColumn("PODate")
            ' ''dtDate.Columns.Add(PODate)



            ' ''Dim intIndex As Integer = 0
            ' ''Dim dr As DataRow
            ' ''For intIndex = 0 To Dvaq.Length - 1
            ' ''    dr = dtDate.NewRow
            ' ''    dr("PODate") = ds.Tables(intIndex).Rows(0)("PODate")
            ' ''    dtDate.Rows.Add(dr)
            ' ''Next
            ' ''dtDate.AcceptChanges()

            ' ''With dtDate.DefaultView
            ' ''    .Sort = "PODate"


            ' ''    For intCnt = 0 To .Count - 1
            ' ''        If strpoid <> CStr(Dvaq(intCnt)("POId")) Then
            ' ''            intIndex = intIndex + 1
            ' ''            strpoid = CStr(Dvaq(intCnt)("POId"))
            ' ''            If hiddate < CDate(.Item(intCnt)("PODate")) Then
            ' ''                strMessage &= CStr(Dvaq(intCnt)("PONO")) & "/" & Format(CDate(CStr(.Item(intCnt)("PODate"))), "dd-MMM-yyyy") & ","
            ' ''            End If
            ' ''        End If
            ' ''    Next
            ' ''End With


            ' ''    If (strMessage.Length > 0) Then
            ' ''        Return "Voucher Date Should be > = PO Date (PO :  " & Left(strMessage, strMessage.Length - 1) & " )"
            ' ''    End If
            ' ''End If
            '   shanthi 12-jan-2009 Date Checking Voucher Date > = PO Date


            'Nathan New
            If intAgainst = 2 Then
                Dim arsqldate As New ArrayList
                Dim arstrdate As New ArrayList

                ' Dvaq = dbac.fn_UpdateDetail_Dt_X(dt)
                With dt.DefaultView
                    .Sort = "POId"

                    Dim strpoid As String = ""

                    For intCnt = 0 To .Count - 1
                        ds = Nothing
                        If strpoid <> CStr(.Item(intCnt)("POId")) Then
                            strdata = dbac.fn_concat("POID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, .Item(intCnt)("POId"), 0)
                            arstrdate.Add(strdata)
                            arsqldate.Add("sp_00370_S_PODate")
                            strpoid = CStr(.Item(intCnt)("POId"))
                        End If
                    Next
                    strpoid = ""
                    ds = dbac.fn_sp_DataSet(arsqldate, arstrdate)

                    Dim intIndex As Integer = 0
                    For intCnt = 0 To .Count - 1
                        If strpoid <> CStr(.Item(intCnt)("POId")) Then
                            If hiddate < CDate(ds.Tables(CStr(intIndex)).Rows(0)("PODate")) Then
                                strMessage &= CStr(.Item(intCnt)("PONO")) & "/" & Format(CDate(CStr(ds.Tables(CStr(intIndex)).Rows(0)("PODate"))), "dd-MMM-yyyy") & ","
                            End If
                            intIndex = intIndex + 1
                            strpoid = CStr(.Item(intCnt)("POId"))
                        End If
                    Next
                End With
                If (strMessage.Length > 0) Then
                    Return "Voucher Date Should be > = PO Date (PO :  " & Left(strMessage, strMessage.Length - 1) & " )"
                End If
            End If

            Return strMessage
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    Private Function CheckQtyBeforeInsertUpdateNevStock(ByVal strVoucherID As String, ByVal strStockPoint As String, ByVal StrDate As String) As String
        Try
            Dim ds As New System.Data.DataSet, dt As New System.Data.DataTable
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList
            Dim strData As String = ""
            dt = CType(HttpContext.Current.Session("SessPurReceipt" & "_" & Guidid), System.Data.DataTable)

            Dim Dvaq() As Data.DataRow
            Dim intIndex As Integer
            Dim intCnt As Integer
            Dim strMessage As String = ""

            'Dvaq = dbac.fn_UpdateDetail_Dt_DX(dt)
            Dvaq = dbac.fn_UpdateDetail_Dt_NDX(dt)

            For intIndex = 0 To Dvaq.Length - 1
                If (Dvaq.Length > 0) Then
                    strData = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                    strData &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPoint, 1)
                    strData &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1) 'StrDate, 1)
                    strData &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                    strData &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                    strData &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intIndex)("ItemId"), 1)
                    strData &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                    strData &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.PURCHASERECEIPT, 1)
                    strData &= dbac.fn_concat("Optional_Voucher", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)
                    astrData.Add(strData)
                    astrSql.Add("sp_00841_S_Stock")
                    astrNme.Add("stock" & CStr(intIndex))
                End If
            Next

            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
            If strVoucherID > 0 Then
                If Not ds Is Nothing Then
                    strMessage = ""
                    For intCnt = 0 To Dvaq.Length - 1
                        If ds.Tables("stock" & CStr(intCnt)).Rows.Count > 0 Then
                            If Dvaq(intCnt)("ICURRENT_AMD") <> "I" Then
                                If strVoucherID > 0 Then
                                    If CDbl(ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock")) < 0 Then
                                        If CDbl(Dvaq(intCnt)("BaseQty")) < Math.Abs(CDbl(ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock"))) Then
                                            strMessage &= "Part Number :" & Dvaq(intCnt)("PartNumber") & " Qty should be >= " & Math.Abs(CDbl(ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock"))) & Chr(13)
                                        End If
                                        'ElseIf CDbl(Dvaq(intCnt)("Qty")) > CDbl(ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock")) Then
                                        '    strMessage &= "Part Number :" & Dvaq(intCnt)("PartNumber") & " : Qty exceed received Qty (" & ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock") & " )" & Chr(13)
                                    End If
                                    'Else
                                    '    If CDbl(Dvaq(intCnt)("Qty")) > CDbl(ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock")) Then
                                    '        strMessage &= "Part Number :" & Dvaq(intCnt)("PartNumber") & " should be <= " & ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock") & Chr(13)
                                    '    End If
                                End If
                            End If
                        End If
                    Next
                End If
                If (strMessage.Length > 0) Then
                    Return strMessage
                End If
            End If
            Return strMessage
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
Public Function fn_GetPartNumberList(ByVal searchtest As String) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            Dim cv As New ConvertDtToStr
            Dim ret As String = ""
            astrData.Add(dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
            astrSql.Add("SP_ItemSearch")
            astrtblnm.Add("AG")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
            If Not ds Is Nothing Then
                ret = cv.ConvertDtToStr(ds.Tables("ag"), "PartNumber", "itemid")
            End If
            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
Public Function GetSupplierGST(ByVal strparam As String) As String
        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim StateID As Integer
            Dim GSTApplicable As Integer
            Dim intGSTScheme As Integer
            Dim strAdd1 As String = ""
            Dim strAdd2 As String = ""
            Dim strCity As String = ""
            Dim strPincode As String = ""
            Dim StrGST As String = ""
            Dim StrState As String = ""
            Dim retstring As String = ""

            ds = dbac.fn_sp_DataSetTblNm("SP_02212_S_SupplierGST", strparam, "GST")

            If Not ds Is Nothing Then
                If (ds.Tables("GST").Rows.Count > 0) Then
                    StateID = RepNull(ds.Tables("GST").Rows(0)("StateID"))
                    GSTApplicable = RepNull(ds.Tables("GST").Rows(0)("GSTApplicable"))
                    intGSTScheme = RepNull(ds.Tables("GST").Rows(0)("GSTScheme"))
                    strAdd1 = RepNull(ds.Tables("GST").Rows(0)("Address1"))
                    strAdd2 = RepNull(ds.Tables("GST").Rows(0)("Address2"))
                    strCity = RepNull(ds.Tables("GST").Rows(0)("City"))
                    strPincode = RepNull(ds.Tables("GST").Rows(0)("Pincode"))
                    StrState = RepNull(ds.Tables("GST").Rows(0)("StateName"))
                    StrGST = RepNull(ds.Tables("GST").Rows(0)("GST"))
                End If
            End If

            retstring = StateID & "^" & GSTApplicable & "^" & intGSTScheme & "^" & strAdd1 & "^" & strAdd2 & "^" & strCity & "^" & strPincode & "^" & StrState & "^" & StrGST

            Return retstring

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fn_GetItemData(ByVal strparam As String) As String
        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim retstring As String = ""
            Dim strItem As String = ""
            Dim RateType As Integer

            strparam = dbac.fn_StrReplace(strparam, "BranchID", HttpContext.Current.Session("BranchID"))
            ds = dbac.fn_sp_DataSetTblNm("sp_00532_S_ItemsDet", strparam, "ItD")

            Dim intItemid As Integer = 0
            Dim dblrate As Double = 0
            Dim dblSaleRate As Double = 0
            Dim dblItmdis As Double = 0
            Dim inttaxid As Integer
            Dim struom As String
            Dim intuomid As Integer
            Dim inttaxpercent As Double
            Dim dblUOMScale As Double
            Dim intqty As Integer
            Dim Rate As Double = 0
            Dim intTUOMID As Int16 = 0
            Dim intTUOMScale As Int16 = 0
            Dim intTranuomname As String = ""
            Dim strSerialNoType As String = ""
            Dim strSerialNoName As String = ""
            Dim strPacking As String = ""
            Dim intIsService As Integer
            Dim intCommodityID As Integer
            Dim strCommodityCode As String = ""
            Dim intClassificationID As Integer
            Dim dblItemRate As Double = 0

            If Not ds Is Nothing Then
                If (ds.Tables("itd").Rows.Count > 0) Then
                    strItem = RepNull(ds.Tables("itd").Rows(0)("itemname"))
                    intItemid = RepNull(ds.Tables("itd").Rows(0)("itemid"))

                    If Not IsDBNull(ds.Tables(0).Rows(0)("rate")) Then
                        If ds.Tables(0).Rows(0)("rate") > 0 Then
                            dblrate = RepNull(ds.Tables("itd").Rows(0)("rate"))
                            Rate = RepNull(ds.Tables("itd").Rows(0)("rate"))
                        Else
                            dblrate = 0
                        End If
                    End If


                    If Not IsDBNull(ds.Tables(0).Rows(0)("taxid")) Then
                        If ds.Tables(0).Rows(0)("taxid") > 0 Then
                            inttaxid = RepNull(ds.Tables("itd").Rows(0)("taxid"))
                        Else
                            inttaxid = 0
                        End If
                    End If

                    If Not IsDBNull(ds.Tables(0).Rows(0)("TaxPercent")) Then
                        If ds.Tables(0).Rows(0)("TaxPercent") > 0 Then
                            inttaxpercent = RepNull(ds.Tables("itd").Rows(0)("TaxPercent"))
                        Else
                            inttaxpercent = 0
                        End If
                    End If


                    struom = RepNull(ds.Tables("itd").Rows(0)("uomname"))
                    intuomid = RepNull(ds.Tables("itd").Rows(0)("uomid"))
                    dblUOMScale = RepNull(ds.Tables("itd").Rows(0)("uomscale"))

                    intqty = 0

                    RateType = ds.Tables(0).Rows(0)("RateType")

                    intTUOMID = ds.Tables(0).Rows(0)("Tran_Uomid")
                    intTUOMScale = ds.Tables(0).Rows(0)("Tran_UOMScale")
                    intTranuomname = ds.Tables(0).Rows(0)("Tran_uomname")

                    strPacking = ds.Tables(0).Rows(0)("Packing")
                    strSerialNoType = ds.Tables(0).Rows(0)("SerialNoType")
                    strSerialNoName = ds.Tables(0).Rows(0)("SerialNoName")
                    intIsService = ds.Tables(0).Rows(0)("IsService")
                    intCommodityID = RepNull(ds.Tables("itd").Rows(0)("CommodityID"))
                    strCommodityCode = ds.Tables("itd").Rows(0)("Commoditycode")
                    intClassificationID = ds.Tables("itd").Rows(0)("ClassificationID")
                    dblItemRate = ds.Tables("itd").Rows(0)("ClassificationID")

                End If
            End If


            retstring = strItem & "^" & intItemid & "^" & dblrate & "^" & inttaxid & "^" & inttaxpercent & "^" & struom & "^" & intuomid & "^" & dblUOMScale & "^" & intqty & "^" & RateType & "^" & intTUOMID & "^" & intTUOMScale & "^" & intTranuomname & "^" & strPacking & "^" & strSerialNoType & "^" & strSerialNoName & "^" & intIsService & "^" & intCommodityID & "^" & strCommodityCode & "^" & intClassificationID

            Return retstring


        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    ''<WebMethod(EnableSession:=True)> _
    ''Public Function fn_GetPurchasenoDet(ByVal strparam As String) As String
    ''    Try
    ''        Dim ds As New DataSet
    ''        Dim dbac As New DBAccess.DBAccess
    ''        Dim retstring As String = ""
    ''        Dim strItem As String = ""
    ''        Dim RateType, intitemid As Integer
    ''        Dim txt_Rate As TextBox

    ''        ds = dbac.fn_sp_DataSetTblNm("sp_00394_S_PurOrderItems", strparam, "ItD")

    ''        Dim intPurchaseorderid As Integer
    ''        Dim strName As String
    ''        Dim intuomid, inttaxpercent As Integer
    ''        Dim dblUOMScale As Double
    ''        Dim stritemcode, stricode As String
    ''        Dim intqty As Integer
    ''        Dim Rate As Double = 0
    ''        Dim strparamdata As String
    ''        stritemcode = "Select$-1~"

    ''        If Not ds Is Nothing Then
    ''            If (ds.Tables("itd").Rows.Count > 0) Then

    ''                Dim strsplit() As String
    ''                strparamdata = RepNull(ds.Tables("itd").Rows(0)("PurchaseOrderDetailID"))
    ''                strsplit = strparamdata.Split(":")
    ''                intPurchaseorderid = strsplit(1)
    ''                intitemid = strsplit(0)
    ''                strName = RepNull(ds.Tables("itd").Rows(0)("ItemName"))
    ''                '  stritemcode = "<Option value=" & RepNull(ds.Tables("itd").Rows(0)("ItemCode")) & ">" & RepNull(ds.Tables("itd").Rows(0)("ItemName")) & "</Option>"
    ''                stritemcode &= RepNull(ds.Tables("itd").Rows(0)("ItemCode")) & "$" & intitemid & "~"
    ''                stricode = RepNull(ds.Tables("itd").Rows(0)("ItemCode"))
    ''            End If

    ''        End If
    ''        '  retstring = stritemcode '
    ''        retstring = strName & "^" & intPurchaseorderid & "^" & stritemcode & "^" & stricode & "^" & intitemid & "^" & strparamdata

    ''        Return retstring


    ''    Catch ex As Exception
    ''        Return ex.Message
    ''    End Try
    ''End Function

    <WebMethod(EnableSession:=True)> _
       Public Function fn_GetPurchasepartnoDet(ByVal strparam As String) As String
        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim retstring As String = ""
            Dim strItem As String = ""
            Dim intitemid, intRateType As Integer
            ds = dbac.fn_sp_DataSetTblNm("SP_00395_S_POItemsDet", strparam, "POITDetail")

            Dim strPartNo As String
            Dim intuomid, BaseUOMID As Integer
            Dim dblUOMScale, dblrate, BaseUomScale As Double
            Dim struom, BaseUOM, strtax As String
            Dim intPONO, intpoid, inttaxid, intPurchaseOrderDetailID As Integer
            Dim intqty, intBaseQty, intEnterableQty, dblTaxPercent, intReceivedQty As Double
            Dim Rate As Double = 0
            Dim BaseRate As Double = 0
            Dim dblamount As Double = 0
            Dim intPurReceiptDetailId, intDelFalg, intCurQty As Int16
            'PONO,'POID,'POItem_PODetailId,'POItem_PODetailId_id,'PartNumber,'Item,'ItemId,'PurReceiptDetailId,
            'UOM,'UOMID,'UomScale,'Qty,'Rate,'Amount,
            'BaseUOM'BaseUOMID,'Baseuomscale,'BaseQty,'BaseRate,
            'TaxPercent,'TaxID,'EnterableQty,'CurrentQty,
            'AllowDeletion,'RateType
            Dim strSerialNoType As String = ""
            Dim strSerialNoName As String = ""
            Dim strPacking As String = ""
            Dim intIsService As Integer
            Dim intCommodityID As Integer
            Dim strCommodityCode As String = ""
            Dim intClassificationID As Integer
            Dim DiscPer As Double = 0
            Dim DiscAmount As Double = 0
            Dim ItemRate As Double = 0


            If Not ds Is Nothing Then
                If (ds.Tables("POITDetail").Rows.Count > 0) Then
                    intpoid = RepNull(ds.Tables("POITDetail").Rows(0)("PurchaseOrderID"))
                    strPartNo = RepNull(ds.Tables("POITDetail").Rows(0)("partnumber"))
                    intPurchaseOrderDetailID = RepNull(ds.Tables("POITDetail").Rows(0)("PurchaseOrderDetailID"))
                    strItem = RepNull(ds.Tables("POITDetail").Rows(0)("ItemDesc"))
                    intitemid = RepNull(ds.Tables("POITDetail").Rows(0)("itemid"))
                    intPurReceiptDetailId = 0
                    struom = RepNull(ds.Tables("POITDetail").Rows(0)("UOM"))
                    intuomid = RepNull(ds.Tables("POITDetail").Rows(0)("UOMID"))
                    dblUOMScale = RepNull(ds.Tables("POITDetail").Rows(0)("Uomscale"))
                    intqty = RepNull(ds.Tables("POITDetail").Rows(0)("Qty"))
                    dblrate = RepNull(ds.Tables("POITDetail").Rows(0)("rate"))
                    dblamount = RepNull(ds.Tables("POITDetail").Rows(0)("Rate")) * RepNull(ds.Tables("POITDetail").Rows(0)("Qty"))
                    BaseUOM = RepNull(ds.Tables("POITDetail").Rows(0)("BaseUOM"))
                    BaseUOMID = RepNull(ds.Tables("POITDetail").Rows(0)("BaseUOMID"))
                    BaseUomScale = RepNull(ds.Tables("POITDetail").Rows(0)("Baseuomscale"))
                    intBaseQty = RepNull(ds.Tables("POITDetail").Rows(0)("BaseQty"))
                    BaseRate = RepNull(ds.Tables("POITDetail").Rows(0)("BaseRate"))
                    dblTaxPercent = RepNull(ds.Tables("POITDetail").Rows(0)("TaxPercent"))
                    inttaxid = RepNull(ds.Tables("POITDetail").Rows(0)("TaxID"))
                    intEnterableQty = RepNull(ds.Tables("POITDetail").Rows(0)("EnterableQty"))
                    intCurQty = 0
                    intDelFalg = 0
                    intRateType = RepNull(ds.Tables("POITDetail").Rows(0)("RateType"))

                    strPacking = RepNull(ds.Tables("POITDetail").Rows(0)("Packing"))
                    strSerialNoType = RepNull(ds.Tables("POITDetail").Rows(0)("SerialNoType"))
                    strSerialNoName = RepNull(ds.Tables("POITDetail").Rows(0)("SerialNoName"))
                    intIsService = RepNull(ds.Tables("POITDetail").Rows(0)("IsService"))
                    intCommodityID = RepNull(ds.Tables("POITDetail").Rows(0)("CommodityID"))
                    strCommodityCode = ds.Tables("POITDetail").Rows(0)("Commoditycode")
                    DiscPer = RepNull(ds.Tables("POITDetail").Rows(0)("DiscountPercent"))
                    DiscAmount = RepNull(ds.Tables("POITDetail").Rows(0)("DiscountAmount"))
                    intClassificationID = RepNull(ds.Tables("POITDetail").Rows(0)("ClassificationID"))
                    ItemRate = RepNull(ds.Tables("POITDetail").Rows(0)("ItemRate"))

                End If
            End If
            'retstring = strPartNo & "^" & strItem & "^" & intitemid & "^" & dblrate & "^" & inttaxid & "^" & struom & "^" & intuomid & "^" & intqty & "^" & strtax & "^" & intpoid & "^" & dblUOMScale & "^" & intEnterableQty & "^" & intRateType & "^" & dblamount & "^" & dblTaxPercent & "^" & intPurchaseOrderDetailID & "^" & UomScale & "^" & intBaseQty & "^" & BaseUOMID & "^" & BaseUOM & "^" & BaseRate & "^" & intReceivedQty
            retstring = intpoid & "^" & strPartNo & "^" & intPurchaseOrderDetailID & "^" & strItem & "^" & intitemid & "^" & intPurReceiptDetailId & "^" & struom & "^" & intuomid & "^" & dblUOMScale & "^" & intqty & "^" & dblrate & "^" & dblamount & "^" & BaseUOM & "^" & BaseUOMID & "^" & BaseUomScale & "^" & intBaseQty & "^" & BaseRate & "^" & dblTaxPercent & "^" & inttaxid & "^" & intEnterableQty & "^" & intCurQty & "^" & intDelFalg & "^" & intRateType & "^" & strPacking & "^" & strSerialNoType & "^" & strSerialNoName & "^" & intIsService & "^" & intCommodityID & "^" & strCommodityCode & "^" & DiscPer & "^" & DiscAmount & "^" & intClassificationID & "^" & ItemRate
            Return retstring
        Catch ex As Exception
            Return ex.Message
        End Try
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
    Public Function fnGetPONOList(ByVal searchtext As String, ByVal supplierid As String, ByVal hidid As String, ByVal strDate As String) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            Dim cv As New ConvertDtToStr
            Dim strparam As String
            Dim ret As String = ""
            strparam = dbac.fn_concat("NO", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 1)
            strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            strparam &= dbac.fn_concat("CurrentYR", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
            strparam &= dbac.fn_concat("Supplierid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, supplierid, 1)
            strparam &= dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidid, 1)
            strparam &= dbac.fn_concat("VDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strDate, 0)
            astrSql.Add("sp_00394_S_PONO")
            astrtblnm.Add("AG")
            astrData.Add(strparam)
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
            If Not ds Is Nothing Then
                ret = cv.ConvertDtToStr(ds.Tables("AG"), "No", "PurchaseOrderID")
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
       Public Function fnGetPartNumberList(ByVal searchtext As String, ByVal no As String, ByVal supplierid As Integer, ByVal hidid As Integer) As String
        Dim strparam As String
        Dim strdata, strsplit
        Dim cv As New ConvertDtToStr
        Dim ret As String = ""

        strsplit = no.Split("/")
        strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(0), 1)
        strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)

        If InStr(no, "/") Then
            strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(1), 1)
        Else
            strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
        End If
        strparam &= dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, supplierid, 1)
        strparam &= dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidid, 1)
        strparam &= dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 0)
        ds = dbac.fn_sp_DataSetTblNm("sp_00394_S_PurOrderItems", strparam, "AG")
        If Not ds Is Nothing Then
            ret = cv.ConvertDtToStr(ds.Tables("AG"), "PartNumber", "PurchaseOrderDetailID")
        End If
        Return ret
    End Function

    <WebMethod(EnableSession:=True)> _
       Public Function fnGetItemList(ByVal searchtext As String, ByVal no As String, ByVal supplierid As Integer, ByVal hidid As Integer, ByVal cboType As Integer) As String
        Dim strparam As String
        Dim strdata, strsplit
        Dim cv As New ConvertDtToStr
        Dim ret As String = ""

        strsplit = no.Split("/")
        strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(0), 1)
        strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)

        If InStr(no, "/") Then
            strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(1), 1)
        Else
            strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
        End If
        If (cboType = 1) Then
            strparam = dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_ItemSearchList", strparam, "AG")
            If Not ds Is Nothing Then
                ret = cv.ConvertDtToStr(ds.Tables("AG"), "ItemName", "itemid")
            End If
        Else
            strparam &= dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, supplierid, 1)
            strparam &= dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidid, 1)
            strparam &= dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 0)
            ds = dbac.fn_sp_DataSetTblNm("sp_00394_S_PurOrderItemList", strparam, "AG")
            If Not ds Is Nothing Then
                ret = cv.ConvertDtToStr(ds.Tables("AG"), "ItemName", "PurchaseOrderDetailID")
            End If
        End If
        Return ret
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
    'GOVIND
    <WebMethod(EnableSession:=True)> _
    Public Function fnNegativeStock_WithOLSOPendingQty(ByVal strAsOnDate As String, ByVal strVoucherID As String, ByVal strStockPointID As String) As String
        Dim strParams As String
        Dim strErrMsg As String = ""

        Dim dt As DataTable
        Dim drRow() As DataRow
        Dim dsStock As DataSet

        Dim arData As New ArrayList
        Dim arSQL As New ArrayList
        Dim arTblNm As New ArrayList

        'dt = CType(HttpContext.Current.Session("SessSI"), DataTable)
        dt = CType(HttpContext.Current.Session("SessPurReceipt" & "_" & Guidid), DataTable)

        'drRow = dbac.fn_UpdateDetail_Dt_DX(dt)
        drRow = dbac.fn_UpdateDetail_Dt_NDX(dt)
        If drRow.Length > 0 Then
            For intI As Integer = 0 To drRow.Length - 1
                strParams = dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strAsOnDate, 1)
                strParams &= dbac.fn_concat("FYear ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
                strParams &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drRow(intI)("ItemID"), 1)
                strParams &= dbac.fn_concat("IsBook", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1) 'IsBook = 1 -->Not To consider Re OrderLevel
                strParams &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                strParams &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.PURCHASERECEIPT, 0)

                arData.Add(strParams)
                arSQL.Add("SP_OL_00002_S_CheckStockAvail")
                arTblNm.Add("Stock" & CStr(intI))


                'strParams = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                'strParams &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 1)
                'strParams &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                'strParams &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                'strParams &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                'strParams &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drRow(intI)("ItemId"), 1)
                'strParams &= dbac.fn_concat("VoucherModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                'strParams &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.PURCHASERECEIPT, 0)

                'arData.Add(strParams)
                'arSQL.Add("sp_00841_S_Stock")
                'arTblNm.Add("stockWith" & CStr(intI))

            Next
            dsStock = dbac.fn_sp_DataSetTblNm(arSQL, arData, arTblNm)

            If Not dsStock Is Nothing Then
                For intLoop As Integer = 0 To drRow.Length - 1
                    If dsStock.Tables("Stock" & CStr(intLoop)).Rows.Count > 0 Then
                        If CDbl(dsStock.Tables("Stock" & CStr(intLoop)).Rows(0)("Stock")) < 0 Then
                            If CDbl(drRow(intLoop)("BaseQty")) < Math.Abs(CDbl(dsStock.Tables("Stock" & CStr(intLoop)).Rows(0)("Stock"))) Then
                                'strErrMsg &= "PartNumber - " & drRow(intLoop)("POItem_PODetailId") & " - Qty Should be >=" & Math.Abs(CDbl(dsStock.Tables("Stock" & CStr(intLoop)).Rows(0)("Stock"))) & " - Current Branch Stock (" & Math.Abs(CDbl(dsStock.Tables("stockWith" & CStr(intLoop)).Rows(0)("Stock"))) & ")" & Chr(13)
                                strErrMsg &= "' PartNumber - " & drRow(intLoop)("POItem_PODetailId") & " ' already referred in Online Sales, So Check your current branch stock" & Chr(13)
                                'strErrMsg &= "' PartNumber - " & drRow(intLoop)("POItem_PODetailId") & " ' already referred in Online Sales, So Check your current branch stock (Qty should be > = " & Math.Abs(CDbl(dsStock.Tables("Stock" & CStr(intLoop)).Rows(0)("Stock"))) & ")" & Chr(13)
                            End If
                        End If
                    Else
                        strErrMsg &= "No Stock Available \n"
                    End If
                Next
            End If
        End If
        Return strErrMsg
    End Function


    <WebMethod(EnableSession:=True)> _
 Public Function fnSerialNoHandling() As String
        Try

            Dim intIndexi As Integer
            Dim intIndexj As Integer
            Dim bolSer As Boolean = False
            Dim strErrMsg As String = ""
            Dim strData As String = ""
            Dim arSql As New ArrayList
            Dim arData As New ArrayList
            Dim arTabNme As New ArrayList

            Dim dtPurchaseReceipt As DataTable = CType(HttpContext.Current.Session("SessPurReceipt" & "_" & Guidid), DataTable)
            Dim dtSerialnoSummary As DataTable = CType(HttpContext.Current.Session("DT_PurReceiptSNoSummary" & "_" & Guidid), System.Data.DataTable)
            'SerialNoType
            Dim drPur() As DataRow
            drPur = dtPurchaseReceipt.Select("SerialNoType <>" & 0 & " AND ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
            For intIndexi = 0 To drPur.Length - 1
                For intIndexj = 0 To dtSerialnoSummary.Rows.Count - 1
                    If CInt(drPur(intIndexi)("ItemId")) = CInt(dtSerialnoSummary.Rows(intIndexj)("ItemId")) Then
                        bolSer = True
                        Exit For
                    End If
                Next
                If bolSer = False Then
                    strErrMsg &= "This " & drPur(intIndexi)("PONO") & "-" & drPur(intIndexi)("POItem_PODetailId") & " Should have Serial No " & Chr(13)
                End If
                bolSer = False
            Next

            ' ''For intIndexi = 0 To dtPurchaseReceipt.Rows.Count - 1
            ' ''    strData = dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtPurchaseReceipt.Rows(intIndexi)("ItemId"), 0)
            ' ''    'strData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtSerialnoSummary.Rows(intIndexi)("VoucherID"), 0)
            ' ''    arSql.Add("SP_02509_S_SNoValidate")
            ' ''    arData.Add(strData)
            ' ''    arTabNme.Add("SerialNo" & CStr(intIndexi))
            ' ''Next
            ' ''dsSerial = dbac.fn_sp_DataSetTblNm(arSql, arData, arTabNme)

            'dbac.OpenDatabase()
            'dbac.BeginDBTransaction()

            ' ''For intIndexi = 0 To dtPurchaseReceipt.Rows.Count - 1
            ' ''    For intIndexj = 0 To dsSerial.Tables("SerialNo" & CStr(intIndexi)).Rows.Count - 1
            ' ''        If CInt(dtSerialnoSummary.Rows(intIndexi)("ItemId")) = CInt(dsSerial.Tables("SerialNo" & CStr(intIndexi)).Rows(intIndexj)("ItemId")) And dtSerialnoSummary.Rows(intIndexi)("SerialNo") = dsSerial.Tables("SerialNo" & CStr(intIndexi)).Rows(intIndexj)("SerialNo") And CInt(dtSerialnoSummary.Rows(intIndexi)("VoucherID")) <> CInt(dsSerial.Tables("SerialNo" & CStr(intIndexi)).Rows(intIndexj)("VoucherID")) Then
            ' ''            strErrMsg &= "This " & dtSerialnoSummary.Rows(intIndexi)("SerialNo") & " Serial No Already Exist " & Chr(13)
            ' ''        End If
            ' ''    Next
            ' ''Next

            ''''''''''''Sathish
            Dim drPur1() As DataRow
            drPur1 = dtPurchaseReceipt.Select("ICURRENT_AMD <>'N' AND ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
            If drPur1.Length > 0 Then
                For intIndexi = 0 To drPur1.Length - 1
                    Dim dsSerial As New DataSet
                    Dim intiS As Integer
                    strData = dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drPur1(intIndexi)("ItemId"), 0)
                    dsSerial = dbac.fn_sp_DataSetTblNm("SP_02509_S_SNoValidate", strData, "SerialNo")
                    If Not dsSerial Is Nothing Then
                        Dim dtSerial As New DataTable
                        dtSerial = dsSerial.Tables("SerialNo")
                        If dtSerial.Rows.Count > 0 Then
                            Dim drPurSer() As DataRow
                            drPurSer = dtSerialnoSummary.Select("ICURRENT_AMD <>'N' AND ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X' AND ItemId = " & drPur1(intIndexi)("ItemId"))
                            If drPurSer.Length > 0 Then
                                For intiS = 0 To drPurSer.Length - 1
                                    Dim drchkDup() As DataRow
                                    drchkDup = dtSerial.Select("ItemId = '" & CInt(drPurSer(intiS)("ItemId")) & "' AND SerialNo = '" & drPurSer(intiS)("SerialNo") & "' AND VoucherLineID <> " & CInt(drPurSer(intiS)("VoucherLineID")))
                                    If drchkDup.Length > 0 Then
                                        If drPur1(intIndexi)("PONO") <> 0 Then
                                            strErrMsg &= "This " & drPur1(intIndexi)("PONO") & "-" & drPur1(intIndexi)("PartNumber") & " - " & drPurSer(intiS)("SerialNo") & " Serial No Already Exist " & Chr(13)
                                        Else
                                            strErrMsg &= "This " & drPur1(intIndexi)("PartNumber") & " - " & drPurSer(intiS)("SerialNo") & " Serial No Already Exist " & Chr(13)

                                        End If


                                    End If
                                        ' ''For intIndexj = 0 To dsSerial.Tables("SerialNo").Rows.Count - 1
                                        ' ''    If CInt(drPurSer(intiS)("ItemId")) = CInt(dsSerial.Tables("SerialNo").Rows(intIndexj)("ItemId")) And drPurSer(intiS)("SerialNo") = dsSerial.Tables("SerialNo").Rows(intIndexj)("SerialNo") And CInt(drPurSer(intiS)("VoucherLineID")) <> CInt(dsSerial.Tables("SerialNo").Rows(intIndexj)("VoucherLineID")) Then
                                        ' ''        strErrMsg &= "This " & drPurSer(intiS)("SerialNo") & " Serial No Already Exist " & Chr(13)
                                        ' ''    End If
                                        ' ''Next
                                Next
                            End If
                        End If
                    End If
                Next
            End If

            If strErrMsg <> "" Then
                'dbac.RollbackDBTransaction()
                Return strErrMsg
            Else
                'dbac.CommitDBTransaction()
                Return ""
            End If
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
        'astrData.Add(dbac.fn_concat("Tax", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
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
