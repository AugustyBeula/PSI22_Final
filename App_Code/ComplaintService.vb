Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols

<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class ComplaintService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    Dim dbac As New DBAccess.DBAccess
    <WebMethod(EnableSession:=True)> _
     Public Overridable Overloads Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Try
            Return (dbac.fn_sp_Execute("SP_00042_I_MASComplaints", strparam))
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    '<WebMethod(EnableSession:=True)> _
    'Public Overridable Overloads Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
    '    Try
    '        Return (dbac.fn_sp_Execute("SP_00044_D_MASComplaints", strparam))
    '    Catch ex As Exception
    '        Return "-1"
    '    End Try
    'End Function
    <WebMethod(EnableSession:=True)> _
   Public Overridable Overloads Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Try
            Return (dbac.fn_sp_Execute_Del("SP_00044_D_MASComplaints", strparam))
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Overridable Overloads Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Try
            Return (dbac.fn_sp_Execute("SP_00043_U_MASComplaints", strparam))
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Overridable Overloads Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Try
            If Not (Session("complaintsflag") Is Nothing) Then
                Session("complaintsflag") = Nothing
            End If
            Return "1"
        Catch ex As Exception
            Return "-1"
        End Try

    End Function
    <WebMethod(EnableSession:=True)> _
    Public Overridable Overloads Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return "0"
    End Function
End Class
