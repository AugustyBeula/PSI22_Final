Imports System
Imports System.Drawing
Partial Class FA_IMAGEDownloader
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If Not Request.QueryString("PImgURL") Is Nothing Then
            Dim url As String = Request.QueryString("PImgURL")
            Response.Clear()
            Response.ContentType = "application/octet-stream"
            Response.AddHeader("Content-Disposition", "attachment; filename=downloaded_image.jpg")
            Response.WriteFile(url)
            Response.End()

        End If
    End Sub
End Class
