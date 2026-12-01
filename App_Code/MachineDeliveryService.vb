Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class MachineDeliveryService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    'Dim dbac As New DBAccess.DBAccess()
    Dim dbac As New ClsDBAccess.ClsDBAccess
    Dim dt As System.Data.DataTable
    Dim dsj As New DataSet
    Dim type As Integer
    Dim lngSearchList As New SearchList
    Dim Guidid As String = ""
    <WebMethod(EnableSession:=True)> _
      Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Try
            If strparam = "" Then
                Return ""
            End If


            Dim hidjobdate As Date
            Dim qtysplit() As String = strparam.Split("^")
            strparam = qtysplit(0)
            Guidid = qtysplit(1)
            Dim astrAgainst() As String = strparam.Split("~")
            '     Dim astrAgainst2() As String = astrAgainst(16).Split("$")
            '   intAgainst = CInt(astrAgainst2(2))
            Dim astrjobdate() As String = astrAgainst(3).Split("$")
            hidjobdate = CDate(astrjobdate(2))

            Dim astrtype() As String = astrAgainst(6).Split("$")
            type = CInt(astrtype(2))

            Dim STRDATA As String, ardata As New ArrayList
            Dim arsql As New ArrayList


            dt = CType(HttpContext.Current.Session("SessMacDel" & "_" & Guidid), System.Data.DataTable)

            strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))
            strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))
            strparam = strparam.Replace("CDATE", DateTime.Now)

            Dim strretval As String
            If dt.Rows.Count < 1 Then
                Dim dr() As DataRow
                dr = dbac.fn_UpdateDetail_Dt_X(dt)
                If dr.Length < 1 Then
                    strretval = "Caution: It seems you have double clicked, here after kindly click once."
                End If

                If strretval <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.MACHINEDELIVERY, "", "", 1, strretval)
                    Return strretval
                End If
            End If


            ardata.Add(strparam)
            arsql.Add("SP_01003_IU_MachineDelivery")
            Dim i As Int16
            Dim Dv As New Data.DataView
            Dv = dt.DefaultView

            For i = 0 To Dv.Count - 1
                STRDATA = dbac.fn_concat("MachineDeliveryID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "autonumid", 1)
                STRDATA &= dbac.fn_concat("MachineDeliveryDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                If Not (Dv(i)("MRNId")) Is Nothing Then

                    STRDATA &= dbac.fn_concat("MachineReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(i)("MRNId"), 1)
                Else
                    STRDATA &= dbac.fn_concat("MachineReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                End If
                If Not (Dv(i)("JobNoId")) Is Nothing Then
                    STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("JobNoId"), 1)
                Else
                    STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 1)
                End If
                If Not (Dv(i)("InvID")) Is Nothing Then
                    'STRDATA &= dbac.fn_concat("InvoiceID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("InvID"), 0)
                    'STRDATA &= dbac.fn_concat("StatusID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("StatusID"), 0)
                    If (Dv(i)("InvID")) > 0 Then
                        STRDATA &= dbac.fn_concat("InvoiceID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("InvID"), 0)
                    Else
                        STRDATA &= dbac.fn_concat("InvoiceID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 0)
                    End If
                Else
                    STRDATA &= dbac.fn_concat("InvoiceID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 0)
                End If
                ardata.Add(STRDATA)
                arsql.Add("SP_01004_IU_txMachineDelivery")

            Next


            Dim ChkResult As String = CheckQtyBeforeInsertUpdate(0, hidjobdate, type)
            If ChkResult <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.MACHINEDELIVERY, "", "", 1, ChkResult)
                Return ChkResult
            End If


            strretval = dbac.fn_InsMasDet_RetAutos(arsql, ardata)
            If (strretval.IndexOf(":") >= 1) Then
                Dim strTraIDNOSplit() As String = strretval.Split(":")

                'Dhanam 03-Jan-2011
                arsql.Clear()
                ardata.Clear()

                STRDATA = ""

                For intLoop As Integer = 0 To Dv.Count - 1
                    If Not (Dv(intLoop)("JobNoId")) Is Nothing Then
                        STRDATA = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(intLoop)("JobNoId"), 1)
                    Else
                        STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 1)
                    End If

                    STRDATA &= dbac.fn_concat("MachineDeliveryID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strTraIDNOSplit(0), 0)

                    ardata.Add(STRDATA)
                    arsql.Add("USP_10905_U_UpdateMachineDeliveryID")
                    
                Next

                Dim strretval1 As String = dbac.fn_sp_Execute(arsql, ardata)
                'Dhanam 03-Jan-2011

            dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.MACHINEDELIVERY, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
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
        dt = CType(HttpContext.Current.Session("SessMacDel" & "_" & Guidid), System.Data.DataTable)
        dt.Rows.Clear()
        dt.AcceptChanges()
        HttpContext.Current.Session("SessMacDel" & "_" & Guidid) = dt
        Return "1"
        sb_SessClear()
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Dim strReturn As String
        Dim strTraNo() As String = strparam.Split("^")
        strparam = strTraNo(0)
        Try
            strReturn = (dbac.fn_sp_Execute("SP_01008_D_MacDel", strparam))

            If strReturn <> "-1" And strReturn = "1" Then
                Dim strTraID As String = dbac.fn_StrRetVal(strparam, "MachineDeliveryID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.MACHINEDELIVERY, strTraID, strTraNo(1), 3)
                sb_SessClear()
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
            Dim ds As New Data.DataSet
            Dim STRDATA As String, ardata As New ArrayList
            Dim arsql As New ArrayList
            Dim i As Integer

            dt = CType(HttpContext.Current.Session("SessMacDel" & "_" & Guidid), System.Data.DataTable)
            Dim POID = Split(strparam, "~")
            STRDATA = POID(0)
            STRDATA &= "~"
            'arsql.Add("sp_00426_S_ChkSaledelivery", POID(0))

            'ds = dbac.fn_sp_DataSet("sp_00426_S_ChkSaledelivery", POID(0))
            'Dim strerrmsg As String = ""
            'Dim Dv_base, dv_sub As Data.DataView

            'Dv_base = dbac.fn_UpdateDetail(dt)

            'dv_sub = ds.Tables(0).DefaultView
            'Dim IntItemcount As Int16 = 0
            'For i = 0 To Dv_base.Count - 1
            '    dv_sub.RowFilter = "SaleOrderDetailID=" & Dv_base(i)("SODetailId")
            '    If dv_sub.Count > 0 Then
            '        If CDbl(Dv_base(i)("Qty")) < CDbl(dv_sub(0)("Quantity_Delivered")) Then
            '            ' strerrmsg &= Dv_base(0)("PartNumber") & ">=" & dv_sub(0)("Quantity_Delivered") & ","
            '            strerrmsg &= "Qty for " & Dv_base(i)("Item") & " should  be >= " & dv_sub(0)("Quantity_Delivered") & ","
            '            IntItemcount = IntItemcount + 1
            '        End If
            '    End If
            'Next

            'If (IntItemcount > 0) Then
            '    strerrmsg = strerrmsg.Substring(0, strerrmsg.Length - 1)
            '    Return strerrmsg
            'End If
            'updatedelete

            Dim strparamdel As String
            Dim str
            strparamdel = CType(HttpContext.Current.Session("SessMacDelID" & "_" & Guidid), String)

            If (Not HttpContext.Current.Session("SessMacDelID" & "_" & Guidid) Is Nothing) Then
                strparamdel = CType(HttpContext.Current.Session("SessMacDelID" & "_" & Guidid), String)
                If strparamdel.Trim <> "" Then
                    str = strparamdel.Split(",")
                    For i = 0 To UBound(str)
                        strparamdel = dbac.fn_concat("MacDelDetailid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, str(i), 0)
                        ardata.Add(strparamdel)
                        arsql.Add("SP_01006_D_MachineDelivery")
                    Next
                End If
            End If

            'updatedelete


            dt = CType(HttpContext.Current.Session("SessMacDel" & "_" & Guidid), System.Data.DataTable)


            strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))
            strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))
            strparam = strparam.Replace("CDATE", DateTime.Now)
            ardata.Add(strparam)
            arsql.Add("SP_01003_IU_MachineDelivery")

            ' Dim POID = Split(strparam, "~")
            'Dim i As Int16
            Dim Dv As New Data.DataView
            Dv = dt.DefaultView
            Dv = dbac.fn_UpdateDetail(dt)
            For i = 0 To dt.Rows.Count - 1
                STRDATA = POID(0)
                STRDATA &= "~"
                STRDATA &= dbac.fn_concat("MachineDeliveryDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("MDDetailID"), 1)
                STRDATA &= dbac.fn_concat("MachineReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("MRNID"), 1)
                STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("JobNoID"), 1)
                If Not IsDBNull(dt.Rows(i)("InvID")) Then
                    'STRDATA &= dbac.fn_concat("InvoiceID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("InvID"), 0)
                    If (dt.Rows(i)("InvID")) > 0 Then
                        STRDATA &= dbac.fn_concat("InvoiceID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("InvID"), 0)
                    Else
                        STRDATA &= dbac.fn_concat("InvoiceID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 0)
                    End If
                Else
                    STRDATA &= dbac.fn_concat("InvoiceID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, "", 0)
                End If
                ardata.Add(STRDATA)
                arsql.Add("SP_01004_IU_txMachineDelivery")
            Next

            Dim strVoucherID As String = dbac.fn_StrRetVal(strparam, "MachineDeliveryID")
            Dim strDate As Date = dbac.fn_StrRetVal(strparam, "Date")
            Dim strtype As Integer = dbac.fn_StrRetVal(strparam, "Type")

            Dim ChkResult As String = CheckQtyBeforeInsertUpdate(strVoucherID, strDate, strtype)
            If ChkResult <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.MACHINEDELIVERY, strVoucherID, strTraNo(1), 2, ChkResult)
                Return ChkResult
            End If



            Dim strretval As String
            strretval = dbac.fn_sp_Execute(arsql, ardata)
            If strretval = "1" And strretval <> "-1" Then
                Dim strTraID As String = dbac.fn_StrRetVal(strparam, "MachineDeliveryID")

                'Dhanam 03-Jan-2011
                arsql.Clear()
                ardata.Clear()

                STRDATA = ""
                For intloop As Integer = 0 To dt.Rows.Count - 1
        
                    STRDATA = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(intloop)("JobNoID"), 1)
                    STRDATA &= dbac.fn_concat("MachineDeliveryDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strTraID, 0)

                    ardata.Add(STRDATA)
                    arsql.Add("USP_10905_U_UpdateMachineDeliveryID")

                Next

                Dim strretval1 As String = dbac.fn_sp_Execute(arsql, ardata)
                'Dhanam 03-Jan-2011

                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.MACHINEDELIVERY, strTraID, strTraNo(1), 2)
                sb_SessClear()
            End If

            Return strretval

        Catch ex As Exception
            Return "-1"
        End Try
        Return ""
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return ""
        sb_SessClear()
    End Function
    Sub sb_SessClear()
        Try
            HttpContext.Current.Session("SessMacDelID" & "_" & Guidid) = Nothing
            If Not (Session("SessMacDel" & "_" & Guidid) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessMacDel" & "_" & Guidid), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessMacDel" & "_" & Guidid) = dt
            End If
        Catch ex As Exception
            Return
        End Try
    End Sub

    <WebMethod(EnableSession:=True)> _
Public Function fnGetJobNOList(ByVal searchtext As String, ByVal Customerid As Integer, ByVal hidid As Integer, ByVal cboagaint As Integer) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            Dim cv As New ConvertDtToStr
            Dim strparam As String
            Dim ret As String = ""
            strparam = dbac.fn_concat("NO", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 1)
            strparam &= dbac.fn_concat("Customerid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Customerid, 1)
            strparam &= dbac.fn_concat("jobBranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            strparam &= dbac.fn_concat("jobyear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
            strparam &= dbac.fn_concat("MachineDeliveryid", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidid, 0)
            If cboagaint = 1 Then
                astrSql.Add("SP_01001_s_JobNos1")
            Else
                astrSql.Add("SP_01001_s_JobNoReturn")
            End If
            astrtblnm.Add("AG")
            astrData.Add(strparam)

            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
            If Not ds Is Nothing Then
                ret = cv.ConvertDtToStr(ds.Tables("AG"), "JobNo", "JobId")
                If ret = "" Then
                    ret = "This Number is Not belong to this Customer"
                End If
            End If
            Return ret
        Catch ex As Exception
            Return "This Number is Not belong to this Customer"
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
     Public Function fn_GetMachineDelivery(ByVal strparam As String) As String
        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim retstring As String = ""
            Dim strItem As String = ""
            ds = dbac.fn_sp_DataSetTblNm("SP_01002_s_JobDetails", strparam, "JobNo")
            Dim intJobNoid, intMachineid, intMRNNo, intMRNId, intInvNo, intinvid As Integer
            Dim strMachine, strMRNDate, strSerialNo As String

            If Not ds Is Nothing Then
                If (ds.Tables("JobNo").Rows.Count > 0) Then
                    intJobNoid = ds.Tables("JobNo").Rows(0)("Jobid")
                    strMachine = ds.Tables("JobNo").Rows(0)("MachineName")
                    intMachineid = ds.Tables("JobNo").Rows(0)("MachineId")
                    strSerialNo = ds.Tables("JobNo").Rows(0)("SerialNo")
                    intMRNNo = ds.Tables("JobNo").Rows(0)("MachineReceiptNo")
                    intMRNId = ds.Tables("JobNo").Rows(0)("MachineReceiptId")
                    strMRNDate = ds.Tables("JobNo").Rows(0)("MRNDate")
                    If Not IsDBNull(ds.Tables("JobNo").Rows(0)("InvNo")) Then
                        intInvNo = ds.Tables("JobNo").Rows(0)("InvNo")
                    Else
                        intInvNo = 0
                    End If
                    If Not IsDBNull(ds.Tables("JobNo").Rows(0)("Invid")) Then
                        intinvid = ds.Tables("JobNo").Rows(0)("Invid")
                    Else
                        intinvid = 0
                    End If
                End If
            End If
            retstring = intJobNoid & "^" & strMachine & "^" & intMachineid & "^" & strSerialNo & "^" & intMRNNo & "^" & intMRNId & "^" & strMRNDate & "^" & intInvNo & "^" & intinvid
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

    Private Function CheckQtyBeforeInsertUpdate(ByVal strMachineDelID As String, ByVal hiddate As Date, ByVal type As Integer) As String
        '  shanthi 12-jan-2009 Date Checking Voucher Date > = PO Date
        Dim Dvaq() As Data.DataRow
        Dim arsqldate As New ArrayList
        Dim arstrdate As New ArrayList
        Dim intCnt As Integer
        Dim strdata As String
        Dim strMessage As String = ""
        Dim ds As New System.Data.DataSet
        Dim dt As DataTable = CType(HttpContext.Current.Session("SessMacDel" & "_" & Guidid), System.Data.DataTable)
        Dvaq = dbac.fn_UpdateDetail_Dt_X(dt)

        For intCnt = 0 To Dvaq.Length - 1
            ds = Nothing
            strdata = dbac.fn_concat("jobid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intCnt)("JobNoId"), 0)
            arstrdate.Add(strdata)
            arsqldate.Add("SP_01002_S_JobDate")
        Next
        ds = dbac.fn_sp_DataSet(arsqldate, arstrdate)
        For intCnt = 0 To Dvaq.Length - 1
            If hiddate < CDate(ds.Tables(CStr(intCnt)).Rows(0)("compdate")) Then
                strMessage &= CStr(Dvaq(intCnt)("JobNO")) & "/" & Format(CDate(CStr(ds.Tables(CStr(intCnt)).Rows(0)("compdate"))), "dd-MMM-yyyy") & ","
            End If
        Next
        If (strMessage.Length > 0) Then
            If type = "1" Then
                Return "Voucher Date Should be > = Job Completed Date (JC Date :  " & Left(strMessage, strMessage.Length - 1) & " )"
            Else
                Return "Voucher Date Should be > = Job Cancelled Date (JC Date :  " & Left(strMessage, strMessage.Length - 1) & " )"
            End If
        End If

        '   shanthi 12-jan-2009 Date Checking Voucher Date > = PO Date

        Return strMessage
    End Function
End Class
