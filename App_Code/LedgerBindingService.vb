Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols

<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class LedgerBindingService
    Inherits System.Web.Services.WebService
    Implements ITDBCall

    Dim dbac As New DBAccess.DBAccess
    Dim strretval As String = ""

    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Try
            Dim strSplitParams() As String = Split(strparam, "~")
            Dim shtLoop As Short
            Dim alSQL As New ArrayList
            Dim alData As New ArrayList
            For shtLoop = 0 To strSplitParams.Length - 1
                Dim strSplit() As String = Split(strSplitParams(shtLoop), "^")
                If strSplit.Length > 0 Then
                    strparam = dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strSplit(1), 1)
                    strparam &= dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strSplit(0), 0)

                    alSQL.Add("SP_FA_01062_U_LedgerBindings")
                    alData.Add(strparam)
                End If
            Next

            Return (dbac.fn_sp_Execute(alSQL, alData))
        Catch ex As Exception
            Return "-1"
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Try
            Return ""
        Catch ex As Exception
            Return "-1"
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Try
            Return ""
        Catch ex As Exception
            Return "-1"
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Try
            Return ""
        Catch ex As Exception
            Return "-1"
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
       Return "0"
    End Function
End Class
