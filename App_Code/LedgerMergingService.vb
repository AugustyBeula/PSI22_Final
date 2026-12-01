Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.data

<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class LedgerMergingService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    Dim dbac As New DBAccess.DBAccess()
    Dim strerrmsg As String
    Dim ds As New DataSet
    Dim inti As Integer
    Dim dt As New System.Data.DataTable

    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Return ""
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Return ""
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Return ""
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Return ""
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return ""
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function GetLedgersList(ByVal SearchString As String) As String
        Try
            Dim ArSQL As New ArrayList
            Dim ArData As New ArrayList
            Dim ArTblNM As New ArrayList
            Dim strParam As String = ""
            Dim strReturn As String = ""

            strParam = dbac.fn_concat("Name", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, SearchString, 0)
            ArData.Add(strParam)
            ArSQL.Add("SP_FA_02111_S_LedgerSearchForLedgerMerging")
            ArTblNM.Add("LedgerMerging")

            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArData, ArTblNM)
            Dim cv As New ConvertDtToStr
            strReturn = cv.ConvertDtToStr(ds.Tables("LedgerMerging"), "Ledger", "FA_LedgerID")

            Return strReturn
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

End Class
