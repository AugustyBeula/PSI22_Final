Imports Microsoft.VisualBasic
Imports System.Net.Mail
Imports System.Net
Imports System.IO

Public Class clsMail

    Public Function fnConvertGridToHTML(ByVal gvwReport As DataGrid) As String
        Dim SB As New StringBuilder
        Dim SW As New StringWriter(SB)
        Dim htmlTW As New HtmlTextWriter(SW)
        Dim strHTML As String = ""

        If Not gvwReport Is Nothing Then
            With gvwReport
                If (.Items.Count > 0) Then
                    .RenderControl(htmlTW)
                    strHTML = SB.ToString()
                    SB.Remove(0, strHTML.Length)
                    htmlTW.Flush()
                End If
            End With
        End If

        Return strHTML
    End Function

    Public Function sentmail(ByVal strMailFrom As String, ByVal strMailTo As String, ByVal strMailSubject As String, ByVal strMailBody As String, ByVal alAttachments As ArrayList) As Boolean
        Try
            If strMailTo <> "" Then
                Dim intLoop As Integer

                Dim MyMail As New MailMessage
                MyMail.From = New MailAddress(strMailFrom)
                MyMail.To.Add(strMailTo)
                MyMail.IsBodyHtml = True
                MyMail.Body = strMailBody
                MyMail.Subject = strMailSubject

                For intLoop = 0 To alAttachments.Count - 1
                    MyMail.Attachments.Add(New Attachment(alAttachments(intLoop)))
                Next intLoop

                Dim smtpclient As New SmtpClient
                smtpclient.EnableSsl = True
                smtpclient.Host = ConfigurationManager.AppSettings("Host")
                smtpclient.Port = ConfigurationManager.AppSettings("Port")
                smtpclient.Credentials = New NetworkCredential(ConfigurationManager.AppSettings("LoginUser"), ConfigurationManager.AppSettings("LoginPwd"))
                smtpclient.Send(MyMail)
                sentmail = True
            End If
        Catch ex As System.Exception
            Throw ex
        End Try
    End Function

    Public Function sentmail2(ByVal strMailFrom As String, ByVal strMailTo As String, ByVal strMailSubject As String, ByVal strMailBody As String) As Integer
        Try
            If strMailTo <> "" Then
                Dim MyMail As New MailMessage
                MyMail.From = New MailAddress(strMailFrom)
                MyMail.To.Add(strMailTo)
                MyMail.IsBodyHtml = True
                MyMail.Body = strMailBody
                MyMail.Subject = strMailSubject

                Dim smtpclient As New SmtpClient
                smtpclient.EnableSsl = True
                smtpclient.Send(MyMail)
                sentmail2 = 1
            End If
        Catch ex As System.Exception
            sentmail2 = 0
        End Try
    End Function

    'Govind New Function WithOut Mail Attachment
    Public Function SendMail_NoAttachment(ByVal strFromMail As String, ByVal strMailTo As String, ByVal strMailSubject As String, ByVal strMailBody As String) As Boolean
        Try
            If strMailTo <> "" Then
                Dim myMail As New MailMessage
                myMail.From = New MailAddress(strFromMail)
                myMail.To.Add(strMailTo)
                myMail.IsBodyHtml = True
                myMail.Body = strMailBody
                myMail.Subject = strMailSubject

                Dim smtpclient As New SmtpClient
                smtpclient.EnableSsl = True
                smtpclient.Host = ConfigurationManager.AppSettings("Host")
                smtpclient.Port = ConfigurationManager.AppSettings("Port")
                smtpclient.Credentials = New NetworkCredential(ConfigurationManager.AppSettings("LoginUser"), ConfigurationManager.AppSettings("LoginPwd"))
                smtpclient.Send(myMail)
                SendMail_NoAttachment = True
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Function
End Class