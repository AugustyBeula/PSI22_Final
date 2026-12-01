Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols

<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class CurrencyService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    Dim dbac As New DBAccess.DBAccess
    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Try
            'strparam = strparam.Replace("EID", Session("ExecutiveID"))
            strparam = strparam.Replace("EID", Session("empid"))
            Return (dbac.fn_sp_Execute("SP_00101_i_Currency ", strparam))
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Try
            If Not (Session("Currencyflag") Is Nothing) Then
                Session("Currencyflag") = Nothing
            End If
            Return "1"
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    '<WebMethod(EnableSession:=True)> _
    'Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
    '    Try
    '        Return (dbac.fn_sp_Execute("SP_00104_d_Currency ", strparam))
    '    Catch ex As Exception
    '        Return "-1"
    '    End Try
    'End Function

    <WebMethod(EnableSession:=True)> _
       Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Try
            Return (dbac.fn_sp_Execute_Del("SP_00104_d_Currency ", strparam))
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Try
            ' strparam = strparam.Replace("EID", Session("ExecutiveID"))
            strparam = strparam.Replace("EID", Session("empid"))
            strparam = strparam.Replace("dbdt", DateTime.Now)
            Return (dbac.fn_sp_Execute("SP_00102_u_Currency ", strparam))
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return "0"
    End Function
End Class
