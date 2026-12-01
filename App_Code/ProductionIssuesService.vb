Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class ProductionIssuesService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    'Dim dbac As New DBAccess.DBAccess()
    Dim dbac As New ClsDBAccess.ClsDBAccess
    Dim strerrmsg As String
    Dim ds As DataSet
    Dim jobid As Integer
    Dim objProdIss As ProductionIssuesService
    Dim lngSearchList As New SearchList
    Dim Guidid As String = ""
    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Try
            Dim strretval As String = ""

            If strparam = "" Then
                Return ""
            End If
            Dim strFormSplit() As String = strparam.Split("^")
            Dim QtyOverRide = Split(strparam, "^")
            strparam = ""
            'strparam = QtyOverRide(0)
            strparam = strFormSplit(0)
            Guidid = QtyOverRide(5)

            Dim dt As System.Data.DataTable

            Dim STRDATA As String

            Dim ardata As New ArrayList
            Dim arsql As New ArrayList
            Dim arsqlDET As New ArrayList
            Dim ardataDET As New ArrayList
            Dim intIndex As Integer

            Dim strAgainst
            Dim strCurrentStock As String = ""
            Dim strUOMQtyResult() As String


            Dim arCdata As New ArrayList
            Dim arCsql As New ArrayList
            Dim arCTName As New ArrayList

            Dim dsStock As New DataSet
            Dim dsRMStock As New DataSet
            Dim dsCostPrice As New DataSet
            Dim dsTransCostPrice As New DataSet

            Dim StockPointID As String = dbac.fn_StrRetVal(strparam, "StockPointID")
            Dim strDate As String = dbac.fn_StrRetVal(strparam, "Date")
            Dim dvCostPrice() As DataRow

            Dim strparamUOM As String = ""
            Dim strparam2 As String = ""
            Dim StrCostPrice As String = ""

            Dim intPIssueID As Integer
            Dim intPIssueDetID As Integer

            Dim StrValJJ As String
            Dim dtSno As DataTable
            If (Not HttpContext.Current.Session("SessProductionIss" & "_" & Guidid) Is Nothing) Then
                Dim j As Integer
                Dim totalqty As Decimal = 0

                Dim STRDATA1 As String
                Dim strSP As String

                Dim SOID = Split(strparam, "~")
                STRDATA = SOID(7)

                strSP = SOID(10)
                Dim strStockPoint = Split(strSP, "$")

                dt = CType(HttpContext.Current.Session("SessProductionIss" & "_" & Guidid), System.Data.DataTable)

                dtSno = CType(HttpContext.Current.Session("DT_PIssuesSNoSummary" & "_" & Guidid), DataTable)
                Dim drSno() As DataRow
                drSno = dbac.fn_UpdateDetail_Dt_DX(dtSno)

                For j = 0 To dt.Rows.Count - 1
                    totalqty += dt.Rows(j)("Qty")
                Next

                STRDATA1 = SOID(11)
                strAgainst = Split(STRDATA1, "$")

                Dim dtQtyCheck As New DataTable
                Dim drQtyCheck As DataRow()
                Dim drStock() As DataRow
                Dim intLoop As Integer
                dtQtyCheck.Columns.Add("PartNumber")
                dtQtyCheck.Columns.Add("Item")
                dtQtyCheck.Columns.Add("ItemId")
                dtQtyCheck.Columns.Add("Qty")
                dtQtyCheck.Columns.Add("UOMId")
                dtQtyCheck.Columns.Add("TransUOMID")
                dtQtyCheck.Columns.Add("TransQty")
                dtQtyCheck.Columns.Add("SPGravity")
                dtQtyCheck.Columns.Add("ICURRENT_AMD")
                dtQtyCheck.AcceptChanges()

                For intLoop = 0 To dt.Rows.Count - 1
                    drQtyCheck = dtQtyCheck.Select("ItemID = " & dt.Rows(intLoop)("ItemID"))

                    If drQtyCheck.Length > 0 Then
                        drQtyCheck(0)("Qty") = Val(drQtyCheck(0)("Qty")) + Val(dt.Rows(intLoop)("Qty"))
                    Else
                        Dim drRow As DataRow
                        drRow = dtQtyCheck.NewRow

                        drRow("PartNumber") = dt.Rows(intLoop)("PartNumber")
                        drRow("Item") = dt.Rows(intLoop)("Item")
                        drRow("ItemId") = dt.Rows(intLoop)("ItemId")
                        drRow("Qty") = dt.Rows(intLoop)("Qty")
                        drRow("UOMId") = dt.Rows(intLoop)("UOMId")
                        drRow("TransUOMID") = dt.Rows(intLoop)("TransUOMID")
                        drRow("TransQty") = dt.Rows(intLoop)("TransQty")
                        drRow("SPGravity") = dt.Rows(intLoop)("SPGravity")
                        drRow("ICURRENT_AMD") = dt.Rows(intLoop)("ICURRENT_AMD")
                        dtQtyCheck.Rows.Add(drRow)
                    End If
                    dtQtyCheck.AcceptChanges()
                Next

                If Not dtQtyCheck Is Nothing Then
                    drStock = dbac.fn_UpdateDetail_Dt_DX(dtQtyCheck)
                End If


                For intIndex = 0 To drStock.Length - 1
                    strparam2 = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                    strparam2 &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, StockPointID, 1)
                    strparam2 &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDt(Session("timeoffset")), 1)
                    strparam2 &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                    strparam2 &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                    strparam2 &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drStock(intIndex)("ItemId"), 1)
                    strparam2 &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                    strparam2 &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.MFGPRODUCTIONISSUES, 1)
                    strparam2 &= dbac.fn_concat("For_Voucher", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)

                    arCdata.Add(strparam2)
                    arCsql.Add("sp_00841_S_Stock")
                    arCTName.Add("stock" & CStr(intIndex))
                Next

                'AsOn Date Stock Checking  - With Date(Current Stock)
                For intIndex = 0 To drStock.Length - 1
                    strparam2 = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                    strparam2 &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, StockPointID, 1)
                    strparam2 &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, strDate, 1)
                    strparam2 &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                    strparam2 &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                    strparam2 &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drStock(intIndex)("ItemId"), 1)
                    strparam2 &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                    strparam2 &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.MFGPRODUCTIONISSUES, 1)
                    strparam2 &= dbac.fn_concat("For_Voucher", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)

                    arCdata.Add(strparam2)
                    arCsql.Add("sp_00841_S_Stock")
                    arCTName.Add("AsOnDatestock" & CStr(intIndex))
                Next

                If arCsql.Count > 0 Then
                    dsStock = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)
                    If Not dsStock Is Nothing Then
                        strerrmsg = ""
                        'Date wise Stock Checking
                        For intIndex = 0 To drStock.Length - 1
                            If dsStock.Tables("AsOnDatestock" & CStr(intIndex)).Rows.Count > 0 Then

                                If dsStock.Tables("AsOnDatestock" & CStr(intIndex)).Rows(0)("stock") > 0 Then

                                    If (drStock(intIndex)("UOMId") <> drStock(intIndex)("TransUOMID")) Then
                                        If (drStock(intIndex)("TransUOMID")) = 1 Then
                                            strparamUOM = dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 2, 1)
                                        ElseIf (drStock(intIndex)("TransUOMID")) = 2 Then
                                            strparamUOM = dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1)
                                        End If
                                        strparamUOM &= dbac.fn_concat("Qty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dsStock.Tables("AsOnDatestock" & CStr(intIndex)).Rows(0)("Stock"), 1)
                                        strparamUOM &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, "", 1)
                                        strparamUOM &= dbac.fn_concat("SPGravity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drStock(intIndex)("SPGravity"), 0)

                                        strUOMQtyResult = Split(GetConvUOMResult1(strparamUOM), "^")
                                        If strUOMQtyResult.Length > 0 Then strCurrentStock = strUOMQtyResult(0)
                                    Else
                                        strCurrentStock = dsStock.Tables("AsOnDatestock" & CStr(intIndex)).Rows(0)("Stock")
                                    End If

                                    If CDbl(strCurrentStock) < CDbl(drStock(intIndex)("Qty")) Then
                                        strerrmsg &= drStock(intIndex)("Partnumber") & ": Qty Should be <=" & strCurrentStock & "(Total Stock)" & Chr(13)
                                    End If

                                Else
                                    strerrmsg &= drStock(intIndex)("Partnumber") & " - No Stock Available as on " & strDate & Chr(13)
                                End If
                            Else
                                strerrmsg &= drStock(intIndex)("Partnumber") & " - No Stock Available " & Chr(13)
                            End If
                        Next

                        If (strerrmsg <> "") Then
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.MFGPRODUCTIONISSUES, "", "", 1, strerrmsg)
                            Return strerrmsg
                        End If

                        'OverAll Stock Checking
                        intIndex = 0
                        For intIndex = 0 To drStock.Length - 1
                            If dsStock.Tables("stock" & CStr(intIndex)).Rows.Count > 0 Then
                                If dsStock.Tables("stock" & CStr(intIndex)).Rows(0)("Stock") > 0 Then
                                    If (drStock(intIndex)("UOMId") <> drStock(intIndex)("TransUOMID")) Then
                                        If (drStock(intIndex)("TransUOMID")) = 1 Then
                                            strparamUOM = dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 2, 1)
                                        ElseIf (drStock(intIndex)("TransUOMID")) = 2 Then
                                            strparamUOM = dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1)
                                        End If
                                        strparamUOM &= dbac.fn_concat("Qty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dsStock.Tables("stock" & CStr(intIndex)).Rows(0)("Stock"), 1)
                                        strparamUOM &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, "", 1)
                                        strparamUOM &= dbac.fn_concat("SPGravity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drStock(intIndex)("SPGravity"), 0)
                                        strUOMQtyResult = Split(GetConvUOMResult1(strparamUOM), "^")
                                        If strUOMQtyResult.Length > 0 Then strCurrentStock = strUOMQtyResult(0)
                                    Else
                                        strCurrentStock = dsStock.Tables("stock" & CStr(intIndex)).Rows(0)("Stock")
                                    End If
                                    If CDbl(strCurrentStock) < CDbl(drStock(intIndex)("Qty")) Then
                                        strerrmsg &= drStock(intIndex)("Partnumber") & ": Qty Should be <=" & strCurrentStock & "(Total Stock)" & Chr(13)
                                    End If
                                Else
                                    strerrmsg &= drStock(intIndex)("Partnumber") & "- No stock Available" & Chr(13)
                                End If
                            Else
                                strerrmsg &= drStock(intIndex)("Partnumber") & "- No stock Available" & Chr(13)
                            End If
                        Next

                        If (strerrmsg <> "") Then
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.MFGPRODUCTIONISSUES, "", "", 1, strerrmsg)
                            Return strerrmsg
                        End If
                    End If
                End If


                'Issue Date check against ApprovalDate 03-Oct-2011 Ramakrishnan
                Dim strMessage As String = ""
                If (QtyOverRide(3) <> "") Then
                    Dim strJobID As String = ""
                    Dim arsqldate As New ArrayList
                    Dim arstrdate As New ArrayList
                    Dim dsDate As DataSet
                    strJobID = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, QtyOverRide(3), 0)
                    arstrdate.Add(strJobID)
                    arsqldate.Add("USP_00054_S_JobApprovalDate")

                    dsDate = dbac.fn_sp_DataSet(arsqldate, arstrdate)
                    If Not dsDate Is Nothing Then
                        Dim inti As Integer = 0
                        If dsDate.Tables(0).Rows(0)("JobApprovalDate") Is System.DBNull.Value <> True Then
                            If CDate(strDate) < CDate(dsDate.Tables(0).Rows(0)("JobApprovalDate")) Then
                                strMessage &= "Production Issue Date should be >= Job ApprovedDate " & "/" & dsDate.Tables(0).Rows(0)("JobApprovalDate")
                            End If
                        End If
                    End If
                End If

                If (strMessage <> "") Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.MFGPRODUCTIONISSUES, "", "", 1, strMessage)
                    Return strMessage
                End If

                'If strAgainst(2) = "1" And QtyOverRide(2) = "0" Then
                '    arCdata.Clear()
                '    arCsql.Clear()
                '    arCTName.Clear()
                '    intIndex = 0
                '    strparam2 = ""
                '    For intIndex = 0 To dvCostPrice.Length - 1
                '        strparam2 = dbac.fn_concat("ProdIssId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                '        strparam2 &= dbac.fn_concat("JobId", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dvCostPrice(intIndex)("JobId"), 1)
                '        strparam2 &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dvCostPrice(intIndex)("ItemId"), 0)
                '        arCdata.Add(strparam2)
                '        arCsql.Add("SP_10417_S_RawMaterialPlanQty")
                '        arCTName.Add("RmStock" & CStr(intIndex))
                '    Next
                '    dsRMStock = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)
                '    intIndex = 0
                '    If Not dsRMStock Is Nothing Then
                '        For intIndex = 0 To dvCostPrice.Length - 1
                '            If dsRMStock.Tables("RmStock" & CStr(intIndex)).Rows.Count > 0 Then
                '                If dsRMStock.Tables("RmStock" & CStr(intIndex)).Rows(0)("RMPlanQty") > 0 Then
                '                    If (dvCostPrice(intIndex)("UOMId") <> dvCostPrice(intIndex)("TransUOMID")) Then
                '                        strCurrentStock = dsRMStock.Tables("RmStock" & CStr(intIndex)).Rows(0)("RMPlanQty")
                '                    Else
                '                        strCurrentStock = dsRMStock.Tables("RmStock" & CStr(intIndex)).Rows(0)("RMPlanTransQty")
                '                    End If
                '                    If CDbl(strCurrentStock) < CDbl(dvCostPrice(intIndex)("Qty")) Then
                '                        strerrmsg &= "Part Number:" & dvCostPrice(intIndex)("Partnumber") & "Quantity Should be <=" & strCurrentStock & "(Total Plan Quantity)" & Chr(13)
                '                    End If
                '                Else
                '                    strerrmsg &= dvCostPrice(intIndex)("Partnumber") & " - No Stock Available" & Chr(13)
                '                End If

                '            End If
                '        Next
                '        If (strerrmsg <> "") Then
                '            Return strerrmsg
                '        End If
                '    End If

                'End If

                intIndex = 0
                For intIndex = 0 To drStock.Length - 1
                    StrCostPrice = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
                    StrCostPrice &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, StockPointID, 1)
                    StrCostPrice &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drStock(intIndex)("ItemId"), 1)
                    StrCostPrice &= dbac.fn_concat("SalQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drStock(intIndex)("TransQty"), 1)

                    If dsStock.Tables("stock" & CStr(intIndex)).Rows.Count > 0 Then
                        StrCostPrice &= dbac.fn_concat("StockQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dsStock.Tables("stock" & CStr(intIndex)).Rows(0)("Stock"), 0)
                    Else
                        StrCostPrice &= dbac.fn_concat("StockQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 0)
                    End If
                    arCdata.Add(StrCostPrice)
                    arCsql.Add("SP_10262_S_CostPriceValue_WOT")
                    arCTName.Add("CostRate" & CStr(drStock(intIndex)("ItemId")))
                Next

                dsCostPrice = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)

                'TransCostprice
                intIndex = 0
                Dim strTransCostPrice() As String
                strparamUOM = ""
                Dim TransCost As New Collection
                Dim BaseCost As New Collection

                For intIndex = 0 To drStock.Length - 1
                    BaseCost.Add(dsCostPrice.Tables("CostRate" & CStr(drStock(intIndex)("ItemId"))).Rows(0)("CostPrice"), "_" & drStock(intIndex)("ItemId"))

                    If (drStock(intIndex)("UOMId") <> drStock(intIndex)("TransUOMID")) Then
                        If (drStock(intIndex)("TransUOMID")) = 1 Then
                            strparamUOM = dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 2, 1)
                        ElseIf (drStock(intIndex)("TransUOMID")) = 2 Then
                            strparamUOM = dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1)
                        End If
                        strparamUOM &= dbac.fn_concat("Qty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 1)
                        strparamUOM &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dsCostPrice.Tables("CostRate" & CStr(drStock(intIndex)("ItemId"))).Rows(0)("CostPrice"), 1)
                        strparamUOM &= dbac.fn_concat("SPGravity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drStock(intIndex)("SPGravity"), 0)
                        strTransCostPrice = Split(GetConvUOMResult1(strparamUOM), "^")
                        TransCost.Add(Val(strTransCostPrice(1)), "_" & drStock(intIndex)("ItemId"))
                    Else
                        TransCost.Add(dsCostPrice.Tables("CostRate" & CStr(drStock(intIndex)("ItemId"))).Rows(0)("CostPrice"), "_" & drStock(intIndex)("ItemId"))
                    End If
                Next

                dvCostPrice = dbac.fn_UpdateDetail_Dt_DX(dt)

                dbac.OpenDatabase()
                dbac.BeginDBTransaction()

                strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))
                strparam = strparam.Replace("pTotalQty", totalqty)
                strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))
                strparam = strparam.Replace("CDATE", dbac.fn_LocalDt(Session("timeoffset")))
                ardata.Add(strparam)
                arsql.Add("SP_10413_IU_ProductionIssues")
                '    strretval = dbac.fn_sp_ExecuteScalar("SP_10413_IU_ProductionIssues", strparam)



                'Dim strSplits() As String = Split(strretval, ":")
                'If strSplits.Length > 0 Then
                '    intPIssueID = strSplits(0)
                'End If
                Dim StrSerialMsg As String = ""
                STRDATA = ""
                'intIndex = 0
                ' If intPIssueID > 0 Then
                For intIndex = 0 To dvCostPrice.Length - 1
                    STRDATA = dbac.fn_concat("ProdIssDetId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                    STRDATA &= dbac.fn_concat("ProdIssId", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                    If (QtyOverRide(3) <> "") Then
                        STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, QtyOverRide(3), 1)
                    Else
                        STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                    End If

                    STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvCostPrice(intIndex)("ItemId"), 1)
                    STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dvCostPrice(intIndex)("TransQty"), 1)
                    STRDATA &= dbac.fn_concat("CostPrice", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, BaseCost.Item("_" & dvCostPrice(intIndex)("ItemId")), 1)
                    STRDATA &= dbac.fn_concat("TransCostPrice", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, TransCost.Item("_" & dvCostPrice(intIndex)("ItemId")), 1)
                    STRDATA &= dbac.fn_concat("Trans_Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dvCostPrice(intIndex)("Qty"), 1)
                    STRDATA &= dbac.fn_concat("Trans_UOMID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvCostPrice(intIndex)("TransUOMID"), 1)
                    STRDATA &= dbac.fn_concat("Packing", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvCostPrice(intIndex)("PKG"), 0)
                    ardata.Add(STRDATA)
                    arsql.Add("SP_10416_IU_ProductionIssuesDetails")
                    '   intPIssueDetID = dbac.fn_sp_ExecuteScalar("SP_10416_IU_ProductionIssuesDetails", STRDATA)
                    Dim dQty As Double
                    dQty = dvCostPrice(intIndex)("Qty")

                    '       If intPIssueDetID > 0 Then
                    Dim strSnoPar As String = ""
                    Dim strVal As String = ""
                    If drSno.Length > 0 Then
                        If Val(fnIIsDBNull(dvCostPrice(intIndex)("SerialNoType"), 0)) <> 0 Then
                            Dim dSerialQty As Double = 0
                            For intLoop1 As Integer = 0 To drSno.Length - 1
                                If dvCostPrice(intIndex)("ItemID") = drSno(intLoop1)("ItemID") Then
                                    strSnoPar = dbac.fn_concat("PIssueSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(intLoop1)("VoucherSerialID"), 1)
                                    '     strSnoPar &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intPIssueID, 1)
                                    strSnoPar &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)

                                    'strSnoPar &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intPIssueDetID, 1)
                                    strSnoPar &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "Detautonumid", 1)

                                    strSnoPar &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intLoop1)("ItemID"), 1)
                                    strSnoPar &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, fnIIsDBNull(drSno(intLoop1)("SerialNo")), 1)
                                    strSnoPar &= dbac.fn_concat("VoucherQuantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intLoop1)("Quantity"), 1)
                                    strSnoPar &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.MFGPRODUCTIONISSUES, 1)
                                    strSnoPar &= dbac.fn_concat("ExistHSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intLoop1)("EHSerialID"), 1)
                                    strSnoPar &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BRanchID"), 1)
                                    strSnoPar &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPoint(2), 0)
                                    dSerialQty = dSerialQty + drSno(intLoop1)("Quantity")
                                    'strResult = dbac.fn_sp_ExecuteScalar("SP_02505_IU_PurReceiptSNo", strDetData)
                                    ardataDET.Add(strSnoPar)
                                    arsqlDET.Add("SP_10450_IU_PIssueSno")


                                    '    strVal = dbac.fn_sp_ExecuteScalar("SP_10450_IU_PIssueSno", strSnoPar)

                                End If
                            Next

                         
                            If CDbl(dQty) <> CDbl(dSerialQty) Then
                                'strretval = "Serial No Qty does not match for " & dvCostPrice(intIndex)("PartNumber") & "."
                                StrSerialMsg &= "Select Serial No for " & dvCostPrice(intIndex)("PartNumber") & "." & Environment.NewLine
                                'dbac.RollbackDBTransaction()
                                'Return strretval
                            End If

                        End If

                    ElseIf Val(fnIIsDBNull(dvCostPrice(intIndex)("SerialNoType"), 0)) <> 0 Then
                        'strretval = "Serial No Qty does not match for " & dvCostPrice(intIndex)("PartNumber") & "."
                        StrSerialMsg &= "Select Serial No for " & dvCostPrice(intIndex)("PartNumber") & "." & Environment.NewLine
                        'dbac.RollbackDBTransaction()
                        'Return strretval
                    End If
                    '    End If
                Next



                If (StrSerialMsg <> "") Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.MFGPRODUCTIONISSUES, "", "", 1, StrSerialMsg)
                    dbac.RollbackDBTransaction()
                    Return StrSerialMsg
                End If
                '  End If
                'If totalqty <= 0 Then
                '    strretval = "Caution: It seems you have double clicked, here after kindly click once."
                'End If


            End If

            'Inserting formjj value
            If strFormSplit(1) = 1 Then
                STRDATA = dbac.fn_concat("FormJJID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strFormSplit(2), 1)
                STRDATA &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                STRDATA &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                STRDATA &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.MFGPRODUCTIONISSUES, 1)
                STRDATA &= dbac.fn_concat("ProdIssId", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intPIssueID, 0)
                StrValJJ = dbac.fn_sp_ExecuteScalar("SP_IU_ProductionIssueFormJJ", STRDATA)

            End If
            strretval = dbac.fn_InsMasDet_RetAutos11MDD_Session(arsql, arsqlDET, ardata, ardataDET, "ProductionIssue", dtSno)

            'strretval = dbac.fn_InsMasDet_RetAutos(arsql, ardata)
            If strretval.IndexOf(":") >= 1 Then
                Dim strTransLogId() As String = strretval.Split(":")
                dbac.CommitDBTransaction()
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.MFGPRODUCTIONISSUES, strTransLogId(0), strTransLogId(1), 1)
                sb_SessClear()
            End If

            Return strretval
            'If strretval <> "" Then
            '    Return strretval
            'End If
        Catch ex As Exception
            dbac.RollbackDBTransaction()
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Guidid = strparam
        Dim dt As System.Data.DataTable
        dt = CType(HttpContext.Current.Session("SessProductionIss" & "_" & Guidid), System.Data.DataTable)
        dt.Rows.Clear()
        dt.AcceptChanges()
        HttpContext.Current.Session("SessProductionIss" & "_" & Guidid) = dt
        Return "1"
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Try
            Dim strReturn As String
            Dim strTraNo() As String = strparam.Split("^")
            Guidid = strTraNo(2)
            Dim strparamdel As String
            Dim strResult As String
            Dim arSQL As New ArrayList
            Dim arData As New ArrayList
            Dim strTransLogId As String = dbac.fn_StrRetVal(strparam, "ProductionIssueID")

            If Not HttpContext.Current.Session("DT_PIssuesSNoSummary" & "_" & Guidid) Is Nothing Then
                Dim drSerialDelete() As DataRow
                Dim dtSerialDelete As DataTable = CType(HttpContext.Current.Session("DT_PIssuesSNoSummary" & "_" & Guidid), DataTable)
                dbac.OpenDatabase()
                dbac.BeginDBTransaction()
                If Not dtSerialDelete Is Nothing Then
                    If dtSerialDelete.Rows.Count > 0 Then
                        drSerialDelete = dbac.fn_UpdateDetail_Dt_X(dtSerialDelete)
                        If drSerialDelete.Length > 0 Then
                            For inti As Integer = 0 To drSerialDelete.Length - 1
                                strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSerialDelete(inti)("HSerialID"), 1)
                                strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txProductionIssues_SerialNos", 0)
                                ' strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel)
                                arSQL.Add("Usp_00003_D_SerialHistory")
                                arData.Add(strparamdel)
                            Next
                        End If
                    End If
                End If
                ' drSerialDelete = dtSerialDelete.Select("ICURRENT_AMD='D'")
            End If

            strparam = strTraNo(0)
            'strReturn = (dbac.fn_sp_Execute("SP_10419_D_ProductionIssues", strparam))
            arSQL.Add("SP_10419_D_ProductionIssues")
            arData.Add(strparam)

            strReturn = dbac.fn_sp_Execute_Del(arSQL, arData)
            If Not String.IsNullOrEmpty(strReturn) Then
                If strReturn.Contains("already deleted") Then
                    Return strReturn
                End If
            End If
            If Not (strReturn <> "-1" And strReturn = "1") Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.MFGPRODUCTIONISSUES, strTransLogId, strTraNo(1), 3, strReturn)
            End If

            If strReturn <> "-1" And strReturn = "1" Then
                dbac.CommitDBTransaction()
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.MFGPRODUCTIONISSUES, strTransLogId, strTraNo(1), 3)
                sb_SessClear()
            End If

            Return strReturn
        Catch ex As Exception
            dbac.RollbackDBTransaction()
            If ex.Message.Contains("already deleted") Then
                Return ex.Message
            End If
            Return "-1"
        End Try
        Return ""
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Try
            Dim strretval As String = ""
            Dim StrRetFormjj As String
            If strparam = "" Then
                Return ""
            End If

            Dim QtyOverRide = Split(strparam, "^")
            strparam = ""
            strparam = QtyOverRide(0)
            Guidid = QtyOverRide(6)
            Dim dt As System.Data.DataTable
            Dim STRDATA As String
            Dim ardata As New ArrayList
            Dim arsql As New ArrayList
            Dim astrData As New ArrayList()
            Dim astrSql As New ArrayList()
            Dim astrtblnm As New ArrayList()
            Dim strAgainst
            Dim arsqlDET As New ArrayList
            Dim ardataDET As New ArrayList
            Dim strCurrentStock As String = ""
            Dim strUOMQtyResult() As String

            Dim intIndex As Integer
            Dim arCdata As New ArrayList
            Dim arCsql As New ArrayList
            Dim arCTName As New ArrayList
            Dim dsStock As New DataSet
            Dim dsRMStock As New DataSet
            Dim dsCostPrice As New DataSet
            Dim dsTransCostPrice As New DataSet
            Dim StockPointID As String = dbac.fn_StrRetVal(strparam, "StockPointID")
            Dim ProductionIssId As Integer = dbac.fn_StrRetVal(strparam, "ProductionIssueID")
            Dim strDate As String = dbac.fn_StrRetVal(strparam, "Date")
            Dim dvCostPrice() As DataRow
            Dim strparamUOM As String = ""
            Dim strparam2 As String = ""
            Dim StrCostPrice As String = ""
            Dim dtSnoSummary As DataTable
            If (Not HttpContext.Current.Session("SessProductionIss" & "_" & Guidid) Is Nothing) Then
                Dim j As Integer
                Dim totalqty As Decimal = 0
                Dim STRDATA1 As String
                Dim SOID = Split(strparam, "~")
                STRDATA = SOID(7)

                Dim strSP As String
                strSP = SOID(10)
                Dim strStockPoint = Split(strSP, "$")

                dt = CType(HttpContext.Current.Session("SessProductionIss" & "_" & Guidid), System.Data.DataTable)

                dtSnoSummary = CType(HttpContext.Current.Session("DT_PIssuesSNoSummary" & "_" & Guidid), DataTable)
                Dim drSno() As DataRow
                drSno = dbac.fn_UpdateDetail_Dt_NDX(dtSnoSummary)

                ' ''If Not dtSnoSummary Is Nothing Then
                ' ''    If dtSnoSummary.Rows.Count > 0 Then
                ' ''        drSno = dbac.fn_UpdateDetail_Dt_NDX(dtSnoSummary)
                ' ''    End If
                ' ''End If


                For j = 0 To dt.Rows.Count - 1
                    totalqty += dt.Rows(j)("Qty")
                Next

                STRDATA1 = SOID(11)
                strAgainst = Split(STRDATA1, "$")

                Dim dtQtyCheck As New DataTable
                Dim drQtyCheck As DataRow()
                Dim drStock() As DataRow
                Dim intLoop As Integer

                dtQtyCheck.Columns.Add("PartNumber")
                dtQtyCheck.Columns.Add("Item")
                dtQtyCheck.Columns.Add("ItemId")
                dtQtyCheck.Columns.Add("Qty")
                dtQtyCheck.Columns.Add("UOMId")
                dtQtyCheck.Columns.Add("TransUOMID")
                dtQtyCheck.Columns.Add("TransQty")
                dtQtyCheck.Columns.Add("SPGravity")
                dtQtyCheck.Columns.Add("ICURRENT_AMD")
                dtQtyCheck.AcceptChanges()

                For intLoop = 0 To dt.Rows.Count - 1
                    drQtyCheck = dtQtyCheck.Select("ItemID = " & dt.Rows(intLoop)("ItemID"))

                    If drQtyCheck.Length > 0 Then
                        drQtyCheck(0)("Qty") = Val(drQtyCheck(0)("Qty")) + Val(dt.Rows(intLoop)("Qty"))
                    Else
                        Dim drRow As DataRow
                        drRow = dtQtyCheck.NewRow

                        drRow("PartNumber") = dt.Rows(intLoop)("PartNumber")
                        drRow("Item") = dt.Rows(intLoop)("Item")
                        drRow("ItemId") = dt.Rows(intLoop)("ItemId")
                        drRow("Qty") = dt.Rows(intLoop)("Qty")
                        drRow("UOMId") = dt.Rows(intLoop)("UOMId")
                        drRow("TransUOMID") = dt.Rows(intLoop)("TransUOMID")
                        drRow("TransQty") = dt.Rows(intLoop)("TransQty")
                        drRow("SPGravity") = dt.Rows(intLoop)("SPGravity")
                        drRow("ICURRENT_AMD") = dt.Rows(intLoop)("ICURRENT_AMD")
                        dtQtyCheck.Rows.Add(drRow)
                    End If
                    dtQtyCheck.AcceptChanges()
                Next


                If Not dtQtyCheck Is Nothing Then
                    drStock = dbac.fn_UpdateDetail_Dt_DX(dtQtyCheck)
                End If

                For intIndex = 0 To drStock.Length - 1
                    strparam2 = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                    strparam2 &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, StockPointID, 1)
                    strparam2 &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDt(Session("timeoffset")), 1)
                    strparam2 &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                    strparam2 &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                    strparam2 &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drStock(intIndex)("ItemId"), 1)
                    strparam2 &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ProductionIssId, 1)
                    strparam2 &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.MFGPRODUCTIONISSUES, 1)
                    strparam2 &= dbac.fn_concat("For_Voucher", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)

                    arCdata.Add(strparam2)
                    arCsql.Add("sp_00841_S_Stock")
                    arCTName.Add("stock" & CStr(intIndex))
                Next

                'AsOn Date Stock Checking  - With Date(Current Stock)
                For intIndex = 0 To drStock.Length - 1
                    strparam2 = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                    strparam2 &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, StockPointID, 1)
                    strparam2 &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, strDate, 1)
                    strparam2 &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                    strparam2 &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                    strparam2 &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drStock(intIndex)("ItemId"), 1)
                    strparam2 &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ProductionIssId, 1)
                    strparam2 &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.MFGPRODUCTIONISSUES, 1)
                    strparam2 &= dbac.fn_concat("For_Voucher", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)

                    arCdata.Add(strparam2)
                    arCsql.Add("sp_00841_S_Stock")
                    arCTName.Add("AsOnDatestock" & CStr(intIndex))
                Next

                If arCsql.Count > 0 Then
                    dsStock = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)
                    If Not dsStock Is Nothing Then
                        strerrmsg = ""
                        'Date wise Stock Checking
                        For intIndex = 0 To drStock.Length - 1
                            If dsStock.Tables("AsOnDatestock" & CStr(intIndex)).Rows.Count > 0 Then
                                If dsStock.Tables("AsOnDatestock" & CStr(intIndex)).Rows(0)("stock") > 0 Then

                                    If (drStock(intIndex)("UOMId") <> drStock(intIndex)("TransUOMID")) Then
                                        If (drStock(intIndex)("TransUOMID")) = 1 Then
                                            strparamUOM = dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 2, 1)
                                        ElseIf (drStock(intIndex)("TransUOMID")) = 2 Then
                                            strparamUOM = dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1)
                                        End If
                                        strparamUOM &= dbac.fn_concat("Qty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dsStock.Tables("AsOnDatestock" & CStr(intIndex)).Rows(0)("Stock"), 1)
                                        strparamUOM &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, "", 1)
                                        strparamUOM &= dbac.fn_concat("SPGravity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drStock(intIndex)("SPGravity"), 0)

                                        strUOMQtyResult = Split(GetConvUOMResult1(strparamUOM), "^")
                                        If strUOMQtyResult.Length > 0 Then strCurrentStock = strUOMQtyResult(0)
                                    Else
                                        strCurrentStock = dsStock.Tables("AsOnDatestock" & CStr(intIndex)).Rows(0)("Stock")
                                    End If
                                    If CDbl(strCurrentStock) < CDbl(drStock(intIndex)("Qty")) Then
                                        strerrmsg &= drStock(intIndex)("Partnumber") & ": Qty Should be <=" & strCurrentStock & "(Total Stock)" & Chr(13)
                                    End If

                                Else
                                    strerrmsg &= drStock(intIndex)("Partnumber") & " - No Stock Available as on " & strDate & Chr(13)
                                End If
                            Else
                                strerrmsg &= drStock(intIndex)("Partnumber") & " - No Stock Available " & Chr(13)
                            End If
                        Next
                        If (strerrmsg <> "") Then
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.MFGPRODUCTIONISSUES, ProductionIssId, QtyOverRide(5), 2, strerrmsg)
                            Return strerrmsg
                        End If

                        'OverAll Stock Checking
                        intIndex = 0
                        For intIndex = 0 To drStock.Length - 1
                            If dsStock.Tables("stock" & CStr(intIndex)).Rows.Count > 0 Then
                                If dsStock.Tables("stock" & CStr(intIndex)).Rows(0)("Stock") > 0 Then
                                    If (drStock(intIndex)("UOMId") <> drStock(intIndex)("TransUOMID")) Then
                                        If (drStock(intIndex)("TransUOMID")) = 1 Then
                                            strparamUOM = dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 2, 1)
                                        ElseIf (drStock(intIndex)("TransUOMID")) = 2 Then
                                            strparamUOM = dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1)
                                        End If
                                        strparamUOM &= dbac.fn_concat("Qty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dsStock.Tables("stock" & CStr(intIndex)).Rows(0)("Stock"), 1)
                                        strparamUOM &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, "", 1)
                                        strparamUOM &= dbac.fn_concat("SPGravity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drStock(intIndex)("SPGravity"), 0)

                                        strUOMQtyResult = Split(GetConvUOMResult1(strparamUOM), "^")
                                        If strUOMQtyResult.Length > 0 Then strCurrentStock = strUOMQtyResult(0)
                                    Else
                                        strCurrentStock = dsStock.Tables("stock" & CStr(intIndex)).Rows(0)("Stock")
                                    End If
                                    If CDbl(strCurrentStock) < CDbl(drStock(intIndex)("Qty")) Then
                                        strerrmsg &= drStock(intIndex)("Partnumber") & ": Qty Should be <=" & strCurrentStock & "(Total Stock)" & Chr(13)
                                    End If
                                Else
                                    strerrmsg &= drStock(intIndex)("Partnumber") & "- No stock Available" & Chr(13)
                                End If
                            End If
                        Next

                        If (strerrmsg <> "") Then
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.MFGPRODUCTIONISSUES, ProductionIssId, QtyOverRide(5), 2, strerrmsg)
                            Return strerrmsg
                        End If
                    End If
                End If

                'Issue Date check against ApprovalDate 03-Oct-2011 Ramakrishnan
                Dim strMessage As String = ""
                If (QtyOverRide(3) <> "") Then
                    Dim strJobID As String = ""
                    Dim arsqldate As New ArrayList
                    Dim arstrdate As New ArrayList
                    Dim dsDate As DataSet
                    strJobID = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, QtyOverRide(3), 0)
                    arstrdate.Add(strJobID)
                    arsqldate.Add("USP_00054_S_JobApprovalDate")

                    dsDate = dbac.fn_sp_DataSet(arsqldate, arstrdate)
                    If Not dsDate Is Nothing Then
                        Dim inti As Integer = 0
                        If dsDate.Tables(0).Rows(0)("JobApprovalDate") Is System.DBNull.Value <> True Then
                            If CDate(strDate) < CDate(dsDate.Tables(0).Rows(0)("JobApprovalDate")) Then
                                strMessage &= "Production Issue Date should be >= Job ApprovedDate " & "/" & dsDate.Tables(0).Rows(0)("JobApprovalDate")
                            End If
                        End If
                    End If
                End If

                If (strMessage <> "") Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.MFGPRODUCTIONISSUES, ProductionIssId, QtyOverRide(5), 2, strMessage)
                    Return strMessage
                End If

                Dim drItemQty() As DataRow
                Dim dsItemStock As DataSet
                Dim strProdRtnQty As String = 0
                arCdata.Clear()
                arCsql.Clear()
                arCTName.Clear()
                '  drItemQty = dbac.fn_UpdateDetail_Dt_NDX(dt)
                drItemQty = dbac.fn_UpdateDetail_Dt_DX(dt)
                For intIndex = 0 To drItemQty.Length - 1
                    strparam2 = dbac.fn_concat("ProdIssuDetId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drItemQty(intIndex)("PIssDetailID"), 1)
                    strparam2 &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drItemQty(intIndex)("ItemId"), 0)

                    arCdata.Add(strparam2)
                    arCsql.Add("USP_00059_S_ProdRtnQty")
                    arCTName.Add("Stock" & CStr(intIndex))
                Next

                If arCsql.Count > 0 Then
                    dsItemStock = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)
                    If Not dsItemStock Is Nothing Then
                        strerrmsg = ""
                        For intIndex = 0 To drItemQty.Length - 1
                            If dsItemStock.Tables("Stock" & CStr(intIndex)).Rows.Count > 0 Then
                                strProdRtnQty = dsItemStock.Tables("Stock" & CStr(intIndex)).Rows(0)("AllowQty")
                            End If
                            If CDbl(strProdRtnQty) > CDbl(drItemQty(intIndex)("Qty")) Then
                                strerrmsg &= drItemQty(intIndex)("Partnumber") & ": Qty Should be >=" & strProdRtnQty & "(Return Quantity)" & Chr(13)
                            End If
                        Next
                        arCdata.Clear()
                        arCsql.Clear()
                        arCTName.Clear()
                        If (strerrmsg <> "") Then
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.MFGPRODUCTIONISSUES, ProductionIssId, QtyOverRide(5), 2, strerrmsg)
                            Return strerrmsg
                        End If
                    End If
                End If


                'If strAgainst(2) = "1" And QtyOverRide(2) = "0" Then
                '    arCdata.Clear()
                '    arCsql.Clear()
                '    arCTName.Clear()
                '    intIndex = 0
                '    strparam2 = ""
                '    For intIndex = 0 To dvCostPrice.Length - 1
                '        strparam2 = dbac.fn_concat("ProdIssId", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ProductionIssId, 1)
                '        strparam2 &= dbac.fn_concat("JobId", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dvCostPrice(intIndex)("JobId"), 1)
                '        strparam2 &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dvCostPrice(intIndex)("ItemId"), 0)
                '        arCdata.Add(strparam2)
                '        arCsql.Add("SP_10417_S_RawMaterialPlanQty")
                '        arCTName.Add("RmStock" & CStr(intIndex))
                '    Next
                '    dsRMStock = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)
                '    intIndex = 0
                '    If Not dsRMStock Is Nothing Then
                '        For intIndex = 0 To dvCostPrice.Length - 1
                '            If dsRMStock.Tables("RmStock" & CStr(intIndex)).Rows.Count > 0 Then
                '                If dsRMStock.Tables("RmStock" & CStr(intIndex)).Rows(0)("RMPlanQty") > 0 Then
                '                    If (dvCostPrice(intIndex)("UOMId") <> dvCostPrice(intIndex)("TransUOMID")) Then
                '                        strCurrentStock = dsRMStock.Tables("RmStock" & CStr(intIndex)).Rows(0)("RMPlanQty")
                '                    Else
                '                        strCurrentStock = dsRMStock.Tables("RmStock" & CStr(intIndex)).Rows(0)("RMPlanTransQty")
                '                    End If
                '                    If strCurrentStock < CDbl(dvCostPrice(intIndex)("Qty")) Then
                '                        strerrmsg &= "Part Number:" & dvCostPrice(intIndex)("Partnumber") & "Quantity Should be <=" & strCurrentStock & "(Total Plan Quantity)" & Chr(13)
                '                    End If
                '                Else
                '                    strerrmsg &= dvCostPrice(intIndex)("Partnumber") & " - No Stock Available" & Chr(13)
                '                End If
                '            End If
                '        Next
                '        If (strerrmsg <> "") Then
                '            Return strerrmsg
                '        End If
                '    End If
                'End If

                intIndex = 0
                For intIndex = 0 To drStock.Length - 1
                    StrCostPrice = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
                    StrCostPrice &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, StockPointID, 1)
                    StrCostPrice &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drStock(intIndex)("ItemId"), 1)
                    StrCostPrice &= dbac.fn_concat("SalQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drStock(intIndex)("TransQty"), 1)

                    If dsStock.Tables("stock" & CStr(intIndex)).Rows.Count > 0 Then
                        StrCostPrice &= dbac.fn_concat("StockQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dsStock.Tables("stock" & CStr(intIndex)).Rows(0)("Stock"), 0)
                    Else
                        StrCostPrice &= dbac.fn_concat("StockQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 0)
                    End If

                    arCdata.Add(StrCostPrice)
                    arCsql.Add("SP_10262_S_CostPriceValue_WOT")
                    arCTName.Add("CostRate" & CStr(drStock(intIndex)("ItemId")))
                Next

                dsCostPrice = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)

                'TransCostprice
                intIndex = 0
                Dim strTransCostPrice() As String
                strparamUOM = ""
                Dim TransCost As New Collection
                Dim BaseCost As New Collection

                For intIndex = 0 To drStock.Length - 1
                    BaseCost.Add(dsCostPrice.Tables("CostRate" & CStr(drStock(intIndex)("ItemId"))).Rows(0)("CostPrice"), "_" & drStock(intIndex)("ItemId"))

                    If (drStock(intIndex)("UOMId") <> drStock(intIndex)("TransUOMID")) Then
                        If (drStock(intIndex)("TransUOMID")) = 1 Then
                            strparamUOM = dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 2, 1)
                        ElseIf (drStock(intIndex)("TransUOMID")) = 2 Then
                            strparamUOM = dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1)
                        End If
                        strparamUOM &= dbac.fn_concat("Qty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 1)
                        strparamUOM &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dsCostPrice.Tables("CostRate" & CStr(drStock(intIndex)("ItemId"))).Rows(0)("CostPrice"), 1)
                        strparamUOM &= dbac.fn_concat("SPGravity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drStock(intIndex)("SPGravity"), 0)
                        strTransCostPrice = Split(GetConvUOMResult1(strparamUOM), "^")
                        TransCost.Add(Val(strTransCostPrice(1)), "_" & drStock(intIndex)("ItemId"))
                    Else
                        TransCost.Add(dsCostPrice.Tables("CostRate" & CStr(drStock(intIndex)("ItemId"))).Rows(0)("CostPrice"), "_" & drStock(intIndex)("ItemId"))
                    End If
                Next


                Dim strDelete As String
                Dim str
                Dim intCount As Integer
             

                'If (Not HttpContext.Current.Session("SessProductIssID") Is Nothing) Then
                '    strDelete = CType(HttpContext.Current.Session("SessProductIssID"), String)
                '    If strDelete.Trim <> "" Then
                '        str = strDelete.Split(",")
                '        For intCount = 0 To UBound(str)
                '            strDelete = dbac.fn_concat("ProdIssDetId", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, str(intCount), 0)
                '            ardata.Add(strDelete)
                '            arsql.Add("SP_10420_D_ProdIssue")
                '            'strretval = dbac.fn_sp_ExecuteScalar("SP_10420_D_ProdIssue", strDelete)
                '        Next
                '    End If
                'End If

                'serialNo Handling Table Deletion Item Qty Wise
                Dim strparamdel As String
                Dim strsplit As String()
                Dim strResult As String
                dbac.OpenDatabase()
                dbac.BeginDBTransaction()
                
              
                strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))
                strparam = strparam.Replace("pTotalQty", totalqty)
                strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))
                strparam = strparam.Replace("CDATE", dbac.fn_LocalDt(Session("timeoffset")))
                ardata.Add(strparam)
                arsql.Add("SP_10413_IU_ProductionIssues")
                ' strretval = dbac.fn_sp_ExecuteScalar("SP_10413_IU_ProductionIssues", strparam)

                If (Not HttpContext.Current.Session("DT_PIssuesSerialNoID" & "_" & Guidid) Is Nothing) Then
                    strparamdel = CType(HttpContext.Current.Session("DT_PIssuesSerialNoID" & "_" & Guidid), String)
                    If strparamdel <> "" Then
                        strsplit = strparamdel.Split(",")
                        For inti As Integer = 0 To UBound(strsplit)
                            strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplit(inti), 1)
                            strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txProductionIssues_SerialNos", 0)
                            '  strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel)

                            ardata.Add(strparamdel)
                            arsql.Add("Usp_00003_D_SerialHistory")
                        Next
                    End If
                End If

                If (Not HttpContext.Current.Session("DT_PIssuesSNoSummary" & "_" & Guidid) Is Nothing) Then
                    Dim drSerialDelete() As DataRow
                    Dim dtSerialDelete As DataTable = CType(HttpContext.Current.Session("DT_PIssuesSNoSummary" & "_" & Guidid), DataTable)
                    drSerialDelete = dtSerialDelete.Select("ICURRENT_AMD='D'")
                    For inti As Integer = 0 To drSerialDelete.Length - 1
                        strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSerialDelete(inti)("HSerialID"), 1)
                        strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txProductionIssues_SerialNos", 0)
                        ' strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel)

                        ardata.Add(strparamdel)
                        arsql.Add("Usp_00003_D_SerialHistory")
                    Next
                End If
                'serialNo Handling Table Deletion

                If (Not HttpContext.Current.Session("SessProductIssID" & "_" & Guidid) Is Nothing) Then
                    strDelete = CType(HttpContext.Current.Session("SessProductIssID" & "_" & Guidid), String)
                    If strDelete.Trim <> "" Then
                        str = strDelete.Split(",")
                        For intCount = 0 To UBound(str)
                            strDelete = dbac.fn_concat("ProdIssDetId", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, str(intCount), 0)
                            ' ardata.Add(strDelete)
                            '  arsql.Add("SP_10420_D_ProdIssue")
                            strretval = dbac.fn_sp_ExecuteScalar("SP_10420_D_ProdIssue", strDelete)
                        Next
                    End If
                End If
                STRDATA = ""
                Dim intPIssueDetID As String
                Dim strDetData As String
                Dim StrSerialMsg As String = ""
                If ProductionIssId > 0 Then
                    dvCostPrice = dbac.fn_UpdateDetail_Dt_NDX(dt)
                    If dvCostPrice.Length > 0 Then
                        For intIndex = 0 To dvCostPrice.Length - 1
                            STRDATA = dbac.fn_concat("ProdIssDetId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvCostPrice(intIndex)("PIssDetailID"), 1)
                            STRDATA &= dbac.fn_concat("ProdIssId", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ProductionIssId, 1)

                            If (QtyOverRide(3) <> "") Then
                                STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, QtyOverRide(3), 1)
                            Else
                                STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                            End If

                            STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvCostPrice(intIndex)("ItemId"), 1)
                            STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dvCostPrice(intIndex)("TransQty"), 1)
                            STRDATA &= dbac.fn_concat("CostPrice", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, BaseCost.Item("_" & dvCostPrice(intIndex)("ItemId")), 1)
                            STRDATA &= dbac.fn_concat("TransCostPrice", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, TransCost.Item("_" & dvCostPrice(intIndex)("ItemId")), 1)
                            STRDATA &= dbac.fn_concat("Trans_Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dvCostPrice(intIndex)("Qty"), 1)
                            STRDATA &= dbac.fn_concat("Trans_UOMID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvCostPrice(intIndex)("TransUOMID"), 1)
                            STRDATA &= dbac.fn_concat("Packing", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvCostPrice(intIndex)("PKG"), 0)
                            ardata.Add(STRDATA)
                            arsql.Add("SP_10416_IU_ProductionIssuesDetails")
                            '   intPIssueDetID = dbac.fn_sp_ExecuteScalar("SP_10416_IU_ProductionIssuesDetails", STRDATA)
                            'If Not IsNumeric(intPIssueDetID) Then
                            '    Return intPIssueDetID
                            'End If
                            Dim dQty As Double
                            dQty = dvCostPrice(intIndex)("Qty")

                            '    If intPIssueDetID > 0 Then
                            Dim strSnoPar As String = ""
                            Dim strVal As String = ""
                            If drSno.Length > 0 Then
                                If Val(fnIIsDBNull(dvCostPrice(intIndex)("SerialNoType"), 0)) <> 0 Then
                                    Dim dSerialQty As Double = 0
                                    For intLoop1 As Integer = 0 To drSno.Length - 1
                                        'If dr(intLoop)("RowNo") = drSno(intLoop1)("RowNo") Then
                                        If dvCostPrice(intIndex)("ItemID") = drSno(intLoop1)("ItemID") Then
                                            strSnoPar = dbac.fn_concat("PIssueSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(intLoop1)("VoucherSerialID"), 1)
                                            strSnoPar &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ProductionIssId, 1)
                                            ' strSnoPar &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intPIssueDetID, 1)
                                            strSnoPar &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "Detautonumid", 1)
                                            strSnoPar &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intLoop1)("ItemID"), 1)
                                            strSnoPar &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, fnIIsDBNull(drSno(intLoop1)("SerialNo")), 1)
                                            strSnoPar &= dbac.fn_concat("VoucherQuantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intLoop1)("Quantity"), 1)
                                            strSnoPar &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.MFGPRODUCTIONISSUES, 1)
                                            strSnoPar &= dbac.fn_concat("ExistHSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intLoop1)("EHSerialID"), 1)
                                            strSnoPar &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchId"), 1)
                                            strSnoPar &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPoint(2), 0)
                                            dSerialQty = dSerialQty + drSno(intLoop1)("Quantity")

                                            ' strVal = dbac.fn_sp_ExecuteScalar("SP_10450_IU_PIssueSno", strSnoPar)
                                            'End If
                                            ardataDET.Add(strSnoPar)
                                            arsqlDET.Add("SP_10450_IU_PIssueSno")
                                        End If
                                    Next

                                    If CDbl(dQty) <> CDbl(dSerialQty) Then
                                        'strretval = "Serial No Qty does not match for " & dvCostPrice(intIndex)("PartNumber") & "."
                                        StrSerialMsg = "Select Serial No  for " & dvCostPrice(intIndex)("PartNumber") & "." & Environment.NewLine
                                        'dbac.RollbackDBTransaction()
                                        'Return strretval
                                    End If

                                End If
                            ElseIf Val(fnIIsDBNull(dvCostPrice(intIndex)("SerialNoType"), 0)) <> 0 Then
                                'strretval = "Serial No Qty does not match for " & dvCostPrice(intIndex)("PartNumber") & "."
                                'dbac.RollbackDBTransaction()
                                'Return strretval
                                StrSerialMsg = "Select Serial No  for " & dvCostPrice(intIndex)("PartNumber") & "." & Environment.NewLine
                            End If
                            '   End If
                        Next
                        If (StrSerialMsg <> "") Then
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.MFGPRODUCTIONISSUES, ProductionIssId, QtyOverRide(5), 2, StrSerialMsg)
                            dbac.RollbackDBTransaction()
                            Return StrSerialMsg
                        End If
                    End If
                End If

                'If totalqty <= 0 Then
                '    strretval = "Caution: It seems you have double clicked, here after kindly click once."
                'End If
                'If strretval <> "" Then
                '    Return strretval
                'End If
                'inserting or updating formjj
                If QtyOverRide(1) = 1 Then
                    STRDATA = dbac.fn_concat("FormJJID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, QtyOverRide(2), 1)
                    STRDATA &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                    STRDATA &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                    STRDATA &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.MFGPRODUCTIONISSUES, 1)
                    STRDATA &= dbac.fn_concat("ProdIssId", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ProductionIssId, 0)
                    '  StrRetFormjj = dbac.fn_sp_ExecuteScalar("SP_IU_ProductionIssueFormJJ", STRDATA)
                    ardata.Add(STRDATA)
                    arsql.Add("SP_IU_ProductionIssueFormJJ")
                Else
                    If QtyOverRide(2) <> 0 Or QtyOverRide(2) <> "" Then
                        STRDATA = dbac.fn_concat("FormJJID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, QtyOverRide(2), 1)
                        STRDATA &= dbac.fn_concat("ProdIssId", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ProductionIssId, 0)
                        ardata.Add(STRDATA)
                        arsql.Add("SP_D_ProductIssueFormJJ")
                        '  StrRetFormjj = dbac.fn_sp_ExecuteScalar("SP_D_ProductIssueFormJJ", STRDATA)
                    End If
                End If

            End If
            '  strretval = dbac.fn_InsMasDet_RetAutos11MDD_SessionProISS(arsql, arsqlDET, ardata, ardataDET)
            strretval = dbac.fn_InsMasDet_RetAutos11MDD_Session(arsql, arsqlDET, ardata, ardataDET, "ProductionIssue", dtSnoSummary)
            If strretval.Contains("Already Exists") Then
                dbac.RollbackDBTransaction()
                Return strretval
            End If
            Dim strTraIDNOSplit() As String = strretval.Split(":")
            strretval = strTraIDNOSplit(0)
            'strretval = dbac.fn_sp_Execute(arsql, ardata)

            If strretval <> "-1" And strretval <> "-100" And strretval >= "1" Then
                Dim strTraID As String = dbac.fn_StrRetVal(strparam, "ProductionIssueID")
                dbac.CommitDBTransaction()
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.MFGPRODUCTIONISSUES, strTraID, QtyOverRide(5), 2)
                sb_SessClear()
            End If

            Return strretval

        Catch ex As Exception
            dbac.RollbackDBTransaction()
            Return ex.Message
        End Try
    End Function
    
    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        sb_SessClear()
        Return ""
    End Function

    Sub sb_SessClear()
        Try
            HttpContext.Current.Session("DT_PIssuesSerialNoID" & "_" & Guidid) = Nothing
            HttpContext.Current.Session("serialSummaryDelFlag" & "_" & Guidid) = Nothing

            HttpContext.Current.Session("SessProductIssID" & "_" & Guidid) = Nothing
            ' HttpContext.Current.Session("ProdIssueflag") = Nothing
            If Not (Session("SessProductionIss" & "_" & Guidid) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessProductionIss" & "_" & Guidid), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessProductionIss" & "_" & Guidid) = dt
            End If

            If Not (Session("DT_PIssuesSerialNo" & "_" & Guidid) Is Nothing) Then
                Dim dtSerialNo As New DataTable
                dtSerialNo = CType(Session("DT_PIssuesSerialNo" & "_" & Guidid), DataTable)
                dtSerialNo.Rows.Clear()
                dtSerialNo.AcceptChanges()
                Session("DT_PIssuesSerialNo" & "_" & Guidid) = dtSerialNo
            End If

            If Not Session("DT_PIssuesSNoSummary" & "_" & Guidid) Is Nothing Then
                Dim dtSnoSummary As DataTable
                dtSnoSummary = CType(Session("DT_PIssuesSNoSummary" & "_" & Guidid), DataTable)
                dtSnoSummary.Rows.Clear()
                dtSnoSummary.AcceptChanges()
                Session("DT_PIssuesSNoSummary" & "_" & Guidid) = dtSnoSummary
            End If

        Catch ex As Exception
            Return
        End Try
    End Sub
    <WebMethod(EnableSession:=True)> _
    Public Function fn_GetItemData(ByVal strparam As String) As String
        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim retstring As String = ""
            Dim strItem As String = ""

            ds = dbac.fn_sp_DataSetTblNm("SP_10414_S_ItemsDetail", strparam, "ItD")

            Dim struom As String = ""
            Dim strTansUom As String = ""
            Dim intuomid, intItemid, intSpareIssuId, intTransUomId As Integer
            Dim dblUOMScale As Double
            Dim SpGravity As String = ""
            Dim intqty As Integer
            Dim transQty As Integer
            Dim Rate As Double = 0
            Dim intSerialNoType As Integer
            Dim DelFalg As Integer
            Dim intJobRMPID As Integer
            Dim strSerialNoName As String
            If Not ds Is Nothing Then
                If (ds.Tables("itd").Rows.Count > 0) Then
                    'strItem = RepNull(ds.Tables("itd").Rows(0)("ItemName"))
                    'intItemid = RepNull(ds.Tables("itd").Rows(0)("ItemID"))
                    'intqty = RepNull(ds.Tables("itd").Rows(0)("Qty"))
                    'transQty = RepNull(ds.Tables("itd").Rows(0)("TransQty"))
                    'intuomid = RepNull(ds.Tables("itd").Rows(0)("UOMID"))
                    'struom = RepNull(ds.Tables("itd").Rows(0)("UomName"))
                    'dblUOMScale = RepNull(ds.Tables("itd").Rows(0)("Scale"))
                    'SpGravity = RepNull(ds.Tables("itd").Rows(0)("SPGravity"))
                    'intSerialNoType = ds.Tables("itd").Rows(0)("SerialNo_Type")
                    strItem = ds.Tables("itd").Rows(0)("ItemName")
                    intItemid = ds.Tables("itd").Rows(0)("ItemID")
                    intSpareIssuId = ds.Tables("itd").Rows(0)("SpareIssueID")
                    intqty = ds.Tables("itd").Rows(0)("Qty")
                    struom = ds.Tables("itd").Rows(0)("UomName")
                    intuomid = ds.Tables("itd").Rows(0)("UOMID")
                    dblUOMScale = ds.Tables("itd").Rows(0)("Scale")
                    DelFalg = ds.Tables("itd").Rows(0)("DelFalg")
                    strTansUom = ds.Tables("itd").Rows(0)("TransUOMName")
                    intTransUomId = ds.Tables("itd").Rows(0)("TransUOMId")
                    transQty = ds.Tables("itd").Rows(0)("TransQty")
                    SpGravity = ds.Tables("itd").Rows(0)("SPGravity")
                    intSerialNoType = ds.Tables("itd").Rows(0)("SerialNo_Type")
                    intJobRMPID = ds.Tables("itd").Rows(0)("JobRMPID")
                    strSerialNoName = ds.Tables("itd").Rows(0)("SerialNoName")
                End If
            End If
            retstring = strItem & "^" & intItemid & "^" & intSpareIssuId & "^" & intqty & "^" & struom & "^" & intuomid & "^" & dblUOMScale & "^" & DelFalg & "^" & strTansUom & "^" & intTransUomId & "^" & transQty & "^" & SpGravity & "^" & intSerialNoType & "^" & intJobRMPID & "^" & strSerialNoName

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
            astrSql.Add("SP_S_10411_FindJobNo") 'sp_00899_s_FindJobNo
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

    <WebMethod(EnableSession:=True)> _
 Public Function GetItemNameData(ByVal searchtest As String, ByVal jobid As Integer, ByVal against As Integer, ByVal intShowAll As Integer, ByVal intJobStageID As Integer) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        Dim strparam As String
        If against = 0 Then
            astrData.Add(dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
            astrSql.Add("SP_ItemNameSearch")
            astrtblnm.Add("AG")
        ElseIf against = 1 Then
            If intShowAll = 1 Then
                strparam = dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
                strparam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                strparam &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, jobid, 0)
                astrData.Add(strparam)
                astrSql.Add("USP_20135_S_ItemNameListExJobItems")
                astrtblnm.Add("AG")
            Else
                strparam = dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
                strparam &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, jobid, 1)
                strparam &= dbac.fn_concat("JobStageID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intJobStageID, 0)
                astrData.Add(strparam)
                'astrSql.Add("SP_S_10412_RMPlan_Summary")
                astrSql.Add("USP_20134_S_RMPlan_ItemNameList")
                astrtblnm.Add("AG")
            End If
        End If
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("ag"), "Item", "itemid")
        Return ret
    End Function
    <WebMethod(EnableSession:=True)> _
