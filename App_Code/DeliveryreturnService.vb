Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class DeliveryreturnService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    'Dim dbac As New DBAccess.DBAccess
    Dim dbac As New ClsDBAccess.ClsDBAccess
    Dim strResult As String = ""
    Dim strDetID As Int16
    Dim intResult As Integer
    Dim ds As New DataSet
    Dim dt As System.Data.DataTable
    Dim strRetval1 As String = ""
    Dim lngSearchList As New SearchList
    Dim Guidid As String = ""
    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        If strparam = "" Then
            Return ""
        End If

        Dim strretval As String = ""
        Dim strResult1 As String
        Dim STRDATA As String, ardata As New ArrayList
        Dim arsql As New ArrayList
        Dim ardataDET As New ArrayList
        Dim arsqlDET As New ArrayList

        '    Threading.Thread.Sleep(3000)

        Dim inti As Int16
        Dim qtysplit() As String = strparam.Split("^")
        Guidid = qtysplit(2)
        strparam = qtysplit(0)
        Dim stocksplit() As String = strparam.Split("~")
        Dim strstockparam As String
        'strstockparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
        strstockparam = stocksplit(7) & "~" '& stocksplit(2) & "~" & stocksplit(1)
        Dim intStockPointID As String = dbac.fn_StrRetVal(strparam, "StockPointID")
        Dim dtSnoSummary As DataTable
        Try

            If (Not HttpContext.Current.Session("SessDCSalesRet" & "_" & Guidid) Is Nothing) Then
                Dim intj As Integer
                Dim totalqty As Decimal = 0
                Dim totalamt As Double = 0

                dt = CType(HttpContext.Current.Session("SessDCSalesRet" & "_" & Guidid), System.Data.DataTable)
                For intj = 0 To dt.Rows.Count - 1
                    totalqty += CDec(dt.Rows(intj)("Qty"))
                    totalamt += CDbl(dt.Rows(intj)("Amount"))
                Next


                If totalqty <= 0 Then
                    strretval = "Caution: It seems you have double clicked, here after kindly click once."
                End If
                If strretval <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DELIVERYRETURN, "", "", 1, strretval)
                    Return strretval
                End If

                strparam = dbac.fn_StrReplace(strparam, "BranchID", HttpContext.Current.Session("BranchID"))
                strparam = dbac.fn_StrReplace(strparam, "TotalQuantity", totalqty)
                strparam = dbac.fn_StrReplace(strparam, "TotalAmount", totalamt)
                strparam &= dbac.fn_concat("CreatedExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)

                'SerialNo DataTable
                dtSnoSummary = CType(HttpContext.Current.Session("DT_DCSalesRetSNoSummary" & "_" & Guidid), DataTable)
                Dim drSno() As DataRow
                drSno = dbac.fn_UpdateDetail_Dt_DX(dtSnoSummary)
                Dim strErrMsgSerialNo As String = ""
                strErrMsgSerialNo = fnSerialNoHandling()
                If strErrMsgSerialNo <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DELIVERYRETURN, "", "", 1, strErrMsgSerialNo)
                    Return strErrMsgSerialNo
                End If

                Dim ChkResult As String = CheckQtyBeforeInsertUpdate(0, strstockparam, qtysplit(1), "I", stocksplit(7))
                If ChkResult <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DELIVERYRETURN, "", "", 1, ChkResult)
                    Return ChkResult
                End If

                'ardata.Add(strparam)
                'arsql.Add("SP_00501_I_tmDeliveryreturn")

                dbac.OpenDatabase()
                dbac.BeginDBTransaction()
                Dim intSalRetID As Long
                Dim strSalRetNoID As String
                ardata.Add(strparam)
                arsql.Add("SP_00501_I_tmDeliveryreturn")
                ' strResult1 = dbac.fn_sp_ExecuteScalar("SP_00501_I_tmDeliveryreturn", strparam)

                'Dim astrResult() As String = strResult1.Split(":")
                'intSalRetID = Convert.ToInt16(astrResult(0))
                'strSalRetNoID = Convert.ToInt16(astrResult(1))

                Dim Dv As New Data.DataView
                Dv = dt.DefaultView

                For inti = 0 To dt.Rows.Count - 1
                    Dim strDetailId_id_Split() As String = dt.Rows(inti)("DCSItem_DetailId_id").ToString.Split(":")

                    STRDATA = dbac.fn_concat("DCSaleReturnDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("DCSalesRetDetailId"), 1)
                    STRDATA &= dbac.fn_concat("DCSaleReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                    STRDATA &= dbac.fn_concat("DCSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("DCSaleID"), 1)
                    STRDATA &= dbac.fn_concat("DCSaleDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("DCSItem_DetailId_id"), 1)
                    STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("ItemId"), 1)
                    STRDATA &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(inti)("Rate"), 1)
                    STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("Qty"), 1)
                    STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(inti)("Rate") * dt.Rows(inti)("Qty"), 1)
                    STRDATA &= dbac.fn_concat("RateType", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, dt.Rows(inti)("RateType"), 1)
                    STRDATA &= dbac.fn_concat("Packing", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("Packing"), 0)
                    ardata.Add(STRDATA)
                    arsql.Add("SP_00502_IU_txdcDeliveryreturn")

                    '  strResult = dbac.fn_sp_ExecuteScalar("SP_00502_IU_txdcDeliveryreturn", STRDATA)
                    Dim intSalRetDetailID As Integer
                    intSalRetDetailID = Val(strResult)
                    Dim dQty As Double
                    dQty = dt.Rows(inti)("Qty")

                    Dim strDetData As String = ""
                    If drSno.Length > 0 Then
                        Dim dSerialQty As Double = 0
                        For intj = 0 To drSno.Length - 1
                            If dt.Rows(inti)("DCSItem_DetailId_id") = drSno(intj)("VoucherDetailID") And dt.Rows(inti)("ItemId") = drSno(intj)("ItemID") Then
                                strDetData = dbac.fn_concat("VoucherSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(intj)("VoucherSerialID"), 1)
                                strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                                strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "Detautonumid", 1)
                                strDetData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intj)("ItemID"), 1)
                                strDetData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drSno(intj)("SerialNo"), 1)
                                strDetData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("Quantity"), 1)
                                strDetData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.DELIVERYRETURN, 1)
                                strDetData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                strDetData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intStockPointID, 0)
                                dSerialQty = dSerialQty + drSno(intj)("Quantity")
                                ardataDET.Add(strDetData)
                                arsqlDET.Add("USP_S_10033_IU_DCSalesRetSNo")
                                '  strResult = dbac.fn_sp_ExecuteScalar("USP_S_10033_IU_DCSalesRetSNo", strDetData)
                            End If
                        Next

                        If (dQty <> dSerialQty And Val(dt.Rows(inti)("SerialNoType")) <> 3 And Val(dt.Rows(inti)("SerialNoType")) <> 0) Then
                            strretval = "Serial No Qty does not match for " & CStr(dt.Rows(inti)("PartNumber")) & "."
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DELIVERYRETURN, "", "", 1, strretval)
                            dbac.RollbackDBTransaction()
                            Return strretval
                        End If
                    End If
                Next
            End If
            strretval = dbac.fn_InsMasDet_RetAutos11MDD_Session(arsql, arsqlDET, ardata, ardataDET, "DeliveryReturn", dtSnoSummary)

            'strResult = dbac.fn_InsMasDet_RetAutos(arsql, ardata)
            If strretval.IndexOf(":") >= 1 Then
                dbac.CommitDBTransaction()
                Dim strTraIDNOSplit() As String = strretval.Split(":")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.DELIVERYRETURN, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
                sb_SessClear()
            Else
                dbac.RollbackDBTransaction()
                Return strretval
            End If

            Return strretval

            'If strResult = "-1" Then
            '    Return strResult
            'Else
            '    Return strResult
            'End If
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
        Try

            dbac.OpenDatabase()
            dbac.BeginDBTransaction()
            Dim strTraID As String = dbac.fn_StrRetVal(strparam, "DCSaleReturnID")

            If Not HttpContext.Current.Session("DT_DCSalesRetSNoSummary" & "_" & Guidid) Is Nothing Then
                Dim strparamdel As String = ""
                Dim drSerialDelete() As DataRow
                Dim dtSerialDelete As DataTable = CType(HttpContext.Current.Session("DT_DCSalesRetSNoSummary" & "_" & Guidid), DataTable)
                drSerialDelete = dtSerialDelete.Select("ICURRENT_AMD='D'")
                If Not dtSerialDelete Is Nothing Then
                    If dtSerialDelete.Rows.Count > 0 Then
                        For inti As Integer = 0 To dtSerialDelete.Rows.Count - 1
                            strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtSerialDelete.Rows(inti)("HSerialID"), 1)
                            strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txDCSaleReturns_SerialNos", 0)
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

            strReturn = (dbac.fn_sp_Execute("SP_00510_D_DeliveryReturn", strparam))

            ' ''ardata.Add(strparam)
            ' ''arsql.Add("SP_00510_D_DeliveryReturn")
            ' ''strReturn = dbac.fn_sp_Execute(arsql, ardata)

            If strReturn = "1" And strReturn <> "-1" Then
                dbac.CommitDBTransaction()
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.DELIVERYRETURN, strTraID, strTraNo(1), 3)
                sb_SessClear()
                Return strReturn
            End If

            Return strReturn
        Catch ex As Exception
            dbac.RollbackDBTransaction()
            Dim strTraID As String = dbac.fn_StrRetVal(strparam, "DCSaleReturnID")
            'Return "-1"
            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DELIVERYRETURN, strTraID, strTraNo(1), 3, ex.Message)
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        If strparam = "" Then
            Return ""
        End If
        Dim STRDATA As String, ardata As New ArrayList, ardataDET As New ArrayList, arsqlDET As New ArrayList
        Dim arsql As New ArrayList
        Dim inti As Int16
        Dim strparamdel As String
        Dim strsplit() As String
        Dim strretval As String = ""
        Dim qtysplit() As String = strparam.Split("^")
        strparam = qtysplit(0)
        Guidid = qtysplit(3)
        '  Threading.Thread.Sleep(3000)

        Dim RightsSP() As String = qtysplit(1).Split("#")
        Dim stocksplit() As String = strparam.Split("~")
        Dim strstockparam As String
        'strstockparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
        strstockparam = stocksplit(8) & "~" ' & stocksplit(3) & "~" & stocksplit(2)
        strsplit = strparam.Split("~")
        Dim intStockPointID As String = dbac.fn_StrRetVal(strparam, "StockPointID")
        Dim strErrMsgSerialNo As String = ""
        Dim strVoucherID As String
        Dim strTraID As String = dbac.fn_StrRetVal(strparam, "DCSaleReturnID")
        Dim drSno() As DataRow
        Dim dtSnoSummary As DataTable
        Try

            If (Not HttpContext.Current.Session("SessDCSalesRet" & "_" & Guidid) Is Nothing) Then

                'SerialNo DataTable
                dtSnoSummary = CType(HttpContext.Current.Session("DT_DCSalesRetSNoSummary" & "_" & Guidid), DataTable)

                drSno = dbac.fn_UpdateDetail_Dt_DX(dtSnoSummary)
                strErrMsgSerialNo = fnSerialNoHandling()


                Dim intj As Integer
                Dim totalqty As Decimal = 0
                Dim totalamt As Double = 0

                dt = CType(HttpContext.Current.Session("SessDCSalesRet" & "_" & Guidid), System.Data.DataTable)
                For intj = 0 To dt.Rows.Count - 1
                    totalqty += CDec(dt.Rows(intj)("Qty"))
                    totalamt += CDbl(dt.Rows(intj)("Amount"))
                Next

                If totalqty <= 0 Then
                    strretval = "Caution: It seems you have double clicked, here after kindly click once."
                End If
                If strretval <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DELIVERYRETURN, strTraID, qtysplit(2), 2, strretval)
                    Return strretval
                End If

                strVoucherID = dbac.fn_StrRetVal(strparam, "DCSaleReturnID")
                Dim strStockPointID As String = dbac.fn_StrRetVal(strparam, "StockPointID")
                Dim strDate As String = dbac.fn_StrRetVal(strparam, "SDate")


                Dim chkNevStockResult As String = CheckQtyBeforeInsertUpdateNevStock(strVoucherID, strStockPointID, strDate)
                If chkNevStockResult <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DELIVERYRETURN, strTraID, qtysplit(2), 2, chkNevStockResult)
                    Return chkNevStockResult
                End If

                'Govind 03-Jan-2011
                If HttpContext.Current.Session("IsOnlineSales") = 1 And Val(strVoucherID) > 0 Then
                    Dim strRtn As String = fnNegativeStock_WithOLSOPendingQty(dbac.fn_LocalDt(HttpContext.Current.Session("offset")), Val(strVoucherID))
                    If strRtn <> "" Then
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DELIVERYRETURN, strTraID, qtysplit(2), 2, strRtn)
                        Return strRtn
                    End If
                End If


                Dim strStockPoint As String = dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, RightsSP(1), 1)
                Dim ChkResult As String = CheckQtyBeforeInsertUpdate(strsplit(0), strstockparam, RightsSP(0), "U", strStockPoint)
                If ChkResult <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DELIVERYRETURN, strTraID, qtysplit(2), 2, ChkResult)
                    Return ChkResult
                End If


                strparam = dbac.fn_StrReplace(strparam, "BranchID", HttpContext.Current.Session("BranchID"))
                strparam = dbac.fn_StrReplace(strparam, "TotalQuantity", totalqty)
                strparam = dbac.fn_StrReplace(strparam, "TotalAmount", totalamt)
                strparam &= dbac.fn_concat("UpdatedDt", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDtTime(Session("offset")), 1)
                strparam &= dbac.fn_concat("UpdatedBy", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)
                'ardata.Add(strparam)
                'arsql.Add("SP_00504_U_tmDeliveryreturn")

                dbac.OpenDatabase()
                dbac.BeginDBTransaction()
                ardata.Add(strparam)
                arsql.Add("SP_00504_U_tmDeliveryreturn")

                Dim strsplit1() As String
                If (Not HttpContext.Current.Session("SessDCSalesRetID" & "_" & Guidid) Is Nothing) Then
                    strparamdel = CType(HttpContext.Current.Session("SessDCSalesRetID" & "_" & Guidid), String)
                    If strparamdel.Trim <> "" Then
                        strsplit1 = strparamdel.Split(",")
                        For inti = 0 To UBound(strsplit1)
                            strparamdel = dbac.fn_concat("DCSaleReturnDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplit1(inti), 0)
                            'strResult = dbac.fn_sp_ExecuteScalar("SP_00505_D_Tradeliveryret", strparamdel)
                            ardata.Add(strparamdel)
                            arsql.Add("SP_00505_D_Tradeliveryret")
                        Next
                    End If
                End If

                'serialNo Handling Table Deletion Item Qty Wise
                If (Not HttpContext.Current.Session("DT_DCSalesRetSerialNoID" & "_" & Guidid) Is Nothing) Then
                    strparamdel = CType(HttpContext.Current.Session("DT_DCSalesRetSerialNoID" & "_" & Guidid), String)
                    If strparamdel <> "" Then
                        strsplit1 = strparamdel.Split(",")
                        For inti = 0 To UBound(strsplit1)
                            strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplit1(inti), 1)
                            strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txDCSaleReturns_SerialNos", 0)
                            '  strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel)
                            ardata.Add(strparamdel)
                            arsql.Add("Usp_00003_D_SerialHistory")
                        Next
                    End If
                End If

                If (Not HttpContext.Current.Session("DT_DCSalesRetSNoSummary" & "_" & Guidid) Is Nothing) Then
                    Dim drSerialDelete() As DataRow
                    Dim dtSerialDelete As DataTable = CType(HttpContext.Current.Session("DT_DCSalesRetSNoSummary" & "_" & Guidid), DataTable)
                    drSerialDelete = dtSerialDelete.Select("ICURRENT_AMD='D'")
                    For inti = 0 To drSerialDelete.Length - 1
                        strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSerialDelete(inti)("HSerialID"), 1)
                        strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txDCSaleReturns_SerialNos", 0)
                        ' strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel)
                        ardata.Add(strparamdel)
                        arsql.Add("Usp_00003_D_SerialHistory")
                    Next
                End If
                '  strResult = dbac.fn_sp_ExecuteScalar("SP_00504_U_tmDeliveryreturn", strparam)


                Dim Dv As New Data.DataView
                Dv = dt.DefaultView
                Dv = dbac.fn_UpdateDetail(dt)

                For inti = 0 To dt.Rows.Count - 1
                    STRDATA = dbac.fn_concat("DCSaleReturnDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("DCSalesRetDetailId"), 1)
                    STRDATA &= strsplit(0) & "~"
                    STRDATA &= dbac.fn_concat("DCSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("DCSaleID"), 1)
                    STRDATA &= dbac.fn_concat("DCSaleDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("DCSItem_DetailId_id"), 1)
                    STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("ItemId"), 1)
                    STRDATA &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(inti)("Rate"), 1)
                    STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("Qty"), 1)
                    STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(inti)("Amount"), 1)
                    STRDATA &= dbac.fn_concat("RateType", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, dt.Rows(inti)("RateType"), 1)
                    STRDATA &= dbac.fn_concat("Packing", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("Packing"), 0)
                    ardata.Add(STRDATA)
                    arsql.Add("SP_00502_IU_txdcDeliveryreturn")
                    ' strResult = dbac.fn_sp_ExecuteScalar("SP_00502_IU_txdcDeliveryreturn", STRDATA)

                    Dim dQty As Double
                    dQty = dt.Rows(inti)("Qty")

                    Dim intSalRetDetailID As Integer
                    intSalRetDetailID = Val(strResult)
                    Dim strDetData As String = ""
                    If drSno.Length > 0 Then
                        Dim dSerialQty As Double = 0
                        For intj = 0 To drSno.Length - 1
                            If dt.Rows(inti)("DCSItem_DetailId_id") = drSno(intj)("VoucherDetailID") And dt.Rows(inti)("ItemId") = drSno(intj)("ItemID") Then
                                strDetData = dbac.fn_concat("VoucherSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(intj)("VoucherSerialID"), 1)
                                strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                                strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "Detautonumid", 1)
                                strDetData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intj)("ItemID"), 1)
                                strDetData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drSno(intj)("SerialNo"), 1)
                                strDetData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("Quantity"), 1)
                                strDetData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.DELIVERYRETURN, 1)
                                strDetData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                strDetData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intStockPointID, 0)
                                dSerialQty = dSerialQty + drSno(intj)("Quantity")
                                '     strResult = dbac.fn_sp_ExecuteScalar("USP_S_10033_IU_DCSalesRetSNo", strDetData)
                                ardataDET.Add(strDetData)
                                arsqlDET.Add("USP_S_10033_IU_DCSalesRetSNo")
                            End If
                        Next

                        If (dQty <> dSerialQty And Val(dt.Rows(inti)("SerialNoType")) <> 3 And Val(dt.Rows(inti)("SerialNoType")) <> 0) Then
                            strretval = "Serial No Qty does not match for " & CStr(dt.Rows(inti)("PartNumber")) & "."
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.DELIVERYRETURN, strTraID, qtysplit(2), 2, strretval)
                            dbac.RollbackDBTransaction()
                            Return strretval
                        End If
                    End If
                Next
            End If

            Dim strResult1 As String


            strResult1 = dbac.fn_InsMasDet_RetAutos11MDD_Session(arsql, arsqlDET, ardata, ardataDET, "DeliveryReturn", dtSnoSummary)

            Dim strTraIDNOSplit() As String = strResult1.Split(":")

            strVoucherID = strTraIDNOSplit(0)

            If Val(strVoucherID) > 0 Then
                dbac.CommitDBTransaction()
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.DELIVERYRETURN, strTraID, qtysplit(2), 2) 'qtysplit(2) is voucherNO
                sb_SessClear()
                Return strVoucherID
            Else
                dbac.RollbackDBTransaction()
                Return strResult1
            End If

            'Else
            'dbac.RollbackDBTransaction()
            'Return strretval
            'End If


            'strResult = dbac.fn_sp_Execute(arsql, ardata)
            'If strResult = "1" And (strResult <> "-1" Or strResult <> "-100") Then
            '    Dim strTraID As String = dbac.fn_StrRetVal(strparam, "DCSaleReturnID")
            '    dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.DELIVERYRETURN, strTraID, qtysplit(2), 2) 'qtysplit(2) is voucherNO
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
    Private Function CheckQtyBeforeInsertUpdateNevStock(ByVal strVoucherID As String, ByVal strStockPoint As String, ByVal StrDate As String) As String
        Try
            Dim ds As New System.Data.DataSet, dt As New System.Data.DataTable
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList
            Dim strData As String = ""
            dt = CType(HttpContext.Current.Session("SessDCSalesRet" & "_" & Guidid), System.Data.DataTable)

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
                    strData &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.DELIVERYRETURN, 0)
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
                                            strMessage &= Dvaq(intCnt)("PartNumber") & " : should be >= " & Math.Abs(CDbl(ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock"))) & Chr(13)
                                        End If
                                        'ElseIf CDbl(Dvaq(intCnt)("Qty")) > CDbl(ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock")) Then
                                        '    strMessage &= Dvaq(intCnt)("PartNumber") & " : Qty exceed received Qty (" & ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock") & " )" & Chr(13)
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
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        sb_SessClear()
        Return ""
    End Function
    Sub sb_SessClear()
        HttpContext.Current.Session("SessDCSalesRetID" & "_" & Guidid) = Nothing
        If Not (Session("SessDCSalesRet" & "_" & Guidid) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("SessDCSalesRet" & "_" & Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessDCSalesRet" & "_" & Guidid) = dt
        End If

        Session("DT_DCSalesRetSerialNoID" & "_" & Guidid) = Nothing
        Session("DCSalesRetSerialSummDelFlag" & "_" & Guidid) = Nothing
        ' Session("deliveryreturnflage") = Nothing
        If Not (Session("DT_DCSalesRetSerialNo" & "_" & Guidid) Is Nothing) Then
            dt = CType(Session("DT_DCSalesRetSerialNo" & "_" & Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("DT_DCSalesRetSerialNo" & "_" & Guidid) = dt
        End If
        If Not (Session("DT_DCSalesRetSNoSummary" & "_" & Guidid) Is Nothing) Then
            dt = CType(Session("DT_DCSalesRetSNoSummary" & "_" & Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("DT_DCSalesRetSNoSummary" & "_" & Guidid) = dt
        End If
    End Sub
    Private Function CheckQtyBeforeInsertUpdate(ByVal strDCPurReturnID As String, ByVal stockparam As String, ByVal qtysplit As String, ByVal strmode As String, ByVal strstockpoint As String) As String
        Try
            dbac = New ClsDBAccess.ClsDBAccess
            Dim ds As New System.Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList
            Dim strparam As String = ""
            Dim strdata As String
            Dim strMessage As String = ""


            ' Checking for Deleted Items in Session
            Dim dsDelItems As New System.Data.DataSet
            Dim dsStock As New System.Data.DataSet



            Dim strDCSaleRetId As String = strDCPurReturnID
            ' Dim strMessage As String = ""
            If (strmode.ToLower = "u") Then
                Dim strRetId() As String = strDCPurReturnID.Split("~")
                Dim strRetId1() As String = strRetId(0).Split("$")
                strDCSaleRetId = strRetId1(2)
            Else
                strDCSaleRetId = 0
            End If

            If (strmode.ToLower = "u") Then
                Dim strparamdel As String
                Dim StrDCReturnID() As String
                Dim intIndex As Int16
                If (Not HttpContext.Current.Session("SessDCSalesRetID" & "_" & Guidid) Is Nothing) Then
                    strparamdel = CType(HttpContext.Current.Session("SessDCSalesRetID" & "_" & Guidid), String)
                    If strparamdel.Trim <> "" Then
                        StrDCReturnID = strparamdel.Split(",")
                        For intIndex = 0 To UBound(StrDCReturnID)
                            astrSql.Add("SP_00509_S_ItemDet")
                            strdata = dbac.fn_concat("DCSaleRetDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, StrDCReturnID(intIndex), 0)
                            astrData.Add(strdata)
                            astrNme.Add("ItemDet" & intIndex)
                        Next
                        If (astrSql.Count > 0) Then
                            dsDelItems = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

                            astrSql.Clear()
                            astrData.Clear()
                            astrNme.Clear()

                            For intIndex = 0 To UBound(StrDCReturnID)
                                If (dsDelItems.Tables("ItemDet" & intIndex).Rows.Count > 0) Then
                                    strdata = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                    strdata &= strstockpoint   'dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, stockpointid, 1)
                                    strdata &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                                    strdata &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                                    strdata &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                                    strdata &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dsDelItems.Tables("ItemDet" & intIndex).Rows(0)("ItemId"), 1)
                                    strdata &= dbac.fn_concat("VoucherModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDCSaleRetId, 1)
                                    strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.SALESDELIVERY, 0)
                                    astrData.Add(strdata)
                                    'astrSql.Add("SP_S_stock")
                                    astrSql.Add("sp_00841_S_Stock")
                                    astrNme.Add("stock" & CStr(intIndex))
                                End If
                            Next
                            If (astrSql.Count > 0) Then
                                dsStock = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                                astrSql.Clear()
                                astrData.Clear()
                                astrNme.Clear()
                                If Not dsStock Is Nothing Then
                                    strMessage = ""
                                    For intIndex = 0 To UBound(StrDCReturnID)
                                        If dsStock.Tables("stock" & CStr(intIndex)).Rows.Count > 0 And dsDelItems.Tables("ItemDet" & intIndex).Rows.Count > 0 Then
                                            If dsStock.Tables("stock" & CStr(intIndex)).Rows(0)("stock") < 0 Then
                                                strMessage &= " Stock for " & dsDelItems.Tables("ItemDet" & intIndex).Rows(0)("PartNumber") & " (deleted) must be > " & dsDelItems.Tables("ItemDet" & intIndex).Rows(0)("Quantity") & Chr(13)
                                            End If
                                        End If
                                    Next
                                    If (strMessage.Trim <> "") Then
                                        HttpContext.Current.Session("SessDCSalesRetID" & "_" & Guidid) = Nothing
                                        Return ModuleEnum.ModuleError.RELOAD & ",Reload the Voucher and Try Again " & Chr(13) & strMessage
                                    End If
                                Else
                                    If (strMessage.Trim <> "") Then
                                        HttpContext.Current.Session("SessDCSalesRetID" & "_" & Guidid) = Nothing
                                        Return ModuleEnum.ModuleError.RELOAD & ",Reload the Voucher and Try Again " & Chr(13) & strMessage
                                    End If
                                End If
                            End If
                        End If
                    End If
                End If
            End If

            ' Checking for Deleted Items in Session



            strMessage = ""
            Dim Dvaq() As Data.DataRow
            Dim intCnt As Integer
            astrSql.Clear()
            astrData.Clear()
            astrNme.Clear()
            Dvaq = dbac.fn_UpdateDetail_Dt_DX(dt)
            For intCnt = 0 To Dvaq.Length - 1
                strdata = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                strdata &= strstockpoint   'dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, stockpointid, 1)
                strdata &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                strdata &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                strdata &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                strdata &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intCnt)("ItemId"), 1)
                strdata &= dbac.fn_concat("VoucherModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDCSaleRetId, 1)
                'strdata &= dbac.fn_concat("VoucherModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDCPurReturnID, 1)
                strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.DELIVERYRETURN, 0)
                astrData.Add(strdata)
                '  astrSql.Add("SP_S_stock")
                astrSql.Add("sp_00841_S_Stock")
                astrNme.Add("stock" & CStr(intCnt))

            Next
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
            If Not ds Is Nothing Then
                Dim strOldData() As String
                Dim strNewData() As String

                Dim strOld() As String
                Dim strNew() As String

                Dim strNewSP As String
                Dim strOldSP As String

                strOldData = strstockpoint.Split("~")
                strNewData = stockparam.Split("~")

                strOld = strOldData(0).Split("$")
                strNew = strNewData(0).Split("$")

                strNewSP = strNew(2)
                strOldSP = strOld(2)
                For intCnt = 0 To Dvaq.Length - 1
                    If ds.Tables("stock" & CStr(intCnt)).Rows.Count > 0 Then
                        If (strOldSP = strNewSP) Then
                            If Dvaq(intCnt)("Qty") + ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock") < 0 Then
                                strMessage &= " Stock for " & Dvaq(intCnt)("PartNumber") & " should be Greater than " & Dvaq(intCnt)("Qty") & Chr(13) ' " Current Stock -> " & ds.Tables("stock " & CStr(intCnt)).Rows(0)("stock") & Chr(13)
                            End If
                        Else
                            If ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock") < 0 Then
                                strMessage &= " Stock for " & Dvaq(intCnt)("PartNumber") & " should be Greater than " & Dvaq(intCnt)("Qty") & Chr(13) ' " Current Stock -> " & ds.Tables("stock " & CStr(intCnt)).Rows(0)("stock") & Chr(13)
                            End If
                        End If
                    End If
                Next
                If (strMessage.Trim <> "") Then
                    Return strMessage
                End If
            End If



            astrSql.Clear()
            astrData.Clear()
            astrNme.Clear()
            If qtysplit = "0" Then
                For intCnt = 0 To Dvaq.Length - 1
                    'Dim strit() As String = Dvaq(intCnt)("DCSItem_DetailId_id").ToString.Split(":")
                    strparam = dbac.fn_concat("DCSaleDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dvaq(intCnt)("DCSItem_DetailId_id"), 1)
                    strparam &= dbac.fn_concat("DCSaleReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDCSaleRetId, 0)
                    astrData.Add(strparam)
                    astrSql.Add("SP_00508_S_SalReturnRecQty")
                    astrNme.Add(CStr(intCnt))
                Next
            End If
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

            If Not ds Is Nothing Then
                If qtysplit = "0" Then
                    For intCnt = 0 To Dvaq.Length - 1
                        If ds.Tables(CStr(intCnt)).Rows.Count > 0 Then
                            If Dvaq(intCnt)("Qty") > ds.Tables(CStr(intCnt)).Rows(0)("MaxQty") Or Dvaq(intCnt)("Qty") < ds.Tables(CStr(intCnt)).Rows(0)("MinQty") Then
                                strMessage &= " Qty for " & Dvaq(intCnt)("PartNumber") & " and DC Sale NO  " & Dvaq(intCnt)("BillNo") & " should be between " & ds.Tables(CStr(intCnt)).Rows(0)("MinQty") & " and " & ds.Tables(CStr(intCnt)).Rows(0)("MaxQty") & Chr(13)
                            End If
                        End If
                    Next
                End If
                If (strMessage.Trim <> "") Then
                    Return strMessage
                End If
            Else
                Return strMessage
            End If
            Return strMessage
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
     Public Function GetNOList(ByVal searchtest As String, ByVal CustomerId As String, ByVal CurDCSaleReturnID As String) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            Dim strParam As String = ""
            strParam = dbac.fn_concat("No", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
            strParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
            strParam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            strParam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CustomerId, 1)
            strParam &= dbac.fn_concat("DCSaleReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CurDCSaleReturnID, 0)
            ds = dbac.fn_sp_DataSetTblNm("sp_00506_S_DCSalesNo", strParam, "DCSalNo")

            Dim cv As New ConvertDtToStr, ret As String
            ret = cv.ConvertDtToStr(ds.Tables("DCSalNo"), "No", "DCSaleID")
            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function GetPartNumberList(ByVal searchtest As String, ByVal DCSalesID As String, ByVal DCSaleReturnID As String) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            Dim strParam As String = ""
            strParam = dbac.fn_concat("PartNumber", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
            strParam &= dbac.fn_concat("DCSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, DCSalesID, 1)
            strParam &= dbac.fn_concat("DCSaleReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, DCSaleReturnID, 0)

            ds = dbac.fn_sp_DataSetTblNm("sp_00506_S_DCSalesPartNo", strParam, "DCSalDet")

            Dim cv As New ConvertDtToStr, ret As String
            ret = cv.ConvertDtToStr(ds.Tables("DCSalDet"), "PartNumber", "DCSaleDetailID")
            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnGetItemList(ByVal searchtest As String, ByVal DCSalesID As String, ByVal DCSaleReturnID As String) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            Dim strParam As String = ""
            strParam = dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
            strParam &= dbac.fn_concat("DCSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, DCSalesID, 1)
            strParam &= dbac.fn_concat("DCSaleReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, DCSaleReturnID, 0)

            ds = dbac.fn_sp_DataSetTblNm("sp_00506_S_DCSalesItemList", strParam, "DCSalDet")

            Dim cv As New ConvertDtToStr, ret As String
            ret = cv.ConvertDtToStr(ds.Tables("DCSalDet"), "ItemName", "DCSaleDetailID")
            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
   Public Function GetItemData(ByVal strParam As String) As String
        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim retstring As String = ""

            Dim strDCSalesId As String = ""
            Dim strItem As String = ""
            Dim strItemID As String = ""
            Dim strRate As String = ""
            Dim strUOM As String = ""
            Dim strUOMID As String = ""
            Dim strUOMScale As String = ""
            Dim strQty As String = ""
            Dim strAmount As String = ""
            Dim strRateType As String = ""
            Dim strPacking As String
            Dim intSerialNoType As Integer
            Dim strSerialNoName As String = ""

            ds = dbac.fn_sp_DataSet("sp_00507_S_DCSItemsDet", strParam)

            If Not ds Is Nothing Then
                If (ds.Tables(0).Rows.Count > 0) Then
                    strDCSalesId = ds.Tables(0).Rows(0)("DCSaleID")
                    strItem = ds.Tables(0).Rows(0)("Items")
                    strItemID = ds.Tables(0).Rows(0)("itemid")
                    strRate = ds.Tables(0).Rows(0)("SaleRate")
                    strUOM = ds.Tables(0).Rows(0)("uomname")
                    strUOMScale = ds.Tables(0).Rows(0)("UOMSacle")
                    strUOMID = ds.Tables(0).Rows(0)("uomid")
                    strQty = ds.Tables(0).Rows(0)("Qty")
                    strAmount = ds.Tables(0).Rows(0)("amount")
                    strRateType = ds.Tables(0).Rows(0)("RateType")
                    strPacking = RepNull(ds.Tables(0).Rows(0)("Packing"))
                    intSerialNoType = ds.Tables(0).Rows(0)("SerialNo_Type")
                    strSerialNoName = RepNull(ds.Tables(0).Rows(0)("SerialNoName"))
                End If
            End If

            retstring = strDCSalesId & "^" & strItem & "^" & _
                        strItemID & "^" & strRate & "^" & _
                        strUOM & "^" & strUOMScale & "^" & _
                        strUOMID & "^" & strQty & "^" & _
                        strAmount & "^" & strRateType & "^" & _
                        strPacking & "^" & intSerialNoType & "^" & strSerialNoName
            Return retstring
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
        dt = CType(HttpContext.Current.Session("SessDCSalesRet" & "_" & Guidid), DataTable)

        drRow = dbac.fn_UpdateDetail_Dt_DX(dt)
        If drRow.Length > 0 Then
            For intI As Integer = 0 To drRow.Length - 1
                strParams = dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strAsOnDate, 1)
                strParams &= dbac.fn_concat("FYear ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
                strParams &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drRow(intI)("ItemID"), 1)
                strParams &= dbac.fn_concat("skipROL", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1) 'skipROL = 1 -->Not To consider Re OrderLevel
                strParams &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                strParams &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.DELIVERYRETURN, 0)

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

            Dim dtSalesRet As DataTable = CType(HttpContext.Current.Session("SessDCSalesRet" & "_" & Guidid), DataTable)
            Dim dtSerialnoSummary As DataTable = CType(HttpContext.Current.Session("DT_DCSalesRetSNoSummary" & "_" & Guidid), System.Data.DataTable)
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
                    strData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.DELIVERYRETURN, 0)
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
   Public Function GetDCSalesSerialNoItems(ByVal searchtest As String, ByVal intSerialNoItemID As Integer, ByVal intSerialNoItemType As Integer, ByVal intStockPointID As Integer, ByVal intSaleDetailID As Integer) As String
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
        strParam &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intSaleDetailID, 1)
        strParam &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.SALESDELIVERY, 0)   REM SALESDELIVERY ModuleId used for DC Sales SerialNos
        astrData.Add(strParam)
        astrSql.Add("USP_S_10035_S_InvSerialNoList")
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
End Class

