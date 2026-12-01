Imports System.Drawing
Imports System.Data
Imports DevExpress.XtraPrinting
Imports DevExpress.Utils
Imports DevExpress.Web
Imports DevExpress.Web.Export

Partial Class Usr_Ctrl_GRIDExport
    Inherits System.Web.UI.UserControl
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

        Catch ex As Exception
            Dim lblErrMsg As Label = CType(Me.FindControl("lblErrMsg"), Label)
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnExport_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnExport.Click
        Try
            Dim dt As New DataTable
            If Not Session("sessExporterName") Is Nothing Then
                gweExporter.GridViewID = Session("sessExporterName")
            Else
                Throw New ArgumentException("Invalid Exporter GridView SessionID")
            End If

            Dim gvwLink As New GridViewLink(gweExporter)
            Dim psPrintingSystem As New PrintingSystemBase

            Dim phfHeader As PageHeaderFooter = gvwLink.PageHeaderFooter
            phfHeader.Header.LineAlignment = BrickAlignment.Far
            phfHeader.Header.Font = New Font("Tahoma", 14, FontStyle.Bold Xor FontStyle.Underline)
            phfHeader.Footer.Font = New Font("Tahoma", 12, FontStyle.Bold)

            phfHeader.Header.Content.Add("")
            phfHeader.Header.Content.Add(hidReportName.Value)
            phfHeader.Header.Content.Add("")

            phfHeader.Footer.Content.Add("Printed on: " & Today)
            phfHeader.Footer.Content.Add("")
            phfHeader.Footer.Content.Add("Page [Page # of Pages #]")
            psPrintingSystem = gvwLink.CreatePS()

            psPrintingSystem.PageSettings.Landscape = True
            psPrintingSystem.Document.AutoFitToPagesWidth = 1
            Dim stream As New System.IO.MemoryStream()

            If cboExportOpt.SelectedItem.Value = "1" Then
                psPrintingSystem.ExportToCsv(stream)
                WriteToResponse("export", True, "csv", stream)
            ElseIf cboExportOpt.SelectedItem.Value = "2" Then
                psPrintingSystem.ExportToHtml(stream)
                WriteToResponse("export", True, "html", stream)
            ElseIf cboExportOpt.SelectedItem.Value = "3" Then
                psPrintingSystem.ExportToPdf(stream)
                WriteToResponse("export", True, "pdf", stream)
            ElseIf cboExportOpt.SelectedItem.Value = "4" Then
                psPrintingSystem.ExportToXls(stream)
                WriteToResponse("export", True, "xls", stream)
            End If
            stream.Close()

        Catch ex As Exception
            Dim lblErrMsg As Label = CType(Me.FindControl("lblErrMsg"), Label)
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub WriteToResponse(ByVal fileName As String, ByVal saveAsFile As Boolean, ByVal fileFormat As String, ByVal stream As System.IO.MemoryStream)
        Try
            If Page Is Nothing OrElse Page.Response Is Nothing Then
                Return
            End If
            Dim disposition As String
            If saveAsFile Then
                disposition = "attachment"
            Else
                disposition = "inline"
            End If
            Page.Response.Clear()
            Page.Response.Buffer = False
            Page.Response.AppendHeader("Content-Type", String.Format("application/{0}", fileFormat))
            Page.Response.AppendHeader("Content-Transfer-Encoding", "binary")
            Page.Response.AppendHeader("Content-Disposition", String.Format("{0}; filename={1}.{2}", disposition, fileName, fileFormat))
            Page.Response.BinaryWrite(stream.GetBuffer())
            Page.Response.End()
        Catch ex As Exception
            Dim lblErrMsg As Label = CType(Me.FindControl("lblErrMsg"), Label)
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

End Class
