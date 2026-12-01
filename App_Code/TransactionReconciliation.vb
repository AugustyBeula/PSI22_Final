Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data

' To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line.
<System.Web.Script.Services.ScriptService()> _
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Public Class TransactionReconciliation
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    Dim dbac As New DBAccess.DBAccess
    Dim strResult As String = ""
    Dim strResult1 As String = ""

    <WebMethod(EnableSession:=True)> _
    Public Function GetLedgerList(ByVal SearchString As String) As String
        Try
            Dim ArSQL As New ArrayList
            Dim ArData As New ArrayList
            Dim ArTblNM As New ArrayList
            Dim strParam As String = ""
            Dim strReturn As String = ""
            Dim ds As New DataSet

            strParam = dbac.fn_concat("Name", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, SearchString, 0)

            'If intLedgerTypeID = 0 Then
            '    strParam &= dbac.fn_concat("FA_LedgerTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)
            'Else
            '    strParam &= dbac.fn_concat("FA_LedgerTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intLedgerTypeID, 0)
            'End If

            ArData.Add(strParam)
            ArSQL.Add("RP_FA_00016_Ledgers_TransactionReconciliation")
            ArTblNM.Add("Ledgers")

            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArData, ArTblNM)
            Dim cv As New ConvertDtToStr
            strReturn = cv.ConvertDtToStr(ds.Tables("Ledgers"), "Name", "FA_LedgerID")

            Return strReturn
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Return ""
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        'If Not (Session("DS_Voucher") Is Nothing) Then
        '    Session("DS_Voucher") = Nothing
        'End If
        Return "1"
    End Function

    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Return ""
    End Function
    <WebMethod(EnableSession:=True)> _
  Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Try
            Dim strparam1 As String = ""
            Dim strFA_PBVoucherID As String = dbac.fn_StrRetVal(strparam, "FA_PBVoucherID")
            strFA_PBVoucherID = strFA_PBVoucherID

            Dim BigintUAFAVoucherBRID As String = dbac.fn_StrRetVal(strparam, "UAFAVoucherBRID")
            Dim IntLedgerID As String = dbac.fn_StrRetVal(strparam, "LedgerID")

            strparam1 = dbac.fn_concat("FA_PBVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strFA_PBVoucherID, 1)
            strparam1 &= dbac.fn_concat("UAFAVoucherBRID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, BigintUAFAVoucherBRID, 1)
            strparam1 &= dbac.fn_concat("LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IntLedgerID, 1)
            strparam1 &= dbac.fn_concat("Adjusted_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)

            dbac.OpenDatabase()
            dbac.BeginDBTransaction()
            strResult1 = dbac.fn_sp_ExecuteScalar("USP_20190_IU_BillReference_Nathan", strparam1)
            If strResult1 = "1" Then
                dbac.CommitDBTransaction()
                Return "1"
            Else
                dbac.RollbackDBTransaction()
                Return "-1"
            End If

        Catch ex As Exception
            dbac.RollbackDBTransaction()
            Return "-1"
        End Try
    End Function
        
    '<WebMethod(EnableSession:=True)> _
    'Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
    '    Try
    '        Dim strparam1, strparam2 As String
    '        Dim strdateTime As String
    '        Dim intVoucherID As Int64
    '        Dim strSplitParam() As String
    '        Dim intVoucherDetailID As Int64
    '        Dim strVoucherID As String = ""
    '        Dim boltoBeRec As Boolean = 0
    '        Dim bolExternal As Boolean = 0
    '        Dim bolAffectsBalance As Boolean = 1
    '        Dim UAAmountBal As Decimal = 0.0
    '        Dim intIndex As Integer = 0
    '        Dim PBFAVoucherid, PBExtVoucherid, PBParticulars, PBAmount, PBExtVoucherTypeid, PBFAVoucherBRID, PBVoucherTypeid As String
    '        Dim PBFAVoucheridA(), PBExtVoucheridA(), PBParticularsA(), PBAmountA(), PBExtVoucherTypeidA(), PBFAVoucherBRIDA(), PBVoucherTypeidA() As String

    '        Dim UAFAVoucherid, UAExtVoucherid, UAParticulars, UAAmount, UAExtVoucherTypeid, UAFAVoucherBRID, UAVoucherTypeid As String
    '        Dim Ledgerid As String
    '        Dim ArSQL As New ArrayList
    '        Dim ArData As New ArrayList
    '        Dim ArTblNM As New ArrayList
    '        Dim ds As New DataSet
    '        strdateTime = dbac.fn_LocalDt(Session("offset"))
    '        strSplitParam = strparam.Split("~")
    '        Ledgerid = dbac.fn_StrRetVal(strparam, "Ledgerid")
    '        PBFAVoucherid = dbac.fn_StrRetVal(strparam, "FA_PBVoucherID")
    '        PBFAVoucheridA = PBFAVoucherid.Split(",")

    '        PBExtVoucherid = dbac.fn_StrRetVal(strparam, "Ext_PBVoucherID")
    '        PBExtVoucheridA = PBExtVoucherid.Split(",")

    '        PBParticulars = dbac.fn_StrRetVal(strparam, "PBParticulars")
    '        PBParticularsA = PBParticulars.Split(",")


    '        PBAmount = dbac.fn_StrRetVal(strparam, "PBAmount")
    '        PBAmountA = PBAmount.Split(",")

    '        PBExtVoucherTypeid = dbac.fn_StrRetVal(strparam, "Ext_PBVoucherTypeID")
    '        PBExtVoucherTypeidA = PBExtVoucherTypeid.Split(",")

    '        PBFAVoucherBRID = dbac.fn_StrRetVal(strparam, "PBFAVoucherBRID")
    '        PBFAVoucherBRIDA = PBFAVoucherBRID.Split(",")

    '        PBVoucherTypeid = dbac.fn_StrRetVal(strparam, "PBVoucherTypeid")
    '        PBVoucherTypeidA = PBVoucherTypeid.Split(",")

    '        UAFAVoucherid = dbac.fn_StrRetVal(strparam, "FA_UAVoucherID")
    '        UAExtVoucherid = dbac.fn_StrRetVal(strparam, "Ext_UAVoucherID")
    '        UAParticulars = dbac.fn_StrRetVal(strparam, "UAParticulars")
    '        UAAmount = dbac.fn_StrRetVal(strparam, "UAAmount")
    '        UAExtVoucherTypeid = dbac.fn_StrRetVal(strparam, "Ext_UAVoucherTypeID")
    '        UAFAVoucherBRID = dbac.fn_StrRetVal(strparam, "UAFAVoucherBRID")
    '        UAVoucherTypeid = dbac.fn_StrRetVal(strparam, "UAVoucherTypeid")
    '        Dim strdet As String = ""
    '        For intIndex = 0 To PBAmountA.Length - 2

    '            If (Decimal.Parse(UAAmount) <> 0.0) Then


    '                '        strparam1 = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Integer.Parse(HttpContext.Current.Session("companyid")), 1)
    '                '        strparam1 &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Integer.Parse(HttpContext.Current.Session("BranchID")), 1)

    '                '        strparam1 &= dbac.fn_concat("FA_VoucherTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 5, 1)
    '                '        strparam1 &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Integer.Parse(HttpContext.Current.Session("FinYear")), 1)
    '                '        strparam1 &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Date.Parse(strdateTime), 1)
    '                '        strparam1 &= dbac.fn_concat("Reference", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
    '                '        strparam1 &= dbac.fn_concat("Narration", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
    '                '        strparam1 &= dbac.fn_concat("External", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, bolExternal, 1)
    '                '        strparam1 &= dbac.fn_concat("DetailsCount", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 2, 1)
    '                '        strparam1 &= dbac.fn_concat("AffectsBalance", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, bolAffectsBalance, 1)
    '                '        strparam1 &= dbac.fn_concat("FromTo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
    '                '        strparam1 &= dbac.fn_concat("ChequeBank", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
    '                '        strparam1 &= dbac.fn_concat("ChequeNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
    '                '        strparam1 &= dbac.fn_concat("ChequeDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
    '                '        strparam1 &= dbac.fn_concat("ToBeReconsiled", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, boltoBeRec, 1)
    '                '        strparam1 &= dbac.fn_concat("ChequeType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
    '                '        If Decimal.Parse(UAAmount) > Decimal.Parse(PBAmountA(intIndex)) Then
    '                '            strparam1 &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Decimal.Parse(PBAmountA(intIndex)), 1)
    '                '        Else
    '                '            strparam1 &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Decimal.Parse(UAAmount), 1)
    '                '        End If

    '                '        strparam1 &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)

    '                '        dbac.OpenDatabase()
    '                '        dbac.BeginDBTransaction()

    '                '        strResult = dbac.fn_sp_ExecuteScalar("SP_FA_01074_I_Vouchers", strparam1)
    '                '        intVoucherID = Val(strResult)
    '                '        strVoucherID = strResult
    '                '        Dim inti As Integer
    '                '        For inti = 0 To 1
    '                '            strparam1 = dbac.fn_concat("FA_VoucherDetailsID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
    '                '            ''STRDATA &= dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
    '                '            strparam1 &= dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intVoucherID, 1)
    '                '            If inti = 0 Then
    '                '                strparam1 &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1033, 1)
    '                '            Else
    '                '                strparam1 &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Integer.Parse(Ledgerid), 1)
    '                '            End If
    '                '            If inti = 0 Then
    '                '                If Decimal.Parse(UAAmount) > Decimal.Parse(PBAmountA(intIndex)) Then
    '                '                    strparam1 &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Decimal.Parse(PBAmountA(intIndex) * -1), 1)
    '                '                Else
    '                '                    strparam1 &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, (Decimal.Parse(UAAmount) * -1), 1)
    '                '                End If



    '                '            Else
    '                '                If Decimal.Parse(UAAmount) > Decimal.Parse(PBAmountA(intIndex)) Then
    '                '                    strparam1 &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Decimal.Parse(PBAmountA(intIndex)), 1)
    '                '                Else
    '                '                    strparam1 &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, (Decimal.Parse(UAAmount)), 1)
    '                '                End If
    '                '            End If

    '                '            If inti = 0 Then
    '                '                strparam1 &= dbac.fn_concat("Sibling_FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Integer.Parse(Ledgerid), 1)
    '                '            Else
    '                '                strparam1 &= dbac.fn_concat("Sibling_FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1033, 1)
    '                '            End If
    '                '            If inti = 0 Then
    '                '                strparam1 &= dbac.fn_concat("SiblingCount", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1)
    '                '            Else
    '                '                strparam1 &= dbac.fn_concat("SiblingCount", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1)
    '                '            End If
    '                '            strparam1 &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("Finyear"), 0)
    '                '            strResult = dbac.fn_sp_ExecuteScalar("SP_FA_01073_IU_VoucherDet", strparam1)

    '                '            intVoucherDetailID = Val(strResult)
    '                '        Next


    '                '        strparam1 = dbac.fn_concat("FA_VoucherBRID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, UAFAVoucherid, 0)



    '                '        strResult = dbac.fn_sp_ExecuteScalar("USP_20191_S_BillReferenceCount", strparam1)


    '                '        If Integer.Parse(strResult) > 1 Then
    '                '            strparam1 = dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, UAFAVoucherid, 1)

    '                '            If Decimal.Parse(UAAmount) > Decimal.Parse(PBAmountA(intIndex)) Then
    '                '                strparam1 &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Decimal.Parse(PBAmountA(intIndex) * -1), 1)

    '                '            Else
    '                '                strparam1 &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, (Decimal.Parse(UAAmount) * -1), 0)
    '                '            End If

    '                '            strResult = dbac.fn_sp_ExecuteScalar("USP_20191_U_BillReference", strparam1)
    '                '            strparam1 = dbac.fn_concat("FA_VoucherBRID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Integer.Parse(UAFAVoucherBRID), 0)
    '                '            strResult1 = dbac.fn_sp_ExecuteScalar("USP_20191_D_BillReference", strparam1)
    '                '        Else

    '                '            strparam1 = dbac.fn_concat("FA_VoucherBRID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
    '                '            strparam1 &= dbac.fn_concat("FA_RefAgainst", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 2, 1)
    '                '            strparam1 &= dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intVoucherID, 1)
    '                '            strparam1 &= dbac.fn_concat("FA_VoucherDetailsID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intVoucherDetailID, 1)
    '                '            strparam1 &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Integer.Parse(Ledgerid), 1)

    '                '            If Decimal.Parse(UAAmount) > Decimal.Parse(PBAmountA(intIndex)) Then

    '                '                strparam1 &= dbac.fn_concat("Ext_VoucherTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Integer.Parse(PBExtVoucherTypeidA(intIndex)), 1)
    '                '                strparam1 &= dbac.fn_concat("Ext_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Integer.Parse(PBExtVoucheridA(intIndex)), 1)
    '                '                strparam1 &= dbac.fn_concat("Particulars", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, PBParticularsA(intIndex), 1)
    '                '                strparam1 &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, (Decimal.Parse(PBAmountA(intIndex)) * -1), 0)

    '                '                strparam2 = dbac.fn_concat("FA_VoucherBRID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Integer.Parse(UAFAVoucherBRID), 1)
    '                '                strparam2 &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, (Decimal.Parse(UAAmount) - Decimal.Parse(PBAmountA(intIndex))) * -1, 0)
    '                '                strResult1 = dbac.fn_sp_ExecuteScalar("USP_20192_U_BillReference", strparam2)

    '                '                'strparam2 = dbac.fn_concat("FA_VoucherBRID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Integer.Parse(PBFAVoucherBRIDA(intIndex)), 0)
    '                '                'strResult1 = dbac.fn_sp_ExecuteScalar("USP_20191_D_BillReference", strparam2)
    '                '            Else
    '                '                strparam1 &= dbac.fn_concat("Ext_VoucherTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Integer.Parse(PBExtVoucherTypeidA(intIndex)), 1)
    '                '                strparam1 &= dbac.fn_concat("Ext_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Integer.Parse(PBExtVoucheridA(intIndex)), 1)
    '                '                strparam1 &= dbac.fn_concat("Particulars", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, PBParticularsA(intIndex), 1)
    '                '                If Decimal.Parse(UAAmount) < Decimal.Parse(PBAmountA(intIndex)) Then
    '                '                    strparam1 &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, (Decimal.Parse(UAAmount) * -1), 0)
    '                '                Else
    '                '                    strparam1 &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, (Decimal.Parse(PBAmountA(intIndex)) * -1), 0)
    '                '                End If



    '                '                strparam2 = dbac.fn_concat("FA_VoucherBRID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Integer.Parse(UAFAVoucherBRID), 0)
    '                '                strResult1 = dbac.fn_sp_ExecuteScalar("USP_20191_D_BillReference", strparam2)
    '                '            End If


    '                '            strResult = dbac.fn_sp_ExecuteScalar("USP_20189_IU_BillReference", strparam1)

    '                '        End If
    '                '        If strVoucherID.IndexOf(":") >= 1 Then
    '                '            Dim strTraIDNOSplit() As String = strVoucherID.Split(":")
    '                '            dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.TransactionReconciliation, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
    '                '            dbac.CommitDBTransaction()
    '                '            'sb_SessClear()
    '                '        End If
    '                '        'UAAmount = UAAmountBal

    '                strparam1 = dbac.fn_concat("PBExt_VoucherTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Integer.Parse(PBExtVoucherTypeidA(intIndex)), 1)
    '                strparam1 &= dbac.fn_concat("PBExt_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Integer.Parse(PBExtVoucheridA(intIndex)), 1)
    '                strparam1 &= dbac.fn_concat("PBParticulars", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, PBParticularsA(intIndex), 1)
    '                strparam1 &= dbac.fn_concat("UAParticulars", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, UAParticulars, 1)
    '                strparam1 &= dbac.fn_concat("UAExt_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Integer.Parse(UAExtVoucherid), 1)
    '                strparam1 &= dbac.fn_concat("UAFA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Integer.Parse(UAFAVoucherid), 1)
    '                strparam1 &= dbac.fn_concat("UAAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Decimal.Parse(UAAmount), 1)
    '                strparam1 &= dbac.fn_concat("PBAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Decimal.Parse(PBAmountA(intIndex)), 1)
    '                strparam1 &= dbac.fn_concat("AdjustedDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Date.Parse(strdateTime), 1)
    '                strparam1 &= dbac.fn_concat("Adjusted_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 1)
    '                strparam1 &= dbac.fn_concat("PBFA_VoucherBRID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Integer.Parse(PBFAVoucherBRIDA(intIndex)), 1)
    '                strparam1 &= dbac.fn_concat("UAFA_VoucherBRID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Integer.Parse(UAFAVoucherBRID), 1)
    '                '  strparam1 &= dbac.fn_concat("PBVoucherTypeid", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Integer.Parse(PBVoucherTypeidA(intIndex)), 1)
    '                ' strparam1 &= dbac.fn_concat("UAVoucherTypeid", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Integer.Parse(UAVoucherTypeid), 1)
    '                strparam1 &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Integer.Parse(Ledgerid), 0)



    '                strparam2 = dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Integer.Parse(Ledgerid), 1)
    '                strparam2 &= dbac.fn_concat("PBExt_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Integer.Parse(UAFAVoucherBRID), 0)
    '                ArData.Add(strparam2)
    '                ArSQL.Add("SP_20189_S_BillReference")
    '                ArTblNM.Add("BillReference")

    '                ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArData, ArTblNM)

    '                If ds.Tables(0).Rows(0)("Particulars") <> "1" Then
    '                    For i As Integer = 0 To ds.Tables(0).Rows.Count - 1
    '                        'strResult1 += ds.Tables(0).Rows(i)("Particulars") + " ,"

    '                        strResult1 += ds.Tables(0).Rows(i)("Det") + " Bill Already Referred with Particulars " + ds.Tables(0).Rows(i)("Particulars") + vbCrLf
    '                    Next
    '                    Return strResult1
    '                End If

    '                dbac.OpenDatabase()
    '                dbac.BeginDBTransaction()
    '                'strResult1 = dbac.fn_sp_ExecuteScalar("USP_20190_IU_BillReference", strparam1)
    '                If strResult1 = "" Then
    '                    dbac.CommitDBTransaction()
    '                End If
    '                If Decimal.Parse(UAAmount) > Decimal.Parse(PBAmountA(intIndex)) Then
    '                    UAAmount = Decimal.Parse(UAAmount) - Decimal.Parse(PBAmountA(intIndex))

    '                ElseIf Decimal.Parse(UAAmount) = Decimal.Parse(PBAmountA(intIndex)) Then
    '                    UAAmount = Decimal.Parse(PBAmountA(intIndex))
    '                Else
    '                    UAAmount = 0.0
    '                End If
    '            End If
    '        Next

    '                If strResult1 = "" Then

    '                    Return "1"
    '                Else
    '                    Return strResult1
    '                End If
    '    Catch ex As Exception
    '        Return "-1"
    '    End Try
    'End Function
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return ""
    End Function
End Class
