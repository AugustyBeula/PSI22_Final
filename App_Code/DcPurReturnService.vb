Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class DcPurReturnService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    'Dim dbac As New DBAccess.DBAccess
    Dim dbac As New ClsDBAccess.ClsDBAccess

    Dim strResult As String = ""
    Dim strDetID As Int16
    Dim dt As New DataTable
    Dim modRights As New ModuleRights
    Dim lngSearchList As New SearchList
    Dim Guidid As String = ""
    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Try
            If strparam = "" Then
                Return ""
            End If
            Dim ardataDET As New ArrayList
            Dim arsqlDET As New ArrayList
            Dim strretval As String = ""
            Dim strPurRetNoID As String = ""
            Dim STRDATA As String, ardata As New ArrayList
            Dim arsql As New ArrayList
            Dim inti As Int16
            Dim strUomCtrl As String
            Dim qtysplit() As String = strparam.Split("^")
            strparam = qtysplit(0)
            strUomCtrl = qtysplit(2)
            Guidid = qtysplit(3)
            Dim stocksplit() As String = strparam.Split("~")
            Dim strstockparam As String
            Dim strErrMsgSerialNo As String
            '  Threading.Thread.Sleep(5000)
            '    strstockparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            strstockparam = stocksplit(7) & "~" '& "~" & stocksplit(2) & "~" & stocksplit(1)
            Dim dtSnoSummary As DataTable
            If (Not HttpContext.Current.Session("SessPurReturn" & "_" & Guidid) Is Nothing) Then
                Dim intj As Integer
                Dim totalqty As Decimal = 0
                Dim totalamt As Double = 0

                dtSnoSummary = CType(HttpContext.Current.Session("DT_DCPurRetSNoSummary" & "_" & Guidid), DataTable)
                Dim drSno() As DataRow
                drSno = dbac.fn_UpdateDetail_Dt_DX(dtSnoSummary)

                strErrMsgSerialNo = fnSerialNoHandling()
                If strErrMsgSerialNo <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DCPURCHASERETURN, "", "", 1, strErrMsgSerialNo)
                    Return strErrMsgSerialNo
                End If

                dt = CType(HttpContext.Current.Session("SessPurReturn" & "_" & Guidid), System.Data.DataTable)
                For intj = 0 To dt.Rows.Count - 1
                    totalqty += CDec(dt.Rows(intj)("Qty"))
                    totalamt += CDec(dt.Rows(intj)("Qty")) * CDbl(dt.Rows(intj)("Rate"))
                Next

                If totalqty <= 0 Then
                    strretval = "Caution: It seems you have double clicked, here after kindly click once."
                End If
                If strretval <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DCPURCHASERETURN, "", "", 1, strretval)
                    Return strretval
                End If

                strparam = strparam.Replace("totqty", totalqty)
                strparam = strparam.Replace("totamt", totalamt)
                strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))
                strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))

                'ardata.Add(strparam)
                'arsql.Add("SP_00371_I_MasPurret")


                Dim arDr() As DataRow
                Dim strRetval1 As String = ""
                If (Not HttpContext.Current.Session("SessPurReturn" & "_" & Guidid) Is Nothing) Then
                    dt = CType(HttpContext.Current.Session("SessPurReturn" & "_" & Guidid), System.Data.DataTable)
                    If dt.Rows.Count > 0 Then
                        arDr = dbac.fn_UpdateDetail_Dt_DX(dt)
                        For intj = 0 To arDr.Length - 1
                            If CDbl(arDr(intj)("Rate")) <= 0 Or CStr(arDr(intj)("Rate")) = "" Then
                                strRetval1 &= "DCNO :" & arDr(intj)("DCPurchaseNo") & " - " & arDr(intj)("DCPurItem_PurDetailId") & " - " & "  Rate Should be > 0 " & Chr(13)
                            End If
                            If strUomCtrl = "1" Then
                                If CDbl(arDr(intj)("BaseRate")) <= 0 Or CStr(arDr(intj)("BaseRate")) = "" Then
                                    strRetval1 &= "DCNO :" & arDr(intj)("DCPurchaseNo") & " - " & arDr(intj)("DCPurItem_PurDetailId") & " - " & "  BaseRate Should be > 0 " & Chr(13)
                                End If
                                If CDbl(arDr(intj)("BaseQty")) <= 0 Or CStr(arDr(intj)("BaseQty")) = "" Then
                                    strRetval1 &= "DCNO :" & arDr(intj)("DCPurchaseNo") & " - " & arDr(intj)("DCPurItem_PurDetailId") & " - " & "  BaseQty Should be > 0 " & Chr(13)
                                End If
                            End If
                        Next
                        If strRetval1 <> "" Then
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DCPURCHASERETURN, "", "", 1, strRetval1)
                            Return strRetval1
                        End If
                    End If
                End If

                Dim hiddcdate As Date
                Dim astrdcdate() As String = stocksplit(2).Split("$")
                hiddcdate = CDate(astrdcdate(2))


                'Govind 03-Jan-2011
                If HttpContext.Current.Session("IsOnlineSales" & "_" & Guidid) = 1 Then
                    Dim strRtn As String = fnCheckStock_WithOLSOPendingQty(dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 0)
                    If strRtn <> "" Then
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DCPURCHASERETURN, "", "", 1, strRtn)
                        Return strRtn
                    End If
                End If


                Dim ChkResult As String = CheckQtyBeforeInsertUpdate("0", strstockparam, qtysplit(1), "I", stocksplit(7) & "~", hiddcdate, strUomCtrl)
                If ChkResult <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DCPURCHASERETURN, "", "", 1, ChkResult)
                    Return ChkResult
                End If

                Dim strStockPointID As String = dbac.fn_StrRetVal(strparam, "StockPointID")
                Dim strDate As String = dbac.fn_StrRetVal(strparam, "PRDate")

                Dim chkOverAllFinYearCheck As String = CheckOverAllFinYear_QtyChecking(0, strStockPointID, strDate)
                If chkOverAllFinYearCheck <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DCPURCHASERETURN, "", "", 1, chkOverAllFinYearCheck)
                    Return chkOverAllFinYearCheck
                End If


                dbac.OpenDatabase()
                dbac.BeginDBTransaction()
                Dim intPurRetID As Integer
                ardata.Add(strparam)
                arsql.Add("SP_00371_I_MasPurret")
                '     strResult = dbac.fn_sp_ExecuteScalar("SP_00371_I_MasPurret", strparam)
                intPurRetID = Val(strResult)
                strPurRetNoID = strResult

                For inti = 0 To dt.Rows.Count - 1

                    'If IsDBNull(dt.Rows(inti)("DCPurItem_PurDetailId_Id")) Then
                    '    strDetID = ""
                    'ElseIf CStr(dt.Rows(inti)("DCPurItem_PurDetailId_Id")) = "-1" Or CStr(dt.Rows(inti)("DCPurItem_PurDetailId_Id")) = "0" Then
                    '    strDetID = ""
                    'Else
                    Dim strparamdata As String
                    Dim strsplit() As String
                    strparamdata = dt.Rows(inti)("DCPurItem_PurDetailId_Id")
                    'shan    strsplit = strparamdata.Split(":")
                    ' strDetID = strsplit(1)
                    'shan
                    ' strDetID = dt.Rows(inti)("DCPurItem_PurDetailId_Id")
                    ' End If

                    STRDATA = dbac.fn_concat("DCPurchaseReturnDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("DCPurReturnDetailId"), 1)
                    STRDATA &= dbac.fn_concat("DCPurchaseReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                    STRDATA &= dbac.fn_concat("DCPurchaseID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("DCPurchaseID"), 1)
                    STRDATA &= dbac.fn_concat("DCPurchaseDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("DCPurItem_PurDetailId_Id"), 1) 'shan strDetID
                    STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("ItemId"), 1)
                    STRDATA &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(inti)("BaseRate"), 1)
                    STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("BaseQty"), 1)
                    STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(inti)("Amount"), 1)
                    STRDATA &= dbac.fn_concat("Ratetype", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("Ratetype"), 1)
                    STRDATA &= dbac.fn_concat("Packing", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("Packing"), 1)
                    STRDATA &= dbac.fn_concat("Trans_Rate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(inti)("Rate"), 1)
                    STRDATA &= dbac.fn_concat("Trans_Qty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("Qty"), 1)
                    STRDATA &= dbac.fn_concat("TransUOMID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("UOMId"), 0)
                    ardata.Add(STRDATA)
                    arsql.Add("SP_00372_IU_TraPurret")
                    '   strResult = dbac.fn_sp_ExecuteScalar("SP_00372_IU_TraPurret", STRDATA)
                    Dim intPurRetDetailID As Integer
                    intPurRetDetailID = Val(strResult)
                    Dim dQty As Double
                    Dim strDetData As String = ""
                    dQty = dt.Rows(inti)("Qty")
                    If (drSno.Length > 0 And Val(dt.Rows(inti)("SerialNoType")) <> 0) Then
                        Dim dSerialQty As Double = 0
                        For intj = 0 To drSno.Length - 1
                            If dt.Rows(inti)("DCPurItem_PurDetailId_id") = drSno(intj)("VoucherDetailID") And dt.Rows(inti)("ItemId") = drSno(intj)("ItemID") Then
                                strDetData = dbac.fn_concat("VoucherSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(intj)("VoucherSerialID"), 1)
                                strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                                strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "Detautonumid", 1)
                                strDetData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intj)("ItemID"), 1)
                                strDetData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drSno(intj)("SerialNo"), 1)
                                strDetData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("Quantity"), 1)
                                strDetData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.DCPURCHASERETURN, 1)
                                strDetData &= dbac.fn_concat("EHSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("EHSerialID"), 1)
                                strDetData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                strDetData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 0)
                                dSerialQty = dSerialQty + drSno(intj)("Quantity")
                                '   strResult = dbac.fn_sp_ExecuteScalar("USP_S_10034_IU_DCPurRetSno", strDetData)
                                ardataDET.Add(strDetData)
                                arsqlDET.Add("USP_S_10034_IU_DCPurRetSno")
                            End If
                        Next

                        If (dQty <> dSerialQty And Val(dt.Rows(inti)("SerialNoType")) <> 3 And Val(dt.Rows(inti)("SerialNoType")) <> 0) Then
                            strretval = "Serial No Qty does not match for " & CStr(dt.Rows(inti)("Item_DetailId")) & "."
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DCPURCHASERETURN, "", "", 1, strretval)
                            dbac.RollbackDBTransaction()
                            Return strretval
                        End If
                    End If
                Next
                strPurRetNoID = dbac.fn_InsMasDet_RetAutos11MDD_Session(arsql, arsqlDET, ardata, ardataDET, "DcPurchaseReturn", dtSnoSummary)

                If strPurRetNoID.IndexOf(":") >= 1 Then
                    Dim strTraIDNOSplit() As String = strPurRetNoID.Split(":")
                    dbac.CommitDBTransaction()
                    dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.DCPURCHASERETURN, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
                    sb_SessClear()
                    Return strPurRetNoID
                Else
                    Return strPurRetNoID
                End If
            End If

            'strResult = dbac.fn_InsMasDet_RetAutos(arsql, ardata)
            'If strResult.IndexOf(":") >= 1 Then
            '    Dim strTraIDNOSplit() As String = strResult.Split(":")
            '    dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.DCPURCHASERETURN, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
            '    sb_SessClear()
            'End If
            'Return strResult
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
    Public Function CheckOverAllFinYear_QtyChecking(ByVal strVoucherID As String, ByVal strStockPointID As String, ByVal strDate As String) As String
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
                strdata = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                strdata &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 1)
                strdata &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                strdata &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                strdata &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                strdata &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intCnt)("ItemId"), 1)
                strdata &= dbac.fn_concat("VoucherModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.DCPURCHASERETURN, 0)

                astrData.Add(strdata)
                astrSql.Add("sp_00841_S_Stock")
                astrNme.Add("stockWithOut" & CStr(intCnt))
            Next

            'AsOn Date Stock Checking  - With Date(Current Stock)
            For intCnt = 0 To Dvaq.Length - 1
                strdata = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                strdata &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 1)
                strdata &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, strDate, 1)
                strdata &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                strdata &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                strdata &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intCnt)("ItemId"), 1)
                strdata &= dbac.fn_concat("VoucherModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.DCPURCHASERETURN, 0)

                astrData.Add(strdata)
                astrSql.Add("sp_00841_S_Stock")
                astrNme.Add("stockWith" & CStr(intCnt))
            Next

            'Over All Fin Year Stock Checking

            For intCnt = 0 To Dvaq.Length - 1
                strdata = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                strdata &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 1)
                strdata &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                strdata &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                strdata &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                strdata &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intCnt)("ItemId"), 1)
                strdata &= dbac.fn_concat("VoucherModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.DCPURCHASERETURN, 1)
                strdata &= dbac.fn_concat("Optional_Voucher", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)
                astrData.Add(strdata)
                astrSql.Add("sp_00841_S_Stock")
                astrNme.Add("stockOverFinYear" & CStr(intCnt))
            Next

            If (astrSql.Count > 0) Then
                ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                If Not ds Is Nothing Then
                    strMessage = ""
                    'Over All Stock Checking
                    If CDate(strDate) = CDate(dbac.fn_LocalDt(HttpContext.Current.Session("offset"))) Then
                        For intCnt = 0 To Dvaq.Length - 1
                            If ds.Tables("stockWithOut" & CStr(intCnt)).Rows.Count > 0 Then
                                If CDbl(ds.Tables("stockWithOut" & CStr(intCnt)).Rows(0)("Stock")) = 0 Then
                                    strMessage &= "DCPurReturn NO - " & Dvaq(intCnt)("DCPurchaseNo") & " - " & Dvaq(intCnt)("DCPurItem_PurDetailId") & " - Stock Not Available " & Chr(13)
                                ElseIf CDbl(Dvaq(intCnt)("Qty")) > ds.Tables("stockWithOut" & CStr(intCnt)).Rows(0)("Stock") Then
                                    strMessage &= "DCPurReturn NO - " & Dvaq(intCnt)("DCPurchaseNo") & " - " & Dvaq(intCnt)("DCPurItem_PurDetailId") & " - Qty Should be < =" & ds.Tables("stockWithOut" & CStr(intCnt)).Rows(0)("Stock") & "(Current Stock)" & Chr(13)
                                End If
                            Else
                                strMessage &= "DCPurReturn NO - " & Dvaq(intCnt)("DCPurchaseNo") & " - " & Dvaq(intCnt)("DCPurItem_PurDetailId") & " - Stock Not Available " & Chr(13)
                            End If
                        Next

                        If strMessage <> "" Then
                            Return strMessage
                        End If
                    End If

                    'Date wise Stock Checking
                    For intCnt = 0 To Dvaq.Length - 1

                        If ds.Tables("stockWith" & CStr(intCnt)).Rows.Count > 0 Then
                            If CDbl(Dvaq(intCnt)("Qty")) > ds.Tables("stockWith" & CStr(intCnt)).Rows(0)("Stock") Then
                                strMessage &= "DCPurReturn NO - " & Dvaq(intCnt)("DCPurchaseNo") & " - " & Dvaq(intCnt)("DCPurItem_PurDetailId") & " - No Stock Available as on " & strDate & "(Overall Stock = " & ds.Tables("stockWithOut" & CStr(intCnt)).Rows(0)("Stock") & ")" & Chr(13)
                            End If
                        Else
                            strMessage &= "DCPurReturn NO - " & Dvaq(intCnt)("DCPurchaseNo") & " - " & Dvaq(intCnt)("DCPurItem_PurDetailId") & " - No Stock Available as on " & strDate & Chr(13)
                        End If
                    Next

                    If strMessage <> "" Then
                        Return strMessage
                    End If

                End If

                'Over All Fin Year Stock Checking

                For intCnt = 0 To Dvaq.Length - 1
                    If ds.Tables("stockOverFinYear" & CStr(intCnt)).Rows.Count > 0 Then
                        If CDbl(ds.Tables("stockOverFinYear" & CStr(intCnt)).Rows(0)("Stock")) = 0 Then
                            strMessage &= "DCPurReturn NO - " & Dvaq(intCnt)("DCPurchaseNo") & " - " & Dvaq(intCnt)("DCPurItem_PurDetailId") & " - Stock Not Available " & Chr(13)
                        ElseIf CDbl(Dvaq(intCnt)("Qty")) > ds.Tables("stockOverFinYear" & CStr(intCnt)).Rows(0)("Stock") Then
                            strMessage &= "DCPurReturn NO - " & Dvaq(intCnt)("DCPurchaseNo") & " - " & Dvaq(intCnt)("DCPurItem_PurDetailId") & " - Qty Should be < =" & ds.Tables("stockOverFinYear" & CStr(intCnt)).Rows(0)("Stock") & "(Over All Fin Year Stock)" & Chr(13)
                        End If
                    Else
                        strMessage &= "DCPurReturn NO - " & Dvaq(intCnt)("DCPurchaseNo") & " - " & Dvaq(intCnt)("DCPurItem_PurDetailId") & " - Stock Not Available " & Chr(13)
                    End If
                Next

                If strMessage <> "" Then
                    Return strMessage
                End If

            End If

            Return strMessage
        Catch ex As Exception
            Return ex.Message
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
        Dim strReturn As String
        Dim strTraNo() As String = strparam.Split("^")
        strparam = strTraNo(0)
        Guidid = strTraNo(2)
        Dim strparamdel As String = ""
        Dim ardata As New ArrayList
        Dim arsql As New ArrayList
        Try
            dbac.OpenDatabase()
            dbac.BeginDBTransaction()

            Dim strTraID As String = dbac.fn_StrRetVal(strparam, "DCPurchaseReturnID")

            If Not HttpContext.Current.Session("DT_DCPurRetSNoSummary" & "_" & Guidid) Is Nothing Then
                Dim dtSerialDelete As DataTable = CType(HttpContext.Current.Session("DT_DCPurRetSNoSummary" & "_" & Guidid), DataTable)
                Dim drSerialDelete() As DataRow
                drSerialDelete = dbac.fn_UpdateDetail_Dt_X(dtSerialDelete)
                For inti As Integer = 0 To drSerialDelete.Length - 1
                    If drSerialDelete(inti)("HSerialID") > 0 Then
                        strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSerialDelete(inti)("HSerialID"), 1)
                        strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txDCPurchaseReturns_Serialnos", 0)
                        strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel)
                        If Not String.IsNullOrEmpty(strResult) Then
                            If strResult.Contains("already deleted") Then
                                Return strResult
                            End If
                        End If
                    End If
                Next
            End If

            strReturn = dbac.fn_sp_ExecuteScalar("sp_00378_D_DCPurchaseReturn", strparam)

            'If Not CInt(strReturn) >= 1 And strReturn <> "-1" Then
            '    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DCPURCHASERETURN, strTraID, strTraNo(1), 3, strResult)
            'End If

            If CInt(strReturn) >= 1 And strReturn <> "-1" Then
                dbac.CommitDBTransaction()
                'dbac.RollbackDBTransaction()
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.DCPURCHASERETURN, strTraID, strTraNo(1), 3)
                sb_SessClear()
                Return strReturn
            Else
                dbac.RollbackDBTransaction()
                Return strReturn
            End If
        Catch ex As Exception
            dbac.RollbackDBTransaction()
            Dim strTraID As String = dbac.fn_StrRetVal(strparam, "DCPurchaseReturnID")
            'Return "-1"
            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DCPURCHASERETURN, strTraID, strTraNo(1), 3, ex.Message)
            Return ex.Message
        End Try
        Return ""
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Dim STRDATA As String, ardata As New ArrayList, ardataDET As New ArrayList
        Dim arsql As New ArrayList, arsqlDET As New ArrayList
        Dim strparamdel As String
        Dim inti As Int16
        Try
            If strparam = "" Then
                Return ""
            End If

            Dim strretval As String = ""
            Dim strUomCtrl As String
            Dim qtysplit() As String = strparam.Split("^")
            strparam = qtysplit(0)
            strUomCtrl = qtysplit(3)
            Guidid = qtysplit(4)
            Dim RightsSP() As String = qtysplit(1).Split("#")
            Dim strsplit() As String = strparam.Split("~")
            Dim strstockparam As String
            Dim strDCPurRetID() As String
            Dim intPurRetID As Integer
            '  Threading.Thread.Sleep(5000)
            strDCPurRetID = strsplit(0).Split("$")
            Dim dtSnoSummary As DataTable
            'strstockparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            '   strstockparam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, RightsSP(1), 1)

            strstockparam = strsplit(7) & "~" '& "~" & strsplit(2) & "~" & strsplit(1)
            '  strstockparam &= strsplit(2) & "~" & strsplit(1)
            Dim strTraID As String = dbac.fn_StrRetVal(strparam, "DCPurchaseReturnID")
            If (Not HttpContext.Current.Session("SessPurReturn" & "_" & Guidid) Is Nothing) Then
                Dim intj As Integer
                Dim totalqty As Decimal = 0
                Dim totalamt As Double = 0

                dt = CType(HttpContext.Current.Session("SessPurReturn" & "_" & Guidid), System.Data.DataTable)
                For intj = 0 To dt.Rows.Count - 1
                    totalqty += CDec(dt.Rows(intj)("Qty"))
                    totalamt += CDec(dt.Rows(intj)("Qty")) * CDbl(dt.Rows(intj)("Rate"))
                Next
                If totalqty <= 0 Then
                    strretval = "Caution: It seems you have double clicked, here after kindly click once."
                End If
                If strretval <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DCPURCHASERETURN, strTraID, qtysplit(2), 2, strretval)
                    Return strretval
                End If

                dtSnoSummary = CType(HttpContext.Current.Session("DT_DCPurRetSNoSummary" & "_" & Guidid), DataTable)
                Dim drSno() As DataRow
                'SerialNo Qty Validation based on item grid 13-Feb-15 Umai
                drSno = dbac.fn_UpdateDetail_Dt_NDX(dtSnoSummary)
                Dim strErrMsgSerialNo As String = ""
                strErrMsgSerialNo = fnSerialNoHandling()
                If strErrMsgSerialNo <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DCPURCHASERETURN, strTraID, qtysplit(2), 2, strErrMsgSerialNo)
                    Return strErrMsgSerialNo
                End If

                Dim strdcpurret As String = strsplit(0)
                Dim hiddcdate As Date
                Dim astrdcdate() As String = strsplit(2).Split("$")
                hiddcdate = CDate(astrdcdate(2))

                Dim strVoucherID As String = dbac.fn_StrRetVal(strparam, "DCPurchaseReturnID")
                Dim strStockPointID As String = dbac.fn_StrRetVal(strparam, "StockPointID")
                Dim strDate As String = dbac.fn_StrRetVal(strparam, "PRDate")



                If HttpContext.Current.Session("IsOnlineSales" & "_" & Guidid) = 1 And Val(strVoucherID) Then
                    Dim strRtn As String = fnCheckStock_WithOLSOPendingQty(dbac.fn_LocalDt(HttpContext.Current.Session("offset")), Val(strVoucherID))
                    If strRtn <> "" Then
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DCPURCHASERETURN, strTraID, qtysplit(2), 2, strRtn)
                        Return strRtn
                    End If
                End If


                'Dim ChkResult As String = CheckQtyBeforeInsertUpdate(strDCPurRetID(2), strstockparam, qtysplit(1), "U")
                Dim strStockPoint As String = dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, RightsSP(1), 1)
                Dim ChkResult As String = CheckQtyBeforeInsertUpdate(strDCPurRetID(2), strstockparam, RightsSP(0), "U", strStockPoint, hiddcdate, strUomCtrl)
                If ChkResult <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DCPURCHASERETURN, strTraID, qtysplit(2), 2, ChkResult)
                    Return ChkResult
                End If

                Dim chkOverAllFinYearCheck As String = CheckOverAllFinYear_QtyChecking(strVoucherID, strStockPointID, strDate)
                If chkOverAllFinYearCheck <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DCPURCHASERETURN, strTraID, qtysplit(2), 2, chkOverAllFinYearCheck)
                    Return chkOverAllFinYearCheck
                End If

                Dim arDr() As DataRow
                Dim strRetval1 As String = ""
                If (Not HttpContext.Current.Session("SessPurReturn" & "_" & Guidid) Is Nothing) Then
                    dt = CType(HttpContext.Current.Session("SessPurReturn" & "_" & Guidid), System.Data.DataTable)
                    If dt.Rows.Count > 0 Then
                        arDr = dbac.fn_UpdateDetail_Dt_DX(dt)
                        For intj = 0 To arDr.Length - 1
                            If CDbl(arDr(intj)("Rate")) <= 0 Or CStr(arDr(intj)("Rate")) = "" Then
                                strRetval1 &= "DCNO :" & arDr(intj)("DCPurchaseNo") & " - " & arDr(intj)("DCPurItem_PurDetailId") & " - " & "  Rate Should be > 0 " & Chr(13)
                            End If
                            If strUomCtrl = "1" Then
                                If CDbl(arDr(intj)("BaseRate")) <= 0 Or CStr(arDr(intj)("BaseRate")) = "" Then
                                    strRetval1 &= "DCNO :" & arDr(intj)("DCPurchaseNo") & " - " & arDr(intj)("DCPurItem_PurDetailId") & " - " & "  BaseRate Should be > 0 " & Chr(13)
                                End If
                                If CDbl(arDr(intj)("BaseQty")) <= 0 Or CStr(arDr(intj)("BaseQty")) = "" Then
                                    strRetval1 &= "DCNO :" & arDr(intj)("DCPurchaseNo") & " - " & arDr(intj)("DCPurItem_PurDetailId") & " - " & "  BaseQty Should be > 0 " & Chr(13)
                                End If
                            End If
                        Next
                        If strRetval1 <> "" Then
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DCPURCHASERETURN, strTraID, qtysplit(2), 2, strRetval1)
                            Return strRetval1
                        End If
                    End If
                End If

                dbac.OpenDatabase()
                dbac.BeginDBTransaction()

              
                strparam = strparam.Replace("totqty", totalqty)
                strparam = strparam.Replace("totamt", totalamt)
                'strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))
                'strparam = strparam.Replace("EID", "")
                strparam = strparam.Replace("dbdt", dbac.fn_LocalDtTime(Session("offset")))
                strparam = strparam.Replace("EXID", HttpContext.Current.Session("empid"))

                ardata.Add(strparam)
                arsql.Add("SP_00375_U_MasPurret")
                'ardata.Add(strparam)
                'arsql.Add("SP_00375_U_MasPurret")

                'Dim Dv As New Data.DataView
                'Dv = dt.DefaultView
                'Dv = dbac.fn_UpdateDetail(dt)

                If (Not HttpContext.Current.Session("SessPurReturnID" & "_" & Guidid) Is Nothing) Then
                    strparamdel = CType(HttpContext.Current.Session("SessPurReturnID" & "_" & Guidid), String)
                    If strparamdel.Trim <> "" Then
                        Dim strsplitdel() As String = strparamdel.Split(",")
                        For inti = 0 To UBound(strsplitdel)
                            strparamdel = dbac.fn_concat("DCPurReturnDetailId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplitdel(inti), 0)
                            ardata.Add(strparamdel)
                            arsql.Add("SP_00374_D_TraPurret")
                            'strResult = dbac.fn_sp_ExecuteScalar("SP_00374_D_TraPurret", strparamdel)
                        Next
                    End If
                End If


                Dim strDelID() As String
                Dim strDelParam As String
                Dim strDeleteRow() As Data.DataRow
                Dim dtDel As DataTable
                If (Not HttpContext.Current.Session("DT_DCPurRetSNoSummary" & "_" & Guidid) Is Nothing) Then
                    dtDel = CType(HttpContext.Current.Session("DT_DCPurRetSNoSummary" & "_" & Guidid), DataTable)
                    If dtDel.Rows.Count > 0 Then
                        strDeleteRow = dtDel.Select("ICURRENT_AMD='D'")
                        For inti = 0 To strDeleteRow.Length - 1
                            Dim strHserialID As String = strDeleteRow(inti)("HSerialID")
                            strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strHserialID, 1)
                            strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txDCPurchaseReturns_SerialNos", 0)
                            ' strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel)
                            ardata.Add(strparamdel)
                            arsql.Add("Usp_00003_D_SerialHistory")
                        Next
                    End If
                End If

                If (Not HttpContext.Current.Session("DT_SalesDCPurRetSerialNoID" & "_" & Guidid) Is Nothing) Then
                    strDelParam = HttpContext.Current.Session("DT_SalesDCPurRetSerialNoID" & "_" & Guidid)
                    strDelID = strDelParam.Split(",")
                    Dim strPrevDelid As String = ""
                    For inti = 0 To strDelID.Length - 1
                        If strPrevDelid <> strDelID(inti) Then
                            strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDelID(inti), 1)
                            strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txDCPurchaseReturns_SerialNos", 0)
                            '    strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel)
                            ardata.Add(strparamdel)
                            arsql.Add("Usp_00003_D_SerialHistory")
                            strPrevDelid = strDelID(inti)
                        End If
                    Next
                End If
             
                '  strResult = dbac.fn_sp_ExecuteScalar("SP_00375_U_MasPurret", strparam)
                ' intPurRetID = Val(strResult)
                '
                Dim Dv() As Data.DataRow
                Dv = dbac.fn_UpdateDetail_Dt_NDX(dt)
                For inti = 0 To Dv.Length - 1
                    If IsDBNull(Dv(inti)("DCPurItem_PurDetailId_Id")) Then
                        strDetID = ""
                    ElseIf CStr(Dv(inti)("DCPurItem_PurDetailId_Id")) = "-1" Or CStr(Dv(inti)("DCPurItem_PurDetailId_Id")) = "0" Then
                        strDetID = ""
                        ' Else
                        'Dim strparamdata As String
                        'Dim strparamsplit() As String
                        'strparamdata = Dv(inti)("DCPurItem_PurDetailId_Id")
                        'strparamsplit = strparamdata.Split(":")
                        'strDetID = strparamsplit(0)
                    End If

                    STRDATA = dbac.fn_concat("DCPurchaseReturnDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(inti)("DCPurReturnDetailId"), 1)
                    STRDATA &= strsplit(0) & "~"
                    STRDATA &= dbac.fn_concat("DCPurchaseID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(inti)("DCPurchaseID"), 1)
                    STRDATA &= dbac.fn_concat("DCPurchaseDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(inti)("DCPurItem_PurDetailId_Id"), 1)  'strDetID
                    STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(inti)("ItemId"), 1)
                    STRDATA &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(inti)("BaseRate"), 1)
                    STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(inti)("BaseQty"), 1)
                    STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(inti)("Amount"), 1)
                    STRDATA &= dbac.fn_concat("Ratetype", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(inti)("Ratetype"), 1)
                    STRDATA &= dbac.fn_concat("Packing", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(inti)("Packing"), 1)
                    STRDATA &= dbac.fn_concat("Trans_Rate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(inti)("Rate"), 1)
                    STRDATA &= dbac.fn_concat("Trans_Qty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(inti)("Qty"), 1)
                    STRDATA &= dbac.fn_concat("TransUOMID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(inti)("UOMId"), 0)

                    ardata.Add(STRDATA)
                    arsql.Add("SP_00372_IU_TraPurret")
                    ' strResult = dbac.fn_sp_ExecuteScalar("SP_00372_IU_TraPurret", STRDATA)

                    'If Not IsNumeric(strResult) Then
                    '    Return strResult
                    'End If
                    Dim dQty As Double
                    dQty = Dv(inti)("Qty")
                    Dim intPurRetDetailID As Integer
                    '  intPurRetDetailID = Val(strResult)

                    Dim strDetData As String = ""
                    ' If (intPurRetDetailID > 0 And Val(Dv(inti)("SerialNoType")) <> 0) Then
                    If (Val(Dv(inti)("SerialNoType")) <> 0) Then
                        If drSno.Length > 0 Then
                            Dim dSerialQty As Double = 0
                            For intj = 0 To drSno.Length - 1
                                If Dv(inti)("DCPurItem_PurDetailId_id") = drSno(intj)("VoucherDetailID") And Dv(inti)("ItemId") = drSno(intj)("ItemID") Then
                                    strDetData = dbac.fn_concat("VoucherSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(intj)("VoucherSerialID"), 1)
                                    strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                                    '   strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intPurRetDetailID, 1)
                                    strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "Detautonumid", 1)
                                    strDetData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intj)("ItemID"), 1)
                                    strDetData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drSno(intj)("SerialNo"), 1)
                                    strDetData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("Quantity"), 1)
                                    strDetData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.DCPURCHASERETURN, 1)
                                    strDetData &= dbac.fn_concat("EHSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("EHSerialID"), 1)
                                    strDetData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                    strDetData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 0)
                                    dSerialQty = dSerialQty + drSno(intj)("Quantity")

                                    ardataDET.Add(strDetData)
                                    arsqlDET.Add("USP_S_10034_IU_DCPurRetSno")
                                    '  strResult = dbac.fn_sp_ExecuteScalar("USP_S_10034_IU_DCPurRetSno", strDetData)
                                    'If Not IsNumeric(strResult) Then
                                    '    Return strResult
                                    'End If
                                End If
                            Next

                            If (dQty <> dSerialQty And Val(Dv(inti)("SerialNoType")) <> 3 And Val(Dv(inti)("SerialNoType")) <> 0) Then
                                strretval = "Serial No Qty does not match for " & CStr(Dv(inti)("Item_DetailId")) & "."
                                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DCPURCHASERETURN, strTraID, qtysplit(2), 2, strretval)
                                dbac.RollbackDBTransaction()
                                Return strretval
                            End If
                        End If
                    End If
                Next

                strResult = dbac.fn_InsMasDet_RetAutos11MDD_Session(arsql, arsqlDET, ardata, ardataDET, "DcPurchaseReturn", dtSnoSummary)
                If strResult.IndexOf(":") >= 1 AndAlso Not strResult.Contains("Already Exists") Then
                    Dim strTraIDNOSplit() As String = strResult.Split(":")
                    intPurRetID = strTraIDNOSplit(0)
                    If intPurRetID >= 1 Then
                        dbac.CommitDBTransaction()
                        dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.DCPURCHASERETURN, strTraID, qtysplit(2), 2) ' qtysplit(2) is voucherNO

                        sb_SessClear()
                        strResult = 1
                    End If
                End If
                Return strResult
            End If

            'If intPurRetID >= 1 Then
            '    dbac.CommitDBTransaction()
            '    dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.DCPURCHASERETURN, strTraID, qtysplit(2), 2) ' qtysplit(2) is voucherNO

            '    sb_SessClear()
            '    strResult = 1
            'End If
            'Return strResult
            '   End If


            'strResult = dbac.fn_sp_Execute(arsql, ardata)
            'If strResult = "1" And (strResult <> "-1" Or strResult <> "-100") Then
            '    Dim strTraID As String = dbac.fn_StrRetVal(strparam, "DCPurchaseReturnID")
            '    dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.DCPURCHASERETURN, strTraID, qtysplit(2), 2) 'qtysplit(2) is VoucherNO
            '    sb_SessClear()
            'End If
            'Return strResult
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
        Return ""
    End Function
    Sub sb_SessClear()
        HttpContext.Current.Session("SessPurReturnID" & "_" & Guidid) = Nothing
        If Not (Session("SessPurReturn" & "_" & Guidid) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("SessPurReturn" & "_" & Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessPurReturn" & "_" & Guidid) = dt
            HttpContext.Current.Session("SessPurReturnID" & "_" & Guidid) = Nothing
        End If

        HttpContext.Current.Session("DT_SalesPurRetSerialNoID" & "_" & Guidid) = Nothing
        HttpContext.Current.Session("serialPurRetSummDelFlag" & "_" & Guidid) = Nothing


        If Not (Session("DT_DCPurRetSerialNo" & "_" & Guidid) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("DT_DCPurRetSerialNo" & "_" & Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("DT_DCPurRetSerialNo" & "_" & Guidid) = dt
        End If
        If Not (Session("DT_DCPurRetSNoSummary" & "_" & Guidid) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("DT_DCPurRetSNoSummary" & "_" & Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("DT_DCPurRetSNoSummary" & "_" & Guidid) = dt
        End If
    End Sub
    Private Function CheckQtyBeforeInsertUpdate(ByVal strDCPurReturnID As String, ByVal stockparam As String, ByVal qtysplit As String, ByVal strmode As String, ByVal strstockpoint As String, ByVal hiddate As Date, ByVal strUomCtrl As String) As String

        Try
            Dim strMessage As String = ""
            Dim ds As New System.Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList
            Dim strparam As String = ""
            Dim strdata As String

            Dim Dvaq() As Data.DataRow
            Dim intCnt As Integer
            Dvaq = dbac.fn_UpdateDetail_Dt_X(dt)
            Dim strPurRetID() As String = strDCPurReturnID.Split("$")
            '' Checking for Deleted Items in Session
            'Dim dsDelItems As New DataSet
            'Dim dsStock As New DataSet


            astrSql.Clear()
            astrData.Clear()
            astrNme.Clear()
            For intCnt = 0 To Dvaq.Length - 1
                'strdata = dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                'strdata &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intCnt)("ItemId"), 1)
                '' strdata &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strPurRetID(2), 1)
                'strdata &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDCPurReturnID, 1)
                'strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ModuleRights.ModuleEnumtype.DCPURCHASERETURN, 0)
                'astrData.Add(stockparam & "~" & strdata)
                'astrSql.Add("SP_S_stock")
                'astrNme.Add("stock" & CStr(intCnt))

                strdata = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                strdata &= stockparam   'dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, stockpointid, 1)
                strdata &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                strdata &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                strdata &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                strdata &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intCnt)("ItemId"), 1)
                strdata &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDCPurReturnID, 1)
                strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.DCPURCHASERETURN, 0)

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
                        'Change stock checking into baseQty by Ramakrishnan 10-Aug-2011
                        If Dvaq(intCnt)("BaseQty") > ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock") Then
                            'strMessage &= "Return Qty for " & Dvaq(intCnt)("ItemName") & " should be < " & Dvaq(intCnt)("Qty") & "  Current Enterable Qty ->  " & ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock") & Chr(13)
                            strMessage &= Chr(13) & Dvaq(intCnt)("DCPurItem_PurDetailId") & " :" & " Qty should be < = " & Math.Round(Math.Abs(ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock")), CInt(Dvaq(intCnt)("UOMScale"))) & " (Available Stock) "
                        End If
                    Else
                        'strMessage &= "No Stock for " & Dvaq(intCnt)("ItemName") & Chr(13)
                        strMessage &= Chr(13) & Dvaq(intCnt)("DCPurItem_PurDetailId") & " : " & "No Stock"
                    End If
                Next
                If (strMessage.Trim <> "") Then
                    Return strMessage
                End If
            End If

            astrSql.Clear()
            astrData.Clear()
            astrNme.Clear()
            '   If qtysplit = "0" Then
            For intCnt = 0 To Dvaq.Length - 1
                ' Dim strit() As String = Dvaq(intCnt)("DCPurItem_PurDetailId_Id").ToString.Split(":")
                strparam = dbac.fn_concat("DCPurchaseDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intCnt)("DCPurItem_PurDetailId_Id"), 1)
                ' strparam &= dbac.fn_concat("DCPurchaseReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strPurRetID(2), 0)
                strparam &= dbac.fn_concat("DCPurchaseReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strDCPurReturnID, 0)
                astrData.Add(strparam)
                astrSql.Add("SP_00380_S_PurReturnRecQty")
                astrNme.Add(CStr(intCnt))
            Next
            '      End If
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
            If Not ds Is Nothing Then
                strMessage = ""
                '   If qtysplit = "0" Then
                For intCnt = 0 To Dvaq.Length - 1
                    If ds.Tables(CStr(intCnt)).Rows.Count > 0 Then
                        If Dvaq(intCnt)("Qty") > ds.Tables(CStr(intCnt)).Rows(0)("MaxQty") Then
                            strMessage &= Chr(13) & "DCNO :" & Dvaq(intCnt)("DCPurchaseNo") & " - " & Dvaq(intCnt)("DCPurItem_PurDetailId") & " - " & " Qty should be < = " & Math.Round(ds.Tables(CStr(intCnt)).Rows(0)("MaxQty"), CInt(Dvaq(intCnt)("Uomscale")))
                        End If
                        If strUomCtrl = "1" Then
                            If Dvaq(intCnt)("BaseQty") > ds.Tables(CStr(intCnt)).Rows(0)("MaxBaseQty") Then
                                strMessage &= Chr(13) & "DCNO :" & Dvaq(intCnt)("DCPurchaseNo") & " - " & Dvaq(intCnt)("DCPurItem_PurDetailId") & " - " & " BaseQty should be < = " & Math.Round(ds.Tables(CStr(intCnt)).Rows(0)("MaxBaseQty"), CInt(Dvaq(intCnt)("Baseuomscale")))
                            End If
                        End If
                    End If
                Next
                '  End If
                If (strMessage.Trim <> "") Then
                    Return strMessage & " (Bal.Returnable Qty)"
                End If
            End If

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
                Dim intIndex As Integer = 0
                For intCnt = 0 To .Count - 1
                    If strpoid <> CStr(.Item(intCnt)("DCPurchaseID")) Then
                        If hiddate < CDate(ds.Tables(CStr(intIndex)).Rows(0)("DCDate")) Then
                            strMessage &= CStr(.Item(intCnt)("DCPurchaseNO")) & "/ " & Format(CDate(CStr(ds.Tables(CStr(intIndex)).Rows(0)("DCDate"))), "dd-MMM-yyyy") & ","
                        End If
                        intIndex = intIndex + 1
                        strpoid = CStr(.Item(intCnt)("DCPurchaseID"))
                    End If
                Next
            End With
            If (strMessage.Length > 0) Then
                Return "Voucher Date Should be > = DC Purchase Date (DC :  " & Left(strMessage, strMessage.Length - 1) & " )"
            End If


            '   shanthi 12-jan-2009 Date Checking Voucher Date > = DC Date

            Return strMessage
            'End If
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
            Dim intitemid As Integer
            ds = dbac.fn_sp_DataSetTblNm("sp_00377_S_DCPurRetReableItemsDet", strparam, "DCPRetItems")

            Dim strName As String
            Dim dblUOMScale, dblBaseScale As Double
            Dim struom, strBaseUom As String
            Dim intuomid, intBaseUomId As Integer
            Dim intqty, intBaseQty, intRetQty As Double

            Dim Rate As Double = 0
            Dim intBaseRate As Double = 0

            Dim dblamount As Double = 0
            Dim txtDCPurchaseID, txtDCPurchaseDetailID, intratetype As Integer
            Dim strPacking As String
            Dim intSerialNoType As Integer
            Dim strSerialNoName As String = ""
            If Not ds Is Nothing Then
                If (ds.Tables("DCPRetItems").Rows.Count > 0) Then
                    txtDCPurchaseID = RepNull(ds.Tables("DCPRetItems").Rows(0)("DCPurchaseID"))
                    strItem = RepNull(ds.Tables("DCPRetItems").Rows(0)("partnumber"))
                    intitemid = RepNull(ds.Tables("DCPRetItems").Rows(0)("itemid"))
                    strName = RepNull(ds.Tables("DCPRetItems").Rows(0)("name"))
                    Rate = RepNull(ds.Tables("DCPRetItems").Rows(0)("rate"))
                    'intBaseRate = RepNull(ds.Tables("DCPRetItems").Rows(0)("BaseRate"))

                    dblUOMScale = RepNull(ds.Tables("DCPRetItems").Rows(0)("Uomscale"))
                    dblBaseScale = RepNull(ds.Tables("DCPRetItems").Rows(0)("Baseuomscale"))

                    struom = RepNull(ds.Tables("DCPRetItems").Rows(0)("uomname"))
                    intuomid = RepNull(ds.Tables("DCPRetItems").Rows(0)("uomid"))
                    strBaseUom = RepNull(ds.Tables("DCPRetItems").Rows(0)("BaseUom"))
                    intBaseUomId = RepNull(ds.Tables("DCPRetItems").Rows(0)("BaseUomId"))

                    intqty = RepNull(ds.Tables("DCPRetItems").Rows(0)("quantity"))
                    'intBaseQty = RepNull(ds.Tables("DCPRetItems").Rows(0)("BaseQty"))
                    'intRetQty = RepNull(ds.Tables("DCPRetItems").Rows(0)("QtyRet"))

                    intBaseRate = RepNull(ds.Tables("DCPRetItems").Rows(0)("BaseRate"))
                    intBaseQty = RepNull(ds.Tables("DCPRetItems").Rows(0)("BaseQty"))

                    dblamount = Format(RepNull(ds.Tables("DCPRetItems").Rows(0)("rate")) * RepNull(ds.Tables("DCPRetItems").Rows(0)("quantity")), "F")
                    txtDCPurchaseDetailID = RepNull(ds.Tables("DCPRetItems").Rows(0)("DCPurchaseDetailID"))
                    intratetype = RepNull(ds.Tables("DCPRetItems").Rows(0)("RateType"))
                    strPacking = RepNull(ds.Tables("DCPRetItems").Rows(0)("Packing"))
                    intSerialNoType = RepNull(ds.Tables("DCPRetItems").Rows(0)("SerialNoType"))
                    strSerialNoName = RepNull(ds.Tables("DCPRetItems").Rows(0)("SerialNoName"))
                End If
            End If
            'retstring = txtDCPurchaseID & "^" & strItem & "^" & intitemid & "^" & strName & "^" & Rate & "^" & dblUOMScale & "^" & struom & "^" & intuomid & "^" & intqty & "^" & dblamount & "^" & txtDCPurchaseDetailID & "^" & intratetype
            retstring = txtDCPurchaseID & "^" & _
                        strItem & "^" & _
                        intitemid & "^" & _
                        strName & "^" & _
                        Rate & "^" & _
                        dblUOMScale & "^" & _
                        struom & "^" & _
                        intuomid & "^" & _
                        intqty & "^" & _
                        dblamount & "^" & _
                        txtDCPurchaseDetailID & "^" & _
                        intratetype & "^" & _
                        intBaseRate & "^" & _
                        dblBaseScale & "^" & _
                        strBaseUom & "^" & _
                        intBaseUomId & "^" & _
                        intBaseQty & "^" & _
                        strPacking & "^" & _
                        intSerialNoType & "^" & _
                        strSerialNoName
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
    Public Function fnGetDCPurchaseList(ByVal searchtext As String, ByVal supplierid As Integer, ByVal hidid As Integer, ByVal strDate As String) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            Dim cv As New ConvertDtToStr
            Dim strparam As String
            Dim ret As String = ""
            strparam = dbac.fn_concat("Supplierid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, supplierid, 1)
            strparam &= dbac.fn_concat("DCPurchaseReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidid, 1)
            strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            strparam &= dbac.fn_concat("CurrentYR", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
            strparam &= dbac.fn_concat("NO", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, searchtext, 1)
            strparam &= dbac.fn_concat("VDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strDate, 0)
            astrSql.Add("SP_00163_S_DCNo")
            astrtblnm.Add("AG")
            astrData.Add(strparam)
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
            If Not ds Is Nothing Then
                ret = cv.ConvertDtToStr(ds.Tables("AG"), "No", "DCPurchaseID")
            End If
            If ret = "" Then
                ret = "This Number is Not belong to this Supplier"
            End If
            Return ret
        Catch ex As Exception
            Return "This Number is Not belong to this Supplier"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
      Public Function fnGetPartNumberList(ByVal searchtext As String, ByVal no As String, ByVal supplierid As Integer, ByVal hidid As Integer) As String
        Dim ds As New DataSet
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
        strparam &= dbac.fn_concat("DCPurchaseReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidid, 1)
        strparam &= dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 0)
        ds = dbac.fn_sp_DataSetTblNm("sp_00376_S_DCPurReturnItems", strparam, "AG")
        If Not ds Is Nothing Then
            ret = cv.ConvertDtToStr(ds.Tables("AG"), "PartNumber", "DCPurchaseDetailID")
        End If
        Return ret
    End Function
    <WebMethod(EnableSession:=True)> _
     Public Function fnGetItemList(ByVal searchtext As String, ByVal no As String, ByVal supplierid As Integer, ByVal hidid As Integer) As String
        Dim ds As New DataSet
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
        strparam &= dbac.fn_concat("DCPurchaseReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidid, 1)
        strparam &= dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 0)
        ds = dbac.fn_sp_DataSetTblNm("SP_00533_S_DCPRetItems", strparam, "AG")
        If Not ds Is Nothing Then
            ret = cv.ConvertDtToStr(ds.Tables("AG"), "ItemName", "DCPurchaseDetailID")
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

        dt = CType(HttpContext.Current.Session("SessPurReturn" & "_" & Guidid), DataTable)
        drRow = dbac.fn_UpdateDetail_Dt_DX(dt)
        If drRow.Length > 0 Then
            For intI As Integer = 0 To drRow.Length - 1
                strParams = dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strAsOnDate, 1)
                strParams &= dbac.fn_concat("FYear ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
                strParams &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drRow(intI)("ItemID"), 1)
                strParams &= dbac.fn_concat("skipROL", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1) 'skipROL = 1 -->Not To consider Re OrderLevel
                strParams &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                strParams &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.DCPURCHASERETURN, 0)

                arData.Add(strParams)
                arSQL.Add("SP_OL_00002_S_CheckStockAvail")
                arTblNm.Add("Stock" & CStr(intI))
            Next
            dsStock = dbac.fn_sp_DataSetTblNm(arSQL, arData, arTblNm)

            If Not dsStock Is Nothing Then
                For intLoop As Integer = 0 To drRow.Length - 1
                    If dsStock.Tables("Stock" & CStr(intLoop)).Rows.Count > 0 Then
                        If Val(drRow(intLoop)("Qty")) > dsStock.Tables("Stock" & CStr(intLoop)).Rows(0)("Stock") Then
                            'strErrMsg = "Part Num :: Few Qty in Reservation, you can use up to XX uom \n"
                            strErrMsg &= "' DCPurchase No -" & drRow(intLoop)("DCPurchaseNO") & " - " & drRow(intLoop)("DCPurItem_PurDetailId") & " ' already referred in Online Sales, So Check your current branch stock " & Chr(13)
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
            Dim dsSerial As New DataSet
            Dim intIndexi As Integer
            Dim intIndexj As Integer
            Dim bolSer As Boolean = False
            Dim strErrMsg As String = ""
            Dim strData As String = ""
            Dim arSql As New ArrayList
            Dim arData As New ArrayList
            Dim arTabNme As New ArrayList

            Dim dtDCPurRet As DataTable
            dtDCPurRet = CType(HttpContext.Current.Session("SessPurReturn" & "_" & Guidid), DataTable)
            Dim dtSerialnoSummary As DataTable = CType(HttpContext.Current.Session("DT_DCPurRetSNoSummary" & "_" & Guidid), System.Data.DataTable)
            'SerialNoType
            Dim drDCPurR() As DataRow
            drDCPurR = dtDCPurRet.Select("SerialNoType <>" & 0 & " AND ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
            For intIndexi = 0 To drDCPurR.Length - 1
                For intIndexj = 0 To dtSerialnoSummary.Rows.Count - 1
                    If CInt(drDCPurR(intIndexi)("ItemId")) = CInt(dtSerialnoSummary.Rows(intIndexj)("ItemId")) Then
                        bolSer = True
                        Exit For
                    End If
                Next
                If bolSer = False Then
                    ''If intAgainst = 1 Then
                    ''    strErrMsg &= "This '" & drDCPurR(intIndexi)("Item_DetailId") & "' Item Should be Serial No " & Chr(13)
                    ''Else
                    strErrMsg &= "This " & drDCPurR(intIndexi)("DCPurchaseNo") & "- '" & drDCPurR(intIndexi)("DCPurItem_PurDetailId") & "' Should be Serial No " & Chr(13)
                    ''End If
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
   Public Function GetDCPurchaseSerialNoItems(ByVal searchtest As String, ByVal intSerialNoItemID As Integer, ByVal intSerialNoItemType As Integer, ByVal intStockPointID As Integer, ByVal intVoucherID As Integer, ByVal intVoucherDetailID As Integer) As String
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
        strParam &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intVoucherID, 1)
        strParam &= dbac.fn_concat("VoucherDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intVoucherDetailID, 1)
        strParam &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.DCPURCHASE, 0)   REM DCPURCHASE ModuleId used for DCPurchase SerialNos
        astrData.Add(strParam)
        astrSql.Add("USP_S_10037_S_PurSerialNoList")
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

End Class
