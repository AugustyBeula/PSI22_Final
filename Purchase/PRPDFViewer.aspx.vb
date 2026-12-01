Imports System.Data

Partial Class Purchase_POPDFViewer
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            Dim dt As New DataTable
            Dim GID As String = ""
            GID = Request.QueryString("hidGUID")
            dt = Session("TBLPDF" + "_" + GID)
            Dim bytes As Byte()
            bytes = CType(dt.Rows(0)("PDFData"), Byte())
            Dim base64String As String = Convert.ToBase64String(bytes)
            Dim pdfContent As String = "data:application/pdf;base64," + base64String + "#toolbar=0"
            'Dim Filename As String = dt.Rows(0)("ImgName").ToString()
            'pdfContent += ";filename=" + Filename
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "OpenPDF", "document.getElementById('pdfPreview').src = '" & pdfContent & "';", True)

        Catch ex As Exception

        End Try
    End Sub
End Class
