Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class DCPurchaseService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    'Dim dbac As New DBAccess.DBAccess()
    Dim dbac As New ClsDBAccess.ClsDBAccess
    Dim strResult As String = ""
    Dim lngSearchList As New SearchList
    Dim Guidid As String = ""
    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Try
            If strparam = "" Then
                Return ""
            End If
            Dim Dvaq() As Data.DataRow
            Dim intCnt As Integer
            Dim ds As New DataSet
            Dim strMessage As String
            Dim hidpodate As Date
            Dim dt As System.Data.DataTable
            Dim STRDATA As String, ardata As New ArrayList
            Dim ardatadet As New ArrayList
            Dim arsql As New ArrayList
            Dim arsqldet As New ArrayList
            Dim strretval As String = ""
            Dim strUomCtrl As String
            Dim strErrMsgSerialNo As String = ""

            Dim j As Integer
            Dim totalqty As Double = 0
            Dim totalamt As Double = 0
            Dim intStockPointID As Integer = dbac.fn_StrRetVal(strparam, "StockPointID")

            Dim qtysplit() As String = strparam.Split("^")
            strparam = qtysplit(0)
            strUomCtrl = qtysplit(2)
            Guidid = qtysplit(3)

            dt = CType(HttpContext.Current.Session("SessDC" & "_" & Guidid), System.Data.DataTable)
            For j = 0 To dt.Rows.Count - 1
                totalqty += CDbl(dt.Rows(j)("Qty"))
                totalamt += CDbl(dt.Rows(j)("Amount"))
            Next
            '  Dim CurrentDate = Format(Now, "dd-MMM-yyyy")

            'SerialNo DataTable
            Dim dtSnoSummary As DataTable = CType(HttpContext.Current.Session("DT_DCPurchaseSNoSummary" & "_" & Guidid), DataTable)
            Dim drSno() As DataRow
            drSno = dbac.fn_UpdateDetail_Dt_DX(dtSnoSummary)

            strErrMsgSerialNo = fnSerialNoHandling()
            If strErrMsgSerialNo <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DCPURCHASE, "", "", 1, strErrMsgSerialNo)
                Return strErrMsgSerialNo
            End If

            strparam = dbac.fn_StrReplace(strparam, "BranchID", HttpContext.Current.Session("BranchID"))
            strparam = dbac.fn_StrReplace(strparam, "TotalQuantity", totalqty)
            strparam = dbac.fn_StrReplace(strparam, "TotalAmount", totalamt)
            strparam = dbac.fn_StrReplace(strparam, "CreatedOn", HttpContext.Current.Session("offset"))
            strparam = dbac.fn_StrReplace(strparam, "Created_ExecutiveID", HttpContext.Current.Session("empid"))
            strparam = dbac.fn_StrReplace(strparam, "UpdatedOn", "")
            strparam = dbac.fn_StrReplace(strparam, "Updated_ExecutiveID", "")
            'ardata.Add(strparam)
            ' arsql.Add("SP_00363_IU_tmDCPurchase")
            Dim i As Int16

            'Dim Dv As New Data.DataView
            'Dv = dt.DefaultView
            'Dv.RowFilter = "ICURRENT_AMD<>'D'"
            'Ramakrishnan checking Rate,BaseRate & BaseQty is > 0 17-Aug-2011
            Dim inti As Int16
            Dim strError As String = ""
            For inti = 0 To dt.Rows.Count - 1
                If CDbl(dt.Rows(inti)("Rate")) <= 0 Then
                    strError &= "" & dt.Rows(inti)("PartNumber") & " : " & " Rate Should be > 0 " & Chr(13)
                End If
            Next
            'If strError <> "" Then
            '    Return strError
            'End If
            If strUomCtrl = "1" Then
                For inti = 0 To dt.Rows.Count - 1
                    If CDbl(dt.Rows(inti)("BaseQty")) <= 0 Then
                        strError &= "" & dt.Rows(inti)("PartNumber") & " : " & " BaseQty Should be > 0 " & Chr(13)
                    End If
                Next
            End If
            'If strError <> "" Then
            '    Return strError
            'End If
            If strUomCtrl = "1" Then
                For inti = 0 To dt.Rows.Count - 1
                    If CDbl(dt.Rows(inti)("BaseRate")) <= 0 Then
                        strError &= "" & dt.Rows(inti)("PartNumber") & " : " & " BaseRate Should be > 0 " & Chr(13)
                    End If
                Next
            End If

            If strError <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DCPURCHASE, "", "", 1, strError)
                Return strError
            End If

            If totalqty <= 0 Then
                strretval = "Caution: It seems you have double clicked, here after kindly click once."
            End If

            If strretval <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DCPURCHASE, "", "", 1, strretval)
                Return strretval
            End If

            Dim intAgainst As Integer
            Dim astrAgainst() As String = strparam.Split("~")
            Dim astrAgainst2() As String = astrAgainst(5).Split("$")
            intAgainst = CInt(astrAgainst2(2))
            Dim astrpodate() As String = astrAgainst(4).Split("$")
            hidpodate = CDate(astrpodate(2))
            If intAgainst = 2 Then
                '  If intAgainst = 2 And qtysplit(1) = "0" Then
                Dim ChkResult As String = CheckQtyBeforeInsertUpdate("", "I", qtysplit(1), "0", intAgainst, "", hidpodate, strUomCtrl)
                If ChkResult <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DCPURCHASE, "", "", 1, ChkResult)
                    Return ChkResult
                End If
            End If

            dbac.OpenDatabase()
            dbac.BeginDBTransaction()
            Dim strResult1 As String
            Dim intDCPurchaseID As Integer
            Dim strDCPurchaseNoID As String
            ardata.Add(strparam)
            arsql.Add("SP_00363_IU_tmDCPurchase")
            ' strResult1 = dbac.fn_sp_ExecuteScalar("SP_00363_IU_tmDCPurchase", strparam)
            'Dim astrResult() As String = strResult1.Split(":")
            'intDCPurchaseID = Convert.ToInt16(astrResult(0))
            'strDCPurchaseNoID = Convert.ToInt16(astrResult(1))


            For i = 0 To dt.Rows.Count - 1
                Dim strID As String, strDetID As String

                If IsDBNull(dt.Rows(i)("POID")) Then
                    strID = ""
                ElseIf CStr(dt.Rows(i)("POID")) = "0" Or CStr(dt.Rows(i)("POID")) = "" Then
                    strID = ""
                Else
                    strID = dt.Rows(i)("POID")
                End If

                If IsDBNull(dt.Rows(i)("POItem_PODetailId_id")) Then
                    strDetID = ""
                ElseIf CStr(dt.Rows(i)("POItem_PODetailId_id")) = "0,0" Or CStr(dt.Rows(i)("POItem_PODetailId_id")) = "0" Then
                    strDetID = 0
                Else
                    Dim strPurID() As String
                    strPurID = dt.Rows(i)("POItem_PODetailId_id").ToString.Split(",")
                    strDetID = strPurID(0)
                End If
                STRDATA = dbac.fn_concat("DCPurchaseDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                ' STRDATA &= dbac.fn_concat("DCPurchaseID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intDCPurchaseID, 1)
                STRDATA &= dbac.fn_concat("DCPurchaseID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)

                STRDATA &= dbac.fn_concat("PurchaseOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strID, 1)
                STRDATA &= dbac.fn_concat("PurchaseOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDetID, 1)
                STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(i)("ItemId"), 1)
                STRDATA &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(i)("BaseRate"), 1)
                STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("BaseQty"), 1)
                STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(i)("Amount"), 1)
                STRDATA &= dbac.fn_concat("Quantity_Returned", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 1)
                STRDATA &= dbac.fn_concat("Quantity_Billed", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 1)
                STRDATA &= dbac.fn_concat("RateType", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, dt.Rows(i)("RateType"), 1)
                STRDATA &= dbac.fn_concat("Packing", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("Packing"), 1)
                STRDATA &= dbac.fn_concat("TransRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(i)("Rate"), 1)
                STRDATA &= dbac.fn_concat("TransQty", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(i)("Qty"), 1)
                STRDATA &= dbac.fn_concat("TransUOMID", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(i)("UOMId"), 1)
                STRDATA &= dbac.fn_concat("TransScale", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(i)("uomscale"), 0)
                ardata.Add(STRDATA)
                arsql.Add("SP_00364_IU_txDCPurchase")

                ' strResult = dbac.fn_sp_ExecuteScalar("SP_00364_IU_txDCPurchase", STRDATA)
                'Dim intDCPurchaseDetailID As Integer
                'intDCPurchaseDetailID = Val(strResult)
                Dim dQty As Double
                Dim strzer As Integer = 0
                Dim strfirst As Integer = 0
                dQty = dt.Rows(i)("Qty")

                Dim strDetData As String = ""
                'Dim strlength = dt.Rows(i)("POItem_PODetailId_id")
                'Dim StrGridItemId As Integer
                'Dim StrSerialItemId As Integer
                'Dim StrserialId As Integer
                If drSno.Length > 0 Then
                    Dim dSerialQty As Double = 0
                    For intj As Integer = 0 To drSno.Length - 1
                        'StrGridItemId = dt.Rows(0)("ItemId")
                        If strDetID = drSno(intj)("VoucherDetailID") And dt.Rows(i)("ItemId") = drSno(intj)("ItemID") Then
                            strDetData = dbac.fn_concat("VoucherSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(intj)("VoucherSerialID"), 1)
                            '  strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intDCPurchaseID, 1)
                            strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                            strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "Detautonumid", 1)

                            '  strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intDCPurchaseDetailID, 1)
                            strDetData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intj)("ItemID"), 1)
                            strDetData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drSno(intj)("SerialNo"), 1)
                            strDetData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("Quantity"), 1)
                            strDetData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.DCPURCHASE, 1)
                            strDetData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                            strDetData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intStockPointID, 0)
                            dSerialQty = dSerialQty + drSno(intj)("Quantity")
                            'strzer = drSno(0)("Quantity")
                            'strfirst = drSno(1)("Quantity")                          
                            '     strResult = dbac.fn_sp_ExecuteScalar("USP_S_10032_IU_DCPurSNoDet", strDetData)
                            'Dim str2 = "QTY2" & drSno(2)("Quantity")

                            ardatadet.Add(strDetData)
                            arsqldet.Add("USP_S_10032_IU_DCPurSNoDet")
                        End If
                    Next

                    If (dQty <> dSerialQty And Val(dt.Rows(i)("SerialNoType")) <> 3 And Val(dt.Rows(i)("SerialNoType")) <> 0) Then
                        strretval = "Serial No Qty does not match for " & CStr(dt.Rows(i)("PartNumber")) & "."
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DCPURCHASE, "", "", 1, strretval)
                        dbac.RollbackDBTransaction()
                        Return strretval
                    End If
                End If
            Next


            'Dim intAgainst As Integer

            'Dim astrAgainst() As String = strparam.Split("~")
            'Dim astrAgainst2() As String = astrAgainst(5).Split("$")
            'intAgainst = CInt(astrAgainst2(2))
            'Dim astrpodate() As String = astrAgainst(4).Split("$")
            'hidpodate = CDate(astrpodate(2))
            'If intAgainst = 2 Then
            '    '  If intAgainst = 2 And qtysplit(1) = "0" Then
            '    Dim ChkResult As String = CheckQtyBeforeInsertUpdate("", "I", qtysplit(1), "0", intAgainst, "", hidpodate, strUomCtrl)
            '    If ChkResult <> "" Then
            '        Return ChkResult
            '    End If
            'End If
            strResult1 = dbac.fn_InsMasDet_RetAutos11MDD_Session(arsql, arsqldet, ardata, ardatadet, "DCPurchase", dtSnoSummary)
            Dim strTraIDNOSplit() As String
            If strResult1.IndexOf(":") >= 1 Then
                dbac.CommitDBTransaction()
                strTraIDNOSplit = strResult1.Split(":")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.DCPURCHASE, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
                sb_SessClear()
            Else
                dbac.RollbackDBTransaction()
                Return strResult1
            End If


            'strResult = dbac.fn_InsMasDet_RetAutos(arsql, ardata)
            'If strResult.IndexOf(":") >= 1 Then
            '    Dim strTraIDNOSplit() As String = strResult.Split(":")
            '    dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.DCPURCHASE, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
            '    sb_SessClear()
            'End If

            Return strResult1

        Catch ex As Exception
            dbac.RollbackDBTransaction()
            'If ex.Message = "-100" Then
            '    Return ex.Message
            'Else
            Return ex.Message
            ' End If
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
        Dim strTraNo() As String = strparam.Split("^")
        strparam = strTraNo(0)
        Guidid = strTraNo(2)
        Dim strReturn As String
        Dim strVoucherID As String = dbac.fn_StrRetVal(strparam, "DCPurchaseID")
        Dim strStockPointID As String = dbac.fn_StrRetVal(strparam, "StockPointID")
        Dim strDate As String = dbac.fn_StrRetVal(strparam, "Date")
        Dim strQParam As String = ""
        Dim ardata As New ArrayList
        Dim arsql As New ArrayList
        Try

            Dim strTraID As String = dbac.fn_StrRetVal(strparam, "DCPurchaseID")

            Dim chkNevStockResult As String = CheckQtyBeforeInsertUpdateNevStock(strVoucherID, strStockPointID, strDate)
            If chkNevStockResult <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DCPURCHASE, strTraID, strTraNo(1), 3, chkNevStockResult)
                Return chkNevStockResult
            End If

            dbac.OpenDatabase()
            dbac.BeginDBTransaction()
            If Not HttpContext.Current.Session("DT_DCPurchaseSNoSummary" & "_" & Guidid) Is Nothing Then
                Dim strparamdel As String = ""
                Dim drSerialDelete() As DataRow
                Dim dtSerialDelete As DataTable = CType(HttpContext.Current.Session("DT_DCPurchaseSNoSummary" & "_" & Guidid), DataTable)
                drSerialDelete = dtSerialDelete.Select("ICURRENT_AMD='D'")
                If Not dtSerialDelete Is Nothing Then
                    If dtSerialDelete.Rows.Count > 0 Then
                        For inti As Integer = 0 To dtSerialDelete.Rows.Count - 1
                            strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtSerialDelete.Rows(inti)("HSerialID"), 1)
                            strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txDCPurchases_SerialNos", 0)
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
            strQParam = dbac.fn_concat("DCPurchaseID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 0)
            strResult = dbac.fn_sp_ExecuteScalar("SP_00365_D_tmDCPurchase", strQParam)


            'ardata.Add(dbac.fn_concat("DCPurchaseID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, srtVoucherID, 0))
            'arsql.Add("SP_00365_D_tmDCPurchase")
            'Dim chkNevStockResult As String = CheckQtyBeforeInsertUpdateNevStock(srtVoucherID, strStockPointID, strDate)
            'If chkNevStockResult <> "" Then
            '    Return chkNevStockResult
            'Else
            '    strReturn = dbac.fn_sp_Execute_Del(arsql, ardata)
            'End If
            'If strReturn = "1" And strReturn <> "-1" Then
            '    Dim strTraID As String = dbac.fn_StrRetVal(strparam, "DCPurchaseID")
            '    dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.DCPURCHASE, strTraID, strTraNo(1), 3)
            '    Return strReturn
            'End If

            If Not (Val(strVoucherID) > 0 And (strResult <> "-1" Or strResult <> "-100")) Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DCPURCHASE, strTraID, strTraNo(1), 3, strResult)
            End If

            If Val(strVoucherID) > 0 And (strResult <> "-1" Or strResult <> "-100") Then
                dbac.CommitDBTransaction()

                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.DCPURCHASE, strTraID, strTraNo(1), 3)
                sb_SessClear()
                Return strVoucherID
            Else
                dbac.RollbackDBTransaction()
                Return strResult
            End If
        Catch ex As Exception
            dbac.RollbackDBTransaction()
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
            Dim strUomCtrl As String
            Dim strretval As String = ""

            Dim qtysplit() As String = strparam.Split("^")
            strparam = qtysplit(0)
            strUomCtrl = qtysplit(3)
            Guidid = qtysplit(4)
            Dim stocksplit() As String = strparam.Split("~")

            Dim strSP() As String = stocksplit(12).Split("$")
            Dim strNewSP = strSP(2)
            Dim strparamdel As String
            Dim inti As Int16
            Dim strsplit
            Dim strVoucherID As String = dbac.fn_StrRetVal(strparam, "DCPurchaseID")
            'SerialNo DataTable
            Dim dtSnoSummary As DataTable = CType(HttpContext.Current.Session("DT_DCPurchaseSNoSummary" & "_" & Guidid), DataTable)
            Dim drSno() As DataRow
            'SerialNo Qty Validation Based on ItemGrid 13-Feb-15 Umai
            drSno = dbac.fn_UpdateDetail_Dt_NDX(dtSnoSummary)

            Dim strErrMsgSerialNo As String = ""
            strErrMsgSerialNo = fnSerialNoHandling()
            If strErrMsgSerialNo <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DCPURCHASE, strVoucherID, qtysplit(2), 2, strErrMsgSerialNo)
                Return strErrMsgSerialNo
            End If

            Dim j As Integer
            Dim totalqty As Double = 0
            Dim totalamt As Double = 0
            dt = CType(HttpContext.Current.Session("SessDC" & "_" & Guidid), System.Data.DataTable)

            For j = 0 To dt.Rows.Count - 1
                totalqty += CDbl(dt.Rows(j)("Qty"))
                totalamt += CDbl(dt.Rows(j)("Amount"))
            Next
            Dim CurrentDate = Format(Now, "dd-MMM-yyyy")

            strparam = dbac.fn_StrReplace(strparam, "BranchID", HttpContext.Current.Session("BranchID"))
            strparam = dbac.fn_StrReplace(strparam, "TotalQuantity", totalqty)
            strparam = dbac.fn_StrReplace(strparam, "TotalAmount", totalamt)
            strparam = dbac.fn_StrReplace(strparam, "CreatedOn", "")
            strparam = dbac.fn_StrReplace(strparam, "Created_ExecutiveID", "")
            strparam = dbac.fn_StrReplace(strparam, "UpdatedOn", HttpContext.Current.Session("offset"))
            strparam = dbac.fn_StrReplace(strparam, "Updated_ExecutiveID", HttpContext.Current.Session("empid"))

            ' ardata.Add(strparam)
            '  arsql.Add("SP_00363_IU_tmDCPurchase")

            Dim intAgainst As Int16
            Dim astrAgainst() As String = strparam.Split("~")
            Dim astrAgainst2() As String = astrAgainst(5).Split("$")
            intAgainst = CInt(astrAgainst2(2))
            Dim arstrparam As String() = strparam.Split("~")
            Dim intDCID As Int64
            Dim hidpodate As Date
            Dim strDCID() As String = arstrparam(0).Split("$")
            intDCID = CInt(strDCID(2))
            Dim astrpodate() As String = arstrparam(4).Split("$")
            hidpodate = CDate(astrpodate(2))

            Dim strRigthsSP() As String = qtysplit(1).Split("#") ' "Rights#Stocpoint"


            Dim strStockPointID As String = dbac.fn_StrRetVal(strparam, "StockPointID")
            Dim strDate As String = dbac.fn_StrRetVal(strparam, "Date")
            Dim strAgainst As String = dbac.fn_StrRetVal(strparam, "Against")

            'Govind(3 - Jan - 2011)

            If HttpContext.Current.Session("IsOnlineSales" & "_" & Guidid) = 1 And Val(strVoucherID) > 0 Then
                Dim strRtn As String = fnNegativeStock_WithOLSOPendingQty(dbac.fn_LocalDt(HttpContext.Current.Session("offset")), Val(strVoucherID))
                If strRtn <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DCPURCHASE, strVoucherID, qtysplit(2), 2, strRtn)
                    Return strRtn
                End If
            End If

            ' If strAgainst = 2 Then
            Dim chkNevStockResult As String = CheckQtyBeforeInsertUpdateNevStock(strVoucherID, strStockPointID, strDate)
            If chkNevStockResult <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DCPURCHASE, strVoucherID, qtysplit(2), 2, chkNevStockResult)
                Return chkNevStockResult
            End If
            ' End If


            'If intAgainst = 2 And strRigthsSP(0) = "0" Then
            '  If intAgainst = 2 Then
            Dim ChkResult As String = CheckQtyBeforeInsertUpdate(intDCID, "U", strRigthsSP(0), strRigthsSP(1), intAgainst, strNewSP, hidpodate, strUomCtrl)
            If ChkResult <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DCPURCHASE, strVoucherID, qtysplit(2), 2, ChkResult)
                Return ChkResult
            End If
            '   End If

            'Ramakrishnan checking Rate,BaseRate & BaseQty is > 0 17-Aug-2011
            Dim strError As String = ""
            For inti = 0 To dt.Rows.Count - 1
                If CDbl(dt.Rows(inti)("Rate")) <= 0 Then
                    strError &= "" & dt.Rows(inti)("PartNumber") & " : " & " Rate Should be > 0 " & Chr(13)
                End If
            Next
            'If strError <> "" Then
            '    Return strError
            'End If
            If strUomCtrl = "1" Then
                For inti = 0 To dt.Rows.Count - 1
                    If CDbl(dt.Rows(inti)("BaseQty")) <= 0 Then
                        strError &= "" & dt.Rows(inti)("PartNumber") & " : " & " BaseQty Should be > 0 " & Chr(13)
                    End If
                Next
            End If
            'If strError <> "" Then
            '    Return strError
            'End If
            If strUomCtrl = "1" Then
                For inti = 0 To dt.Rows.Count - 1
                    If CDbl(dt.Rows(inti)("BaseRate")) <= 0 Then
                        strError &= "" & dt.Rows(inti)("PartNumber") & " : " & " BaseRate Should be > 0 " & Chr(13)
                    End If
                Next
            End If
            If strError <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DCPURCHASE, strVoucherID, qtysplit(2), 2, strError)
                Return strError
            End If


            If totalqty <= 0 Then
                strretval = "Caution: It seems you have double clicked, here after kindly click once."
            End If
            If strretval <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DCPURCHASE, strVoucherID, qtysplit(2), 2, strretval)
                Return strretval
            End If

            dbac.OpenDatabase()
            dbac.BeginDBTransaction()

            If (Not HttpContext.Current.Session("SessDCID" & "_" & Guidid) Is Nothing) Then
                strparamdel = CType(HttpContext.Current.Session("SessDCID" & "_" & Guidid), String)
                If strparamdel.Trim <> "" Then
                    strsplit = strparamdel.Split(",")
                    For inti = 0 To UBound(strsplit)
                        strparamdel = dbac.fn_concat("DCPurchaseDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplit(inti), 0)
                        'ardata.Add(strparamdel)
                        'arsql.Add("SP_00366_D_txDCPurchase")
                        dbac.fn_sp_ExecuteScalar("SP_00366_D_txDCPurchase", strparamdel)
                    Next
                End If
            End If

            'serialNo Handling Table Deletion Item Qty Wise
            If (Not HttpContext.Current.Session("DT_DCPurchaseSerialNoID" & "_" & Guidid) Is Nothing) Then
                strparamdel = CType(HttpContext.Current.Session("DT_DCPurchaseSerialNoID" & "_" & Guidid), String)
                If strparamdel <> "" Then
                    strsplit = strparamdel.Split(",")
                    For inti = 0 To UBound(strsplit)
                        strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplit(inti), 1)
                        strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txDCPurchases_SerialNos", 0)
                        strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel)
                    Next
                End If
            End If

            If (Not HttpContext.Current.Session("DT_DCPurchaseSNoSummary" & "_" & Guidid) Is Nothing) Then
                Dim drSerialDelete() As DataRow
                Dim dtSerialDelete As DataTable = CType(HttpContext.Current.Session("DT_DCPurchaseSNoSummary" & "_" & Guidid), DataTable)
                drSerialDelete = dtSerialDelete.Select("ICURRENT_AMD='D'")
                For inti = 0 To drSerialDelete.Length - 1
                    strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSerialDelete(inti)("HSerialID"), 1)
                    strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txDCPurchases_SerialNos", 0)
                    strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel)
                Next
            End If

            Dim strResult1 As String = ""
            ' ''ardata.Add(strparam)
            ' ''arsql.Add("SP_00363_IU_tmDCPurchase")
            strResult1 = dbac.fn_sp_ExecuteScalar("SP_00363_IU_tmDCPurchase", strparam)

            Dim i As Int16
            Dim Dv() As Data.DataRow
            Dv = dbac.fn_UpdateDetail_Dt_NDX(dt)

          
            For i = 0 To Dv.Length - 1
                Dim strID As String, strDetID As String

                If IsDBNull(Dv(i)("POID")) Then
                    strID = ""
                ElseIf CStr(Dv(i)("POID")) = "0" Or CStr(Dv(i)("POID")) = "" Then
                    strID = ""
                Else
                    strID = Dv(i)("POID")
                End If

                If IsDBNull(Dv(i)("POItem_PODetailId_id")) Then
                    strDetID = ""
                ElseIf CStr(Dv(i)("POItem_PODetailId_id")) = "0,0" Or CStr(Dv(i)("POItem_PODetailId_id")) = "0" Then
                    strDetID = ""
                Else
                    Dim strPurID() As String
                    strPurID = Dv(i)("POItem_PODetailId_id").ToString.Split(",")
                    strDetID = strPurID(0)
                End If
                STRDATA = dbac.fn_concat("DCPurchaseDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(i)("DCPurDetailId"), 1)
                STRDATA &= arstrparam(0) & "~"
                STRDATA &= dbac.fn_concat("PurchaseOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strID, 1)
                STRDATA &= dbac.fn_concat("PurchaseOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDetID, 1)
                STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(i)("ItemId"), 1)
                STRDATA &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("BaseRate"), 1)
                STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("BaseQty"), 1)
                STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("Amount"), 1)
                STRDATA &= dbac.fn_concat("Quantity_Returned", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 1)
                STRDATA &= dbac.fn_concat("Quantity_Billed", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 1)
                STRDATA &= dbac.fn_concat("RateType", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Dv(i)("RateType"), 1)
                STRDATA &= dbac.fn_concat("Packing", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("Packing"), 1)
                STRDATA &= dbac.fn_concat("TransRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("Rate"), 1)
                STRDATA &= dbac.fn_concat("TransQty", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("Qty"), 1)
                STRDATA &= dbac.fn_concat("TransUOMID", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("UOMId"), 1)
                STRDATA &= dbac.fn_concat("TransScale", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("uomscale"), 0)
                'ardata.Add(STRDATA)
                'arsql.Add("SP_00364_IU_txDCPurchase")

                strResult = dbac.fn_sp_ExecuteScalar("SP_00364_IU_txDCPurchase", STRDATA)
                If Not IsNumeric(strResult) Then
                    dbac.RollbackDBTransaction()
                    Return strResult

                End If
                Dim intDCPurchaseDetailID As Integer
                intDCPurchaseDetailID = Val(strResult)
                Dim dQty As Double
                dQty = Dv(i)("Qty")
                If strDetID = "" Then strDetID = 0

                    Dim strDetData As String = ""
                    If drSno.Length > 0 Then
                        Dim dSerialQty As Double = 0
                        For intj As Integer = 0 To drSno.Length - 1
                            If strDetID = drSno(intj)("VoucherDetailID") And Dv(i)("ItemId") = drSno(intj)("ItemID") Then
                                strDetData = dbac.fn_concat("VoucherSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(intj)("VoucherSerialID"), 1)
                                strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                                strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intDCPurchaseDetailID, 1)
                                strDetData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intj)("ItemID"), 1)
                                strDetData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drSno(intj)("SerialNo"), 1)
                                strDetData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("Quantity"), 1)
                                strDetData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.DCPURCHASE, 1)
                                strDetData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                strDetData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 0)
                            dSerialQty = dSerialQty + drSno(intj)("Quantity")
                            strResult = dbac.fn_sp_ExecuteScalar("USP_S_10032_IU_DCPurSNoDet", strDetData)
                            End If
                        Next

                    If (dQty <> dSerialQty And Val(Dv(i)("SerialNoType")) <> 3 And Val(Dv(i)("SerialNoType")) <> 0) Then
                        strretval = "Serial No Qty does not match for " & CStr(Dv(i)("PartNumber")) & "."
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DCPURCHASE, strVoucherID, qtysplit(2), 2, strretval)
                        dbac.RollbackDBTransaction()
                        Return strretval
                    End If
                    End If
            Next


            '' strResult = dbac.fn_sp_Execute(arsql, ardata)
            If Val(strVoucherID) > 0 And (strResult <> "-1" Or strResult <> "-100" Or IsNumeric(strResult)) Then
                dbac.CommitDBTransaction()
                Dim strTraID As String = dbac.fn_StrRetVal(strparam, "DCPurchaseID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.DCPURCHASE, strTraID, qtysplit(2), 2) 'strParamoldSP(2) is VoucherNO
                sb_SessClear()
                Return strVoucherID
            Else
                dbac.RollbackDBTransaction()
                Return strResult
            End If

            'If strResult = "1" And (strResult <> "-1" Or strResult <> "-100") Then
            '    Dim strTraID As String = dbac.fn_StrRetVal(strparam, "DCPurchaseID")
            '    dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.DCPURCHASE, strTraID, qtysplit(2), 2) 'qtysplit(2) is Transaction No
            '    sb_SessClear()
            'End If
            Return strResult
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
        Return ""
    End Function

    Sub sb_SessClear()

        'HttpContext.Current.Session("DCPurchaseflag") = Nothing
        HttpContext.Current.Session("SessDCID" & "_" & Guidid) = Nothing

        If Not (Session("SessDC" & "_" & Guidid) Is Nothing) Then
            Dim dt As Data.DataTable
            dt = CType(Session("SessDC" & "_" & Guidid), Data.DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessDC" & "_" & Guidid) = dt
        End If

        Session("DT_DCPurchaseSerialNoID" & "_" & Guidid) = Nothing
        Session("DCPurserialSummaryDelFlag" & "_" & Guidid) = Nothing

        If Not (Session("DT_DCPurchaseSerialNo" & "_" & Guidid) Is Nothing) Then
            Dim dts As DataTable
            dts = CType(Session("DT_DCPurchaseSerialNo" & "_" & Guidid), DataTable)
            dts.Rows.Clear()
            dts.AcceptChanges()
            Session("DT_DCPurchaseSerialNo" & "_" & Guidid) = dts
        End If

        If Not (Session("DT_DCPurchaseSNoSummary" & "_" & Guidid) Is Nothing) Then
            Dim dts As DataTable
            dts = CType(Session("DT_DCPurchaseSNoSummary" & "_" & Guidid), DataTable)
            dts.Rows.Clear()
            dts.AcceptChanges()
            Session("DT_DCPurchaseSNoSummary" & "_" & Guidid) = dts
        End If

    End Sub
    Private Function CheckQtyBeforeInsertUpdate(ByVal strDCPurchaseID As String, ByVal strmode As String, ByVal Rights As String, ByVal stockpointid As String, ByVal intAgainst As Int16, ByVal strNewSP As String, ByVal hiddate As Date, ByVal strUomCtrl As String) As String
        Try
            Dim ds As New System.Data.DataSet, dt As System.Data.DataTable
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList
            Dim strparam As String = ""
            Dim strPDetID As String
            Dim dtDate As New DataTable

            dt = CType(HttpContext.Current.Session("SessDc" & "_" & Guidid), System.Data.DataTable)
            Dim Dvaq() As Data.DataRow
            Dim intCnt As Integer

            'Dvaq = dbac.fn_UpdateDetail_Dt_X(dt)
            'To Ask Natan Sir this following changes
            Dvaq = dbac.fn_UpdateDetail_Dt_NDX(dt)
            ' Stock Checking During Updation Mode for Items Deleted and for all Items in Interface

            Dim dsDelItems As New System.Data.DataSet
            Dim dsStock As New System.Data.DataSet
            Dim strdata As String = ""
            Dim strMessage As String = ""

            If (strmode.ToLower = "u") Then
                'Checking for Deleted Items in Session
                Dim strparamdel As String
                Dim StrDCPurDelID() As String
                Dim StrDCPurDelID1 As String
                Dim intIndex As Int16
                If (Not HttpContext.Current.Session("SessDCID" & "_" & Guidid) Is Nothing) Then
                    strparamdel = CType(HttpContext.Current.Session("SessDCID" & "_" & Guidid), String)
                    If strparamdel.Trim <> "" Then
                        StrDCPurDelID = strparamdel.Split(",")
                        StrDCPurDelID1 = StrDCPurDelID(0)
                        For intIndex = 0 To UBound(StrDCPurDelID)
                            astrSql.Add("SP_00369_S_ItemDet")
                            strdata = dbac.fn_concat("DCPurDetId", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, StrDCPurDelID(intIndex), 0)
                            astrData.Add(strdata)
                            astrNme.Add("ItemDet" & intIndex)
                        Next
                        If (astrSql.Count > 0) Then
                            dsDelItems = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

                            astrSql.Clear()
                            astrData.Clear()
                            astrNme.Clear()
                            If Not dsDelItems Is Nothing Then
                                For intIndex = 0 To UBound(StrDCPurDelID)
                                    If (dsDelItems.Tables("ItemDet" & intIndex).Rows.Count > 0) Then
                                        strdata = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("branchid"), 1)
                                        strdata &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, stockpointid, 1)
                                        strdata &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                                        strdata &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("FinYear"), 1)
                                        strdata &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                                        strdata &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dsDelItems.Tables("ItemDet" & intIndex).Rows(0)("ItemId"), 1)
                                        strdata &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDCPurchaseID, 1)
                                        strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ModuleRights.ModuleEnumtype.DCPURCHASE, 1)
                                        strdata &= dbac.fn_concat("Optional_Voucher", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)
                                        astrData.Add(strdata)
                                        'astrSql.Add("SP_S_stock")
                                        astrSql.Add("sp_00841_S_Stock")
                                        astrNme.Add("stock" & CStr(intIndex))
                                    End If
                                Next
                            End If
                            If (astrSql.Count > 0) Then
                                dsStock = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                                astrSql.Clear()
                                astrData.Clear()
                                astrNme.Clear()
                                If Not dsStock Is Nothing Then
                                    strMessage = ""
                                    For intIndex = 0 To UBound(StrDCPurDelID)
                                        If dsStock.Tables("stock" & CStr(intIndex)).Rows.Count > 0 And dsDelItems.Tables("ItemDet" & intIndex).Rows.Count > 0 Then
                                            If dsStock.Tables("stock" & CStr(intIndex)).Rows(0)("stock") < 0 Then
                                                ' strMessage &= " Stock for " & dsDelItems.Tables("ItemDet" & intIndex).Rows(0)("PartNumber") & " (deleted) must be > " & dsDelItems.Tables("ItemDet" & intIndex).Rows(0)("Quantity") & Chr(13)
                                                strMessage &= dsDelItems.Tables("ItemDet" & intIndex).Rows(0)("PartNumber") & " :" & " Qty should be > = " & Math.Abs(dsDelItems.Tables("ItemDet" & intIndex).Rows(0)("Quantity"))
                                            End If
                                        End If
                                    Next
                                    If (strMessage.Trim <> "") Then
                                        HttpContext.Current.Session("SessDCID" & "_" & Guidid) = Nothing
                                        Return ModuleEnum.ModuleError.RELOAD & ",Reload the Voucher and Try Again " & Chr(13) & strMessage
                                    End If
                                Else
                                    HttpContext.Current.Session("SessDCID" & "_" & Guidid) = Nothing
                                    Return ModuleEnum.ModuleError.RELOAD & ",Reload the Voucher and Try Again"
                                End If ' stock
                            End If ' astrSql count >0
                        End If ' astrSql count >0
                    End If ' param del
                End If
                'Checking for Deleted Items in Session


                'Dvaq = dbac.fn_UpdateDetail_Dt_X(dt)
                Dvaq = dbac.fn_UpdateDetail_Dt_NDX(dt)
                'Stock  Checking for Items in Interface in Update Mode
                For intCnt = 0 To Dvaq.Length - 1

                    strdata = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("branchid"), 1)
                    strdata &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, stockpointid, 1)
                    strdata &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                    strdata &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("FinYear"), 1)
                    strdata &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                    strdata &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dvaq(intCnt)("ItemId"), 1)
                    strdata &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDCPurchaseID, 1)
                    strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ModuleRights.ModuleEnumtype.DCPURCHASE, 1)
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
                            If (stockpointid = strNewSP) Then
                                If Dvaq(intCnt)("BaseQty") + ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock") < 0 Then
                                    'strMessage &= " Stock for " & Dvaq(intCnt)("PartNumber") & " should be Greater than " & Dvaq(intCnt)("Qty") & Chr(13) ' " Current Stock -> " & ds.Tables("stock " & CStr(intCnt)).Rows(0)("stock") & Chr(13)
                                    'strMessage &= " Stock for " & Dvaq(intCnt)("PartNumber") & " should be Greater than " & Math.Abs(ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock")) & Chr(13)
                                    strMessage &= Chr(13) & Dvaq(intCnt)("PartNumber") & " :" & " Qty should be > = " & Math.Round(Math.Abs(ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock")), Dvaq(intCnt)("TransScale"))
                                End If
                            Else
                                If ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock") < 0 Then
                                    ' strMessage &= " Stock for " & Dvaq(intCnt)("PartNumber") & " should be Greater than " & Dvaq(intCnt)("Qty") & Chr(13) ' " Current Stock -> " & ds.Tables("stock " & CStr(intCnt)).Rows(0)("stock") & Chr(13)
                                    ' strMessage &= " Stock for " & Dvaq(intCnt)("PartNumber") & " should be Greater than " & Math.Abs(ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock")) & Chr(13)
                                    strMessage &= Chr(13) & Dvaq(intCnt)("PartNumber") & " :" & " Qty should be > = " & Math.Round(Math.Abs(ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock")), Dvaq(intCnt)("TransScale"))
                                End If
                            End If
                        End If
                    Next
                    If (strMessage.Length > 0) Then
                        Return strMessage & " (To avoid -ve stock) "
                    End If
                End If
                'Stock  Checking for Items in Interface in Update Mode
            End If ' Update Mode Checking
            ' Stock Checking During Updation Mode for Items Deleted and for all Items in Interface

            'shanthi
            If strDCPurchaseID <> "0" Then
                For intCnt = 0 To Dvaq.Length - 1
                    If strDCPurchaseID <> "0" Then
                        ds = Nothing
                        strdata = dbac.fn_concat("DCPurchaseID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDCPurchaseID, 1)
                        strdata &= dbac.fn_concat("itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intCnt)("itemid"), 0)
                        ds = dbac.fn_sp_DataSetTblNm("sp_00369_S_DCRETBILLQty", strdata, "QtyRec")
                        If (Not ds Is Nothing) Then
                            If ds.Tables("QtyRec").Rows.Count > 0 Then
                                If CDbl(Dvaq(intCnt)("Qty")) < CDbl(ds.Tables("QtyRec").Rows(0)("QuantityReturned")) Then
                                    strMessage &= Chr(13) & Dvaq(intCnt)("PartNumber") & " : " & "Qty should be >= " & Math.Round(ds.Tables("QtyRec").Rows(0)("QuantityReturned"), Dvaq(intCnt)("uomscale"))
                                End If
                                If strUomCtrl = "1" Then
                                    If CDbl(Dvaq(intCnt)("BaseQty")) < CDbl(ds.Tables("QtyRec").Rows(0)("BaseQtyReturned")) Then
                                        strMessage &= Chr(13) & Dvaq(intCnt)("PartNumber") & " : " & "BaseQty should be >= " & Math.Round(ds.Tables("QtyRec").Rows(0)("BaseQtyReturned"), Dvaq(intCnt)("Baseuomscale"))
                                    End If
                                End If
                            End If
                        End If
                    End If
                Next
                If (strMessage.Length > 0) Then
                    Return strMessage & " (Billed + Returned) "
                End If
            End If
            'shanthi



            If (Rights = "0" And intAgainst = 2) Then
                If (intAgainst = 2) Then
                    For intCnt = 0 To Dvaq.Length - 1
                        If IsDBNull(Dvaq(intCnt)("POItem_PODetailId_id")) Then
                            strPDetID = ""
                        ElseIf CStr(Dvaq(intCnt)("POItem_PODetailId_id")) = "0,0" Or CStr(Dvaq(intCnt)("POItem_PODetailId_id")) = "0" Then
                            strPDetID = ""
                        Else
                            Dim strPurID() As String
                            strPurID = Dvaq(intCnt)("POItem_PODetailId_id").ToString.Split(",")
                            strPDetID = strPurID(0)
                        End If
                        strparam = dbac.fn_concat("PurchaseOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strPDetID, 1)
                        strparam &= dbac.fn_concat("CurrentDCPurchaseID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDCPurchaseID, 0)

                        astrData.Add(strparam)
                        astrSql.Add("SP_00368_S_DCPurchaseQty")
                        astrNme.Add(CStr(intCnt))
                    Next
                    'Ramakrishnan changed Qty Validation as Qty & BaseQty 16-Aug-2011
                    ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                    If Not ds Is Nothing Then
                        strMessage = ""
                        For intCnt = 0 To Dvaq.Length - 1

                            If ds.Tables(CStr(intCnt)).Rows.Count > 0 Then
                                If IsDBNull(Dvaq(intCnt)("POItem_PODetailId_id")) Then
                                    strPDetID = ""
                                ElseIf CStr(Dvaq(intCnt)("POItem_PODetailId_id")) = "0,0" Or CStr(Dvaq(intCnt)("POItem_PODetailId_id")) = "0" Then
                                    strPDetID = ""
                                Else
                                    Dim strPurID() As String
                                    strPurID = Dvaq(intCnt)("POItem_PODetailId_id").ToString.Split(",")
                                    strPDetID = strPurID(0)
                                End If

                                If strPDetID <> "" Then
                                    If Dvaq(intCnt)("Qty") > ds.Tables(CStr(intCnt)).Rows(0)("MaxTransQty") Or Dvaq(intCnt)("Qty") < ds.Tables(CStr(intCnt)).Rows(0)("MinQty") Then
                                        strMessage &= Chr(13) & Dvaq(intCnt)("PartNumber") & " : " & "Qty should be < = " & Math.Round(ds.Tables(CStr(intCnt)).Rows(0)("MaxTransQty"), CInt(Dvaq(intCnt)("uomscale"))) & " (Bal.Receivable Qty)"
                                    End If
                                End If

                                If strPDetID <> "" Then
                                    If strUomCtrl = "1" Then
                                        If Dvaq(intCnt)("BaseQty") > ds.Tables(CStr(intCnt)).Rows(0)("MaxQty") Or Dvaq(intCnt)("BaseQty") < ds.Tables(CStr(intCnt)).Rows(0)("MinQty") Then
                                            strMessage &= Chr(13) & Dvaq(intCnt)("PartNumber") & " : " & "BaseQty should be < = " & Math.Round(ds.Tables(CStr(intCnt)).Rows(0)("MaxQty"), CInt(Dvaq(intCnt)("Baseuomscale"))) & " (Bal.Receivable BaseQty)"
                                        End If
                                    End If
                                End If


                            End If

                        Next
                        If (strMessage.Length > 0) Then
                            Return strMessage
                        End If
                    Else
                        Return "Error! Qty Checking - Data Doesnt Exists in DataBase"
                    End If

                End If
            End If
            'shanthi

            '  shanthi 12-jan-2009 Date Checking Voucher Date > = PO Date
            If intAgainst = 2 Then
                Dim strdate As Date
                Dim arsqldate As New ArrayList
                Dim arstrdate As New ArrayList
                'Dvaq = dbac.fn_UpdateDetail_Dt_X(dt)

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
                                strMessage &= CStr(.Item(intCnt)("PONO")) & "/ " & Format(CDate(CStr(ds.Tables(CStr(intIndex)).Rows(0)("PODate"))), "dd-MMM-yyyy") & ","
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

            '   shanthi 12-jan-2009 Date Checking Voucher Date > = PO Date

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
            dt = CType(HttpContext.Current.Session("SessDc" & "_" & Guidid), System.Data.DataTable)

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
                    strData &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.DCPURCHASE, 1)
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

    Public Function PutValueInStrParam(ByVal strParam As String, ByVal ParamName As String, ByVal Value As String) As String

        Dim strPar() As String, intcnt As Integer, strRetpar As String = ""

        strPar = strParam.Split("~")

        For intcnt = 0 To strPar.Length - 1
            Dim strpn() As String = strPar(intcnt).Split("$")
            If strpn(0).ToLower = ParamName.ToLower Then
                strpn(2) = Value
                strPar(intcnt) = strpn(0) & "$" & strpn(1) & "$" & strpn(2)
            End If
        Next

        strRetpar = String.Join("~", strPar)

        Return strRetpar

    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function GetPOItemData(ByVal SearchText As String, ByVal strPONO As String, ByVal strSupID As String, ByVal strCurrDCID As String) As String
        Try
            Dim PONo As String = ""
            Dim POID As String = ""
            Dim POItem_PODetailId As String = ""
            Dim POItem_PODetailId_Id As String = ""
            Dim PartNumber As String = ""
            Dim ItemId As String = ""
            Dim ItemName As String = ""
            Dim DCPurDetailId As String = ""
            Dim Rate As String = ""
            Dim Qty As String = ""
            Dim UOM As String = ""
            Dim UOMId As String = ""
            Dim Amount As String = ""
            Dim Scale As String = ""
            Dim DelFlg As String = ""
            Dim msg As String = ""

            Dim dt As New DataTable

            Dim ds As New DataSet
            Dim arsql, ardata As New ArrayList
            Dim strparam As String = ""

            If Not strPONO.IndexOf("/") = -1 Then
                Dim stryearpo() As String
                stryearpo = strPONO.Split("/")

                strparam = dbac.fn_concat("No", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, stryearpo(0), 1)
                strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("BranchID"), 1)
                strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeSmallInt, stryearpo(1), 1)
                strparam &= dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strSupID, 1)
                strparam &= dbac.fn_concat("CurrentDCPurchaseID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strCurrDCID, 1)
                strparam &= dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, SearchText, 0)
            Else
                strparam = dbac.fn_concat("No", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strPONO, 1)
                strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("BranchID"), 1)
                strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("FinYear"), 1)
                strparam &= dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strSupID, 1)
                strparam &= dbac.fn_concat("CurrentDCPurchaseID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strCurrDCID, 1)
                strparam &= dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, SearchText, 0)
            End If

            ds = dbac.fn_sp_DataSetTblNm("SP_00371_S_PURORDERITEMS", strparam, "DCP")

            If Not ds Is Nothing Then
                Dim cv As New ConvertDtToStr, ret As String
                ret = cv.ConvertDtToStr(ds.Tables("DCP"), "PartNumber", "PurchaseOrderDetailID")
                Return ret
            Else
                Return "This " & strPONO & " Does not belong to this supplier"
            End If
        Catch ex As Exception
            Return ex.Message
        End Try

    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function GetPOItem_ItemsData(ByVal strPONOID As String, ByVal strSupID As String, ByVal strCurrDCID As String) As String
        Try
            Dim PONo As String = ""
            Dim POID As String = ""
            Dim POItem_PODetailId As String = ""
            Dim POItem_PODetailId_Id As String = ""
            Dim PartNumber As String = ""
            Dim ItemId As String = ""
            Dim ItemName As String = ""
            Dim DCPurDetailId As String = ""
            Dim Rate As String = ""
            Dim BaseRate As String = ""
            Dim Qty As String = ""
            Dim QtyReceived As String = ""
            Dim BaseQtyReceived As String = ""
            Dim BaseQty As String = ""
            Dim UOM As String = ""
            Dim BaseUOM As String = ""
            Dim UOMId As String = ""
            Dim BaseUOMId As String = ""
            Dim Amount As String = ""
            Dim Scale As String = ""
            Dim BaseScale As String = ""
            Dim DelFlg As String = ""
            Dim RateType As String = ""
            Dim podate As String
            Dim PODetailID As String = ""

            Dim Packing As String = ""
            Dim SerialnoType As String = ""
            Dim SerialNoName As String = ""

            Dim ret As String = ""
            Dim ds As DataSet = New DataSet()
            Dim strparam As String
            Dim strid() As String = strPONOID.Split(",")
            strparam = dbac.fn_concat("PurchaseOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strid(0), 1)
            strparam &= dbac.fn_concat("CurrentDCPurchaseID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strCurrDCID, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_00392_S_POItemsDet", strparam, "POD")

            If Not ds Is Nothing Then
                If (ds.Tables(0).Rows.Count > 0) Then
                    POItem_PODetailId_Id = strPONOID
                    ItemName = ds.Tables("POD").Rows(0)("ItemDesc")
                    PartNumber = ds.Tables("POD").Rows(0)("partnumber")
                    ItemId = ds.Tables("POD").Rows(0)("itemid")
                    Rate = Math.Round(ds.Tables("POD").Rows(0)("rate"), 2)
                    QtyReceived = Math.Round(ds.Tables("POD").Rows(0)("QtyReceived"), 2)
                    BaseQtyReceived = Math.Round(ds.Tables("POD").Rows(0)("BaseQtyReceived"), 2)
                    'If ds.Tables("POD").Rows(0)("QtyReceived") = 0 Then
                    BaseRate = Math.Round(ds.Tables("POD").Rows(0)("BaseRate"), 2)
                    BaseQty = Math.Round(ds.Tables("POD").Rows(0)("BaseQty"), ds.Tables("POD").Rows(0)("Baseuomscale"))
                    'Else
                    'BaseRate = 0
                    'BaseQty = 0
                    'End If
                    PODetailID = ds.Tables("POD").Rows(0)("PurchaseOrderDetailID")
                    UOM = ds.Tables("POD").Rows(0)("UOM")
                    BaseUOM = ds.Tables("POD").Rows(0)("BaseUOM")
                    UOMId = ds.Tables("POD").Rows(0)("UOMId")
                    BaseUOMId = ds.Tables("POD").Rows(0)("BaseUOMID")
                    Qty = Math.Round(ds.Tables("POD").Rows(0)("Qty"), ds.Tables("POD").Rows(0)("uomscale"))
                    Amount = Math.Round(ds.Tables("POD").Rows(0)("Rate") * ds.Tables("POD").Rows(0)("Qty"), 2)
                    Scale = ds.Tables("POD").Rows(0)("uomscale")
                    BaseScale = ds.Tables("POD").Rows(0)("Baseuomscale")
                    DelFlg = ds.Tables("POD").Rows(0)("DelFlg")
                    POID = ds.Tables("POD").Rows(0)("PurchaseOrderID")
                    POItem_PODetailId = ds.Tables("POD").Rows(0)("partnumber")
                    podate = ds.Tables("POD").Rows(0)("podate")
                    If Not IsDBNull(ds.Tables("POD").Rows(0)("RateType")) Then
                        RateType = ds.Tables("POD").Rows(0)("RateType")
                    Else
                        RateType = 0
                    End If

                    Packing = ds.Tables(0).Rows(0)("Packing")
                    SerialnoType = ds.Tables(0).Rows(0)("SerialNo_Type")
                    SerialNoName = ds.Tables(0).Rows(0)("SerialNoName")

                    ret = PONo & "^" & _
                    POID & "^" & _
                    POItem_PODetailId & "^" & _
                    POItem_PODetailId_Id & "^" & _
                    PartNumber & "^" & _
                    ItemId & "^" & _
                    ItemName & "^" & _
                    DCPurDetailId & "^" & _
                    Rate & "^" & _
                    BaseRate & "^" & _
                    Qty & "^" & _
                    BaseQty & "^" & _
                    UOM & "^" & _
                    BaseUOM & "^" & _
                    UOMId & "^" & _
                    BaseUOMId & "^" & _
                    Amount & "^" & _
                    Scale & "^" & _
                    BaseScale & "^" & _
                    DelFlg & "^" & _
                    RateType & "^" & _
                    podate & "^" & _
                    QtyReceived & "^" & _
                    BaseQtyReceived & "^" & _
                    Packing & "^" & _
                    SerialnoType & "^" & _
                    SerialNoName & "^" & _
                    PODetailID
                    Return ret

                End If
                Return ret
            End If

        Catch ex As Exception
            Return ex.Message
        End Try

    End Function
    <WebMethod(EnableSession:=True)> _
      Public Function GetItemsData(ByVal SearchText As String, ByVal strDate As String) As String
        Try
            Dim PONo As String = ""
            Dim POID As String = ""
            Dim POItem_PODetailId As String = ""
            Dim POItem_PODetailId_Id As String = ""
            Dim PartNumber As String = ""
            Dim ItemId As String = ""
            Dim ItemName As String = ""
            Dim DCPurDetailId As String = ""
            Dim Rate As String = ""
            Dim Qty As String = ""
            Dim UOM As String = ""
            Dim UOMId As String = ""
            Dim Amount As String = ""
            Dim Scale As String = ""
            Dim DelFlg As String = ""
            Dim RateType As String = ""
            Dim Packing As String = ""
            Dim SerialnoType As String = ""
            Dim SerialNoName As String = ""

            Dim intBUOMID As Int16 = 0
            Dim intBUOMScale As Int16 = 0
            Dim intBaseuomname As String = ""

            Dim ds As DataSet = New DataSet()
            Dim strparam As String
            Dim ret As String = ""

            strparam = dbac.fn_concat("itemcode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, SearchText, 1)
            strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strDate, 1)
            strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("BranchID"), 0)



            ds = dbac.fn_sp_DataSet("sp_00370_S_ItemsDet", strparam)


            If Not ds Is Nothing Then
                If (ds.Tables(0).Rows.Count > 0) Then
                    POItem_PODetailId_Id = "0," & ds.Tables(0).Rows(0)("itemid")
                    ItemName = ds.Tables(0).Rows(0)("itemdesc")
                    PartNumber = ds.Tables(0).Rows(0)("PartNumber")
                    ItemId = ds.Tables(0).Rows(0)("itemid")
                    Rate = IIf(ds.Tables(0).Rows(0)("rate") = 0, "", ds.Tables(0).Rows(0)("rate"))
                    UOM = ds.Tables(0).Rows(0)("Tran_uomname")
                    UOMId = ds.Tables(0).Rows(0)("Tran_Uomid")
                    Qty = ""
                    Amount = ""
                    Scale = ds.Tables(0).Rows(0)("Tran_UOMScale")
                    DelFlg = 0
                    POItem_PODetailId = ds.Tables(0).Rows(0)("PartNumber")
                    PONo = 0
                    POID = 0

                    intBUOMID = ds.Tables(0).Rows(0)("uomid")
                    intBUOMScale = ds.Tables(0).Rows(0)("Scale")
                    intBaseuomname = ds.Tables(0).Rows(0)("uomname")

                    If Not IsDBNull(ds.Tables(0).Rows(0)("RateType")) Then
                        RateType = ds.Tables(0).Rows(0)("RateType")
                    Else
                        RateType = 0
                    End If

                    Packing = ds.Tables(0).Rows(0)("Packing")
                    SerialnoType = ds.Tables(0).Rows(0)("SerialNo_Type")
                    SerialNoName = ds.Tables(0).Rows(0)("SerialNoName")

                    ret = PONo & "^" & _
                    POID & "^" & _
                    POItem_PODetailId & "^" & _
                    POItem_PODetailId_Id & "^" & _
                    PartNumber & "^" & _
                    ItemId & "^" & _
                    ItemName & "^" & _
                    DCPurDetailId & "^" & _
                    Rate & "^" & _
                    Qty & "^" & _
                    UOM & "^" & _
                    UOMId & "^" & _
                    Amount & "^" & _
                    Scale & "^" & _
                    DelFlg & "^" & _
                    RateType & "^" & _
                    intBUOMID & "^" & _
                    intBUOMScale & "^" & _
                    intBaseuomname & "^" & _
                    Packing & "^" & _
                    SerialnoType & "^" & _
                    SerialNoName
                    Return ret

                End If
                Return ret
            End If
            Return "Error"
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
       Public Function GetItemData(ByVal searchtest As String) As String
        Try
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
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function GetPOItemList(ByVal SearchText As String, ByVal strPONO As String, ByVal strSupID As String, ByVal strCurrDCID As String, ByVal cboAgainst As Integer) As String
        Try
            Dim PONo As String = ""
            Dim POID As String = ""
            Dim POItem_PODetailId As String = ""
            Dim POItem_PODetailId_Id As String = ""
            Dim PartNumber As String = ""
            Dim ItemId As String = ""
            Dim ItemName As String = ""
            Dim DCPurDetailId As String = ""
            Dim Rate As String = ""
            Dim Qty As String = ""
            Dim UOM As String = ""
            Dim UOMId As String = ""
            Dim Amount As String = ""
            Dim Scale As String = ""
            Dim DelFlg As String = ""
            Dim msg As String = ""

            Dim dt As New DataTable

            Dim ds As New DataSet
            Dim arsql, ardata As New ArrayList
            Dim strparam As String = ""
            If (cboAgainst = 1) Then
                strparam &= dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, SearchText, 0)
                ds = dbac.fn_sp_DataSetTblNm("SP_ItemSearchList", strparam, "AG")
                Dim cv As New ConvertDtToStr, ret As String
                ret = cv.ConvertDtToStr(ds.Tables("AG"), "ItemName", "itemid")
                Return ret
            Else

                If Not strPONO.IndexOf("/") = -1 Then
                    Dim stryearpo() As String
                    stryearpo = strPONO.Split("/")

                    strparam = dbac.fn_concat("No", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, stryearpo(0), 1)
                    strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("BranchID"), 1)
                    strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeSmallInt, stryearpo(1), 1)
                    strparam &= dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strSupID, 1)
                    strparam &= dbac.fn_concat("CurrentDCPurchaseID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strCurrDCID, 1)
                    strparam &= dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, SearchText, 0)
                Else
                    strparam = dbac.fn_concat("No", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strPONO, 1)
                    strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("BranchID"), 1)
                    strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("FinYear"), 1)
                    strparam &= dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strSupID, 1)
                    strparam &= dbac.fn_concat("CurrentDCPurchaseID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strCurrDCID, 1)
                    strparam &= dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, SearchText, 0)
                End If
                ds = dbac.fn_sp_DataSetTblNm("SP_00371_S_PURORDERITEMSList", strparam, "DCP")

                If Not ds Is Nothing Then
                    Dim cv As New ConvertDtToStr, ret As String
                    ret = cv.ConvertDtToStr(ds.Tables("DCP"), "ItemName", "PurchaseOrderDetailID")
                    Return ret
                Else
                    Return "This " & strPONO & " Does not belong to this supplier"
                End If
            End If

            
        Catch ex As Exception
            Return ex.Message
        End Try

    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function GetPONO(ByVal strPONO As String, ByVal strSupID As String, ByVal strCurrDCID As String, ByVal strDate As String) As String

        Try
            Dim dt As New DataTable
            Dim ds As New DataSet
            Dim arsql, ardata As New ArrayList
            Dim strparam As String = ""

            If Not strPONO.IndexOf("/") = -1 Then
                Dim stryearpo() As String
                stryearpo = strPONO.Split("/")

                strparam = dbac.fn_concat("No", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, stryearpo(0), 1)
                strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("BranchID"), 1)
                strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeSmallInt, stryearpo(1), 1)
                strparam &= dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strSupID, 1)
                strparam &= dbac.fn_concat("CurrentDCPurchaseID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strCurrDCID, 1)
                strparam &= dbac.fn_concat("VDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strDate, 0)

            Else
                strparam = dbac.fn_concat("No", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strPONO, 1)
                strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("BranchID"), 1)
                strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("FinYear"), 1)
                strparam &= dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strSupID, 1)
                strparam &= dbac.fn_concat("CurrentDCPurchaseID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strCurrDCID, 1)
                strparam &= dbac.fn_concat("VDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strDate, 0)

            End If

            ds = dbac.fn_sp_DataSetTblNm("SP_00371_S_PURORDERS", strparam, "DCP")
            'ds = dbac.fn_sp_DataSetTblNm("sp_00372_S_PurOrders", strparam, "DCP")


            If Not ds Is Nothing Then
                Dim cv As New ConvertDtToStr, ret As String
                ret = cv.ConvertDtToStr(ds.Tables("DCP"), "PoNo", "PurchaseOrderID")
                If ret = "" Then
                    ret = "This Number is Not belong to this Supplier"
                End If
                Return ret
            Else
                Return "This Number is Not belong to this Supplier"
            End If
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

        dt = CType(HttpContext.Current.Session("SessDC" & "_" & Guidid), DataTable)

        'drRow = dbac.fn_UpdateDetail_Dt_DX(dt)
        drRow = dbac.fn_UpdateDetail_Dt_NDX(dt)

        If drRow.Length > 0 Then
            For intI As Integer = 0 To drRow.Length - 1
                strParams = dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strAsOnDate, 1)
                strParams &= dbac.fn_concat("FYear ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
                strParams &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drRow(intI)("ItemID"), 1)
                strParams &= dbac.fn_concat("skipROL", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1) 'skipROL = 1 -->Not To consider Re OrderLevel
                strParams &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                strParams &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.DCPURCHASE, 0)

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
                            If Val(drRow(intLoop)("BaseQty")) < Math.Abs(CDbl(dsStock.Tables("Stock" & CStr(intLoop)).Rows(0)("Stock"))) Then
                                'strErrMsg &= "PartNumber - " & drRow(intLoop)("PartNumber") & " - Qty Should be > =" & Math.Abs(CDbl(dsStock.Tables("Stock" & CStr(intLoop)).Rows(0)("Stock"))) & Chr(13)
                                strErrMsg &= "' PartNumber - " & drRow(intLoop)("PartNumber") & " ' already referred in Online Sales, So Check your current branch stock " & Chr(13)
                                'strErrMsg &= "' PartNumber - " & drRow(intLoop)("PartNumber") & " ' already referred in Online Sales, So Check your current branch stock (Qty should be > = " & Math.Abs(CDbl(dsStock.Tables("Stock" & CStr(intLoop)).Rows(0)("Stock"))) & ")" & Chr(13)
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
     Public Function GetItemList(ByVal searchtest As String) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            astrData.Add(dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
            astrSql.Add("SP_10304_s_ItemName_PartNumber")
            astrtblnm.Add("AG")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
            Dim cv As New ConvertDtToStr, ret As String
            ret = cv.ConvertDtToStr(ds.Tables("ag"), "ItemName", "ItemID")
            Return ret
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

            Dim dtPurchaseReceipt As DataTable = CType(HttpContext.Current.Session("SessDC" & "_" & Guidid), DataTable)
            Dim dtSerialnoSummary As DataTable = CType(HttpContext.Current.Session("DT_DCPurchaseSNoSummary" & "_" & Guidid), System.Data.DataTable)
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
                                        strErrMsg &= "This " & drPur1(intIndexi)("PartNumber") & " - " & drPurSer(intiS)("SerialNo") & " Serial No Already Exist " & Chr(13)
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
End Class
