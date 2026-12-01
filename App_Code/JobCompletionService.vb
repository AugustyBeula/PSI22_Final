Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data

<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class JobCompletionService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    Dim dbac As New DBAccess.DBAccess()
    Dim strResult As String
    Dim arDr() As Data.DataRow
    Dim strRetval1 As String = ""
    Dim lngSearchList As New SearchList
    Dim Guidid As String = ""
    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Return ""
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Dim qtysplit() As String = strparam.Split("^")
        'strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
        strparam = qtysplit(0)
        Guidid = qtysplit(2)
        Dim dt As System.Data.DataTable
        Dim STRDATA As String, ardata As New ArrayList
        Dim arsql As New ArrayList
        Try

            Dim strparamdel As String
            Dim inti As Int16
            Dim strsplit As String()
            Dim strTraID As String = dbac.fn_StrRetVal(strparam, "JobID")
            If (Not HttpContext.Current.Session("gd_jc_sparesid" & "_" & Guidid) Is Nothing) Then
                strparamdel = CType(HttpContext.Current.Session("gd_jc_sparesid" & "_" & Guidid), String)
                If strparamdel.Trim <> "" Then
                    strsplit = strparamdel.Split(",")
                    For inti = 0 To UBound(strsplit)
                        strparamdel = dbac.fn_concat("JobSparesID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplit(inti), 0)
                        ardata.Add(strparamdel)
                        arsql.Add("SP_00965_D_txJobSpares")
                    Next
                End If
            End If

            If (Not HttpContext.Current.Session("gd_jc_labourid" & "_" & Guidid) Is Nothing) Then
                strparamdel = CType(HttpContext.Current.Session("gd_jc_labourid" & "_" & Guidid), String)
                If strparamdel.Trim <> "" Then
                    strsplit = strparamdel.Split(",")
                    For inti = 0 To UBound(strsplit)
                        strparamdel = dbac.fn_concat("JobServiceID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplit(inti), 0)
                        ardata.Add(strparamdel)
                        arsql.Add("SP_00964_D_txJobServices")
                    Next
                End If
            End If


            strsplit = strparam.Split("~")


            Dim i As Int16
            Dim j As Integer
            Dim totalamt As Double = 0






            dt = CType(HttpContext.Current.Session("gd_jc_spares" & "_" & Guidid), System.Data.DataTable)
            Dim Dvaq() As Data.DataRow
            Dvaq = dbac.fn_UpdateDetail_Dt_DX(dt)
            Dim intIndex As Integer
            Dim strError As String = ""

            For intIndex = 0 To Dvaq.Length - 1
                If CDbl(Dvaq(intIndex)("Rate")) <= 0 Then
                    strError &= Dvaq(intIndex)("PartNumber") & " - Rate > 0"
                End If
            Next

            Dim dsJobNo As New DataSet
            If strError <> "" Then
                Dim strjobparam = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strTraID, 0)
                dsJobNo = dbac.fn_sp_DataSet("SP_02011_S_Job", strjobparam)
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.JOBCOMPLETION, strTraID, dsJobNo.Tables(0).Rows(0)("JobNo"), 2, strError)
                Return strError
            End If

            For intIndex = 0 To Dvaq.Length - 1
                If CDbl(Dvaq(intIndex)("IDisPer")) > 0 And CDbl(Dvaq(intIndex)("CDisPer")) > 0 Then
                    strError &= Dvaq(intIndex)("PartNumber") & " - Give any one discount"
                End If
            Next

            If strError <> "" Then
                Return strError
            End If


            For j = 0 To Dvaq.Length - 1
                totalamt += Dvaq(j)("Amount")
            Next

            Dim CurrentDate As String = Format(Now, "dd-MMM-yyyy")

            Dim dtlabour As System.Data.DataTable

            dtlabour = CType(HttpContext.Current.Session("gd_jc_labour" & "_" & Guidid), System.Data.DataTable)

            Dim intj As Integer, dbltotothamt As Double

            Dim drlabour() As Data.DataRow
            drlabour = dbac.fn_UpdateDetail_Dt_DX(dtlabour)


            If (Not HttpContext.Current.Session("gd_jc_labour" & "_" & Guidid) Is Nothing) Then
                For intj = 0 To drlabour.Length - 1
                    dbltotothamt += CDbl(drlabour(intj)("Amount"))
                Next
            End If

            Dim strTotalAmount As Double = Format(totalamt + dbltotothamt, "F")
            If qtysplit(1) <> 2 Then
                If strTotalAmount > 0 Then
                    strparam = dbac.fn_StrReplace(strparam, "Deliverable", 0)
                Else
                    strparam = dbac.fn_StrReplace(strparam, "Deliverable", 1)
                End If
            Else
                strparam = dbac.fn_StrReplace(strparam, "Deliverable", 1)
            End If

            strparam = dbac.fn_StrReplace(strparam, "TotalAmount", Format(totalamt + dbltotothamt, "F"))
            strparam = dbac.fn_StrReplace(strparam, "TotalServiceAmount", Format(dbltotothamt, "F"))
            strparam = dbac.fn_StrReplace(strparam, "TotalSparesAmount", Format(totalamt, "F"))
            strparam = dbac.fn_StrReplace(strparam, "UpdatedOn", CurrentDate)
            strparam = dbac.fn_StrReplace(strparam, "Updated_ExecutiveID", HttpContext.Current.Session("empid"))




            ardata.Add(strparam)
            arsql.Add("SP_00963_U_tmJobs")



            Dim Dv() As Data.DataRow

            Dv = dbac.fn_UpdateDetail_Dt_NDX(dt)

            Dim amtitm As Decimal = 0
            Dim amtoth As Decimal = 0


            For i = 0 To Dv.Length - 1

                STRDATA = dbac.fn_concat("JobSparesID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(i)("ID"), 1)
                STRDATA &= strsplit(0) & "~"

                STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(i)("ItemId"), 1)
                STRDATA &= dbac.fn_concat("ItemRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("Rate"), 1)
                STRDATA &= dbac.fn_concat("ItemDiscount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("IDisPer"), 1)
                STRDATA &= dbac.fn_concat("CustomerDiscount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("CDisPer"), 1)
                STRDATA &= dbac.fn_concat("SaleRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("SaleRate"), 1)
                STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("Qty"), 1)
                STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("Amount"), 1)
                STRDATA &= dbac.fn_concat("RateType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(i)("RateType"), 0)

                ardata.Add(STRDATA)
                arsql.Add("SP_00962_IU_txJobSpares")
            Next


            Dim DTLC As DataTable = CType(HttpContext.Current.Session("gd_jc_labour" & "_" & Guidid), DataTable)
            Dim DRLC() As DataRow

            DRLC = DTLC.Select("ICURRENT_AMD<>'N' AND ICURRENT_AMD<>'X'")

            For i = 0 To DRLC.Length - 1
                STRDATA = dbac.fn_concat("JobServiceID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, DRLC(i)("JobServiceID"), 1)
                STRDATA &= strsplit(0) & "~"
                STRDATA &= dbac.fn_concat("Description", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, DRLC(i)("Description"), 1)
                STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DRLC(i)("Amount"), 0)

                ardata.Add(STRDATA)
                arsql.Add("SP_00961_IU_txJobServices")
            Next

            'shanthi


            ''If CInt(totalamt) = 0 And CInt(dbltotothamt) = 0 Then
            ''    If qtysplit(1) = "1" Then
            ''        If MsgBox("Total Amount = 0, are you sure to set the job as Completed.", MsgBoxStyle.YesNo, "Job Completion") = MsgBoxResult.Yes Then
            ''            strResult = dbac.fn_sp_Execute(arsql, ardata)

            ''            Return strResult
            ''            Exit Function
            ''        Else
            ''            Return strResult = "The Details Not Updated! " & Chr(13)
            ''            Exit Function
            ''        End If
            ''    End If
            ''End If
            ''If CInt(totalamt) > 0 Or CInt(dbltotothamt) > 0 Then
            ''    If qtysplit(1) = "2" Then
            ''        If MsgBox("Total Amount > 0 the job cannot be set as Cancelled.", MsgBoxStyle.YesNo, "Job Completion") = MsgBoxResult.Yes Then
            ''            strResult = dbac.fn_sp_Execute(arsql, ardata)
            ''            Return strResult
            ''            Exit Function
            ''        Else
            ''            Return strResult = "The Details Not Updated! " & Chr(13)
            ''            Exit Function
            ''        End If
            ''    End If
            ''End If


            strResult = dbac.fn_sp_Execute(arsql, ardata)

            Dim dsJob As New DataSet
            If (strResult <> "-1" And strResult <> "-100") And strResult = "1" Then
                Dim strjparam = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strTraID, 0)
                dsJob = dbac.fn_sp_DataSet("SP_02011_S_Job", strjparam)
                If Not dsJob Is Nothing Then
                    If dsJob.Tables.Count > 0 Then
                        If dsJob.Tables(0).Rows.Count > 0 Then
                            dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.JOBCOMPLETION, strTraID, dsJob.Tables(0).Rows(0)("JobNo"), 2, dsJob.Tables(0).Rows(0)("Jobyear"))
                        Else
                            dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.JOBCOMPLETION, strTraID, 0, 2, HttpContext.Current.Session("FinYear"))
                        End If
                    Else
                        dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.JOBCOMPLETION, strTraID, 0, 2, HttpContext.Current.Session("FinYear"))
                    End If
                Else
                    dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.JOBCOMPLETION, strTraID, 0, 2, HttpContext.Current.Session("FinYear"))
                End If
                'dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.JOBCOMPLETION, strTraID, dsJob.Tables(0).Rows(0)("JobNo"), 2, dsJob.Tables(0).Rows(0)("Jobyear"))
                sb_SessClear()
                Return strResult
            Else
                Return strResult
            End If

        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return ""
    End Function
    <WebMethod(EnableSession:=True)> _
   Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Dim ardata As New ArrayList
        Dim arsql As New ArrayList
        Dim strReturn As String
        Try
            Dim qtysplit() As String = strparam.Split("^")
            strparam = qtysplit(0)
            Guidid = qtysplit(1)
            Dim dtlabour As System.Data.DataTable
            dtlabour = CType(HttpContext.Current.Session("gd_jc_labour" & "_" & Guidid), System.Data.DataTable)
            Dim intj As Integer, dbltotothamt As Double = 0

            Dim drlabour() As Data.DataRow
            drlabour = dbac.fn_UpdateDetail_Dt_DX(dtlabour)


            If (Not HttpContext.Current.Session("gd_jc_labour" & "_" & Guidid) Is Nothing) Then
                For intj = 0 To drlabour.Length - 1
                    dbltotothamt += CDbl(drlabour(intj)("Amount"))
                Next
            End If

            Dim strsplit() As String
            strsplit = strparam.Split("~")
            strparam = dbac.fn_StrReplace(strparam, "TotalServiceAmount", dbltotothamt)

            ardata.Add(strparam)
            arsql.Add("SP_00968_U_CancelCompletion")


            strReturn = dbac.fn_sp_Execute(arsql, ardata)

            Dim dsJob As New DataSet
            If strReturn <> "-1" And strReturn = "1" Then
                Dim strTraID As String = dbac.fn_StrRetVal(strparam, "JobID")
                Dim strjparam = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strTraID, 0)
                dsJob = dbac.fn_sp_DataSet("SP_02011_S_Job", strjparam)

                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.JOBCOMPLETION, strTraID, dsJob.Tables(0).Rows(0)("JobNo"), 3, dsJob.Tables(0).Rows(0)("Jobyear"))

                Return strReturn
            Else
                Return strReturn
            End If


        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Guidid = strparam
        sb_SessClear()
        Return ""
    End Function
    Sub sb_SessClear()

        'HttpContext.Current.Session("JobCompletionFlag") = Nothing
        HttpContext.Current.Session("gd_jc_labourid" & "_" & Guidid) = Nothing
        HttpContext.Current.Session("gd_jc_sparesid" & "_" & Guidid) = Nothing

        If Not (Session("gd_jc_labour" & "_" & Guidid) Is Nothing) Then
            Dim dt As Data.DataTable
            dt = CType(Session("gd_jc_labour" & "_" & Guidid), Data.DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("gd_jc_labour" & "_" & Guidid) = dt
        End If
        If Not (Session("gd_jc_spares" & "_" & Guidid) Is Nothing) Then
            Dim dt As Data.DataTable
            dt = CType(Session("gd_jc_spares" & "_" & Guidid), Data.DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("gd_jc_spares" & "_" & Guidid) = dt
        End If
    End Sub
 
    <WebMethod(EnableSession:=True)> _
Public Function fn_ChkCanCompData(ByVal strparam As String) As String
        Dim j As Integer
        Dim dt As New DataTable
        Dim totalamt As Double = 0
        Dim qtysplit() As String = strparam.Split("$")
        strparam = qtysplit(2)

        dt = CType(HttpContext.Current.Session("gd_jc_spares" & "_" & Guidid), System.Data.DataTable)
        Dim Dvaq() As Data.DataRow
        Dvaq = dbac.fn_UpdateDetail_Dt_DX(dt)


        For j = 0 To Dvaq.Length - 1
            totalamt += Dvaq(j)("Amount")
        Next

        Dim dtlabour As System.Data.DataTable

        dtlabour = CType(HttpContext.Current.Session("gd_jc_labour" & "_" & Guidid), System.Data.DataTable)

        Dim intj As Integer, dbltotothamt As Double

        Dim drlabour() As Data.DataRow
        drlabour = dbac.fn_UpdateDetail_Dt_DX(dtlabour)


        If (Not HttpContext.Current.Session("gd_jc_labour" & "_" & Guidid) Is Nothing) Then
            For intj = 0 To drlabour.Length - 1
                dbltotothamt += CDbl(drlabour(intj)("Amount"))
            Next
        End If

        If CInt(totalamt) = 0 And CInt(dbltotothamt) = 0 Then
            If qtysplit(2) = "1" Then
                '  If MsgBox("Total Amount = 0, are you sure to set the job as Completed.", MsgBoxStyle.YesNo, "Job Completion") = MsgBoxResult.Yes Then
                ' strResult = dbac.fn_sp_Execute(arsql, ardata)
                strResult = "Total Amount = 0, are you sure to set the job as Completed."
                Return strResult
                Exit Function
                'Else
                '  Return strResult = "The Details Not Updated! " & Chr(13)
                '     Exit Function
                'End If
            End If
        End If
        If CInt(totalamt) > 0 Or CInt(dbltotothamt) > 0 Then
            If qtysplit(2) = "2" Then
                If MsgBox("Total Amount > 0 the job cannot be set as Cancelled.", MsgBoxStyle.YesNo, "Job Completion") = MsgBoxResult.Yes Then
                    'strResult = dbac.fn_sp_Execute(arsql, ardata)
                    strResult = ""
                    Return strResult
                    Exit Function
                Else
                    Return strResult = "The Details Not Updated! " & Chr(13)
                    Exit Function
                End If
            End If
        End If
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function GetService(ByVal searchtest As String) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            astrData.Add(dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
            astrSql.Add("SP_20360_S_ServiceItem")
            astrtblnm.Add("ServiceItem")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
            Dim cv As New ConvertDtToStr, ret As String
            ret = cv.ConvertDtToStr(ds.Tables("ServiceItem"), "PartNumber", "itemid")
            Return ret
        Catch ex As Exception

        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function GetItemDetData(ByVal ItemId As Integer) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            Dim strUOM As String
            Dim intService As Integer
            Dim intUomID As Integer
            Dim intScale As Integer

            astrData.Add(dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ItemId, 0))
            astrSql.Add("SP_20361_S_ItemDetails")
            astrtblnm.Add("ItemDetails")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)

            If Not ds Is Nothing Then
                If ds.Tables("ItemDetails").Rows.Count > 0 Then
                    strUOM = ds.Tables("ItemDetails").Rows(0)("UOM")
                    intService = ds.Tables("ItemDetails").Rows(0)("IsService")
                    intUomID = ds.Tables("ItemDetails").Rows(0)("UOMID")
                    intScale = ds.Tables("ItemDetails").Rows(0)("Scale")
                End If
            End If

            Return strUOM & "^" & intService & "^" & intUomID & "^" & intScale

        Catch ex As Exception

        End Try
    End Function
End Class
