Imports Microsoft.VisualBasic
Imports DBAccess.DBAccess
Imports System.Data
Imports System.Data.OleDb
Imports System.IO
Imports System.Security.Principal
Imports Microsoft.Office.Interop.Excel

Public Class clsExcelFormat
    Public Sub sbExcelStyle(ByVal strFileName As String, ByVal strPath As String, Optional ByVal strToFind As String = "", Optional ByVal intCnt As Integer = 0)
        Dim alAttachment As New ArrayList
        Try
            Dim xlApp As New Excel.Application
            Dim xlWorkBook As Excel.Workbook
            Dim xlWorkSheet As Excel.Worksheet
            Dim misValue As Object = System.Reflection.Missing.Value
            Dim xlWorkBooks As Excel.Workbooks = Nothing
            Dim xlWorkSheets As Excel.Sheets = Nothing
            xlApp = New Excel.ApplicationClass
            xlWorkBook = xlApp.Workbooks.Add(strFileName)
            xlWorkBooks = xlApp.Workbooks
            xlWorkSheets = xlWorkBook.Sheets
            For x As Integer = 1 To xlWorkSheets.Count
                Dim usedRowsCount As Integer = 0
                usedRowsCount = xlWorkSheets(x).UsedRange.Rows.Count
                If usedRowsCount > 1 Then
                    xlWorkSheet = CType(xlWorkSheets(x), Excel.Worksheet)
                    xlApp.Visible = False
                    xlApp.UserControl = True
                    xlApp.DisplayAlerts = False
                    xlWorkSheets(x).Rows(1).Font.Bold = True
                    xlWorkSheets(x).Range("A1:XFD1048576").Columns.AutoFit()
                    xlWorkSheets(x).Range("A1:XFD1048576").Rows.AutoFit()
                    If strToFind <> "" Then
                        Dim sTextToFind As String = strToFind
                        Dim ran As Excel.Range
                        Dim rw() As String
                        Dim rw1() As String
                        ran = xlWorkSheets(x).Cells.find(sTextToFind, , Excel.XlFindLookIn.xlValues, , Excel.XlSearchOrder.xlByRows, Excel.XlSearchDirection.xlPrevious)
                        If Not ran Is Nothing Then
                            rw = ran.Address.Split("$")
                            For i As Integer = 1 To rw(2)
                                Dim xlRange2 As Excel.Range
                                Dim strRange As String
                                strRange = "A" & CStr(i) & ":A1048576"
                                xlRange2 = xlWorkSheets(x).Range(strRange)
                                ran = xlRange2.Rows.Find(sTextToFind, , Excel.XlFindLookIn.xlValues, , Excel.XlSearchOrder.xlByRows, Excel.XlSearchDirection.xlNext)
                                rw1 = ran.Address.Split("$")
                                xlWorkSheets(x).Rows(rw1(2)).Font.Bold = True
                                If intCnt <> 0 Then
                                    xlWorkSheets(x).Rows(rw1(2) + intCnt).Font.Bold = True
                                End If
                                i = CInt(rw1(2))
                            Next
                        End If
                    End If
                ElseIf usedRowsCount = 1 Then
                    xlWorkSheets(x).Rows(1).Font.Bold = True
                    xlWorkSheets(x).Range("A1:XFD1048576").Columns.AutoFit()
                    xlWorkSheets(x).Range("A1:XFD1048576").Rows.AutoFit()
                End If
            Next
            strPath = strFileName.ToString().Replace("xlsx", "xlsx")
            xlWorkBook.SaveAs(strPath, Microsoft.Office.Interop.Excel.XlFileFormat.xlWorkbookDefault, Type.Missing, Type.Missing, False, False, Excel.XlSaveAsAccessMode.xlNoChange, Excel.XlSaveConflictResolution.xlLocalSessionChanges, Type.Missing, Type.Missing)
            xlWorkBook.Close()
            xlApp.Workbooks.Close()
            xlApp.Quit()
            misValue = Nothing
            xlWorkBook = Nothing
            xlWorkSheet = Nothing
            xlApp = Nothing
            alAttachment.Clear()
            alAttachment.Add(strPath)
            strPath = Nothing
        Catch ex As Exception

        Finally

        End Try
    End Sub
End Class
