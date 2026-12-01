Imports System.Data
Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols

<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
  <System.Web.Script.Services.ScriptService()> _
Public Class StockSOBService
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
            Dim strretval1 As String = ""
            'Selvakumar 30-Mar-2011
            Dim qtysplit() As String = strparam.Split("?")
            Dim strFormSplit() As String = qtysplit(0).Split("^")
            strparam = strFormSplit(0)
            Dim qty() As String = qtysplit(1).Split("^")
            Guidid = qty(1)
            '     Threading.Thread.Sleep(3000)
            'Selvakumar 30-Mar-2011
            Dim stocksplit() As String = strparam.Split("~")
            Dim strDate As String = dbac.fn_StrRetVal(strparam, "Date")
            Dim strstockparam As String
            strstockparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            strstockparam &= stocksplit(4)


            Dim STRDATA As String, ardata As New ArrayList, ardataDET As New ArrayList
            Dim arsql As New ArrayList
            Dim arsqlDET As New ArrayList
            Dim arDr() As Data.DataRow

            Dim strStockPointID As String = dbac.fn_StrRetVal(strparam, "StockPointID")

            Dim dtSnoSummary As DataTable = CType(HttpContext.Current.Session("SessStkOutBSerialNoSummary" & "_" & Guidid), DataTable)
            Dim drSno() As DataRow
            If Not dtSnoSummary Is Nothing Then
                drSno = dbac.fn_UpdateDetail_Dt_DX(dtSnoSummary)
            End If

            Dim intAgainst As Integer
            Dim hidpodate As Date
            Dim astrAgainst() As String = strparam.Split("~")
            Dim astrAgainst2() As String = astrAgainst(9).Split("$")
            intAgainst = CInt(astrAgainst2(2))
            Dim strErrMsgSerialNo As String = ""

            strErrMsgSerialNo = fnSerialNoHandling(intAgainst)
            If strErrMsgSerialNo <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.STOCKOUTBRANCH, "", "", 1, strErrMsgSerialNo)
                Return strErrMsgSerialNo
            End If

            Dim totalqty As Decimal = 0
            Dim totalamt As Decimal = 0
            Dim lngAdhocStkOutID As Long
            Dim strretval As String = ""
            strparam = dbac.fn_StrReplace(strparam, "Year", Session("finyear"))
            If (Not HttpContext.Current.Session("SessSOB" & "_" & Guidid) Is Nothing) Then
                Dim j As Integer

                dt = CType(HttpContext.Current.Session("SessSOB" & "_" & Guidid), System.Data.DataTable)

                'Selvakumar 30-Mar-2011

                Dim astrpodate() As String = astrAgainst(2).Split("$")
                hidpodate = CDate(astrpodate(2))
                Dim strPurRecId As String = dbac.fn_concat("StockOutBID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 0)

                Dim ChkResult As String = CheckQtyBeforeInsertUpdate(0, intAgainst, qtysplit(1), strStockPointID, "I", strDate)
                If ChkResult <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.STOCKOUTBRANCH, "", "", 1, ChkResult)
                    Return ChkResult
                End If

                Dim strAgainst As String = dbac.fn_StrRetVal(strparam, "Against")
                If strAgainst = 2 Then
                    Dim hidDate As Date = dbac.fn_StrRetVal(strparam, "Date")
                    Dim ChkDateResult As String = CheckDateBeforeInsertUpdate(0, intAgainst, qtysplit(1), strStockPointID, "I", strDate, hidDate)
                    If ChkDateResult <> "" Then
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.STOCKOUTBRANCH, "", "", 1, ChkDateResult)
                        Return ChkDateResult
                    End If
                End If

                Dim dvCostPrice() As DataRow
                dvCostPrice = dbac.fn_UpdateDetail_Dt_DX(dt)
                For intIndex = 0 To dvCostPrice.Length - 1
                    STRDATA = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("branchid"), 1)
                    STRDATA &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strStockPointID, 1)
                    STRDATA &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                    STRDATA &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("FinYear"), 1)
                    STRDATA &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                    STRDATA &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvCostPrice(intIndex)("ItemID"), 0)
                    'STRDATA &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, voucherID(2), 1)
                    'STRDATA &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.QUOTATION, 0)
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
                    totalamt += dt.Rows(j)("Qty") * dt.Rows(j)("Rate")
                    'totalamt += dt.Rows(j)("Qty") * dsCostPrice.Tables("CostRate" & CStr(j)).Rows(0)("CostPrice")
                Next


                If (Not HttpContext.Current.Session("SessSOB" & "_" & Guidid) Is Nothing) Then
                    dt = CType(HttpContext.Current.Session("SessSOB" & "_" & Guidid), System.Data.DataTable)
                    If dt.Rows.Count > 0 Then
                        arDr = dbac.fn_UpdateDetail_Dt_DX(dt)
                        For intj = 0 To arDr.Length - 1
                            If CInt(arDr(intj)("Rate")) <= 0 Then
                                strretval1 &= arDr(intj)("Partnumber") & " - Rate Should be > Zero" & Chr(13) & "Please Check the Stock Qty"
                            End If
                        Next
                        If strretval1 <> "" Then
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.STOCKOUTBRANCH, "", "", 1, strretval1)
                            Return strretval1
                        End If
                    End If
                End If


                strparam = dbac.fn_StrReplace(strparam, "BranchID", HttpContext.Current.Session("BranchID"))
                strparam = dbac.fn_StrReplace(strparam, "TotalQuantity", totalqty)
                strparam = dbac.fn_StrReplace(strparam, "TotalAmount", totalamt)
                strparam &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, HttpContext.Current.Session("empid"), 1)
                strparam &= dbac.fn_concat("CreatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDt(Session("timeoffset")), 0)

                'strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))
                'strparam = strparam.Replace("TQty", totalqty)
                'strparam = strparam.Replace("TAmount", totalamt)

                ' ''ardata.Add(strparam)
                ' ''arsql.Add("SP_00851_I_SOBranch")
                dbac.OpenDatabase()
                dbac.BeginDBTransaction()
                ardata.Add(strparam)
                arsql.Add("SP_00851_I_SOBranch")
                ' strResult = dbac.fn_sp_ExecuteScalar("SP_00851_I_SOBranch", strparam)
                'lngAdhocStkOutID = Val(strResult)
                'strretval = strResult

                For inti = 0 To dt.Rows.Count - 1
                    Dim strID As String, strDetID As String

                    If IsDBNull(dt.Rows(inti)("RQID")) Then
                        strID = ""
                    ElseIf CStr(dt.Rows(inti)("RQID")) = "0" Or CStr(dt.Rows(inti)("RQID")) = "" Then
                        strID = ""
                    Else
                        strID = dt.Rows(inti)("RQID")
                    End If

                    If IsDBNull(dt.Rows(inti)("RQItem_RQDetailId_id")) Then
                        strDetID = ""
                    ElseIf CStr(dt.Rows(inti)("RQItem_RQDetailId_id")) = "0" Or CStr(dt.Rows(inti)("RQItem_RQDetailId_id")) = "-1" Then
                        strDetID = ""
                    Else
                        strDetID = dt.Rows(inti)("RQItem_RQDetailId_id")
                    End If

                    STRDATA = dbac.fn_concat("StockOutBDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("StockOutBDetailID"), 1)
                    STRDATA &= dbac.fn_concat("StockOutBID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                    STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("ItemId"), 1)
                    STRDATA &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(inti)("Rate"), 1)
                    STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("Qty"), 1)
                    STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(inti)("Qty") * dt.Rows(inti)("Rate"), 1)
                    STRDATA &= dbac.fn_concat("CostPrice", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dsCostPrice.Tables("CostRate" & CStr(inti)).Rows(0)("CostPrice"), 1)
                    STRDATA &= dbac.fn_concat("StockRequestID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strID, 1)
                    STRDATA &= dbac.fn_concat("StockRequestDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDetID, 1)
                    STRDATA &= dbac.fn_concat("Packing", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("Packing"), 0)
                    ardata.Add(STRDATA)
                    arsql.Add("SP_00853_IU_SOBranchDet")

                    'strResult = dbac.fn_sp_ExecuteScalar("SP_00853_IU_SOBranchDet", STRDATA)
                    'Dim lngStkOutBDetailID As Long
                    'lngStkOutBDetailID = Val(strResult)
                    Dim dQty As Double
                    dQty = dt.Rows(inti)("Qty")
                    Dim strDetData As String = ""
                    If (drSno.Length > 0 And Val(dt.Rows(inti)("SerialNoType")) <> 0) Then
                        Dim dSerialQty As Double = 0
                        For intj = 0 To drSno.Length - 1
                            If dt.Rows(inti)("RQItem_RQDetailId_id") = drSno(intj)("VoucherDetailID") And dt.Rows(inti)("ItemId") = drSno(intj)("ItemID") Then
                                strDetData = dbac.fn_concat("VoucherSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(intj)("VoucherSerialID"), 1)
                                strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                                strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "Detautonumid", 1)
                                strDetData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intj)("ItemID"), 1)
                                strDetData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drSno(intj)("SerialNo"), 1)
                                strDetData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("Quantity"), 1)
                                strDetData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.STOCKOUTBRANCH, 1)
                                strDetData &= dbac.fn_concat("EHSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("EHSerialID"), 1)
                                strDetData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                strDetData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 0)
                                dSerialQty = dSerialQty + drSno(intj)("Quantity")
                                ' strResult = dbac.fn_sp_ExecuteScalar("USP_20119_IU_StockOutBranchSno", strDetData)
                                ardataDET.Add(strDetData)
                                arsqlDET.Add("USP_20119_IU_StockOutBranchSno")
                            End If
                        Next

                        If (dQty <> dSerialQty And Val(dt.Rows(inti)("SerialNoType")) <> 3 And Val(dt.Rows(inti)("SerialNoType")) <> 0) Then
                            strretval1 = "Serial No Qty does not match for " & CStr(dt.Rows(inti)("PartNumber")) & "."
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.STOCKOUTBRANCH, "", "", 1, strretval1)
                            dbac.RollbackDBTransaction()
                            Return strretval1
                        End If
                    End If
                Next
            End If

            ''sathish
            ''For inti = 0 To dt.Rows.Count - 1
            ''    If CDbl(dt.Rows(inti)("Rate")) < CDbl(dsCostPrice.Tables("CostRate" & CStr(inti)).Rows(0)("CostPrice")) Then
            ''        strretval &= ("Sale Rate (" & dt.Rows(inti)("Rate") & " ) Should be => than Cost Price (" & dsCostPrice.Tables("CostRate" & CStr(inti)).Rows(0)("CostPrice") & " )") & Chr(13)
            ''    End If
            ''Next

            If strretval1 <> "" Then
                Return strretval
            End If

            If totalqty <= 0 Then
                strretval1 = "Caution: It seems you have double clicked, here after kindly click once."
            End If
            If strretval1 <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.STOCKOUTBRANCH, "", "", 1, strretval1)
                dbac.RollbackDBTransaction()
                Return strretval1
            End If


            '' ''Selvakumar 30-Mar-2011
            ' ''Dim intAgainst As Integer

            ' ''Dim hidpodate As Date
            ' ''Dim astrAgainst() As String = strparam.Split("~")
            ' ''Dim astrAgainst2() As String = astrAgainst(9).Split("$")
            ' ''intAgainst = CInt(astrAgainst2(2))

            ' ''Dim astrpodate() As String = astrAgainst(2).Split("$")
            ' ''hidpodate = CDate(astrpodate(2))
            ' ''Dim strPurRecId As String = dbac.fn_concat("StockOutBID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 0)

            ' ''Dim ChkResult As String = CheckQtyBeforeInsertUpdate(0, intAgainst, qtysplit(1), strStockPointID, "I", strDate)
            ' ''If ChkResult <> "" Then
            ' ''    Return ChkResult
            ' ''End If


            ' ''Dim strAgainst As String = dbac.fn_StrRetVal(strparam, "Against")
            ' ''If strAgainst = 2 Then
            ' ''    Dim hidDate As Date = dbac.fn_StrRetVal(strparam, "Date")
            ' ''    Dim ChkDateResult As String = CheckDateBeforeInsertUpdate(0, intAgainst, qtysplit(1), strStockPointID, "I", strDate, hidDate)
            ' ''    If ChkDateResult <> "" Then
            ' ''        Return ChkDateResult
            ' ''    End If
            ' ''End If

            'Dim stockParam() As String = strparam.Split("~")
            ''Dim strStock As String = stockParam(0) & "~" & stockParam(4) & "~" & stockParam(2) & "~" & stockParam(1)
            'Dim strStock As String = stockParam(4) & "~"  '& stockParam(2) & "~" & stockParam(1)
            'Dim ChkResult As String = CheckQtyBeforeInsertUpdate(0, strStock)
            'If ChkResult <> "" Then
            '    Return ChkResult
            'End If

            'Selvakumar -28-Mar-2011 , FormJJ,FormJJ57
            If strFormSplit(1) = 1 Then
                STRDATA = dbac.fn_concat("FormJJID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strFormSplit(2), 1)
                STRDATA &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                STRDATA &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                STRDATA &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.STOCKOUTBRANCH, 1)
                STRDATA &= dbac.fn_concat("StockOutBID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 0)
                ardata.Add(STRDATA)
                arsql.Add("SP_02509_IU_StockOutFormJJ")
                '   strResult = dbac.fn_sp_ExecuteScalar("SP_02509_IU_StockOutFormJJ", STRDATA)
            End If
            If strFormSplit(3) = 1 Then
                STRDATA = dbac.fn_concat("FormJJ57F3", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strFormSplit(4), 1)
                STRDATA &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                STRDATA &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                STRDATA &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.STOCKOUTBRANCH, 1)
                STRDATA &= dbac.fn_concat("StockOutBID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 0)
                ardata.Add(STRDATA)
                arsql.Add("SP_02510_IU_StockOutForm57F3")
                ' strResult = dbac.fn_sp_ExecuteScalar("SP_02510_IU_StockOutForm57F3", STRDATA)
            End If


            'FA_Voucher
            STRDATA = dbac.fn_concat("StockOutBID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 0)
            ardata.Add(STRDATA)
            arsql.Add("SP_01408_RaiseFA_StockOutBranch")
            '     dbac.fn_sp_ExecuteScalar("SP_01408_RaiseFA_StockOutBranch", STRDATA)

            ' ''strretval = dbac.fn_InsMasDet_RetAutos(arsql, ardata)
            'If (strretval.Trim <> "-1" And strretval.Trim <> "-100") Then
            '    sb_SessClear()
            'End If
            strretval = dbac.fn_InsMasDet_RetAutos11MDD_Session(arsql, arsqlDET, ardata, ardataDET, "StockoSP", dtSnoSummary)

            If strretval.Contains("Already Exists") Then
                Return strretval
            End If

            If strretval.IndexOf(":") >= 1 Then
                dbac.CommitDBTransaction()
                Dim strTraIDNOSplit() As String = strretval.Split(":")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.STOCKOUTBRANCH, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
                sb_SessClear()
            Else
                dbac.RollbackDBTransaction()
            End If

            Return strretval

        Catch ex As Exception
            dbac.RollbackDBTransaction()
            If ex.Message.Contains("Already Exists") Then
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
            Dim strSOBNoID As String = ""
            'Selvakumar 30-Mar-2011
            Dim qtysplit() As String = strparam.Split("?")
            Dim qty() As String = qtysplit(1).Split("^")
            Guidid = qty(1)
            Dim strTraNo() As String = qtysplit(0).Split("^")
            strparam = strTraNo(0)
            Dim strretval As String = ""
            Dim strretval1 As String = ""
            'Dim strTraNo() As String = strparam.Split("^")
            'strparam = strTraNo(0)
            '   Threading.Thread.Sleep(3000)
            'Selvakumar 30-Mar-2011
            Dim stocksplit() As String = strparam.Split("~")
            Dim strDate As String = dbac.fn_StrRetVal(strparam, "Date")
            Dim strstockparam As String
            strstockparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            strstockparam &= stocksplit(4)


            Dim arDr() As Data.DataRow
            strparam = dbac.fn_StrReplace(strparam, "Year", Session("finyear"))
            Dim STRDATA As String, ardata As New ArrayList, ardataDET As New ArrayList
            Dim arsql As New ArrayList
            Dim arsqlDET As New ArrayList
            Dim strSOBID() As String = strparam.Split("~")

            Dim stragains() As String = strSOBID(9).Split("$")
            Dim strdataagains = stragains(2)

            Dim strStockPointID As String = dbac.fn_StrRetVal(strparam, "StockPointID")
            Dim intVoucherID As String = dbac.fn_StrRetVal(strparam, "StockOutBID")
            dt = CType(HttpContext.Current.Session("SessSOB" & "_" & Guidid), System.Data.DataTable)

            Dim dtSnoSummary As DataTable = CType(HttpContext.Current.Session("SessStkOutBSerialNoSummary" & "_" & Guidid), DataTable)
            Dim drSno() As DataRow

            '\\***Selvakumar 30-Mar-2011
            Dim intAgainst As Integer
            Dim hidpodate As Date
            Dim astrAgainst() As String = strparam.Split("~")
            Dim astrAgainst2() As String = astrAgainst(9).Split("$")
            intAgainst = CInt(astrAgainst2(2))
            Dim strErrMsgSerialNo As String = ""
            strErrMsgSerialNo = fnSerialNoHandling(intAgainst)
            If strErrMsgSerialNo <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.STOCKOUTBRANCH, intVoucherID, strTraNo(1), 2, strErrMsgSerialNo)
                Return strErrMsgSerialNo
            End If

            Dim astrpodate() As String = astrAgainst(2).Split("$")
            hidpodate = CDate(astrpodate(2))
            Dim strStockOutBID As String = dbac.fn_StrRetVal(strparam, "StockOutBID")
            Dim ChkResult As String = CheckQtyBeforeInsertUpdate(strStockOutBID, intAgainst, qtysplit(1), strStockPointID, "U", strDate)
            If ChkResult <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.STOCKOUTBRANCH, intVoucherID, strTraNo(1), 2, ChkResult)
                Return ChkResult
            End If

            Dim strAgainst As String = dbac.fn_StrRetVal(strparam, "Against")
            If strAgainst = 2 Then
                Dim hidDate As Date = dbac.fn_StrRetVal(strparam, "Date")
                Dim ChkDateResult As String = CheckDateBeforeInsertUpdate(strStockOutBID, intAgainst, qtysplit(1), strStockPointID, "U", strDate, hidDate)
                If ChkDateResult <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.STOCKOUTBRANCH, intVoucherID, strTraNo(1), 2, ChkDateResult)
                    Return ChkDateResult
                End If
            End If
            'Selvakumar 30-Mar-2011***//

            Dim totalqty As Decimal = 0
            Dim totalamt As Decimal = 0

            If (Not HttpContext.Current.Session("SessSOB" & "_" & Guidid) Is Nothing) Then
                Dim j As Integer
                Dim dvCostPrice() As DataRow
                dvCostPrice = dbac.fn_UpdateDetail_Dt_DX(dt)
                For intIndex = 0 To dvCostPrice.Length - 1
                    STRDATA = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("branchid"), 1)
                    STRDATA &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strStockPointID, 1)
                    STRDATA &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                    STRDATA &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("FinYear"), 1)
                    STRDATA &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                    STRDATA &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvCostPrice(intIndex)("ItemID"), 0)
                    'STRDATA &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, voucherID(2), 1)
                    'STRDATA &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.QUOTATION, 0)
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

                dt = CType(HttpContext.Current.Session("SessSOB" & "_" & Guidid), System.Data.DataTable)
                For j = 0 To dt.Rows.Count - 1
                    totalqty += dt.Rows(j)("Qty")
                    totalamt += dt.Rows(j)("Qty") * dt.Rows(j)("Rate")
                    'totalamt += dt.Rows(j)("Qty") * dsCostPrice.Tables("CostRate" & CStr(j)).Rows(0)("CostPrice")
                Next

                If (Not HttpContext.Current.Session("SessSOB" & "_" & Guidid) Is Nothing) Then
                    dt = CType(HttpContext.Current.Session("SessSOB" & "_" & Guidid), System.Data.DataTable)
                    If dt.Rows.Count > 0 Then
                        arDr = dbac.fn_UpdateDetail_Dt_DX(dt)
                        For intj = 0 To arDr.Length - 1
                            If CInt(arDr(intj)("Rate")) <= 0 Then
                                strretval1 &= arDr(intj)("Partnumber") & " - Rate Should be > Zero" & Chr(13) & "Please Check the Stock Qty"
                            End If
                        Next
                        If strretval1 <> "" Then
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.STOCKOUTBRANCH, intVoucherID, strTraNo(1), 2, strretval1)
                            Return strretval1
                        End If
                    End If
                End If

                dbac.OpenDatabase()
                dbac.BeginDBTransaction()


              

                strparam = dbac.fn_StrReplace(strparam, "BranchID", HttpContext.Current.Session("BranchID"))
                strparam = dbac.fn_StrReplace(strparam, "TotalQuantity", totalqty)
                strparam = dbac.fn_StrReplace(strparam, "TotalAmount", totalamt)
                strparam &= dbac.fn_concat("UpdatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDt(Session("timeoffset")), 1)
                strparam &= dbac.fn_concat("Updated_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, HttpContext.Current.Session("empid"), 0)

                'strparam = strparam.Replace("TQty", totalqty)
                'strparam = strparam.Replace("TAmount", totalamt)

                ardata.Add(strparam)
                arsql.Add("SP_00852_U_SOBranch")
                '  strretval1 = dbac.fn_sp_ExecuteScalar("SP_00852_U_SOBranch", strparam)


                Dim strDelID() As String
                Dim strDelParam As String
                Dim strDeleteRow() As Data.DataRow
                Dim dtDel As DataTable
                Dim strparamdel As String
                If (Not HttpContext.Current.Session("SessStkOutBSerialNoSummary" & "_" & Guidid) Is Nothing) Then
                    dtDel = CType(HttpContext.Current.Session("SessStkOutBSerialNoSummary" & "_" & Guidid), DataTable)
                    If dtDel.Rows.Count > 0 Then
                        strDeleteRow = dtDel.Select("ICURRENT_AMD='D'")
                        For inti = 0 To strDeleteRow.Length - 1
                            Dim strHserialID As String = strDeleteRow(inti)("HSerialID")
                            strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strHserialID, 1)
                            strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txStockOut_Branches_SerialNos", 0)
                            '   strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel)
                            ardata.Add(strparamdel)
                            arsql.Add("Usp_00003_D_SerialHistory")
                        Next
                    End If
                End If

                If (Not HttpContext.Current.Session("SessStkOutSerialNoID" & "_" & Guidid) Is Nothing) Then
                    strDelParam = HttpContext.Current.Session("SessStkOutSerialNoID" & "_" & Guidid)
                    strDelID = strDelParam.Split(",")
                    Dim strPrevDelid As String = ""
                    For inti = 0 To strDelID.Length - 1
                        If strPrevDelid <> strDelID(inti) Then
                            strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDelID(inti), 1)
                            strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txStockOut_Branches_SerialNos", 0)
                            ' strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel)
                            ardata.Add(strparamdel)
                            arsql.Add("Usp_00003_D_SerialHistory")
                            strPrevDelid = strDelID(inti)
                        End If
                    Next
                End If


                If (Not HttpContext.Current.Session("SessSOBID" & "_" & Guidid) Is Nothing) Then
                    Dim strSODdel As String
                    Dim strDelsplit() As String
                    strSODdel = CType(HttpContext.Current.Session("SessSOBID" & "_" & Guidid), String)
                    If strSODdel.Trim <> "" Then
                        strDelsplit = strSODdel.Split(",")
                        For inti = 0 To UBound(strDelsplit)
                            strSODdel = dbac.fn_concat("StockOutBDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDelsplit(inti), 0)
                            ardata.Add(strSODdel)
                            arsql.Add("SP_00858_D_SOBranchDet")
                            ' strResult = dbac.fn_sp_ExecuteScalar("SP_00858_D_SOBranchDet", strSODdel)
                        Next
                    End If
                End If

                Dim arDrItemDet() As Data.DataRow
                arDrItemDet = dbac.fn_UpdateDetail_Dt_DX(dt)
                For inti = 0 To arDrItemDet.Length - 1
                    Dim strID As String, strDetID As String
                    If strdataagains = 2 Then
                        If IsDBNull(arDrItemDet(inti)("RQID")) Then
                            strID = ""
                        ElseIf CStr(arDrItemDet(inti)("RQID")) = "0" Or CStr(arDrItemDet(inti)("RQID")) = "" Then
                            strID = ""
                        Else
                            strID = arDrItemDet(inti)("RQID")
                        End If

                        If IsDBNull(arDrItemDet(inti)("RQItem_RQDetailId_id")) Then
                            strDetID = ""
                        ElseIf CStr(arDrItemDet(inti)("RQItem_RQDetailId_id")) = "0" Or CStr(arDrItemDet(inti)("RQItem_RQDetailId_id")) = "-1" Then
                            strDetID = ""
                        Else
                            strDetID = arDrItemDet(inti)("RQItem_RQDetailId_id")
                        End If
                    Else
                        strID = ""
                        strDetID = ""
                    End If

                    STRDATA = dbac.fn_concat("StockOutBDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, arDrItemDet(inti)("StockOutBDetailID"), 1)
                    STRDATA &= strSOBID(0) & "~" ' dbac.fn_concat("StockOutBID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "autonumid", 1)
                    STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, arDrItemDet(inti)("ItemId"), 1)
                    STRDATA &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, arDrItemDet(inti)("Rate"), 1)
                    STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, arDrItemDet(inti)("Qty"), 1)
                    STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, arDrItemDet(inti)("Qty") * arDrItemDet(inti)("Rate"), 1)
                    STRDATA &= dbac.fn_concat("CostPrice", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dsCostPrice.Tables("CostRate" & CStr(inti)).Rows(0)("CostPrice"), 1)
                    STRDATA &= dbac.fn_concat("StockRequestID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strID, 1)
                    STRDATA &= dbac.fn_concat("StockRequestDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDetID, 1)
                    STRDATA &= dbac.fn_concat("Packing", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, arDrItemDet(inti)("Packing"), 0)
                    ardata.Add(STRDATA)
                    arsql.Add("SP_00853_IU_SOBranchDet")
                    ' strResult = dbac.fn_sp_ExecuteScalar("SP_00853_IU_SOBranchDet", STRDATA)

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
                                strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strStockOutBID, 1)
                                strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "Detautonumid", 1)
                                strDetData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intj)("ItemID"), 1)
                                strDetData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drSno(intj)("SerialNo"), 1)
                                strDetData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("Quantity"), 1)
                                strDetData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.STOCKOUTBRANCH, 1)
                                strDetData &= dbac.fn_concat("EHSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("EHSerialID"), 1)
                                strDetData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                strDetData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 0)
                                dSerialQty = dSerialQty + drSno(intj)("Quantity")
                                '  strResult = dbac.fn_sp_ExecuteScalar("USP_20119_IU_StockOutBranchSno", strDetData)

                                ardataDET.Add(strDetData)
                                arsqlDET.Add("USP_20119_IU_StockOutBranchSno")
                            End If
                        Next

                        If (dQty <> dSerialQty And Val(arDrItemDet(inti)("SerialNoType")) <> 3 And Val(arDrItemDet(inti)("SerialNoType")) <> 0) Then
                            strretval = "Serial No Qty does not match for " & CStr(arDrItemDet(inti)("PartNumber")) & "."
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.STOCKOUTBRANCH, intVoucherID, strTraNo(1), 2, strretval)
                            dbac.RollbackDBTransaction()
                            Return strretval
                        End If

                    End If
                Next

                ''sathish
                ''Dim strretCostRate As String = ""
                ''For inti = 0 To arDrItemDet.Length - 1
                ''    If CDbl(arDrItemDet(inti)("Rate")) < CDbl(dsCostPrice.Tables("CostRate" & CStr(inti)).Rows(0)("CostPrice")) Then
                ''        strretCostRate &= (arDrItemDet(inti)("Partnumber") & " - Sale Rate (" & arDrItemDet(inti)("Rate") & " ) Should be => than Cost Price (" & dsCostPrice.Tables("CostRate" & CStr(inti)).Rows(0)("CostPrice") & " )") & Chr(13)
                ''    End If
                ''Next
                ''If strretCostRate <> "" Then
                ''    Return strretCostRate
                ''End If

            End If

            If totalqty <= 0 Then
                strretval = "Caution: It seems you have double clicked, here after kindly click once."
            End If
            If strretval <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.STOCKOUTBRANCH, intVoucherID, strTraNo(1), 2, strretval)
                dbac.RollbackDBTransaction()
                Return strretval
            End If

            ' ''Dim stockParam() As String = strparam.Split("~")
            ' ''Dim strStock As String = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            'strStock &= stockParam(4) & "~" & stockParam(2) & "~" & stockParam(1)
            ' ''strStock = stockParam(4) & "~" ' & stockParam(2) & "~" & stockParam(1)
            ' ''Dim strSOutSplit() As String = strSOBID(0).Split("$")
            'Dim ChkResult As String = CheckQtyBeforeInsertUpdate(strSOutSplit(2), strStock)
            'If ChkResult <> "" Then
            '    Return ChkResult
            'End If

            '//******Selvakumar 27-Mar-2011
            Dim strVoucherID As String = dbac.fn_StrRetVal(strparam, "StockOutBID")
            If strTraNo(2) = 1 Then
                STRDATA = dbac.fn_concat("FormJJID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strTraNo(3), 1)
                STRDATA &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                STRDATA &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                STRDATA &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.STOCKOUTBRANCH, 1)
                STRDATA &= dbac.fn_concat("StockOutBID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 0)
                ardata.Add(STRDATA)
                arsql.Add("SP_02509_IU_StockOutFormJJ")
                ' strResult = dbac.fn_sp_ExecuteScalar("SP_02509_IU_StockOutFormJJ", STRDATA)
            Else
                If strTraNo(3) <> 0 Or strTraNo(3) <> "" Then
                    STRDATA = dbac.fn_concat("FormJJID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strTraNo(3), 1)
                    STRDATA &= dbac.fn_concat("StockOutBID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 0)
                    ardata.Add(STRDATA)
                    arsql.Add("SP_02511_D_StockOutFormJJ")
                    '  strResult = dbac.fn_sp_ExecuteScalar("SP_02511_D_StockOutFormJJ", STRDATA)
                End If
            End If

            If strTraNo(4) = 1 Then
                STRDATA = dbac.fn_concat("FormJJ57F3", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strTraNo(5), 1)
                STRDATA &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                STRDATA &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                STRDATA &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.STOCKOUTBRANCH, 1)
                STRDATA &= dbac.fn_concat("StockOutBID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 0)
                ardata.Add(STRDATA)
                arsql.Add("SP_02510_IU_StockOutForm57F3")
                '  strResult = dbac.fn_sp_ExecuteScalar("SP_02510_IU_StockOutForm57F3", STRDATA)
            Else
                If strTraNo(5) <> 0 Or strTraNo(5) <> "" Then
                    STRDATA = dbac.fn_concat("FormJJ57F3", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strTraNo(5), 1)
                    STRDATA &= dbac.fn_concat("StockOutBID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 0)
                    ardata.Add(STRDATA)
                    arsql.Add("SP_02512_D_StockOutForm57F3")
                    '   strResult = dbac.fn_sp_ExecuteScalar("SP_02512_D_StockOutForm57F3", STRDATA)
                End If
            End If

            'Selvakumar 27-Mar-2011********//

            'FA_Voucher
            STRDATA = dbac.fn_concat("StockOutBID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 0)
            ardata.Add(STRDATA)
            arsql.Add("SP_01408_RaiseFA_StockOutBranch")
            '  strResult = dbac.fn_sp_ExecuteScalar("SP_01408_RaiseFA_StockOutBranch", STRDATA)


            strSOBNoID = dbac.fn_InsMasDet_RetAutos11MDD_Session(arsql, arsqlDET, ardata, ardataDET, "StockoSP", dtSnoSummary)
            If strSOBNoID.Contains("Already Exists") Then
                Return strSOBNoID
            End If
            Dim strTraIDNOSplit() As String
            ' ''strretval = dbac.fn_sp_Execute(arsql, ardata)
            If strSOBNoID.IndexOf(":") >= 1 Then
                strTraIDNOSplit = strSOBNoID.Split(":")
                dbac.CommitDBTransaction()
                Dim strTraID As String = dbac.fn_StrRetVal(strparam, "StockOutBID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.STOCKOUTBRANCH, strTraID, strTraNo(1), 2)
                sb_SessClear()
            Else
                dbac.RollbackDBTransaction()
            End If
            Return strTraIDNOSplit(0)

        Catch ex As Exception
            dbac.RollbackDBTransaction()
            If ex.Message.Contains("Already Exists") Then
                Return ex.Message
            End If
            Return "-1"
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
        Dim strTraNo() As String = strparam.Split("^")
        strparam = strTraNo(0)
        Guidid = strTraNo(2)
        Dim strparamdel As String
        Try
            Dim strData As String = ""
            Dim ArData As New ArrayList
            Dim ArSql As New ArrayList

            If Not HttpContext.Current.Session("SessStkOutBSerialNoSummary" & "_" & Guidid) Is Nothing Then
                Dim dtSnoSummary As DataTable = CType(HttpContext.Current.Session("SessStkOutBSerialNoSummary" & "_" & Guidid), DataTable)
                If dtSnoSummary.Rows.Count > 0 Then
                    For inti = 0 To dtSnoSummary.Rows.Count - 1
                        strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtSnoSummary.Rows(inti)("HSerialID"), 1)
                        strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txStockOut_Branches_SerialNos", 0)
                        ArData.Add(strparamdel)
                        ArSql.Add("Usp_00003_D_SerialHistory")
                    Next
                End If
            End If

            ArData.Add(strparam)
            ArSql.Add("SP_00859_D_SOBranch")

            ''strReturn = (dbac.fn_sp_Execute("SP_00859_D_SOBranch", strparam))
            strReturn = (dbac.fn_sp_Execute(ArSql, ArData))

            If Not String.IsNullOrEmpty(strReturn) Then
                If strReturn.Contains("already deleted") Then
                    Return strReturn
                End If
            End If

            If strReturn <> "-1" And strReturn = "1" Then
                Dim strTraID As String = dbac.fn_StrRetVal(strparam, "StockOutBID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.STOCKOUTBRANCH, strTraID, strTraNo(1), 3)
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
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return ""
    End Function
    Sub sb_SessClear()
        HttpContext.Current.Session("SessSOBID" & "_" & Guidid) = Nothing
        HttpContext.Current.Session("SOBranchflag" & "_" & Guidid) = Nothing
        HttpContext.Current.Session("SessStkOutSerialNoID" & "_" & Guidid) = Nothing
        HttpContext.Current.Session("SessStkOutSummDelFlag" & "_" & Guidid) = Nothing
        If Not (Session("SessSOB" & "_" & Guidid) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("SessSOB" & "_" & Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessSOB" & "_" & Guidid) = dt
        End If
        If Not (Session("SessStkOutBSerialNo" & "_" & Guidid) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("SessStkOutBSerialNo" & "_" & Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessStkOutBSerialNo" & "_" & Guidid) = dt
        End If

        If Not (Session("SessStkOutBSerialNoSummary" & "_" & Guidid) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("SessStkOutBSerialNoSummary" & "_" & Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessStkOutBSerialNoSummary" & "_" & Guidid) = dt
        End If
    End Sub

    Private Function CheckQtyBeforeInsertUpdate(ByVal strSOBID As String, ByVal intAgainst As Int16, ByVal qtysplit As String, ByVal strStockPointID As String, ByVal strmode As String, ByVal strDate As String) As String
        Try
            ' Stock Checking
            Dim strMessage As String = ""
            Dim ds As New System.Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList
            Dim strparam As String = ""
            Dim strdata As String

            Dim Dvaq() As Data.DataRow
            Dim intCnt As Integer
            Dvaq = dbac.fn_UpdateDetail_Dt_X(dt)

            astrSql.Clear()
            astrData.Clear()
            astrNme.Clear()

            'Over all Stock Checking  - WithOut Date(Current Stock)
            For intCnt = 0 To Dvaq.Length - 1
                strdata = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                strdata &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 1)   'dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, stockpointid, 1)
                strdata &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                strdata &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                strdata &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                strdata &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intCnt)("ItemId"), 1)
                strdata &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strSOBID, 1)
                strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.STOCKOUTBRANCH, 0)

                astrData.Add(strdata)
                astrSql.Add("sp_00841_S_Stock")
                astrNme.Add("stock" & CStr(intCnt))
            Next

            'AsOn Date Stock Checking  - With Date(Current Stock)
            For intCnt = 0 To Dvaq.Length - 1
                strdata = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                strdata &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 1)
                strdata &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, strDate, 1)
                strdata &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                strdata &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                strdata &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intCnt)("ItemId"), 1)
                strdata &= dbac.fn_concat("VoucherModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strSOBID, 1)
                strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.STOCKOUTBRANCH, 0)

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
                            If intAgainst = 2 Then

                                If ds.Tables("stock" & CStr(intCnt)).Rows.Count > 0 Then
                                    If CDbl(ds.Tables("stock" & CStr(intCnt)).Rows(0)("Stock")) = 0 Then
                                        strMessage &= "SRNO - " & Dvaq(intCnt)("RQNO") & " - " & Dvaq(intCnt)("RQItem_RQDetailId") & " - Stock Not Available " & Chr(13)
                                    ElseIf CDbl(Dvaq(intCnt)("Qty")) > ds.Tables("stock" & CStr(intCnt)).Rows(0)("Stock") Then
                                        strMessage &= "SRNO - " & Dvaq(intCnt)("RQNO") & " - " & Dvaq(intCnt)("RQItem_RQDetailId") & " - Qty Should be < =" & ds.Tables("stock" & CStr(intCnt)).Rows(0)("Stock") & "(Current Stock)" & Chr(13)
                                    End If
                                Else
                                    strMessage &= "SRNO - " & Dvaq(intCnt)("RQNO") & " - " & Dvaq(intCnt)("RQItem_RQDetailId") & " - Stock Not Available " & Chr(13)
                                End If

                            ElseIf intAgainst = 1 Then

                                If ds.Tables("stock" & CStr(intCnt)).Rows.Count > 0 Then
                                    If CDbl(ds.Tables("stock" & CStr(intCnt)).Rows(0)("Stock")) = 0 Then
                                        strMessage &= Dvaq(intCnt)("PartNumber") & " - Stock Not Available " & Chr(13)
                                    ElseIf CDbl(Dvaq(intCnt)("Qty")) > ds.Tables("stock" & CStr(intCnt)).Rows(0)("Stock") Then
                                        strMessage &= Dvaq(intCnt)("PartNumber") & " - Qty Should be < =" & ds.Tables("stock" & CStr(intCnt)).Rows(0)("Stock") & "(Current Stock)" & Chr(13)
                                    End If
                                Else
                                    strMessage &= Dvaq(intCnt)("PartNumber") & " - Stock Not Available " & Chr(13)
                                End If

                            End If
                        Next

                        If strMessage <> "" Then
                            Return strMessage
                        End If
                    End If

                    'Date wise Stock Checking
                    For intCnt = 0 To Dvaq.Length - 1
                        If intAgainst = 2 Then

                            If ds.Tables("stockWith" & CStr(intCnt)).Rows.Count > 0 Then
                                If CDbl(Dvaq(intCnt)("Qty")) > ds.Tables("stockWith" & CStr(intCnt)).Rows(0)("Stock") Then
                                    strMessage &= "SRNO - " & Dvaq(intCnt)("RQNO") & " - " & Dvaq(intCnt)("RQItem_RQDetailId") & " - No Stock Available as on " & strDate & "(Overall Stock = " & ds.Tables("stockWithOut" & CStr(intCnt)).Rows(0)("Stock") & ")" & Chr(13)
                                End If
                            Else
                                strMessage &= "SRNO - " & Dvaq(intCnt)("RQNO") & " - " & Dvaq(intCnt)("RQItem_RQDetailId") & " - No Stock Available as on " & strDate & Chr(13)
                            End If

                        ElseIf intAgainst = 1 Then

                            If ds.Tables("stockWith" & CStr(intCnt)).Rows.Count > 0 Then
                                If CDbl(Dvaq(intCnt)("Qty")) > ds.Tables("stockWith" & CStr(intCnt)).Rows(0)("Stock") Then
                                    strMessage &= Dvaq(intCnt)("PartNumber") & " - No Stock Available as on " & strDate & "(Overall Stock = " & ds.Tables("stock" & CStr(intCnt)).Rows(0)("Stock") & ")" & Chr(13)
                                End If
                            Else
                                strMessage &= Dvaq(intCnt)("PartNumber") & " - No Stock Available as on " & strDate & Chr(13)
                            End If
                        End If

                    Next

                    If strMessage <> "" Then
                        Return strMessage
                    End If

                End If
            End If

            ' Stock Checking
            astrSql.Clear()
            astrData.Clear()
            astrNme.Clear()

            ' Quantity Received Checking
            If strSOBID <> "0" Then
                For intCnt = 0 To Dvaq.Length - 1
                    If (Dvaq(intCnt)("StockOutBDetailID") <> "0") Then
                        ds = Nothing
                        'astrSql.Clear()
                        'astrData.Clear()
                        'astrNme.Clear()

                        strdata = dbac.fn_concat("StockOutBID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strSOBID, 1)
                        strdata &= dbac.fn_concat("itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intCnt)("itemid"), 0)
                        ' astrData.Add(strdata)
                        'astrSql.Add("sp_00861_S_SOBranchQty")
                        'astrNme.Add("QtyRec")
                        'ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                        ds = dbac.fn_sp_DataSetTblNm("sp_00861_S_SOBranchQty", strdata, "QtyRec")
                        If (Not ds Is Nothing) Then
                            If ds.Tables("QtyRec").Rows.Count > 0 Then
                                If Dvaq(intCnt)("Qty") < ds.Tables("QtyRec").Rows(0)("Quantity_Received") Then
                                    ' strMessage &= " Stock OUT Branch Qty for Part Number " & Dvaq(intCnt)("PartNumber") & " should be >= " & ds.Tables("QtyRec").Rows(0)("Quantity_Received") & Chr(13)
                                    strMessage &= Chr(13) & Dvaq(intCnt)("PartNumber") & " : Qty should be >= " & ds.Tables("QtyRec").Rows(0)("Quantity_Received")
                                End If
                            End If
                        End If
                    End If
                Next
                If strMessage.Length > 0 Then
                    Return strMessage & " (Rcvd Qty @ Destination)"
                End If
            End If



            ' Quantity Received Checking

            'Selvakumar 30-Mar-2011 qty checking
            'Againts SR Checking
            If intAgainst = 2 Then
                If qtysplit = "0" Then
                    For intCnt = 0 To Dvaq.Length - 1
                        strparam = dbac.fn_concat("StockRequestDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dvaq(intCnt)("RQItem_RQDetailId_id"), 1)
                        strparam &= dbac.fn_concat("StockOutBID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strSOBID, 0)
                        astrData.Add(strparam)
                        astrSql.Add("SP_10917_S_StockOutBranchQtynew")
                        astrNme.Add(CStr(intCnt))
                    Next
                    ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                    For intCnt = 0 To Dvaq.Length - 1
                        If ds.Tables(CStr(intCnt)).Rows.Count > 0 Then
                            If strSOBID > 0 Then
                                If CDbl(ds.Tables(CStr(intCnt)).Rows(0)("MinQty")) > 0 Then
                                    If CDbl(Dvaq(intCnt)("Qty")) > CDbl(ds.Tables(CStr(intCnt)).Rows(0)("MaxQty")) Or CDbl(Dvaq(intCnt)("Qty")) < CDbl(ds.Tables(CStr(intCnt)).Rows(0)("MinQty")) Then
                                        strMessage &= "SRNO - " & Dvaq(intCnt)("RQNO") & " - " & Dvaq(intCnt)("RQItem_RQDetailId") & " Qty should be >=  " & ds.Tables(CStr(intCnt)).Rows(0)("MinQty") & " (Referred Qty) Or <= " & ds.Tables(CStr(intCnt)).Rows(0)("MaxQty") & " (Stock Request Qty)" & Chr(13)
                                    End If
                                Else
                                    If CDbl(Dvaq(intCnt)("Qty")) > CDbl(ds.Tables(CStr(intCnt)).Rows(0)("MaxQty")) Then
                                        strMessage &= "SRNO - " & Dvaq(intCnt)("RQNO") & " - " & Dvaq(intCnt)("RQItem_RQDetailId") & " Qty should be  <= " & ds.Tables(CStr(intCnt)).Rows(0)("MaxQty") & " (Stock Request Qty)" & Chr(13)
                                    End If
                                End If
                            Else
                                If CDbl(Dvaq(intCnt)("Qty")) > CDbl(ds.Tables(CStr(intCnt)).Rows(0)("MaxQty")) Then
                                    strMessage &= "SRNO - " & Dvaq(intCnt)("RQNO") & " - " & Dvaq(intCnt)("RQItem_RQDetailId") & " Qty should be  <= " & ds.Tables(CStr(intCnt)).Rows(0)("MaxQty") & " (Stock Request Qty)" & Chr(13)
                                End If
                            End If
                        End If
                    Next
                End If
            ElseIf intAgainst = 1 Then
               
            End If
            'Selvakumar 30-Mar-2011 qty checking

            Return strMessage

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    Private Function CheckDateBeforeInsertUpdate(ByVal strSOBID As String, ByVal intAgainst As Int16, ByVal qtysplit As String, ByVal strStockPointID As String, ByVal strmode As String, ByVal strDate As String, ByVal hidDate As Date) As String
        Try

            Dim strDateCH As Date
            Dim arsqldate As New ArrayList
            Dim arstrdate As New ArrayList
            Dim intCnt As Integer
            Dim strData As String = ""
            Dim strMessage As String = ""
            'Dvaq = dbac.fn_UpdateDetail_Dt_X(dt)
            With dt.DefaultView
                .Sort = "RQID"

                Dim strpoid As String = ""

                For intCnt = 0 To .Count - 1
                    ds = Nothing
                    If strpoid <> CStr(.Item(intCnt)("RQID")) Then
                        strData = dbac.fn_concat("RQID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, .Item(intCnt)("RQID"), 0)
                        arstrdate.Add(strData)
                        arsqldate.Add("SP_10918_S_StockOutBranchDate")
                        strpoid = CStr(.Item(intCnt)("RQID"))
                    End If
                Next

                strpoid = ""

                ds = dbac.fn_sp_DataSet(arsqldate, arstrdate)
                Dim IntIndex As Integer = 0
                For intCnt = 0 To .Count - 1
                    If strpoid <> CStr(.Item(intCnt)("RQID")) Then
                        If hidDate < CDate(ds.Tables(CStr(IntIndex)).Rows(0)("DCDate")) Then
                            strMessage &= CStr(.Item(intCnt)("RQNO")) & "/ " & Format(CDate(CStr(ds.Tables(CStr(IntIndex)).Rows(0)("DCDate"))), "dd-MMM-yyyy") & ","
                        End If
                        IntIndex = IntIndex + 1
                        strpoid = CStr(.Item(intCnt)("RQID"))
                    End If
                Next
            End With
            If (strMessage.Length > 0) Then
                Return "Voucher Date Should be > = Stock Request Date (No " & Left(strMessage, strMessage.Length - 1) & " )"
            End If

            Return strMessage

        Catch ex As Exception
            Return ex.Message.ToString
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fn_GetItemData(ByVal strparam As String) As String
        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim retstring As String = ""
            Dim strItem As String = ""
            Dim struom As String = ""
            Dim intSerialNoType As Integer

            strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 0)
            ds = dbac.fn_sp_DataSetTblNm("sp_00854_S_ItemsDet", strparam, "stockitemdet")
            Dim intItemid As Integer = 0

            Dim intuomid As Integer
            Dim dblUOMScale As Double
            Dim intqty As Integer
            Dim dblRate As Double = 0
            Dim strSerialNoName As String = ""

            If Not ds Is Nothing Then

                If (ds.Tables("stockitemdet").Rows.Count > 0) Then
                    strItem = RepNull(ds.Tables("stockitemdet").Rows(0)("itemname"))
                    intItemid = RepNull(ds.Tables("stockitemdet").Rows(0)("itemid"))
                    intqty = "0"
                    dblRate = ds.Tables("stockitemdet").Rows(0)("SaleRate")
                    struom = RepNull(ds.Tables("stockitemdet").Rows(0)("UOMName"))
                    intuomid = RepNull(ds.Tables("stockitemdet").Rows(0)("UOMId"))
                    dblUOMScale = RepNull(ds.Tables("stockitemdet").Rows(0)("uomscale"))
                    intSerialNoType = RepNull(ds.Tables("stockitemdet").Rows(0)("SerialNoType"))
                    strSerialNoName = ds.Tables(0).Rows(0)("SerialNoName")
                    '  dblAmount = RepNull(ds.Tables("stockitemdet").Rows(0)("uomscale"))
                End If
            End If
            retstring = strItem & "^" & intItemid & "^" & intqty & "^" & dblRate & "^" & struom & "^" & intuomid & "^" & dblUOMScale & "^" & intSerialNoType & "^" & strSerialNoName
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

    <WebMethod(EnableSession:=True)> _
       Public Function GetCostPrice(ByVal strParam As String) As String

        Try
            Dim strItemID As String = dbac.fn_StrRetVal(strParam, "itemID")
            Dim strQty As String = dbac.fn_StrRetVal(strParam, "Qty")
            Dim strStockPointID As String = dbac.fn_StrRetVal(strParam, "StockPointID")
            Dim strVoucherID As String = dbac.fn_StrRetVal(strParam, "VoucherID")
            Dim strData As String = ""
            Dim retstring As String = ""
            Dim strCurrentStock As String = ""
            Dim strCurrentCostPrice As String = 0

            strData = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
            strData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 1)
            strData &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
            strData &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
            strData &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            strData &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strItemID, 1)
            strData &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strVoucherID, 1)
            strData &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.STOCKOUTBRANCH, 0)
            arCdata.Add(strData)
            arCsql.Add("sp_00841_S_Stock")
            arCTName.Add("stock")
            ds = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)

            arCdata.Clear()
            arCsql.Clear()
            arCTName.Clear()

            strData = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            strData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 1)
            strData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strItemID, 1)
            strData &= dbac.fn_concat("SalQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, strQty, 1)
            If ds.Tables("stock").Rows.Count > 0 Then
                strData &= dbac.fn_concat("StockQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ds.Tables("stock").Rows(0)("Stock"), 0)
                strCurrentStock = ds.Tables("stock").Rows(0)("Stock")
            Else
                strData &= dbac.fn_concat("StockQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 0)
                strCurrentStock = 0
            End If

            arCdata.Add(strData)
            arCsql.Add("SP_10262_S_CostPriceValue")
            arCTName.Add("CostRate")
            ds = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)
            If ds.Tables("CostRate").Rows.Count > 0 Then
                strCurrentCostPrice = ds.Tables("CostRate").Rows(0)("CostPrice")
            End If
            retstring = strCurrentCostPrice & "," & strCurrentStock
            Return retstring

        Catch ex As Exception
            Return ex.Message.ToString
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function GetCommanRate(ByVal strparam As String) As String
        Try
            Dim strData As String = ""
            Dim retstring As String = ""
            strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 0)
            ds = dbac.fn_sp_DataSetTblNm("sp_02201_s_CommanSaleRate", strparam, "CommanSalRate")
            retstring = ds.Tables("CommanSalRate").Rows(0)("SALERATE")
            Return retstring
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnGetRQNOList(ByVal searchtext As String, ByVal hidid As String, ByVal STRDATE As String, ByVal intbranch As Integer) As String
        Try
            Dim ds As DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            Dim cv As New ConvertDtToStr
            Dim strparam As String
            Dim ret As String = ""

            strparam = dbac.fn_concat("No", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 1)
            strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, STRDATE, 1)
            strparam &= dbac.fn_concat("BranchID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("FinYear"), 1)
            strparam &= dbac.fn_concat("StockOutBID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidid, 1)
            strparam &= dbac.fn_concat("BrID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intbranch, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_10921_S_StockRequestNO", strparam, "RQNO")
            If Not ds Is Nothing Then
                ret = cv.ConvertDtToStr(ds.Tables("RQNO"), "ReqNo", "StockRequestID")
            End If

            Return ret
        Catch ex As Exception
            Return ""
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnGetPartNumberList(ByVal searchtext As String, ByVal SrID As Integer, ByVal hidid As Integer) As String
        Dim strparam As String
        Dim cv As New ConvertDtToStr
        Dim ret As String = ""
        strparam = dbac.fn_concat("StockOutBID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidid, 1)
        strparam &= dbac.fn_concat("StockRequestID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, SrID, 1)
        strparam &= dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 0)
        ds = dbac.fn_sp_DataSetTblNm("SP_10914_S_StockRequestItem", strparam, "AG")
        If Not ds Is Nothing Then
            ret = cv.ConvertDtToStr(ds.Tables("AG"), "PartNumber", "StockRequestDetailID")
        End If
        Return ret
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function GetItemNameData(ByVal searchtext As String, ByVal SrID As Integer, ByVal hidid As Integer, ByVal intAgainst As Integer) As String
        Dim strparam As String
        Dim cv As New ConvertDtToStr
        Dim ret As String = ""

        If intAgainst = 1 Then
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            strparam &= dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_10304_s_ItemName", strparam, "AG")
            If Not ds Is Nothing Then
                ret = cv.ConvertDtToStr(ds.Tables("AG"), "Item", "ItemID")
            End If
        ElseIf intAgainst = 2 Then
            strparam = dbac.fn_concat("StockOutBID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidid, 1)
            strparam &= dbac.fn_concat("StockRequestID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, SrID, 1)
            strparam &= dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_10914_S_StockRequestItemName", strparam, "AG")
            If Not ds Is Nothing Then
                ret = cv.ConvertDtToStr(ds.Tables("AG"), "Item", "StockRequestDetailID")
            End If
        End If

        
        Return ret
    End Function

    '<WebMethod(EnableSession:=True)> _
    '   Public Function fnGetPartNumberList(ByVal searchtext As String, ByVal no As String, ByVal hidid As Integer) As String
    '    Dim strparam As String
    '    Dim strdata, strsplit
    '    Dim cv As New ConvertDtToStr
    '    Dim ret As String = ""

    '    strsplit = no.Split("/")
    '    strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(0), 1)
    '    'strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)

    '    If InStr(no, "/") Then
    '        strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(1), 1)
    '    Else
    '        strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
    '    End If
    '    'strparam &= dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, supplierid, 1)
    '    strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("BranchID"), 1)
    '    strparam &= dbac.fn_concat("StockOutBID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidid, 1)
    '    strparam &= dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 0)
    '    'ds = dbac.fn_sp_DataSetTblNm("SP_10914_S_StockRequestItem", strparam, "AG")
    '    ds = dbac.fn_sp_DataSetTblNm("SP_10920_S_StockRequestItem", strparam, "AG")
    '    If Not ds Is Nothing Then
    '        ret = cv.ConvertDtToStr(ds.Tables("AG"), "PartNumber", "StockRequestDetailID")
    '    End If
    '    Return ret
    'End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fn_GetStockRequestpartnoDet(ByVal strparam As String) As String
        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim retstring As String = ""
            strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_10916_S_SRItemDet", strparam, "SRITDetail")

            Dim strName As String = ""
            Dim struom As String = ""
            Dim intitemid As Integer
            Dim intUomid As Integer
            Dim intSRDetaiID As Integer
            Dim dbluomScale As Double
            Dim intQty As Double
            Dim dblRate As Double = 0
            Dim intSerialNoType As Integer
            Dim strSerialNoName As String = ""

            If Not ds Is Nothing Then
                If (ds.Tables("SRITDetail").Rows.Count > 0) Then
                    intSRDetaiID = RepNull(ds.Tables("SRITDetail").Rows(0)("StockRequestDetailID"))
                    strName = RepNull(ds.Tables("SRITDetail").Rows(0)("itemname"))
                    intitemid = RepNull(ds.Tables("SRITDetail").Rows(0)("itemid"))
                    intQty = RepNull(ds.Tables("SRITDetail").Rows(0)("Deliverable_Qty"))
                    dblRate = ds.Tables("SRITDetail").Rows(0)("SaleRate")
                    intUomid = RepNull(ds.Tables("SRITDetail").Rows(0)("UOMID"))
                    struom = RepNull(ds.Tables("SRITDetail").Rows(0)("uomname"))
                    dbluomScale = RepNull(ds.Tables("SRITDetail").Rows(0)("UOMScale"))
                    intSerialNoType = RepNull(ds.Tables("SRITDetail").Rows(0)("SerialNoType"))
                    strSerialNoName = ds.Tables("SRITDetail").Rows(0)("SerialNoName")
                End If
            End If
            retstring = intSRDetaiID & "^" & strName & "^" & intitemid & "^" & intQty & "^" & dblRate & "^" & intUomid & "^" & struom & "^" & dbluomScale & "^" & intSerialNoType & "^" & strSerialNoName
            Return retstring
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
    Public Function fnSerialNoHandling(ByVal intAgainst As Integer) As String
        Try
            Dim dsSerial As New DataSet
            Dim intIndexi As Integer
            Dim intIndexj As Integer
            Dim bolSer As Boolean = False
            Dim strErrMsg As String = ""
            Dim strData As String = ""
            Dim arSql As New ArrayList
            Dim arData As New ArrayList
            Dim arTabNme As New ArrayList

            Dim dtSOB As DataTable
            dtSOB = CType(HttpContext.Current.Session("SessSOB" & "_" & Guidid), DataTable)
            Dim dtSerialnoSummary As DataTable = CType(HttpContext.Current.Session("SessStkOutBSerialNoSummary" & "_" & Guidid), System.Data.DataTable)
            'SerialNoType
            Dim drSOB() As DataRow
            drSOB = dtSOB.Select("SerialNoType <>" & 0 & " AND ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
            For intIndexi = 0 To drSOB.Length - 1
                For intIndexj = 0 To dtSerialnoSummary.Rows.Count - 1
                    If CInt(drSOB(intIndexi)("ItemId")) = CInt(dtSerialnoSummary.Rows(intIndexj)("ItemId")) Then
                        bolSer = True
                        Exit For
                    End If
                Next
                If bolSer = False Then
                    If intAgainst = 1 Then
                        strErrMsg &= "This '" & drSOB(intIndexi)("PartNumber") & "' Item Should be Serial No " & Chr(13)
                    Else
                        strErrMsg &= "This " & drSOB(intIndexi)("RQNO") & "- '" & drSOB(intIndexi)("PartNumber") & "' Should be Serial No " & Chr(13)
                    End If
                End If
                bolSer = False
            Next

            If strErrMsg <> "" Then
                Return strErrMsg
            Else
                Return ""
            End If
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
End Class
