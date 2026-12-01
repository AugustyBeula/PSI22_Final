Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class StockRequestService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    'Dim dbac As New DBAccess.DBAccess()
    Dim dbac As New ClsDBAccess.ClsDBAccess
    Dim ds As New DataSet
    Dim strError As String = ""
    Dim lngSearchList As New SearchList
    Dim Guidid As String = ""
    <WebMethod(EnableSession:=True)> _
    Public Function GetItem(ByVal strparam As String) As String
        Try
            Dim ds As DataSet
            Dim strItem As String = ""
            Dim intItemID As Int16 = 0
            Dim intUOMID As Int16 = 0
            Dim strUOM As String = ""
            Dim intUOMScale As Int16 = 0
            Dim retstr As String = ""
            ds = dbac.fn_sp_DataSet("SP_10912_S_ItemDetails", strparam)
            If Not ds Is Nothing Then
                If ds.Tables(0).Rows.Count > 0 Then
                    strItem = ds.Tables(0).Rows(0)("itemname")
                    intItemID = ds.Tables(0).Rows(0)("itemid")
                    intUOMID = ds.Tables(0).Rows(0)("UOMID")
                    strUOM = ds.Tables(0).Rows(0)("uomname")
                    intUOMScale = ds.Tables(0).Rows(0)("UOMScale")
                End If
            End If
            retstr = strItem & "^" & intItemID & "^" & intUOMID & "^" & strUOM & "^" & intUOMScale
            Return retstr
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fn_GetPartNumberList(ByVal searchtest As String) As String
        Try
            Dim ds As Data.DataSet
            Dim strData As New ArrayList
            Dim strSql As New ArrayList
            Dim strTblNm As New ArrayList
            Dim cv As New ConvertDtToStr, ret As String
            strData.Add(dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
            strSql.Add("SP_ItemSearch")
            strTblNm.Add("AG")
            ds = dbac.fn_sp_DataSetTblNm(strSql, strData, strTblNm)
            If Not ds Is Nothing Then
                ret = cv.ConvertDtToStr(ds.Tables("AG"), "PartNumber", "itemid")
            End If
            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Dim dt As System.Data.DataTable
        Dim STRDATA As String
        Dim ardata As New ArrayList
        Dim arsql As New ArrayList
        Dim strretval As String = ""
        Try
            Dim totalqty As Double = 0
            Dim qtysplit() As String = strparam.Split("^")
            strparam = qtysplit(0)
            Guidid = qtysplit(1)
            dt = CType(HttpContext.Current.Session("SessStockRequest" & "_" & Guidid), System.Data.DataTable)
            For inti As Integer = 0 To dt.Rows.Count - 1
                totalqty += CType(dt.Rows(inti)("Qty"), Double)
            Next
            'strparam = dbac.fn_StrReplace(strparam, "BranchID", HttpContext.Current.Session("BranchID"))
            'strparam = dbac.fn_StrReplace(strparam, "TotalQuantity", totalqty)
            'strparam = dbac.fn_StrReplace(strparam, "UpdatedOn", dbac.fn_LocalDt(Session("offset")))
            'strparam = dbac.fn_StrReplace(strparam, "Updated_ExecutiveID", HttpContext.Current.Session("empid"))
            strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))
            strparam = strparam.Replace("totqty", totalqty)
            strparam = strparam.Replace("dbdt", dbac.fn_LocalDt(Session("offset")))
            strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))
            ardata.Add(strparam)
            arsql.Add("SP_10908_IU_tmStockRequests")

            For intj As Integer = 0 To dt.Rows.Count - 1
                STRDATA = dbac.fn_concat("StockRequestDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(intj)("SRDetailId"), 1)
                STRDATA &= dbac.fn_concat("StockRequestID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(intj)("itemid"), 1)
                STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(intj)("Qty"), 0)
                ardata.Add(STRDATA)
                arsql.Add("SP_10909_IU_txStockRequests")
            Next
            strretval = dbac.fn_InsMasDet_RetAutos(arsql, ardata)

            If strretval <> "-1" And strretval <> "-100" Then
                Dim strretvalSplit() As String = strretval.Split(":")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.StockRequest, strretvalSplit(0), strretvalSplit(1), 1)
            End If

            If strretval <> "-1" And strretval <> "-100" Then
                Return strretval
            End If

           
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Try
            Guidid = strparam
            Dim dt As System.Data.DataTable
            dt = CType(HttpContext.Current.Session("SessStockRequest" & "_" & Guidid), System.Data.DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            HttpContext.Current.Session("SessStockRequest" & "_" & Guidid) = dt
            Return "1"
        Catch ex As Exception
            Return "-1"
        End Try

    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Try
            Dim strretval As String = ""
            Dim strTraNo() As String = strparam.Split("^")
            strparam = strTraNo(0)
            Dim intVoucherID As String = dbac.fn_StrRetVal(strparam, "StockRequestID")
            strretval = (dbac.fn_sp_Execute("SP_10913_D_StockRequest", strparam))

            If strretval <> "-1" And strretval <> "-100" Then
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.StockRequest, intVoucherID, strTraNo(1), 3)
            End If
            If strretval <> "-1" And strretval <> "-100" Then
                sb_SessClear()
                Return strretval
            End If
        Catch ex As Exception
            Return "-1"
        End Try
        Return ""
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Dim dt As DataTable
        Dim ds As DataSet
        Dim STRDATA As String
        Dim ardata As New ArrayList
        Dim arsql As New ArrayList
        Dim strretval As String = ""
        Dim totalqty As Double = 0
        Dim strTraNo() As String = strparam.Split("^")
        strparam = strTraNo(0)
        Guidid = strTraNo(2)
        Try
            dt = CType(HttpContext.Current.Session("SessStockRequest" & "_" & Guidid), DataTable)
            Dim POID = strparam.Split("~")
            STRDATA = POID(0)
            STRDATA = "~"
            Dim intVoucherID As String = dbac.fn_StrRetVal(strparam, "StockRequestID")

            '//*******Selvakumar 31-Mar-2011
            ds = dbac.fn_sp_DataSet("SP_10919_S_SRItem_DelQty", POID(0))
            Dim strerrmsg As String = ""
            Dim dv_sub As Data.DataView
            Dim dv_base() As DataRow
            dv_base = dbac.fn_UpdateDetail_Dt(dt)

            dv_sub = ds.Tables(0).DefaultView
            For inti As Integer = 0 To dv_base.Length - 1
                dv_sub = ds.Tables(0).DefaultView
                dv_sub.RowFilter = "ItemID=" & dv_base(inti)("ItemId")
                If dv_sub.Count > 0 Then
                    If dv_sub(0)("Quantity_Delivered") > dv_base(inti)("Qty") Then
                        strerrmsg &= Chr(13) & dv_base(inti)("PartNumber") & " :" & " Qty should be >= " & Math.Round(dv_sub(0)("Quantity_Delivered"), dv_base(inti)("UomScale"))
                    End If
                End If
            Next

            If (strerrmsg.Length > 0) Then
                strError = strerrmsg & " (T.Inw.Qty)"
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.StockRequest, intVoucherID, strTraNo(1), 2, strError)
                Return strError
            End If
            '//*******Selvakumar 31-Mar-2011

            'UpdateDelete
            Dim SRDeleteItemID As String
            Dim strparamDel As String
            Dim str As String()
            SRDeleteItemID = CType(HttpContext.Current.Session("SessStockRequestID" & "_" & Guidid), String)

            If Not HttpContext.Current.Session("SessStockRequestID" & "_" & Guidid) Is Nothing Then
                SRDeleteItemID = CType(HttpContext.Current.Session("SessStockRequestID" & "_" & Guidid), String)
                If SRDeleteItemID.Trim <> "" Then
                    str = SRDeleteItemID.Split(",")
                    For inti As Integer = 0 To UBound(str)
                        strparamDel = dbac.fn_concat("StockRequestDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, str(inti), 0)
                        ardata.Add(strparamDel)
                        arsql.Add("SP_10911_D_ItemStockRequest")
                    Next
                End If
            End If

            dt = CType(HttpContext.Current.Session("SessStockRequest" & "_" & Guidid), DataTable)
            For intj As Integer = 0 To dt.Rows.Count - 1
                totalqty += CType(dt.Rows(intj)("Qty"), Double)
            Next
            strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))
            strparam = strparam.Replace("totqty", totalqty)
            strparam = strparam.Replace("dbdt", dbac.fn_LocalDt(Session("offset")))
            strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))

            ardata.Add(strparam)
            arsql.Add("SP_10908_IU_tmStockRequests")

            Dim Dv() As DataRow
            Dv = dbac.fn_UpdateDetail_Dt_NDX(dt)

            For intk As Integer = 0 To Dv.Length - 1
                STRDATA = dbac.fn_concat("StockRequestDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(intk)("SRDetailId"), 1)
                STRDATA &= POID(0)
                STRDATA &= "~"
                STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(intk)("itemid"), 1)
                STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(intk)("Qty"), 0)
                ardata.Add(STRDATA)
                arsql.Add("SP_10909_IU_txStockRequests")
            Next
            strretval = dbac.fn_sp_Execute(arsql, ardata)
            If strretval.Contains("Already Exists") Then
                Return strretval
            End If

            If strretval <> "-1" And strretval <> "-100" Then
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.StockRequest, intVoucherID, strTraNo(1), 2)
            End If

            If strretval <> "-1" And strretval <> "-100" Then
                sb_SessClear()
                Return strretval
            End If
        Catch ex As Exception
            If ex.Message.Contains("Already Exists") Then
                Return ex.Message
            End If
            Return "-1"
        End Try
        Return ""
    End Function
    Sub sb_SessClear()
        Try
            'HttpContext.Current.Session("SalesRequestflag") = Nothing
            HttpContext.Current.Session("SessStockRequestID" & "_" & Guidid) = Nothing
            If Not HttpContext.Current.Session("SessStockRequest" & "_" & Guidid) Is Nothing Then
                Dim dt As DataTable
                dt = CType(HttpContext.Current.Session("SessStockRequest" & "_" & Guidid), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                HttpContext.Current.Session("SessStockRequest" & "_" & Guidid) = dt
            End If
        Catch ex As Exception
            Return
        End Try
    End Sub
    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return ""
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
End Class
