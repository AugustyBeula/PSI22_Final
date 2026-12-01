Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.data

<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class TaxArea
    Inherits System.Web.Services.WebService
    Implements ITDBCall

    Dim dbac As New DBAccess.DBAccess()
    Dim strerrmsg As String
    Dim ds As New DataSet
    Dim inti As Integer
    Dim dt As New System.Data.DataTable

    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Try
            strparam &= dbac.fn_concat("ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)
            'strparam &= dbac.fn_concat("EDate", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dbac.fn_LocalDtTime(Session("offset")), 0)
            Return (dbac.fn_sp_Execute("SP_01304_IU_TaxArea", strparam))
        Catch ex As Exception
            Return "-1"
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear

    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Try
            Return dbac.fn_sp_Execute("SP_01367_D_TaxArea", strparam)
            Return ""
        Catch ex As Exception
            Return "-1"
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Try
            strparam &= dbac.fn_concat("ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)
            'strparam &= dbac.fn_concat("EDate", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dbac.fn_LocalDtTime(Session("offset")), 0)
            Return dbac.fn_sp_Execute("SP_01304_IU_TaxArea", strparam)
        Catch ex As Exception
            Return "-1"
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView

    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function GetTaxAreaList(ByVal SearchString As String) As String
        Try
            Dim ArSQL As New ArrayList
            Dim ArData As New ArrayList
            Dim ArTblNM As New ArrayList
            Dim strParam As String = ""
            Dim strReturn As String = ""

            strParam = dbac.fn_concat("Name", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, SearchString, 0)
            ArData.Add(strParam)
            ArSQL.Add("SP_01303_S_TaxArea")
            ArTblNM.Add("TaxArea")

            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArData, ArTblNM)
            Dim cv As New ConvertDtToStr
            strReturn = cv.ConvertDtToStr(ds.Tables("TaxArea"), "Name", "TaxAreaID")

            Return strReturn
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
End Class