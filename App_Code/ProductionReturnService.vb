Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class ProductionReturnService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    ' Dim dbac As New DBAccess.DBAccess()
    Dim dbac As New ClsDBAccess.ClsDBAccess

    Dim strerrmsg As String
    Dim ds As DataSet
    Dim jobid As Integer
    Dim objProdIss As ProductionReturnService
    Dim lngSearchList As New SearchList
    Dim Guidid As String = ""

    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Try
            Dim strretval As String = ""
            If strparam = "" Then
                Return ""
            End If
            Dim QtyOverRide = Split(strparam, "^")
            strparam = ""
            strparam = QtyOverRide(0)
            Guidid = QtyOverRide(3)
            Dim dt As System.Data.DataTable
            Dim STRDATA As String
            Dim ardata As New ArrayList
            Dim arsql As New ArrayList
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

            If (Not HttpContext.Current.Session("SessProductionRtn" & "_" & Guidid) Is Nothing) Then
                Dim j As Integer
                Dim totalqty As Decimal = 0
                Dim STRDATA1 As String
                Dim SOID = Split(strparam, "~")
                STRDATA = SOID(7)

                dt = CType(HttpContext.Current.Session("SessProductionRtn" & "_" & Guidid), System.Data.DataTable)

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
                    drStock = dbac.fn_UpdateDetail_Dt_DX(dt)
                End If

                For intIndex = 0 To drStock.Length - 1
                    strparam2 = dbac.fn_concat("ProductionIssueID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drStock(intIndex)("ProductionIssueID"), 1)
                    strparam2 &= dbac.fn_concat("ProductionReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                    strparam2 &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drStock(intIndex)("ItemId"), 0)

                    arCdata.Add(strparam2)
                    arCsql.Add("SP_10813_S_ItemStock")
                    arCTName.Add("Stock" & CStr(intIndex))
                Next

                If arCsql.Count > 0 Then
                    dsStock = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)
                    If Not dsStock Is Nothing Then
                        strerrmsg = ""
                        'Date wise Stock Checking
                        For intIndex = 0 To drStock.Length - 1
                            If dsStock.Tables("Stock" & CStr(intIndex)).Rows.Count > 0 Then
                                strCurrentStock = dsStock.Tables("Stock" & CStr(intIndex)).Rows(0)("Stock")
                            Else
                                strCurrentStock = 0
                            End If

                            ''Convert.ToDouble(strCurrentStock)
                            ''If strCurrentStock = "" Then
                            ''    strCurrentStock = 0
                            ''End If

                            If Convert.ToDouble(strCurrentStock) < CDbl(drStock(intIndex)("Qty")) Then
                                'If CDbl(strCurrentStock) < CDbl(drStock(intIndex)("Qty")) Then
                                strerrmsg &= drStock(intIndex)("Partnumber") & ": Qty Should be <=" & strCurrentStock & "(Issued Quantity)" & Chr(13)
                            End If
                        Next

                        If (strerrmsg <> "") Then
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.MFGPRODUCTIONRETURN, "", "", 1, strerrmsg)
                            Return strerrmsg
                        End If
                    End If
                End If
                Dim strDateVal As String = sb_checkVoDate(QtyOverRide(1), strDate)
                If (strDateVal <> "") Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.MFGPRODUCTIONRETURN, "", "", 1, strDateVal)
                    Return strDateVal
                End If

                'Return sb_checkVoDate(QtyOverRide(1), strDate)


                intIndex = 0
                For intIndex = 0 To drStock.Length - 1
                    StrCostPrice = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
                    StrCostPrice &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, StockPointID, 1)
                    StrCostPrice &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drStock(intIndex)("ItemId"), 1)
                    StrCostPrice &= dbac.fn_concat("SalQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drStock(intIndex)("TransQty"), 1)
                    If dsStock.Tables("Stock" & CStr(intIndex)).Rows.Count > 0 Then
                        StrCostPrice &= dbac.fn_concat("StockQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dsStock.Tables("stock" & CStr(intIndex)).Rows(0)("Stock"), 0)
                    Else
                        StrCostPrice &= dbac.fn_concat("StockQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 0)
                    End If
                    arCdata.Add(StrCostPrice)
                    arCsql.Add("SP_10262_S_CostPriceValue")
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
                    BaseCost.Add(dsCostPrice.Tables("CostRate" & CStr(drStock(intIndex)("ItemId"))).Rows(0)("CostPrice"), "_" & drStock(intIndex)("ItemId") & intIndex)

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
                        TransCost.Add(Val(strTransCostPrice(1)), "_" & drStock(intIndex)("ItemId") & intIndex)
                    Else
                        TransCost.Add(dsCostPrice.Tables("CostRate" & CStr(drStock(intIndex)("ItemId"))).Rows(0)("CostPrice"), "_" & drStock(intIndex)("ItemId") & intIndex)
                    End If
                Next

                strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))
                strparam = strparam.Replace("pTotalQty", totalqty)
                strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))
                strparam = strparam.Replace("CDATE", dbac.fn_LocalDt(Session("timeoffset")))
                ardata.Add(strparam)
                arsql.Add("SP_10808_IU_ProductionReturns")
                STRDATA = ""
                intIndex = 0

                dvCostPrice = dbac.fn_UpdateDetail_Dt_DX(dt)

                For intIndex = 0 To dvCostPrice.Length - 1
                    STRDATA = dbac.fn_concat("ProdRtnId", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                    STRDATA &= dbac.fn_concat("ProdIssId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvCostPrice(intIndex)("ProductionIssueID"), 1)
                    STRDATA &= dbac.fn_concat("ProductionIssueDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvCostPrice(intIndex)("ProductionIssueDetailID"), 1)
                    STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvCostPrice(intIndex)("ItemId"), 1)
                    STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dvCostPrice(intIndex)("Qty"), 1)
                    STRDATA &= dbac.fn_concat("CostPrice", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, BaseCost.Item("_" & dvCostPrice(intIndex)("ItemId") & intIndex), 1)
                    STRDATA &= dbac.fn_concat("Trans_CostPrice", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, TransCost.Item("_" & dvCostPrice(intIndex)("ItemId") & intIndex), 1)
                    STRDATA &= dbac.fn_concat("Trans_Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dvCostPrice(intIndex)("Qty"), 1)
                    STRDATA &= dbac.fn_concat("Trans_UOMID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvCostPrice(intIndex)("TransUOMID"), 1)
                    STRDATA &= dbac.fn_concat("Packing", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvCostPrice(intIndex)("PKG"), 1)
                    STRDATA &= dbac.fn_concat("ProdRtnDetId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)
                    ardata.Add(STRDATA)
                    arsql.Add("SP_10809_IU_ProductionReturnDetails")
                Next

                If totalqty <= 0 Then
                    strretval = "Caution: It seems you have double clicked, here after kindly click once."
                End If

                If strretval <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.MFGPRODUCTIONRETURN, "", "", 1, strretval)
                    Return strretval
                End If
            End If

            strretval = dbac.fn_InsMasDet_RetAutos(arsql, ardata)

            If strretval.IndexOf(":") >= 1 Then
                Dim strTransLogId() As String = strretval.Split(":")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.MFGPRODUCTIONRETURN, strTransLogId(0), strTransLogId(1), 1)
                sb_SessClear()
            End If
            Return strretval

        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Try
            Guidid = strparam
            Dim dt As System.Data.DataTable
            dt = CType(HttpContext.Current.Session("SessProductionRtn" & "_" & Guidid), System.Data.DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            HttpContext.Current.Session("SessProductionRtn" & "_" & Guidid) = dt
            Return "1"
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Try
            Dim strReturn As String
            Dim strTraNo() As String = strparam.Split("^")
            strparam = strTraNo(0)
            strReturn = (dbac.fn_sp_Execute("SP_10811_D_ProductionReturns", strparam))
            If strReturn <> "-1" And strReturn = "1" Then
                Dim strTransLogId As String = dbac.fn_StrRetVal(strparam, "ProductionReturnID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.MFGPRODUCTIONRETURN, strTransLogId, strTraNo(1), 3)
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
            Dim strretval As String = ""

            If strparam = "" Then
                Return ""
            End If

            Dim QtyOverRide = Split(strparam, "^")
            strparam = ""
            strparam = QtyOverRide(0)
            Guidid = QtyOverRide(4)
            Dim dt As System.Data.DataTable
            Dim STRDATA As String
            Dim ardata As New ArrayList
            Dim arsql As New ArrayList
            Dim astrData As New ArrayList()
            Dim astrSql As New ArrayList()
            Dim astrtblnm As New ArrayList()
            Dim strAgainst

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
            Dim ProductionRtnId As Integer = dbac.fn_StrRetVal(strparam, "ProductionReturnID")
            Dim strDate As String = dbac.fn_StrRetVal(strparam, "Date")
            Dim dvCostPrice() As DataRow
            Dim strparamUOM As String = ""
            Dim strparam2 As String = ""
            Dim StrCostPrice As String = ""

            If (Not HttpContext.Current.Session("SessProductionRtn" & "_" & Guidid) Is Nothing) Then
                Dim j As Integer
                Dim totalqty As Decimal = 0
                Dim STRDATA1 As String
                Dim SOID = Split(strparam, "~")
                STRDATA = SOID(7)

                Dim strVoucherID As String = dbac.fn_StrRetVal(strparam, "ProductionReturnID")
                Dim strStockPointID As String = dbac.fn_StrRetVal(strparam, "StockPointID")

                dt = CType(HttpContext.Current.Session("SessProductionRtn" & "_" & Guidid), System.Data.DataTable)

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

                Dim strIssueQty As String = 0

                If Not dtQtyCheck Is Nothing Then
                    drStock = dbac.fn_UpdateDetail_Dt_DX(dt)
                End If

                Dim chkNevStockResult As String = CheckQtyBeforeInsertUpdateNevStock(strVoucherID, strStockPointID, strDate)
                If chkNevStockResult <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.MFGPRODUCTIONRETURN, ProductionRtnId, QtyOverRide(3), 2, chkNevStockResult)
                    Return chkNevStockResult
                End If

                For intIndex = 0 To drStock.Length - 1
                    strparam2 = dbac.fn_concat("ProductionIssueID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drStock(intIndex)("ProductionIssueID"), 1)
                    strparam2 &= dbac.fn_concat("ProductionReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ProductionRtnId, 1)
                    strparam2 &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drStock(intIndex)("ItemId"), 0)

                    arCdata.Add(strparam2)
                    arCsql.Add("SP_10813_S_ItemStock")
                    arCTName.Add("Stock" & CStr(intIndex))
                Next

                If arCsql.Count > 0 Then
                    dsStock = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)
                    If Not dsStock Is Nothing Then
                        strerrmsg = ""
                        'Date wise Stock Checking
                        For intIndex = 0 To drStock.Length - 1
                            If dsStock.Tables("Stock" & CStr(intIndex)).Rows.Count > 0 Then
                                strCurrentStock = dsStock.Tables("Stock" & CStr(intIndex)).Rows(0)("Stock")
                            Else
                                strCurrentStock = 0
                            End If

                            ''Convert.ToDouble(strCurrentStock)
                            ''If strCurrentStock = "" Then
                            ''    strCurrentStock = 0
                            ''End If

                            If Convert.ToDouble(strCurrentStock) < CDbl(drStock(intIndex)("Qty")) Then
                                'If CDbl(strCurrentStock) < CDbl(drStock(intIndex)("Qty")) Then
                                strerrmsg &= drStock(intIndex)("Partnumber") & ": Qty Should be <=" & strCurrentStock & "(Issued Quantity)" & Chr(13)
                            End If
                        Next

                        If (strerrmsg <> "") Then
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.MFGPRODUCTIONRETURN, ProductionRtnId, QtyOverRide(3), 2, strerrmsg)
                            Return strerrmsg
                        End If
                    End If
                End If


                'If arCsql.Count > 0 Then
                '    dsStock = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)
                '    If Not dsStock Is Nothing Then
                '        strerrmsg = ""
                '        'Date wise Stock Checking
                '        For intIndex = 0 To drStock.Length - 1
                '            If dsStock.Tables("Stock" & CStr(intIndex)).Rows.Count > 0 Then
                '                strIssueQty = dsStock.Tables("Stock" & CStr(intIndex)).Rows(0)("Stock")
                '            End If
                '            If CDbl(strIssueQty) < CDbl(drStock(intIndex)("Qty")) Then
                '                strerrmsg &= drStock(intIndex)("Partnumber") & ": Qty Should be <=" & strIssueQty & "(Issued Quantity)" & Chr(13)
                '            End If
                '        Next
                '        If (strerrmsg <> "") Then
                '            Return strerrmsg
                '        End If
                '    End If
                'End If

                Dim strDateVal As String = sb_checkVoDate(QtyOverRide(1), strDate)
                If (strDateVal <> "") Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.MFGPRODUCTIONRETURN, ProductionRtnId, QtyOverRide(3), 2, strDateVal)
                    Return strDateVal
                End If
                'Return sb_checkVoDate(QtyOverRide(1), strDate)

                intIndex = 0
                For intIndex = 0 To drStock.Length - 1
                    StrCostPrice = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
                    StrCostPrice &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, StockPointID, 1)
                    StrCostPrice &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drStock(intIndex)("ItemId"), 1)
                    StrCostPrice &= dbac.fn_concat("SalQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drStock(intIndex)("TransQty"), 1)

                    If dsStock.Tables("Stock" & CStr(intIndex)).Rows.Count > 0 Then
                        StrCostPrice &= dbac.fn_concat("StockQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dsStock.Tables("stock" & CStr(intIndex)).Rows(0)("Stock"), 0)
                    Else
                        StrCostPrice &= dbac.fn_concat("StockQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 0)
                    End If

                    arCdata.Add(StrCostPrice)
                    arCsql.Add("SP_10262_S_CostPriceValue")
                    arCTName.Add("CostRate" & CStr(drStock(intIndex)("ItemId")))
                Next

                dsCostPrice = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)

                'TransCostprice
                intIndex = 0
                Dim strTransCostPrice() As String
                strparamUOM = ""
                Dim TransCost As New Collection
                Dim BaseCost As New Collection

                'For intIndex = 0 To drStock.Length - 1
                '    BaseCost.Add(dsCostPrice.Tables("CostRate" & CStr(drStock(intIndex)("ItemId"))).Rows(0)("CostPrice"), "_" & drStock(intIndex)("ItemId"))

                '    If (drStock(intIndex)("UOMId") <> drStock(intIndex)("TransUOMID")) Then
                '        If (drStock(intIndex)("TransUOMID")) = 1 Then
                '            strparamUOM = dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 2, 1)
                '        ElseIf (drStock(intIndex)("TransUOMID")) = 2 Then
                '            strparamUOM = dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1)
                '        End If
                '        strparamUOM &= dbac.fn_concat("Qty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 1)
                '        strparamUOM &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dsCostPrice.Tables("CostRate" & CStr(drStock(intIndex)("ItemId"))).Rows(0)("CostPrice"), 1)
                '        strparamUOM &= dbac.fn_concat("SPGravity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drStock(intIndex)("SPGravity"), 0)
                '        strTransCostPrice = Split(GetConvUOMResult1(strparamUOM), "^")
                '        TransCost.Add(Val(strTransCostPrice(1)), "_" & drStock(intIndex)("ItemId"))
                '    Else
                '        TransCost.Add(dsCostPrice.Tables("CostRate" & CStr(drStock(intIndex)("ItemId"))).Rows(0)("CostPrice"), "_" & drStock(intIndex)("ItemId"))
                '    End If
                'Next

                For intIndex = 0 To drStock.Length - 1
                    BaseCost.Add(dsCostPrice.Tables("CostRate" & CStr(drStock(intIndex)("ItemId"))).Rows(0)("CostPrice"), "_" & drStock(intIndex)("ItemId") & intIndex)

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
                        TransCost.Add(Val(strTransCostPrice(1)), "_" & drStock(intIndex)("ItemId") & intIndex)
                    Else
                        TransCost.Add(dsCostPrice.Tables("CostRate" & CStr(drStock(intIndex)("ItemId"))).Rows(0)("CostPrice"), "_" & drStock(intIndex)("ItemId") & intIndex)
                    End If
                Next


                Dim strDelete As String
                Dim str
                Dim intCount As Integer

                If (Not HttpContext.Current.Session("SessProductRtnID" & "_" & Guidid) Is Nothing) Then
                    strDelete = CType(HttpContext.Current.Session("SessProductRtnID" & "_" & Guidid), String)
                    If strDelete.Trim <> "" Then
                        str = strDelete.Split(",")
                        For intCount = 0 To UBound(str)
                            strDelete = dbac.fn_concat("@ProdReturnDetId", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, str(intCount), 0)
                            ardata.Add(strDelete)
                            arsql.Add("SP_10420_D_ProdReturn")
                        Next
                    End If
                End If

                strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))
                strparam = strparam.Replace("pTotalQty", totalqty)
                strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))
                strparam = strparam.Replace("CDATE", dbac.fn_LocalDt(Session("timeoffset")))
                ardata.Add(strparam)
                arsql.Add("SP_10808_IU_ProductionReturns")
                STRDATA = ""

                dvCostPrice = dbac.fn_UpdateDetail_Dt_DX(dt)

                For intIndex = 0 To dvCostPrice.Length - 1
                    STRDATA = dbac.fn_concat("ProdRtnId", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ProductionRtnId, 1)
                    STRDATA &= dbac.fn_concat("ProdIssId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvCostPrice(intIndex)("ProductionIssueID"), 1)
                    STRDATA &= dbac.fn_concat("ProductionIssueDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvCostPrice(intIndex)("ProductionIssueDetailID"), 1)
                    STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvCostPrice(intIndex)("ItemId"), 1)
                    STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dvCostPrice(intIndex)("Qty"), 1)
                    'STRDATA &= dbac.fn_concat("CostPrice", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, BaseCost.Item("_" & dvCostPrice(intIndex)("ItemId")), 1)
                    'STRDATA &= dbac.fn_concat("Trans_CostPrice", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, TransCost.Item("_" & dvCostPrice(intIndex)("ItemId")), 1)
                    STRDATA &= dbac.fn_concat("CostPrice", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, BaseCost.Item("_" & dvCostPrice(intIndex)("ItemId") & intIndex), 1)
                    STRDATA &= dbac.fn_concat("Trans_CostPrice", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, TransCost.Item("_" & dvCostPrice(intIndex)("ItemId") & intIndex), 1)
                    STRDATA &= dbac.fn_concat("Trans_Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dvCostPrice(intIndex)("Qty"), 1)
                    STRDATA &= dbac.fn_concat("Trans_UOMID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvCostPrice(intIndex)("TransUOMID"), 1)
                    STRDATA &= dbac.fn_concat("Packing", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvCostPrice(intIndex)("PKG"), 1)
                    STRDATA &= dbac.fn_concat("ProdRtnDetId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvCostPrice(intIndex)("PRtnDetailID"), 0)
                    ardata.Add(STRDATA)
                    arsql.Add("SP_10809_IU_ProductionReturnDetails")
                Next

                If totalqty <= 0 Then
                    strretval = "Caution: It seems you have double clicked, here after kindly click once."
                End If
                If strretval <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.MFGPRODUCTIONRETURN, ProductionRtnId, QtyOverRide(3), 2, strretval)
                    Return strretval
                End If

            End If

            strretval = dbac.fn_sp_Execute(arsql, ardata)
            If strretval <> "-1" And strretval <> "-100" And IsNumeric(strretval) Then
                Dim strTraID As String = dbac.fn_StrRetVal(strparam, "ProductionReturnID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.MFGPRODUCTIONRETURN, strTraID, QtyOverRide(3), 2)
                sb_SessClear()
            End If
            Return strretval

        Catch ex As Exception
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
            HttpContext.Current.Session("SessProductRtnID" & "_" & Guidid) = Nothing
            'HttpContext.Current.Session("ProdIssueflag") = Nothing
            If Not (Session("SessProductionRtn" & "_" & Guidid) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessProductionRtn" & "_" & Guidid), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessProductionRtn" & "_" & Guidid) = dt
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

            ds = dbac.fn_sp_DataSetTblNm("USP_20126_S_ItemsDetail", strparam, "ItD")

            Dim struom As String = ""
            Dim strBaseUOM As String = ""
            Dim intuomid, PKG, TransUOMID, DelFalg, intItemid, ProductionReturnID, PRtnDetailID, ProductionIssueDetailID, ProductionIssueID As Integer
            Dim dblUOMScale As Double
            Dim SpGravity As String = ""
            Dim intqty As Decimal
            Dim TransQty As Decimal
            Dim Rate As Double = 0
            If Not ds Is Nothing Then
                If (ds.Tables("itd").Rows.Count > 0) Then
                    strItem = RepNull(ds.Tables("itd").Rows(0)("Item"))
                    intItemid = RepNull(ds.Tables("itd").Rows(0)("ItemId"))
                    PRtnDetailID = RepNull(ds.Tables("itd").Rows(0)("PRtnDetailID"))
                    intqty = RepNull(ds.Tables("itd").Rows(0)("Qty"))
                    struom = RepNull(ds.Tables("itd").Rows(0)("UOM"))
                    strBaseUOM = RepNull(ds.Tables("itd").Rows(0)("BaseUOMName"))
                    intuomid = RepNull(ds.Tables("itd").Rows(0)("UOMId"))
                    dblUOMScale = RepNull(ds.Tables("itd").Rows(0)("Scale"))
                    DelFalg = 0
                    TransUOMID = RepNull(ds.Tables("itd").Rows(0)("TransUOMID"))
                    TransQty = RepNull(ds.Tables("itd").Rows(0)("TransQty"))
                    SpGravity = RepNull(ds.Tables("itd").Rows(0)("SPGravity"))
                    PKG = RepNull(ds.Tables("itd").Rows(0)("PKG"))
                    ProductionIssueID = RepNull(ds.Tables("itd").Rows(0)("ProductionIssueID"))
                    ProductionReturnID = RepNull(ds.Tables("itd").Rows(0)("ProductionReturnID"))
                    ProductionIssueDetailID = RepNull(ds.Tables("itd").Rows(0)("ProductionIssueDetailID"))

                End If
                retstring = strItem & "^" & intItemid & "^" & PRtnDetailID & "^" & intqty & "^" & struom & "^" & strBaseUOM & "^" & intuomid & "^" & dblUOMScale & "^" & DelFalg & "^" & TransUOMID & "^" & TransQty & "^" & SpGravity & "^" & PKG & "^" & ProductionIssueID & "^" & ProductionReturnID & "^" & ProductionIssueDetailID

            End If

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
    Public Function GetIssueNo(ByVal searchtest As String, ByVal strStockPointID As String, ByVal strDate As String, ByVal jobid As Integer, ByVal ItemId As Integer) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            Dim strparam As String
            'ItemID 
            If (ItemId <> 0) Then
                strparam = dbac.fn_concat("No", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
                strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("Finyear"), 1)
                strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                strparam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 1)
                strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strDate, 1)
                strparam &= dbac.fn_concat("JobId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, jobid, 1)
                strparam &= dbac.fn_concat("ItemId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ItemId, 0)
                astrData.Add(strparam)
                astrSql.Add("SP_20352_S_PIssueNo")
                astrtblnm.Add("AG")
            Else
                strparam = dbac.fn_concat("No", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
                strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("Finyear"), 1)
                strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                strparam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 1)
                strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strDate, 0)
                astrData.Add(strparam)
                astrSql.Add("SP_10804_S_IssueNo")
                astrtblnm.Add("AG")

            End If
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)

            Dim cv As New ConvertDtToStr, ret As String
            ret = cv.ConvertDtToStr(ds.Tables("ag"), "IssueNo", "ProductionIssueID")
            'If ret = "" Then
            '    ret = "InValid Batch Number"
            'End If
            Return ret
        Catch ex As Exception
            Return "InValid Batch Number"
        End Try
    End Function
    ', ByVal against As Integer, ByVal intShowAll As Integer
    <WebMethod(EnableSession:=True)> _
 Public Function GetItemData(ByVal searchtest As String, ByVal IssueNo As Integer) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        Dim strparam As String

        'If against = 0 Then
        '    astrData.Add(dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
        '    astrSql.Add("SP_ItemSearch")
        '    astrtblnm.Add("AG")
        'ElseIf against = 1 Then
        '    If intShowAll = 1 Then
        '        astrData.Add(dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
        '        astrSql.Add("SP_ItemSearch")
        '        astrtblnm.Add("AG")
        '    Else
        'strparam = dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
        'strparam &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, jobid, 0)
        'astrData.Add(strparam)
        'astrSql.Add("SP_S_10412_RMPlan_Summary")
        'astrtblnm.Add("AG")
        '    End If
        'End If

        strparam = dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
        strparam &= dbac.fn_concat("IssueNo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IssueNo, 0)
        astrData.Add(strparam)
        astrSql.Add("SP_10807_S_ItemSearch")
        astrtblnm.Add("AG")

        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("ag"), "PartNumber", "itemid")
        Return ret
    End Function

    <WebMethod(EnableSession:=True)> _
 Public Function GetItemNameData(ByVal searchtest As String, ByVal IssueNo As Integer) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        Dim strparam As String

        'If against = 0 Then
        '    astrData.Add(dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
        '    astrSql.Add("SP_ItemSearch")
        '    astrtblnm.Add("AG")
        'ElseIf against = 1 Then
        '    If intShowAll = 1 Then
        '        astrData.Add(dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
        '        astrSql.Add("SP_ItemSearch")
        '        astrtblnm.Add("AG")
        '    Else
        'strparam = dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
        'strparam &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, jobid, 0)
        'astrData.Add(strparam)
        'astrSql.Add("SP_S_10412_RMPlan_Summary")
        'astrtblnm.Add("AG")
        '    End If
        'End If

        strparam = dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
        strparam &= dbac.fn_concat("IssueNo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IssueNo, 0)
        astrData.Add(strparam)
        astrSql.Add("SP_10807_S_ItemNameSearch")
        astrtblnm.Add("AG")

        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("ag"), "Item", "itemid")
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
            astrSql.Add("SP_10262_S_CostPriceValue")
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
    Public Function sb_checkVoDate(ByVal strVoID As String, ByVal strDate As String) As String
        Try
            Dim strMessage As String = ""
            If (strVoID <> "") Then
                Dim strIssueID As String = ""
                Dim arsqldate As New ArrayList
                Dim arstrdate As New ArrayList
                Dim dsDate As DataSet
                strIssueID = dbac.fn_concat("ProductionIssueID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strVoID, 0)
                arstrdate.Add(strIssueID)
                arsqldate.Add("USP_00055_S_ProdIssDate")

                dsDate = dbac.fn_sp_DataSet(arsqldate, arstrdate)
                If Not dsDate Is Nothing Then
                    Dim inti As Integer = 0
                    If dsDate.Tables(0).Rows(0)("ProdIssDate") Is System.DBNull.Value <> True Then
                        If CDate(strDate) < CDate(dsDate.Tables(0).Rows(0)("ProdIssDate")) Then
                            strMessage &= "Production Return Date should be >= Production Issue Date " & "/" & dsDate.Tables(0).Rows(0)("ProdIssDate")
                        End If
                    End If
                End If
                Return strMessage
            End If
        Catch ex As Exception

        End Try
    End Function

    Private Function CheckQtyBeforeInsertUpdateNevStock(ByVal strVoucherID As String, ByVal strStockPoint As String, ByVal StrDate As String) As String
        Try
            Dim ds As New System.Data.DataSet, dt As New System.Data.DataTable
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList
            Dim strData As String = ""
            dt = CType(HttpContext.Current.Session("SessProductionRtn" & "_" & Guidid), System.Data.DataTable)

            Dim Dvaq() As Data.DataRow
            Dim intIndex As Integer
            Dim intCnt As Integer
            Dim strMessage As String = ""
            Dvaq = dbac.fn_UpdateDetail_Dt_DX(dt)


            For intIndex = 0 To Dvaq.Length - 1
                If (Dvaq.Length > 0) Then
                    strData = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                    strData &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPoint, 1)
                    strData &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1) 'StrDate, 1)
                    strData &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                    strData &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                    strData &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intIndex)("ItemId"), 1)
                    strData &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                    strData &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.MFGPRODUCTIONRETURN, 1)
                    strData &= dbac.fn_concat("Optional_Voucher", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)
                    astrData.Add(strData)
                    astrSql.Add("sp_00841_S_Stock")
                    astrNme.Add("stock" & CStr(intIndex))
                End If
            Next

            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

            If strVoucherID > 0 Then
                If Not ds Is Nothing Then
                    Dim strQty As String = "0"
                    Dim cSL As New SearchList
                    Dim strUOMQtyResult() As String
                    strMessage = ""
                    Dim strParam As String = ""
                    For intCnt = 0 To Dvaq.Length - 1
                        If ds.Tables("stock" & CStr(intCnt)).Rows.Count > 0 Then
                            If Dvaq(intCnt)("ICURRENT_AMD") <> "I" Then
                                If strVoucherID > 0 Then

                                    If CInt(Dvaq(intCnt)("UOMId")) <> CInt(Dvaq(intCnt)("TransUOMID")) Then
                                        If Dvaq(intCnt)("TransUOMID") = 1 Then
                                            strParam = dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 2, 1)
                                        ElseIf Dvaq(intCnt)("TransUOMID") = 2 Then
                                            strParam = dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1)
                                        End If
                                        strParam &= dbac.fn_concat("Qty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ds.Tables("stock" & CStr(intCnt)).Rows(0)("Stock"), 1)
                                        strParam &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, "", 1)
                                        strParam &= dbac.fn_concat("SPGravity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dvaq(intCnt)("SPGravity"), 0)

                                        strUOMQtyResult = Split(cSL.GetConUOMData(strParam), "^")
                                        If strUOMQtyResult.Length > 0 Then strQty = strUOMQtyResult(0)
                                    Else
                                        strQty = ds.Tables("stock" & CStr(intCnt)).Rows(0)("Stock")
                                    End If

                                    If CDbl(strQty) < 0 Then
                                        If CDbl(Dvaq(intCnt)("Qty")) < Math.Abs(CDbl(strQty)) Then
                                            strMessage &= "Part Number :" & Dvaq(intCnt)("PartNumber") & " Qty should be >= " & Math.Abs(CDbl(strQty)) & Chr(13)
                                        End If
                                    End If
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

End Class
