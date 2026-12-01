Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class ReceiptService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    'Dim dbac As New DBAccess.DBAccess()
    Dim dbac As New ClsDBAccess.ClsDBAccess
    Dim strErrmsg As String
    Dim ds As New DataSet
    Dim strResult As String = ""
    Dim lngSearchList As New SearchList
    Dim Guidid As String = ""

    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Try

            If strparam = "" Then
                Return ""
            End If
            Dim qtysplit() As String = strparam.Split("^")
            strparam = qtysplit(0)
            Guidid = qtysplit(1)
            Dim dt As New System.Data.DataTable
            Dim dtOnBeHalf As New System.Data.DataTable
            Dim strData As String, arData As New ArrayList
            Dim arSql As New ArrayList
            'Dim receiptid() As String
            Dim dblAdjustment As Double = "0"
            Dim dblTotalOnBeHalfAmount As Double = "0"
            Dim intI, intJ As Integer
            Dim strAgainstVal() As String
            Dim strTotAmtVal() As String
            Dim strSplitParam() As String

            Dim arDr() As Data.DataRow
            Dim arDrOnBeHalf() As Data.DataRow
            Dim strRetval As String = ""
            Dim strRetval1 As String = ""
            Dim strwefdate As String
            Dim ArTableName As New ArrayList
            Dim dsat As New DataSet
            Dim dsro As New DataSet
            Dim ArrData As New ArrayList
            Dim ArrSql As New ArrayList
            Dim ArraData As New ArrayList
            Dim Arrasql As New ArrayList
            Dim ArraTableName As New ArrayList
            Dim strCustomerID() As String
            Dim ardataDET As New ArrayList
            Dim arsqlDET As New ArrayList
            Dim DblOpeningAmount As Double
            Dim dtSnoSummary As DataTable
            Dim strdate() As String
            DblOpeningAmount = dbac.fn_StrRetVal(strparam, "OpeningAmount")


            'Pending Journal Against Receipts Date Checking

            strparam &= dbac.fn_concat("CreatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDtTime(Session("offset")), 1)
            strparam &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)
            strparam = dbac.fn_StrReplace(strparam, "BranchID", HttpContext.Current.Session("BranchID"))
            strSplitParam = Split(strparam, "~")

            Dim strAgainst As String = strSplitParam(13)
            strAgainstVal = Split(strAgainst, "$")

            Dim strAmountVal As String = strSplitParam(12)
            strTotAmtVal = Split(strAmountVal, "$")

            Dim strCusID As String = strSplitParam(6)
            strCustomerID = Split(strCusID, "$")

            Dim strDat As String = strSplitParam(5)
            strdate = Split(strDat, "$")



            If strAgainstVal(2) <> 2 Then
                If (Not HttpContext.Current.Session("SessReceipt" & "_" & Guidid) Is Nothing) Then
                    dt = CType(HttpContext.Current.Session("SessReceipt" & "_" & Guidid), System.Data.DataTable)
                    If dt.Rows.Count > 0 Then
                        arDr = dbac.fn_UpdateDetail_Dt_DX(dt)

                        For intJ = 0 To arDr.Length - 1
                            If CDbl(arDr(intJ)("NewBalance")) < 0 Then
                                strRetval &= "Bill No " & arDr(intJ)("BillNo") & " - Current Collected Should be <= PrevBalance Amount" & Chr(13)
                            End If
                        Next
                        If strRetval <> "" Then
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.RECEIPTS, "", "", 1, strRetval)
                            Return strRetval
                        End If

                        For intJ = 0 To arDr.Length - 1
                            dblAdjustment += arDr(intJ)("CurrCollected")
                        Next
                    End If
                End If

                If (Not HttpContext.Current.Session("SessOnBehalfReceipt" & "_" & Guidid) Is Nothing) Then
                    dtOnBeHalf = CType(HttpContext.Current.Session("SessOnBehalfReceipt" & "_" & Guidid), System.Data.DataTable)
                    If dtOnBeHalf.Rows.Count > 0 Then
                        arDrOnBeHalf = dbac.fn_UpdateDetail_Dt_DX(dtOnBeHalf)

                        For intJ = 0 To arDrOnBeHalf.Length - 1
                            dblTotalOnBeHalfAmount += arDrOnBeHalf(intJ)("Amount")
                        Next

                    End If
                End If


                If strTotAmtVal(2) < (dblAdjustment + dblTotalOnBeHalfAmount) And dblTotalOnBeHalfAmount > 0 Then
                    strRetval = "Total Current Collected (Including OnBehalf) should be <= the Amount Value"
                ElseIf strTotAmtVal(2) < (dblAdjustment + dblTotalOnBeHalfAmount) Then
                    strRetval = "Total Current Collected should be <= the Amount Value"
                End If
                If strRetval <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.RECEIPTS, "", "", 1, strRetval)
                    Return strRetval
                End If
            End If
            'Check Voucher completion in multi system/tab handling
            Dim Resulr As String = ""
            arDr = dbac.fn_UpdateDetail_Dt_DX(dt)
            For intI = 0 To arDr.Length - 1
                Dim DTAMt As String
                Dim BillNo As Integer = CInt(arDr(intI)("BillNo"))
                '   Dim Vtype As Integer = CInt(arDr(intI)("VType_id"))
                DTAMt = GetBillNo(BillNo, strCustomerID(2), strdate(2))
                If DTAMt = "" Then
                    Resulr = "Bill No " & BillNo & " is already completed"
                    Return Resulr
                End If
            Next




            strparam = dbac.fn_StrReplace(strparam, "AdjustedAmount", dblAdjustment)
            strparam = dbac.fn_StrReplace(strparam, "OnBeHalfAmount", dblTotalOnBeHalfAmount)
            arData.Add(strparam)
            arSql.Add("SP_01094_IU_Receipts")

            If strAgainstVal(2) <> 2 Then

                For intI = 0 To arDr.Length - 1
                    strData = dbac.fn_concat("ReceiptDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                    strData &= dbac.fn_concat("ReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                    strData &= dbac.fn_concat("InvoiceID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, arDr(intI)("BillNo_ID"), 1)
                    strData &= dbac.fn_concat("ReceivedAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, arDr(intI)("CurrCollected"), 1)
                    strData &= dbac.fn_concat("AdjustedDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, arDr(intI)("Adjustmentdate"), 1)
                    strData &= dbac.fn_concat("Adjusted_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)

                    arData.Add(strData)
                    arSql.Add("SP_01095_IU_txReceipts")
                Next

            End If

            If (Not HttpContext.Current.Session("SessOnBehalfReceipt" & "_" & Guidid) Is Nothing) Then
                dtOnBeHalf = CType(HttpContext.Current.Session("SessOnBehalfReceipt" & "_" & Guidid), System.Data.DataTable)
                arDrOnBeHalf = dbac.fn_UpdateDetail_Dt_DX(dtOnBeHalf)
                For intI = 0 To arDrOnBeHalf.Length - 1
                    strData = dbac.fn_concat("OnBehalfReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                    strData &= dbac.fn_concat("ReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                    strData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, arDrOnBeHalf(intI)("OtherBranchID"), 1)
                    strData &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, arDrOnBeHalf(intI)("Amount"), 0)
                    arData.Add(strData)
                    arSql.Add("SP_02203_IU_txReceiptsOnBeHalf")
                Next
            End If


            Dim strReceiptType As String = dbac.fn_StrRetVal(strparam, "ReceiptType")

            'FA_Voucher
            'If strReceiptType = "1" Or strReceiptType = "3" Then
            strData = dbac.fn_concat("ReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 0)
            arData.Add(strData)
            arSql.Add("SP_01407_RaiseFA_Receipt")
            ' End If
            'Dhanam
            'If (strAgainstVal(2) = 3) Then
            If CDbl(DblOpeningAmount) > 0 Then
                strData = ""
                ArrData.Add(strData)
                ArrSql.Add("USP_11054_S_ReceiptaOptions")
                ArTableName.Add("aOptions")
                dsat = dbac.fn_sp_DataSetTblNm(ArrSql, ArrData, ArTableName)
                strwefdate = dsat.Tables("aOptions").Rows(0)("value")

            End If

            'If (strAgainstVal(2) = 3) Then
            If CDbl(DblOpeningAmount) > 0 Then
                strData = dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                strData &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strwefdate, 1)
                strData &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strCustomerID(2), 1)
                strData &= dbac.fn_concat("ReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 0)
                ArraData.Add(strData)
                Arrasql.Add("USP_11053_S_ReceiptOpeningBalance")
                ArraTableName.Add("RecOpeBalance")
                dsro = dbac.fn_sp_DataSetTblNm(Arrasql, ArraData, ArraTableName)
                If Not dsro Is Nothing Then
                    If (dsro.Tables("RecOpeBalance").Rows.Count > 0) Then
                        Dim stropnbal As String = dsro.Tables("RecOpeBalance").Rows(0)("OpeningBal")
                        If CDbl(DblOpeningAmount) > CDbl(stropnbal) Then
                            strRetval1 &= "Amount( " & DblOpeningAmount & " ) should be <= Opening Balance( " & stropnbal & " )"
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.RECEIPTS, "", "", 1, strRetval1)
                            Return strRetval1
                        End If
                    Else
                        strRetval1 &= "Amount( " & DblOpeningAmount & " ) should be <= Opening Balance( " & "0.00 )"
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.RECEIPTS, "", "", 1, strRetval1)
                        Return strRetval1
                    End If
                End If
            End If
            'Dhanam
            If (strRetval1 = "") Then
                'strResult = dbac.fn_InsMasDet_RetAutos(arSql, arData)
                strResult = dbac.fn_InsMasDet_RetAutos11MDD_Session(arSql, arsqlDET, arData, ardataDET, "Receipts", dtSnoSummary)


                If strResult.IndexOf(":") >= 1 Then
                    Dim strTraIDNOSplit() As String = strResult.Split(":")
                    dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.RECEIPTS, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
                    sb_SessClear()
                End If

                'If (strResult.Trim = "1") Then
                '    sb_SessClear()
                'End If

                Return strResult
            End If


        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Dim dt As System.Data.DataTable
        Guidid = strparam
        dt = CType(HttpContext.Current.Session("SessReceipt" & "_" & Guidid), System.Data.DataTable)
        dt.Rows.Clear()
        dt.AcceptChanges()
        HttpContext.Current.Session("SessReceipt" & "_" & Guidid) = dt
        Return "1"
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Try
            Dim strReturn As String
            Dim strTraNo() As String = strparam.Split("^")
            strparam = strTraNo(0)
            strReturn = (dbac.fn_sp_Execute("SP_01098_D_Receipts", strparam))
            If strReturn <> "-1" And strReturn = "1" Then
                Dim strTraID As String = dbac.fn_StrRetVal(strparam, "ReceiptID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.RECEIPTS, strTraID, strTraNo(1), 3)
            End If
            Return strReturn
        Catch ex As Exception
            Return "-1"
        End Try
        Return ""
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Try
            If strparam = "" Then
                Return ""
            End If

            Dim strRetval1 As String = ""
            Dim strwefdate As String
            Dim ArTableName As New ArrayList
            Dim dsat As New DataSet
            Dim dsro As New DataSet
            Dim ArrData As New ArrayList
            Dim ArrSql As New ArrayList
            Dim ArraData As New ArrayList
            Dim Arrasql As New ArrayList
            Dim ArraTableName As New ArrayList
            Dim IntCustomerID As Integer
            Dim dtSnoSummary As DataTable

            Dim dt As System.Data.DataTable
            Dim dtOnBeHalf As DataTable
            Dim strData As String, arData As New ArrayList
            Dim arSql As New ArrayList
            Dim arDr() As DataRow
            Dim arDrOnBeHalf() As DataRow
            Dim intI, intJ As Integer
            Dim ds As New DataSet
            Dim dblAdjustment As Double
            Dim dblTotalOnBeHalfAmount As Double = "0"
            Dim strRetval As String = ""

            Dim strTraNo() As String = strparam.Split("^")
            strparam = strTraNo(0)
            Guidid = strTraNo(2)

            Dim strSplitParam() As String = Split(strparam, "~") 'Receipt Id
            strData = strSplitParam(0)
            strData &= "~"

            Dim strAgainst As String = strSplitParam(13)
            Dim strAgainstVal() As String
            strAgainstVal = Split(strAgainst, "$")

            Dim strAmountVal As String = strSplitParam(12)
            Dim strTotAmtVal() As String
            strTotAmtVal = Split(strAmountVal, "$")

            Dim DblOpeningAmount As Double

            DblOpeningAmount = dbac.fn_StrRetVal(strparam, "OpeningAmount")
            Dim strTraID As String = dbac.fn_StrRetVal(strparam, "ReceiptID")
            strparam &= dbac.fn_concat("CreatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDtTime(Session("offset")), 1)
            strparam &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)
            strparam = dbac.fn_StrReplace(strparam, "BranchID", HttpContext.Current.Session("BranchID"))

            Dim strVoucherID As String = dbac.fn_StrRetVal(strparam, "ReceiptID")
            Dim strReceiptType As String = dbac.fn_StrRetVal(strparam, "ReceiptType")
            IntCustomerID = dbac.fn_StrRetVal(strparam, "CustomerID")


            If CDbl(DblOpeningAmount) > 0 Then
                strData = ""
                ArrData.Add(strData)
                ArrSql.Add("USP_11054_S_ReceiptaOptions")
                ArTableName.Add("aOptions")
                dsat = dbac.fn_sp_DataSetTblNm(ArrSql, ArrData, ArTableName)
                strwefdate = dsat.Tables("aOptions").Rows(0)("value")

            End If

            'If (strAgainstVal(2) = 3) Then
            If CDbl(DblOpeningAmount) > 0 Then
                strData = dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                strData &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strwefdate, 1)
                strData &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IntCustomerID, 1)
                strData &= dbac.fn_concat("ReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 0)
                ArraData.Add(strData)
                Arrasql.Add("USP_11053_S_ReceiptOpeningBalance")
                ArraTableName.Add("RecOpeBalance")
                dsro = dbac.fn_sp_DataSetTblNm(Arrasql, ArraData, ArraTableName)
                If Not dsro Is Nothing Then
                    If (dsro.Tables("RecOpeBalance").Rows.Count > 0) Then
                        Dim stropnbal As String = dsro.Tables("RecOpeBalance").Rows(0)("OpeningBal")
                        If CDbl(DblOpeningAmount) > CDbl(stropnbal) Then
                            strRetval1 &= "Amount( " & DblOpeningAmount & " ) should be <= Opening Balance( " & stropnbal & " )"
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.RECEIPTS, strTraID, strTraNo(1), 2, strRetval1)
                            Return strRetval1
                        End If
                    Else
                        strRetval1 &= "Amount( " & DblOpeningAmount & " ) should be <= Opening Balance( " & "0.00 )"
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.RECEIPTS, strTraID, strTraNo(1), 2, strRetval1)
                        Return strRetval1
                    End If
                End If
            End If



            Dim strparamdel As String
            Dim strSplitDel() As String
            If strAgainstVal(2) <> 2 Then
                If (Not HttpContext.Current.Session("SessReceiptID" & "_" & Guidid) Is Nothing) Then
                    strparamdel = CType(HttpContext.Current.Session("SessReceiptID" & "_" & Guidid), String)
                    If strparamdel.Trim <> "" Then
                        strSplitDel = strparamdel.Split(",")
                        For intI = 0 To UBound(strSplitDel)
                            strparamdel = dbac.fn_concat("ReceiptDetailId", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strSplitDel(intI), 0)
                            arData.Add(strparamdel)
                            arSql.Add("SP_01097_D_Receipts")
                        Next
                    End If
                End If

                If (Not HttpContext.Current.Session("SessReceipt" & "_" & Guidid) Is Nothing) Then
                    dt = CType(HttpContext.Current.Session("SessReceipt" & "_" & Guidid), System.Data.DataTable)
                    If dt.Rows.Count > 0 Then
                        arDr = dbac.fn_UpdateDetail_Dt_DX(dt)

                        For intJ = 0 To arDr.Length - 1
                            If CDbl(arDr(intJ)("PrevBalance")) < CDbl(arDr(intJ)("CurrCollected")) Then
                                strRetval &= "Bill No  " & arDr(intJ)("BillNo") & "  - Current Collected should be <= PrevBalance Amount " & Chr(13)
                            End If
                        Next
                        If strRetval <> "" Then
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.RECEIPTS, strTraID, strTraNo(1), 2, strRetval)
                            Return strRetval
                        End If

                        For intJ = 0 To arDr.Length - 1
                            dblAdjustment += arDr(intJ)("CurrCollected")
                        Next

                    End If
                End If
            End If

            If (Not HttpContext.Current.Session("SessOnBehalfReceiptID" & "_" & Guidid) Is Nothing) Then
                strparamdel = CType(HttpContext.Current.Session("SessOnBehalfReceiptID" & "_" & Guidid), String)
                If strparamdel.Trim <> "" Then
                    strSplitDel = strparamdel.Split(",")
                    For intI = 0 To UBound(strSplitDel)
                        strparamdel = dbac.fn_concat("ReceiptOnBehalfID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strSplitDel(intI), 0)
                        arData.Add(strparamdel)
                        arSql.Add("SP_02204_D_txReceiptsOnBeHalf")
                    Next
                End If
            End If


            If (Not HttpContext.Current.Session("SessOnBehalfReceipt" & "_" & Guidid) Is Nothing) Then
                dtOnBeHalf = CType(HttpContext.Current.Session("SessOnBehalfReceipt" & "_" & Guidid), System.Data.DataTable)
                If dtOnBeHalf.Rows.Count > 0 Then
                    arDrOnBeHalf = dbac.fn_UpdateDetail_Dt_DX(dtOnBeHalf)

                    For intJ = 0 To arDrOnBeHalf.Length - 1
                        dblTotalOnBeHalfAmount += arDrOnBeHalf(intJ)("Amount")
                    Next

                End If
            End If

            If strTotAmtVal(2) < (dblAdjustment + dblTotalOnBeHalfAmount) And dblTotalOnBeHalfAmount > 0 Then
                strRetval = "Total Current Collected (Including OnBehalf) should be <= the Amount Value"
            ElseIf strTotAmtVal(2) < (dblAdjustment + dblTotalOnBeHalfAmount) Then
                strRetval = "Total Current Collected should be <= the Amount Value"
            End If

            If strRetval <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.RECEIPTS, strTraID, strTraNo(1), 2, strRetval)
                Return strRetval
            End If


            Dim Resulr As String = ""
            arDr = dbac.fn_UpdateDetail_Dt_DX(dt)
          



            If strAgainstVal(2) <> 2 Then
                If (Not HttpContext.Current.Session("SessReceipt" & "_" & Guidid) Is Nothing) Then
                    dt = CType(HttpContext.Current.Session("SessReceipt" & "_" & Guidid), System.Data.DataTable)
                    arDr = dbac.fn_UpdateDetail_Dt_DX(dt)
                    For intI = 0 To arDr.Length - 1
                        strData = dbac.fn_concat("ReceiptDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, arDr(intI)("ReceiptDetailID"), 1)
                        strData &= strSplitParam(0)
                        strData &= "~"
                        strData &= dbac.fn_concat("InvoiceID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, arDr(intI)("BillNo_ID"), 1)
                        strData &= dbac.fn_concat("ReceivedAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, arDr(intI)("CurrCollected"), 1)
                        strData &= dbac.fn_concat("AdjustedDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, arDr(intI)("Adjustmentdate"), 1)
                        strData &= dbac.fn_concat("Adjusted_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)
                        arData.Add(strData)
                        arSql.Add("SP_01095_IU_txReceipts")
                    Next
                End If
            End If

            If (Not HttpContext.Current.Session("SessOnBehalfReceipt" & "_" & Guidid) Is Nothing) Then
                dtOnBeHalf = CType(HttpContext.Current.Session("SessOnBehalfReceipt" & "_" & Guidid), System.Data.DataTable)
                arDrOnBeHalf = dbac.fn_UpdateDetail_Dt_DX(dtOnBeHalf)
                For intI = 0 To arDrOnBeHalf.Length - 1
                    strData = dbac.fn_concat("OnBehalfReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, arDrOnBeHalf(intI)("ReceiptOnBehalfID"), 1)
                    strData &= dbac.fn_concat("ReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                    strData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, arDrOnBeHalf(intI)("OtherBranchID"), 1)
                    strData &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, arDrOnBeHalf(intI)("Amount"), 0)
                    arData.Add(strData)
                    arSql.Add("SP_02203_IU_txReceiptsOnBeHalf")
                Next
            End If



            strparam = dbac.fn_StrReplace(strparam, "AdjustedAmount", dblAdjustment)
            strparam = dbac.fn_StrReplace(strparam, "OnBeHalfAmount", dblTotalOnBeHalfAmount)

            arData.Add(strparam)
            arSql.Add("SP_01094_IU_Receipts")

            Dim strSaleReturnID As String
            strSaleReturnID = dbac.fn_StrRetVal(strparam, "SaleReturnID")
            If strSaleReturnID = "" Then
                strSaleReturnID = 0
            End If
            'FA_Voucher
            'If strReceiptType = "1" Or strReceiptType = "3" Then
            If CInt(strSaleReturnID) > 0 Then
                strData = dbac.fn_concat("SaleReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strSaleReturnID, 0)
                arData.Add(strData)
                arSql.Add("SP_01405_RaiseFA_SaleReturn")
            Else

                strData = dbac.fn_concat("ReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 0)
                arData.Add(strData)
                arSql.Add("SP_01407_RaiseFA_Receipt")

            End If
            
            'End If

            strResult = dbac.fn_sp_Execute(arSql, arData)

            If (strResult <> "-1" Or strResult <> "-100" Or strResult.Contains("Already Exists")) And strResult = "1" Then

                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.RECEIPTS, strTraID, strTraNo(1), 2)
                sb_SessClear()
            End If

            Return strResult

        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        sb_SessClear()
        Return ""
    End Function

    Sub sb_SessClear()
        Try
            HttpContext.Current.Session("SessReceiptID" & "_" & Guidid) = Nothing
            'HttpContext.Current.Session("Receiptflag") = Nothing
            If Not (Session("SessReceipt" & "_" & Guidid) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessReceipt" & "_" & Guidid), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessReceipt" & "_" & Guidid) = dt
            End If

            Session("SessOnBehalfReceiptID" & "_" & Guidid) = Nothing
            If Not (Session("SessOnBehalfReceipt" & "_" & Guidid) Is Nothing) Then
                Dim dtOnBehalf As DataTable
                dtOnBehalf = CType(Session("SessOnBehalfReceipt" & "_" & Guidid), DataTable)
                dtOnBehalf.Rows.Clear()
                dtOnBehalf.AcceptChanges()
                Session("SessOnBehalfReceipt" & "_" & Guidid) = dtOnBehalf
            End If

        Catch ex As Exception

        End Try
    End Sub

    <WebMethod(EnableSession:=True)> _
        Public Function GetBillNo(ByVal searchtest As String, ByVal CustomerID As String, ByVal strDate As String) As String

        Try
            Dim ds As New Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            Dim strParam As String = ""
            Dim DSDATE As New DataSet

            Dim strData As String = ""
            strData = dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 139, 0)
            DSDATE = dbac.fn_sp_DataSet("SP_10300_S_ReceiptAOption", strData)

            strParam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            strParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("Finyear"), 1)
            strParam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CustomerID, 1)
            strParam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strDate, 1)
            strParam &= dbac.fn_concat("AODate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, DSDATE.Tables(0).Rows(0)("Value"), 1)
            strParam &= dbac.fn_concat("No", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0)

            ds = dbac.fn_sp_DataSetTblNm("SP_01092_S_InvoiceNO", strParam, "BillNo")

            Dim cv As New ConvertDtToStr, ret As String
            ret = cv.ConvertDtToStr(ds.Tables("BillNo"), "No", "BillNo_ID")
            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
  Public Function fn_GetBillData(ByVal strparam As String) As String
        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim retstring As String = ""

            ds = dbac.fn_sp_DataSetTblNm("SP_01092_S_InvoiceDet", strparam, "RDet")

            Dim strBillAmount As String = ""
            Dim strPrevCollected As String = ""
            Dim strPrevBalance As String = ""
            Dim strAdjustmentdate As String = ""


            If Not ds Is Nothing Then
                If (ds.Tables("RDet").Rows.Count > 0) Then

                    If Not IsDBNull(ds.Tables("RDet").Rows(0)("GrandTotalAmount")) Then
                        strBillAmount = ds.Tables("RDet").Rows(0)("GrandTotalAmount")
                    End If
                    If Not IsDBNull(ds.Tables("RDet").Rows(0)("PrevCollected")) Then
                        strPrevCollected = ds.Tables("RDet").Rows(0)("PrevCollected")
                    End If

                    If Not IsDBNull(ds.Tables("RDet").Rows(0)("PrevBalance")) Then
                        strPrevBalance = ds.Tables("RDet").Rows(0)("PrevBalance")
                    End If

                    If Not IsDBNull(ds.Tables("RDet").Rows(0)("Adjustmentdate")) Then
                        strAdjustmentdate = ds.Tables("RDet").Rows(0)("Adjustmentdate")
                    End If
                End If
            End If

            retstring = strBillAmount & "^" & strPrevCollected & "^" & strPrevBalance & "^" & strAdjustmentdate
            Return retstring
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    '<WebMethod(EnableSession:=True)> _
    'Public Function fn_GetBillData(ByVal strparam As String) As String
    '    Try
    '        Dim ds As New DataSet
    '        Dim dbac As New DBAccess.DBAccess
    '        Dim retstring As String = ""
    '        Dim strItem As String = ""
    '        Dim RateType As Integer
    '        Dim txt_Rate As TextBox

    '        strparam = dbac.fn_StrReplace(strparam, "BranchID", HttpContext.Current.Session("BranchID"))
    '        ds = dbac.fn_sp_DataSetTblNm("SP_01092_S_InvoiceDet", strparam, "BDet")
    '        Dim intbillid As Integer = 0
    '        Dim grandtot As Double
    '        Dim prevallocated As Double
    '        Dim prevbal As Double
    '        Dim adjustdate As String
    '        Dim repdetid, intbillno As Integer
    '        If Not ds Is Nothing Then
    '            If (ds.Tables("BDet").Rows.Count > 0) Then

    '                If Not IsDBNull(ds.Tables("BDet").Rows(0)("No")) Then
    '                    intbillno = ds.Tables("BDet").Rows(0)("No")
    '                End If
    '                If Not IsDBNull(ds.Tables("BDet").Rows(0)("SaleID")) Then
    '                    intbillid = ds.Tables("BDet").Rows(0)("SaleID")
    '                End If

    '                If Not IsDBNull(ds.Tables("BDet").Rows(0)("GrandTotalAmount")) Then
    '                    grandtot = ds.Tables("BDet").Rows(0)("GrandTotalAmount")
    '                End If

    '                If Not IsDBNull(ds.Tables("BDet").Rows(0)("PrevCollected")) Then
    '                    prevallocated = ds.Tables("BDet").Rows(0)("PrevCollected")
    '                End If

    '                If Not IsDBNull(ds.Tables("BDet").Rows(0)("PrevBalance")) Then
    '                    prevbal = ds.Tables("BDet").Rows(0)("PrevBalance")
    '                End If
    '                If Not IsDBNull(ds.Tables("BDet").Rows(0)("Adjustmentdate")) Then
    '                    adjustdate = ds.Tables("BDet").Rows(0)("Adjustmentdate")
    '                End If

    '                repdetid = "0"
    '            End If
    '        End If

    '        retstring = intbillno & "^" & intbillid & "^" & grandtot & "^" & prevallocated & "^" & prevbal & "^" & adjustdate & "^" & repdetid
    '        Return retstring


    '    Catch ex As Exception
    '        Return ex.Message
    '    End Try
    'End Function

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
    Public Function fnGetOtherBranchList(ByVal searchtest As String) As String
        Try
            Dim ds As Data.DataSet
            Dim strData As String = ""
            Dim ret As String = ""
            strData = dbac.fn_concat("BranchID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            strData &= dbac.fn_concat("BranchName ", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_02202_S_OtherBranch", strData, "OtherBranch")
            Dim cv As New ConvertDtToStr
            ret = cv.ConvertDtToStr(ds.Tables("OtherBranch"), "Name", "BranchID")

            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
End Class
