Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class SalesReturnService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    Dim dbac As New DBAccess.DBAccess()
    Dim strResult As String = ""
    Dim StrError As String = ""
    Dim lngSearchList As New SearchList
    Dim Guidid As String = ""
    <WebMethod(EnableSession:=True)> _
Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Try

            If strparam = "" Then
                Return ""
            End If

            Dim dt As System.Data.DataTable
            Dim ds As New DataSet
            Dim STRDATA As String, ardata As New ArrayList
            Dim arsql As New ArrayList
            Dim dtother As System.Data.DataTable
            Dim dttax As System.Data.DataTable
            Dim j As Integer
            Dim totalqty As Double = 0
            Dim totalamt As Double = 0
            Dim amttax As Double = 0
            Dim totqty As Double = 0
            Dim taxper As Double = 0
            Dim grand As Double = 0
            Dim dbltottaxamt As Double = 0
            Dim dbltotothamt As Double = 0
            Dim dbltotalamt As Double = 0
            Dim dbltotgrandamt As Double = 0
            Dim dblamtother As Double = 0
            Dim dblamtitem As Double = 0
            Dim dblamttax As Double = 0
            Dim dbltotalItemAmount As Double
            Dim intj As Integer
            Dim i As Integer
            Dim strretval As String = ""
            Dim intCustomerID As Integer
            Dim strResult1 As String

            Dim strInvNo() As String = strparam.Split("^")
            strparam = strInvNo(0)
            Guidid = strInvNo(2)


            Dim dblTaxOtherCharge As Double
            Dim Dvaq() As Data.DataRow
            Dim dblOtherTaxValue As Double

            Dim intGSTBillType As Integer
            Dim subtot As Decimal

            intGSTBillType = dbac.fn_StrRetVal(strparam, "GStBillType")

            dt = CType(HttpContext.Current.Session("SessSalesRet" & "_" & Guidid), System.Data.DataTable)
            dtother = CType(HttpContext.Current.Session("SalReturnOthCharge" & "_" & Guidid), System.Data.DataTable)
            dttax = CType(HttpContext.Current.Session("SalReturnTax" & "_" & Guidid), System.Data.DataTable)
            Dim SRID = Split(strparam, "~")
            Dim strerrmsg As String = ""
            Dim strsplit() As String
            Dim retunno, rtnno
            Dim stockvalue
            Dim stock
            retunno = SRID(0)
            rtnno = Split(retunno, "$")
            strerrmsg = ""

            stockvalue = SRID(16)
            stock = Split(stockvalue, "$")
            Dim strDate As String = dbac.fn_StrRetVal(strparam, "Date")

            Dim hidDate As Date = dbac.fn_StrRetVal(strparam, "Date")
            Dim ChkDateResult As String = CheckDateBeforeInsertUpdate(strInvNo(1), hidDate)
            If ChkDateResult <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESRETURN, "", "", 1, ChkDateResult)
                Return ChkDateResult
            End If

            Dim intStockPointID As Integer = stock(2)
            Dim ChkResult As String = CheckQtyBeforeInsertUpdate(0, stock(2), strDate)

            If ChkResult <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESRETURN, "", "", 1, ChkResult)
                Return ChkResult
            End If

            Dim strsaleid() As String = Split(SRID(8), "$")
            Dim Dv_base, dv_sub As Data.DataView
            Dim srparam1 As String
            Dv_base = dt.DefaultView
            If Not ds Is Nothing Then
                Dim IntItemcount As Int16 = 0
                For i = 0 To Dv_base.Count - 1
                    ' ''Dim strdata1 As String = Dv_base(i)("InvItem_InvDetailId_id")
                    ' ''strsplit = strdata1.Split(":")
                    ' ''srparam1 = dbac.fn_concat("Saleid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv_base(i)("InvItem_InvDetailId_id1"), 1)
                    srparam1 = dbac.fn_concat("Saleid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv_base(i)("Saleid"), 1)
                    srparam1 &= dbac.fn_concat("SaleReturnid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, rtnno(2), 0)
                    ds = dbac.fn_sp_DataSet("sp_00475_s_InvItem_RtnQty", srparam1)
                    dv_sub = ds.Tables(0).DefaultView
                    dv_sub.RowFilter = "ItemID=" & Dv_base(i)("ItemId")
                    If dv_sub.Count > 0 Then
                        If CDbl(dv_sub(0)("ReturnableQty")) < CDbl(Dv_base(i)("Qty")) Then
                            strerrmsg &= Dv_base(i)("PartNumber") & " Qty exceed returnable Qty (" & dv_sub(0)("ReturnableQty") & ")" & Chr(13)
                            IntItemcount = IntItemcount + 1
                        End If
                    End If
                Next
            End If
            If (strerrmsg.Length > 0) Then
                strerrmsg = strerrmsg.Substring(0, strerrmsg.Length - 1)
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESRETURN, "", "", 1, strerrmsg)
                Return strerrmsg
            End If

            For intj = 0 To dt.Rows.Count - 1
                totalqty += CDec(dt.Rows(intj)("Qty"))
                dbltotalamt += CDbl(dt.Rows(intj)("Amount"))
            Next
            Dim dvOther() As Data.DataRow
            dvOther = dbac.fn_UpdateDetail_Dt_X(dtother)
            'If (Not HttpContext.Current.Session("SalReturnOthCharge") Is Nothing) Then
            '    For intj = 0 To dvOther.Length - 1
            '        dbltotothamt += CDbl(dvOther(intj)("OtherAmount"))
            '    Next
            'End If
            'If (Not HttpContext.Current.Session("SalReturnTax") Is Nothing) Then
            '    For intj = 0 To dttax.Rows.Count - 1
            '        dbltottaxamt += dttax.Rows(intj)("Amount")
            '        dbltotalItemAmount += dttax.Rows(intj)("Ass.Value")
            '    Next
            'End If

            If (Not HttpContext.Current.Session("SalReturnOthCharge" & "_" & Guidid) Is Nothing) Then
                dvOther = dtother.Select("ICURRENT_AMD<>'X'")
                For intj = 0 To dvOther.Length - 1
                    Dim strTaxableID() As String = dvOther(intj)("OtherCharges_Id").ToString.Split("/")
                    If strTaxableID(1) = 1 Then
                        dblTaxOtherCharge += Format(CDbl(dvOther(intj)("OtherAmount")), "F")
                    End If
                    dbltotothamt += CDbl(dvOther(intj)("OtherAmount"))
                    'dbltotothamt += CDbl(dvaqoth(intj)("OtherAmount"))
                Next
            End If
            If (Not HttpContext.Current.Session("SalReturnTax" & "_" & Guidid) Is Nothing) Then
                Dvaq = dttax.Select("ICURRENT_AMD='I' OR ICURRENT_AMD='U'")
                For intj = 0 To Dvaq.Length - 1
                    If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                        dbltottaxamt += Dvaq(intj)("Amount")
                    Else
                        dbltottaxamt = 0
                    End If

                    If (Dvaq(intj)("TaxTypeID") <> 3) Then
                        totalamt += Dvaq(intj)("Ass.Value")
                    End If
                    'dbltotalItemAmount += dttax.Rows(intj)("Ass.Value")
                Next
            End If

            'SerialNo DataTable
            Dim dtSnoSummary As DataTable = CType(HttpContext.Current.Session("DT_SalesRetSNoSummary" & "_" & Guidid), DataTable)
            Dim drSno() As DataRow
            drSno = dbac.fn_UpdateDetail_Dt_DX(dtSnoSummary)
            Dim strErrMsgSerialNo As String = ""
            strErrMsgSerialNo = fnSerialNoHandling()
            If strErrMsgSerialNo <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESRETURN, "", "", 1, strErrMsgSerialNo)
                Return strErrMsgSerialNo
            End If

            'dbltotgrandamt = dbltotalamt + dbltotothamt + dbltottaxamt
            'dbltotgrandamt = dbltotalItemAmount + dbltotothamt + dbltottaxamt

            strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))

            strparam = strparam.Replace("totqty", totalqty)
            strparam = strparam.Replace("dbdt", DateTime.Now)
            strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))
            'strparam = strparam.Replace("totamt", dbltotalamt)
            If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                strparam = strparam.Replace("totamt", (totalamt - dblTaxOtherCharge))
            Else
                strparam = strparam.Replace("totamt", dbltotalamt)
            End If

            strparam = strparam.Replace("tottaxamt", dbltottaxamt)
            strparam = strparam.Replace("tototheramt", dbltotothamt)

            ' ''Dim strdbltotgrandamt As String = CStr(dbltotgrandamt)
            ' ''Dim strGrandTotalSplit() As String = strdbltotgrandamt.Split(".")
            ' ''If strGrandTotalSplit.Length > 1 Then
            ' ''    If CDbl(strGrandTotalSplit(1)) > 50 Then
            ' ''        strparam = strparam.Replace("grand", Math.Ceiling(dbltotgrandamt))
            ' ''    Else
            ' ''        strparam = strparam.Replace("grand", Math.Floor(dbltotgrandamt))
            ' ''    End If
            ' ''Else
            ' ''    strparam = strparam.Replace("grand", dbltotgrandamt)
            ' ''End If

            ' ''ardata.Add(strparam)
            ' ''arsql.Add("SP_00461_IU_tmSalesReturn")
            'If intGSTBillType = 1 Then
            '    dbltotgrandamt = Format(Math.Round(dbltotothamt, 2) + Math.Round(dbltottaxamt, 2) + Math.Round(totalamt, 2) - Math.Round(dblTaxOtherCharge, 2), "F")
            'Else
            '    dbltotgrandamt = Format(Math.Round(dbltotothamt, 2) + Math.Round(dbltottaxamt, 2) + Math.Round(dbltotalamt, 2), "F")
            'End If
            If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                strparam = dbac.fn_StrReplace(strparam, "SubTotalAmount", Format(Math.Round(dbltotothamt, 2) + Math.Round(dbltottaxamt, 2) + Math.Round(totalamt, 2) - Math.Round(dblTaxOtherCharge, 2), "F"))
                subtot = Format(Math.Round(dbltotothamt, 2) + Math.Round(dbltottaxamt, 2) + Math.Round(totalamt, 2) - Math.Round(dblTaxOtherCharge, 2), "F")
            Else
                strparam = dbac.fn_StrReplace(strparam, "SubTotalAmount", Format(Math.Round(dbltotothamt, 2) + Math.Round(dbltottaxamt, 2) + Math.Round(dbltotalamt, 2), "F"))
                subtot = Format(Math.Round(dbltotothamt, 2) + Math.Round(dbltottaxamt, 2) + Math.Round(dbltotalamt, 2), "F")
            End If

            Dim strTot As String = CStr(subtot)
            Dim strTotSplit() As String = strTot.Split(".")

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
            strparam = strparam.Replace("grand", GTAmount)

            If CDbl(Math.Round(subtot, 2)) <= 0 Then
                strretval = "Grand Total Amount should be greater than zero"
            End If

            If strretval <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESRETURN, "", "", 1, strretval)
                Return strretval
            End If

            Dim against = Split(strparam, "~")
            Dim agaval As String

            agaval = against(8)
            Dim Dv As New Data.DataView
            Dv = dt.DefaultView

            If totalqty <= 0 Then
                strretval = "Caution: It seems you have double clicked, here after kindly click once."
            End If
            If strretval <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESRETURN, "", "", 1, strretval)
                Return strretval
            End If

            intCustomerID = dbac.fn_StrRetVal(strparam, "CustomerID")
            Dim intType As Integer = dbac.fn_StrRetVal(strparam, "Type")

            dbac.OpenDatabase()
            dbac.BeginDBTransaction()
            Dim intSalRetID As Long
            Dim strSalRetNoID As String

            strResult1 = dbac.fn_sp_ExecuteScalar("SP_00461_IU_tmSalesReturn", strparam)

            Dim astrResult() As String = strResult1.Split(":")
            intSalRetID = Convert.ToInt16(astrResult(0))
            strSalRetNoID = Convert.ToInt16(astrResult(1))

            For i = 0 To dt.Rows.Count - 1
                ' ''Dim strdata1 As String = dt.Rows(i)("InvItem_InvDetailId_id")
                ' ''strsplit = strdata1.Split(":")
                If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                    dblamttax = ((dt.Rows(i)("Rate") * dt.Rows(i)("Qty")) / 100) * dt.Rows(i)("vatper")
                Else
                    dblamttax = 0
                End If
                dblamtother = 0
                dblamtitem = 0
                dblamtother = ((dt.Rows(i)("Amount") * dbltotothamt) / dbltotalamt)
                dblamtitem = ((dt.Rows(i)("Amount") + dblamtother) + dblamttax)
                STRDATA = dbac.fn_concat("SaleReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intSalRetID, 1)
                STRDATA &= dbac.fn_concat("SaleReturnDetailid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                STRDATA &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("SaleID"), 1)
                STRDATA &= dbac.fn_concat("SaleDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("SaleDetailID"), 1)
                STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("ItemId"), 1)
                STRDATA &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("Rate"), 1)
                STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("Qty"), 1)
                STRDATA &= dbac.fn_concat("Amount_Item", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("Amount"), 1)
                If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                    STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ((dt.Rows(i)("Rate") * dt.Rows(i)("Qty")) / 100) * dt.Rows(i)("vatper"), 1)
                Else
                    STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 1)
                End If
                STRDATA &= dbac.fn_concat("Amount_Other", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dblamtother, 1)
                STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dblamtitem, 1)
                STRDATA &= dbac.fn_concat("RateType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("RateType"), 1)
                STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("TaxID"), 1)
                STRDATA &= dbac.fn_concat("Packing", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("Packing"), 1)
                STRDATA &= dbac.fn_concat("CommodityID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("CommodityID"), 0)
                ' ''ardata.Add(STRDATA)
                ' ''arsql.Add("SP_00462_I_SalRetItemDet")

                strResult = dbac.fn_sp_ExecuteScalar("USP_S_10028_IU_SalRetItemDet", STRDATA)
                Dim intSalRetDetailID As Integer
                intSalRetDetailID = Val(strResult)
                Dim dQty As Double
                dQty = dt.Rows(i)("Qty")
                If Not HttpContext.Current.Session("DT_SalesRetSNoSummary" & "_" & Guidid) Is Nothing Then


                    Dim strDetData As String = ""
                    If drSno.Length > 0 Then
                        Dim dSerialQty As Double = 0
                        For intj = 0 To drSno.Length - 1
                            If dt.Rows(i)("SaleDetailID") = drSno(intj)("VoucherDetailID") And dt.Rows(i)("ItemId") = drSno(intj)("ItemID") Then
                                strDetData = dbac.fn_concat("VoucherSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(intj)("VoucherSerialID"), 1)
                                strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSalRetID, 1)
                                strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSalRetDetailID, 1)
                                strDetData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intj)("ItemID"), 1)
                                strDetData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drSno(intj)("SerialNo"), 1)
                                strDetData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("Quantity"), 1)
                                strDetData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.SALESRETURN, 1)
                                strDetData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                strDetData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intStockPointID, 0)
                                dSerialQty = dSerialQty + drSno(intj)("Quantity")
                                strResult = dbac.fn_sp_ExecuteScalar("USP_S_10027_IU_SalesRetSNo", strDetData)
                            End If
                        Next

                        If (dQty <> dSerialQty And Val(dt.Rows(i)("SerialNoType")) <> 3 And Val(dt.Rows(i)("SerialNoType")) <> 0) Then
                            strretval = "Serial No Qty does not match for " & CStr(dt.Rows(i)("PartNumber")) & "."
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESRETURN, "", "", 1, strretval)
                            dbac.RollbackDBTransaction()
                            Return strretval
                        End If
                    End If
                End If
            Next

            If (Not HttpContext.Current.Session("SalReturnOthCharge" & "_" & Guidid) Is Nothing) Then
                If dvOther.Length > 0 Then
                    For intj = 0 To dvOther.Length - 1
                        STRDATA = dbac.fn_concat("SaleReturnOtherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                        STRDATA &= dbac.fn_concat("SaleReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intSalRetID, 1)
                        Dim strOtherID() As String = dvOther(intj)("OtherCharges_Id").ToString.Split("/")
                        STRDATA &= dbac.fn_concat("OtherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strOtherID(0), 1)
                        STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dvOther(intj)("OtherAmount"), 1)
                        Dim strOtherTaxID() As String = dvOther(intj)("Tax_Id").ToString.Split("/")

                        If strOtherTaxID(0) <> "-1" Then
                            STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strOtherTaxID(0), 1)
                        Else
                            STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                        End If
                        dblOtherTaxValue = 0
                        If strOtherTaxID(0) <> "-1" Then
                            dblOtherTaxValue = Format((dvOther(intj)("OtherAmount") / 100) * dvOther(intj)("TaxPercent"), "F")
                        End If
                        If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                            STRDATA &= dbac.fn_concat("TaxAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dblOtherTaxValue, 0)
                        Else
                            STRDATA &= dbac.fn_concat("TaxAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 0)
                        End If

                        ' ''ardata.Add(STRDATA)
                        ' ''arsql.Add("SP_00463_IU_SalRetOtherCharge")
                        strResult = dbac.fn_sp_ExecuteScalar("SP_00463_IU_SalRetOtherCharge", STRDATA)
                    Next
                End If
            End If

            If Not dttax Is Nothing Then
                If dttax.Rows.Count > 0 Then
                    For i = 0 To dttax.Rows.Count - 1
                        STRDATA = dbac.fn_concat("SaleReturnTaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                        STRDATA &= dbac.fn_concat("SaleReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intSalRetID, 1)
                        STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dttax.Rows(i)("TaxID"), 1)
                        STRDATA &= dbac.fn_concat("Percent", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dttax.Rows(i)("%"), 1)
                        STRDATA &= dbac.fn_concat("Value", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dttax.Rows(i)("Ass.Value"), 1)
                        STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, (dttax.Rows(i)("Amount")), 1)
                        STRDATA &= dbac.fn_concat("TaxTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dttax.Rows(i)("TaxTypeID"), 0)
                        ' ''ardata.Add(STRDATA)
                        ' ''arsql.Add("SP_00464_IU_txSalesReturn_Tax")
                        strResult = dbac.fn_sp_ExecuteScalar("SP_00464_IU_txSalesReturn_Tax", STRDATA)
                    Next
                End If
            End If
            'Nathan 07-Apr-2014
            ' '' ''FA_Voucher
            '' ''STRDATA = dbac.fn_concat("SaleReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSalRetID, 0)
            ' '' '' ''ardata.Add(STRDATA)
            ' '' '' ''arsql.Add("SP_01405_RaiseFA_SaleReturn")
            '' ''strResult = dbac.fn_sp_ExecuteScalar("SP_01405_RaiseFA_SaleReturn", STRDATA)
            ' '' '' ''strResult = dbac.fn_InsMasDet_RetAutos(arsql, ardata)

            If intType = 1 Then
                'FA_Voucher
                STRDATA = dbac.fn_concat("SaleReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSalRetID, 0)
                'ardata.Add(STRDATA)
                'arsql.Add("SP_01405_RaiseFA_SaleReturn")
                strResult = dbac.fn_sp_ExecuteScalar("SP_01405_RaiseFA_SaleReturn", STRDATA)
            ElseIf intType = 2 Then
                'STRDATA = dbac.fn_concat("ReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                'STRDATA &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                'STRDATA &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                'STRDATA &= dbac.fn_concat("ReceiptType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 4, 1)
                'STRDATA &= dbac.fn_concat("AdjustmentTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                'STRDATA &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDtTime(Session("offset")), 1)
                'STRDATA &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intCustomerID, 1)
                'STRDATA &= dbac.fn_concat("Mode", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 1)
                'STRDATA &= dbac.fn_concat("ChequeNumber", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                'STRDATA &= dbac.fn_concat("ChequeDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
                'STRDATA &= dbac.fn_concat("ChequeBank", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                'STRDATA &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                'STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dbltotgrandamt, 1)
                'STRDATA &= dbac.fn_concat("OpeningAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 1)
                'STRDATA &= dbac.fn_concat("Against", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 1)
                'STRDATA &= dbac.fn_concat("AdjustedAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 1)
                'STRDATA &= dbac.fn_concat("UnAdjustedAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dbltotgrandamt, 1)
                'STRDATA &= dbac.fn_concat("Remarks", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                'STRDATA &= dbac.fn_concat("InitialAs_Advance", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, False, 1)
                'STRDATA &= dbac.fn_concat("ReceivedBy", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                'STRDATA &= dbac.fn_concat("InchargeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 1)
                'STRDATA &= dbac.fn_concat("FromReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                'STRDATA &= dbac.fn_concat("OnBeHalfAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 1)
                'STRDATA &= dbac.fn_concat("PreParedBy", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 1)
                'STRDATA &= dbac.fn_concat("SaleReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSalRetID, 1)
                'STRDATA &= dbac.fn_concat("CreatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDtTime(Session("offset")), 1)
                'STRDATA &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)

                STRDATA = dbac.fn_concat("SaleReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSalRetID, 0)
                strResult = dbac.fn_sp_ExecuteScalar("SP_01094_IU_Receipts_SaleReturns", STRDATA)

                Dim astrReceiptResult() As String = strResult.Split(":")


                'FA_Voucher
                ''STRDATA = dbac.fn_concat("ReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, astrReceiptResult(0), 0)
                ''strResult = dbac.fn_sp_ExecuteScalar("SP_01407_RaiseFA_Receipt", STRDATA)
                STRDATA = dbac.fn_concat("SaleReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSalRetID, 0)
                strResult = dbac.fn_sp_ExecuteScalar("SP_01405_RaiseFA_SaleReturn", STRDATA)
            End If


            'Nathan 07-Apr-2014

            If strResult1.IndexOf(":") >= 1 Then
                dbac.CommitDBTransaction()
                Dim strTraIDNOSplit() As String = strResult1.Split(":")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.SALESRETURN, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
                sb_SessClear()
            Else
                dbac.RollbackDBTransaction()
                Return strResult1
            End If
            Return strResult1
        Catch ex As Exception
            dbac.RollbackDBTransaction()
            Return ex.Message
            'If ex.Message = "-100" Then
            '    Return ex.Message
            'Else
            '    Return "-1"
            'End If
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Dim ds As New DataSet
        Dim dt As System.Data.DataTable
        Dim dtother As System.Data.DataTable
        Dim STRDATA As String, ardata As New ArrayList
        Dim arsql As New ArrayList
        Dim arTabNam As New ArrayList
        Try

            If strparam = "" Then
                Return ""
            End If

            Dim strretval As String = ""
            Dim j As Integer
            Dim totalqty As Double = 0
            Dim totalamt As Double = 0
            Dim amttax As Double = 0
            Dim taxper As Double = 0

            Dim totqty As Double = 0
            Dim grand As Double = 0
            Dim dbltottaxamt As Double = 0
            Dim dbltotothamt As Double = 0
            Dim dbltotalamt As Double = 0
            Dim dbltotgrandamt As Double = 0
            Dim dblamtother As Double = 0
            Dim dblamtitem As Double = 0
            Dim dblamttax As Double = 0
            Dim dbltotalItemAmount As Double
            Dim DvTax As Data.DataView
            Dim intj As Integer
            Dim i As Integer
            Dim totothamt As Double

            Dim strparamdel As String
            Dim inti As Int16
            Dim strsplit As String()

            Dim dblNonTaxabletotothamt As Double
            Dim dblTaxOtherCharge As Double
            Dim dblOtherTaxValue As Double

            Dim intGSTBillType As Integer           
            Dim subtot As Decimal
            Dim intCustomerID As Integer
            Dim strResult1 As String = ""
            Dim gID() As String
            gID = strparam.Split("^")
            Guidid = gID(1)
            dt = CType(HttpContext.Current.Session("SessSalesRet" & "_" & Guidid), System.Data.DataTable)
            dtother = CType(HttpContext.Current.Session("SalReturnOthCharge" & "_" & Guidid), System.Data.DataTable)
            Dim dttax As Data.DataTable = CType(HttpContext.Current.Session("SalReturnTax" & "_" & Guidid), System.Data.DataTable)
            Dim strerrmsg As String = ""
            
            Dim strParamoldSP() As String
            strParamoldSP = strparam.Split("#")
            strparam = strParamoldSP(0)
            Dim SRID = Split(strparam, "~")
            Dim retunno, rtnno
            retunno = SRID(0)
            rtnno = Split(retunno, "$")
            strerrmsg = ""

            Dim strsaleid() As String = Split(SRID(8), "$")
            Dim strInvNo As String = strParamoldSP(3)
            Dim stockvalue
            Dim stock
            Dim strErrMsgSerialNo As String = ""

            stockvalue = SRID(16)
            stock = Split(stockvalue, "$")
            Dim intStockPointID As Integer = stock(2)
            Dim strDate As String = dbac.fn_StrRetVal(strparam, "Date")

            Dim hidDate As Date = dbac.fn_StrRetVal(strparam, "Date")

            intGSTBillType = dbac.fn_StrRetVal(strparam, "GStBillType")
            Dim strVoucherID As String = dbac.fn_StrRetVal(strparam, "SaleReturnID")
            Dim ChkDateResult As String = CheckDateBeforeInsertUpdate(strInvNo, hidDate)
            If ChkDateResult <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESRETURN, strVoucherID, strParamoldSP(2), 2, ChkDateResult)
                Return ChkDateResult
            End If

            'SerialNo DataTable
            Dim dtSnoSummary As DataTable = CType(HttpContext.Current.Session("DT_SalesRetSNoSummary" & "_" & Guidid), DataTable)
            Dim drSno() As DataRow
            drSno = dbac.fn_UpdateDetail_Dt_DX(dtSnoSummary)

            strErrMsgSerialNo = fnSerialNoHandling()

            'Govind 03-Jan-2011

            If HttpContext.Current.Session("IsOnlineSales") = 1 And Val(strVoucherID) > 0 Then
                Dim strRtn As String = fnNegativeStock_WithOLSOPendingQty(dbac.fn_LocalDt(HttpContext.Current.Session("offset")), Val(strVoucherID))
                If strRtn <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESRETURN, strVoucherID, strParamoldSP(2), 2, strRtn)
                    Return strRtn
                End If
            End If

            Dim ChkResult As String = CheckQtyBeforeInsertUpdate(rtnno(2), strParamoldSP(1), strDate)
            If ChkResult <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESRETURN, strVoucherID, strParamoldSP(2), 2, ChkResult)
                Return ChkResult
            End If

            'Item Wise
            ' ''Dim DSSno As New DataSet
            ' ''If (Not HttpContext.Current.Session("DT_SalesRetSNoSummary") Is Nothing) Then
            ' ''    Dim strErrorSoMsg As String = ""
            ' ''    Dim drSerialDelete() As DataRow
            ' ''    Dim dtSerialDelete As DataTable = CType(HttpContext.Current.Session("DT_SalesRetSNoSummary"), DataTable)
            ' ''    drSerialDelete = dtSerialDelete.Select("ICURRENT_AMD='D'")
            ' ''    For inti = 0 To drSerialDelete.Length - 1
            ' ''        strparamdel = dbac.fn_concat("SalRetSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSerialDelete(inti)("VoucherSerialID"), 0)
            ' ''        arsql.Add("SP_02510_S_PurReceiptSNo")
            ' ''        ardata.Add(strparamdel)
            ' ''        arTabNam.Add(CStr("serno" & inti))
            ' ''    Next
            ' ''    If arsql.Count > 0 Then
            ' ''        DSSno = dbac.fn_sp_DataSetTblNm(arsql, ardata, arTabNam)
            ' ''        If Not DSSno Is Nothing Then
            ' ''            inti = 0
            ' ''            For inti = 0 To DSSno.Tables(CStr("serno" & inti)).Rows.Count - 1
            ' ''                If CInt(DSSno.Tables(CStr("serno" & inti)).Rows(inti)("NextHSerialID")) > 0 Then
            ' ''                    strErrorSoMsg &= "This SerialNo " & DSSno.Tables(CStr("serno" & inti)).Rows(inti)("SerialNo") & " Refered" & Chr(13)
            ' ''                End If
            ' ''            Next
            ' ''        End If
            ' ''    End If
            ' ''    If strErrorSoMsg <> "" Then
            ' ''        Return strErrorSoMsg
            ' ''    End If

            ' ''End If
            'serialNo Handling Table Deletion

            Dim Dv_base, dv_sub As Data.DataView
            Dim srparam1 As String
            Dv_base = dt.DefaultView
            If Not ds Is Nothing Then
                Dim IntItemcount As Int16 = 0
                For i = 0 To Dv_base.Count - 1

                    srparam1 = dbac.fn_concat("Saleid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv_base(i)("SaleID"), 1)
                    srparam1 &= dbac.fn_concat("SaleReturnid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, rtnno(2), 0)

                    ds = dbac.fn_sp_DataSet("sp_00475_s_InvItem_RtnQty", srparam1)
                    dv_sub = ds.Tables(0).DefaultView
                    dv_sub.RowFilter = "ItemID=" & Dv_base(i)("ItemId")
                    If dv_sub.Count > 0 Then
                        If CDbl(dv_sub(0)("ReturnableQty")) < CDbl(Dv_base(i)("Qty")) Then
                            strerrmsg &= Dv_base(i)("PartNumber") & " Qty exceed returnable Qty (" & dv_sub(0)("ReturnableQty") & ")" & Chr(13)
                            IntItemcount = IntItemcount + 1
                        End If
                    End If
                Next
            End If
            If (strerrmsg.Length > 0) Then
                strerrmsg = strerrmsg.Substring(0, strerrmsg.Length - 1)
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESRETURN, strVoucherID, strParamoldSP(2), 2, strerrmsg)
                Return strerrmsg
            End If






            For intj = 0 To dt.Rows.Count - 1
                totalqty += CDec(dt.Rows(intj)("Qty"))
                dbltotalamt += CDbl(dt.Rows(intj)("Amount"))
            Next

            Dim DVother() As Data.DataRow
            DVother = dbac.fn_UpdateDetail_Dt_DX(dtother)

            'If (Not HttpContext.Current.Session("SalReturnOthCharge") Is Nothing) Then
            '    For intj = 0 To DVother.Length - 1
            '        dbltotothamt += CDbl(DVother(intj)("OtherAmount"))
            '    Next
            'End If

            If (Not HttpContext.Current.Session("SalReturnOthCharge" & "_" & Guidid) Is Nothing) Then
                For intj = 0 To DVother.Length - 1
                    If DVother(intj)("OtherAmount") <> 0 Then
                        dbltotothamt += CDbl(DVother(intj)("OtherAmount"))
                    End If
                    If CDbl(DVother(intj)("TaxPercent")) = "0" Or CDbl(DVother(intj)("TaxPercent")) = "0.00" Then
                        dblNonTaxabletotothamt += CDbl(DVother(intj)("OtherAmount"))
                    End If
                    If CDbl(DVother(intj)("TaxPercent")) <> "0" Or CDbl(DVother(intj)("TaxPercent")) <> "0.00" Then
                        dblTaxOtherCharge += CDbl(DVother(intj)("OtherAmount"))
                    End If
                Next
            End If

            Dim dvtaxd() As DataRow
            dvtaxd = dbac.fn_UpdateDetail_Dt_DX(dttax)

            If (Not HttpContext.Current.Session("SalReturnTax" & "_" & Guidid) Is Nothing) Then
                For intj = 0 To dvtaxd.Length - 1
                    If dvtaxd(intj)("TaxTypeID") <> 3 Then
                        dbltotalItemAmount += dvtaxd(intj)("Ass.Value")
                    End If
                    If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                        dbltottaxamt += dvtaxd(intj)("Amount")
                    Else
                        dbltottaxamt = 0
                    End If
                Next
            End If

            'dbltotgrandamt = dbltotalamt + dbltotothamt + dbltottaxamt
            If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                dbltotgrandamt = dbltotalItemAmount + dblNonTaxabletotothamt + dbltottaxamt
            Else
                dbltotgrandamt = dbltotalamt + dblNonTaxabletotothamt + dbltottaxamt + dblTaxOtherCharge
            End If

            strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))
            strparam = strparam.Replace("totqty", totalqty)
            strparam = strparam.Replace("dbdt", dbac.fn_LocalDtTime(Session("offset")))
            strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))
            'strparam = strparam.Replace("totamt", dbltotalamt)
            If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                strparam = strparam.Replace("totamt", dbltotalItemAmount - dblTaxOtherCharge)
            Else
                strparam = strparam.Replace("totamt", dbltotalamt)
            End If
            strparam = strparam.Replace("tottaxamt", dbltottaxamt)
            strparam = strparam.Replace("tototheramt", dbltotothamt)

            ' ''Dim strdbltotgrandamt As String = CStr(dbltotgrandamt)
            ' ''Dim strGrandTotalSplit() As String = strdbltotgrandamt.Split(".")
            ' ''If strGrandTotalSplit.Length > 1 Then
            ' ''    If CDbl(strGrandTotalSplit(1)) > 50 Then
            ' ''        strparam = strparam.Replace("grand", Math.Ceiling(dbltotgrandamt))
            ' ''    Else
            ' ''        strparam = strparam.Replace("grand", Math.Floor(dbltotgrandamt))
            ' ''    End If
            ' ''Else
            ' ''    strparam = strparam.Replace("grand", dbltotgrandamt)
            ' ''End If

            ' ''ardata.Add(strparam)
            ' ''arsql.Add("SP_00461_IU_tmSalesReturn")
            ' strparam = strparam.Replace("grand", dbltotgrandamt)
            If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                strparam = dbac.fn_StrReplace(strparam, "SubTotalAmount", Format(Math.Round(dbltotothamt, 2) + Math.Round(dbltottaxamt, 2) + Math.Round(dbltotalItemAmount, 2) - Math.Round(dblTaxOtherCharge, 2), "F"))
                subtot = Format(Math.Round(dbltotothamt, 2) + Math.Round(dbltottaxamt, 2) + Math.Round(dbltotalItemAmount, 2) - Math.Round(dblTaxOtherCharge, 2), "F")
            Else
                strparam = dbac.fn_StrReplace(strparam, "SubTotalAmount", Format(Math.Round(dbltotothamt, 2) + Math.Round(dbltottaxamt, 2) + Math.Round(dbltotalamt, 2), "F"))
                subtot = Format(Math.Round(dbltotothamt, 2) + Math.Round(dbltottaxamt, 2) + Math.Round(dbltotalamt, 2), "F")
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


            strparam = strparam.Replace("grand", GTAmount)

            If CDbl(Math.Round(subtot, 2)) <= 0 Then
                strretval = "Grand Total Amount should be greater than zero"
            End If

            If strretval <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESRETURN, strVoucherID, strParamoldSP(2), 2, strretval)
                Return strretval
            End If

            If totalqty <= 0 Then
                strretval = "Caution: It seems you have double clicked, here after kindly click once."
            End If
            If strretval <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESRETURN, strVoucherID, strParamoldSP(2), 2, strretval)
                Return strretval
            End If
            Dim dsBalAmt As New DataSet

            Dim IntSaleReturnID As Integer
            IntSaleReturnID = dbac.fn_StrRetVal(strparam, "SaleReturnID")
            Dim strBalAmtParam As String = ""
            strBalAmtParam = dbac.fn_concat("SaleReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, IntSaleReturnID, 0)
            dsBalAmt = dbac.fn_sp_DataSetTblNm("USP_0020019_s_SalesReturn_BalAmount", strBalAmtParam, "SalRetBalAmt")
            If Not dsBalAmt Is Nothing Then
                If dsBalAmt.Tables("SalRetBalAmt").Rows.Count > 0 Then
                    If CDbl(dbltotgrandamt) < CDbl(dsBalAmt.Tables("SalRetBalAmt").Rows(0)("BalAmount")) Then
                        StrError = "Cannot be Update this Voucher, already referred in FA - Amount( " & CDbl(dsBalAmt.Tables("SalRetBalAmt").Rows(0)("BalAmount")) & ")"
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESRETURN, strVoucherID, strParamoldSP(2), 2, StrError)
                        Return "Cannot be Update this Voucher, already referred in FA - Amount( " & CDbl(dsBalAmt.Tables("SalRetBalAmt").Rows(0)("BalAmount")) & ")"
                    End If
                End If
            End If


            intCustomerID = dbac.fn_StrRetVal(strparam, "CustomerID")
            Dim intType As Integer = dbac.fn_StrRetVal(strparam, "Type")


            strparam &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 1)
            strparam &= dbac.fn_concat("UpdatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDtTime(Session("offset")), 1)
            strparam &= dbac.fn_concat("Updated_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)

            dbac.OpenDatabase()
            dbac.BeginDBTransaction()

            strResult1 = dbac.fn_sp_ExecuteScalar("SP_00461_IU_tmSalesReturn", strparam)




            'serialNo Handling Table Deletion Item Qty Wise
            If (Not HttpContext.Current.Session("DT_SalesRetSerialNoID" & "_" & Guidid) Is Nothing) Then
                strparamdel = CType(HttpContext.Current.Session("DT_SalesRetSerialNoID" & "_" & Guidid), String)
                If strparamdel <> "" Then
                    strsplit = strparamdel.Split(",")
                    For inti = 0 To UBound(strsplit)
                        strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplit(inti), 1)
                        strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txSaleReturns_SerialNos", 0)
                        strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel)
                    Next
                End If
            End If


            If (Not HttpContext.Current.Session("DT_SalesRetSNoSummary" & "_" & Guidid) Is Nothing) Then
                Dim drSerialDelete() As DataRow
                Dim dtSerialDelete As DataTable = CType(HttpContext.Current.Session("DT_SalesRetSNoSummary" & "_" & Guidid), DataTable)
                drSerialDelete = dtSerialDelete.Select("ICURRENT_AMD='D'")
                For inti = 0 To drSerialDelete.Length - 1
                    strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSerialDelete(inti)("HSerialID"), 1)
                    strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txSaleReturns_SerialNos", 0)
                    strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel)
                Next
            End If


            If (Not HttpContext.Current.Session("SessSalesRetID" & "_" & Guidid) Is Nothing) Then
                strparamdel = CType(HttpContext.Current.Session("SessSalesRetID" & "_" & Guidid), String)
                If strparamdel.Trim <> "" Then
                    strsplit = strparamdel.Split(",")
                    For inti = 0 To UBound(strsplit)
                        strparamdel = dbac.fn_concat("SaleReturnDetailid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(inti), 0)
                        ' ''ardata.Add(strparamdel)
                        ' ''arsql.Add("SP_00468_D_txSalesReturns")
                        strResult = dbac.fn_sp_ExecuteScalar("SP_00468_D_txSalesReturns", strparamdel)
                    Next
                End If
            End If


            If (Not HttpContext.Current.Session("SalReturnOthChargeID" & "_" & Guidid) Is Nothing) Then
                strparamdel = CType(HttpContext.Current.Session("SalReturnOthChargeID" & "_" & Guidid), String)
                If strparamdel.Trim <> "" Then
                    strsplit = strparamdel.Split(",")
                    For inti = 0 To UBound(strsplit)
                        strparamdel = dbac.fn_concat("SaleReturnOtherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(inti), 0)
                        ' ''ardata.Add(strparamdel)
                        ' ''arsql.Add("SP_00467_D_SalRet_Other")
                        strResult = dbac.fn_sp_ExecuteScalar("SP_00467_D_SalRet_Other", strparamdel)
                    Next
                End If
            End If

            If intGSTBillType <> 1 And intGSTBillType <> 3 And intGSTBillType <> 5 Then
                strparamdel = dbac.fn_concat("SaleReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 0)
                strResult = dbac.fn_sp_ExecuteScalar("SP_20373_D_SalesReturnTax", strparamdel)
            End If

            Dim Dv As New Data.DataView
            Dv = dt.DefaultView
            Dim agaval As String
            Dim againstvalue
            agaval = SRID(8)
            againstvalue = Split(agaval, "$")


            For i = 0 To dt.Rows.Count - 1
                ' ''STRDATA = SRID(0)
                ' ''STRDATA &= "~"
                Math.Round(dbltotgrandamt, 2)

                ' ''dblamtother = ((dt.Rows(i)("Amount") * dbltotothamt) / dbltotalamt)
                ' ''dblamtitem = ((dt.Rows(i)("Amount") + dblamtother) + dblamttax)
                If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                    dblamttax = ((dt.Rows(i)("Rate") * dt.Rows(i)("Qty")) / 100) * dt.Rows(i)("vatper")
                Else
                    dblamttax = 0
                End If

                dblamtother = Math.Round(((dt.Rows(i)("Amount") * dbltotothamt) / dbltotalamt), 2)
                dblamtitem = Math.Round(((dt.Rows(i)("Amount") + dblamtother) + dblamttax), 2)

                STRDATA = dbac.fn_concat("SaleReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strVoucherID, 1)
                STRDATA &= dbac.fn_concat("SaleReturnDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("SalesRetDetailid"), 1)
                STRDATA &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("SaleID"), 1)
                STRDATA &= dbac.fn_concat("SaleDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("SaleDetailID"), 1)
                STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("ItemId"), 1)
                STRDATA &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("Rate"), 1)
                STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("Qty"), 1)
                STRDATA &= dbac.fn_concat("Amount_Item", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("Amount"), 1)
                If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                    STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ((dt.Rows(i)("Rate") * dt.Rows(i)("Qty")) / 100) * dt.Rows(i)("vatper"), 1)
                Else
                    STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 1)
                End If

                STRDATA &= dbac.fn_concat("Amount_Other", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dblamtother, 1)
                STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dblamtitem, 1)
                STRDATA &= dbac.fn_concat("RateType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("RateType"), 1)
                STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("TaxID"), 1)
                STRDATA &= dbac.fn_concat("Packing", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("Packing"), 1)
                STRDATA &= dbac.fn_concat("CommodityID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("CommodityID"), 0)
                ' ''ardata.Add(STRDATA)
                ' ''arsql.Add("SP_00466_U_SalRetItemDet")

                strResult = dbac.fn_sp_ExecuteScalar("USP_S_10028_IU_SalRetItemDet", STRDATA)
                If Not String.IsNullOrEmpty(strResult) Then
                    If strResult.Contains("Already Exists") Then
                        dbac.RollbackDBTransaction()
                        Return strResult
                    End If
                End If
                Dim dQty As Double
                dQty = dt.Rows(i)("Qty")

                Dim intSalRetDetailID As Integer
                intSalRetDetailID = Val(strResult)
                Dim strDetData As String = ""
                If Not HttpContext.Current.Session("DT_SalesRetSNoSummary" & "_" & Guidid) Is Nothing Then
                    If drSno.Length > 0 Then
                        Dim dSerialQty As Double = 0
                        For intj = 0 To drSno.Length - 1
                            If dt.Rows(i)("SaleDetailID") = drSno(intj)("VoucherDetailID") And dt.Rows(i)("ItemId") = drSno(intj)("ItemID") Then
                                strDetData = dbac.fn_concat("VoucherSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(intj)("VoucherSerialID"), 1)
                                strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                                strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSalRetDetailID, 1)
                                strDetData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intj)("ItemID"), 1)
                                strDetData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drSno(intj)("SerialNo"), 1)
                                strDetData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("Quantity"), 1)
                                strDetData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.SALESRETURN, 1)
                                strDetData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                strDetData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intStockPointID, 0)
                                dSerialQty = dSerialQty + drSno(intj)("Quantity")
                                strResult = dbac.fn_sp_ExecuteScalar("USP_S_10027_IU_SalesRetSNo", strDetData)
                                If Not String.IsNullOrEmpty(strResult) Then
                                    If strResult.Contains("Already Exists") Then
                                        dbac.RollbackDBTransaction()
                                        Return strResult
                                    End If
                                End If
                            End If
                        Next
                        If (dQty <> dSerialQty And Val(dt.Rows(i)("SerialNoType")) <> 3 And Val(dt.Rows(i)("SerialNoType")) <> 0) Then
                            strretval = "Serial No Qty does not match for " & CStr(dt.Rows(i)("PartNumber")) & "."
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESRETURN, strVoucherID, strParamoldSP(2), 2, strretval)
                            dbac.RollbackDBTransaction()
                            Return strretval
                        End If
                    End If
                End If

            Next

            DVother = dbac.fn_UpdateDetail_Dt_DX(dtother)

            If (Not HttpContext.Current.Session("SalReturnOthCharge" & "_" & Guidid) Is Nothing) Then
                For intj = 0 To DVother.Length - 1
                    totothamt += CDbl(DVother(intj)("OtherAmount"))
                Next
            End If


            If (Not HttpContext.Current.Session("SalReturnOthCharge" & "_" & Guidid) Is Nothing) Then
                For inti = 0 To DVother.Length - 1
                    STRDATA = dbac.fn_concat("SaleReturnOtherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, DVother(inti)("SaleReturnOtherID"), 1)
                    STRDATA &= SRID(0) & "~"
                    Dim strOtherID() As String = DVother(inti)("OtherCharges_Id").ToString.Split("/")
                    STRDATA &= dbac.fn_concat("OtherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strOtherID(0), 1)
                    STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DVother(inti)("OtherAmount"), 1)
                    Dim strOtherTaxID() As String = DVother(inti)("Tax_Id").ToString.Split("/")

                    If strOtherTaxID(0) <> "-1" Then
                        STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strOtherTaxID(0), 1)
                    Else
                        STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                    End If
                    dblOtherTaxValue = 0
                    If strOtherTaxID(0) <> "-1" Then
                        dblOtherTaxValue = Format((DVother(inti)("OtherAmount") / 100) * DVother(inti)("TaxPercent"), "F")
                    End If
                    If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                        STRDATA &= dbac.fn_concat("TaxValue", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dblOtherTaxValue, 0)
                    Else
                        STRDATA &= dbac.fn_concat("TaxValue", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 0)
                    End If

                    ' ''ardata.Add(STRDATA)
                    ' ''arsql.Add("SP_00463_IU_SalRetOtherCharge")
                    strResult = dbac.fn_sp_ExecuteScalar("SP_00463_IU_SalRetOtherCharge", STRDATA)
                    If Not String.IsNullOrEmpty(strResult) Then
                        If strResult.Contains("Already Exists") Then
                            dbac.RollbackDBTransaction()
                            Return strResult
                        End If
                    End If
                Next
            End If
            DvTax = dttax.DefaultView
            DvTax.RowFilter = "ICURRENT_AMD='D' AND SalesReturnTaxID<>0"
            If DvTax.Count > 0 Then
                For i = 0 To DvTax.Count - 1
                    STRDATA = dbac.fn_concat("SaleReturnTaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, DvTax(i)("SalesReturnTaxID"), 0)
                    ' ''ardata.Add(STRDATA)
                    ' ''arsql.Add("SP_00471_D_txsalesReturns_Tax")
                    strResult = dbac.fn_sp_ExecuteScalar("SP_00471_D_txsalesReturns_Tax", STRDATA)
                Next
            End If
            DvTax.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U'"


            If DvTax.Count > 0 Then
                For i = 0 To DvTax.Count - 1
                    STRDATA = dbac.fn_concat("SaleReturnTaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, DvTax(i)("SalesReturnTaxID"), 1)
                    STRDATA &= SRID(0) & "~"
                    STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, DvTax(i)("TaxID"), 1)
                    STRDATA &= dbac.fn_concat("Percent", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, DvTax(i)("%"), 1)
                    STRDATA &= dbac.fn_concat("Value", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, DvTax(i)("Ass.Value"), 1)
                    STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, DvTax(i)("Amount"), 1)
                    STRDATA &= dbac.fn_concat("TaxTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, DvTax(i)("TaxTypeID"), 0)
                    ' ''ardata.Add(STRDATA)
                    ' ''arsql.Add("SP_00464_IU_txSalesReturn_Tax")
                    strResult = dbac.fn_sp_ExecuteScalar("SP_00464_IU_txSalesReturn_Tax", STRDATA)
                Next
            End If

            '' ''FA_Voucher
            ' ''STRDATA = dbac.fn_concat("SaleReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 0)
            '' '' ''ardata.Add(STRDATA)
            '' '' ''arsql.Add("SP_01405_RaiseFA_SaleReturn")
            ' ''strResult = dbac.fn_sp_ExecuteScalar("SP_01405_RaiseFA_SaleReturn", STRDATA)

            '' ''strResult = dbac.fn_sp_Execute(arsql, ardata)


            If intType = 1 Then
                'FA_Voucher
                STRDATA = dbac.fn_concat("SaleReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 0)
                'ardata.Add(STRDATA)
                'arsql.Add("SP_01405_RaiseFA_SaleReturn")
                strResult = dbac.fn_sp_ExecuteScalar("SP_01405_RaiseFA_SaleReturn", STRDATA)
            ElseIf intType = 2 Then
                'STRDATA = dbac.fn_concat("ReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                'STRDATA &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                'STRDATA &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                'STRDATA &= dbac.fn_concat("ReceiptType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 4, 1)
                'STRDATA &= dbac.fn_concat("AdjustmentTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                'STRDATA &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDtTime(Session("offset")), 1)
                'STRDATA &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intCustomerID, 1)
                'STRDATA &= dbac.fn_concat("Mode", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 1)
                'STRDATA &= dbac.fn_concat("ChequeNumber", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                'STRDATA &= dbac.fn_concat("ChequeDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
                'STRDATA &= dbac.fn_concat("ChequeBank", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                'STRDATA &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                'STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dbltotgrandamt, 1)
                'STRDATA &= dbac.fn_concat("OpeningAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 1)
                'STRDATA &= dbac.fn_concat("Against", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 1)
                'STRDATA &= dbac.fn_concat("AdjustedAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 1)
                'STRDATA &= dbac.fn_concat("UnAdjustedAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dbltotgrandamt, 1)
                'STRDATA &= dbac.fn_concat("Remarks", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                'STRDATA &= dbac.fn_concat("InitialAs_Advance", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, False, 1)
                'STRDATA &= dbac.fn_concat("ReceivedBy", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                'STRDATA &= dbac.fn_concat("InchargeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 1)
                'STRDATA &= dbac.fn_concat("FromReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                'STRDATA &= dbac.fn_concat("OnBeHalfAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 1)
                'STRDATA &= dbac.fn_concat("PreParedBy", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 1)
                'STRDATA &= dbac.fn_concat("SaleReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, IntSaleReturnID, 1)
                'STRDATA &= dbac.fn_concat("CreatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDtTime(Session("offset")), 1)
                'STRDATA &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)

                STRDATA = dbac.fn_concat("SaleReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 0)
                strResult = dbac.fn_sp_ExecuteScalar("SP_01094_IU_Receipts_SaleReturns", STRDATA)


                'FA_Voucher
                'STRDATA = dbac.fn_concat("ReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strResult, 0)
                'strResult = dbac.fn_sp_ExecuteScalar("SP_01407_RaiseFA_Receipt", STRDATA)

                STRDATA = dbac.fn_concat("SaleReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 0)
                strResult = dbac.fn_sp_ExecuteScalar("SP_01405_RaiseFA_SaleReturn", STRDATA)
            End If



            If Val(strVoucherID) > 0 And (strResult1 <> "-1" Or strResult1 <> "-100") Then
                dbac.CommitDBTransaction()
                Dim strTraID As String = dbac.fn_StrRetVal(strparam, "SaleReturnID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.SALESRETURN, strTraID, strParamoldSP(2), 2) 'strParamoldSP(2) is VoucherNO
                sb_SessClear()
                HttpContext.Current.Session("EinvupdateStatus") = 0
                Return strVoucherID
            Else
                dbac.RollbackDBTransaction()
                Return strResult
            End If

            ' ''If (strResult <> "-1" Or strResult <> "-100") And strResult = "1" Then
            ' ''    Dim strTraID As String = dbac.fn_StrRetVal(strparam, "SaleReturnID")
            ' ''    dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.SALESRETURN, strTraID, strParamoldSP(2), 2) 'strParamoldSP(2) is VoucherNO
            ' ''    sb_SessClear()
            ' ''End If

            Return strResult
        Catch ex As Exception
            dbac.RollbackDBTransaction()
            If ex.Message.Contains("Already Exists") Then
                Return ex.Message
            ElseIf ex.Message = "-100" Then
                Return ex.Message
            Else
                Return "-1"
            End If
            ' ''If ex.Message = "-100" Then
            ' ''    Return ex.Message
            ' ''Else
            ' ''    Return "-1"
            ' ''End If
        End Try
        Return ""
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Guidid = strparam
        sb_SessClear()
        Return ""
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Dim strReturn As String
        Dim strTraNo() As String = strparam.Split("^")
        strparam = strTraNo(0)
        Guidid = strTraNo(2)
        Dim inti As Integer
        Dim strTraID As String = dbac.fn_StrRetVal(strparam, "SaleReturnID")
        Try
            dbac.OpenDatabase()
            dbac.BeginDBTransaction()

            If Not HttpContext.Current.Session("DT_SalesRetSNoSummary" & "_" & Guidid) Is Nothing Then
                Dim strparamdel As String = ""
                Dim drSerialDelete() As DataRow
                Dim dtSerialDelete As DataTable = CType(HttpContext.Current.Session("DT_SalesRetSNoSummary" & "_" & Guidid), DataTable)
                drSerialDelete = dtSerialDelete.Select("ICURRENT_AMD='D'")
                If Not dtSerialDelete Is Nothing Then
                    If dtSerialDelete.Rows.Count > 0 Then
                        For inti = 0 To dtSerialDelete.Rows.Count - 1
                            strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtSerialDelete.Rows(inti)("HSerialID"), 1)
                            strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txSaleReturns_SerialNos", 0)
                            strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel)
                            If Not String.IsNullOrEmpty(strResult) Then
                                If strResult.Contains("already deleted") Then
                                    Return strResult
                                End If
                            End If
                        Next

                        'If Not Val(strResult) >= 1 Or strResult Is Nothing Then
                        '    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESRETURN, strTraID, strTraNo(1), 3, strResult)
                        'End If

                        If Val(strResult) >= 1 Or strResult Is Nothing Then
                            dbac.CommitDBTransaction()
                            strReturn = (dbac.fn_sp_Execute("SP_00472_D_SaleReturn", strparam))
                            If strReturn <> "-1" And strReturn = "1" Then
                                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.SALESRETURN, strTraID, strTraNo(1), 3)
                                sb_SessClear()
                                Return strReturn
                            End If
                        Else
                            dbac.RollbackDBTransaction()
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESRETURN, strTraID, strTraNo(1), 3, strReturn)
                            Return strReturn
                        End If
                    Else
                        strReturn = (dbac.fn_sp_Execute("SP_00472_D_SaleReturn", strparam))
                        If strReturn <> "-1" And strReturn = "1" Then
                            dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.SALESRETURN, strTraID, strTraNo(1), 3)
                            sb_SessClear()
                            Return strReturn
                        End If
                    End If
                End If
            Else
                strReturn = (dbac.fn_sp_Execute("SP_00472_D_SaleReturn", strparam))
                If strReturn <> "-1" And strReturn = "1" Then
                    dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.SALESRETURN, strTraID, strTraNo(1), 3)
                    sb_SessClear()
                    Return strReturn
                End If

            End If


        Catch ex As Exception
            dbac.RollbackDBTransaction()
            If ex.Message.Contains("already deleted") Then
                Return ex.Message
            End If
            Return "-1"
        End Try
        Return ""
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        sb_SessClear()
        Return ""
    End Function

    Sub sb_SessClear()
        Try
            HttpContext.Current.Session("SessSalesRetID" & "_" & Guidid) = Nothing
            If Not (Session("SessSalesRet" & "_" & Guidid) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessSalesRet" & "_" & Guidid), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessSalesRet" & "_" & Guidid) = dt
            End If
            HttpContext.Current.Session("SalReturnOthChargeID" & "_" & Guidid) = Nothing
            If Not (Session("SalReturnOthCharge" & "_" & Guidid) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SalReturnOthCharge" & "_" & Guidid), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SalReturnOthCharge" & "_" & Guidid) = dt
            End If
            If Not (Session("SalReturnTax" & "_" & Guidid) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SalReturnTax" & "_" & Guidid), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SalReturnTax" & "_" & Guidid) = dt
            End If
            HttpContext.Current.Session("DT_SalesRetSerialNoID" & "_" & Guidid) = Nothing
            HttpContext.Current.Session("SalesRetserialSummDelFlag" + "_" + Guidid) = Nothing

            If Not (Session("DT_SalesRetSerialNo" & "_" & Guidid) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("DT_SalesRetSerialNo" & "_" & Guidid), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("DT_SalesRetSerialNo" & "_" & Guidid) = dt
            End If
            If Not (Session("DT_SalesRetSNoSummary" & "_" & Guidid) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("DT_SalesRetSNoSummary" & "_" & Guidid), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("DT_SalesRetSNoSummary" & "_" & Guidid) = dt
            End If
        Catch ex As Exception
            Return
        End Try
    End Sub
    ''Private Function CheckQtyBeforeInsertUpdate(ByVal strSalesRetID As String, ByVal strNewSP As String, ByVal strOldSP As String, ByVal strmode As String) As String
    ''    Try
    ''        Dim ds As New System.Data.DataSet, dt As New System.Data.DataTable
    ''        Dim astrData As New ArrayList
    ''        Dim astrSql As New ArrayList
    ''        Dim astrNme As New ArrayList
    ''        Dim strparam As String = ""
    ''        Dim strPDetID As String
    ''        dt = CType(HttpContext.Current.Session("SessSalesRet"), System.Data.DataTable)

    ''        Dim Dvaq() As Data.DataRow
    ''        Dim intCnt As Integer

    ''        Dvaq = dbac.fn_UpdateDetail_Dt_X(dt)


    ''        ' Stock Checking During Updation Mode for Items Deleted and for all Items in Interface

    ''        Dim dsDelItems As New System.Data.DataSet
    ''        Dim dsStock As New System.Data.DataSet
    ''        Dim strdata As String = ""
    ''        Dim strMessage As String = ""

    ''        If (strmode.ToLower = "u") Then
    ''            'Checking for Deleted Items in Session
    ''            Dim strparamdel As String
    ''            Dim StrInID() As String
    ''            Dim intIndex As Int16
    ''            If (Not HttpContext.Current.Session("SessSalesRetID") Is Nothing) Then
    ''                strparamdel = CType(HttpContext.Current.Session("SessSalesRetID"), String)
    ''                If strparamdel.Trim <> "" Then
    ''                    StrInID = strparamdel.Split(",")
    ''                    For intIndex = 0 To UBound(StrInID)
    ''                        astrSql.Add("SP_00465_S_ItemDet")
    ''                        strdata = dbac.fn_concat("SaleReturnDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, StrInID(intIndex), 0)
    ''                        astrData.Add(strdata)
    ''                        astrNme.Add("ItemDet" & intIndex)
    ''                    Next
    ''                    If (astrSql.Count > 0) Then
    ''                        dsDelItems = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

    ''                        astrSql.Clear()
    ''                        astrData.Clear()
    ''                        astrNme.Clear()

    ''                        For intIndex = 0 To UBound(StrInID)
    ''                            If (dsDelItems.Tables("ItemDet" & intIndex).Rows.Count > 0) Then
    ''                                strdata = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
    ''                                strdata &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strOldSP, 1)
    ''                                strdata &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
    ''                                strdata &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
    ''                                strdata &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
    ''                                strdata &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dsDelItems.Tables("ItemDet" & intIndex).Rows(0)("ItemId"), 1)
    ''                                strdata &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strSalesRetID, 1)
    ''                                strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.SALESRETURN, 0)
    ''                                astrData.Add(strdata)
    ''                                astrSql.Add("sp_00841_S_Stock")
    ''                                astrNme.Add("stock" & CStr(intIndex))
    ''                            End If
    ''                        Next
    ''                        If (astrSql.Count > 0) Then
    ''                            dsStock = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
    ''                            astrSql.Clear()
    ''                            astrData.Clear()
    ''                            astrNme.Clear()
    ''                            If Not dsStock Is Nothing Then
    ''                                strMessage = ""
    ''                                For intIndex = 0 To UBound(StrInID)
    ''                                    If dsStock.Tables("stock" & CStr(intIndex)).Rows.Count > 0 And dsDelItems.Tables("ItemDet" & intIndex).Rows.Count > 0 Then
    ''                                        If dsStock.Tables("stock" & CStr(intIndex)).Rows(0)("stock") < 0 Then
    ''                                            strMessage &= " Stock for " & dsDelItems.Tables("ItemDet" & intIndex).Rows(0)("PartNumber") & " (deleted) must be > " & dsDelItems.Tables("ItemDet" & intIndex).Rows(0)("Quantity") & Chr(13)
    ''                                        End If
    ''                                    End If
    ''                                Next
    ''                                If (strMessage.Trim <> "") Then
    ''                                    HttpContext.Current.Session("SessSPSTID") = Nothing
    ''                                    Return ModuleEnum.ModuleError.RELOAD & ",Reload the Voucher and Try Again " & Chr(13) & strMessage
    ''                                End If
    ''                            Else
    ''                                HttpContext.Current.Session("SessSPSTID") = Nothing
    ''                                Return ModuleEnum.ModuleError.RELOAD & ",Reload the Voucher and Try Again"
    ''                            End If ' stock
    ''                        End If ' astrSql count >0
    ''                    End If ' astrSql count >0
    ''                End If ' param del
    ''            End If
    ''            '   Checking for Deleted Items in Session

    ''        End If
    ''        Dvaq = dbac.fn_UpdateDetail_Dt_X(dt)
    ''        'Stock  Checking for Items in Interface in Update Mode
    ''        For intCnt = 0 To Dvaq.Length - 1

    ''            strdata = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
    ''            strdata &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strOldSP, 1)
    ''            strdata &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
    ''            strdata &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
    ''            strdata &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
    ''            strdata &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intCnt)("ItemId"), 1)
    ''            strdata &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strSalesRetID, 1)
    ''            strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.SALESRETURN, 0)
    ''            astrData.Add(strdata)
    ''            astrSql.Add("sp_00841_S_Stock")
    ''            astrNme.Add("stock" & CStr(intCnt))
    ''        Next

    ''        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
    ''        If Not ds Is Nothing Then
    ''            strMessage = ""
    ''            For intCnt = 0 To Dvaq.Length - 1
    ''                If ds.Tables("stock" & CStr(intCnt)).Rows.Count > 0 Then
    ''                    If (strOldSP = strNewSP) Then
    ''                        If Dvaq(intCnt)("Qty") + ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock") < 0 Then
    ''                            strMessage &= " Stock for " & Dvaq(intCnt)("PartNumber") & " should be Greater than " & Dvaq(intCnt)("Qty") & Chr(13)
    ''                        End If
    ''                    Else
    ''                        If ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock") < 0 Then
    ''                            strMessage &= " Stock for " & Dvaq(intCnt)("PartNumber") & " should be Greater than " & Dvaq(intCnt)("Qty") & Chr(13)
    ''                        End If
    ''                    End If
    ''                End If
    ''            Next
    ''            If (strMessage.Length > 0) Then
    ''                Return strMessage
    ''            End If
    ''        End If
    ''        'Stock  Checking for Items in Interface in Update Mode
    ''        ' Update Mode Checking
    ''        ' Stock Checking During Updation Mode for Items Deleted and for all Items in Interface
    ''        Return strMessage

    ''    Catch ex As Exception
    ''        Return ex.Message
    ''    End Try
    ''End Function

    Private Function CheckQtyBeforeInsertUpdate(ByVal strVoucherID As String, ByVal strStockPoint As String, ByVal StrDate As String) As String
        Try
            Dim ds As New System.Data.DataSet, dt As New System.Data.DataTable
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList
            Dim strData As String = ""
            dt = CType(HttpContext.Current.Session("SessSalesRet" & "_" & Guidid), System.Data.DataTable)

            Dim Dvaq() As Data.DataRow
            Dim intIndex As Integer
            Dim intCnt As Integer
            Dim strMessage As String = ""
            Dvaq = dbac.fn_UpdateDetail_Dt_DX(dt)


            For intIndex = 0 To Dvaq.Length - 1
                If (Dvaq.Length > 0) Then
                    strData = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                    strData &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPoint, 1)
                    strData &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1) 'StrDate, 1) 
                    strData &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                    strData &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                    strData &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intIndex)("ItemId"), 1)
                    strData &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                    strData &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.SALESRETURN, 0)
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
                                        If CDbl(Dvaq(intCnt)("Qty")) < Math.Abs(CDbl(ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock"))) Then
                                            strMessage &= Dvaq(intCnt)("PartNumber") & " Qty should be >= " & Math.Abs(CDbl(ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock"))) & Chr(13)
                                        End If
                                        'ElseIf CDbl(Dvaq(intCnt)("Qty")) > CDbl(ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock")) Then
                                        '    strMessage &= "Part Number - " & Dvaq(intCnt)("PartNumber") & " - Qty exceed received Qty (" & ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock") & " )" & Chr(13)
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
    'GOVIND
    <WebMethod(EnableSession:=True)> _
    Public Function fnNegativeStock_WithOLSOPendingQty(ByVal strAsOnDate As String, ByVal strVoucherID As String) As String
        Dim strParams As String
        Dim strErrMsg As String = ""

        Dim dt As DataTable
        Dim drRow() As DataRow
        Dim dsStock As DataSet

        Dim arData As New ArrayList
        Dim arSQL As New ArrayList
        Dim arTblNm As New ArrayList

        'dt = CType(HttpContext.Current.Session("SessSI"), DataTable)
        dt = CType(HttpContext.Current.Session("SessSalesRet" & "_" & Guidid), DataTable)

        drRow = dbac.fn_UpdateDetail_Dt_DX(dt)
        If drRow.Length > 0 Then
            For intI As Integer = 0 To drRow.Length - 1
                strParams = dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strAsOnDate, 1)
                strParams &= dbac.fn_concat("FYear ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
                strParams &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drRow(intI)("ItemID"), 1)
                strParams &= dbac.fn_concat("IsBook", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1) 'IsBook = 1 -->Not To consider Re OrderLevel
                strParams &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                strParams &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.SALESRETURN, 0)

                arData.Add(strParams)
                arSQL.Add("SP_OL_00002_S_CheckStockAvail")
                arTblNm.Add("Stock" & CStr(intI))
            Next
            dsStock = dbac.fn_sp_DataSetTblNm(arSQL, arData, arTblNm)

            If Not dsStock Is Nothing Then
                For intLoop As Integer = 0 To drRow.Length - 1
                    If dsStock.Tables("Stock" & CStr(intLoop)).Rows.Count > 0 Then
                        'If dsStock.Tables("Stock" & CStr(intLoop)).Rows(0)("Stock") < 0 Then
                        If CDbl(dsStock.Tables("Stock" & CStr(intLoop)).Rows(0)("Stock")) < 0 Then
                            If Val(drRow(intLoop)("Qty")) < Math.Abs(CDbl(dsStock.Tables("Stock" & CStr(intLoop)).Rows(0)("Stock"))) Then
                                strErrMsg &= "' PartNumber - " & drRow(intLoop)("PartNumber") & " ' already referred in Online Sales, So Check your current branch stock " & Chr(13)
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
  Public Function GetSalRetItemList(ByVal searchtext As String, ByVal no As String, ByVal intCustomerID As Integer, ByVal intType As Integer) As String
        Try
            Dim strparam As String
            Dim strsplit
            Dim cv As New ConvertDtToStr
            Dim ret As String = ""
            Dim ds As New DataSet
            strsplit = no.Split("/")
            strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(0), 1)
            strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            If InStr(no, "/") Then
                strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(1), 1)
            Else
                strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
            End If
            strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intCustomerID, 1)
            strparam &= dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 1)
            strparam &= dbac.fn_concat("PayType", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, intType, 0)
            ds = dbac.fn_sp_DataSetTblNm("USP_S_10029_S_SaleItemsDet", strparam, "AG")
            If Not ds Is Nothing Then
                ret = cv.ConvertDtToStr(ds.Tables("AG"), "ItemName", "ItemID")
            End If
            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnGetSalRetPartNumberList(ByVal searchtext As String, ByVal no As String, ByVal intCustomerID As Integer, ByVal intType As Integer) As String
        Dim strparam As String
        Dim strsplit
        Dim cv As New ConvertDtToStr
        Dim ret As String = ""
        Dim ds As New DataSet
        strsplit = no.Split("/")
        strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(0), 1)
        strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
        If InStr(no, "/") Then
            strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(1), 1)
        Else
            strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
        End If
        strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intCustomerID, 1)
        'strparam &= dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidid, 1)
        strparam &= dbac.fn_concat("PartNoSearch", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 1)
        strparam &= dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intType, 0)

        ds = dbac.fn_sp_DataSetTblNm("USP_S_10025_S_SaleItemsDet", strparam, "AG")
        If Not ds Is Nothing Then
            ret = cv.ConvertDtToStr(ds.Tables("AG"), "PartNumber", "txtPartnumberID")
        End If
        Return ret
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function GetSalRetItemData(ByVal strparam As String) As String
        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim retstring As String = ""
            Dim strItem As String = ""

            Dim strPartNumber As String = ""
            Dim intItemID As Integer
            Dim intSalesRetDetailId As Integer
            Dim intSaleID As Integer
            Dim intSaleDetailID As Integer
            Dim dblRate As Double
            Dim dblQty As Double
            Dim strUOM As String = ""
            Dim intUOMId As Integer
            Dim dblAmount As Double
            Dim AllowDeletion As Integer
            Dim intUOMScale As Integer
            Dim dblVatPer As Double
            Dim intTaxId As Integer
            Dim intRateType As Integer
            Dim intPacking As Integer
            Dim intSerialNoType As Integer
            Dim strSerialNoName As String = ""
            Dim intSaleType As Integer = 0
            Dim intCommodityID As Integer
            Dim strCommoditycode As String = ""

            Dim dsChkSerial As New DataSet
            'Dim strparam1 As String
            'Dim strSaleID As String = dbac.fn_StrRetVal(strparam, "SaleID")
            'strparam1 = dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strSaleID, 0)
            dsChkSerial = dbac.fn_sp_DataSetTblNm("USP_S_10038_S_SaleAgainst", strparam, "SalesAgainst")
            If Not dsChkSerial Is Nothing Then
                If (dsChkSerial.Tables("SalesAgainst").Rows.Count > 0) Then
                    intSaleType = dsChkSerial.Tables("SalesAgainst").Rows(0)("Against")
                End If
            End If

            'If intSaleType > 2 Then
            '    Return "Not Allowed"
            'End If

            ds = dbac.fn_sp_DataSetTblNm("USP_S_10026_S_SaleItemData", strparam, "SalesDetail")

            If Not ds Is Nothing Then
                If (ds.Tables("SalesDetail").Rows.Count > 0) Then
                    strPartNumber = RepNull(ds.Tables(0).Rows(0)("PartNumber"))
                    strItem = RepNull(ds.Tables(0).Rows(0)("Item"))
                    intItemID = RepNull(ds.Tables(0).Rows(0)("ItemID"))
                    intSalesRetDetailId = RepNull(ds.Tables(0).Rows(0)("SalesRetDetailId"))
                    intSaleID = RepNull(ds.Tables(0).Rows(0)("Saleid"))
                    intSaleDetailID = RepNull(ds.Tables(0).Rows(0)("SaleDetailID"))
                    dblRate = RepNull(ds.Tables(0).Rows(0)("Rate"))
                    dblQty = RepNull(ds.Tables(0).Rows(0)("Qty"))
                    strUOM = RepNull(ds.Tables(0).Rows(0)("UOM"))
                    intUOMId = RepNull(ds.Tables(0).Rows(0)("UOMId"))
                    dblAmount = RepNull(ds.Tables(0).Rows(0)("Amount"))
                    AllowDeletion = RepNull(ds.Tables(0).Rows(0)("AllowDeletion"))
                    intUOMScale = RepNull(ds.Tables(0).Rows(0)("UOMScale"))
                    dblVatPer = RepNull(ds.Tables(0).Rows(0)("VatPer"))
                    intTaxId = RepNull(ds.Tables(0).Rows(0)("TaxId"))
                    intRateType = RepNull(ds.Tables(0).Rows(0)("RateType"))
                    intPacking = RepNull(ds.Tables(0).Rows(0)("Packing"))
                    intSerialNoType = ds.Tables(0).Rows(0)("SerialNoType")
                    strSerialNoName = RepNull(ds.Tables(0).Rows(0)("SerialNoName"))
                    intCommodityID = ds.Tables(0).Rows(0)("CommodityID")
                    strCommoditycode = ds.Tables(0).Rows(0)("Commoditycode")

                End If
            End If
            retstring = strPartNumber & "^" & strItem & "^" & intItemID & "^" & intSalesRetDetailId & "^" & intSaleID & "^" & intSaleDetailID & "^" & dblRate & "^" & dblQty & "^" & strUOM & "^" & intUOMId & "^" & dblAmount & "^" & AllowDeletion & "^" & intUOMScale & "^" & dblVatPer & "^" & intTaxId & "^" & intRateType & "^" & intPacking & "^" & intSerialNoType & "^" & strSerialNoName & "^" & intCommodityID & "^" & strCommoditycode
            Return retstring
        Catch ex As Exception
            Return ex.Message
        End Try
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

            Dim dtSalesRet As DataTable = CType(HttpContext.Current.Session("SessSalesRet" & "_" & Guidid), DataTable)
            Dim dtSerialnoSummary As DataTable = CType(HttpContext.Current.Session("DT_SalesRetSNoSummary" & "_" & Guidid), System.Data.DataTable)
            'SerialNoType
            Dim drSalRet() As DataRow
            drSalRet = dtSalesRet.Select("SerialNoType <>" & 0 & " AND ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
            For intIndexi = 0 To drSalRet.Length - 1
                For intIndexj = 0 To dtSerialnoSummary.Rows.Count - 1
                    If CInt(drSalRet(intIndexi)("ItemId")) = CInt(dtSerialnoSummary.Rows(intIndexj)("ItemId")) Then
                        bolSer = True
                        Exit For
                    End If
                Next
                If bolSer = False Then
                    strErrMsg &= "This " & drSalRet(intIndexi)("PartNumber") & " Should have Serial No " & Chr(13)
                    ' ''strErrMsg &= "This " & drSalRet(intIndexi)("PONO") & "-" & drSalRet(intIndexi)("POItem_PODetailId") & " Should have Serial No " & Chr(13)
                End If
                bolSer = False
            Next

            ' ''For intIndexi = 0 To dtSalesRet.Rows.Count - 1
            ' ''    strData = dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtSalesRet.Rows(intIndexi)("ItemId"), 0)
            ' ''    'strData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtSerialnoSummary.Rows(intIndexi)("VoucherID"), 0)
            ' ''    arSql.Add("SP_02509_S_SNoValidate")
            ' ''    arData.Add(strData)
            ' ''    arTabNme.Add("SerialNo" & CStr(intIndexi))
            ' ''Next
            ' ''dsSerial = dbac.fn_sp_DataSetTblNm(arSql, arData, arTabNme)

            'dbac.OpenDatabase()
            'dbac.BeginDBTransaction()

            ' ''For intIndexi = 0 To dtSalesRet.Rows.Count - 1
            ' ''    For intIndexj = 0 To dsSerial.Tables("SerialNo" & CStr(intIndexi)).Rows.Count - 1
            ' ''        If CInt(dtSerialnoSummary.Rows(intIndexi)("ItemId")) = CInt(dsSerial.Tables("SerialNo" & CStr(intIndexi)).Rows(intIndexj)("ItemId")) And dtSerialnoSummary.Rows(intIndexi)("SerialNo") = dsSerial.Tables("SerialNo" & CStr(intIndexi)).Rows(intIndexj)("SerialNo") And CInt(dtSerialnoSummary.Rows(intIndexi)("VoucherID")) <> CInt(dsSerial.Tables("SerialNo" & CStr(intIndexi)).Rows(intIndexj)("VoucherID")) Then
            ' ''            strErrMsg &= "This " & dtSerialnoSummary.Rows(intIndexi)("SerialNo") & " Serial No Already Exist " & Chr(13)
            ' ''        End If
            ' ''    Next
            ' ''Next

            ''''''''''''Sathish
            drSalRet = dtSalesRet.Select("ICURRENT_AMD <>'N' AND ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
            If drSalRet.Length > 0 Then
                For intIndexi = 0 To drSalRet.Length - 1
                    Dim dsSerial As New DataSet
                    Dim intiS As Integer
                    strData = dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSalRet(intIndexi)("ItemId"), 1)
                    strData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.SALESRETURN, 0)
                    dsSerial = dbac.fn_sp_DataSetTblNm("USP_S_10036_ReturnSNoValidate", strData, "SerialNo")
                    If Not dsSerial Is Nothing Then
                        If dsSerial.Tables("SerialNo").Rows.Count > 0 Then
                            Dim drSalRetSer() As DataRow
                            drSalRetSer = dtSerialnoSummary.Select("ICURRENT_AMD <>'N' AND ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X' AND ItemId = " & drSalRet(intIndexi)("ItemId"))
                            If drSalRetSer.Length > 0 Then
                                For intiS = 0 To drSalRetSer.Length - 1
                                    For intIndexj = 0 To dsSerial.Tables("SerialNo").Rows.Count - 1
                                        If CInt(drSalRetSer(intiS)("ItemId")) = CInt(dsSerial.Tables("SerialNo").Rows(intIndexj)("ItemId")) And drSalRetSer(intiS)("SerialNo") = dsSerial.Tables("SerialNo").Rows(intIndexj)("SerialNo") And CInt(drSalRetSer(intiS)("VoucherLineID")) <> CInt(dsSerial.Tables("SerialNo").Rows(intIndexj)("VoucherLineID")) Then
                                            strErrMsg &= "This " & drSalRetSer(intiS)("SerialNo") & " Serial No Already Exist " & Chr(13)
                                        End If
                                    Next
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
       Public Function GetInvoiceSerialNoItems(ByVal searchtest As String, ByVal intSerialNoItemID As Integer, ByVal intSerialNoItemType As Integer, ByVal intStockPointID As Integer, ByVal intSaleDetailID As Integer, ByVal intSaleID As Integer) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        Dim strParam As String = ""
        Dim intSaleType As Integer

        If intSaleID > 0 Then
            strParam = dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, intSaleID, 0)
            ds = dbac.fn_sp_DataSetTblNm("USP_S_10063_S_AgainsSale", strParam, "SalesType")
            If Not ds Is Nothing Then
                If (ds.Tables("SalesType").Rows.Count > 0) Then
                    intSaleType = ds.Tables(0).Rows(0)("Against")
                End If
            End If
        End If


        strParam = dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
        strParam &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intSerialNoItemID, 1)
        strParam &= dbac.fn_concat("SerialNo_Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intSerialNoItemType, 1)
        strParam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
        strParam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intStockPointID, 1)
        strParam &= dbac.fn_concat("SaleDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intSaleDetailID, 1)
        If intSaleType = 3 Then
            strParam &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.SALESDELIVERY, 1)   REM INVOICE ModuleId used for Sales SerialNos
        Else
            strParam &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.INVOICE, 1)   REM INVOICE ModuleId used for Sales SerialNos
        End If
        strParam &= dbac.fn_concat("SaleType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intSaleType, 0)
        astrData.Add(strParam)
        astrSql.Add("USP_S_10062_S_InvSerialNoList")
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
    Private Function CheckDateBeforeInsertUpdate(ByVal strInvNo As String, ByVal hidDate As Date) As String
        Try

            Dim arsqldate As New ArrayList
            Dim arstrdate As New ArrayList
            Dim intCnt As Integer
            Dim strData As String = ""
            Dim strMessage As String = ""
            Dim dtDtChk As New DataTable
            Dim dsDtChk As New DataSet
            dtDtChk = CType(HttpContext.Current.Session("SessSalesRet" & "_" & Guidid), System.Data.DataTable)

            With dtDtChk.DefaultView
                .Sort = "SaleID"
                Dim strDCSId As String = ""
                For intCnt = 0 To .Count - 1
                    dsDtChk = Nothing
                    If strDCSId <> CStr(.Item(intCnt)("SaleID")) Then
                        strData = dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, .Item(intCnt)("SaleID"), 0)
                        arstrdate.Add(strData)
                        arsqldate.Add("USP_S_10051_S_InvDate")
                        strDCSId = CStr(.Item(intCnt)("SaleID"))
                    End If
                Next

                strDCSId = ""

                dsDtChk = dbac.fn_sp_DataSet(arsqldate, arstrdate)
                If Not dsDtChk Is Nothing Then
                    If dsDtChk.Tables(0).Rows.Count > 0 Then
                        Dim IntIndex As Integer = 0
                        For intCnt = 0 To .Count - 1
                            If strDCSId <> CStr(.Item(intCnt)("SaleID")) Then
                                If hidDate < CDate(dsDtChk.Tables(CStr(IntIndex)).Rows(0)("InvDate")) Then
                                    strMessage &= CStr(strInvNo) & "/ " & Format(CDate(CStr(dsDtChk.Tables(CStr(IntIndex)).Rows(0)("InvDate"))), "dd-MMM-yyyy") & ","
                                End If
                                IntIndex = IntIndex + 1
                                strDCSId = CStr(.Item(intCnt)("SaleID"))
                            End If
                        Next
                    End If
                End If
            End With
            If (strMessage.Length > 0) Then
                Return "Voucher Date Should be > = SALES Date (No " & Left(strMessage, strMessage.Length - 1) & " )"
            End If

            Return strMessage

        Catch ex As Exception
            Return ex.Message.ToString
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
    <WebMethod(enableSession:=True)> _
