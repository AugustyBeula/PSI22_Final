Imports System.Data.SqlClient
Imports System.Data
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared

Imports System.Configuration
Imports System.Net.Mail
Imports System.Net
Partial Class Reports_RP_ProformaInvoices
    Inherits System.Web.UI.Page

    Dim DsProInv As New DS_ProformaInvoices
    Dim DsProInvTax As New DSProformaInvoiceTax
    Dim DsProInvOC As New DSProformaInvoiceOC
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim strSQL As String
    Dim strSQLTax As String
    Dim strSQLOC As String
    Dim strdatime As String
    Dim intProformaInvoiceID As Integer
    Dim strCompAddress As String = ""
    Dim strPhone As String = ""
    Dim strFax As String = ""
    Dim strEmail As String = ""
    Dim strTIN As String = ""
    Dim strCST As String = ""
    Dim strPrepareby As String = ""

    Shared shrEMailAdd As String
    Dim crReportDocument As New ReportDocument()
    Dim strretval As String = ""

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            If Not Request.QueryString("MailFlag") Is Nothing And Request.QueryString("MailFlag") <> 0 Then
                CreatePDF()
            Else
                sb_LoadReport()
                dispPDF()
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub CreatePDF()
        Try
            Dim strReturnmsg As String = ""
            Dim strFromMailID As String = ""
            strFromMailID = ConfigurationManager.AppSettings("FromMailId")
            'Dim strCompanyName As String = "MEHALA SALES CORPORATION"
            Dim strCompanyName As String = Session("companynm")

            sb_LoadReport()
            Dim PDFFileName As String = "Proforma Invoice" & "_" & Replace(Replace(Replace(DateTime.Now, "/", ""), " ", "_"), ":", "") & ".pdf"
            'Dim PDFFileName As String = "Purchase Order" & "_" & dbac.fn_LocalDt(Session("offset")) & "_" & String.Format("{0:T}", now.ToLocalTime ) & ".pdf"
            Session("ProInvoicePDFName") = PDFFileName
            Dim filename As String = PDFFileName

            Dim exportOpts As New ExportOptions()
            Dim diskOpts As New DiskFileDestinationOptions()

            crReportDocument.ExportOptions.ExportDestinationType = ExportDestinationType.DiskFile
            crReportDocument.ExportOptions.ExportFormatType = ExportFormatType.PortableDocFormat
            crReportDocument.PrintOptions.PaperSize = CrystalDecisions.Shared.PaperSize.PaperA4
            crReportDocument.PrintOptions.PaperOrientation = PaperOrientation.Portrait
            crReportDocument.PrintOptions.PaperSource = CrystalDecisions.Shared.PaperSource.Middle

            diskOpts.DiskFileName = Server.MapPath("../MailPDF/") & filename
            crReportDocument.ExportOptions.ExportDestinationOptions = diskOpts
            crReportDocument.Export()
            If shrEMailAdd.Trim <> "" Then
                sentmail(strFromMailID, shrEMailAdd, "Proforma Invoice ::" & DsProInv.Tables("dtProformaInvoices").Rows(0)("No") & "/" & Format(DsProInv.Tables("dtProformaInvoices").Rows(0)("Date"), "dd-MMM-yyyy"), "Dear Sir/Mam <br> <br> Find enclosed our Quotation / Proforma Invoice No. " & DsProInv.Tables("dtProformaInvoices").Rows(0)("No") & " Dated : " & Format(DsProInv.Tables("dtProformaInvoices").Rows(0)("Date"), "dd-MMM-yyyy") & "<br><br><br> Thanks & Regards,<br><br>" & strCompanyName)
                'sentmail(strFromMailID, shrEMailAdd, "Proforma Invoice ::" & Dspo.Tables("ProformaInvoice").Rows(0)("No") & "/" & Format(Dspo.Tables("ProformaInvoice").Rows(0)("Date"), "dd-MMM-yyyy"), "Dear Sir/Mam <br> <br> Find enclosed our Quotation / Proforma Invoice No. " & Dspo.Tables("ProformaInvoice").Rows(0)("No") & " Dated : " & Format(Dspo.Tables("ProformaInvoice").Rows(0)("Date"), "dd-MMM-yyyy") & "<br><br><br> Thanks & Regards,<br><br>" & strCompanyName)
                strReturnmsg = 1
            Else
                strReturnmsg = 0
            End If

            If strretval = "3" Then
                Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript>window.opener.fnEmailStates('" & strretval & "');self.close();</script>")
            Else
                Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript>window.opener.fnEmailStates('" & strReturnmsg & "');self.close();</script>")
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Private Sub sb_LoadReport()
        Dim ds As New System.Data.DataSet
        Dim strAmt As String = ""
        Dim dblAmt As Double = 0
        Dim ReportFileName As String
        Try
            intProformaInvoiceID = Request.QueryString("ProformaInvoiceID")

            'strSQL = "RP_00064_S_SalesInvoice"
            'strSQLTax = "RP_00065_S_SalesInvoiceTax"
            'strSQLOC = "RP_00066_S_SalesInvoiceOC"

            strSQL = "USP_20171_S_ProformaInvoice"
            strSQLTax = "USP_20172_S_ProformaInvoiceTax"
            strSQLOC = "USP_20173_S_ProformaInvoiceOC"


            strparam = dbac.fn_concat("ProformaInvoiceID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intProformaInvoiceID, 0)
            DsProInv.Clear()
            'dbac.fn_ReportDataSet(strSQL, strparam, DsProInv, "DS_ProformaInvoices")
            dbac.fn_ReportDataSet(strSQL, strparam, DsProInv, "dtProformaInvoices")
            dbac.fn_ReportDataSet(strSQLTax, strparam, DsProInvTax, "ProformaInvoiceTax")
            dbac.fn_ReportDataSet(strSQLOC, strparam, DsProInvOC, "ProformaInvoiceOC")

            If Not DsProInv Is Nothing Then
                If DsProInv.Tables("dtProformaInvoices").Rows.Count > 0 Then
                    If Not IsDBNull(DsProInv.Tables("dtProformaInvoices").Rows(0)("CAddress1")) Then
                        strCompAddress = DsProInv.Tables("dtProformaInvoices").Rows(0)("CAddress1")
                        If Not IsDBNull(DsProInv.Tables("dtProformaInvoices").Rows(0)("CAddress2")) Then
                            If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                            strCompAddress = strCompAddress & DsProInv.Tables("dtProformaInvoices").Rows(0)("CAddress2")
                        End If
                        If Not IsDBNull(DsProInv.Tables("dtProformaInvoices").Rows(0)("CCity")) Then
                            If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                            strCompAddress = strCompAddress & DsProInv.Tables("dtProformaInvoices").Rows(0)("CCity")
                        End If
                        If Not IsDBNull(DsProInv.Tables("dtProformaInvoices").Rows(0)("CPincode")) Then
                            If strCompAddress > "" Then strCompAddress = strCompAddress & " - "
                            strCompAddress = strCompAddress & DsProInv.Tables("dtProformaInvoices").Rows(0)("CPincode")
                        End If

                        If Not IsDBNull(DsProInv.Tables("dtProformaInvoices").Rows(0)("CPhone1")) Then strPhone = DsProInv.Tables("dtProformaInvoices").Rows(0)("CPhone1")
                        If Not IsDBNull(DsProInv.Tables("dtProformaInvoices").Rows(0)("CFax")) Then strFax = DsProInv.Tables("dtProformaInvoices").Rows(0)("CFax")

                        If Not IsDBNull(DsProInv.Tables("dtProformaInvoices").Rows(0)("CTIN")) Then strTIN = DsProInv.Tables("dtProformaInvoices").Rows(0)("CTIN")
                        If Not IsDBNull(DsProInv.Tables("dtProformaInvoices").Rows(0)("CCST")) Then strCST = DsProInv.Tables("dtProformaInvoices").Rows(0)("CCST")
                    End If
                End If
            End If

            ReportFileName = Server.MapPath(".") & "\ProformaInvoices.rpt"
            'ReportFileName = Server.MapPath("\Reports\ProformaInvoices.rpt")
            crReportDocument.Load(ReportFileName)

            ''For index As Integer = 0 To DsProInv.Tables("dtProformaInvoices").Rows.Count - 1
            ''    If Not String.IsNullOrEmpty(DsProInv.Tables("ProformaInvoice").Rows(index).Item("ImageFile").ToString) Then
            ''        LoadImage(DsProInv.Tables("ProformaInvoice").Rows(index), "Image", _
            ''        DsProInv.Tables("ProformaInvoice").Rows(index).Item("ImageFile").ToString)
            ''    End If
            ''Next

            crReportDocument.SetDataSource(DsProInv)

            crReportDocument.Subreports("ProformaInvoiceTax").SetDataSource(DsProInvTax)
            crReportDocument.Subreports("ProformaInvoiceOC").SetDataSource(DsProInvOC)
            dblAmt = DsProInv.Tables("dtProformaInvoices").Rows(0)("GrandTotalAmount")
            'dblAmt = 1.0
            Try
                'strAmt = dbac.gWords(Math.Round(dblAmt, 2))
                strAmt = dbac.gWords(Math.Round(dblAmt, 2))
            Catch exx As Exception
                strAmt = ""
            End Try
            strAmt = "Rupees   : " & "" & strAmt

            If Not IsDBNull(DsProInv.Tables("dtProformaInvoices").Rows(0)("PreParedby")) Then
                strPrepareby = DsProInv.Tables("dtProformaInvoices").Rows(0)("PreParedByName")
            Else
                strPrepareby = ""
            End If

            crReportDocument.SetParameterValue("AmountInWords", strAmt)

            crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))

            crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
            crReportDocument.SetParameterValue("rpCompPhone", strPhone)
            crReportDocument.SetParameterValue("rpCompFax", strFax)
            crReportDocument.SetParameterValue("rpCompTIN", strTIN)
            crReportDocument.SetParameterValue("rpCompCST", strCST)
            'crReportDocument.SetParameterValue("PreaprebyName", strPrepareby)
            crReportDocument.SetParameterValue("rpExecName", IIf(Session("empname") = Nothing, "", Session("empname")))
            crReportDocument.SetParameterValue("DigiBid", 2)
            crReportDocument.SetParameterValue("rpDateTime", IIf(Session("offset") = Nothing, "", dbac.fn_LocalDtTime(Session("offset"))))
            crvSalesInvoice.ReportSource = crReportDocument
            crvSalesInvoice.DataBind()

            If Not IsDBNull(DsProInv.Tables("dtProformaInvoices").Rows(0)("Email")) Then
                shrEMailAdd = DsProInv.Tables("dtProformaInvoices").Rows(0)("Email")
            Else
                shrEMailAdd = ""
            End If

            'shrEMailAdd = ""

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Function sentmail(ByVal strMailFrom As String, ByVal strMailTo As String, ByVal strMailSubject As String, ByVal strMailBody As String) As Integer
        Try
            Dim strCCToMailID As String = ""
            'strCCToMailID = ConfigurationManager.AppSettings("CCToMailID")
            'Dim strSSL As Boolean = ConfigurationManager.AppSettings("SSLEnable")

            If strMailTo <> "" Then
                Dim MyMail As New MailMessage
                MyMail.From = New MailAddress(strMailFrom)
                MyMail.To.Add(strMailTo)
                If strCCToMailID <> "" Then
                    MyMail.CC.Add(strCCToMailID)
                End If
                MyMail.IsBodyHtml = True
                MyMail.Body = strMailBody
                MyMail.Subject = strMailSubject

                If Not Session("ProInvoicePDFName") Is Nothing Then MyMail.Attachments.Add(New Attachment(Server.MapPath(ConfigurationManager.AppSettings("PDFFilePath")) & "\" & Session("ProInvoicePDFName")))
                Dim smtpclient As New SmtpClient
                smtpclient.EnableSsl = True
                smtpclient.Host = ConfigurationManager.AppSettings("Host")
                smtpclient.Port = ConfigurationManager.AppSettings("Port")
                smtpclient.Credentials = New NetworkCredential(ConfigurationManager.AppSettings("LoginUser"), ConfigurationManager.AppSettings("LoginPwd"))
                'If strSSL = True Then
                '    smtpclient.EnableSsl = True
                'Else
                '    smtpclient.EnableSsl = False
                'End If
                smtpclient.Send(MyMail)
                sentmail = True
                strretval = "2"
            End If
        Catch ex As Exception
            'sentmail = 0
            strretval = "3"
        End Try
    End Function

    Public Sub dispPDF()
        Response.Buffer = False
        Response.ClearContent()
        Response.ClearHeaders()
        Try
            crReportDocument.PrintOptions.PaperSize = PaperSize.PaperFanfoldStdGerman
            crReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, "Proforma Invoice")
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub

    Private Sub LoadImage(ByVal objDataRow As DataRow, ByVal strImageField As String, ByVal FilePath As String)
        Try
            Dim fs As System.IO.FileStream = New System.IO.FileStream(Server.MapPath("../images/") & FilePath, System.IO.FileMode.Open, System.IO.FileAccess.Read)
            Dim Image() As Byte = New Byte(fs.Length) {}
            fs.Read(Image, 0, CType(fs.Length, Integer))
            fs.Close()
            objDataRow(strImageField) = Image
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Try
            crReportDocument.Close()
            crReportDocument.Dispose()

            GC.Collect()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub


    Public Function gWords(ByVal dAmount As Double, Optional ByVal bIncludeOnly As Boolean = True, Optional ByVal strCurrency As String = "", Optional ByVal strFractionName As String = "")

        Dim sOnes(20) As String
        Dim sTens(10) As String
        Dim sWs(5) As String
        Dim sHundred As String

        Dim A1#, CRT#, T1%, S1%, sTemp$
        Dim sReturn As String
        Dim dPaise As Double

        Dim lstr As String = dAmount.ToString
        Dim str As String = lstr.Substring(lstr.IndexOf(".") + 1, 1)

        dPaise = Math.Round(dAmount - Int(dAmount), 2)
        sOnes(1) = "One "
        sOnes(2) = "Two "
        sOnes(3) = "Three "
        sOnes(4) = "Four "
        sOnes(5) = "Five "
        sOnes(6) = "Six "
        sOnes(7) = "Seven "
        sOnes(8) = "Eight "
        sOnes(9) = "Nine "
        sOnes(10) = "Ten "
        sOnes(11) = "Eleven "
        sOnes(12) = "Twelve "
        sOnes(13) = "Thirteen "
        sOnes(14) = "Fourteen "
        sOnes(15) = "Fifteen "
        sOnes(16) = "Sixteen "
        sOnes(17) = "Seventeen "
        sOnes(18) = "Eighteen "
        sOnes(19) = "Nineteen "
        sTens(1) = "Ten "
        sTens(2) = "Twenty "
        sTens(3) = "Thirty "
        sTens(4) = "Fourty "
        sTens(5) = "Fifty "
        sTens(6) = "Sixty "
        sTens(7) = "Seventy "
        sTens(8) = "Eighty "
        sTens(9) = "Ninety "
        sHundred = "Hundred"
        sWs(1) = "Crore"
        sWs(2) = "Lakh"
        sWs(3) = "Thousand"

        A1 = Int(dAmount) : S1 = 1
        sTemp = A1
        If Len(sTemp) > 9 Then
            sReturn = gWords(Mid(sTemp, 1, Len(sTemp) - 7), False) & sWs(1) & " "
            A1 = Right(sTemp, 7)
        End If
        CRT = 9999999

        Do While A1 > 999
            If A1 > CRT Then
                T1 = A1 \ (CRT + 1)
                sReturn = sReturn & Words_Sx(T1, sOnes, sTens)
                sReturn = sReturn & sWs(S1) & IIf(T1 = 1, " ", "s ")
                A1 = A1 Mod (CRT + 1)
            End If
            CRT = (CRT Mod (CRT + 1)) \ 100
            S1 = S1 + 1
        Loop

        If A1 > 99 Then
            T1 = Int(A1 / 100)
            sReturn = sReturn & sOnes(T1) & sHundred & IIf(T1 = 1, " ", "s ")
            A1 = A1 Mod 100
        End If

        If A1 > 0 Then
            If A1 <> dAmount And dPaise = 0.0# Then sReturn = sReturn & "And "
            sReturn = sReturn & Words_Sx(CInt(A1), sOnes, sTens)
        End If

        If Int(dAmount) = 0 Then sReturn = sReturn & "Zero "

        If dPaise <> 0.0# Then
            If strFractionName > "" Then
                sReturn = sReturn & "And " & strFractionName & " " ' T.Jayakumar, 12-05-2005
            Else
                sReturn = sReturn & "And Paise "
            End If
            sReturn = sReturn & Words_Sx(dPaise * 100, sOnes, sTens)
        End If

        If strCurrency > "" Then sReturn = strCurrency & " " & sReturn ' T.Jayakumar, 12-05-2005
        If bIncludeOnly Then sReturn = sReturn & "Only"
        gWords = sReturn
    End Function

    Private Function Words_Sx(ByVal iAmount As Double, ByVal sOnes() As String, ByVal sTens() As String) As String

        Dim sReturn$
        If iAmount < 20 Then
            sReturn = sOnes(iAmount)
        Else
            sReturn = sTens(iAmount \ 10)
            If iAmount Mod 10 <> 0 Then sReturn = sReturn & sOnes(iAmount Mod 10)
        End If
        Words_Sx = sReturn

    End Function

End Class
