Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols

<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class RP_OpeningStockService
    Inherits System.Web.Services.WebService
    Dim dbac As New DBAccess.DBAccess
    <WebMethod(EnableSession:=True)> _
    Public Function GetDDData(ByVal BranchID As Long) As String
        Dim stringparam As String
        Dim intCount As Integer
        Dim ds As New Data.DataSet
        Dim strCat As String
        stringparam = "Branch$200$" & BranchID
        ds = dbac.fn_sp_DataSet("sp_00891_s_StockPoint", stringparam)
        strCat = ""
        If Not ds Is Nothing Then
            If ds.Tables(0).Rows.Count > 0 Then
                For intCount = 0 To ds.Tables(0).Rows.Count - 1
                    strCat &= "," & ds.Tables(0).Rows(intCount)("Name") & "~" & ds.Tables(0).Rows(intCount)("StockPointID")
                Next intCount
                strCat = strCat.Substring(1)
            End If
        End If
        Return strCat
    End Function
End Class
