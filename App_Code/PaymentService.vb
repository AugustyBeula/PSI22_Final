Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class PaymentService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    '   Dim dbac As New DBAccess.DBAccess()
    Dim dbac As New ClsDBAccess.ClsDBAccess
    Dim CurrentDate = Format(Now, "dd-MMM-yyyy")
    Dim strerrmsg As String
    Dim ds As New DataSet
    Dim lngSearchList As New SearchList
    Dim Guidid As String = ""
    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Dim dt As New System.Data.DataTable
        Dim strRetval As String = ""
        Dim strRetval1 As String = ""
        Dim strData As String
        Dim ArData As New ArrayList
        Dim ArSql As New ArrayList
        Dim dblAdjustment As Double = "0"
        Dim dblGridTotal As Double
        Dim intI, intJ As Integer
        Dim strAgainstValue(), strAmountValue() As String
        Dim strAgaid() As String
        Dim Dr() As Data.DataRow
        Dim strwefdate As String
        Dim ArTableName As New ArrayList
        Dim dsat As New DataSet
        Dim dspo As New DataSet
        Dim ArrData As New ArrayList
        Dim ArrSql As New ArrayList
        Dim ArraData As New ArrayList
        Dim Arrasql As New ArrayList
        Dim ArraTableName As New ArrayList
        Dim strSupplierID() As String
        Dim strdate() As String
        Dim SUPID As String
        Dim strTraNo() As String = strparam.Split("^")
        strparam = strTraNo(0)
        Guidid = strTraNo(1)
        Dim DblOpeningAmount As Double

        DblOpeningAmount = dbac.fn_StrRetVal(strparam, "OpeningAmount")

        Try
            strparam &= dbac.fn_concat("CreatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDtTime(Session("offset")), 1)
            strparam &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)
            strparam = dbac.fn_StrReplace(strparam, "BranchID", HttpContext.Current.Session("BranchID"))
            strAgaid = Split(strparam, "~")
            Dim strAmount = strAgaid(13)
            Dim strAgainst = strAgaid(14)
            Dim strSuppID = strAgaid(7)
            Dim Strdat = strAgaid(5)
            SUPID = strAgaid(7)
            strAgainstvalue = Split(strAgainst, "$")
            strAmountValue = Split(strAmount, "$")
            strSupplierID = Split(strSuppID, "$") 'Dhanam
            strdate = Split(Strdat, "$")
            If strAgainstvalue(2) <> 2 Then
                If (Not HttpContext.Current.Session("SessPayment" & "_" & Guidid) Is Nothing) Then
                    dt = CType(HttpContext.Current.Session("SessPayment" & "_" & Guidid), System.Data.DataTable)
                    If dt.Rows.Count > 0 Then
                        Dr = dbac.fn_UpdateDetail_Dt_DX(dt)
                        For intJ = 0 To Dr.Length - 1
                            If CDbl(Dr(intJ)("NewBalance")) < 0 Then
                                strRetval &= "Current Payment must be Less than PrevBalance Amount for BillNo " & Dr(intJ)("BillNo") & Chr(13)
                            End If
                        Next

                        If strRetval <> "" Then
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PAYMENTS, "", "", 1, strRetval)
                            Return strRetval
                        End If

                        For intJ = 0 To Dr.Length - 1
                            dblGridTotal += Dr(intJ)("CurrPayment")
                        Next
                    End If
                    If strAmountValue(2) < dblGridTotal Then
                        strRetval = "Grid Total Amount should be Less then Amount Value"
                    End If
                    If strRetval <> "" Then
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PAYMENTS, "", "", 1, strRetval)
                        Return strRetval
                    End If
                End If
            End If

            'Check Voucher completion in multi system/tab handling
            Dim Resulr As String = ""
            Dim Dv() As DataRow
            Dv = dbac.fn_UpdateDetail_Dt_DX(dt)
            For intI = 0 To Dv.Length - 1
                Dim DTAMt As String
                Dim BillNo As Integer = CInt(Dv(intI)("BillNo"))
                Dim Vtype As Integer = CInt(Dv(intI)("VType_id"))
                DTAMt = GetBillNo(BillNo, strSupplierID(2), Vtype, strdate(2))
                If DTAMt = "" Then
                    Resulr = "Bill No " & BillNo & " is already completed"
                    Return Resulr
                End If
            Next



            strparam = dbac.fn_StrReplace(strparam, "AdjustedAmount", dblGridTotal)
            ArData.Add(strparam)
            ArSql.Add("SP_01112_IU_Payment")


            If strAgainstValue(2) <> 2 Then

                'Dim Dv() As DataRow
                'Dv = dbac.fn_UpdateDetail_Dt_DX(dt)

                ' For i = 0 To dt.Rows.Count - 1
                For intI = 0 To Dv.Length - 1
                    strData = dbac.fn_concat("PaymentDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                    strData &= dbac.fn_concat("PaymentID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                    If Dv(intI)("VType_id") = 1 Then
                        strData &= dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        strData &= dbac.fn_concat("PurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(intI)("BillNo_ID"), 1)
                    ElseIf Dv(intI)("VType_id") = 2 Then
                        strData &= dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(intI)("BillNo_ID"), 1)
                        strData &= dbac.fn_concat("PurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                    End If
                    strData &= dbac.fn_concat("ReceivedAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(intI)("CurrPayment"), 1)
                    strData &= dbac.fn_concat("AdjustedDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Dv(intI)("Adjustmentdate"), 1)
                    strData &= dbac.fn_concat("Adjusted_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)
                    ArData.Add(strData)
                    ArSql.Add("SP_01113_IU_Payment")
                Next
            End If
            Dim strPaymentType As String = dbac.fn_StrRetVal(strparam, "PaymentType")
            'FA_Voucher
            'If strPaymentType = "1" Then
            strData = dbac.fn_concat("PaymentID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 0)
            ArData.Add(strData)
            ArSql.Add("SP_01406_RaiseFA_Payment")
            'End If

            'Dhanam
            'If (strAgainstValue(2) = 3) Then
            If CDbl(DblOpeningAmount) > 0 Then

                strData = ""
                ArrData.Add(strData)
                ArrSql.Add("USP_11052_S_PaymentaOptions")
                ArTableName.Add("aOptions")
                dsat = dbac.fn_sp_DataSetTblNm(ArrSql, ArrData, ArTableName)
                strwefdate = dsat.Tables("aOptions").Rows(0)("value")

            End If

            'If (strAgainstValue(2) = 3) Then

            If CDbl(DblOpeningAmount) > 0 Then
                strData = dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                strData &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strwefdate, 1)
                strData &= dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strSupplierID(2), 1)
                strData &= dbac.fn_concat("PaymentID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)
                ArraData.Add(strData)
                Arrasql.Add("USP_11051_S_PaymentOpeningBalance")
                ArraTableName.Add("PayOpeBalance")
                dspo = dbac.fn_sp_DataSetTblNm(Arrasql, ArraData, ArraTableName)
                If Not dspo Is Nothing Then
                    If (dspo.Tables("PayOpeBalance").Rows.Count > 0) Then
                        Dim stropnbal As String = dspo.Tables("PayOpeBalance").Rows(0)("OpeningBal")
                        If CDbl(DblOpeningAmount) > CDbl(stropnbal) Then
                            strRetval1 &= "Opening Amount( " & DblOpeningAmount & " ) should be <= Opening Balance( " & stropnbal & " )"
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PAYMENTS, "", "", 1, strRetval1)
                            Return strRetval1
                        End If
                    Else
                        strRetval1 &= "Opening Amount( " & DblOpeningAmount & " ) should be <= Opening Balance( " & "0.00 )"
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PAYMENTS, "", "", 1, strRetval1)
                        Return strRetval1
                    End If
                End If
            End If
            'Dhanam
            If (strRetval1 = "") Then
                strRetval = dbac.fn_InsMasDet_RetAutos(ArSql, ArData)
                If (strRetval.IndexOf(":") >= "1") Then
                    Dim strTraIDNOSplit() As String = strRetval.Split(":")
                    dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.PAYMENTS, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
                    sb_SessClear()
                End If


                Return strRetval
            End If
        Catch ex As Exception
            If ex.Message.Contains("already") Then
                Return ex.Message
            End If
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Guidid = strparam
        Dim dt As System.Data.DataTable
        dt = CType(HttpContext.Current.Session("SessPayment" & "_" & Guidid), System.Data.DataTable)
        dt.Rows.Clear()
        dt.AcceptChanges()
        HttpContext.Current.Session("SessPayment" & "_" & Guidid) = dt
        Return "1"
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Dim strReturn As String
        Dim strTraNo() As String = strparam.Split("^")
        strparam = strTraNo(0)
        Guidid = strTraNo(1)
        Try
            strReturn = (dbac.fn_sp_Execute("SP_01117_D_Payments", strparam))
            If strReturn <> "-1" And strReturn = "1" Then
                Dim strTraID As String = dbac.fn_StrRetVal(strparam, "PaymentID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.PAYMENTS, strTraID, strTraNo(1), 3)
                Return strReturn
            End If

        Catch ex As Exception
            Return "-1"
        End Try
        Return ""
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate

        Dim ArrData As New ArrayList
        Dim ArrSql As New ArrayList
        Dim ArraData As New ArrayList
        Dim Arrasql As New ArrayList
        Dim ArraTableName As New ArrayList
        Dim ArTableName As New ArrayList
        Dim strwefdate As String
        Dim dsat As New DataSet
        Dim strRetval1 As String = ""
        Dim dspo As New DataSet


        Dim dt As New System.Data.DataTable
        Dim strRetval As String = ""
        Dim strData As String
        Dim ArData As New ArrayList
        Dim ArSql As New ArrayList
        Dim dblAdjustment As Double
        Dim dblGridTotal As Double
        Dim intI, intJ As Integer
        Dim strAgainstValue(), strAmountValue() As String
        Dim strAgaid() As String
        Dim Dr() As Data.DataRow
        Dim strParamDel As String
        Dim strSplitDel() As String
        Dim strTraNo() As String = strparam.Split("^")
        strparam = strTraNo(0)
        Guidid = strTraNo(2)
        Try

            If (Not HttpContext.Current.Session("SessPaymentID" & "_" & Guidid) Is Nothing) Then
                strParamDel = CType(HttpContext.Current.Session("SessPaymentID" & "_" & Guidid), String)
                If strParamDel.Trim <> "" Then
                    strSplitDel = strParamDel.Split(",")
                    For intI = 0 To UBound(strSplitDel)
                        strParamDel = dbac.fn_concat("PaymentDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strSplitDel(intI), 0)
                        ArData.Add(strParamDel)
                        ArSql.Add("SP_01118_D_PaymentDet")
                    Next
                End If
            End If


            Dim strPaymentType As String = dbac.fn_StrRetVal(strparam, "PaymentType")
            Dim strVoucherID As String = dbac.fn_StrRetVal(strparam, "PaymentID")

            Dim DblOpeningAmount As Double
            Dim intSupplierID As Integer
            DblOpeningAmount = dbac.fn_StrRetVal(strparam, "OpeningAmount")
            intSupplierID = dbac.fn_StrRetVal(strparam, "SupplierID")


            If CDbl(DblOpeningAmount) > 0 Then

                strData = ""
                ArrData.Add(strData)
                ArrSql.Add("USP_11052_S_PaymentaOptions")
                ArTableName.Add("aOptions")
                dsat = dbac.fn_sp_DataSetTblNm(ArrSql, ArrData, ArTableName)
                strwefdate = dsat.Tables("aOptions").Rows(0)("value")

            End If

            'If (strAgainstValue(2) = 3) Then

            If CDbl(DblOpeningAmount) > 0 Then
                strData = dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                strData &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strwefdate, 1)
                strData &= dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intSupplierID, 1)
                strData &= dbac.fn_concat("PaymentID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strVoucherID, 0)
                ArraData.Add(strData)
                Arrasql.Add("USP_11051_S_PaymentOpeningBalance")
                ArraTableName.Add("PayOpeBalance")
                dspo = dbac.fn_sp_DataSetTblNm(Arrasql, ArraData, ArraTableName)
                If Not dspo Is Nothing Then
                    If (dspo.Tables("PayOpeBalance").Rows.Count > 0) Then
                        Dim stropnbal As String = dspo.Tables("PayOpeBalance").Rows(0)("OpeningBal")
                        If CDbl(DblOpeningAmount) > CDbl(stropnbal) Then
                            strRetval1 &= "Amount( " & DblOpeningAmount & " ) should be <= Opening Balance( " & stropnbal & " )"
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PAYMENTS, strVoucherID, strTraNo(1), 2, strRetval1)
                            Return strRetval1
                        End If
                    Else
                        strRetval1 &= "Amount( " & DblOpeningAmount & " ) should be <= Opening Balance( " & "0.00 )"
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PAYMENTS, strVoucherID, strTraNo(1), 2, strRetval1)
                        Return strRetval1
                    End If
                End If
            End If


            strparam &= dbac.fn_concat("UpdatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDtTime(Session("offset")), 1)
            strparam &= dbac.fn_concat("Updated_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)
            strparam = dbac.fn_StrReplace(strparam, "BranchID", HttpContext.Current.Session("BranchID"))
            strAgaid = Split(strparam, "~")
            Dim strAmount = strAgaid(13)
            Dim strAgainst = strAgaid(14)
            strAgainstValue = Split(strAgainst, "$")
            strAmountValue = Split(strAmount, "$")

            If strAgainstValue(2) <> 2 Then
                If (Not HttpContext.Current.Session("SessPayment" & "_" & Guidid) Is Nothing) Then
                    dt = CType(HttpContext.Current.Session("SessPayment" & "_" & Guidid), System.Data.DataTable)
                    If dt.Rows.Count > 0 Then
                        Dr = dbac.fn_UpdateDetail_Dt_DX(dt)

                        For intJ = 0 To Dr.Length - 1
                            If CDbl(Dr(intJ)("NewBalance")) < 0 Then
                                strRetval &= "Current Payment must be Less than PrevBalance Amount for BillNo " & Dr(intJ)("BillNo") & Chr(13)
                            End If
                        Next

                        If strRetval <> "" Then
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PAYMENTS, strVoucherID, strTraNo(1), 2, strRetval)
                            Return strRetval
                        End If

                        For intJ = 0 To Dr.Length - 1
                            dblGridTotal += Dr(intJ)("CurrPayment")
                        Next
                    End If
                End If
                If strAmountValue(2) < dblGridTotal Then
                    strRetval = "Grid Total Amount should be Less then Amount Value"
                End If
                If strRetval <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PAYMENTS, strVoucherID, strTraNo(1), 2, strRetval)
                    Return strRetval
                End If
            End If
            Dim Resulr As String
            Dim Dv() As DataRow
            Dv = dbac.fn_UpdateDetail_Dt_NDX(dt)
        




            strparam = dbac.fn_StrReplace(strparam, "AdjustedAmount", dblGridTotal)
            ' strparam = dbac.fn_StrReplace(strparam, "AdjustedAmount", dbladjustment)
            ArData.Add(strparam)
            ArSql.Add("SP_01112_IU_Payment")


            If strAgainstValue(2) <> 2 Then
               
                ' For i = 0 To dt.Rows.Count - 1
                For intI = 0 To Dv.Length - 1
                    strData = dbac.fn_concat("PaymentDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(intI)("PaymentDetailID"), 1)
                    strData &= strAgaid(0) & "~" 'dbac.fn_concat("PaymentID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(inti)(""), 1)
                    If Dv(intI)("VType_id") = 1 Then
                        strData &= dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        strData &= dbac.fn_concat("PurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(intI)("BillNo_ID"), 1)
                    ElseIf Dv(intI)("VType_id") = 2 Then
                        strData &= dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(intI)("BillNo_ID"), 1)
                        strData &= dbac.fn_concat("PurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                    End If
                    strData &= dbac.fn_concat("ReceivedAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(intI)("CurrPayment"), 1)
                    strData &= dbac.fn_concat("AdjustedDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Dv(intI)("Adjustmentdate"), 1)
                    strData &= dbac.fn_concat("Adjusted_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)
                    ArData.Add(strData)
                    ArSql.Add("SP_01113_IU_Payment")
                Next
            End If

            'FA_Voucher
            'If strPaymentType = "1" Then
            strData = dbac.fn_concat("PaymentID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 0)
            ArData.Add(strData)
            ArSql.Add("SP_01406_RaiseFA_Payment")
            'End If

            strRetval = dbac.fn_sp_Execute(ArSql, ArData)
            If strRetval = "1" And strRetval <> "-1" AndAlso Not strRetval.Contains("Already Exists") Then
                Dim strTraID As String = dbac.fn_StrRetVal(strparam, "PaymentID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.PAYMENTS, strTraID, strTraNo(1), 2)
                sb_SessClear()
            End If
            Return strRetval
        Catch ex As Exception
            Return strRetval
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return ""
    End Function
    Sub sb_SessClear()
        HttpContext.Current.Session("SessPaymentID" & "_" & Guidid) = Nothing
        If Not (Session("SessPayment" & "_" & Guidid) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("SessPayment" & "_" & Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessPayment" & "_" & Guidid) = dt
        End If
    End Sub
    'GetBillNo
    <WebMethod(EnableSession:=True)> _
        Public Function GetBillNo(ByVal searchtest As String, ByVal SupplierID As String, ByVal BillType As String, ByVal strDate As String) As String

        Try
            Dim ds As New Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            Dim strParam As String = ""

            Dim DSDATE As New DataSet

            Dim strData As String = ""
            strData = dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 140, 0)
            DSDATE = dbac.fn_sp_DataSet("SP_10300_S_ReceiptAOption", strData)

            strParam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            strParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("Finyear"), 1)
            strParam &= dbac.fn_concat("Supplierid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, SupplierID, 1)
            strParam &= dbac.fn_concat("No", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
            strParam &= dbac.fn_concat("PurType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, BillType, 1)
            strParam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strDate, 1)
            strParam &= dbac.fn_concat("AODate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, DSDATE.Tables(0).Rows(0)("Value"), 0)

            ds = dbac.fn_sp_DataSetTblNm("SP_01115_S_PurchaseDetno", strParam, "BillNo")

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
            'Dim intType As String = dbac.fn_StrRetVal(strparam, "Type")
            'Dim strBillID As String = dbac.fn_StrRetVal(strparam, "No")
            'Dim strReceiptID As String = dbac.fn_StrRetVal(strparam, "ReceiptID")

            ds = dbac.fn_sp_DataSetTblNm("SP_01115_S_PurchaseDet", strparam, "PDet")

            Dim strBillAmount As String = ""
            Dim strPrevCollected As String = ""
            Dim strPrevBalance As String = ""
            Dim strAdjustmentdate As String = ""
            Dim strSupplierBillNo As String = ""


            If Not ds Is Nothing Then
                If (ds.Tables("PDet").Rows.Count > 0) Then

                    If Not IsDBNull(ds.Tables("PDet").Rows(0)("GrandTotalAmount")) Then
                        strBillAmount = ds.Tables("PDet").Rows(0)("GrandTotalAmount")
                    End If
                    If Not IsDBNull(ds.Tables("PDet").Rows(0)("PrevPayment")) Then
                        strPrevCollected = ds.Tables("PDet").Rows(0)("PrevPayment")
                    End If

                    If Not IsDBNull(ds.Tables("PDet").Rows(0)("PrevBalance")) Then
                        strPrevBalance = ds.Tables("PDet").Rows(0)("PrevBalance")
                    End If

                    If Not IsDBNull(ds.Tables("PDet").Rows(0)("Adjustmentdate")) Then
                        strAdjustmentdate = ds.Tables("PDet").Rows(0)("Adjustmentdate")
                    End If

                    If Not IsDBNull(ds.Tables("PDet").Rows(0)("SupplierBillNo")) Then
                        strSupplierBillNo = ds.Tables("PDet").Rows(0)("SupplierBillNo")
                    End If

                End If
            End If

            retstring = strBillAmount & "^" & strPrevCollected & "^" & strPrevBalance & "^" & strAdjustmentdate & "^" & strSupplierBillNo
            Return retstring
        Catch ex As Exception
            Return ex.Message
        End Try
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
End Class
