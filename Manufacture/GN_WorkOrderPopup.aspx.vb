Imports System.Data
Partial Class Manufacture_GN_WorkOrderPopup
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim ds As New DataSet
    Dim strParam As String = ""

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'Session("PurchaseIndex") = "13"
        Session("ManufacturIndex") = 14

        If Not Request.QueryString("PropertyID") Is Nothing Then
            hidPropertyName.Value = Request.QueryString("PropertyID")
        End If
        If Not Request.QueryString("strDate") Is Nothing Then
            txt_Date.Value = Request.QueryString("strDate")
        End If
        If Not Request.QueryString("strCustomer") Is Nothing Then
            txt_CustomerID.Value = Request.QueryString("strCustomer")
        End If
        If Not Request.QueryString("strRateRights") Is Nothing Then
            hidRateOverri.Value = Request.QueryString("strRateRights")
        End If
        If LCase(hidPropertyName.Value) = "polybag" Then
            hidPropertyid.Value = 1
        ElseIf LCase(hidPropertyName.Value) = "rawmaterial" Then
            hidPropertyid.Value = 2
        ElseIf LCase(hidPropertyName.Value) = "hanger" Then
            hidPropertyid.Value = 3
        Else
            hidPropertyid.Value = 4
        End If
        If Not Page.IsPostBack Then
            hidGridFormatPOP.Value = dbac.fnFormatGridVer1("GD_WorkOrderPopup", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
            divItem.Style.Add("display", "none")
        End If
    End Sub

    Protected Sub btnSelect_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSelect.Click

    End Sub
End Class
