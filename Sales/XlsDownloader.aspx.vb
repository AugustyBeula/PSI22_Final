Imports System.Data

Partial Class Sales_XlsDownloader
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            Dim GUid As String = Request.QueryString("Guid")
            If Request.QueryString("Req") = 1 Then


                Dim dt As New DataTable
                dt = Session("TBLXls" + "_" + Guid)
                Dim bytes As Byte()

                bytes = CType(dt.Rows(0)("OrgImgData"), Byte())
                Response.Clear()
                Response.Buffer = True
                Response.Charset = ""
                Response.Cache.SetCacheability(HttpCacheability.NoCache)
                Response.ContentType = "application/Xlsx"
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + dt.Rows(0)("ImgName").ToString)
                Response.BinaryWrite(bytes)
                Response.Flush()
                Response.End()
            Else


                Dim dt As New DataTable
                dt = Session("TBLdocs" + "_" + Guid)
                Dim bytes As Byte()

                bytes = CType(dt.Rows(0)("OrgImgData"), Byte())
                Response.Clear()
                Response.Buffer = True
                Response.Charset = ""
                Response.Cache.SetCacheability(HttpCacheability.NoCache)
                Response.ContentType = "application/docx"
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + dt.Rows(0)("ImgName").ToString)
                Response.BinaryWrite(bytes)
                Response.Flush()
                Response.End()

            End If
        Catch ex As Exception

        End Try
    End Sub
End Class
