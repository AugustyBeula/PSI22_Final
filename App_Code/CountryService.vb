Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class CountryService
    Inherits System.Web.Services.WebService
    Implements ITDBCall

    Dim dbac As New DBAccess.DBAccess
    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Try
            strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))
            Return (dbac.fn_sp_Execute("sp_00111_i_Country", strparam))
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    '<WebMethod(EnableSession:=True)> _
    'Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
    '    Try
    '        Return (dbac.fn_sp_Execute("SP_00112_d_Country", strparam))
    '    Catch ex As Exception
    '        Return "-1"
    '    End Try
    'End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Try
            Return (dbac.fn_sp_Execute_Del("SP_00112_d_Country", strparam))
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Try
            strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))
            strparam = strparam.Replace("dbdt", dbac.fn_LocalDtTime(Session("offset")))
            Return (dbac.fn_sp_Execute("SP_00113_u_Country", strparam))
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Try
            If Not (Session("Countryflag") Is Nothing) Then
                Session("Countryflag") = Nothing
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
