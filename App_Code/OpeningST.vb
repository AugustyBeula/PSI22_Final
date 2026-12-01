Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class OpeningST
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    Dim dbac As New DBAccess.DBAccess
    Dim Guidid As String = ""

    <WebMethod(Enablesession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Return "1"
    End Function
    <WebMethod(Enablesession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Try
            Guidid = strparam
            sb_SessClear()
            Return "1"
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
        Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Dim dbac As New DBAccess.DBAccess
        Dim strdata As New ArrayList
        Dim arsql As New ArrayList
        Dim str
        Try
            Guidid = strparam
            strparam = CType(HttpContext.Current.Session("SessOSID" & "_" & Guidid), String)
            str = strparam.Split(",")
            Dim i As Int16 = 0
            For i = 0 To UBound(str)
                strparam = dbac.fn_concat("ItemOpenStockID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, str(i), 0)
                strdata.Add(strparam)
                arsql.Add("sp_d_00206_Stock")
            Next

            sb_SessClear()
            Return dbac.fn_sp_Execute(arsql, strdata)
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(Enablesession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Dim dt As System.Data.DataTable
        Dim dbac As New DBAccess.DBAccess
        Dim STRDATA As String = ""
        Dim ardata As New ArrayList
        Dim strDetData As String = ""
        Dim strparamdel As String
        Dim arsql As New ArrayList
        Dim strResult As String
        Dim i, intj As Int16
        Dim strparamdata
        Dim str
        Dim intOpenStLineID As String
        Dim strOpenStNoID As String
        Dim inti As Integer
        Dim strErrMsgSerialNo As String
        Dim strsplit As Array
        Dim strStockPoint As String

        Dim strSplitSP() As String = strparam.Split("^")
        strparam = strSplitSP(0)
        strStockPoint = strSplitSP(1)
        Guidid = strSplitSP(2)


        strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))
        strparamdata = strparam.Split("~")


        strErrMsgSerialNo = fnSerialNoHandling()

        If strErrMsgSerialNo <> "" Then
            Return strErrMsgSerialNo
        End If

        Dim dtOpeningStock As New DataTable
        dtOpeningStock = CType(HttpContext.Current.Session("SessOS" & "_" & Guidid), System.Data.DataTable)

        Dim ChkResult As String = CheckQtyBeforeInsertUpdate(strStockPoint, "U", strStockPoint)
        If ChkResult <> "" Then
            Return ChkResult
        End If

        dbac.OpenDatabase()
        dbac.BeginDBTransaction()


        'strResult = dbac.fn_sp_ExecuteScalar("SP_00392_I_MasPurReceipt", strparam)

        Try
            'serialNo Handling Table Deletion Item Qty Wise
            If (Not HttpContext.Current.Session("DT_OpeningSTSNoID" & "_" & Guidid) Is Nothing) Then
                strparamdel = CType(HttpContext.Current.Session("DT_OpeningSTSNoID" & "_" & Guidid), String)
                If strparamdel <> "" Then
                    strsplit = strparamdel.Split(",")
                    For inti = 0 To UBound(strsplit)
                        If CInt(strsplit(inti)) <> 0 Then
                            strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplit(inti), 1)
                            strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txItemOpenStock_SerialNos", 0)
                            'ardata.Add(strparamdel)
                            'arsql.Add("SP_02506_D_PurReceiptSNo")
                            'strResult = dbac.fn_sp_ExecuteScalar("SP_02506_D_PurReceiptSNo", strparamdel)
                            strResult = dbac.fn_sp_ExecuteScalar("USP_00003_D_SerialHistory", strparamdel)
                        End If
                    Next
                End If
            End If


            If (Not HttpContext.Current.Session("DT_OpeningSTSNoSummary" & "_" & Guidid) Is Nothing) Then
                Dim drSerialDelete() As DataRow
                Dim dtSerialDelete As DataTable = CType(HttpContext.Current.Session("DT_OpeningSTSNoSummary" & "_" & Guidid), DataTable)
                drSerialDelete = dtSerialDelete.Select("ICURRENT_AMD='D'")
                For inti = 0 To drSerialDelete.Length - 1
                    If CInt(drSerialDelete(inti)("HSerialID")) <> 0 Then
                        strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSerialDelete(inti)("HSerialID"), 1)
                        strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txItemOpenStock_SerialNos", 0)
                        strResult = dbac.fn_sp_ExecuteScalar("USP_00003_D_SerialHistory", strparamdel)
                    End If
                Next
            End If

            If (Not HttpContext.Current.Session("SessOSID" & "_" & Guidid) Is Nothing) Then
                strparamdel = CType(HttpContext.Current.Session("SessOSID" & "_" & Guidid), String)
                If strparamdel.Trim <> "" Then
                    str = strparamdel.Split(",")
                    For i = 0 To UBound(str)
                        strparamdel = dbac.fn_concat("ItemopenStockID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, str(i), 0)
                        strResult = dbac.fn_sp_ExecuteScalar("sp_d_00206_Stock", strparamdel)
                        'ardata.Add(strparamdel)
                        'arsql.Add("sp_d_00206_Stock")
                    Next
                End If
            End If

            Dim dtOpeningSTSNOSummary As DataTable = CType(HttpContext.Current.Session("DT_OpeningSTSNoSummary" & "_" & Guidid), DataTable)
            Dim drOpeningSTSno() As DataRow
            'drOpeningSTSno = dbac.fn_UpdateDetail_Dt_DX(dtOpeningSTSNOSummary)
            drOpeningSTSno = dbac.fn_UpdateDetail_Dt_NDX(dtOpeningSTSNOSummary)

            dt = CType(HttpContext.Current.Session("SessOS" & "_" & Guidid), System.Data.DataTable)
            Dim strError As String = ""
            'Ramakrishnan 15-Sep-2011
            'For i = 0 To dt.Rows.Count - 1
            '    If IsDBNull(dt.Rows(i)("StockRate")) = True Then
            '        strError &= "StockRate Should be Greater than Zero for Item " & dt.Rows(i)("Partnumber") & Chr(13)
            '    Else
            '        If CDbl(dt.Rows(i)("StockRate")) <= 0 Or CStr(dt.Rows(i)("StockRate")) = "" Then
            '            strError &= "StockRate Should be Greater than Zero for Item " & dt.Rows(i)("Partnumber") & Chr(13)
            '        End If
            '    End If
            'Next
            For i = 0 To dt.Rows.Count - 1
                If IsDBNull(dt.Rows(i)("OpeningStock")) = True Then
                    strError &= "Qty Should be Greater than Zero for Item " & dt.Rows(i)("Partnumber") & Chr(13)
                Else
                    If CDbl(dt.Rows(i)("OpeningStock")) <= 0 Or CStr(dt.Rows(i)("OpeningStock")) = "" Then
                        strError &= "Qty Should be Greater than Zero for Item " & dt.Rows(i)("Partnumber") & Chr(13)
                    End If
                End If

            Next
            If strError <> "" Then
                Return strError
            End If

            Dim Dv As New DataView
            Dv = dt.DefaultView
            For i = 0 To Dv.Count - 1
                STRDATA = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(i)("BranchID"), 1)
                STRDATA &= dbac.fn_concat("ItemOpenStockID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(i)("ItemOpenStockID"), 1)
                STRDATA &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(i)("StockPointID"), 1)
                STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(i)("ItemID"), 1)
                STRDATA &= strparamdata(2) & "~"
                STRDATA &= dbac.fn_concat("Qty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("OpeningStock"), 1)
                STRDATA &= strparamdata(3) & "~"
                STRDATA &= strparamdata(4) & "~"
                STRDATA &= dbac.fn_concat("StockRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("StockRate"), 1)
                STRDATA &= dbac.fn_concat("Packing", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("Packing"), 1)
                STRDATA &= dbac.fn_concat("ExistingQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("ExistingQty"), 1)
                STRDATA &= dbac.fn_concat("ExistingPkg", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("ExistingPkg"), 0)

                strResult = dbac.fn_sp_ExecuteScalar("SP_I_00205_Stock", STRDATA)

                intOpenStLineID = Val(strResult)
                strOpenStNoID = strResult


                'ardata.Add(STRDATA)
                'arsql.Add("SP_I_00205_Stock")
                'strResult = dbac.fn_sp_ExecuteScalar("SP_I_00205_Stock", STRDATA)
                'Dim intItemopenStockID As Integer
                'intItemopenStockID = Val(strResult)


                strDetData = ""

                If drOpeningSTSno.Length > 0 Then
                    For intj = 0 To drOpeningSTSno.Length - 1
                        If dt.Rows(i)("ItemId") = drOpeningSTSno(intj)("ItemID") Then
                            strDetData = dbac.fn_concat("ItemOpenStockSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drOpeningSTSno(intj)("VoucherSerialID"), 1)
                            strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                            strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intOpenStLineID, 1)
                            strDetData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drOpeningSTSno(intj)("ItemID"), 1)
                            strDetData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drOpeningSTSno(intj)("SerialNo"), 1)
                            strDetData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drOpeningSTSno(intj)("Quantity"), 1)
                            strDetData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.OPENINGSTOCK, 1)
                            strDetData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
                            strDetData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPoint, 0)
                            strResult = dbac.fn_sp_ExecuteScalar("USP_00022_IU_ItemOpenStockSNo", strDetData)
                            'ardata.Add(strDetData)
                            'arsql.Add("USP_00022_IU_ItemOpenStockSNo")
                        End If
                    Next
                End If
            Next

            If CDbl(strOpenStNoID) > 1 Then
                sb_SessClear()
                dbac.CommitDBTransaction()
                Return "1"
            End If

        Catch ex As Exception
            HttpContext.Current.Session("SessOSID" & "_" & Guidid) = Nothing
            dbac.RollbackDBTransaction()
            Return ex.Message
        End Try
    End Function
    <WebMethod(Enablesession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return "0"
    End Function

    Sub sb_SessClear()
        Try
            HttpContext.Current.Session("Openingstockflag" & "_" & Guidid) = Nothing
            HttpContext.Current.Session("SessOSID" & "_" & Guidid) = Nothing
            If Not (Session("SessOS" & "_" & Guidid) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessOS" & "_" & Guidid), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessOS" & "_" & Guidid) = dt
            End If
            If Not (Session("DT_OpeningSTSNo" & "_" & Guidid) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("DT_OpeningSTSNo" & "_" & Guidid), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("DT_OpeningSTSNo" & "_" & Guidid) = dt
            End If
            If Not (Session("DT_OpeningSTSNoSummary" & "_" & Guidid) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("DT_OpeningSTSNoSummary" & "_" & Guidid), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("DT_OpeningSTSNoSummary" & "_" & Guidid) = dt
            End If
            Session("DT_OpeningSTSNoID" & "_" & Guidid) = Nothing
            Session("SessOSID" & "_" & Guidid) = Nothing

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
            Dim cv As New ConvertDtToStr
            Dim ret As String = ""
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
Public Function fn_GetItemData(ByVal strparam As String) As String
        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim retstring As String = ""
            Dim strItem As String = ""
            Dim dblopenstockid As Integer
            Dim dblQuantity As Double
            strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_S_00203_Stock", strparam, "ItD")
            Dim intItemid As Integer = 0
            Dim dblrate As Double = 0
            Dim dblSaleRate As Double = 0
            Dim dblItmdis As Double = 0
            Dim dblcdis As Double = 0
            Dim struom As String
            Dim intuomid, intuomscale As Integer
            Dim intqty As Integer
            Dim Rate As Double = 0
            Dim dblStockRate As Double
            Dim SerialNO_Type As Integer
            Dim Packing As Integer
            Dim SerialNoname As String

            If Not ds Is Nothing Then
                If (ds.Tables("itd").Rows.Count > 0) Then
                    strItem = RepNull(ds.Tables("itd").Rows(0)("itemname"))
                    intItemid = RepNull(ds.Tables("itd").Rows(0)("itemid"))

                    If Not IsDBNull(ds.Tables(0).Rows(0)("Quantity")) Then
                        If ds.Tables(0).Rows(0)("Quantity") > 0 Then
                            dblQuantity = RepNull(ds.Tables("itd").Rows(0)("Quantity"))
                        Else
                            dblQuantity = 0
                        End If
                    End If

                    If Not IsDBNull(ds.Tables(0).Rows(0)("StockRate")) Then
                        If ds.Tables(0).Rows(0)("StockRate") > 0 Then
                            dblStockRate = RepNull(ds.Tables("itd").Rows(0)("StockRate"))
                        Else
                            dblStockRate = 0
                        End If
                    End If


                    If Not IsDBNull(ds.Tables(0).Rows(0)("openstockid")) Then
                        If ds.Tables(0).Rows(0)("openstockid") > 0 Then
                            dblopenstockid = RepNull(ds.Tables("itd").Rows(0)("openstockid"))
                        Else
                            dblopenstockid = 0
                        End If
                    End If

                    If Not IsDBNull(ds.Tables(0).Rows(0)("SerialNoType")) Then
                        SerialNO_Type = ds.Tables(0).Rows(0)("SerialNoType")
                    End If

                    If Not IsDBNull(ds.Tables(0).Rows(0)("Packing")) Then
                        Packing = ds.Tables(0).Rows(0)("Packing")
                    End If

                    struom = RepNull(ds.Tables("itd").Rows(0)("uomnm"))
                    intuomscale = RepNull(ds.Tables("itd").Rows(0)("UOMScale"))
                    intqty = 0

                    If Not IsDBNull(ds.Tables(0).Rows(0)("SerialNoName")) Then
                        SerialNoname = ds.Tables(0).Rows(0)("SerialNoName")
                    End If

                End If
            End If

            retstring = strItem & "^" & intItemid & "^" & dblQuantity & "^" & dblopenstockid & "^" & struom & "^" & intqty & "^" & intuomscale & "^" & dblStockRate & "^" & SerialNO_Type & "^" & Packing & "^" & SerialNoname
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
  Public Function fnSerialNoHandling() As String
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
            Dim dtPurchaseReceipt As DataTable = CType(HttpContext.Current.Session("SessOS" & "_" & Guidid), DataTable)
            Dim dtSerialnoSummary As DataTable = CType(HttpContext.Current.Session("DT_OpeningSTSNoSummary" & "_" & Guidid), System.Data.DataTable)
            'SerialNoType
            Dim drPur() As DataRow
            drPur = dtPurchaseReceipt.Select("SerialNoType <>" & 0 & " AND ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
            For intIndexi = 0 To drPur.Length - 1
                For intIndexj = 0 To dtSerialnoSummary.Rows.Count - 1
                    If CInt(drPur(intIndexi)("ItemId")) = CInt(dtSerialnoSummary.Rows(intIndexj)("ItemId")) Then
                        bolSer = True
                        Exit For
                    End If
                Next
                If bolSer = False Then
                    strErrMsg &= "This " & drPur(intIndexi)("Item") & " Should Serial No " & Chr(13)
                End If
                bolSer = False
            Next

            For intIndexi = 0 To dtSerialnoSummary.Rows.Count - 1
                strData = dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtSerialnoSummary.Rows(intIndexi)("ItemId"), 0)
                'strData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtSerialnoSummary.Rows(intIndexi)("VoucherLineID"), 0)
                arSql.Add("SP_02509_S_SNoValidate")
                arData.Add(strData)
                arTabNme.Add("SerialNo" & CStr(intIndexi))
            Next
            dsSerial = dbac.fn_sp_DataSetTblNm(arSql, arData, arTabNme)

            For intIndexi = 0 To dtSerialnoSummary.Rows.Count - 1
                For intIndexj = 0 To dsSerial.Tables("SerialNo" & CStr(intIndexi)).Rows.Count - 1
                    If CInt(dtSerialnoSummary.Rows(intIndexi)("ItemId")) = CInt(dsSerial.Tables("SerialNo" & CStr(intIndexi)).Rows(intIndexj)("ItemId")) And dtSerialnoSummary.Rows(intIndexi)("SerialNo") = dsSerial.Tables("SerialNo" & CStr(intIndexi)).Rows(intIndexj)("SerialNo") And CInt(dtSerialnoSummary.Rows(intIndexi)("VoucherLineID")) <> CInt(dsSerial.Tables("SerialNo" & CStr(intIndexi)).Rows(intIndexj)("VoucherLineID")) Then
                        strErrMsg &= "This " & dtSerialnoSummary.Rows(intIndexi)("SerialNo") & " Serial No Already Exist " & Chr(13)
                    End If
                Next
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
    Private Function CheckQtyBeforeInsertUpdate(ByVal stockparam As String, ByVal strmode As String, ByVal strstockpoint As String) As String
        Try
            Dim ds As New System.Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList
            Dim strparam As String = ""
            Dim strdata As String

            Dim strNewSP As String = ""
            Dim strOldSP As String = ""
            Dim strOld(), strOldData(), strNew(), strNewData() As String

            Dim dt As New DataTable
            dt = CType(HttpContext.Current.Session("SessOS" & "_" & Guidid), System.Data.DataTable)

            'strItemOpenStockID = strItemOpenStockID & "~"
            ' Checking for Deleted Items in Session
            Dim dsDelItems As New System.Data.DataSet
            Dim dsStock As New System.Data.DataSet
            Dim intCnt As Int16

            Dim Dvaq() As Data.DataRow
            Dvaq = dbac.fn_UpdateDetail_Dt_X(dt)

            Dim strMessage As String = ""

            If (strmode.ToLower = "u") Then

                'strOldData = strstockpoint.Split("~")
                'strNewData = stockparam.Split("~")

                'strOld = strOldData(0).Split("$")
                'strNew = strNewData(0).Split("$")

                'strNewSP = strNew(2)
                'strOldSP = strOld(2)

                Dim strparamdel As String
                Dim StrPurRecDelID() As String
                Dim intIndex As Int16
                If (Not HttpContext.Current.Session("SessOSID" & "_" & Guidid) Is Nothing) Then
                    strparamdel = CType(HttpContext.Current.Session("SessOSID" & "_" & Guidid), String)
                    If strparamdel.Trim <> "" Then
                        StrPurRecDelID = strparamdel.Split(",")
                        For intIndex = 0 To UBound(StrPurRecDelID)
                            If StrPurRecDelID(intIndex) <> "" Then
                                astrSql.Add("SP_20367_S_OpeningStockItem")
                                strdata = dbac.fn_concat("ItemOpenStockID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, StrPurRecDelID(intIndex), 0)
                                astrData.Add(strdata)
                                astrNme.Add("ItemDet" & intIndex)
                            End If
                        Next
                        If (astrSql.Count > 0) Then
                            dsDelItems = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

                            astrSql.Clear()
                            astrData.Clear()
                            astrNme.Clear()

                            For intIndex = 0 To UBound(StrPurRecDelID)
                                If StrPurRecDelID(intIndex) <> "" Then
                                    If (dsDelItems.Tables("ItemDet" & intIndex).Rows.Count > 0) Then
                                        strdata = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                        strdata &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, stockparam, 1)
                                        strdata &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                                        strdata &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                                        strdata &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                                        strdata &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dsDelItems.Tables("ItemDet" & intIndex).Rows(0)("ItemId"), 1)
                                        strdata &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dsDelItems.Tables("ItemDet" & intIndex).Rows(0)("ItemOpenStockID"), 1)
                                        'strdata &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDCPurchaseID, 1)
                                        strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.OPENINGSTOCK, 1)
                                        strdata &= dbac.fn_concat("Optional_Voucher", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)
                                        astrData.Add(strdata)
                                        'astrSql.Add("SP_S_stock")
                                        astrSql.Add("sp_00841_S_Stock")
                                        astrNme.Add("stock" & CStr(intIndex))
                                    End If
                                End If
                            Next
                            If (astrSql.Count > 0) Then
                                dsStock = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                                astrSql.Clear()
                                astrData.Clear()
                                astrNme.Clear()
                                If Not dsStock Is Nothing Then
                                    strMessage = ""
                                    For intIndex = 0 To UBound(StrPurRecDelID)
                                        If StrPurRecDelID(intIndex) <> "" Then
                                            If dsStock.Tables("stock" & CStr(intIndex)).Rows.Count > 0 And dsDelItems.Tables("ItemDet" & intIndex).Rows.Count > 0 Then
                                                If dsStock.Tables("stock" & CStr(intIndex)).Rows(0)("stock") < 0 Then
                                                    'strMessage &= Chr(13) & dsDelItems.Tables("ItemDet" & intIndex).Rows(0)("Partnumber") & " :" & " Qty should be > = " & Math.Abs(CDbl(dsDelItems.Tables("ItemDet" & intIndex).Rows(0)("Quantity")))
                                                    strMessage &= Chr(13) & dsDelItems.Tables("ItemDet" & intIndex).Rows(0)("Partnumber") & " :" & " Qty should be > = " & Math.Abs(CDbl(dsStock.Tables("stock" & intIndex).Rows(0)("Stock"))) & " : cannot be removed. already Referred"
                                                End If
                                            End If
                                        End If
                                    Next
                                    If (strMessage.Trim <> "") Then
                                        'HttpContext.Current.Session("SessOSID") = Nothing
                                        'Return ModuleEnum.ModuleError.RELOAD & ",Reload the Voucher and Try Again " & Chr(13) & strMessage
                                        'Return strMessage
                                    End If
                                Else
                                    'HttpContext.Current.Session("SessOSID") = Nothing
                                    'Return ModuleEnum.ModuleError.RELOAD & ",Reload the Voucher and Try Again"
                                End If
                            End If
                        End If
                    End If
                End If

                'Checking for Deleted Items in Session

                'Dvaq = dbac.fn_UpdateDetail_Dt_X(dt)
                Dvaq = dbac.fn_UpdateDetail_Dt_NDX(dt)
                'Stock  Checking for Items in Interface in Update Mode
                For intCnt = 0 To Dvaq.Length - 1
                    strdata = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                    strdata &= dbac.fn_concat("Stockpoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strstockpoint, 1)
                    strdata &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                    strdata &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                    strdata &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                    strdata &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intCnt)("ItemId"), 1)
                    strdata &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dvaq(intCnt)("ItemOpenStockID"), 1)
                    strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.OPENINGSTOCK, 1)
                    strdata &= dbac.fn_concat("Optional_Voucher", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)
                    astrData.Add(strdata)
                    astrSql.Add("sp_00841_S_Stock")
                    astrNme.Add("stock" & CStr(intCnt))
                Next
                ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                If Not ds Is Nothing Then
                    'strMessage = ""
                    For intCnt = 0 To Dvaq.Length - 1
                        If ds.Tables("stock" & CStr(intCnt)).Rows.Count > 0 Then
                            'If (strOldSP = strNewSP) Then
                            If Dvaq(intCnt)("OpeningStock") + ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock") < 0 Then
                                strMessage &= Chr(13) & Dvaq(intCnt)("PartNumber") & " :" & " Qty should be > = " & Math.Round(Math.Abs(CDbl(ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock"))), CInt(Dvaq(intCnt)("UOMScale")))
                            End If
                            'Else
                            '    If ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock") < 0 Then
                            '        strMessage &= Chr(13) & Dvaq(intCnt)("PartNumber") & " :" & " Qty should be > = " & Math.Round(Math.Abs(CDbl(ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock"))), CInt(Dvaq(intCnt)("Baseuomscale")))
                            '    End If
                            'End If
                        End If

                    Next
                    'If (strMessage.Length > 0) Then
                    '    Return strMessage & " (To avoid -ve stock) "
                    'End If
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
