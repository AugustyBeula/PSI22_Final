Imports System.Data
Partial Class Admin_VasoolUploadHistory
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("isSupervisor") = False) Then
                Response.Redirect("../General/GN_Rights.aspx")
            End If
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btn_Export_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_Export.Click
        Try
            If cboExport.SelectedItem.Value = "1" Then
                gvexport_uploadhistory.WriteCsvToResponse()
            ElseIf cboExport.SelectedItem.Value = "2" Then
                gvexport_uploadhistory.WritePdfToResponse()
            End If
        Catch ex As Exception
        End Try
    End Sub
  
End Class
