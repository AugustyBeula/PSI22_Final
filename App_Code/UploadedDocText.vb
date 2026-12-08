Imports System.IO
Imports System.Diagnostics
Imports System.Web

''' <summary>
''' Reads the text of an uploaded PDF / image keeping the page layout (columns stay apart),
''' which the PO header and item readers rely on.
'''   PDF with text  : Tools/Poppler/pdftotext.exe -layout
'''   scanned PDF    : Tools/Poppler/pdftoppm.exe (page 1, 250 dpi) + Tools/Tesseract (psm 4)
'''   image          : Tools/Tesseract (psm 4)
''' Temp files are written to the system temp folder (not the web root) and deleted afterwards.
''' </summary>
Public Class UploadedDocText

    Public Shared Function Read(ByVal fileBytes As Byte(), ByVal fileName As String, ByRef method As String) As String
        method = ""
        If fileBytes Is Nothing OrElse fileBytes.Length = 0 Then Return ""
        Dim work As String = Path.Combine(Path.GetTempPath(), "PSI_DocText_" & Guid.NewGuid().ToString("N"))
        Directory.CreateDirectory(work)
        Try
            Dim ext As String = Path.GetExtension(If(fileName, "")).ToLowerInvariant()
            If ext = "" Then ext = ".pdf"
            Dim src As String = Path.Combine(work, "doc" & ext)
            File.WriteAllBytes(src, fileBytes)

            If ext = ".pdf" Then
                Dim txt As String = Path.Combine(work, "doc.txt")
                RunTool(Tool("Poppler/pdftotext.exe"), "-layout -l 3 """ & src & """ """ & txt & """", 60000)
                Dim text As String = If(File.Exists(txt), File.ReadAllText(txt), "")
                If text.Replace(" ", "").Replace(vbLf, "").Replace(vbCr, "").Length > 200 Then
                    method = "PDF text"
                    Return text
                End If
                ' scanned PDF: first page to an image, then OCR
                RunTool(Tool("Poppler/pdftoppm.exe"), "-f 1 -l 1 -r 250 -png """ & src & """ """ & Path.Combine(work, "page") & """", 60000)
                Dim pages() As String = Directory.GetFiles(work, "page*.png")
                If pages.Length = 0 Then Return ""
                method = "OCR (scanned PDF)"
                Return Ocr(pages(0), work)
            End If

            method = "OCR (image)"
            Return Ocr(src, work)
        Catch ex As Exception
            method = "Error: " & ex.Message
            Return ""
        Finally
            Try
                Directory.Delete(work, True)
            Catch
            End Try
        End Try
    End Function

    Private Shared Function Ocr(ByVal imagePath As String, ByVal work As String) As String
        Dim outBase As String = Path.Combine(work, "ocr")
        RunTool(Tool("Tesseract/tesseract.exe"), """" & imagePath & """ """ & outBase & """ -l eng --psm 4", 120000)
        If File.Exists(outBase & ".txt") Then Return File.ReadAllText(outBase & ".txt")
        Return ""
    End Function

    ''' <summary>Folder holding Poppler/ and Tesseract/; defaults to ~/Tools of the web site.</summary>
    Public Shared ToolsRoot As String = Nothing

    Private Shared Function Tool(ByVal rel As String) As String
        If Not String.IsNullOrEmpty(ToolsRoot) Then Return Path.Combine(ToolsRoot, rel.Replace("/", "\"))
        Return HttpContext.Current.Server.MapPath("~/Tools/" & rel)
    End Function

    Private Shared Sub RunTool(ByVal exe As String, ByVal args As String, ByVal timeoutMs As Integer)
        If Not File.Exists(exe) Then Throw New FileNotFoundException("Tool not found", exe)
        Dim psi As New ProcessStartInfo(exe, args)
        psi.WorkingDirectory = Path.GetDirectoryName(exe)
        psi.UseShellExecute = False
        psi.CreateNoWindow = True
        psi.RedirectStandardOutput = True
        psi.RedirectStandardError = True
        Using p As Process = Process.Start(psi)
            ' read both streams before waiting, so a full pipe cannot block the tool
            Dim so As System.Threading.Tasks.Task(Of String) = p.StandardOutput.ReadToEndAsync()
            Dim se As System.Threading.Tasks.Task(Of String) = p.StandardError.ReadToEndAsync()
            If Not p.WaitForExit(timeoutMs) Then
                Try
                    p.Kill()
                Catch
                End Try
            End If
        End Using
    End Sub
End Class
