Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
   <System.Web.Script.Services.ScriptService()> _
Public Class GroupAdministrationService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    'Dim dbac As New DBAccess.DBAccess
    Dim dbac As New ClsDBAccess.ClsDBAccess
    <WebMethod(EnableSession:=True)> _
   Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Return "0"
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Try
            If Not (Session("") Is Nothing) Then
                Session.Remove("")
            End If
            Return "1"
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Try
            'Dim STRDATA As String, ardata As New ArrayList
            'Dim strparamdel As String
            'Dim arsql As New ArrayList
            'Dim i As Int16
            'Dim strparamdata
            'Dim str
            'strparamdel = strparam(3)
            'If strparamdel <> "" Then
            '    Str = strparamdel.Split(",")
            '    For i = 0 To UBound(Str)
            '        strparamdel = dbac.fn_concat("UserGroupExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, str(i), 0)
            '        ardata.Add(strparamdel)
            '        arsql.Add("SP_00305_d_selectedgroup")
            '    Next
            'End If

            'Return (dbac.fn_sp_Execute("SP_00305_d_selectedgroup", strparam))
            Return "-1"
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Try
            Dim strparamsplit(), strparamdel, strparamadd As String
            Dim arsql, ardata As New ArrayList
            Dim strdel, stradd
            Dim i As Int16
            strparamsplit = strparam.Split("~")
            strparamdel = strparamsplit(2)
            strparamadd = strparamsplit(1)
            If strparamdel <> "" Then
                strdel = strparamdel.Split(",")
                For i = 1 To UBound(strdel)
                    strparamdel = dbac.fn_concat("UserGroupExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strdel(i), 0)
                    ardata.Add(strparamdel)
                    arsql.Add("SP_00305_d_selectedgroup")
                Next
            End If
            If strparamadd <> "" Then
                stradd = strparamadd.Split(",")
                For i = 1 To UBound(stradd)
                    strparamadd = strparamsplit(0) & "~"
                    strparamadd &= dbac.fn_concat("ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, stradd(i), 0)
                    ardata.Add(strparamadd)
                    arsql.Add("sp_00304_i_selectedgroup")
                Next
            End If

            Dim strresult As String = ""
            strresult = dbac.fn_sp_Execute(arsql, ardata)
            Return strresult
        Catch ex As Exception
            If ex.Message.Contains("Already Exists") Then
                Return ex.Message

            End If
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return "0"
    End Function
End Class
