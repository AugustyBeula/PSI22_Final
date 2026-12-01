Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    <System.Web.Script.Services.ScriptService()> _
Public Class SalseDeliveryService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    'Dim dbac As New DBAccess.DBAccess
    Dim dbac As New ClsDBAccess.ClsDBAccess
    Dim intResult As Integer
    Dim ds As New DataSet
    Dim inti As Int16
    Dim intj As Integer
    Dim strResult As String = ""
    Dim arDr() As Data.DataRow
    Dim strRetval1 As String = ""
    Dim dt As System.Data.DataTable
    Dim lngSearchList As New SearchList
    Dim Guidid As String = ""

    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Try
            If strparam = "" Then
                Return ""
            End If
            Dim STRDATA As String, ardata As New ArrayList, ardataDET As New ArrayList
            Dim arsql As New ArrayList
            Dim arsqlDET As New ArrayList
            Dim qtysplit() As String = strparam.Split("^")
            strparam = qtysplit(0)
            Guidid = qtysplit(2)
            '  Threading.Thread.Sleep(5000)

            Dim inti As Int16
            Dim stocksplit() As String = strparam.Split("~")
            Dim strDate As String = dbac.fn_StrRetVal(strparam, "SDate")
            Dim strretval As String = ""
            '    Dim arsql As New ArrayList

            Dim intDCSaleID As Long
            Dim strDCSaleNoID As String = ""
            Dim strErrMsgSerialNo As String = ""

            Dim intAgainst As Integer
            Dim astrAgainst() As String = strparam.Split("~")
            Dim astrAgainst2() As String = astrAgainst(9).Split("$")
            intAgainst = CInt(astrAgainst2(2))

            Dim dtSnoSummary As DataTable = CType(HttpContext.Current.Session("DT_SalesDeliverySNoSummary" & "_" & Guidid), DataTable)
            Dim drSno() As DataRow
            drSno = dbac.fn_UpdateDetail_Dt_DX(dtSnoSummary)

            If intAgainst = 1 Or intAgainst = 2 Then
                strErrMsgSerialNo = fnSerialNoHandling(intAgainst)
            End If
            If strErrMsgSerialNo <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESDELIVERY, "", "", 1, strErrMsgSerialNo)
                Return strErrMsgSerialNo
            End If

            'Rate Should be Greater than Zero

            If (Not HttpContext.Current.Session("SessDCSales" & "_" & Guidid) Is Nothing) Then
                dt = CType(HttpContext.Current.Session("SessDCSales" & "_" & Guidid), System.Data.DataTable)
                If dt.Rows.Count > 0 Then
                    arDr = dbac.fn_UpdateDetail_Dt_DX(dt)
                    For intj = 0 To arDr.Length - 1
                        If CDbl(arDr(intj)("Rate")) <= 0 Then
                            strRetval1 &= arDr(intj)("Partnumber") & " Rate Should be > Zero " & Chr(13)
                        End If
                    Next
                    If strRetval1 <> "" Then
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESDELIVERY, "", "", 1, strRetval1)
                        Return strRetval1
                    End If
                End If
            End If
            'Rate Should be Greater than Zero

            ' Any One Discount Allowed
            dt = CType(HttpContext.Current.Session("SessDCSales" & "_" & Guidid), System.Data.DataTable)

            If dt.Rows.Count > 0 Then
                arDr = dbac.fn_UpdateDetail_Dt_DX(dt)
                For intj = 0 To arDr.Length - 1
                    If CInt(arDr(intj)("IDisPer")) > 0 And CInt(arDr(intj)("CDisPer")) > 0 Then
                        strRetval1 &= arDr(intj)("Partnumber") & "Give any one discount" & Chr(13)
                    End If
                Next
                If strRetval1 <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESDELIVERY, "", "", 1, strRetval1)
                    Return strRetval1
                End If
            End If

            ' Any One Discount Allowed

            If (Not HttpContext.Current.Session("SessDCSales" & "_" & Guidid) Is Nothing) Then
                Dim intj As Integer
                Dim totalqty As Decimal = 0
                Dim totalamt As Double = 0
                dt = CType(HttpContext.Current.Session("SessDCSales" & "_" & Guidid), System.Data.DataTable)
                For intj = 0 To dt.Rows.Count - 1
                    totalqty += CDec(dt.Rows(intj)("Qty"))
                    totalamt += CDbl(dt.Rows(intj)("Amount"))
                Next

                If totalqty <= 0 Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESDELIVERY, "", "", 1, "Caution: It seems you have double clicked, here after kindly click once.")
                    Return "Caution: It seems you have double clicked, here after kindly click once."
                End If

                '//-----------Selvakumar -19-May-2012---------------
                Dim intIndex As Integer
                Dim arCdata As New ArrayList
                Dim arCsql As New ArrayList
                Dim arCTName As New ArrayList
                Dim dsStock As New DataSet
                Dim dsCostPrice As New DataSet
                Dim StockPointID As String = dbac.fn_StrRetVal(strparam, "StockPointID")

                Dim dvCostPrice() As DataRow
                dvCostPrice = dbac.fn_UpdateDetail_Dt_DX(dt)

                For intIndex = 0 To dvCostPrice.Length - 1
                    STRDATA = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("branchid"), 1)
                    STRDATA &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, StockPointID, 1)
                    STRDATA &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                    STRDATA &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("FinYear"), 1)
                    STRDATA &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                    STRDATA &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvCostPrice(intIndex)("ItemId"), 1)
                    STRDATA &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                    STRDATA &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.SALESDELIVERY, 1)
                    STRDATA &= dbac.fn_concat("Optional_Voucher", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)

                    arCdata.Add(STRDATA)
                    arCsql.Add("sp_00841_S_Stock")
                    arCTName.Add("stock" & CStr(intIndex))
                Next

                dsStock = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)

                'For intIndex = 0 To dvCostPrice.Length - 1
                '    STRDATA = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
                '    STRDATA &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, StockPointID, 1)
                '    STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvCostPrice(intIndex)("ItemId"), 1)
                '    STRDATA &= dbac.fn_concat("SalQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dvCostPrice(intIndex)("Qty"), 1)
                '    If dsStock.Tables("stock" & CStr(intIndex)).Rows.Count > 0 Then
                '        STRDATA &= dbac.fn_concat("StockQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dsStock.Tables("stock" & CStr(intIndex)).Rows(0)("Stock"), 0)
                '    Else
                '        STRDATA &= dbac.fn_concat("StockQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 0)
                '    End If

                '    arCdata.Add(STRDATA)
                '    arCsql.Add("SP_10262_S_CostPriceValue")
                '    arCTName.Add("CostRate" & CStr(intIndex))
                'Next
                'dsCostPrice = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)
                '-----------Selvakumar -19-May-2012---------------//


                Dim strStockPointID As String = dbac.fn_StrRetVal(strparam, "StockPointID")

                'If strAgainst = 2 Then
                If HttpContext.Current.Session("IsOnlineSales") = 1 Then
                    Dim strRtn As String = fnCheckStock_WithOLSOPendingQty(dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 0)
                    If strRtn <> "" Then
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESDELIVERY, "", "", 1, strRtn)
                        Return strRtn
                    End If
                End If
                'End If

                Dim ChkResult As String = CheckQtyBeforeInsertUpdate(0, intAgainst, qtysplit(1), strStockPointID, "I", strDate)
                If ChkResult <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESDELIVERY, "", "", 1, ChkResult)
                    Return ChkResult
                End If

                Dim strAgainst As String = dbac.fn_StrRetVal(strparam, "Against")
                If strAgainst = 2 Then
                    Dim hidDate As Date = dbac.fn_StrRetVal(strparam, "SDate")
                    Dim ChkDateResult As String = CheckDateBeforeInsertUpdate(0, intAgainst, qtysplit(1), strStockPointID, "I", strDate, hidDate)
                    If ChkDateResult <> "" Then
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESDELIVERY, "", "", 1, ChkDateResult)
                        Return ChkDateResult
                    End If
                End If

                strparam = dbac.fn_StrReplace(strparam, "BranchID", HttpContext.Current.Session("BranchID"))
                strparam = dbac.fn_StrReplace(strparam, "TotalQuantity", totalqty)
                strparam = dbac.fn_StrReplace(strparam, "TotalAmount", totalamt)
                strparam &= dbac.fn_concat("CreatedExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)



                If strretval <> "" Then
                    Return strretval
                End If

                dbac.OpenDatabase()
                dbac.BeginDBTransaction()

                '   strResult = dbac.fn_sp_ExecuteScalar("SP_00431_I_tmSalesDelivery", strparam)
                ardata.Add(strparam)
                arsql.Add("SP_00431_I_tmSalesDelivery")

                '  intDCSaleID = Val(strResult)
                'strDCSaleNoID = strResult

                'strparam = strparam.Replace("totqty", totalqty)
                'strparam = strparam.Replace("totamt", totalamt)
                'strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))
                'strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))
                'strparam = strparam.Replace("dbdt", dbac.fn_LocalDtTime(Session("offset")))

                'ardata.Add(strparam)
                'arsql.Add("SP_00431_I_tmSalesDelivery")

                'Dim Dv As New Data.DataView
                'Dv = dt.DefaultView

                For inti = 0 To dt.Rows.Count - 1

                    Dim strID As String, strDetID As String

                    If IsDBNull(dt.Rows(inti)("SOID")) Then
                        strID = "0"
                    ElseIf CStr(dt.Rows(inti)("SOID")) = "0" Or CStr(dt.Rows(inti)("SOID")) = "" Then
                        strID = "0"
                    Else
                        strID = dt.Rows(inti)("SOID")
                    End If

                    If IsDBNull(dt.Rows(inti)("SOItem_SODetailId_id")) Then
                        strDetID = ""
                    ElseIf CStr(dt.Rows(inti)("SOItem_SODetailId_id")) = "-1" Or CStr(dt.Rows(inti)("SOItem_SODetailId_id")) = "0" Then
                        strDetID = ""
                    Else
                        'Dim strparamdata As String
                        'Dim strsplit() As String
                        'strparamdata = dt.Rows(inti)("SOItem_SODetailId_id")
                        'strsplit = strparamdata.Split(":")
                        'strDetID = strsplit(0)
                    End If

                    STRDATA = dbac.fn_concat("DCSaleDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("DCSalesDetailId"), 1)
                    '     STRDATA &= dbac.fn_concat("DCSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intDCSaleID, 1)
                    STRDATA &= dbac.fn_concat("DCSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)

                    STRDATA &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strID, 1)
                    STRDATA &= dbac.fn_concat("SaleOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("SOItem_SODetailId_id"), 1) 'strDetID
                    STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("ItemId"), 1)
                    STRDATA &= dbac.fn_concat("ItemRate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("Rate"), 1)
                    STRDATA &= dbac.fn_concat("ItemDiscount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("IDisPer"), 1)
                    STRDATA &= dbac.fn_concat("CustomerDiscount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("CDisPer"), 1)
                    STRDATA &= dbac.fn_concat("SaleRate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("SaleRate"), 1)
                    STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("Qty"), 1)
                    STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(inti)("Amount"), 1)
                    STRDATA &= dbac.fn_concat("RateType", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, dt.Rows(inti)("RateType"), 1)
                    STRDATA &= dbac.fn_concat("Packing", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("Packing"), 1)
                    STRDATA &= dbac.fn_concat("ItemDescription", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dt.Rows(inti)("ItemDescription"), 0)
                    'STRDATA &= dbac.fn_concat("Quantity_Returned", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 1)
                    'STRDATA &= dbac.fn_concat("Quantity_Billed", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 0)

                    ardata.Add(STRDATA)
                    arsql.Add("SP_00432_IU_txdcsalesDelivery")



                    'dbac.OpenDatabase()
                    'dbac.BeginDBTransaction()
                    'Dim intDCSaleDetailID As Integer
                    'If strDCSaleNoID.IndexOf(":") >= 1 Then
                    '    '  strResult = dbac.fn_sp_ExecuteScalar("SP_00432_IU_txdcsalesDelivery", STRDATA)
                    '    Dim strDCSaleNo() As String
                    '    strDCSaleNo = strDCSaleNoID.Split(":")
                    '    intDCSaleID = Val(strDCSaleNo(0))
                    '    intDCSaleDetailID = Val(strDCSaleNo(1))
                    'End If
                    Dim dQty As Double
                    Dim strDetData As String = ""
                    dQty = arDr(inti)("Qty")
                    If (drSno.Length > 0 And Val(dt.Rows(inti)("SerialNoType")) <> 0) Then
                        Dim dSerialQty As Double = 0
                        If intAgainst = 1 Then
                            For intj = 0 To drSno.Length - 1
                                If dt.Rows(inti)("DCSalesDetailId") = drSno(intj)("VoucherLineID") And dt.Rows(inti)("ItemId") = drSno(intj)("ItemID") Then
                                    strDetData = dbac.fn_concat("VoucherSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(intj)("VoucherSerialID"), 1)
                                    ' strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intDCSaleID, 1)
                                    strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)

                                    ' strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intDCSaleDetailID, 1)
                                    strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "Detautonumid", 1)

                                    strDetData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intj)("ItemID"), 1)
                                    strDetData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drSno(intj)("SerialNo"), 1)
                                    strDetData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("Quantity"), 1)
                                    strDetData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.SALESDELIVERY, 1)
                                    strDetData &= dbac.fn_concat("EHSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("EHSerialID"), 1)
                                    strDetData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                    strDetData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, StockPointID, 0)
                                    dSerialQty = dSerialQty + drSno(intj)("Quantity")
                                    '  strResult = dbac.fn_sp_ExecuteScalar("USP_00031_IU_DCSalesSno", strDetData)
                                    ardataDET.Add(strDetData)
                                    arsqlDET.Add("USP_00031_IU_DCSalesSno")
                                End If

                            Next
                        ElseIf intAgainst = 2 Then
                            For intj = 0 To drSno.Length - 1
                                If dt.Rows(inti)("SOItem_SODetailId_id") = drSno(intj)("VoucherDetailID") And dt.Rows(inti)("ItemId") = drSno(intj)("ItemID") Then
                                    strDetData = dbac.fn_concat("VoucherSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(intj)("VoucherSerialID"), 1)
                                    'strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intDCSaleID, 1)
                                    strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)

                                    ' strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intDCSaleDetailID, 1)
                                    strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "Detautonumid", 1)

                                    strDetData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intj)("ItemID"), 1)
                                    strDetData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drSno(intj)("SerialNo"), 1)
                                    strDetData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("Quantity"), 1)
                                    strDetData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.SALESDELIVERY, 1)
                                    strDetData &= dbac.fn_concat("EHSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("EHSerialID"), 1)
                                    strDetData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                    strDetData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, StockPointID, 0)
                                    dSerialQty = dSerialQty + drSno(intj)("Quantity")
                                    ' strResult = dbac.fn_sp_ExecuteScalar("USP_00031_IU_DCSalesSno", strDetData)

                                    ardataDET.Add(strDetData)
                                    arsqlDET.Add("USP_00031_IU_DCSalesSno")

                                End If
                            Next
                        End If

                        ' ''If dQty <> dSerialQty Then

                        If (dQty <> dSerialQty And Val(arDr(inti)("SerialNoType")) <> 3 And Val(dt.Rows(inti)("SerialNoType")) <> 0) Then
                            strretval = "Serial No Qty does not match for " & CStr(arDr(inti)("SOItem_SODetailId")) & "."
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESDELIVERY, "", "", 1, strretval)
                            dbac.RollbackDBTransaction()
                            Return strretval
                        End If
                    End If
                Next
            End If
            'If (arsql.Count > 1) Then
            '    intResult = dbac.fn_InsMasDet_RetAuto(arsql, ardata)
            'End If
            '    If intResult = 1 Then sb_SessClear()
            '    Return intResult
            'Catch ex As Exception
            '    Return "-1"
            'End Try
            'Dim intAgainst As Integer

            'Dim astrAgainst() As String = strparam.Split("~")
            'Dim astrAgainst2() As String = astrAgainst(9).Split("$")
            'intAgainst = CInt(astrAgainst2(2))

            ''Dim ChkResult As String = CheckQtyBeforeInsertUpdate(0, intAgainst, qtysplit(1), stocksplit(7) & "~", "I", strDate)
            'Dim strStockPointID As String = dbac.fn_StrRetVal(strparam, "StockPointID")

            ''Govind(28 - Dec - 2010)
            ''If strAgainst = 2 Then
            'If HttpContext.Current.Session("IsOnlineSales") = 1 Then
            '    Dim strRtn As String = fnCheckStock_WithOLSOPendingQty(dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 0)
            '    If strRtn <> "" Then
            '        Return strRtn
            '    End If
            'End If
            ''End If

            'Dim ChkResult As String = CheckQtyBeforeInsertUpdate(0, intAgainst, qtysplit(1), strStockPointID, "I", strDate)
            'If ChkResult <> "" Then
            '    Return ChkResult
            'End If

            'Dim strAgainst As String = dbac.fn_StrRetVal(strparam, "Against")

            'If strAgainst = 2 Then
            '    Dim hidDate As Date = dbac.fn_StrRetVal(strparam, "SDate")
            '    Dim ChkDateResult As String = CheckDateBeforeInsertUpdate(0, intAgainst, qtysplit(1), strStockPointID, "I", strDate, hidDate)
            '    If ChkDateResult <> "" Then
            '        Return ChkDateResult
            '    End If
            'End If

            


            'strResult = dbac.fn_InsMasDet_RetAutos(arsql, ardata)

            'If strResult.IndexOf(":") >= 1 Then
            '    Dim strTraIDNOSplit() As String = strResult.Split(":")
            '    dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.SALESDELIVERY, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
            '    sb_SessClear()
            'End If

            'Return strResult
            strDCSaleNoID = dbac.fn_InsMasDet_RetAutos11MDD_Session(arsql, arsqlDET, ardata, ardataDET, "SalesDelivery", dtSnoSummary)
            If strDCSaleNoID.IndexOf(":") >= 1 Then
                Dim strTraIDNOSplit() As String = strDCSaleNoID.Split(":")
                dbac.CommitDBTransaction()
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.SALESDELIVERY, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
                sb_SessClear()
            End If
            Return strDCSaleNoID

        Catch ex As Exception
            dbac.RollbackDBTransaction()
            Return strResult
        End Try

    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Try
            Guidid = strparam
            sb_SessClear()
            If Not (Session("salesdeliveryflage") Is Nothing) Then
                Session("salesdeliveryflage") = Nothing
            End If
            Return "1"
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Dim ardata As New ArrayList
        Dim arsql As New ArrayList
        Dim strReturn As String
        Dim strTraNo() As String = strparam.Split("^")
        strparam = strTraNo(0)
        Guidid = strTraNo(2)
        Dim strparamdel As String = ""

        Dim strTraID As String = dbac.fn_StrRetVal(strparam, "DCSaleID")

        Try
            If Not HttpContext.Current.Session("DT_SalesDeliverySNoSummary" & "_" & Guidid) Is Nothing Then
                Dim dtSnoSummary As DataTable = CType(HttpContext.Current.Session("DT_SalesDeliverySNoSummary" & "_" & Guidid), DataTable)
                If dtSnoSummary.Rows.Count > 0 Then
                    For inti = 0 To dtSnoSummary.Rows.Count - 1
                        strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtSnoSummary.Rows(inti)("HSerialID"), 1)
                        strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txdcsales_serialnos", 0)
                        ardata.Add(strparamdel)
                        arsql.Add("Usp_00003_D_SerialHistory")
                    Next
                End If
            End If

            ardata.Add(strparam)
            arsql.Add("SP_00437_D_SalesDelivery")
            strReturn = dbac.fn_sp_Execute(arsql, ardata)
            If Not String.IsNullOrEmpty(strReturn) Then
                If strReturn.Contains("already deleted") Then
                    Return strReturn
                End If
            End If

            If Not (strReturn = "1" And strReturn <> "-1" And strReturn <> "") Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESDELIVERY, strTraID, strTraNo(1), 3, strReturn)
            End If

            If strReturn = "1" And strReturn <> "-1" And strReturn <> "" Then
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.SALESDELIVERY, strTraID, strTraNo(1), 3)
            End If
            If strReturn = "" Then
                Dim msg As String = ""
                msg = "Nothing to delete"
            Else
                Return strReturn
            End If

        Catch ex As Exception
            Return ex.Message
        End Try
        'Dim ardata As New ArrayList
        'Dim arsql As New ArrayList
        'Dim strReturn As String
        'Dim strTraNo() As String = strparam.Split("^")
        'strparam = strTraNo(0)
        'Try
        '    ardata.Add(strparam)
        '    arsql.Add("SP_00437_D_SalesDelivery")
        '    strReturn = dbac.fn_sp_Execute(arsql, ardata)
        '    If strReturn = "1" And strReturn <> "-1" Then
        '        Dim strTraID As String = dbac.fn_StrRetVal(strparam, "DCSaleID")
        '        dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.SALESDELIVERY, strTraID, strTraNo(1), 3)
        '    End If
        '    Return strReturn
        'Catch ex As Exception
        '    Return "-1"
        'End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Try

            If strparam = "" Then
                Return ""
            End If

            Dim STRDATA As String, ardata As New ArrayList, ardataDET As New ArrayList, arsqlDET As New ArrayList
            Dim arsql As New ArrayList
            '    Dim arsql As New ArrayList
            Dim inti As Int16
            Dim strparamdel As String
            Dim strsplitdel() As String
            Dim strsplitparam() As String
            Dim qtysplit() As String = strparam.Split("^")
            strparam = qtysplit(0)
            Guidid = qtysplit(3)
            Dim RightsSP() As String = qtysplit(1).Split("#")
            strsplitparam = strparam.Split("~")
            Dim stragains() As String = strsplitparam(9).Split("$")
            Dim strdataagains = stragains(2)
            Dim strDate As String = dbac.fn_StrRetVal(strparam, "SDate")
            Dim strretval As String = ""
            '   Threading.Thread.Sleep(5000)

            Dim intDCSaleID As String
            Dim strTraID As String = dbac.fn_StrRetVal(strparam, "DCSaleID")
            Dim intAgainst As Integer
            Dim astrAgainst() As String = strparam.Split("~")
            Dim astrAgainst2() As String = astrAgainst(9).Split("$")
            intAgainst = CInt(astrAgainst2(2))
            Dim strErrMsgSerialNo As String = ""

            Dim dtSnoSummary As DataTable = CType(HttpContext.Current.Session("DT_SalesDeliverySNoSummary" & "_" & Guidid), DataTable)
            Dim drSno() As DataRow
            drSno = dbac.fn_UpdateDetail_Dt_DX(dtSnoSummary)

            If intAgainst = 1 Or intAgainst = 2 Then
                strErrMsgSerialNo = fnSerialNoHandling(intAgainst)
            End If
            If strErrMsgSerialNo <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESDELIVERY, strTraID, qtysplit(2), 2, strErrMsgSerialNo)
                Return strErrMsgSerialNo
            End If


            'Rate Should be Greater than Zero

            If (Not HttpContext.Current.Session("SessDCSales" & "_" & Guidid) Is Nothing) Then
                dt = CType(HttpContext.Current.Session("SessDCSales" & "_" & Guidid), System.Data.DataTable)
                If dt.Rows.Count > 0 Then
                    arDr = dbac.fn_UpdateDetail_Dt_DX(dt)
                    For intj = 0 To arDr.Length - 1
                        If CInt(arDr(intj)("Rate")) <= 0 Then
                            strRetval1 &= arDr(intj)("Partnumber") & " Rate Should be > Zero" & Chr(13)
                        End If
                    Next
                    If strRetval1 <> "" Then
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESDELIVERY, strTraID, qtysplit(2), 2, strRetval1)
                        Return strRetval1
                    End If

                    For intj = 0 To arDr.Length - 1
                        If CInt(arDr(intj)("IDisPer")) > 0 And CInt(arDr(intj)("CDisPer")) > 0 Then
                            strRetval1 &= arDr(intj)("Partnumber") & "Give any one discount" & Chr(13)
                        End If
                    Next
                    If strRetval1 <> "" Then
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESDELIVERY, strTraID, qtysplit(2), 2, strRetval1)
                        Return strRetval1
                    End If

                End If
            End If
            'Rate Should be Greater than Zero

            Dim Dv_base, dv_sub As Data.DataView, strerrmsg As String = ""

            Dv_base = dbac.fn_UpdateDetail(dt)

            Dim IntItemcount As Int16 = 0
            For inti = 0 To Dv_base.Count - 1
                If CDbl(Dv_base(inti)("Qty")) < CDbl(IsDBNull(Dv_base(inti)("PIQty"))) Then
                    strerrmsg &= "Qty for " & Dv_base(inti)("ItemName") & " should  be >= " & Dv_base(inti)("PIQty") & ","
                    IntItemcount = IntItemcount + 1
                End If
            Next

            If (IntItemcount > 0) Then
                strerrmsg = strerrmsg.Substring(0, strerrmsg.Length - 1)
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESORDER, strTraID, qtysplit(2), 2, strerrmsg)
                Return strerrmsg
            End If

            'If (Not HttpContext.Current.Session("SessDCSalesID" & "_" & Guidid) Is Nothing) Then
            '    strparamdel = CType(HttpContext.Current.Session("SessDCSalesID" & "_" & Guidid), String)
            '    If strparamdel.Trim <> "" Then
            '        strsplitdel = strparamdel.Split(",")
            '        For inti = 0 To UBound(strsplitdel)
            '            strparamdel = dbac.fn_concat("DCSaleDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplitdel(inti), 0)
            '            ardata.Add(strparamdel)
            '            arsql.Add("SP_00433_D_Trasaldelivery")
            '        Next
            '    End If
            'End If

            If (Not HttpContext.Current.Session("SessDCSales" & "_" & Guidid) Is Nothing) Then
                Dim intj As Integer
                Dim totalqty As Decimal = 0
                Dim totalamt As Double = 0
                dt = CType(HttpContext.Current.Session("SessDCSales" & "_" & Guidid), System.Data.DataTable)
                For intj = 0 To dt.Rows.Count - 1
                    totalqty += CDec(dt.Rows(intj)("Qty"))
                    totalamt += CDbl(dt.Rows(intj)("Amount"))
                Next

                If totalqty <= 0 Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESDELIVERY, strTraID, qtysplit(2), 2, "Caution: It seems you have double clicked, here after kindly click once.")
                    Return "Caution: It seems you have double clicked, here after kindly click once."
                End If

                Dim strStockPoint As String = dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, RightsSP(1), 1)
                Dim strDCSalesID() As String = strsplitparam(0).Split("$")
                Dim strVoucherID As String = dbac.fn_StrRetVal(strparam, "DCSaleID")
                Dim strStockPointID As String = dbac.fn_StrRetVal(strparam, "StockPointID")

                'Govind 28-Dec-2010
                'If strAgainst = 2 Then
                If HttpContext.Current.Session("IsOnlineSales") = 1 And Val(strVoucherID) > 0 Then
                    Dim strRtn As String = fnCheckStock_WithOLSOPendingQty(dbac.fn_LocalDt(HttpContext.Current.Session("offset")), Val(strVoucherID))
                    If strRtn <> "" Then
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESDELIVERY, strTraID, qtysplit(2), 2, strRtn)
                        Return strRtn
                    End If
                End If
                'End If

                Dim strAgainst As String = dbac.fn_StrRetVal(strparam, "Against")

                If strAgainst = 2 Then
                    Dim hidDate As Date = dbac.fn_StrRetVal(strparam, "SDate")
                    Dim ChkDateResult As String = CheckDateBeforeInsertUpdate(strVoucherID, intAgainst, RightsSP(0), strStockPointID, "U", strDate, hidDate)
                    If ChkDateResult <> "" Then
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESDELIVERY, strTraID, qtysplit(2), 2, ChkDateResult)
                        Return ChkDateResult
                    End If
                End If

                Dim ChkResult As String = CheckQtyBeforeInsertUpdate(strVoucherID, intAgainst, RightsSP(0), strStockPointID, "U", strDate)
                If ChkResult <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESDELIVERY, strTraID, qtysplit(2), 2, ChkResult)
                    Return ChkResult
                End If
                '//-----------Selvakumar -19-May-2012---------------
                Dim intIndex As Integer
                Dim arCdata As New ArrayList
                Dim arCsql As New ArrayList
                Dim arCTName As New ArrayList
                Dim dsStock As New DataSet
                Dim dsCostPrice As New DataSet
                Dim StockPointID As String = dbac.fn_StrRetVal(strparam, "StockPointID")

                Dim dvCostPrice() As DataRow
                dvCostPrice = dbac.fn_UpdateDetail_Dt_NDX(dt)

                For intIndex = 0 To dvCostPrice.Length - 1
                    STRDATA = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("branchid"), 1)
                    STRDATA &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, StockPointID, 1)
                    STRDATA &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                    STRDATA &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("FinYear"), 1)
                    STRDATA &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                    STRDATA &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvCostPrice(intIndex)("ItemId"), 1)
                    STRDATA &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                    STRDATA &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.SALESDELIVERY, 1)
                    STRDATA &= dbac.fn_concat("Optional_Voucher", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)

                    arCdata.Add(STRDATA)
                    arCsql.Add("sp_00841_S_Stock")
                    arCTName.Add("stock" & CStr(intIndex))
                Next

                dsStock = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)

                'For intIndex = 0 To dvCostPrice.Length - 1
                '    STRDATA = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
                '    STRDATA &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, StockPointID, 1)
                '    STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvCostPrice(intIndex)("ItemId"), 1)
                '    STRDATA &= dbac.fn_concat("SalQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dvCostPrice(intIndex)("Qty"), 1)
                '    If dsStock.Tables("stock" & CStr(intIndex)).Rows.Count > 0 Then
                '        STRDATA &= dbac.fn_concat("StockQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dsStock.Tables("stock" & CStr(intIndex)).Rows(0)("Stock"), 0)
                '    Else
                '        STRDATA &= dbac.fn_concat("StockQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 0)
                '    End If

                '    arCdata.Add(STRDATA)
                '    arCsql.Add("SP_10262_S_CostPriceValue")
                '    arCTName.Add("CostRate" & CStr(intIndex))
                'Next
                'dsCostPrice = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)

                '-----------Selvakumar -19-May-2012---------------//

                If strretval <> "" Then
                    Return strretval
                End If

                dbac.OpenDatabase()
                dbac.BeginDBTransaction()

                Dim strDelID() As String
                Dim strDelParam As String
                Dim strDeleteRow() As Data.DataRow
                Dim dtDel As DataTable
               

                strparam = dbac.fn_StrReplace(strparam, "BranchID", HttpContext.Current.Session("BranchID"))
                strparam = dbac.fn_StrReplace(strparam, "TotalQuantity", totalqty)
                strparam = dbac.fn_StrReplace(strparam, "TotalAmount", totalamt)
                strparam &= dbac.fn_concat("UpdatedDt", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDtTime(Session("offset")), 1)
                strparam &= dbac.fn_concat("UpdatedBy", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)



                'strparam = strparam.Replace("totqty", totalqty)
                'strparam = strparam.Replace("totamt", totalamt)
                'strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))
                'strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))
                'strparam = strparam.Replace("dbdt", dbac.fn_LocalDtTime(Session("offset")))

                ardata.Add(strparam)
                arsql.Add("SP_00435_U_tmSalesDelivery")

                'strResult = dbac.fn_sp_ExecuteScalar("SP_00435_U_tmSalesDelivery", strparam)
                '  intDCSaleID = Val(strResult)


                If (Not HttpContext.Current.Session("DT_SalesDeliverySNoSummary" & "_" & Guidid) Is Nothing) Then
                    dtDel = CType(HttpContext.Current.Session("DT_SalesDeliverySNoSummary" & "_" & Guidid), DataTable)
                    If dtDel.Rows.Count > 0 Then
                        strDeleteRow = dtDel.Select("ICURRENT_AMD='D'")
                        For inti = 0 To strDeleteRow.Length - 1
                            Dim strHserialID As String = strDeleteRow(inti)("HSerialID")
                            strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strHserialID, 1)
                            strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txdcsales_serialnos", 0)
                            '  strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel)
                            ardata.Add(strparamdel)
                            arsql.Add("Usp_00003_D_SerialHistory")

                        Next
                    End If
                End If

                If (Not HttpContext.Current.Session("DT_SalesDCSerialNoID" & "_" & Guidid) Is Nothing) Then
                    strDelParam = HttpContext.Current.Session("DT_SalesDCSerialNoID" & "_" & Guidid)
                    strDelID = strDelParam.Split(",")
                    Dim strPrevDelid As String = ""
                    For inti = 0 To strDelID.Length - 1
                        If strPrevDelid <> strDelID(inti) Then
                            strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDelID(inti), 1)
                            strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txdcsales_serialnos", 0)
                            '     strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel)
                            ardata.Add(strparamdel)
                            arsql.Add("Usp_00003_D_SerialHistory")
                            strPrevDelid = strDelID(inti)
                        End If
                    Next
                End If


                If (Not HttpContext.Current.Session("SessDCSalesID" & "_" & Guidid) Is Nothing) Then
                    strparamdel = CType(HttpContext.Current.Session("SessDCSalesID" & "_" & Guidid), String)
                    If strparamdel.Trim <> "" Then
                        strsplitdel = strparamdel.Split(",")
                        For inti = 0 To UBound(strsplitdel)
                            strparamdel = dbac.fn_concat("DCSaleDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplitdel(inti), 0)
                            ardata.Add(strparamdel)
                            arsql.Add("SP_00433_D_Trasaldelivery")
                            '   strResult = dbac.fn_sp_ExecuteScalar("SP_00433_D_Trasaldelivery", strparamdel)
                        Next
                    End If
                End If

                Dim arDr() As Data.DataRow
                'Dv = dt.DefaultView
                arDr = dbac.fn_UpdateDetail_Dt_DX(dt)

                For inti = 0 To arDr.Length - 1
                    Dim strID As String, strDetID As String
                    If strdataagains = 2 Then
                        If IsDBNull(arDr(inti)("SOID")) Then
                            strID = ""
                        ElseIf CStr(arDr(inti)("SOID")) = "0" Or CStr(arDr(inti)("SOID")) = "" Then
                            strID = ""
                        Else
                            strID = arDr(inti)("SOID")
                        End If
                        If IsDBNull(arDr(inti)("SOItem_SODetailId_id")) Then
                            strDetID = ""
                        ElseIf CStr(arDr(inti)("SOItem_SODetailId_id")) = "-1" Or CStr(arDr(inti)("SOItem_SODetailId_id")) = "0" Then
                            strDetID = ""
                        Else
                            'Dim strparamdata As String
                            'Dim strsplitdata() As String
                            'strparamdata = arDr(inti)("SOItem_SODetailId_id")
                            'strsplitdata = strparamdata.Split(":")
                            'strDetID = strsplitdata(1)
                        End If
                    Else
                        strDetID = arDr(inti)("SOItem_SODetailId_id")
                        strID = "0"
                    End If

                    STRDATA = dbac.fn_concat("DCSaleDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, arDr(inti)("DCSalesDetailId"), 1)
                    STRDATA &= strsplitparam(0) & "~"
                    STRDATA &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strID, 1)
                    STRDATA &= dbac.fn_concat("SaleOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, arDr(inti)("SOItem_SODetailId_id"), 1) 'strDetID
                    STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, arDr(inti)("ItemId"), 1)
                    STRDATA &= dbac.fn_concat("ItemRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, arDr(inti)("Rate"), 1)
                    STRDATA &= dbac.fn_concat("ItemDiscount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, arDr(inti)("IDisPer"), 1)
                    STRDATA &= dbac.fn_concat("CustomerDiscount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, arDr(inti)("CDisPer"), 1)
                    STRDATA &= dbac.fn_concat("SaleRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, arDr(inti)("SaleRate"), 1)
                    STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, arDr(inti)("Qty"), 1)
                    STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, arDr(inti)("Amount"), 1)
                    STRDATA &= dbac.fn_concat("RateType", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, arDr(inti)("RateType"), 1)
                    STRDATA &= dbac.fn_concat("Packing", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, arDr(inti)("Packing"), 1)
                    STRDATA &= dbac.fn_concat("ItemDescription", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, arDr(inti)("ItemDescription"), 0)
                    'STRDATA &= dbac.fn_concat("Quantity_Returned", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 1)
                    'STRDATA &= dbac.fn_concat("Quantity_Billed", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 0)
                    ardata.Add(STRDATA)
                    arsql.Add("SP_00432_IU_txdcsalesDelivery")

                    Dim dQty As Double
                    dQty = arDr(inti)("Qty")

                    ' strResult = dbac.fn_sp_ExecuteScalar("SP_00432_IU_txdcsalesDelivery", STRDATA)
                    'Dim intDCSaleDetailID As Integer
                    'intDCSaleDetailID = Val(strResult)

                    Dim strDetData As String = ""

                    '         If (intDCSaleDetailID > 0 And Val(arDr(inti)("SerialNoType")) <> 0) Then
                    If drSno.Length > 0 Then
                        Dim dSerialQty As Double = 0
                        If intAgainst = 1 Then
                            For intj = 0 To drSno.Length - 1
                                If arDr(inti)("DCSalesDetailId") = drSno(intj)("VoucherLineID") And arDr(inti)("ItemId") = drSno(intj)("ItemID") Then
                                    strDetData = dbac.fn_concat("VoucherSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(intj)("VoucherSerialID"), 1)
                                    strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                                    '  strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intDCSaleDetailID, 1)
                                    strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "Detautonumid", 1)


                                    strDetData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intj)("ItemID"), 1)
                                    strDetData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drSno(intj)("SerialNo"), 1)
                                    strDetData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("Quantity"), 1)
                                    strDetData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.SALESDELIVERY, 1)
                                    strDetData &= dbac.fn_concat("EHSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("EHSerialID"), 1)
                                    strDetData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                    strDetData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 0)
                                    dSerialQty = dSerialQty + drSno(intj)("Quantity")
                                    '    strResult = dbac.fn_sp_ExecuteScalar("USP_00031_IU_DCSalesSno", strDetData)
                                    ardataDET.Add(strDetData)
                                    arsqlDET.Add("USP_00031_IU_DCSalesSno")
                                End If
                            Next
                        ElseIf intAgainst = 2 Then
                            For intj = 0 To drSno.Length - 1
                                If arDr(inti)("SOItem_SODetailId_id") = drSno(intj)("VoucherDetailID") And arDr(inti)("ItemId") = drSno(intj)("ItemID") Then
                                    strDetData = dbac.fn_concat("VoucherSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(intj)("VoucherSerialID"), 1)
                                    strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                                    strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "Detautonumid", 1)
                                    strDetData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intj)("ItemID"), 1)
                                    strDetData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drSno(intj)("SerialNo"), 1)
                                    strDetData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("Quantity"), 1)
                                    strDetData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.SALESDELIVERY, 1)
                                    strDetData &= dbac.fn_concat("EHSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("EHSerialID"), 1)
                                    strDetData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                    strDetData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 0)
                                    dSerialQty = dSerialQty + drSno(intj)("Quantity")
                                    '   strResult = dbac.fn_sp_ExecuteScalar("USP_00031_IU_DCSalesSno", strDetData)
                                    ardataDET.Add(strDetData)
                                    arsqlDET.Add("USP_00031_IU_DCSalesSno")

                                End If
                            Next
                        End If


                        If (dQty <> dSerialQty And Val(arDr(inti)("SerialNoType")) <> 3 And Val(arDr(inti)("SerialNoType")) <> 0) Then
                            strretval = "Serial No Qty does not match for " & CStr(arDr(inti)("SOItem_SODetailId")) & "."
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESDELIVERY, strsplitparam(0), qtysplit(2), 2, strretval)
                            dbac.RollbackDBTransaction()
                            Return strretval
                        End If
                    End If
                    '   End If
                Next
            End If
            '    sb_SessClear()
            '    If (arsql.Count >= 1) Then
            '        intResult = (dbac.fn_InsMasDet_RetAuto(arsql, ardata))
            '    End If
            '    If intResult = 1 Then sb_SessClear()
            '    Return intResult
            'Catch ex As Exception
            '    Return "-1"
            'End Try
            'Dim intAgainst As Integer

            'Dim astrAgainst() As String = strparam.Split("~")
            'Dim astrAgainst2() As String = astrAgainst(9).Split("$")
            'intAgainst = CInt(astrAgainst2(2))
            'Dim strStockPoint As String = dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, RightsSP(1), 1)
            'Dim strDCSalesID() As String = strsplitparam(0).Split("$")
            ''Dim ChkResult As String = CheckQtyBeforeInsertUpdate(strDCSalesID(2), intAgainst, RightsSP(0), strStockPoint, "U", strDate)

            'Dim strVoucherID As String = dbac.fn_StrRetVal(strparam, "DCSaleID")
            'Dim strStockPointID As String = dbac.fn_StrRetVal(strparam, "StockPointID")

            ''Govind 28-Dec-2010
            ''If strAgainst = 2 Then
            'If HttpContext.Current.Session("IsOnlineSales") = 1 And Val(strVoucherID) > 0 Then
            '    Dim strRtn As String = fnCheckStock_WithOLSOPendingQty(dbac.fn_LocalDt(HttpContext.Current.Session("offset")), Val(strVoucherID))
            '    If strRtn <> "" Then
            '        Return strRtn
            '    End If
            'End If
            ''End If

            'Dim strAgainst As String = dbac.fn_StrRetVal(strparam, "Against")

            'If strAgainst = 2 Then
            '    Dim hidDate As Date = dbac.fn_StrRetVal(strparam, "SDate")
            '    Dim ChkDateResult As String = CheckDateBeforeInsertUpdate(strVoucherID, intAgainst, RightsSP(0), strStockPointID, "U", strDate, hidDate)
            '    If ChkDateResult <> "" Then
            '        Return ChkDateResult
            '    End If
            'End If


            'Dim ChkResult As String = CheckQtyBeforeInsertUpdate(strVoucherID, intAgainst, RightsSP(0), strStockPointID, "U", strDate)
            'If ChkResult <> "" Then
            '    Return ChkResult
            'End If

            'strResult = dbac.fn_sp_Execute(arsql, ardata)
            'If (strResult <> "-1" Or strResult <> "-100") And strResult = "1" Then
            '    Dim strTraID As String = dbac.fn_StrRetVal(strparam, "DCSaleID")
            '    dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.SALESDELIVERY, strTraID, qtysplit(2), 2) 'qtysplit(2) is voucherNO
            '    sb_SessClear()
            'End If
            'Return strResult
            Dim strResult1 As String
            strResult1 = dbac.fn_InsMasDet_RetAutos11MDD_Session(arsql, arsqlDET, ardata, ardataDET, "SalesDelivery", dtSnoSummary)
            Dim strTraIDNOSplit() As String = strResult1.Split(":")

            intDCSaleID = strTraIDNOSplit(0)
            If Val(intDCSaleID) >= 1 Then
                Dim result1 As String
                dbac.CommitDBTransaction()
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.SALESDELIVERY, strTraID, qtysplit(2), 2) 'qtysplit(2) is voucherNO

                sb_SessClear()
                strResult1 = 1
            Else
                dbac.RollbackDBTransaction()
                Return strResult1
            End If

            '  Return 1


            '  End If
            Return strResult1
        Catch ex As Exception
            dbac.RollbackDBTransaction()
            If ex.Message.Contains("Already Exists") Then
                Return ex.Message
            Else
                Return "-1"
            End If
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        sb_SessClear()
        Return "-1"
    End Function
    Sub sb_SessClear()
        HttpContext.Current.Session("SessDCSalesID" & "_" & Guidid) = Nothing
        If Not (Session("SessDCSales" & "_" & Guidid) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("SessDCSales" & "_" & Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessDCSales" & "_" & Guidid) = dt
        End If

        If Not (Session("DT_SalesDeliverySNoSummary" & "_" & Guidid) Is Nothing) Then
            Dim dt As New DataTable
            dt = CType(Session("DT_SalesDeliverySNoSummary" & "_" & Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("DT_SalesDeliverySNoSummary" & "_" & Guidid) = dt
        End If

        If Not (Session("DT_SalesDCSerialNo" & "_" & Guidid) Is Nothing) Then
            Dim dt As New DataTable
            dt = CType(Session("DT_SalesDCSerialNo" & "_" & Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("DT_SalesDCSerialNo" & "_" & Guidid) = dt
        End If

        Session("DT_SalesDCSerialNoID" & "_" & Guidid) = Nothing
        Session("serialDCSummDelFlag" + "_" + Guidid) = Nothing
    End Sub
    Private Function CheckQtyBeforeInsertUpdate(ByVal strVoucherID As String, ByVal intAgainst As Int16, ByVal qtysplit As String, ByVal strStockPointID As String, ByVal strmode As String, ByVal strDate As String) As String
        Try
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
                    strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.SALESDELIVERY, 0)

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
                    strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.SALESDELIVERY, 0)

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
                    If CDate(strDate) = CDate(dbac.fn_LocalDt(HttpContext.Current.Session("offset"))) Then
                        For intCnt = 0 To Dvaq.Length - 1
                            If (Dvaq(intCnt)("isservice") = 0) Then
                                If intAgainst = 2 Then

                                    If ds.Tables("stockWithOut" & CStr(intCnt)).Rows.Count > 0 Then
                                        If CDbl(ds.Tables("stockWithOut" & CStr(intCnt)).Rows(0)("Stock")) = 0 Then
                                            strMessage &= "SONO - " & Dvaq(intCnt)("SONo") & " - " & Dvaq(intCnt)("SOItem_SODetailId") & " - Stock Not Available " & Chr(13)
                                        ElseIf CDbl(Dvaq(intCnt)("Qty")) > ds.Tables("stockWithOut" & CStr(intCnt)).Rows(0)("Stock") Then
                                            strMessage &= "SONO - " & Dvaq(intCnt)("SONo") & " - " & Dvaq(intCnt)("SOItem_SODetailId") & " - Qty Should be < =" & ds.Tables("stockWithOut" & CStr(intCnt)).Rows(0)("Stock") & "(Current Stock)" & Chr(13)
                                        End If
                                    Else
                                        strMessage &= "SONO - " & Dvaq(intCnt)("SONo") & " - " & Dvaq(intCnt)("SOItem_SODetailId") & " - Stock Not Available " & Chr(13)
                                    End If

                                ElseIf intAgainst = 1 Then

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
                            If intAgainst = 2 Then
                                If ds.Tables("stockWith" & CStr(intCnt)).Rows.Count > 0 Then
                                    If CDbl(Dvaq(intCnt)("Qty")) > ds.Tables("stockWith" & CStr(intCnt)).Rows(0)("Stock") Then
                                        strMessage &= "SONO - " & Dvaq(intCnt)("SONo") & " - " & Dvaq(intCnt)("SOItem_SODetailId") & " - No Stock Available as on " & strDate & "(Overall Stock = " & ds.Tables("stockWithOut" & CStr(intCnt)).Rows(0)("Stock") & ")" & Chr(13)
                                    End If
                                Else
                                    strMessage &= "SONO - " & Dvaq(intCnt)("SONo") & " - " & Dvaq(intCnt)("SOItem_SODetailId") & " - No Stock Available as on " & strDate & Chr(13)
                                End If
                            ElseIf intAgainst = 1 Then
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


            'Againts SO Checking

            If intAgainst = 2 Then
                If qtysplit = "0" Then
                    For intCnt = 0 To Dvaq.Length - 1
                        strparam = dbac.fn_concat("SaleOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dvaq(intCnt)("SOItem_SODetailId_id"), 1)
                        strparam &= dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strVoucherID, 0)
                        astrData.Add(strparam)
                        astrSql.Add("SP_00440_S_SalDQtyORD")
                        astrNme.Add(CStr(intCnt))
                    Next

                    ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                    For intCnt = 0 To Dvaq.Length - 1
                        If ds.Tables(CStr(intCnt)).Rows.Count > 0 Then
                            If strVoucherID > 0 Then
                                If CDbl(ds.Tables(CStr(intCnt)).Rows(0)("MinQty")) > 0 Then
                                    If CDbl(Dvaq(intCnt)("Qty")) > CDbl(ds.Tables(CStr(intCnt)).Rows(0)("MaxQty")) Or CDbl(Dvaq(intCnt)("Qty")) < CDbl(ds.Tables(CStr(intCnt)).Rows(0)("MinQty")) Then
                                        strMessage &= "SONO - " & Dvaq(intCnt)("SONo") & " - " & Dvaq(intCnt)("SOItem_SODetailId") & " Qty should be >=  " & ds.Tables(CStr(intCnt)).Rows(0)("MinQty") & " (Referred Qty) Or <= " & ds.Tables(CStr(intCnt)).Rows(0)("MaxQty") & " (Sales Order Qty)" & Chr(13)
                                    End If
                                Else
                                    If CDbl(Dvaq(intCnt)("Qty")) > CDbl(ds.Tables(CStr(intCnt)).Rows(0)("MaxQty")) Then
                                        strMessage &= "SONO - " & Dvaq(intCnt)("SONo") & " - " & Dvaq(intCnt)("SOItem_SODetailId") & " Qty should be  <= " & ds.Tables(CStr(intCnt)).Rows(0)("MaxQty") & " (Sales Order Qty)" & Chr(13)
                                    End If
                                End If
                            Else
                                If CDbl(Dvaq(intCnt)("Qty")) > CDbl(ds.Tables(CStr(intCnt)).Rows(0)("MaxQty")) Then
                                    strMessage &= "SONO - " & Dvaq(intCnt)("SONo") & " - " & Dvaq(intCnt)("SOItem_SODetailId") & " Qty should be  <= " & ds.Tables(CStr(intCnt)).Rows(0)("MaxQty") & " (Sales Order Qty)" & Chr(13)
                                End If
                            End If
                        End If
                    Next

                    If strMessage <> "" Then
                        Return strMessage
                    End If

                End If
            ElseIf intAgainst = 1 Then
                For intCnt = 0 To Dvaq.Length - 1
                    strparam = dbac.fn_concat("DCSaleDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dvaq(intCnt)("DCSalesDetailId"), 0)
                    astrData.Add(strparam)
                    astrSql.Add("SP_00440_S_SalDQtyDirect")
                    astrNme.Add(CStr(intCnt))
                Next

                ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                For intCnt = 0 To Dvaq.Length - 1
                    If ds.Tables(CStr(intCnt)).Rows.Count > 0 Then
                        If CDbl(Dvaq(intCnt)("Qty")) < CDbl(ds.Tables(CStr(intCnt)).Rows(0)("EntQty")) Then
                            strMessage &= Dvaq(intCnt)("PartNumber") & " - Qty Should be >=" & ds.Tables(CStr(intCnt)).Rows(0)("EntQty") & Chr(13)
                        End If
                    End If
                Next

                If strMessage <> "" Then
                    Return strMessage
                End If

            End If


        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    Private Function CheckDateBeforeInsertUpdate(ByVal strVoucherID As String, ByVal intAgainst As Int16, ByVal qtysplit As String, ByVal strStockPointID As String, ByVal strmode As String, ByVal strDate As String, ByVal hidDate As Date) As String
        Try

            Dim strDateCH As Date
            Dim arsqldate As New ArrayList
            Dim arstrdate As New ArrayList
            Dim intCnt As Integer
            Dim strData As String = ""
            Dim strMessage As String = ""
            'Dvaq = dbac.fn_UpdateDetail_Dt_X(dt)
            With dt.DefaultView
                .Sort = "SOID"

                Dim strpoid As String = ""

                For intCnt = 0 To .Count - 1
                    ds = Nothing
                    If strpoid <> CStr(.Item(intCnt)("SOID")) Then
                        strData = dbac.fn_concat("SOID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, .Item(intCnt)("SOID"), 0)
                        arstrdate.Add(strData)
                        arsqldate.Add("sp_00501_S_DCSaleDate")
                        strpoid = CStr(.Item(intCnt)("SOID"))
                    End If
                Next

                strpoid = ""

                ds = dbac.fn_sp_DataSet(arsqldate, arstrdate)
                Dim IntIndex As Integer = 0
                For intCnt = 0 To .Count - 1
                    If strpoid <> CStr(.Item(intCnt)("SOID")) Then
                        If hidDate < CDate(ds.Tables(CStr(IntIndex)).Rows(0)("DCDate")) Then
                            strMessage &= CStr(.Item(intCnt)("SONo")) & "/ " & Format(CDate(CStr(ds.Tables(CStr(IntIndex)).Rows(0)("DCDate"))), "dd-MMM-yyyy") & ","
                        End If
                        IntIndex = IntIndex + 1
                        strpoid = CStr(.Item(intCnt)("SOID"))
                    End If
                Next
            End With
            If (strMessage.Length > 0) Then
                Return "Voucher Date Should be > = Sale Order Date (No " & Left(strMessage, strMessage.Length - 1) & " )"
            End If

            Return strMessage

        Catch ex As Exception
            Return ex.Message.ToString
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
 Public Function fn_GetItemData(ByVal strparam As String) As String
        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim retstring As String = ""
            Dim strItem As String = ""
            Dim RateType As Integer
            strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 0)
            ds = dbac.fn_sp_DataSetTblNm("sp_00439_S_ItemsDet", strparam, "ItD")

            Dim intItemid As Integer = 0
            Dim dblrate As Double = 0
            Dim dblSaleRate As Double = 0
            Dim dblItmdis As Double = 0

            Dim struom As String
            Dim intuomid As Integer
            Dim dblUOMScale As Double
            Dim intqty As Integer
            Dim Rate As Double = 0
            Dim bdltxtIDis As Double
            Dim bdltxtCDis, dblsaterate, stridis As Double
            Dim intSerialNoTyp, intPacking As Integer
            Dim strSerialNoName As String = ""
            Dim intIsService As Int16
            Dim strItemDesc As String
            Dim strItemCode As String

            If Not ds Is Nothing Then
                If (ds.Tables("itd").Rows.Count > 0) Then
                    strItem = RepNull(ds.Tables("itd").Rows(0)("itemname"))
                    intItemid = RepNull(ds.Tables("itd").Rows(0)("itemid"))
                    strItemCode = ds.Tables("itd").Rows(0)("PartNumber")
                    If Not IsDBNull(ds.Tables(0).Rows(0)("FixedRate")) Then
                        If ds.Tables(0).Rows(0)("FixedRate") > 0 Then
                            dblrate = RepNull(ds.Tables("itd").Rows(0)("FixedRate"))
                            Rate = RepNull(ds.Tables("itd").Rows(0)("FixedRate"))
                        Else
                            Rate = 0
                            dblrate = 0
                        End If
                    End If
                    If ds.Tables("itd").Rows(0)("IDisPer") > 0 Then
                        bdltxtIDis = ds.Tables("itd").Rows(0)("IDisPer")
                    Else
                        bdltxtIDis = 0
                    End If

                    If ds.Tables("itd1").Rows(0)("CDisPer") > 0 Then
                        bdltxtCDis = ds.Tables("itd1").Rows(0)("CDisPer")
                    Else
                        bdltxtCDis = 0
                    End If
                    stridis = Val(Rate) - (Val(Rate) / 100 * Val(bdltxtIDis))
                    dblsaterate = stridis - (stridis / 100 * Val(bdltxtCDis))
                    struom = RepNull(ds.Tables("itd").Rows(0)("uomname"))
                    intuomid = RepNull(ds.Tables("itd").Rows(0)("uomid"))
                    dblUOMScale = RepNull(ds.Tables("itd").Rows(0)("uomscale"))
                    intqty = 0
                    RateType = ds.Tables(0).Rows(0)("RateType")
                    intSerialNoTyp = ds.Tables(0).Rows(0)("SerialNoType")
                    intPacking = RepNull(ds.Tables(0).Rows(0)("Packing"))
                    strSerialNoName = ds.Tables(0).Rows(0)("SerialNoName")
                    intIsService = ds.Tables(0).Rows(0)("IsService")
                    strItemDesc = ds.Tables(0).Rows(0)("ItemDesc")
                End If
            End If
            retstring = strItem & "^" & _
                        intItemid & "^" & _
                        dblrate & "^" & _
                        bdltxtIDis & "^" & _
                        bdltxtCDis & "^" & _
                        dblsaterate & "^" & _
                        struom & "^" & _
                        intuomid & "^" & _
                        dblUOMScale & "^" & _
                        intqty & "^" & _
                        RateType & "^" & _
                        intPacking & "^" & _
                        intSerialNoTyp & "^" & _
                        strSerialNoName & "^" & _
                        intIsService & "^" & strItemDesc & "^" & strItemCode
            Return retstring
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
  Public Function fn_GetPurchasepartnoDet(ByVal strparam As String) As String
        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim retstring As String = ""
            Dim strItem As String = ""
            Dim dblRate, dblIDis, dblCDis, dblSalRate, dblAmount, dblDeliveryQty As Double
            Dim struom, strUOMScale, strItemDesc As String
            ds = dbac.fn_sp_DataSetTblNm("sp_00438_S_SOItemsDet", strparam, "POITDetail")
            Dim intSaleOrderid, intItemid, intuomid, intRateType, intsaleorderno, intSaleOrderDetID As Integer
            Dim intSerialNoTyp, intPacking As Integer
            Dim strSerialNoName As String = ""
            Dim Partno As String = ""
            Dim intIsService As Integer
            If Not ds Is Nothing Then
                If (ds.Tables("POITDetail").Rows.Count > 0) Then
                    intSaleOrderid = ds.Tables(0).Rows(0)("SaleOrderID")
                    strItem = ds.Tables(0).Rows(0)("ItemName")
                    intItemid = ds.Tables(0).Rows(0)("itemid")
                    dblRate = ds.Tables(0).Rows(0)("rate")
                    dblIDis = ds.Tables(0).Rows(0)("IDisPer")
                    dblCDis = ds.Tables(1).Rows(0)("CDisPer")
                    intRateType = ds.Tables(0).Rows(0)("RateType")
                    If intRateType = 1 Then
                        dblIDis = 0
                        dblCDis = 0
                        dblSalRate = ds.Tables(0).Rows(0)("rate")
                    Else
                        Dim stridis As Double = Val(dblRate) - (Val(dblRate) / 100 * Val(dblIDis))
                        dblSalRate = stridis - (stridis / 100 * Val(dblCDis))
                    End If

                    struom = ds.Tables(0).Rows(0)("uomname")
                    intuomid = ds.Tables(0).Rows(0)("uomid")
                    dblDeliveryQty = ds.Tables(0).Rows(0)("Deliverable_Qty")
                    dblAmount = Val(dblDeliveryQty) * Val(dblSalRate)
                    strUOMScale = ds.Tables(0).Rows(0)("uomsacle")
                    intsaleorderno = ds.Tables(0).Rows(0)("SaleOrderNO")

                    intPacking = RepNull(ds.Tables(0).Rows(0)("Packing"))
                    intSerialNoTyp = ds.Tables(0).Rows(0)("SerialNoType")
                    strSerialNoName = ds.Tables(0).Rows(0)("SerialNoName")
                    intSaleOrderDetID = ds.Tables(0).Rows(0)("SaleOrderDetailID")
                    Partno = ds.Tables(0).Rows(0)("PartNumber")
                    intIsService = ds.Tables(0).Rows(0)("IsService")
                    strItemDesc = ds.Tables(0).Rows(0)("ItemDesc")
                End If
            End If

            retstring = intSaleOrderid & "^" & _
                        strItem & "^" & _
                        intItemid & "^" & _
                        dblRate & "^" & _
                        dblIDis & "^" & _
                        dblCDis & "^" & _
                        dblSalRate & "^" & _
                        struom & "^" & _
                        intuomid & "^" & _
                        dblDeliveryQty & "^" & _
                        dblAmount & "^" & strUOMScale & "^" & _
                        intRateType & "^" & intsaleorderno & "^" & _
                        intPacking & "^" & intSerialNoTyp & "^" & _
                        strSerialNoName & "^" & intSaleOrderDetID & "^" & Partno & "^" & intIsService & "^" & strItemDesc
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
    Public Function fnGetSONOList(ByVal searchtext As String, ByVal customerid As Integer, ByVal hidid As Integer, ByVal strDate As String) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            Dim cv As New ConvertDtToStr
            Dim strparam As String
            Dim ret As String = ""
            strparam = dbac.fn_concat("NO", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 1)
            strparam &= dbac.fn_concat("CurrentYR", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
            strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, customerid, 1)
            strparam &= dbac.fn_concat("CurrentDCSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidid, 1)
            strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strDate, 0)
            astrSql.Add("sp_00440_S_SONO")
            astrtblnm.Add("AG")
            astrData.Add(strparam)
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
            If Not ds Is Nothing Then
                ret = cv.ConvertDtToStr(ds.Tables("AG"), "No", "SaleOrderID")
                If ret = "" Then
                    ret = "This Number is Not belong to this Customer"
                End If
            End If
            Return ret
        Catch ex As Exception
            Return "This Number is Not belong to this Customer"
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
Public Function fnGetPartNumberList(ByVal searchtext As String, ByVal no As String, ByVal customerid As Integer, ByVal hidid As Integer) As String
        Dim strparam As String
        Dim strdata
        Dim strsplit() As String
        Dim cv As New ConvertDtToStr
        Dim ret As String = ""

        strsplit = no.Split("/")
        strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(0), 1)
        If strsplit.Length > 1 Then
            strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(1), 1)
        Else
            strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
        End If
        'If InStr(searchtext, "/") Then
        '    strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(1), 1)
        'Else
        '    strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
        'End If
        strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
        strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, customerid, 1)
        strparam &= dbac.fn_concat("CurrentDCSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidid, 1)
        strparam &= dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 0)
        ds = dbac.fn_sp_DataSetTblNm("sp_00440_S_SalesOrderItems", strparam, "AG")
        If Not ds Is Nothing Then
            ret = cv.ConvertDtToStr(ds.Tables("AG"), "PartNumber", "SaleOrderDetailID")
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

        dt = CType(HttpContext.Current.Session("SessDCSales" & "_" & Guidid), DataTable)
        drRow = dbac.fn_UpdateDetail_Dt_DX(dt)
        If drRow.Length > 0 Then
            For intI As Integer = 0 To drRow.Length - 1
                strParams = dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strAsOnDate, 1)
                strParams &= dbac.fn_concat("FYear ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
                strParams &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drRow(intI)("ItemID"), 1)
                strParams &= dbac.fn_concat("skipROL", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1) 'skipROL = 1 -->Not To consider Re OrderLevel
                strParams &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                strParams &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.SALESDELIVERY, 0)

                arData.Add(strParams)
                arSQL.Add("SP_OL_00002_S_CheckStockAvail")
                arTblNm.Add("Stock" & CStr(intI))
            Next
            dsStock = dbac.fn_sp_DataSetTblNm(arSQL, arData, arTblNm)

            If Not dsStock Is Nothing Then
                For intLoop As Integer = 0 To drRow.Length - 1
                    If dsStock.Tables("Stock" & CStr(intLoop)).Rows.Count > 0 Then
                        If Val(drRow(intLoop)("Qty")) > dsStock.Tables("Stock" & CStr(intLoop)).Rows(0)("Stock") Then
                            strErrMsg &= drRow(intLoop)("PartNumber") & " already referred in Online Sales, So Check your current branch stock " & Chr(13)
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

            Dim dtDCSales As DataTable
            dtDCSales = CType(HttpContext.Current.Session("SessDCSales" & "_" & Guidid), DataTable)
            Dim dtSerialnoSummary As DataTable = CType(HttpContext.Current.Session("DT_SalesDeliverySNoSummary" & "_" & Guidid), System.Data.DataTable)
            'SerialNoType
            Dim drDCSal() As DataRow
            drDCSal = dtDCSales.Select("SerialNoType <>" & 0 & " AND ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
            For intIndexi = 0 To drDCSal.Length - 1
                For intIndexj = 0 To dtSerialnoSummary.Rows.Count - 1
                    If CInt(drDCSal(intIndexi)("ItemId")) = CInt(dtSerialnoSummary.Rows(intIndexj)("ItemId")) Then
                        bolSer = True
                        Exit For
                    End If
                Next
                If bolSer = False Then
                    If intAgainst = 1 Then
                        strErrMsg &= "This '" & drDCSal(intIndexi)("PartNumber") & "' Item Should be Serial No " & Chr(13)
                    Else
                        strErrMsg &= "This " & drDCSal(intIndexi)("SONo") & "- '" & drDCSal(intIndexi)("PartNumber") & "' Should be Serial No " & Chr(13)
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
Public Function GetContactdtl(ByVal strparam As String) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        Dim strparamsplit As String = strparam
        'Dim paramContactid() As String = strparamsplit(1).Split("$")
        Dim ret As String = ""
        Dim strEmail As String = ""
        Dim strPhone As String = ""
        Dim strcount As String = ""

        'strparam = dbac.fn_concat("MemberID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strparamsplit, 0)

        astrData.Add(strparam)
        astrSql.Add("SP_20374_S_ContactDetails")
        astrtblnm.Add("ContactDetails")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        If Not ds Is Nothing Then
            If ds.Tables("ContactDetails").Rows.Count > 0 Then

                strEmail = IIf(IsDBNull(ds.Tables("ContactDetails").Rows(0)("eMail")), "", ds.Tables("ContactDetails").Rows(0)("eMail"))
                strPhone = IIf(IsDBNull(ds.Tables("ContactDetails").Rows(0)("Phone")), "", ds.Tables("ContactDetails").Rows(0)("Phone"))
                '  strcount = ds.Tables("ContactDetails").Rows.Count
            End If
        End If

        Dim cv As New ConvertDtToStr
        ' ret = cv.ConvertDtToStr(ds.Tables("ContactDetails"), "Name", "ContactID")
        ret = strEmail & "$" & strPhone

        Return ret
    End Function
    <WebMethod(enableSession:=True)> _
    Public Function GetCustomerAddress(ByVal strParam As String) As String
        Dim strAdd1 As String = ""
        Dim strAdd2 As String = ""
        Dim strCity As String = ""
        Dim strPincode As String = ""
        Dim intStateID As Integer
        Dim intGSTApplicable As Integer
        Dim StrState As String = ""
        Dim StrGst As String = ""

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
                StrState = RepNull(ds2.Tables("CustAddress").Rows(0)("StateName"))
                StrGst = RepNull(ds2.Tables("CustAddress").Rows(0)("GST"))
            End If
        End If
        Return strAdd1 & "^" & strAdd2 & "^" & strCity & "^" & strPincode & "^" & intStateID & "^" & intGSTApplicable & "^" & StrState & "^" & StrGst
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

    '  <WebMethod(EnableSession:=True)> _
    'Public Function fnGetItemList(ByVal searchtest As String) As String
    '      Try
    '          Dim ds As Data.DataSet
    '          Dim astrData As New ArrayList
    '          Dim astrSql As New ArrayList
    '          Dim astrtblnm As New ArrayList
    '          Dim cv As New ConvertDtToStr
    '          Dim ret As String = ""
    '          astrData.Add(dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
    '          astrSql.Add("[SP_ItemSearchItemName]")
    '          astrtblnm.Add("AG")

    '          If Not ds Is Nothing Then
    '              ret = cv.ConvertDtToStr(ds.Tables("ag"), "PartNumber", "itemid")
    '          End If
    '          Return ret
    '      Catch ex As Exception
    '          Return ex.Message
    '      End Try
    '  End Function
    <WebMethod(EnableSession:=True)> _
  Public Function fnGetItemList(ByVal searchtext As String, ByVal no As String, ByVal customerid As Integer, ByVal hidid As Integer, ByVal Against As Integer) As String
        Dim strparam As String
        Dim strdata
        Dim strsplit() As String
        Dim cv As New ConvertDtToStr
        Dim ret As String = ""

        strsplit = no.Split("/")
        strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(0), 1)
        If strsplit.Length > 1 Then
            strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(1), 1)
        Else
            strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
        End If
        'If InStr(searchtext, "/") Then
        '    strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(1), 1)
        'Else
        '    strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
        'End If
        strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
        strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, customerid, 1)
        strparam &= dbac.fn_concat("CurrentDCSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidid, 1)
        strparam &= dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 0)
        If Against = 1 Then
            strparam = dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_ItemSearchItemName", strparam, "AG")
            If Not ds Is Nothing Then
                ret = cv.ConvertDtToStr(ds.Tables("ag"), "PartNumber", "itemid")
            End If
        Else
            ds = dbac.fn_sp_DataSetTblNm("sp_00440_S_SalesOrderItems_ItemName", strparam, "AG")
            If Not ds Is Nothing Then
                ret = cv.ConvertDtToStr(ds.Tables("AG"), "PartNumber", "SaleOrderDetailID")
            End If
        End If
      
        Return ret
    End Function

End Class
