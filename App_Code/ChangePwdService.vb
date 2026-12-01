Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
  <System.Web.Script.Services.ScriptService()> _
Public Class ChangePwdService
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
            Return (dbac.fn_sp_Execute("SP_00352_U_ExecPwd", strparam))
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Return "-1"
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Return "-1"
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Return "-1"
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return ""
    End Function
    Public Function fnencry(ByVal logpwd As String)
        Dim ed As CMSClsEncryptDecrypt = New CMSClsEncryptDecrypt()
        Dim password As String = ed.GetEncryptedString(logpwd)
        Return (password)
    End Function
    <WebMethod(EnableSession:=True)> _
Public Function GetAvailableUser(ByVal searchtext As String) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            astrData.Add(dbac.fn_concat("UserName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 0))
            astrSql.Add("SP_00351_S_Executive")
            astrtblnm.Add("AG")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
            Dim cv As New ConvertDtToStr, ret As String
            ret = cv.ConvertDtToStr(ds.Tables("AG"), "Executivename", "ExecutiveID")
            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
End Class
