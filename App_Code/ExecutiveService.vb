Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class ExecutiveService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    Dim dbac As New DBAccess.DBAccess

    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Try
            Dim strsplit() As String = strparam.Split("^")
            strparam = strsplit(0)
            Dim strpwd As String = fnencry(strsplit(1))
            strparam = strparam.Replace("pwd", strpwd)
            strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))
            Dim strdata As New ArrayList
            Dim strsp As New ArrayList
            strdata.Add(strparam)
            strsp.Add("SP_00123_i_Executives")
            Return (dbac.fn_InsMasDet_RetAutos(strsp, strdata))
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Try
            Return (dbac.fn_sp_Execute_Del("SP_00125_d_Executives", strparam))
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Try
            Dim strsplit() As String = strparam.Split("^")
            strparam = strsplit(0)
            Dim strpwd As String = fnencry(strsplit(1))
            strparam = strparam.Replace("pwd", strpwd)
            strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))
            strparam = strparam.Replace("dbdt", dbac.fn_LocalDtTime(Session("offset")))
            Return (dbac.fn_sp_Execute("SP_00124_u_Executives", strparam))
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Try
            If Not (Session("executiveflag") Is Nothing) Then
                Session("executiveflag") = Nothing
            End If
            Return "1"
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        'Try
        '    Dim ed As CMSClsEncryptDecrypt = New CMSClsEncryptDecrypt()
        '    Dim password As String = ed.GetEncryptedString(strparam)
        '    Return (password)
        'Catch ex As Exception
        '    Return "-1"
        'End Try
        Return "0"
    End Function

    Public Function fnencry(ByVal logpwd As String)
        Dim ed As CMSClsEncryptDecrypt = New CMSClsEncryptDecrypt()
        Dim password As String = ed.GetEncryptedString(logpwd)
        Return (password)
    End Function
End Class
