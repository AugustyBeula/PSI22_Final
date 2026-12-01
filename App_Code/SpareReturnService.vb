Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class SpareReturnService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    'Dim dbac As New DBAccess.DBAccess()
    Dim dbac As New ClsDBAccess.ClsDBAccess

    Dim strerrmsg As String
    Dim ds As New DataSet
    Dim jobid, jobb
    Dim lngSearchList As New SearchList
    Dim Guidid As String = ""

    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Try
            If strparam = "" Then
                Return ""
            End If


            Dim dt As System.Data.DataTable
            Dim STRDATA As String, ardata As New ArrayList
            Dim ardata1 As New ArrayList
            Dim arsql As New ArrayList
            Dim arsql1 As New ArrayList
            Dim strparam1 As String
            Dim Spareturn, Spareturnid
            Dim IntItemcount As Int16 = 0

            Dim totalqty As Decimal = 0
            Dim totalamt As Decimal = 0
            Dim qtysplit() As String = strparam.Split("^")
            strparam = qtysplit(0)
            Guidid = qtysplit(1)
            If (Not HttpContext.Current.Session("SessSpareRtn" & "_" & Guidid) Is Nothing) Then
                Dim i, j As Integer

                Dim stock

                Dim SOID = Split(strparam, "~")

                STRDATA = SOID(7)
                stock = Split(STRDATA, "$")
                jobb = SOID(8)
                jobid = Split(jobb, "$")

                dt = CType(HttpContext.Current.Session("SessSpareRtn" & "_" & Guidid), System.Data.DataTable)
                For j = 0 To dt.Rows.Count - 1
                    totalqty += dt.Rows(j)("Qty")
                Next

                Dim ChkResult As String = CheckQtyBeforeInsertUpdate(0, stock(2), stock(2), "I")
                If ChkResult <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SPARERETURNS, "", "", 1, ChkResult)
                    Return ChkResult
                End If

                Dim strSparesReturnID As String = dbac.fn_StrRetVal(strparam, "SparesReturnID")
                Dim strJoID As String = dbac.fn_StrRetVal(strparam, "JobID")
                Dim strVEStockChecking As String = fnCheckVEStockChecking(strJoID, strSparesReturnID)

                If strVEStockChecking <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SPARERETURNS, "", "", 1, strVEStockChecking)
                    Return strVEStockChecking
                End If
                ' ''For i = 0 To dt.Rows.Count - 1
                ' ''    strparam1 = dbac.fn_concat("JobId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, jobid(2), 1)
                ' ''    strparam1 &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("ItemId"), 1)
                ' ''    strparam1 &= dbac.fn_concat("CurrentSparesReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)
                ' ''    ardata1.Add(strparam1)
                ' ''    arsql1.Add("SP_00949_s_ChkQty")
                ' ''Next
                ' ''ds = dbac.fn_sp_DataSet(arsql1, ardata1)
                ' ''Dim strerrmsg As String = ""
                ' ''Dim dv_sub As Data.DataView
                ' ''Dim dv_base() As DataRow
                ' ''dv_base = dbac.fn_UpdateDetail_Dt(dt)
                ' ''Dim msgflag As Integer
                ' ''For i = 0 To dv_base.Length - 1
                ' ''    dv_sub = ds.Tables(IntItemcount).DefaultView
                ' ''    dv_sub.RowFilter = "ItemID=" & dv_base(i)("ItemId")
                ' ''    If dv_sub.Count > 0 Then
                ' ''        If dv_sub(0)("ReturnableQty") > 0 Then
                ' ''            If dv_sub(0)("ReturnableQty") < dv_base(i)("Qty") Then
                ' ''                strerrmsg &= dv_base(i)("Partnumber") & " : " & "should  be <= " & dv_sub(0)("ReturnableQty") & ","
                ' ''                msgflag = 1
                ' ''            End If
                ' ''            IntItemcount = IntItemcount + 1
                ' ''        Else
                ' ''            strerrmsg &= Chr(13) & dv_base(i)("PartNumber") & ":" & " Not against this job, so cannot be returned."
                ' ''            IntItemcount = IntItemcount + 1
                ' ''            msgflag = 2
                ' ''        End If
                ' ''    End If
                ' ''Next

                ' ''If (strerrmsg.Length > 0) Then
                ' ''    If msgflag = 1 Then
                ' ''        strerrmsg = strerrmsg.Substring(0, strerrmsg.Length - 1) & " (Bal.Returnable Qty) "
                ' ''    Else
                ' ''        strerrmsg = strerrmsg.Substring(0, strerrmsg.Length - 1)
                ' ''    End If
                ' ''    Return strerrmsg
                ' ''End If
                'Check Quantity 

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

                strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))
                strparam = strparam.Replace("totalqty", totalqty)
                strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))
                '   strparam = strparam.Replace("CDATE", HttpContext.Current.Session("offset"))
                '  strparam = strparam.Replace("CDATE", Now())
                ardata.Add(strparam)
                arsql.Add("SP_00944_IU_SpareReturn")
                ' Dim i As Int16
                Dim Dv As New Data.DataView
                '  Dv = dbac.fn_UpdateDetail(dt)
                '  Dv.RowFilter = "ICURRENT_AMD<>'D'"

                For i = 0 To dt.Rows.Count - 1
                    STRDATA = dbac.fn_concat("SparesReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                    STRDATA &= dbac.fn_concat("SparesReturnDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                    STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("ItemId"), 1)
                    STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("Qty"), 0)
                    ardata.Add(STRDATA)
                    arsql.Add("SP_00945_IU_SpareRtnDet")
                Next
            End If

            Dim strretval As String = ""
            If totalqty <= 0 Then
                strretval = "Caution: It seems you have double clicked, here after kindly click once."
            End If
            If strretval <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SPARERETURNS, "", "", 1, strretval)
                Return strretval
            End If


            strretval = dbac.fn_InsMasDet_RetAutos(arsql, ardata)
            'If (strretval.Trim = "1") Then
            '    sb_SessClear()
            'End If
            If strretval.IndexOf(":") >= 1 Then
                Dim strTraIDNOSplit() As String = strretval.Split(":")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.SPARERETURNS, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
                sb_SessClear()
            End If

            Return strretval

        Catch ex As Exception
            Return "-1"
        End Try
    End Function

    'Dim strSparesReturnID As String = dbac.fn_StrRetVal(strparam, "SparesReturnID")
    'Dim strJoID As String = dbac.fn_StrRetVal(strparam, "JobID")
    'Dim strVEStockChecking As String = fnCheckVEStockChecking(strJoID, strSparesReturnID)

    Function fnCheckVEStockChecking(ByVal strJobID As String, ByVal strSparesReturnID As String) As String
        Try
            Dim arSQL As New ArrayList
            Dim arData As New ArrayList
            Dim arTBNm As New ArrayList
            Dim dt As New DataTable
            Dim strError As String = ""
            Dim dsISSRet As New DataSet
            Dim strData As String = ""
            Dim intIndex As Integer
            Dim intTblName As Integer = 100
            dt = CType(HttpContext.Current.Session("SessSpareRtn" & "_" & Guidid), System.Data.DataTable)
            Dim dvaq() As DataRow
            dvaq = dbac.fn_UpdateDetail_Dt_DX(dt)
            For intIndex = 0 To dvaq.Length - 1
                strData = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strJobID, 1)
                strData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvaq(intIndex)("ItemId"), 1)
                strData &= dbac.fn_concat("SparesReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strSparesReturnID, 0)
                arSQL.Add("SP_10263_S_SpareIssuRetQty")
                arData.Add(strData)
                arTBNm.Add("ISSRet" & CStr(intIndex + intTblName))
            Next

            dsISSRet = dbac.fn_sp_DataSetTblNm(arSQL, arData, arTBNm)

            For intIndex = 0 To dvaq.Length - 1
                If CDbl(dsISSRet.Tables("ISSRet" & CStr(intIndex + intTblName)).Rows(0)("IssuQty")) <= 0 Then
                    strError &= dvaq(intIndex)("PartNumber") & "- Item Not issued for this Job" & Chr(13)
                ElseIf Math.Abs((CDbl(dsISSRet.Tables("ISSRet" & CStr(intIndex + intTblName)).Rows(0)("IssuQty")) - CDbl(dsISSRet.Tables("ISSRet" & CStr(intIndex + intTblName) & CStr(1)).Rows(0)("RetQty")))) = 0 Then
                    strError &= dvaq(intIndex)("PartNumber") & " - No pending Qty to Return" & Chr(13)
                ElseIf dvaq(intIndex)("Qty") > Math.Abs((CDbl(dsISSRet.Tables("ISSRet" & CStr(intIndex + intTblName)).Rows(0)("IssuQty")) - CDbl(dsISSRet.Tables("ISSRet" & CStr(intIndex + intTblName) & CStr(1)).Rows(0)("RetQty")))) Then
                    strError &= dvaq(intIndex)("PartNumber") & " - Should be <= " & Math.Abs((CDbl(dsISSRet.Tables("ISSRet" & CStr(intIndex + intTblName)).Rows(0)("IssuQty")) - CDbl(dsISSRet.Tables("ISSRet" & CStr(intIndex + intTblName) & CStr(1)).Rows(0)("RetQty")))) & " (Returnable Qty)" & Chr(13)
                End If
            Next

            Return strError
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Guidid = strparam
        Dim dt As System.Data.DataTable
        dt = CType(HttpContext.Current.Session("SessSpareRtn" & "_" & Guidid), System.Data.DataTable)
        dt.Rows.Clear()
        dt.AcceptChanges()
        HttpContext.Current.Session("SessSpareRtn" & "_" & Guidid) = dt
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
            strReturn = (dbac.fn_sp_Execute("SP_00947_D_SparesRtn", strparam))

            If strReturn <> "-1" And strReturn = "1" Then
                Dim strTraID As String = dbac.fn_StrRetVal(strparam, "SparesReturnID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.SPARERETURNS, strTraID, strTraNo(1), 3)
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
            Dim dt As System.Data.DataTable
            Dim STRDATA As String, ardata As New ArrayList
            Dim arsql As New ArrayList
            Dim jobb, Sprtnid, Sprtn
            Dim strparam1


            Dim j, i As Integer
            Dim totalqty As Double = 0
            Dim totalamt As Double = 0
            Dim ds As New DataSet
            Dim stock
            Dim qtysplit() As String = strparam.Split("^")
            strparam = qtysplit(0)
            Guidid = qtysplit(1)
            Dim strdatastp() As String = Split(strparam, "#")

            strparam = strdatastp(0)
            Dim SIID = Split(strparam, "~")
            STRDATA = SIID(7)
            stock = Split(STRDATA, "$")
            jobb = SIID(8)
            jobid = Split(jobb, "$")
            Sprtn = SIID(0)
            Sprtnid = Split(Sprtn, "$")
            dt = CType(HttpContext.Current.Session("SessSpareRtn" & "_" & Guidid), System.Data.DataTable)
            For j = 0 To dt.Rows.Count - 1
                totalqty += dt.Rows(j)("Qty")

            Next
            '  Dim POID = Split(strparam, "~")


            Dim strSparesReturnID As String = dbac.fn_StrRetVal(strparam, "SparesReturnID")
            Dim strJoID As String = dbac.fn_StrRetVal(strparam, "JobID")

            'Govind 03-Jan-2011
            'If strAgainst = 2 Then
            If HttpContext.Current.Session("IsOnlineSales") = 1 And Val(strSparesReturnID) > 0 Then
                Dim strRtn As String = fnNegativeStock_WithOLSOPendingQty(dbac.fn_LocalDt(HttpContext.Current.Session("offset")), Val(strSparesReturnID))
                If strRtn <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SPARERETURNS, strSparesReturnID, strdatastp(2), 2, strRtn)
                    Return strRtn
                End If
            End If
            'End If

            Dim ChkResult As String = CheckQtyBeforeInsertUpdate(Sprtnid(2), stock(2), strdatastp(1), "U")
            If ChkResult <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SPARERETURNS, strSparesReturnID, strdatastp(2), 2, ChkResult)
                Return ChkResult
            End If

           
            Dim strVEStockChecking As String = fnCheckVEStockChecking(strJoID, strSparesReturnID)

            If strVEStockChecking <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SPARERETURNS, strSparesReturnID, strdatastp(2), 2, strVEStockChecking)
                Return strVEStockChecking
            End If


           

            ''strparam1 = dbac.fn_concat("JobId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, jobid(2), 1)
            ''strparam1 &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("ItemId"), 1)
            ''strparam1 &= dbac.fn_concat("CurrentSparesReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Sprtnid(2), 0)


            ''ds = dbac.fn_sp_DataSet("SP_00949_s_ChkQty", strparam1)
            ''Dim strerrmsg As String = ""
            ' ''Dim Dv_base, dv_sub As Data.DataView
            ''Dim dv_sub As Data.DataView
            ''Dim dv_base() As DataRow
            ''dv_base = dbac.fn_UpdateDetail_Dt(dt)
            ''Dim msgflag As Integer

            ' ''dv_base = dt.Select("ICURRENT_AMD<>'X'")
            ''dv_sub = ds.Tables(0).DefaultView
            ''Dim IntItemcount As Int16 = 0
            ''For i = 0 To dv_base.Length - 1
            ''    dv_sub = ds.Tables(IntItemcount).DefaultView
            ''    dv_sub.RowFilter = "ItemID=" & dv_base(i)("ItemId")
            ''    If dv_sub.Count > 0 Then
            ''        If dv_sub(0)("ReturnableQty") > 0 Then
            ''            If dv_sub(0)("ReturnableQty") < dv_base(i)("Qty") Then
            ''                msgflag = 1
            ''                ' strerrmsg &= "Qty for " & dv_base(i)("Item") & " should  be <= " & dv_sub(0)("ReturnableQty") & ","
            ''                strerrmsg &= dv_base(i)("Partnumber") & " : " & "should  be <= " & dv_sub(0)("ReturnableQty") & ","
            ''            End If
            ''            IntItemcount = IntItemcount + 1
            ''        Else
            ''            strerrmsg &= dv_base(i)("PartNumber") & ":" & " Not against this job, so cannot be returned."
            ''            msgflag = 2
            ''            IntItemcount = IntItemcount + 1
            ''            'strerrmsg &= "Received Qty already Returned "
            ''        End If
            ''    End If
            ''Next

            ''If (strerrmsg.Length > 0) Then
            ''    strerrmsg = strerrmsg.Substring(0, strerrmsg.Length - 1) & " (Bal.Returnable Qty) "
            ''    Return strerrmsg
            ''End If





            'Check Quantity 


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
            strparamdel = CType(HttpContext.Current.Session("SessSpareRtnID" & "_" & Guidid), String)

            If (Not HttpContext.Current.Session("SessSpareRtnID" & "_" & Guidid) Is Nothing) Then
                strparamdel = CType(HttpContext.Current.Session("SessSpareRtnID" & "_" & Guidid), String)
                If strparamdel.Trim <> "" Then
                    str = strparamdel.Split(",")
                    For i = 0 To UBound(str)
                        strparamdel = dbac.fn_concat("SparesReturnDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, str(i), 0)
                        ardata.Add(strparamdel)
                        arsql.Add("SP_00946_D_SpareRtn")
                    Next
                End If
            End If

            'updatedelete

            'Dim POID = Split(strparam, "~")
            'STRDATA = POID(0)
            'STRDATA &= "~"


            strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))
            strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))
            ' strparam = strparam.Replace("CDATE", HttpContext.Current.Session("offset"))
            strparam = strparam.Replace("totalqty", totalqty)


            ardata.Add(strparam)
            arsql.Add("SP_00944_IU_SpareReturn")


            ''Dim Dv As New Data.DataView
            ''Dv = dt.DefaultView



            For i = 0 To dt.Rows.Count - 1
                STRDATA = SIID(0)
                STRDATA &= "~"
                STRDATA &= dbac.fn_concat("SparesReturnDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(i)("SpareRtnDetailID"), 1)
                STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("ItemId"), 1)
                STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("Qty"), 0)
                ardata.Add(STRDATA)
                arsql.Add("SP_00945_IU_SpareRtnDet")
            Next

            Dim strretval As String = ""
            If totalqty <= 0 Then
                strretval = "Caution: It seems you have double clicked, here after kindly click once."
            End If
            If strretval <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SPARERETURNS, strSparesReturnID, strdatastp(2), 2, strretval)
                Return strretval
            End If


            strretval = dbac.fn_sp_Execute(arsql, ardata)
            If strretval.Contains("Already Exists") Then
                Return strretval
            End If
            If (strretval.Trim <> "-1" Or strretval.Trim <> "-100") And (strretval.Trim = "1") Then
                Dim strTraID As String = dbac.fn_StrRetVal(strparam, "SparesReturnID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.SPARERETURNS, strTraID, strdatastp(2), 2) 'strdatastp(2) is VoucherNo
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

    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        sb_SessClear()
        Return ""
    End Function

    Sub sb_SessClear()
        'HttpContext.Current.Session("SpareRtnflag") = Nothing
        HttpContext.Current.Session("SessSpareRtnID" & "_" & Guidid) = Nothing
        If Not (Session("SessSpareRtn" & "_" & Guidid) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("SessSpareRtn" & "_" & Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessSpareRtn" & "_" & Guidid) = dt
        End If
    End Sub
    Private Function CheckQtyBeforeInsertUpdate(ByVal strSRID As String, ByVal strNewSP As String, ByVal strOldSP As String, ByVal strmode As String) As String
        Try
            Dim ds As New System.Data.DataSet, dt As New System.Data.DataTable
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList
            Dim strparam As String = ""
            Dim strPDetID As String
            dt = CType(HttpContext.Current.Session("SessSpareRtn" & "_" & Guidid), System.Data.DataTable)

            Dim Dvaq() As Data.DataRow
            Dim intCnt As Integer

            Dvaq = dbac.fn_UpdateDetail_Dt_X(dt)


            ' Stock Checking During Updation Mode for Items Deleted and for all Items in Interface

            Dim dsDelItems As New System.Data.DataSet
            Dim dsStock As New System.Data.DataSet
            Dim strdata As String = ""
            Dim strMessage As String = ""

            If (strmode.ToLower = "u") Then
                'Checking for Deleted Items in Session
                Dim strparamdel As String
                Dim StrInID() As String
                Dim intIndex As Int16
                If (Not HttpContext.Current.Session("SessSpareRtnID" & "_" & Guidid) Is Nothing) Then
                    strparamdel = CType(HttpContext.Current.Session("SessSpareRtnID" & "_" & Guidid), String)
                    If strparamdel.Trim <> "" Then
                        StrInID = strparamdel.Split(",")
                        For intIndex = 0 To UBound(StrInID)
                            astrSql.Add("SP_00956_S_ItemDet")
                            strdata = dbac.fn_concat("SparesReturnDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, StrInID(intIndex), 0)
                            astrData.Add(strdata)
                            astrNme.Add("ItemDet" & intIndex)
                        Next
                        If (astrSql.Count > 0) Then
                            dsDelItems = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

                            astrSql.Clear()
                            astrData.Clear()
                            astrNme.Clear()

                            For intIndex = 0 To UBound(StrInID)
                                If (dsDelItems.Tables("ItemDet" & intIndex).Rows.Count > 0) Then
                                    strdata = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                    strdata &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strOldSP, 1)
                                    strdata &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                                    strdata &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                                    strdata &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                                    strdata &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dsDelItems.Tables("ItemDet" & intIndex).Rows(0)("ItemId"), 1)
                                    strdata &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strSRID, 1)
                                    strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.SPARERETURNS, 0)
                                    astrData.Add(strdata)
                                    astrSql.Add("sp_00841_S_Stock")
                                    astrNme.Add("stock" & CStr(intIndex))
                                End If
                            Next
                            If (astrSql.Count > 0) Then
                                dsStock = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                                astrSql.Clear()
                                astrData.Clear()
                                astrNme.Clear()
                                If Not dsStock Is Nothing Then
                                    strMessage = ""
                                    For intIndex = 0 To UBound(StrInID)
                                        If dsStock.Tables("stock" & CStr(intIndex)).Rows.Count > 0 And dsDelItems.Tables("ItemDet" & intIndex).Rows.Count > 0 Then
                                            If dsStock.Tables("stock" & CStr(intIndex)).Rows(0)("stock") < 0 Then
                                                strMessage &= " Stock for " & dsDelItems.Tables("ItemDet" & intIndex).Rows(0)("PartNumber") & " (deleted) must be > " & dsDelItems.Tables("ItemDet" & intIndex).Rows(0)("Quantity") & Chr(13)
                                            End If
                                        End If
                                    Next
                                    If (strMessage.Trim <> "") Then
                                        HttpContext.Current.Session("SessSpareRtnID" & "_" & Guidid) = Nothing
                                        Return ModuleEnum.ModuleError.RELOAD & ",Reload the Voucher and Try Again " & Chr(13) & strMessage
                                    End If
                                Else
                                    HttpContext.Current.Session("SessSpareRtnID" & "_" & Guidid) = Nothing
                                    Return ModuleEnum.ModuleError.RELOAD & ",Reload the Voucher and Try Again"
                                End If ' stock
                            End If ' astrSql count >0
                        End If ' astrSql count >0
                    End If ' param del
                End If
                '   Checking for Deleted Items in Session

            End If
            Dvaq = dbac.fn_UpdateDetail_Dt_X(dt)
            'Stock  Checking for Items in Interface in Update Mode
            For intCnt = 0 To Dvaq.Length - 1

                strdata = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                strdata &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strOldSP, 1)
                strdata &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                strdata &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                strdata &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                strdata &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intCnt)("ItemId"), 1)
                strdata &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strSRID, 1)
                strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.SPARERETURNS, 0)
                astrData.Add(strdata)
                astrSql.Add("sp_00841_S_Stock")
                astrNme.Add("stock" & CStr(intCnt))
            Next

            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
            If Not ds Is Nothing Then
                strMessage = ""
                For intCnt = 0 To Dvaq.Length - 1
                    If ds.Tables("stock" & CStr(intCnt)).Rows.Count > 0 Then
                        If (strOldSP = strNewSP) Then
                            If Dvaq(intCnt)("Qty") + ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock") < 0 Then
                                'strMessage &= " Stock for " & Dvaq(intCnt)("PartNumber") & " should be Greater than " & Dvaq(intCnt)("Qty") & Chr(13)
                                strMessage &= Chr(13) & Dvaq(intCnt)("PartNumber") & " should be >= " & Dvaq(intCnt)("Qty")
                            End If
                        Else
                            If ds.Tables("stock" & CStr(intCnt)).Rows(0)("stock") < 0 Then
                                ' strMessage &= " Stock for " & Dvaq(intCnt)("PartNumber") & " should be Greater than " & Dvaq(intCnt)("Qty") & Chr(13)
                                strMessage &= Chr(13) & Dvaq(intCnt)("PartNumber") & " should be >= " & Dvaq(intCnt)("Qty")
                            End If
                        End If
                    End If
                Next
                If (strMessage.Length > 0) Then
                    Return strMessage & " (To avoid -ve stock) "
                End If
            End If
            'Stock  Checking for Items in Interface in Update Mode
            ' Update Mode Checking
            Return strMessage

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
        dt = CType(HttpContext.Current.Session("SessSpareRtn" & "_" & Guidid), DataTable)

        drRow = dbac.fn_UpdateDetail_Dt_DX(dt)
        If drRow.Length > 0 Then
            For intI As Integer = 0 To drRow.Length - 1
                strParams = dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strAsOnDate, 1)
                strParams &= dbac.fn_concat("FYear ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
                strParams &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drRow(intI)("ItemID"), 1)
                strParams &= dbac.fn_concat("skipROL", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1) 'skipROL = 1 -->Not To consider Re OrderLevel
                strParams &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                strParams &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.SPARERETURNS, 0)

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
End Class
