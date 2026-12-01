Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols

<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class SessionRefreshService
    Inherits System.Web.Services.WebService
    <WebMethod(EnableSession:=True)> _
     Public Function RefreshSession(ByVal ReqRandom As String) As String
        HttpContext.Current.Session("SessionRefresh") = ReqRandom
        Return ReqRandom
    End Function
End Class
