Imports System
Imports System.Data
Imports System.Configuration
Imports System.Collections
Imports System.Web
Imports System.Web.Security
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.Web.UI.WebControls.WebParts
Imports System.Web.UI.HtmlControls
Imports System.Web.UI.WebControls.Image
Imports System.Drawing.Image
Imports System.IO
Imports System.Data.SqlClient
Imports System.Data.OleDb
Imports DevExpress.Web


Partial Class Masters_Logo
    Inherits System.Web.UI.Page
    Dim UploadImageFolder As String
    Dim strcon As String = ConfigurationManager.AppSettings("sqlConnection")
    Dim Logobyte As Byte()
    Dim dbac As New ClsDBAccess.ClsDBAccess

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            If Not Page.IsPostBack Then
                lblErr.Text = ""
                btnUpdate.Style.Add("display", "none")
                UpnlLogo.Update()
            End If

            Me.ClientScript.RegisterStartupScript(Me.GetType(), "test", "<script language='javascript'>RequestHandlerload();</script>")

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub hidLogoImage_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidLogoImage.ValueChanged
        Try
            lblErr.Text = ""
            Dim filename As String = fileupload.FileName
            Dim path = Server.MapPath("~\Logo\") + filename
            fileupload.SaveAs(path)
            Logobyte = New Byte(fileupload.PostedFile.ContentLength - 1) {}
            Dim Logo As HttpPostedFile = fileupload.PostedFile
            Dim fs As New FileStream(path, FileMode.Open, FileAccess.Read)
            Logo.InputStream.Read(Logobyte, 0, CInt(fs.Length))
            fs.Read(Logobyte, 0, Convert.ToInt32(fs.Length))
            fs.Close()
            LogoPv.Visible = True

            'Prev Logo purpose'
            Dim m As MemoryStream = New MemoryStream()
            Dim Logoimage As System.Drawing.Image = System.Drawing.Image.FromFile(path)
            Logoimage.Save(m, Logoimage.RawFormat)
            Logoimage.Dispose()
            Logoimage = Nothing
            Dim imageBytes As Byte() = m.ToArray()
            Dim base64String As String = Convert.ToBase64String(imageBytes)
            Dim sign As String = Convert.ToBase64String(imageBytes, 0, imageBytes.Length)
            LogoPv.ImageUrl = "data:image/png;base64," + sign
            'Prev Logo purpose'

            'LogoPv.ImageUrl = path
            LogoPv.AlternateText = filename
            ViewState("Logobyte") = Logobyte
            btnUpdate.Style.Add("display", "block")
            UpnlLogo.Update()
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btnUpdate_Click(sender As Object, e As System.EventArgs) Handles btnUpdate.Click
        Try
            Dim con As SqlConnection = New SqlConnection(strcon)
            con.Open()
            Dim SQLcmd As SqlCommand = New SqlCommand("USP_S_50079_mCompaniesLogoUpdate", con)
            SQLcmd.CommandType = CommandType.StoredProcedure
            SQLcmd.Parameters.AddWithValue("@Logo", ViewState("Logobyte"))
            Dim intImageID As Integer = SQLcmd.ExecuteScalar()
            If CInt(intImageID) > 0 Then
                lblErr.Text = "Logo Conversion Saved Successfully"
                btnUpdate.Style.Add("display", "none")
                UpnlLogo.Update()
            End If
            con.Close()
        Catch ex As Exception

        End Try
    End Sub
End Class
