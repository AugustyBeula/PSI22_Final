Imports System.Data
Imports System.Data.SqlClient
Imports System.Diagnostics
Imports System.Drawing
Imports System.IO
Imports System.Security.Cryptography
Imports iTextSharp.text.pdf
Imports iTextSharp.text.pdf.parser
Imports Microsoft.Office.Core

Partial Class Admin_A_DuplicationCheck
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim lngsearchlist As New SearchList
    Dim ds As New DataSet
    Dim strcon As String = ConfigurationManager.AppSettings("sqlConnection")
    ' In-memory store of image hashes (use DB in production)
    Private Property StoredHashes As List(Of String)
        Get
            If Session("StoredHashes") Is Nothing Then
                Session("StoredHashes") = New List(Of String)()
            End If
            Return CType(Session("StoredHashes"), List(Of String))
        End Get
        Set(value As List(Of String))
            Session("StoredHashes") = value
        End Set
    End Property

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        If Request.QueryString("ViewFileID") IsNot Nothing Then
            sb_ViewFile(Val(Request.QueryString("ViewFileID")))
            Exit Sub
        End If
        LblMessage.Text = ""
        sb_ModuleDet()
        If Not IsPostBack Then
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim strparam As String = ""

            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

            ' modRights.sb_aoptions(ArSQL, ArTblNm, ArParam, dbac.ModuleId)
            modRights.sb_aDefaultvalues(ArSQL, ArTblNm, ArParam, dbac.ModuleId)
            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            sb_Rights()
            StoredHashes = New List(Of String)()
            db_loaddropdown()
            sb_FillMissingGST()

            ' Sales > SO File Upload opens this page with ?Form=130 (Sales Order)
            If Request.QueryString("Form") = "130" AndAlso DdlFormList.Items.FindByValue("130") IsNot Nothing Then
                DdlFormList.SelectedValue = "130"
                DdlFormList.Enabled = False          ' locked: SO File Upload only uploads Sales Order files
                litPageTitle.Text = "SO File Upload"
            Else
                ' Finance > Bill Upload: vouchers only (Sales Order files go through Sales > SO File Upload)
                Dim so As ListItem = DdlFormList.Items.FindByValue("130")
                If so IsNot Nothing Then DdlFormList.Items.Remove(so)
                DdlFormList.SelectedValue = "150"
                DdlFormList.Enabled = False
            End If




            'ds = dbac.fn_sp_DataSet("RP_00172_S_FormName_PdfUpload", "")
            'dbac.sb_SelectInAssign(DdlFormList, "Name", "ModuleID", ds.Tables(0))
        End If

    End Sub
    Sub sb_Rights()

        Try
            If (ds.Tables("ModulesUserRights").Rows.Count > 0) Then
                dbac.ModuleName = ds.Tables("ModulesUserRights").Rows(0)("Name")
                Me.Title = ds.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If
            'If (Session("isSupervisor") = False) Then
            '    If (ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count = 0) Then
            '        Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))

            '    End If
            'End If

            If (Session("IsSupervisor") = False) Then
                If (ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                Else
                    HidRights.Value = dbac.fn_Get2DTString(ds.Tables("ModulesUserRights"), ds.Tables("ModulesUserRights1"), ds.Tables("ModulesUserRights2"), Session("isSupervisor"))
                    Dim strRights As String = HidRights.Value
                    Dim arRights = strRights.Split("_")
                    If (arRights(0).ToLower = "n") Then
                        Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                    End If
                    'If ds.Tables("ModulesUserRights1").Rows.Count > 0 Then

                    '    If ds.Tables("ModulesUserRights1").Rows(0)("New") = 0 Then
                    '        BtnUpload.Visible = False
                    '        Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))

                    '    Else
                    '        BtnUpload.Visible = True

                    '    End If
                    'ElseIf ds.Tables("ModulesUserRights2").Rows.Count > 0 Then
                    '    If ds.Tables("ModulesUserRights2").Rows(0)("New") = 0 Then
                    '        BtnUpload.Visible = False
                    '        Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))

                    '    Else
                    '        BtnUpload.Visible = True

                    '    End If
                End If


            End If

            '   sb_OptionalChanges(True)
        Catch ex As Exception

        End Try
    End Sub
    Sub sb_ModuleDet()
        Dim a = ModuleRights.ModuleEnumtype.FileUploader
        dbac.ModuleId = ModuleRights.ModuleEnumtype.FileUploader
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub
    Private Sub db_loaddropdown()
        Try
            Dim ds As DataSet
            Dim stringparam = ""
            ds = dbac.fn_sp_DataSet("RP_00170_S_Branches", stringparam)
            If Not ds Is Nothing Then
                dbac.sb_SelectInAssign(cboBranch, "Branch", "BranchID", ds.Tables(0))
                cboBranch.Items(0).Text = "All"
                cboBranch.SelectedValue = Session("BranchID")
            End If
        Catch ex As Exception
            ' lblErrMsg.Text = ex.Message
        End Try
    End Sub

    'Protected Sub BtnUpload_Click(sender As Object, e As EventArgs) Handles BtnUpload.Click
    '    Try
    '        If FileUpload1.HasFile Then
    '            Using con As New SqlConnection(strcon)
    '                con.Open()
    '                For Each postedFile As HttpPostedFile In FileUpload1.PostedFiles
    '                    ' Read uploaded file stream
    '                    Dim fileSize As Integer = FileUpload1.PostedFile.ContentLength
    '                    Dim fileExt As String = System.IO.Path.GetExtension(FileUpload1.FileName).ToLower
    '                    If fileSize > 1048576 Then

    '                        LblMessage.Text = "File size cannot be greater than 1 MB"
    '                        LblMessage.Style.Add("color", "Red")
    '                        Return
    '                    End If
    '                    ' Validate allowed file types
    '                    If fileExt <> ".pdf" AndAlso fileExt <> ".jpg" AndAlso fileExt <> ".jpeg" AndAlso fileExt <> ".png" Then
    '                        LblMessage.Text = "Invalid file type! Only PDF, JPG, PNG are allowed."
    '                        LblMessage.Style.Add("color", "Red")
    '                        Return
    '                    End If
    '                    Dim fileStream As Stream = FileUpload1.PostedFile.InputStream
    '                    Dim memStream As New MemoryStream()
    '                    fileStream.CopyTo(memStream)
    '                    memStream.Position = 0

    '                    ' Get hash (MD5 for example)
    '                    Dim hash As String = GetImageMD5Hash(memStream)
    '                    memStream.Position = 0 ' Reset stream after hashing

    '                    ' Check for duplicate in database
    '                    '     Dim conStr As String = ConfigurationManager.ConnectionStrings("sqlConnection").ConnectionString
    '                    '   Dim con As New SqlConnection(conStr)

    '                    Dim ds As New DataSet()
    '                    Dim cmdCheck As New SqlCommand("USP_S_FileDuplicationcheck", con)
    '                    cmdCheck.CommandType = CommandType.StoredProcedure
    '                    cmdCheck.Parameters.Add("@FileHash", SqlDbType.VarChar).Value = hash
    '                    ' cmdCheck.Parameters.AddWithValue("@hash", hash)
    '                    Dim StrErrmsg As String = ""
    '                    Dim da As New SqlDataAdapter(cmdCheck)
    '                    da.Fill(ds)
    '                    'Dim count As Integer = Convert.ToInt32(cmdCheck.ExecuteScalar())
    '                    If Not ds Is Nothing Then
    '                        If ds.Tables(0).Rows.Count > 0 Then
    '                            If ds.Tables(0).Rows(0)("Isused") = "1" Then
    '                                LblMessage.Text = "Duplicate file detected!" & "<br>" & "File already used in Branch : " & ds.Tables(0).Rows(0)("Branch") & "<br>" & " Pending Voucher File No : " & ds.Tables(0).Rows(0)("UploadedFilesNo")
    '                                LblMessage.Style.Add("color", "Red")
    '                                Return
    '                            End If

    '                            If ds.Tables(0).Rows(0)("Isused") = "2" Then

    '                                If Not IsDBNull(ds.Tables(0).Rows(0)("Branch")) Then
    '                                    StrErrmsg = "File already used in Branch : " & ds.Tables(0).Rows(0)("Branch") & "<br>"
    '                                End If

    '                                If Not IsDBNull(ds.Tables(0).Rows(0)("FA_VoucherId")) Then
    '                                    StrErrmsg += ds.Tables(0).Rows(0)("Vtype") & " Voucher No : " & ds.Tables(0).Rows(0)("VoucherNo") & "<br>"
    '                                End If

    '                                If Not IsDBNull(ds.Tables(0).Rows(0)("FA_VoucherId_Payment")) Then
    '                                    If ds.Tables(0).Rows(0)("FA_VoucherId_Payment") <> 0 Then
    '                                        StrErrmsg += ds.Tables(0).Rows(0)("VtypePV") & " Voucher No : " & ds.Tables(0).Rows(0)("PaymentVoucherNo") & "<br>"

    '                                    End If
    '                                End If

    '                                If Not IsDBNull(ds.Tables(0).Rows(0)("FA_VoucherID_TDS")) Then
    '                                    If ds.Tables(0).Rows(0)("FA_VoucherID_TDS") <> 0 Then
    '                                        StrErrmsg += ds.Tables(0).Rows(0)("VtypeTDS") & " Voucher No : " & ds.Tables(0).Rows(0)("TDSVoucherNo")

    '                                    End If
    '                                End If
    '                                LblMessage.Text = "Duplicate file detected!" & "<br>" & StrErrmsg
    '                                LblMessage.Style.Add("color", "Red")
    '                                Return
    '                            End If
    '                            LblMessage.Text = "Duplicate file detected!"
    '                            LblMessage.Style.Add("color", "Red")
    '                            Return

    '                        End If
    '                    End If
    '                    ' Insert file + hash into database
    '                    Dim cmdInsert As New SqlCommand("INSERT INTO UploadedFiles (BranchID,ModuleID,FileName, FileHash, FileContent, Isused,ExecutiveId,uploadedDate) VALUES (@BranchID,@ModuleID,@name, @hash, @content,@isused,@ExecutiveId,GETDATE())", con)
    '                    cmdInsert.Parameters.AddWithValue("@BranchID", cboBranch.SelectedValue)
    '                    cmdInsert.Parameters.AddWithValue("@ModuleID", DdlFormList.SelectedValue)
    '                    cmdInsert.Parameters.AddWithValue("@name", System.IO.Path.GetFileName(FileUpload1.FileName))
    '                    cmdInsert.Parameters.AddWithValue("@hash", hash)
    '                    cmdInsert.Parameters.AddWithValue("@content", memStream.ToArray()) ' Binary content
    '                    cmdInsert.Parameters.AddWithValue("@isused", 0)
    '                    cmdInsert.Parameters.AddWithValue("@ExecutiveId", Session("empid"))
    '                    cmdInsert.Parameters.AddWithValue("@Date", 0)


    '                    cmdInsert.ExecuteNonQuery()
    '                Next
    '            End Using

    '            LblMessage.Text = "File uploaded and stored successfully."
    '            LblMessage.Style.Add("color", "Green")

    '        Else
    '            LblMessage.Text = "Select File"
    '            LblMessage.Style.Add("color", "Red")
    '        End If
    '    Catch ex As Exception
    '        LblMessage.Text = "Error: " & ex.Message
    '        LblMessage.Style.Add("color", "Red")
    '    End Try
    '  End Sub


    ' =========================
    ' DUPLICATE CHECK
    ' 1. Same bytes (MD5)                                   -> blocked as duplicate
    ' 2. Same text, ignoring dates/times (>= 85% overlap)   -> ask user to confirm
    '    Same invoice number and (text >= 25% or pages within distance 10)
    '    -> ask user to confirm (same bill printed in another format; separate page scans of one bill stay apart)
    ' 3. Pages look alike (DCT pHash <= 4) and either side has no readable text,
    '    or text is 80-85% same (OCR misreads)              -> ask user to confirm
    ' Each file to confirm is listed with a link to view the matching uploaded file.
    ' =========================
    Private Const TextDupThreshold As Double = 0.85
    Private Const TextMaybeThreshold As Double = 0.8
    Private Const InvoiceTextMin As Double = 0.25
    Private Const InvoiceImageMaxDistance As Integer = 10
    Private Const MinTextWords As Integer = 20
    Private Const ImageDupMaxDistance As Integer = 4
    Private Const PendingKey As String = "DupCheckPendingUploads"

    Private Class DupCandidate
        Public FileID As Integer
        Public FileHash As String
        Public FileName As String
        Public Shingles As HashSet(Of String)   ' Nothing when the file has no usable text
        Public PageHashes As List(Of ULong)     ' one DCT pHash per page
        Public InvoiceNo As String              ' "" when not found
    End Class

    <Serializable>
    Private Class PendingUpload
        Public FileName As String
        Public FileBytes As Byte()
        Public Hash As String
        Public PerceptualHash As String
        Public ContentHash As String
        Public ExtractedText As String
        Public GSTNO As String
        Public SupplierName As String
        Public BranchID As String
        Public ModuleID As String
        Public PendingKey As String
        Public MatchFileID As Integer
        Public Message As String
    End Class

    Protected Sub BtnUpload_Click(sender As Object, e As EventArgs) Handles BtnUpload.Click
        Try

            If FileUpload1.HasFiles = False Then
                LblMessage.Text = "Select File"
                LblMessage.Style.Add("color", "Red")
                Exit Sub
            End If

            ClearPending()

            Dim SuccessCount As Integer = 0
            Dim ErrorMsg As String = ""
            Dim pending As New List(Of PendingUpload)

            Using con As New SqlConnection(strcon)
                con.Open()

                For Each postedFile As HttpPostedFile In FileUpload1.PostedFiles

                    Try
                        Dim fileSize As Integer = postedFile.ContentLength
                        Dim fileExt As String = System.IO.Path.GetExtension(postedFile.FileName).ToLower()
                        Dim fileName As String = System.IO.Path.GetFileName(postedFile.FileName)

                        ' File Size Validation
                        If fileSize > 1048576 Then
                            ErrorMsg &= fileName & " : File size cannot be greater than 1 MB<br/>"
                            Continue For
                        End If

                        ' File Type Validation
                        If fileExt <> ".pdf" AndAlso fileExt <> ".jpg" AndAlso fileExt <> ".jpeg" AndAlso fileExt <> ".png" Then
                            ErrorMsg &= fileName & " : Invalid file type<br/>"
                            Continue For
                        End If

                        ' Read Stream
                        Dim memStream As New MemoryStream()
                        postedFile.InputStream.CopyTo(memStream)
                        Dim fileBytes As Byte() = memStream.ToArray()
                        memStream.Position = 0
                        Dim hash As String = GetImageMD5Hash(memStream)

                        ' STEP 1: text, GST + page hashes
                        Dim info As PendingUpload = AnalyseFile(fileBytes, fileExt)
                        info.FileName = fileName
                        info.FileBytes = fileBytes
                        info.Hash = hash
                        info.BranchID = cboBranch.SelectedValue
                        ' SO File Upload (?Form=130): always Sales Order, whatever the (locked) list says
                        info.ModuleID = If(Request.QueryString("Form") = "130", "130", "150")

                        ' STEP 2: exact copy among files of the same GST
                        Dim usedMsg As String = GetUsedFileMessage(con, hash, info.GSTNO)
                        If usedMsg <> "" Then
                            ErrorMsg &= fileName & " - Duplicate file detected!<br/>" & usedMsg &
                                        GetViewFileLink(GetFileIDByHash(con, hash)) & "<br/>"
                            Continue For
                        End If

                        ' STEP 3: near-duplicate, only against files of the same GST / supplier
                        ' (loaded per file, so files saved earlier in this batch are included)
                        Dim candidates As List(Of DupCandidate) = LoadDupCandidates(con, info.GSTNO, info.SupplierName)
                        Dim newCandidate As DupCandidate = ToCandidate(0, hash, fileName, info.ExtractedText, info.ContentHash)
                        Dim dupMatch As DupCandidate = Nothing
                        Dim dupReason As String = ""
                        Dim imageMatch As DupCandidate = Nothing
                        Dim imageDistance As Integer = 0
                        FindNearDuplicate(candidates, newCandidate, dupMatch, dupReason, imageMatch, imageDistance)

                        Dim match As DupCandidate = If(dupMatch, imageMatch)
                        If match IsNot Nothing Then
                            Dim reason As String = If(dupMatch IsNot Nothing, "Looks like a duplicate: " & dupReason,
                                                      "Possible duplicate: pages look like")
                            info.PendingKey = Guid.NewGuid().ToString()
                            info.MatchFileID = match.FileID
                            info.Message = "<b>" & HttpUtility.HtmlEncode(fileName) & "</b> - " & reason & " " &
                                           HttpUtility.HtmlEncode(match.FileName) & "<br/>" &
                                           GetUsedFileMessage(con, match.FileHash)
                            pending.Add(info)
                            Continue For
                        End If

                        InsertUploadedFile(con, info)
                        SuccessCount += 1

                    Catch exFile As Exception
                        ErrorMsg &= postedFile.FileName & " : " & exFile.Message & "<br/>"
                    End Try

                Next

            End Using

            sb_BindPending(pending)
            ShowUploadResult(SuccessCount, ErrorMsg, "")

        Catch ex As Exception
            LblMessage.Text = "Error : " & ex.Message
            LblMessage.Style.Add("color", "Red")
        End Try
    End Sub

    Protected Sub BtnUploadAnyway_Click(sender As Object, e As EventArgs) Handles BtnUploadAnyway.Click
        Try
            Dim pending As List(Of PendingUpload) = TryCast(Session(PendingKey), List(Of PendingUpload))
            Dim SuccessCount As Integer = 0
            If pending IsNot Nothing Then
                Using con As New SqlConnection(strcon)
                    con.Open()
                    For Each info As PendingUpload In pending
                        InsertUploadedFile(con, info)
                        SuccessCount += 1
                    Next
                End Using
            End If
            ClearPending()
            ShowUploadResult(SuccessCount, "", "")
        Catch ex As Exception
            LblMessage.Text = "Error : " & ex.Message
            LblMessage.Style.Add("color", "Red")
        End Try
    End Sub

    Protected Sub BtnDiscard_Click(sender As Object, e As EventArgs) Handles BtnDiscard.Click
        ClearPending()
        LblMessage.Text = "Skipped the possible duplicate file(s)."
        LblMessage.Style.Add("color", "Red")
    End Sub

    ' Upload or Cancel for a single file in the confirm list
    Protected Sub RptPending_ItemCommand(source As Object, e As RepeaterCommandEventArgs) Handles RptPending.ItemCommand
        Try
            Dim pending As List(Of PendingUpload) = TryCast(Session(PendingKey), List(Of PendingUpload))
            If pending Is Nothing Then
                ClearPending()
                Exit Sub
            End If

            Dim info As PendingUpload = pending.Find(Function(p) p.PendingKey = e.CommandArgument.ToString())
            Dim SuccessCount As Integer = 0
            Dim ErrorMsg As String = ""
            If info IsNot Nothing Then
                If e.CommandName = "Upload" Then
                    Using con As New SqlConnection(strcon)
                        con.Open()
                        InsertUploadedFile(con, info)
                    End Using
                    SuccessCount = 1
                Else
                    ErrorMsg = HttpUtility.HtmlEncode(info.FileName) & " - Skipped.<br/>"
                End If
                pending.Remove(info)
            End If

            sb_BindPending(pending)
            ShowUploadResult(SuccessCount, ErrorMsg, "")
        Catch ex As Exception
            LblMessage.Text = "Error : " & ex.Message
            LblMessage.Style.Add("color", "Red")
        End Try
    End Sub

    ' Shows the files waiting for the user to confirm; hides the list when none are left
    Private Sub sb_BindPending(pending As List(Of PendingUpload))
        If pending Is Nothing OrElse pending.Count = 0 Then
            ClearPending()
            Exit Sub
        End If

        Session(PendingKey) = pending
        Dim dt As New DataTable()
        dt.Columns.Add("PendingKey", GetType(String))
        dt.Columns.Add("Message", GetType(String))
        dt.Columns.Add("MatchFileID", GetType(Integer))
        For Each info As PendingUpload In pending
            dt.Rows.Add(info.PendingKey, info.Message, info.MatchFileID)
        Next
        RptPending.DataSource = dt
        RptPending.DataBind()

        LblPendingNote.Visible = True
        BtnUploadAnyway.Visible = pending.Count > 1
        BtnDiscard.Visible = pending.Count > 1
    End Sub

    Private Sub ClearPending()
        Session.Remove(PendingKey)
        RptPending.DataSource = Nothing
        RptPending.DataBind()
        LblPendingNote.Visible = False
        BtnUploadAnyway.Visible = False
        BtnDiscard.Visible = False
    End Sub

    ' Streams an uploaded file so the user can compare it before confirming
    Private Sub sb_ViewFile(FileID As Integer)
        Dim bytes As Byte() = Nothing
        Dim fileName As String = ""
        Using con As New SqlConnection(strcon)
            Using cmd As New SqlCommand("SELECT FileName, FileContent FROM UploadedFiles WHERE FileID = @FileID", con)
                cmd.Parameters.Add("@FileID", SqlDbType.Int).Value = FileID
                con.Open()
                Using reader As SqlDataReader = cmd.ExecuteReader()
                    If reader.Read() AndAlso Not IsDBNull(reader("FileContent")) Then
                        fileName = reader("FileName").ToString()
                        bytes = DirectCast(reader("FileContent"), Byte())
                    End If
                End Using
            End Using
        End Using

        Response.Clear()
        If bytes Is Nothing Then
            Response.Write("File not found")
            Response.End()
        End If

        Dim contentType As String = "application/pdf"
        Select Case System.IO.Path.GetExtension(fileName).ToLower()
            Case ".jpg", ".jpeg"
                contentType = "image/jpeg"
            Case ".png"
                contentType = "image/png"
        End Select

        Response.Buffer = True
        Response.Charset = ""
        Response.Cache.SetCacheability(HttpCacheability.NoCache)
        Response.ContentType = contentType
        Response.AppendHeader("Content-Disposition", "inline; filename=""" & fileName.Replace("""", "") & """")
        Response.BinaryWrite(bytes)
        Response.Flush()
        Response.End()
    End Sub

    Private Function GetViewFileLink(FileID As Integer) As String
        If FileID <= 0 Then Return ""
        Return "<a href='A_DuplicationCheck.aspx?ViewFileID=" & FileID & "' target='_blank'>View uploaded file</a><br/>"
    End Function

    Private Function GetFileIDByHash(con As SqlConnection, fileHash As String) As Integer
        Using cmd As New SqlCommand("SELECT TOP 1 FileID FROM UploadedFiles WHERE FileHash = @FileHash ORDER BY FileID", con)
            cmd.Parameters.Add("@FileHash", SqlDbType.VarChar).Value = fileHash
            Dim result As Object = cmd.ExecuteScalar()
            Return If(result Is Nothing OrElse IsDBNull(result), 0, CInt(result))
        End Using
    End Function

    Private Sub ShowUploadResult(SuccessCount As Integer, ErrorMsg As String, WarnMsg As String)
        LblMessage.Text = ""
        If SuccessCount > 0 Then
            LblMessage.Text &= "<span style='color:green;'>" & SuccessCount & " File(s) uploaded successfully.</span><br/>"
        End If
        If ErrorMsg <> "" Then
            LblMessage.Text &= "<span style='color:red;'>" & ErrorMsg & "</span>"
        End If
        If WarnMsg <> "" Then
            LblMessage.Text &= "<span style='color:#b35c00;'>" & WarnMsg & "</span>"
        End If
    End Sub

    ' Where an earlier upload with this MD5 was used; "" when there is none
    ' gstNo limits the search to files of the same GST; "" searches all files
    Private Function GetUsedFileMessage(con As SqlConnection, fileHash As String, Optional gstNo As String = "") As String
        Dim ds As New DataSet()
        Using cmdCheck As New SqlCommand("USP_S_FileDuplicationcheck", con)
            cmdCheck.CommandType = CommandType.StoredProcedure
            cmdCheck.Parameters.Add("@FileHash", SqlDbType.VarChar).Value = fileHash
            cmdCheck.Parameters.Add("@GSTNO", SqlDbType.VarChar).Value = If(gstNo, "")
            Dim da As New SqlDataAdapter(cmdCheck)
            da.Fill(ds)
        End Using

        If ds.Tables.Count = 0 OrElse ds.Tables(0).Rows.Count = 0 Then
            Return ""
        End If

        Dim row As DataRow = ds.Tables(0).Rows(0)
        Dim StrErrmsg As String = ""
        If row("Isused").ToString() = "1" Then
            StrErrmsg = "File already used in Branch : " & row("Branch").ToString() & "<br/>"
            If Not IsDBNull(row("UploadedFilesNo")) AndAlso row("UploadedFilesNo") <> 0 Then
                StrErrmsg &= "  Voucher Approval  No : " & row("UploadedFilesNo") & "<br/>"
            End If
        ElseIf row("Isused").ToString() = "2" Then
            If Not IsDBNull(row("Branch")) Then
                StrErrmsg &= "File already used in Branch : " & row("Branch") & "<br/>"
            End If
            If Not IsDBNull(row("FA_VoucherId")) Then
                StrErrmsg &= row("Vtype").ToString() & " Voucher No : " & row("VoucherNo").ToString() & "<br/>"
            End If
            If Not IsDBNull(row("FA_VoucherId_Payment")) AndAlso row("FA_VoucherId_Payment") <> 0 Then
                StrErrmsg &= row("VtypePV").ToString() & " Voucher No : " & row("PaymentVoucherNo").ToString() & "<br/>"
            End If
            If Not IsDBNull(row("FA_VoucherID_TDS")) AndAlso row("FA_VoucherID_TDS") <> 0 Then
                StrErrmsg &= row("VtypeTDS").ToString() & " Voucher No : " & row("TDSVoucherNo").ToString() & "<br/>"
            End If
        Else
            StrErrmsg = "File already Uploaded in Branch : " & row("Branch").ToString() & "<br/>"
        End If
        Return StrErrmsg
    End Function

    Private Sub InsertUploadedFile(con As SqlConnection, info As PendingUpload)
        Using cmdInsert As New SqlCommand("INSERT INTO UploadedFiles (BranchID,ModuleID,FileName,FileHash,FileContent,Isused,ExecutiveId,uploadedDate,PerceptualHash,GSTNO,SupplierName,ExtractedText,ContentHash) VALUES (@BranchID,@ModuleID,@name,@hash,@content,@isused,@ExecutiveId,GETDATE(),@PerceptualHash,@GSTNO,@SupplierName,@ExtractedText,@ContentHash)", con)
            cmdInsert.Parameters.AddWithValue("@BranchID", info.BranchID)
            cmdInsert.Parameters.AddWithValue("@ModuleID", info.ModuleID)
            cmdInsert.Parameters.AddWithValue("@name", info.FileName)
            cmdInsert.Parameters.AddWithValue("@hash", info.Hash)
            cmdInsert.Parameters.AddWithValue("@content", info.FileBytes)
            cmdInsert.Parameters.AddWithValue("@isused", 0)
            cmdInsert.Parameters.AddWithValue("@ExecutiveId", Session("empid"))
            cmdInsert.Parameters.AddWithValue("@PerceptualHash", info.PerceptualHash)
            cmdInsert.Parameters.AddWithValue("@GSTNO", info.GSTNO)
            cmdInsert.Parameters.AddWithValue("@SupplierName", info.SupplierName)
            cmdInsert.Parameters.AddWithValue("@ExtractedText", info.ExtractedText)
            cmdInsert.Parameters.AddWithValue("@ContentHash", info.ContentHash)
            cmdInsert.ExecuteNonQuery()
        End Using
    End Sub

    ' Extracts text, GST, supplier and page hashes from an uploaded file
    Private Function AnalyseFile(fileBytes As Byte(), fileExt As String) As PendingUpload
        Dim info As New PendingUpload()
        Dim workFolder As String = System.IO.Path.Combine(System.IO.Path.GetTempPath(), Guid.NewGuid().ToString())
        Directory.CreateDirectory(workFolder)
        Try
            Dim filePath As String = System.IO.Path.Combine(workFolder, "upload" & fileExt)
            File.WriteAllBytes(filePath, fileBytes)

            info.ExtractedText = ExtractText(filePath)
            Dim invoice As InvoiceData = Parse(info.ExtractedText)
            info.GSTNO = invoice.GST
            info.SupplierName = invoice.SupplierName

            Dim pageImages As New List(Of String)
            If fileExt = ".pdf" Then
                Dim pageFolder As String = System.IO.Path.Combine(workFolder, "pages")
                Directory.CreateDirectory(pageFolder)
                ConvertPdfToImages(filePath, pageFolder)
                pageImages = Directory.GetFiles(pageFolder, "*.png").
                    OrderBy(Function(f) CInt(Regex.Match(System.IO.Path.GetFileNameWithoutExtension(f), "(\d+)$").Groups(1).Value)).ToList()
            Else
                pageImages.Add(filePath)
            End If

            Dim aHash As New StringBuilder()
            Dim pageHashes As New List(Of String)
            For Each imgPath As String In pageImages
                Using img As System.Drawing.Image = System.Drawing.Image.FromFile(imgPath)
                    aHash.Append(GetPHash(img))
                    pageHashes.Add(GetDctHash(img).ToString("x16"))
                End Using
            Next
            info.PerceptualHash = aHash.ToString()
            info.ContentHash = String.Join("|", pageHashes)
        Finally
            Try
                Directory.Delete(workFolder, True)
            Catch
            End Try
        End Try
        Return info
    End Function

    ' Stored files with the same GST (state code + PAN, so an OCR misread in the last characters still matches)
    ' or the same supplier name; all files when the new file has neither
    Private Function LoadDupCandidates(con As SqlConnection, gstNo As String, supplierName As String) As List(Of DupCandidate)
        Dim list As New List(Of DupCandidate)
        Dim gstKey As String = If(gstNo, "").Trim().ToUpper()
        If gstKey.Length >= 12 Then gstKey = gstKey.Substring(0, 12) Else gstKey = ""
        Using cmd As New SqlCommand("SELECT FileID, FileHash, FileName, ExtractedText, ContentHash FROM UploadedFiles " &
                                    "WHERE (ExtractedText IS NOT NULL OR ContentHash IS NOT NULL) " &
                                    "AND ((@GstKey = '' AND @Supplier = '') " &
                                    "OR (@GstKey <> '' AND LEFT(GSTNO, 12) = @GstKey) " &
                                    "OR (@Supplier <> '' AND SupplierName = @Supplier))", con)
            cmd.Parameters.Add("@GstKey", SqlDbType.VarChar).Value = gstKey
            cmd.Parameters.Add("@Supplier", SqlDbType.NVarChar).Value = If(supplierName, "").Trim()
            Using rd As SqlDataReader = cmd.ExecuteReader()
                While rd.Read()
                    list.Add(ToCandidate(CInt(rd("FileID")), rd("FileHash").ToString().Trim(), rd("FileName").ToString(),
                                         If(IsDBNull(rd("ExtractedText")), "", rd("ExtractedText").ToString()),
                                         If(IsDBNull(rd("ContentHash")), "", rd("ContentHash").ToString())))
                End While
            End Using
        End Using
        Return list
    End Function

    Private Shared Function ToCandidate(fileID As Integer, fileHash As String, fileName As String, text As String, contentHash As String) As DupCandidate
        Dim c As New DupCandidate()
        c.FileID = fileID
        c.FileHash = fileHash
        c.FileName = fileName
        c.Shingles = GetShingles(text)
        c.PageHashes = New List(Of ULong)
        For Each part As String In If(contentHash, "").Split("|"c)
            If part.Length = 16 Then c.PageHashes.Add(Convert.ToUInt64(part, 16))
        Next
        c.InvoiceNo = GetInvoiceNo(text)
        Return c
    End Function

    ' First "Inv No / Invoice Number / Bill No" value with a digit and at least 5 characters; "" when none
    Public Shared Function GetInvoiceNo(text As String) As String
        For Each m As Match In Regex.Matches(If(text, ""), "\b(?:inv(?:oice)?|bill)\s*\.?\s*(?:no|number|num|#)\b\.?\s*[:#\-]?\s*([A-Z0-9][A-Z0-9/\-]{2,24})", RegexOptions.IgnoreCase Or RegexOptions.Multiline)
            Dim v As String = m.Groups(1).Value.ToUpperInvariant()
            If v.Length >= 5 AndAlso Regex.IsMatch(v, "\d") Then Return v
        Next
        Return ""
    End Function

    Private Shared Sub FindNearDuplicate(candidates As List(Of DupCandidate), newFile As DupCandidate,
                                         ByRef dupMatch As DupCandidate, ByRef dupReason As String,
                                         ByRef imageMatch As DupCandidate, ByRef imageDistance As Integer)
        Dim bestScore As Double = 0
        imageDistance = Integer.MaxValue
        For Each c As DupCandidate In candidates
            Dim bothHaveText As Boolean = newFile.Shingles IsNot Nothing AndAlso c.Shingles IsNot Nothing
            Dim score As Double = 0
            If bothHaveText Then
                ' both have text: text decides
                score = Jaccard(newFile.Shingles, c.Shingles)
                If score >= TextDupThreshold AndAlso score > bestScore Then
                    bestScore = score
                    dupMatch = c
                    dupReason = "Content is " & (score * 100).ToString("0") & "% same as"
                End If
            End If

            ' same invoice number, printed differently: needs some text or layout in common
            If dupMatch Is Nothing AndAlso newFile.InvoiceNo <> "" AndAlso newFile.InvoiceNo = c.InvoiceNo AndAlso
               (score >= InvoiceTextMin OrElse PageDistance(newFile, c) <= InvoiceImageMaxDistance) Then
                dupMatch = c
                dupReason = "Same invoice no " & c.InvoiceNo & " as"
            End If

            ' no text on one side, or text close but not conclusive: check how the pages look
            If (Not bothHaveText OrElse (score >= TextMaybeThreshold AndAlso score < TextDupThreshold)) Then
                Dim dist As Integer = PageDistance(newFile, c)
                If dist <= ImageDupMaxDistance AndAlso dist < imageDistance Then
                    imageDistance = dist
                    imageMatch = c
                End If
            End If
        Next
    End Sub

    ' Largest per-page DCT pHash distance; Integer.MaxValue when page counts differ
    Private Shared Function PageDistance(a As DupCandidate, b As DupCandidate) As Integer
        If a.PageHashes.Count = 0 OrElse a.PageHashes.Count <> b.PageHashes.Count Then Return Integer.MaxValue
        Dim dist As Integer = 0
        For p As Integer = 0 To a.PageHashes.Count - 1
            dist = Math.Max(dist, HammingDistance(a.PageHashes(p), b.PageHashes(p)))
        Next
        Return dist
    End Function

    ' Lowercase, drop dates and times (print / download stamps), collapse whitespace
    Public Shared Function NormalizeText(text As String) As String
        Dim s As String = If(text, "").ToLowerInvariant()
        s = Regex.Replace(s, "\b\d{1,2}[-/.](\d{1,2}|[a-z]{3,9})[-/.]\d{2,4}\b", " ")
        s = Regex.Replace(s, "\b\d{1,2}:\d{2}(:\d{2})?\s*(am|pm)?\b", " ")
        Return Regex.Replace(s, "\s+", " ").Trim()
    End Function

    ' 3-word shingles of the normalised text; Nothing when there is too little text to compare
    Public Shared Function GetShingles(text As String) As HashSet(Of String)
        Dim words() As String = NormalizeText(text).Split(" "c)
        If words.Length <= MinTextWords Then Return Nothing
        Dim s As New HashSet(Of String)
        For i As Integer = 0 To words.Length - 3
            s.Add(words(i) & " " & words(i + 1) & " " & words(i + 2))
        Next
        Return s
    End Function

    Public Shared Function Jaccard(a As HashSet(Of String), b As HashSet(Of String)) As Double
        Dim inter As Integer = 0
        For Each x As String In a
            If b.Contains(x) Then inter += 1
        Next
        Return inter / (a.Count + b.Count - inter)
    End Function

    Public Shared Function HammingDistance(a As ULong, b As ULong) As Integer
        Dim x As ULong = a Xor b
        Dim n As Integer = 0
        While x <> 0UL
            x = x And (x - 1UL)
            n += 1
        End While
        Return n
    End Function

    ' Standard DCT pHash: 32x32 grayscale -> DCT -> top-left 8x8 compared with its median -> 64 bits
    Public Shared Function GetDctHash(img As System.Drawing.Image) As ULong
        Dim px(31, 31) As Double
        Using bmp As New Bitmap(32, 32)
            Using g As Graphics = Graphics.FromImage(bmp)
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic
                g.DrawImage(img, 0, 0, 32, 32)
            End Using
            For y As Integer = 0 To 31
                For x As Integer = 0 To 31
                    Dim c As Color = bmp.GetPixel(x, y)
                    px(y, x) = 0.299 * c.R + 0.587 * c.G + 0.114 * c.B
                Next
            Next
        End Using

        Dim d(7, 7) As Double
        For u As Integer = 0 To 7
            For v As Integer = 0 To 7
                Dim s As Double = 0
                For y As Integer = 0 To 31
                    For x As Integer = 0 To 31
                        s += px(y, x) * Math.Cos((2 * y + 1) * u * Math.PI / 64) * Math.Cos((2 * x + 1) * v * Math.PI / 64)
                    Next
                Next
                d(u, v) = s
            Next
        Next

        Dim vals As New List(Of Double)
        For u As Integer = 0 To 7
            For v As Integer = 0 To 7
                If Not (u = 0 AndAlso v = 0) Then vals.Add(d(u, v))
            Next
        Next
        vals.Sort()
        Dim median As Double = vals(vals.Count \ 2)

        Dim h As ULong = 0UL
        Dim bit As Integer = 0
        For u As Integer = 0 To 7
            For v As Integer = 0 To 7
                If d(u, v) > median Then h = h Or (1UL << bit)
                bit += 1
            Next
        Next
        Return h
    End Function

    ' Fills GST / supplier from the stored text for files saved without them, or with our own GST
    ' (saved by the older GST check). No OCR, so it runs quickly; finds nothing once all rows are filled.
    Private Sub sb_FillMissingGST()
        Try
            Using con As New SqlConnection(strcon)
                con.Open()
                Dim rows As New DataTable()
                Using cmd As New SqlCommand("SELECT FileID, ExtractedText FROM UploadedFiles WHERE ExtractedText IS NOT NULL AND (GSTNO IS NULL OR GSTNO IN ('" & String.Join("','", excludedGST) & "'))", con)
                    Dim da As New SqlDataAdapter(cmd)
                    da.Fill(rows)
                End Using
                For Each row As DataRow In rows.Rows
                    Dim invoice As InvoiceData = Parse(row("ExtractedText").ToString())
                    Using upd As New SqlCommand("UPDATE UploadedFiles SET GSTNO=@GSTNO, SupplierName=@SupplierName WHERE FileID=@id", con)
                        upd.Parameters.AddWithValue("@GSTNO", invoice.GST)
                        upd.Parameters.AddWithValue("@SupplierName", invoice.SupplierName)
                        upd.Parameters.AddWithValue("@id", row("FileID"))
                        upd.ExecuteNonQuery()
                    End Using
                Next
            End Using
        Catch ex As Exception
        End Try
    End Sub


    Public Function ExtractTextFromPdf(filePath As String) As String
        Dim text As New StringBuilder()
        Using reader As New PdfReader(filePath)
            For i As Integer = 1 To reader.NumberOfPages
                text.Append(PdfTextExtractor.GetTextFromPage(reader, i))
                text.AppendLine()
            Next
        End Using
        Return text.ToString()
    End Function

    Private Function GetImageMD5Hash(imageStream As Stream) As String
        Using md5 As MD5 = MD5.Create()
            Dim hashBytes As Byte() = md5.ComputeHash(imageStream)
            Return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant()
        End Using
    End Function

    Protected Sub btnreset_Click(sender As Object, e As EventArgs) Handles btnreset.Click
        DdlFormList.SelectedIndex = 0
        cboBranch.SelectedValue = Session("BranchID")
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "clearFile", "clearFile();", True)
        ClearPending()
        LblMessage.Text = ""

    End Sub


    Public Function GetSimilarity(hash1 As String, hash2 As String) As Double
        If String.IsNullOrEmpty(hash1) OrElse String.IsNullOrEmpty(hash2) Then
            Return 0
        End If

        Dim len As Integer = Math.Min(hash1.Length, hash2.Length)
        Dim diff As Integer = 0

        For i As Integer = 0 To len - 1
            If hash1(i) <> hash2(i) Then diff += 1
        Next
        Return (1 - (diff / len)) * 100

    End Function

    ' Average hash kept in PerceptualHash; FA/PDFViewer.aspx.vb compares it to suggest similar vouchers
    Public Function GetPHash(img As System.Drawing.Image) As String

        Using bmp As New Bitmap(img, New Size(32, 32))

            Dim gray(1023) As Integer
            Dim i As Integer = 0
            Dim total As Integer = 0

            For y = 0 To 31
                For x = 0 To 31

                    Dim c As Color = bmp.GetPixel(x, y)
                    Dim g As Integer = (CInt(c.R) + c.G + c.B) \ 3

                    gray(i) = g
                    total += g
                    i += 1

                Next
            Next

            Dim avg As Integer = total \ gray.Length

            Dim hash As New StringBuilder()

            For j = 0 To gray.Length - 1
                hash.Append(If(gray(j) >= avg, "1", "0"))
            Next
            Return hash.ToString()
        End Using

    End Function



    Public Shared Function ProcessFile(filePath As String) As InvoiceData

        Dim text As String = ExtractText(filePath)



        Return Parse(text)

    End Function

    Public Shared Function ExtractText(filePath As String) As String
        If String.IsNullOrEmpty(filePath) Then
            Return ""
        End If

        If Not File.Exists(filePath) Then
            Throw New FileNotFoundException(filePath)
        End If

        Dim ext As String =
            System.IO.Path.GetExtension(filePath).ToLower()

        If ext = ".pdf" Then
            Return ExtractPdf(filePath)
        Else
            Return ReadImage(filePath)
        End If
    End Function

    Public Shared Function ReadImage(imagePath As String) As String

        Try
            Dim tesseractPath As String = HttpContext.Current.Server.MapPath("~/Tools/Tesseract/tesseract.exe")
            Dim ocrTempFolder As String = HttpContext.Current.Server.MapPath("~/OCRTemp")
            If Not Directory.Exists(ocrTempFolder) Then
                Directory.CreateDirectory(ocrTempFolder)
            End If
            Dim outputBase As String =
                 System.IO.Path.Combine(
                     ocrTempFolder,
                    Guid.NewGuid().ToString())

            Dim psi As New ProcessStartInfo()

            psi.FileName = tesseractPath

            psi.Arguments =
                """" & imagePath & """ """ &
                outputBase & """ -l eng"

            psi.WorkingDirectory = System.IO.Path.GetDirectoryName(tesseractPath)
            psi.UseShellExecute = False
            psi.CreateNoWindow = True
            psi.RedirectStandardOutput = True
            psi.RedirectStandardError = True
            If Not File.Exists(tesseractPath) Then
                Throw New Exception("Tesseract not found: " & tesseractPath)
            End If

            Dim logPath As String = HttpContext.Current.Server.MapPath("~/ExtractedText.txt")
            File.AppendAllText(logPath, "Tesseract Arguments = " & psi.Arguments & "<br/>")

            Dim stdout As String = ""
            Dim stderr As String = ""
            Using p As Process = Process.Start(psi)
                ' Read both streams to end BEFORE WaitForExit to avoid a pipe-buffer deadlock.
                stdout = p.StandardOutput.ReadToEnd()
                stderr = p.StandardError.ReadToEnd()
                p.WaitForExit(120000)
                File.AppendAllText(logPath, "Tesseract ExitCode = " & p.ExitCode & "<br/>")
                File.AppendAllText(logPath, "Tesseract STDERR = " & stderr & "<br/>")
                p.Close()
            End Using

            Dim txtFile As String =
                outputBase & ".txt"

            If File.Exists(txtFile) Then

                Dim text As String =
                    File.ReadAllText(txtFile)

                File.Delete(txtFile)
                File.AppendAllText(logPath, "Ended ReadImage (txt found) <br/>")

                Return text

            End If

            File.AppendAllText(logPath, "Ended ReadImage (NO txt output; stderr above) <br/>")
            Return ""
        Catch ex As Exception

            ' An error message must not be treated as the file's text
            File.AppendAllText(HttpContext.Current.Server.MapPath("~/ExtractedText.txt"), "ReadImage Error = " & ex.Message & "<br/>")
            Return ""

        End Try

    End Function





    Private Shared Function ExtractPdf(
        pdfPath As String) As String

        Dim extractedText As String =
            ExtractPdfText(pdfPath)

        If extractedText.Trim().Length > 100 Then


            System.IO.File.AppendAllText(
     HttpContext.Current.Server.MapPath("~/ExtractedText.txt"),
     "Direct PDF extraction successful. <br/>"
 )

            Return extractedText

        End If
        System.IO.File.AppendAllText(
    HttpContext.Current.Server.MapPath("~/ExtractedText.txt"),
     "Scanned PDF detected. Starting OCR...<br/>"
)

        Console.WriteLine(
            "Scanned PDF detected. Starting OCR...")

        Return OCRPdf(pdfPath)

    End Function


    Private Shared Function ExtractPdfText(
           pdfPath As String) As String
        System.IO.File.AppendAllText(
  HttpContext.Current.Server.MapPath("~/ExtractedText.txt"),
   pdfPath
)

        Dim sb As New StringBuilder()

        Try

            Using reader As New PdfReader(pdfPath)

                For i As Integer = 1 To reader.NumberOfPages

                    sb.AppendLine(
                        PdfTextExtractor.GetTextFromPage(
                            reader,
                            i))

                Next

            End Using

        Catch ex As Exception

            Console.WriteLine(
                "PDF Text Extraction Error : " &
                ex.Message)

        End Try

        Return sb.ToString()

    End Function
    Private Shared Sub ConvertPdfToImages(pdfPath As String, outputFolder As String)

        Dim logFile As String =
            HttpContext.Current.Server.MapPath("~/ExtractedText.txt")

        Dim popplerPath As String =
            HttpContext.Current.Server.MapPath("~/Tools/Poppler/pdftoppm.exe")

        File.AppendAllText(logFile,
            "<br/>===== ConvertPdfToImages Started =====<br/>")

        File.AppendAllText(logFile,
            "Poppler Path : " & popplerPath & "<br/>")

        File.AppendAllText(logFile,
            "PDF Path : " & pdfPath & "<br/>")

        File.AppendAllText(logFile,
            "Output Folder : " & outputFolder & "<br/>")

        File.AppendAllText(logFile,
            "Poppler Exists : " & File.Exists(popplerPath) & "<br/>")

        File.AppendAllText(logFile,
            "PDF Exists : " & File.Exists(pdfPath) & "<br/>")

        Dim psi As New ProcessStartInfo()

        psi.FileName = popplerPath

        psi.Arguments =
            "-png """ & pdfPath & """ """ &
           System.IO.Path.Combine(outputFolder, "page") & """"

        psi.WorkingDirectory = System.IO.Path.GetDirectoryName(popplerPath)

        File.AppendAllText(logFile,
            "Arguments = " & psi.Arguments & "<br/>")

        File.AppendAllText(logFile,
            "WorkingDirectory = " &
            psi.WorkingDirectory & "<br/>")

        psi.UseShellExecute = False
        psi.CreateNoWindow = True

        psi.RedirectStandardOutput = True
        psi.RedirectStandardError = True

        Try

            Using p As Process = Process.Start(psi)

                Dim stdout As String =
                    p.StandardOutput.ReadToEnd()

                Dim stderr As String =
                    p.StandardError.ReadToEnd()

                p.WaitForExit()

                File.AppendAllText(logFile,
                    "ExitCode = " &
                    p.ExitCode & "<br/>")

                File.AppendAllText(logFile,
                    "STDOUT = " &
                    stdout & "<br/>")

                File.AppendAllText(logFile,
                    "STDERR = " &
                    stderr & "<br/>")

            End Using

        Catch ex As Exception

            File.AppendAllText(logFile,
                "EXCEPTION = " &
                ex.ToString() & "<br/>")

        End Try

        Dim files() As String =
            Directory.GetFiles(outputFolder)

        File.AppendAllText(logFile,
            "Files Created = " &
            files.Length & "<br/>")

        For Each f As String In files

            File.AppendAllText(logFile,
                f & "<br/>")

        Next

        File.AppendAllText(logFile,
            "===== ConvertPdfToImages Completed =====<br/>")

    End Sub




    Private Shared Function OCRPdf(pdfPath As String) As String


        Dim finalText As New StringBuilder()

        Try

            Dim tempFolder As String =
                HttpContext.Current.Server.MapPath(
                    "~/OCRTemp/" & Guid.NewGuid().ToString())

            If Not Directory.Exists(tempFolder) Then
                Directory.CreateDirectory(tempFolder)
            End If

            File.AppendAllText(
                HttpContext.Current.Server.MapPath("~/ExtractedText.txt"),
                "OCR Temp Folder = " & tempFolder & "<br/>")

            ConvertPdfToImages(pdfPath, tempFolder)

            Dim imageFiles() As String =
                Directory.GetFiles(tempFolder, "*.png")

            File.AppendAllText(
                HttpContext.Current.Server.MapPath("~/ExtractedText.txt"),
                "PNG Count = " & imageFiles.Length & "<br/>")

            For Each f In imageFiles
                File.AppendAllText(
                    HttpContext.Current.Server.MapPath("~/ExtractedText.txt"),
                    "PNG File = " & f & "<br/>")
            Next

            Array.Sort(imageFiles)

            For Each imageFile As String In imageFiles
                finalText.AppendLine(ReadImage(imageFile))
            Next

            File.AppendAllText(
                HttpContext.Current.Server.MapPath("~/ExtractedText.txt"),
                finalText.ToString())

        Catch ex As Exception

            File.AppendAllText(
                HttpContext.Current.Server.MapPath("~/ExtractedText.txt"),
                "OCRPdf Error = " & ex.ToString() & "<br/>")

        End Try

        Return finalText.ToString()

    End Function


    Public Shared Function Parse(text As String) As InvoiceData

        Dim invoice As New InvoiceData()


        invoice.GST = GetGSTNo(text)
        invoice.SupplierName = GetSupplierName(text)


        Return invoice

    End Function

    Private Shared Function TryPatterns(text As String,
                                        patterns() As String) As String

        For Each pattern As String In patterns

            Dim m As Match =
                Regex.Match(
                    text,
                    pattern,
                    RegexOptions.IgnoreCase Or RegexOptions.Singleline)

            If m.Success Then
                Return m.Groups(1).Value.Trim()
            End If

        Next

        Return "Not Found"
    End Function


    ' Our own company GSTs - never the supplier
    Private Shared ReadOnly excludedGST() As String = {"33AAACI8909B1ZX", "09AAACQ7511P1ZZ", "33ACCFS4928H1Z4", "33BKAPS7086K1ZP", "33AADCI5770P1Z4"}

    Private Shared Function GetGSTNo(text As String) As String

        Dim patterns() As String = {
                    "GSTIN/UIN\s*[:\-]?\s*([0-9A-Z]{15})",
                    "GSTIN\s*[:\-]?\s*([0-9A-Z]{15})",
                    "GST\s*No\.?\s*[:\-]?\s*([0-9A-Z]{15})",
                    "GSTNO\s*[:\-]?\s*([0-9A-Z]{15})",
                    "(\d{2}[A-Z]{5}\d{4}[A-Z][A-Z\d]Z[A-Z\d])"
                }

        ' Find all GST-like strings (15 characters)
        Dim matches As MatchCollection = Regex.Matches(
            text.ToUpper(),
            "\b[A-Z0-9]{15}\b")

        For Each m As Match In matches

            Dim gstNo As String = m.Value.Trim().ToUpper()

            ' Fix common OCR errors in first 2 digits
            If gstNo.Length = 15 Then

                Dim chars() As Char = gstNo.ToCharArray()

                ' O -> 0 in state code position
                If chars(0) = "O"c Then chars(0) = "0"c
                If chars(1) = "O"c Then chars(1) = "0"c

                gstNo = New String(chars)

            End If

            ' Skip excluded GST
            'If gstNo = excludedGST Then
            '    Continue For
            'End If

            Dim isExcluded As Boolean = False

            For Each excluded As String In excludedGST

                If gstNo.ToUpper().Contains(excluded.ToUpper()) Then
                    isExcluded = True
                    Exit For
                End If

            Next

            ' Skip our own company GSTs
            If isExcluded Then
                Continue For
            End If

            ' Validate GST format
            For Each pattern As String In patterns
                If Regex.IsMatch(
                    gstNo,
                    pattern, RegexOptions.IgnoreCase) Then

                    Return gstNo

                End If

            Next
        Next

        Return String.Empty

    End Function



    Public Shared Function GetSupplierName(extractedText As String) As String

        If String.IsNullOrWhiteSpace(extractedText) Then
            Return ""
        End If

        '   Dim patterns() As String = {
        '     "([A-Za-z0-9&.,()\-\s]+?Private\s+Limited)\s*[\r\n]+\s*Supplier\s+address",
        '    "([A-Za-z0-9&.,()\-\s]+?Pvt\.?\s+Ltd\.?)\s*[\r\n]+\s*Supplier\s+address",
        '    "([A-Za-z0-9&.,()\-\s]+?Private\s+Limited)",
        '    "([A-Za-z0-9&.,()\-\s]+?Pvt\.?\s+Ltd\.?)",
        '    "Name\s+([A-Za-z ]+?)(\r\n|\n|Sum of Expense|PurposeName|Amount)",
        '    "Employee\s+Name\s*:\s*([A-Za-z ]+)",
        '    "Associate\s+Name\s*:\s*([A-Za-z ]+)"
        '}


        Dim patterns() As String = {
    "Name\s+([A-Za-z ]+?)(\r\n|\n|Sum of Expense|PurposeName|Amount)",
    "Employee\s+Name\s*:\s*([A-Za-z ]+)",
    "Associate\s+Name\s*:\s*([A-Za-z ]+)",
    "Pvt\s+Ltd\s+([A-Za-z\s]+?)\s*[\r\n]+\s*Company\s+Name",
    "([A-Za-z0-9&.,()\-\s]+?Private\s+Limited)\s*[\r\n]+\s*Supplier\s+address",
    "([A-Za-z0-9&.,()\-\s]+?Pvt\.?\s+Ltd\.?)\s*[\r\n]+\s*Supplier\s+address",
    "([A-Za-z0-9&.,()\-\s]+?Private\s+Limited)",
    "([A-Za-z0-9&.,()\-\s]+?Pvt\.?\s+Ltd\.?)",
    "([A-Za-z0-9&.,\- ]+?\s+(?:PVT\s+LTD|PRIVATE\s+LIMITED|LIMITED|LTD|ELECTRONICS|ELECTRICALS|TRADERS|ENTERPRISES|AGENCIES|SERVICES|SOLUTIONS|TECHNOLOGIES|SYSTEMS|INDUSTRIES|CORPORATION|COMPANY|STORE|MART|MOTORS|COMMUNICATIONS|INFOTECH|SOFTWARES))"
}

        Dim excludedNames As String() = {
       "IDEATEC SOFTWARES INDIA PVT LTD",
       "IDEATEC SOFTWARES IDEATEC SOFTWARES INDIA PVT LTD",
       "SOFTWARES IDEATEC SOFTWARES (INDIA) PVT LTD",
       "Octalabs Technologies Private Limited",
       "Soft Systems",
       "PERFECT SYSTEM INTEGRATOR",
       "Ideatec Automation Pvt Ltd"
   }

        For Each pattern As String In patterns

            For Each m As Match In Regex.Matches(extractedText, pattern, RegexOptions.IgnoreCase)

                Dim name As String = m.Groups(1).Value.Trim()

                If String.IsNullOrWhiteSpace(name) Then Continue For

                name = Regex.Replace(name, "\s+", " ")

                Dim isExcluded As Boolean = False

                For Each excluded As String In excludedNames

                    If name.ToUpper().Contains(excluded.ToUpper()) Then
                        isExcluded = True
                        Exit For
                    End If

                Next

                If Not isExcluded Then
                    Return name
                End If

            Next

        Next

        Return String.Empty
    End Function
End Class

Public Class InvoiceData

    Public Property GST As String
    Public Property SupplierName As String


End Class
