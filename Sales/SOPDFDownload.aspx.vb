Imports System.Data

Partial Class Sales_SOPDFDownload
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            Dim dt As New DataTable
            Dim GUid As String = Request.QueryString("Guid")
            dt = Session("TBLPDF" + "_" + GUid)
            Dim bytes As Byte()

            bytes = CType(dt.Rows(0)("PDFData"), Byte())
            Response.Clear()
            Response.Buffer = True
            Response.Charset = ""
            Response.Cache.SetCacheability(HttpCacheability.NoCache)
            Response.ContentType = "application/pdf"
            Response.AppendHeader("Content-Disposition", "attachment; filename=" + dt.Rows(0)("ImgName").ToString)
            Response.BinaryWrite(bytes)
            Response.Flush()
            Response.End()

        Catch ex As Exception

        End Try
    End Sub
End Class
