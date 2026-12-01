Imports System.Data
Partial Class Sales_SOPDFViewer
    Inherits System.Web.UI.Page

    '    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
    '        Try
    '            Dim dt As New DataTable
    '            dt = Session("TBLPDF")
    '            Dim bytes As Byte()
    '            bytes = CType(dt.Rows(0)("PDFData"), Byte())
    '            Dim base64String As String = Convert.ToBase64String(bytes)
    '            Dim pdfContent As String = "data:application/pdf;base64," + base64String + "#toolbar=0"
    '            'Dim Filename As String = dt.Rows(0)("ImgName").ToString()
    '            'pdfContent += ";filename=" + Filename
    '            '    Page.ClientScript.RegisterStartupScript(Me.GetType(), "OpenPDF", "document.getElementById('pdfPreview').src = '" & pdfContent & "';", True)
    '            Page.ClientScript.RegisterStartupScript(
    '    Me.GetType(),
    '    "OpenPDF",
    '    "window.open('" & pdfContent & "', '_blank');",
    '    True
    ')

    '        Catch ex As Exception

    '        End Try
    '    End Sub



    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        Try
            Dim GUid As String = Request.QueryString("Guid")
            Dim ImgID As String = Request.QueryString("ImgID")
            Dim form As String = Request.QueryString("Form")
            Dim RowIndex As String = Request.QueryString("Rowindex")

            If form = 2 Then

                Dim dt As DataTable = CType(Session("PDFTABLE" + "_" + GUid), DataTable)
                If ImgID <> 0 Then
                    Dim dr() As DataRow = dt.Select("ImgId=" + ImgID)

                    If dr IsNot Nothing AndAlso dr.Count > 0 Then
                        Dim bytes As Byte() = CType(dr(0)("PDFData"), Byte())

                        Response.Clear()
                        Response.ContentType = "application/pdf"
                        Response.AddHeader("content-disposition", "inline;filename=File.pdf")
                        Response.BinaryWrite(bytes)
                        Response.Flush()
                        Response.End()
                    Else
                        Response.Write("No PDF data found.")
                    End If

                Else
                    If RowIndex >= 0 AndAlso RowIndex < dt.Rows.Count Then

                        Dim bytes As Byte() = CType(dt.Rows(RowIndex)("PDFData"), Byte())

                        Response.Clear()
                        Response.ContentType = "application/pdf"
                        Response.AddHeader("content-disposition", "inline;filename=File.pdf")
                        Response.BinaryWrite(bytes)
                        Response.Flush()
                        Response.End()

                    Else
                        Response.Write("Invalid row index.")
                    End If

                End If
              

            Else
                Dim dt1 As DataTable = CType(Session("TBLPDF" + "_" + GUid), DataTable)

                If dt1 IsNot Nothing AndAlso dt1.Rows.Count > 0 Then
                    Dim bytes As Byte() = CType(dt1.Rows(0)("PDFData"), Byte())

                    Response.Clear()
                    Response.ContentType = "application/pdf"
                    Response.AddHeader("content-disposition", "inline;filename=File.pdf")
                    Response.BinaryWrite(bytes)
                    Response.Flush()
                    Response.End()
                Else
                    Response.Write("No PDF data found.")
                End If

            End If
        Catch ex As Exception
            Response.Write("Error: " & ex.Message)
        End Try
    End Sub
End Class
