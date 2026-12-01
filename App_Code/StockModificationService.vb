Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class StockModificationService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    'Dim dbac As New DBAccess.DBAccess()
    Dim dbac As New ClsDBAccess.ClsDBAccess
    Dim strResult As String
    Dim dt As DataTable
    Dim arCdata As New ArrayList
    Dim arCsql As New ArrayList
    Dim arCTName As New ArrayList
    Dim lngSearchList As New SearchList
    Dim Guidid As String = ""
    <WebMethod(EnableSession:=True)> _
     Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        'Dim dt As System.Data.DataTable
        Dim DS As System.Data.DataSet
        Dim STRDATA As String, ardata As New ArrayList
        Dim arsql As New ArrayList
        Dim strStockPointID As String
        Dim strAsOnDate As String
        Dim dtSnoSummary As DataTable
        Dim drSno() As DataRow
        Try
            Dim strErrMsgSerialNo As String
            Dim strDetData As String
            Dim intcnt As Integer
            Dim intSTModificationID As Integer
            Dim strSTModificationID As String
            Dim j As Integer
            Dim totalqty As Double = 0
            Dim totalamt As Double = 0
            Dim qtysplit() As String = strparam.Split("^")
            strparam = qtysplit(0)
            Guidid = qtysplit(1)


            dt = CType(HttpContext.Current.Session("SessStkMod" & "_" & Guidid), System.Data.DataTable)
            For j = 0 To dt.Rows.Count - 1
                totalqty += dt.Rows(j)("Qty")
            Next

            ' ''If Not Session("DT_STModifySNoSummary") Is Nothing Then
            ' ''    dtSnoSummary = CType(HttpContext.Current.Session("DT_STModifySNoSummary"), DataTable)
            ' ''    If Not dtSnoSummary Is Nothing Then
            ' ''        If dtSnoSummary.Rows.Count > 0 Then
            ' ''            strErrMsgSerialNo = fnSerialNoHandling()
            ' ''            If strErrMsgSerialNo <> "" Then
            ' ''                Return strErrMsgSerialNo
            ' ''            End If
            ' ''            drSno = dbac.fn_UpdateDetail_Dt_DX(dtSnoSummary)
            ' ''        End If
            ' ''    End If
            ' ''End If

            'SerialNo DataTable
            dtSnoSummary = CType(HttpContext.Current.Session("DT_STModifySNoSummary" & "_" & Guidid), DataTable)
            drSno = dbac.fn_UpdateDetail_Dt_DX(dtSnoSummary)

            strErrMsgSerialNo = fnSerialNoHandling()
            If strErrMsgSerialNo <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.STOCKMODIFICATION, "", "", 1, strErrMsgSerialNo)
                Return strErrMsgSerialNo
            End If

            strStockPointID = dbac.fn_StrRetVal(strparam, "StockPointID")
            strAsOnDate = dbac.fn_StrRetVal(strparam, "AsOnDate")
            strparam = dbac.fn_StrReplace(strparam, "BranchID", HttpContext.Current.Session("BranchID"))
            'strparam = dbac.fn_StrReplace(strparam, "StockPointID", ConfigurationManager.AppSettings("StockPointID"))
            strparam = dbac.fn_StrReplace(strparam, "TotalQuantity", totalqty)
            strparam &= dbac.fn_concat("CreatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDt(Session("timeoffset")), 1)
            strparam &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, HttpContext.Current.Session("empid"), 0)

            Dim inti, intj As Integer
            'For inti = 0 To dt.Rows.Count - 1
            '    If CDbl(dt.Rows(inti)("Qty")) < CDbl(dt.Rows(inti)("ReservedStock")) Then
            '        strResult &= dt.Rows(inti)("PartNumber") & " - Modify Qty Should be >= Reserved Stock Qty (" & dt.Rows(inti)("ReservedStock") & ")" & Chr(13)
            '    End If
            'Next

            'If strResult <> "" Then
            '    Return strResult
            'End If
            Dim i As Int16
            Dim Dv() As Data.DataRow

            ' Dv = dt.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
            Dv = dbac.fn_UpdateDetail_Dt_DX(dt)

            Dim amtitm As Decimal = 0
            Dim amtoth As Decimal = 0

            For i = 0 To Dv.Length - 1
                STRDATA = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
                STRDATA &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 1)
                STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(i)("ItemId"), 1)
                STRDATA &= dbac.fn_concat("SalQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Math.Abs(CDbl(Dv(i)("ModQty"))), 1)
                STRDATA &= dbac.fn_concat("StockQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("CurrentStock"), 0)
                arCdata.Add(STRDATA)
                arCsql.Add("RP_10262_S_CostPriceValue")
                arCTName.Add("CostRate" & CStr(i))
            Next
            DS = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)

            'OverAllQtyCheckBeforeInsertUpdate
            'Govind 03-Jan-2011
            Dim strVoucherID As String = 0
            If HttpContext.Current.Session("IsOnlineSales") = 1 Then
                Dim strRtn As String = fnCheckStock_WithOLSOPendingQty(dbac.fn_LocalDt(HttpContext.Current.Session("offset")), strVoucherID)
                If strRtn <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.STOCKMODIFICATION, "", "", 1, strRtn)
                    Return strRtn
                End If
            End If

            Dim chkStockResult As String = OverAllQtyCheckBeforeInsertUpdate(0, strStockPointID, strAsOnDate)
            If chkStockResult <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.STOCKMODIFICATION, "", "", 1, chkStockResult)
                Return chkStockResult
            End If


            

            dbac.OpenDatabase()
            dbac.BeginDBTransaction()

            'ardata.Add(strparam)
            'arsql.Add("SP_01223_IU_StockModifications")
            strResult = dbac.fn_sp_ExecuteScalar("SP_01223_IU_StockModifications", strparam)
            intSTModificationID = Val(strResult)
            strSTModificationID = strResult

            For i = 0 To Dv.Length - 1
                STRDATA = dbac.fn_concat("SMDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                STRDATA &= dbac.fn_concat("StockModificationID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSTModificationID, 1)
                STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(i)("ItemId"), 1)
                STRDATA &= dbac.fn_concat("CurrentStock", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("CurrentStock"), 1)
                STRDATA &= dbac.fn_concat("ModifiedStock", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("Qty"), 1)
                STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("ModQty"), 1)
                STRDATA &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("Rate"), 1)
                If CDbl(Dv(i)("ModQty")) < 0 Then
                    STRDATA &= dbac.fn_concat("CostPrice", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DS.Tables("CostRate" & CStr(i)).Rows(0)("CostPrice"), 1)
                Else
                    STRDATA &= dbac.fn_concat("CostPrice", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, "0", 1)
                End If
                STRDATA &= dbac.fn_concat("Packing", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(i)("Packing"), 0)
                'ardata.Add(STRDATA)
                'arsql.Add("SP_01224_IU_STKMODDet")
                strResult = dbac.fn_sp_ExecuteScalar("SP_01224_IU_STKMODDet", STRDATA)

                Dim intSMDetailID As Integer
                intSMDetailID = Val(strResult)

                If drSno.Length > 0 Then
                    For intj = 0 To drSno.Length - 1
                        If drSno(intj)("SNO_Type") = 1 Then
                            'If intSMDetailID = drSno(intj)("VoucherDetailID") And Dv(i)("ItemId") = drSno(intj)("ItemID") Then
                            If Dv(i)("ItemId") = drSno(intj)("ItemID") Then
                                strDetData = dbac.fn_concat("SMSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(intj)("VoucherSerialID"), 1)
                                strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSTModificationID, 1)
                                strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSMDetailID, 1)
                                strDetData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intj)("ItemID"), 1)
                                strDetData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drSno(intj)("SerialNo"), 1)
                                strDetData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("Quantity"), 1)
                                strDetData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.STOCKMODIFICATION, 1)
                                strDetData &= dbac.fn_concat("EHSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("EHSerialID"), 1)
                                strDetData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                strDetData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Val(strStockPointID), 0)

                                strResult = dbac.fn_sp_ExecuteScalar("USP_10456_IU_SMSNos_Minus", strDetData)
                                If strResult.Contains("Already Exists") Then
                                    dbac.RollbackDBTransaction()
                                    Return strResult
                                End If

                            End If
                        Else
                            'If intSMDetailID = drSno(intj)("VoucherDetailID") And Dv(i)("ItemId") = drSno(intj)("ItemID") Then
                            If Dv(i)("ItemId") = drSno(intj)("ItemID") Then
                                strDetData = dbac.fn_concat("SMSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(intj)("VoucherSerialID"), 1)
                                strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSTModificationID, 1)
                                strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSMDetailID, 1)
                                strDetData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intj)("ItemID"), 1)
                                strDetData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drSno(intj)("SerialNo"), 1)
                                strDetData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("Quantity"), 1)
                                strDetData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.STOCKMODIFICATION, 1)
                                strDetData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                strDetData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Val(strStockPointID), 0)
                                strResult = dbac.fn_sp_ExecuteScalar("USP_10456_IU_SMSNos_Plus", strDetData)
                                If strResult.Contains("Already Exists") Then
                                    dbac.RollbackDBTransaction()
                                    Return strResult
                                End If
                            End If
                        End If

                    Next
                End If
            Next

            'strResult = dbac.fn_InsMasDet_RetAutos(arsql, ardata)
            If strSTModificationID.IndexOf(":") >= 1 Then
                Dim strTraIDNOSplit() As String = strSTModificationID.Split(":")
                dbac.CommitDBTransaction()
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.STOCKMODIFICATION, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
                sb_SessClear()

                Return strSTModificationID
            Else
                dbac.RollbackDBTransaction()
                Return "Error during insertion .."
            End If

        Catch ex As Exception
            dbac.RollbackDBTransaction()
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Try
            Guidid = strparam
            sb_SessClear()
            Return ""
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Dim ardata As New ArrayList
        Dim arsql As New ArrayList
        Dim strparamdel As String
        Dim inti As Integer
        Dim strReturn As String
        Dim strparam1 As String
        Dim strsplit() As String
        strparam1 = strparam
        strsplit = strparam1.Split("^")
        strparam1 = strsplit(0)
        Guidid = strsplit(2)
        Try
            dbac.OpenDatabase()
            dbac.BeginDBTransaction()

            If Not HttpContext.Current.Session("DT_STModifySNoSummary" & "_" & Guidid) Is Nothing Then
                Dim drSerialDelete() As DataRow
                Dim dtSerialDelete As DataTable = CType(HttpContext.Current.Session("DT_STModifySNoSummary" & "_" & Guidid), DataTable)
                'drSerialDelete = dtSerialDelete.Select("ICURRENT_AMD='D'")
                drSerialDelete = dbac.fn_UpdateDetail_Dt_X(dtSerialDelete)

                For inti = 0 To drSerialDelete.Length - 1
                    If drSerialDelete(inti)("HSerialID") > 0 Then
                        strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSerialDelete(inti)("HSerialID"), 1)
                        strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txStockModifications_SerialNos", 0)
                        strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel)
                        If Not String.IsNullOrEmpty(strResult) Then
                            If strResult.Contains("already deleted") Then
                                Return strResult
                            End If
                        End If
                    End If
                Next
            End If

            'ardata.Add(strparam)
            'arsql.Add("SP_01227_D_StockMod")
            'Return dbac.fn_sp_Execute_Del(arsql, ardata)
            strReturn = dbac.fn_sp_ExecuteScalar("SP_01227_D_StockMod", strparam1)
            If CInt(strReturn) > 0 Then
                dbac.CommitDBTransaction()
                Return strReturn
            Else
                dbac.RollbackDBTransaction()
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.STOCKMODIFICATION, dbac.fn_StrRetVal(strparam1, "StockModificationID"), strsplit(1), 3, "Error in deletion..")
                Return "Error in deletion.."
            End If
        Catch ex As Exception
            dbac.RollbackDBTransaction()
            Dim strTraNo() As String = strparam.Split("^")
            strparam = strTraNo(0)
            Dim strTraID As String = dbac.fn_StrRetVal(strparam, "StockModificationID")
            'Return "-1"
            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.STOCKMODIFICATION, strTraID, strTraNo(1), 3, ex.Message)
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        'Dim dt As System.Data.DataTable
        Dim STRDATA As String, ardata As New ArrayList
        Dim arsql As New ArrayList
        Dim ds As New DataSet
        Dim strStockPointID As String
        Dim strAsOnDate As String
        Dim dtSnoSummary As DataTable
        Dim drSno() As DataRow
        Dim strErrMsgSerialNo As String
        Dim intSTModificationID As Integer
        Dim strDetData As String
        Dim strTraNo() As String = strparam.Split("^")
        strparam = strTraNo(0)
        Guidid = strTraNo(2)
        Try
            Dim qtysplit() As String = strparam.Split("^")
            strparam = qtysplit(0)

            Dim strparamdel As String
            Dim inti, intj As Int16
            Dim strsplit As String()
            Dim strstockmodiID As String = dbac.fn_StrRetVal(strparam, "StockModificationID")
            ' ''If Not Session("DT_STModifySNoSummary") Is Nothing Then
            ' ''    dtSnoSummary = CType(HttpContext.Current.Session("DT_STModifySNoSummary"), DataTable)
            ' ''    If Not dtSnoSummary Is Nothing Then
            ' ''        If dtSnoSummary.Rows.Count > 0 Then

            ' ''            strErrMsgSerialNo = fnSerialNoHandling()
            ' ''            If strErrMsgSerialNo <> "" Then
            ' ''                Return strErrMsgSerialNo
            ' ''            End If

            ' ''            drSno = dbac.fn_UpdateDetail_Dt_DX(dtSnoSummary)
            ' ''        End If
            ' ''    End If
            ' ''End If

            'SerialNo DataTable
            dtSnoSummary = CType(HttpContext.Current.Session("DT_STModifySNoSummary" & "_" & Guidid), DataTable)
            drSno = dbac.fn_UpdateDetail_Dt_DX(dtSnoSummary)

            strErrMsgSerialNo = fnSerialNoHandling()
            If strErrMsgSerialNo <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.STOCKMODIFICATION, strstockmodiID, strTraNo(1), 2, strErrMsgSerialNo)
                Return strErrMsgSerialNo
            End If

            strStockPointID = dbac.fn_StrRetVal(strparam, "StockPointID")

            strAsOnDate = dbac.fn_StrRetVal(strparam, "AsOnDate")

            dt = CType(HttpContext.Current.Session("SessStkMod" & "_" & Guidid), System.Data.DataTable)

            strsplit = strparam.Split("~")

            Dim j As Integer
            Dim totalqty As Double = 0
            Dim totalamt As Double = 0

            For j = 0 To dt.Rows.Count - 1
                totalqty += dt.Rows(j)("ModQty")
            Next

            Dim Dv() As Data.DataRow, i As Int16

            Dv = dbac.fn_UpdateDetail_Dt_DX(dt)

            Dim amtitm As Decimal = 0
            Dim amtoth As Decimal = 0

            'Govind 03-Jan-2011
            If HttpContext.Current.Session("IsOnlineSales") = 1 And Val(strstockmodiID) > 0 Then
                Dim strRtn As String = fnCheckStock_WithOLSOPendingQty(dbac.fn_LocalDt(HttpContext.Current.Session("offset")), strstockmodiID)
                If strRtn <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.STOCKMODIFICATION, strstockmodiID, strTraNo(1), 2, strRtn)
                    Return strRtn
                End If
            End If

            Dim chkStockResult As String = OverAllQtyCheckBeforeInsertUpdate(strstockmodiID, strStockPointID, strAsOnDate)
            If chkStockResult <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.STOCKMODIFICATION, strstockmodiID, strTraNo(1), 2, chkStockResult)
                Return chkStockResult
            End If

            For i = 0 To Dv.Length - 1
                STRDATA = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
                STRDATA &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 1)
                STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(i)("ItemId"), 1)
                STRDATA &= dbac.fn_concat("SalQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Math.Abs(CDbl(Dv(i)("ModQty"))), 1)
                STRDATA &= dbac.fn_concat("StockQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("CurrentStock"), 0)
                arCdata.Add(STRDATA)
                arCsql.Add("RP_10262_S_CostPriceValue")
                arCTName.Add("CostRate" & CStr(i))
            Next
            ds = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)

            strparam = dbac.fn_StrReplace(strparam, "BranchID", HttpContext.Current.Session("BranchID"))
            'strparam = dbac.fn_StrReplace(strparam, "StockPointID", ConfigurationManager.AppSettings("StockPointID"))
            strparam = dbac.fn_StrReplace(strparam, "TotalQuantity", totalqty)

            strparam &= dbac.fn_concat("UpdatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDt(Session("timeoffset")), 1)
            strparam &= dbac.fn_concat("Updated_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, HttpContext.Current.Session("empid"), 0)

            'ardata.Add(strparam)
            'arsql.Add("SP_01223_IU_StockModifications")
            dbac.OpenDatabase()
            dbac.BeginDBTransaction()

            If (Not HttpContext.Current.Session("SessStkModID" & "_" & Guidid) Is Nothing) Then
                strparamdel = CType(HttpContext.Current.Session("SessStkModID" & "_" & Guidid), String)
                If strparamdel.Trim <> "" Then
                    strsplit = strparamdel.Split(",")
                    For inti = 0 To UBound(strsplit)
                        strparamdel = dbac.fn_concat("SMDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplit(inti), 0)
                        'ardata.Add(strparamdel)
                        'arsql.Add("SP_01225_D_STKMOD")
                        dbac.fn_sp_ExecuteScalar("SP_01225_D_STKMOD", strparamdel)
                    Next
                End If
            End If


            'serialNo Handling Table Deletion Item Qty Wise
            If (Not HttpContext.Current.Session("DT_InvoiceSerialNoID" & "_" & Guidid) Is Nothing) Then
                strparamdel = CType(HttpContext.Current.Session("DT_InvoiceSerialNoID" & "_" & Guidid), String)
                If strparamdel <> "" Then
                    strsplit = strparamdel.Split(",")
                    For inti = 0 To UBound(strsplit)
                        strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplit(inti), 1)
                        strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txStockModifications_SerialNos", 0)
                        strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel)
                    Next
                End If
            End If

            If (Not HttpContext.Current.Session("DT_InvoiceSNoSummary" & "_" & Guidid) Is Nothing) Then
                Dim drSerialDelete() As DataRow
                Dim dtSerialDelete As DataTable = CType(HttpContext.Current.Session("DT_InvoiceSNoSummary" & "_" & Guidid), DataTable)
                drSerialDelete = dtSerialDelete.Select("ICURRENT_AMD='D'")
                For inti = 0 To drSerialDelete.Length - 1
                    strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSerialDelete(inti)("HSerialID"), 1)
                    strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txStockModifications_SerialNos", 0)
                    strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel)
                Next
            End If
            'serialNo Handling Table Deletion

            strResult = dbac.fn_sp_ExecuteScalar("SP_01223_IU_StockModifications", strparam)
            intSTModificationID = Val(strResult)


            For i = 0 To Dv.Length - 1
                STRDATA = dbac.fn_concat("SMDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(i)("SMDetailID"), 1)
                'STRDATA &= strsplit(0) & "~"
                STRDATA &= dbac.fn_concat("StockModificationID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSTModificationID, 1)
                STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(i)("ItemId"), 1)
                STRDATA &= dbac.fn_concat("CurrentStock", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("CurrentStock"), 1)
                STRDATA &= dbac.fn_concat("ModifiedStock", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("Qty"), 1)
                STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("ModQty"), 1)
                STRDATA &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, IIf(Dv(i)("Rate") = "", 0, Dv(i)("Rate")), 1)
                If CDbl(Dv(i)("ModQty")) < 0 Then
                    STRDATA &= dbac.fn_concat("CostPrice", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, ds.Tables("CostRate" & CStr(i)).Rows(0)("CostPrice"), 1)
                Else
                    STRDATA &= dbac.fn_concat("CostPrice", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, "0", 1)
                End If
                STRDATA &= dbac.fn_concat("Packing", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(i)("Packing"), 0)

                'ardata.Add(STRDATA)
                'arsql.Add("SP_01224_IU_STKMODDet")
                strResult = dbac.fn_sp_ExecuteScalar("SP_01224_IU_STKMODDet", STRDATA)
                If strResult.Contains("Already Exists") Then
                    dbac.RollbackDBTransaction()
                    Return strResult
                End If
                Dim intSMDetailID As Integer
                intSMDetailID = Val(strResult)

                If drSno.Length > 0 Then
                    For intj = 0 To drSno.Length - 1
                        If drSno(intj)("SNO_Type") = 1 Then
                            If intSMDetailID = drSno(intj)("VoucherLineID") And Dv(i)("ItemId") = drSno(intj)("ItemID") Then
                                'If Dv(i)("ItemId") = drSno(intj)("ItemID") Then
                                strDetData = dbac.fn_concat("SMSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(intj)("VoucherSerialID"), 1)
                                strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSTModificationID, 1)
                                strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSMDetailID, 1)
                                strDetData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intj)("ItemID"), 1)
                                strDetData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drSno(intj)("SerialNo"), 1)
                                strDetData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("Quantity"), 1)
                                strDetData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.STOCKMODIFICATION, 1)
                                strDetData &= dbac.fn_concat("EHSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("EHSerialID"), 1)
                                strDetData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                strDetData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Val(strStockPointID), 0)

                                strResult = dbac.fn_sp_ExecuteScalar("USP_10456_IU_SMSNos_Minus", strDetData)
                                If strResult.Contains("Already Exists") Then
                                    dbac.RollbackDBTransaction()
                                    Return strResult
                                End If
                            End If
                        Else
                            If intSMDetailID = drSno(intj)("VoucherLineID") And Dv(i)("ItemId") = drSno(intj)("ItemID") Then
                                'If Dv(i)("ItemId") = drSno(intj)("ItemID") Then
                                strDetData = dbac.fn_concat("SMSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(intj)("VoucherSerialID"), 1)
                                strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSTModificationID, 1)
                                strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSMDetailID, 1)
                                strDetData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intj)("ItemID"), 1)
                                strDetData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drSno(intj)("SerialNo"), 1)
                                strDetData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("Quantity"), 1)
                                strDetData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.STOCKMODIFICATION, 1)
                                strDetData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                strDetData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Val(strStockPointID), 0)
                                strResult = dbac.fn_sp_ExecuteScalar("USP_10456_IU_SMSNos_Plus", strDetData)
                                If strResult.Contains("Already Exists") Then
                                    dbac.RollbackDBTransaction()
                                    Return strResult
                                End If
                            End If
                        End If

                    Next
                End If

            Next


            

            
            'Dim chkStockResult As String = CheckQtyBeforeInsertUpdate(strstockmodiID, strStockPointID)

            'If chkStockResult <> "" Then
            '    Return chkStockResult
            'End If


            'For inti = 0 To Dv.Length - 1
            '    If CDbl(Dv(inti)("Qty")) < CDbl(Dv(inti)("ReservedStock")) Then
            '        strResult &= dt.Rows(inti)("PartNumber") & " - Modify Qty Should be >= Reserved Stock Qty (" & Dv(inti)("ReservedStock") & ")" & Chr(13)
            '    End If
            'Next

            'If strResult <> "" Then
            '    Return strResult
            'End If


            'strResult = dbac.fn_sp_Execute(arsql, ardata)

            If Val(strResult) >= 1 Then
                dbac.CommitDBTransaction()
                sb_SessClear()
                Return strResult
            Else
                dbac.RollbackDBTransaction()
                Return "Error during Updation ..."
            End If

        Catch ex As Exception
            dbac.RollbackDBTransaction()
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return ""
    End Function
    Sub sb_SessClear()
        Try
            HttpContext.Current.Session("SessStkModID" & "_" & Guidid) = Nothing
            'HttpContext.Current.Session("StkModflag") = Nothing
            If Not (HttpContext.Current.Session("SessStkMod" & "_" & Guidid) Is Nothing) Then
                Dim dt As Data.DataTable
                dt = CType(Session("SessStkMod" & "_" & Guidid), Data.DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                HttpContext.Current.Session("SessStkMod" & "_" & Guidid) = dt
            End If

            Dim dts As New DataTable
            If Not (HttpContext.Current.Session("DT_STModificationSerialNo" & "_" & Guidid) Is Nothing) Then
                dts = CType(HttpContext.Current.Session("DT_STModificationSerialNo" & "_" & Guidid), DataTable)
                dts.Rows.Clear()
                dts.AcceptChanges()
                HttpContext.Current.Session("DT_STModificationSerialNo" & "_" & Guidid) = dts
            End If

            Dim dtSummary As New DataTable
            dtSummary = CType(HttpContext.Current.Session("DT_STModifySNoSummary" & "_" & Guidid), DataTable)
            If Not dtSummary Is Nothing Then
                dtSummary.Rows.Clear()
                dtSummary.AcceptChanges()
                HttpContext.Current.Session("DT_STModifySNoSummary" & "_" & Guidid) = dtSummary
            End If
            HttpContext.Current.Session("STModificationSummaryDelFlag" & "_" & Guidid) = Nothing
            HttpContext.Current.Session("DT_STModificationSerialNoID" & "_" & Guidid) = Nothing

        Catch ex As Exception
            Return
        End Try
    End Sub

    <WebMethod(EnableSession:=True)> _
Public Function fn_GetPartNumberList(ByVal searchtest As String) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            Dim cv As New ConvertDtToStr, ret As String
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
      Public Function fn_GetCustData(ByVal searchtest As String) As String
        Try
            Dim ds As Data.DataSet
            Dim strparam As String = ""
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            Dim cv As New ConvertDtToStr, ret As String
            strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            strparam &= dbac.fn_concat("CustomerName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0)
            astrData.Add(strparam)
            astrSql.Add("SP_01192_S_CustSearch")
            astrtblnm.Add("CustRate")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
            If Not ds Is Nothing Then
                ret = cv.ConvertDtToStr(ds.Tables("CustRate"), "Name", "CustomerID")
            End If
            Return ret

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function


    <WebMethod(EnableSession:=True)> _
      Public Function fn_GetItemRate(ByVal itemID As String, ByVal AsOnDate As String, ByVal StockQty As String, ByVal StockPointID As String) As String
        Try
            'Dim StockPointID As Integer = ConfigurationManager.AppSettings("StockPointID")
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim retstring As String = ""
            Dim strStockRate As Double = 0
            Dim strparam As String
            Dim dblSaleRate As Double = 0
            Dim dblItmdis As Double = 0
            Dim dblcdis As Double = 0
            Dim CurrentStock As Double = 0

            strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
            strparam &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, StockPointID, 1)
            strparam &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, itemID, 1)
            strparam &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, AsOnDate, 1)
            strparam &= dbac.fn_concat("StockQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, StockQty, 0)
            ds = dbac.fn_sp_DataSetTblNm("RP_10261_S_StockModRate", strparam, "StockRate")
            If Not ds Is Nothing Then
                If ds.Tables("StockRate").Rows.Count > 0 Then
                    strStockRate = RepNull(ds.Tables("StockRate").Rows(0)("Rate"))
                End If
            End If
            retstring = strStockRate
            Return retstring

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
  Public Function fn_GetItemData(ByVal itemcode As String, ByVal AsOnDate As String, ByVal StockPointID As String) As String

        Try
            'Dim StockPointID As Integer = ConfigurationManager.AppSettings("StockPointID")
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim retstring As String = ""
            Dim strItem As String = ""
            Dim ISCustomerRate As Integer
            Dim strparam As String
            Dim itemid As Integer
            Dim dsitm As New DataSet
            Dim intItemid As Integer = 0
            Dim dblrate As Double = 0
            Dim dblSaleRate As Double = 0
            Dim dblItmdis As Double = 0
            Dim dblcdis As Double = 0
            Dim struom As String
            Dim intuomid As Integer
            Dim dblUOMScale As Double
            Dim intqty As Integer
            Dim intSerialNoType As Integer
            Dim CurrentStock As Double = 0
            Dim ReservedStock As Double = 0
            Dim strSerialNoName As String = ""
            strparam = dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, itemcode, 0)
            dsitm = dbac.fn_sp_DataSetTblNm("SP_01222_S_itemDet", strparam, "ItmCode")

            If Not dsitm Is Nothing Then
                If (dsitm.Tables("ItmCode").Rows.Count > 0) Then
                    strItem = RepNull(dsitm.Tables("ItmCode").Rows(0)("ItemName"))
                    intItemid = RepNull(dsitm.Tables("ItmCode").Rows(0)("ItemID"))
                    dblUOMScale = RepNull(dsitm.Tables("ItmCode").Rows(0)("Scale"))
                    struom = RepNull(dsitm.Tables("ItmCode").Rows(0)("uomname"))
                    intuomid = RepNull(dsitm.Tables("ItmCode").Rows(0)("UOMID"))
                    intSerialNoType = RepNull(dsitm.Tables("ItmCode").Rows(0)("SerialNo_Type"))
                    strSerialNoName = RepNull(dsitm.Tables("ItmCode").Rows(0)("SerialNoName"))
                End If
            End If

            strparam = ""
            strparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            strparam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, StockPointID, 1)
            strparam &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, AsOnDate, 1)
            strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
            strparam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            strparam &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intItemid, 1)
            strparam &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
            strparam &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ModuleRights.ModuleEnumtype.STOCKMODIFICATION, 1)
            strparam &= dbac.fn_concat("Optional_Voucher", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)

            ds = dbac.fn_sp_DataSetTblNm("sp_00841_S_Stock", strparam, "CS")

            If Not ds Is Nothing Then
                If (ds.Tables("CS").Rows.Count > 0) Then
                    If Not IsDBNull(ds.Tables("CS").Rows(0)("Stock")) Then
                        If ds.Tables("CS").Rows(0)("Stock") <> 0 Then
                            CurrentStock = RepNull(ds.Tables("CS").Rows(0)("Stock"))
                        Else
                            CurrentStock = 0
                        End If
                    End If
                End If
            End If

            retstring = strItem & "^" & intItemid & "^" & CurrentStock & "^" & struom & "^" & intuomid & "^" & dblUOMScale & "^" & intSerialNoType & "^" & strSerialNoName
            Return retstring
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    
    <WebMethod(EnableSession:=True)> _
     Public Function fnGetExeData(ByVal searchtest As String) As String
        Try
            Dim ds As Data.DataSet
            Dim strData As String = ""
            Dim ret As String = ""
            strData = dbac.fn_concat("BranchID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            strData &= dbac.fn_concat("ExecutiveName ", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_01213_S_Executives", strData, "Executive")
            Dim cv As New ConvertDtToStr
            ret = cv.ConvertDtToStr(ds.Tables("Executive"), "Name", "ExecutiveID")
            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    Private Function CheckQtyBeforeInsertUpdate(ByVal intVoucherID As String, ByVal strStockPointID As String) As String
        Try
            Dim ds As New System.Data.DataSet
            Dim arData As New ArrayList
            Dim arSql As New ArrayList
            Dim arTName As New ArrayList
            Dim strparam As String = ""
            Dim strdata As String
            Dim intcnt As Integer
            Dim Dvaq() As DataRow
            Dim strMessage As String = ""
            Dvaq = dbac.fn_UpdateDetail_Dt_NDX(dt)
            'Stock  Checking for Items in Interface in Update Mode
            For intcnt = 0 To Dvaq.Length - 1
                strdata = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                strdata &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 1)
                strdata &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                strdata &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                strdata &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                strdata &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intcnt)("ItemId"), 1)
                strdata &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intVoucherID, 1)
                strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.STOCKMODIFICATION, 1)
                strparam &= dbac.fn_concat("Optional_Voucher", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)
                arData.Add(strdata)
                arSql.Add("sp_00841_S_Stock")
                arTName.Add("stock" & CStr(intcnt))
            Next
            For intcnt = 0 To Dvaq.Length - 1
                strdata = dbac.fn_concat("StockmodificationID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intVoucherID, 1)
                strdata &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intcnt)("ItemID"), 0)
                arData.Add(strdata)
                arSql.Add("sp_01230_s_CheckStockQty")
                arTName.Add("chkQty" & CStr(intcnt))
            Next

            ds = dbac.fn_sp_DataSetTblNm(arSql, arData, arTName)

            If Not ds Is Nothing Then
                For intcnt = 0 To Dvaq.Length - 1
                    If ds.Tables("stock" & CStr(intcnt)).Rows.Count > 0 Then
                        If ds.Tables("stock" & CStr(intcnt)).Rows(0)("stock") <= 0 Then
                            If ds.Tables("chkQty" & CStr(intcnt)).Rows.Count > 0 Then
                                If CDbl(Dvaq(intcnt)("Qty")) < Math.Abs(CDbl(ds.Tables("stock" & CStr(intcnt)).Rows(0)("stock"))) Then
                                    strMessage &= Dvaq(intcnt)("PartNumber") & " should be >= " & Math.Abs(CDbl(ds.Tables("stock" & CStr(intcnt)).Rows(0)("stock"))) & Chr(13)
                                End If
                            End If
                        End If
                    End If
                Next
            End If
            Return strMessage
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    Private Function OverAllQtyCheckBeforeInsertUpdate(ByVal intVoucherID As String, ByVal strStockPointID As String, ByVal strAsOnDate As String) As String
        Try
            Dim ds As New System.Data.DataSet
            Dim arData As New ArrayList
            Dim arSql As New ArrayList
            Dim arTName As New ArrayList
            Dim strparam As String = ""
            Dim strdata As String
            Dim intcnt As Integer
            Dim Dvaq() As DataRow
            Dim strMessage As String = ""
            Dvaq = dbac.fn_UpdateDetail_Dt_NDX(dt)

            For intcnt = 0 To Dvaq.Length - 1
                strdata = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                strdata &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 1)
                strdata &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, strAsOnDate, 1)
                strdata &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                strdata &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                strdata &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intcnt)("ItemId"), 1)
                strdata &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intVoucherID, 1)
                strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.STOCKMODIFICATION, 0)
                arData.Add(strdata)
                arSql.Add("sp_00841_S_Stock")
                arTName.Add("AsOnstock" & CStr(intcnt))
            Next

            For intcnt = 0 To Dvaq.Length - 1
                strdata = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                strdata &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 1)
                strdata &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                strdata &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                strdata &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                strdata &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intcnt)("ItemId"), 1)
                strdata &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intVoucherID, 1)
                strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.STOCKMODIFICATION, 1)
                strdata &= dbac.fn_concat("Optional_Voucher", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)
                arData.Add(strdata)
                arSql.Add("sp_00841_S_Stock")
                arTName.Add("OverAllstock" & CStr(intcnt))
            Next

            ds = dbac.fn_sp_DataSetTblNm(arSql, arData, arTName)

            If Not ds Is Nothing Then
                For intcnt = 0 To Dvaq.Length - 1
                    If CDbl(Dvaq(intcnt)("ModQty")) < 0 Then
                        If ds.Tables("AsOnstock" & CStr(intcnt)).Rows.Count > 0 Then
                            If CDbl(Dvaq(intcnt)("Qty")) > CDbl(ds.Tables("AsOnstock" & CStr(intcnt)).Rows(0)("Stock")) Then
                                strMessage &= Dvaq(intcnt)("PartNumber") & " - No Stock Available as on " & strAsOnDate & "(Overall Stock = " & ds.Tables("AsOnstock" & CStr(intcnt)).Rows(0)("Stock") & ")" & Chr(13)
                            End If
                        Else
                            strMessage &= Dvaq(intcnt)("PartNumber") & " - No Stock Available as on " & strAsOnDate & Chr(13)
                        End If
                    End If
                Next

                If strMessage <> "" Then
                    Return strMessage
                End If

                For intcnt = 0 To Dvaq.Length - 1
                    If CDbl(Dvaq(intcnt)("ModQty")) < 0 Then
                        If ds.Tables("OverAllstock" & CStr(intcnt)).Rows.Count > 0 Then
                            If CDbl(Dvaq(intcnt)("Qty")) >= CDbl(ds.Tables("OverAllstock" & CStr(intcnt)).Rows(0)("Stock")) Then
                                strMessage &= Dvaq(intcnt)("PartNumber") & " - No Stock Available as on " & strAsOnDate & "(Overall Stock = " & ds.Tables("OverAllstock" & CStr(intcnt)).Rows(0)("Stock") & ")" & Chr(13)
                            End If
                        Else
                            strMessage &= Dvaq(intcnt)("PartNumber") & " - No Stock Available as on " & strAsOnDate & Chr(13)
                        End If
                    End If
                Next

                If strMessage <> "" Then
                    Return strMessage
                End If

            End If


            'For intcnt = 0 To Dvaq.Length - 1
            '    strdata = dbac.fn_concat("StockmodificationID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intVoucherID, 1)
            '    strdata &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intcnt)("ItemID"), 0)
            '    arData.Add(strdata)
            '    arSql.Add("sp_01230_s_CheckStockQty")
            '    arTName.Add("chkQty" & CStr(intcnt))
            'Next

           
            'If Not ds Is Nothing Then
            '    For intcnt = 0 To Dvaq.Length - 1
            '        If ds.Tables("stock" & CStr(intcnt)).Rows.Count > 0 Then
            '            If ds.Tables("stock" & CStr(intcnt)).Rows(0)("stock") <= 0 Then
            '                If ds.Tables("chkQty" & CStr(intcnt)).Rows.Count > 0 Then
            '                    If CDbl(Dvaq(intcnt)("Qty")) < Math.Abs(CDbl(ds.Tables("stock" & CStr(intcnt)).Rows(0)("stock"))) Then
            '                        strMessage &= Dvaq(intcnt)("PartNumber") & " should be >= " & Math.Abs(CDbl(ds.Tables("stock" & CStr(intcnt)).Rows(0)("stock"))) & Chr(13)
            '                    End If
            '                End If
            '            End If
            '        End If
            '    Next
            'End If
            Return strMessage
        Catch ex As Exception
            Return ex.Message
        End Try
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

        dt = CType(HttpContext.Current.Session("SessStkMod" & "_" & Guidid), DataTable)
        drRow = dbac.fn_UpdateDetail_Dt_DX(dt)
        If drRow.Length > 0 Then
            For intI As Integer = 0 To drRow.Length - 1
                strParams = dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strAsOnDate, 1)
                strParams &= dbac.fn_concat("FYear ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
                strParams &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drRow(intI)("ItemID"), 1)
                strParams &= dbac.fn_concat("skipROL", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1) 'skipROL = 1 -->Not To consider Re OrderLevel
                strParams &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                strParams &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.STOCKMODIFICATION, 0)

                arData.Add(strParams)
                arSQL.Add("SP_OL_00002_S_CheckStockAvail")
                arTblNm.Add("Stock" & CStr(intI))
            Next
            dsStock = dbac.fn_sp_DataSetTblNm(arSQL, arData, arTblNm)

            If Not dsStock Is Nothing Then
                If Val(strVoucherID) > 0 Then
                    For intLoop As Integer = 0 To drRow.Length - 1
                        If dsStock.Tables("Stock" & CStr(intLoop)).Rows.Count > 0 Then
                            If CDbl(drRow(intLoop)("Qty")) > CDbl(dsStock.Tables("Stock" & CStr(intLoop)).Rows(0)("Stock")) Then
                                strErrMsg &= "PartNumber - " & drRow(intLoop)("PartNumber") & " - Qty Should be < =" & dsStock.Tables("Stock" & CStr(intLoop)).Rows(0)("Stock") & "(Current Stock)" & Chr(13)
                            End If
                        Else
                            strErrMsg &= "No Stock Available \n"
                        End If
                    Next
                Else
                    For intLoop As Integer = 0 To drRow.Length - 1
                        If dsStock.Tables("Stock" & CStr(intLoop)).Rows.Count > 0 Then
                            If CDbl(drRow(intLoop)("Qty")) < 0 Then
                                If CDbl(drRow(intLoop)("Qty")) > CDbl(dsStock.Tables("Stock" & CStr(intLoop)).Rows(0)("Stock")) Then
                                    strErrMsg &= "PartNumber - " & drRow(intLoop)("PartNumber") & " - Qty Should be < =" & dsStock.Tables("Stock" & CStr(intLoop)).Rows(0)("Stock") & "(Current Stock)" & Chr(13)
                                End If
                            End If
                        Else
                            strErrMsg &= "No Stock Available \n"
                        End If
                    Next
                End If
            End If
        End If
        Return strErrMsg
    End Function
    <WebMethod(EnableSession:=True)> _
     Public Function sb_GetSerialNoDatawithRights(ByVal searchtest As String, ByVal intSerialNoItemID As Integer, ByVal intSerialNoItemType As Integer, ByVal intStockPointID As Integer, ByVal blnShowAllitemRights As Boolean, ByVal intSaleOrderid As Integer) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        Dim strParam As String = ""
        Dim intShowAllitemRights As Integer

        If blnShowAllitemRights = True Then
            intShowAllitemRights = 1
        Else
            intShowAllitemRights = 0
        End If

        strParam = dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
        strParam &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intSerialNoItemID, 1)
        strParam &= dbac.fn_concat("SerialNo_Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intSerialNoItemType, 1)
        strParam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
        strParam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intStockPointID, 1)
        strParam &= dbac.fn_concat("ShowAllitemRights", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intShowAllitemRights, 0)
        'strParam &= dbac.fn_concat("SaleOrderid", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSaleOrderid, 0)
        astrData.Add(strParam)
        astrSql.Add("USP_10455_S_SMSerialNoList")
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

            Dim dtStkMod As DataTable
            dtStkMod = CType(HttpContext.Current.Session("SessStkMod" & "_" & Guidid), DataTable)
            Dim dtSerialnoSummary As DataTable = CType(HttpContext.Current.Session("DT_STModifySNoSummary" & "_" & Guidid), System.Data.DataTable)
            'SerialNoType
            Dim drStkMod() As DataRow
            drStkMod = dtStkMod.Select("SerialNoType <>" & 0 & " AND ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
            For intIndexi = 0 To drStkMod.Length - 1
                For intIndexj = 0 To dtSerialnoSummary.Rows.Count - 1
                    If CInt(drStkMod(intIndexi)("ItemId")) = CInt(dtSerialnoSummary.Rows(intIndexj)("ItemId")) Then
                        bolSer = True
                        Exit For
                    End If
                Next
                If bolSer = False Then
                    strErrMsg &= "This " & drStkMod(intIndexi)("partNumber") & " Should be Serial No " & Chr(13)
                End If
                bolSer = False
            Next

            ''''''''''''Sathish
            Dim drStM() As DataRow
            drStM = dtStkMod.Select("ICURRENT_AMD <>'N' AND ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
            If drStM.Length > 0 Then
                For intIndexi = 0 To drStM.Length - 1
                    If CDbl(drStM(intIndexi)("ModQty")) > 0 Then
                        Dim dsSerial As New DataSet
                        Dim intiS As Integer

                        strData = dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drStM(intIndexi)("ItemId"), 0)
                        dsSerial = dbac.fn_sp_DataSetTblNm("SP_02509_S_SNoValidate", strData, "SerialNo")
                        If Not dsSerial Is Nothing Then
                            Dim dtSerial As New DataTable
                            dtSerial = dsSerial.Tables("SerialNo")
                            If Not dtSerial Is Nothing Then
                                If dtSerial.Rows.Count > 0 Then
                                    Dim drStMSer() As DataRow
                                    drStMSer = dtSerialnoSummary.Select("SNO_Type <> '1' AND ICURRENT_AMD <>'N' AND ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X' AND ItemId = " & drStM(intIndexi)("ItemId"))
                                    If drStMSer.Length > 0 Then
                                        For intiS = 0 To drStMSer.Length - 1
                                            Dim drchkDup() As DataRow
                                            drchkDup = dtSerial.Select("ItemId = '" & CInt(drStMSer(intiS)("ItemId")) & "' AND SerialNo = '" & drStMSer(intiS)("SerialNo") & "' AND VoucherLineID <> " & CInt(drStMSer(intiS)("VoucherLineID")))
                                            If drchkDup.Length > 0 Then
                                                strErrMsg &= "This " & drStM(intIndexi)("partNumber") & " - " & drStMSer(intiS)("SerialNo") & " Serial No Already Exist " & Chr(13)
                                            End If
                                            'For intIndexj = 0 To dsSerial.Tables("SerialNo").Rows.Count - 1
                                            '    If CInt(drStMSer(intiS)("ItemId")) = CInt(dsSerial.Tables("SerialNo").Rows(intIndexj)("ItemId")) And drStMSer(intiS)("SerialNo") = dsSerial.Tables("SerialNo").Rows(intIndexj)("SerialNo") And CInt(drStMSer(intiS)("VoucherLineID")) <> CInt(dsSerial.Tables("SerialNo").Rows(intIndexj)("VoucherLineID")) Then
                                            '        strErrMsg &= "This " & drStM(intIndexi)("partNumber") & " - " & drStMSer(intiS)("SerialNo") & " Serial No Already Exist " & Chr(13)
                                            '    End If
                                            'Next
                                        Next
                                    End If
                                End If
                            End If
                        End If
                    End If
                Next
            End If

            If strErrMsg <> "" Then
                Return strErrMsg
            Else
                Return ""
            End If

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
End Class
