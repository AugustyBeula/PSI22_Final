Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class AdhocStockINService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    Dim strResult As String = ""
    'Dim dbac As New DBAccess.DBAccess()
    Dim dbac As New ClsDBAccess.ClsDBAccess

    Dim strerrmsg As String
    Dim ds As New DataSet
    Dim inti As Integer
    Dim intj As Integer
    Dim dt As New System.Data.DataTable
    Dim lngSearchList As New SearchList
    Dim Guidid As String = ""
    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Try
            If strparam = "" Then
                Return ""
            End If
            Dim strretval1 As String = ""
            Dim strretval As String = ""
            Dim lngAdhocStkInID As Long
            Dim strData As String
            Dim ArData As New ArrayList, arsqlDET As New ArrayList, ardataDET As New ArrayList
            Dim ArSql As New ArrayList
            Dim strErrMsgSerialNo As String = ""
            Dim qtysplit() As String = strparam.Split("^")
            strparam = qtysplit(0)
            Guidid = qtysplit(1)
            '    Threading.Thread.Sleep(3000)
            'Dim strsparamplit() As String = strparam.Split("~")
            'Dim strtypesplit() As String = strsparamplit(10).Split("$")
            Dim strtypesplit As String = dbac.fn_StrRetVal(strparam, "AdhocStockInType")
            'Dim strStockpointspoint() As String = strsparamplit(12).Split("$")

            Dim strStockpointspoint As String = dbac.fn_StrRetVal(strparam, "StockPoint")
            Dim dbltotalqty As Double
            Dim dbltotalAmount As Double
            Dim strparamchk As String = ""
            Dim strerror As String = ""

            Dim dtSnoSummary As DataTable
            If (Not HttpContext.Current.Session("SessAdhocStockIN" & "_" & Guidid) Is Nothing) Then
                dt = CType(HttpContext.Current.Session("SessAdhocStockIN" & "_" & Guidid), System.Data.DataTable)


                dtSnoSummary = CType(HttpContext.Current.Session("SessAdhocStkInSerialNoSummary" & "_" & Guidid), DataTable)
                Dim drSno() As DataRow
                'If Not dtSnoSummary Is Nothing Then
                drSno = dbac.fn_UpdateDetail_Dt_DX(dtSnoSummary)
                'End If

                strErrMsgSerialNo = fnSerialNoHandling()
                If strErrMsgSerialNo <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKIN, "", "", 1, strErrMsgSerialNo)
                    Return strErrMsgSerialNo
                End If

                If strtypesplit = 1 Then
                    Dim ArDataChk As New ArrayList
                    Dim ArSqlChk As New ArrayList
                    Dim ArTabNChk As New ArrayList
                    'Dim strGenDCID As String = dbac.fn_StrRetVal("AdhocStockOutID", strparam)
                    'strsparamplit(11).Split("$")

                    For inti = 0 To dt.Rows.Count - 1
                        strparamchk = dbac.fn_concat("AdhocStockINDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                        strparamchk &= dbac.fn_concat("AdhocStockOUTDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("AdhocStockOUTDetailID"), 0)
                        ArDataChk.Add(strparamchk)
                        ArSqlChk.Add("SP_01266_S_AStkOutItemQtyDet")
                        ArTabNChk.Add("QtyChk" & CStr(inti))
                    Next

                    If (ArSqlChk.Count > 0) Then
                        ds = dbac.fn_sp_DataSetTblNm(ArSqlChk, ArDataChk, ArTabNChk)
                    End If

                    For inti = 0 To dt.Rows.Count - 1
                        If dt.Rows(inti)("Qty") > ds.Tables("QtyChk" & CStr(inti)).Rows(0)("EQty") Then
                            strerror &= "Item " & dt.Rows(inti)("Item") & "  <= Ad-hoc Stock DC Qty  " & ds.Tables("QtyChk" & CStr(inti)).Rows(0)("EQty") & Chr(13)
                        End If
                    Next
                    If strerror <> "" Then
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKIN, "", "", 1, strerror)
                        Return strerror
                    End If
                End If
                strerror = ""
                For inti = 0 To dt.Rows.Count - 1
                    If dt.Rows(inti)("Rate") <= 0 Then
                        strerror &= "Item " & dt.Rows(inti)("Item") & " Rate Should be > 0 " & Chr(13)
                    End If
                Next
                If strerror <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKIN, "", "", 1, strerror)
                    Return strerror
                End If

                For inti = 0 To dt.Rows.Count - 1
                    dbltotalqty = dbltotalqty + CType(dt.Rows(inti)("Qty"), Double)
                    dbltotalAmount = dbltotalAmount + (CType(dt.Rows(inti)("Qty"), Double) * CType(dt.Rows(inti)("Rate"), Double))
                Next
                strparam &= dbac.fn_concat("TotalQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dbltotalqty, 1)
                strparam &= dbac.fn_concat("TotalAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dbltotalAmount, 1)
                strparam &= dbac.fn_concat("CreatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDtTime(Session("offset")), 1)
                strparam &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)
                strparam = dbac.fn_StrReplace(strparam, "BranchID", HttpContext.Current.Session("BranchID"))
                'ArData.Add(strparam)
                'ArSql.Add("SP_01267_I_ADHOCSTOCKIN")

                If dbltotalqty <= 0 Then
                    strretval = "Caution: It seems you have double clicked, here after kindly click once."
                End If
                If strretval <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKIN, "", "", 1, strretval)
                    Return strretval
                End If

                dbac.OpenDatabase()
                dbac.BeginDBTransaction()
                ArData.Add(strparam)
                ArSql.Add("SP_01267_I_ADHOCSTOCKIN")
                ' strResult = dbac.fn_sp_ExecuteScalar("SP_01267_I_ADHOCSTOCKIN", strparam)
                lngAdhocStkInID = Val(strResult)
                strretval = strResult


                Dim Dv As New Data.DataView
                For inti = 0 To dt.Rows.Count - 1
                    strData = dbac.fn_concat("AdhocStockInDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                    'strData &= dbac.fn_concat("AdhocStockInID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngAdhocStkInID, 1) 
                    strData &= dbac.fn_concat("AdhocStockInID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                    'strData &= dbac.fn_concat("AdhocStockOutID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("AdhocStockOutID"), 1)
                    strData &= dbac.fn_concat("AdhocStockOutID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                    strData &= dbac.fn_concat("AdhocStockOutDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("AdhocStockOutDetailID"), 1)
                    strData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("ItemID"), 1)
                    strData &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(inti)("Rate"), 1)
                    strData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("Qty"), 1)
                    strData &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(inti)("Amount"), 1)
                    If strtypesplit = 2 Then
                        strData &= dbac.fn_concat("DueDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dt.Rows(inti)("DueDate"), 1)
                    Else
                        strData &= dbac.fn_concat("DueDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
                    End If
                    strData &= dbac.fn_concat("Packing", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("Packing"), 1)
                    strData &= dbac.fn_concat("Description", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dt.Rows(inti)("Description"), 0)

                    ArData.Add(strData)
                    ArSql.Add("SP_01268_IU_AdhocStkINDet")
                    ' strResult = dbac.fn_sp_ExecuteScalar("SP_01268_IU_AdhocStkINDet", strData)

                    Dim lngAdhocStkInDetailID As Long
                    lngAdhocStkInDetailID = Val(strResult)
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
                                strDetData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.ADHOCSTOCKIN, 1)
                                strDetData &= dbac.fn_concat("EHSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("EHSerialID"), 1)
                                strDetData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                strDetData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockpointspoint, 0)
                                dSerialQty = dSerialQty + drSno(intj)("Quantity")
                                '  strResult = dbac.fn_sp_ExecuteScalar("USP_20204_IU_AdhocStockInSno", strDetData)
                                ardataDET.Add(strDetData)
                                arsqlDET.Add("USP_20204_IU_AdhocStockInSno")
                            End If
                        Next

                        If (dQty <> dSerialQty And Val(dt.Rows(inti)("SerialNoType")) <> 3 And Val(dt.Rows(inti)("SerialNoType")) <> 0) Then
                            strretval1 = "Serial No Qty does not match for " & CStr(dt.Rows(inti)("PartNumber")) & "."
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKIN, "", "", 1, strretval1)
                            dbac.RollbackDBTransaction()
                            Return strretval1
                        End If
                    End If
                    If (drSno.Length = 0 And Val(dt.Rows(inti)("SerialNoType")) <> 0) Then
                        strretval1 = "Enter Serial Number for Part Number " & CStr(dt.Rows(inti)("PartNumber")) & "."
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKIN, "", "", 1, strretval1)
                        dbac.RollbackDBTransaction()
                        Return strretval1
                    End If
                Next
            End If
            ' ''If strtypesplit = 1 Then
            ' ''    For inti = 0 To dt.Rows.Count - 1
            ' ''        strData = dbac.fn_concat("AdhocStockOutDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("AdhocStockOutDetailID"), 0)
            ' ''        ArData.Add(strData)
            ' ''        ArSql.Add("SP_01269_U_AdhocOutQtyAgainstDel")
            ' ''    Next
            ' ''End If


            'If dbltotalqty <= 0 Then
            '    strretval = "Caution: It seems you have double clicked, here after kindly click once."
            'End If
            'If strretval <> "" Then
            '    Return strretval
            'End If

            'Dim ChkResult As String = CheckQtyBeforeInsertUpdate(strStockpointspoint, 0)

            'If ChkResult <> "" Then
            '    Return ChkResult
            'End If

            'strretval = dbac.fn_InsMasDet_RetAutos(ArSql, ArData)

            'If strretval.IndexOf(":") >= 1 Then
            '    Dim strTraIDNOSplit() As String = strretval.Split(":")
            '    dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKIN, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
            '    sb_SessClear()
            'End If
            strretval = dbac.fn_InsMasDet_RetAutos11MDD_Session(ArSql, arsqlDET, ArData, ardataDET, "AdhocStockIn", dtSnoSummary)
            If strretval.Contains("Already Exists") Then
                Return strretval
            End If

            If strretval.IndexOf(":") >= 1 Then
                dbac.CommitDBTransaction()
                Dim strTraIDNOSplit() As String = strretval.Split(":")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKIN, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
                sb_SessClear()
            Else
                dbac.RollbackDBTransaction()
            End If

            'Return strretval

            Return strretval
        Catch ex As Exception
            dbac.RollbackDBTransaction()
            If ex.Message = "-100" Then
                Return ex.Message
            ElseIf ex.Message.Contains("Already Exists") Then
                Return ex.Message
            Else
                Return "-1"
            End If
            'Return ex.Message
        End Try
    End Function
    Private Function CheckQtyBeforeInsertUpdate(ByVal intStockpointspoint As String, ByVal intVoucherID As String) As String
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
            Dvaq = dbac.fn_UpdateDetail_Dt_X(dt)
            'Stock  Checking for Items in Interface in Update Mode
            For intcnt = 0 To Dvaq.Length - 1
                strdata = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                strdata &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intStockpointspoint, 1)
                strdata &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                strdata &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                strdata &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                strdata &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intcnt)("ItemId"), 1)
                strdata &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intVoucherID, 1)
                strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.ADHOCSTOCKIN, 0)
                arData.Add(strdata)
                arSql.Add("sp_00841_S_Stock")
                arTName.Add("stock" & CStr(intcnt))
            Next
            ds = dbac.fn_sp_DataSetTblNm(arSql, arData, arTName)
            If Not ds Is Nothing Then
                For intcnt = 0 To Dvaq.Length - 1
                    If ds.Tables("stock" & CStr(intcnt)).Rows.Count > 0 Then
                        If Dvaq(intcnt)("Qty") > ds.Tables("stock" & CStr(intcnt)).Rows(0)("stock") Then
                            strMessage &= " Stock for " & Dvaq(intcnt)("Item") & " should be Less than " & ds.Tables("stock" & CStr(intcnt)).Rows(0)("stock") & Chr(13)
                        End If
                    Else
                        strMessage &= Dvaq(intcnt)("Item") & " Stock doesn't Exist for this Item" & Chr(13)
                    End If
                Next
            End If
            Return strMessage
        Catch ex As Exception
            Return ex.Message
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
            Guidid = strTraNo(2)
            Dim strparamdel As String = ""
            Dim strData As String = ""
            Dim ArData As New ArrayList
            Dim ArSql As New ArrayList
            Dim strTraID As String = dbac.fn_StrRetVal(strparam, "AdhocStockInID")

            If Not HttpContext.Current.Session("SessAdhocStkInSerialNoSummary" & "_" & Guidid) Is Nothing Then
                Dim dtSnoSummary As DataTable = CType(HttpContext.Current.Session("SessAdhocStkInSerialNoSummary" & "_" & Guidid), DataTable)
                If dtSnoSummary.Rows.Count > 0 Then
                    For inti = 0 To dtSnoSummary.Rows.Count - 1
                        strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtSnoSummary.Rows(inti)("HSerialID"), 1)
                        strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txAdhocStockIns_SerialNos", 0)
                        ArData.Add(strparamdel)
                        ArSql.Add("Usp_00003_D_SerialHistory")
                    Next
                End If
            End If

            ArData.Add(strparam)
            ArSql.Add("SP_01270_D_ADHOCSTKIN")

            'If (Not HttpContext.Current.Session("SessAdhocStockIN") Is Nothing) Then
            '    dt = CType(HttpContext.Current.Session("SessAdhocStockIN"), System.Data.DataTable)

            '    For inti = 0 To dt.Rows.Count - 1
            '        strData = dbac.fn_concat("AdhocStockOutDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("AdhocStockOutDetailID"), 0)
            '        ArData.Add(strData)
            '        ArSql.Add("SP_01269_U_AdhocOutQtyAgainstDel")
            '    Next
            'End If
            strReturn = (dbac.fn_sp_Execute(ArSql, ArData))

            If Not String.IsNullOrEmpty(strReturn) Then
                If strReturn.Contains("already deleted") Then
                    Return strReturn
                End If
            End If

            If Not (strReturn = "1" And strReturn <> "-1") Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKIN, strTraID, strTraNo(1), 3, strReturn)
            End If

            If strReturn = "1" And strReturn <> "-1" Then
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKIN, strTraID, strTraNo(1), 3)
            End If
            Return strReturn
        Catch ex As Exception
            Return ex.Message
        End Try
        'Return ""
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Try
            If strparam = "" Then
                Return ""
            End If

            Dim strretval1 As String = ""
            Dim strretval As String = ""
            Dim strretval2 As String = ""
            Dim strTraNo() As String = strparam.Split("^")
            strparam = strTraNo(0)
            Guidid = strTraNo(2)
            Dim strData As String
            Dim ArData As New ArrayList, ardataDET As New ArrayList
            Dim ArSql As New ArrayList, arsqlDET As New ArrayList
            Dim strsparamplit() As String = strparam.Split("~")
            'Dim strtypesplit() As String = strsparamplit(9).Split("$")
            Dim strtypesplit As String = dbac.fn_StrRetVal(strparam, "AdhocStockInType")
            '   Threading.Thread.Sleep(3000)
            'Dim strStockpointspoint() As String = strsparamplit(11).Split("$")
            Dim strStockpointspoint As String = dbac.fn_StrRetVal(strparam, "StockPoint")

            ' Dim intVoucherID() As String = strsparamplit(0).Split("$")
            Dim intVoucherID As String = dbac.fn_StrRetVal(strparam, "AdhocStockInID")

            Dim strDate As String = dbac.fn_StrRetVal(strparam, "Date")

            Dim strparamdel As String
            Dim dbltotalqty As Double
            Dim dbltotalAmount As Double
            Dim strparamchk As String = ""
            Dim strerror As String = ""
            Dim strErrMsgSerialNo As String = ""

            'Govind 03-Jan-2011
            'If strAgainst = 2 Then

            Dim dtSnoSummary As DataTable = CType(HttpContext.Current.Session("SessAdhocStkInSerialNoSummary" & "_" & Guidid), DataTable)
            Dim drSno() As DataRow

            strErrMsgSerialNo = fnSerialNoHandling()
            If strErrMsgSerialNo <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKIN, intVoucherID, strsparamplit(2), 2, strErrMsgSerialNo)
                Return strErrMsgSerialNo
            End If

            If HttpContext.Current.Session("IsOnlineSales") = 1 And Val(intVoucherID) > 0 Then
                Dim strRtn As String = fnNegativeStock_WithOLSOPendingQty(dbac.fn_LocalDt(HttpContext.Current.Session("offset")), Val(intVoucherID))
                If strRtn <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKIN, intVoucherID, strsparamplit(2), 2, strRtn)
                    Return strRtn
                End If
            End If
            ' End If


            Dim chkNevStockResult As String = CheckQtyBeforeInsertUpdateNevStock(intVoucherID, strStockpointspoint, strDate)
            If chkNevStockResult <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKIN, intVoucherID, strsparamplit(2), 2, chkNevStockResult)
                Return chkNevStockResult
            End If

            dbac.OpenDatabase()
            dbac.BeginDBTransaction()

          


            If (Not HttpContext.Current.Session("SessAdhocStockIN" & "_" & Guidid) Is Nothing) Then
                dt = CType(HttpContext.Current.Session("SessAdhocStockIN" & "_" & Guidid), System.Data.DataTable)
                Dim Dv() As Data.DataRow
                If strtypesplit = 1 Then

                    Dim ArDataChk As New ArrayList
                    Dim ArSqlChk As New ArrayList
                    Dim ArTabNChk As New ArrayList
                    Dim strGenDCID() As String = strsparamplit(10).Split("$")

                    Dv = dbac.fn_UpdateDetail_Dt_NDX(dt)


                    For inti = 0 To Dv.Length - 1
                        strparamchk = dbac.fn_concat("AdhocStockInDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(inti)("AdhocStockInDetailID"), 1)
                        strparamchk &= dbac.fn_concat("AdhocStockOutDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(inti)("AdhocStockOutDetailID"), 0)
                        ArDataChk.Add(strparamchk)
                        ArSqlChk.Add("SP_01266_S_AStkOutItemQtyDet")
                        ArTabNChk.Add("QtyChk" & CStr(inti))
                    Next

                    If (ArSqlChk.Count > 0) Then
                        ds = dbac.fn_sp_DataSetTblNm(ArSqlChk, ArDataChk, ArTabNChk)
                    End If


                  
                    For inti = 0 To Dv.Length - 1
                        If Dv(inti)("Qty") > ds.Tables("QtyChk" & CStr(inti)).Rows(0)("EQty") Then
                            strerror &= "Item " & Dv(inti)("Item") & "  <= Ad-hoc Stock DC Qty  " & ds.Tables("QtyChk" & CStr(inti)).Rows(0)("EQty") & Chr(13)
                        End If
                    Next

                    If strerror <> "" Then
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKIN, intVoucherID, strsparamplit(2), 2, strerror)
                        Return strerror
                    End If
                End If
                If strtypesplit = 2 Then
                    Dim ArDataChk As New ArrayList
                    Dim ArSqlChk As New ArrayList
                    Dim ArTabNChk As New ArrayList
                    Dv = dbac.fn_UpdateDetail_Dt_NDX(dt)

                    For inti = 0 To Dv.Length - 1
                        strparamchk = dbac.fn_concat("AdhocStockINDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(inti)("AdhocStockINDetailID"), 0)
                        ArDataChk.Add(strparamchk)
                        ArSqlChk.Add("SP_01272_S_AdhocStkOutEditableQty")
                        ArTabNChk.Add("QtyChk" & CStr(inti))
                    Next

                    If (ArSqlChk.Count > 0) Then
                        ds = dbac.fn_sp_DataSetTblNm(ArSqlChk, ArDataChk, ArTabNChk)
                    End If
                    dbac.OpenDatabase()
                    dbac.BeginDBTransaction()

                    For inti = 0 To Dv.Length - 1
                        If Dv(inti)("AdhocStockInDetailID") <> 0 Then
                            If Dv(inti)("Qty") < ds.Tables("QtyChk" & CStr(inti)).Rows(0)("AllowQty") Then
                                strerror &= "Item " & Dv(inti)("Item") & "  >= Ad-hoc Stock INW Qty  " & ds.Tables("QtyChk" & CStr(inti)).Rows(0)("AllowQty") & Chr(13)
                            End If
                        End If
                    Next


                    If strerror <> "" Then
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKIN, intVoucherID, strsparamplit(2), 2, strerror)
                        Return strerror
                    End If
                End If
                strerror = ""
                For inti = 0 To dt.Rows.Count - 1
                    If dt.Rows(inti)("Rate") <= 0 Then
                        strerror &= "Item " & dt.Rows(inti)("Item") & " Rate Should be > 0 " & Chr(13)
                    End If
                Next
                For inti = 0 To dt.Rows.Count - 1
                    dbltotalqty = dbltotalqty + CType(dt.Rows(inti)("Qty"), Double)
                    dbltotalAmount = dbltotalAmount + (CType(dt.Rows(inti)("Qty"), Double) * CType(dt.Rows(inti)("Rate"), Double))
                Next
                strparam &= dbac.fn_concat("TotalQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dbltotalqty, 1)
                strparam &= dbac.fn_concat("TotalAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dbltotalAmount, 1)
                strparam &= dbac.fn_concat("UpdatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDtTime(Session("offset")), 1)
                strparam &= dbac.fn_concat("Updated_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)
                ArData.Add(strparam)
                ArSql.Add("SP_01273_U_ADHOCSTKIN")




                Dim strDelID() As String
                Dim strDelParam As String
                Dim strDeleteRow() As Data.DataRow
                Dim dtDel As DataTable
                Dim strparamdel1 As String
                If (Not HttpContext.Current.Session("SessAdhocStkInSerialNoSummary" & "_" & Guidid) Is Nothing) Then
                    dtDel = CType(HttpContext.Current.Session("SessAdhocStkInSerialNoSummary" & "_" & Guidid), DataTable)
                    If dtDel.Rows.Count > 0 Then
                        strDeleteRow = dtDel.Select("ICURRENT_AMD='D'")
                        For inti = 0 To strDeleteRow.Length - 1
                            Dim strHserialID As String = strDeleteRow(inti)("HSerialID")
                            strparamdel1 = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strHserialID, 1)
                            strparamdel1 &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txAdhocStockIns_SerialNos", 0)
                            'strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel1)
                            ArData.Add(strparamdel)
                            ArSql.Add("Usp_00003_D_SerialHistory")

                        Next
                    End If
                End If

                If (Not HttpContext.Current.Session("SessAdhocStkInSerialNoID" & "_" & Guidid) Is Nothing) Then
                    strDelParam = HttpContext.Current.Session("SessAdhocStkInSerialNoID" & "_" & Guidid)
                    strDelID = strDelParam.Split(",")
                    Dim strPrevDelid As String = ""
                    For inti = 0 To strDelID.Length - 1
                        'If strPrevDelid <> strDelID(inti) Then
                        strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDelID(inti), 1)
                        strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txAdhocStockIns_SerialNos", 0)
                        '   strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel)
                        ArData.Add(strparamdel)
                        ArSql.Add("Usp_00003_D_SerialHistory")
                        strPrevDelid = strDelID(inti)

                        'End If
                    Next
                End If

                If (Not HttpContext.Current.Session("SessAdhocStockINID" & "_" & Guidid) Is Nothing) Then
                    Dim strSODdel As String
                    Dim strDelsplit() As String
                    strSODdel = CType(HttpContext.Current.Session("SessAdhocStockINID" & "_" & Guidid), String)
                    If strSODdel.Trim <> "" Then
                        strDelsplit = strSODdel.Split(",")
                        For inti = 0 To UBound(strDelsplit)
                            strSODdel = dbac.fn_concat("AdhocStockInDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDelsplit(inti), 0)
                            ArData.Add(strSODdel)
                            ArSql.Add("SP_01271_D_AdhocStkInDet")
                            ' dbac.fn_sp_ExecuteScalar("SP_01271_D_AdhocStkInDet", strSODdel)
                        Next
                    End If
                End If
                'If (Not HttpContext.Current.Session("SessAdhocStockINID" & "_" & Guidid) Is Nothing) Then
                '    strparamdel = CType(HttpContext.Current.Session("SessAdhocStockINID" & "_" & Guidid), String)
                '    If strparamdel.Trim <> "" Then
                '        Dim strsplitdel() As String = strparamdel.Split(",")
                '        For inti = 0 To UBound(strsplitdel)
                '            strparamdel = dbac.fn_concat("AdhocStockINDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplitdel(inti), 0)
                '            ArData.Add(strparamdel)
                '            ArSql.Add("SP_01271_D_AdhocStkInDet")
                '            ' strResult = dbac.fn_sp_ExecuteScalar("SP_01271_D_AdhocStkInDet", strparamdel)
                '        Next
                '    End If
                'End If

                If strerror <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKIN, intVoucherID, strsparamplit(2), 2, strerror)
                    Return strerror
                End If
                For inti = 0 To dt.Rows.Count - 1
                    dbltotalqty = dbltotalqty + CType(dt.Rows(inti)("Qty"), Double)
                    dbltotalAmount = dbltotalAmount + (CType(dt.Rows(inti)("Qty"), Double) * CType(dt.Rows(inti)("Rate"), Double))
                Next
              
                ' strretval1 = dbac.fn_sp_ExecuteScalar("SP_01273_U_ADHOCSTKIN", strparam)

                Dv = dbac.fn_UpdateDetail_Dt_DX(dt)


                For inti = 0 To Dv.Length - 1
                    strData = dbac.fn_concat("AdhocStockInDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(inti)("AdhocStockInDetailID"), 1)
                    strData &= strsparamplit(0) & "~"
                    strData &= dbac.fn_concat("AdhocStockOutID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(inti)("AdhocStockOutID"), 1)
                    strData &= dbac.fn_concat("AdhocStockOutDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(inti)("AdhocStockOutDetailID"), 1)
                    strData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(inti)("ItemID"), 1)
                    strData &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(inti)("Rate"), 1)
                    strData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(inti)("Qty"), 1)
                    strData &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(inti)("Amount"), 1)
                    If strtypesplit = 2 Then
                        strData &= dbac.fn_concat("DueDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Dv(inti)("DueDate"), 1)
                    Else
                        strData &= dbac.fn_concat("DueDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
                    End If
                    strData &= dbac.fn_concat("Packing", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(inti)("Packing"), 1)
                    strData &= dbac.fn_concat("Description", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Dv(inti)("Description"), 0)
                    ArData.Add(strData)
                    ArSql.Add("SP_01268_IU_AdhocStkINDet")

                    '  strResult = dbac.fn_sp_ExecuteScalar("SP_01268_IU_AdhocStkINDet", strData)


                    Dim lngAdhocStkInDetailID As Long
                    lngAdhocStkInDetailID = Val(strResult)
                    Dim dQty As Double
                    Dim intj As Integer
                    dQty = Dv(inti)("Qty")

                    'If Not dtSnoSummary Is Nothing Then
                    '    drSno = dtSnoSummary.Select("ItemID = " & Dv(inti)("ItemId") & " AND ICURRENT_AMD <>'D' AND ICURRENT_AMD <>'X'")
                    'End If
                    '    Dim drSno() As DataRow
                    drSno = dbac.fn_UpdateDetail_Dt_DX(dtSnoSummary)

                    Dim strDetData As String = ""
                    If (drSno.Length > 0 And Val(Dv(inti)("SerialNoType")) <> 0) Then
                        Dim dSerialQty As Double = 0
                        For intj = 0 To drSno.Length - 1
                            ' ''If arDrItemDet(inti)("RQItem_RQDetailId_id") = drSno(intj)("VoucherDetailID") And arDrItemDet(inti)("ItemId") = drSno(intj)("ItemID") Then
                            If Dv(inti)("ItemId") = drSno(intj)("ItemID") Then
                                strDetData = dbac.fn_concat("VoucherSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(intj)("VoucherSerialID"), 1)
                                strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intVoucherID, 1)
                                strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "Detautonumid", 1)
                                ' strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngAdhocStkInDetailID, 1)
                                strDetData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intj)("ItemID"), 1)
                                strDetData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drSno(intj)("SerialNo"), 1)
                                strDetData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("Quantity"), 1)
                                strDetData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.ADHOCSTOCKIN, 1)
                                strDetData &= dbac.fn_concat("EHSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("EHSerialID"), 1)
                                strDetData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                strDetData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockpointspoint, 0)
                                dSerialQty = dSerialQty + drSno(intj)("Quantity")
                                ' strResult = dbac.fn_sp_ExecuteScalar("USP_20204_IU_AdhocStockInSno", strDetData)

                                ardataDET.Add(strDetData)
                                arsqlDET.Add("USP_20204_IU_AdhocStockInSno")
                            End If
                        Next

                        If (dQty <> dSerialQty And Val(Dv(inti)("SerialNoType")) <> 3 And Val(Dv(inti)("SerialNoType")) <> 0) Then
                            strretval = "Serial No Qty does not match for " & CStr(Dv(inti)("PartNumber")) & "."
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKIN, intVoucherID, strsparamplit(2), 2, strretval)
                            dbac.RollbackDBTransaction()
                            Return strretval
                        End If

                    End If
                    If (drSno.Length = 0 And Val(Dv(inti)("SerialNoType")) <> 0) Then
                        strretval = "Enter Serial Number for Part Number " & CStr(Dv(inti)("PartNumber")) & "."
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKIN, intVoucherID, strsparamplit(2), 2, strretval)
                        dbac.RollbackDBTransaction()
                        Return strretval
                    End If
                Next
            End If

            ' ''If strtypesplit = 1 Then
            ' ''    For inti = 0 To dt.Rows.Count - 1
            ' ''        strData = dbac.fn_concat("AdhocStockOutDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("AdhocStockOutDetailID"), 0)
            ' ''        ArData.Add(strData)
            ' ''        ArSql.Add("SP_01269_U_AdhocOutQtyAgainstDel")
            ' ''        If dt.Rows(inti)("ICURRENT_AMD") = "D" Then
            ' ''            strData = dbac.fn_concat("AdhocStockOutDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("AdhocStockOutDetailID"), 0)
            ' ''            ArData.Add(strData)
            ' ''            ArSql.Add("SP_01269_U_AdhocOutQtyAgainstDel")
            ' ''        End If
            ' ''    Next
            ' ''End If

            'Dim ChkResult As String = CheckQtyBeforeInsertUpdate(strStockpointspoint, intVoucherID)

            'If ChkResult <> "" Then
            '    Return ChkResult
            'End If


            strretval = dbac.fn_InsMasDet_RetAutos11MDD_Session(ArSql, arsqlDET, ArData, ardataDET, "AdhocStockIn", dtSnoSummary)
            If strretval.Contains("Already Exists") Then
                Return strretval
            End If
            Dim strTraIDNOSplit() As String = strretval.Split(":")

            strretval = strTraIDNOSplit(0)
            strretval1 = strTraIDNOSplit(0)
            If dbltotalqty <= 0 Then
                strretval = "Caution: It seems you have double clicked, here after kindly click once."
            End If
            If strretval <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKIN, intVoucherID, strsparamplit(2), 2, strretval)
                dbac.RollbackDBTransaction()
                Return strretval
            End If

            'strretval = dbac.fn_sp_Execute(ArSql, ArData)

            'If strretval = "1" And (strretval <> "-1" Or strretval <> "-100") Then
            '    Dim strTraID As String = dbac.fn_StrRetVal(strparam, "AdhocStockInID")
            '    dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKIN, strTraID, strTraNo(1), 2)
            '    sb_SessClear()
            'End If

            'Return strretval

            If Val(strretval1) > 0 Then
                Dim strTraID1 As String = dbac.fn_StrRetVal(strparam, "AdhocStockOutID")
                dbac.CommitDBTransaction()
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKIN, intVoucherID, strTraNo(1), 2)
                sb_SessClear()
                'Dim strMsg As String
                'dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKOUT, strTraID, strsplit(2), 2) 'strsplit(2) is VoucherNo
                'If strTransport <> "" And strTransportRefNo <> "" Then
                '    If strReceivedFrom = 1 Or strReceivedFrom = 2 Then
                '        strMsg = MailingDetails(strTransport, strTransportRefNo, strsplit(7), strAdDate, strRemarks, strSupplierID, strCustomerID, strsplit(8), strPurpose)
                '        strretval = strretval & ":" & strMsg
                '    End If
                'End If
                'sb_SessClear()
            Else
                dbac.RollbackDBTransaction()
            End If

            Return strretval1

        Catch ex As Exception
            'Return ex.Message
            dbac.RollbackDBTransaction()
            If ex.Message = "-100" Then
                Return ex.Message
            ElseIf ex.Message.Contains("Already Exists") Then
                Return ex.Message
            Else
                Return "-1"
            End If
        End Try
    End Function
    Private Function CheckQtyBeforeInsertUpdateNevStock(ByVal strVoucherID As String, ByVal strStockPoint As String, ByVal StrDate As String) As String
        Try
            Dim ds As New System.Data.DataSet, dt As New System.Data.DataTable
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList
            Dim strData As String = ""
            dt = CType(HttpContext.Current.Session("SessAdhocStockIN" & "_" & Guidid), System.Data.DataTable)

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
                    strData &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.ADHOCSTOCKIN, 1)
                    strData &= dbac.fn_concat("Optional_Voucher", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)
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
                                        If CDbl(Dvaq(intCnt)("Qty")) < Math.Abs(CDbl(ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock"))) Then
                                            strMessage &= "Part Number :" & Dvaq(intCnt)("PartNumber") & " Qty should be >= " & Math.Abs(CDbl(ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock"))) & Chr(13)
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

    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return ""
    End Function
    Sub sb_SessClear()
        HttpContext.Current.Session("SessAdhocStockInID" & "_" & Guidid) = Nothing
        HttpContext.Current.Session("AdhocStockINflag" & "_" & Guidid) = Nothing
        HttpContext.Current.Session("SessAdhocStkInSerialNoID" & "_" & Guidid) = Nothing


        If Not (Session("SessAdhocStockIn" & "_" & Guidid) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("SessAdhocStockIn" & "_" & Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessAdhocStockIn" & "_" & Guidid) = dt
        End If

        If Not (Session("SessAdhocStkInSerialNo" & "_" & Guidid) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("SessAdhocStkInSerialNo" & "_" & Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessAdhocStkInSerialNo" & "_" & Guidid) = dt
        End If

        If Not (Session("SessAdhocStkInSerialNoSummary" & "_" & Guidid) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("SessAdhocStkInSerialNoSummary" & "_" & Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessAdhocStkInSerialNoSummary" & "_" & Guidid) = dt
        End If
    End Sub
    '<WebMethod(EnableSession:=True)> _
    'Public Function GetPartNumberList(ByVal searchtest As String) As String
    '    Try
    '        Dim ds As Data.DataSet
    '        Dim astrData As New ArrayList
    '        Dim astrSql As New ArrayList
    '        Dim astrtblnm As New ArrayList
    '        astrData.Add(dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
    '        astrSql.Add("SP_ItemSearch")
    '        astrtblnm.Add("AG")
    '        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
    '        Dim cv As New ConvertDtToStr, ret As String
    '        ret = cv.ConvertDtToStr(ds.Tables("ag"), "PartNumber", "itemid")
    '        Return ret
    '    Catch ex As Exception
    '        Return ex.Message
    '    End Try
    'End Function
    <WebMethod(EnableSession:=True)> _
    Public Function GetPartNumberList(ByVal searchtest As String, ByVal type As Integer, ByVal dcno As Integer) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            Dim strparam As String = ""
            strparam = dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
            strparam &= dbac.fn_concat("type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, type, 1)
            strparam &= dbac.fn_concat("DcNo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dcno, 0)
            astrData.Add(strparam)
            astrSql.Add("SP_AdhocstkinItemSearch")
            astrtblnm.Add("AG")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
            Dim cv As New ConvertDtToStr, ret As String
            ret = cv.ConvertDtToStr(ds.Tables("ag"), "PartNumber", "itemid")
            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function GetItemData(ByVal strParam As String) As String
        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim retstring As String = ""
            Dim strItem As String = ""
            Dim intItemID As Int16 = 0
            Dim dblItemRate As Double = 0
            Dim strUOMName As String = ""
            Dim intUOMID As Int16 = 0
            Dim intUOMScale As Int16 = 0
            Dim intSerialNotype As Int16
            Dim strSerialnoname As String = ""

            strParam &= dbac.fn_concat("branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 0)
            ds = dbac.fn_sp_DataSet("sp_01241_S_ItemsDet", strParam)

            If Not ds Is Nothing Then
                If (ds.Tables(0).Rows.Count > 0) Then
                    strItem = ds.Tables(0).Rows(0)("itemname")
                    intItemID = ds.Tables(0).Rows(0)("itemid")
                    Dim stritemsplit() As String = ds.Tables(0).Rows(0)("Rate").ToString.Split("$")
                    If stritemsplit.Length > 1 Then
                        dblItemRate = stritemsplit(0)
                    Else
                        dblItemRate = ds.Tables(0).Rows(0)("Rate")
                    End If
                    strUOMName = ds.Tables(0).Rows(0)("uomname")
                    intUOMID = ds.Tables(0).Rows(0)("uomid")
                    intUOMScale = ds.Tables(0).Rows(0)("UOMScale")
                    intSerialNotype = ds.Tables(0).Rows(0)("SerialNoType")
                    strSerialnoname = ds.Tables(0).Rows(0)("SerialNoName")
                End If
            End If

            retstring = strItem & "^" & intItemID & "^" & dblItemRate & "^" & strUOMName & "^" & intUOMID & "^" & intUOMScale & "^" & intSerialNotype & "^" & strSerialnoname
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
    <WebMethod(EnableSession:=True)> _
    Public Function fn_GetDCItemData(ByVal strparam As String) As String
        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim retstring As String = ""
            Dim strItem As String = ""
            Dim struom As String = ""
            Dim intSerialNoType As Integer

            'strparam = dbac.fn_concat("DcNo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dcNo, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_01269_S_AdhocItemdet", strparam, "dcitemdet")
            Dim intItemid As Integer = 0
            Dim Duedate As Date
            Dim intuomid As Integer
            Dim dblUOMScale As Double
            Dim intqty As Integer
            Dim dblRate As Double = 0
            Dim strSerialNoName As String = ""
            Dim AdhocStockOUTID As Integer
            Dim AdhocStockOUTDetailID As Integer
            Dim intpacking As Integer
            Dim AdhocStockInDetailID As Integer

            If Not ds Is Nothing Then

                If (ds.Tables("dcitemdet").Rows.Count > 0) Then
                    strItem = RepNull(ds.Tables("dcitemdet").Rows(0)("Item"))
                    intItemid = RepNull(ds.Tables("dcitemdet").Rows(0)("ItemID"))
                    intqty = RepNull(ds.Tables("dcitemdet").Rows(0)("Qty"))
                    dblRate = ds.Tables("dcitemdet").Rows(0)("Rate")
                    struom = RepNull(ds.Tables("dcitemdet").Rows(0)("UOM"))
                    intuomid = RepNull(ds.Tables("dcitemdet").Rows(0)("UOMId"))
                    dblUOMScale = RepNull(ds.Tables("dcitemdet").Rows(0)("UOMScale"))
                    intSerialNoType = RepNull(ds.Tables("dcitemdet").Rows(0)("SerialNoType"))
                    strSerialNoName = ds.Tables("dcitemdet").Rows(0)("SerialNoName")
                    AdhocStockOUTID = ds.Tables("dcitemdet").Rows(0)("AdhocStockOUTID")
                    AdhocStockOUTDetailID = ds.Tables("dcitemdet").Rows(0)("AdhocStockOUTDetailID")
                    Duedate = ds.Tables("dcitemdet").Rows(0)("DueDate")
                    AdhocStockInDetailID = ds.Tables("dcitemdet").Rows(0)("AdhocStockINDetailID")
                    intpacking = ds.Tables("dcitemdet").Rows(0)("Packing")
                    '  dblAmount = RepNull(ds.Tables("stockitemdet").Rows(0)("uomscale"))
                End If
            End If
            retstring = strItem & "^" & intItemid & "^" & intqty & "^" & dblRate & "^" & struom & "^" & intuomid & "^" & dblUOMScale & "^" & intSerialNoType & "^" & strSerialNoName & "^" & AdhocStockOUTID & "^" & AdhocStockOUTDetailID & "^" & Duedate & "^" & AdhocStockInDetailID & "^" & intpacking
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
    Public Function GetSupCusExeData(ByVal searchtest As String, ByVal searchdelivery As Int16) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            Dim strData As String = ""
            Dim ret As String = ""
            If searchdelivery = 1 Then
                astrData.Add(dbac.fn_concat("SupplierName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
                astrSql.Add("SP_01131_s_SuppSearch")
                astrtblnm.Add("Supplier")
                ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
                Dim cv As New ConvertDtToStr
                ret = cv.ConvertDtToStr(ds.Tables("Supplier"), "Name", "SupplierID")
            ElseIf searchdelivery = 2 Then
                strData = dbac.fn_concat("CustomerName ", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
                strData &= dbac.fn_concat("BranchID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 0)
                astrData.Add(strData)
                astrSql.Add("SP_01132_s_CustSearch")
                astrtblnm.Add("Customer")
                ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
                Dim cv As New ConvertDtToStr
                ret = cv.ConvertDtToStr(ds.Tables("Customer"), "Name", "CustomerID")
            ElseIf searchdelivery = 3 Then
                strData = dbac.fn_concat("ExecutiveName ", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
                strData &= dbac.fn_concat("BranchID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 0)
                astrData.Add(strData)
                astrSql.Add("SP_01133_s_ExecSearch")
                astrtblnm.Add("Executive")
                ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
                Dim cv As New ConvertDtToStr
                ret = cv.ConvertDtToStr(ds.Tables("Executive"), "Name", "ExecutiveID")
            End If

            Return ret

        Catch ex As Exception
            Return ex.Message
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
        dt = CType(HttpContext.Current.Session("SessAdhocStockIN" & "_" & Guidid), DataTable)

        drRow = dbac.fn_UpdateDetail_Dt_DX(dt)
        If drRow.Length > 0 Then
            For intI As Integer = 0 To drRow.Length - 1
                strParams = dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strAsOnDate, 1)
                strParams &= dbac.fn_concat("FYear ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
                strParams &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drRow(intI)("ItemID"), 1)
                strParams &= dbac.fn_concat("skipROL", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1) 'skipROL = 1 -->Not To consider Re OrderLevel
                strParams &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                strParams &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.ADHOCSTOCKIN, 0)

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
                                'strErrMsg &= "PartNumber - " & drRow(intLoop)("PartNumber") & " - Qty Should be > =" & Math.Abs(CDbl(dsStock.Tables("Stock" & CStr(intLoop)).Rows(0)("Stock"))) & Chr(13)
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

    '<WebMethod(EnableSession:=True)> _
    ' Public Function GetItemList(ByVal searchtest As String) As String
    '    Try
    '        Dim ds As Data.DataSet
    '        Dim astrData As New ArrayList
    '        Dim astrSql As New ArrayList
    '        Dim astrtblnm As New ArrayList
    '        astrData.Add(dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
    '        astrSql.Add("SP_10304_s_ItemName_PartNumber")
    '        astrtblnm.Add("AG")
    '        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
    '        Dim cv As New ConvertDtToStr, ret As String
    '        ret = cv.ConvertDtToStr(ds.Tables("ag"), "ItemName", "ItemID")
    '        Return ret
    '    Catch ex As Exception
    '        Return ex.Message
    '    End Try
    'End Function
    <WebMethod(EnableSession:=True)> _
    Public Function GetItemList(ByVal searchtest As String, ByVal type As Integer, ByVal dcno As Integer) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            Dim strparam As String = ""
            strparam = dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
            strparam &= dbac.fn_concat("type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, type, 1)
            strparam &= dbac.fn_concat("DcNo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dcno, 0)
            astrData.Add(strparam)
            astrSql.Add("SP_s_DCItemName_PartNumber")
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
 Public Function GetSerialNoDatawithRights(ByVal searchtest As String, ByVal intSerialNoItemID As Integer, ByVal intSerialNoItemType As Integer, ByVal intStockPointID As Integer, ByVal blnShowAllitemRights As Boolean, ByVal AdhocDCNo As Integer) As String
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
        strParam &= dbac.fn_concat("ShowAllitemRights", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intShowAllitemRights, 1)
        strParam &= dbac.fn_concat("DCNo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, AdhocDCNo, 0)
        astrData.Add(strParam)
        astrSql.Add("USP_00098_S_AdhocStkinSerialNoList")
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
Public Function GetContactdtl(ByVal strparam As String) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        Dim strparamsplit() As String = strparam.Split("~")
        Dim paramDelivery() As String = strparamsplit(0).Split("$")
        Dim paramContactid() As String = strparamsplit(1).Split("$")
        Dim ret As String = ""
        Dim strEmail As String = ""
        Dim strPhone As String = ""
        Dim strcount As String = ""


        strparam = dbac.fn_concat("DeliveryTo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, paramDelivery(2), 1)
        strparam &= dbac.fn_concat("MemberID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, paramContactid(2), 0)

        astrData.Add(strparam)
        astrSql.Add("SP_01235_S_ContactDetails")
        astrtblnm.Add("ContactDetails")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)


        If Not ds Is Nothing Then


            If ds.Tables("ContactDetails").Rows.Count > 0 Then

                strEmail = IIf(IsDBNull(ds.Tables("ContactDetails").Rows(0)("eMail")), "", ds.Tables("ContactDetails").Rows(0)("eMail"))
                strPhone = IIf(IsDBNull(ds.Tables("ContactDetails").Rows(0)("Phone")), "", ds.Tables("ContactDetails").Rows(0)("Phone"))
                '  strcount = ds.Tables("ContactDetails").Rows.Count

            End If


        End If

        Dim cv As New ConvertDtToStr
        ' ret = cv.ConvertDtToStr(ds.Tables("ContactDetails"), "Name", "ContactID")
        ret = strEmail & "$" & strPhone

        Return ret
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

            Dim dtAdhocStockIN As DataTable = CType(HttpContext.Current.Session("SessAdhocStockIN" & "_" & Guidid), DataTable)
            Dim dtSerialnoSummary As DataTable = CType(HttpContext.Current.Session("SessAdhocStkInSerialNoSummary" & "_" & Guidid), System.Data.DataTable)
            'SerialNoType
            Dim drAdh() As DataRow
            drAdh = dtAdhocStockIN.Select("SerialNoType <>" & 0 & " AND ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
            For intIndexi = 0 To drAdh.Length - 1
                For intIndexj = 0 To dtSerialnoSummary.Rows.Count - 1
                    If CInt(drAdh(intIndexi)("ItemId")) = CInt(dtSerialnoSummary.Rows(intIndexj)("ItemId")) Then
                        bolSer = True
                        Exit For
                    End If
                Next
                If bolSer = False Then
                    strErrMsg &= "This " & drAdh(intIndexi)("PartNumber") & " Should have Serial No " & Chr(13)
                End If
                bolSer = False
            Next


            ''''''''''''Sathish
            Dim drAdh1() As DataRow
            drAdh1 = dtAdhocStockIN.Select("ICURRENT_AMD <>'N' AND ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
            If drAdh1.Length > 0 Then
                For intIndexi = 0 To drAdh1.Length - 1
                    Dim dsSerial As New DataSet
                    Dim intiS As Integer
                    strData = dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drAdh1(intIndexi)("ItemId"), 0)
                    dsSerial = dbac.fn_sp_DataSetTblNm("SP_02509_S_AdhocInSNoValidate", strData, "SerialNo")
                    If Not dsSerial Is Nothing Then
                        Dim dtSerial As New DataTable
                        dtSerial = dsSerial.Tables("SerialNo")
                        If dtSerial.Rows.Count > 0 Then
                            Dim drAdhSer() As DataRow
                            drAdhSer = dtSerialnoSummary.Select("ICURRENT_AMD <>'N' AND ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X' AND ItemId = " & drAdh1(intIndexi)("ItemId"))
                            If drAdhSer.Length > 0 Then
                                For intiS = 0 To drAdhSer.Length - 1
                                    Dim drchkDup() As DataRow
                                    drchkDup = dtSerial.Select("ItemId = '" & CInt(drAdhSer(intiS)("ItemId")) & "' AND SerialNo = '" & drAdhSer(intiS)("SerialNo") & "' AND VoucherLineID <> " & CInt(drAdhSer(intiS)("VoucherLineID")))
                                    If drchkDup.Length > 0 Then
                                        strErrMsg &= "This " & drAdh1(intIndexi)("PartNumber") & " - " & drAdhSer(intiS)("SerialNo") & " Serial No Already Exist " & Chr(13)
                                    End If
                                    ' ''For intIndexj = 0 To dsSerial.Tables("SerialNo").Rows.Count - 1
                                    ' ''    If CInt(drAdhSer(intiS)("ItemId")) = CInt(dsSerial.Tables("SerialNo").Rows(intIndexj)("ItemId")) And drAdhSer(intiS)("SerialNo") = dsSerial.Tables("SerialNo").Rows(intIndexj)("SerialNo") And CInt(drAdhSer(intiS)("VoucherLineID")) <> CInt(dsSerial.Tables("SerialNo").Rows(intIndexj)("VoucherLineID")) Then
                                    ' ''        strErrMsg &= "This " & drAdhSer(intiS)("SerialNo") & " Serial No Already Exist " & Chr(13)
                                    ' ''    End If
                                    ' ''Next
                                Next
                            End If
                        End If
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
