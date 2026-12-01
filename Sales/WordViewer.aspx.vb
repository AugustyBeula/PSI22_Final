Imports System.IO
Imports System.Data
Imports DocumentFormat.OpenXml.Packaging
Imports OpenXmlPowerTools
Partial Class Sales_WordViewer
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            Dim GUid As String = Request.QueryString("Guid")
            Dim ImgID As String = Request.QueryString("ImgID")
            Dim form As String = Request.QueryString("Form")
            Dim RowIndex As String = Request.QueryString("Rowindex")

            Dim dt As DataTable
            dt = Session("docsTABLE" + "_" + GUid)
            Dim bytes As Byte()
            If form = 2 Then
                If Not dt Is Nothing Then
                    If ImgID = 0 Then
                        If RowIndex >= 0 AndAlso RowIndex < dt.Rows.Count Then
                            bytes = CType(dt.Rows(RowIndex)("OrgImgData"), Byte())
                        End If
                    Else
                        Dim dr() As DataRow = dt.Select("ImgId=" + ImgID)
                        If dr IsNot Nothing AndAlso dr.Count > 0 Then
                            bytes = CType(dr(0)("OrgImgData"), Byte())
                        End If
                    End If
                End If

            Else
                '   Session("TBLdocs" + "_" + GUid)
                Dim dt1 As DataTable = Session("TBLdocs" + "_" + GUid)

                bytes = CType(dt1.Rows(0)("OrgImgData"), Byte())
            End If


            Dim htmlData As String = ConvertWordToHtml(bytes)

            ' Escape for JS
            htmlData = htmlData.Replace("\", "\\") _
                               .Replace("'", "\'") _
                               .Replace(vbCrLf, "") _
                               .Replace(vbLf, "")

            ClientScript.RegisterStartupScript(Me.GetType(),
                "loadWord",
                "loadWordDoc('" & htmlData & "');",
                True)
        Catch ex As Exception

        End Try
    End Sub
    Public Sub WriteErrorLog(ex As Exception)
        Try
            Dim path As String = Server.MapPath("~/ErrorLog.txt")

            Dim message As String = "Date: " & DateTime.Now.ToString() & Environment.NewLine &
                                    "Message: " & ex.Message & Environment.NewLine &
                                    "StackTrace: " & ex.StackTrace & Environment.NewLine &
                                    "----------------------------------------" & Environment.NewLine

            System.IO.File.AppendAllText(path, message)
        Catch
            ' Avoid crash if logging fails
        End Try
    End Sub
    Public Sub WriteErrorLog(ex As String)
        Try
            Dim path As String = Server.MapPath("~/ErrorLog.txt")

            Dim message As String = "Date: " & DateTime.Now.ToString() & Environment.NewLine &
                                    "Message: " & ex & Environment.NewLine &
                                    "StackTrace: " & ex & Environment.NewLine &
                                    "----------------------------------------" & Environment.NewLine

            System.IO.File.AppendAllText(path, message)
        Catch
            ' Avoid crash if logging fails
        End Try
    End Sub
    Public Function ConvertWordToHtml(fileBytes As Byte()) As String

        ' ✅ Expandable stream
        Using ms As New MemoryStream()

            ms.Write(fileBytes, 0, fileBytes.Length)
            ms.Position = 0

            ' ✅ Open in ReadWrite mode
            Using doc As WordprocessingDocument = WordprocessingDocument.Open(ms, True)

                Dim settings As New WmlToHtmlConverterSettings() With {
                    .PageTitle = "Word Document",
                    .FabricateCssClasses = True,
                    .CssClassPrefix = "pt-",
                    .RestrictToSupportedLanguages = False,
                    .RestrictToSupportedNumberingFormats = False
                }

                Dim htmlElement As XElement =
                    WmlToHtmlConverter.ConvertToHtml(doc, settings)

                Return htmlElement.ToString(SaveOptions.DisableFormatting)

            End Using
        End Using

    End Function
End Class
