Imports System
Imports System.Drawing
Partial Class Masters_ImageEnlarger
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Request.QueryString("PImgURL") Is Nothing Then
            ImgEnlarge.ImageUrl = Request.QueryString("PImgURL")
        End If
    End Sub
End Class
