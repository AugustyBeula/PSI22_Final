Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class SpareIssuesService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    'Dim dbac As New DBAccess.DBAccess()
    Dim dbac As New ClsDBAccess.ClsDBAccess
    Dim strerrmsg As String
    Dim ds As New DataSet
    Dim jobid
    Dim lngSearchList As New SearchList
    Dim Guidid As String = ""
    'Dim hidjobdate As Date
    'Dim jobdet
    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Try
            Dim strretval As String = ""

            If strparam = "" Then
                Return ""
            End If
            Dim qtysplit() As String = strparam.Split("^")
            strparam = qtysplit(0)
            Guidid = qtysplit(1)

            Dim dt As System.Data.DataTable
            Dim STRDATA As String, ardata As New ArrayList
            Dim arsql As New ArrayList

            If (Not HttpContext.Current.Session("SessSpareIss" & "_" & Guidid) Is Nothing) Then
                Dim i, j As Integer
                Dim totalqty As Decimal = 0
                Dim totalamt As Decimal = 0
                Dim stock

                Dim SOID = Split(strparam, "~")
                STRDATA = SOID(7)
                stock = Split(STRDATA, "$")



                dt = CType(HttpContext.Current.Session("SessSpareIss" & "_" & Guidid), System.Data.DataTable)
                For j = 0 To dt.Rows.Count - 1
                    totalqty += dt.Rows(j)("Qty")
                Next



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

                Dim strVoucherID As String = dbac.fn_StrRetVal(strparam, "SparesIssueID")
                Dim strStockPointId As String = dbac.fn_StrRetVal(strparam, "StockPointID")
                Dim strDate As String = dbac.fn_StrRetVal(strparam, "Date")

                'Govind 03-Jan-2011
                If HttpContext.Current.Session("IsOnlineSales") = 1 Then
                    Dim strRtn As String = fnCheckStock_WithOLSOPendingQty(dbac.fn_LocalDt(HttpContext.Current.Session("offset")), strVoucherID)
                    If strRtn <> "" Then
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SPAREISSUES, "", "", 1, strRtn)
                        Return strRtn
                    End If
                End If

                Dim ChkResult As String = CheckQtyBeforeInsertUpdate(strVoucherID, strStockPointId, strDate)
                If ChkResult <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SPAREISSUES, "", "", 1, ChkResult)
                    Return ChkResult
                End If



                strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))
                strparam = strparam.Replace("totalqty", totalqty)
                strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))
                strparam = strparam.Replace("CDATE", dbac.fn_LocalDtTime(Session("offset")))
                ardata.Add(strparam)
                arsql.Add("SP_00894_IU_SpareIssues")

                If totalqty <= 0 Then
                    strretval = "Caution: It seems you have double clicked, here after kindly click once."
                End If
                If strretval <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SPAREISSUES, "", "", 1, strretval)
                    Return strretval
                End If

                ' Dim i As Int16
                Dim Dv As New Data.DataView
                '  Dv = dbac.fn_UpdateDetail(dt)
                '  Dv.RowFilter = "ICURRENT_AMD<>'D'"

                For i = 0 To dt.Rows.Count - 1
                    STRDATA = dbac.fn_concat("SparesIssueID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                    STRDATA &= dbac.fn_concat("SparesIssueDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                    STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("ItemId"), 1)
                    STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("Qty"), 0)
                    ardata.Add(STRDATA)
                    arsql.Add("SP_00895_IU_SpareIssuesDet")
                Next
            End If

            strretval = dbac.fn_InsMasDet_RetAutos(arsql, ardata)
            '   If (strretval.Trim = "1") Then
            '            sb_SessClear()
            '           End If
            If strretval.IndexOf(":") >= 1 Then
                Dim strTraIDNOSplit() As String = strretval.Split(":")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.SPAREISSUES, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
                sb_SessClear()
            End If
            Return strretval

        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Guidid = strparam
        Dim dt As System.Data.DataTable
        dt = CType(HttpContext.Current.Session("SessSpareIss" & "_" & Guidid), System.Data.DataTable)
        dt.Rows.Clear()
        dt.AcceptChanges()
        HttpContext.Current.Session("SessSpareIss" & "_" & Guidid) = dt
        Return "1"
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        '
        Dim strReturn As String
        Dim strTraNo() As String = strparam.Split("^")
        strparam = strTraNo(0)
        Guidid = strTraNo(2)
        Try
            strReturn = (dbac.fn_sp_Execute("SP_00897_D_SparesIssue", strparam))
            If strReturn <> "-1" And strReturn = "1" Then
                Dim strTraID As String = dbac.fn_StrRetVal(strparam, "SparesIssueID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.SPAREISSUES, strTraID, strTraNo(1), 3)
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
            If strparam = "" Then
                Return ""

            End If

            Dim strTraNo() As String = strparam.Split("^")
            strparam = strTraNo(0)
            Guidid = strTraNo(2)
            Dim dt As System.Data.DataTable
            Dim STRDATA As String, ardata As New ArrayList
            Dim arsql As New ArrayList
            Dim jobb
            Dim strparam1
            Dim spissid, spareid

            Dim strretval As String = ""
            Dim j, i As Integer
            Dim totalqty As Double = 0
            Dim totalamt As Double = 0
            Dim ds As New DataSet
            Dim stock
            Dim SIID = Split(strparam, "~")
            STRDATA = SIID(7)
            stock = Split(STRDATA, "$")
            jobb = SIID(8)
            jobid = Split(jobb, "$")

            spissid = SIID(0)
            spareid = Split(spissid, "$")



            dt = CType(HttpContext.Current.Session("SessSpareIss" & "_" & Guidid), System.Data.DataTable)
            For j = 0 To dt.Rows.Count - 1
                totalqty += dt.Rows(j)("Qty")

            Next
            '  Dim POID = Split(strparam, "~")
            Dim strSIID() As String = Split(SIID(0), "$")
            Dim strVoucherID As String = dbac.fn_StrRetVal(strparam, "SparesIssueID")
            Dim strStockPointId As String = dbac.fn_StrRetVal(strparam, "StockPointID")
            Dim strDate As String = dbac.fn_StrRetVal(strparam, "Date")
            Dim ChkResult As String = CheckQtyBeforeInsertUpdate(strVoucherID, strStockPointId, strDate)
            If ChkResult <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SPAREISSUES, strVoucherID, strTraNo(1), 2, ChkResult)
                Return ChkResult
            End If

            'spare Issue Qty < = Spare Return Qty


            Dim strerrmsg As String = ""
            'Dim dv_sub As Data.DataView
            'Dim dv_base() As DataRow
            'dv_base = dbac.fn_UpdateDetail_Dt(dt)

            'Nathan 30-Mar-2009 

            ''Dim IntItemcount As Int16 = 0
            ''For i = 0 To dt.Rows.Count - 1
            ''    strparam1 = dbac.fn_concat("JobId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, jobid(2), 1)
            ''    strparam1 &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("ItemId"), 1)
            ''    strparam1 &= dbac.fn_concat("CurrentSparesIssueID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, spareid(2), 0)
            ''    ' ds = dbac.fn_sp_DataSet("SP_00890_s_ChkQty", strparam1)
            ''    ardata.Add(strparam1)
            ''    arsql.Add("SP_00892_s_ChkQty")
            ''Next
            ''ds = dbac.fn_sp_DataSet(arsql, ardata)
            ''For i = 0 To dt.Rows.Count - 1
            ''    If (Not ds Is Nothing) Then
            ''        If (ds.Tables(i).Rows.Count > 0) Then
            ''            'dv_sub = ds.Tables(0).DefaultView
            ''            'dv_sub.RowFilter = "ItemID=" & dv_base(i)("ItemId")
            ''            'If dv_sub.Count > 0 Then
            ''            If CDbl(ds.Tables(i).Rows(0)("RetQty")) > CDbl(dt.Rows(i)("Qty")) Then
            ''                'strerrmsg &= "Qty for " & dt.Rows(i)("Item") & " should  be >= " & ds.Tables(i).Rows(0)("RetQty") & Chr(13)
            ''                strerrmsg &= Chr(13) & dt.Rows(i)("PartNumber") & " : " & "Qty should be >= " & ds.Tables(i).Rows(0)("RetQty")
            ''                IntItemcount = IntItemcount + 1
            ''                'Return strerrmsg
            ''                'Return "1"
            ''            End If
            ''            '  End If
            ''        End If
            ''    End If
            ''Next
            ' ''spare Issue Qty < = Spare Return Qty
            ''If (strerrmsg.Trim.Length > 0) Then
            ''    strerrmsg = strerrmsg & " (Returned Qty) "
            ''    Return strerrmsg
            ''End If
            ' ''Check Quantity 
            'Nathan 30-Mar-2009 


            'STRDATA = POID(0)
            'STRDATA &= "~"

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

            Dim strparamdel As String
            Dim str
            strparamdel = CType(HttpContext.Current.Session("SessSpareIssID" & "_" & Guidid), String)

            If (Not HttpContext.Current.Session("SessSpareIssID" & "_" & Guidid) Is Nothing) Then
                strparamdel = CType(HttpContext.Current.Session("SessSpareIssID" & "_" & Guidid), String)
                If strparamdel.Trim <> "" Then
                    str = strparamdel.Split(",")
                    For i = 0 To UBound(str)
                        strparamdel = dbac.fn_concat("SparesIssueDetailId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, str(i), 0)
                        ardata.Add(strparamdel)
                        arsql.Add("SP_00896_D_SpareIssues")
                    Next
                End If
            End If

            'updatedelete

            'Dim POID = Split(strparam, "~")
            'STRDATA = POID(0)
            'STRDATA &= "~"


            strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))
            strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))
            strparam = strparam.Replace("CDATE", dbac.fn_LocalDtTime(Session("offset")))
            strparam = strparam.Replace("totalqty", totalqty)


            ardata.Add(strparam)
            arsql.Add("SP_00894_IU_SpareIssues")


            ''Dim Dv As New Data.DataView
            ''Dv = dt.DefaultView



            For i = 0 To dt.Rows.Count - 1
                STRDATA = SIID(0)
                STRDATA &= "~"
                STRDATA &= dbac.fn_concat("SparesIssueDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(i)("SIssDetailID"), 1)
                STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("ItemId"), 1)
                STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("Qty"), 0)
                ardata.Add(STRDATA)
                arsql.Add("SP_00895_IU_SpareIssuesDet")
            Next

            'dt.Rows.Clear()
            'sb_SessClear()

            If totalqty <= 0 Then
                strretval = "Caution: It seems you have double clicked, here after kindly click once."
            End If
            If strretval <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SPAREISSUES, strVoucherID, strTraNo(1), 2, strretval)
                Return strretval
            End If

            Dim strJoID As String = dbac.fn_StrRetVal(strparam, "JobID")

            'Govind 03-Jan-2011
            If HttpContext.Current.Session("IsOnlineSales") = 1 And Val(strVoucherID) Then
                Dim strRtn As String = fnCheckStock_WithOLSOPendingQty(dbac.fn_LocalDt(HttpContext.Current.Session("offset")), strVoucherID)
                If strRtn <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SPAREISSUES, strVoucherID, strTraNo(1), 2, strRtn)
                    Return strRtn
                End If
            End If

            Dim strVEStockChecking As String = fnCheckVEStockChecking(strVoucherID, strJoID)

            If strVEStockChecking <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SPAREISSUES, strVoucherID, strTraNo(1), 2, strVEStockChecking)
                Return strVEStockChecking
            End If

           

            strretval = dbac.fn_sp_Execute(arsql, ardata)
            If strretval.Contains("Already Exists") Then
                Return strretval
            End If
            If (strretval <> "-1" Or strretval <> "-100") And strretval = "1" Then
                Dim strTraID As String = dbac.fn_StrRetVal(strparam, "SparesIssueID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.SPAREISSUES, strTraID, strTraNo(1), 2)
                sb_SessClear()
            End If
            Return strretval
        Catch ex As Exception
            If ex.Message.Contains("Already Exists") Then
                Return ex.Message
            End If
            Return "-1"
        End Try
    End Function
    Function fnCheckVEStockChecking(ByVal strVoucherID As String, ByVal strJobID As String) As String
        Try
            Dim arSQL As New ArrayList
            Dim arData As New ArrayList
            Dim arTBNm As New ArrayList
            Dim dt As DataTable
            Dim strError As String = ""
            Dim dsISSRet As New DataSet
            Dim strData As String = ""
            Dim intIndex As Integer
            Dim intTblName As Integer = 100
            dt = CType(HttpContext.Current.Session("SessSpareIss" & "_" & Guidid), System.Data.DataTable)
            Dim dvaq() As DataRow
            dvaq = dbac.fn_UpdateDetail_Dt_DX(dt)
            For intIndex = 0 To dvaq.Length - 1
                strData = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strJobID, 1)
                strData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvaq(intIndex)("ItemId"), 1)
                strData &= dbac.fn_concat("SparesIssuesID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 0)
                arSQL.Add("SP_10264_S_SpareIssuQty")
                arData.Add(strData)
                arTBNm.Add("ISSRet" & CStr(intIndex + intTblName))
            Next

            dsISSRet = dbac.fn_sp_DataSetTblNm(arSQL, arData, arTBNm)

            For intIndex = 0 To dvaq.Length - 1
                If dvaq(intIndex)("SIssDetailID") <> 0 Then
                    If CDbl(dvaq(intIndex)("Qty")) < CDbl(dsISSRet.Tables("ISSRet" & CStr(intIndex + intTblName) & CStr(1)).Rows(0)("RetQty")) Then
                        If CDbl(dvaq(intIndex)("Qty")) < Math.Abs((CDbl(dsISSRet.Tables("ISSRet" & CStr(intIndex + intTblName)).Rows(0)("IssuQty")) - CDbl(dsISSRet.Tables("ISSRet" & CStr(intIndex + intTblName) & CStr(1)).Rows(0)("RetQty")))) Then
                            strError &= dvaq(intIndex)("PartNumber") & " - Should be >= " & Math.Abs(CDbl(dsISSRet.Tables("ISSRet" & CStr(intIndex + intTblName)).Rows(0)("IssuQty")) - CDbl(dsISSRet.Tables("ISSRet" & CStr(intIndex + intTblName) & CStr(1)).Rows(0)("RetQty"))) & Chr(13)
                        End If
                    End If
                End If
            Next

            Return strError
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
            HttpContext.Current.Session("SessSpareIssID" & "_" & Guidid) = Nothing
            'HttpContext.Current.Session("SpareIssueflag") = Nothing
            If Not (Session("SessSpareIss" & "_" & Guidid) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessSpareIss" & "_" & Guidid), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessSpareIss" & "_" & Guidid) = dt
            End If
        Catch ex As Exception
            Return
        End Try
    End Sub
    Private Function CheckQtyBeforeInsertUpdate(ByVal strVoucherID As String, ByVal strStockPointID As String, ByVal strDate As String) As String
        Try
            Dim dt As New DataTable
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

            dt = CType(HttpContext.Current.Session("SessSpareIss" & "_" & Guidid), System.Data.DataTable)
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
                strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.SPAREISSUES, 0)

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
                strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.SPAREISSUES, 0)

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
                                    strMessage &= Dvaq(intCnt)("PartNumber") & " - Should be < =" & ds.Tables("stockWithOut" & CStr(intCnt)).Rows(0)("Stock") & "(Current Stock)" & Chr(13)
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
                            If (ds.Tables("stockWithOut" & CStr(intCnt)).Rows.Count > 0) Then
                                strMessage &= Dvaq(intCnt)("PartNumber") & " - No Stock Available as on " & strDate & "(Overall Stock = " & ds.Tables("stockWithOut" & CStr(intCnt)).Rows(0)("Stock") & ")" & Chr(13)
                            Else
                                strMessage &= Dvaq(intCnt)("PartNumber") & " - No Stock Available as on " & strDate & "(Overall Stock = " & 0 & ")" & Chr(13)
                            End If

                        End If
                    Next


                    If strMessage <> "" Then
                        Return strMessage
                    End If

                End If
            End If
        Catch ex As Exception

        End Try
    End Function
    '    Try

    '        ' Stock Checking
    '        Dim strMessage As String = ""
    '        Dim ds As New System.Data.DataSet
    '        Dim astrData As New ArrayList
    '        Dim astrSql As New ArrayList
    '        Dim astrNme As New ArrayList
    '        Dim strparam As String = ""
    '        Dim strdata As String
    '        Dim dt As New DataTable
    '        Dim msg As Boolean
    '        dt = CType(HttpContext.Current.Session("SessSpareIss"), System.Data.DataTable)

    '        Dim Dvaq() As Data.DataRow
    '        Dim intCnt As Integer
    '        Dvaq = dbac.fn_UpdateDetail_Dt_X(dt)

    '        astrSql.Clear()
    '        astrData.Clear()
    '        astrNme.Clear()
    '        For intCnt = 0 To Dvaq.Length - 1
    '            strdata = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
    '            strdata &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strstockpoint, 1)
    '            strdata &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
    '            strdata &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
    '            strdata &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
    '            strdata &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intCnt)("ItemId"), 1)
    '            strdata &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strSIID, 1)
    '            strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.SPAREISSUES, 0)

    '            astrData.Add(strdata)
    '            astrSql.Add("sp_00841_S_Stock")
    '            astrNme.Add("stock" & CStr(intCnt))

    '        Next
    '        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

    '        If Not ds Is Nothing Then
    '            strMessage = ""
    '            For intCnt = 0 To Dvaq.Length - 1
    '                If ds.Tables("stock" & CStr(intCnt)).Rows.Count > 0 Then
    '                    If Dvaq(intCnt)("Qty") > ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock") Then
    '                        ' strMessage &= "Spare Issue Qty for " & Dvaq(intCnt)("PartNumber") & " should be < " & Dvaq(intCnt)("Qty") & "  Current Stock ->  " & ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock") & Chr(13)
    '                        strMessage &= Chr(13) & Dvaq(intCnt)("PartNumber") & " :" & " Qty should be <= " & ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock")
    '                        msg = True
    '                    End If
    '                Else
    '                    strMessage &= Chr(13) & Dvaq(intCnt)("PartNumber") & " :" & " Stock Not Available "
    '                    msg = False
    '                End If
    '            Next
    '            If (strMessage.Trim <> "") Then
    '                If msg = True Then
    '                    Return strMessage & " (Current Stock)"
    '                ElseIf msg = False Then
    '                    Return strMessage
    '                End If
    '            End If
    '        End If
    '        ' Stock Checking
    '        astrSql.Clear()
    '        astrData.Clear()
    '        astrNme.Clear()

    '        ' Quantity Received Checking
    '        'If strSOBID <> "0" Then
    '        '    strdata = dbac.fn_concat("StockOutBID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strSOBID, 0)
    '        '    astrData.Add(strdata)
    '        '    astrSql.Add("sp_00861_S_SOBranchQty")
    '        '    astrNme.Add("QtyRec")

    '        '    ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
    '        '    If Not ds Is Nothing Then
    '        '        For intCnt = 0 To Dvaq.Length - 1
    '        '            If ds.Tables("QtyRec").Rows.Count > 0 Then
    '        '                If Dvaq(intCnt)("Qty") < ds.Tables("QtyRec").Rows(intCnt)("Quantity_Received") Then
    '        '                    strMessage &= " Stock OUT Branch Qty for PartNumber" & Dvaq(intCnt)("PartNumber") & " should be >" & ds.Tables("QtyRec").Rows(intCnt)("Quantity_Received") & Chr(13)
    '        '                End If
    '        '            End If
    '        '        Next
    '        '        Return strMessage
    '        '    End If
    '        'End If
    '        ' Quantity Received Checking
    '        '  shanthi 12-jan-2009 Date Checking Voucher Date > = PO Date

    '        ''Dim arsqldate As New ArrayList
    '        ''Dim arstrdate As New ArrayList
    '        ''Dvaq = dbac.fn_UpdateDetail_Dt_X(dt)
    '        ''For intCnt = 0 To Dvaq.Length - 1
    '        ''    ds = Nothing
    '        ''    strdata = dbac.fn_concat("POID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intCnt)("POId"), 0)
    '        ''    arstrdate.Add(strdata)
    '        ''    arsqldate.Add("sp_00370_S_PODate")
    '        ''Next
    '        ''ds = dbac.fn_sp_DataSet(arsqldate, arstrdate)
    '        ''For intCnt = 0 To Dvaq.Length - 1
    '        ''    If hiddate < CDate(ds.Tables(CStr(intCnt)).Rows(0)("PODate")) Then
    '        ''        strMessage &= CStr(Dvaq(intCnt)("PONO")) & "/" & Format(CDate(CStr(ds.Tables(CStr(intCnt)).Rows(0)("PODate"))), "dd-MMM-yyyy") & ","
    '        ''    End If
    '        ''Next
    '        ''If (strMessage.Length > 0) Then
    '        ''    Return "Voucher Date Should be > = PO Date (PO :  " & Left(strMessage, strMessage.Length - 1) & " )"
    '        ''End If


    '        '   shanthi 12-jan-2009 Date Checking Voucher Date > = PO Date


    '        Return strMessage

    '    Catch ex As Exception
    '        Return ex.Message
    '    End Try
    'End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fn_GetItemData(ByVal strparam As String) As String
        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim retstring As String = ""
            Dim strItem As String = ""

            ds = dbac.fn_sp_DataSetTblNm("sp_00894_S_ItemsDet", strparam, "ItD")

            Dim struom As String
            Dim intuomid, intItemid As Integer
            Dim dblUOMScale As Double
            Dim intqty As Integer
            Dim Rate As Double = 0


            If Not ds Is Nothing Then
                If (ds.Tables("itd").Rows.Count > 0) Then
                    strItem = RepNull(ds.Tables("itd").Rows(0)("itemname"))
                    intItemid = RepNull(ds.Tables("itd").Rows(0)("itemid"))
                    intqty = 0
                    struom = RepNull(ds.Tables("itd").Rows(0)("UOMName"))
                    intuomid = RepNull(ds.Tables("itd").Rows(0)("UOMId"))
                    dblUOMScale = RepNull(ds.Tables("itd").Rows(0)("uomscale"))

                End If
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
    <WebMethod(EnableSession:=True)> _
        Public Function GetJobNo(ByVal searchtest As String) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            Dim strparam As String
            strparam = dbac.fn_concat("JobNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
            strparam &= dbac.fn_concat("JobYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("Finyear"), 1)
            strparam &= dbac.fn_concat("Jobbranchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 0)
            astrData.Add(strparam)
            astrSql.Add("sp_00899_s_FindJobNo")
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

        dt = CType(HttpContext.Current.Session("SessSpareIss" & "_" & Guidid), DataTable)
        drRow = dbac.fn_UpdateDetail_Dt_DX(dt)
        If drRow.Length > 0 Then
            For intI As Integer = 0 To drRow.Length - 1
                strParams = dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strAsOnDate, 1)
                strParams &= dbac.fn_concat("FYear ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
                strParams &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drRow(intI)("ItemID"), 1)
                strParams &= dbac.fn_concat("skipROL", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1) 'skipROL = 1 -->Not To consider Re OrderLevel
                strParams &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                strParams &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.SPAREISSUES, 0)

                arData.Add(strParams)
                arSQL.Add("SP_OL_00002_S_CheckStockAvail")
                arTblNm.Add("Stock" & CStr(intI))
            Next
            dsStock = dbac.fn_sp_DataSetTblNm(arSQL, arData, arTblNm)

            If Not dsStock Is Nothing Then
                For intLoop As Integer = 0 To drRow.Length - 1
                    If dsStock.Tables("Stock" & CStr(intLoop)).Rows.Count > 0 Then
                        If Val(drRow(intLoop)("Qty")) > dsStock.Tables("Stock" & CStr(intLoop)).Rows(0)("Stock") Then
                            strErrMsg &= "PartNumber - " & drRow(intLoop)("PartNumber") & " already referred in Online Sales, So Check your current branch stock " & Chr(13)
                        End If
                    Else
                        strErrMsg &= "No Stock Available \n"
                    End If
                Next
            End If
        End If
        Return strErrMsg
    End Function
End Class
