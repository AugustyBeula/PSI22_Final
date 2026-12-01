Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class PurchaseReturnService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    'Dim dbac As New DBAccess.DBAccess()
    Dim dbac As New ClsDBAccess.ClsDBAccess

    Dim dt As New DataTable
    Dim strError As String = ""
    Dim lngSearchList As New SearchList
    Dim Guidid As String = ""

    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Dim strResult As String = ""
        Try
            Dim strretval As String = ""
            If strparam = "" Then
                Return ""
            End If
            Dim dt As System.Data.DataTable
            Dim ds As New DataSet
            Dim STRDATA As String, ardata As New ArrayList
            Dim arsql As New ArrayList
            Dim dtother As System.Data.DataTable
            Dim dttax As System.Data.DataTable

            Dim totaltaxamt As Double
            Dim j As Integer
            Dim totalqty As Double = 0
            Dim totalamt As Double = 0
            Dim amttax As Double = 0
            Dim totqty As Double = 0
            Dim taxper As Double = 0
            Dim grand As Double = 0
            Dim intj As Integer
            Dim totothamt As Double = 0
            Dim amt As Double = 0
            Dim amtother As Double = 0
            Dim dbltottaxamt As Double = 0
            Dim dbltotothamt As Double = 0
            Dim dbltotalamt As Double = 0
            Dim dbltotgrandamt As Double = 0
            Dim dblamtother As Double = 0
            Dim dblamtitem As Double = 0
            Dim dblamttax As Double = 0
            Dim dbltotalItemAmount As Double
            Dim strUomCtrl As String
            Dim qtysplit() As String = strparam.Split("^")
            strparam = qtysplit(0)
            strUomCtrl = qtysplit(2)
            Guidid = qtysplit(3)
            Dim Dvother() As Data.DataRow
            dt = CType(HttpContext.Current.Session("SessPurRet" & "_" & Guidid), System.Data.DataTable)
            dtother = CType(HttpContext.Current.Session("PurRtn_OthCharge" & "_" & Guidid), System.Data.DataTable)
            dttax = CType(HttpContext.Current.Session("PurReturnTax" & "_" & Guidid), System.Data.DataTable)
            Dim PRID = Split(strparam, "~")
            Dim ardataDET As New ArrayList
            Dim arsqlDET As New ArrayList
            Dim i As Integer
            Dim Dv As New Data.DataView
            Dv = dt.DefaultView

            Dim dblTaxOtherCharge As Double
            Dim dblNonTaxOtherCharge As Double

            Dim agaval As String
            Dim avalue As Integer
            Dim intAgainst As Integer
            Dim StockPointID
            Dim stockvalue
            Dim stock
            Dim againstvalue
            Dim retunno, rtnno
            agaval = PRID(8)
            retunno = PRID(0)
            rtnno = Split(retunno, "$")
            againstvalue = Split(agaval, "$")
            avalue = againstvalue(2)

            stockvalue = PRID(15)
            stock = Split(stockvalue, "$")

            intAgainst = againstvalue(2)

            StockPointID = PRID(15)
            stock = Split(StockPointID, "$")
            Dim strErrMsgSerialNo As String = ""
            Dim strStockPointID As String = dbac.fn_StrRetVal(strparam, "StockPointID")

            Dim dtSnoSummary As DataTable = CType(HttpContext.Current.Session("DT_PurRetSNoSummary" & "_" & Guidid), DataTable)
            Dim drSno() As DataRow
            drSno = dbac.fn_UpdateDetail_Dt_DX(dtSnoSummary)

            If intAgainst = 1 Or intAgainst = 2 Then
                strErrMsgSerialNo = fnSerialNoHandling(intAgainst)
            End If
            If strErrMsgSerialNo <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERETURN, "", "", 1, strErrMsgSerialNo)
                Return strErrMsgSerialNo
            End If

            Dim strerrmsg As String = ""


            'Govind 03-Jan-2011 
            If HttpContext.Current.Session("IsOnlineSales" & "_" & Guidid) = 1 Then
                Dim strRtn As String = fnCheckStock_WithOLSOPendingQty(dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 0)
                If strRtn <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERETURN, "", "", 1, strRtn)
                    Return strRtn
                End If
            End If

            'Stock Checking
            Dim strparam2 As String = ""
            For i = 0 To dt.Rows.Count - 1
                strparam2 = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                strparam2 &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 1)
                strparam2 &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDt(Session("timeoffset")), 1)
                strparam2 &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                strparam2 &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                strparam2 &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("ItemId"), 1)
                strparam2 &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                strparam2 &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.PURCHASERETURN, 0)

                'ds = dbac.fn_sp_DataSetTblNm("sp_S_stock", strparam2, "Stock")
                ds = dbac.fn_sp_DataSetTblNm("sp_00841_S_Stock", strparam2, "Stock")
                If Not ds Is Nothing Then
                    If ds.Tables("Stock").Rows.Count > 0 Then
                        'If CDbl(dt.Rows(i)("Qty")) > CDbl(ds.Tables("Stock").Rows(0)("Stock")) Then
                        'Change stock validation based baseQty Ramakrishnan 05-Aug-2011
                        If CDbl(dt.Rows(i)("BaseQty")) > CDbl(ds.Tables("Stock").Rows(0)("Stock")) Then
                            'strerrmsg &= "Return Qty for this Item " & dt.Rows(i)("Item_DetailId") & " should be < " & dt.Rows(i)("Qty") & " - Current Stock ->  " & ds.Tables("Stock").Rows(0)("Stock") & Chr(13)
                            If avalue = 2 Then
                                strerrmsg &= Chr(13) & "PR NO : " & dt.Rows(i)("NO") & " / " & dt.Rows(i)("RefNo") & " - " & dt.Rows(i)("Item_DetailId") & " : Qty should be <=" & Math.Round(Math.Abs(ds.Tables("Stock").Rows(0)("Stock")), CInt(dt.Rows(i)("UOMScale"))) & " (Available stock)"
                            Else
                                strerrmsg &= Chr(13) & "PB NO : " & dt.Rows(i)("NO") & " / " & dt.Rows(i)("RefNo") & " - " & dt.Rows(i)("Item_DetailId") & " : Qty should be <=" & Math.Round(Math.Abs(ds.Tables("Stock").Rows(0)("Stock")), CInt(dt.Rows(i)("UOMScale"))) & " (Available stock)"
                            End If
                        End If
                    Else
                        ' strerrmsg &= "No Stock for " & dt.Rows(i)("Item_DetailId") & Chr(13)
                        strerrmsg &= Chr(13) & dt.Rows(i)("Item_DetailId") & " : No Stock"
                    End If
                End If
            Next
            If (strerrmsg.Length > 0) Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERETURN, "", "", 1, strerrmsg)
                Return strerrmsg
            End If

            'Stock Checking
            Dim strsplit() As String
            '       If (qtysplit(1) = "N") Then ' Over Riding Rights

            strerrmsg = ""
            Dim Dv_base, dv_sub As Data.DataView
            Dim srparam1 As String
            Dv_base = dt.DefaultView

            If Not ds Is Nothing Then
                For i = 0 To Dv_base.Count - 1
                    '   Dim strdata1 As String = Dv_base(i)("Item_DetailId_id")
                    '  strsplit = strdata1.Split(":")
                    srparam1 = dbac.fn_concat("PurchaseReceiptid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv_base(i)("Item_DetailId_id"), 1) 'strsplit(1)
                    srparam1 &= dbac.fn_concat("PurchaseReturnid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, rtnno(2), 1)
                    srparam1 &= dbac.fn_concat("Against", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, avalue, 0)
                    ds = dbac.fn_sp_DataSet("sp_00424_s_POItem_RtnQty", srparam1)
                    dv_sub = ds.Tables(0).DefaultView
                    dv_sub.RowFilter = "ItemID=" & Dv_base(i)("ItemId")
                    If dv_sub.Count > 0 Then
                        If CDbl(Dv_base(i)("Qty")) > CDbl(dv_sub(0)("ReturnableQty")) Then
                            If avalue = 2 Then
                                strerrmsg &= Chr(13) & "PR NO : " & Dv_base(i)("NO") & " / " & Dv_base(i)("RefNo") & " - " & Dv_base(i)("Item_DetailId") & " - " & "Qty should be <=" & Math.Round(dv_sub(0)("ReturnableQty"), CInt(Dv_base(i)("Uomscale"))) & " (Bal.Returnable Qty) "
                            Else
                                strerrmsg &= Chr(13) & "PB NO : " & Dv_base(i)("NO") & " / " & Dv_base(i)("RefNo") & " - " & Dv_base(i)("Item_DetailId") & " - " & "Qty should be <=" & Math.Round(dv_sub(0)("ReturnableQty"), CInt(Dv_base(i)("Uomscale"))) & " (Bal.Returnable Qty) "
                            End If
                            'Else
                            '    strerrmsg &= Chr(13) & Dv_base(i)("Item_DetailId") & " : No Stock"
                        End If
                        If strUomCtrl = "1" Then
                            If CDbl(Dv_base(i)("BaseQty")) > CDbl(dv_sub(0)("ReturnableBaseQty")) Then
                                If avalue = 2 Then
                                    strerrmsg &= Chr(13) & "PR NO : " & Dv_base(i)("NO") & " / " & Dv_base(i)("RefNo") & " - " & Dv_base(i)("Item_DetailId") & " - " & "BaseQty should be <=" & Math.Round(dv_sub(0)("ReturnableBaseQty"), CInt(Dv_base(i)("Baseuomscale"))) & " (Bal.Returnable Qty) "
                                Else
                                    strerrmsg &= Chr(13) & "PB NO : " & Dv_base(i)("NO") & " / " & Dv_base(i)("RefNo") & " - " & Dv_base(i)("Item_DetailId") & " - " & "BaseQty should be <=" & Math.Round(dv_sub(0)("ReturnableBaseQty"), CInt(Dv_base(i)("Baseuomscale"))) & " (Bal.Returnable Qty) "
                                End If
                            End If
                            'Else
                            '    strerrmsg &= Chr(13) & Dv_base(i)("Item_DetailId") & " : No Stock"
                        End If
                    Else
                        strerrmsg &= Chr(13) & Dv_base(i)("Item_DetailId") & " : No Stock"
                    End If
                Next
            End If
            If (strerrmsg.Length > 0) Then
                '    strerrmsg = strerrmsg.Substring(0, strerrmsg.Length - 1)
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERETURN, "", "", 1, strerrmsg)
                Return strerrmsg
            End If
            '   End If
            'Check ReturnableQty

            Dim intGSTScheme As Integer = dbac.fn_StrRetVal(strparam, "GSTScheme")

            'If (Not HttpContext.Current.Session("PurRtn_OthCharge") Is Nothing) Then
            '    Dvother = dtother.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
            '    For intj = 0 To Dvother.Length - 1
            '        If Not IsDBNull(Dvother(intj)("OtherAmount")) Then
            '            If CDbl(dtother.Rows(intj)("OtherAmount")) <> 0 Then
            '                dbltotothamt += CDbl(dtother.Rows(intj)("OtherAmount"))
            '            End If
            '            If CDbl(dtother.Rows(intj)("TaxPercent")) = "0" Or CDbl(dtother.Rows(intj)("TaxPercent")) = "0.00" Then
            '                dblNonTaxOtherCharge += CDbl(Dvother(intj)("OtherAmount"))
            '            End If
            '            If CDbl(dtother.Rows(intj)("TaxPercent")) <> "0" Or CDbl(dtother.Rows(intj)("TaxPercent")) <> "0.00" Then
            '                dblTaxOtherCharge += CDbl(Dvother(intj)("OtherAmount"))
            '            End If
            '        End If
            '    Next
            'End If

            Dvother = dtother.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
            If (Not HttpContext.Current.Session("PurRtn_OthCharge" & "_" & Guidid) Is Nothing) Then
                For intj = 0 To Dvother.Length - 1
                    If Dvother(intj)("OtherAmount") <> 0 Then
                        dbltotothamt += CDbl(Dvother(intj)("OtherAmount"))
                    End If
                    If CDbl(dtother.Rows(intj)("TaxPercent")) = "0" Or CDbl(dtother.Rows(intj)("TaxPercent")) = "0.00" Then
                        dblNonTaxOtherCharge += CDbl(Dvother(intj)("OtherAmount"))
                    End If
                    If CDbl(dtother.Rows(intj)("TaxPercent")) <> "0" Or CDbl(dtother.Rows(intj)("TaxPercent")) <> "0.00" Then
                        dblTaxOtherCharge += CDbl(Dvother(intj)("OtherAmount"))
                    End If
                Next
            End If

            Dim dvtax() As Data.DataRow

            If (Not HttpContext.Current.Session("PurReturnTax" & "_" & Guidid) Is Nothing) Then
                dvtax = dttax.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
                For intj = 0 To dvtax.Length - 1
                    dbltottaxamt += dttax.Rows(intj)("Amount")
                    If dvtax(intj)("TaxTypeID") <> 3 Then
                        dbltotalItemAmount += dttax.Rows(intj)("Ass.Value")
                    End If
                    'dbltottaxamt += (dvtax(intj)("Ass.Value") / 100) * dvtax(intj)("%")
                Next
            End If

            'For intj = 0 To dt.Rows.Count - 1
            '    totalqty += CDec(dt.Rows(intj)("Qty"))
            '    dbltotalamt += CDec(dt.Rows(intj)("Qty")) * CDbl(dt.Rows(intj)("Rate"))
            'Next

            Dim intVat As Boolean = dbac.fn_StrRetVal(strparam, "IsVat")
            Dim intGST As Boolean = dbac.fn_StrRetVal(strparam, "IsGST")
            Dim dblOtherTaxValue As Double
            Dim dbltotalAmount As Double
            Dim dblAmountItem As Double
            Dim dblWOTItemAmt As Double
            Dim dblItemtotalamt As Double
            Dim dblTaxAmt As Double
            Dim amttaxtot As Decimal = 0
            Dim amtitm As Decimal
            Dim amtoth As Decimal

            For j = 0 To dt.Rows.Count - 1
                totalqty += CDec(dt.Rows(j)("Qty"))
                dbltotalamt = CDec(dt.Rows(j)("Qty")) * CDbl(dt.Rows(j)("Rate"))
                If intVat = True Or intGST = True Then
                    dblAmountItem = dbltotalamt
                Else
                    dblAmountItem = dbltotalamt
                End If
                dblWOTItemAmt += dblAmountItem
            Next


            'dbltotgrandamt = dblWOTItemAmt + dbltotothamt + dbltottaxamt
            'dbltotgrandamt = dbltotalItemAmount + dbltotothamt + dbltottaxamt - dblTaxOtherCharge
            If intAgainst = 2 Then
                If intGSTScheme <> 2 And intGSTScheme <> 3 And intGSTScheme <> 4 Then
                    dbltotgrandamt = dbltotalItemAmount + dbltotothamt + dbltottaxamt - dblTaxOtherCharge
                Else
                    dbltotgrandamt = dblWOTItemAmt + dblNonTaxOtherCharge + dbltottaxamt + dblTaxOtherCharge  '+ dbltototheexamt
                End If
            Else
                dbltotgrandamt = dbltotalItemAmount + dbltotothamt + dbltottaxamt - dblTaxOtherCharge
            End If

            If totalqty <= 0 Then
                strretval = "Caution: It seems you have double clicked, here after kindly click once."
            End If
            If strretval <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERETURN, "", "", 1, strretval)
                Return strretval
            End If

            If CDbl(Math.Round(dbltotgrandamt, 2)) <= 0 Then
                strretval = "Grand Total Amount should be greater than zero"
            End If

            If strretval <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERETURN, "", "", 1, strretval)
                Return strretval
            End If

            Dim against = Split(strparam, "~")

            agaval = against(8)
            againstvalue = Split(agaval, "$")
            intAgainst = againstvalue(2)

            i = 0
            Dim Dv_base1 As New Data.DataView
            Dv = dt.DefaultView
            Dv_base1 = dbac.fn_UpdateDetail(dt)
            Dim strdata2 As String = ""
            'Dim strdata2 As String = Dv_base1(i)("Item_DetailId_id")
            Dim strsplit1

            '  shanthi 12-jan-2009 Date Checking Voucher Date > = PO Date

            Dim Dvaq
            Dim intCnt As Integer
            Dim arsqldate As New ArrayList
            Dim arstrdate As New ArrayList
            Dim strMessage As String = ""
            Dim hidprbdate As Date
            Dim astrrbdate() As String = PRID(3).Split("$")
            hidprbdate = CDate(astrrbdate(2))

            'Dvaq = dbac.fn_UpdateDetail_Dt_X(dt)

            Dim strpoid As String = ""
            Dim intIndex As Integer = 0
            If intAgainst = 2 Then
                With dt.DefaultView
                    .Sort = "ID"

                    For intCnt = 0 To .Count - 1
                        ds = Nothing
                        If strpoid <> CStr(.Item(intCnt)("ID")) Then
                            STRDATA = dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, .Item(intCnt)("ID"), 0)
                            arstrdate.Add(STRDATA)
                            arsqldate.Add("sp_00370_S_PurDate")
                            strpoid = CStr(.Item(intCnt)("ID"))
                        End If
                    Next
                    strpoid = ""
                    ds = dbac.fn_sp_DataSet(arsqldate, arstrdate)
                    intIndex = 0
                    For intCnt = 0 To .Count - 1
                        If strpoid <> CStr(.Item(intCnt)("ID")) Then
                            If hidprbdate < CDate(ds.Tables(CStr(intIndex)).Rows(0)("PReceiptDate")) Then
                                strMessage &= CStr(.Item(intCnt)("NO")) & "/" & Format(CDate(CStr(ds.Tables(CStr(intIndex)).Rows(0)("PReceiptDate"))), "dd-MMM-yyyy") & ","
                            End If
                            intIndex = intIndex + 1
                            strpoid = CStr(.Item(intCnt)("ID"))
                        End If

                    Next
                End With
                If (strMessage.Length > 0) Then
                    strError = "Voucher Date Should be > = Purchase Receipt Date (PR :  " & Left(strMessage, strMessage.Length - 1) & " )"
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERETURN, "", "", 1, strError)
                    Return strError
                End If
            ElseIf intAgainst = 1 Then
                With dt.DefaultView
                    .Sort = "ID"
                    For intCnt = 0 To .Count - 1
                        ds = Nothing
                        If strpoid <> CStr(.Item(intCnt)("ID")) Then
                            STRDATA = dbac.fn_concat("DCPurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, .Item(intCnt)("ID"), 0)
                            arstrdate.Add(STRDATA)
                            arsqldate.Add("sp_00370_S_PurBillDate")
                            strpoid = CStr(.Item(intCnt)("ID"))
                        End If

                    Next
                    strpoid = ""
                    ds = dbac.fn_sp_DataSet(arsqldate, arstrdate)
                    intIndex = 0
                    For intCnt = 0 To .Count - 1
                        If strpoid <> CStr(.Item(intCnt)("ID")) Then
                            If hidprbdate < CDate(ds.Tables(CStr(intIndex)).Rows(0)("PBillDate")) Then
                                strMessage &= CStr(.Item(intCnt)("NO")) & "/" & Format(CDate(CStr(ds.Tables(CStr(intIndex)).Rows(0)("PBillDate"))), "dd-MMM-yyyy") & ","
                            End If
                            intIndex = intIndex + 1
                            strpoid = CStr(.Item(intCnt)("ID"))
                        End If
                    Next

                End With
                If (strMessage.Length > 0) Then
                    strError = "Voucher Date Should be > = Purchase Bill Date (PB :  " & Left(strMessage, strMessage.Length - 1) & " )"
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERETURN, "", "", 1, strError)
                    Return strError
                End If
            End If

            Dim arDr() As DataRow
            Dim strRetval1 As String = ""
            If (Not HttpContext.Current.Session("SessPurRet" & "_" & Guidid) Is Nothing) Then
                dt = CType(HttpContext.Current.Session("SessPurRet" & "_" & Guidid), System.Data.DataTable)
                If dt.Rows.Count > 0 Then
                    arDr = dbac.fn_UpdateDetail_Dt_DX(dt)
                    For intj = 0 To arDr.Length - 1
                        If CDbl(arDr(intj)("Rate")) <= 0 Or CStr(arDr(intj)("Rate")) = "" Then
                            If avalue = 2 Then
                                strRetval1 &= "PR NO : " & arDr(intj)("NO") & " / " & arDr(intj)("RefNo") & " - " & arDr(intj)("Item_DetailId") & " - " & "Rate Should be > 0 " & Chr(13)
                            Else
                                strRetval1 &= "PB NO : " & arDr(intj)("NO") & " / " & arDr(intj)("RefNo") & " - " & arDr(intj)("Item_DetailId") & " - " & "Rate Should be > 0 " & Chr(13)
                            End If
                        End If
                        If strUomCtrl = "1" Then
                            If CDbl(arDr(intj)("BaseRate")) <= 0 Or CStr(arDr(intj)("BaseRate")) = "" Then
                                If avalue = 2 Then
                                    strRetval1 &= "PR NO : " & arDr(intj)("NO") & " / " & arDr(intj)("RefNo") & " - " & arDr(intj)("Item_DetailId") & " - " & "BaseRate Should be > 0 " & Chr(13)
                                Else
                                    strRetval1 &= "PB NO : " & arDr(intj)("NO") & " / " & arDr(intj)("RefNo") & " - " & arDr(intj)("Item_DetailId") & " - " & "BaseRate Should be > 0 " & Chr(13)
                                End If
                            End If
                            If CDbl(arDr(intj)("BaseQty")) <= 0 Or CStr(arDr(intj)("BaseQty")) = "" Then
                                If avalue = 2 Then
                                    strRetval1 &= "PR NO : " & arDr(intj)("NO") & " / " & arDr(intj)("RefNo") & " - " & arDr(intj)("Item_DetailId") & " - " & "BaseQty Should be > 0 " & Chr(13)
                                Else
                                    strRetval1 &= "PB NO : " & arDr(intj)("NO") & " / " & arDr(intj)("RefNo") & " - " & arDr(intj)("Item_DetailId") & " - " & "BaseQty Should be > 0 " & Chr(13)
                                End If
                            End If
                        End If
                    Next
                    If strRetval1 <> "" Then
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERETURN, "", "", 1, strRetval1)
                        Return strRetval1
                    End If
                End If
            End If


            strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))
            'strparam = strparam.Replace("EID", HttpContext.Current.Session("ExecutiveID"))
            strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))
            strparam = strparam.Replace("totqty", totalqty)
            'strparam = strparam.Replace("totamt", dblWOTItemAmt) 'dbltotalamt)
            If intAgainst = 2 Then
                If intGSTScheme <> 2 And intGSTScheme <> 3 And intGSTScheme <> 4 Then
                    strparam = dbac.fn_StrReplace(strparam, "TotalAmount", (dbltotalItemAmount - dblTaxOtherCharge))
                Else
                    strparam = dbac.fn_StrReplace(strparam, "TotalAmount", dblWOTItemAmt)
                End If
            Else
                strparam = dbac.fn_StrReplace(strparam, "TotalAmount", (dbltotalItemAmount - dblTaxOtherCharge)) 'dbltotalamt)
            End If
            strparam = strparam.Replace("tottaxamt", dbltottaxamt) 'dbltottaxamt)
            strparam = strparam.Replace("tototheramt", dbltotothamt) 'dbltotothamt)
            strparam = strparam.Replace("grand", dbltotgrandamt) 'dbltotgrandamt)
            ardata.Add(strparam)
            arsql.Add("SP_00411_IU_tmPurchaseReturn")

            dbac.OpenDatabase()
            dbac.BeginDBTransaction()
            Dim intPurRetID As Integer
            Dim strPurRetNoID As String = ""
            '  strResult = dbac.fn_sp_ExecuteScalar("SP_00411_IU_tmPurchaseReturn", strparam)
            ' intPurRetID = Val(strResult)
            '   strPurRetNoID = strResult
        
            For i = 0 To dt.Rows.Count - 1
                strdata2 = dt.Rows(i)("Item_DetailId_id")
                strsplit1 = strdata2.Split(":")

                If intVat = True Or intGST = True Then
                    dblItemtotalamt = CDbl(dt.Rows(i)("Amount"))
                    amttaxtot = (dblItemtotalamt / 100) * dt.Rows(i)("TaxPercent")
                Else
                    dblItemtotalamt = CDbl(dt.Rows(i)("Amount"))
                    amttaxtot = (dblItemtotalamt / 100) * dttax.Rows(0)("%")
                End If

                amtoth = ((dblItemtotalamt * dbltotothamt) / dblWOTItemAmt)
                amtitm = dblItemtotalamt + amttaxtot + amtoth

                'dblamtother = ((dt.Rows(i)("Amount") * dbltotothamt) / dbltotalamt)
                'dblamtitem = ((dt.Rows(i)("Amount") + dblamtother) + dblamttax)

                STRDATA = dbac.fn_concat("PurchaseReturnDetailid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                STRDATA &= dbac.fn_concat("PurchaseReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                If intAgainst = 2 Then
                    STRDATA &= dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(i)("ID"), 1)
                    ' STRDATA &= dbac.fn_concat("PurchaseReceiptDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit1(1), 1)
                    STRDATA &= dbac.fn_concat("PurchaseReceiptDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(i)("Item_DetailId_id"), 1)
                    STRDATA &= dbac.fn_concat("DcPurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                    STRDATA &= dbac.fn_concat("DCPurchaseBillDetailId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                ElseIf intAgainst = 1 Then
                    STRDATA &= dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                    STRDATA &= dbac.fn_concat("PurchaseReceiptDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                    STRDATA &= dbac.fn_concat("DcPurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("ID"), 1)
                    'STRDATA &= dbac.fn_concat("DCPurchaseBillDetailId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit1(1), 1)
                    STRDATA &= dbac.fn_concat("DCPurchaseBillDetailId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("Item_DetailId_id"), 1)
                End If
                STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("ItemId"), 1)
                STRDATA &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("BaseRate"), 1)
                STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("BaseQty"), 1)
                STRDATA &= dbac.fn_concat("Amount_Item", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dblItemtotalamt, 1) 'dblamtitem, 1)
                If intVat = True Or intGST = True Then
                    If intAgainst = 2 Then
                        If intGSTScheme <> 2 And intGSTScheme <> 3 And intGSTScheme <> 4 Then
                            STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amttaxtot, 1) '((dt.Rows(i)("Rate") * dt.Rows(i)("Qty")) / 100) * dt.Rows(i)("TaxPercent"), 1)
                        Else
                            STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 1)
                        End If
                    Else
                        STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amttaxtot, 1)
                    End If
                Else
                    STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amttaxtot, 1) ' ((dt.Rows(i)("Rate") * dt.Rows(i)("Qty")) / 100) * dt.Rows(i)("TaxPercent"), 1)
                End If
                STRDATA &= dbac.fn_concat("Amount_Other", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, amtoth, 1) 'dblamtother, 1)
                STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, amtitm, 1) ' dt.Rows(i)("Amou5nt"), 1)
                STRDATA &= dbac.fn_concat("Ratetype", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("RateType"), 1)
                STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("TaxID"), 1)
                STRDATA &= dbac.fn_concat("Packing", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("Packing"), 1)
                STRDATA &= dbac.fn_concat("TransRate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("Rate"), 1)
                STRDATA &= dbac.fn_concat("TransQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("Qty"), 1)
                STRDATA &= dbac.fn_concat("TransUOMID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("UOMId"), 1)
                STRDATA &= dbac.fn_concat("CommodityID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("CommodityID"), 0)
                ardata.Add(STRDATA)
                arsql.Add("USP_S_10031_IU_PurRetItemDet")
                '  strResult = dbac.fn_sp_ExecuteScalar("USP_S_10031_IU_PurRetItemDet", STRDATA)
                'Dim intPurRetDetailID As Integer
                'intPurRetDetailID = Val(strResult)
                Dim dQty As Double
                Dim strDetData As String = ""
                dQty = dt.Rows(i)("Qty")
                If (drSno.Length > 0 And Val(dt.Rows(i)("SerialNoType")) <> 0) Then
                    Dim dSerialQty As Double = 0
                    For intj = 0 To drSno.Length - 1
                        If dt.Rows(i)("Item_DetailId_id") = drSno(intj)("VoucherDetailID") And dt.Rows(i)("ItemId") = drSno(intj)("ItemID") Then
                            strDetData = dbac.fn_concat("VoucherSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(intj)("VoucherSerialID"), 1)
                            strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                            strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "Detautonumid", 1)
                            strDetData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intj)("ItemID"), 1)
                            strDetData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drSno(intj)("SerialNo"), 1)
                            strDetData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("Quantity"), 1)
                            strDetData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.PURCHASERETURN, 1)
                            strDetData &= dbac.fn_concat("EHSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("EHSerialID"), 1)
                            strDetData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                            strDetData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 0)
                            dSerialQty = dSerialQty + drSno(intj)("Quantity")
                            ' strResult = dbac.fn_sp_ExecuteScalar("USP_S_10030_IU_PurRetSno", strDetData)
                            ardataDET.Add(strDetData)
                            arsqlDET.Add("USP_S_10030_IU_PurRetSno")
                        End If
                    Next

                    If (dQty <> dSerialQty And Val(dt.Rows(i)("SerialNoType")) <> 3 And Val(dt.Rows(i)("SerialNoType")) <> 0) Then
                        strretval = "Serial No Qty does not match for " & CStr(dt.Rows(i)("Item_DetailId")) & "."
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERETURN, "", "", 1, strretval)
                        dbac.RollbackDBTransaction()
                        Return strretval
                    End If

                End If
            Next

            strretval = dbac.fn_InsMasDet_RetAutos11MDD_Session(arsql, arsqlDET, ardata, ardataDET, "PurchaseReturn", dtSnoSummary)
            If strretval.Contains("Already Exists") Then
                dbac.RollbackDBTransaction()
                Return strretval
            End If
            Dim strTraIDNOSplit() As String = strretval.Split(":")

            intPurRetID = Val(strTraIDNOSplit(0))
            ' strPurRetNoID = strTraIDNOSplit(0)
            dbac.OpenDatabase()
            dbac.BeginDBTransaction()
            'If Not dtother Is Nothing Then
            '    If dtother.Rows.Count > 0 Then
            For intj = 0 To Dvother.Length - 1
                '  For intj = 0 To dtother.Rows.Count - 1
                STRDATA = dbac.fn_concat("PurchaseReturnOtherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                STRDATA &= dbac.fn_concat("PurchaseReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intPurRetID, 1)
                Dim strOtherID() As String = Dvother(intj)("OtherCharges_Id").ToString.Split("/")
                STRDATA &= dbac.fn_concat("OtherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strOtherID(0), 1)
                STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dvother(intj)("OtherAmount"), 1)
                Dim strOtherTaxID() As String = Dvother(intj)("Tax_Id").ToString.Split("/")
                If strOtherTaxID(0) <> "-1" Then
                    STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strOtherTaxID(0), 1)
                Else
                    STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                End If
                dblOtherTaxValue = 0
                If intAgainst = 2 Then
                    If intGSTScheme <> 2 And intGSTScheme <> 3 And intGSTScheme <> 4 Then
                        If strOtherTaxID(0) <> "-1" Then
                            dblOtherTaxValue = Format((Dvother(intj)("OtherAmount") / 100) * Dvother(intj)("TaxPercent"), "F")
                        End If
                    Else
                        dblOtherTaxValue = 0
                    End If
                Else
                    dblOtherTaxValue = Format((Dvother(intj)("OtherAmount") / 100) * Dvother(intj)("TaxPercent"), "F")
                End If
                STRDATA &= dbac.fn_concat("TaxAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dblOtherTaxValue, 0)
                'ardata.Add(STRDATA)
                ' arsql.Add("SP_00419_IU_PurRecOtherCharge")
                strResult = dbac.fn_sp_ExecuteScalar("SP_00419_IU_PurRecOtherCharge", STRDATA)
            Next
            '    End If
            'End If
            If Not dttax Is Nothing Then
                If dttax.Rows.Count > 0 Then
                    For j = 0 To dttax.Rows.Count - 1
                        totaltaxamt += dttax.Rows(j)("Amount")
                    Next
                    For i = 0 To dttax.Rows.Count - 1
                        STRDATA = dbac.fn_concat("PurchaseReturnTaxID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                        ' STRDATA &= dbac.fn_concat("PurchaseReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intPurRetID, 1)
                        STRDATA &= dbac.fn_concat("PurchaseReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intPurRetID, 1)

                        STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dttax.Rows(i)("TaxID"), 1)
                        STRDATA &= dbac.fn_concat("Percent", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dttax.Rows(i)("%"), 1)
                        STRDATA &= dbac.fn_concat("Value", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dttax.Rows(i)("Ass.Value"), 1)
                        STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, (dttax.Rows(i)("Ass.Value") / 100) * dttax.Rows(i)("%"), 1) '(dttax.Rows(i)("Ass.Value") / 100) * dttax.Rows(i)("%"), 0)
                        STRDATA &= dbac.fn_concat("TaxTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dttax.Rows(i)("TaxTypeID"), 1)
                        If intAgainst = 2 Then
                            STRDATA &= dbac.fn_concat("ClassificationID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dttax.Rows(i)("ClassificationID"), 0)
                        Else
                            STRDATA &= dbac.fn_concat("ClassificationID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)
                        End If
                        ' ardata.Add(STRDATA)
                        'arsql.Add("SP_00420_IU_txPurchaseReturn_Tax")
                        strResult = dbac.fn_sp_ExecuteScalar("SP_00420_IU_txPurchaseReturn_Tax", STRDATA)
                    Next
                End If
            End If
            'sb_SessClear()
            'If (arsql.Count > 1) Then
            '    Return dbac.fn_InsMasDet_RetAutos(arsql, ardata)
            'Else
            '    Return "1"
            'End If

            'FA_Voucher
        

         
            STRDATA = dbac.fn_concat("PurchaseReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intPurRetID, 0)
            ' ardata.Add(STRDATA)
            ' arsql.Add("SP_01404_RaiseFA_PurchaseReturn")
            strResult = dbac.fn_sp_ExecuteScalar("SP_01404_RaiseFA_PurchaseReturn", STRDATA)





            If strretval.IndexOf(":") >= 1 Then
                'Dim strTraIDNOSplit() As String = strPurRetNoID.Split(":")
                dbac.CommitDBTransaction()
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.PURCHASERETURN, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
                sb_SessClear()
                Return strretval
            Else
                Return strResult
            End If

            'Dim strResult As String = ""
            'strResult = dbac.fn_InsMasDet_RetAutos(arsql, ardata)

            'If strResult.IndexOf(":") >= 1 Then
            '    Dim strTraIDNOSplit() As String = strResult.Split(":")
            '    dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.PURCHASERETURN, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
            '    sb_SessClear()
            'Else
            '    Return strResult
            'End If
            'Return strResult
        Catch ex As Exception
            dbac.RollbackDBTransaction()
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Guidid = strparam
        sb_SessClear()
        Return ""
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Try
            Dim strReturn As String
            Dim ardata As New ArrayList
            Dim arsql As New ArrayList
            Dim strparamdel As String = ""
            Dim strTraNo() As String = strparam.Split("^")
            strparam = strTraNo(0)
            Guidid = strTraNo(2)

            If Not HttpContext.Current.Session("DT_PurRetSNoSummary" & "_" & Guidid) Is Nothing Then
                Dim dtSnoSummary As DataTable = CType(HttpContext.Current.Session("DT_PurRetSNoSummary" & "_" & Guidid), DataTable)
                If dtSnoSummary.Rows.Count > 0 Then
                    For inti As Integer = 0 To dtSnoSummary.Rows.Count - 1
                        strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtSnoSummary.Rows(inti)("HSerialID"), 1)
                        strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txPurchaseReturns_SerialNos", 0)
                        ardata.Add(strparamdel)
                        arsql.Add("Usp_00003_D_SerialHistory")
                    Next
                End If
            End If

            
            ''strReturn = (dbac.fn_sp_Execute("SP_00428_D_PurchaseReturn", strparam))
            ardata.Add(strparam)
            arsql.Add("SP_00428_D_PurchaseReturn")
            strReturn = dbac.fn_sp_Execute(arsql, ardata)

            If Not String.IsNullOrEmpty(strReturn) Then
                If strReturn.Contains("already deleted") Then
                    Return strReturn
                End If
            End If

            'If Not strReturn <> "-1" And strReturn = "1" Then
            '    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERETURN, strTraID, strTraNo(1), 3, strReturn)
            'End If
            Dim strTraID1 As String = dbac.fn_StrRetVal(strparam, "PurchaseReturnID")
            If Not (strReturn <> "-1" And strReturn = "1") Then

                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERETURN, strTraID1, strTraNo(1), 3, strReturn)
            End If

            If strReturn <> "-1" And strReturn = "1" Then
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.PURCHASERETURN, strTraID1, strTraNo(1), 3)
            End If

            Return strReturn
        Catch ex As Exception
            If ex.Message.Contains("already deleted") Then
                Return ex.Message
            End If
            Return "-1"
        End Try
        Return ""
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Dim dt As System.Data.DataTable
        Dim dtother As System.Data.DataTable
        Dim STRDATA As String, ardata As New ArrayList
        Dim arsql As New ArrayList
        Dim ardataDET As New ArrayList
        Dim arsqlDET As New ArrayList
        Dim ds As New DataSet
        Dim strretval As String = ""
        Dim strResult As String = ""
        Try
            If strparam = "" Then
                Return ""
            End If
            Dim inti As Int16
            Dim intPurRetID As Integer
            Dim totalqty As Double = 0
            Dim totalamt As Double = 0
            Dim amttax As Double = 0
            Dim taxper As Double = 0
            Dim DvTax As Data.DataView
            Dim intj As Integer
            Dim totothamt As Double
            Dim i As Int16
            Dim dbltottaxamt As Double = 0
            Dim dbltotothamt As Double = 0
            Dim dbltotalamt As Double = 0
            Dim dbltotgrandamt As Double = 0
            Dim dblamtother As Double = 0
            Dim dblamtitem As Double = 0
            Dim dblamttax As Double = 0
            Dim dbltotalItemAmount As Double
            Dim strUomCtrl As String
            Dim qtysplit() As String = strparam.Split("^")
            strparam = qtysplit(0)
            strUomCtrl = qtysplit(3)
            Guidid = qtysplit(4)
            Dim strQtyOverRidingSP() As String = qtysplit(1).Split("#")
            dt = CType(HttpContext.Current.Session("SessPurRet" & "_" & Guidid), System.Data.DataTable)
            dtother = CType(HttpContext.Current.Session("PurRtn_OthCharge" & "_" & Guidid), System.Data.DataTable)
            Dim dttax As Data.DataTable = CType(HttpContext.Current.Session("PurReturnTax" & "_" & Guidid), System.Data.DataTable)
            '  Threading.Thread.Sleep(3000)

            Dim Dv_base As DataView
            Dim strerrmsg As String = ""
            Dim IntItemcount As Int16 = 0
            Dim PRID = Split(strparam, "~")
            Dim Dv As New Data.DataView
            Dim stockvalue, stock
            Dv = dt.DefaultView
            Dim agaval As String
            Dim intAgainst As Integer
            Dim againstvalue
            Dim retunno, rtnno
            Dim strsplit() As String
            agaval = PRID(8)
            retunno = PRID(0) 'PurchaseReturn Id$DatType$Value
            rtnno = Split(retunno, "$")
            againstvalue = Split(agaval, "$")
            intAgainst = againstvalue(2)


            agaval = PRID(8)
            retunno = PRID(0)
            rtnno = Split(retunno, "$")
            againstvalue = Split(agaval, "$")
            intAgainst = againstvalue(2)

            stockvalue = PRID(15)
            stock = Split(stockvalue, "$")
            Dim strVoucherID As String = dbac.fn_StrRetVal(strparam, "PurchaseReturnID")
            Dim strErrMsgSerialNo As String = ""
            Dim strStockPointID As String = dbac.fn_StrRetVal(strparam, "StockPointID")

            Dim dtSnoSummary As DataTable = CType(HttpContext.Current.Session("DT_PurRetSNoSummary" & "_" & Guidid), DataTable)
            Dim drSno() As DataRow
            drSno = dbac.fn_UpdateDetail_Dt_DX(dtSnoSummary)

            If intAgainst = 1 Or intAgainst = 2 Then
                strErrMsgSerialNo = fnSerialNoHandling(intAgainst)
            End If
            If strErrMsgSerialNo <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERETURN, strVoucherID, qtysplit(2), 2, strErrMsgSerialNo)
                Return strErrMsgSerialNo
            End If

            'updatedelete
            'Govind 03-Jan-2011

            If HttpContext.Current.Session("IsOnlineSales" & "_" & Guidid) = 1 And Val(strVoucherID) > 0 Then
                Dim strRtn As String = fnCheckStock_WithOLSOPendingQty(dbac.fn_LocalDt(HttpContext.Current.Session("offset")), Val(strVoucherID))
                If strRtn <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERETURN, strVoucherID, qtysplit(2), 2, strRtn)
                    Return strRtn
                End If
            End If

            'check stockQty
            strerrmsg = ""
            Dim strparam2 As String = ""
            For i = 0 To dt.Rows.Count - 1
                strparam2 = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                'strparam2 &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, stock(2), 1)
                strparam2 &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 1)
                strparam2 &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDt(Session("timeoffset")), 1)
                strparam2 &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                strparam2 &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                strparam2 &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("ItemId"), 1)
                strparam2 &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, rtnno(2), 1)
                strparam2 &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ModuleRights.ModuleEnumtype.PURCHASERETURN, 0)

                'ds = dbac.fn_sp_DataSetTblNm("sp_S_stock", strparam2, "Stock")
                ds = dbac.fn_sp_DataSetTblNm("sp_00841_S_Stock", strparam2, "Stock")
                If ds.Tables("stock").Rows.Count > 0 Then
                    If CDbl(dt.Rows(i)("BaseQty")) > CDbl(ds.Tables("Stock").Rows(0)("Stock")) Then
                        ' strerrmsg &= "Return Qty for this Item " & dt.Rows(i)("Item_DetailId") & " < " & dt.Rows(i)("Qty") & " - Current Stock -> " & ds.Tables("Stock").Rows(0)("Stock") & Chr(13)
                        strerrmsg &= Chr(13) & dt.Rows(i)("Item_DetailId") & " : Qty should be <=" & Math.Round(Math.Abs(ds.Tables("Stock").Rows(0)("Stock")), CInt(dt.Rows(i)("UOMScale")))
                    End If
                Else
                    'strerrmsg &= "No Stock for " & dt.Rows(i)("Item_DetailId") & Chr(13)
                End If
            Next
            If (strerrmsg.Trim.Length > 0) Then
                strError = strerrmsg & " (Available stock)"
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERETURN, strVoucherID, qtysplit(2), 2, strError)
                Return strError
            End If


            '   If (strQtyOverRidingSP(0) = "0") Then
            Dim dv_sub As Data.DataView

            Dv_base = dt.DefaultView
            Dim srparam1 As String = ""

            If Not ds Is Nothing Then
                For i = 0 To Dv_base.Count - 1
                    Dim strdata1 As String = Dv_base(i)("Item_DetailId_id")
                    strsplit = strdata1.Split(":")
                    srparam1 = dbac.fn_concat("PurchaseReceiptid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv_base(i)("Item_DetailId_id"), 1) 'strsplit(1)
                    srparam1 &= dbac.fn_concat("PurchaseReturnid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, rtnno(2), 1)
                    srparam1 &= dbac.fn_concat("Against", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intAgainst, 0)
                    ds = dbac.fn_sp_DataSet("sp_00424_s_POItem_RtnQty", srparam1)
                    dv_sub = ds.Tables(0).DefaultView
                    dv_sub.RowFilter = "ItemID=" & Dv_base(i)("ItemId")
                    If dv_sub.Count > 0 Then
                        If (dv_sub(0)("ReturnableQty")) > 0 Then
                            If CDbl(dv_sub(0)("ReturnableQty")) < CDbl(Dv_base(i)("Qty")) Then
                                If intAgainst = 2 Then
                                    strerrmsg &= Chr(13) & "PR NO : " & Dv_base(i)("NO") & " / " & Dv_base(i)("RefNo") & " - " & Dv_base(i)("Item_DetailId") & " - " & "Qty should be <= " & Math.Round(dv_sub(0)("ReturnableQty"), CInt(Dv_base(i)("Uomscale")))
                                Else
                                    strerrmsg &= Chr(13) & "PB NO : " & Dv_base(i)("NO") & " / " & Dv_base(i)("RefNo") & " - " & Dv_base(i)("Item_DetailId") & " - " & "Qty should be <= " & Math.Round(dv_sub(0)("ReturnableQty"), CInt(Dv_base(i)("Uomscale")))
                                End If
                                IntItemcount = IntItemcount + 1
                            End If
                            If strUomCtrl = "1" Then
                                If CDbl(dv_sub(0)("ReturnableBaseQty")) < CDbl(Dv_base(i)("BaseQty")) Then
                                    If intAgainst = 2 Then
                                        strerrmsg &= Chr(13) & "PR NO : " & Dv_base(i)("NO") & " / " & Dv_base(i)("RefNo") & " - " & Dv_base(i)("Item_DetailId") & " - " & "BaseQty should be <= " & Math.Round(dv_sub(0)("ReturnableBaseQty"), CInt(Dv_base(i)("Baseuomscale")))
                                    Else
                                        strerrmsg &= Chr(13) & "PB NO : " & Dv_base(i)("NO") & " / " & Dv_base(i)("RefNo") & " - " & Dv_base(i)("Item_DetailId") & " - " & "BaseQty should be <= " & Math.Round(dv_sub(0)("ReturnableBaseQty"), CInt(Dv_base(i)("Baseuomscale")))
                                    End If
                                End If
                            End If
                        End If
                    Else
                        strerrmsg &= Chr(13) & Dv_base(i)("Item_DetailId") & " : No Stock"
                    End If
                Next
            End If
            If (strerrmsg.Length > 0) Then
                strError = strerrmsg & " (Bal.Returnable Qty) "
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERETURN, strVoucherID, qtysplit(2), 2, strError)
                Return strError
            End If


            Dim strparamdel As String
            Dim str

            'calculations
            Dim DRTax() As DataRow
            DRTax = dbac.fn_UpdateDetail_Dt_DX(dttax)
            Dim DRDelTax() As DataRow
            DRDelTax = dttax.Select("ICURRENT_AMD='D'")


            Dim j As Integer
            Dim intVat As Boolean = dbac.fn_StrRetVal(strparam, "IsVat")
            Dim intGST As Boolean = dbac.fn_StrRetVal(strparam, "IsGST")
            Dim intGSTScheme As Integer = dbac.fn_StrRetVal(strparam, "GSTScheme")
            Dim dblOtherTaxValue As Double
            Dim dblNonTaxOtherCharge As Double
            Dim dblTaxOtherCharge As Double
            Dim dbltotalAmount As Double
            Dim dblAmountItem As Double
            Dim dblWOTItemAmt As Double
            Dim dblItemtotalamt As Double
            Dim dblTaxAmt As Double
            Dim amtitm As Decimal
            Dim amtoth As Decimal
            Dim amttaxtot As Decimal

            Dim DRDet() As Data.DataRow
            DRDet = dbac.fn_UpdateDetail_Dt_NDX(dt)
            'For intj = 0 To dt.Rows.Count - 1
            '    totalqty += CDec(dt.Rows(intj)("Qty"))
            '    dbltotalamt += CDec(dt.Rows(intj)("Qty")) * CDbl(dt.Rows(intj)("Rate"))
            'Next

            For j = 0 To dt.Rows.Count - 1
                'totalqty += CDec(dt.Rows(intj)("Qty"))
                'dbltotalamt += CDec(dt.Rows(intj)("Qty")) * CDbl(dt.Rows(intj)("Rate"))
                totalqty += CDec(dt.Rows(j)("Qty"))
                dbltotalamt = CDec(dt.Rows(j)("Qty")) * CDbl(dt.Rows(j)("Rate"))
                If intVat = True Or intGST = True Then
                    dblAmountItem = dbltotalamt
                Else
                    dblAmountItem = dbltotalamt
                End If

                dblWOTItemAmt += dblAmountItem
            Next

            Dim Dvother() As Data.DataRow
            Dvother = dtother.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
            If (Not HttpContext.Current.Session("PurRtn_OthCharge" & "_" & Guidid) Is Nothing) Then
                For intj = 0 To Dvother.Length - 1
                    If Dvother(intj)("OtherAmount") <> 0 Then
                        dbltotothamt += CDbl(Dvother(intj)("OtherAmount"))
                    End If
                    If CDbl(dtother.Rows(intj)("TaxPercent")) = "0" Or CDbl(dtother.Rows(intj)("TaxPercent")) = "0.00" Then
                        dblNonTaxOtherCharge += CDbl(Dvother(intj)("OtherAmount"))
                    End If
                    If CDbl(dtother.Rows(intj)("TaxPercent")) <> "0" Or CDbl(dtother.Rows(intj)("TaxPercent")) <> "0.00" Then
                        dblTaxOtherCharge += CDbl(Dvother(intj)("OtherAmount"))
                    End If
                Next
            End If


            'If (Not HttpContext.Current.Session("PurRtn_OthCharge") Is Nothing) Then
            '    For intj = 0 To dtother.Rows.Count - 1
            '        dbltotothamt += CDbl(dtother.Rows(intj)("OtherAmount"))

            '    Next
            'End If
            If DRTax.Length > 0 Then
                If (Not HttpContext.Current.Session("PurReturnTax" & "_" & Guidid) Is Nothing) Then
                    ' For intj = 0 To dttax.Rows.Count - 1
                    For intj = 0 To DRTax.Length - 1
                        'dbltottaxamt += (DRTax(intj)("Ass.Value") / 100) * DRTax(intj)("%")
                        dbltottaxamt += DRTax(intj)("Amount")
                        If DRTax(intj)("TaxTypeID") <> 3 Then
                            dbltotalItemAmount += DRTax(intj)("Ass.Value")
                        End If
                    Next
                End If
            End If

            'dbltotgrandamt = dbltotalItemAmount + dbltotothamt + dbltottaxamt - dblTaxOtherCharge
            'dbltotgrandamt = dbltotalItemAmount + dbltotothamt + dbltottaxamt - dblTaxOtherCharge

            If intAgainst = 2 Then
                If intGSTScheme <> 2 And intGSTScheme <> 3 And intGSTScheme <> 4 Then
                    dbltotgrandamt = dbltotalItemAmount + dbltotothamt + dbltottaxamt - dblTaxOtherCharge
                Else
                    dbltotgrandamt = dblWOTItemAmt + dblNonTaxOtherCharge + dbltottaxamt + dblTaxOtherCharge '+ dbltototheexamt
                End If
            Else
                dbltotgrandamt = dbltotalItemAmount + dbltotothamt + dbltottaxamt - dblTaxOtherCharge
            End If

            If CDbl(Math.Round(dbltotgrandamt, 2)) <= 0 Then
                strretval = "Grand Total Amount should be greater than zero"
            End If

            If strretval <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERETURN, strVoucherID, qtysplit(2), 2, strretval)
                Return strretval
            End If

            '  shanthi 12-jan-2009 Date Checking Voucher Date > = PO Date

            Dim Dvaq
            Dim intCnt As Integer
            Dim arsqldate As New ArrayList
            Dim arstrdate As New ArrayList
            Dim strMessage As String = ""
            Dim hidprbdate As Date
            Dim astrrbdate() As String = PRID(3).Split("$")
            hidprbdate = CDate(astrrbdate(2))
            ' Dvaq = dbac.fn_UpdateDetail_Dt_X(dt)
            If intAgainst = 2 Then
                With dt.DefaultView
                    .Sort = "ID"
                    Dim strid As String = ""

                    For intCnt = 0 To .Count - 1
                        ds = Nothing
                        If strid <> CStr(.Item(intCnt)("ID")) Then
                            STRDATA = dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, .Item(intCnt)("ID"), 0)
                            arstrdate.Add(STRDATA)
                            arsqldate.Add("sp_00370_S_PurDate")
                            strid = CStr(.Item(intCnt)("ID"))
                        End If
                    Next
                    ds = dbac.fn_sp_DataSet(arsqldate, arstrdate)
                    strid = ""
                    Dim intIndex As Integer = 0
                    For intCnt = 0 To .Count - 1
                        If strid <> CStr(.Item(intCnt)("ID")) Then
                            If hidprbdate < CDate(ds.Tables(CStr(intIndex)).Rows(0)("PReceiptDate")) Then
                                strMessage &= CStr(.Item(intCnt)("NO")) & "/" & Format(CDate(CStr(ds.Tables(CStr(intCnt)).Rows(0)("PReceiptDate"))), "dd-MMM-yyyy") & ","
                            End If
                            intIndex = intIndex + 1
                            strid = CStr(.Item(intCnt)("ID"))
                        End If
                    Next
                End With
                If (strMessage.Length > 0) Then
                    strError = "Voucher Date Should be > = Purchase Receipt Date (PR :  " & Left(strMessage, strMessage.Length - 1) & " )"
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERETURN, strVoucherID, qtysplit(2), 2, strError)
                    Return strError
                End If
            ElseIf intAgainst = 1 Then
                With dt.DefaultView
                    .Sort = "ID"
                    Dim strid As String = ""

                    For intCnt = 0 To .Count - 1
                        ds = Nothing
                        If strid <> CStr(.Item(intCnt)("ID")) Then
                            STRDATA = dbac.fn_concat("DCPurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, .Item(intCnt)("ID"), 0)
                            arstrdate.Add(STRDATA)
                            arsqldate.Add("sp_00370_S_PurBillDate")
                            strid = CStr(.Item(intCnt)("ID"))
                        End If
                    Next
                    ds = dbac.fn_sp_DataSet(arsqldate, arstrdate)
                    strid = ""
                    Dim intIndex As Integer = 0
                    For intCnt = 0 To .Count - 1
                        If strid <> CStr(.Item(intCnt)("ID")) Then
                            If hidprbdate < CDate(ds.Tables(CStr(intIndex)).Rows(0)("PBillDate")) Then
                                strMessage &= CStr(.Item(intCnt)("NO")) & "/" & Format(CDate(CStr(ds.Tables(CStr(intCnt)).Rows(0)("PBillDate"))), "dd-MMM-yyyy") & ","
                            End If
                            intIndex = intIndex + 1
                            strid = CStr(.Item(intCnt)("ID"))
                        End If
                    Next
                End With
                If (strMessage.Length > 0) Then
                    strError = "Voucher Date Should be > = Purchase Bill Date (PB :  " & Left(strMessage, strMessage.Length - 1) & " )"
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERETURN, strVoucherID, qtysplit(2), 2, strError)
                    Return strError
                End If
            End If

            Dim arDr() As DataRow
            Dim strRetval1 As String = ""
            If (Not HttpContext.Current.Session("SessPurRet" & "_" & Guidid) Is Nothing) Then
                dt = CType(HttpContext.Current.Session("SessPurRet" & "_" & Guidid), System.Data.DataTable)
                If dt.Rows.Count > 0 Then
                    arDr = dbac.fn_UpdateDetail_Dt_DX(dt)
                    For intj = 0 To arDr.Length - 1
                        If CDbl(arDr(intj)("Rate")) <= 0 Or CStr(arDr(intj)("Rate")) = "" Then
                            If intAgainst = 2 Then
                                strRetval1 &= "PR NO : " & arDr(intj)("NO") & " / " & arDr(intj)("RefNo") & " - " & arDr(intj)("Item_DetailId") & " - " & "Rate Should be > 0 " & Chr(13)
                            Else
                                strRetval1 &= "PB NO : " & arDr(intj)("NO") & " / " & arDr(intj)("RefNo") & " - " & arDr(intj)("Item_DetailId") & " - " & "Rate Should be > 0 " & Chr(13)
                            End If
                        End If
                        If strUomCtrl = "1" Then
                            If CDbl(arDr(intj)("BaseRate")) <= 0 Or CStr(arDr(intj)("BaseRate")) = "" Then
                                If intAgainst = 2 Then
                                    strRetval1 &= "PR NO : " & arDr(intj)("NO") & " / " & arDr(intj)("RefNo") & " - " & arDr(intj)("Item_DetailId") & " - " & "BaseRate Should be > 0 " & Chr(13)
                                Else
                                    strRetval1 &= "PB NO : " & arDr(intj)("NO") & " / " & arDr(intj)("RefNo") & " - " & arDr(intj)("Item_DetailId") & " - " & "BaseRate Should be > 0 " & Chr(13)
                                End If
                            End If
                            If CDbl(arDr(intj)("BaseQty")) <= 0 Or CStr(arDr(intj)("BaseQty")) = "" Then
                                If intAgainst = 2 Then
                                    strRetval1 &= "PR NO : " & arDr(intj)("NO") & " / " & arDr(intj)("RefNo") & " - " & arDr(intj)("Item_DetailId") & " - " & "BaseQty Should be > 0 " & Chr(13)
                                Else
                                    strRetval1 &= "PB NO : " & arDr(intj)("NO") & " / " & arDr(intj)("RefNo") & " - " & arDr(intj)("Item_DetailId") & " - " & "BaseQty Should be > 0 " & Chr(13)
                                End If
                            End If
                        End If
                    Next
                    If strRetval1 <> "" Then
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERETURN, strVoucherID, qtysplit(2), 2, strRetval1)
                        Return strRetval1
                    End If
                End If
            End If

            strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))
            strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))
            strparam = strparam.Replace("totqty", totalqty)
            'strparam = strparam.Replace("totamt", dblWOTItemAmt)
            If intAgainst = 2 Then
                If intGSTScheme <> 2 And intGSTScheme <> 3 And intGSTScheme <> 4 Then
                    strparam = dbac.fn_StrReplace(strparam, "TotalAmount", (dbltotalItemAmount - dblTaxOtherCharge))
                Else
                    strparam = dbac.fn_StrReplace(strparam, "TotalAmount", dblWOTItemAmt)
                End If
            Else
                strparam = dbac.fn_StrReplace(strparam, "TotalAmount", (dbltotalItemAmount - dblTaxOtherCharge)) 'dbltotalamt)
            End If
            strparam = strparam.Replace("tottaxamt", dbltottaxamt)
            strparam = strparam.Replace("tototheramt", dbltotothamt) 'dbltotothamt)
            strparam = strparam.Replace("grand", dbltotgrandamt)
            'ardata.Add(strparam)
            'arsql.Add("SP_00411_IU_tmPurchaseReturn")

            ardata.Add(strparam)
            arsql.Add("SP_00411_IU_tmPurchaseReturn")
            dbac.OpenDatabase()
            dbac.BeginDBTransaction()

            If (Not HttpContext.Current.Session("SessPurRetID" & "_" & Guidid) Is Nothing) Then
                strparamdel = CType(HttpContext.Current.Session("SessPurRetID" & "_" & Guidid), String)
                If strparamdel.Trim <> "" Then
                    str = strparamdel.Split(",")
                    For i = 0 To UBound(str)
                        strparamdel = dbac.fn_concat("PurchaseReturnDetailid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, str(i), 0)
                        ardata.Add(strparamdel)
                        arsql.Add("SP_00424_D_PurchaseReturns")
                        '  strResult = dbac.fn_sp_ExecuteScalar("SP_00424_D_PurchaseReturns", strparamdel)
                    Next
                End If
            End If

            If (Not HttpContext.Current.Session("PurRtn_OthCharge" & "_" & Guidid) Is Nothing) Then
                strparamdel = CType(HttpContext.Current.Session("PurRtn_OthChargeID" & "_" & Guidid), String)
                If strparamdel <> "" Then
                    strsplit = strparamdel.Split(",")
                    For inti = 0 To UBound(strsplit)
                        strparamdel = dbac.fn_concat("PurchaseReturnOtherid", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplit(inti), 0)
                        ardata.Add(strparamdel)
                        arsql.Add("SP_00423_D_purrtnothcharge")
                        ' strResult = dbac.fn_sp_ExecuteScalar("SP_00423_D_purrtnothcharge", strparamdel)
                    Next
                End If
            End If

            If DRDelTax.Length > 0 Then
                For i = 0 To DRDelTax.Length - 1
                    STRDATA = dbac.fn_concat("PurchaseReturnTaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, DRDelTax(i)("PurchaseReturnTaxID"), 0)
                    ardata.Add(STRDATA)
                    arsql.Add("SP_00421_D_txPurchaseReturns_Tax")
                    ' strResult = dbac.fn_sp_ExecuteScalar("SP_00421_D_txPurchaseReturns_Tax", STRDATA)
                Next
            End If

            Dim strDelID() As String
            Dim strDelParam As String
            Dim strDeleteRow() As Data.DataRow
            Dim dtDel As DataTable
            If (Not HttpContext.Current.Session("DT_PurRetSNoSummary" & "_" & Guidid) Is Nothing) Then
                dtDel = CType(HttpContext.Current.Session("DT_PurRetSNoSummary" & "_" & Guidid), DataTable)
                If dtDel.Rows.Count > 0 Then
                    strDeleteRow = dtDel.Select("ICURRENT_AMD='D'")
                    For inti = 0 To strDeleteRow.Length - 1
                        Dim strHserialID As String = strDeleteRow(inti)("HSerialID")
                        strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strHserialID, 1)
                        strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txPurchaseReturns_SerialNos", 0)
                        '     strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel)
                        ardata.Add(strparamdel)
                        arsql.Add("Usp_00003_D_SerialHistory")
                    Next
                End If
            End If

            If (Not HttpContext.Current.Session("DT_PurReturnSerialNoID" & "_" & Guidid) Is Nothing) Then
                strDelParam = HttpContext.Current.Session("DT_PurReturnSerialNoID" & "_" & Guidid)
                strDelID = strDelParam.Split(",")
                Dim strPrevDelid As String = ""
                For inti = 0 To strDelID.Length - 1
                    If strPrevDelid <> strDelID(inti) Then
                        strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDelID(inti), 1)
                        strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txPurchaseReturns_SerialNos", 0)
                        '  strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel)
                        ardata.Add(strparamdel)
                        arsql.Add("Usp_00003_D_SerialHistory")
                        strPrevDelid = strDelID(inti)
                    End If
                Next
            End If

            '  strResult = dbac.fn_sp_ExecuteScalar("SP_00411_IU_tmPurchaseReturn", strparam)
            '   intPurRetID = Val(strResult)
           

            'For i = 0 To DRDet.Length - 1
            For i = 0 To dt.Rows.Count - 1
                Dim strid() As String
                strid = dt.Rows(i)("Item_DetailId_id").ToString.Split(":")

                'dblamtother = ((DRDet(i)("Amount") * dbltotothamt) / dbltotalamt)
                'dblamtitem = ((DRDet(i)("Amount") + dblamtother) + dblamttax)
                If intVat = True Or intGST = True Then
                    dblItemtotalamt = CDbl(dt.Rows(i)("Amount"))
                    amttaxtot = (dblItemtotalamt / 100) * dt.Rows(i)("TaxPercent")
                Else
                    dblItemtotalamt = CDbl(dt.Rows(i)("Amount"))
                    amttaxtot = (dblItemtotalamt / 100) * dttax.Rows(0)("%")
                End If
                amtoth = ((dblItemtotalamt * dbltotothamt) / dblWOTItemAmt)
                amtitm = dblItemtotalamt + amtoth + amttaxtot

                'If (DRDet(i)("ICURRENT_AMD")) = "U" Then
                STRDATA = dbac.fn_concat("PurchaseReturnDetailid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("PurReturnDetailID"), 1)
                'Else
                '    STRDATA = dbac.fn_concat("PurchaseReturnDetailid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                'End If
                ' STRDATA &= PRID(0) & "~"
                '  STRDATA &= rtnno(2) & "~"
                If intAgainst = 2 Then

                    STRDATA &= dbac.fn_concat("PurchaseReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, rtnno(2), 1)
                    STRDATA &= dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("ID"), 1)
                    STRDATA &= dbac.fn_concat("PurchaseReceiptDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("Item_DetailId_id"), 1)  'strid(1)
                    'STRDATA &= dbac.fn_concat("PurchaseReceiptDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, DRDet(i)("PurReturnDetailId"), 1)
                    STRDATA &= dbac.fn_concat("DcPurchaseBillId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                    STRDATA &= dbac.fn_concat("DcPurcjaseBilldetailid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                ElseIf intAgainst = 1 Then
                    '   STRDATA &= rtnno(2) & "~"
                    STRDATA &= dbac.fn_concat("PurchaseReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, rtnno(2), 1)
                    STRDATA &= dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                    STRDATA &= dbac.fn_concat("PurchaseReceiptDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                    STRDATA &= dbac.fn_concat("DcPurchaseBillId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("ID"), 1)
                    'STRDATA &= dbac.fn_concat("DcPurcjaseBilldetailid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, DRDet(i)("PurReturnDetailId"), 1)
                    STRDATA &= dbac.fn_concat("DcPurcjaseBilldetailid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("Item_DetailId_id"), 1) 'strid(1)
                End If
                STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("ItemID"), 1)
                STRDATA &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("BaseRate"), 1)
                STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("BaseQty"), 1)
                STRDATA &= dbac.fn_concat("Amount_Item", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dblItemtotalamt, 1) 'dblamtitem, 1)
                If intVat = True Or intGST = True Then
                    If intAgainst = 2 Then
                        If intGSTScheme <> 2 And intGSTScheme <> 3 And intGSTScheme <> 4 Then
                            STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amttaxtot, 1) '((dt.Rows(i)("Rate") * dt.Rows(i)("Qty")) / 100) * dt.Rows(i)("TaxPercent"), 1)
                        Else
                            STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 1)
                        End If
                    Else
                        STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amttaxtot, 1)
                    End If
                Else
                    STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amttaxtot, 1) ' ((dt.Rows(i)("Rate") * dt.Rows(i)("Qty")) / 100) * dt.Rows(i)("TaxPercent"), 1)
                End If
                'STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ((DRDet(i)("Rate") * DRDet(i)("Qty")) / 100) * DRDet(i)("TaxPercent"), 1)
                STRDATA &= dbac.fn_concat("Amount_Other", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, amtoth, 1) 'dblamtother, 1)
                STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, amtitm, 1) '(DRDet(i)("Amount")), 1)
                STRDATA &= dbac.fn_concat("Ratetype", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("RateType"), 1)
                STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("TaxID"), 1)
                STRDATA &= dbac.fn_concat("Packing", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("Packing"), 1)
                STRDATA &= dbac.fn_concat("TransRate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("Rate"), 1)
                STRDATA &= dbac.fn_concat("TransQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("Qty"), 1)
                STRDATA &= dbac.fn_concat("TransUOMID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("UOMId"), 1)
                STRDATA &= dbac.fn_concat("CommodityID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("CommodityID"), 0)
                'ardata.Add(STRDATA)
                'If (dt.Rows(i)("ICURRENT_AMD")) = "I" Then
                '    arsql.Add("SP_00412_I_PurRetItemDet")
                'Else
                '    'arsql.Add("SP_00414_U_PurRetItemDet")
                '    arsql.Add("SP_00414_U_PurRetItemDet1")

                'End If
                '  strResult = dbac.fn_sp_ExecuteScalar("USP_S_10031_IU_PurRetItemDet", STRDATA)
                ardata.Add(STRDATA)
                arsql.Add("USP_S_10031_IU_PurRetItemDet")
                Dim dQty As Double
                dQty = dt.Rows(i)("Qty")
                Dim intPurRetDetailID As Integer
                intPurRetDetailID = Val(strResult)

                Dim strDetData As String = ""
                '    If (intPurRetDetailID > 0 And Val(dt.Rows(i)("SerialNoType")) <> 0) Then
                If drSno.Length > 0 Then
                    Dim dSerialQty As Double = 0
                    For intj = 0 To drSno.Length - 1
                        If dt.Rows(i)("Item_DetailId_id") = drSno(intj)("VoucherDetailID") And dt.Rows(i)("ItemId") = drSno(intj)("ItemID") Then
                            strDetData = dbac.fn_concat("VoucherSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(intj)("VoucherSerialID"), 1)
                            strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                            strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "Detautonumid", 1)
                            strDetData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intj)("ItemID"), 1)
                            strDetData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drSno(intj)("SerialNo"), 1)
                            strDetData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("Quantity"), 1)
                            strDetData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.PURCHASERETURN, 1)
                            strDetData &= dbac.fn_concat("EHSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("EHSerialID"), 1)
                            strDetData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                            strDetData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 0)
                            dSerialQty = dSerialQty + drSno(intj)("Quantity")
                            '   strResult = dbac.fn_sp_ExecuteScalar("USP_S_10030_IU_PurRetSno", strDetData)
                            ardataDET.Add(strDetData)
                            arsqlDET.Add("USP_S_10030_IU_PurRetSno")
                        End If
                    Next

                    If (dQty <> dSerialQty And Val(dt.Rows(i)("SerialNoType")) <> 3 And Val(dt.Rows(i)("SerialNoType")) <> 0) Then
                        strretval = "Serial No Qty does not match for " & CStr(dt.Rows(i)("Item_DetailId")) & "."
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASERETURN, strVoucherID, qtysplit(2), 2, strretval)
                        dbac.RollbackDBTransaction()
                        Return strretval
                    End If
                End If
                '     End If

            Next
            '  Dim inti As Integer

            'If (Not HttpContext.Current.Session("PurRtn_OthCharge") Is Nothing) Then
            '    For intj = 0 To dtother.Rows.Count - 1
            '        totothamt += CDbl(dtother.Rows(intj)("OtherAmount"))
            '    Next
            'End If

            'Dim Dvother As New Data.DataView
            'Dvother = dtother.DefaultView
            'Dvother = dbac.fn_UpdateDetail(dtother)

            For inti = 0 To Dvother.Length - 1
                STRDATA = dbac.fn_concat("PurchaseReturnOtherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvother(inti)("PurchaseReturnOtherID"), 1)
                STRDATA &= PRID(0) & "~"
                Dim strOtherID() As String = Dvother(inti)("OtherCharges_Id").ToString.Split("/")
                STRDATA &= dbac.fn_concat("OtherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strOtherID(0), 1)
                STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dvother(inti)("OtherAmount"), 1)
                Dim strOtherTaxID() As String = Dvother(inti)("Tax_Id").ToString.Split("/")
                If strOtherTaxID(0) <> "-1" Then
                    STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strOtherTaxID(0), 1)
                Else
                    STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                End If
                dblOtherTaxValue = 0
                If intAgainst = 2 Then
                    If intGSTScheme <> 2 And intGSTScheme <> 3 And intGSTScheme <> 4 Then
                        If strOtherTaxID(0) <> "-1" Then
                            dblOtherTaxValue = Format((Dvother(inti)("OtherAmount") / 100) * Dvother(inti)("TaxPercent"), "F")
                        End If
                    Else
                        dblOtherTaxValue = 0
                    End If
                Else
                    dblOtherTaxValue = Format((Dvother(inti)("OtherAmount") / 100) * Dvother(inti)("TaxPercent"), "F")
                End If
                STRDATA &= dbac.fn_concat("TaxAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dblOtherTaxValue, 0)
                ardata.Add(STRDATA)
                arsql.Add("SP_00419_IU_PurRecOtherCharge")
                ' strResult = dbac.fn_sp_ExecuteScalar("SP_00419_IU_PurRecOtherCharge", STRDATA)
            Next


            'DvTax.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U'"

            'If DvTax.Count > 0 Then
            '    For i = 0 To DvTax.Count - 1
            '        STRDATA = dbac.fn_concat("PurchaseReturnTaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, DvTax(i)("PurchaseReturnTaxID"), 1)
            '        STRDATA &= PRID(0) & "~"
            '        STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, DvTax(i)("TaxID"), 1)
            '        STRDATA &= dbac.fn_concat("Percent", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, DvTax(i)("%"), 1)
            '        STRDATA &= dbac.fn_concat("Value", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, DvTax(i)("Ass.Value"), 1)
            '        STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, DvTax(i)("Amount"), 0)
            '        ardata.Add(STRDATA)
            '        arsql.Add("SP_00420_IU_txPurchaseReturn_Tax")
            '    Next
            'End If
            If DRTax.Length > 0 Then
                For i = 0 To DRTax.Length - 1
                    STRDATA = dbac.fn_concat("PurchaseReturnTaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, DRTax(i)("PurchaseReturnTaxID"), 1)
                    STRDATA &= PRID(0) & "~"
                    STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, DRTax(i)("TaxID"), 1)
                    STRDATA &= dbac.fn_concat("Percent", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, DRTax(i)("%"), 1)
                    STRDATA &= dbac.fn_concat("Value", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, DRTax(i)("Ass.Value"), 1)
                    STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, DRTax(i)("Amount"), 1)
                    STRDATA &= dbac.fn_concat("TaxTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, DRTax(i)("TaxTypeID"), 1)
                    If intAgainst = 2 Then
                        STRDATA &= dbac.fn_concat("ClassificationID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, DRTax(i)("ClassificationID"), 0)
                    Else
                        STRDATA &= dbac.fn_concat("ClassificationID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)
                    End If
                    ardata.Add(STRDATA)
                    arsql.Add("SP_00420_IU_txPurchaseReturn_Tax")
                    ' strResult = dbac.fn_sp_ExecuteScalar("SP_00420_IU_txPurchaseReturn_Tax", STRDATA)
                Next
            End If

            'Dim strResult As String = ""
            'Dim strVoucherID As String = dbac.fn_StrRetVal(strparam, "PurchaseReturnID")
            'FA_Voucher
            STRDATA = dbac.fn_concat("PurchaseReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 0)
            'ardata.Add(STRDATA)
            'arsql.Add("SP_01404_RaiseFA_PurchaseReturn")
            strResult = dbac.fn_sp_ExecuteScalar("SP_01404_RaiseFA_PurchaseReturn", STRDATA)

            'If (arsql.Count >= 1) Then
            '    strResult = dbac.fn_sp_Execute(arsql, ardata)
            'End If

            strretval = dbac.fn_InsMasDet_RetAutos11MDD_Session(arsql, arsqlDET, ardata, ardataDET, "PurchaseReturn", dtSnoSummary)
            If strretval.Contains("Already Exists") Then
                dbac.RollbackDBTransaction()
                Return strretval
            End If
            Dim strTraIDNOSplit() As String = strretval.Split(":")
            intPurRetID = strTraIDNOSplit(0)

            'If (strResult.Trim <> "-1" Or strResult.Trim <> "-100") And strResult = "1" Then
            If intPurRetID >= 1 Then
                Dim strTraID As String = dbac.fn_StrRetVal(strparam, "PurchaseReturnID")
                dbac.CommitDBTransaction()
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.PURCHASERETURN, strTraID, qtysplit(2), 2) ' qtysplit(2) is voucherNO
                sb_SessClear()
                strResult = 1
            End If
            Return strResult
        Catch ex As Exception
            dbac.RollbackDBTransaction()
            If ex.Message.Contains("Already Exists") Then
                Return ex.Message
            Else
                Return "-1"
            End If
        End Try
        Return ""
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        'sb_SessClear()
        Return ""
    End Function

    Sub sb_SessClear()
        Try
            HttpContext.Current.Session("SessPurRetID" & "_" & Guidid) = Nothing
            HttpContext.Current.Session("PurRtn_OthChargeID" & "_" & Guidid) = Nothing
            'HttpContext.Current.Session("PurchaseReturnflag") = Nothing
            If Not (Session("SessPurRet" & "_" & Guidid) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessPurRet" & "_" & Guidid), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessPurRet" & "_" & Guidid) = dt
            End If
            If Not (Session("PurRtn_OthCharge" & "_" & Guidid) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("PurRtn_OthCharge" & "_" & Guidid), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("PurRtn_OthCharge" & "_" & Guidid) = dt
            End If
            If Not (Session("PurReturnTax" & "_" & Guidid) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("PurReturnTax" & "_" & Guidid), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("PurReturnTax" & "_" & Guidid) = dt
            End If
            'HttpContext.Current.Session("DT_SalesPurRetSerialNoID") = Nothing
            HttpContext.Current.Session("DT_PurReturnSerialNoID" & "_" & Guidid) = Nothing
            If Not (Session("DT_PurRetSerialNo" & "_" & Guidid) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("DT_PurRetSerialNo" & "_" & Guidid), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("DT_PurRetSerialNo" & "_" & Guidid) = dt
            End If
            If Not (Session("DT_PurRetSNoSummary" & "_" & Guidid) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("DT_PurRetSNoSummary" & "_" & Guidid), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("DT_PurRetSNoSummary" & "_" & Guidid) = dt
            End If
        Catch ex As Exception
            Return
        End Try
    End Sub

    <WebMethod(EnableSession:=True)> _
Public Function fn_GetReceiptData(ByVal strparam As String) As String
        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim retstring As String = ""
            Dim strItem As String = ""
            Dim intitemid, intRateType, intRepDetid As Integer
            ds = dbac.fn_sp_DataSetTblNm("sp_00416_S_PurReceiptItemsDet", strparam, "REPTDetail")
            Dim strName As String
            'Dim intuomid As Integer
            'Dim intBaseUomId As Integer
            Dim intuomid, intBaseUomId As String
            Dim dblUOMScale, dblBaseScal, dblrate, dblBaseRate As Double
            Dim struom, strBaseUom, strtax, strRefNo, strHsn As String
            Dim intpoid, inttaxid, intpurOrderid, intpodetailid, IntHsnID, IntClassificationID As Integer
            Dim intqty, intBaseQty, dblRetQty, intEnterableQty, dblTaxPercent As Double
            Dim Rate As Double = 0
            Dim dblamount As Double = 0
            Dim intReceiptdetailid As String
            Dim intPacking As Integer
            Dim intSerialNoType As Integer
            Dim strSerialNoName As String = ""

            If Not ds Is Nothing Then
                If (ds.Tables("REPTDetail").Rows.Count > 0) Then
                    strName = RepNull(ds.Tables("REPTDetail").Rows(0)("partnumber"))
                    strItem = RepNull(ds.Tables("REPTDetail").Rows(0)("Name"))
                    intitemid = RepNull(ds.Tables("REPTDetail").Rows(0)("itemid"))
                    dblrate = RepNull(ds.Tables("REPTDetail").Rows(0)("rate"))

                    struom = RepNull(ds.Tables("REPTDetail").Rows(0)("UOM"))
                    intuomid = RepNull(ds.Tables("REPTDetail").Rows(0)("UomId"))

                    intBaseUomId = RepNull(ds.Tables("REPTDetail").Rows(0)("BaseUomId"))
                    strBaseUom = RepNull(ds.Tables("REPTDetail").Rows(0)("BaseUOM"))

                    dblBaseRate = RepNull(ds.Tables("REPTDetail").Rows(0)("BaseRate"))
                    intBaseQty = RepNull(ds.Tables("REPTDetail").Rows(0)("BaseQty"))

                    intqty = RepNull(ds.Tables("REPTDetail").Rows(0)("Quantity"))
                    dblRetQty = RepNull(ds.Tables("REPTDetail").Rows(0)("BaseQty"))

                    dblTaxPercent = RepNull(ds.Tables("REPTDetail").Rows(0)("TaxPercent"))
                    '  strtax = RepNull(ds.Tables("REPTDetail").Rows(0)("Tax"))
                    inttaxid = RepNull(ds.Tables("REPTDetail").Rows(0)("TaxID"))
                    strHsn = RepNull(ds.Tables("REPTDetail").Rows(0)("Commoditycode"))
                    '  strtax = RepNull(ds.Tables("REPTDetail").Rows(0)("Tax"))
                    IntHsnID = RepNull(ds.Tables("REPTDetail").Rows(0)("CommodityID"))
                    intpoid = RepNull(ds.Tables("REPTDetail").Rows(0)("ReceiptID"))
                    dblUOMScale = RepNull(ds.Tables("REPTDetail").Rows(0)("Uomscale"))
                    dblBaseScal = RepNull(ds.Tables("REPTDetail").Rows(0)("Baseuomscale"))

                    '     intReceiptdetailid = RepNull(ds.Tables("REPTDetail").Rows(0)("receiptdetailid"))
                    intReceiptdetailid = RepNull(ds.Tables("REPTDetail").Rows(0)("PurchaseReceiptid"))
                    dblamount = RepNull(ds.Tables("REPTDetail").Rows(0)("rate")) * RepNull(ds.Tables("REPTDetail").Rows(0)("Quantity"))
                    intRateType = RepNull(ds.Tables("REPTDetail").Rows(0)("RateType"))
                    intRepDetid = RepNull(ds.Tables("REPTDetail").Rows(0)("PurchaseReceiptDetailID"))
                    intpurOrderid = RepNull(ds.Tables("REPTDetail").Rows(0)("POID"))
                    strRefNo = RepNull(ds.Tables("REPTDetail").Rows(0)("RefNo"))
                    ' intpodetailid = RepNull(ds.Tables("REPTDetail").Rows(0)("PODetailID"))

                    intPacking = RepNull(ds.Tables("REPTDetail").Rows(0)("Packing"))
                    intSerialNoType = RepNull(ds.Tables("REPTDetail").Rows(0)("SerialNoType"))
                    strSerialNoName = RepNull(ds.Tables("REPTDetail").Rows(0)("SerialNoName"))
                    IntClassificationID = RepNull(ds.Tables("REPTDetail").Rows(0)("ClassificationID"))
                End If
            End If
            retstring = strName & "^" & _
                        strItem & "^" & _
                        intitemid & "^" & _
                        dblrate & "^" & _
                        inttaxid & "^" & _
                        struom & "^" & _
                        intuomid & "^" & _
                        intqty & "^" & _
                        dblTaxPercent & "^" & _
                        strtax & "^" & _
                        intpoid & "^" & _
                        dblUOMScale & "^" & _
                        intRateType & "^" & _
                        dblamount & "^" & _
                        intReceiptdetailid & "^" & _
                        intRepDetid & "^" & _
                        intpurOrderid & "^" & _
                        intBaseUomId & "^" & _
                        strBaseUom & "^" & _
                        intBaseQty & "^" & _
                        dblBaseRate & "^" & _
                        dblBaseScal & "^" & _
                        dblRetQty & "^" & _
                        strRefNo & "^" & _
                        intPacking & "^" & _
                        intSerialNoType & "^" & _
                        strSerialNoName & "^" & _
                        IntHsnID & "^" & _
                        strHsn & "^" & _
                        IntClassificationID
            Return retstring
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fn_GetDCBillData(ByVal strparam As String) As String
        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim retstring As String = ""
            Dim strItem As String = ""
            Dim intitemid, intRateType As Integer
            ds = dbac.fn_sp_DataSetTblNm("sp_00419_S_PurBillItemsDet", strparam, "REPTDetail")

            Dim strName, strRefNo As String
            Dim intuomid, intBaseUomId As Integer
            Dim dblUOMScale, dblrate, dblBaseRate, dblBaseScale As Double
            Dim struom, strBaseUom, strtax, strHsn As String
            Dim intpoid, inttaxid, intpurOrderid, IntHsnID, IntClassificationID As Integer
            Dim intqty, intBaseQty, intEnterableQty, dblTaxPercent, dblRetQty As Double
            Dim Rate As Double = 0
            Dim dblamount As Double = 0
            Dim intRepDetid As Integer
            Dim intReceiptdetailid As String
            Dim intPacking As Integer
            Dim intSerialNoType As Integer
            Dim strSerialNoName As String = ""
            If Not ds Is Nothing Then
                If (ds.Tables("REPTDetail").Rows.Count > 0) Then
                    strName = RepNull(ds.Tables("REPTDetail").Rows(0)("partnumber"))
                    strItem = RepNull(ds.Tables("REPTDetail").Rows(0)("Name"))
                    intitemid = RepNull(ds.Tables("REPTDetail").Rows(0)("itemid"))
                    dblrate = RepNull(ds.Tables("REPTDetail").Rows(0)("rate"))

                    struom = RepNull(ds.Tables("REPTDetail").Rows(0)("uom"))
                    intuomid = RepNull(ds.Tables("REPTDetail").Rows(0)("uomid"))
                    strBaseUom = RepNull(ds.Tables("REPTDetail").Rows(0)("BaseUom"))
                    intBaseUomId = RepNull(ds.Tables("REPTDetail").Rows(0)("BaseUomId"))
                    dblRetQty = RepNull(ds.Tables("REPTDetail").Rows(0)("BaseQty"))

                    'If ds.Tables("REPTDetail").Rows(0)("QtyReturned") = 0 Then
                    dblBaseRate = RepNull(ds.Tables("REPTDetail").Rows(0)("BaseRate"))
                    intBaseQty = RepNull(ds.Tables("REPTDetail").Rows(0)("BaseQty"))
                    'Else
                    '    dblBaseRate = 0
                    '    intBaseQty = 0
                    'End If

                    intqty = RepNull(ds.Tables("REPTDetail").Rows(0)("Quantity"))
                    dblTaxPercent = RepNull(ds.Tables("REPTDetail").Rows(0)("TaxPercent"))
                    '  strtax = RepNull(ds.Tables("REPTDetail").Rows(0)("Tax"))
                    inttaxid = RepNull(ds.Tables("REPTDetail").Rows(0)("TaxID"))
                    intpoid = RepNull(ds.Tables("REPTDetail").Rows(0)("ReceiptID"))
                    dblUOMScale = RepNull(ds.Tables("REPTDetail").Rows(0)("Uomscale"))
                    dblBaseScale = RepNull(ds.Tables("REPTDetail").Rows(0)("Baseuomscale"))

                    dblamount = RepNull(ds.Tables("REPTDetail").Rows(0)("rate")) * RepNull(ds.Tables("REPTDetail").Rows(0)("Quantity"))
                    intRateType = RepNull(ds.Tables("REPTDetail").Rows(0)("RateType"))
                    intReceiptdetailid = RepNull(ds.Tables("REPTDetail").Rows(0)("ReceiptID"))
                    intRepDetid = RepNull(ds.Tables("REPTDetail").Rows(0)("PurchaseReceiptDetailID"))
                    intpurOrderid = RepNull(ds.Tables("REPTDetail").Rows(0)("POID"))
                    strRefNo = RepNull(ds.Tables("REPTDetail").Rows(0)("RefNo"))
                    'intpodetailid = RepNull(ds.Tables("REPTDetail").Rows(0)("PODetailID"))
                    intPacking = RepNull(ds.Tables("REPTDetail").Rows(0)("Packing"))
                    intSerialNoType = RepNull(ds.Tables("REPTDetail").Rows(0)("SerialNoType"))
                    strSerialNoName = RepNull(ds.Tables("REPTDetail").Rows(0)("SerialNoName"))
                    strHsn = RepNull(ds.Tables("REPTDetail").Rows(0)("Commoditycode"))
                    '  strtax = RepNull(ds.Tables("REPTDetail").Rows(0)("Tax"))
                    IntHsnID = RepNull(ds.Tables("REPTDetail").Rows(0)("CommodityID"))
                    IntClassificationID = RepNull(ds.Tables("REPTDetail").Rows(0)("ClassificationID"))
                End If
            End If
            retstring = strName & "^" & _
                        strItem & "^" & _
                        intitemid & "^" & _
                        dblrate & "^" & _
                        inttaxid & "^" & _
                        struom & "^" & _
                        intuomid & "^" & _
                        intqty & "^" & _
                        dblTaxPercent & "^" & _
                        strtax & "^" & _
                        intpoid & "^" & _
                        dblUOMScale & "^" & _
                        intRateType & "^" & _
                        dblamount & "^" & _
                        intReceiptdetailid & "^" & _
                        intRepDetid & "^" & _
                        intpurOrderid & "^" & _
                        dblBaseRate & "^" & _
                        strBaseUom & "^" & _
                        intBaseUomId & "^" & _
                        intBaseQty & "^" & _
                        dblBaseScale & "^" & _
                        dblRetQty & "^" & _
                        strRefNo & "^" & _
                        intPacking & "^" & _
                        intSerialNoType & "^" & _
                        strSerialNoName & "^" & _
                        IntHsnID & "^" & _
                        strHsn & "^" & _
                        IntClassificationID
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
    Public Function fnGetPurchaseReturnList(ByVal searchtext As String, ByVal supplierid As Integer, ByVal hidid As Integer, ByVal cboagainst As Integer, ByVal strDate As String) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            Dim cv As New ConvertDtToStr
            Dim strparam As String
            Dim ret As String = ""
            If cboagainst = 2 Then
                strparam = dbac.fn_concat("NO", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 1)
                strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                strparam &= dbac.fn_concat("CurrentYR", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                strparam &= dbac.fn_concat("Supplierid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, supplierid, 1)
                strparam &= dbac.fn_concat("PurchaseReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidid, 1)
                strparam &= dbac.fn_concat("VDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strDate, 0)
                astrSql.Add("sp_00422_S_ReceiptNo")
                astrtblnm.Add("AG")
                astrData.Add(strparam)
                ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
                If Not ds Is Nothing Then
                    ret = cv.ConvertDtToStr(ds.Tables("AG"), "No", "PurchaseReceiptID")
                    If ret = "" Then
                        ret = "This Number is Not belong to this Supplier"
                    End If
                End If
            Else
                strparam = dbac.fn_concat("NO", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 1)
                strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                strparam &= dbac.fn_concat("CurrentYR", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                strparam &= dbac.fn_concat("Supplierid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, supplierid, 1)
                strparam &= dbac.fn_concat("PurchaseReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidid, 1)
                strparam &= dbac.fn_concat("VDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strDate, 0)
                astrSql.Add("sp_00423_S_DCBillNo")
                astrtblnm.Add("AG")
                astrData.Add(strparam)
                ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
                If Not ds Is Nothing Then
                    ret = cv.ConvertDtToStr(ds.Tables("AG"), "No", "DCPurchaseBillID")
                    If ret = "" Then
                        ret = "This Number is Not belong to this Supplier"
                    End If
                End If
            End If
            Return ret
        Catch ex As Exception
            Return "This Number is Not belong to this Supplier"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
     Public Function fnGetPartNumberList(ByVal searchtext As String, ByVal no As String, ByVal supplierid As Integer, ByVal hidid As Integer, ByVal cboagainst As Integer) As String
        Dim ds As New DataSet
        Dim strparam As String
        Dim strsplit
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
        strparam &= dbac.fn_concat("PurchaseReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidid, 1)
        strparam &= dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 0)
        If cboagainst = 2 Then
            ds = dbac.fn_sp_DataSetTblNm("sp_00422_S_PurReceiptItems", strparam, "AG")
            If Not ds Is Nothing Then
                ret = cv.ConvertDtToStr(ds.Tables("AG"), "PartNumber", "PurchaseReceiptDetailID")
            End If
        ElseIf cboagainst = 1 Then
            ds = dbac.fn_sp_DataSetTblNm("sp_00423_S_PurBillItems", strparam, "AG")
            If Not ds Is Nothing Then
                ret = cv.ConvertDtToStr(ds.Tables("AG"), "PartNumber", "DCPurchaseBillDetailID")
            End If
        End If
        Return ret
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnGetItemList(ByVal searchtext As String, ByVal no As String, ByVal supplierid As Integer, ByVal hidid As Integer, ByVal cboagainst As Integer) As String
        Dim ds As New DataSet
        Dim strparam As String
        Dim strsplit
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
        strparam &= dbac.fn_concat("PurchaseReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidid, 1)
        strparam &= dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 0)
        If cboagainst = 2 Then
            ds = dbac.fn_sp_DataSetTblNm("SP_00534_S_PurReceiptItemList", strparam, "AG")
            If Not ds Is Nothing Then
                ret = cv.ConvertDtToStr(ds.Tables("AG"), "ItemName", "PurchaseReceiptDetailID")
            End If
        ElseIf cboagainst = 1 Then
            ds = dbac.fn_sp_DataSetTblNm("SP_00535_S_PurBillItemList", strparam, "AG")
            If Not ds Is Nothing Then
                ret = cv.ConvertDtToStr(ds.Tables("AG"), "ItemName", "DCPurchaseBillDetailID")
            End If
        End If
        Return ret
    End Function
    'GOVIND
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
        dt = CType(HttpContext.Current.Session("SessPurRet" & "_" & Guidid), DataTable)
        drRow = dbac.fn_UpdateDetail_Dt_DX(dt)
        If drRow.Length > 0 Then
            For intI As Integer = 0 To drRow.Length - 1
                strParams = dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strAsOnDate, 1)
                strParams &= dbac.fn_concat("FYear ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
                strParams &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drRow(intI)("ItemID"), 1)
                strParams &= dbac.fn_concat("skipROL", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1) 'skipROL = 1 -->Not To consider Re OrderLevel
                strParams &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                strParams &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.PURCHASERETURN, 0)

                arData.Add(strParams)
                arSQL.Add("SP_OL_00002_S_CheckStockAvail")
                arTblNm.Add("Stock" & CStr(intI))
            Next
            dsStock = dbac.fn_sp_DataSetTblNm(arSQL, arData, arTblNm)
            If Not dsStock Is Nothing Then
                For intLoop As Integer = 0 To drRow.Length - 1
                    If dsStock.Tables("Stock" & CStr(intLoop)).Rows.Count > 0 Then
                        If Val(drRow(intLoop)("BaseQty")) > dsStock.Tables("Stock" & CStr(intLoop)).Rows(0)("Stock") Then
                            'strErrMsg &= "NO - " & drRow(intLoop)("NO") & " - " & drRow(intLoop)("Item_DetailId") & " - Qty Should be < =" & dsStock.Tables("Stock" & CStr(intLoop)).Rows(0)("Stock") & "(Current Stock)" & Chr(13)
                            strErrMsg &= "NO - " & drRow(intLoop)("NO") & " - " & drRow(intLoop)("Item_DetailId") & " ' already referred in Online Sales, So Check your current branch stock" & Chr(13)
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

            Dim dtPurRet As DataTable
            dtPurRet = CType(HttpContext.Current.Session("SessPurRet" & "_" & Guidid), DataTable)
            Dim dtSerialnoSummary As DataTable = CType(HttpContext.Current.Session("DT_PurRetSNoSummary" & "_" & Guidid), System.Data.DataTable)
            'SerialNoType
            Dim drPurR() As DataRow
            drPurR = dtPurRet.Select("SerialNoType <>" & 0 & " AND ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
            For intIndexi = 0 To drPurR.Length - 1
                For intIndexj = 0 To dtSerialnoSummary.Rows.Count - 1
                    If CInt(drPurR(intIndexi)("ItemId")) = CInt(dtSerialnoSummary.Rows(intIndexj)("ItemId")) Then
                        bolSer = True
                        Exit For
                    End If
                Next
                If bolSer = False Then
                    If intAgainst = 1 Then
                        strErrMsg &= "This '" & drPurR(intIndexi)("Item_DetailId") & "' Item Should be Serial No " & Chr(13)
                    Else
                        strErrMsg &= "This " & drPurR(intIndexi)("NO") & "- '" & drPurR(intIndexi)("Item_DetailId") & "' Should be Serial No " & Chr(13)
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
   Public Function GetPurchaseSerialNoItems(ByVal searchtest As String, ByVal intSerialNoItemID As Integer, ByVal intSerialNoItemType As Integer, ByVal intStockPointID As Integer, ByVal intVoucherID As Integer, ByVal intVoucherDetailID As Integer, ByVal VoucherType As Integer) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        Dim strParam As String = ""
        strParam = dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
        strParam &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intSerialNoItemID, 1)
        strParam &= dbac.fn_concat("SerialNo_Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intSerialNoItemType, 1)
        strParam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
        strParam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intStockPointID, 1)
        strParam &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intVoucherID, 1)
        strParam &= dbac.fn_concat("VoucherDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intVoucherDetailID, 1)
        If VoucherType = 1 Then
            strParam &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.DCPURCHASE, 1)   REM PURCHASERECEIPT ModuleId used for Purchase Receipt SerialNos
        Else
            strParam &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.PURCHASERECEIPT, 1)   REM PURCHASERECEIPT ModuleId used for Purchase Receipt SerialNos
        End If
        strParam &= dbac.fn_concat("VoucherType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, VoucherType, 0)

        astrData.Add(strParam)
        'astrSql.Add("USP_S_10037_S_PurSerialNoList")
        astrSql.Add("USP_S_10061_S_PurReturnSerialNoList")
        astrtblnm.Add("SerialNo")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        If Not ds Is Nothing Then
            ret = cv.ConvertDtToStr(ds.Tables("SerialNo"), "SerialNo", "ItemID")
            Return ret
        Else
            Return ""
        End If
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
                End If
            End If

            retstring = StateID & "^" & GSTApplicable & "^" & intGSTScheme

            Return retstring

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    Protected Overrides Sub Finalize()
        MyBase.Finalize()
    End Sub
End Class
