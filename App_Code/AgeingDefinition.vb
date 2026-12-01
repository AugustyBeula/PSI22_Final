Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class AgeingDefinition
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    Dim dbac As New DBAccess.DBAccess
    Dim strResult As String = ""
    <WebMethod(EnableSession:=True)> _
       Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd

        Try
            If strparam = "" Then
                Return ""
            End If

            Dim ds As New DataSet
            Dim dt As System.Data.DataTable
            Dim STRDATA As String, ardata As New ArrayList
            Dim arsql As New ArrayList

            dt = CType(HttpContext.Current.Session("DT_Ageing"), System.Data.DataTable)

            If Not dt Is Nothing Then
                If dt.Rows.Count > 1 Then
                    strparam = dbac.fn_StrReplace(strparam, "CreatedOn", dbac.fn_LocalDt(HttpContext.Current.Session("offset")))
                    strparam = dbac.fn_StrReplace(strparam, "Created_ExecutiveID", HttpContext.Current.Session("empid"))
                    ardata.Add(strparam)
                    arsql.Add("USP_00001_IU_MasterAgeBuckets")
                    Dim i As Int16
                    Dim IntExistsFlag As Integer = 1

                    For i = 0 To dt.Rows.Count - 1

                        STRDATA = dbac.fn_concat("FA_AgeBucketID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)

                        If dt.Rows(i)("StartPeriod").ToString.Trim.StartsWith(">") Then
                            If i > 0 Then
                                STRDATA &= dbac.fn_concat("Start", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Convert.ToInt32(dt.Rows(i)("StartPeriod").ToString.Trim.Substring(2)) + 1, 1)
                            Else
                                STRDATA &= dbac.fn_concat("Start", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("StartPeriod").ToString.Trim.Substring(2), 1)
                            End If

                        Else
                            STRDATA &= dbac.fn_concat("Start", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("StartPeriod").ToString, 1)
                        End If
                        STRDATA &= dbac.fn_concat("End", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("EndPeriod"), 1)
                        'STRDATA &= dbac.fn_concat("CommissionPer", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, IIf(IsDBNull(dt.Rows(i)("CommissionSlab")), "", Trim(dt.Rows(i)("CommissionSlab"))), 1)

                        If dt.Rows(i)("Description") = "" Then
                            STRDATA &= dbac.fn_concat("Description", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, " > " & dt.Rows(i)("StartPeriod").ToString, 1)
                        Else
                            STRDATA &= dbac.fn_concat("Description", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dt.Rows(i)("Description"), 1)
                        End If

                        STRDATA &= dbac.fn_concat("ExistsFlag", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, IntExistsFlag, 0)

                        ardata.Add(STRDATA)
                        arsql.Add("USP_00002_IU_DetailAgeBuckets")
                        IntExistsFlag = 0
                    Next

                    strResult = dbac.fn_InsMasDet_RetAutos(arsql, ardata)


                    If (strResult.Trim <> "-1" And strResult.Trim <> "-100") Then
                        dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.AgeingDefinitionFA, strResult, strResult, 1)
                        sb_SessClear()
                    End If

                    'dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.AgeingDefinition, strResult, "", 1)
                    'sb_SessClear()

                    Return strResult
                End If
            Else
                MsgBox("No details to save", MsgBoxStyle.Information, "Agent_Commission Slab ")
            End If


        Catch ex As Exception
            Return "-1"
        End Try

    End Function
   
    <WebMethod(EnableSession:=True)> _
       Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Try
            Return (dbac.fn_sp_Execute_Del("USP_00003_D_AgeBucketsDetail", strparam))
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Try

            If strparam = "" Then
                Return ""
            End If

            Dim Dvaq() As Data.DataRow
            Dim intCnt As Integer
            Dim ds As New DataSet
            Dim strMessage As String
            Dim dt As System.Data.DataTable
            Dim STRDATA As String, ardata As New ArrayList
            Dim arsql As New ArrayList

            dt = CType(HttpContext.Current.Session("DT_Ageing"), System.Data.DataTable)

            strparam = dbac.fn_StrReplace(strparam, "UpdatedOn", dbac.fn_LocalDt(HttpContext.Current.Session("offset")))
            strparam = dbac.fn_StrReplace(strparam, "Updated_ExecutiveID", HttpContext.Current.Session("empid"))
            Dim sid As Integer = dbac.fn_StrRetVal(strparam, "FA_AgeBucketID")
            ardata.Add(strparam)
            arsql.Add("USP_00001_IU_MasterAgeBuckets")

            Dim i As Int16
            Dim IntExistsFlag As Integer = 1
            Dim sDesc As String
            For i = 0 To dt.Rows.Count - 1

                STRDATA = dbac.fn_concat("FA_AgeBucketID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, sid, 1)
                'STRDATA &= dbac.fn_concat("Start", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("StartPeriod").ToString.Trim.Substring(2), 1)
                If dt.Rows(i)("StartPeriod").ToString.Trim.StartsWith(">") Then
                    If i > 0 Then
                        STRDATA &= dbac.fn_concat("Start", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Convert.ToInt32(dt.Rows(i)("StartPeriod").ToString.Trim.Substring(2)) + 1, 1)
                    Else
                        STRDATA &= dbac.fn_concat("Start", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("StartPeriod").ToString.Trim.Substring(2), 1)
                    End If
                End If

                'STRDATA &= dbac.fn_concat("Start", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(i)("StartPeriod").ToString, 1)
                STRDATA &= dbac.fn_concat("End", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, IIf(IsDBNull(dt.Rows(i)("EndPeriod")), "", dt.Rows(i)("EndPeriod")), 1)
                STRDATA &= dbac.fn_concat("Description", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, IIf(IsDBNull(dt.Rows(i)("Description")), dt.Rows(i)("StartPeriod").ToString, dt.Rows(i)("Description")), 1)
                STRDATA &= dbac.fn_concat("ExistsFlag", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, IntExistsFlag, 0)
                ardata.Add(STRDATA)
                arsql.Add("USP_00002_IU_DetailAgeBuckets")
                IntExistsFlag = 0
            Next

            strResult = dbac.fn_sp_Execute(arsql, ardata)

            If (strResult.Trim = "1") And (strResult.Trim <> "-1" Or strResult.Trim <> "-100") Then
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.AgeingDefinitionFA, strResult, strResult, 2)
                sb_SessClear()
            End If

            Return strResult
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
      Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Try

            Session("AgeingDefinitionflag") = Nothing
            Return "1"
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
        Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return "0"
    End Function

    Sub sb_SessClear()

        HttpContext.Current.Session("DT_Ageing") = Nothing

        If Not (Session("DT_Ageing") Is Nothing) Then
            Dim dt As Data.DataTable
            dt = CType(Session("DT_Ageing"), Data.DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("DT_Ageing") = dt
        End If

    End Sub

End Class