Public Function GetCustomerAddress(ByVal strParam As String) As String

        Dim StrCustomerID = ""
        StrCustomerID = dbac.fn_StrRetVal(strParam, "CustomerID")
        Dim ds2 As New DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        Dim IntCustStateID As Integer
        Dim IntCustIsGSTValid As Integer
        Dim intGSTBillType As Integer
        Dim strGSTNo As String = ""
        If StrCustomerID <> "" And StrCustomerID <> "0" Then

            astrData.Add(strParam)
            astrSql.Add("SP_02220_S_CustomerAddress")
            astrtblnm.Add("CustDetails")

            ds2 = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)

            'ds2 = dbac.fn_sp_DataSetTblNm("SP_02211_S_CustomerAddress", strParam, "CustAddress")
            'USP_00143_S_CustomerPendingAmt
            If Not ds2 Is Nothing Then
                If ds2.Tables("CustDetails").Rows.Count > 0 Then
                    IntCustStateID = ds2.Tables("CustDetails").Rows(0)("StateID")
                    IntCustIsGSTValid = ds2.Tables("CustDetails").Rows(0)("GSTExempted")
                    intGSTBillType = ds2.Tables("CustDetails").Rows(0)("GSTBillType")
                    strGSTNo = ds2.Tables("CustDetails").Rows(0)("GSTNo")
                End If

            End If
        End If
        Return IntCustStateID & "^" & IntCustIsGSTValid & "^" & intGSTBillType
    End Function
    <WebMethod(EnableSession:=True)> _
     Public Function GetGSTDetails(ByVal strParam As String) As String
        Dim strparam2 As String = ""
        Dim strParamsplit() As String = strParam.Split(",")
        Dim ds2 As New DataSet
        Dim strsplit
        Dim cv As New ConvertDtToStr
        Dim ret As String = ""
        strsplit = strParamsplit(0).Split("/")
        strparam2 = dbac.fn_concat("No", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(0), 1)
        strparam2 &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
        If InStr(strParamsplit(0), "/") Then
            strparam2 &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(1), 1)
        Else
            strparam2 &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
        End If
        strparam2 &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strParamsplit(1), 0)
        ds2 = dbac.fn_sp_DataSetTblNm("SP_20361_S_InvoiceGSTDet", strparam2, "InvGST")
        If Not ds2 Is Nothing Then
            If ds2.Tables("InvGST").Rows.Count > 0 Then
                Return ds2.Tables("InvGST").Rows(0)("IsGST")
            End If
        End If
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
