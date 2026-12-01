Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols

<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class CustomerMergingService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    Dim dbac As New DBAccess.DBAccess
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd

    End Function

    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear

    End Function

    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete

    End Function

    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate

    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return ""
    End Function
    <WebMethod(EnableSession:=True)> _
        Public Function fn_GetSrcCustomerData(ByVal strparam As String) As String
        Try
            Dim ds As Data.DataSet
            Dim strCust As String = ""
            Dim strRetString As String = ""
            Dim intCustID As Integer = 0
            Dim intForm17 As Integer = 0

            strparam = dbac.fn_StrReplace(strparam, "BranchID", HttpContext.Current.Session("BranchID"))
            ds = dbac.fn_sp_DataSetTblNm("SP_10602_S_srcCustomerDetails", strparam, "srcCustomer")

            If Not ds Is Nothing Then
                If ds.Tables("srcCustomer").Rows.Count > 0 Then
                    strCust = ds.Tables("srcCustomer").Rows(0)("Customer")
                    intCustID = ds.Tables("srcCustomer").Rows(0)("CustomerID")
                    intForm17 = ds.Tables("srcCustomer").Rows(0)("Form17")
                End If
            End If
            strRetString = strCust & "^" & intCustID & "^" & intForm17
            Return strRetString
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fn_GetDesCustomerData(ByVal strparam As String) As String
        Try
            Dim ds As Data.DataSet
            Dim strCust As String = ""
            Dim strRetString As String = ""
            Dim intCustID As Integer = 0
            Dim intForm17 As Integer = 0

            strparam = dbac.fn_StrReplace(strparam, "BranchID", HttpContext.Current.Session("BranchID"))
            ds = dbac.fn_sp_DataSetTblNm("SP_10602_S_srcCustomerDetails", strparam, "desCustomer")

            If Not ds Is Nothing Then
                If ds.Tables("desCustomer").Rows.Count > 0 Then
                    strCust = ds.Tables("desCustomer").Rows(0)("Customer")
                    intCustID = ds.Tables("desCustomer").Rows(0)("CustomerID")
                    intForm17 = ds.Tables("desCustomer").Rows(0)("Form17")
                End If
            End If
            strRetString = strCust & "^" & intCustID & "^" & intForm17
            Return strRetString
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
End Class
