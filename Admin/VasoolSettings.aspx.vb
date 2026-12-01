Imports System
Imports System.IO
Imports System.Globalization
Imports System.Data
Imports System.Security.Cryptography.X509Certificates

Partial Class Admin_VasoolSettings
    Inherits System.Web.UI.Page
    Dim strparam As String = ""
    Dim dbac As New DBAccess.DBAccess
    Dim ds As New DataSet

    Dim directoryPath As String = Server.MapPath("~\TempCertFiles")
    'Dim FilePath = directoryPath & "\" & UploadFileName

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("isSupervisor") = False) Then
                Response.Redirect("../General/GN_Rights.aspx")
            End If
            If Not IsPostBack Then
                If Not Session("companyid") Is Nothing Then
                    Filldata()
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub



    Protected Sub btn_Save_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_Save.Click
        Try
            lbl_errmsg.Text = ""
            Dim strRes As String = ""
            Dim UploadFileName As String = DSC_FileUpload.FileName
            Session("UploadFileName") = UploadFileName
            Dim FilePath = directoryPath & "\" & UploadFileName
            Dim myDir As DirectoryInfo = New DirectoryInfo(directoryPath)
            Dim ostrCertFileName As String = ""
            Dim ofdConfig As New Microsoft.Win32.OpenFileDialog()
            Dim SignCertificate As X509Certificate2
            Dim CRIssuer As String = ""
            Dim CRSerialNumber As String = ""
            Dim CRSubject As String = ""
            If Not Session("VasoolData") Is Nothing Then
                If myDir.GetFiles().Length > 0 Then
                    If UploadFileName <> "" Then
                        If Hid_Confirm.Value = "1" Then
                            If System.IO.Path.GetExtension(UploadFileName) = ".cer" Then
                                For Each Files In myDir.GetFiles()
                                    Files.Delete()
                                Next
                                DSC_FileUpload.SaveAs(FilePath)
                                ofdConfig.DefaultExt = UploadFileName
                                ostrCertFileName = ofdConfig.DefaultExt
                                If ostrCertFileName > "" Then
                                    SignCertificate = New X509Certificate2(FilePath)
                                    CRIssuer = SignCertificate.IssuerName.Name
                                    CRSerialNumber = SignCertificate.SerialNumber
                                    CRSubject = SignCertificate.SubjectName.Name
                                End If
                            Else
                                lbl_errmsg.Text = "only .cer Files Accepted"
                            End If
                            Dim dt As DataTable = Session("VasoolData")
                            If lbl_errmsg.Text = "" Then
                                strparam = ""
                                strparam &= dbac.fn_concat("DSC_IssuerName", DBAccess.DBAccess1.EnumDbtype.DbTypeVarChar, IIf(CRIssuer = "", dt.Rows(0)("DSC_IssuerName"), CRIssuer), 1)
                                strparam &= dbac.fn_concat("DSC_Subject", DBAccess.DBAccess1.EnumDbtype.DbTypeVarChar, IIf(CRSubject = "", dt.Rows(0)("DSC_Subject"), CRSubject), 1)
                                strparam &= dbac.fn_concat("DSC_SerialNo", DBAccess.DBAccess1.EnumDbtype.DbTypeVarChar, IIf(CRSerialNumber = "", dt.Rows(0)("DSC_SerialNo"), CRSerialNumber), 1)
                                strparam &= dbac.fn_concat("Narration", DBAccess.DBAccess1.EnumDbtype.DbTypeInteger, IIf(chk_narration.Checked = True, 1, 0), 1)
                                strparam &= dbac.fn_concat("DetBreakup", DBAccess.DBAccess1.EnumDbtype.DbTypeInteger, IIf(chk_DetBreakup.Checked = True, 1, 0), 1)
                                strparam &= dbac.fn_concat("VasoolSettingsID", DBAccess.DBAccess1.EnumDbtype.DbTypeInteger, dt.Rows(0)("VasoolSettingsID"), 0)
                                strRes = dbac.fn_sp_Execute("SP_20369_U_mzVasoolSettings", strparam)
                                If strRes <> "-1" Then
                                    lbl_errmsg.Text = "Vasool settings Saved Successfully"
                                    Dim Certificate As String = FilePath
                                    Dim cert As New X509Certificate
                                    cert.Import(Certificate)
                                    btn_Save.Enabled = False
                                    controlEnable(1)

                                End If
                            End If
                        End If
                    Else
                        Dim dt As DataTable = Session("VasoolData")
                        If lbl_errmsg.Text = "" Then
                            strparam = ""
                            strparam &= dbac.fn_concat("DSC_IssuerName", DBAccess.DBAccess1.EnumDbtype.DbTypeVarChar, IIf(CRIssuer = "", dt.Rows(0)("DSC_IssuerName"), CRIssuer), 1)
                            strparam &= dbac.fn_concat("DSC_Subject", DBAccess.DBAccess1.EnumDbtype.DbTypeVarChar, IIf(CRSubject = "", dt.Rows(0)("DSC_Subject"), CRSubject), 1)
                            strparam &= dbac.fn_concat("DSC_SerialNo", DBAccess.DBAccess1.EnumDbtype.DbTypeVarChar, IIf(CRSerialNumber = "", dt.Rows(0)("DSC_SerialNo"), CRSerialNumber), 1)
                            strparam &= dbac.fn_concat("Narration", DBAccess.DBAccess1.EnumDbtype.DbTypeInteger, IIf(chk_narration.Checked = True, 1, 0), 1)
                            strparam &= dbac.fn_concat("DetBreakup", DBAccess.DBAccess1.EnumDbtype.DbTypeInteger, IIf(chk_DetBreakup.Checked = True, 1, 0), 1)
                            strparam &= dbac.fn_concat("VasoolSettingsID", DBAccess.DBAccess1.EnumDbtype.DbTypeInteger, dt.Rows(0)("VasoolSettingsID"), 0)
                            strRes = dbac.fn_sp_Execute("SP_20369_U_mzVasoolSettings", strparam)
                            If strRes <> "-1" Then
                                lbl_errmsg.Text = "Vasool settings Saved Successfully"
                                btn_Save.Enabled = False
                                controlEnable(1)

                            End If
                        End If
                    End If
                Else
                    Dim dt As DataTable = Session("VasoolData")
                    If lbl_errmsg.Text = "" Then
                        strparam = ""
                        strparam &= dbac.fn_concat("DSC_IssuerName", DBAccess.DBAccess1.EnumDbtype.DbTypeVarChar, IIf(CRIssuer = "", dt.Rows(0)("DSC_IssuerName"), CRIssuer), 1)
                        strparam &= dbac.fn_concat("DSC_Subject", DBAccess.DBAccess1.EnumDbtype.DbTypeVarChar, IIf(CRSubject = "", dt.Rows(0)("DSC_Subject"), CRSubject), 1)
                        strparam &= dbac.fn_concat("DSC_SerialNo", DBAccess.DBAccess1.EnumDbtype.DbTypeVarChar, IIf(CRSerialNumber = "", dt.Rows(0)("DSC_SerialNo"), CRSerialNumber), 1)
                        strparam &= dbac.fn_concat("Narration", DBAccess.DBAccess1.EnumDbtype.DbTypeInteger, IIf(chk_narration.Checked = True, 1, 0), 1)
                        strparam &= dbac.fn_concat("DetBreakup", DBAccess.DBAccess1.EnumDbtype.DbTypeInteger, IIf(chk_DetBreakup.Checked = True, 1, 0), 1)
                        strparam &= dbac.fn_concat("VasoolSettingsID", DBAccess.DBAccess1.EnumDbtype.DbTypeInteger, dt.Rows(0)("VasoolSettingsID"), 0)
                        strRes = dbac.fn_sp_Execute("SP_20369_U_mzVasoolSettings", strparam)
                        If strRes <> "-1" Then
                            lbl_errmsg.Text = "Vasool settings Saved Successfully"
                            btn_Save.Enabled = False
                            controlEnable(1)

                        End If
                    End If
                End If
            Else
                If DSC_FileUpload.HasFile Then
                    If System.IO.Path.GetExtension(UploadFileName) = ".cer" Then
                        DSC_FileUpload.SaveAs(FilePath)
                        ofdConfig.DefaultExt = UploadFileName
                        ostrCertFileName = ofdConfig.DefaultExt
                        If ostrCertFileName > "" Then
                            SignCertificate = New X509Certificate2(FilePath)
                            CRIssuer = SignCertificate.IssuerName.Name
                            CRSerialNumber = SignCertificate.SerialNumber
                            CRSubject = SignCertificate.SubjectName.Name
                        End If
                        strparam = ""
                        strparam &= dbac.fn_concat("DSC_IssuerName", DBAccess.DBAccess1.EnumDbtype.DbTypeVarChar, CRIssuer, 1)
                        strparam &= dbac.fn_concat("DSC_Subject", DBAccess.DBAccess1.EnumDbtype.DbTypeVarChar, CRSubject, 1)
                        strparam &= dbac.fn_concat("DSC_SerialNo", DBAccess.DBAccess1.EnumDbtype.DbTypeVarChar, CRSerialNumber, 1)
                        strparam &= dbac.fn_concat("Narration", DBAccess.DBAccess1.EnumDbtype.DbTypeInteger, IIf(chk_narration.Checked = True, 1, 0), 1)
                        strparam &= dbac.fn_concat("DetBreakup", DBAccess.DBAccess1.EnumDbtype.DbTypeInteger, IIf(chk_DetBreakup.Checked = True, 1, 0), 0)
                        strRes = dbac.fn_sp_Execute("SP_20368_I_mzVasoolSettings", strparam)

                        If strRes <> "-1" Then
                            lbl_errmsg.Text = "Vasool settings Saved Successfully"
                            Dim Certificate As String = FilePath
                            Dim cert As New X509Certificate
                            cert.Import(Certificate)
                            btn_Save.Enabled = False
                            controlEnable(1)
                        End If
                    Else
                        lbl_errmsg.Text = "only .cer Files Accepted"
                    End If

                Else
                    ClientScript.RegisterStartupScript(Me.[GetType](), "myalert", "alert('Please Upload DSC File');", True)
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btn_reset_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_reset.Click
        Try
            DSC_FileUpload.Dispose()
            chk_DetBreakup.Checked = False
            chk_narration.Checked = False
            btn_Save.Enabled = True
            lbl_errmsg.Text = ""
            lnk_ViewCert.Text = ""
            controlEnable(0)
            Filldata()
        Catch ex As Exception

        End Try
    End Sub
    Protected Sub Filldata()
        Try
            ds = dbac.fn_SQL_DataSet("SP_20367_S_mzVasoolSettings")
            If Not ds Is Nothing Then
                If ds.Tables.Count > 0 Then
                    If ds.Tables(0).Rows.Count > 0 Then
                        lnk_ViewCert.Text = "View Certificate"
                        lnk_ViewCert.Enabled = True
                        chk_narration.Checked = IIf(IsDBNull(ds.Tables(0).Rows(0)("StatementWithNarration")), 0, ds.Tables(0).Rows(0)("StatementWithNarration"))
                        chk_DetBreakup.Checked = IIf(IsDBNull(ds.Tables(0).Rows(0)("StatementWithDetailed")), 0, ds.Tables(0).Rows(0)("StatementWithDetailed"))
                        Session("VasoolData") = ds.Tables(0)
                        hidFlag.Value = 1
                    Else
                        hidFlag.Value = 0
                        lnk_ViewCert.Text = "No Certificate"
                        lnk_ViewCert.Enabled = False
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub lnk_ViewCert_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lnk_ViewCert.Click
        Try
            Dim dt As DataTable = Session("VasoolData")
            Dim UploadFileName As String = ""
            Dim myDir As DirectoryInfo = New DirectoryInfo(directoryPath)
            For Each item In myDir.GetFiles
                UploadFileName = item.ToString
            Next
            Dim FilePath = directoryPath & "\" & UploadFileName
            'Dim ostrCertFileName As String = ""
            'Dim ofdConfig As New Microsoft.Win32.OpenFileDialog()
            'Dim SignCertificate As X509Certificate2
            'ofdConfig.DefaultExt = UploadFileName
            'ostrCertFileName = ofdConfig.DefaultExt
            'SignCertificate = New X509Certificate2(FilePath)
            'If SignCertificate.IssuerName.Name = dt.Rows(0)("DSC_IssuerName") And SignCertificate.SerialNumber = dt.Rows(0)("DSC_SerialNo") And SignCertificate.SubjectName.Name = dt.Rows(0)("DSC_Subject") Then
            '    X509Certificate2UI.DisplayCertificate(SignCertificate)
            'End If


            Dim cert1 As HttpClientCertificate = Request.ClientCertificate
            If cert1.IsPresent Then
                'Get the Organization (O) field from the Subject section.


            End If


            Dim Certificate As X509Certificate2 = Nothing
            Dim store As New X509Store(StoreName.My, StoreLocation.LocalMachine)
            store.Open(OpenFlags.[ReadOnly])
            Try
                Dim Results As X509Certificate2Collection = store.Certificates
                For Each cert In Results
                    If cert.IssuerName.Name = dt.Rows(0)("DSC_IssuerName") And cert.SubjectName.Name = dt.Rows(0)("DSC_Subject") And cert.SerialNumber = dt.Rows(0)("DSC_SerialNo") Then
                        Response.ContentType = "application/x-x509-ca-cert"
                        Response.AppendHeader("Content-Disposition", ("attachment; filename=" + Path.GetFileName(FilePath)))
                        Response.WriteFile(FilePath)
                        Response.End()
                        ' X509Certificate2UI.DisplayCertificate(cert)
                    End If
                Next
            Finally
                store.Close()
            End Try



        Catch ex As Exception

        End Try
    End Sub

    Protected Sub controlEnable(ByVal Flag As Integer)
        Try
            If Flag = 1 Then
                DSC_FileUpload.enabled = False
                lnk_ViewCert.enabled = False
                chk_DetBreakup.enabled = False
                chk_narration.enabled = False
            Else
                DSC_FileUpload.enabled = True
                lnk_ViewCert.enabled = True
                chk_DetBreakup.enabled = True
                chk_narration.enabled = True

            End If
        Catch ex As Exception

        End Try
    End Sub


End Class
