Imports System.Data
Imports System.Xml

Partial Class General_SnoFileUploader
    Inherits System.Web.UI.Page
    Protected Sub btnUpload_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpload.Click
        Try
            Dim path As String
            Dim FolderPath As String = ConfigurationManager.AppSettings("TempFolder")
            Dim SessionName As String = ""
            Dim SerialAry() As String
            Dim ReadData() As String

            If Not Request.QueryString("SessNam") Is Nothing Then
                SessionName = Request.QueryString("SessNam")
            End If

            If FileSNoUpload.HasFile Then
                Dim fileExt As String = System.IO.Path.GetExtension(FileSNoUpload.FileName)
                If Not fileExt = ".txt" Then
                    If Not fileExt = ".csv" Then
                        lblFileErrMsg.Text = "Invalid Input format"
                        Exit Sub
                    End If
                End If

                path = Server.MapPath("~/")
                FileSNoUpload.SaveAs(path + "Temp/" + FileSNoUpload.FileName)
              
                ReadData = System.IO.File.ReadAllLines(path + "Temp/" + FileSNoUpload.FileName)
                If ReadData.Length > 0 Then
                    Session.Add(SessionName, ReadData)
                End If
                Page.ClientScript.RegisterClientScriptBlock(Me.GetType(), "load", "'<script language=javascript> CloseMe();</script>")
            Else
                lblFileErrMsg.Text = "File not found"
            End If

        Catch ex As Exception
            lblFileErrMsg.Text = ex.Message
        End Try
    End Sub
End Class
