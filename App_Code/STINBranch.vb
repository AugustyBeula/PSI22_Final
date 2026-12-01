Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class STINBranch
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    Dim dbac As New DBAccess.DBAccess()
    Dim strerrmsg As String
    Dim ds As New DataSet
    Dim arDr() As Data.DataRow
    Dim strRetval1 As String = ""
    Dim intj As Integer
    Dim arCdata As New ArrayList
    Dim arCsql As New ArrayList
    Dim arCTName As New ArrayList
    Dim intIndex As Integer
    Dim dsStock As New DataSet
    Dim dsCostPrice As New DataSet
    Dim lngSearchList As New SearchList
    Dim Guidid As String = ""


    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Try

            If strparam = "" Then
                Return ""
            End If

            Dim dt As System.Data.DataTable
            Dim STRDATA As String, ardata As New ArrayList
            Dim arsql As New ArrayList
            Dim stock() As String
            Dim totalqty As Decimal = 0
            Dim totalamt As Decimal = 0
            Dim strResult As String
            Dim intStockInBID As Integer
            Dim strStockInBNoID As String
            Dim strDetData As String = ""
            Dim strErrMsgSerialNo As String = ""
            Dim hidBOdate As Date
            Dim qtysplit() As String = strparam.Split("^")
            strparam = qtysplit(0)
            Guidid = qtysplit(1)

            Dim astrAgainst() As String = strparam.Split("~")
            Dim astrpodate() As String = astrAgainst(3).Split("$")
            hidBOdate = CDate(astrpodate(2))

            Dim strStockPointID As String = dbac.fn_StrRetVal(strparam, "StockPointID")

            'SerialNo DataTable
            Dim dtSnoSummary As DataTable = CType(HttpContext.Current.Session("DT_StockInBranchSNoSummary" & "_" & Guidid), DataTable)
            Dim drSno() As DataRow
            If Not dtSnoSummary Is Nothing Then
                drSno = dbac.fn_UpdateDetail_Dt_DX(dtSnoSummary)
                strErrMsgSerialNo = fnSerialNoHandling()

                If strErrMsgSerialNo <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.STOCKINBRANCH, "", "", 1, strErrMsgSerialNo)
                    Return strErrMsgSerialNo
                End If
            End If

            If (Not HttpContext.Current.Session("SessSTB" & "_" & Guidid) Is Nothing) Then

                dt = CType(HttpContext.Current.Session("SessSTB" & "_" & Guidid), System.Data.DataTable)
                Dim i, j As Integer

                Dim SPID = Split(strparam, "~")
                STRDATA = SPID(5)
                stock = Split(STRDATA, "$")


                Dim dvCostPrice() As DataRow
                dvCostPrice = dbac.fn_UpdateDetail_Dt_DX(dt)
                'Nathan 30-May-2009
                ''For intIndex = 0 To dvCostPrice.Length - 1
                ''    STRDATA = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("branchid"), 1)
                ''    STRDATA &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strStockPointID, 1)
                ''    STRDATA &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                ''    STRDATA &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("FinYear"), 1)
                ''    STRDATA &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                ''    STRDATA &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvCostPrice(intIndex)("ItemID"), 0)
                ''    'STRDATA &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, voucherID(2), 1)
                ''    'STRDATA &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.QUOTATION, 0)
                ''    arCdata.Add(STRDATA)
                ''    arCsql.Add("sp_00841_S_Stock")
                ''    arCTName.Add("stock" & CStr(intIndex))
                ''Next

                ''dsStock = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)

                ''For intIndex = 0 To dvCostPrice.Length - 1
                ''    STRDATA = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
                ''    STRDATA &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 1)
                ''    STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvCostPrice(intIndex)("ItemId"), 1)
                ''    STRDATA &= dbac.fn_concat("SalQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dvCostPrice(intIndex)("Qty"), 1)
                ''    If dsStock.Tables("stock" & CStr(intIndex)).Rows.Count > 0 Then
                ''        STRDATA &= dbac.fn_concat("StockQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dsStock.Tables("stock" & CStr(intIndex)).Rows(0)("Stock"), 0)
                ''    Else
                ''        STRDATA &= dbac.fn_concat("StockQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 0)
                ''    End If

                ''    arCdata.Add(STRDATA)
                ''    arCsql.Add("SP_10262_S_CostPriceValue")
                ''    arCTName.Add("CostRate" & CStr(intIndex))
                ''Next
                ''dsCostPrice = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)

                'Nathan 30-May-2009


                For j = 0 To dt.Rows.Count - 1
                    totalqty += dt.Rows(j)("Qty")
                    totalamt += dt.Rows(j)("Qty") * dt.Rows(j)("CostPrice")
                    'totalamt += dt.Rows(j)("Qty") * dsCostPrice.Tables("CostRate" & CStr(j)).Rows(0)("CostPrice")

                Next

                'If (Not HttpContext.Current.Session("SessSTB") Is Nothing) Then
                '    dt = CType(HttpContext.Current.Session("SessSTB"), System.Data.DataTable)
                '    If dt.Rows.Count > 0 Then
                '        arDr = dbac.fn_UpdateDetail_Dt_DX(dt)
                '        For intj = 0 To arDr.Length - 1
                '            If CInt(arDr(intj)("Rate")) <= 0 Then
                '                strRetval1 &= "Rate Should be Greater than Zero for Item " & arDr(intj)("Partnumber") & Chr(13)
                '            End If
                '        Next
                '        If strRetval1 <> "" Then
                '            Return strRetval1
                '        End If
                '    End If
                'End If



                ''  check(stockQty)
                ''Dim strparam2 As String = ""
                ''For i = 0 To dt.Rows.Count - 1
                ''    strparam2 = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                ''    strparam2 &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, stock(2), 1)
                ''    strparam2 &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDt(Session("timeoffset")), 1)
                ''    strparam2 &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                ''    strparam2 &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                ''    strparam2 &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("ItemId"), 0)
                ''    ds = dbac.fn_sp_DataSetTblNm("sp_S_stock", strparam2, "Stock")

                ''    If Not IsDBNull(dt.Rows(i)("AllowDeletion")) Then
                ''        If dt.Rows(i)("AllowDeletion") = 0 Then
                ''            If CDbl(ds.Tables("Stock").Rows(0)("Stock")) < CDbl(dt.Rows(i)("Qty")) Then
                ''                strerrmsg &= "No Stock for this Item " & dt.Rows(i)("Item")
                ''            End If
                ''        End If
                ''    End If

                ''Next
                ''If (strerrmsg.Length > 0) Then
                ''    strerrmsg = strerrmsg.Substring(0, strerrmsg.Length - 1)
                ''    Return strerrmsg
                ''End If
                ''  check(stockQty)

                ' strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))
                strparam = strparam.Replace("EID", 1)
                strparam = strparam.Replace("totalQty", totalqty)
                strparam = strparam.Replace("totalAmt", totalamt)

                strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))
                strparam = strparam.Replace("CDATE", HttpContext.Current.Session("offset"))

                'ardata.Add(strparam)
                'arsql.Add("SP_00876_IU_tmStockIn_Branches")

                Dim ChkResult As String = CheckQtyBeforeInsertUpdate("0", stock(2), stock(2), "I", hidBOdate)
                If ChkResult <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.STOCKINBRANCH, "", "", 1, ChkResult)
                    Return ChkResult
                End If

                dbac.OpenDatabase()
                dbac.BeginDBTransaction()

                strResult = dbac.fn_sp_ExecuteScalar("SP_00876_IU_tmStockIn_Branches", strparam)
                intStockInBID = Val(strResult)
                strStockInBNoID = strResult

                ' Dim i As Int16
                Dim Dv As New Data.DataView
                '  Dv = dbac.fn_UpdateDetail(dt)
                '  Dv.RowFilter = "ICURRENT_AMD<>'D'"
                Dim strID As String, strDetID As String

                For i = 0 To dt.Rows.Count - 1

                    strDetID = dt.Rows(i)("StockOutBDetailID")

                    STRDATA = dbac.fn_concat("StockInBID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intStockInBID, 1)
                    STRDATA &= dbac.fn_concat("StockInBDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                    STRDATA &= dbac.fn_concat("StockOutBDetailId", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(i)("StockOutBDetailID"), 1)
                    STRDATA &= dbac.fn_concat("StockOutBId", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(i)("StockOutBID"), 1)
                    STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("ItemId"), 1)
                    STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(i)("Qty"), 1)
                    STRDATA &= dbac.fn_concat("CostPrice", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(i)("CostPrice"), 1)
                    STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(i)("Qty") * dt.Rows(i)("CostPrice"), 0)

                    'ardata.Add(STRDATA)
                    'arsql.Add("SP_00877_IU_txStockIn_Branches")

                    strResult = dbac.fn_sp_ExecuteScalar("SP_00877_IU_txStockIn_Branches", STRDATA)
                    Dim intStockInBDetailID As Integer
                    intStockInBDetailID = Val(strResult)

                    strDetData = ""
                    If Not dtSnoSummary Is Nothing Then
                        If drSno.Length > 0 Then
                            For intj = 0 To drSno.Length - 1
                                If strDetID = drSno(intj)("VoucherDetailID") And dt.Rows(i)("ItemId") = drSno(intj)("ItemID") Then
                                    strDetData = dbac.fn_concat("PIssueSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                                    strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intStockInBID, 1)
                                    strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intStockInBDetailID, 1)
                                    strDetData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intj)("ItemID"), 1)
                                    strDetData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drSno(intj)("SerialNo"), 1)
                                    strDetData &= dbac.fn_concat("VoucherQuantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("Quantity"), 1)
                                    strDetData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.STOCKINBRANCH, 1)
                                    strDetData &= dbac.fn_concat("ExistHSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intj)("EHSerialID"), 1)
                                    strDetData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                    strDetData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 0)

                                    strResult = dbac.fn_sp_ExecuteScalar("USP_00877_IU__StockIn_Branches_SerialNos", strDetData)

                                End If
                            Next
                        End If
                    End If
                Next
            End If

            Dim strretval As String = ""
            If totalqty <= 0 Then
                strretval = "Caution: It seems you have double clicked, here after kindly click once."
            End If
            If strretval <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.STOCKINBRANCH, "", "", 1, strretval)
                Return strretval
            End If



            'FA_Voucher
            STRDATA = dbac.fn_concat("StockInBID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intStockInBID, 0)
            'ardata.Add(STRDATA)
            'arsql.Add("SP_01409_RaiseFA_StockInBranch")
            dbac.fn_sp_ExecuteScalar("SP_01409_RaiseFA_StockInBranch", STRDATA)

            ''strretval = dbac.fn_InsMasDet_RetAutos(arsql, ardata)
            'If (strretval.Trim = "1") Then
            '    sb_SessClear()
            'End If
            If strStockInBNoID.IndexOf(":") >= 1 Then
                Dim strTraIDNOSplit() As String = strStockInBNoID.Split(":")
                dbac.CommitDBTransaction()
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.STOCKINBRANCH, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
                sb_SessClear()
            End If

            Return strStockInBNoID

        Catch ex As Exception
            dbac.RollbackDBTransaction()
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Guidid = strparam


        Dim dt As System.Data.DataTable
        dt = CType(HttpContext.Current.Session("SessSTB" & "_" & Guidid), System.Data.DataTable)
        dt.Rows.Clear()
        dt.AcceptChanges()
        HttpContext.Current.Session("SessSTB" & "_" & Guidid) = dt
        Return "1"
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Try

            Dim strReturn As String
            Dim strTraNo() As String = strparam.Split("^")
            Dim strParam1 As String
            strParam1 = strTraNo(0)
            Guidid = strTraNo(2)
            Dim strparamdel As String
            Dim strVoucherID As String = dbac.fn_StrRetVal(strParam1, "StockInBID")
            Dim strNewStockPointID As String = dbac.fn_StrRetVal(strParam1, "StockPointID")
            Dim strOldStockPointID As String = dbac.fn_StrRetVal(strParam1, "OldStockPointID")
            Dim strDate As String = dbac.fn_StrRetVal(strParam1, "Date")
            Dim inti As Integer
            Dim strData As String = ""
            Dim strResult As String

            dbac.OpenDatabase()
            dbac.BeginDBTransaction()

            If Not HttpContext.Current.Session("DT_StockInBranchSNoSummary" & "_" & Guidid) Is Nothing Then

                Dim drSerialDelete() As DataRow
                Dim dtSerialDelete As DataTable = CType(HttpContext.Current.Session("DT_StockInBranchSNoSummary" & "_" & Guidid), DataTable)
                drSerialDelete = dtSerialDelete.Select("ICURRENT_AMD='D'")
                ''For inti = 0 To drSerialDelete.Length - 1
                If Not dtSerialDelete Is Nothing Then
                    If dtSerialDelete.Rows.Count > 0 Then
                        For inti = 0 To dtSerialDelete.Rows.Count - 1
                            strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtSerialDelete.Rows(inti)("HSerialID"), 1)
                            strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txStockIn_Branches_SerialNos", 0)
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

            strData = dbac.fn_concat("StockInBID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 0)
            'strReturn = (dbac.fn_sp_Execute("SP_00860_SPdelete", strData))
            strReturn = (dbac.fn_sp_Execute("SP_00860_SPdelete", strData))
            If strReturn <> "-1" And strReturn = "1" Then
                dbac.CommitDBTransaction()
                Dim strTraID As String = dbac.fn_StrRetVal(strParam1, "StockInBID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.STOCKINBRANCH, strTraID, strTraNo(1), 3)
            End If

            Return strReturn
        Catch ex As Exception
            dbac.RollbackDBTransaction()
            Dim strTraNo() As String = strparam.Split("^")
            strparam = strTraNo(0)
            Dim strTraID As String = dbac.fn_StrRetVal(strparam, "StockInBID")
            'Return "-1"
            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.STOCKINBRANCH, strTraID, strTraNo(1), 3, ex.Message)
            Return ex.Message

        End Try
        Return ""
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
            Dim stock() As String
            Dim strDetID As String
            Dim j, i As Integer
            Dim totalqty As Double = 0
            Dim totalamt As Double = 0
            Dim ds As New DataSet
            Dim strResult As String
            Dim strDataOldSP() As String = Split(strparam, "#")
            Dim qty() As String = strDataOldSP(2).Split("^")
            Guidid = qty(1)
            Dim intStockInBID As Integer
            Dim strStockInBNoID As String
            Dim strDetData As String = ""
            Dim strErrMsgSerialNo As String = ""
            Dim hidBOdate As Date
            Dim astrAgainst() As String = strparam.Split("~")
            Dim astrpodate() As String = astrAgainst(3).Split("$")
            hidBOdate = CDate(astrpodate(2))



            Dim SPID = Split(strDataOldSP(0), "~")


            'Dim SPID = Split(strparam, "~")
            STRDATA = SPID(5)
            stock = Split(STRDATA, "$")
            Dim strVoucherID As String = dbac.fn_StrRetVal(strparam, "StockInBID")
            Dim strStockPointID As String = dbac.fn_StrRetVal(strparam, "StockPointID")

            dt = CType(HttpContext.Current.Session("SessSTB" & "_" & Guidid), System.Data.DataTable)

            'SerialNo DataTable
            Dim drSno() As DataRow
            Dim dtSnoSummary As DataTable = CType(HttpContext.Current.Session("DT_StockInBranchSNoSummary" & "_" & Guidid), DataTable)
            If Not dtSnoSummary Is Nothing Then
                drSno = dbac.fn_UpdateDetail_Dt_NDX(dtSnoSummary)
                strErrMsgSerialNo = fnSerialNoHandling()
                If strErrMsgSerialNo <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.STOCKINBRANCH, strVoucherID, strDataOldSP(2), 2, strErrMsgSerialNo)
                    Return strErrMsgSerialNo
                End If
            End If

            Dim dvCostPrice() As DataRow
            dvCostPrice = dbac.fn_UpdateDetail_Dt_DX(dt)
            'Nathan 30-May-2009
            ''For intIndex = 0 To dvCostPrice.Length - 1
            ''    STRDATA = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("branchid"), 1)
            ''    STRDATA &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strStockPointID, 1)
            ''    STRDATA &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
            ''    STRDATA &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("FinYear"), 1)
            ''    STRDATA &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            ''    STRDATA &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvCostPrice(intIndex)("ItemID"), 0)
            ''    'STRDATA &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, voucherID(2), 1)
            ''    'STRDATA &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.QUOTATION, 0)
            ''    arCdata.Add(STRDATA)
            ''    arCsql.Add("sp_00841_S_Stock")
            ''    arCTName.Add("stock" & CStr(intIndex))
            ''Next

            ''dsStock = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)

            ''For intIndex = 0 To dvCostPrice.Length - 1
            ''    STRDATA = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
            ''    STRDATA &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 1)
            ''    STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvCostPrice(intIndex)("ItemId"), 1)
            ''    STRDATA &= dbac.fn_concat("SalQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dvCostPrice(intIndex)("Qty"), 1)
            ''    If dsStock.Tables("stock" & CStr(intIndex)).Rows.Count > 0 Then
            ''        STRDATA &= dbac.fn_concat("StockQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dsStock.Tables("stock" & CStr(intIndex)).Rows(0)("Stock"), 0)
            ''    Else
            ''        STRDATA &= dbac.fn_concat("StockQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 0)
            ''    End If

            ''    arCdata.Add(STRDATA)
            ''    arCsql.Add("SP_10262_S_CostPriceValue")
            ''    arCTName.Add("CostRate" & CStr(intIndex))
            ''Next
            ''dsCostPrice = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)
            'Nathan 30-May-2009


            For j = 0 To dt.Rows.Count - 1
                totalqty += dt.Rows(j)("Qty")
                totalamt += dt.Rows(j)("Qty") * dt.Rows(j)("CostPrice")
                'totalamt += dt.Rows(j)("Qty") * dsCostPrice.Tables("CostRate" & CStr(j)).Rows(0)("CostPrice")

            Next


            'If (Not HttpContext.Current.Session("SessSTB") Is Nothing) Then
            '    dt = CType(HttpContext.Current.Session("SessSTB"), System.Data.DataTable)
            '    If dt.Rows.Count > 0 Then
            '        arDr = dbac.fn_UpdateDetail_Dt_DX(dt)
            '        For intj = 0 To arDr.Length - 1
            '            If CInt(arDr(intj)("Rate")) <= 0 Then
            '                strRetval1 &= "Rate Should be Greater than Zero for Item " & arDr(intj)("Partnumber") & Chr(13)
            '            End If
            '        Next
            '        If strRetval1 <> "" Then
            '            Return strRetval1
            '        End If
            '    End If
            'End If



            'check stockQty
            ''Dim strparam2 As String = ""
            ''For i = 0 To dt.Rows.Count - 1
            ''    strparam2 = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            ''    strparam2 &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, stock(2), 1)
            ''    strparam2 &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDt(Session("timeoffset")), 1)
            ''    strparam2 &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
            ''    strparam2 &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            ''    strparam2 &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("ItemId"), 0)
            ''    ds = dbac.fn_sp_DataSetTblNm("sp_S_stock", strparam2, "Stock")

            ''    If Not IsDBNull(dt.Rows(i)("AllowDeletion")) Then
            ''        If dt.Rows(i)("AllowDeletion") = 0 Then
            ''            If CDbl(ds.Tables("Stock").Rows(0)("Stock")) < CDbl(dt.Rows(i)("Qty")) Then
            ''                strerrmsg &= "No Stock for this Item " & dt.Rows(i)("Item")
            ''            End If
            ''        End If
            ''    End If

            ''Next
            ''If (strerrmsg.Length > 0) Then
            ''    strerrmsg = strerrmsg.Substring(0, strerrmsg.Length - 1)
            ''    Return strerrmsg
            ''End If
            'check stockQty


            Dim strINStockPointID As String = dbac.fn_StrRetVal(strparam, "StockPointID")
            Dim strDate As String = dbac.fn_StrRetVal(strparam, "Date")

            'Govind 03-Jan-2011
            If HttpContext.Current.Session("IsOnlineSales") = 1 And Val(strVoucherID) > 0 Then
                Dim strRtn As String = fnNegativeStock_WithOLSOPendingQty(dbac.fn_LocalDt(HttpContext.Current.Session("offset")), Val(strVoucherID))
                If strRtn <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.STOCKINBRANCH, strVoucherID, strDataOldSP(2), 2, strRtn)
                    Return strRtn
                End If
            End If

            Dim strSPBINID() As String = Split(SPID(0), "$")

            Dim ChkResult As String = CheckQtyBeforeInsertUpdate(strSPBINID(2), stock(2), strDataOldSP(1), "U", hidBOdate)
            If ChkResult <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.STOCKINBRANCH, strVoucherID, strDataOldSP(2), 2, ChkResult)
                Return ChkResult
            End If

            ' ''Qty does not change, so this validation not required
            ' ''Dim ChkStockResult As String = CheckQtyVeStockChecking(strVoucherID, strINStockPointID, strDate)
            ' ''If ChkStockResult <> "" Then
            ' ''    Return ChkStockResult
            ' ''End If


            dbac.OpenDatabase()
            dbac.BeginDBTransaction()

            Dim strparamdel As String
            Dim str
            strparamdel = CType(HttpContext.Current.Session("SessSTBID" & "_" & Guidid), String)

            If (Not HttpContext.Current.Session("SessSTBID" & "_" & Guidid) Is Nothing) Then
                strparamdel = CType(HttpContext.Current.Session("SessSTBID" & "_" & Guidid), String)
                If strparamdel.Trim <> "" Then
                    str = strparamdel.Split(",")
                    For i = 0 To UBound(str)
                        strparamdel = dbac.fn_concat("StockInBDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, str(i), 0)
                        'ardata.Add(strparamdel)
                        'arsql.Add("SP_00878_D_StockIn_Branches")
                        dbac.fn_sp_ExecuteScalar("SP_00878_D_StockIn_Branches", strparamdel)
                    Next
                End If
            End If

            'updatedelete

            'Dim POID = Split(strparam, "~")
            'STRDATA = POID(0)
            'STRDATA &= "~"


            strDataOldSP(0) = strDataOldSP(0).Replace("EID", HttpContext.Current.Session("empid"))
            strDataOldSP(0) = strDataOldSP(0).Replace("BID", HttpContext.Current.Session("BranchID"))
            strDataOldSP(0) = strDataOldSP(0).Replace("CDATE", dbac.fn_LocalDt(HttpContext.Current.Session("offset")))
            strDataOldSP(0) = strDataOldSP(0).Replace("totalQty", totalqty)

            strDataOldSP(0) = strDataOldSP(0).Replace("totalAmt", totalamt)

            'ardata.Add(strDataOldSP(0))
            'arsql.Add("SP_00876_IU_tmStockIn_Branches")
            strResult = dbac.fn_sp_ExecuteScalar("SP_00876_IU_tmStockIn_Branches", strDataOldSP(0))
            intStockInBID = Val(strResult)

            For i = 0 To dt.Rows.Count - 1
                'STRDATA = SPID(0)
                'STRDATA &= "~"
                strDetID = dt.Rows(i)("StockInBID")

                STRDATA = dbac.fn_concat("StockInSPID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intStockInBID, 1)
                STRDATA &= dbac.fn_concat("StockInBDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(i)("StockInBID"), 1)
                STRDATA &= dbac.fn_concat("StockOutBDetailId", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(i)("StockOutBDetailID"), 1)
                STRDATA &= dbac.fn_concat("StockOutBId", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(i)("StockOutBID"), 1)
                STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("ItemId"), 1)
                STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("Qty"), 1)
                STRDATA &= dbac.fn_concat("CostPrice", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(i)("CostPrice"), 1)
                STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(i)("Qty") * dt.Rows(i)("CostPrice"), 0)

                'ardata.Add(STRDATA)
                'arsql.Add("SP_00877_IU_txStockIn_Branches")
                strResult = dbac.fn_sp_ExecuteScalar("SP_00877_IU_txStockIn_Branches", STRDATA)
                Dim intStockInBDetailID As Integer
                intStockInBDetailID = Val(strResult)

                strDetData = ""
                If Not dtSnoSummary Is Nothing Then
                    If drSno.Length > 0 Then
                        For intj = 0 To drSno.Length - 1

                            If strDetID = drSno(intj)("VoucherDetailID") And dt.Rows(i)("ItemId") = drSno(intj)("ItemID") Then
                                'strDetData = dbac.fn_concat("AdhocStockInSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(intj)("VoucherSerialID"), 1)
                                'strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intStockInBID, 1)
                                'strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intStockInBDetailID, 1)
                                'strDetData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intj)("ItemID"), 1)
                                'strDetData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drSno(intj)("SerialNo"), 1)
                                'strDetData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("Quantity"), 1)
                                'strDetData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.STOCKINBRANCH, 1)
                                'strDetData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                'strDetData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 1)
                                'strDetData &= dbac.fn_concat("SerialID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intj)("HSerialID"), 0)
                                'If CInt(drSno(intj)("VoucherSerialID")) > 0 And strSerType <> "3" Then
                                'Else

                                strDetData = dbac.fn_concat("PIssueSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(intj)("VoucherSerialID"), 1)
                                strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intStockInBID, 1)
                                strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intStockInBDetailID, 1)
                                strDetData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intj)("ItemID"), 1)
                                strDetData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drSno(intj)("SerialNo"), 1)
                                strDetData &= dbac.fn_concat("VoucherQuantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("Quantity"), 1)
                                strDetData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.STOCKINBRANCH, 1)
                                strDetData &= dbac.fn_concat("ExistHSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intj)("EHSerialID"), 1)
                                strDetData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                strDetData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 0)

                                strResult = dbac.fn_sp_ExecuteScalar("USP_00877_IU__StockIn_Branches_SerialNos", strDetData)
                                'End If

                            End If
                        Next
                    End If
                End If
            Next

            Dim strretval As String = ""
            If totalqty <= 0 Then
                strretval = "Caution: It seems you have double clicked, here after kindly click once."
            End If
            If strretval <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.STOCKINBRANCH, strVoucherID, strDataOldSP(2), 2, strretval)
                Return strretval
            End If

            ''Dim strVoucherID As String = dbac.fn_StrRetVal(strparam, "StockInBID")
            ''Dim strINStockPointID As String = dbac.fn_StrRetVal(strparam, "StockPointID")
            ''Dim strDate As String = dbac.fn_StrRetVal(strparam, "Date")

            ' ''Govind 03-Jan-2011
            ''If HttpContext.Current.Session("IsOnlineSales") = 1 And Val(strVoucherID) > 0 Then
            ''    Dim strRtn As String = fnNegativeStock_WithOLSOPendingQty(dbac.fn_LocalDt(HttpContext.Current.Session("offset")), Val(strVoucherID))
            ''    If strRtn <> "" Then
            ''        Return strRtn
            ''    End If
            ''End If

            ''Dim strSPBINID() As String = Split(SPID(0), "$")

            ''Dim ChkResult As String = CheckQtyBeforeInsertUpdate(strSPBINID(2), stock(2), strDataOldSP(1), "U", hidBOdate)
            ''If ChkResult <> "" Then
            ''    Return ChkResult
            ''End If


            ''Dim ChkStockResult As String = CheckQtyVeStockChecking(strVoucherID, strINStockPointID, strDate)
            ''If ChkStockResult <> "" Then
            ''    Return ChkStockResult
            ''End If


            'FA_Voucher
            STRDATA = dbac.fn_concat("StockInBID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intStockInBID, 0)
            'ardata.Add(STRDATA)
            'arsql.Add("SP_01409_RaiseFA_StockInBranch")
            dbac.fn_sp_ExecuteScalar("SP_01409_RaiseFA_StockInBranch", STRDATA)

            'strretval = dbac.fn_sp_Execute(arsql, ardata)
            If (intStockInBID > 1) And (intStockInBID <> -1 Or intStockInBID = -100) Then
                dbac.CommitDBTransaction()
                Dim strTraID As String = dbac.fn_StrRetVal(strparam, "StockInBID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.STOCKINBRANCH, strTraID, strDataOldSP(2), 2) ' strDataOldSP(2) is VoucherNo
                sb_SessClear()
            End If
            Return intStockInBID

        Catch ex As Exception
            dbac.RollbackDBTransaction()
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
            HttpContext.Current.Session("SessSTBID" & "_" & Guidid) = Nothing
            'HttpContext.Current.Session("StockInBflag") = Nothing
            If Not (Session("SessSTB" & "_" & Guidid) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessSTB" & "_" & Guidid), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessSTB" & "_" & Guidid) = dt
            End If
        Catch ex As Exception
            Return
        End Try
    End Sub
    Private Function CheckQtyBeforeInsertUpdate(ByVal strStockINBID As String, ByVal strNewSP As String, ByVal strOldSP As String, ByVal strmode As String, ByVal hiddate As Date) As String
        Try
            Dim ds As New System.Data.DataSet, dt As New System.Data.DataTable
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList
            Dim strparam As String = ""
            Dim strPDetID As String
            dt = CType(HttpContext.Current.Session("SessSTB" & "_" & Guidid), System.Data.DataTable)

            Dim Dvaq() As Data.DataRow
            Dim intCnt As Integer

            Dvaq = dbac.fn_UpdateDetail_Dt_X(dt)


            ' Stock Checking During Updation Mode for Items Deleted and for all Items in Interface

            Dim dsDelItems As New System.Data.DataSet
            Dim dsStock As New System.Data.DataSet
            Dim strdata As String = ""
            Dim strMessage As String = ""

            If (strmode.ToLower = "u") Then
                'Checking for Deleted Items in Session
                Dim strparamdel As String
                Dim StrInID() As String
                Dim intIndex As Int16
                If (Not HttpContext.Current.Session("SessSTBID" & "_" & Guidid) Is Nothing) Then
                    strparamdel = CType(HttpContext.Current.Session("SessSTBID" & "_" & Guidid), String)
                    If strparamdel.Trim <> "" Then
                        StrInID = strparamdel.Split(",")
                        For intIndex = 0 To UBound(StrInID)
                            astrSql.Add("SP_00878_S_ItemDet")
                            strdata = dbac.fn_concat("StockInBDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, StrInID(intIndex), 0)
                            astrData.Add(strdata)
                            astrNme.Add("ItemDet" & intIndex)
                        Next
                        If (astrSql.Count > 0) Then
                            dsDelItems = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

                            astrSql.Clear()
                            astrData.Clear()
                            astrNme.Clear()

                            For intIndex = 0 To UBound(StrInID)
                                If (dsDelItems.Tables("ItemDet" & intIndex).Rows.Count > 0) Then
                                    strdata = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                    strdata &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strOldSP, 1)
                                    strdata &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                                    strdata &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                                    strdata &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                                    strdata &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dsDelItems.Tables("ItemDet" & intIndex).Rows(0)("ItemId"), 1)
                                    strdata &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strStockINBID, 1)
                                    strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.STOCKINBRANCH, 0)
                                    astrData.Add(strdata)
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
                                    For intIndex = 0 To UBound(StrInID)
                                        If dsStock.Tables("stock" & CStr(intIndex)).Rows.Count > 0 And dsDelItems.Tables("ItemDet" & intIndex).Rows.Count > 0 Then
                                            If dsStock.Tables("stock" & CStr(intIndex)).Rows(0)("stock") < 0 Then
                                                strMessage &= " Stock for " & dsDelItems.Tables("ItemDet" & intIndex).Rows(0)("PartNumber") & " (deleted) must be > " & dsDelItems.Tables("ItemDet" & intIndex).Rows(0)("Quantity") & Chr(13)
                                            End If
                                        End If
                                    Next
                                    If (strMessage.Trim <> "") Then
                                        HttpContext.Current.Session("SessSPSTID" & "_" & Guidid) = Nothing
                                        Return ModuleEnum.ModuleError.RELOAD & ",Reload the Voucher and Try Again " & Chr(13) & strMessage
                                    End If
                                Else
                                    HttpContext.Current.Session("SessSPSTID" & "_" & Guidid) = Nothing
                                    Return ModuleEnum.ModuleError.RELOAD & ",Reload the Voucher and Try Again"
                                End If ' stock
                            End If ' astrSql count >0
                        End If ' astrSql count >0
                    End If ' param del
                End If
                '   Checking for Deleted Items in Session
            End If ' Update Mode Checking

            Dvaq = dbac.fn_UpdateDetail_Dt_X(dt)
            'Stock  Checking for Items in Interface in Update Mode
            For intCnt = 0 To Dvaq.Length - 1

                strdata = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                strdata &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strOldSP, 1)
                strdata &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                strdata &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                strdata &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                strdata &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intCnt)("ItemId"), 1)
                strdata &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strStockINBID, 1)
                strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.STOCKINBRANCH, 0)
                astrData.Add(strdata)
                astrSql.Add("sp_00841_S_Stock")
                astrNme.Add("stock" & CStr(intCnt))
            Next

            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
            If Not ds Is Nothing Then
                strMessage = ""
                For intCnt = 0 To Dvaq.Length - 1
                    If ds.Tables("stock" & CStr(intCnt)).Rows.Count > 0 Then
                        If (strOldSP = strNewSP) Then
                            If Dvaq(intCnt)("Qty") + ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock") < 0 Then
                                'strMessage &= " Stock for " & Dvaq(intCnt)("PartNumber") & " should be Greater than " & Dvaq(intCnt)("Qty") & Chr(13)
                                strMessage &= Chr(13) & Dvaq(intCnt)("PartNumber") & " : Qty should be >= " & Dvaq(intCnt)("Qty") & Chr(13)
                            End If
                        Else
                            If ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock") < 0 Then
                                strMessage &= Chr(13) & Dvaq(intCnt)("PartNumber") & " : Qty should be >= " & Dvaq(intCnt)("Qty") & Chr(13)
                            End If
                        End If
                        'Else
                        '    If (strOldSP = strNewSP) Then
                        '        If Dvaq(intCnt)("Qty") + 0 < 0 Then
                        '            strMessage &= " Stock for " & Dvaq(intCnt)("PartNumber") & " should be Greater than " & Dvaq(intCnt)("Qty") & Chr(13)
                        '        End If
                        '    Else
                        '        If ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock") < 0 Then
                        '            strMessage &= " Stock for " & Dvaq(intCnt)("PartNumber") & " should be Greater than " & Dvaq(intCnt)("Qty") & Chr(13)
                        '        End If
                        '    End If
                    End If
                Next
                If (strMessage.Length > 0) Then
                    Return strMessage & " (To Avoid -ve Stock)"
                End If
            End If
            'Stock  Checking for Items in Interface in Update Mode

            ' Stock Checking During Updation Mode for Items Deleted and for all Items in Interface


            astrSql.Clear()
            astrData.Clear()
            astrNme.Clear()

            ' Quantity Received Checking
            ' If strStockINBID = "0" Then
            For intCnt = 0 To Dvaq.Length - 1
                strdata = dbac.fn_concat("StockOutBDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intCnt)("StockOUTBDetailID"), 1)
                strdata &= dbac.fn_concat("itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intCnt)("itemid"), 0)
                astrData.Add(strdata)
                astrSql.Add("sp_00879_s_SBOUTSP_Qty")
                astrNme.Add("QtyRec" & intCnt)
            Next

            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
            If Not ds Is Nothing Then
                For intCnt = 0 To Dvaq.Length - 1
                    If ds.Tables("QtyRec" & intCnt).Rows.Count > 0 Then
                        If Dvaq(intCnt)("Qty") > ds.Tables("QtyRec" & intCnt).Rows(0)("Quantity") Then
                            ' strMessage &= " Qty for Part Number " & Dvaq(intCnt)("PartNumber") & " should be <" & ds.Tables("QtyRec" & intCnt).Rows(0)("Quantity") & Chr(13)
                            strMessage &= Chr(13) & Dvaq(intCnt)("PartNumber") & " : Qty should be <= " & ds.Tables("QtyRec" & intCnt).Rows(0)("Quantity")
                        End If
                    End If
                Next
                If strMessage.Length > 0 Then
                    Return strMessage & " (Dlvd Qty @ Source)"
                End If
            End If
            ' End If
            ' Quantity Received Checking


            '  shanthi 12-jan-2009 Date Checking Voucher Date > = PO Date

            Dim arsqldate As New ArrayList
            Dim arstrdate As New ArrayList
            Dvaq = dbac.fn_UpdateDetail_Dt_X(dt)
            For intCnt = 0 To Dvaq.Length - 1
                ds = Nothing
                strdata = dbac.fn_concat("StockOutBID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intCnt)("StockOUTBId"), 0)
                arstrdate.Add(strdata)
                arsqldate.Add("sp_00879_S_SODate")
            Next
            ds = dbac.fn_sp_DataSet(arsqldate, arstrdate)
            For intCnt = 0 To Dvaq.Length - 1
                If hiddate < CDate(ds.Tables(CStr(intCnt)).Rows(0)("SIDate")) Then
                    strMessage &= Format(CDate(CStr(ds.Tables(CStr(intCnt)).Rows(0)("SIDate"))), "dd-MMM-yyyy") & ","
                End If
            Next
            If (strMessage.Length > 0) Then
                Return "Voucher Date Should be > = Stock Out Branch Date (SOB Date :  " & Left(strMessage, strMessage.Length - 1) & " )"
            End If

            '   shanthi 12-jan-2009 Date Checking Voucher Date > = PO Date

            Return strMessage

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    Private Function CheckQtyVeStockChecking(ByVal strVoucherID As String, ByVal strStockPoint As String, ByVal StrDate As String) As String
        Try
            Dim ds As New System.Data.DataSet, dt As New System.Data.DataTable
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList
            Dim strData As String = ""
            dt = CType(HttpContext.Current.Session("SessSTB" & "_" & Guidid), System.Data.DataTable)

            Dim Dvaq() As Data.DataRow
            Dim intIndex As Integer
            Dim intCnt As Integer
            Dim strMessage As String = ""
            Dvaq = dbac.fn_UpdateDetail_Dt_DX(dt)


            For intIndex = 0 To Dvaq.Length - 1
                If (Dvaq.Length > 0) Then
                    strData = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                    strData &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPoint, 1)
                    strData &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                    strData &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                    strData &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                    strData &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intIndex)("ItemId"), 1)
                    strData &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                    strData &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.STOCKINBRANCH, 0)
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
                                        If CDbl(Dvaq(intCnt)("Qty")) > CDbl(ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock")) Then
                                            strMessage &= "Part Number - " & Dvaq(intCnt)("PartNumber") & " should be >= " & Math.Abs(CDbl(ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock"))) & Chr(13)
                                        End If
                                    ElseIf CDbl(Dvaq(intCnt)("Qty")) < CDbl(ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock")) Then
                                        strMessage &= "Part Number - " & Dvaq(intCnt)("PartNumber") & " - Qty exceed received Qty (" & ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock") & " )" & Chr(13)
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
 Public Function fn_GetItemData(ByVal itemcode As String, ByVal StockPointID As Int16, ByVal AsOnDate As String) As String

        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim retstring As String = ""
            Dim strItem As String = ""
            Dim strparam As String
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
            Dim CurrentStock As Double = 0




            strparam = dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, itemcode, 0)
            dsitm = dbac.fn_sp_DataSetTblNm("sp_00830_S_ItemsDet", strparam, "stockitemdet")

            If Not dsitm Is Nothing Then


                If (dsitm.Tables("stockitemdet").Rows.Count > 0) Then
                    strItem = RepNull(dsitm.Tables("stockitemdet").Rows(0)("ItemName"))
                End If

                If (dsitm.Tables("stockitemdet").Rows.Count > 0) Then
                    intItemid = RepNull(dsitm.Tables("stockitemdet").Rows(0)("ItemID"))
                End If


                If (dsitm.Tables("stockitemdet").Rows.Count > 0) Then
                    dblUOMScale = RepNull(dsitm.Tables("stockitemdet").Rows(0)("Scale"))
                End If

                If (dsitm.Tables("stockitemdet").Rows.Count > 0) Then
                    struom = RepNull(dsitm.Tables("stockitemdet").Rows(0)("uomname"))
                End If

                If (dsitm.Tables("stockitemdet").Rows.Count > 0) Then
                    intuomid = RepNull(dsitm.Tables("stockitemdet").Rows(0)("UOMID"))
                End If

                intqty = "0"
            End If

            retstring = strItem & "^" & intItemid & "^" & intqty & "^" & struom & "^" & intuomid & "^" & dblUOMScale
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
        dt = CType(HttpContext.Current.Session("SessSTB" & "_" & Guidid), DataTable)

        drRow = dbac.fn_UpdateDetail_Dt_DX(dt)
        If drRow.Length > 0 Then
            For intI As Integer = 0 To drRow.Length - 1
                strParams = dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strAsOnDate, 1)
                strParams &= dbac.fn_concat("FYear ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
                strParams &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drRow(intI)("ItemID"), 1)
                strParams &= dbac.fn_concat("skipROL", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1) 'skipROL = 1 -->Not To consider Re OrderLevel
                strParams &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                strParams &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.STOCKINSP, 0)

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

            Dim dtStockINBranch As DataTable = CType(HttpContext.Current.Session("SessSTB" & "_" & Guidid), DataTable)
            Dim dtSerialnoSummary As DataTable = CType(HttpContext.Current.Session("DT_StockInBranchSNoSummary" & "_" & Guidid), System.Data.DataTable)
            'SerialNoType
            Dim drAdhocIN() As DataRow
            drAdhocIN = dtStockINBranch.Select("SerialNoType <>" & 0 & " AND ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
            For intIndexi = 0 To drAdhocIN.Length - 1
                For intIndexj = 0 To dtSerialnoSummary.Rows.Count - 1
                    If CInt(drAdhocIN(intIndexi)("ItemId")) = CInt(dtSerialnoSummary.Rows(intIndexj)("ItemId")) Then
                        bolSer = True
                        Exit For
                    End If
                Next
                If bolSer = False Then
                    strErrMsg &= "This " & drAdhocIN(intIndexi)("PartNumber") & "-" & " Should have Serial No " & Chr(13)
                End If
                bolSer = False
            Next

            ' ''For intIndexi = 0 To dtStockINBranch.Rows.Count - 1
            ' ''    strData = dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtStockINBranch.Rows(intIndexi)("ItemId"), 0)
            ' ''    'strData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtSerialnoSummary.Rows(intIndexi)("VoucherID"), 0)
            ' ''    arSql.Add("SP_02509_S_SNoValidate")
            ' ''    arData.Add(strData)
            ' ''    arTabNme.Add("SerialNo" & CStr(intIndexi))
            ' ''Next
            ' ''dsSerial = dbac.fn_sp_DataSetTblNm(arSql, arData, arTabNme)

            'dbac.OpenDatabase()
            'dbac.BeginDBTransaction()

            ' ''For intIndexi = 0 To dtStockINBranch.Rows.Count - 1
            ' ''    For intIndexj = 0 To dsSerial.Tables("SerialNo" & CStr(intIndexi)).Rows.Count - 1
            ' ''        If CInt(dtSerialnoSummary.Rows(intIndexi)("ItemId")) = CInt(dsSerial.Tables("SerialNo" & CStr(intIndexi)).Rows(intIndexj)("ItemId")) And dtSerialnoSummary.Rows(intIndexi)("SerialNo") = dsSerial.Tables("SerialNo" & CStr(intIndexi)).Rows(intIndexj)("SerialNo") And CInt(dtSerialnoSummary.Rows(intIndexi)("VoucherID")) <> CInt(dsSerial.Tables("SerialNo" & CStr(intIndexi)).Rows(intIndexj)("VoucherID")) Then
            ' ''            strErrMsg &= "This " & dtSerialnoSummary.Rows(intIndexi)("SerialNo") & " Serial No Already Exist " & Chr(13)
            ' ''        End If
            ' ''    Next
            ' ''Next

            ''''''''''''Sathish
            Dim drAdhocIN1() As DataRow
            drAdhocIN1 = dtStockINBranch.Select("ICURRENT_AMD <>'N' AND ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
            If drAdhocIN1.Length > 0 Then
                For intIndexi = 0 To drAdhocIN1.Length - 1
                    Dim dsSerial As New DataSet
                    Dim intiS As Integer
                    strData = dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drAdhocIN1(intIndexi)("ItemId"), 0)
                    dsSerial = dbac.fn_sp_DataSetTblNm("SP_02509_S_SNoValidate", strData, "SerialNo")

                    Dim drAdhocINSer() As DataRow
                    drAdhocINSer = dtSerialnoSummary.Select("ICURRENT_AMD <>'N' AND ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X' AND ItemId = " & drAdhocIN1(intIndexi)("ItemId"))
                    If drAdhocINSer.Length > 0 Then
                        For intiS = 0 To drAdhocINSer.Length - 1
                            For intIndexj = 0 To dsSerial.Tables("SerialNo").Rows.Count - 1
                                If CInt(drAdhocINSer(intiS)("ItemId")) = CInt(dsSerial.Tables("SerialNo").Rows(intIndexj)("ItemId")) And drAdhocINSer(intiS)("SerialNo") = dsSerial.Tables("SerialNo").Rows(intIndexj)("SerialNo") And CInt(drAdhocINSer(intiS)("VoucherLineID")) <> CInt(dsSerial.Tables("SerialNo").Rows(intIndexj)("VoucherLineID")) Then
                                    strErrMsg &= "This " & drAdhocINSer(intiS)("SerialNo") & " Serial No Already Exist " & Chr(13)
                                End If
                            Next
                        Next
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
