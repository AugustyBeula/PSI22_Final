Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols

' To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line.
' <System.Web.Script.Services.ScriptService()> _
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class FormPropertyDDLSService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    Dim dbac As New DBAccess.DBAccess
    Dim Guidid As String = ""
    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Try

        Catch ex As Exception
            Return "-1"
        End Try

    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Try
            Guidid = strparam
            If Not (Session("icddls" & "_" & Guidid) Is Nothing) Then
                Dim dt As Data.DataTable = CType(Session("icddls" & "_" & Guidid), Data.DataTable)
                dt.Rows.Clear()
                Session("icddls" & "_" & Guidid) = dt

            End If
            Return "1"
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Try

        Catch ex As Exception
            Return ex.Message
        End Try

    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Dim ardata As New ArrayList
        Dim arsql As New ArrayList
        Try
            Dim qtysplit() As String = strparam.Split("^")
            strparam = qtysplit(0)
            Guidid = qtysplit(1)
            Dim strparamdel As String
            Dim inti As Int16
            Dim strsplit As String()

            If (Not HttpContext.Current.Session("icddlsdel" & "_" & Guidid) Is Nothing) Then
                strparamdel = CType(HttpContext.Current.Session("icddlsdel" & "_" & Guidid), String)
                If strparamdel.Trim <> "" Then
                    strsplit = strparamdel.Split(",")
                    For inti = 0 To UBound(strsplit)
                        strparamdel = dbac.fn_concat("PropertyID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strparam, 1)
                        strparamdel &= dbac.fn_concat("Property_DDLID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(inti), 1)
                        strparamdel &= dbac.fn_concat("Value", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                        strparamdel &= dbac.fn_concat("Flag", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 0)
                        ardata.Add(strparamdel)
                        arsql.Add("USP_50112_IUD_FormPropertiesValues")
                    Next
                End If
            End If
            Dim Dv() As Data.DataRow, i As Int16

            Dim dt As Data.DataTable = CType(Session("icddls" & "_" & Guidid), Data.DataTable)

            Dv = dbac.fn_UpdateDetail_Dt_NDX(dt)

            For i = 0 To Dv.Length - 1

                strparamdel = dbac.fn_concat("PropertyID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strparam, 1)
                strparamdel &= dbac.fn_concat("Property_DDLID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(i)("Property_DDLID"), 1)
                strparamdel &= dbac.fn_concat("Value", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Dv(i)("Value"), 1)
                strparamdel &= dbac.fn_concat("Flag", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 0, 0)
                ardata.Add(strparamdel)
                arsql.Add("USP_50112_IUD_FormPropertiesValues")
            Next
            Dim strResult As String
            strResult = dbac.fn_sp_Execute(arsql, ardata)
            If strResult = "1" Then fnClear("")
            Return strResult
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return "0"
    End Function
End Class