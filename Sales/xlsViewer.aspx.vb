Imports System.IO
Imports System.Data

Imports OfficeOpenXml

Imports System.Web.Script.Serialization
Imports System.ComponentModel
Imports OfficeOpenXml.Style


Partial Class Sales_xlsViewer
    Inherits System.Web.UI.Page


    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim dt As New DataTable
        dt = Session("TBLXls")
        Dim bytes As Byte()

        bytes = CType(dt.Rows(0)("OrgImgData"), Byte())
        Dim fileBytes As Byte() = bytes
        Session("ExcelBytes") = fileBytes

        'Dim jsonData As String = ExcelToJson(fileBytes)
        'ClientScript.RegisterStartupScript(Me.GetType(), "loadExcel", "loadExcelData(" & jsonData & ");", True)

        Dim jsonData As String = ExcelToJsonAllSheets(fileBytes)
        hdnExcelData.Value = jsonData
        ClientScript.RegisterStartupScript(Me.GetType(),
            "loadExcel",
            "loadExcelSheets(" & jsonData & ");",
            True)

    End Sub

    Public Function ExcelToJsonAllSheets(fileBytes As Byte()) As String

        Dim result As New Dictionary(Of String, Object)()

        Using ms As New MemoryStream(fileBytes)
            Using package As New ExcelPackage(ms)

                For Each ws In package.Workbook.Worksheets

                    ' ✅ CHANGE HERE
                    Dim sheetData As New List(Of List(Of Object))()

                    If ws.Dimension IsNot Nothing Then
                        For row As Integer = 1 To ws.Dimension.End.Row

                            ' ✅ CHANGE HERE
                            Dim rowData As New List(Of Object)

                            For col As Integer = 1 To ws.Dimension.End.Column

                                Dim cell = ws.Cells(row, col)

                                Dim cellObj As New Dictionary(Of String, Object)
                                cellObj("value") = cell.Text

                                ' Background color
                                If cell.Style.Fill.PatternType <> ExcelFillStyle.None Then
                                    cellObj("bg") = cell.Style.Fill.BackgroundColor.Rgb
                                End If

                                ' Font color
                                If cell.Style.Font.Color IsNot Nothing Then
                                    cellObj("color") = cell.Style.Font.Color.Rgb
                                End If

                                rowData.Add(cellObj)   ' ✅ NOW WORKS

                            Next

                            sheetData.Add(rowData)
                        Next
                    End If

                    result(ws.Name) = sheetData
                Next

            End Using
        End Using

        Dim serializer As New System.Web.Script.Serialization.JavaScriptSerializer()
        Return serializer.Serialize(result)

    End Function
End Class

