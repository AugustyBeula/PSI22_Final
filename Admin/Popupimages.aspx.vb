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


Partial Class Admin_Popupimages
    Inherits System.Web.UI.Page
    Dim MainFolderName As String
    Dim SubFolderImage As String

    Dim dbac As New DBAccess.DBAccess
    Dim dt_Master As New System.Data.DataTable
    Dim dt_PDF As New System.Data.DataTable
    Dim DtMerge As New System.Data.DataTable
    Dim TransRefID As String = ""
    Dim Itemcode As String = ""
    Dim CurrentDate As String
    Dim strcon As String = ConfigurationManager.AppSettings("sqlConnection")
    Dim dt_DBManager As New System.Data.DataTable
    Dim SubFolderThmb As String
    Dim strPDFText As Byte()

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            Dim TransRef() As String
            Dim TransModID() As String

            'ScriptManager1.RegisterPostBackControl(BtnPdfItem)

            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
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
               
                ImgPv.Visible = False
                LblImgName.Text = ""
                Session("PDFTABLEAF") = Nothing
                aOptionsImgSize()
                If Not Page.IsPostBack Then
                    GridDataBind()
                    Display(ViewState("TransRefID"))

                    Dim ImgName As String
                    Dim FileType As String
                    Dim dtImg As New DataTable
                    dtImg = Session("PDFTABLEAF")
                    If Not dtImg Is Nothing Then
                        If dtImg.Rows.Count > 0 Then
                            For lngRow = 0 To dtImg.Rows.Count - 1
                                If dtImg.Rows(lngRow)("PrimaryImg") = 1 Then
                                    ImgName = dtImg.Rows(lngRow)("ImgName").ToString()
                                    FileType = dtImg.Rows(lngRow)("FileType").ToString()
                                    Session("strImageName") = ImgName
                                    lnkImgName_Click(ImgName, FileType)
                                End If
                            Next

                        End If
                    End If
                End If
            End If

            If Session("TGCheck") = "1" Then
                hidListDark.Value = Session("TGCheck")
                Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript>fnLedgerListPage();</script>")
            ElseIf Session("TGCheckF") = "2" Then
                hidListDark.Value = Session("TGCheckF")
                Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript>fnLedgerListPage();</script>")
            End If

        Catch ex As Exception
            Lblerr.ForeColor = Drawing.Color.Red
            Lblerr.Text = ex.Message
        End Try
    End Sub

    Public Function Display(ByVal Id As String)
        Try

            Dim dS As New DataSet
            Dim Path, Fpath As String
            Dim con As SqlConnection = New SqlConnection(strcon)
            con.Open()
            Clear()
            Session("IMGTABLEAF") = Nothing
            Dim cmd As New SqlCommand("USP_S_ImageManagerDisplayForAudit", con)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@TransRefID", CInt(Id))
            cmd.Parameters.AddWithValue("@TransModID", CInt(ViewState("TransModID")))
            Dim Da As SqlDataAdapter = New SqlDataAdapter(cmd)
            Da.Fill(dS)
            If dS IsNot Nothing Then
                If Not Session("IMGTABLEAF") Is Nothing Then
                    dt_Master = Session("IMGTABLEAF")
                    dt_Master.Rows.Clear()
                End If
                dt_Master = dS.Tables(0)
                If dt_Master.Rows.Count > 0 Then
                    For intI As Integer = 0 To dt_Master.Rows.Count - 1
                        Path = Server.MapPath("~/")
                        Fpath = Path + MainFolderName + "\" + SubFolderImage + "\"
                        Dim fileStream As New FileStream(Fpath + dt_Master.Rows(intI)("ImgName"), FileMode.Create, FileAccess.ReadWrite)
                        If dt_Master.Rows(intI)("FileType").ToString() = "application/pdf" Then
                            fileStream.Write(dt_Master.Rows(intI)("PDFData"), 0, dt_Master.Rows(intI)("PDFDatatLength"))
                            fileStream.Close()

                        Else
                            fileStream.Write(dt_Master.Rows(intI)("OrgImgData"), 0, dt_Master.Rows(intI)("OrgBytLength"))
                            fileStream.Close()
                        End If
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
                    'imageListDisplay()
                    'DTLImageList.Visible = True
                    'ImgPv.Visible = False
                    'LblImgName.Text = ""
                    Session("IMGTABLEAF") = dt_Master
                    'Else
                    '    LblMsg.ForeColor = Drawing.Color.Red
                    '    LblMsg.Text = "Images not Exists to Display"
                End If
            End If

        Catch ex As Exception
            Lblerr.ForeColor = Drawing.Color.Red
            Lblerr.Text = ex.Message
        End Try
    End Function

    Public Sub Image_htWid()
        Dim dt As New DataTable
        Dim dR() As DataRow
        If Session("IMGTABLEAF") IsNot Nothing Then
            dt = Session("IMGTABLEAF")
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

    Private Sub GridDataBind()
        Dim dS As New DataSet
        Dim con As SqlConnection = New SqlConnection(strcon)
        con.Open()
        Session("PDFTABLEAF") = Nothing
        Clear()
        Dim cmd As New SqlCommand("USP_S_ImageGridBind", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@TransRefID", CInt(ViewState("TransRefID")))
        cmd.Parameters.AddWithValue("@TransModID", CInt(ViewState("TransModID")))
        Dim Da As SqlDataAdapter = New SqlDataAdapter(cmd)
        Da.Fill(dS)
        con.Close()
        gvDetails.DataSource = dS.Tables(0)
        gvDetails.DataBind()
        Session("PDFTABLEAF") = dS.Tables(0)

     

    End Sub

    Protected Sub gvrecords_RowDataBound(ByVal sender As Object, ByVal e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim ImgName As String = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ImgName"))

        End If
    End Sub

    Public Sub Clear()

        ImgPv.ResolveUrl("")
        ImgPv.ImageUrl = ""
        ImgPv.Dispose()
        ImgPv.Visible = False
        LblImgName.Text = ""
        Session("strPDFTextAF") = Nothing
        Session("strImageName") = ""
        dt_PDF.Clear()
        clearFolders()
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

  
    Protected Sub lnkImgName_Click(strImgName As String, FileType As String)
        Try

            If Not Session("PDFTABLEAF") Is Nothing Then
                dt_Master = Session("PDFTABLEAF")
                If dt_Master.Rows.Count > 0 Then

                    If FileType = "" Then
                        'BtnPdfItem.Visible = False
                        ImgPv.Visible = True
                        ImgPv.ImageUrl = "~/" + MainFolderName + "/" + SubFolderImage + "/" + strImgName
                        ltEmbed.Visible = False
                    Else
                        ImgPv.Visible = False
                        'BtnPdfItem.Visible = False
                        ltEmbed.Visible = True
                        Dim embed As String = "<object data=""{0}"" type=""application/pdf"" width=""770px"" height=""500px"">"
                        embed += "If you are unable to view file, you can download from <a href = ""{0}"">here</a>"
                        embed += " or download <a target = ""_blank"" href = ""http://get.adobe.com/reader/"">Adobe PDF Reader</a> to view the file."
                        embed += "</object>"
                        ltEmbed.Text = String.Format(embed, ResolveUrl("~/" + MainFolderName + "/" + SubFolderImage + "/" + strImgName))
    
                    End If
                End If

            End If
        Catch ex As Exception
            Lblerr.ForeColor = Drawing.Color.Red
            Lblerr.Text = ex.Message
        End Try
    End Sub


    Protected Sub File_Command(sender As Object, e As CommandEventArgs)
        Dim dr_row As DataRow()
        Dim ImgID As String
        Dim FileType As String
        Dim dtImage As DataTable
        Dim PrimaryImg As Integer
        Dim ImgName As String

        FileType = ""

        ImgID = e.CommandArgument.ToString()

        dtImage = Session("PDFTABLEAF")
        dr_row = dtImage.Select("ImgID = " & (ImgID) & "")

        If dr_row.Length > 0 Then
            For IntK As Integer = 0 To dr_row.Length - 1
                ImgName = dr_row(IntK)("ImgName").ToString()
                FileType = dr_row(IntK)("FileType").ToString()
                PrimaryImg = dr_row(IntK)("PrimaryImg").ToString()
                Session("strPDFText") = dr_row(IntK)("PDFData")
                Session("strImageName") = ImgName
            Next
        End If

        lnkImgName_Click(ImgName, FileType)

    End Sub


    Protected Sub BtnPdfItem_Click(sender As Object, e As ImageClickEventArgs) Handles BtnPdfItem.Click
        Try

            Dim dt As New DataTable
            dt = Session("PDFTABLEAF")
            Dim bytes As Byte()

            strPDFText = Session("strPDFText")
            bytes = strPDFText
            Response.Clear()
            Response.Buffer = True
            Response.Charset = ""
            Response.Cache.SetCacheability(HttpCacheability.NoCache)
            Response.ContentType = "application/pdf"
            Response.AppendHeader("Content-Disposition", "attachment; filename=" + Session("strImageName"))
            Response.BinaryWrite(bytes)
            Response.Flush()
            Response.End()

        Catch ex As Exception
            Lblerr.ForeColor = Drawing.Color.Red
            Lblerr.Text = ex.Message
        End Try
    End Sub


End Class
