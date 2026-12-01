Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    <System.Web.Script.Services.ScriptService()> _
Public Class MRNService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    Dim dbac As New ClsDBAccess.ClsDBAccess

    Dim dt As New DataTable
    Dim strResult As String = ""
    Dim Guidid As String = ""
    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Try
            If strparam = "" Then
                Return ""
            End If

            Dim strretval As String = ""
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArSQLdet As ArrayList = New ArrayList
            Dim ArParamDet As ArrayList = New ArrayList()
            Dim StrData As String
            Dim inti As Int16
            Dim qtysplit() As String = strparam.Split("^")
            strparam = qtysplit(0)
            Guidid = qtysplit(1)
            If (Not HttpContext.Current.Session("SessMRN" & "_" & Guidid) Is Nothing) Then
                Dim intj As Integer
                Dim TotSpareE As Decimal = 0
                Dim TotServiceE As Double = 0
                Dim TotE As Double = 0
                dt = CType(HttpContext.Current.Session("SessMRN" & "_" & Guidid), System.Data.DataTable)
                For intj = 0 To dt.Rows.Count - 1
                    TotSpareE += CDec(dt.Rows(intj)("Spares_Estimate"))
                    TotServiceE += CDbl(dt.Rows(intj)("Service_Estimate"))
                Next
                TotE = TotSpareE + TotServiceE
                strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))
                strparam = strparam.Replace("TSpE", TotSpareE)
                strparam = strparam.Replace("TSeE", TotServiceE)
                strparam = strparam.Replace("TotE", TotE)
                'strparam = strparam.Replace(Format(Now.Date.ToUniversalTime.AddHours(Double.Parse(CType(HttpContext.Current.Session("offset"), Double))), "HH:mm:ss"),
                strparam &= dbac.fn_concat("CreatedBy", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)

                ArParam.Add(strparam)
                ArSQL.Add("SP_00913_I_MRN")
                Dim strparamsplit() As String = strparam.Split("~")

                'If TotSpareE <= 0 Then
                '    strretval = "Caution: It seems you have double clicked, here after kindly click once."
                'End If
                'If strretval <> "" Then
                '    Return strretval
                'End If


                For inti = 0 To dt.Rows.Count - 1
                    StrData = dbac.fn_concat("JobNo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("JobNo"), 1)
                    StrData &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("JobID"), 1)
                    StrData &= dbac.fn_concat("JobBranchID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("BranchID"), 1)
                    StrData &= strparamsplit(1) & "~" 'Current Year
                    StrData &= strparamsplit(2) & "~" 'Job Date
                    StrData &= strparamsplit(3) & "~" 'Reference
                    StrData &= strparamsplit(4) & "~" 'CustomerID
                    StrData &= strparamsplit(5) & "~" 'AssessorID
                    StrData &= strparamsplit(6) & "~" 'Job Type
                    StrData &= strparamsplit(7) & "~" 'Previous_MRN_ID
                    StrData &= dbac.fn_concat("MachineReceiptNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "autonumno", 1)
                    StrData &= dbac.fn_concat("MachineReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                    StrData &= dbac.fn_concat("MachineID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("Machine_id"), 1)
                    StrData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dt.Rows(inti)("Serialno"), 1)
                    StrData &= dbac.fn_concat("SparesEstimate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(inti)("Spares_Estimate"), 1)
                    StrData &= dbac.fn_concat("ServiceEstimate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(inti)("Service_Estimate"), 1)
                    StrData &= dbac.fn_concat("TotalEstimate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, CDbl(dt.Rows(inti)("Spares_Estimate")) + CDbl(dt.Rows(inti)("Service_Estimate")), 1)
                    StrData &= strparamsplit(14) & "~" 'DueDate
                    StrData &= strparamsplit(11) & "~" 'SecurityGuard
                    StrData &= strparamsplit(12) & "~" 'InPassNO
                    StrData &= dbac.fn_concat("Remarks", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dt.Rows(inti)("Remarks"), 1)
                    StrData &= dbac.fn_concat("CreatedBy", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 1)
                    StrData &= dbac.fn_concat("UpdatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
                    StrData &= dbac.fn_concat("Updated_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)
                    ArParam.Add(StrData)
                    ArSQL.Add("SP_00914_IU_MRNJob")

                    StrData = ""

                    'shanthi 20-11-2008
                    Dim strsplitCMP() As String
                    strsplitCMP = dt.Rows(inti)("Spares_complaint").ToString.Split(",")
                    For intj = 0 To UBound(strsplitCMP)
                        If strsplitCMP(intj) <> "" Then
                            StrData &= dbac.fn_concat("JobComplaintID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                            StrData &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "Detautonumid", 1) '"lDetautonumid"
                            StrData &= dbac.fn_concat("ComplaintID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplitCMP(intj), 0) & "#"
                        End If

                    Next
                    ' StrData &= "#"
                    If StrData.Length <> 0 Then
                        StrData = StrData.Substring(0, StrData.Length - 1)
                        ArParamDet.Add(StrData)
                        ArSQLdet.Add("SP_00915_IU_MRNComplaint")
                    End If
                    'shanthi 20-11-2008
                Next
            End If
            strResult = dbac.fn_InsMasDet_RetAutos11M(ArSQL, ArSQLdet, ArParam, ArParamDet)
            '   If strResult <> "-1" Then sb_SessClear()
            If strResult <> "-1" And strResult <> "-100" Then
                Dim strTraIDNOSplit() As String = strResult.Split(":")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.MRN, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
                sb_SessClear()
            End If
            Return strResult

        Catch ex As Exception
            Return "-1"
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
            ' Dim strTraNo() As String = strparam.Split("^")
            strparam = strTraNo(0)
            Guidid = strTraNo(2)

            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim inti As Int16
            Dim strData As String
            If (Not HttpContext.Current.Session("SessMRN" & "_" & Guidid) Is Nothing) Then
                dt = CType(HttpContext.Current.Session("SessMRN" & "_" & Guidid), System.Data.DataTable)
                For inti = 0 To dt.Rows.Count - 1
                    strData = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("JobID"), 0)
                    ArSQL.Add("SP_00920_D_MRNJobCMP")
                    ArParam.Add(strData)
                Next
            End If
            ArSQL.Add("SP_00921_D_MRNJob")
            ArParam.Add(strparam)
            strReturn = (dbac.fn_sp_Execute(ArSQL, ArParam))
            If strReturn <> "-1" Then
                Dim strTraID As String = dbac.fn_StrRetVal(strparam, "MachineReceiptID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.MRN, strTraID, strTraNo(1), 3)
            End If
            Return strReturn
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Try
            If strparam = "" Then
                Return ""
            End If
            Dim strsplitjobno() As String = strparam.Split("^")
            strparam = strsplitjobno(0)
            strparam = strsplitjobno(0)
            Guidid = strsplitjobno(3)
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArSQLdet As ArrayList = New ArrayList
            Dim ArParamDet As ArrayList = New ArrayList()
            Dim StrData As String
            Dim inti As Int16
            Dim strretval As String = ""

            If (Not HttpContext.Current.Session("SessMRNID" & "_" & Guidid) Is Nothing) Then
                Dim strMRNJdel As String
                Dim strDelsplit() As String
                strMRNJdel = CType(HttpContext.Current.Session("SessMRNID" & "_" & Guidid), String)
                If strMRNJdel.Trim <> "" Then
                    strDelsplit = strMRNJdel.Split(",")
                    For inti = 0 To UBound(strDelsplit)
                        strMRNJdel = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDelsplit(inti), 0)
                        ArParam.Add(strMRNJdel)
                        ArSQL.Add("SP_00919_D_MRNJobDet")
                    Next
                End If
            End If

            'shanthi- Delete Complaint Details
            If (Not HttpContext.Current.Session("SessComplaintID" & "_" & Guidid) Is Nothing) Then
                Dim strMRNJComp As String
                Dim strDelsplit() As String
                strMRNJComp = CType(HttpContext.Current.Session("SessComplaintID" & "_" & Guidid), String)
                If strMRNJComp.Trim <> "" Then
                    strDelsplit = strMRNJComp.Split(",")
                    For inti = 0 To UBound(strDelsplit)
                        strMRNJComp = dbac.fn_concat("jobcomplaintid", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDelsplit(inti), 0)
                        ArParam.Add(strMRNJComp)
                        ArSQL.Add("SP_00914_D_MRNJobComplaints")
                    Next
                End If
            End If
            'shanthi- Delete Complaint Details



            If (Not HttpContext.Current.Session("SessMRN" & "_" & Guidid) Is Nothing) Then
                Dim intj As Integer
                Dim TotSpareE As Decimal = 0
                Dim TotServiceE As Double = 0
                Dim TotE As Double = 0
                dt = CType(HttpContext.Current.Session("SessMRN" & "_" & Guidid), System.Data.DataTable)
                For intj = 0 To dt.Rows.Count - 1
                    TotSpareE += CDec(dt.Rows(intj)("Spares_Estimate"))
                    TotServiceE += CDbl(dt.Rows(intj)("Service_Estimate"))
                Next
                TotE = TotSpareE + TotServiceE
                strparam = strparam.Replace("TSpE", TotSpareE)
                strparam = strparam.Replace("TSeE", TotServiceE)
                strparam = strparam.Replace("TotE", TotE)
                strparam &= dbac.fn_concat("UpdatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDtTime(Session("offset")), 1)
                strparam &= dbac.fn_concat("Updated_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)

                ArParam.Add(strparam)
                ArSQL.Add("SP_00917_U_MRN")
                Dim strparamsplit() As String = strparam.Split("~")

                'If TotSpareE <= 0 Then
                '    strretval = "Caution: It seems you have double clicked, here after kindly click once."
                'End If
                'If strretval <> "" Then
                '    Return strretval
                'End If

                'Dim arDrItemDet() As Data.DataRow
                'arDrItemDet = dbac.fn_UpdateDetail_Dt_NDX(dt)

                'For inti = 0 To arDrItemDet.Length - 1
                For inti = 0 To dt.Rows.Count - 1
                    StrData = dbac.fn_concat("JobNo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("JobNo"), 1)
                    StrData &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("JobID"), 1) 'arDrItemDet(inti)("JobID")
                    StrData &= dbac.fn_concat("JobBranchID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("BranchID"), 1)
                    StrData &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("Finyear"), 1)
                    StrData &= strparamsplit(1) & "~" 'Job Date
                    StrData &= strparamsplit(2) & "~" 'Reference
                    StrData &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplitjobno(2), 1)
                    StrData &= strparamsplit(3) & "~" 'AssessorID
                    StrData &= strparamsplit(4) & "~" 'Job Type
                    StrData &= strparamsplit(5) & "~" 'Previous_Job_ID
                    StrData &= dbac.fn_concat("MachineReceiptNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strsplitjobno(1), 1)
                    StrData &= strparamsplit(0) & "~" 'MRN_ID
                    StrData &= dbac.fn_concat("MachineID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("Machine_id"), 1)
                    StrData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dt.Rows(inti)("Serialno"), 1)
                    StrData &= dbac.fn_concat("SparesEstimate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(inti)("Spares_Estimate"), 1)
                    StrData &= dbac.fn_concat("ServiceEstimate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(inti)("Service_Estimate"), 1)
                    StrData &= dbac.fn_concat("TotalEstimate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, CDbl(dt.Rows(inti)("Spares_Estimate")) + CDbl(dt.Rows(inti)("Service_Estimate")), 1)
                    StrData &= strparamsplit(12) & "~" 'DueDate
                    StrData &= strparamsplit(9) & "~" 'SecurityGuard
                    StrData &= strparamsplit(10) & "~" 'InPassNO
                    StrData &= dbac.fn_concat("Remarks", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dt.Rows(inti)("Remarks"), 1)
                    If dt.Rows(inti)("JobID") = 0 Then
                        StrData &= dbac.fn_concat("CreatedBy", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 1)
                        StrData &= dbac.fn_concat("UpdatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
                        StrData &= dbac.fn_concat("Updated_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)
                    Else
                        StrData &= dbac.fn_concat("CreatedBy", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 1)
                        StrData &= dbac.fn_concat("UpdatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDtTime(Session("offset")), 1)
                        StrData &= dbac.fn_concat("Updated_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)
                    End If
                    ArParam.Add(StrData)
                    ArSQL.Add("SP_00914_IU_MRNJob")


                    'shanthi 21-11-2008
                    'Dim dtcomplaints As New DataTable
                    'dtcomplaints = CType(HttpContext.Current.Session("SessComplaint"), System.Data.DataTable)

                    Dim arDrItemDet() As Data.DataRow
                    arDrItemDet = dbac.fn_UpdateDetail_Dt_NDX(dt)


                    StrData = ""
                    Dim strsplitCMP() As String
                    Dim strsplitJCMP() As String
                    strsplitCMP = dt.Rows(inti)("Spares_complaint").ToString.Split(",")
                    strsplitJCMP = dt.Rows(inti)("JobComplaintID").ToString.Split(",")

                    For intj = 0 To UBound(strsplitCMP)
                        If strsplitCMP(intj) <> "" Then
                            If strsplitJCMP(intj) = "" And strsplitCMP(intj) <> "" Then
                                StrData = dbac.fn_concat("JobComplaintID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1) 'arDrItemDet(inti)("JobID")
                            Else
                                StrData = dbac.fn_concat("JobComplaintID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplitJCMP(intj), 1) 'arDrItemDet(inti)("JobID")
                            End If
                            StrData &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("JobID"), 1)
                            StrData &= dbac.fn_concat("ComplaintID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplitCMP(intj), 0)
                            ArParam.Add(StrData)
                            ArSQL.Add("SP_00915_IU_MRNComplaint")
                        End If
                    Next

                    'shanthi 21-11-2008
                Next
            End If

            strResult = dbac.fn_sp_Execute(ArSQL, ArParam)
            If strResult <> "-1" Then
                Dim strTraID As String = dbac.fn_StrRetVal(strparam, "MachineReceiptID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.MRN, strTraID, strsplitjobno(1), 2) 'strsplitjobno(1) is VoucherNo
                sb_SessClear()
            End If

            If strResult = "-1" Then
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
    Sub sb_SessClear()
        HttpContext.Current.Session("SessMRNID" & "_" & Guidid) = Nothing
        'HttpContext.Current.Session("MachDelflag") = Nothing
        HttpContext.Current.Session("SessComplaintID" & "_" & Guidid) = Nothing
        If Not (Session("SessMRN" & "_" & Guidid) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("SessMRN" & "_" & Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessMRN" & "_" & Guidid) = dt
        End If

        If Not (Session("SessComplaint" & "_" & Guidid) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("SessComplaint" & "_" & Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessComplaint" & "_" & Guidid) = dt
        End If
    End Sub

    <WebMethod(EnableSession:=True)> _
    Public Function fnGetMachineList(ByVal searchtext As String) As String
        Dim ds As New DataSet
        Dim strparam As String = ""
        Dim cv As New ConvertDtToStr
        Dim ret As String = ""
        strparam = dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 0)
        ds = dbac.fn_sp_DataSetTblNm("SP_00912_s_Machine", strparam, "MAC")
        If Not ds Is Nothing Then
            ret = cv.ConvertDtToStr(ds.Tables("MAC"), "Name", "MachineID")
        End If
        Return ret
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnGetComplaintList(ByVal searchtext As String) As String
        Dim ds As New DataSet
        Dim strparam As String = ""
        Dim cv As New ConvertDtToStr
        Dim ret As String = ""
        strparam = dbac.fn_concat("ComplaintName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 0)
        ds = dbac.fn_sp_DataSetTblNm("SP_00912_s_Complaints", strparam, "CLA")
        If Not ds Is Nothing Then
            ret = cv.ConvertDtToStr(ds.Tables("CLA"), "Name", "ComplaintID")
        End If
        Return ret
    End Function

End Class
