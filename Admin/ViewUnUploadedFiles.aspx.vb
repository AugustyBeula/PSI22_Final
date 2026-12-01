
Imports System.Data.SqlClient
Imports System.Configuration
Imports System.Data
Imports iTextSharp.text.pdf.AcroFields
Imports System.IO
Partial Class Admin_ViewUnUploadedFiles
    Inherits System.Web.UI.Page

    Dim CurrentDate As String
    Dim strcon As String = ConfigurationManager.AppSettings("sqlConnection")
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        lbltitle.Text = "Unuploaded Files "
        If Not IsPostBack Then
            LoadFiles()
            '  pnlexp.Style.Add("display", "none")
            ' btnUploadSelected.Style.Add("display", "none")
        End If
    End Sub

    Private Sub LoadFiles()

        Using con As New SqlConnection(strcon)
            Dim cmd As New SqlCommand("SELECT Row_number() Over(Order by UF.FileID) as Sno, UF.FileID, UF.FileName, UF.FileHash, UF.FileContent,mE.Name as ExeName,UF.uploadedDate as Date  FROM UploadedFiles UF Left Join mExecutives mE on mE.ExecutiveID=UF.ExecutiveID WHERE UF.ModuleID = @ModuleID  AND UF.BranchID = @BranchID  AND UF.Isused = @IsUsed", con)

            cmd.Parameters.Add("@ModuleID", SqlDbType.Int).Value = Convert.ToInt32(Request.QueryString("TransModID"))
            cmd.Parameters.Add("@BranchID", SqlDbType.Int).Value = Convert.ToInt32(Session("branchid"))
            cmd.Parameters.Add("@IsUsed", SqlDbType.Bit).Value = 0
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader()
            'RptFiles.DataSource = reader
            'RptFiles.DataBind()
            gv_ViewFiles.DataSource = reader
            gv_ViewFiles.DataBind()
           

        End Using
    End Sub
    Protected Sub gv_ViewFiles_CustomButtonCallback(sender As Object, e As DevExpress.Web.ASPxGridViewCustomButtonCallbackEventArgs)
        Try
            Dim grid As DevExpress.Web.ASPxGridView = CType(sender, DevExpress.Web.ASPxGridView)

            ' Check which button was clicked
            If e.ButtonID = "btnView" Then
                ' Get FileID and FileName for the clicked row
                Dim fileID As Integer = Convert.ToInt32(grid.GetRowValues(e.VisibleIndex, "FileID"))
                Dim fileName As String = Convert.ToString(grid.GetRowValues(e.VisibleIndex, "FileName"))
                Dim FileContent As String = Convert.ToString(grid.GetRowValues(e.VisibleIndex, "FileContent"))

                Dim fileBytes As Byte() = CType(grid.GetRowValues(e.VisibleIndex, "FileContent"), Byte())
                Session("PdfContent") = fileBytes



                If String.IsNullOrEmpty(fileName) Then
                    Throw New Exception("File name not found.")
                End If

                ' Get extension
                Dim extension As String = System.IO.Path.GetExtension(fileName).ToLower()

                ' Build redirect URL
                Dim url As String = ""
                If extension = ".pdf" Then
                    url = "../FA/PDFViewer.aspx?id=" & fileID & "&file=" & Server.UrlEncode(fileName) & "&Content=" & FileContent & "&Req=" & fileID & "&Guid=" & Request.QueryString("GIUDID") & "&parent=VoucherPage"
                ElseIf extension = ".jpg" Or extension = ".jpeg" Or extension = ".png" Then
                    url = "../Masters/ImageEnlarger.aspx?id=" & fileID & "&file=" & Server.UrlEncode(fileName) & "&Content=" & FileContent & "&Req=1"
                Else
                    Throw New Exception("Unsupported file type: " & extension)
                End If
                '  Response.Redirect(url)

                ' Use JS redirect to open new tab
                grid.JSProperties("cpRedirectUrl") = url
            End If

        Catch ex As Exception
            ' You can show an error or log it
            gv_ViewFiles.JSProperties("cpError") = ex.Message
        End Try
    End Sub

End Class
