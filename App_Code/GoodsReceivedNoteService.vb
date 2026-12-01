Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data

<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class GoodsReceivedNoteService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    'Dim dbac As New DBAccess.DBAccess
    Dim dbac As New ClsDBAccess.ClsDBAccess

    Dim lngSearchList As New SearchList
    Dim Guidid As String = ""
    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Try
            If strparam = "" Then
                Return ""
            End If
            Dim strErrMsgSerialNo As String = ""
            Dim strSplit = strparam.Split("^")
            strparam = strSplit(0)
            Guidid = strSplit(2)
            Dim dt As DataTable
            Dim arSQL As New ArrayList, ardataDET As New ArrayList
            Dim arData As New ArrayList, arsqlDET As New ArrayList
            Dim arTblNm As New ArrayList
            Dim strRetVal As String = ""
            Dim dtVoucherDate As String = dbac.fn_StrRetVal(strparam, "Date")
            Dim strIsValid As String = ""
            Dim totalqty As Decimal = 0
            Dim strReceivedType As String = dbac.fn_StrRetVal(strparam, "ReceivedType")
            '     Threading.Thread.Sleep(3000)
            Dim dtSno As DataTable
            If Not HttpContext.Current.Session("SessGRN" & "_" & Guidid) Is Nothing Then
                dt = CType(HttpContext.Current.Session("SessGRN" & "_" & Guidid), DataTable)

                For j As Integer = 0 To dt.Rows.Count - 1
                    totalqty += dt.Rows(j)("Qty")
                Next

                dtSno = CType(HttpContext.Current.Session("DT_GRNSnoSummary" & "_" & Guidid), DataTable)
                Dim drSno() As DataRow
                drSno = dbac.fn_UpdateDetail_Dt_DX(dtSno)

                If strReceivedType <> "2" Then
                    strErrMsgSerialNo = fnSerialNoHandling()
                End If

                If strErrMsgSerialNo <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.GOODSRECEIVEDNOTE, "", "", 1, strErrMsgSerialNo)
                    Return strErrMsgSerialNo
                End If

                Dim strStockPointID As String = dbac.fn_StrRetVal(strparam, "StockPointID")
                strparam = strparam.Replace("EID", Session("empid"))
                strparam = strparam.Replace("CDATE", dbac.fn_LocalDt(Session("timeoffset")))
                strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))
                strparam = strparam.Replace("pTotalQty", totalqty)

                'arData.Add(strparam)
                'arSQL.Add("SP_10517_IU_tmFinishedGoodsNotes")
                Dim strData As String = ""
                Dim dr() As DataRow
                strIsValid = fnJobDateValidation(CDate(dtVoucherDate), dt)

                If strIsValid <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.GOODSRECEIVEDNOTE, "", "", 1, strIsValid)
                    Return strIsValid
                End If

                If strReceivedType <> "2" Then
                    strIsValid = fnQtyValidationAgainstJobItem(strSplit(1), 0)

                    If strIsValid <> "" Then
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.GOODSRECEIVEDNOTE, "", "", 1, strIsValid)
                        Return strIsValid
                    End If
                End If

                dbac.OpenDatabase()
                dbac.BeginDBTransaction()
                arData.Add(strparam)
                arSQL.Add("SP_10517_IU_tmFinishedGoodsNotes")
                '  strRetVal = dbac.fn_sp_ExecuteScalar("SP_10517_IU_tmFinishedGoodsNotes", strparam)

                Dim intFGNID As Integer
                Dim intFGNDetailID As Integer
                '  Dim strSplits() As String = Split(strRetVal, ":")
                'If strSplits.Length > 0 Then
                '    intFGNID = strSplits(0)
                'End If

                '   If intFGNID > 0 Then
                dr = dbac.fn_UpdateDetail_Dt_X(dt)
                If dr.Length > 0 Then
                    For intLoop As Integer = 0 To dr.Length - 1
                        strData = dbac.fn_concat("FGNDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                        strData &= dbac.fn_concat("FGNID ", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                        strData &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dr(intLoop)("JobID"), 1)
                        strData &= dbac.fn_concat("JobDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dr(intLoop)("JobDetID"), 1)
                        strData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dr(intLoop)("ItemId"), 1)
                        strData &= dbac.fn_concat("BarCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dr(intLoop)("Barcode"), 1)
                        strData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dr(intLoop)("TransQty"), 1)
                        strData &= dbac.fn_concat("CostPrice", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0.0, 1)
                        strData &= dbac.fn_concat("Specification", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, RepNull(dr(intLoop)("Spec")), 1)
                        strData &= dbac.fn_concat("Trans_UOMID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dr(intLoop)("TransUOMID"), 1)
                        strData &= dbac.fn_concat("Trans_Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dr(intLoop)("Qty"), 1)
                        strData &= dbac.fn_concat("Trans_CostPrice", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0.0, 1)
                        strData &= dbac.fn_concat("Pack", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dr(intLoop)("Pack"), 1)
                        strData &= dbac.fn_concat("RowNo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dr(intLoop)("RowNo"), 1)
                        strData &= dbac.fn_concat("StageID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dr(intLoop)("StageID"), 0)

                        arData.Add(strData)
                        arSQL.Add("SP_10518_IU_txFinishedGoodsNotes")
                        ' intFGNDetailID = dbac.fn_sp_ExecuteScalar("SP_10518_IU_txFinishedGoodsNotes", strData)

                        If strReceivedType <> "2" Then
                            '  If intFGNDetailID > 0 Then
                            Dim strSnoPar As String = ""
                            Dim strVal As String = ""
                            If drSno.Length > 0 Then
                                If Val(fnIIsDBNull(dr(intLoop)("SerialNoType"), 0)) <> 0 Then
                                    For intLoop1 As Integer = 0 To drSno.Length - 1
                                        If dr(intLoop)("RowNo") = drSno(intLoop1)("RowNo") Then
                                            strSnoPar = dbac.fn_concat("FGNSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(intLoop1)("VoucherSerialID"), 1)
                                            strSnoPar &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                                            strSnoPar &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "Detautonumid", 1)
                                            strSnoPar &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intLoop1)("ItemID"), 1)
                                            strSnoPar &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, fnIIsDBNull(drSno(intLoop1)("SerialNo")), 1)
                                            strSnoPar &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intLoop1)("Quantity"), 1)
                                            strSnoPar &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.GOODSRECEIVEDNOTE, 1)
                                            strSnoPar &= dbac.fn_concat("RowNo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intLoop1)("RowNo"), 1)
                                            strSnoPar &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                            strSnoPar &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 0)
                                            'strResult = dbac.fn_sp_ExecuteScalar("SP_02505_IU_PurReceiptSNo", strDetData)strStockPointID
                                            '      strVal = dbac.fn_sp_ExecuteScalar("SP_10525_IU_txFinishedGoodsNotes_SerialNos", strSnoPar)

                                            ardataDET.Add(strSnoPar)
                                            arsqlDET.Add("SP_10525_IU_txFinishedGoodsNotes_SerialNos")
                                        End If
                                    Next
                                End If
                            End If
                            '  End If
                        End If
                    Next
                End If
                'End If
            End If
            strRetVal = dbac.fn_InsMasDet_RetAutos11MDD_Session(arSQL, arsqlDET, arData, ardataDET, "FGR", dtSno)

            'strRetVal = dbac.fn_InsMasDet_RetAutos(arSQL, arData)
            If strRetVal.IndexOf(":") >= 1 Then
                Dim strTransLogID() As String = strRetVal.Split(":")
                dbac.CommitDBTransaction()
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.GOODSRECEIVEDNOTE, strTransLogID(0), strTransLogID(1), 1)
                sb_SessClear()
            End If

            Return strRetVal
        Catch ex As Exception
            dbac.RollbackDBTransaction()
            If ex.Message.StartsWith("-100") Then
                Return ex.Message.Substring(4)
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

            Dim dt As DataTable
            Dim dr() As DataRow
            Dim strErrMsgSerialNo As String = ""
            Dim arSQL As New ArrayList, ardataDET As New ArrayList
            Dim arData As New ArrayList, arsqlDET As New ArrayList
            Dim arTblNm As New ArrayList

            Dim strRetVal As String = ""
            Dim strDelete As String = ""
            Dim strIsValid As String = ""
            Dim strData As String = ""
            '    Threading.Thread.Sleep(3000)
            Dim intFGNID As Integer = dbac.fn_StrRetVal(strparam, "FGNID")
            Dim dtVoucherDate As String = dbac.fn_StrRetVal(strparam, "Date")
            Dim strStockPointID As String = dbac.fn_StrRetVal(strparam, "StockPointID")
            Dim strFGNNO = strparam.Split("^")
            strparam = strFGNNO(0)
            Guidid = strFGNNO(3)
            Dim strReceivedType As String = dbac.fn_StrRetVal(strparam, "ReceivedType")
            Dim totalqty As Decimal = 0

            Dim dtSno As DataTable = CType(HttpContext.Current.Session("DT_GRNSnoSummary" & "_" & Guidid), DataTable)
            Dim drSno() As DataRow
            If Not dtSno Is Nothing Then
                drSno = dbac.fn_UpdateDetail_Dt_NDX(dtSno)
                If strReceivedType <> "2" Then
                    strErrMsgSerialNo = fnSerialNoHandling()
                End If
                If strErrMsgSerialNo <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.GOODSRECEIVEDNOTE, intFGNID, strFGNNO(1), 2, strErrMsgSerialNo)
                    Return strErrMsgSerialNo
                End If
            End If

            If Not HttpContext.Current.Session("SessGRN" & "_" & Guidid) Is Nothing Then
                dt = CType(HttpContext.Current.Session("SessGRN" & "_" & Guidid), DataTable)

                If Not dt Is Nothing Then
                    If dt.Rows.Count > 0 Then
                        strIsValid = fnJobDateValidation(CDate(dtVoucherDate), dt)

                        If strIsValid <> "" Then
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.GOODSRECEIVEDNOTE, intFGNID, strFGNNO(1), 2, strIsValid)
                            Return strIsValid
                        End If

                        If strReceivedType <> "2" Then
                            strIsValid = fnQtyValidationAgainstJobItem(strFGNNO(2), intFGNID)

                            If strIsValid <> "" Then
                                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.GOODSRECEIVEDNOTE, intFGNID, strFGNNO(1), 2, strIsValid)
                                Return strIsValid
                            End If
                        End If

                        Dim chkNevStockResult As String = CheckQtyBeforeInsertUpdateNevStock(intFGNID, strStockPointID, dtVoucherDate)
                        If chkNevStockResult <> "" Then
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.GOODSRECEIVEDNOTE, intFGNID, strFGNNO(1), 2, chkNevStockResult)
                            Return chkNevStockResult
                        End If

                    End If
                End If

            End If

            Dim DSSno As New DataSet
            If (Not HttpContext.Current.Session("DT_GRNSnoSummary" & "_" & Guidid) Is Nothing) Then
                Dim strErrorSoMsg As String = ""
                Dim drSerialDelete() As DataRow
                Dim arSQL1 As New ArrayList
                Dim arData1 As New ArrayList
                Dim strparamdel1 As String
                'Dim dtSerialDelete As DataTable = CType(HttpContext.Current.Session("DT_GRNSnoSummary"), DataTable)
                If Not dtSno Is Nothing Then
                    drSerialDelete = dtSno.Select("ICURRENT_AMD='D'")
                    If drSerialDelete.Length > 0 Then

                        ' ''For inti As Integer = 0 To drSerialDelete.Length - 1
                        ' ''    strparamdel1 = dbac.fn_concat("FGNSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSerialDelete(inti)("VoucherSerialID"), 0)
                        ' ''    arSQL.Add("SP_10527_D_txFinishedGoodsNotes_SerialNos")
                        ' ''    arData.Add(strparamdel1)
                        ' ''Next

                        For inti As Integer = 0 To drSerialDelete.Length - 1
                            strparamdel1 = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSerialDelete(inti)("HSerialID"), 1)
                            strparamdel1 &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txFinishedGoodsNotes_SerialNos", 0)
                            arSQL.Add("Usp_00003_D_SerialHistory")
                            arData.Add(strparamdel1)

                            ' ''strparamdel1 = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSerialDelete(inti)("HSerialID"), 1)
                            ' ''strparamdel1 &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txFinishedGoodsNotes_SerialNos", 0)
                            ' ''strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel1)
                        Next

                    End If
                End If

                ' ''Dim drSerialDelete() As DataRow
                ' ''Dim dtSerialDelete As DataTable = CType(HttpContext.Current.Session("DT_GRNSnoSummary"), DataTable)
                ' ''drSerialDelete = dtSerialDelete.Select("ICURRENT_AMD='D'")
                ' ''For inti = 0 To drSerialDelete.Length - 1
                ' ''    strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSerialDelete(inti)("HSerialID"), 1)
                ' ''    strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txPurchaseReceipts_SerialNos", 0)
                ' ''    strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel)
                ' ''Next


                'If drSerialDelete.Length > 0 Then
                '    For inti As Integer = 0 To drSerialDelete.Length - 1
                '        strparamdel1 = dbac.fn_concat("FGNSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSerialDelete(inti)("VoucherSerialID"), 0)
                '        arSQL1.Add("SP_10526_S_NextHSerial")
                '        arData1.Add(strparamdel1)
                '    Next
                'End If


                'If arSQL1.Count > 0 Then
                '    DSSno = dbac.fn_sp_DataSet(arSQL1, arData1)
                '    If Not DSSno Is Nothing Then
                '        For inti As Integer = 0 To DSSno.Tables(0).Rows.Count - 1
                '            If CInt(fnIIsDBNull(DSSno.Tables(0).Rows(inti)("NextHSerialID"), 0)) > 0 Then
                '                strErrorSoMsg &= "SerialNo - " & DSSno.Tables(0).Rows(inti)("SerialNo") & " is already Refered" & Chr(13)
                '            End If
                '        Next
                '    End If
                'End If

                'If strErrorSoMsg <> "" Then
                '    Return strErrorSoMsg
                'Else
                'If drSerialDelete.Length > 0 Then
                '    For inti As Integer = 0 To drSerialDelete.Length - 1
                '        strparamdel1 = dbac.fn_concat("FGNSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSerialDelete(inti)("VoucherSerialID"), 0)
                '        arSQL.Add("SP_10527_D_txFinishedGoodsNotes_SerialNos")
                '        arData.Add(strparamdel1)
                '    Next
                'End If
                'End If
            End If
            'serialNo Handling Table Deletion

            dbac.OpenDatabase()
            dbac.BeginDBTransaction()

            'If Not (dt Is Nothing And dtSno Is Nothing) Then
            '    If dt.Rows.Count > 0 And dtSno.Rows.Count > 0 Then
            '        For i As Integer = 0 To dt.Rows.Count - 1
            '            For j As Integer = 0 To dtSno.Rows.Count - 1
            '                If dtSno.Rows(j)("VoucherLineID") = dt.Rows(i)("GRNDetailID") Then
            '                    If dt.Rows(i)("ICURRENT_AMD") = "D" Then
            '                        dtSno.Rows(j)("AllowDeletion") = "D"
            '                    End If
            '                End If
            '            Next
            '        Next
            '    End If
            'End If

            If Not HttpContext.Current.Session("SessGRNID" & "_" & Guidid) Is Nothing Then
                strDelete = CType(HttpContext.Current.Session("SessGRNID" & "_" & Guidid), String)
                If strDelete.Trim <> "" Then
                    Dim str = strDelete.Split(",")
                    For intCount As Integer = 0 To UBound(str)
                        strDelete = dbac.fn_concat("FGNDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, str(intCount), 0)
                        'arData.Add(strDelete)
                        'arSQL.Add("SP_10520_D_txFinishedGoodsNotes")
                        strRetVal = dbac.fn_sp_ExecuteScalar("SP_10520_D_txFinishedGoodsNotes", strDelete)
                    Next
                End If
            End If

            If Not HttpContext.Current.Session("SessGRN" & "_" & Guidid) Is Nothing Then
                dt = CType(HttpContext.Current.Session("SessGRN" & "_" & Guidid), DataTable)
                If dt.Rows.Count > 0 Then

                    For j As Integer = 0 To dt.Rows.Count - 1
                        totalqty += dt.Rows(j)("Qty")
                    Next

                    strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))
                    strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))
                    strparam = strparam.Replace("CDATE", dbac.fn_LocalDt(Session("timeoffset")))
                    strparam = strparam.Replace("pTotalQty", totalqty)

                    'arData.Add(strparam)
                    'arSQL.Add("SP_10517_IU_tmFinishedGoodsNotes")

                    'strIsValid = fnJobDateValidation(CDate(dtVoucherDate), dt)

                    'If strIsValid <> "" Then
                    '    Return strIsValid
                    'End If

                    'strIsValid = fnQtyValidationAgainstJobItem(strFGNNO(2))

                    'If strIsValid <> "" Then
                    '    Return strIsValid
                    'End If
                    arData.Add(strparam)
                    arSQL.Add("SP_10517_IU_tmFinishedGoodsNotes")
                    '        strRetVal = dbac.fn_sp_ExecuteScalar("SP_10517_IU_tmFinishedGoodsNotes", strparam)

                    '   If intFGNID > 0 Then
                    Dim intFGNDetailID As Integer
                    dr = dbac.fn_UpdateDetail_Dt_NDX(dt)
                    If dr.Length > 0 Then
                        For intLoop As Integer = 0 To dr.Length - 1
                            strData = dbac.fn_concat("FGNDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dr(intLoop)("GRNDetailID"), 1)
                            strData &= dbac.fn_concat("FGNID ", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intFGNID, 1)
                            strData &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dr(intLoop)("JobID"), 1)
                            strData &= dbac.fn_concat("JobDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dr(intLoop)("JobDetID"), 1)
                            strData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dr(intLoop)("ItemId"), 1)
                            strData &= dbac.fn_concat("BarCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dr(intLoop)("Barcode"), 1)
                            strData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dr(intLoop)("TransQty"), 1)
                            strData &= dbac.fn_concat("CostPrice", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0.0, 1)
                            strData &= dbac.fn_concat("Specification", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, RepNull(dr(intLoop)("Spec")), 1)
                            strData &= dbac.fn_concat("Trans_UOMID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dr(intLoop)("TransUOMID"), 1)
                            strData &= dbac.fn_concat("Trans_Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dr(intLoop)("Qty"), 1)
                            strData &= dbac.fn_concat("Trans_CostPrice", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0.0, 1)
                            strData &= dbac.fn_concat("Pack", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dr(intLoop)("Pack"), 1)
                            strData &= dbac.fn_concat("RowNo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dr(intLoop)("RowNo"), 1)
                            strData &= dbac.fn_concat("StageID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dr(intLoop)("StageID"), 0)
                            'arData.Add(strData)
                            'arSQL.Add("SP_10518_IU_txFinishedGoodsNotes")
                            ' intFGNDetailID = dbac.fn_sp_ExecuteScalar("SP_10518_IU_txFinishedGoodsNotes", strData)
                            arData.Add(strData)
                            arSQL.Add("SP_10518_IU_txFinishedGoodsNotes")
                            If strReceivedType <> "2" Then
                                '   If intFGNDetailID > 0 Then
                                Dim strSnoPar As String = ""
                                Dim strVal As String = ""
                                If drSno.Length > 0 Then
                                    If fnIIsDBNull(dr(intLoop)("SerialNoType"), 0) <> 0 Then
                                        For intLoop1 As Integer = 0 To drSno.Length - 1
                                            If dr(intLoop)("RowNo") = drSno(intLoop1)("RowNo") Then
                                                strSnoPar = dbac.fn_concat("FGNSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(intLoop1)("VoucherSerialID"), 1)
                                                strSnoPar &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intFGNID, 1)
                                                strSnoPar &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "Detautonumid", 1)
                                                strSnoPar &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intLoop1)("ItemID"), 1)
                                                strSnoPar &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, fnIIsDBNull(drSno(intLoop1)("SerialNo")), 1)
                                                strSnoPar &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intLoop1)("Quantity"), 1)
                                                strSnoPar &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.GOODSRECEIVEDNOTE, 1)
                                                strSnoPar &= dbac.fn_concat("RowNo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intLoop1)("RowNo"), 1)
                                                strSnoPar &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                                strSnoPar &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 0)
                                                'strResult = dbac.fn_sp_ExecuteScalar("SP_02505_IU_PurReceiptSNo", strDetData)
                                                '  strVal = dbac.fn_sp_ExecuteScalar("SP_10525_IU_txFinishedGoodsNotes_SerialNos", strSnoPar)

                                                ardataDET.Add(strSnoPar)
                                                arsqlDET.Add("SP_10525_IU_txFinishedGoodsNotes_SerialNos")
                                            End If
                                        Next
                                    End If
                                    ' End If
                                End If
                            End If
                        Next
                        'End If

                    End If

                End If
            End If
            strRetVal = dbac.fn_InsMasDet_RetAutos11MDD_Session(arSQL, arsqlDET, arData, ardataDET, "FGR", dtSno)

            'strRetVal = dbac.fn_sp_Execute(arSQL, arData)
            If strRetVal <> "-1" And strRetVal <> "-100" Then
                dbac.CommitDBTransaction()
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.GOODSRECEIVEDNOTE, intFGNID, strFGNNO(1), 2)
                sb_SessClear()
            End If

            Return strRetVal
        Catch ex As Exception
            dbac.RollbackDBTransaction()
            If ex.Message.StartsWith("-100") Then
                Return ex.Message.Substring(4)
            End If
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
        Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        '' ''Try
        '' ''    Dim inti As Integer
        '' ''    Dim strparamdel As String = ""
        '' ''    Dim strResult As String = ""

        '' ''    Dim arSQL As New ArrayList
        '' ''    Dim arData As New ArrayList

        '' ''    If Not HttpContext.Current.Session("DT_GRNSnoSummary") Is Nothing Then
        '' ''        Dim dtSnoSummary As DataTable = CType(HttpContext.Current.Session("DT_GRNSnoSummary"), DataTable)
        '' ''        Dim drSno() As DataRow

        '' ''        drSno = dbac.fn_UpdateDetail_Dt_X(dtSnoSummary)
        '' ''        For inti = 0 To drSno.Length - 1
        '' ''            strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(inti)("HSerialID"), 1)
        '' ''            strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txFinishedGoodsNotes_SerialNos", 0)
        '' ''            'strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel)
        '' ''            arSQL.Add("Usp_00003_D_SerialHistory")
        '' ''            arData.Add(strparamdel)
        '' ''        Next
        '' ''    End If

        '' ''    Dim strTrnNo() As String = strparam.Split("^")
        '' ''    Dim strReturn As String = ""
        '' ''    'strparam = dbac.fn_concat("FGNID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strTrnNo(0), 0)
        '' ''    strparam = strTrnNo(0)
        '' ''    arSQL.Add("SP_10522_D_tmtxFinishedGoodsNotes")
        '' ''    arData.Add(strparam)

        '' ''    strReturn = dbac.fn_sp_Execute_Del(arSQL, arData)

        '' ''    If strReturn <> "-1" And strReturn = "1" Then
        '' ''        Dim strTransLogId As String = dbac.fn_StrRetVal(strparam, "FGNID")
        '' ''        dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.GOODSRECEIVEDNOTE, strTransLogId, strTrnNo(1), 3)
        '' ''    End If
        '' ''    Return strReturn
        '' ''Catch ex As Exception
        '' ''    Return "-1"
        '' ''End Try



        Dim strReturn As String
        Dim strTraNo() As String = strparam.Split("^")
        strparam = strTraNo(0)
        Guidid = strTraNo(2)
        Dim strparamdel As String = ""
        Dim strResult As String = ""
        Dim inti As Integer

        Try

            dbac.OpenDatabase()
            dbac.BeginDBTransaction()

            If Not HttpContext.Current.Session("DT_GRNSnoSummary" & "_" & Guidid) Is Nothing Then

                Dim dtSerialDelete As DataTable = CType(HttpContext.Current.Session("DT_GRNSnoSummary" & "_" & Guidid), DataTable)
                If Not dtSerialDelete Is Nothing Then
                    If dtSerialDelete.Rows.Count > 0 Then
                        For inti = 0 To dtSerialDelete.Rows.Count - 1
                            strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtSerialDelete.Rows(inti)("HSerialID"), 1)
                            strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txFinishedGoodsNotes_SerialNos", 0)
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

            strReturn = (dbac.fn_sp_Execute("SP_10522_D_tmtxFinishedGoodsNotes", strparam))

            If strReturn = "1" And strReturn <> "-1" Then
                Dim strTraID As String = dbac.fn_StrRetVal(strparam, "FGNID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.GOODSRECEIVEDNOTE, strTraID, strTraNo(1), 3)
            End If
            dbac.CommitDBTransaction()
            Return strReturn
        Catch ex As Exception
            dbac.RollbackDBTransaction()
            Dim strTraID As String = dbac.fn_StrRetVal(strparam, "FGNID")
            'Return "-1"
            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.GOODSRECEIVEDNOTE, strTraID, strTraNo(1), 3, ex.Message)
            Return ex.Message
        End Try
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

            Dim dtPurchaseReceipt As DataTable = CType(HttpContext.Current.Session("SessGRN" & "_" & Guidid), DataTable)
            Dim dtSerialnoSummary As DataTable = CType(HttpContext.Current.Session("DT_GRNSnoSummary" & "_" & Guidid), System.Data.DataTable)
            'SerialNoType
            Dim drGRN() As DataRow
            drGRN = dtPurchaseReceipt.Select("SerialNoType <>" & 0 & " AND ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
            For intIndexi = 0 To drGRN.Length - 1
                For intIndexj = 0 To dtSerialnoSummary.Rows.Count - 1
                    If CInt(drGRN(intIndexi)("ItemId")) = CInt(dtSerialnoSummary.Rows(intIndexj)("ItemId")) Then
                        bolSer = True
                        Exit For
                    End If
                Next
                If bolSer = False Then
                    strErrMsg &= "This " & drGRN(intIndexi)("JobNo") & "-" & drGRN(intIndexi)("PartNumber") & " Should have Serial No " & Chr(13)
                End If
                bolSer = False
            Next

            ''''''''''''Sathish
            Dim drPur1() As DataRow
            drPur1 = dtPurchaseReceipt.Select("ICURRENT_AMD <>'N' AND ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
            If drPur1.Length > 0 Then
                For intIndexi = 0 To drPur1.Length - 1
                    Dim dsSerial As New DataSet
                    Dim intiS As Integer
                    strData = dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drPur1(intIndexi)("ItemId"), 0)
                    dsSerial = dbac.fn_sp_DataSetTblNm("SP_02509_S_SNoValidate", strData, "SerialNo")

                    Dim drPurSer() As DataRow
                    drPurSer = dtSerialnoSummary.Select("ICURRENT_AMD <>'N' AND ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X' AND ItemId = " & drPur1(intIndexi)("ItemId"))
                    If drPurSer.Length > 0 Then
                        For intiS = 0 To drPurSer.Length - 1
                            For intIndexj = 0 To dsSerial.Tables("SerialNo").Rows.Count - 1
                                If CInt(drPurSer(intiS)("ItemId")) = CInt(dsSerial.Tables("SerialNo").Rows(intIndexj)("ItemId")) And drPurSer(intiS)("SerialNo") = dsSerial.Tables("SerialNo").Rows(intIndexj)("SerialNo") And CInt(drPurSer(intiS)("VoucherLineID")) <> CInt(dsSerial.Tables("SerialNo").Rows(intIndexj)("VoucherLineID")) Then
                                    strErrMsg &= "This " & drPurSer(intiS)("SerialNo") & " Serial No Already Exist " & Chr(13)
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

    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Guidid = strparam
        Dim dt As System.Data.DataTable
        dt = CType(HttpContext.Current.Session("SessGRN" & "_" & Guidid), System.Data.DataTable)
        dt.Rows.Clear()
        dt.AcceptChanges()
        HttpContext.Current.Session("SessGRN" & "_" & Guidid) = dt
        Return "-1"
    End Function
    ' ''<WebMethod(EnableSession:=True)> _
    ' ''Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
    ' ''    Try
    ' ''        Dim inti As Integer
    ' ''        Dim strparamdel As String = ""
    ' ''        Dim strResult As String = ""

    ' ''        Dim arSQL As New ArrayList
    ' ''        Dim arData As New ArrayList

    ' ''        If Not HttpContext.Current.Session("DT_GRNSnoSummary") Is Nothing Then
    ' ''            Dim dtSnoSummary As DataTable = CType(HttpContext.Current.Session("DT_GRNSnoSummary"), DataTable)
    ' ''            Dim drSno() As DataRow

    ' ''            drSno = dbac.fn_UpdateDetail_Dt_X(dtSnoSummary)
    ' ''            For inti = 0 To drSno.Length - 1
    ' ''                strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(inti)("HSerialID"), 1)
    ' ''                strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txFinishedGoodsNotes_SerialNos", 0)
    ' ''                'strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel)
    ' ''                arSQL.Add("Usp_00003_D_SerialHistory")
    ' ''                arData.Add(strparamdel)
    ' ''            Next
    ' ''        End If

    ' ''        Dim strTrnNo() As String = strparam.Split("^")
    ' ''        Dim strReturn As String = ""
    ' ''        'strparam = dbac.fn_concat("FGNID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strTrnNo(0), 0)
    ' ''        strparam = strTrnNo(0)
    ' ''        arSQL.Add("SP_10522_D_tmtxFinishedGoodsNotes")
    ' ''        arData.Add(strparam)

    ' ''        strReturn = dbac.fn_sp_Execute_Del(arSQL, arData)

    ' ''        If strReturn <> "-1" And strReturn = "1" Then
    ' ''            Dim strTransLogId As String = dbac.fn_StrRetVal(strparam, "FGNID")
    ' ''            dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.GOODSRECEIVEDNOTE, strTransLogId, strTrnNo(1), 3)
    ' ''        End If
    ' ''        Return strReturn
    ' ''    Catch ex As Exception
    ' ''        Return "-1"
    ' ''    End Try
    ' ''End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView

    End Function
    <WebMethod(EnableSession:=True)> _
  Public Function GetJobNo(ByVal searchtest As String, ByVal GRNDate As String, ByVal strRecType As String) As String
        Try
            Dim dsJobNo As New DataSet
            Dim ArSQL As New ArrayList()
            Dim ArTblNm As New ArrayList()
            Dim ArParam As New ArrayList()
            Dim strParam As String
            Dim cv As New ConvertDtToStr
            Dim ret As String
            strParam = dbac.fn_concat("JobNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
            strParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("Finyear"), 1)
            strParam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("branchid"), 1)
            strParam &= dbac.fn_concat("GRNDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CDate(GRNDate), 1)
            strParam &= dbac.fn_concat("ReceivedType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strRecType, 0)

            ArParam.Add(strParam)
            ArSQL.Add("SP_10515_S_JobNos_GRN")
            ArTblNm.Add("JobNo")

            dsJobNo = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            ret = cv.ConvertDtToStr(dsJobNo.Tables("JobNo"), "JobNo", "JobId")
            If ret = "" Then
                ret = "Invalid Job Number"
            End If
            Return ret
        Catch ex As Exception
            Return "Invalid Job Number"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
      Public Function GetItemData(ByVal searchtest As String, ByVal intjobid As Integer, ByVal strhidID As String, ByVal strRecType As Integer) As String
        Try
            Dim dsJobItems As New DataSet
            Dim ArSQL As New ArrayList()
            Dim ArTblNm As New ArrayList()
            Dim ArParam As New ArrayList()
            Dim strParam As String
            Dim cv As New ConvertDtToStr
            Dim ret As String = ""

            strParam = dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
            strParam &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intjobid, 1)
            strParam &= dbac.fn_concat("FGNID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strhidID, 1)
            strParam &= dbac.fn_concat("ReceivedType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strRecType, 0)
            ArParam.Add(strParam)
            ArSQL.Add("SP_10511_S_JobItems")
            ArTblNm.Add("JobItem")
            dsJobItems = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            If Not dsJobItems Is Nothing Then
                ret = cv.ConvertDtToStr(dsJobItems.Tables("JobItem"), "PartNumber", "ItemID")
            End If
            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
      Public Function GetItemNameData(ByVal searchtest As String, ByVal intjobid As Integer, ByVal strhidID As String, ByVal strRecType As Integer) As String
        Try
            Dim dsJobItems As New DataSet
            Dim ArSQL As New ArrayList()
            Dim ArTblNm As New ArrayList()
            Dim ArParam As New ArrayList()
            Dim strParam As String
            Dim cv As New ConvertDtToStr
            Dim ret As String = ""

            strParam = dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
            strParam &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intjobid, 1)
            strParam &= dbac.fn_concat("FGNID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strhidID, 1)
            strParam &= dbac.fn_concat("ReceivedType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strRecType, 0)
            ArParam.Add(strParam)
            ArSQL.Add("SP_10511_S_JobItemsName")
            ArTblNm.Add("JobItem")
            dsJobItems = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            If Not dsJobItems Is Nothing Then
                ret = cv.ConvertDtToStr(dsJobItems.Tables("JobItem"), "Item", "ItemID")
            End If
            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fn_GetItemData(ByVal strParam As String) As String
        Try
            Dim dsBarCodeDet As New DataSet

            Dim strPartNumber As String = ""
            Dim strItem As String = ""
            Dim intItemID As Integer
            Dim intJobDetID As Integer
            Dim strSpec As String = ""
            Dim strStage As String = ""
            Dim intStageID As Integer
            Dim strUOM As String = ""
            Dim strBaseUOM As String = ""
            Dim intBaseUOMID As Integer
            Dim strUOMScale As String = ""
            Dim strSPGravity As String = ""
            Dim PEDetID As Integer
            Dim intTrans_UOMID As Integer
            Dim strReturn As String
            Dim dblQty As Double
            Dim dblTransQty As Double
            Dim intSerialNoType As Integer
            Dim strBatchNo As String = ""
            'Dim strParam As String = ""

            dsBarCodeDet = dbac.fn_sp_DataSetTblNm("SP_10512_S_JobItemDetails", strParam, "ItemDet")

            If Not dsBarCodeDet Is Nothing Then
                If dsBarCodeDet.Tables("ItemDet").Rows.Count > 0 Then
                    strPartNumber = RepNull(dsBarCodeDet.Tables("ItemDet").Rows(0)("PartNumber"))
                    strItem = RepNull(dsBarCodeDet.Tables("ItemDet").Rows(0)("ItemName"))
                    intItemID = RepNull(dsBarCodeDet.Tables("ItemDet").Rows(0)("ItemID"))
                    intJobDetID = dsBarCodeDet.Tables("ItemDet").Rows(0)("JobDetailID")
                    ''intJobDetID = RepNull(dsBarCodeDet.Tables("ItemDet").Rows(0)("JobDetailID"))
                    '''strSpec = RepNull(dsBarCodeDet.Tables("ItemDet").Rows(0)("Spec"))
                    strSpec = dsBarCodeDet.Tables("ItemDet").Rows(0)("Spec")

                    strUOM = RepNull(dsBarCodeDet.Tables("ItemDet").Rows(0)("UOM"))
                    strBaseUOM = RepNull(dsBarCodeDet.Tables("ItemDet").Rows(0)("BaseUOMName"))
                    intBaseUOMID = RepNull(dsBarCodeDet.Tables("ItemDet").Rows(0)("BaseUOMId"))
                    strUOMScale = RepNull(dsBarCodeDet.Tables("ItemDet").Rows(0)("UOMScale"))
                    strSPGravity = RepNull(dsBarCodeDet.Tables("ItemDet").Rows(0)("SPGravity"))
                    strUOMScale = RepNull(dsBarCodeDet.Tables("ItemDet").Rows(0)("UOMScale"))
                    PEDetID = RepNull(dsBarCodeDet.Tables("ItemDet").Rows(0)("GRNDetailID"))
                    intTrans_UOMID = RepNull(dsBarCodeDet.Tables("ItemDet").Rows(0)("Trans_UOMID"))
                    dblQty = RepNull(dsBarCodeDet.Tables("ItemDet").Rows(0)("Qty"))
                    dblTransQty = RepNull(dsBarCodeDet.Tables("ItemDet").Rows(0)("TransQty"))
                    intSerialNoType = dsBarCodeDet.Tables("ItemDet").Rows(0)("SerialNo_Type")
                    strBatchNo = RepNull(dsBarCodeDet.Tables("ItemDet").Rows(0)("BatchNo"))
                End If
            End If
            strReturn = strPartNumber & "^" & strItem & "^" & intItemID & "^" & intJobDetID & "^" & strSpec & "^" & _
                        strUOM & "^" & strBaseUOM & "^" & intBaseUOMID & "^" & strUOMScale & "^" & strSPGravity & "^" & _
                        PEDetID & "^" & intTrans_UOMID & "^" & intSerialNoType & "^" & strBatchNo & "^" & dblQty & "^" & dblTransQty
            Return strReturn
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
   Public Function fnGetBarCodeDetails(ByVal strParam As String) As String
        Try
            Dim dsBarCodeDet As New DataSet

            Dim strJobNo As String
            Dim intJobID As Integer
            Dim strPartNumber As String = ""
            Dim strItem As String = ""
            Dim intItemID As Integer
            Dim intJobDetID As Integer
            Dim strSpec As String = ""
            Dim strStage As String = ""
            Dim intStageID As Integer
            Dim strUOM As String = ""
            Dim GRNDetID As Integer
            Dim strReturn As String
            Dim strBaseUOM As String
            Dim intBaseUOMID As Integer
            Dim strUOMScale As String = ""
            Dim strSPGravity As String = ""
            Dim intTrans_UOMID As Integer
            Dim dblQty As Double
            Dim dblTransQty As Double
            Dim intJobStatus As Integer
            Dim strJobDate As String
            Dim intSerialNoType As Integer
            Dim strBatchNo As String

            dsBarCodeDet = dbac.fn_sp_DataSetTblNm("SP_10513_S_BarCodeDetails", strParam, "BarCodeDet")

            If Not dsBarCodeDet Is Nothing Then
                If dsBarCodeDet.Tables("BarCodeDet").Rows.Count > 0 Then
                    strJobNo = RepNull(dsBarCodeDet.Tables("BarCodeDet").Rows(0)("JobNo"))
                    intJobID = RepNull(dsBarCodeDet.Tables("BarCodeDet").Rows(0)("JobID"))
                    strPartNumber = RepNull(dsBarCodeDet.Tables("BarCodeDet").Rows(0)("PartNumber"))
                    strItem = RepNull(dsBarCodeDet.Tables("BarCodeDet").Rows(0)("Item"))
                    intItemID = RepNull(dsBarCodeDet.Tables("BarCodeDet").Rows(0)("ItemID"))
                    intJobDetID = RepNull(dsBarCodeDet.Tables("BarCodeDet").Rows(0)("JobDetID"))
                    strSpec = RepNull(dsBarCodeDet.Tables("BarCodeDet").Rows(0)("Spec"))
                    strUOM = RepNull(dsBarCodeDet.Tables("BarCodeDet").Rows(0)("UOM"))
                    strBaseUOM = RepNull(dsBarCodeDet.Tables("BarCodeDet").Rows(0)("BaseUOMName"))
                    intBaseUOMID = RepNull(dsBarCodeDet.Tables("BarCodeDet").Rows(0)("BaseUOMId"))
                    strUOMScale = RepNull(dsBarCodeDet.Tables("BarCodeDet").Rows(0)("UOMScale"))
                    strSPGravity = RepNull(dsBarCodeDet.Tables("BarCodeDet").Rows(0)("SPGravity"))
                    intTrans_UOMID = RepNull(dsBarCodeDet.Tables("BarCodeDet").Rows(0)("Trans_UOMID"))
                    GRNDetID = RepNull(dsBarCodeDet.Tables("BarCodeDet").Rows(0)("GRNDetailID"))
                    dblQty = RepNull(dsBarCodeDet.Tables("BarCodeDet").Rows(0)("Qty"))
                    dblTransQty = RepNull(dsBarCodeDet.Tables("BarCodeDet").Rows(0)("TransQty"))
                    intJobStatus = RepNull(dsBarCodeDet.Tables("BarCodeDet").Rows(0)("JobStatus"))
                    strJobDate = RepNull(dsBarCodeDet.Tables("BarCodeDet").Rows(0)("JobDate"))
                    intSerialNoType = dsBarCodeDet.Tables("BarCodeDet").Rows(0)("SerialNoType")
                    strBatchNo = RepNull(dsBarCodeDet.Tables("BarCodeDet").Rows(0)("BatchNo"))
                End If
            End If
            strReturn = strJobNo & "^" & intJobID & "^" & strPartNumber & "^" & strItem & "^" & _
                        intItemID & "^" & intJobDetID & "^" & strSpec & "^" & _
                        strUOM & "^" & strBaseUOM & "^" & intBaseUOMID & "^" & _
                        strUOMScale & "^" & strSPGravity & "^" & intTrans_UOMID & "^" & _
                        GRNDetID & "^" & intJobStatus & "^" & strJobDate & "^" & intSerialNoType & "^" & strBatchNo & "^" & dblQty & "^" & dblTransQty
            Return strReturn
        Catch ex As Exception
            Return ex.Message

        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnReceivedBy(ByVal strParam As String) As String
        Try
            Dim dsOperators As New DataSet
            Dim ArSQL As New ArrayList()
            Dim ArTblNm As New ArrayList()
            Dim ArParam As New ArrayList()
            'Dim strParam As String = ""
            Dim intStockPointID As Integer
            Dim cv As New ConvertDtToStr
            Dim ret As String
            Dim strExecutiveName As String = ""
            Dim strExecutiveID As String = ""

            intStockPointID = dbac.fn_StrRetVal(strParam, "StockPointID")
            strParam = dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intStockPointID, 1)
            strParam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("branchid"), 0)

            ''strParam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("branchid"), 0)
            'strParam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intStockPointID, 1)
            'strParam &= dbac.fn_concat("ExecutiveName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 0)

            ArParam.Add(strParam)
            ArSQL.Add("SP_10514_S_ExecutivesSP")
            ArTblNm.Add("ReceivedBy")

            dsOperators = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            If Not dsOperators.Tables("ReceivedBy") Is Nothing Then
                If dsOperators.Tables("ReceivedBy").Rows.Count > 0 Then
                    strExecutiveName = RepNull(dsOperators.Tables("ReceivedBy").Rows(0)("Name"))
                    strExecutiveID = RepNull(dsOperators.Tables("ReceivedBy").Rows(0)("ExecutiveId"))
                End If
            End If
            'ret = cv.ConvertDtToStr(dsOperators.Tables("ReceivedBy"), "Name", "ExecutiveID")
            'If ret = "" Then
            '    ret = "Invalid ReceivedBy"
            'End If
            ret = strExecutiveName & "^" & strExecutiveID
            Return ret
        Catch ex As Exception
            Return ""
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnExecutives(ByVal searchtest As String) As String
        Try
            Dim ds As Data.DataSet
            Dim strData As String = ""
            Dim ret As String = ""
            strData = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            strData &= dbac.fn_concat("ExecutiveName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_10528_S_ExecutivesSP", strData, "Executive")
            Dim cv As New ConvertDtToStr
            ret = cv.ConvertDtToStr(ds.Tables("Executive"), "Name", "ExecutiveID")
            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    Private Function fnJobDateValidation(ByVal dtVoucherDate As Date, ByVal dt As DataTable) As String
        Try
            Dim drRow() As DataRow
            Dim strMsg As String = ""
            drRow = dbac.fn_UpdateDetail_Dt_DX(dt)
            For intLoop As Integer = 0 To drRow.Length - 1
                If dtVoucherDate < drRow(intLoop)("JobDate") Then
                    strMsg &= "Voucher Date :" & Format(dtVoucherDate, "dd-MMM-yyyy") & "should be >=  Job Date :" & Format(CDate(drRow(intLoop)("JobDate")), "dd-MMM-yyyy") & Chr(13)
                End If
            Next
            If strMsg <> "" Then
                Return strMsg
            End If
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    Sub sb_SessClear()
        Try
            HttpContext.Current.Session("SessGRNID" & "_" & Guidid) = Nothing
            'HttpContext.Current.Session("FGNflag") = Nothing
            If Not (Session("SessGRN" & "_" & Guidid) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessGRN" & "_" & Guidid), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessGRN" & "_" & Guidid) = dt
            End If


            If Not (Session("DT_GRNSnoSummary" & "_" & Guidid) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("DT_GRNSnoSummary" & "_" & Guidid), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("DT_GRNSnoSummary" & "_" & Guidid) = dt
            End If

            'HttpContext.Current.Session("DT_GRNSnoSummary") = Nothing
        Catch ex As Exception
            Return
        End Try
    End Sub

    Private Function fnQtyValidationAgainstJobItem(ByVal intQtyOverRide As Integer, ByVal intFGNID As Integer) As String
        Try
            Dim dtSummaryGrid As DataTable
            Dim dsFGNQty As DataSet
            Dim strData As String
            Dim arData As New ArrayList
            Dim arSQL As New ArrayList
            Dim arTblNm As New ArrayList
            Dim strErrMsg As String = ""
            dtSummaryGrid = Session("DT_GRN_SummaryGrid" & "_" & Guidid)
            If Not dtSummaryGrid Is Nothing Then
                If dtSummaryGrid.Rows.Count > 0 Then
                    For intLoop As Integer = 0 To dtSummaryGrid.Rows.Count - 1
                        strData = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtSummaryGrid.Rows(intLoop)("JobID"), 1)
                        strData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtSummaryGrid.Rows(intLoop)("ItemID"), 1)
                        strData &= dbac.fn_concat("FGNID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intFGNID, 0)

                        arData.Add(strData)
                        arSQL.Add("SP_10521_S_JobItem_FGNQty")
                        arTblNm.Add("FGNQty")
                    Next

                    dsFGNQty = dbac.fn_sp_DataSetTblNm(arSQL, arData, arTblNm)

                    If Not dsFGNQty Is Nothing Then
                        For intCount As Integer = 0 To dtSummaryGrid.Rows.Count - 1
                            If intQtyOverRide = 0 Then
                                If Val(dtSummaryGrid.Rows(intCount)("Qty")) + Val(dsFGNQty.Tables("FGNQty").Rows(intCount)("FGNQty")) > Val(dsFGNQty.Tables("FGNQty").Rows(intCount)("JobItemQty")) Then
                                    strErrMsg &= dtSummaryGrid.Rows(intCount)("JobNo") & "/" & dtSummaryGrid.Rows(intCount)("PartNumber") & " - Production Qty does not exceeds Job Qty" & Chr(13)
                                End If
                            End If
                        Next
                        If strErrMsg <> "" Then
                            Return strErrMsg
                        End If
                    End If

                End If
            End If
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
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
    <WebMethod(EnableSession:=True)> _
    Public Function GetJobStages(ByVal searchtext As String, ByVal jobid As String, ByVal jobDetid As String) As String
        Try
            Dim strparam As String
            Dim cv As New ConvertDtToStr
            Dim ret As String = ""
            Dim ds As New DataSet

            strparam = dbac.fn_concat("StageName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 1)
            strparam &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, jobid, 1)
            strparam &= dbac.fn_concat("JobDetid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, jobDetid, 0)
            ds = dbac.fn_sp_DataSetTblNm("USP_20181_S_JobStage", strparam, "Stages")

            If Not ds Is Nothing Then
                ret = cv.ConvertDtToStr(ds.Tables("Stages"), "Name", "StageID")
            End If

            Return ret

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    Private Function CheckQtyBeforeInsertUpdateNevStock(ByVal intFGNID As Integer, ByVal strStockPoint As String, ByVal StrDate As String) As String
        Try
            Dim ds As New System.Data.DataSet, dt As New System.Data.DataTable
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList
            Dim strData As String = ""
            dt = CType(HttpContext.Current.Session("SessGRN" & "_" & Guidid), System.Data.DataTable)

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
                    strData &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intFGNID, 1)
                    strData &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.GOODSRECEIVEDNOTE, 1)
                    strData &= dbac.fn_concat("Optional_Voucher", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)
                    astrData.Add(strData)
                    astrSql.Add("sp_00841_S_Stock")
                    astrNme.Add("stock" & CStr(intIndex))
                End If
            Next

            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

            If intFGNID > 0 Then
                If Not ds Is Nothing Then
                    Dim strQty As String = "0"
                    Dim cSL As New SearchList
                    Dim strUOMQtyResult() As String
                    strMessage = ""
                    Dim strParam As String = ""
                    For intCnt = 0 To Dvaq.Length - 1
                        If ds.Tables("stock" & CStr(intCnt)).Rows.Count > 0 Then
                            If Dvaq(intCnt)("ICURRENT_AMD") <> "I" Then
                                If intFGNID > 0 Then

                                    If CInt(Dvaq(intCnt)("BaseUOMId")) <> CInt(Dvaq(intCnt)("TransUOMID")) Then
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