Public Function GetItemData(ByVal searchtest As String, ByVal jobid As Integer, ByVal against As Integer, ByVal intShowAll As Integer, ByVal intJobStageID As Integer) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        Dim strparam As String
        If against = 0 Then
            astrData.Add(dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
            astrSql.Add("SP_ItemSearch")
            astrtblnm.Add("AG")
        ElseIf against = 1 Then
            If intShowAll = 1 Then
                strparam = dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
                strparam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                strparam &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, jobid, 0)
                astrData.Add(strparam)
                astrSql.Add("USP_20135_S_ItemListExJobItems")
                astrtblnm.Add("AG")
            Else
                strparam = dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
                strparam &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, jobid, 1)
                strparam &= dbac.fn_concat("JobStageID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intJobStageID, 0)
                astrData.Add(strparam)
                'astrSql.Add("SP_S_10412_RMPlan_Summary")
                astrSql.Add("USP_20134_S_RMPlan_ItemList")
                astrtblnm.Add("AG")
            End If
        End If
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("ag"), "PartNumber", "itemid")
        Return ret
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
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList


            strData = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
            strData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 1)
            strData &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
            strData &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
            strData &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            strData &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strItemID, 1)
            strData &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strVoucherID, 1)
            strData &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.STOCKOUTBRANCH, 0)
            astrData.Add(strData)
            astrSql.Add("sp_00841_S_Stock")
            astrtblnm.Add("stock")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)


            astrData.Clear()
            astrSql.Clear()
            astrtblnm.Clear()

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

            astrData.Add(strData)
            astrSql.Add("SP_10262_S_CostPriceValue_WOT")
            astrtblnm.Add("CostRate")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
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
    Public Function GetConvUOMResult1(ByVal strParam As String) As String
        Dim dsConvUOM As New DataSet
        Dim dbac As New DBAccess.DBAccess
        Dim strConvQty As String = "0"
        Dim strConvRate As String = "0"

        Try
            dsConvUOM = dbac.fn_sp_DataSet("sp_10301_S_UOMConversion_1", strParam)

            If Not dsConvUOM Is Nothing Then
                If (dsConvUOM.Tables(0).Rows.Count > 0) Then
                    strConvQty = dsConvUOM.Tables(0).Rows(0)("Quantity")
                    strConvRate = dsConvUOM.Tables(0).Rows(0)("Rate")
                End If
            End If
            Return strConvQty & "^" & strConvRate
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    'To List Detail Based on BarCode Value
    <WebMethod(EnableSession:=True)> _
    Public Function fnBarCodeDetails(ByVal strparam As String) As String
        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim retstring As String = ""
            Dim strItem As String = ""

            ds = dbac.fn_sp_DataSetTblNm("SP_10524_S_BarCodeDetails_PISSUE", strparam, "BarCode")

            Dim strPartNumber As String = ""
            Dim struom As String = ""
            Dim intuomid, intItemid As Integer
            Dim dblUOMScale As Double
            Dim SpGravity As String = ""
            Dim intqty As Integer
            Dim Rate As Double = 0
            If Not ds Is Nothing Then
                If (ds.Tables("BarCode").Rows.Count > 0) Then
                    strPartNumber = RepNull(ds.Tables("BarCode").Rows(0)("PartNumber"))
                    strItem = RepNull(ds.Tables("BarCode").Rows(0)("Item"))
                    intItemid = RepNull(ds.Tables("BarCode").Rows(0)("ItemID"))
                    intqty = 0
                    intuomid = RepNull(ds.Tables("BarCode").Rows(0)("UOMID"))
                    struom = RepNull(ds.Tables("BarCode").Rows(0)("UomName"))
                    dblUOMScale = RepNull(ds.Tables("BarCode").Rows(0)("Scale"))
                    SpGravity = RepNull(ds.Tables("BarCode").Rows(0)("SPGravity"))
                End If
            End If
            retstring = strPartNumber & "^" & strItem & "^" & intItemid & "^" & intqty & "^" & intuomid & "^" & struom & "^" & dblUOMScale & "^" & SpGravity
            Return retstring
        Catch ex As Exception

        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnGetSerialNoData_PIssue(ByVal searchtest As String, ByVal intSerialNoItemID As Integer, ByVal intSerialNoItemType As Integer, ByVal intAgainst As Integer, ByVal strShowAllBatch As String, ByVal intJobId As String, ByVal intJobRMPId As String, ByVal intStockPointID As String) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        Dim strParam As String = ""
        strParam = dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
        strParam &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intSerialNoItemID, 1)
        strParam &= dbac.fn_concat("SerialNo_Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intSerialNoItemType, 1)
        strParam &= dbac.fn_concat("Against", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intAgainst, 1)
        strParam &= dbac.fn_concat("ShowAll", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Val(strShowAllBatch), 1)
        strParam &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(intJobId = "0", "", Val(intJobId)), 1)
        strParam &= dbac.fn_concat("JobRMPId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(intJobRMPId = "0", "", Val(intJobRMPId)), 1)
        strParam &= dbac.fn_concat("BranchId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
        strParam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intStockPointID, 0)
        astrData.Add(strParam)
        astrSql.Add("SerialNoList_Test")
        'astrSql.Add("SP_02507_S_InvSerialNoData")
        astrtblnm.Add("SerialNo")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("SerialNo"), "SerialNo", "ItemID")
        Return ret
    End Function

    'Private Function chkJobDate(ByVal strJobID As String)
    '    Try
    '        If intAgainst = 2 Then
    '            Dim arsqldate As New ArrayList
    '            Dim arstrdate As New ArrayList
    '            With dt.DefaultView
    '                .Sort = "POId"

    '                Dim strpoid As String = ""

    '                For intCnt = 0 To .Count - 1
    '                    ds = Nothing
    '                    If strpoid <> CStr(.Item(intCnt)("POId")) Then
    '                        strdata = dbac.fn_concat("POID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, .Item(intCnt)("POId"), 0)
    '                        arstrdate.Add(strdata)
    '                        arsqldate.Add("sp_00370_S_PODate")
    '                        strpoid = CStr(.Item(intCnt)("POId"))
    '                    End If
    '                Next
    '                strpoid = ""
    '                ds = dbac.fn_sp_DataSet(arsqldate, arstrdate)

    '                Dim intIndex As Integer = 0
    '                For intCnt = 0 To .Count - 1
    '                    If strpoid <> CStr(.Item(intCnt)("POId")) Then
    '                        If hiddate < CDate(ds.Tables(CStr(intIndex)).Rows(0)("PODate")) Then
    '                            strMessage &= CStr(.Item(intCnt)("PONO")) & "/" & Format(CDate(CStr(ds.Tables(CStr(intIndex)).Rows(0)("PODate"))), "dd-MMM-yyyy") & ","
    '                        End If
    '                        intIndex = intIndex + 1
    '                        strpoid = CStr(.Item(intCnt)("POId"))
    '                    End If
    '                Next
    '            End With
    '            If (strMessage.Length > 0) Then
    '                Return "Voucher Date Should be > = PO Date (PO :  " & Left(strMessage, strMessage.Length - 1) & " )"
    '            End If
    '        End If
    '    Catch ex As Exception

    '    End Try
    'End Function

    Private Function fnIIsDBNull(ByVal objField As Object, Optional ByVal objReturn As Object = "") As Object
        Try
            If IsDBNull(objField) Then
                Return objReturn
            Else
                Return objField
            End If
        Catch ex As Exception
            Return objReturn
        End Try
    End Function
End Class
