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
Imports System.Net
Imports System.IO
Imports Microsoft.Office.Interop
Imports System.Drawing.Image
Imports System.Web.UI.WebControls.Image
Imports System.Data.SqlClient
Imports System.Data.SqlTypes
Imports System.Data.OleDb
Imports System.Security.AccessControl
Imports DevExpress.Web


Partial Class Masters_ImageUploadManager
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim dt_Master As New System.Data.DataTable
    Dim dt_Xls As New System.Data.DataTable
    Dim dt_docs As New System.Data.DataTable

    Dim dt_PDF As New System.Data.DataTable
    Dim DtMerge As New System.Data.DataTable
    Dim TransRefID As String = ""
    Dim Itemcode As String = ""
    Dim CurrentDate As String
    Dim strcon As String = ConfigurationManager.AppSettings("sqlConnection")
    Dim dt_DBManager As New System.Data.DataTable
    Dim MainFolderName As String
    Dim SubFolderImage As String
    Dim SubFolderThmb As String
    Dim HidGuid As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Dim TransRef() As String
            Dim TransDesp() As String
            Dim TransModID() As String
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            HidGuid = Request.QueryString("GUID")
            If ImgPv.Visible = True Then
                If ImgPv.ImageUrl <> "" Then
                    Image_htWid()
                End If
            End If
            Lblerr.Text = ""
            LblMsg.Text = ""
            LkBtnPrimary.Visible = False
            MainFolderName = ConfigurationManager.AppSettings("MainFolder")
            SubFolderImage = ConfigurationManager.AppSettings("SubFolderImage")
            SubFolderThmb = ConfigurationManager.AppSettings("SubFolderThumb")
            If Not Page.IsPostBack Then
                If Not Request.QueryString("TransModID") Is Nothing Then
                    TransModID = Request.QueryString("TransModID").Split("^")
                    If TransModID.Length > 1 Then
                        LblTransName.Text = TransModID(0)
                        ViewState("TransModID") = TransModID(1)
                    End If
                End If
                Dim StrRefID As String = Request.QueryString("TransRefID")
                If StrRefID <> "" Then
                    Dim strAry As Array = StrRefID.Split(":")
                    If strAry.Length > 0 Then
                        ViewState("TransRefID") = strAry(0)
                    Else
                        ViewState("TransRefID") = StrRefID
                    End If
                    Hid_RefID.Value = ViewState("TransRefID")
                End If
                If Not Request.QueryString("TransRef") Is Nothing Then
                    TransRef = Request.QueryString("TransRef").Split("^")
                    If TransRef.Length > 1 Then
                        LblCapTransRef.Text = TransRef(0) + " :"
                        LblTransRef.Text = TransRef(1)
                    End If
                End If
                If Not Request.QueryString("TransDesp") Is Nothing Then
                    TransDesp = Request.QueryString("TransDesp").Split("^")
                    If TransDesp.Length > 1 Then
                        LblCapTransDescp.Text = TransDesp(0) + " :"
                        LblTransDescp.Text = TransDesp(1)
                    End If
                End If
                ImgPv.Visible = False
                LblImgName.Text = ""
                Session("PDFTABLE" & "_" & HidGuid) = Nothing
                aOptionsImgSize()
                If Not Page.IsPostBack Then
                    GridDataBind()
                    gridDataBindxls()
                    gridDataBindword()
                    Display(ViewState("TransRefID"))
                End If
            End If
        Catch ex As Exception
            Lblerr.ForeColor = Drawing.Color.Red
            Lblerr.Text = ex.Message
        End Try
    End Sub
    Sub aOptionsImgSize()
        Try
            Dim DS_aOp As New DataSet
            Dim ArSql As New ArrayList
            Dim ArData As New ArrayList
            Dim artbl As New ArrayList
            Dim Strparam As String
            ArSql.Add("USP_S_aOptionsImageSize")
            Strparam = ""
            ArData.Add(Strparam)
            artbl.Add("aOptionsImgSize")
            DS_aOp = dbac.fn_sp_DataSetTblNm(ArSql, ArData, artbl)
            If Not DS_aOp Is Nothing Then
                If Not DS_aOp.Tables("aOptionsImgSize") Is Nothing Then
                    If DS_aOp.Tables("aOptionsImgSize").Rows.Count > 0 Then
                        If Not DS_aOp.Tables("aOptionsImgSize").Rows(0).Item(0) Is Nothing Then
                            ViewState("ImgResSize") = DS_aOp.Tables("aOptionsImgSize").Rows(0).Item(0)
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
            Lblerr.ForeColor = Drawing.Color.Red
            Lblerr.Text = ex.Message
        End Try
    End Sub

    Public Function Validation(ByVal length As Integer, ByVal Imgtype As String, ByVal Filename As String) As Boolean
        Try
            Dim strVal As String = ""
            Dim RSize As Integer
            Dim ValResult As Boolean = True
            Dim len As String
            len = length / 1024
            If Not ViewState("ImgResSize") Is Nothing Then
                RSize = CInt(ViewState("ImgResSize"))
                If len > RSize Then
                    strVal = "Invalid"
                    ViewState("ImgValidation") = "1"    'File Size Validation
                End If
            End If
            Select Case Imgtype
                Case ".jpg"
                Case ".jpeg"
                    strVal += ""
                Case ".gif"
                    strVal += ""
                Case ".png"
                    strVal += ""
                Case ".pdf"
                    strVal += ""

                Case ".xls"
                    strVal += ""
                Case ".xlsx"
                    strVal += ""
               
                Case ".docx"
                    strVal += ""
                Case Else
                    strVal += "Invalid"
                    ViewState("ImgValidation") = "2"   'File Type Validation   
            End Select

            If Filename.Length > 50 Then
                ViewState("ImgValidation") = "3"       'File Name Validation 
                strVal += "Invalid"
                Lblerr.ForeColor = Drawing.Color.Red
                Lblerr.Text = "FileName should not exceed 50 characters"

            End If

            If strVal <> "" Then

                ValResult = False
            End If
            Return ValResult
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Sub Image_htWid()
        Dim dt As New DataTable
        Dim dR() As DataRow
        If Session("IMGTABLE" & "_" & HidGuid) IsNot Nothing Then
            dt = Session("IMGTABLE" & "_" & HidGuid)
            If dt IsNot Nothing Then
                If dt.Rows.Count > 0 Then
                    dR = dt.Select("ImgName='" + ImgPv.AlternateText + "'")
                    If dR.Length > 0 Then
                        For i As Integer = 0 To dR.Length - 1
                            If dR(i)("OrgImageht") = "" Then
                                dR(i)("OrgImageht") = hid_Imght.Value
                            End If
                            If dR(i)("OrgImageWidth") = "" Then
                                dR(i)("OrgImageWidth") = hid_ImgWidth.Value
                            End If
                            If dR(i)("ImgID") > 0 Then
                                dR(i)("CurrentAmd") = "U"
                            Else
                                dR(i)("CurrentAmd") = "I"
                            End If
                        Next
                        hid_Imght.Value = ""
                        hid_ImgWidth.Value = ""
                    End If
                    dt.AcceptChanges()
                End If
            End If
        End If
    End Sub
    Public Sub clearFolders()
        Try
            Dim dir As New DirectoryInfo(MapPath("~/" + MainFolderName + "/" + SubFolderThmb + "/"))
            Dim files As FileInfo() = dir.GetFiles()
            For Each info As FileInfo In files
                Dim fStr1 As String
                fStr1 = info.FullName
                Dim fs1 As FileStream = Nothing
                fs1 = File.Create(fStr1)
                fs1.Dispose()
                fs1.Close()
                File.Delete(fStr1)
            Next

            Dim dir1 As New DirectoryInfo(MapPath("~/" + MainFolderName + "/" + SubFolderImage + "/"))
            Dim files1 As FileInfo() = dir1.GetFiles()
            For Each info1 As FileInfo In files1
                Dim fSecurity As FileSecurity = File.GetAccessControl(info1.FullName)
                info1.Delete()
            Next
        Catch ex As Exception
            Lblerr.ForeColor = Drawing.Color.Red
            Lblerr.Text = ex.Message
        End Try
    End Sub
    Public Sub Clear()
        lblMessage.Text = ""
        Lblerr.Text = ""
        LblMsg.Text = ""
        ImgPv.ResolveUrl("")
        ImgPv.ImageUrl = ""
        ImgPv.Dispose()
        ImgPv.Visible = False
        LblImgName.Text = ""
        DTLImageList.Visible = False
        'Session("IMGTABLE") = Nothing
        'dt_Master.Clear()
        dt_PDF.Clear()
        clearFolders()
    End Sub
    Public Sub Dt_Create()
        dt_Master.Columns.Add(New DataColumn("Sno", GetType(String)))
        dt_Master.Columns.Add(New DataColumn("ImgID", GetType(Integer)))
        dt_Master.Columns.Add(New DataColumn("TransRefID", GetType(Integer)))
        dt_Master.Columns.Add(New DataColumn("ImgName", GetType(String)))
        dt_Master.Columns.Add(New DataColumn("PrimaryImg", GetType(Integer)))
        dt_Master.Columns.Add(New DataColumn("OrgImgData", GetType(Byte())))
        dt_Master.Columns.Add(New DataColumn("ThmbImgData", GetType(Byte())))
        dt_Master.Columns.Add(New DataColumn("OrgImageht", GetType(String)))
        dt_Master.Columns.Add(New DataColumn("OrgImageWidth", GetType(String)))
        dt_Master.Columns.Add(New DataColumn("CurrentAmd", GetType(String)))
        dt_Master.Columns.Add(New DataColumn("FileType", GetType(String)))
        dt_Master.Columns.Add(New DataColumn("PDFData", GetType(Byte())))
        dt_Master.AcceptChanges()
        Session("IMGTABLE" & "_" & HidGuid) = dt_Master
    End Sub

    Public  Sub Dt_CreatePDF()
        dt_PDF.Columns.Add(New DataColumn("Sno", GetType(String)))
        dt_PDF.Columns.Add(New DataColumn("ImgID", GetType(Integer)))
        dt_PDF.Columns.Add(New DataColumn("TransRefID", GetType(Integer)))
        dt_PDF.Columns.Add(New DataColumn("ImgName", GetType(String)))
        dt_PDF.Columns.Add(New DataColumn("PrimaryImg", GetType(Integer)))
        dt_PDF.Columns.Add(New DataColumn("OrgImgData", GetType(Byte())))
        dt_PDF.Columns.Add(New DataColumn("ThmbImgData", GetType(Byte())))
        dt_PDF.Columns.Add(New DataColumn("OrgImageht", GetType(String)))
        dt_PDF.Columns.Add(New DataColumn("OrgImageWidth", GetType(String)))
        dt_PDF.Columns.Add(New DataColumn("CurrentAmd", GetType(String)))
        dt_PDF.Columns.Add(New DataColumn("FileType", GetType(String)))
        dt_PDF.Columns.Add(New DataColumn("PDFData", GetType(Byte())))
        dt_PDF.AcceptChanges()
        Session("PDFTABLE" & "_" & HidGuid) = dt_PDF
    End Sub

    Public Sub Dt_CreateXls()
        dt_Xls.Columns.Add(New DataColumn("Sno", GetType(String)))
        dt_Xls.Columns.Add(New DataColumn("ImgID", GetType(Integer)))
        dt_Xls.Columns.Add(New DataColumn("TransRefID", GetType(Integer)))
        dt_Xls.Columns.Add(New DataColumn("ImgName", GetType(String)))
        dt_Xls.Columns.Add(New DataColumn("PrimaryImg", GetType(Integer)))
        dt_Xls.Columns.Add(New DataColumn("OrgImgData", GetType(Byte())))
        dt_Xls.Columns.Add(New DataColumn("ThmbImgData", GetType(Byte())))
        dt_Xls.Columns.Add(New DataColumn("OrgImageht", GetType(String)))
        dt_Xls.Columns.Add(New DataColumn("OrgImageWidth", GetType(String)))
        dt_Xls.Columns.Add(New DataColumn("CurrentAmd", GetType(String)))
        dt_Xls.Columns.Add(New DataColumn("FileType", GetType(String)))
        dt_Xls.Columns.Add(New DataColumn("PDFData", GetType(Byte())))
        dt_Xls.AcceptChanges()
        Session("XlsTABLE" & "_" & HidGuid) = dt_Xls
    End Sub

    Public Sub Dt_Createdocs()
        dt_docs.Columns.Add(New DataColumn("Sno", GetType(String)))
        dt_docs.Columns.Add(New DataColumn("ImgID", GetType(Integer)))
        dt_docs.Columns.Add(New DataColumn("TransRefID", GetType(Integer)))
        dt_docs.Columns.Add(New DataColumn("ImgName", GetType(String)))
        dt_docs.Columns.Add(New DataColumn("PrimaryImg", GetType(Integer)))
        dt_docs.Columns.Add(New DataColumn("OrgImgData", GetType(Byte())))
        dt_docs.Columns.Add(New DataColumn("ThmbImgData", GetType(Byte())))
        dt_docs.Columns.Add(New DataColumn("OrgImageht", GetType(String)))
        dt_docs.Columns.Add(New DataColumn("OrgImageWidth", GetType(String)))
        dt_docs.Columns.Add(New DataColumn("CurrentAmd", GetType(String)))
        dt_docs.Columns.Add(New DataColumn("FileType", GetType(String)))
        dt_docs.Columns.Add(New DataColumn("PDFData", GetType(Byte())))
        dt_docs.AcceptChanges()
        Session("docsTABLE" & "_" & HidGuid) = dt_docs
    End Sub
    Public Shared Function CreateThumbnail(ByVal OrginalfilePath As String, ByVal imgName As String, ByVal desiredWidth As Integer, ByVal desiredHeight As Integer, ByVal ThumbFilePath As String) As String
        Try
            Using img As System.Drawing.Image = System.Drawing.Image.FromFile(OrginalfilePath + imgName)
                Dim widthRatio As Single = CSng(img.Width) / CSng(desiredWidth)
                Dim heightRatio As Single = CSng(img.Height) / CSng(desiredHeight)
                ' Resize to the greatest ratio
                Dim ratio As Single
                If (heightRatio > widthRatio) Then
                    ratio = heightRatio
                Else
                    ratio = widthRatio
                End If
                Dim newWidth As Integer = Convert.ToInt32(Math.Floor(CSng(img.Width) / ratio))
                Dim newHeight As Integer = Convert.ToInt32(Math.Floor(CSng(img.Height) / ratio))
                Using thumb As System.Drawing.Image = img.GetThumbnailImage(newWidth, newHeight, New System.Drawing.Image.GetThumbnailImageAbort(AddressOf ThumbnailImageAbortCallback), IntPtr.Zero)
                    thumb.Save(ThumbFilePath + "thumb_" + imgName, System.Drawing.Imaging.ImageFormat.Jpeg)
                End Using
            End Using
            Return "thumb_" + imgName
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Shared Function ThumbnailImageAbortCallback() As Boolean
        Return True
    End Function
    Public Sub imageListDisplay()
        Try
            Dim AryList As New ArrayList
            Dim dir As New DirectoryInfo(MapPath("~/" + MainFolderName + "/" + SubFolderThmb))
            Dim files As FileInfo() = dir.GetFiles()
            Dim listItems As New ArrayList()
            Dim Dt As New DataTable
            Dt.Columns.Add("Sno")
            Dt.Columns.Add("Name")
            Dt.Columns.Add("ImgID")
            Dt.Columns.Add("PrimaryImg")
            Dt.Columns.Add("OrgImgName")
            If Not Session("IMGTABLE" & "_" & HidGuid) Is Nothing Then
                dt_Master = Session("IMGTABLE" & "_" & HidGuid)
            End If
            For Each sourcerow As DataRow In dt_Master.Rows
                Dim destRow As DataRow = Dt.NewRow()
                For Each colname As String In "ImgName"
                    destRow("Sno") = sourcerow("Sno")
                    destRow("Name") = "thumb_" + sourcerow("ImgName")
                    destRow("ImgID") = sourcerow("ImgID")
                    destRow("PrimaryImg") = sourcerow("PrimaryImg")
                    destRow("OrgImgName") = sourcerow("ImgName")
                Next
                Dt.Rows.Add(destRow)
            Next
            Dt.AcceptChanges()
            DTLImageList.DataSource = Dt
            DTLImageList.DataBind()
            DTLImageList.RepeatColumns = 9
            DTLImageList.RepeatDirection = RepeatDirection.Horizontal
            DTLImageList.Visible = True
            Dim DR_Row() As DataRow
            Dim cnt As Integer = DTLImageList.Items.Count
            For i As Integer = 0 To cnt - 1
                Dim DLLbl As Label = CType(DTLImageList.Items(i).FindControl("DLLbl"), Label)
                Dim DLLblDisp As Label = CType(DTLImageList.Items(i).FindControl("DLLblDisp"), Label)

                If DLLbl.Text > 0 Then
                    DLLblDisp.Visible = True
                    DLLblDisp.Text = "Primary"
                    DLLblDisp.ForeColor = Drawing.Color.Green

                    DR_Row = Dt.Select("PrimaryImg>0")
                    hid_PImgURL.Value = DR_Row(0)("Name")
                End If
            Next
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Public Function Display(ByVal Id As String)
        Try

            Dim dS As New DataSet
            Dim Path, Fpath As String
            Dim con As SqlConnection = New SqlConnection(strcon)
            con.Open()
            Clear()
            Session("IMGTABLE" & "_" & HidGuid) = Nothing
            Dim cmd As New SqlCommand("USP_S_ImageManagerDisplay", con)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@TransRefID", CInt(Id))
            cmd.Parameters.AddWithValue("@TransModID", CInt(ViewState("TransModID")))
            Dim Da As SqlDataAdapter = New SqlDataAdapter(cmd)
            Da.Fill(dS)
            If dS IsNot Nothing Then
                If Not Session("IMGTABLE" & "_" & HidGuid) Is Nothing Then
                    dt_Master = Session("IMGTABLE" & "_" & HidGuid)
                    dt_Master.Rows.Clear()
                End If
                dt_Master = dS.Tables(0)
                If dt_Master.Rows.Count > 0 Then
                    For intI As Integer = 0 To dt_Master.Rows.Count - 1
                        Path = Server.MapPath("~/")
                        Fpath = Path + MainFolderName + "\" + SubFolderImage + "\"
                        Dim fileStream As New FileStream(Fpath + dt_Master.Rows(intI)("ImgName"), FileMode.Create, FileAccess.ReadWrite)
                        fileStream.Write(dt_Master.Rows(intI)("OrgImgData"), 0, dt_Master.Rows(intI)("OrgBytLength"))
                        fileStream.Close()
                    Next
                    For intJ As Integer = 0 To dt_Master.Rows.Count - 1
                        Path = Server.MapPath("~/")
                        Fpath = Path + MainFolderName + "\" + SubFolderThmb + "\thumb_"
                        Dim fileStream As New FileStream(Fpath + dt_Master.Rows(intJ)("ImgName"), FileMode.Create, FileAccess.ReadWrite)
                        fileStream.Write(dt_Master.Rows(intJ)("ThmbImgData"), 0, dt_Master.Rows(intJ)("ThmbBytLength"))
                        fileStream.Close()
                    Next
                    con.Close()
                    GC.Collect()
                    GC.WaitForPendingFinalizers()
                    Dim str As String = dt_Master.Rows(0)("FileType").ToString()
                    imageListDisplay()
                    DTLImageList.Visible = True
                    ImgPv.Visible = False
                    LblImgName.Text = ""
                    Session("IMGTABLE" & "_" & HidGuid) = dt_Master
                    '    Session("TBLPRIMARY" & "_" & HidGuid) = dt_Master

                    'Else
                    '    LblMsg.ForeColor = Drawing.Color.Red
                    '    LblMsg.Text = "Images not Exists to Display"
                Else
                    pnlimage.Visible = False
                End If
            End If

        Catch ex As Exception
            Lblerr.ForeColor = Drawing.Color.Red
            Lblerr.Text = ex.Message
        End Try
    End Function
    Protected Sub BtnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnDelete.Click
        Try
            Dim con As SqlConnection = New SqlConnection(strcon)
            con.Open()
            Dim dT_tbl As New DataTable
            Dim dR_Row() As DataRow
            Dim cnt As Integer = DTLImageList.Items.Count
            Dim strIndex As String = ""
            Dim strRveIndex As String = ""
            For i As Integer = 0 To cnt - 1
                Dim chk As CheckBox = CType(DTLImageList.Items(i).FindControl("ChkBoxImg"), CheckBox)
                Dim DTLImgBtn As ImageButton = CType(DTLImageList.Items(i).FindControl("DTLImgBtn"), ImageButton)
                Dim DLLblID As Label = CType(DTLImageList.Items(i).FindControl("DLLblID"), Label)
                Dim DLLblSNO As Label = CType(DTLImageList.Items(i).FindControl("DLLblSno"), Label)
                If chk.Checked Then
                    strIndex = strIndex + CStr(DLLblID.Text) + "~"
                    strRveIndex = strRveIndex + CStr(DLLblSNO.Text) + "~"
                End If
            Next
            strIndex = strIndex.TrimEnd("~")
            strRveIndex = strRveIndex.TrimEnd("~")
            If Not Session("IMGTABLE" & "_" & HidGuid) Is Nothing Then
                If strIndex <> "" And strRveIndex <> "" Then

                    Dim RmvIndex As String() = strRveIndex.Split("~")
                    If Not Session("IMGTABLE" & "_" & HidGuid) Is Nothing Then
                        dT_tbl = Session("IMGTABLE" & "_" & HidGuid)
                        If dT_tbl.Rows.Count > 0 Then
                            For k As Integer = 0 To RmvIndex.Length - 1
                                dR_Row = dT_tbl.Select("Sno='" + RmvIndex(k) + "'")
                                If dR_Row.Length > 0 Then
                                    If dR_Row.Length > 0 Then
                                        For x As Integer = 0 To dR_Row.Length - 1
                                            dR_Row(x)("CurrentAmd") = "D"  'new
                                        Next
                                    End If
                                End If
                            Next
                            dT_tbl.AcceptChanges()

                            For inti As Integer = 0 To dT_tbl.Rows.Count - 1
                                If dT_tbl.Rows(inti)("CurrentAmd") = "D" Then
                                    dT_tbl.Rows(inti).Delete()
                                End If
                            Next
                            dT_tbl.AcceptChanges()
                        End If
                    End If
                    Dim Index As String() = strIndex.Split("~")
                    For i As Integer = 0 To Index.Length - 1
                        If Index(i) > 0 Then
                            Dim cmd As New SqlCommand("USP_D_ImageManagerDeletion", con)
                            cmd.CommandType = CommandType.StoredProcedure
                            cmd.Parameters.AddWithValue("@TransRefID", CInt(ViewState("TransRefID")))
                            cmd.Parameters.AddWithValue("@ImgID", CStr(Index(i)))
                            cmd.Parameters.AddWithValue("@TransModID", CInt(ViewState("TransModID")))
                            cmd.ExecuteNonQuery()
                        End If
                    Next
                    'Clear()
                    If dT_tbl.Rows.Count = 1 Then
                        For intj As Integer = 0 To dT_tbl.Rows.Count - 1
                            If dT_tbl.Rows(intj)("CurrentAmd") <> "D" Then
                                Dim cmd As New SqlCommand("USP_U_ImageManagerPrimary", con)
                                cmd.CommandType = CommandType.StoredProcedure
                                cmd.Parameters.AddWithValue("@TransRefID", dT_tbl.Rows(intj)("TransRefID"))
                                cmd.Parameters.AddWithValue("@ImgID", dT_tbl.Rows(intj)("ImgID"))
                                cmd.Parameters.AddWithValue("@TransModID", CInt(ViewState("TransModID")))
                                cmd.ExecuteNonQuery()
                            End If
                        Next
                    End If

                    If dT_tbl.Rows.Count = 0 Then
                        Dim dt As New DataTable
                        dt = Session("PDFTABLE" & "_" & HidGuid)
                        If dt.Rows.Count = 1 Then
                            For intk As Integer = 0 To dt.Rows.Count - 1
                                If dt.Rows(intk)("CurrentAmd") <> "D" Then
                                    Dim cmd As New SqlCommand("USP_U_ImageManagerPrimary", con)
                                    cmd.CommandType = CommandType.StoredProcedure
                                    cmd.Parameters.AddWithValue("@TransRefID", dt.Rows(intk)("TransRefID"))
                                    cmd.Parameters.AddWithValue("@ImgID", dt.Rows(intk)("ImgID"))
                                    cmd.Parameters.AddWithValue("@TransModID", CInt(ViewState("TransModID")))
                                    cmd.ExecuteNonQuery()
                                End If
                            Next
                        End If
                    End If

                    Session("IMGTABLE" & "_" & HidGuid) = dT_tbl
                    '   Session("TBLPRIMARY" & "_" & HidGuid) = dT_tbl

                    LblMsg.ForeColor = Drawing.Color.Green
                    LblMsg.Text = "Deleted Successfully"
                    'Display(ViewState("TransRefID"))
                Else
                    LblMsg.ForeColor = Drawing.Color.Green
                    LblMsg.Text = "Please Select Checkbox to Delete"
                End If
            End If
            con.Close()
            imageListDisplay()

        Catch ex As Exception
            Lblerr.ForeColor = Drawing.Color.Red
            Lblerr.Text = ex.Message

        End Try
    End Sub
    Protected Sub DTLImgBtn_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
        Try
            Dim dr_row() As DataRow
            Dim sumObject As Object
            Dim PrimaryRowID As String = ""
            Dim ImgBtn As ImageButton = CType(sender, ImageButton)
            Dim pImg As Integer
            If Not Session("IMGTABLE" & "_" & HidGuid) Is Nothing Then
                dt_Master = Session("IMGTABLE" & "_" & HidGuid)
                If dt_Master.Rows.Count > 0 Then
                    dr_row = dt_Master.Select("Sno = '" + (ImgBtn.CommandArgument) + "'")
                    If dr_row.Length > 0 Then
                        For IntK As Integer = 0 To dr_row.Length - 1
                            PrimaryRowID = CStr(ImgBtn.CommandArgument)
                            ImgPv.Visible = True
                            ImgPv.ImageUrl = "~/" + MainFolderName + "/" + SubFolderImage + "/" + dr_row(IntK)("ImgName").ToString()
                            LblImgName.Text = dr_row(IntK)("ImgName").ToString()
                            pImg = dr_row(IntK)("PrimaryImg").ToString()
                        Next
                    End If
                    ViewState("PrimaryRowID") = PrimaryRowID
                    'LkBtnPrimary.Text = "Set as Primary Image"
                    'LkBtnPrimary.CommandArgument = "S1"
                    'LkBtnPrimary.Visible = True
                    If pImg > 0 Then
                        LkBtnPrimary.Visible = False
                    End If
                End If
            End If
        Catch ex As Exception
            Lblerr.ForeColor = Drawing.Color.Red
            Lblerr.Text = ex.Message
        End Try
    End Sub
    Protected Sub LkBtnPrimary_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles LkBtnPrimary.Click
        Try
            Dim dr_row() As DataRow
            Dim dr_Chk() As DataRow
            Dim RowID As String = (ViewState("PrimaryRowID"))
            RowID.TrimEnd(",")
            If LkBtnPrimary.CommandArgument = "S1" Then
                If Not ViewState("PrimaryRowID") Is Nothing Then
                    If Not Session("IMGTABLE" & "_" & HidGuid) Is Nothing Then
                        dt_Master = Session("IMGTABLE" & "_" & HidGuid)
                        If dt_Master.Rows.Count > 0 Then
                            dr_Chk = dt_Master.Select("PrimaryImg>0")
                            If dr_Chk.Length > 0 Then
                                For x As Integer = 0 To dr_Chk.Length - 1
                                    dr_Chk(x)("PrimaryImg") = 0
                                    dr_Chk(x)("CurrentAmd") = "U"
                                Next
                            End If
                            dr_row = dt_Master.Select("Sno='" + RowID + "'")
                            If dr_row.Length > 0 Then
                                For x As Integer = 0 To dr_row.Length - 1
                                    dr_row(x)("PrimaryImg") = 1
                                    If dr_row(x)("ImgID") > 0 Then
                                        dr_row(x)("CurrentAmd") = "U"
                                    Else
                                        dr_row(x)("CurrentAmd") = "I"
                                    End If
                                Next
                                hid_PImgchk.Value = "1"
                            End If
                            dt_Master.AcceptChanges()
                            Session("IMGTABLE" & "_" & HidGuid) = dt_Master
                        End If
                    End If
                End If
            End If
            imageListDisplay()
        Catch ex As Exception
            Lblerr.ForeColor = Drawing.Color.Red
            Lblerr.Text = ex.Message
        End Try
    End Sub
    Sub Initial_PrimarySet()
        Try
            Dim dr_row() As DataRow
            Dim dr_Chk() As DataRow
            If Not Session("IMGTABLE" & "_" & HidGuid) Is Nothing Then
                dt_Master = Session("IMGTABLE" & "_" & HidGuid)
                If dt_Master.Rows.Count = 1 Then
                    dr_Chk = dt_Master.Select("PrimaryImg>0")

                    If dr_Chk.Length > 0 Then
                        For x As Integer = 0 To dr_Chk.Length - 1
                            dr_Chk(x)("PrimaryImg") = 0
                            dr_Chk(x)("CurrentAmd") = "U"
                        Next
                    End If
                    Dim Sno As String = dt_Master.Rows(0)(0)
                    dr_row = dt_Master.Select("Sno='" + Sno + "'")
                    If dr_row.Length > 0 Then
                        For x As Integer = 0 To dr_row.Length - 1
                            dr_row(x)("PrimaryImg") = 1
                            If dr_row(x)("ImgID") > 0 Then
                                dr_row(x)("CurrentAmd") = "U"
                            Else
                                dr_row(x)("CurrentAmd") = "I"
                            End If
                        Next
                        hid_PImgchk.Value = "1"
                    End If
                    dt_Master.AcceptChanges()
                    Session("IMGTABLE" & "_" & HidGuid) = dt_Master
                    imageListDisplay()
                End If
            End If
        Catch ex As Exception
            Lblerr.ForeColor = Drawing.Color.Red
            Lblerr.Text = ex.Message
        End Try
    End Sub
    Protected Sub BtnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnSave.Click
        Try
            Dim ID As String = ""
            Dim con As SqlConnection = New SqlConnection(strcon)
            Dim DR_RowI() As DataRow
            Dim DR_RowU() As DataRow
            Dim sumObject As Object
            CurrentDate = DateTime.Now.ToString()
            Validation()
            'LblMsg.Text = ""

            Dim dtImage As New DataTable
            Dim dtPdf As New DataTable
            Dim dtxls As New DataTable
            Dim dtdocs As New DataTable

            If Not Session("PDFTABLE" & "_" & HidGuid) Is Nothing Then
                dtPdf = Session("PDFTABLE" & "_" & HidGuid)
            Else
                Dt_CreatePDF()
                dtPdf = Session("PDFTABLE" & "_" & HidGuid)
            End If
            If Not Session("IMGTABLE" & "_" & HidGuid) Is Nothing Then
                dtImage = Session("IMGTABLE" & "_" & HidGuid)
            Else
                Dt_Create()
                dtImage = Session("IMGTABLE" & "_" & HidGuid)
            End If

            If Not Session("XlsTABLE" & "_" & HidGuid) Is Nothing Then
                dtxls = Session("XlsTABLE" & "_" & HidGuid)
            Else
                Dt_CreateXls()
                dtxls = Session("XlsTABLE" & "_" & HidGuid)
            End If

            If Not Session("docsTABLE" & "_" & HidGuid) Is Nothing Then
                dtdocs = Session("docsTABLE" & "_" & HidGuid)
            Else
                Dt_Createdocs()
                dtdocs = Session("docsTABLE" & "_" & HidGuid)
            End If
            ' If dtImage.Rows.Count > 1 Then
            'dt_Master.Clear()
            'End If

            'If dtPdf.Rows.Count <= 0 And dtImage.Rows.Count > 0 Then
            '    dt_Master = dtImage
            'ElseIf dtImage.Rows.Count <= 0 And dtPdf.Rows.Count > 0 Then
            '    dt_Master = dtPdf
            'ElseIf dtPdf.Rows.Count > 0 And dtImage.Rows.Count > 0 Then
            '    'If dtPdf.Rows.Count > 0 Then
            '    '    dt_Master = dtPdf
            '    'End If
            '    'If dtImage.Rows.Count > 0 Then
            '    '    dt_Master.Merge(dtImage, True, Global.System.Data.MissingSchemaAction.Ignore)
            '    'End If
            '    dt_Master = dtPdf.Clone()
            '    dt_Master.Merge(dtPdf, True, MissingSchemaAction.Ignore)

            '    Dim distinctRows() As DataRow = dtImage.AsEnumerable().Except(dt_Master.AsEnumerable(), DataRowComparer.Default).ToArray()
            '    For Each row As DataRow In distinctRows
            '        dt_Master.ImportRow(row)
            '    Next
            'End If


            Dim tables As New List(Of DataTable)

            If dtPdf IsNot Nothing AndAlso dtPdf.Rows.Count > 0 Then tables.Add(dtPdf)
            If dtImage IsNot Nothing AndAlso dtImage.Rows.Count > 0 Then tables.Add(dtImage)
            If dtxls IsNot Nothing AndAlso dtxls.Rows.Count > 0 Then tables.Add(dtxls)
            If dtdocs IsNot Nothing AndAlso dtdocs.Rows.Count > 0 Then tables.Add(dtdocs)

            If tables.Count > 0 Then

                ' Clone structure from first available table
                dt_Master = tables(0).Clone()

                For Each dt In tables

                    Dim distinctRows = dt.AsEnumerable().
                        Except(dt_Master.AsEnumerable(), DataRowComparer.Default)

                    For Each row In distinctRows
                        dt_Master.ImportRow(row)
                    Next

                Next

            End If


            'If LblMsg.Text = "" Then
            If dt_Master.Rows.Count > 0 Then
                'Clear()
                sumObject = dt_Master.Compute("sum(PrimaryImg)", "")
                If sumObject > 0 Then
                    DR_RowI = dt_Master.Select("CurrentAmd = 'I'")
                    DR_RowU = dt_Master.Select("CurrentAmd = 'U'")
                    con.Open()
                    For i As Integer = 0 To DR_RowI.Length - 1
                        Dim SQLcmd As SqlCommand = New SqlCommand("USP_IU_ImageManagerHandling", con)
                        SQLcmd.CommandType = CommandType.StoredProcedure
                        Dim cmd1 As New SqlCommand("USP_10095_U_voucherImageReQuire", con)
                        cmd1.CommandType = CommandType.StoredProcedure
                        If DR_RowI(i)("TransRefID") > 0 Then
                            SQLcmd.Parameters.AddWithValue("@ImgID", DR_RowI(i)("ImgID"))
                            SQLcmd.Parameters.AddWithValue("@TransRefID", DR_RowI(i)("TransRefID"))
                            SQLcmd.Parameters.AddWithValue("@TransModID", ViewState("TransModID"))
                            SQLcmd.Parameters.AddWithValue("@ImgName", DR_RowI(i)("ImgName"))
                            SQLcmd.Parameters.AddWithValue("@PrimaryImg", DR_RowI(i)("PrimaryImg"))
                            SQLcmd.Parameters.AddWithValue("@OrgImgData", DR_RowI(i)("OrgImgData"))
                            SQLcmd.Parameters.AddWithValue("@ThmbImgData", DR_RowI(i)("ThmbImgData"))
                            SQLcmd.Parameters.AddWithValue("@OrgImageht", DR_RowI(i)("OrgImageht"))
                            SQLcmd.Parameters.AddWithValue("@OrgImageWidth", DR_RowI(i)("OrgImageWidth"))
                            SQLcmd.Parameters.AddWithValue("@CreatedOn", CDate(CurrentDate))
                            SQLcmd.Parameters.AddWithValue("@Created_ExecutiveID", CInt(Session("empid")))
                            SQLcmd.Parameters.AddWithValue("@UpdatedOn", "")
                            SQLcmd.Parameters.AddWithValue("@Updated_ExecutiveID", "")
                            SQLcmd.Parameters.AddWithValue("@FileType", DR_RowI(i)("FileType"))
                            SQLcmd.Parameters.AddWithValue("@PDFData", IIf(IsDBNull(DR_RowI(i)("PDFData")), 0, DR_RowI(i)("PDFData")))
                            cmd1.Parameters.AddWithValue("@VoucherID", DR_RowI(i)("TransRefID"))

                            Dim ImgId As Integer = SQLcmd.ExecuteScalar()
                            cmd1.ExecuteScalar()
                        End If
                    Next
                    For j As Integer = 0 To DR_RowU.Length - 1
                        Dim SQLcmd As SqlCommand = New SqlCommand("USP_IU_ImageManagerHandling", con)
                        SQLcmd.CommandType = CommandType.StoredProcedure
                        Dim cmd1 As New SqlCommand("USP_10095_U_voucherImageReQuire", con)
                        cmd1.CommandType = CommandType.StoredProcedure
                        If DR_RowU(j)("TransRefID") > 0 Then
                            SQLcmd.Parameters.AddWithValue("@ImgID", DR_RowU(j)("ImgID"))
                            SQLcmd.Parameters.AddWithValue("@TransRefID", DR_RowU(j)("TransRefID"))
                            SQLcmd.Parameters.AddWithValue("@TransModID", ViewState("TransModID"))
                            SQLcmd.Parameters.AddWithValue("@ImgName", DR_RowU(j)("ImgName"))
                            SQLcmd.Parameters.AddWithValue("@PrimaryImg", DR_RowU(j)("PrimaryImg"))
                            SQLcmd.Parameters.AddWithValue("@OrgImgData", DR_RowU(j)("OrgImgData"))
                            SQLcmd.Parameters.AddWithValue("@ThmbImgData", DR_RowU(j)("ThmbImgData"))
                            SQLcmd.Parameters.AddWithValue("@OrgImageht", DR_RowU(j)("OrgImageht"))
                            SQLcmd.Parameters.AddWithValue("@OrgImageWidth", DR_RowU(j)("OrgImageWidth"))
                            SQLcmd.Parameters.AddWithValue("@CreatedOn", "")
                            SQLcmd.Parameters.AddWithValue("@Created_ExecutiveID", "")
                            SQLcmd.Parameters.AddWithValue("@UpdatedOn", CDate(CurrentDate))
                            SQLcmd.Parameters.AddWithValue("@Updated_ExecutiveID", CInt(Session("empid")))
                            SQLcmd.Parameters.AddWithValue("@FileType", DR_RowU(j)("FileType"))
                            SQLcmd.Parameters.AddWithValue("@PDFData", IIf(IsDBNull(DR_RowU(j)("PDFData")), 0, DR_RowU(j)("PDFData")))
                            cmd1.Parameters.AddWithValue("@VoucherID", DR_RowU(j)("TransRefID"))
                           
                            Dim ImgId As Integer = SQLcmd.ExecuteScalar()
                            cmd1.ExecuteScalar()
                        End If
                    Next

                    con.Close()
                    ImgPv.ImageUrl = ""
                    LblImgName.Text = ""
                    Display(dt_Master.Rows(0)("TransRefID"))
                    LblMsg.ForeColor = Drawing.Color.Green
                    LblMsg.Text = "Saved Successfully"
                    BtnSave.Enabled = False
                    BtnDelete.Enabled = False
                    LkbtnUpload.Enabled = False
                    FileUpl.Enabled = False
                    DisableControls()
                    gvDetails.Enabled = False
                    gvWords.Enabled = False
                    gvXls.Enabled = False


                    DTLImageList.Enabled = False
                    LblTransName.Enabled = False
                    LblCapTransRef.Enabled = False
                    LblTransRef.Enabled = False
                    LblCapTransDescp.Enabled = False
                    LblTransDescp.Enabled = False
                    'Else
                    '    LblMsg.ForeColor = Drawing.Color.Red
                    '    LblMsg.Text = "Primary image is mandatory"
                End If
                'Else
                '    LblMsg.ForeColor = Drawing.Color.Green
                '    LblMsg.Text = "Data not Exists to Save"
            End If
            imageListDisplay()
            'End If

        Catch ex As Exception
            Lblerr.ForeColor = Drawing.Color.Red
            Lblerr.Text = ex.Message
        End Try
    End Sub
    Protected Sub LkbtnUpload_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles LkbtnUpload.Click
        Try
            Lblerr.Text = ""
            Dim fileName As String = FileUpl.FileName.ToString()
            Dim type As String = FileUpl.PostedFile.ContentType
            If type = "application/pdf" Then
                type = Path.ChangeExtension(Path.GetRandomFileName(), ".Pdf")
                PdfUpload()
            ElseIf fileName.Contains(".xlsx") Or fileName.Contains(".xls") Or fileName.Contains(".csv") Then
                If fileName.Contains(".xlsx") Then
                    excelupload()
                Else
                    Lblerr.ForeColor = Drawing.Color.Red
                    Lblerr.Text = "only .xlsx format is supported"
                End If


            ElseIf fileName.Contains(".doc") Or fileName.Contains(".docx") Then
                If fileName.Contains(".docx") Then
                 
                    wordUpload()
                Else
                    Lblerr.ForeColor = Drawing.Color.Red
                    Lblerr.Text = "only .docx format is supported"
                End If

            Else
                ImageUpload()
            End If
            '   upnlimg.Update()

        Catch ex As Exception
            Lblerr.ForeColor = Drawing.Color.Red
            Lblerr.Text = ex.Message
        End Try
    End Sub
    Private Sub PdfUpload()
        lblMessage.Text = ""
        If FileUpl.HasFile Then
            Dim path As String
            Dim fileExt As String = System.IO.Path.GetExtension(FileUpl.FileName)
            Dim length As Integer = FileUpl.PostedFile.ContentLength
            Dim fileSize As Integer = FileUpl.PostedFile.ContentLength
            If fileSize > 1048576 Then
                lblMessage.ForeColor = System.Drawing.Color.Red
                lblMessage.Text = "File size cannot be greater than 1 MB"
            Else
                If Validation(length, fileExt, FileUpl.FileName) Then
                    Dim fs As Stream = FileUpl.PostedFile.InputStream
                    Dim br As BinaryReader = New BinaryReader(fs)
                    Dim bytes As Byte() = br.ReadBytes(CType(fs.Length, Int32))
                    Dim Image As HttpPostedFile = FileUpl.PostedFile
                    Dim fileName As String = FileUpl.FileName.ToString()
                    Dim type As String = FileUpl.PostedFile.ContentType
                    Dim dR As DataRow
                    Dim Sno As Integer
                    If Session("PDFTABLE" & "_" & HidGuid) Is Nothing Then
                        Dt_CreatePDF()
                        dR = dt_PDF.NewRow()
                        Sno = 1
                    Else
                        dt_PDF = Session("PDFTABLE" & "_" & HidGuid)
                        Dim dPChk() As DataRow
                        dPChk = dt_PDF.Select("ImgName='" & fileName & "'")
                        If dPChk.Length > 0 Then
                            Lblerr.ForeColor = Drawing.Color.Red
                            Lblerr.Text = "File already exists with same name"
                            Exit Sub
                        End If
                    End If
                    'Dim DPExist() As DataRow
                    'DPExist = dt_Master.Select("FileType='Application/pdf'")
                    'If DPExist.Length > 0 Then
                    '    dR = DPExist(0)
                    '    path = Server.MapPath("~/")
                    '    dR("ImgName") = fileName
                    '    dR("PDFData") = bytes
                    'Else

                    dR = dt_PDF.NewRow()
                    If dt_PDF.Rows.Count > 0 Then
                        Sno = dt_PDF.Rows(dt_PDF.Rows.Count - 1)("Sno") + 1
                    Else
                        Sno = 1
                    End If
                    path = Server.MapPath("~/")

                    dR("Sno") = Sno.ToString
                    dR("ImgID") = 0
                    dR("TransRefID") = ViewState("TransRefID")
                    dR("ImgName") = fileName
                    dR("FileType") = type
                    'dR("ThmbBytLength") = thumbBytes.Length
                    dR("OrgImgData") = 0
                    dR("PDFData") = bytes
                    dR("ThmbImgData") = 0
                    dR("OrgImageht") = ""
                    dR("OrgImageWidth") = ""
                    dR("CurrentAmd") = "I"
                    dR("PrimaryImg") = 0
                    dt_PDF.Rows.Add(dR)
                    dt_PDF.AcceptChanges()
                    Session("PDFTABLE" & "_" & HidGuid) = dt_PDF
                    '   Session("TBLPDF" & "_" & HidGuid) = dt_PDF

                    gvDetails.DataSource = dt_PDF
                    gvDetails.DataBind()
                    If gvDetails.Rows.Count > 0 Then
                        pnldetails.Visible = True
                    Else
                        pnldetails.Visible = False
                    End If
                Else
                    Dim StrScript As String
                    If Not ViewState("ImgValidation") Is Nothing Then
                        If ViewState("ImgValidation") = "1" Then     'File Size Validation
                            StrScript = "Invalid File.\nFile Size allowed Less than or equal to " & ViewState("ImgResSize") & " kb."
                        ElseIf ViewState("ImgValidation") = "2" Then 'File Type Validation 
                            StrScript = "Invalid File Type.\nFile type must be .jpg,.jpeg,.gif,.png.,.pdf."
                        ElseIf ViewState("ImgValidation") = "3" Then 'File Name Validation 
                            StrScript = "Invalid File.\nFile Name length allowed Less than or equal to 50."
                        End If
                    Else
                        StrScript = "Invalid File Type.\nFile type must be .jpg,.jpeg,.gif,.png and Size allowed Less than or equal to " & ViewState("ImgResSize") & " kb and \nName length allowed Less than or equal to 50."
                    End If
                    ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('" & StrScript & "');", True)
                End If
            End If
        End If
    End Sub
    Private Sub ImageUpload()
        If FileUpl.HasFile Then
            Dim path As String
            Dim Fpath As String
            Dim ThumbPath As String
            Dim length As Integer = FileUpl.PostedFile.ContentLength
            Dim fileExt As String = System.IO.Path.GetExtension(FileUpl.FileName)
            If Validation(length, fileExt, FileUpl.FileName) Then
                Dim imgbyte As Byte() = New Byte(FileUpl.PostedFile.ContentLength - 1) {}
                Dim Image As HttpPostedFile = FileUpl.PostedFile
                Dim fileName As String = FileUpl.FileName.ToString()
                Dim type As String = FileUpl.PostedFile.ContentType
                Dim dR As DataRow
                Dim Sno As Integer
                If Session("IMGTABLE" & "_" & HidGuid) Is Nothing Then
                    Dt_Create()
                    dR = dt_Master.NewRow()
                    Sno = 1
                Else
                    dt_Master = Session("IMGTABLE" & "_" & HidGuid)
                    Dim drChk() As DataRow
                    drChk = dt_Master.Select("ImgName='" & fileName & "'")
                    If drChk.Length > 0 Then
                        Lblerr.ForeColor = Drawing.Color.Red
                        Lblerr.Text = "File already exists with same name"
                        Exit Sub
                    End If
                    dR = dt_Master.NewRow()
                    If dt_Master.Rows.Count > 0 Then
                        Sno = dt_Master.Rows(dt_Master.Rows.Count - 1)("Sno") + 1
                    Else
                        Sno = 1
                    End If
                End If
                path = Server.MapPath("~/")
                FileUpl.SaveAs(path + MainFolderName + "\" + SubFolderImage + "\" + fileName)
                Fpath = path + MainFolderName + "\" + SubFolderImage + "\"
                ThumbPath = path + MainFolderName + "\" + SubFolderThmb + "\"
                Dim bNewImage As Drawing.Bitmap = New Drawing.Bitmap(Fpath + fileName)
                Dim fs As New FileStream(Fpath + fileName, FileMode.Open, FileAccess.Read)
                Image.InputStream.Read(imgbyte, 0, CInt(fs.Length))
                fs.Read(imgbyte, 0, Convert.ToInt32(fs.Length))
                fs.Close()
                Dim ThmbImgName As String = CreateThumbnail(Fpath, fileName, 80, 80, ThumbPath)
                ImgPv.Visible = True
                ImgPv.ImageUrl = "~/" + MainFolderName + "/" + SubFolderImage + "/" + fileName
                ImgPv.AlternateText = fileName
                LblImgName.Text = fileName
                bNewImage.Dispose()
                Dim dir As New DirectoryInfo(MapPath("~/" + MainFolderName + "/" + SubFolderThmb + "/"))
                Dim files As FileInfo() = dir.GetFiles()
                Dim thumbBytes As Byte() = File.ReadAllBytes(files(0).DirectoryName + "\thumb_" + fileName)
                dR("Sno") = Sno.ToString
                dR("ImgID") = 0
                dR("TransRefID") = ViewState("TransRefID")
                dR("ImgName") = fileName
                'dR("OrgBytLength") = length
                'dR("ThmbBytLength") = thumbBytes.Length
                dR("OrgImgData") = imgbyte
                dR("PDFData") = 0
                dR("ThmbImgData") = thumbBytes
                dR("OrgImageht") = ""
                dR("OrgImageWidth") = ""
                dR("CurrentAmd") = "I"
                dR("PrimaryImg") = 0
                dR("FileType") = ""
                dt_Master.Rows.Add(dR)
                dt_Master.AcceptChanges()
                Session("IMGTABLE" & "_" & HidGuid) = dt_Master
                '   Session("TBLPRIMARY" & "_" & HidGuid) = dt_Master

                imageListDisplay()
                If dt_Master.Rows.Count > 0 Then
                    pnlimage.Visible = True
                Else
                    pnlimage.Visible = False
                End If
            Else
                Dim StrScript As String
                If Not ViewState("ImgValidation") Is Nothing Then
                    If ViewState("ImgValidation") = "1" Then     'File Size Validation
                        StrScript = "Invalid File.\nFile Size allowed Less than or equal to " & ViewState("ImgResSize") & " kb."
                    ElseIf ViewState("ImgValidation") = "2" Then 'File Type Validation 
                        StrScript = "Invalid File Type.\nFile type must be .jpg,.jpeg,.gif,.png.,.pdf."
                    ElseIf ViewState("ImgValidation") = "3" Then 'File Name Validation 
                        StrScript = "Invalid File.\nFile Name length allowed Less than or equal to 50."
                    End If
                Else
                    StrScript = "Invalid File Type.\nFile type must be .jpg,.jpeg,.gif,.png and Size allowed Less than or equal to " & ViewState("ImgResSize") & " kb and \nName length allowed Less than or equal to 50."
                End If
                ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('" & StrScript & "');", True)
            End If
        Else
            ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('Select a file & click upload');", True)
        End If
    End Sub
    Protected Sub lnkDownload_Click(ByVal sender As Object, ByVal e As EventArgs)
        Try
            Dim dr_row() As DataRow
            Dim dt As New DataTable
            dt = Session("PDFTABLE" & "_" & HidGuid)
            Dim lnkdownload As LinkButton = CType(sender, LinkButton)
            Dim FileContent As String = CType(sender, LinkButton).CommandArgument
            Dim Strsplit As String() = FileContent.Split(",")
            Dim ImgID As Integer = CInt(Strsplit(0))
            Dim ImgName As String = Strsplit(1)
            Dim bytes As Byte()
            dr_row = dt.Select("ImgID=" & ImgID & "AND ImgName='" & ImgName.ToString & "'")
            bytes = dr_row(0)("PDFData")
            Response.Clear()
            Response.Buffer = True
            Response.Charset = ""
            Response.Cache.SetCacheability(HttpCacheability.NoCache)
            Response.ContentType = "application/pdf"
            Response.AppendHeader("Content-Disposition", "attachment; filename=" + ImgName)
            Response.BinaryWrite(bytes)
            Response.Flush()
            Response.End()
        Catch ex As Exception
        End Try
    End Sub
    Private Sub GridDataBind()
        Dim dS As New DataSet
        Dim con As SqlConnection = New SqlConnection(strcon)
        con.Open()
        Session("PDFTABLE" & "_" & HidGuid) = Nothing
        Clear()
        Dim cmd As New SqlCommand("USP_S_PDFViewerGridBind", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@TransRefID", CInt(ViewState("TransRefID")))
        cmd.Parameters.AddWithValue("@TransModID", CInt(ViewState("TransModID")))
        Dim Da As SqlDataAdapter = New SqlDataAdapter(cmd)
        Da.Fill(dS)
        con.Close()
        gvDetails.DataSource = dS.Tables(0)
        gvDetails.DataBind()
        If gvDetails.Rows.Count > 0 Then
            pnldetails.Visible = True
        Else
            pnldetails.Visible = False

        End If
        Session("PDFTABLE" & "_" & HidGuid) = dS.Tables(0)
        '    Session("TBLPDF" + "_" + HidGuid) = dS.Tables(0)
    End Sub
  
    Protected Sub CheckPrimaryImg_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs)
        Dim chkImg As CheckBox = CType(sender, CheckBox)
        Dim row As DataListItem = (CType((CType(sender, CheckBox)).NamingContainer, DataListItem))
        Dim index As Integer = row.ItemIndex
        Dim dtImg As New DataTable
        dtImg = Session("IMGTABLE" & "_" & HidGuid)
        For i As Integer = 0 To dtImg.Rows.Count - 1
            dtImg.Rows(i)("PrimaryImg") = 0
        Next
        dtImg.AcceptChanges()
        Dim dr As DataRow = dtImg.Select.GetValue(index)
        If chkImg.Checked = True Then
            dr("PrimaryImg") = 1
        Else
            dr("PrimaryImg") = 0
        End If
        dtImg.AcceptChanges()
        Session("IMGTABLE" & "_" & HidGuid) = dtImg

        Dim chk As CheckBox = CType(sender, CheckBox)
        Dim rownumber As Integer = row.ItemIndex
        If chk.Checked Then
            Dim i As Integer
            For i = 0 To DTLImageList.Items.Count - 1

                If i <> rownumber Then
                    Dim chkcheckbox As CheckBox = CType(DTLImageList.Items(i).FindControl("ChkBoxImg"), CheckBox)
                    chkcheckbox.Checked = False
                End If
            Next
        End If
        If Not Session("PDFTABLE" & "_" & HidGuid) Is Nothing Then
            Dim dtPDF As New DataTable
            dtPDF = Session("PDFTABLE" & "_" & HidGuid)
            If dtPDF.Rows.Count > 0 Then
                For i As Integer = 0 To dtPDF.Rows.Count - 1
                    dtPDF.Rows(i)("PrimaryImg") = 0
                Next
                dtPDF.AcceptChanges()
                Session("PDFTABLE" & "_" & HidGuid) = dtPDF
                'dr = dtPDF.Select.GetValue(i)
                Dim tempLink = New LinkButton
                Dim tempCheckBox = New CheckBox()
                For Each gvRow As GridViewRow In gvDetails.Rows
                    tempLink = CType(gvRow.FindControl("lnkdelete"), LinkButton)
                    tempLink.Enabled = True
                    tempCheckBox = TryCast(gvRow.FindControl("ChkPrimary"), CheckBox)
                    If tempCheckBox IsNot Nothing Then
                        tempCheckBox.Checked = False
                    End If
                Next
            End If
        End If


        If Not Session("XlsTABLE" & "_" & HidGuid) Is Nothing Then
            Dim dtxls As New DataTable
            dtxls = Session("XlsTABLE" & "_" & HidGuid)
            If dtxls.Rows.Count > 0 Then
                For i As Integer = 0 To dtxls.Rows.Count - 1
                    dtxls.Rows(i)("PrimaryImg") = 0
                Next
                dtxls.AcceptChanges()
                Session("XlsTABLE" & "_" & HidGuid) = dtxls
                'dr = dtPDF.Select.GetValue(i)
                Dim tempLink = New LinkButton
                Dim tempCheckBox = New CheckBox()
                For Each gvRow As GridViewRow In gvXls.Rows
                    tempLink = CType(gvRow.FindControl("lnkdeletexls"), LinkButton)
                    tempLink.Enabled = True
                    tempCheckBox = TryCast(gvRow.FindControl("ChkPrimaryXls"), CheckBox)
                    If tempCheckBox IsNot Nothing Then
                        tempCheckBox.Checked = False
                    End If
                Next
            End If
        End If


        If Not Session("docsTABLE" & "_" & HidGuid) Is Nothing Then
            Dim dtxls As New DataTable
            dtxls = Session("docsTABLE" & "_" & HidGuid)
            If dtxls.Rows.Count > 0 Then
                For i As Integer = 0 To dtxls.Rows.Count - 1
                    dtxls.Rows(i)("PrimaryImg") = 0
                Next
                dtxls.AcceptChanges()
                Session("docsTABLE" & "_" & HidGuid) = dtxls
                'dr = dtPDF.Select.GetValue(i)
                Dim tempLink = New LinkButton
                Dim tempCheckBox = New CheckBox()
                For Each gvRow As GridViewRow In gvWords.Rows
                    tempLink = CType(gvRow.FindControl("lnkdeletedocs"), LinkButton)
                    tempLink.Enabled = True
                    tempCheckBox = TryCast(gvRow.FindControl("ChkPrimarydocs"), CheckBox)
                    If tempCheckBox IsNot Nothing Then
                        tempCheckBox.Checked = False
                    End If
                Next
            End If
        End If
    End Sub
    Private Sub Initial_PrimaryPDF()
        Try
            Dim dr_row() As DataRow
            Dim dr_Chk() As DataRow
            If Not Session("PDFTABLE" & "_" & HidGuid) Is Nothing Then
                dt_PDF = Session("PDFTABLE" & "_" & HidGuid)
                If dt_PDF.Rows.Count = 1 Then
                    dr_Chk = dt_PDF.Select("PrimaryImg>0")
                    If dr_Chk.Length > 0 Then
                        For x As Integer = 0 To dr_Chk.Length - 1
                            dr_Chk(x)("PrimaryImg") = 0
                            dr_Chk(x)("CurrentAmd") = "U"
                        Next
                    End If
                    Dim Sno As String = dt_PDF.Rows(0)(0)
                    dr_row = dt_PDF.Select("Sno='" + Sno + "'")
                    If dr_row.Length > 0 Then
                        For x As Integer = 0 To dr_row.Length - 1
                            dr_row(x)("PrimaryImg") = 1
                            If dr_row(x)("ImgID") > 0 Then
                                dr_row(x)("CurrentAmd") = "U"
                            Else
                                dr_row(x)("CurrentAmd") = "I"
                            End If
                        Next
                        hid_PImgchk.Value = "1"
                    End If
                    dt_PDF.AcceptChanges()
                    Session("PDFTABLE" & "_" & HidGuid) = dt_PDF
                End If
            End If
        Catch ex As Exception
            Lblerr.ForeColor = Drawing.Color.Red
            Lblerr.Text = ex.Message
        End Try
    End Sub
    Private Sub validation()
        Dim dtIMGS As New DataTable
        dtIMGS = Session("IMGTABLE" & "_" & HidGuid)

        Dim dtPDFS As New DataTable
        dtPDFS = Session("PDFTABLE" & "_" & HidGuid)


        Dim dtxls As New DataTable
        dtxls = Session("XlsTABLE" & "_" & HidGuid)

        Dim dtDoc As New DataTable
        dtDoc = Session("docsTABLE" & "_" & HidGuid)

        Dim ImageTableNtg As Integer
        Dim PdfTableNtg As Integer

        If Not dtIMGS Is Nothing Then
            If dtIMGS.Rows.Count = 1 Then
                ImageTableNtg = 1
            ElseIf dtIMGS.Rows.Count > 1 Then
                ImageTableNtg = 2
            Else
                ImageTableNtg = 0
            End If
        Else
            ImageTableNtg = 0
        End If

        If Not dtPDFS Is Nothing Then
            If dtPDFS.Rows.Count = 1 Then
                PdfTableNtg = 1
            ElseIf dtPDFS.Rows.Count > 1 Then
                PdfTableNtg = 2
            Else
                PdfTableNtg = 0
            End If
        Else
            PdfTableNtg = 0
        End If
        'If ImageTableNtg = 1 And PdfTableNtg = 0 Then
        '    Initial_PrimarySet()
        'End If

        'If ImageTableNtg = 0 And PdfTableNtg = 1 Then
        '    Initial_PrimaryPDF()
        'End If

        Dim strPrimaryImg As Integer = 0
        Dim strPrimaryPDF As Integer = 0

        Dim strPrimaryXls As Integer = 0
        Dim strPrimaryDocs As Integer = 0
        If Not dtIMGS Is Nothing Then
            If dtIMGS.Rows.Count > 0 Then
                Dim dr() As DataRow = dtIMGS.Select("PrimaryImg=1")
                If dr.Length > 0 Then
                    strPrimaryImg = dr.Length
                Else
                    strPrimaryImg = 0
                End If
            End If
        End If
        'dt_Master = Session("PDFTABLE")

        If Not dtPDFS Is Nothing Then
            Dim dr() As DataRow = dtPDFS.Select("PrimaryImg=1")
            If dr.Length > 0 Then
                strPrimaryPDF = dr.Length
            Else
                strPrimaryPDF = 0
            End If
        End If



        If Not dtxls Is Nothing Then
            Dim dr() As DataRow = dtxls.Select("PrimaryImg=1")
            If dr.Length > 0 Then
                strPrimaryXls = dr.Length
            Else
                strPrimaryXls = 0
            End If
        End If


        If Not dtDoc Is Nothing Then
            Dim dr() As DataRow = dtDoc.Select("PrimaryImg=1")
            If dr.Length > 0 Then
                strPrimaryDocs = dr.Length
            Else
                strPrimaryDocs = 0
            End If
        End If
        If (strPrimaryPDF = 0 And strPrimaryImg = 0 And strPrimaryDocs = 0 And strPrimaryXls = 0) Or (strPrimaryPDF >= 1 And strPrimaryImg >= 1 And strPrimaryDocs >= 1 And strPrimaryXls >= 1) Or (strPrimaryPDF > 1 Or strPrimaryImg > 1 And strPrimaryDocs > 1 And strPrimaryXls > 1) Then
            LblMsg.Text = "Please Select any One of Primary"
            Exit Sub
        End If
    End Sub
    Protected Sub lnkdelete_Click(ByVal sender As Object, ByVal e As EventArgs)
        Try
            Dim con As SqlConnection = New SqlConnection(strcon)
            Dim result As Integer
            If Session("IMGTABLE" & "_" & HidGuid) IsNot Nothing Then
                Dim Dts As New DataTable
                Dts.Columns.Add("Sno")
                Dts.Columns.Add("Name")
                Dts.Columns.Add("ImgID")
                Dts.Columns.Add("PrimaryImg")
                Dts.Columns.Add("OrgImgName")
                Dim dtImageMaster As New DataTable

                If Not Session("IMGTABLE" & "_" & HidGuid) Is Nothing Then
                    dtImageMaster = Session("IMGTABLE" & "_" & HidGuid)
                End If
                For Each sourcerow As DataRow In dtImageMaster.Rows
                    Dim destRow As DataRow = Dts.NewRow()
                    For Each colname As String In "ImgName"
                        destRow("Sno") = sourcerow("Sno")
                        destRow("Name") = "thumb_" + sourcerow("ImgName")
                        destRow("ImgID") = sourcerow("ImgID")
                        destRow("PrimaryImg") = sourcerow("PrimaryImg")
                        destRow("OrgImgName") = sourcerow("ImgName")
                    Next
                    Dts.Rows.Add(destRow)
                Next
                Dts.AcceptChanges()
                DTLImageList.DataSource = Dts
                DTLImageList.DataBind()
                DTLImageList.RepeatColumns = 9
                DTLImageList.RepeatDirection = RepeatDirection.Horizontal
                DTLImageList.Visible = True
            End If


            Dim dr_row() As DataRow
            Dim dt As New DataTable
            dt = Session("PDFTABLE" & "_" & HidGuid)
            Dim lnkdownload As LinkButton = CType(sender, LinkButton)
            Dim FileContent As String = CType(sender, LinkButton).CommandArgument
            Dim Strsplit As String() = FileContent.Split(",")
            Dim ImgID As Integer = CInt(Strsplit(0))
            Dim ImgName As String = Strsplit(1)
            Dim resultPDF As Integer
            dr_row = dt.Select("ImgID=" & ImgID & "AND ImgName='" & ImgName.ToString & "'")
            If ImgID = 0 Then
                dt.Rows.Remove(dr_row(0))
                dt.AcceptChanges()
                Session("PDFTABLE" & "_" & HidGuid) = dt
                gvDetails.DataSource = dt
                gvDetails.DataBind()

            Else
                Dim lnkbtn As LinkButton = TryCast(sender, LinkButton)
                Dim gvrow As GridViewRow = TryCast(lnkbtn.NamingContainer, GridViewRow)

                con.Open()
                Dim cmd As New SqlCommand("USP_D_PDFManagerDeletion", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@TransRefID", CInt(ViewState("TransRefID")))
                cmd.Parameters.AddWithValue("@ImgID", ImgID)
                cmd.Parameters.AddWithValue("@TransModID", CInt(ViewState("TransModID")))
                resultPDF = cmd.ExecuteNonQuery()
                con.Close()
                If resultPDF = 1 Then
                    dt.Rows.Remove(dr_row(0))
                    dt.AcceptChanges()
                    Session("PDFTABLE" & "_" & HidGuid) = dt
                    gvDetails.DataSource = dt
                    gvDetails.DataBind()
                    result = resultPDF
                    con.Open()
                    'If dt.Rows.Count = 1 Then
                    '    For intj As Integer = 0 To dt.Rows.Count - 1
                    '        If dt.Rows(intj)("CurrentAmd") <> "D" Then
                    '            Dim cmd1 As New SqlCommand("USP_U_ImageManagerPrimary", con)
                    '            cmd1.CommandType = CommandType.StoredProcedure
                    '            cmd1.Parameters.AddWithValue("@TransRefID", dt.Rows(intj)("TransRefID"))
                    '            cmd1.Parameters.AddWithValue("@ImgID", dt.Rows(intj)("ImgID"))
                    '            cmd1.Parameters.AddWithValue("@TransModID", CInt(ViewState("TransModID")))
                    '            cmd1.ExecuteNonQuery()
                    '        End If
                    '    Next
                    'End If

                    'If dt.Rows.Count = 0 Then
                    '    Dim dT_tbl As New DataTable
                    '    dT_tbl = Session("IMGTABLE" & "_" & HidGuid)
                    '    If dT_tbl.Rows.Count = 1 Then
                    '        For intk As Integer = 0 To dT_tbl.Rows.Count - 1
                    '            If dT_tbl.Rows(intk)("CurrentAmd") <> "D" Then
                    '                Dim cmd2 As New SqlCommand("USP_U_ImageManagerPrimary", con)
                    '                cmd2.CommandType = CommandType.StoredProcedure
                    '                cmd2.Parameters.AddWithValue("@TransRefID", dT_tbl.Rows(intk)("TransRefID"))
                    '                cmd2.Parameters.AddWithValue("@ImgID", dT_tbl.Rows(intk)("ImgID"))
                    '                cmd2.Parameters.AddWithValue("@TransModID", CInt(ViewState("TransModID")))
                    '                cmd2.ExecuteNonQuery()
                    '            End If
                    '        Next
                    '    End If
                    'End If

                    con.Close()
                End If
            End If




         


      


            'If result = 1 Then


            '    If dtxls.Rows.Count = 0 Then
            '        Dim dT_tbl As New DataTable
            '        dT_tbl = Session("IMGTABLE" & "_" & HidGuid)
            '        If dT_tbl.Rows.Count = 1 Then
            '            For intk As Integer = 0 To dT_tbl.Rows.Count - 1
            '                If dT_tbl.Rows(intk)("CurrentAmd") <> "D" Then
            '                    Dim cmd2 As New SqlCommand("USP_U_ImageManagerPrimary", con)
            '                    cmd2.CommandType = CommandType.StoredProcedure
            '                    cmd2.Parameters.AddWithValue("@TransRefID", dT_tbl.Rows(intk)("TransRefID"))
            '                    cmd2.Parameters.AddWithValue("@ImgID", dT_tbl.Rows(intk)("ImgID"))
            '                    cmd2.Parameters.AddWithValue("@TransModID", CInt(ViewState("TransModID")))
            '                    cmd2.ExecuteNonQuery()
            '                End If
            '            Next
            '        End If
            '    End If

            '    con.Close()
            'End If

            LblMsg.ForeColor = Drawing.Color.Green
            LblMsg.Text = "Deleted Successfully"
        Catch ex As Exception
        End Try
    End Sub
    Protected Sub gvrecords_RowDataBound(ByVal sender As Object, ByVal e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim ImgName As String = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ImgName"))
            Dim lnkbtnresult As LinkButton = DirectCast(e.Row.FindControl("lnkdelete"), LinkButton)
            Dim cb1Pdf As CheckBox = DirectCast(e.Row.FindControl("ChkPrimary"), CheckBox)
            If cb1Pdf.Checked = True Then
                lnkbtnresult.Enabled = False
                lnkbtnresult.Attributes.Add("onclick", "javascript:return Confirmationfalse()")
            Else
                lnkbtnresult.Enabled = True
                lnkbtnresult.Attributes.Add("onclick", "javascript:return ConfirmationBox('" & ImgName & "')")

            End If
        End If
    End Sub
    Protected Sub CheckPrimaryPDF_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs)
        Dim row As GridViewRow = (CType((CType(sender, CheckBox)).NamingContainer, GridViewRow))
        Dim index As Integer = row.RowIndex
        Dim cb1Pdf As CheckBox = CType(gvDetails.Rows(index).FindControl("ChkPrimary"), CheckBox)
        Dim CblDelete As LinkButton = CType(gvDetails.Rows(index).FindControl("lnkdelete"), LinkButton)
        'Dim ImgName As String = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ImgName"))
        Dim ImgName As String = row.Cells(0).Text.Trim()
        Dim dtPDF As New DataTable
        dtPDF = Session("PDFTABLE" & "_" & HidGuid)
        For i As Integer = 0 To dtPDF.Rows.Count - 1
            dtPDF.Rows(i)("PrimaryImg") = 0
        Next
        dtPDF.AcceptChanges()
        Dim dr As DataRow
        dr = dtPDF.Select.GetValue(index)
        Dim tempLink = New LinkButton
        For Each gvRow As GridViewRow In gvDetails.Rows
            tempLink = CType(gvRow.FindControl("lnkdelete"), LinkButton)
            tempLink.Enabled = True
        Next
        If cb1Pdf.Checked = True Then
            dr("PrimaryImg") = 1
            CblDelete.Enabled = False
            CblDelete.Attributes.Add("onclick", "javascript:return Confirmationfalse()")
        Else
            dr("PrimaryImg") = 0
            CblDelete.Enabled = True
            CblDelete.Attributes.Add("onclick", "javascript:return ConfirmationBox('" & ImgName & "')")
        End If
        dtPDF.AcceptChanges()
        Session("PDFTABLE" & "_" & HidGuid) = dtPDF
       
        Dim chk As CheckBox = CType(sender, CheckBox)
        Dim gv As GridViewRow = CType(chk.NamingContainer, GridViewRow)
        Dim rownumber As Integer = gv.RowIndex

        If chk.Checked Then
            Dim i As Integer

            For i = 0 To gvDetails.Rows.Count - 1

                If i <> rownumber Then
                    Dim chkcheckbox As CheckBox = (CType((gvDetails.Rows(i).FindControl("ChkPrimary")), CheckBox))
                    chkcheckbox.Checked = False
                End If
            Next
        End If

        Dim cnt As Integer = DTLImageList.Items.Count
        For i As Integer = 0 To cnt - 1
            Dim chkImg As CheckBox = CType(DTLImageList.Items(i).FindControl("ChkBoxImg"), CheckBox)
            If cb1Pdf.Checked = True Then
                chkImg.Checked = False
                Dim dtImgC As New DataTable
                dtImgC = Session("IMGTABLE" & "_" & HidGuid)
                Dim drT As DataRow = dtImgC.Select.GetValue(i)
                If chkImg.Checked = True Then
                    drT("PrimaryImg") = 1
                Else
                    drT("PrimaryImg") = 0
                End If
                dtImgC.AcceptChanges()
                Session("IMGTABLE" & "_" & HidGuid) = dtImgC
            End If
        Next

        If Not Session("XlsTABLE" & "_" & HidGuid) Is Nothing Then
            Dim dtxls As New DataTable
            dtxls = Session("XlsTABLE" & "_" & HidGuid)
            If dtxls.Rows.Count > 0 Then
                For i As Integer = 0 To dtxls.Rows.Count - 1
                    dtxls.Rows(i)("PrimaryImg") = 0
                Next
                dtxls.AcceptChanges()
                Session("XlsTABLE" & "_" & HidGuid) = dtxls
                'dr = dtPDF.Select.GetValue(i)
                Dim tempLink1 = New LinkButton
                Dim tempCheckBox = New CheckBox()
                For Each gvRow As GridViewRow In gvXls.Rows
                    tempLink1 = CType(gvRow.FindControl("lnkdeletexls"), LinkButton)
                    tempLink1.Enabled = True
                    tempCheckBox = TryCast(gvRow.FindControl("ChkPrimaryXls"), CheckBox)
                    If tempCheckBox IsNot Nothing Then
                        tempCheckBox.Checked = False
                    End If
                Next
            End If
        End If

        If Not Session("docsTABLE" & "_" & HidGuid) Is Nothing Then
            Dim dtxls As New DataTable
            dtxls = Session("docsTABLE" & "_" & HidGuid)
            If dtxls.Rows.Count > 0 Then
                For i As Integer = 0 To dtxls.Rows.Count - 1
                    dtxls.Rows(i)("PrimaryImg") = 0
                Next
                dtxls.AcceptChanges()
                Session("docsTABLE" & "_" & HidGuid) = dtxls
                'dr = dtPDF.Select.GetValue(i)
                Dim tempLink1 = New LinkButton
                Dim tempCheckBox = New CheckBox()
                For Each gvRow As GridViewRow In gvWords.Rows
                    tempLink1 = CType(gvRow.FindControl("lnkdeletedocs"), LinkButton)
                    tempLink1.Enabled = True
                    tempCheckBox = TryCast(gvRow.FindControl("ChkPrimarydocs"), CheckBox)
                    If tempCheckBox IsNot Nothing Then
                        tempCheckBox.Checked = False
                    End If
                Next
            End If
        End If
    End Sub
    Private Sub DisableControls()
        Try
            Dim cnt As Integer = DTLImageList.Items.Count
            For i As Integer = 0 To cnt - 1
                Dim chk As CheckBox = CType(DTLImageList.Items(i).FindControl("ChkBoxImg"), CheckBox)
                chk.Enabled = False
            Next
            For Each gvRow As GridViewRow In gvDetails.Rows
                Dim lnkdelete = TryCast(gvRow.FindControl("lnkdelete"), LinkButton)
                lnkdelete.Enabled = False
                lnkdelete.Attributes.Add("onclick", "javascript:return Confirmationfalse()")
            Next


            For Each gvRow As GridViewRow In gvWords.Rows
                Dim lnkdelete = TryCast(gvRow.FindControl("lnkdeletedocs"), LinkButton)
                lnkdelete.Enabled = False
                lnkdelete.Attributes.Add("onclick", "javascript:return Confirmationfalse()")
            Next

            For Each gvRow As GridViewRow In gvXls.Rows
                Dim lnkdelete = TryCast(gvRow.FindControl("lnkdeletexls"), LinkButton)
                lnkdelete.Enabled = False
                lnkdelete.Attributes.Add("onclick", "javascript:return Confirmationfalse()")
            Next
        Catch ex As Exception
        End Try
    End Sub

    Private Sub excelupload()
        Dim fileStream As Stream = FileUpl.PostedFile.InputStream
        Dim memStream As New MemoryStream()
        fileStream.CopyTo(memStream)
        memStream.Position = 0



        If FileUpl.HasFile Then
            Dim path As String
            Dim Fpath As String
            Dim ThumbPath As String
            Dim length As Integer = FileUpl.PostedFile.ContentLength
            Dim fileExt As String = System.IO.Path.GetExtension(FileUpl.FileName)
            If Validation(length, fileExt, FileUpl.FileName) Then
                Dim imgbyte As Byte() = New Byte(FileUpl.PostedFile.ContentLength - 1) {}
                Dim Image As HttpPostedFile = FileUpl.PostedFile
                Dim fileName As String = FileUpl.FileName.ToString()
                Dim type As String = FileUpl.PostedFile.ContentType
                Dim dR As DataRow
                Dim Sno As Integer
                If Session("XlsTABLE" & "_" & HidGuid) Is Nothing Then
                    Dt_CreateXls()
                    dR = dt_Xls.NewRow()
                    Sno = 1
                Else
                    dt_Xls = Session("XlsTABLE" & "_" & HidGuid)
                    Dim drChk() As DataRow
                    drChk = dt_Xls.Select("ImgName='" & fileName & "'")
                    If drChk.Length > 0 Then
                        Lblerr.ForeColor = Drawing.Color.Red
                        Lblerr.Text = "File already exists with same name"
                        Exit Sub
                    End If
                    dR = dt_Xls.NewRow()
                    If dt_Xls.Rows.Count > 0 Then
                        Sno = dt_Xls.Rows(dt_Xls.Rows.Count - 1)("Sno") + 1
                    Else
                        Sno = 1
                    End If
                End If
                path = Server.MapPath("~/")
                FileUpl.SaveAs(path + MainFolderName + "\" + SubFolderImage + "\" + fileName)
                Fpath = path + MainFolderName + "\" + SubFolderImage + "\"
                ThumbPath = path + MainFolderName + "\" + SubFolderThmb + "\"
                'Dim bNewImage As Drawing.Bitmap = New Drawing.Bitmap(Fpath + fileName)
                'Dim fs As New FileStream(Fpath + fileName, FileMode.Open, FileAccess.Read)
                'Image.InputStream.Read(imgbyte, 0, CInt(fs.Length))
                'fs.Read(imgbyte, 0, Convert.ToInt32(fs.Length))
                'fs.Close()
                'Dim ThmbImgName As String = CreateThumbnail(Fpath, fileName, 80, 80, ThumbPath)
                'ImgPv.Visible = True
                'ImgPv.ImageUrl = "~/" + MainFolderName + "/" + SubFolderImage + "/" + fileName
                'ImgPv.AlternateText = fileName
                'LblImgName.Text = fileName
                'bNewImage.Dispose()
                'Dim dir As New DirectoryInfo(MapPath("~/" + MainFolderName + "/" + SubFolderThmb + "/"))
                'Dim files As FileInfo() = dir.GetFiles()
                'Dim thumbBytes As Byte() = File.ReadAllBytes(files(0).DirectoryName + "\thumb_" + fileName)
                dR("Sno") = Sno.ToString
                dR("ImgID") = 0
                dR("TransRefID") = ViewState("TransRefID")
                dR("ImgName") = fileName
                'dR("OrgBytLength") = length
                'dR("ThmbBytLength") = thumbBytes.Length
                dR("OrgImgData") = memStream.ToArray()
                dR("PDFData") = 0
                dR("ThmbImgData") = memStream.ToArray()
                dR("OrgImageht") = ""
                dR("OrgImageWidth") = ""
                dR("CurrentAmd") = "I"
                dR("PrimaryImg") = 0
                dR("FileType") = ""
                dt_Xls.Rows.Add(dR)
                dt_Xls.AcceptChanges()
                Session("XlsTABLE" & "_" & HidGuid) = dt_Xls
                gvXls.DataSource = dt_Xls
                gvXls.DataBind()

                If gvXls.Rows.Count > 0 Then
                    pnlxls.Visible = True
                Else
                    pnlxls.Visible = False
                End If
                '     imageListDisplay()
            End If
        End If

    End Sub

    Private Sub gridDataBindxls()
        Dim dS As New DataSet
        Dim con As SqlConnection = New SqlConnection(strcon)
        con.Open()
        Session("XlsTABLE" & "_" & HidGuid) = Nothing
        Clear()
        Dim cmd As New SqlCommand("USP_S_XlsViewerGridBind", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@TransRefID", CInt(ViewState("TransRefID")))
        cmd.Parameters.AddWithValue("@TransModID", CInt(ViewState("TransModID")))
        Dim Da As SqlDataAdapter = New SqlDataAdapter(cmd)
        Da.Fill(dS)
        con.Close()
        gvXls.DataSource = dS.Tables(0)
        gvXls.DataBind()
        If gvXls.Rows.Count > 0 Then
            pnlxls.Visible = True
        Else
            pnlxls.Visible = False

        End If
        Session("XlsTABLE" & "_" & HidGuid) = dS.Tables(0)
        '   Session("TBLXls" + "_" + HidGuid) = dS.Tables(0)
    End Sub

    Protected Sub XlslnkDownload_Click(ByVal sender As Object, ByVal e As EventArgs)
        Try
            Dim dr_row() As DataRow
            Dim dt As New DataTable
            dt = Session("XlsTABLE" & "_" & HidGuid)
            Dim lnkdownload As LinkButton = CType(sender, LinkButton)
            Dim FileContent As String = CType(sender, LinkButton).CommandArgument
            Dim Strsplit As String() = FileContent.Split(",")
            Dim ImgID As Integer = CInt(Strsplit(0))
            Dim ImgName As String = Strsplit(1)
            Dim bytes As Byte()
            dr_row = dt.Select("ImgID=" & ImgID & "AND ImgName='" & ImgName.ToString & "'")
            bytes = dr_row(0)("OrgImgData")
            Response.Clear()
            Response.Buffer = True
            Response.Charset = ""
            Response.Cache.SetCacheability(HttpCacheability.NoCache)
            Response.ContentType = "application/Xlsx"
            Response.AppendHeader("Content-Disposition", "attachment; filename=" + ImgName)
            Response.BinaryWrite(bytes)
            Response.Flush()
            Response.End()
        Catch ex As Exception
        End Try
    End Sub

    Protected Sub CheckPrimaryXls_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs)
        Dim row As GridViewRow = (CType((CType(sender, CheckBox)).NamingContainer, GridViewRow))
        Dim index As Integer = row.RowIndex
        Dim cb1Xls As CheckBox = CType(gvXls.Rows(index).FindControl("ChkPrimaryXls"), CheckBox)
        Dim CblDelete As LinkButton = CType(gvXls.Rows(index).FindControl("lnkdeletexls"), LinkButton)
        'Dim ImgName As String = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ImgName"))
        Dim ImgName As String = row.Cells(0).Text.Trim()
        Dim dtXls As New DataTable
        dtXls = Session("XlsTABLE" & "_" & HidGuid)
        For i As Integer = 0 To dtXls.Rows.Count - 1
            dtXls.Rows(i)("PrimaryImg") = 0
        Next
        dtXls.AcceptChanges()
        Dim dr As DataRow
        dr = dtXls.Select.GetValue(index)
        Dim tempLink = New LinkButton
        For Each gvRow As GridViewRow In gvXls.Rows
            tempLink = CType(gvRow.FindControl("lnkdeletexls"), LinkButton)
            tempLink.Enabled = True
        Next
        If cb1Xls.Checked = True Then
            dr("PrimaryImg") = 1
            CblDelete.Enabled = False
            CblDelete.Attributes.Add("onclick", "javascript:return Confirmationfalse()")
        Else
            dr("PrimaryImg") = 0
            CblDelete.Enabled = True
            CblDelete.Attributes.Add("onclick", "javascript:return ConfirmationBox('" & ImgName & "')")
        End If
        dtXls.AcceptChanges()
        Session("XlsTABLE" & "_" & HidGuid) = dtXls

        Dim chk As CheckBox = CType(sender, CheckBox)
        Dim gv As GridViewRow = CType(chk.NamingContainer, GridViewRow)
        Dim rownumber As Integer = gv.RowIndex

        If chk.Checked Then
            Dim i As Integer

            For i = 0 To gvXls.Rows.Count - 1

                If i <> rownumber Then
                    Dim chkcheckbox As CheckBox = (CType((gvXls.Rows(i).FindControl("ChkPrimaryXls")), CheckBox))
                    chkcheckbox.Checked = False
                End If
            Next
        End If

        Dim cnt As Integer = DTLImageList.Items.Count
        For i As Integer = 0 To cnt - 1
            Dim chkImg As CheckBox = CType(DTLImageList.Items(i).FindControl("ChkBoxImg"), CheckBox)
            If cb1Xls.Checked = True Then
                chkImg.Checked = False
                Dim dtImgC As New DataTable
                dtImgC = Session("IMGTABLE" & "_" & HidGuid)
                Dim drT As DataRow = dtImgC.Select.GetValue(i)
                If chkImg.Checked = True Then
                    drT("PrimaryImg") = 1
                Else
                    drT("PrimaryImg") = 0
                End If
                dtImgC.AcceptChanges()
                Session("IMGTABLE" & "_" & HidGuid) = dtImgC
            End If
        Next


        If Not Session("PDFTABLE" & "_" & HidGuid) Is Nothing Then
            Dim dtPDF As New DataTable
            dtPDF = Session("PDFTABLE" & "_" & HidGuid)
            If dtPDF.Rows.Count > 0 Then
                For i As Integer = 0 To dtPDF.Rows.Count - 1
                    dtPDF.Rows(i)("PrimaryImg") = 0
                Next
                dtPDF.AcceptChanges()
                Session("PDFTABLE" & "_" & HidGuid) = dtPDF
                'dr = dtPDF.Select.GetValue(i)
                Dim tempLink1 = New LinkButton
                Dim tempCheckBox = New CheckBox()
                For Each gvRow As GridViewRow In gvDetails.Rows
                    tempLink1 = CType(gvRow.FindControl("lnkdelete"), LinkButton)
                    tempLink1.Enabled = True
                    tempCheckBox = TryCast(gvRow.FindControl("ChkPrimary"), CheckBox)
                    If tempCheckBox IsNot Nothing Then
                        tempCheckBox.Checked = False
                    End If
                Next
            End If
        End If


        If Not Session("docsTABLE" & "_" & HidGuid) Is Nothing Then
            Dim dtPDF As New DataTable
            dtPDF = Session("docsTABLE" & "_" & HidGuid)
            If dtPDF.Rows.Count > 0 Then
                For i As Integer = 0 To dtPDF.Rows.Count - 1
                    dtPDF.Rows(i)("PrimaryImg") = 0
                Next
                dtPDF.AcceptChanges()
                Session("docsTABLE" & "_" & HidGuid) = dtPDF
                'dr = dtPDF.Select.GetValue(i)
                Dim tempLink1 = New LinkButton
                Dim tempCheckBox = New CheckBox()
                For Each gvRow As GridViewRow In gvWords.Rows
                    tempLink1 = CType(gvRow.FindControl("lnkdeletedocs"), LinkButton)
                    tempLink1.Enabled = True
                    tempCheckBox = TryCast(gvRow.FindControl("ChkPrimarydocs"), CheckBox)
                    If tempCheckBox IsNot Nothing Then
                        tempCheckBox.Checked = False
                    End If
                Next
            End If
        End If
    End Sub

    Private Sub wordUpload()
        Dim fileStream As Stream = FileUpl.PostedFile.InputStream
        Dim memStream As New MemoryStream()
        fileStream.CopyTo(memStream)
        memStream.Position = 0



        If FileUpl.HasFile Then
            Dim path As String
            Dim Fpath As String
            Dim ThumbPath As String
            Dim length As Integer = FileUpl.PostedFile.ContentLength
            Dim fileExt As String = System.IO.Path.GetExtension(FileUpl.FileName)
            If Validation(length, fileExt, FileUpl.FileName) Then
                Dim imgbyte As Byte() = New Byte(FileUpl.PostedFile.ContentLength - 1) {}
                Dim Image As HttpPostedFile = FileUpl.PostedFile
                Dim fileName As String = FileUpl.FileName.ToString()
                Dim type As String = FileUpl.PostedFile.ContentType
                Dim dR As DataRow
                Dim Sno As Integer
                If Session("docsTABLE" & "_" & HidGuid) Is Nothing Then
                    Dt_Createdocs()
                    dR = dt_docs.NewRow()
                    Sno = 1
                Else
                    dt_docs = Session("docsTABLE" & "_" & HidGuid)
                    Dim drChk() As DataRow
                    drChk = dt_docs.Select("ImgName='" & fileName & "'")
                    If drChk.Length > 0 Then
                        Lblerr.ForeColor = Drawing.Color.Red
                        Lblerr.Text = "File already exists with same name"
                        Exit Sub
                    End If
                    dR = dt_docs.NewRow()
                    If dt_docs.Rows.Count > 0 Then
                        Sno = dt_docs.Rows(dt_docs.Rows.Count - 1)("Sno") + 1
                    Else
                        Sno = 1
                    End If
                End If
                path = Server.MapPath("~/")
                FileUpl.SaveAs(path + MainFolderName + "\" + SubFolderImage + "\" + fileName)
                Fpath = path + MainFolderName + "\" + SubFolderImage + "\"
                ThumbPath = path + MainFolderName + "\" + SubFolderThmb + "\"
                'Dim bNewImage As Drawing.Bitmap = New Drawing.Bitmap(Fpath + fileName)
                'Dim fs As New FileStream(Fpath + fileName, FileMode.Open, FileAccess.Read)
                'Image.InputStream.Read(imgbyte, 0, CInt(fs.Length))
                'fs.Read(imgbyte, 0, Convert.ToInt32(fs.Length))
                'fs.Close()
                'Dim ThmbImgName As String = CreateThumbnail(Fpath, fileName, 80, 80, ThumbPath)
                'ImgPv.Visible = True
                'ImgPv.ImageUrl = "~/" + MainFolderName + "/" + SubFolderImage + "/" + fileName
                'ImgPv.AlternateText = fileName
                'LblImgName.Text = fileName
                'bNewImage.Dispose()
                'Dim dir As New DirectoryInfo(MapPath("~/" + MainFolderName + "/" + SubFolderThmb + "/"))
                'Dim files As FileInfo() = dir.GetFiles()
                'Dim thumbBytes As Byte() = File.ReadAllBytes(files(0).DirectoryName + "\thumb_" + fileName)
                dR("Sno") = Sno.ToString
                dR("ImgID") = 0
                dR("TransRefID") = ViewState("TransRefID")
                dR("ImgName") = fileName
                'dR("OrgBytLength") = length
                'dR("ThmbBytLength") = thumbBytes.Length
                dR("OrgImgData") = memStream.ToArray()
                dR("PDFData") = 0
                dR("ThmbImgData") = memStream.ToArray()
                dR("OrgImageht") = ""
                dR("OrgImageWidth") = ""
                dR("CurrentAmd") = "I"
                dR("PrimaryImg") = 0
                dR("FileType") = ""
                dt_docs.Rows.Add(dR)
                dt_docs.AcceptChanges()
                Session("docsTABLE" & "_" & HidGuid) = dt_docs
                gvWords.DataSource = dt_docs
                gvWords.DataBind()

                If gvWords.Rows.Count > 0 Then
                    pnlwords.Visible = True
                Else
                    pnlwords.Visible = False
                End If
                '   imageListDisplay()

            End If
        End If

    End Sub
    Protected Sub WordlnkDownload_Click(ByVal sender As Object, ByVal e As EventArgs)
        Try
            Dim dr_row() As DataRow
            Dim dt As New DataTable
            dt = Session("docsTABLE" & "_" & HidGuid)
            Dim lnkdownload As LinkButton = CType(sender, LinkButton)
            Dim FileContent As String = CType(sender, LinkButton).CommandArgument
            Dim Strsplit As String() = FileContent.Split(",")
            Dim ImgID As Integer = CInt(Strsplit(0))
            Dim ImgName As String = Strsplit(1)
            Dim bytes As Byte()
            dr_row = dt.Select("ImgID=" & ImgID & "AND ImgName='" & ImgName.ToString & "'")
            bytes = dr_row(0)("OrgImgData")
            Response.Clear()
            Response.Buffer = True
            Response.Charset = ""
            Response.Cache.SetCacheability(HttpCacheability.NoCache)
            Response.ContentType = "application/docs"
            Response.AppendHeader("Content-Disposition", "attachment; filename=" + ImgName)
            Response.BinaryWrite(bytes)
            Response.Flush()
            Response.End()
        Catch ex As Exception
        End Try
    End Sub

    Protected Sub gvXls_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim ImgName As String = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ImgName"))
            Dim lnkbtnresult As LinkButton = DirectCast(e.Row.FindControl("lnkdeletexls"), LinkButton)
            Dim cb1Xls As CheckBox = DirectCast(e.Row.FindControl("ChkPrimaryXls"), CheckBox)
            If cb1Xls.Checked = True Then
                lnkbtnresult.Enabled = False
                lnkbtnresult.Attributes.Add("onclick", "javascript:return Confirmationfalse()")
            Else
                lnkbtnresult.Enabled = True
                lnkbtnresult.Attributes.Add("onclick", "javascript:return ConfirmationBox('" & ImgName & "')")

            End If
        End If
    End Sub

    Private Sub gridDataBindword()
        Dim dS As New DataSet
        Dim con As SqlConnection = New SqlConnection(strcon)
        con.Open()
        Session("docsTABLE" & "_" & HidGuid) = Nothing
        Clear()
        Dim cmd As New SqlCommand("USP_S_DocsViewerGridBind", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@TransRefID", CInt(ViewState("TransRefID")))
        cmd.Parameters.AddWithValue("@TransModID", CInt(ViewState("TransModID")))
        Dim Da As SqlDataAdapter = New SqlDataAdapter(cmd)
        Da.Fill(dS)
        con.Close()
        gvWords.DataSource = dS.Tables(0)
        gvWords.DataBind()
        If gvWords.Rows.Count > 0 Then
            pnlwords.Visible = True
        Else
            pnlwords.Visible = False

        End If
        Session("docsTABLE" & "_" & HidGuid) = dS.Tables(0)
        '   Session("TBLdocs" & "_" & HidGuid) = dS.Tables(0)

    End Sub

    Protected Sub gvdocs_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim ImgName As String = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ImgName"))
            Dim lnkbtnresult As LinkButton = DirectCast(e.Row.FindControl("lnkdeletedocs"), LinkButton)
            Dim cb1docs As CheckBox = DirectCast(e.Row.FindControl("ChkPrimarydocs"), CheckBox)
            If cb1docs.Checked = True Then
                lnkbtnresult.Enabled = False
                lnkbtnresult.Attributes.Add("onclick", "javascript:return Confirmationfalse()")
            Else
                lnkbtnresult.Enabled = True
                lnkbtnresult.Attributes.Add("onclick", "javascript:return ConfirmationBox('" & ImgName & "')")

            End If
        End If
    End Sub



    Protected Sub CheckPrimarydocs_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs)
        Dim row As GridViewRow = (CType((CType(sender, CheckBox)).NamingContainer, GridViewRow))
        Dim index As Integer = row.RowIndex
        Dim cb1docs As CheckBox = CType(gvWords.Rows(index).FindControl("ChkPrimarydocs"), CheckBox)
        Dim CblDelete As LinkButton = CType(gvWords.Rows(index).FindControl("lnkdeletedocs"), LinkButton)
        'Dim ImgName As String = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ImgName"))
        Dim ImgName As String = row.Cells(0).Text.Trim()
        Dim dtdocs As New DataTable
        dtdocs = Session("docsTABLE" & "_" & HidGuid)
        For i As Integer = 0 To dtdocs.Rows.Count - 1
            dtdocs.Rows(i)("PrimaryImg") = 0
        Next
        dtdocs.AcceptChanges()
        Dim dr As DataRow
        dr = dtdocs.Select.GetValue(index)
        Dim tempLink = New LinkButton
        For Each gvRow As GridViewRow In gvWords.Rows
            tempLink = CType(gvRow.FindControl("lnkdeletedocs"), LinkButton)
            tempLink.Enabled = True
        Next
        If cb1docs.Checked = True Then
            dr("PrimaryImg") = 1
            CblDelete.Enabled = False
            CblDelete.Attributes.Add("onclick", "javascript:return Confirmationfalse()")
        Else
            dr("PrimaryImg") = 0
            CblDelete.Enabled = True
            CblDelete.Attributes.Add("onclick", "javascript:return ConfirmationBox('" & ImgName & "')")
        End If
        dtdocs.AcceptChanges()
        Session("docsTABLE" & "_" & HidGuid) = dtdocs

        Dim chk As CheckBox = CType(sender, CheckBox)
        Dim gv As GridViewRow = CType(chk.NamingContainer, GridViewRow)
        Dim rownumber As Integer = gv.RowIndex

        If chk.Checked Then
            Dim i As Integer

            For i = 0 To gvWords.Rows.Count - 1

                If i <> rownumber Then
                    Dim chkcheckbox As CheckBox = (CType((gvWords.Rows(i).FindControl("ChkPrimarydocs")), CheckBox))
                    chkcheckbox.Checked = False
                End If
            Next
        End If

        Dim cnt As Integer = DTLImageList.Items.Count
        For i As Integer = 0 To cnt - 1
            Dim chkImg As CheckBox = CType(DTLImageList.Items(i).FindControl("ChkBoxImg"), CheckBox)
            If cb1docs.Checked = True Then
                chkImg.Checked = False
                Dim dtImgC As New DataTable
                dtImgC = Session("IMGTABLE" & "_" & HidGuid)
                Dim drT As DataRow = dtImgC.Select.GetValue(i)
                If chkImg.Checked = True Then
                    drT("PrimaryImg") = 1
                Else
                    drT("PrimaryImg") = 0
                End If
                dtImgC.AcceptChanges()
                Session("IMGTABLE" & "_" & HidGuid) = dtImgC
            End If
        Next

        If Not Session("XlsTABLE" & "_" & HidGuid) Is Nothing Then
            Dim dtxls As New DataTable
            dtxls = Session("XlsTABLE" & "_" & HidGuid)
            If dtxls.Rows.Count > 0 Then
                For i As Integer = 0 To dtxls.Rows.Count - 1
                    dtxls.Rows(i)("PrimaryImg") = 0
                Next
                dtxls.AcceptChanges()
                Session("XlsTABLE" & "_" & HidGuid) = dtxls
                'dr = dtPDF.Select.GetValue(i)
                Dim tempLink1 = New LinkButton
                Dim tempCheckBox = New CheckBox()
                For Each gvRow As GridViewRow In gvXls.Rows
                    tempLink1 = CType(gvRow.FindControl("lnkdeletexls"), LinkButton)
                    tempLink1.Enabled = True
                    tempCheckBox = TryCast(gvRow.FindControl("ChkPrimaryXls"), CheckBox)
                    If tempCheckBox IsNot Nothing Then
                        tempCheckBox.Checked = False
                    End If
                Next
            End If
        End If

        If Not Session("PDFTABLE" & "_" & HidGuid) Is Nothing Then
            Dim dtPdf As New DataTable
            dtPdf = Session("PDFTABLE" & "_" & HidGuid)
            If dtPdf.Rows.Count > 0 Then
                For i As Integer = 0 To dtPdf.Rows.Count - 1
                    dtPdf.Rows(i)("PrimaryImg") = 0
                Next
                dtPdf.AcceptChanges()
                Session("PDFTABLE" & "_" & HidGuid) = dtPdf
                'dr = dtPDF.Select.GetValue(i)
                Dim tempLink1 = New LinkButton
                Dim tempCheckBox = New CheckBox()
                For Each gvRow As GridViewRow In gvDetails.Rows
                    tempLink1 = CType(gvRow.FindControl("lnkdelete"), LinkButton)
                    tempLink1.Enabled = True
                    tempCheckBox = TryCast(gvRow.FindControl("ChkPrimary"), CheckBox)
                    If tempCheckBox IsNot Nothing Then
                        tempCheckBox.Checked = False
                    End If
                Next
            End If
        End If
    End Sub

    Protected Sub lnkdeletexls_Click(sender As Object, e As EventArgs)
        Dim dr_rowxls() As DataRow
        Dim dtxls As New DataTable
        Dim con As SqlConnection = New SqlConnection(strcon)
        Dim result As Integer
        Dim ImgID As Integer
        dtxls = Session("xlsTABLE" & "_" & HidGuid)
        Dim lnkdownloadxls As LinkButton = CType(sender, LinkButton)
        Dim FileContentxls As String = CType(sender, LinkButton).CommandArgument
        Dim Strsplitxls As String() = FileContentxls.Split(",")
        Dim ImgIDxls As Integer = CInt(Strsplitxls(0))
        Dim ImgNamexls As String = Strsplitxls(1)
        Dim resultxls As Integer
        dr_rowxls = dtxls.Select("ImgID=" & ImgIDxls & "AND ImgName='" & ImgNamexls.ToString & "'")
        If ImgIDxls = 0 Then
            dtxls.Rows.Remove(dr_rowxls(0))
            dtxls.AcceptChanges()
            Session("xlsTABLE" & "_" & HidGuid) = dtxls
            gvXls.DataSource = dtxls
            gvXls.DataBind()



        Else
            Dim lnkbtn As LinkButton = TryCast(sender, LinkButton)
            Dim gvrow As GridViewRow = TryCast(lnkbtn.NamingContainer, GridViewRow)
            ' Dim con As SqlConnection = New SqlConnection(strcon)
            con.Open()
            Dim cmd As New SqlCommand("USP_D_XLSManagerDeletion", con)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@TransRefID", CInt(ViewState("TransRefID")))
            cmd.Parameters.AddWithValue("@ImgID", ImgIDxls)
            cmd.Parameters.AddWithValue("@TransModID", CInt(ViewState("TransModID")))
            resultxls = cmd.ExecuteNonQuery()
            con.Close()
            If resultxls = 1 Then
                dtxls.Rows.Remove(dr_rowxls(0))
                dtxls.AcceptChanges()
                Session("xlsTABLE" & "_" & HidGuid) = dtxls
                gvXls.DataSource = dtxls
                gvXls.DataBind()
                result = resultxls

                con.Open()
                'If dtxls.Rows.Count = 1 Then
                '    For intj As Integer = 0 To dtxls.Rows.Count - 1
                '        If dtxls.Rows(intj)("CurrentAmd") <> "D" Then
                '            Dim cmd1 As New SqlCommand("USP_U_ImageManagerPrimary", con)
                '            cmd1.CommandType = CommandType.StoredProcedure
                '            cmd1.Parameters.AddWithValue("@TransRefID", dtxls.Rows(intj)("TransRefID"))
                '            cmd1.Parameters.AddWithValue("@ImgID", dtxls.Rows(intj)("ImgID"))
                '            cmd1.Parameters.AddWithValue("@TransModID", CInt(ViewState("TransModID")))
                '            cmd1.ExecuteNonQuery()
                '        End If
                '    Next
                'End If
                con.Close()
            End If
        End If
        LblMsg.ForeColor = Drawing.Color.Green
        LblMsg.Text = "Deleted Successfully"

    End Sub

    Protected Sub lnkdeletedocs_Click(sender As Object, e As EventArgs)
        Dim dr_rowdocs() As DataRow
        Dim dtdocs As New DataTable
        Dim con As SqlConnection = New SqlConnection(strcon)
        Dim result As Integer
        Dim ImgID As Integer
        dtdocs = Session("docsTABLE" & "_" & HidGuid)
        Dim lnkdownloaddocs As LinkButton = CType(sender, LinkButton)
        Dim FileContentdocs As String = CType(sender, LinkButton).CommandArgument
        Dim Strsplitdocs As String() = FileContentdocs.Split(",")
        Dim ImgIDdocs As Integer = CInt(Strsplitdocs(0))
        Dim ImgNamedocs As String = Strsplitdocs(1)
        Dim resultdocs As Integer
        dr_rowdocs = dtdocs.Select("ImgID=" & ImgIDdocs & "AND ImgName='" & ImgNamedocs.ToString & "'")
        If ImgIDdocs = 0 Then
            dtdocs.Rows.Remove(dr_rowdocs(0))
            dtdocs.AcceptChanges()
            Session("docsTABLE" & "_" & HidGuid) = dtdocs
            gvWords.DataSource = dtdocs
            gvWords.DataBind()

        Else
            Dim lnkbtn As LinkButton = TryCast(sender, LinkButton)
            Dim gvrow As GridViewRow = TryCast(lnkbtn.NamingContainer, GridViewRow)
            '  Dim con As SqlConnection = New SqlConnection(strcon)
            con.Open()
            Dim cmd As New SqlCommand("USP_D_docsManagerDeletion", con)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@TransRefID", CInt(ViewState("TransRefID")))
            cmd.Parameters.AddWithValue("@ImgID", ImgIDdocs)
            cmd.Parameters.AddWithValue("@TransModID", CInt(ViewState("TransModID")))
            resultdocs = cmd.ExecuteNonQuery()
            con.Close()
            If resultdocs = 1 Then
                dtdocs.Rows.Remove(dr_rowdocs(0))
                dtdocs.AcceptChanges()
                Session("docsTABLE" & "_" & HidGuid) = dtdocs
                gvWords.DataSource = dtdocs
                gvWords.DataBind()
                result = resultdocs

                con.Open()
                'If dtdocs.Rows.Count = 1 Then
                '    For intj As Integer = 0 To dtdocs.Rows.Count - 1
                '        If dtdocs.Rows(intj)("CurrentAmd") <> "D" Then
                '            Dim cmd1 As New SqlCommand("USP_U_ImageManagerPrimary", con)
                '            cmd1.CommandType = CommandType.StoredProcedure
                '            cmd1.Parameters.AddWithValue("@TransRefID", dtdocs.Rows(intj)("TransRefID"))
                '            cmd1.Parameters.AddWithValue("@ImgID", dtdocs.Rows(intj)("ImgID"))
                '            cmd1.Parameters.AddWithValue("@TransModID", CInt(ViewState("TransModID")))
                '            cmd1.ExecuteNonQuery()
                '        End If
                '    Next
                'End If
                con.Close()
            End If
        End If
        LblMsg.ForeColor = Drawing.Color.Green
        LblMsg.Text = "Deleted Successfully"
        '   upnlimg.Update()
    End Sub

    Protected Sub gvXls_RowDataBound1(sender As Object, e As GridViewRowEventArgs) Handles gvXls.RowDataBound

    End Sub

    Protected Sub lnkView_Click(sender As Object, e As EventArgs)
        Dim lnk As LinkButton = CType(sender, LinkButton)
        'Get clicked GridViewRow
        Dim row As GridViewRow = CType(lnk.NamingContainer, GridViewRow)

        'Row index
        Dim rowIndex As Integer = row.RowIndex

        Dim args As String() = lnk.CommandArgument.Split(","c)

        Dim imgID As String = args(0)
        Dim imgName As String = args(1)
        '      Response.Redirect("../Sales/SOPDFViewer.aspx?GUID=" & HidGuid & "&ImgID=" & imgID)
        Dim url As String = "../Sales/SOPDFViewer.aspx?GUID=" & HidGuid & "&ImgID=" & imgID & "&Form=2" & "&Rowindex=" & rowIndex

        Dim script As String = "window.open('" & url & "', '_blank');"
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "OpenNewTab", script, True)
    End Sub



    Protected Sub lnkxlsView_Click(sender As Object, e As EventArgs)
        'Response.Redirect("../Sales/XlsViewer_1.aspx?GUID=" & HidGuid)

        Dim lnk As LinkButton = CType(sender, LinkButton)
        'Get clicked GridViewRow
        Dim row As GridViewRow = CType(lnk.NamingContainer, GridViewRow)

        'Row index
        Dim rowIndex As Integer = row.RowIndex
        Dim args As String() = lnk.CommandArgument.Split(","c)

        Dim imgID As String = args(0)
        Dim imgName As String = args(1)
        '      Response.Redirect("../Sales/SOPDFViewer.aspx?GUID=" & HidGuid & "&ImgID=" & imgID)
        Dim url As String = "../Sales/XlsViewer_1.aspx?GUID=" & HidGuid & "&ImgID=" & imgID & "&Form=2" & "&Rowindex=" & rowIndex

        Dim script As String = "window.open('" & url & "', '_blank');"
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "OpenNewTab", script, True)
    End Sub

    Protected Sub lnkDocView_Click(sender As Object, e As EventArgs)
        Dim lnk As LinkButton = CType(sender, LinkButton)
        'Get clicked GridViewRow
        Dim row As GridViewRow = CType(lnk.NamingContainer, GridViewRow)

        'Row index
        Dim rowIndex As Integer = row.RowIndex
        Dim args As String() = lnk.CommandArgument.Split(","c)

        Dim imgID As String = args(0)
        Dim imgName As String = args(1)
        '      Response.Redirect("../Sales/SOPDFViewer.aspx?GUID=" & HidGuid & "&ImgID=" & imgID)
        Dim url As String = "../Sales/WordViewer.aspx?GUID=" & HidGuid & "&ImgID=" & imgID & "&Form=2" & "&Rowindex=" & rowIndex

        Dim script As String = "window.open('" & url & "', '_blank');"
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "OpenNewTab", script, True)
    End Sub
End Class


