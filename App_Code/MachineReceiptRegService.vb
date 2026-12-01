Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
Imports System.IO

<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class MachineReceiptRegService
    Inherits System.Web.Services.WebService
    Dim dbac As New DBAccess.DBAccess

    <WebMethod(EnableSession:=True)> _
    Public Function fnMachines(ByVal searchtest As String) As String
        Try
            Dim ds As Data.DataSet
            Dim strData As String = ""
            Dim ret As String = ""
            strData = dbac.fn_concat("Machine", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0)
            ds = dbac.fn_sp_DataSetTblNm("RP_00090_S_Machines", strData, "Machines")
            Dim cv As New ConvertDtToStr
            ret = cv.ConvertDtToStr(ds.Tables("Machines"), "Name", "MachineID")
            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnAssessor(ByVal searchtest As String) As String
        Try
            Dim ds As Data.DataSet
            Dim strData As String = ""
            Dim ret As String = ""
            strData = dbac.fn_concat("Executive", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0)
            ds = dbac.fn_sp_DataSetTblNm("RP_00091_S_Assessor", strData, "Assesor")
            Dim cv As New ConvertDtToStr
            ret = cv.ConvertDtToStr(ds.Tables("Assesor"), "Name", "ExecutiveID")
            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

End Class
