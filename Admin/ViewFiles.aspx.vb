
Imports System.Data.SqlClient
Imports System.Configuration
Imports System.Data
Imports iTextSharp.text.pdf.AcroFields
Imports System.IO

Partial Class Admin_ViewFiles
    Inherits System.Web.UI.Page
    Dim CurrentDate As String
    Dim strcon As String = ConfigurationManager.AppSettings("sqlConnection")
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        lbltitle.Text = "Unuploaded Files of " + Request.QueryString("Form")
        If Not IsPostBack Then
            LoadFiles()
            pnlexp.Style.Add("display", "none")
            ' btnUploadSelected.Style.Add("display", "none")
        End If
    End Sub

    Private Sub LoadFiles()

        Using con As New SqlConnection(strcon)
            Dim cmd As New SqlCommand("SELECT UF.FileID, UF.FileName, UF.FileHash, UF.FileContent,mE.Name as ExeName,UF.uploadedDate  FROM UploadedFiles UF Left Join mExecutives mE on mE.ExecutiveID=UF.ExecutiveID WHERE UF.ModuleID = @ModuleID  AND UF.BranchID = @BranchID  AND UF.Isused = @IsUsed", con)

            cmd.Parameters.Add("@ModuleID", SqlDbType.Int).Value = Convert.ToInt32(Request.QueryString("TransModID"))
            cmd.Parameters.Add("@BranchID", SqlDbType.Int).Value = Convert.ToInt32(Session("branchid"))
            cmd.Parameters.Add("@IsUsed", SqlDbType.Bit).Value = 0
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader()
                'RptFiles.DataSource = reader
                'RptFiles.DataBind()
            RptFiles.DataSource = reader
            RptFiles.DataBind()
            If RptFiles.Items.Count = 0 Then
                LblMessage.Text = "No file to Display !!!!!"
                LblMessage.Style.Add("color", "Black")
                LblMessage.CssClass = "lbl"
                End If


        End Using
    End Sub
    Protected Function ToBase64(value As Object) As String
        If value Is Nothing OrElse value Is DBNull.Value Then
            Return String.Empty
        End If

        Dim bytes As Byte() = CType(value, Byte())
        Return Convert.ToBase64String(bytes)
    End Function

    Protected Sub btnUploadSelected_Click(sender As Object, e As EventArgs)
        '    Dim conStr As String = ConfigurationManager.ConnectionStrings("MyDbConnection").ConnectionString
        Dim Filecontent As String
        CurrentDate = DateTime.Now.ToString()
        Dim isFirstChecked As Boolean = True  ' Track the first checked item
        Dim checkedCount As Integer = 0       ' Count checked items
        Using con As New SqlConnection(strcon)
            con.Open()


            ' First, count how many items are checked
            For Each item As RepeaterItem In RptFiles.Items
                Dim chk As CheckBox = CType(item.FindControl("chkSelect"), CheckBox)
                If chk IsNot Nothing AndAlso chk.Checked Then
                    checkedCount += 1
                End If
            Next
            If checkedCount = 0 Then
                '    Toast.Show(Me, "Select Files to upload!")
                LblMessage.Text = "Select Files to upload"
                LblMessage.Style.Add("color", "Red")
                LblMessage.CssClass = "lbl"
            Else


                For Each item As RepeaterItem In RptFiles.Items
                    Dim chk As CheckBox = CType(item.FindControl("chkSelect"), CheckBox)
                    Dim hdn As HiddenField = CType(item.FindControl("hdnFileID"), HiddenField)
                    Dim hid As HiddenField = CType(item.FindControl("hidFileName"), HiddenField)
                    Dim fileName As String = hid.Value
                    Dim hidhash As HiddenField = CType(item.FindControl("hidhash"), HiddenField)
                    Dim hashcode As String = hidhash.Value
                    'Dim hidfilecontent As HiddenField = CType(item.FindControl("hidfilecontent"), HiddenField)
                    '' If Not String.IsNullOrEmpty(hidfilecontent.Value) Then
                    'Filecontent = hidfilecontent.Value
                    '  End If
                    ' Dim hex As String = hidfilecontent.Value
                    'If Filecontent.StartsWith("0x") Then Filecontent = Filecontent.Substring(2) ' remove 0x if present

                    'Dim fileBytes As Byte() = Enumerable.Range(0, Filecontent.Length \ 2) _
                    '    .Select(Function(i) Convert.ToByte(Filecontent.Substring(i * 2, 2), 16)) _
                    '    .ToArray()

                    ' Decide PrimaryImg value
                    Dim primaryImgValue As Integer
                    If checkedCount = 1 Then
                        primaryImgValue = 1
                    Else
                        primaryImgValue = If(isFirstChecked, 1, 0)
                    End If


                    '   Dim fileBytes As Byte() = System.Text.UnicodeEncoding.Unicode.GetBytes(Filecontent)
                    Dim hidfilecontent As HiddenField = CType(item.FindControl("hidfilecontent"), HiddenField)
                    Dim fileBytes As Byte() = Convert.FromBase64String(hidfilecontent.Value)


                    Dim filetype As String = ""
                    If fileName.Contains(".pdf") Then
                        filetype = "application/pdf"
                    End If

                    If chk IsNot Nothing AndAlso chk.Checked AndAlso hdn IsNot Nothing Then
                        Dim fileId As Integer = Convert.ToInt32(hdn.Value)
                        Dim zeroInt As Integer = 0
                        Dim zeroBytes() As Byte = BitConverter.GetBytes(zeroInt)

                        ' Wrap Insert+Delete in a transaction
                        Using tran As SqlTransaction = con.BeginTransaction()
                            Try
                                ' Move data to tmImageProcessedManager
                                'Dim sqlInsert As String = " INSERT INTO tmImageProcessedManager (TransRefID) values(@id) "


                                'Dim cmdInsert As New SqlCommand(sqlInsert, con, tran)
                                'cmdInsert.Parameters.AddWithValue("@id", fileId)
                                '  cmdInsert.Parameters.AddWithValue("@ExecID", Session("ExecutiveID")) ' or current user ID

                                'cmdInsert.Parameters.AddWithValue("@TranReFID", Request.QueryString("id"))
                                'cmdInsert.Parameters.AddWithValue("@TransModID", Request.QueryString("TransModID"))
                                'cmdInsert.Parameters.AddWithValue("@ImgName", Request.QueryString("id"))
                                'cmdInsert.Parameters.AddWithValue("@PrimaryImg", Request.QueryString("id"))
                                'cmdInsert.Parameters.AddWithValue("@TranReFID", Request.QueryString("id"))
                                'cmdInsert.Parameters.AddWithValue("@TranReFID", )
                                'cmdInsert.Parameters.AddWithValue("@TranReFID", )
                                'cmdInsert.Parameters.AddWithValue("@TranReFID", )

                                Dim SQLcmd As SqlCommand = New SqlCommand("@", con, tran)
                                SQLcmd.CommandType = CommandType.StoredProcedure
                                Dim cmd1 As New SqlCommand("USP_10095_U_voucherImageReQuire", con, tran)
                                cmd1.CommandType = CommandType.StoredProcedure
                                '  Dim img As Byte = 0x00000000
                                SQLcmd.Parameters.AddWithValue("@ImgID", 0)
                                SQLcmd.Parameters.AddWithValue("@TransRefID", Request.QueryString("TransRefID"))
                                SQLcmd.Parameters.AddWithValue("@TransModID", Request.QueryString("TransModID"))
                                SQLcmd.Parameters.AddWithValue("@ImgName", fileName)
                                SQLcmd.Parameters.AddWithValue("@PrimaryImg", primaryImgValue)
                                SQLcmd.Parameters.AddWithValue("@OrgImgData", fileBytes)
                                SQLcmd.Parameters.AddWithValue("@ThmbImgData", fileBytes)
                                SQLcmd.Parameters.AddWithValue("@OrgImageht", "")
                                SQLcmd.Parameters.AddWithValue("@OrgImageWidth", "")
                                SQLcmd.Parameters.AddWithValue("@CreatedOn", CDate(CurrentDate))
                                SQLcmd.Parameters.AddWithValue("@Created_ExecutiveID", CInt(Session("empid")))
                                SQLcmd.Parameters.AddWithValue("@UpdatedOn", "")
                                SQLcmd.Parameters.AddWithValue("@Updated_ExecutiveID", "")
                                SQLcmd.Parameters.AddWithValue("@FileType", filetype)
                                SQLcmd.Parameters.AddWithValue("@PDFData", fileBytes)
                                SQLcmd.Parameters.AddWithValue("@hashcode", hashcode)

                                cmd1.Parameters.AddWithValue("@VoucherID", Request.QueryString("TransRefID"))

                                Dim ImgId As String = SQLcmd.ExecuteScalar()
                                cmd1.ExecuteScalar()



                                '        cmdInsert.ExecuteNonQuery()

                                ' Delete from original table
                                Dim sqlDelete As String = "UPDATE UploadedFiles SET IsUsed = 1  WHERE FileID=@id"
                                Dim cmdDelete As New SqlCommand(sqlDelete, con, tran)
                                cmdDelete.Parameters.AddWithValue("@id", hdn.Value)
                                cmdDelete.ExecuteNonQuery()

                                tran.Commit()
                                LblMessage.Text = "Uploaded Successfully !!!!!"
                                LblMessage.Style.Add("color", "Green")
                                LblMessage.CssClass = "lbl"
                            Catch ex As Exception
                                tran.Rollback()
                                LblMessage.Text = ex.Message.ToString
                                LblMessage.Style.Add("color", "Red")
                                LblMessage.CssClass = "lbl"
                                Return
                            End Try
                        End Using
                    End If
                Next
            End If
        End Using

        ' Refresh the file list
        LoadFiles()
    End Sub

End Class
