Imports System.Data.SqlClient
Imports System.Configuration
Imports System.Data
Imports iTextSharp.text.pdf.AcroFields
Imports System.IO
Partial Class Admin_AM_UploadedFilesaspx
    Inherits System.Web.UI.Page
    Dim CurrentDate As String
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim lngsearchlist As New SearchList
    Dim ds As New DataSet
    Dim strcon As String = ConfigurationManager.AppSettings("sqlConnection")
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        sb_ModuleDet()
        '   lbltitle.Text = "Unuploaded Files "
        If Not IsPostBack Then
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim strparam As String = ""

            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

            ' modRights.sb_aoptions(ArSQL, ArTblNm, ArParam, dbac.ModuleId)
            modRights.sb_aDefaultvalues(ArSQL, ArTblNm, ArParam, dbac.ModuleId)
            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            Session("ModuleRts") = ds
            sb_Rights()

            '  pnlexp.Style.Add("display", "none")
            ' btnUploadSelected.Style.Add("display", "none")
            ' ?Form=130 opens the list on Sales Order files
            If Request.QueryString("Form") = "130" Then
                ddlForm.SelectedValue = "130"
                ddlForm.Enabled = False          ' locked: SO Bill Vouching only lists Sales Order files
            Else
                ' Finance > Bill Vouching: vouchers only (Sales Order files go through Sales > SO Bill Vouching)
                Dim so As ListItem = ddlForm.Items.FindByValue("130")
                If so IsNot Nothing Then ddlForm.Items.Remove(so)
                ddlForm.SelectedValue = "150"
                ddlForm.Enabled = False
            End If
        End If
        ' Sales > SO Bill Vouching (Form = Sales Order) / Bill Vouching (Form = Voucher)
        litPageTitle.Text = If(SelectedFormID() = SOUploadAutoFill.SALES_ORDER_MODULE, "SO Bill Vouching", "Bill Vouching")
        LoadFiles()
    End Sub
    Sub sb_Rights()

        Try
            If (ds.Tables("ModulesUserRights").Rows.Count > 0) Then
                dbac.ModuleName = ds.Tables("ModulesUserRights").Rows(0)("Name")
                Me.Title = ds.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If

            If (Session("IsSupervisor") = False) Then
                If (ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                Else
                    HidRights.Value = dbac.fn_Get2DTString(ds.Tables("ModulesUserRights"), ds.Tables("ModulesUserRights1"), ds.Tables("ModulesUserRights2"), Session("isSupervisor"))
                    Dim strRights As String = HidRights.Value
                    Dim arRights = strRights.Split("_")
                    If (arRights(3).ToLower = "n" And arRights(2).ToLower = "n") Then
                        Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                    End If
                End If
            End If

        Catch ex As Exception

        End Try
    End Sub
    Sub sb_ModuleDet()
        Dim a = ModuleRights.ModuleEnumtype.Voucheruploads
        dbac.ModuleId = ModuleRights.ModuleEnumtype.Voucheruploads
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub

    ''' <summary>Form chosen in the filter: 150 Voucher (default) or 130 Sales Order.</summary>
    Private Function SelectedFormID() As Integer
        ' the page's mode comes from the menu that opened it, not from the (locked) list
        If Request.QueryString("Form") = "130" Then Return SOUploadAutoFill.SALES_ORDER_MODULE   ' Sales > SO Bill Vouching
        Return 150                                                                              ' Finance > Bill Vouching
    End Function

    Private Sub LoadFiles()

        Using con As New SqlConnection(strcon)
            ' Dim cmd As New SqlCommand("SELECT Row_number() Over(Order by UF.FileID) as Sno, UF.FileID, UF.FileName, UF.FileHash, UF.FileContent,mE.Name as ExeName,UF.uploadedDate as Date  FROM UploadedFiles UF Left Join mExecutives mE on mE.ExecutiveID=UF.ExecutiveID WHERE UF.ModuleID = @ModuleID  AND UF.BranchID = @BranchID  AND UF.Isused = @IsUsed", con)
            Dim cmd As New SqlCommand("USP_S_UploadedFiles", con)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.Add("@ModuleID", SqlDbType.Int).Value = SelectedFormID()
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
                If SelectedFormID() = SOUploadAutoFill.SALES_ORDER_MODULE Then
                    ' Sales Order file: open a new Sales Order with the file beside it, filled in from the file
                    Session("PdfContent") = Nothing
                    url = "../Sales/TN_Sales_Order.aspx?UploadFileID=" & fileID
                ElseIf extension = ".pdf" Then
                    url = "../FA/PDFViewer.aspx?fileID=" & fileID & "&file=" & Server.UrlEncode(fileName) & "&Content=" & FileContent & "&Req=" & fileID & "&Guid=" & Request.QueryString("GIUDID") & "&parent=VoucherPage" & "&PDF=1"
                ElseIf extension = ".jpg" Or extension = ".jpeg" Or extension = ".png" Then
                    '   url = "../Masters/ImageEnlarger.aspx?id=" & fileID & "&file=" & Server.UrlEncode(fileName) & "&Content=" & FileContent & "&Req=fileID"
                    url = "../FA/PDFViewer.aspx?fileID=" & fileID & "&file=" & Server.UrlEncode(fileName) & "&Content=" & FileContent & "&Req=" & fileID & "&Guid=" & Request.QueryString("GIUDID") & "&parent=VoucherPage" & "&PDF=0"
                Else
                    Throw New Exception("Unsupported file type: " & extension)
                End If
                '  Response.Redirect(url)

                ' Use JS redirect to open new tab
                grid.JSProperties("cpRedirectUrl") = url
            End If


            If e.ButtonID = "btnRemove" Then
                Dim fileID As Integer = Convert.ToInt32(grid.GetRowValues(e.VisibleIndex, "FileID"))

                Dim StrParam As String = ""
                Dim strResult As String = ""
                dbac.OpenDatabase()
                dbac.BeginDBTransaction()
                StrParam = dbac.fn_concat("FileId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, fileID, 0)


                strResult = dbac.fn_sp_ExecuteScalar("sp_D_UploadedFiles", StrParam)
                dbac.CommitDBTransaction()

                LoadFiles()
            End If

        Catch ex As Exception
            ' You can show an error or log it
            dbac.RollbackDBTransaction()

            gv_ViewFiles.JSProperties("cpError") = ex.Message
        End Try
    End Sub

    Protected Sub gv_ViewFiles_CustomButtonInitialize(sender As Object, e As DevExpress.Web.ASPxGridViewCustomButtonEventArgs) Handles gv_ViewFiles.CustomButtonInitialize


        If e.VisibleIndex < 0 Then
            e.Visible = DevExpress.Utils.DefaultBoolean.False
            Return
        End If

        If (Session("IsSupervisor") = False) Then
            ds = Session("ModuleRts")
            If Not ds Is Nothing AndAlso ds.Tables.Count > 0 Then
                'If (ds.Tables("ModulesUserRights1").Rows.Count > 0) Then
                '    If ds.Tables("ModulesUserRights1").Rows(0)("Delete") = 0 Then
                '        If e.ButtonID = "btnRemove" Then
                '            e.Visible = DevExpress.Utils.DefaultBoolean.False
                '        End If
                '    Else
                '        If e.ButtonID = "btnRemove" Then
                '            e.Visible = DevExpress.Utils.DefaultBoolean.True
                '        End If
                '    End If
                'ElseIf (ds.Tables("ModulesUserRights2").Rows.Count > 0) Then
                '    If ds.Tables("ModulesUserRights2").Rows(0)("Delete") = 0 Then
                '        If e.ButtonID = "btnRemove" Then
                '            e.Visible = DevExpress.Utils.DefaultBoolean.False
                '        End If
                '    Else
                '        If e.ButtonID = "btnRemove" Then
                '            e.Visible = DevExpress.Utils.DefaultBoolean.True
                '        End If
                '    End If
                'End If

                HidRights.Value = dbac.fn_Get2DTString(ds.Tables("ModulesUserRights"), ds.Tables("ModulesUserRights1"), ds.Tables("ModulesUserRights2"), Session("isSupervisor"))
                Dim strRights As String = HidRights.Value
                Dim arRights = strRights.Split("_")
                If (arRights(2).ToLower = "n") Then
                    If e.ButtonID = "btnRemove" Then
                        e.Visible = DevExpress.Utils.DefaultBoolean.False
                    End If
                Else
                    If e.ButtonID = "btnRemove" Then
                        e.Visible = DevExpress.Utils.DefaultBoolean.True
                    End If
                End If
                If (arRights(3).ToLower = "n") Then
                    If e.ButtonID = "btnView" Then
                        e.Visible = DevExpress.Utils.DefaultBoolean.False
                    End If
                Else
                    If e.ButtonID = "btnView" Then
                        e.Visible = DevExpress.Utils.DefaultBoolean.True
                    End If
                End If
            End If
        End If




    End Sub
End Class
