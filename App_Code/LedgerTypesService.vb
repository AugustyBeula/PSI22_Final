Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols

<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class LedgerTypesService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    Dim dbac As New DBAccess.DBAccess
    <WebMethod(EnableSession:=True)> _
   Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Try
            strparam &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)
            strparam = strparam.Replace("compid", HttpContext.Current.Session("companyid"))
            Return (dbac.fn_sp_Execute("SP_FA_01021_I_LedgerTypes", strparam))
        Catch ex As Exception
            Return "-1"
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
       Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Try
            Return (dbac.fn_sp_Execute_Del("SP_FA_01025_D_LedgerTypes", strparam))
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Try
            strparam &= dbac.fn_concat("updateddt", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDtTime(Session("offset")), 1)
            strparam &= dbac.fn_concat("updatedby", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)
            strparam = strparam.Replace("compid", HttpContext.Current.Session("companyid"))
            Return (dbac.fn_sp_Execute("SP_FA_01023_U_LedgerTypes", strparam))
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Try
            'If Not (Session("LedgerTypeflag") Is Nothing) Then
            '    Session("LedgerTypeflag") = Nothing
            'End If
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
