Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    <System.Web.Script.Services.ScriptService()> _
Public Class StockSOSPService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    'Dim dbac As New DBAccess.DBAccess
    Dim dbac As New ClsDBAccess.ClsDBAccess
    Dim intResult As Integer
    Dim ds As New DataSet
    Dim inti As Int16
    Dim intj As Integer
    Dim strResult As String = ""
    Dim dt As System.Data.DataTable
    Dim lngSearchList As New SearchList
    Dim arCdata As New ArrayList
    Dim arCsql As New ArrayList
    Dim arCTName As New ArrayList
    Dim intIndex As Integer
    Dim dsStock As New DataSet
    Dim dsCostPrice As New DataSet
    Dim Guidid As String = ""
    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd

       
        Try
            If strparam = "" Then
                Return ""
            End If
            Dim strretval1 As String = ""
            Dim qtysplit() As String = strparam.Split("^")
            strparam = qtysplit(0)
            Guidid = qtysplit(1)
            Dim dtSnoSummary As DataTable
            Dim STRDATA As String, ardata As New ArrayList, ardataDET As New ArrayList
            Dim arsqlDET As New ArrayList
            Dim totalqty As Decimal = 0
            Dim totalamt As Decimal = 0
            Dim strretval As String = ""
            Dim lngStkOutSPID As Long
            Dim arsql As New ArrayList
            Dim strStockPointID As String = dbac.fn_StrRetVal(strparam, "StockPointID")

            If (Not HttpContext.Current.Session("SessSOSP" & "_" & Guidid) Is Nothing) Then
                Dim j As Integer

                dt = CType(HttpContext.Current.Session("SessSOSP" & "_" & Guidid), System.Data.DataTable)
                For j = 0 To dt.Rows.Count - 1
                    totalqty += dt.Rows(j)("Qty")
                Next

                dtSnoSummary = CType(HttpContext.Current.Session("SessStkOutSPSerialNoSummary" & "_" & Guidid), DataTable)
                Dim drSno() As DataRow
                If Not dtSnoSummary Is Nothing Then
                    drSno = dbac.fn_UpdateDetail_Dt_DX(dtSnoSummary)
                End If

                strparam = dbac.fn_StrReplace(strparam, "BranchID", HttpContext.Current.Session("BranchID"))
                strparam = dbac.fn_StrReplace(strparam, "TotalQuantity", totalqty)
                strparam &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, HttpContext.Current.Session("empid"), 0)

                'strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))
                'strparam = strparam.Replace("TQty", totalqty)


                Dim stockParam() As String = strparam.Split("~")
                'Dim strStock As String = stockParam(0) & "~" & stockParam(4) & "~" & stockParam(2) & "~" & stockParam(1)
                Dim strStock As String = stockParam(4) & "~"


                If totalqty <= 0 Then
                    strretval = "Caution: It seems you have double clicked, here after kindly click once."
                End If
                If strretval <> "" Then
                    Return strretval
                End If


                Dim strVoucherID As String = 0 'dbac.fn_StrRetVal(strparam, "StockOutSPID")

                Dim strDate As String = dbac.fn_StrRetVal(strparam, "Date")




                Dim strStockchecking As String = CheckStockOverAll(strVoucherID, strStockPointID, strDate)
                If strStockchecking <> "" Then
                    Return strStockchecking
                End If

                Dim ChkResult As String = CheckQtyBeforeInsertUpdate(0, strStock)
                If ChkResult <> "" Then
                    Return ChkResult
                End If

                'Govind 03-Jan-2011
                If HttpContext.Current.Session("IsOnlineSales") = 1 Then
                    Dim strRtn As String = fnCheckStock_WithOLSOPendingQty(dbac.fn_LocalDt(HttpContext.Current.Session("offset")), strVoucherID)
                    If strRtn <> "" Then
                        Return strRtn
                    End If
                End If

                Dim dsFin As DataSet
                Dim strFinYear As String = ""

                dsFin = dbac.fn_sp_DataSetTblNm("SP_10502_S_Company", Nothing, "Company")
                If Not dsFin Is Nothing Then
                    If dsFin.Tables(0).Rows.Count > 0 Then
                        strFinYear = dsFin.Tables("Company").Rows(0)("CurFinYear")
                    End If
                End If

                Dim dvCostPrice() As DataRow
                dvCostPrice = dbac.fn_UpdateDetail_Dt_DX(dt)
                For intIndex = 0 To dvCostPrice.Length - 1
                    STRDATA = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("branchid"), 1)
                    STRDATA &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strStockPointID, 1)
                    STRDATA &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                    STRDATA &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strFinYear, 1)
                    STRDATA &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                    STRDATA &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvCostPrice(intIndex)("ItemID"), 0)
                    arCdata.Add(STRDATA)
                    arCsql.Add("sp_00841_S_Stock")
                    arCTName.Add("stock" & CStr(intIndex))
                Next

                dsStock = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)

                For intIndex = 0 To dvCostPrice.Length - 1
                    STRDATA = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
                    STRDATA &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 1)
                    STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvCostPrice(intIndex)("ItemId"), 1)
                    STRDATA &= dbac.fn_concat("SalQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dvCostPrice(intIndex)("Qty"), 1)
                    If dsStock.Tables("stock" & CStr(intIndex)).Rows.Count > 0 Then
                        STRDATA &= dbac.fn_concat("StockQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dsStock.Tables("stock" & CStr(intIndex)).Rows(0)("Stock"), 0)
                    Else
                        STRDATA &= dbac.fn_concat("StockQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 0)
                    End If

                    arCdata.Add(STRDATA)
                    arCsql.Add("SP_10262_S_CostPriceValue")
                    arCTName.Add("CostRate" & CStr(intIndex))
                Next
                dsCostPrice = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)



                dbac.OpenDatabase()
                dbac.BeginDBTransaction()

                ardata.Add(strparam)
                arsql.Add("SP_00801_I_StockOutSP")

                ' strResult = dbac.fn_sp_ExecuteScalar("SP_00801_I_StockOutSP", strparam)
                ' lngStkOutSPID = Val(strResult)
                ' strretval = strResult





                For inti = 0 To dt.Rows.Count - 1
                    STRDATA = dbac.fn_concat("StockOutSPDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("StockOutSPDetailID"), 1)
                    STRDATA &= dbac.fn_concat("StockOutSPID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                    STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("ItemId"), 1)
                    STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("Qty"), 1)
                    STRDATA &= dbac.fn_concat("CostPrice", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dsCostPrice.Tables("CostRate" & CStr(inti)).Rows(0)("CostPrice"), 1)
                    STRDATA &= dbac.fn_concat("Packing", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("Packing"), 0)
                    ardata.Add(STRDATA)
                    arsql.Add("SP_00803_IU_StockOutSP")

                    '     strResult = dbac.fn_sp_ExecuteScalar("SP_00803_IU_StockOutSP", STRDATA)
                    ' Dim lngStkOutSPDetailID As Long
                    'lngStkOutSPDetailID = Val(strResult)
                    Dim dQty As Double
                    dQty = dt.Rows(inti)("Qty")
                    Dim strDetData As String = ""
                    If (drSno.Length > 0 And Val(dt.Rows(inti)("SerialNoType")) <> 0) Then
                        Dim dSerialQty As Double = 0
                        For intj = 0 To drSno.Length - 1
                            If dt.Rows(inti)("ItemId") = drSno(intj)("ItemID") Then
                                strDetData = dbac.fn_concat("VoucherSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(intj)("VoucherSerialID"), 1)
                                strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                                strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "Detautonumid", 1)
                                strDetData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intj)("ItemID"), 1)
                                strDetData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drSno(intj)("SerialNo"), 1)
                                strDetData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("Quantity"), 1)
                                strDetData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.STOCKOUTSP, 1)
                                strDetData &= dbac.fn_concat("EHSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("EHSerialID"), 1)
                                strDetData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                strDetData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 0)
                                dSerialQty = dSerialQty + drSno(intj)("Quantity")
                                ardataDET.Add(strDetData)
                                arsqlDET.Add("USP_20201_IU_StockOutSPSno")
                                '  strResult = dbac.fn_sp_ExecuteScalar("USP_20201_IU_StockOutSPSno", strDetData)
                            End If
                        Next

                        If (dQty <> dSerialQty And Val(dt.Rows(inti)("SerialNoType")) <> 3 And Val(dt.Rows(inti)("SerialNoType")) <> 0) Then
                            strretval1 = "Serial No Qty does not match for " & CStr(dt.Rows(inti)("PartNumber")) & "."
                            dbac.RollbackDBTransaction()
                            Return strretval
                        End If
                    End If

                Next
            End If
            Dim StrResult1 As String

            'strretval = dbac.fn_InsMasDet_RetAutos(arsql, ardata)
            StrResult1 = dbac.fn_InsMasDet_RetAutos11MDD_Session(arsql, arsqlDET, ardata, ardataDET, "StockoSP", dtSnoSummary)

            If StrResult1.Contains("Already Exists") Then
                dbac.RollbackDBTransaction()
                Return StrResult1
            End If
            If StrResult1.IndexOf(":") >= 1 Then
                dbac.CommitDBTransaction()
                Dim strTraIDNOSplit() As String = StrResult1.Split(":")
                Dim STDate As String = dbac.fn_StrRetVal(strparam, "Date")

                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.STOCKOUTSP, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
                sb_SessClear()
            Else
                dbac.RollbackDBTransaction()
            End If

            Return StrResult1

        Catch ex As Exception
            dbac.RollbackDBTransaction()
            If ex.Message.Contains("Already Exists") Then
                dbac.RollbackDBTransaction()
                Return ex.Message
            End If
            Return "-1"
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
        Dim strReturn As String
        Dim strTraNo() As String = strparam.Split("^")
        strparam = strTraNo(0)
        Guidid = strTraNo(2)
        Dim strparamdel As String
        'Try
        '    strReturn = (dbac.fn_sp_Execute("sp_00810_D_StockOutSP", strparam))
        '    If strReturn <> "-1" And strReturn = "1" Then
        '        Dim strTraID As String = dbac.fn_StrRetVal(strparam, "StockOutSPID")
        '        dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.STOCKOUTSP, strTraID, strTraNo(1), 3)
        '    End If
        '    Return strReturn
        'Catch ex As Exception
        '    Return "-1"
        'End Try
        Try

            Dim strData As String = ""
            Dim ArData As New ArrayList
            Dim ArSql As New ArrayList
            If Not HttpContext.Current.Session("SessStkOutSPSerialNoSummary" & "_" & Guidid) Is Nothing Then
                Dim dtSnoSummary As DataTable = CType(HttpContext.Current.Session("SessStkOutSPSerialNoSummary" & "_" & Guidid), DataTable)
                If dtSnoSummary.Rows.Count > 0 Then
                    For inti = 0 To dtSnoSummary.Rows.Count - 1
                        strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtSnoSummary.Rows(inti)("HSerialID"), 1)
                        strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txStockOut_StockPoints_SerialNos", 0)
                        ArData.Add(strparamdel)
                        ArSql.Add("Usp_00003_D_SerialHistory")
                    Next
                End If
            End If

            ArData.Add(strparam)
            ArSql.Add("sp_00810_D_StockOutSP")

            strReturn = (dbac.fn_sp_Execute(ArSql, ArData))
            If Not String.IsNullOrEmpty(strReturn) Then
                If strReturn.Contains("already deleted") Then
                    Return strReturn
                End If
            End If

            If strReturn <> "-1" And strReturn = "1" Then
                 Dim strTraID As String = dbac.fn_StrRetVal(strparam, "StockOutSPID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.STOCKOUTSP, strTraID, strTraNo(1), 3)
            End If
            Return strReturn
        Catch ex As Exception
            If ex.Message.Contains("already deleted") Then
                Return ex.Message
            End If
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        
        Try
            If strparam = "" Then
                Return ""
            End If

            Dim totalqty As Decimal = 0
            Dim totalamt As Decimal = 0
            Dim strretval1 As String = ""

            Dim strTraNo() As String = strparam.Split("^")
            strparam = strTraNo(0)
            Guidid = strTraNo(2)

            Dim STRDATA As String, ardata As New ArrayList, ardataDET As New ArrayList
            Dim arsql As New ArrayList
            Dim arsqlDET As New ArrayList
            Dim strSOSPID() As String = strparam.Split("~")


            Dim dtSnoSummary As DataTable = CType(HttpContext.Current.Session("SessStkOutSPSerialNoSummary" & "_" & Guidid), DataTable)
            Dim drSno() As DataRow

            Dim strretval As String = ""


            Dim stockParam() As String = strparam.Split("~")
            'Dim strStock As String = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            'strStock &= stockParam(4) & "~" & stockParam(2) & "~" & stockParam(1)
            Dim strSOutSplit() As String = strSOSPID(0).Split("$")

            Dim strStock As String = stockParam(4) & "~"

            Dim strVoucherID As String = dbac.fn_StrRetVal(strparam, "StockOutSPID")
            Dim strStockPointID As String = dbac.fn_StrRetVal(strparam, "StockPointID")
            Dim strDate As String = dbac.fn_StrRetVal(strparam, "Date")


            Dim strStockchecking As String = CheckStockOverAll(strVoucherID, strStockPointID, strDate)
            If strStockchecking <> "" Then
                Return strStockchecking
            End If

            Dim ChkResult As String = CheckQtyBeforeInsertUpdate(strSOutSplit(2), strStock)
            If ChkResult <> "" Then
                Return ChkResult
            End If

            'Govind 03-Jan-2011
            If HttpContext.Current.Session("IsOnlineSales") = 1 And Val(strVoucherID) > 0 Then
                Dim strRtn As String = fnCheckStock_WithOLSOPendingQty(dbac.fn_LocalDt(HttpContext.Current.Session("offset")), Val(strVoucherID))
                If strRtn <> "" Then
                    Return strRtn
                End If
            End If



            If (Not HttpContext.Current.Session("SessSOSP" & "_" & Guidid) Is Nothing) Then
                dt = CType(HttpContext.Current.Session("SessSOSP" & "_" & Guidid), System.Data.DataTable)
            End If


            Dim dsFin As DataSet
            Dim strFinYear As String = ""

            dsFin = dbac.fn_sp_DataSetTblNm("SP_10502_S_Company", Nothing, "Company")
            If Not dsFin Is Nothing Then
                If dsFin.Tables(0).Rows.Count > 0 Then
                    strFinYear = dsFin.Tables("Company").Rows(0)("CurFinYear")
                End If
            End If

            Dim dvCostPrice() As DataRow
            dvCostPrice = dbac.fn_UpdateDetail_Dt_DX(dt)
            For intIndex = 0 To dvCostPrice.Length - 1
                STRDATA = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("branchid"), 1)
                STRDATA &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strStockPointID, 1)
                STRDATA &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                STRDATA &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strFinYear, 1)
                STRDATA &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                STRDATA &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvCostPrice(intIndex)("ItemID"), 1)
                STRDATA &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                STRDATA &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.STOCKOUTSP, 0)
                arCdata.Add(STRDATA)
                arCsql.Add("sp_00841_S_Stock")
                arCTName.Add("stock" & CStr(intIndex))
            Next

            dsStock = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)

            For intIndex = 0 To dvCostPrice.Length - 1
                STRDATA = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
                STRDATA &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 1)
                STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvCostPrice(intIndex)("ItemId"), 1)
                STRDATA &= dbac.fn_concat("SalQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dvCostPrice(intIndex)("Qty"), 1)
                If dsStock.Tables("stock" & CStr(intIndex)).Rows.Count > 0 Then
                    STRDATA &= dbac.fn_concat("StockQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dsStock.Tables("stock" & CStr(intIndex)).Rows(0)("Stock"), 0)
                Else
                    STRDATA &= dbac.fn_concat("StockQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 0)
                End If

                arCdata.Add(STRDATA)
                arCsql.Add("SP_10262_S_CostPriceValue")
                arCTName.Add("CostRate" & CStr(intIndex))
            Next
            dsCostPrice = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)

            For j = 0 To dt.Rows.Count - 1
                totalqty += dt.Rows(j)("Qty")
            Next


            dbac.OpenDatabase()
            dbac.BeginDBTransaction()
            strparam = dbac.fn_StrReplace(strparam, "TotalQuantity", totalqty)
            strparam &= dbac.fn_concat("UpdatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDt(Session("timeoffset")), 1)
            strparam &= dbac.fn_concat("Updated_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, HttpContext.Current.Session("empid"), 0)

            ardata.Add(strparam)
            arsql.Add("SP_00802_U_StockOutSP")
            ' strretval1 = dbac.fn_sp_ExecuteScalar("SP_00802_U_StockOutSP", strparam)


            Dim strDelID() As String
            Dim strDelParam As String
            Dim strDeleteRow() As Data.DataRow
            Dim dtDel As DataTable
            Dim strparamdel As String
            If (Not HttpContext.Current.Session("SessStkOutSPSerialNoSummary" & "_" & Guidid) Is Nothing) Then
                dtDel = CType(HttpContext.Current.Session("SessStkOutSPSerialNoSummary" & "_" & Guidid), DataTable)
                If dtDel.Rows.Count > 0 Then
                    strDeleteRow = dtDel.Select("ICURRENT_AMD='D'")
                    For inti = 0 To strDeleteRow.Length - 1
                        Dim strHserialID As String = strDeleteRow(inti)("HSerialID")
                        strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strHserialID, 1)
                        strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txStockOut_StockPoints_SerialNos", 0)
                        '  strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel)
                        ardata.Add(strparamdel)
                        arsql.Add("Usp_00003_D_SerialHistory")
                    Next
                End If
            End If

            If (Not HttpContext.Current.Session("SessStkOutSPSerialNoID" & "_" & Guidid) Is Nothing) Then
                strDelParam = HttpContext.Current.Session("SessStkOutSPSerialNoID" & "_" & Guidid)
                strDelID = strDelParam.Split(",")
                Dim strPrevDelid As String = ""
                For inti = 0 To strDelID.Length - 1
                    If strPrevDelid <> strDelID(inti) Then
                        strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDelID(inti), 1)
                        strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txStockOut_StockPoints_SerialNos", 0)
                        ' strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel)
                        ardata.Add(strparamdel)
                        arsql.Add("Usp_00003_D_SerialHistory")
                        strPrevDelid = strDelID(inti)
                    End If
                Next
            End If


            If (Not HttpContext.Current.Session("SessSOSPID" & "_" & Guidid) Is Nothing) Then
                Dim strSODdel As String
                Dim strDelsplit() As String
                strSODdel = CType(HttpContext.Current.Session("SessSOSPID" & "_" & Guidid), String)
                If strSODdel.Trim <> "" Then
                    strDelsplit = strSODdel.Split(",")
                    For inti = 0 To UBound(strDelsplit)
                        strSODdel = dbac.fn_concat("StockOutSPDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDelsplit(inti), 0)
                        ardata.Add(strSODdel)
                        arsql.Add("SP_00808_D_StockOutSPDet")
                        'dbac.fn_sp_ExecuteScalar("SP_00808_D_StockOutSPDet", strSODdel)
                    Next
                End If
            End If


            If (Not HttpContext.Current.Session("SessSOSP" & "_" & Guidid) Is Nothing) Then
                Dim j As Integer

                dt = CType(HttpContext.Current.Session("SessSOSP" & "_" & Guidid), System.Data.DataTable)
                For j = 0 To dt.Rows.Count - 1
                    totalqty += dt.Rows(j)("Qty")
                Next

                'strparam = strparam.Replace("TQty", totalqty)

              
                Dim arDrItemDet() As Data.DataRow
                arDrItemDet = dbac.fn_UpdateDetail_Dt_NDX(dt)
                For inti = 0 To arDrItemDet.Length - 1 'dt.Rows.Count - 1
                    STRDATA = dbac.fn_concat("StockOutSPDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, arDrItemDet(inti)("StockOutSPDetailID"), 1)
                    STRDATA &= strSOSPID(0) & "~"
                    STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, arDrItemDet(inti)("ItemId"), 1)
                    STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, arDrItemDet(inti)("Qty"), 1)
                    STRDATA &= dbac.fn_concat("CostPrice", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dsCostPrice.Tables("CostRate" & CStr(inti)).Rows(0)("CostPrice"), 1)
                    STRDATA &= dbac.fn_concat("Packing", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, arDrItemDet(inti)("Packing"), 0)
                    ardata.Add(STRDATA)
                    arsql.Add("SP_00803_IU_StockOutSP")
                    'strResult = dbac.fn_sp_ExecuteScalar("SP_00803_IU_StockOutSP", STRDATA)


                    Dim lngStkOutBDetailID As Long
                    lngStkOutBDetailID = Val(strResult)
                    Dim dQty As Double
                    Dim intj As Integer
                    dQty = arDrItemDet(inti)("Qty")

                    If Not dtSnoSummary Is Nothing Then
                        drSno = dtSnoSummary.Select("ItemID = " & arDrItemDet(inti)("ItemId") & " AND ICURRENT_AMD <>'D' AND ICURRENT_AMD <>'X'")
                    End If

                    Dim strDetData As String = ""
                    If (drSno.Length > 0 And Val(arDrItemDet(inti)("SerialNoType")) <> 0) Then
                        Dim dSerialQty As Double = 0
                        For intj = 0 To drSno.Length - 1
                            ' ''If arDrItemDet(inti)("RQItem_RQDetailId_id") = drSno(intj)("VoucherDetailID") And arDrItemDet(inti)("ItemId") = drSno(intj)("ItemID") Then
                            If arDrItemDet(inti)("ItemId") = drSno(intj)("ItemID") Then
                                strDetData = dbac.fn_concat("VoucherSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(intj)("VoucherSerialID"), 1)
                                strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                                strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "Detautonumid", 1)
                                strDetData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intj)("ItemID"), 1)
                                strDetData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drSno(intj)("SerialNo"), 1)
                                strDetData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("Quantity"), 1)
                                strDetData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.STOCKOUTSP, 1)
                                strDetData &= dbac.fn_concat("EHSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("EHSerialID"), 1)
                                strDetData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                strDetData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 0)
                                dSerialQty = dSerialQty + drSno(intj)("Quantity")
                                ardataDET.Add(strDetData)
                                arsqlDET.Add("USP_20201_IU_StockOutSPSno")
                            End If
                        Next

                        If (dQty <> dSerialQty And Val(arDrItemDet(inti)("SerialNoType")) <> 3 And Val(arDrItemDet(inti)("SerialNoType")) <> 0) Then
                            strretval = "Serial No Qty does not match for " & CStr(arDrItemDet(inti)("PartNumber")) & "."
                            dbac.RollbackDBTransaction()
                            Return strretval
                        End If

                    End If

                Next
            End If

            If totalqty <= 0 Then
                strretval = "Caution: It seems you have double clicked, here after kindly click once."
            End If
            If strretval <> "" Then
                dbac.RollbackDBTransaction()
                Return strretval
            End If

            'strretval = dbac.fn_sp_Execute(arsql, ardata)
            Dim StrResult1 As String

            'strretval = dbac.fn_InsMasDet_RetAutos(arsql, ardata)
            StrResult1 = dbac.fn_InsMasDet_RetAutos11MDD_Session(arsql, arsqlDET, ardata, ardataDET, "StockoSP", dtSnoSummary)
            Dim strTransLogId() As String
            If StrResult1.Contains("Already Exists") Then
                dbac.RollbackDBTransaction()
                Return StrResult1
            End If
            If StrResult1.IndexOf(":") >= 1 Then
                strTransLogId = StrResult1.Split(":")
                '  If Val(StrResult1) > 0 Then
                dbac.CommitDBTransaction()
                Dim strTraID As String = dbac.fn_StrRetVal(strparam, "StockOutSPID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.STOCKOUTSP, strTraID, strTraNo(1), 2)
                sb_SessClear()
            Else
                dbac.RollbackDBTransaction()
            End If
            Return strTransLogId(0)

        Catch ex As Exception
            dbac.RollbackDBTransaction()
            If ex.Message.Contains("Already Exists") Then
                Return ex.Message
            End If
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        sb_SessClear()
        Return ""
    End Function
    Sub sb_SessClear()
        HttpContext.Current.Session("SessSOSPID" & "_" & Guidid) = Nothing
        'HttpContext.Current.Session("StockOutSPflag") = Nothing
        HttpContext.Current.Session("SessStkOutSPSerialNoID" & "_" & Guidid) = Nothing
        HttpContext.Current.Session("SessStkOutSPSummDelFlag" & "_" & Guidid) = Nothing
        If Not (Session("SessSOSP" & "_" & Guidid) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("SessSOSP" & "_" & Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessSOSP" & "_" & Guidid) = dt
        End If
        If Not (Session("SessStkOutSPSerialNo" & "_" & Guidid) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("SessStkOutSPSerialNo" & "_" & Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessStkOutSPSerialNo" & "_" & Guidid) = dt
        End If

        If Not (Session("SessStkOutSPSerialNoSummary" & "_" & Guidid) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("SessStkOutSPSerialNoSummary" & "_" & Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessStkOutSPSerialNoSummary" & "_" & Guidid) = dt
        End If
    End Sub


    Public Function CheckStockOverAll(ByVal strVoucherID As String, ByVal strStockPointID As String, ByVal strDate As String) As String
        Try
            Dim dt As DataTable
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
            dt = CType(HttpContext.Current.Session("SessSOSP" & "_" & Guidid), DataTable)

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
                strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.STOCKOUTSP, 0)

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
                strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.STOCKOUTSP, 0)

                astrData.Add(strdata)
                astrSql.Add("sp_00841_S_Stock")
                astrNme.Add("stockWith" & CStr(intCnt))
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
                                    strMessage &= Dvaq(intCnt)("PartNumber") & " - Stock Not Available " & Chr(13)
                                ElseIf CDbl(Dvaq(intCnt)("Qty")) > ds.Tables("stockWithOut" & CStr(intCnt)).Rows(0)("Stock") Then
                                    strMessage &= Dvaq(intCnt)("PartNumber") & " - Qty Should be < =" & ds.Tables("stockWithOut" & CStr(intCnt)).Rows(0)("Stock") & "(Current Stock)" & Chr(13)
                                End If
                            Else
                                strMessage &= Dvaq(intCnt)("PartNumber") & " - Stock Not Available " & Chr(13)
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
                                strMessage &= Dvaq(intCnt)("PartNumber") & " - No Stock Available as on " & strDate & "(Overall Stock = " & ds.Tables("stockWithOut" & CStr(intCnt)).Rows(0)("Stock") & ")" & Chr(13)
                            End If
                        Else
                            strMessage &= Dvaq(intCnt)("PartNumber") & " - No Stock Available as on " & strDate & Chr(13)
                        End If

                    Next
                    If strMessage <> "" Then
                        Return strMessage
                    End If

                End If
            End If

            Return strMessage

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    Private Function CheckQtyBeforeInsertUpdate(ByVal strStockOutSPID As String, ByVal strstockpoint As String) As String
        Try

            ' Stock Checking
            Dim strMessage As String = ""
            Dim ds As New System.Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList
            Dim strparam As String = ""
            Dim strdata As String

            If (Not HttpContext.Current.Session("SessSOSP" & "_" & Guidid) Is Nothing) Then
                dt = CType(HttpContext.Current.Session("SessSOSP" & "_" & Guidid), System.Data.DataTable)
            End If

            Dim Dvaq() As Data.DataRow
            Dim intCnt As Integer
            Dvaq = dbac.fn_UpdateDetail_Dt_X(dt)

            'astrSql.Clear()
            'astrData.Clear()
            'astrNme.Clear()
            'For intCnt = 0 To Dvaq.Length - 1
            '    strdata = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
            '    strdata &= strstockpoint   'dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, stockpointid, 1)
            '    strdata &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
            '    strdata &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
            '    strdata &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            '    strdata &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intCnt)("ItemId"), 1)
            '    strdata &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strStockOutSPID, 1)
            '    strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.STOCKOUTSP, 0)

            '    astrData.Add(strdata)
            '    astrSql.Add("sp_00841_S_Stock")
            '    astrNme.Add("stock" & CStr(intCnt))

            'Next
            'ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

            'If Not ds Is Nothing Then
            '    strMessage = ""
            '    For intCnt = 0 To Dvaq.Length - 1
            '        If ds.Tables("stock" & CStr(intCnt)).Rows.Count > 0 Then
            '            If CDbl(ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock")) = 0 Then
            '                strMessage &= Dvaq(intCnt)("PartNumber") & " :   Stock Not Available " & Chr(13)
            '            End If
            '            If Dvaq(intCnt)("Qty") > ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock") Then
            '                strMessage &= Dvaq(intCnt)("PartNumber") & " : " & "Qty should be <= " & Math.Abs(ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock")) & " (Curr.Stock) " & Chr(13)
            '            End If
            '        Else
            '            strMessage &= Dvaq(intCnt)("PartNumber") & " :   Stock Not Available " & Chr(13)
            '        End If
            '    Next
            '    If (strMessage.Trim <> "") Then
            '        Return strMessage
            '    End If
            'End If
            '' Stock Checking
            'astrSql.Clear()
            'astrData.Clear()
            'astrNme.Clear()

            ' Quantity Received Checking
            If strStockOutSPID <> "0" Then
                For intCnt = 0 To Dvaq.Length - 1
                    If (Dvaq(intCnt)("StockOutSPDetailID") <> "0") Then
                        strdata = dbac.fn_concat("StockOutSPID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strStockOutSPID, 1)
                        strdata &= dbac.fn_concat("itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intCnt)("itemid"), 0)
                        'astrData.Add(strdata)
                        'astrSql.Add("sp_00809_s_SOSPQty_Rec")
                        'astrNme.Add("QtyRec")
                        'ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                        ds = Nothing
                        ds = dbac.fn_sp_DataSetTblNm("sp_00809_s_SOSPQty_Rec", strdata, "QtyRec")

                        If (Not ds Is Nothing) Then
                            If ds.Tables("QtyRec").Rows.Count > 0 Then
                                If Dvaq(intCnt)("Qty") < ds.Tables("QtyRec").Rows(0)("Quantity_Received") Then
                                    ' strMessage &= " Qty for Part Number " & Dvaq(intCnt)("PartNumber") & " should be >= " & ds.Tables("QtyRec").Rows(0)("Quantity_Received") & Chr(13)
                                    strMessage &= Chr(13) & Dvaq(intCnt)("PartNumber") & " : Qty should be >= " & ds.Tables("QtyRec").Rows(0)("Quantity_Received") & Chr(13)
                                End If
                            End If
                        End If
                    End If
                Next
                If strMessage.Length > 0 Then
                    Return strMessage & " (Rcvd Quantity @ Destination) "
                End If
            End If

            ' Quantity Received Checking
            Return strMessage

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function


    <WebMethod(EnableSession:=True)> _
    Public Function fn_GetItemData_Old(ByVal strparam As String) As String
        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim retstring As String = ""
            Dim strItem As String = ""
            Dim struom As String
            ds = dbac.fn_sp_DataSetTblNm("sp_00830_S_ItemsDet", strparam, "stockitemdet")
            Dim intItemid As Integer = 0

            Dim intuomid As Integer
            Dim dblUOMScale As Double
            Dim intqty As Integer
            Dim Rate As Double = 0
            If Not ds Is Nothing Then
                If (ds.Tables("stockitemdet").Rows.Count > 0) Then
                    strItem = RepNull(ds.Tables("stockitemdet").Rows(0)("itemname"))
                    intItemid = RepNull(ds.Tables("stockitemdet").Rows(0)("itemid"))
                    intqty = "0"
                    struom = RepNull(ds.Tables("stockitemdet").Rows(0)("UOMName"))
                    intuomid = RepNull(ds.Tables("stockitemdet").Rows(0)("uomid"))
                    dblUOMScale = RepNull(ds.Tables("stockitemdet").Rows(0)("uomscale"))
                End If
            End If
            retstring = strItem & "^" & intItemid & "^" & intqty & "^" & struom & "^" & intuomid & "^" & dblUOMScale
            Return retstring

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
            Dim struom As String
            Dim intSerialNoType As Integer
            Dim strSerialNoName As String = ""

            ds = dbac.fn_sp_DataSetTblNm("sp_00830_S_ItemsDet", strparam, "stockitemdet")
            Dim intItemid As Integer = 0

            Dim intuomid As Integer
            Dim dblUOMScale As Double
            Dim intqty As Integer
            Dim Rate As Double = 0
            If Not ds Is Nothing Then
                If (ds.Tables("stockitemdet").Rows.Count > 0) Then
                    strItem = RepNull(ds.Tables("stockitemdet").Rows(0)("itemname"))
                    intItemid = RepNull(ds.Tables("stockitemdet").Rows(0)("itemid"))
                    intqty = "0"
                    struom = RepNull(ds.Tables("stockitemdet").Rows(0)("UOMName"))
                    intuomid = RepNull(ds.Tables("stockitemdet").Rows(0)("uomid"))
                    dblUOMScale = RepNull(ds.Tables("stockitemdet").Rows(0)("uomscale"))
                    intSerialNoType = RepNull(ds.Tables("stockitemdet").Rows(0)("SerialNoType"))
                    strSerialNoName = ds.Tables(0).Rows(0)("SerialNoName")
                End If
            End If
            retstring = strItem & "^" & intItemid & "^" & intqty & "^" & struom & "^" & intuomid & "^" & dblUOMScale & "^" & intSerialNoType & "^" & strSerialNoName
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
    Public Function fnCheckStock_WithOLSOPendingQty(ByVal strAsOnDate As String, ByVal strVoucherID As String) As String
        Dim strParams As String
        Dim strErrMsg As String = ""

        Dim dt As DataTable
        Dim drRow() As DataRow
        Dim dsStock As DataSet

        Dim arData As New ArrayList
        Dim arSQL As New ArrayList
        Dim arTblNm As New ArrayList

        dt = CType(HttpContext.Current.Session("SessSOSP" & "_" & Guidid), DataTable)
        drRow = dbac.fn_UpdateDetail_Dt_DX(dt)
        If drRow.Length > 0 Then
            For intI As Integer = 0 To drRow.Length - 1
                strParams = dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strAsOnDate, 1)
                strParams &= dbac.fn_concat("FYear ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
                strParams &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drRow(intI)("ItemID"), 1)
                strParams &= dbac.fn_concat("skipROL", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1) 'skipROL = 1 -->Not To consider Re OrderLevel
                strParams &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                strParams &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.STOCKOUTSP, 0)

                arData.Add(strParams)
                arSQL.Add("SP_OL_00002_S_CheckStockAvail")
                arTblNm.Add("Stock" & CStr(intI))
            Next
            dsStock = dbac.fn_sp_DataSetTblNm(arSQL, arData, arTblNm)

            If Not dsStock Is Nothing Then
                For intLoop As Integer = 0 To drRow.Length - 1
                    If dsStock.Tables("Stock" & CStr(intLoop)).Rows.Count > 0 Then
                        If Val(drRow(intLoop)("Qty")) > dsStock.Tables("Stock" & CStr(intLoop)).Rows(0)("Stock") Then
                            strErrMsg &= "' PartNumber - " & drRow(intLoop)("PartNumber") & " ' already referred in Online Sales, So Check your current branch stock " & Chr(13)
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
    Public Function GetSerialNoDatawithRights(ByVal searchtest As String, ByVal intSerialNoItemID As Integer, ByVal intSerialNoItemType As Integer, ByVal intStockPointID As Integer, ByVal blnShowAllitemRights As Boolean) As String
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
        astrData.Add(strParam)
        astrSql.Add("USP_00099_S_SOSPSerialNoList")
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
