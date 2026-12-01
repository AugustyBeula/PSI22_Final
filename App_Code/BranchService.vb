Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data.OleDb
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class BranchService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    Dim dbac As New DBAccess.DBAccess
    Dim strretval As String = ""
    Dim strparam1 As String = ""
    Dim strBranchName As String
    Dim ds As System.Data.DataSet
    Dim strError As String
    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Try
            Dim arSQL As New ArrayList
            Dim arData As New ArrayList
            Dim Cmd As New OleDbCommand
            Dim Conn As New OleDbConnection
            

            Dim BranchNamesplit() As String = strparam.Split("~")
            strBranchName = BranchNamesplit(0)

            ds = dbac.fn_sp_DataSetTblNm("USP_50095_S_BranchLedgerNameDuplication", strBranchName, "LedgerDup")

            If Not ds Is Nothing Then
                If ds.Tables.Count > 0 Then
                    If ds.Tables("LedgerDup").Rows.Count > 0 Then
                        strError = ds.Tables("LedgerDup").Rows(0)("LedgerName")
                        Return strError
                    End If
                End If
            End If

            strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))

            arSQL.Add("SP_00011_I_Branches")
            arData.Add(strparam)
            strparam = ""
            'arSQL.Add("SP_10264_U_mxItemMaster")
            'arData.Add(strparam)

            strretval = dbac.fn_InsMasDet_RetAutos(arSQL, arData)

            'P.Panneer On 16-May-2009
            If strretval = "-1" Or strretval = "-100" Then
                Return strretval
            Else
                Conn.ConnectionString = ConfigurationManager.AppSettings("ConnectionInfo")
                Conn.Open()
                Cmd.Connection = Conn
                Cmd.CommandTimeout = "1000000"
                Cmd.CommandType = Data.CommandType.StoredProcedure
                Cmd.CommandText = "SP_10264_U_mxItemMaster"
                Cmd.ExecuteNonQuery()
                Conn.Close()
                Conn = Nothing
                Cmd = Nothing
                'Return (dbac.fn_sp_Execute("SP_10264_U_mxItemMaster", ""))
            End If

            Return strretval
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    '<WebMethod(EnableSession:=True)> _
    'Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
    '    Try
    '        Return (dbac.fn_sp_Execute("SP_00014_D_Branches", strparam))
    '    Catch ex As Exception
    '        Return "-1"
    '    End Try
    'End Function

    <WebMethod(EnableSession:=True)> _
       Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Try
            Return (dbac.fn_sp_Execute_Del("SP_00014_D_Branches", strparam))
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Try

            Dim BranchNamesplit() As String = strparam.Split("~")
            strBranchName = BranchNamesplit(0)

            ds = dbac.fn_sp_DataSetTblNm("USP_50095_S_BranchLedgerNameDuplication", strBranchName, "LedgerDup")

            If Not ds Is Nothing Then
                If ds.Tables.Count > 0 Then
                    If ds.Tables("LedgerDup").Rows.Count > 0 Then
                        strError = ds.Tables("LedgerDup").Rows(0)("LedgerName")
                        Return strError
                    End If
                End If
            End If

            strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))
            strparam = strparam.Replace("dbdt", dbac.fn_LocalDtTime(Session("offset")))
            Return (dbac.fn_sp_Execute("SP_00013_U_Branches", strparam))
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Try
            If Not (Session("branchflag") Is Nothing) Then
                Session("branchflag") = Nothing
            End If
            Return "1"
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return "0"
    End Function
End Class
