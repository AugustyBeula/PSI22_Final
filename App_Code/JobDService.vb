Imports System.Data
Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols

<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    <System.Web.Script.Services.ScriptService()> _
Public Class JobDService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    Dim dbac As New DBAccess.DBAccess
    Dim dt As New DataTable
    Dim strResult As String = ""
    Dim Guidid As String = ""
    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Return "-1"
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Return "-1"
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Try

            Dim strReturn As String
            Dim strTraNo() As String = strparam.Split("^")
            strparam = strTraNo(0)
            strReturn = (dbac.fn_sp_Execute("SP_00988_D_JobCardDet", strparam))
            If strReturn <> "-1" And strReturn = "1" Then
                Dim strTraID As String = dbac.fn_StrRetVal(strparam, "JobID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.JobCard, strTraID, strTraNo(1), 3)
            End If
            Return strReturn
        Catch ex As Exception
            Return "-1"
        End Try
' Return ""
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim StrData As String
        Dim inti As Int16
        Dim strTraNo() As String = strparam.Split("^")
        strparam = strTraNo(0)
        Guidid = strTraNo(2)
        Try

            If (Not HttpContext.Current.Session("SessJobDetailID" & "_" & Guidid) Is Nothing) Then
                Dim strMRNJdel As String
                Dim strDelsplit() As String
                strMRNJdel = CType(HttpContext.Current.Session("SessJobDetailID" & "_" & Guidid), String)
                If strMRNJdel.Trim <> "" Then
                    strDelsplit = strMRNJdel.Split(",")
                    For inti = 0 To UBound(strDelsplit)
                        strMRNJdel = dbac.fn_concat("JobComplaintID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDelsplit(inti), 0)
                        ArParam.Add(strMRNJdel)
                        ArSQL.Add("SP_00987_D_JobComplaint")
                    Next
                End If
            End If

            strparam &= dbac.fn_concat("UpdatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDtTime(Session("offset")), 1)
            strparam &= dbac.fn_concat("Updated_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)


            ArParam.Add(strparam)
            ArSQL.Add("sp_00985_u_JobCard")

            Dim strparamsplit() As String = strparam.Split("~")
            If (Not HttpContext.Current.Session("SessJobDetail" & "_" & Guidid) Is Nothing) Then
                dt = CType(HttpContext.Current.Session("SessJobDetail" & "_" & Guidid), System.Data.DataTable)
                Dim intj As Integer
                Dim arDrItemDet() As Data.DataRow
                arDrItemDet = dbac.fn_UpdateDetail_Dt_NDX(dt)

                For intj = 0 To arDrItemDet.Length - 1
                    StrData = dbac.fn_concat("JobComplaintID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, arDrItemDet(intj)("JobComplaintID"), 1)
                    StrData &= strparamsplit(0) & "~" 'dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "Detautonumid", 1) '"lDetautonumid"
                    StrData &= dbac.fn_concat("ComplaintID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, arDrItemDet(intj)("Complaint_Id"), 0)
                    ArParam.Add(StrData)
                    ArSQL.Add("SP_00986_IU_JOBComplaint")
                Next
            End If

            strResult = dbac.fn_sp_Execute(ArSQL, ArParam)
            If (strResult <> "-1" Or strResult <> "-100") And strResult = "1" Then
                Dim strTraID As String = dbac.fn_StrRetVal(strparam, "JobID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.JobCard, strTraID, strTraNo(1), 2)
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
        Return "-1"
    End Function

    Sub sb_SessClear()
        HttpContext.Current.Session("SessJobDetailID" & "_" & Guidid) = Nothing
        'HttpContext.Current.Session("JobCardflag") = Nothing
        If Not (Session("SessJobDetail" & "_" & Guidid) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("SessJobDetail" & "_" & Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessJobDetail" & "_" & Guidid) = dt
        End If
    End Sub


    ' Public Function fnGetComplaintList(ByVal searchtext As String) As String
    '    Dim ds As New DataSet
    '    Dim strparam As String = ""
    '    Dim cv As New ConvertDtToStr
    '    Dim ret As String = ""
    '    ds = dbac.fn_sp_DataSetTblNm("SP_00984_s_Complaint", strparam, "JOBD")
    '    If Not ds Is Nothing Then
    '        ret = cv.ConvertDtToStr(ds.Tables("JOBD"), "Name", "ComplaintID")
    '    End If
    '    Return ret
    'End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnGetComplaintList(ByVal searchtext As String) As String
        Dim ds As New DataSet
        Dim strparam As String = ""
        Dim cv As New ConvertDtToStr
        Dim ret As String = ""
        strparam = dbac.fn_concat("ComplaintName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 0)
        ds = dbac.fn_sp_DataSetTblNm("SP_00984_s_Complaint", strparam, "CLA")
        If Not ds Is Nothing Then
            ret = cv.ConvertDtToStr(ds.Tables("CLA"), "Name", "ComplaintID")
        End If
        Return ret
    End Function

End Class
