Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    <System.Web.Script.Services.ScriptService()> _
Public Class VoucherService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    'Dim dbac As New DBAccess.DBAccess
    Dim dbac As New ClsDBAccess.ClsDBAccess
    Dim inti As Int16
    Dim dt As New DataTable
    Dim strretval As String = ""
    Dim strResult As String = ""
    Dim lngSearchList As New SearchList
    Dim strError As String = ""
    Dim strError1 As String = ""

    Dim Guidid As String = ""
    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Dim dtFilter() As DataRow
        Dim STRDATA As String, ardata As New ArrayList, ardataDET As New ArrayList
        Dim arsql As New ArrayList
        Dim arsqlDET As New ArrayList
        Dim intDCount As Int16                  'intDCount is Details Count
        Dim boltoBeRec As Boolean               'boltoBeRec id ToBeReconsiled
        Dim intCRID, intDBID As Int16           'intCRID is first Cr LedgerID. intDBID is first Dr LedgerID
        Dim intCRCount, intDBCount As Int16     'CR/DB A/CType Count
        Dim dblAmount As Double = 0
        'Dim intVoucherID As Int64 SESSION_VICKY
        'Dim strVoucherID As String = "" SESSION_VICKY
        Try
            If strparam = "" Then
                Return ""
            End If
            ''''''--------FOR SESSION HANDLING - VIGNESHKANNAN -@ 05-Jul-2024---------''''''
            Dim sessionkeyspliter() As String = strparam.Split("^")
            Guidid = sessionkeyspliter(1)
            strparam = sessionkeyspliter(0)
            ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
            Dim strDebit As Double = "0"
            If (Not HttpContext.Current.Session("SessVOCType" + "_" + Guidid) Is Nothing) Then ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''

                dt = CType(HttpContext.Current.Session("SessVOCType" + "_" + Guidid), System.Data.DataTable) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
                Dim arDrAmountCheck() As Data.DataRow
                arDrAmountCheck = dbac.fn_UpdateDetail_Dt_DX(dt)

                For inti = 0 To arDrAmountCheck.Length - 1
                    strDebit += CDbl(Val(arDrAmountCheck(inti)("Debit")))
                Next

                If strDebit <= "0.0" Then
                    strretval = "Caution - It seems you have double clicked, here after kindly click once."
                End If
                If strretval <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.VOUCHER, "", "", 1, strretval)
                    Return strretval
                End If

                'LedgerID
                For inti = 0 To dt.Rows.Count - 1
                    If dt.Rows(inti)("BaseLedgerId") = 2 Then
                        boltoBeRec = True
                        Exit For
                    Else
                        boltoBeRec = False
                    End If
                Next

                'tmFA_Voucher Amount
                For inti = 0 To dt.Rows.Count - 1
                    dblAmount = dblAmount + CDbl(Val(dt.Rows(inti)("Debit")))
                Next

                'Filter Credit Row Count
                dtFilter = dt.Select("ACType_ID=" & 1)
                intCRID = dtFilter(0)("LedgerID")
                intCRCount = dtFilter.Length
                dt.AcceptChanges()

                'Filter Debit Row Count
                dtFilter = dt.Select("ACType_ID=" & 2)
                intDBID = dtFilter(0)("LedgerID")
                intDBCount = dtFilter.Length
                dt.AcceptChanges()

                REM Check this Ledger is Valid for Current VoucherType Related Ledgers.
                Dim ChkResult As String = ""
                Dim strparamsplit() As String = strparam.Split("~")
                Dim strVOChID() As String = strparamsplit(2).Split("$")
                ChkResult = ValidLedger(strVOChID(2))
                If ChkResult <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.VOUCHER, "", "", 1, ChkResult)
                    Return ChkResult
                End If

                REM Check this BillReference is Valid for Current VoucherType and Related Ledgers.
                Dim strFAVoucherID As String = ""
                ChkResult = ValidateBillReference(strFAVoucherID)

                If ChkResult <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.VOUCHER, "", "", 1, ChkResult)
                    Return ChkResult
                End If

                Dim DSLedger As New DataSet
                Dim arParam As New ArrayList
                Dim arSqlData As New ArrayList
                Dim artblName As New ArrayList
                Dim strLedgerExpired As String = ""

                For inti As Integer = 0 To dt.Rows.Count - 1
                    STRDATA = dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("Finyear"), 1)
                    STRDATA &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("LedgerID"), 0)

                    arParam.Add(STRDATA)
                    arSqlData.Add("SP_20372_S_ledgerExpired")
                    artblName.Add("Ledger" & inti)

                Next

                DSLedger = dbac.fn_sp_DataSetTblNm(arSqlData, arParam, artblName)

                If Not DSLedger Is Nothing Then
                    If DSLedger.Tables.Count > 0 Then
                        For inti As Integer = 0 To dt.Rows.Count - 1
                            If DSLedger.Tables("Ledger" & CStr(inti)).Rows(0)("Ledger") = -100 Then
                                strLedgerExpired &= DSLedger.Tables("Ledger" & CStr(inti)).Rows(0)("LedgerName") & Environment.NewLine
                            End If
                        Next
                    End If
                End If

                If strLedgerExpired <> "" Then
                    'Return "Ledger Name Expired " & Environment.NewLine & strLedgerExpired
                    strError = "Ledger Name Expired " & Environment.NewLine & strLedgerExpired
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.VOUCHER, "", "", 1, strError)
                    Return strError
                End If

                intDCount = dt.Rows.Count
                strparam = dbac.fn_StrReplace(strparam, "CompanyID", HttpContext.Current.Session("companyid"))
                strparam = dbac.fn_StrReplace(strparam, "BranchID", HttpContext.Current.Session("BranchID"))
                strparam = dbac.fn_StrReplace(strparam, "DetailsCount", intDCount)
                strparam = dbac.fn_StrReplace(strparam, "ToBeReconsiled", boltoBeRec)
                strparam &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dblAmount, 1)
                strparam &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 1)
                strparam &= dbac.fn_concat("BillVouchinID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)


                'strparam = strparam.Replace("CID", HttpContext.Current.Session("companyid"))
                'strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))
                'strparam = strparam.Replace("DCount", intDCount)
                'strparam = strparam.Replace("TBRec", boltoBeRec)

                '<-- SESSION_VICKY
                ardata.Add(strparam)
                arsql.Add("SP_FA_01074_I_Vouchers")
                ' SESSION_VICKY -->

                dbac.OpenDatabase()
                dbac.BeginDBTransaction()

                '' strResult = dbac.fn_sp_ExecuteScalar("SP_FA_01074_I_Vouchers", strparam)
                'intVoucherID = Val(strResult)
                'strVoucherID = strResult

                'Dim maxRetries As Integer = 2
                'Dim retryDelay As Integer = 1000 ' milliseconds
                'Dim retryCount As Integer = 0
                'While retryCount < maxRetries

                '<-- SESSION_VICKY
                'strResult = dbac.fn_sp_ExecuteScalar("SP_FA_01074_I_Vouchers", strparam)
                'If strResult.IndexOf(":") >= 1 Then
                '    intVoucherID = Val(strResult)
                '    strVoucherID = strResult
                'End If
                'SESSION_VICKY -->

                'End While


                ' Check for Every Rows Credit & Debit  Values is 0
                For inti = 0 To dt.Rows.Count - 1
                    strDebit += CDbl(Val(dt.Rows(inti)("Debit")))
                Next

                ChkResult = ""
                For inti = 0 To dt.Rows.Count - 1
                    If dt.Rows(inti)("Credit") = "" And dt.Rows(inti)("Debit") = "" Then
                        ChkResult &= dt.Rows(inti)("LedgerName") & " Ledger Credit & Debit Values is 0 " & Chr(13)
                    End If
                Next

                If ChkResult <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.VOUCHER, "", "", 1, ChkResult)
                    Return ChkResult
                End If

                ' Check this Ledger is Valid for Current VoucherType Related Ledgers.

                ' ''Dim strparamsplit() As String = strparam.Split("~")
                ' ''Dim strVOChID() As String = strparamsplit(2).Split("$")
                ' ''ChkResult = ValidLedger(strVOChID(2))
                ' ''If ChkResult <> "" Then
                ' ''    Return ChkResult
                ' ''End If

                ' ''dbac.OpenDatabase()
                ' ''dbac.BeginDBTransaction()

                For inti = 0 To dt.Rows.Count - 1
                    STRDATA = dbac.fn_concat("FA_VoucherDetailsID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                    STRDATA &= dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1) '<-- SESSION_VICKY
                    'STRDATA &= dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intVoucherID, 1) '<-- SESSION_VICKY
                    STRDATA &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("LedgerID"), 1)
                    If dt.Rows(inti)("ACType_ID") = 1 Then
                        STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, -dt.Rows(inti)("Credit"), 1)
                    Else
                        STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(inti)("Debit"), 1)
                    End If

                    If dt.Rows(inti)("ACType_ID") = 1 Then
                        STRDATA &= dbac.fn_concat("Sibling_FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intDBID, 1)
                    Else
                        STRDATA &= dbac.fn_concat("Sibling_FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intCRID, 1)
                    End If
                    If dt.Rows(inti)("ACType_ID") = 1 Then
                        STRDATA &= dbac.fn_concat("SiblingCount", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, intDBCount, 1)
                    Else
                        STRDATA &= dbac.fn_concat("SiblingCount", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, intCRCount, 1)
                    End If
                    STRDATA &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("Finyear"), 0)

                    ardata.Add(STRDATA) '<-- SESSION_VICKY
                    arsql.Add("SP_FA_01073_IU_VoucherDet") '<-- SESSION_VICKY

                    '<-- SESSION_VICKY
                    'strResult = dbac.fn_sp_ExecuteScalar("SP_FA_01073_IU_VoucherDet", STRDATA)
                    'Dim intVoucherDetailID As Int64
                    'intVoucherDetailID = Val(strResult)
                    ' SESSION_VICKY -->

                    Dim dtCostSummary As DataTable = CType(HttpContext.Current.Session("DT_VoucherCostSummary" + "_" + Guidid), DataTable) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
                    Dim drCstSumm() As DataRow
                    drCstSumm = dtCostSummary.Select("LedgerID = " & dt.Rows(inti)("LedgerID") & " AND ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
                    Dim strDetData As String = ""
                    If drCstSumm.Length > 0 Then
                        Dim intj As Integer
                        For intj = 0 To drCstSumm.Length - 1
                            strDetData = dbac.fn_concat("FA_CCDetailsID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                            'strDetData &= dbac.fn_concat("FA_VoucherDetailsID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intVoucherDetailID, 1) '<-- SESSION_VICKY
                            strDetData &= dbac.fn_concat("FA_VoucherDetailsID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "Detautonumid", 1) '<-- SESSION_VICKY
                            strDetData &= dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1) '<-- SESSION_VICKY
                            'strDetData &= dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intVoucherID, 1)'<-- SESSION_VICKY
                            strDetData &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drCstSumm(intj)("LedgerID"), 1)
                            strDetData &= dbac.fn_concat("FA_CostCentreID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drCstSumm(intj)("CostCentreID"), 1)
                            strDetData &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, IIf(dt.Rows(inti)("ACType_ID") = 1, -drCstSumm(intj)("Amount"), drCstSumm(intj)("Amount")), 0)
                            ' ''strDetData &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, drCstSumm(intj)("Amount"), 0)
                            'strResult = dbac.fn_sp_ExecuteScalar("USP_20178_IU_VouchersCostCentre", strDetData) '<-- SESSION_VICKY

                            ardataDET.Add(strDetData) '<-- SESSION_VICKY
                            arsqlDET.Add("USP_20178_IU_VouchersCostCentre") '<-- SESSION_VICKY
                        Next
                    End If

                    Dim dtBillRefSummary As DataTable = CType(HttpContext.Current.Session("DT_BillRefSummary" + "_" + Guidid), DataTable) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
                    Dim drBillRefSumm() As DataRow
                    drBillRefSumm = dtBillRefSummary.Select("LedgerID = '" & dt.Rows(inti)("LedgerID") & "' AND ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
                    Dim strRefData As String = ""
                    If drBillRefSumm.Length > 0 Then
                        Dim intj As Integer
                        For intj = 0 To drBillRefSumm.Length - 1
                            strRefData = dbac.fn_concat("FA_VoucherBRID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                            strRefData &= dbac.fn_concat("FA_RefAgainst", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, drBillRefSumm(intj)("FA_RefAgainst"), 1)
                            strRefData &= dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1) '<-- SESSION_VICKY
                            'strRefData &= dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intVoucherID, 1)'<-- SESSION_VICKY
                            'strRefData &= dbac.fn_concat("FA_VoucherDetailsID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intVoucherDetailID, 1) '<-- SESSION_VICKY
                            strRefData &= dbac.fn_concat("FA_VoucherDetailsID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "Detautonumid", 1) '<-- SESSION_VICKY
                            strRefData &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drBillRefSumm(intj)("LedgerID"), 1)
                            strRefData &= dbac.fn_concat("Ext_VoucherTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, RepNull(drBillRefSumm(intj)("Ext_VoucherTypeID")), 1)
                            strRefData &= dbac.fn_concat("Ext_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, RepNull(drBillRefSumm(intj)("Ext_VoucherID")), 1)
                            strRefData &= dbac.fn_concat("Particulars", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drBillRefSumm(intj)("ParticularsName"), 1)
                            strRefData &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, IIf(dt.Rows(inti)("ACType_ID") = 1, -drBillRefSumm(intj)("Amount"), drBillRefSumm(intj)("Amount")), 0)

                            'strResult = dbac.fn_sp_ExecuteScalar("USP_20189_IU_BillReference", strRefData)'<-- SESSION_VICKY
                            ardataDET.Add(strRefData) '<-- SESSION_VICKY
                            arsqlDET.Add("USP_20189_IU_BillReference") '<-- SESSION_VICKY
                        Next
                    End If
                Next
            End If

            'FA Sibling
            'STRDATA = dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intVoucherID, 0)'<-- SESSION_VICKY
            STRDATA = dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 0) '<-- SESSION_VICKY
            'strResult = dbac.fn_sp_ExecuteScalar("SP_01400_UpdateFASiblings", STRDATA) '<-- SESSION_VICKY
            ardata.Add(STRDATA) '<-- SESSION_VICKY
            arsql.Add("SP_01400_UpdateFASiblings") '<-- SESSION_VICKY

            '<-- SESSION_VICKY
            'If strVoucherID.IndexOf(":") >= 1 Then
            '    dbac.CommitDBTransaction()
            '    Dim strTraIDNOSplit() As String = strVoucherID.Split(":")
            '    dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.VOUCHER, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
            '    sb_SessClear()
            'End If

            'If strResult = "" Then
            '    Return strVoucherID
            'Else
            '    Return strResult
            'End If
            ' SESSION_VICKY -->

            'FA Sibling
            ' ''STRDATA = dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intVoucherID, 0)
            ' ''ardata.Add(STRDATA)
            ' ''arsql.Add("SP_01400_UpdateFASiblings")

            '<-- SESSION_VICKY
            'strretval = dbac.fn_InsMasDet_RetAutos(arsql, ardata)
            'strretval = dbac.fn_InsMasDet_RetAutos11M(arsql, arsqlDET, ardata, ardataDET)
            strretval = dbac.fn_InsMasDet_RetAutos11MDD_Session_FA(arsql, arsqlDET, ardata, ardataDET)
            If strretval.Contains("Already Exists") Then
                dbac.RollbackDBTransaction()
                Return strretval
            End If
            Dim strretvalSplit() As String = strretval.Split(":")
            If strretval.IndexOf(":") >= 1 Then
                'If (CInt(strretvalSplit(0)) > "1") Then
                dbac.CommitDBTransaction()
                Dim strTraIDNOSplit() As String = strretval.Split(":")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.VOUCHER, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
                sb_SessClear()
            End If

            If strResult = "" Then
                Return strretval
            Else
                Return strResult
            End If
            ' SESSION_VICKY -->

            'Return strretval
        Catch ex As Exception
            'dbac.CommitDBTransaction()
            'Return "-1"
            dbac.RollbackDBTransaction()
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        
        Dim dtFilter() As DataRow
        Dim STRDATA As String, ardata As New ArrayList, ardataDET As New ArrayList
        Dim arsql As New ArrayList
        Dim arsqlDET As New ArrayList
        Dim intDCount As Int16                  'intDCount is Details Count
        Dim boltoBeRec As Boolean                'boltoBeRec id ToBeReconsiled
        Dim intCRID, intDBID As Int16           ' intCRID is first Cr LedgerID. intDBID is first Dr LedgerID
        Dim intCRCount, intDBCount As Int16     'CR/DB A/CType Count
        Dim dblAmount As Double = 0
        Dim intVoucherID As Int64
        Dim strVoucherID As String = ""
        Dim strTraID As String = dbac.fn_StrRetVal(strparam, "FA_VoucherID")

        Try
            If strparam = "" Then
                Return ""
            End If

            Dim strTraNo() As String = strparam.Split("^")
            strparam = strTraNo(0)
            Guidid = strTraNo(2) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''

            If (Not HttpContext.Current.Session("SessVOCType" + "_" + Guidid) Is Nothing) Then ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
                dt = CType(HttpContext.Current.Session("SessVOCType" + "_" + Guidid), System.Data.DataTable) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
            End If

            Dim DSLedger As New DataSet
            Dim arParam As New ArrayList
            Dim arSqlData As New ArrayList
            Dim artblName As New ArrayList
            Dim strLedgerExpired As String = ""

            For inti As Integer = 0 To dt.Rows.Count - 1
                STRDATA = dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("Finyear"), 1)
                STRDATA &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("LedgerID"), 0)

                arParam.Add(STRDATA)
                arSqlData.Add("SP_20372_S_ledgerExpired")
                artblName.Add("Ledger" & inti)

            Next

            DSLedger = dbac.fn_sp_DataSetTblNm(arSqlData, arParam, artblName)

            If Not DSLedger Is Nothing Then
                If DSLedger.Tables.Count > 0 Then
                    For inti As Integer = 0 To dt.Rows.Count - 1
                        If DSLedger.Tables("Ledger" & CStr(inti)).Rows(0)("Ledger") = -100 Then
                            strLedgerExpired &= DSLedger.Tables("Ledger" & CStr(inti)).Rows(0)("LedgerName") & Environment.NewLine
                        End If
                    Next
                End If
            End If

            If strLedgerExpired <> "" Then
                'Return "Ledger Name Expired " & Environment.NewLine & strLedgerExpired
                strError1 = "Ledger Name Expired " & Environment.NewLine & strLedgerExpired
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.VOUCHER, strTraID, strTraNo(1), 2, strError1)
                Return strError1
            End If

            If (Not HttpContext.Current.Session("SessVOCTypeID" + "_" + Guidid) Is Nothing) Then ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
                Dim strVOTdel As String
                Dim strDelsplit() As String
                strVOTdel = CType(HttpContext.Current.Session("SessVOCTypeID" + "_" + Guidid), String) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
                If strVOTdel.Trim <> "" Then
                    strDelsplit = strVOTdel.Split(",")
                    For inti = 0 To UBound(strDelsplit)
                        strVOTdel = dbac.fn_concat("FA_VoucherDetailsID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDelsplit(inti), 0)
                        ardata.Add(strVOTdel)
                        arsql.Add("SP_FA_01081_D_Vouchers")
                        'strResult = dbac.fn_sp_ExecuteScalar("SP_FA_01081_D_Vouchers", strVOTdel)
                    Next
                    strResult = dbac.fn_sp_Execute(arsql, ardata)
                End If
            End If




            Dim strFAVoucherID As String = dbac.fn_StrRetVal(strparam, "FA_VoucherID")

            If (Not HttpContext.Current.Session("SessVOCType" + "_" + Guidid) Is Nothing) Then ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''

                dt = CType(HttpContext.Current.Session("SessVOCType" + "_" + Guidid), System.Data.DataTable) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
                'LedgerID
                For inti = 0 To dt.Rows.Count - 1
                    If dt.Rows(inti)("BaseLedgerId") = 2 Then
                        boltoBeRec = True
                        Exit For
                    Else
                        boltoBeRec = False
                    End If
                Next

                For inti = 0 To dt.Rows.Count - 1
                    dblAmount = dblAmount + CDbl(Val(dt.Rows(inti)("Debit")))
                Next

                dtFilter = dt.Select("ACType_ID=" & 1)
                intCRID = dtFilter(0)("LedgerID")
                intCRCount = dtFilter.Length
                dt.AcceptChanges()
                dtFilter = dt.Select("ACType_ID=" & 2)
                intDBID = dtFilter(0)("LedgerID")
                intDBCount = dtFilter.Length
                dt.AcceptChanges()


                REM Check this Ledger is Valid for Current VoucherType Related Ledgers.

                Dim ChkResult As String = ""
                Dim strparamsplit() As String = strparam.Split("~")
                Dim strVOChID() As String = strparamsplit(3).Split("$")
                ChkResult = ValidLedger(strVOChID(2))
                If ChkResult <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.VOUCHER, strTraID, strTraNo(1), 2, ChkResult)
                    Return ChkResult
                End If

                REM Check this BillReference is Valid for Current VoucherType and Related Ledgers.
                ChkResult = ValidateBillReference(strFAVoucherID)


                If ChkResult <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.VOUCHER, strTraID, strTraNo(1), 2, ChkResult)
                    Return ChkResult
                End If

                intDCount = dt.Rows.Count

                strparam = dbac.fn_StrReplace(strparam, "CompanyID", HttpContext.Current.Session("companyid"))
                strparam = dbac.fn_StrReplace(strparam, "BranchID", HttpContext.Current.Session("BranchID"))
                strparam = dbac.fn_StrReplace(strparam, "DetailsCount", intDCount)
                strparam = dbac.fn_StrReplace(strparam, "ToBeReconsiled", boltoBeRec)
                strparam &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dblAmount, 1)
                strparam &= dbac.fn_concat("UpdatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDtTime(Session("offset")), 1)
                strparam &= dbac.fn_concat("Updated_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)

                'strparam = strparam.Replace("CID", HttpContext.Current.Session("companyid"))
                'strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))
                'strparam = strparam.Replace("DCount", intDCount)
                'strparam = strparam.Replace("TBRec", boltoBeRec)


                


                dbac.OpenDatabase()
                dbac.BeginDBTransaction()

                '<-- SESSION_VICKY
                'strResult = dbac.fn_sp_ExecuteScalar("SP_FA_01080_U_Vouchers", strparam)
                'intVoucherID = Val(strResult)
                'strVoucherID = strResult

                arsql.Clear()
                ardata.Clear()

                ardata.Add(strparam)
                arsql.Add("SP_FA_01080_U_Vouchers")

                ' SESSION_VICKY-->

                Dim strparamdel As String
                Dim strsplit() As String
                'CostCentre Handling and Deletion
                If (Not HttpContext.Current.Session("SessDelVoucherCostCentreID" + "_" + Guidid) Is Nothing) Then ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
                    strparamdel = CType(HttpContext.Current.Session("SessDelVoucherCostCentreID" + "_" + Guidid), String) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
                    If strparamdel <> "" Then
                        strsplit = strparamdel.Split(",")
                        For inti = 0 To UBound(strsplit)
                            strparamdel = dbac.fn_concat("FA_CCDetailsID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplit(inti), 0)
                            '<-- SESSION_VICKY
                            'strResult = dbac.fn_sp_ExecuteScalar("SP_FA_01088_D_CostCentre", strparamdel)
                            ardata.Add(strparamdel)
                            arsql.Add("SP_FA_01088_D_CostCentre")
                            ' SESSION_VICKY -->
                        Next
                    End If
                End If

                If (Not HttpContext.Current.Session("DT_VoucherCostSummary" + "_" + Guidid) Is Nothing) Then ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
                    Dim drCostDelete() As DataRow
                    Dim dtCostDelete As DataTable = CType(HttpContext.Current.Session("DT_VoucherCostSummary" + "_" + Guidid), DataTable) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
                    drCostDelete = dtCostDelete.Select("ICURRENT_AMD='D'")
                    For inti = 0 To drCostDelete.Length - 1
                        strparamdel = dbac.fn_concat("FA_CCDetailsID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drCostDelete(inti)("CCDetailID"), 0)
                        '<-- SESSION_VICKY
                        'strResult = dbac.fn_sp_ExecuteScalar("SP_FA_01088_D_CostCentre", strparamdel)
                        ardata.Add(strparamdel)
                        arsql.Add("SP_FA_01088_D_CostCentre")
                        ' SESSION_VICKY -->
                    Next
                End If

                Dim strRefparam As String
                Dim strRefsplit() As String
                'BillReference Handling and Deletion
                If (Not HttpContext.Current.Session("SessDelVoucherBillRefID" + "_" + Guidid) Is Nothing) Then ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
                    strRefparam = CType(HttpContext.Current.Session("SessDelVoucherBillRefID" + "_" + Guidid), String) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
                    If strRefparam <> "" Then
                        strRefsplit = strRefparam.Split(",")
                        For inti = 0 To UBound(strRefsplit)
                            strRefparam = dbac.fn_concat("FA_VoucherBRID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strRefsplit(inti), 0)
                            '<-- SESSION_VICKY
                            'strResult = dbac.fn_sp_ExecuteScalar("USP_20190_D_BillReference", strRefparam)
                            ardata.Add(strRefparam)
                            arsql.Add("USP_20190_D_BillReference")
                            ' SESSION_VICKY -->
                        Next
                    End If
                End If

                If (Not HttpContext.Current.Session("DT_BillRefSummary" + "_" + Guidid) Is Nothing) Then ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
                    Dim drBillRefDelete() As DataRow
                    Dim dtBillRefDelete As DataTable = CType(HttpContext.Current.Session("DT_BillRefSummary" + "_" + Guidid), DataTable) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
                    drBillRefDelete = dtBillRefDelete.Select("ICURRENT_AMD='D'")
                    For inti = 0 To drBillRefDelete.Length - 1
                        strRefparam = dbac.fn_concat("FA_VoucherBRID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drBillRefDelete(inti)("FA_VoucherBRID"), 0)
                        '<-- SESSION_VICKY
                        'strResult = dbac.fn_sp_ExecuteScalar("USP_20190_D_BillReference", strRefparam)
                        ardata.Add(strRefparam)
                        arsql.Add("USP_20190_D_BillReference")
                        ' SESSION_VICKY -->
                    Next
                End If


                Dim strFA_VoucherID() As String ' Split FA_VoucherID VoucherID
                strFA_VoucherID = strparam.Split("~")

                ' Check for Every Rows Credit & Debit  Values is 0

                ChkResult = ""
                For inti = 0 To dt.Rows.Count - 1
                    If dt.Rows(inti)("Credit") = "" And dt.Rows(inti)("Debit") = "" Then
                        ChkResult &= dt.Rows(inti)("LedgerName") & " Ledger Credit & Debit Values is 0 " & Chr(13)
                    End If
                Next
                If ChkResult <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.VOUCHER, strTraID, strTraNo(1), 2, ChkResult)
                    Return ChkResult
                End If

                '' '' Check this Ledger is Valid for Current VoucherType Related Ledgers.

                ' ''Dim strparamsplit() As String = strparam.Split("~")
                ' ''Dim strVOChID() As String = strparamsplit(3).Split("$")
                ' ''ChkResult = ValidLedger(strVOChID(2))
                ' ''If ChkResult <> "" Then
                ' ''    Return ChkResult
                ' ''End If


                For inti = 0 To dt.Rows.Count - 1
                    STRDATA = dbac.fn_concat("FA_VoucherDetailsID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("FA_VoucherDetailsID"), 1)
                    STRDATA &= strFA_VoucherID(0) & "~"
                    STRDATA &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("LedgerID"), 1)
                    If dt.Rows(inti)("ACType_ID") = 1 Then
                        STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, -dt.Rows(inti)("Credit"), 1)
                    Else
                        STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(inti)("Debit"), 1)
                    End If

                    If dt.Rows(inti)("ACType_ID") = 1 Then
                        STRDATA &= dbac.fn_concat("Sibling_FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intDBID, 1)
                    Else
                        STRDATA &= dbac.fn_concat("Sibling_FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intCRID, 1)
                    End If
                    If dt.Rows(inti)("ACType_ID") = 1 Then
                        STRDATA &= dbac.fn_concat("SiblingCount", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, intDBCount, 1)
                    Else
                        STRDATA &= dbac.fn_concat("SiblingCount", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, intCRCount, 1)
                    End If
                    STRDATA &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("Finyear"), 0)

                    '<-- SESSION_VICKY
                    ardata.Add(STRDATA)
                    arsql.Add("SP_FA_01073_IU_VoucherDet")
                    'strResult = dbac.fn_sp_ExecuteScalar("SP_FA_01073_IU_VoucherDet", STRDATA)
                    'Dim intVoucherDetailID As Integer
                    'intVoucherDetailID = Val(strResult)
                    ' SESSION_VICKY -->


                    Dim dtCostSummary As DataTable = CType(HttpContext.Current.Session("DT_VoucherCostSummary" + "_" + Guidid), DataTable) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
                    Dim drCstSumm() As DataRow
                    drCstSumm = dtCostSummary.Select("LedgerID = " & dt.Rows(inti)("LedgerID") & " AND ICURRENT_AMD<>'N' AND ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
                    Dim strDetData As String = ""
                    If drCstSumm.Length > 0 Then
                        Dim intj As Integer
                        For intj = 0 To drCstSumm.Length - 1
                            strDetData = dbac.fn_concat("FA_CCDetailsID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drCstSumm(intj)("CCDetailID"), 1)
                            'strDetData &= dbac.fn_concat("FA_VoucherDetailsID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intVoucherDetailID, 1) --' SESSION_VICKY
                            strDetData &= dbac.fn_concat("FA_VoucherDetailsID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "Detautonumid", 1) ' --SESSION_VICKY
                            'strDetData &= dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intVoucherID, 1)' --SESSION_VICKY
                            strDetData &= dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1) ' --SESSION_VICKY
                            strDetData &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drCstSumm(intj)("LedgerID"), 1)
                            strDetData &= dbac.fn_concat("FA_CostCentreID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drCstSumm(intj)("CostCentreID"), 1)
                            'strDetData &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, drCstSumm(intj)("Amount"), 0)
                            strDetData &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, IIf(dt.Rows(inti)("ACType_ID") = 1, -drCstSumm(intj)("Amount"), drCstSumm(intj)("Amount")), 0)
                            '<-- SESSION_VICKY
                            ardataDET.Add(strDetData)
                            arsqlDET.Add("USP_20178_IU_VouchersCostCentre")
                            'strResult = dbac.fn_sp_ExecuteScalar("USP_20178_IU_VouchersCostCentre", strDetData)
                            ' SESSION_VICKY -->
                        Next
                    End If

                    Dim dtBillRefSummary As DataTable = CType(HttpContext.Current.Session("DT_BillRefSummary" + "_" + Guidid), DataTable) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
                    Dim drBillRefSumm() As DataRow
                    drBillRefSumm = dtBillRefSummary.Select("LedgerID = '" & dt.Rows(inti)("LedgerID") & "' AND ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
                    Dim strRefData As String = ""
                    If drBillRefSumm.Length > 0 Then
                        Dim intj As Integer
                        For intj = 0 To drBillRefSumm.Length - 1
                            strRefData = dbac.fn_concat("FA_VoucherBRID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drBillRefSumm(intj)("FA_VoucherBRID"), 1)
                            strRefData &= dbac.fn_concat("FA_RefAgainst", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, drBillRefSumm(intj)("FA_RefAgainst"), 1)
                            'strRefData &= dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intVoucherID, 1) ' --SESSION_VICKY
                            strRefData &= dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1) ' --SESSION_VICKY
                            'strRefData &= dbac.fn_concat("FA_VoucherDetailsID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intVoucherDetailID, 1) ' --SESSION_VICKY
                            strRefData &= dbac.fn_concat("FA_VoucherDetailsID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "Detautonumid", 1) ' --SESSION_VICKY
                            strRefData &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drBillRefSumm(intj)("LedgerID"), 1)
                            strRefData &= dbac.fn_concat("Ext_VoucherTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, RepNull(drBillRefSumm(intj)("Ext_VoucherTypeID")), 1)
                            strRefData &= dbac.fn_concat("Ext_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, RepNull(drBillRefSumm(intj)("Ext_VoucherID")), 1)
                            strRefData &= dbac.fn_concat("Particulars", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drBillRefSumm(intj)("ParticularsName"), 1)
                            strRefData &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, IIf(dt.Rows(inti)("ACType_ID") = 1, -drBillRefSumm(intj)("Amount"), drBillRefSumm(intj)("Amount")), 0)

                            '<-- SESSION_VICKY
                            ardataDET.Add(strRefData)
                            arsqlDET.Add("USP_20189_IU_BillReference")
                            'strResult = dbac.fn_sp_ExecuteScalar("USP_20189_IU_BillReference", strRefData)
                            ' SESSION_VICKY -->
                        Next
                    End If

                Next
            End If


            'FA Sibling
            If dt.Rows.Count > 0 Then
                '<-- SESSION_VICKY
                'STRDATA = dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strFAVoucherID, 0)
                STRDATA = dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 0)
                'strResult = dbac.fn_sp_ExecuteScalar("SP_01400_UpdateFASiblings", STRDATA)
                ardata.Add(STRDATA)
                arsql.Add("SP_01400_UpdateFASiblings")
                ' SESSION_VICKY -->
            End If


            '<-- SESSION_VICKY
            'If (strVoucherID.Trim > "0") And (strVoucherID.Trim <> "-1" Or strVoucherID.Trim <> "-100") Then
            '    dbac.CommitDBTransaction()
            '    dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.VOUCHER, strTraID, strTraNo(1), 2)
            '    sb_SessClear()
            '    strResult = 1
            'End If
            ' SESSION_VICKY -->


            ' ''Dim strFAVoucherID As String = dbac.fn_StrRetVal(strparam, "FA_VoucherID")
            '' ''FA Sibling
            ' ''If dt.Rows.Count > 0 Then
            ' ''    STRDATA = dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strFAVoucherID, 0)
            ' ''    strResult = dbac.fn_sp_ExecuteScalar("SP_01400_UpdateFASiblings", STRDATA)
            ' ''End If

            ' <-- SESSION_VICKY
            strretval = dbac.fn_InsMasDet_RetAutos11MDD_Session_FA(arsql, arsqlDET, ardata, ardataDET)
            If strretval.Contains("Already Exists") Then
                dbac.RollbackDBTransaction()
                Return strretval
            End If
            Dim strretvalSplit() As String = strretval.Split(":")
            If (strretval.IndexOf(":") >= 1) And (strretval.IndexOf(":") <> "-1" Or strretval.IndexOf(":") <> "-100") Then

                dbac.CommitDBTransaction()
                strTraID = dbac.fn_StrRetVal(strparam, "FA_VoucherID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.VOUCHER, strTraID, strTraNo(1), 2)
                sb_SessClear()
                strResult = 1
            End If

            If strResult = "" Then
                Return strretval
            Else
                Return strResult
            End If
            ' SESSION_VICKY -->

        Catch ex As Exception
            'Return "-1"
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
        sb_SessClear()
        Return ""
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Dim strReturn As String
        Dim ardata As New ArrayList
        Dim arsql As New ArrayList
        Dim strparamdel As String = ""
        Dim VoucherTypeId As String = ""
        Dim BillvouchingNo As String = ""
        Dim strTraNo() As String = strparam.Split("^")
        strparam = strTraNo(0)
        Guidid = strTraNo(2) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
        VoucherTypeId = strTraNo(3)
        BillvouchingNo = strTraNo(4)
        Dim DsVType As New DataSet
        Dim intPaymentTypeid As Integer
        Dim intTDSTypeid As Integer

        Dim ArSQL1 As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Dim strpa As String = ""

        ArParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, ModuleRights.ModuleOptions.PaymentVouchertypeid, 0))
        ArSQL1.Add("SP_00425_Options")
        ArTblNm.Add("PaymentVouchertypeid")


        ArParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, ModuleRights.ModuleOptions.TDSPayableVouchertypeid, 0))
        ArSQL1.Add("SP_00425_Options")
        ArTblNm.Add("TDSPayableVouchertypeid")

        DsVType = dbac.fn_sp_DataSetTblNm(ArSQL1, ArParam, ArTblNm)

        If Not IsDBNull(DsVType.Tables("PaymentVouchertypeid").Rows(0)("Value")) Then
            intPaymentTypeid = DsVType.Tables("PaymentVouchertypeid").Rows(0)("Value")
        End If

        If Not IsDBNull(DsVType.Tables("TDSPayableVouchertypeid").Rows(0)("Value")) Then
            intTDSTypeid = DsVType.Tables("TDSPayableVouchertypeid").Rows(0)("Value")
        End If

        Try

            If Not HttpContext.Current.Session("DT_VoucherCostSummary" + "_" + Guidid) Is Nothing Then ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
                Dim dtSnoSummary As DataTable = CType(HttpContext.Current.Session("DT_VoucherCostSummary" + "_" + Guidid), DataTable) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
                If dtSnoSummary.Rows.Count > 0 Then
                    For inti = 0 To dtSnoSummary.Rows.Count - 1
                        strparamdel = dbac.fn_concat("FA_CCDetailsID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtSnoSummary.Rows(inti)("CCDetailID"), 0)
                        ardata.Add(strparamdel)
                        arsql.Add("SP_FA_01088_D_CostCentre")
                    Next
                End If
            End If

            ''strReturn = (dbac.fn_sp_Execute("SP_FA_01078_D_Voucher", strparam))
          


            If BillvouchingNo <> "" Then
                strparamdel = strparam
                'strparamdel &= dbac.fn_concat("VoucherType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)
                ardata.Add(strparamdel)
                arsql.Add("USP_U_VoucherUpload_UpdateFA_VoucherIdToNull")
            End If


            ardata.Add(strparam)
            arsql.Add("SP_FA_01078_D_Voucher")
            strReturn = dbac.fn_sp_Execute(arsql, ardata)
            If strReturn <> "-1" And strReturn = "1" Then
                Dim strTraID As String = dbac.fn_StrRetVal(strparam, "FA_VoucherID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.VOUCHER, strTraID, strTraNo(1), 3)
            End If
            Return strReturn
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
        'HttpContext.Current.Session("Voucherflag") = Nothing
        ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
        HttpContext.Current.Session("SessVOCTypeID" + "_" + Guidid) = Nothing
        HttpContext.Current.Session("SessDelVoucherCostCentreID" + "_" + Guidid) = Nothing
        HttpContext.Current.Session("SessDelVoucherBillRefID" + "_" + Guidid) = Nothing
        HttpContext.Current.Session("BillRefSummDelFlag" + "_" + Guidid) = Nothing

        If Not (Session("SessVOCType" + "_" + Guidid) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("SessVOCType" + "_" + Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessVOCType" + "_" + Guidid) = dt
        End If

        Dim dtCostCentre As New DataTable
        If Not (Session("DT_VoucherCostCentre" + "_" + Guidid) Is Nothing) Then
            dtCostCentre = CType(Session("DT_VoucherCostCentre" + "_" + Guidid), DataTable)
            dtCostCentre.Rows.Clear()
            dtCostCentre.AcceptChanges()
            Session("DT_VoucherCostCentre" + "_" + Guidid) = dtCostCentre
        End If
        If Not (Session("DT_VoucherCostSummary" + "_" + Guidid) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("DT_VoucherCostSummary" + "_" + Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("DT_VoucherCostSummary" + "_" + Guidid) = dt
        End If

        Dim dtBillReference As New DataTable
        If Not (Session("DT_BillReference" + "_" + Guidid) Is Nothing) Then
            dtBillReference = CType(Session("DT_BillReference" + "_" + Guidid), DataTable)
            dtBillReference.Rows.Clear()
            dtBillReference.AcceptChanges()
            Session("DT_BillReference" + "_" + Guidid) = dtBillReference
        End If
        If Not (Session("DT_BillRefSummary" + "_" + Guidid) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("DT_BillRefSummary" + "_" + Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("DT_BillRefSummary" + "_" + Guidid) = dt
        End If
        ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
    End Sub
    Private Function ValidLedger(ByVal VtypeID As Int16) As String
        Try
            Dim ds As New System.Data.DataSet
            Dim ArParam As New ArrayList
            Dim ArSql As New ArrayList
            Dim ArTabN As New ArrayList
            Dim strdata As String = ""
            Dim intj As Int16
            Dim RetError As String = ""
            Dim RetErrorT As String = ""
            strdata = dbac.fn_concat("ACtype", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 1)
            strdata &= dbac.fn_concat("FA_VoucherTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, VtypeID, 0)
            ArSql.Add("SP_FA_01079_S_Voucherdet")
            ArParam.Add(strdata)
            ArTabN.Add("CreditL")
            strdata = dbac.fn_concat("ACtype", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 2, 1)
            strdata &= dbac.fn_concat("FA_VoucherTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, VtypeID, 0)
            ArSql.Add("SP_FA_01079_S_Voucherdet")
            ArParam.Add(strdata)
            ArTabN.Add("DebitL")
            ds = dbac.fn_sp_DataSetTblNm(ArSql, ArParam, ArTabN)

            ' Credit Row Cheking
           
            For inti = 0 To dt.Rows.Count - 1
                If dt.Rows(inti)("ACType_id") = 1 Then
                    For intj = 0 To ds.Tables("CreditL").Rows.Count - 1
                        If dt.Rows(inti)("LedgerID") <> ds.Tables("CreditL").Rows(intj)("FA_LedgerID") Then
                            RetError = dt.Rows(inti)("LedgerName") & "  Ledger didnot Match this VoucherType"
                        Else
                            RetError = ""
                            Exit For
                        End If
                    Next
                    If RetError = "" Then
                        RetErrorT = RetError
                    Else
                        RetErrorT &= RetError & Chr(13)
                    End If
                End If
            Next

            
            'Debit Row Cheking

            For inti = 0 To dt.Rows.Count - 1
                If dt.Rows(inti)("ACType_id") = 2 Then
                    For intj = 0 To ds.Tables("DebitL").Rows.Count - 1
                        If dt.Rows(inti)("LedgerID") <> ds.Tables("DebitL").Rows(intj)("FA_LedgerID") Then
                            RetError = dt.Rows(inti)("LedgerName") & "  Ledger didnot Match this VoucherType" & Chr(13)
                        Else
                            RetError = ""
                            Exit For
                        End If
                    Next
                    If RetError = "" Then
                        RetErrorT = RetError
                    Else
                        RetErrorT &= RetError & Chr(13)
                    End If
                End If
            Next

            If ds.Tables("CreditL").Rows.Count > 0 And ds.Tables("DebitL").Rows.Count > 0 Then
            Else
                RetErrorT = "Ledgers didnot Match this VoucherType"
            End If





            'If RetError = "" Then
            '    RetErrorT = RetError
            'Else
            '    RetErrorT &= RetError & Chr(13)
            'End If

            Return RetErrorT
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function GetLedgervoucherSearch(ByVal searchtest As String, ByVal ACtype As String, ByVal FA_VoucherTypeID As String) As String
        Dim ds As Data.DataSet
        Dim strparam As String = ""
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        strparam = dbac.fn_concat("ACtype", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ACtype, 1)
        strparam &= dbac.fn_concat("FA_VoucherTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, FA_VoucherTypeID, 1)
        strparam &= dbac.fn_concat("LedgerName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
        strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 0)
        astrData.Add(strparam)
        astrSql.Add("USP_VoucherLedgerSearch")
        astrtblnm.Add("OpenLedger")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("OpenLedger"), "Name", "FA_LedgerID")
        Return ret
    End Function
    Private Function ValidateBillReference(ByVal strFAVoucherID As String) As String
        Dim strReturn As String = ""
        Dim ardata As New ArrayList
        Dim arsql As New ArrayList
        Dim astrTN As New ArrayList
        Dim strparam As String = ""
        Dim strData As String = ""
        Dim dsB As New DataSet
        Dim dsNB As New DataSet
        Dim dtRefSumm As New DataTable
        Dim intCnt As Integer
        Try
            dt = CType(HttpContext.Current.Session("SessVOCType" + "_" + Guidid), System.Data.DataTable) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''

            If Not dt Is Nothing Then
                strReturn = ""
                For inti = 0 To dt.Rows.Count - 1
                    If CInt(dt.Rows(inti)("RequiresBR")) >= 1 Then
                        If Not HttpContext.Current.Session("DT_BillRefSummary" + "_" + Guidid) Is Nothing Then ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
                            Dim dtBillRefSumm As DataTable = CType(HttpContext.Current.Session("DT_BillRefSummary" + "_" + Guidid), System.Data.DataTable) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
                            Dim drRefSumm() As DataRow = dtBillRefSumm.Select("LedgerID = '" & dt.Rows(inti)("LedgerID") & "' AND ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
                            If drRefSumm.Length <= 0 Then
                                strReturn = strReturn & "Ledger Name '" & dt.Rows(inti)("LedgerName") & "'s BillReference Should not be empty " & Chr(13)
                            End If
                        Else
                            strReturn = strReturn & "Ledger Name '" & dt.Rows(inti)("LedgerName") & "'s BillReference Should not be empty " & Chr(13)
                        End If
                    End If
                Next
                If Not HttpContext.Current.Session("DT_BillRefSummary" + "_" + Guidid) Is Nothing Then ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
                    Dim dtBillRefSumm As DataTable = CType(HttpContext.Current.Session("DT_BillRefSummary" + "_" + Guidid), System.Data.DataTable) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''

                    If dtBillRefSumm.Rows.Count > 0 Then
                        For intCnt = 0 To dtBillRefSumm.Rows.Count - 1
                            strparam = dbac.fn_concat("Particulars", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, RepNull(dtBillRefSumm.Rows(intCnt)("ParticularsName")), 1)
                            strparam &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtBillRefSumm.Rows(intCnt)("LedgerID"), 1)
                            strparam &= dbac.fn_concat("IgnoreFA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, RepZero(strFAVoucherID), 1)
                            strparam &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("Branchid"), 0)
                            ardata.Add(strparam)
                            arsql.Add("USP_20191_S_BillReference")
                            astrTN.Add("BillRef" & CStr(intCnt))
                        Next
                        dsB = dbac.fn_sp_DataSetTblNm(arsql, ardata, astrTN)

                        For intCnt = 0 To dtBillRefSumm.Rows.Count - 1
                            If dsB.Tables("BillRef" & CStr(intCnt)).Rows.Count > 0 Then
                                If dtBillRefSumm.Rows(intCnt)("FA_RefAgainst") <> "2" Then
                                    If CDec(dtBillRefSumm.Rows(intCnt)("Amount")) < CDec(dsB.Tables("BillRef" & CStr(intCnt)).Rows(0)("AllowedAmt")) Then
                                        strReturn = strReturn & " Particulars - " & dtBillRefSumm.Rows(intCnt)("ParticularsName") & " - Amount Should be >=  " & dsB.Tables("BillRef" & CStr(intCnt)).Rows(0)("AllowedAmt") & Chr(13)
                                    End If
                                Else
                                    If CDec(dtBillRefSumm.Rows(intCnt)("Amount")) > CDec(dsB.Tables("BillRef" & CStr(intCnt)).Rows(0)("AllowedAmt")) Then
                                        strReturn = strReturn & " Particulars - " & dtBillRefSumm.Rows(intCnt)("ParticularsName") & " - Amount Should be <=  " & dsB.Tables("BillRef" & CStr(intCnt)).Rows(0)("AllowedAmt") & Chr(13)
                                    End If
                                End If

                            End If

                        Next

                        Dim intLoop As Integer
                        For intLoop = 0 To dtBillRefSumm.Rows.Count - 1
                            strData = dbac.fn_concat("ParticularsName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dtBillRefSumm.Rows(intLoop)("ParticularsName"), 1)
                            strData &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtBillRefSumm.Rows(intLoop)("LedgerID"), 1)
                            strData &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("Branchid"), 0)
                            ardata.Add(strData)
                            arsql.Add("USP_20192_S_ParticularsValidate")
                            astrTN.Add("NewBillRef" & CStr(intLoop))
                        Next

                        dsNB = dbac.fn_sp_DataSetTblNm(arsql, ardata, astrTN)
                        If Not dsNB Is Nothing Then
                            For intLoop = 0 To dtBillRefSumm.Rows.Count - 1
                                If dtBillRefSumm.Rows(intLoop)("FA_RefAgainst") <> "2" And dtBillRefSumm.Rows(intLoop)("FA_VoucherBRID") = "0" Then
                                    If dsNB.Tables("NewBillRef" & CStr(intLoop)).Rows.Count > 0 Then
                                        strReturn = strReturn & " Particulars - " & dtBillRefSumm.Rows(intLoop)("ParticularsName") & "  - All ready Existing this Particular" & Chr(13)
                                    End If
                                End If
                            Next
                        End If
                    End If
                End If



                'For inti = 0 To dt.Rows.Count - 1
                '    If CInt(dt.Rows(inti)("RequiresBR")) >= 1 Then
                '        If Not HttpContext.Current.Session("DT_BillRefSummary") Is Nothing Then
                '            Dim dtBillRefSumm As DataTable = CType(HttpContext.Current.Session("DT_BillRefSummary"), System.Data.DataTable)
                '            Dim drRefSumm() As DataRow = dtBillRefSumm.Select("LedgerID = '" & dt.Rows(inti)("LedgerID") & "' AND ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
                '            If drRefSumm.Length > 0 Then
                '                Dim dblRefSummAmount As Double
                '                Dim dblLedgerAmount As Double
                '                For intCnt = 0 To drRefSumm.Length - 1
                '                    dblRefSummAmount = dblRefSummAmount + CDbl(drRefSumm(intCnt)("Amount"))
                '                Next
                '                If dt.Rows(inti)("Debit") = "" Then
                '                    dblLedgerAmount = CDbl(dt.Rows(inti)("Debit"))
                '                End If

                '                If dt.Rows(inti)("Debit") = "" Then
                '                    dblLedgerAmount = dblLedgerAmount + dt.Rows(inti)("Credit")
                '                End If


                '                If dblRefSummAmount > dblLedgerAmount Then
                '                    strReturn = strReturn & "Ledger Name = " & dt.Rows(inti)("LedgerName") & " Particulars SUM(" & dblRefSummAmount & ")Amount Should be <=  " & dblLedgerAmount & Chr(13)
                '                End If
                '            End If
                '        End If
                '    End If
                'Next

            End If

            Return strReturn
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    'Private Function ValidateBillReference(ByVal strFAVoucherID As String) As String

    '    Dim strReturn As String = ""
    '    Dim ardata As New ArrayList
    '    Dim arsql As New ArrayList
    '    Dim astrTN As New ArrayList
    '    Dim strparam As String = ""
    '    Dim dsB As New DataSet
    '    Dim dtRefSumm As New DataTable
    '    Dim intCnt As Integer
    '    Try
    '        dt = CType(HttpContext.Current.Session("SessVOCType"), System.Data.DataTable)

    '        If Not dt Is Nothing Then
    '            strReturn = ""
    '            Dim strRefCheck As String
    '            Dim dsRefCheck As New DataSet
    '            For inti = 0 To dt.Rows.Count - 1
    '                strRefCheck = dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("LedgerID"), 0)
    '                dsRefCheck = dbac.fn_sp_DataSetTblNm("USP_20193_S_RequiresBRValidate", strRefCheck, "RequiresBRVal")
    '                If Not dsRefCheck Is Nothing Then
    '                    If dsRefCheck.Tables("RequiresBRVal").Rows.Count > 0 Then
    '                        If dsRefCheck.Tables("RequiresBRVal").Rows(0)("RequiresBR") > 0 Then
    '                            If Not HttpContext.Current.Session("DT_BillRefSummary") Is Nothing Then
    '                                Dim dtBillRefSumm As DataTable = CType(HttpContext.Current.Session("DT_BillRefSummary"), System.Data.DataTable)
    '                                Dim drRefSumm() As DataRow = dtBillRefSumm.Select("LedgerID = '" & dt.Rows(inti)("LedgerID") & "' AND ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
    '                                If drRefSumm.Length <= 0 Then
    '                                    strReturn += "Ledger Name '" & dt.Rows(inti)("LedgerName") & "'s BillReference Should not be empty " & Chr(13)
    '                                End If
    '                            End If
    '                        End If
    '                    End If
    '                End If
    '            Next
    '            If strReturn <> "" Then
    '                Return strReturn
    '            End If
    '        End If

    '        If Not HttpContext.Current.Session("DT_BillRefSummary") Is Nothing Then
    '            strReturn = ""
    '            For inti = 0 To dt.Rows.Count - 1
    '                dtRefSumm = CType(HttpContext.Current.Session("DT_BillRefSummary"), System.Data.DataTable)
    '                'Dim dblRefTot As Double = dtRefSumm.Compute("Sum(RepZero(Amount))", "LedgerID = " & dt.Rows(inti)("LedgerID"))
    '                If dtRefSumm.Rows.Count > 0 Then
    '                    Dim drRefSumm() As DataRow = dtRefSumm.Select("LedgerID = '" & dt.Rows(inti)("LedgerID") & "' AND ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X' AND ICURRENT_AMD<>'N'")
    '                    If drRefSumm.Length > 0 Then
    '                        For intCnt = 0 To drRefSumm.Length - 1
    '                            strparam = dbac.fn_concat("Particulars", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, RepNull(drRefSumm(intCnt)("ParticularsName")), 1)
    '                            strparam &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drRefSumm(intCnt)("LedgerID"), 1)
    '                            strparam &= dbac.fn_concat("IgnoreFA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, RepZero(strFAVoucherID), 1)
    '                            strparam &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("Branchid"), 0)
    '                            ardata.Add(strparam)
    '                            arsql.Add("USP_20191_S_BillReference")
    '                            astrTN.Add("BillRef" & CStr(intCnt))
    '                        Next

    '                        dsB = dbac.fn_sp_DataSetTblNm(arsql, ardata, astrTN)

    '                        If Not dsB Is Nothing Then
    '                            For intLoop As Integer = 0 To drRefSumm.Length - 1
    '                                If dsB.Tables("BillRef" & CStr(intLoop)).Rows.Count > 0 Then
    '                                    If drRefSumm(intLoop)("FA_RefAgainst") <> "0" Then
    '                                        If drRefSumm(intLoop)("Amount") > dsB.Tables("BillRef" & CStr(intLoop)).Rows(0)("AllowedAmt") Then
    '                                            strReturn += "Ledger Name = " & dt.Rows(inti)("LedgerName") & " Particulars - " & drRefSumm(intLoop)("ParticularsName") & " - Amount Should be <=  " & dsB.Tables("BillRef" & CStr(intLoop)).Rows(0)("AllowedAmt") & Chr(13)
    '                                        End If
    '                                    End If
    '                                End If
    '                            Next
    '                        End If
    '                    End If

    '                    Dim drBillRefSumm() As DataRow = dtRefSumm.Select("LedgerID = '" & dt.Rows(inti)("LedgerID") & "' AND ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X' AND ICURRENT_AMD<>'N'")
    '                    If drBillRefSumm.Length > 0 Then
    '                        Dim dblRefTot As Double = 0
    '                        For intLoop As Integer = 0 To drBillRefSumm.Length - 1
    '                            dblRefTot += CDbl(RepZero(drBillRefSumm(intLoop)("Amount")))
    '                        Next

    '                        If (dblRefTot <> IIf(dt.Rows(inti)("ACType_ID") = 1, CDbl(RepZero(dt.Rows(inti)("Credit"))), CDbl(RepZero(dt.Rows(inti)("Debit"))))) Then
    '                            strReturn += "'" & dt.Rows(inti)("LedgerName") & "' Amount and Particulars Amount must be Equal " & Chr(13)
    '                        End If
    '                    End If

    '                End If
    '            Next
    '            If strReturn <> "" Then
    '                Return strReturn
    '            End If
    '        End If


    '        REM Validate BillReference Duplication for New Particulars
    '        If Not HttpContext.Current.Session("DT_BillRefSummary") Is Nothing Then
    '            For inti = 0 To dt.Rows.Count - 1
    '                dtRefSumm = CType(HttpContext.Current.Session("DT_BillRefSummary"), System.Data.DataTable)

    '                If dtRefSumm.Rows.Count > 0 Then
    '                    Dim drRefSumm() As DataRow = dtRefSumm.Select("LedgerID = '" & dt.Rows(inti)("LedgerID") & "' AND ICURRENT_AMD='I'")
    '                    If drRefSumm.Length > 0 Then
    '                        For intCnt = 0 To drRefSumm.Length - 1
    '                            strparam = dbac.fn_concat("ParticularsName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drRefSumm(intCnt)("ParticularsName"), 1)
    '                            strparam &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drRefSumm(intCnt)("LedgerID"), 1)
    '                            strparam &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("Branchid"), 0)
    '                            ardata.Add(strparam)
    '                            arsql.Add("USP_20192_S_ParticularsValidate")
    '                            astrTN.Add("BillRef" & CStr(intCnt))
    '                        Next

    '                        dsB = dbac.fn_sp_DataSetTblNm(arsql, ardata, astrTN)

    '                        If Not dsB Is Nothing Then
    '                            For intLoop As Integer = 0 To drRefSumm.Length - 1
    '                                If drRefSumm(intLoop)("FA_RefAgainst") = "0" Then
    '                                    If dsB.Tables("BillRef" & CStr(intLoop)).Rows.Count > 0 Then
    '                                        strReturn += "Ledger Name = " & dt.Rows(inti)("LedgerName") & "  - should not allowed duplication Particulars - " & drRefSumm(intLoop)("ParticularsName") & Chr(13)
    '                                    End If
    '                                End If
    '                            Next
    '                        End If
    '                    End If
    '                End If
    '            Next
    '        End If

    '        Return strReturn
    '    Catch ex As Exception
    '        Return "-1"
    '    End Try

    'End Function

    <WebMethod(EnableSession:=True)> _
   Public Function GetItemData(ByVal strParam As String) As String
        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim strData As String = ""
            Dim retstring As String = ""
            Dim strhid_LedgerID As String = ""
            Dim strddACType As String = ""
            Dim strClosing As String = "0"
            Dim strCredit As String = ""
            Dim strDebit As String = ""

            strhid_LedgerID = dbac.fn_StrRetVal(strParam, "LedgerID")
            strddACType = dbac.fn_StrRetVal(strParam, "VCType")
            strCredit = dbac.fn_StrRetVal(strParam, "Credit")
            strDebit = dbac.fn_StrRetVal(strParam, "Debit")
            Dim LedgerIDSplit() As String = strhid_LedgerID.Split(":")
            If strCredit = "" Then
                strCredit = "0"
            End If
            If strDebit = "" Then
                strDebit = "0"
            End If

            strData = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("companyid"), 1)
            strData &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
            strData &= dbac.fn_concat("LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, LedgerIDSplit(0), 1)
            strData &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, HttpContext.Current.Session("Branchid"), 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_FA_01086_Closing", strData, "ClosingBal")

            'strClosing = Math.Abs(ds.Tables("ClosingBal").Rows(0)("Amount"))
            If Not ds Is Nothing Then
                If ds.Tables("ClosingBal").Rows.Count > 0 Then
                    If strddACType = "1" Then
                        If ds.Tables("ClosingBal").Rows(0)("Amount") < 0 Then
                            strClosing = (ds.Tables("ClosingBal").Rows(0)("Amount") * -1) & " Cr" ' - CInt(strCredit)
                        Else
                            strClosing = ds.Tables("ClosingBal").Rows(0)("Amount") & " Db" '- CInt(strCredit)
                        End If
                        'strClosing = ds.Tables("ClosingBal").Rows(0)("Amount") '- CInt(strCredit)
                    Else
                        If ds.Tables("ClosingBal").Rows(0)("Amount") < 0 Then
                            strClosing = (ds.Tables("ClosingBal").Rows(0)("Amount") * -1) & " Cr" '- CInt(strDebit)
                        Else
                            strClosing = ds.Tables("ClosingBal").Rows(0)("Amount") & " Db" '- CInt(strDebit)
                        End If
                        'strClosing = ds.Tables("ClosingBal").Rows(0)("Amount") '- CInt(strDebit)
                    End If
                End If
            End If

            retstring = strClosing
            Return retstring

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function GetParticularsList(ByVal strSearchTxt As String, ByVal strLedgerID As String, ByVal intRefAgainst As Integer, ByVal intAccType As Integer) As String
        Try
            Dim ds As Data.DataSet
            Dim strData As String = ""
            Dim cv As New ConvertDtToStr
            Dim ret As String = ""

            If intRefAgainst <> 0 Then
                strData = dbac.fn_concat("Particulars", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strSearchTxt, 1)
                strData &= dbac.fn_concat("LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strLedgerID, 1)
                strData &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("Branchid"), 1)
                strData &= dbac.fn_concat("RefAgainst", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intRefAgainst, 1)
                strData &= dbac.fn_concat("AccTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intAccType, 0)

                ds = dbac.fn_sp_DataSetTblNm("USP_20188_S_BillReference", strData, "Particulars")
            End If

            If Not ds Is Nothing Then
                ret = cv.ConvertDtToStr(ds.Tables("Particulars"), "Particulars", "Ext_VoucherID")
            End If
            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    Private Function RepZero(ByVal DtField As Object)
        Try
            If (IsDBNull(DtField) Or (DtField) = "") Then
                DtField = 0
                Return DtField
            Else
                Return DtField
            End If

        Catch ex As Exception
            Return DtField = 0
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
    Public Function GetGSTNo(ByVal strParam As String) As String
        Try
            Dim ds As New DataSet
            Dim strGSTNo As String = ""

            ds = dbac.fn_sp_DataSetTblNm("USP_50012_S_GetGSTNo", strParam, "GSTNo")

            If Not ds Is Nothing Then
                If ds.Tables("GSTNo").Rows.Count > 0 Then
                    strGSTNo = ds.Tables("GSTNo").Rows(0)("GSTNo")
                End If
            End If
            Return strGSTNo
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function GetLedgerBankStatementSearch(ByVal searchtest As String) As String
        Dim ds As Data.DataSet
        Dim strparam As String = ""
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        strparam &= dbac.fn_concat("LedgerName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
        strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 0)
        astrData.Add(strparam)
        astrSql.Add("USP_LedgerSearchBankStatement")
        astrtblnm.Add("OpenLedger")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("OpenLedger"), "Name", "FA_LedgerID")
        Return ret
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function GetLedgervoucherSearch_JandP(ByVal searchtest As String, ByVal ACtype As String, ByVal FA_VoucherTypeID_Journal As String, ByVal FA_VoucherTypeID_Payment As String) As String
        Dim ds As Data.DataSet
        Dim strparam As String = ""
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        strparam = dbac.fn_concat("ACtype", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ACtype, 1)
        strparam &= dbac.fn_concat("FA_VoucherTypeID_Journal", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, FA_VoucherTypeID_Journal, 1)
        strparam &= dbac.fn_concat("FA_VoucherTypeID_Payment", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, FA_VoucherTypeID_Payment, 1)

        strparam &= dbac.fn_concat("LedgerName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
        strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 0)
        astrData.Add(strparam)
        astrSql.Add("[USP_VoucherLedgerSearch_PayementandJournal]")
        astrtblnm.Add("OpenLedger")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("OpenLedger"), "Name", "FA_LedgerID")
        Return ret
    End Function
End Class
