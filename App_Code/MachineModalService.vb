Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols

<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class MachineModalService
    Inherits System.Web.Services.WebService
    Implements ITDBCall

    Dim dbac As New DBAccess.DBAccess
    <WebMethod(EnableSession:=True)> _
      Public Overridable Overloads Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Try
            strparam = strparam.Replace("EID", Session("ExecutiveID"))
            strparam = strparam.Replace("empid", 1) ' HttpContext.Current.Session("empid"))
            strparam = strparam.Replace("dbdt", DateTime.Now)
            Return (dbac.fn_sp_Execute("SP_00031_i_MachineModal", strparam))
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Overridable Overloads Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Try
            Return (dbac.fn_sp_Execute_Del("SP_00035_d_MachineModal", strparam))
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Overridable Overloads Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Try
            strparam = strparam.Replace("EID", Session("ExecutiveID"))
            strparam = strparam.Replace("dbdt", DateTime.Now)
            strparam = strparam.Replace("empid", HttpContext.Current.Session("empid"))
            strparam = strparam.Replace("dbdt", DateTime.Now)
            Return (dbac.fn_sp_Execute("SP_00033_u_MachineModal", strparam))
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Try
            If Not (Session("MachineModalflag") Is Nothing) Then
                Session("MachineModalflag") = Nothing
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
