Imports System.IO
Imports System.Data

Imports OfficeOpenXml

Imports System.Web.Script.Serialization
Imports System.ComponentModel
Imports OfficeOpenXml.Style
Imports Excel

Partial Class Sales_XlsViewer_1
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim dt As New System.Data.DataTable
        Dim GUid As String = Request.QueryString("Guid")
        Dim ImgID As String = Request.QueryString("ImgID")
        Dim form As String = Request.QueryString("Form")
        Dim RowIndex As String = Request.QueryString("Rowindex")
        Dim fileBytes As Byte()
        If form = 2 Then
            dt = Session("XlsTABLE" + "_" + GUid)

            If Not dt Is Nothing Then
                If ImgID = 0 Then
                    If RowIndex >= 0 AndAlso RowIndex < dt.Rows.Count Then

                        Dim bytes As Byte()
                        bytes = CType(dt.Rows(RowIndex)("OrgImgData"), Byte())
                        fileBytes = bytes
                        Session("ExcelBytes" + "_" + GUid) = fileBytes
                    End If
                Else
                    Dim dr() As DataRow = dt.Select("ImgId=" + ImgID)
                    If dr IsNot Nothing AndAlso dr.Count > 0 Then
                        Dim bytes As Byte()

                        bytes = CType(dr(0)("OrgImgData"), Byte())
                        fileBytes = bytes
                        Session("ExcelBytes" + "_" + GUid) = fileBytes
                    End If
                End If

            End If

        Else
            Dim dt1 As New System.Data.DataTable
            dt1 = Session("TBLXls" + "_" + GUid)
            Dim bytes As Byte()

            bytes = CType(dt1.Rows(0)("OrgImgData"), Byte())
            fileBytes = bytes
            Session("ExcelBytes" + "_" + GUid) = fileBytes

        End If

        'Dim jsonData As String = ExcelToJson(fileBytes)
        'ClientScript.RegisterStartupScript(Me.GetType(), "loadExcel", "loadExcelData(" & jsonData & ");", True)

        Dim jsonData As String = ExcelToJsonAllSheets(fileBytes)
        hdnExcelData.Value = jsonData
        'ClientScript.RegisterStartupScript(Me.GetType(),
        '    "loadExcel",
        '    "loadExcelSheets(" & jsonData & ");",
        '    True)

    End Sub
    Public Function ExcelToJsonAllSheets(fileBytes As Byte()) As String

        Dim result As New Dictionary(Of String, Object)()

        Using ms As New MemoryStream(fileBytes)
            Using package As New OfficeOpenXml.ExcelPackage(ms)

                For Each ws In package.Workbook.Worksheets

                    Dim sheetData As New List(Of List(Of Object))()
                    Dim images As New List(Of Object)

                    ' ================================
                    ' ✅ EXTRACT IMAGES
                    ' ================================
                    For Each pic In ws.Drawings

                        If TypeOf pic Is OfficeOpenXml.Drawing.ExcelPicture Then

                            Dim image As OfficeOpenXml.Drawing.ExcelPicture = CType(pic, OfficeOpenXml.Drawing.ExcelPicture)

                            Dim msImg As New MemoryStream()
                            image.Image.Save(msImg, image.Image.RawFormat)

                            Dim base64 As String = Convert.ToBase64String(msImg.ToArray())

                            images.Add(New With {
                                .row = image.From.Row,
                                .col = image.From.Column,
                                .base64 = base64
                            })

                        End If

                    Next
                    ' ================================
                    ' ✅ READ CELLS
                    ' ================================
                    If ws.Dimension IsNot Nothing Then

                        For row As Integer = 1 To ws.Dimension.End.Row

                            Dim rowData As New List(Of Object)

                            For col As Integer = 1 To ws.Dimension.End.Column

                                Dim cell = ws.Cells(row, col)

                                Dim cellObj As New Dictionary(Of String, Object)

                                ' VALUE
                                cellObj("value") = cell.Text

                                ' BACKGROUND COLOR
                                Try
                                    Dim bg = cell.Style.Fill.BackgroundColor.LookupColor()
                                    If Not String.IsNullOrEmpty(bg) Then
                                        cellObj("bg") = bg.Replace("#", "")
                                    End If
                                Catch
                                End Try

                                ' FONT COLOR
                                Try
                                    If cell.Style.Font.Color IsNot Nothing AndAlso
                                       cell.Style.Font.Color.Rgb IsNot Nothing Then

                                        cellObj("color") = cell.Style.Font.Color.Rgb
                                    End If
                                Catch
                                End Try

                                rowData.Add(cellObj)

                            Next

                            sheetData.Add(rowData)
                        Next

                    End If

                    ' FINAL OBJECT
                    Dim sheetObj As New Dictionary(Of String, Object)
                    sheetObj("data") = sheetData
                    sheetObj("images") = images

                    result(ws.Name) = sheetObj

                Next

            End Using
        End Using

        Dim serializer As New System.Web.Script.Serialization.JavaScriptSerializer()
        serializer.MaxJsonLength = Integer.MaxValue

        Return serializer.Serialize(result)

    End Function
End Class
