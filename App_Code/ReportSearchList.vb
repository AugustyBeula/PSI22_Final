Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data

<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class ReportSearchList
    Inherits System.Web.Services.WebService
    Dim dbac As New DBAccess.DBAccess

    <WebMethod(EnableSession:=True)> _
    Public Function GetTaxAreaList(ByVal SearchString As String) As String
        Try
            Dim ArSQL As New ArrayList
            Dim ArData As New ArrayList
            Dim ArTblNM As New ArrayList
            Dim strParam As String = ""
            Dim strReturn As String = ""
            Dim ds As DataSet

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