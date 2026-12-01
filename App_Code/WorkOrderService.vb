Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
Imports System.IO

<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class WorkOrderService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    Dim dbac As New ClsDBAccess.ClsDBAccess

    ' Dim dbac As New DBAccess.DBAccess()
    Dim lngSearchList As New SearchList
    Dim Guidid As String = ""

    <WebMethod(EnableSession:=True)> _
    Public Function GetSONO(ByVal searchtest As String, ByVal strDate As String, ByVal CustomerID As Integer) As String
        Dim ds As Data.DataSet
        Dim strParam As String = ""
        Dim cv As New ConvertDtToStr
        Dim ret As String = ""

        strParam = dbac.fn_concat("No", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
        strParam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strDate, 1)
        strParam &= dbac.fn_concat("BranchID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
        strParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("FinYear"), 1)
        strParam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(CustomerID = 0, "", CustomerID), 0)
        ds = dbac.fn_sp_DataSetTblNm("SP_10141_S_SalesOrderNo", strParam, "SONo")
        ret = cv.ConvertDtToStr(ds.Tables("SONo"), "Sno", "SaleOrderID")

        Return ret
    End Function

    'Private Function OptionValue(ByVal dt As DataTable) As String
    '    Dim intLoop As Integer
    '    For intLoop = 0 To dt.Rows.Count - 1
    '    Next intLoop
    'End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Dim dt As System.Data.DataTable
        Dim strData As String, ardata As New ArrayList
        Dim arsql As New ArrayList
        Dim strError As String = ""
        Dim inti As Int16
        Dim strWOOpt_DelDate As String = ""
        Dim strWODelDate As String = ""
        Dim strArr() As String
        Dim strAgainst As String
        Dim dr() As DataRow
        Dim strCanQtyOR As String = ""
        Dim strWODate As String
        Dim strOptWOVsItem As String = ""
        Dim strretval As String = ""
        Dim arsqlDET As New ArrayList, ardataDET As New ArrayList
        Try

            strArr = strparam.Split("^")
            strparam = strArr(0)
            strWOOpt_DelDate = strArr(1)
            strWODelDate = strArr(2)
            strCanQtyOR = strArr(3)
            strOptWOVsItem = strArr(4)
            Guidid = strArr(5)
            strWODate = dbac.fn_StrRetVal(strparam, "Date")

            strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))
            strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))
            strparam = strparam.Replace("dbdt", DateTime.Now)
            ardata.Add(strparam)
            arsql.Add("SP_10150_IU_WorkOrder")

            strAgainst = dbac.fn_StrRetVal(strparam, "Against")

            dt = CType(HttpContext.Current.Session("SessWO" & "_" & Guidid), System.Data.DataTable)
            dr = dt.Select

            If strOptWOVsItem = "ONE" Then
                If dt.Rows.Count > 1 Then
                    strError &= "Only One Items is allowed for a Work Order."
                End If
            End If

            If strError <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.WorkOrder, "", "", 1, strError)
                Return strError
            End If

            strError &= CheckUOMConsistance(dr)

            If strError <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.WorkOrder, "", "", 1, strError)
                Return strError
            End If

            If strAgainst = "2" Then
                If Val(strCanQtyOR) = 0 Then
                    strError &= CheckSOQTY(dr)
                End If

                strError &= CheckSODate(dr, strWODate)
            End If

            If strWOOpt_DelDate <> "COMMON" Then
                strError &= CheckDeliveryDate(dr, strWODate)
            End If


            If strError <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.WorkOrder, "", "", 1, strError)
                Return strError
            End If

            For inti = 0 To dt.Rows.Count - 1
                STRDATA = dbac.fn_concat("WorkOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                STRDATA &= dbac.fn_concat("WorkOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("WODetailId"), 1)
                strData &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("SOID"), 1)
                strData &= dbac.fn_concat("SaleOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("SODetailId"), 1)
                STRDATA &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("CustomerID"), 1)
                STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("ItemId"), 1)
                STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("TransQty"), 1)

                If strWOOpt_DelDate = "COMMON" Then
                    STRDATA &= dbac.fn_concat("DeliveryDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strWODelDate, 1)
                Else
                    STRDATA &= dbac.fn_concat("DeliveryDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dt.Rows(inti)("DeliveryDate"), 1)
                End If

                strData &= dbac.fn_concat("Trans_UOMID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("UOMID"), 1)
                strData &= dbac.fn_concat("Trans_Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("Qty"), 1)
                strData &= dbac.fn_concat("Specification", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dt.Rows(inti)("Spec"), 0)

                ardata.Add(STRDATA)
                arsql.Add("SP_10151_IU_WorkOrderDet")
            Next

            'Commented By KUMARESAN  On 04-Sep-2010

            'strData = dbac.fn_concat("WorkOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 0)
            'ardata.Add(strData)
            'arsql.Add("SP_10168_S_WorkOrderSummary")

            'Commented By KUMARESAN  On 04-Sep-2010
            '  strretval = dbac.fn_InsMasDet_RetAutos11MDD_Session(arsql, arsqlDET, ardata, ardataDET, "Invoice")
            '  strretval = dbac.fn_InsMasDet_RetAutos(arsql, ardata)



            Dim maxRetries As Integer = 3
            Dim retryDelay As Integer = 2000 ' milliseconds
            Dim retryCount As Integer = 0
            While retryCount < maxRetries
                Try
                    strretval = dbac.fn_InsMasDet_RetAutos(arsql, ardata)
                    Exit While ' Exit loop if save is successful
                Catch ex As IOException
                    retryCount += 1
                    System.Threading.Thread.Sleep(retryDelay)
                End Try
            End While

            If strretval <> "-1" And strretval <> "-100" Then
                Dim strTransLogId() As String = strretval.Split(":")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.WorkOrder, strTransLogId(0), strTransLogId(1), 1)
                sb_SessClear()
            End If

            Return strretval

        Catch ex As Exception
            Return "-1"
        End Try
    End Function

    Private Sub sb_SessClear()
        HttpContext.Current.Session("SessWOID" & "_" & Guidid) = Nothing
        'HttpContext.Current.Session("WorkOrderFlag") = Nothing

        If Not (Session("SessWO" & "_" & Guidid) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("SessWO" & "_" & Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessWO" & "_" & Guidid) = dt
        End If
    End Sub

    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear

    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Try

            Dim strResult As String = ""
            Dim strTraNo() As String = strparam.Split("^")
            strparam = strTraNo(0)
            Guidid = strTraNo(1)
            strResult = dbac.fn_sp_Execute("SP_10155_D_WorkOrder", strparam)
            If strResult <> "-1" And strResult = "1" Then
                Dim strTransLogId As String = dbac.fn_StrRetVal(strparam, "WorkOrderID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.WorkOrder, strTransLogId, strTraNo(1), 3)
                sb_SessClear()
            End If

            Return strResult
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    Private Function CheckUOMConsistance(ByRef dr() As DataRow) As String
        Dim ColItems As New Collection
        Dim strKey As String = ""
        Dim intLoop As Integer
        Dim intLoop1 As Integer
        Dim strErrMsg As String = ""
        Dim strItemIDs As String = ""
        Dim intBaseItemID As Integer = 0
        Dim strItemCodes As String = ""
        Dim strBaseItemCode As String = ""
        Dim intPackingItemCount As Integer = 0

        For intLoop = 0 To dr.Length - 1
            If dr(intLoop)("BaseItemID") = dr(intLoop)("ItemID") And dr(intLoop)("UOMID") <> dr(intLoop)("BaseUOMID") Then
                strKey = "_" & dr(intLoop)("BaseItemID")
                intBaseItemID = dr(intLoop)("BaseItemID")
                ColItems.Add(intBaseItemID, strKey)
            End If
        Next intLoop

        For intLoop = 1 To ColItems.Count
            intBaseItemID = ColItems.Item(intLoop)
            intPackingItemCount = 0
            strBaseItemCode = ""

            For intLoop1 = 0 To dr.Length - 1
                If dr(intLoop1)("BaseItemID") = intBaseItemID And dr(intLoop1)("ItemID") <> intBaseItemID Then
                    intPackingItemCount += 1
                ElseIf dr(intLoop1)("BaseItemID") = intBaseItemID And dr(intLoop1)("ItemID") = intBaseItemID Then
                    strBaseItemCode = dr(intLoop1)("PartNumber")
                End If
            Next intLoop1

            If intPackingItemCount > 0 Then
                strErrMsg &= "UOM Conversion is not allowed for " & strBaseItemCode & "," & vbCrLf
            End If
        Next intLoop

        If strErrMsg <> "" Then
            strErrMsg = Mid(strErrMsg, 1, strErrMsg.Length - 3) & vbCrLf
        End If

        Return strErrMsg
    End Function

    Private Function AddCollection(ByVal col As Collection, ByVal strKey As String) As Boolean
        Try
            Dim intCount As Integer
            intCount = col.Count

            col.Add(strKey, "_" & strKey)
            If intCount > 0 Then
                Return False
            Else
                Return True
            End If
        Catch ex As Exception
            Return True
        End Try
    End Function

    Private Function IsColItemExists(ByVal col As Collection, ByVal strKey As String) As Boolean
        Try
            Dim obj As Object
            obj = col.Item(strKey)
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function

    Private Function CheckDeliveryDate(ByRef dr() As DataRow, ByVal dteDate As Date) As String
        Dim intLoop As Integer
        Dim strErrMsg As String = ""

        For intLoop = 0 To dr.Length - 1
            If IsDate(dr(intLoop)("DeliveryDate")) Then
                If CDate(dr(intLoop)("DeliveryDate")) < dteDate Then
                    strErrMsg &= "Delivery for " & dr(intLoop)("PartNumber") & " should  be >= " & Format(dteDate, "dd-MMM-yyyy") & " (WO Date)," & vbCrLf
                End If
            Else
                strErrMsg &= "Delivery Date for " & dr(intLoop)("PartNumber") & " should  be a Valid Date," & vbCrLf
            End If
        Next

        If strErrMsg <> "" Then
            strErrMsg = Left(strErrMsg, strErrMsg.Length - 3) & vbCrLf
        End If

        Return strErrMsg
    End Function

    Private Function CheckJobCardDate(ByRef lngWOID As Long, ByVal dteDate As Date) As String
        Dim intLoop As Integer
        Dim strErrMsg As String = ""
        Dim strData As String
        Dim drDate() As DataRow
        Dim ds As DataSet

        strData = dbac.fn_concat("WorkOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, lngWOID, 0)
        ds = dbac.fn_sp_DataSetTblNm("SP_10158_S_JobCardDate", strData, "JOBCARD")
        drDate = ds.Tables("JOBCARD").Select

        For intLoop = 0 To drDate.Length - 1
            If drDate.Length > 0 Then
                If dteDate > drDate(intLoop)("Date") Then
                    strErrMsg &= "Work Order Date Should be <= " & Format(drDate(intLoop)("Date"), "dd-MMM-yyyy") & " (Process Card Date of Batch No : " & drDate(intLoop)("NO") & ")," & vbCrLf
                End If
            End If
        Next intLoop

        If strErrMsg <> "" Then
            strErrMsg = Left(strErrMsg, strErrMsg.Length - 3) & vbCrLf
        End If

        Return strErrMsg
    End Function

    Private Function CheckSODate(ByRef dr() As DataRow, ByVal dteDate As Date) As String
        Dim intLoop As Integer
        Dim strErrMsg As String = ""
        Dim strSOID As String = ""
        Dim strData As String
        Dim drDate() As DataRow
        Dim ds As DataSet

        For intLoop = 0 To dr.Length - 1
            strSOID &= "," & dr(intLoop)("SOID")
        Next

        If strSOID <> "" Then
            strSOID = Mid(strSOID, 2)
            strData = dbac.fn_concat("SaleDetailIDs", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strSOID, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_10157_S_SODate", strData, "SOID")
            drDate = ds.Tables("SOID").Select '("SaleOrderID=" & dr(intLoop)("SOID"))
            For intLoop = 0 To drDate.Length - 1
                If drDate.Length > 0 Then
                    If dteDate < drDate(intLoop)("Date") Then
                        strErrMsg &= "Work Order Date Should be >= " & Format(drDate(intLoop)("Date"), "dd-MMM-yyyy") & " (SO Date of SO.No " & drDate(intLoop)("NO") & ")," & vbCrLf
                    End If
                End If
            Next intLoop
        End If

        If strErrMsg <> "" Then
            strErrMsg = Left(strErrMsg, strErrMsg.Length - 3) & vbCrLf
        End If

        Return strErrMsg
    End Function

    Private Function CheckSOQTY(ByRef dr() As DataRow) As String
        Dim intLoop As Integer
        Dim strErrMsg As String = ""
        Dim strSODetailID As String = ""
        Dim strData As String
        Dim drQty() As DataRow
        Dim ds As DataSet

        For intLoop = 0 To dr.Length - 1
            strSODetailID &= "," & dr(intLoop)("SODetailID")
        Next

        If strSODetailID <> "" Then
            strSODetailID = Mid(strSODetailID, 2)
            strData = dbac.fn_concat("SaleOrderDetailIDs", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strSODetailID, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_10154_S_WorkOrderQty", strData, "SOQty")
            For intLoop = 0 To dr.Length - 1
                drQty = ds.Tables("SOQty").Select("SaleOrderDetailID=" & dr(intLoop)("SODetailID"))
                If drQty.Length > 0 Then
                    If dr(intLoop)("Qty") > drQty(0)("Quantity") Then
                        strErrMsg &= "Qty for " & dr(intLoop)("PartNumber") & " should  be <= " & Val(drQty(0)("Quantity")) & " (SO Qty)," & vbCrLf
                    End If
                End If
            Next intLoop
        End If

        If strErrMsg <> "" Then
            strErrMsg = Left(strErrMsg, strErrMsg.Length - 3) & vbCrLf
        End If

        Return strErrMsg

    End Function

    Private Function CheckJobQTY(ByRef dr() As DataRow, ByVal lngWorkOrderID As Long) As String
        Dim intLoop As Integer
        Dim strErrMsg As String = ""
        'Dim strJobDetailID As String = ""
        Dim strData As String
        Dim ds As DataSet
        Dim strKey As String
        Dim ColItems As New Collection
        Dim decQty As Decimal
        Dim decPackingValue As Decimal

        For intLoop = 0 To dr.Length - 1
            strKey = "_" & dr(intLoop)("BaseItemID")
            decQty = dr(intLoop)("Qty")
            decPackingValue = IIf(dr(intLoop)("PackingValue") Is DBNull.Value, 0, dr(intLoop)("PackingValue"))
            If IsColItemExists(ColItems, strKey) Then
                decQty = decQty * decPackingValue + ColItems.Item(strKey)
                ColItems.Remove(strKey)
                ColItems.Add(decQty, strKey)
            Else
                decQty = decQty * decPackingValue
                ColItems.Add(decQty, strKey)
            End If
        Next intLoop

        strData = dbac.fn_concat("WorkOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngWorkOrderID, 0)
        ds = dbac.fn_sp_DataSetTblNm("SP_10169_S_JobQuantity", strData, "JobQty")
        For intLoop = 0 To ds.Tables("JobQty").Rows.Count - 1
            decQty = 0

            strKey = "_" & ds.Tables("JobQty").Rows(intLoop)("ItemID")
            If IsColItemExists(ColItems, strKey) Then
                decQty = ColItems(strKey)
            End If

            If decQty < ds.Tables("JobQty").Rows(intLoop)("Quantity") Then
                strErrMsg &= "Sum of Qty of the Items Belong to " & ds.Tables("JobQty").Rows(intLoop)("ItemName") & " should  be >= " & ds.Tables("JobQty").Rows(intLoop)("Quantity") & " (Batch Qty)," & vbCrLf
            End If
        Next intLoop

        If strErrMsg <> "" Then
            strErrMsg = Left(strErrMsg, strErrMsg.Length - 3) & vbCrLf
        End If
        Return strErrMsg

    End Function

    'Private Function CheckJobQTY(ByRef dr() As DataRow) As String
    '    Dim intLoop As Integer
    '    Dim strErrMsg As String = ""
    '    Dim strJobDetailID As String = ""
    '    Dim strData As String
    '    Dim drQty() As DataRow
    '    Dim ds As DataSet
    '    Dim strKey As String
    '    Dim ColItems As New Collection
    '    Dim decQty As Decimal

    '    For intLoop = 0 To dr.Length - 1
    '        strJobDetailID &= "," & dr(intLoop)("WODetailID")
    '    Next

    '    For intLoop = 0 To dr.Length - 1
    '        strKey = "_" & dr(intLoop)("BaseItemID")
    '        intBaseItemID = dr(intLoop)("BaseItemID")
    '        If Not IsColItemExists(ColItems, strKey) Then
    '            ColItems.Add(intBaseItemID, strKey)
    '        End If
    '    Next intLoop

    '    If strJobDetailID <> "" Then
    '        strJobDetailID = Mid(strJobDetailID, 2)
    '        strData = dbac.fn_concat("WorkOrderDetailIDs", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strJobDetailID, 0)
    '        ds = dbac.fn_sp_DataSetTblNm("SP_10156_S_JobQty", strData, "JobQty")
    '        For intLoop = 0 To dr.Length - 1
    '            drQty = ds.Tables("JobQty").Select("WorkOrderDetailID=" & dr(intLoop)("WODetailID"))
    '            If drQty.Length > 0 Then
    '                If dr(intLoop)("Qty") < drQty(0)("Quantity") Then
    '                    strErrMsg &= "Qty for " & dr(intLoop)("PartNumber") & " should  be >= " & Val(drQty(0)("Quantity")) & " (Job Qty)," & vbCrLf
    '                End If
    '            End If
    '        Next intLoop
    '    End If

    '    If strErrMsg <> "" Then
    '        strErrMsg = Left(strErrMsg, strErrMsg.Length - 3) & vbCrLf
    '    End If
    '    Return strErrMsg

    'End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Dim strData As String = "", ardata As New ArrayList
        Dim arsql As New ArrayList
        Dim dt As DataTable
        Dim intLoop As Integer
        Dim WOID() As String
        Dim strWOOpt_DelDate As String
        Dim strWODelDate As String = ""
        Dim strCanQtyOR As String = ""
        Dim strArr() As String
        Dim dr() As Data.DataRow
        Dim strErrMsg As String = ""
        Dim strAgainst As String
        Dim strWODate As String
        Dim lngWOID As Long
        Dim strOptWOVsItem As String = ""
        Dim strretval As String
        Dim intWONO As Integer
        Try

            strArr = strparam.Split("^")
            strparam = strArr(0)
            strWOOpt_DelDate = strArr(1)
            strWODelDate = strArr(2)
            strCanQtyOR = strArr(3)
            strOptWOVsItem = strArr(4)
            intWONO = strArr(5)
            Guidid = strArr(6)
            WOID = Split(strparam, "~")
            lngWOID = Val(dbac.fn_StrRetVal(strparam, "WorkOrderID"))
            strWODate = dbac.fn_StrRetVal(strparam, "Date")

            dt = CType(HttpContext.Current.Session("SessWO" & "_" & Guidid), System.Data.DataTable)
            'Dv_base = dbac.fn_UpdateDetail(dt)

            Dim strparamdel As String
            Dim str
            strparamdel = CType(HttpContext.Current.Session("SessWOID" & "_" & Guidid), String)

            If (Not HttpContext.Current.Session("SessWOID" & "_" & Guidid) Is Nothing) Then
                strparamdel = CType(HttpContext.Current.Session("SessWOID" & "_" & Guidid), String)
                If strparamdel.Trim <> "" Then
                    str = strparamdel.Split(",")
                    For intLoop = 0 To UBound(str)
                        strparamdel = dbac.fn_concat("WorkOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, str(intLoop), 0)
                        ardata.Add(strparamdel)
                        arsql.Add("SP_10153_D_WorkOrderDet")
                    Next
                End If
            End If

            strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))
            strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))
            strparam = strparam.Replace("dbdt", DateTime.Now)
            ardata.Add(strparam)
            arsql.Add("SP_10150_IU_WorkOrder")

            strAgainst = dbac.fn_StrRetVal(strparam, "Against")

            If strOptWOVsItem = "ONE" Then
                If dt.Rows.Count > 1 Then
                    strErrMsg &= "Only One Items is allowed for a Work Order."
                End If
            End If

            If strErrMsg <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.WorkOrder, lngWOID, intWONO, 2, strErrMsg)
                Return strErrMsg
            End If

            dr = dt.Select 'dbac.fn_UpdateDetail_Dt_NDX(dt)

            strErrMsg &= CheckUOMConsistance(dr)

            If strErrMsg <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.WorkOrder, lngWOID, intWONO, 2, strErrMsg)
                Return strErrMsg
            End If

            If strAgainst = "2" Then
                If Val(strCanQtyOR) = 0 Then
                    strErrMsg &= CheckSOQTY(dr)
                End If

                strErrMsg &= CheckSODate(dr, strWODate)
            End If

            If strWOOpt_DelDate <> "COMMON" Then
                strErrMsg &= CheckDeliveryDate(dr, strWODate)
            End If

            strErrMsg &= CheckJobQTY(dr, lngWOID)

            strErrMsg &= CheckJobCardDate(lngWOID, strWODate)


            If strErrMsg <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.WorkOrder, lngWOID, intWONO, 2, strErrMsg)
                Return strErrMsg
            End If

            'RamaKrishnan Checking JobQty >=WOQty 28-Jun-2011
            Dim dsJobQty As New DataSet
            Dim strWOID As String = ""
            strWOID = dbac.fn_concat("WorkOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, lngWOID, 0)
            dsJobQty = dbac.fn_sp_DataSet("USP_00051_S_WO_JobQty", strWOID)
            Dim dv_sub As Data.DataView
            Dim dv_base() As DataRow
            dv_base = dbac.fn_UpdateDetail_Dt_DX(dt)

            dv_sub = dsJobQty.Tables(0).DefaultView
            Dim inti As Int16
            For inti = 0 To dv_base.Length - 1
                dv_sub = dsJobQty.Tables(0).DefaultView
                dv_sub.RowFilter = "ItemID=" & dv_base(inti)("ItemId")
                If dv_sub.Count > 0 Then
                    If dv_sub(0)("Job_Quantity") > dv_base(inti)("Qty") Then
                        strErrMsg &= Chr(13) & dv_base(inti)("PartNumber") & " :" & " Qty should be >= " & Math.Round(dv_sub(0)("Job_Quantity"), dv_base(inti)("UomScale")) & "(Job.Qty)"
                    End If
                End If
            Next

            If (strErrMsg.Length > 0) Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.WorkOrder, lngWOID, intWONO, 2, strErrMsg)
                Return strErrMsg
            End If
            'RamaKrishnan Checking JobQty >=WOQty 28-Jun-2011

            For intLoop = 0 To dr.Length - 1
                strData = WOID(0)
                strData &= "~"

                strData &= dbac.fn_concat("WorkOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dr(intLoop)("WODetailId"), 1)
                strData &= dbac.fn_concat("SalesOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dr(intLoop)("SOID"), 1)
                strData &= dbac.fn_concat("SalesOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dr(intLoop)("SODetailId"), 1)
                strData &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dr(intLoop)("CustomerID"), 1)
                strData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dr(intLoop)("ItemId"), 1)
                strData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dr(intLoop)("TransQty"), 1)

                If strWOOpt_DelDate = "COMMON" Then
                    strData &= dbac.fn_concat("DeliveryDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strWODelDate, 1)
                Else
                    strData &= dbac.fn_concat("DeliveryDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dr(intLoop)("DeliveryDate"), 1)
                End If

                strData &= dbac.fn_concat("Trans_UOMID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dr(intLoop)("UOMId"), 1)
                strData &= dbac.fn_concat("Trans_Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(intLoop)("Qty"), 1)
                strData &= dbac.fn_concat("Specification", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dt.Rows(intLoop)("Spec"), 0)

                ardata.Add(strData)
                arsql.Add("SP_10151_IU_WorkOrderDet")

            Next intLoop

            'Commented By KUMARESAN  On 04-Sep-2010

            'strData = dbac.fn_concat("WorkOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngWOID, 0)
            'ardata.Add(strData)
            'arsql.Add("SP_10168_S_WorkOrderSummary")

            'Commented By KUMARESAN  On 04-Sep-2010


            strretval = dbac.fn_sp_Execute(arsql, ardata)
            If strretval <> "-1" And strretval <> "-100" And IsNumeric(strretval) Then
                Dim strTraID As String = dbac.fn_StrRetVal(strparam, "WorkOrderID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.WorkOrder, strTraID, intWONO, 2)
                sb_SessClear()
            End If

            Return strretval

        Catch ex As Exception
            Return strretval
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return ""
    End Function

    <WebMethod(EnableSession:=True)> _
  Public Function fnGetPartNumberList(ByVal searchtext As String, ByVal no As String, ByVal customerid As Integer, ByVal intAgainst As String, ByVal strProperty As String) As String
        Dim strparam As String
        Dim strsplit() As String
        Dim cv As New ConvertDtToStr
        Dim ret As String = ""
        Dim ds As New DataSet

        If intAgainst = 1 Then
            strparam = dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 1)
            strparam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strProperty, 0)
            ds = dbac.fn_sp_DataSetTblNm("sp_10145_S_Items", strparam, "AG")
        Else
            strsplit = no.Split("/")
            strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(0), 1)
            If strsplit.Length > 1 Then
                strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(1), 1)
            Else
                strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
            End If

            strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(customerid = 0, "", customerid), 1)
            strparam &= dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 1)
            strparam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strProperty, 0)
            ds = dbac.fn_sp_DataSetTblNm("sp_10142_S_SalesOrderItems", strparam, "AG")
        End If

        If Not ds Is Nothing Then
            ret = cv.ConvertDtToStr(ds.Tables("AG"), "PartNumber", "ItemID")
        End If

        Return ret
    End Function
    <WebMethod(EnableSession:=True)> _
 Public Function fnGetItemList(ByVal searchtext As String, ByVal no As String, ByVal customerid As Integer, ByVal intAgainst As String, ByVal strProperty As String) As String
        Dim strparam As String
        Dim strsplit() As String
        Dim cv As New ConvertDtToStr
        Dim ret As String = ""
        Dim ds As New DataSet

        If intAgainst = 1 Then
            strparam = dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 1)
            strparam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strProperty, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_00536_S_ITEMSList", strparam, "AG")
        Else
            strsplit = no.Split("/")
            strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(0), 1)
            If strsplit.Length > 1 Then
                strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(1), 1)
            Else
                strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
            End If

            strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(customerid = 0, "", customerid), 1)
            strparam &= dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 1)
            strparam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strProperty, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_00537_S_SALESORDERITEMSLIST", strparam, "AG")
        End If

        If Not ds Is Nothing Then
            ret = cv.ConvertDtToStr(ds.Tables("AG"), "Item", "ItemID")
        End If

        Return ret
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function GetSOItemData(ByVal strParam As String) As String
        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim retstring As String = ""
            Dim strItem As String = ""
            Dim intItemID As Int16 = 0
            Dim intBaseItemID As Int16 = 0
            Dim intCustomerID As Decimal = 0
            Dim intSODetailID As Decimal = 0
            Dim strUOMName As String = ""
            Dim intUOMID As Int16 = 0
            Dim decSOQty As Decimal = 0
            Dim intUOMScale As Int16 = 0
            Dim strBaseUOM As String = ""
            Dim intBaseUOMID As Integer = 0
            Dim decGravity As Decimal = 9
            Dim decTransQty As Decimal = 0
            Dim decPackingValue As Decimal = 0

            ds = dbac.fn_sp_DataSet("SP_10146_S_ItemsSOItemsDet", strParam)

            If Not ds Is Nothing Then
                If (ds.Tables(0).Rows.Count > 0) Then
                    strItem = ds.Tables(0).Rows(0)("Item")
                    intItemID = ds.Tables(0).Rows(0)("itemid")
                    intBaseItemID = ds.Tables(0).Rows(0)("Baseitemid")
                    intCustomerID = ds.Tables(0).Rows(0)("CustomerID")
                    intSODetailID = ds.Tables(0).Rows(0)("SODetailId")

                    strUOMName = ds.Tables(0).Rows(0)("UOM")
                    intUOMID = ds.Tables(0).Rows(0)("UOMID")
                    intUOMScale = ds.Tables(0).Rows(0)("UOMScale")
                    decGravity = Val(ds.Tables(0).Rows(0)("SPGravity") & "")
                    decSOQty = Val(ds.Tables(0).Rows(0)("Qty") & "")

                    strBaseUOM = ds.Tables(0).Rows(0)("BaseUOM")
                    intBaseUOMID = ds.Tables(0).Rows(0)("BaseUOMID")
                    decTransQty = ds.Tables(0).Rows(0)("TransQty")
                    decPackingValue = Val(ds.Tables(0).Rows(0)("PackingValue") & "")
                End If
            End If

            retstring = strItem & "^" & intItemID & "^" & intBaseItemID & "^" & strUOMName & "^" & intUOMID & "^" & intUOMScale & "^" & decGravity & "^" & decSOQty & "^" & intCustomerID & "^" & intSODetailID & "^" & strBaseUOM & "^" & intBaseUOMID & "^" & decTransQty
            Return retstring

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
            Dim intBaseItemID As Int16 = 0
            Dim strUOMName As String = ""
            Dim intUOMID As Int16 = 0
            Dim intUOMScale As Int16 = 0
            Dim decGravity As Decimal
            Dim decSOQty As Decimal = 0
            Dim decPackingValue As Decimal = 0

            'If InStr(UCase(strParam), UCase("SaleOrderID")) > 0 Then
            '    ds = dbac.fn_sp_DataSet("SP_10146_S_ItemsSOItemsDet", strParam)
            'Else
            ds = dbac.fn_sp_DataSet("SP_10144_S_ItemsDet", strParam)
            'End If

            If Not ds Is Nothing Then
                If (ds.Tables(0).Rows.Count > 0) Then
                    strItem = ds.Tables(0).Rows(0)("itemname")
                    intItemID = ds.Tables(0).Rows(0)("itemid")
                    intBaseItemID = ds.Tables(0).Rows(0)("Baseitemid")

                    strUOMName = ds.Tables(0).Rows(0)("UOM")
                    intUOMID = ds.Tables(0).Rows(0)("UOMID")
                    intUOMScale = ds.Tables(0).Rows(0)("UOMScale")
                    decGravity = Val(ds.Tables(0).Rows(0)("Gravity") & "")
                    decSOQty = Val(ds.Tables(0).Rows(0)("Quantity") & "")
                    decPackingValue = Val(ds.Tables(0).Rows(0)("PackingValue") & "")
                End If
            End If

            retstring = strItem & "^" & intItemID & "^" & intBaseItemID & "^" & strUOMName & "^" & intUOMID & "^" & intUOMScale & "^" & decGravity & "^" & decSOQty & "^" & decPackingValue
            Return retstring

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
End Class