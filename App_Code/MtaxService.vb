Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols

<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class MtaxService
    Inherits System.Web.Services.WebService
    Implements ITDBCall

    Dim dbac As New DBAccess.DBAccess
    <WebMethod(EnableSession:=True)> _
Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        strparam = strparam.Replace("EID", HttpContext.Current.Session("empid")) 'Session("ExecutiveID"))
        strparam = strparam.Replace("empid", 1) ' HttpContext.Current.Session("empid"))
        strparam = strparam.Replace("dbdt", dbac.fn_LocalDtTime(Session("offset")))
        Return (dbac.fn_sp_Execute("sp_00021_i_mTax", strparam))
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Dim spnm As New ArrayList
        spnm.Add("SP_00024_d_mTax")
        Dim spdatanm As New ArrayList
        spdatanm.Add(strparam)
        Return (dbac.fn_sp_Execute(spnm, spdatanm))
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))
        strparam = strparam.Replace("dbdt", dbac.fn_LocalDtTime(Session("offset")))
        Dim spnm As New ArrayList
        spnm.Add("SP_00023_u_mTax")
        Dim spdatanm As New ArrayList
        spdatanm.Add(strparam)
        Return (dbac.fn_sp_Execute(spnm, spdatanm))
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Return ""
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return ""
    End Function
End Class
