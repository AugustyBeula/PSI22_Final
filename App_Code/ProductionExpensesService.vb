Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class ProductionExpensesService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    '  Dim dbac As New DBAccess.DBAccess()
    Dim dbac As New ClsDBAccess.ClsDBAccess
    Dim lngSearchList As New SearchList
    Dim Guidid As String = ""


    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Dim dt As System.Data.DataTable
        Dim STRDATA As String, ardata As New ArrayList
        Dim arsql As New ArrayList
        Dim strError As String = ""
        Dim strretval As String = ""
        Dim dtSnoSummary As DataTable
        Try

            If strparam = "" Then
                Return ""
            End If

            Dim intj As Integer
            Dim totalamt As Double = 0
            Dim totTaxamt As Double = 0
            Dim totGrandTotal As Double = 0
            Dim StrSplit As String()
            Dim intRowCount As Integer
            Dim StrParamDuplic As String
            Dim strCount As String
            Dim StrErrMsg As String = ""
            Dim intDuplicCount As Integer = 0
            Dim arProdExpdata As New ArrayList
            Dim arProdExpSql As New ArrayList
            Dim dsProdExpDuplic As New DataSet
            Dim ardataDET As New ArrayList
            Dim arsqlDET As New ArrayList
            Dim dtProdExp As New DataTable
            Dim qtysplit() As String = strparam.Split("^")
            strparam = qtysplit(0)
            Guidid = qtysplit(1)
            dt = CType(HttpContext.Current.Session("SessProdExpenses" & "_" & Guidid), System.Data.DataTable)
            'Umai 26-Sep-2015 Ledger,JobNo,JobItem,Stage Duplicates depend on that voucher
            'StrSplit = strparam.Split("~")
            'For intRowCount = 0 To dt.Rows.Count - 1
            '    StrParamDuplic = dbac.fn_concat("ItemId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(intRowCount)("ItemId"), 1)
            '    StrParamDuplic &= dbac.fn_concat("StageId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(intRowCount)("StageId"), 1)
            '    StrParamDuplic &= dbac.fn_concat("JobId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(intRowCount)("JobId"), 1)
            '    StrParamDuplic &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
            '    StrParamDuplic &= dbac.fn_concat("ProductionExpensesID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
            '    StrParamDuplic &= StrSplit(5)
            '    arProdExpdata.Add(StrParamDuplic)
            '    arProdExpSql.Add("SP_S_ProdExpDuplicate")
            'Next
            'dsProdExpDuplic = dbac.fn_sp_DataSet(arProdExpSql, arProdExpdata)
            'If Not dsProdExpDuplic Is Nothing Then
            '    If dsProdExpDuplic.Tables.Count > 0 Then
            '        For intTableCount As Integer = 0 To dsProdExpDuplic.Tables.Count - 1
            '            If dsProdExpDuplic.Tables(intTableCount).Rows.Count > 0 Then
            '                intDuplicCount = 1
            '                StrErrMsg += dsProdExpDuplic.Tables(intTableCount).Rows(0)("Ledger") & " " & dsProdExpDuplic.Tables(intTableCount).Rows(0)("JobNo") & " " & dsProdExpDuplic.Tables(intTableCount).Rows(0)("ItemCode") & " " & dsProdExpDuplic.Tables(intTableCount).Rows(0)("Stage") & " " & Environment.NewLine
            '            End If
            '        Next
            '    End If
            'End If

            'If (intDuplicCount = 1) Then
            '    If StrErrMsg <> "" Then
            '        StrErrMsg = "Already Exist " + Environment.NewLine + StrErrMsg
            '    End If
            '    Return StrErrMsg
            'End If
            'Umai

            For intj = 0 To dt.Rows.Count - 1
                totalamt += CType(dt.Rows(intj)("Amount"), Double)
                totTaxamt += CType(dt.Rows(intj)("TaxAmount"), Double)
            Next

            strparam = strparam.Replace("totamt", totalamt)
            strparam = strparam.Replace("tottaxamt", totTaxamt)
            strparam = strparam.Replace("grandamt", (totalamt + totTaxamt))
            strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))

            strparam &= dbac.fn_concat("CreatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDtTime(Session("offset")), 1)
            strparam &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)

            ardata.Add(strparam)
            arsql.Add("USP_50034_IU_tmProductionExpenses")

            Dim TypeID As String = dbac.fn_StrRetVal(strparam, "TypeID")

            Dim inti As Int16
            Dim Dv As New Data.DataView
            Dv = dt.DefaultView
            For inti = 0 To dt.Rows.Count - 1
                If CDbl(dt.Rows(inti)("Amount")) <= 0 Then
                    strError &= "Production Expenses " & dt.Rows(inti)("ProductionOExpensesName") & " Amount Should be > 0 " & Chr(13)
                End If
            Next
            If strError <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ProductionExpenses, "", "", 1, strError)
                Return strError
            End If

            If totalamt <= 0 Then
                strretval = "Caution: It seems you have double clicked, here after kindly click once."
            End If
            If strretval <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ProductionExpenses, "", "", 1, strretval)
                Return strretval
            End If

            For inti = 0 To dt.Rows.Count - 1
                STRDATA = dbac.fn_concat("ProductionExpensesDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("ProductionExpensesDetailID"), 1)
                STRDATA &= dbac.fn_concat("ProductionExpensesID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("JobID"), 1)
                STRDATA &= dbac.fn_concat("OtherExpensesID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("OtherID"), 1)
                STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(inti)("Amount"), 1)
                STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("TaxID"), 1)
                STRDATA &= dbac.fn_concat("TaxAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(inti)("TaxAmount"), 1)
                STRDATA &= dbac.fn_concat("TotalAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(inti)("TotalAmount"), 1)
                STRDATA &= dbac.fn_concat("ItemId ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("ItemId"), 1)
                STRDATA &= dbac.fn_concat("StageId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("StageId"), 0)
                ardata.Add(STRDATA)
                arsql.Add("USP_50035_IU_txProductionExpenses")
            Next
            strretval = dbac.fn_InsMasDet_RetAutos11MDD_Session(arsql, arsqlDET, ardata, ardataDET, "ProductionExpenses", dtSnoSummary)


            Dim strVID() = strretval.Split(":")
            arsql.Clear()
            ardata.Clear()
            STRDATA = dbac.fn_concat("ProductionExpensesID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVID(0), 0)
            ardata.Add(STRDATA)
            If TypeID = 1 Then
                arsql.Add("SP_01413_RaiseFA_PaymentProductionExpenses")
            ElseIf TypeID = 2 Then
                arsql.Add("SP_01414_RaiseFA_JournalProductionExpenses")
            End If
            Dim strresult As String
            strresult = dbac.fn_sp_Execute(arsql, ardata)




            If strretval.IndexOf(":") >= 1 Then
                Dim strTraIDNOSplit() As String = strretval.Split(":")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.ProductionExpenses, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
                sb_SessClear()
            End If

            Return strretval

        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Return ""
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Try

            Dim strReturn As String
            Dim strTraNo() As String = strparam.Split("^")
            strparam = strTraNo(0)
            Dim strData As String = ""
            Dim ArData As New ArrayList
            Dim ArSql As New ArrayList
            ArData.Add(strparam)
            ArSql.Add("USP_50038_D_tm_tx_ProductionExpenses")
            strReturn = (dbac.fn_sp_Execute(ArSql, ArData))

            If strReturn = "1" And strReturn <> "-1" Then
                Dim strTraID As String = dbac.fn_StrRetVal(strparam, "ProductionExpensesID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.ProductionExpenses, strTraID, strTraNo(1), 3)
            End If
            Return strReturn
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate

        If strparam = "" Then
            Return ""
        End If

        Dim strParamSplit
        strParamSplit = strparam.Split("^")
        strparam = strParamSplit(0)
        Guidid = strParamSplit(2)
        Dim strVoucherNo As String
        strVoucherNo = strParamSplit(1)
        Dim intVoucherID As String = dbac.fn_StrRetVal(strparam, "ProductionExpensesID")

        Dim dt As System.Data.DataTable
        Dim STRDATA As String, ardata As New ArrayList
        Dim arsql As New ArrayList
        Dim strError As String = ""
        Dim strretval As String = ""
        Dim strparamdel As String
        Dim strsplit() As String
        Dim strResult As String
        Dim inti As Integer
        Dim intj As Integer
        Dim StrSplitParam As String()
        Dim intRowCount As Integer
        Dim StrParamDuplic As String
        Dim strCount As String
        Dim StrErrMsg As String = ""
        Dim intDuplicCount As Integer = 0
        Dim arProdExpdata As New ArrayList
        Dim arProdExpSql As New ArrayList
        Dim dsProdExpDuplic As New DataSet
        Dim dtProdExp As New DataTable
        Dim dtSnoSummary As DataTable
        Try
        
            Dim totalamt As Double = 0
            Dim totTaxamt As Double = 0
            Dim totGrandTotal As Double = 0

            dt = CType(HttpContext.Current.Session("SessProdExpenses" & "_" & Guidid), System.Data.DataTable)

            StrSplitParam = strparam.Split("~")

            'Umai 26-Sep-2015 Ledger,JobNo,JobItem,Stage Duplicates depend on that voucher
            'For intRowCount = 0 To dt.Rows.Count - 1
            '    StrParamDuplic = dbac.fn_concat("ItemId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(intRowCount)("ItemId"), 1)
            '    StrParamDuplic &= dbac.fn_concat("StageId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(intRowCount)("StageId"), 1)
            '    StrParamDuplic &= dbac.fn_concat("JobId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(intRowCount)("JobId"), 1)
            '    StrParamDuplic &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
            '    StrParamDuplic &= dbac.fn_concat("ProductionExpensesID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intVoucherID, 1)
            '    StrParamDuplic &= StrSplitParam(5)
            '    arProdExpdata.Add(StrParamDuplic)
            '    arProdExpSql.Add("SP_S_ProdExpDuplicate")
            'Next
            'dsProdExpDuplic = dbac.fn_sp_DataSet(arProdExpSql, arProdExpdata)
            'If Not dsProdExpDuplic Is Nothing Then
            '    If dsProdExpDuplic.Tables.Count > 0 Then
            '        For intTableCount As Integer = 0 To dsProdExpDuplic.Tables.Count - 1
            '            If dsProdExpDuplic.Tables(intTableCount).Rows.Count > 0 Then
            '                intDuplicCount = 1
            '                StrErrMsg += dsProdExpDuplic.Tables(intTableCount).Rows(0)("Ledger") & " " & dsProdExpDuplic.Tables(intTableCount).Rows(0)("JobNo") & " " & dsProdExpDuplic.Tables(intTableCount).Rows(0)("ItemCode") & " " & dsProdExpDuplic.Tables(intTableCount).Rows(0)("Stage") & " " & Environment.NewLine
            '            End If
            '        Next
            '    End If
            'End If

            'If (intDuplicCount = 1) Then
            '    If StrErrMsg <> "" Then
            '        StrErrMsg = "Already Exist " + Environment.NewLine + StrErrMsg
            '    End If
            '    Return StrErrMsg
            'End If
            'Umai

            If (Not HttpContext.Current.Session("SessProdExpenses" & "_" & Guidid) Is Nothing) Then
                strparamdel = CType(HttpContext.Current.Session("SessProdExpensesID" & "_" & Guidid), String)
                If strparamdel <> "" Then
                    strsplit = strparamdel.Split(",")
                    For inti = 0 To UBound(strsplit)
                        strparamdel = dbac.fn_concat("ProductionExpensesDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(inti), 0)
                        ardata.Add(strparamdel)
                        arsql.Add("USP_50037_D_txProductionExpenses")
                    Next
                End If
            End If

            Dim Dv() As Data.DataRow
            Dv = dbac.fn_UpdateDetail_Dt_DX(dt)

            For intj = 0 To Dv.Length - 1
                totalamt += CType(Dv(intj)("Amount"), Double)
                totTaxamt += CType(Dv(intj)("TaxAmount"), Double)
            Next

            strparam = strparam.Replace("totamt", totalamt)
            strparam = strparam.Replace("tottaxamt", totTaxamt)
            strparam = strparam.Replace("grandamt", (totalamt + totTaxamt))
            strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))

            strparam &= dbac.fn_concat("CreatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDtTime(Session("offset")), 1)
            strparam &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)

            ardata.Add(strparam)
            arsql.Add("USP_50034_IU_tmProductionExpenses")
            Dim TypeID As String = dbac.fn_StrRetVal(strparam, "TypeID")
            
            For inti = 0 To dt.Rows.Count - 1
                If CDbl(dt.Rows(inti)("Amount")) <= 0 Then
                    strError &= "Production Expenses " & dt.Rows(inti)("ProductionOExpensesName") & " Amount Should be > 0 " & Chr(13)
                End If
            Next
            If strError <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ProductionExpenses, intVoucherID, strVoucherNo, 2, strError)
                Return strError
            End If

            If totalamt <= 0 Then
                strretval = "Caution: It seems you have double clicked, here after kindly click once."
            End If
            If strretval <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ProductionExpenses, intVoucherID, strVoucherNo, 2, strretval)
                Return strretval
            End If



            For inti = 0 To Dv.Length - 1
                STRDATA = dbac.fn_concat("ProductionExpensesDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(inti)("ProductionExpensesDetailID"), 1)
                STRDATA &= dbac.fn_concat("ProductionExpensesID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intVoucherID, 1)
                STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(inti)("JobID"), 1)
                STRDATA &= dbac.fn_concat("OtherExpensesID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(inti)("OtherID"), 1)
                STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(inti)("Amount"), 1)
                STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(inti)("TaxID"), 1)
                STRDATA &= dbac.fn_concat("TaxAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(inti)("TaxAmount"), 1)
                STRDATA &= dbac.fn_concat("TotalAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(inti)("TotalAmount"), 1)
                STRDATA &= dbac.fn_concat("ItemId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(inti)("ItemId"), 1)
                STRDATA &= dbac.fn_concat("StageId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(inti)("StageId"), 0)
                ardata.Add(STRDATA)
                arsql.Add("USP_50035_IU_txProductionExpenses")
            Next


            STRDATA = dbac.fn_concat("ProductionExpensesID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intVoucherID, 0)
            ardata.Add(STRDATA)
            If TypeID = 1 Then
                arsql.Add("SP_01413_RaiseFA_PaymentProductionExpenses")
            ElseIf TypeID = 2 Then
                arsql.Add("SP_01414_RaiseFA_JournalProductionExpenses")
            End If

            strretval = dbac.fn_sp_Execute(arsql, ardata)

            If strretval = "1" And (strretval <> "-1" Or strretval <> "-100") Then
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.ProductionExpenses, intVoucherID, strVoucherNo, 2)
                sb_SessClear()
            End If

            Return strretval

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return ""
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function GetTax(ByVal strParam As String) As String
        Try
            Dim ds As Data.DataSet
            Dim strParamItem As String = dbac.fn_concat("Vat", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strParam, 0)
            ds = dbac.fn_sp_DataSetTblNm("USP_50032_S_PE_Tax", strParamItem, "PETax")
            Dim cv As New ConvertDtToStr, ret As String
            ret = cv.ConvertDtToStr(ds.Tables("PETax"), "TaxName", "TaxID")
            If ret = "" Then
                ret = "InValid Tax"
            End If
            Return ret
        Catch ex As Exception
            Return "InValid Tax"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function GetOtherData(ByVal strParam As String) As String
        Try
            Dim ds As Data.DataSet
            'Production Expenses Name list based on user given value Umai 25-dec-2014
            strParam = dbac.fn_concat("ProdExpName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strParam, 0)
            ds = dbac.fn_sp_DataSetTblNm("USP_50031_S_PE_OtherCharges", strParam, "PEOther")
            Dim cv As New ConvertDtToStr, ret As String
            ret = cv.ConvertDtToStr(ds.Tables("PEOther"), "OtherName", "OtherChargeID")
            If ret = "" Then
                ret = "InValid Production Expenses"
            End If
            Return ret
        Catch ex As Exception
            Return "InValid Production Expenses"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
   Public Function GetJobNo(ByVal searchtest As String, ByVal strDate As String) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            Dim strparam As String
            strparam = dbac.fn_concat("JobNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
            strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("Finyear"), 1)
            strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
            strparam &= dbac.fn_concat("VODate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strDate, 0)
            astrData.Add(strparam)
            astrSql.Add("USP_50033_S_FindJobNo") 'sp_00899_s_FindJobNo
            astrtblnm.Add("AG")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)

            Dim cv As New ConvertDtToStr, ret As String
            ret = cv.ConvertDtToStr(ds.Tables("ag"), "Jobno", "JobId")
            If ret = "" Then
                ret = "InValid Job Number"
            End If
            Return ret
        Catch ex As Exception
            Return "InValid Job Number"
        End Try
    End Function

    Sub sb_SessClear()
        Try
            HttpContext.Current.Session("SessProdExpensesID" & "_" & Guidid) = Nothing
            If Not (Session("SessProdExpenses" & "_" & Guidid) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessProdExpenses" & "_" & Guidid), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessProdExpenses" & "_" & Guidid) = dt
            End If
        Catch ex As Exception
            Return
        End Try
    End Sub

    Protected Overrides Sub Finalize()
        MyBase.Finalize()
    End Sub
    <WebMethod(EnableSession:=True)> _
     Public Function GetLedgerOpen(ByVal searchtest As String, ByVal TypeId As Integer) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        astrData.Add(dbac.fn_concat("LedgerName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
        If TypeId = 1 Then
            astrSql.Add("SP_LedgerSearch_Cash_Bank")
        Else
            astrSql.Add("USP_50039_s_Supplier")
        End If
        astrtblnm.Add("OpenLedger")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("OpenLedger"), "Name", "FA_LedgerID")
        Return ret
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function GetJobItem(ByVal strParam As String, ByVal JobId As Integer) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        Dim strJobItem As String
        strJobItem = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, JobId, 1)
        strJobItem &= dbac.fn_concat("Item", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strParam, 0)
        astrSql.Add("SP_20348_S_JobItem")
        astrData.Add(strJobItem)
        astrtblnm.Add("JobItem")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("JobItem"), "ItemCode", "ItemId")
        Return ret
    End Function
    <WebMethod(EnableSession:=True)> _
   Public Function GetStageDetails(ByVal strParam As String, ByVal JobId As Integer, ByVal ItemId As Integer) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        Dim strJobItem As String
        strJobItem = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, JobId, 1)
        strJobItem &= dbac.fn_concat("Stage", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strParam, 1)
        strJobItem &= dbac.fn_concat("ItemId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ItemId, 0)
        astrSql.Add("SP_20349_S_Stages")
        astrData.Add(strJobItem)
        astrtblnm.Add("JobStage")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("JobStage"), "Stage", "StageID")
        Return ret
    End Function
End Class
