Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Xml
Imports System.Data

<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class TestService
    Inherits System.Web.Services.WebService

    Dim objHTTP As MSXML.XMLHTTPRequest
    Dim objReturn As MSXML.DOMDocument
    Dim strStatus As String
    <WebMethod()> _
    Public Function HelloWorld() As String
        Return "Hello World"
    End Function
    <WebMethod(EnableSession:=True)> _
      Public Function fnView(ByVal strparam As String) As String
        Try
            Dim strData() As String
            If (strparam.Trim <> "") Then
                strData = strparam.Split("$")

                'Dim url As String = "http://61.95.194.70/wSMS2Web/SendSMS.aspx?UserName=ideatec&password=sts0987&MobileNo=919842803546,919842482331&SenderID=Ideatec&CDMAHeader=919842803546&Message=Testing From ASP.NET&isFlash=false"
                Dim url As String = "http://61.95.194.70/wSMS2Web/SendSMS.aspx?UserName=" & strData(0) & "&password=" & strData(1) & "&MobileNo=" & strData(2) & "&SenderID=" & strData(3) & "&CDMAHeader=" & strData(4) & "&Message=" & strData(5) & "&isFlash=false"

                objHTTP = New MSXML.XMLHTTPRequest
                '                objReturn = New MSXML.DOMDocument
                'Set up to post to our localhost server
                If (objHTTP Is Nothing) Then
                    Return "Error"
                End If

                'Set a standard SOAP/ XML header for the content-type
                '  objHTTP.setRequestHeader("Content-Type", "text/xml")

                objHTTP.open("get", url, True)
                objHTTP.onreadystatechange = fnSMSStatus()
                objHTTP.send()
                System.Threading.Thread.Sleep(6000)

            End If
            Return strStatus

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
   Function fnSMSStatus() As String
        Try

            If (objHTTP.readyState <> 4) Then
                Return Nothing
            End If
            If (objHTTP.status = 200) Then
                strStatus = objHTTP.responseText
            Else
                strStatus = "Error"
            End If


            Return strStatus
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
End Class
