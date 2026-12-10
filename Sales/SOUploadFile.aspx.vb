Imports System.Data
Imports System.Data.SqlClient

''' <summary>
''' Streams an uploaded Sales Order file (UploadedFiles, ModuleID 130) for the document panel
''' on the Sales Order page. Only for a signed-in user, and only files of the user's branch.
''' </summary>
Partial Class Sales_SOUploadFile
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Session("empid") Is Nothing Then
            Response.StatusCode = 403
            Response.End()
            Return
        End If
        Dim fileID As Integer
        If Not Integer.TryParse(Request.QueryString("FileID"), fileID) Then
            Response.StatusCode = 400
            Response.End()
            Return
        End If
        Dim name As String = "", bytes As Byte() = Nothing
        Using con As New SqlConnection(ConfigurationManager.AppSettings("sqlConnection"))
            Using cmd As New SqlCommand("SELECT FileName, FileContent FROM UploadedFiles WHERE FileID=@id AND BranchID=@b AND ModuleID=@m", con)
                cmd.Parameters.AddWithValue("@id", fileID)
                cmd.Parameters.AddWithValue("@b", CInt(Session("BranchID")))
                cmd.Parameters.AddWithValue("@m", SOUploadAutoFill.SALES_ORDER_MODULE)
                con.Open()
                Using rd As SqlDataReader = cmd.ExecuteReader()
                    If rd.Read() Then
                        name = rd.GetString(0)
                        If Not rd.IsDBNull(1) Then bytes = CType(rd(1), Byte())
                    End If
                End Using
            End Using
        End Using
        If bytes Is Nothing Then
            Response.StatusCode = 404
            Response.End()
            Return
        End If
        Dim ext As String = System.IO.Path.GetExtension(name).ToLowerInvariant()
        Dim ct As String = "application/octet-stream"
        Select Case ext
            Case ".pdf" : ct = "application/pdf"
            Case ".png" : ct = "image/png"
            Case ".jpg", ".jpeg" : ct = "image/jpeg"
        End Select
        Response.Clear()
        Response.ContentType = ct
        Response.AddHeader("Content-Disposition", "inline; filename=""" & System.IO.Path.GetFileName(name).Replace("""", "") & """")
        Response.AddHeader("X-Content-Type-Options", "nosniff")
        Response.BinaryWrite(bytes)
        Response.Flush()
        HttpContext.Current.ApplicationInstance.CompleteRequest()
    End Sub
End Class
