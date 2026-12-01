Imports System.Data.SqlClient
Imports System.Data
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared

Imports System.Configuration
Imports System.Net.Mail
Imports System.Net

Partial Class Reports_RP_PurchaseOrder
    Inherits System.Web.UI.Page
    Dim Dspo As New PurchaseOrder
    Dim Dspotx As New DSPurchaseOrderTax
    Dim DspoOther As New DSPurchaseOrderOther
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim strSQL As String
    Dim strSQLTax As String
    Dim strSQLOther As String
    Dim strdatime As String
    Dim purno As Integer
    Dim strCompAddress As String = ""
    Dim strPhone As String = ""
    Dim strFax As String = ""
    Dim strEmail As String = ""
    Dim strTIN As String = ""
    Dim strCST As String = ""
    Dim strPhone1 As String = ""
    Dim ds As New System.Data.DataSet
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()
    Dim ReportFileName As String
    Dim dblgrandtotal As Double
    Dim strgrandtotal As String
    Shared shrEMailAdd As String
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
    Private Sub sb_LoadReport()
        Try
            Dim ds As New DataSet
            purno = Request.QueryString("PurOrderID")
            If Request.QueryString("GST") = 1 Then
                strSQL = "RP_00016_PurchaseOrderGST"
                strSQLTax = "RP_00301_PurchaseOrderTaxGST"

                ReportFileName = Server.MapPath(".") & "\PurchaseOrderGST.rpt"
            Else
                strSQL = "RP_00016_PurchaseOrder"
                strSQLTax = "RP_00301_PurchaseOrderTax"
                ReportFileName = Server.MapPath(".") & "\PurchaseOrder.rpt"
            End If


            strSQLOther = "RP_00302_PurchaseOrderOtherCharges"
            strparam = dbac.fn_concat("PurchaseOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, purno, 0)
            'strparam &= dbac.fn_concat("repdatetime", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strdatime, 1)
            'If Session("companynm") = Nothing Then
            '    strparam &= dbac.fn_concat("Companyname", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 0)
            'Else
            '    strparam &= dbac.fn_concat("Companyname", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Session("companynm"), 0)
            'End If
            Dspo.Clear()
            Dspo = New PurchaseOrder

            dbac.fn_ReportDataSet(strSQL, strparam, Dspo, "PurchaseOrder")
            dbac.fn_ReportDataSet(strSQLTax, strparam, Dspotx, "PurchaseOrderTax")
            dbac.fn_ReportDataSet(strSQLOther, strparam, DspoOther, "PurchaseOrderOther")


            If Not Dspo Is Nothing Then
                If Dspo.Tables("PurchaseOrder").Rows.Count > 0 Then
                    If Not IsDBNull(Dspo.Tables("PurchaseOrder").Rows(0)("CAddress1")) Then strCompAddress = Dspo.Tables("PurchaseOrder").Rows(0)("CAddress1")
                    If Not IsDBNull(Dspo.Tables("PurchaseOrder").Rows(0)("CAddress2")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & Dspo.Tables("PurchaseOrder").Rows(0)("CAddress2")
                    End If
                    If Not IsDBNull(Dspo.Tables("PurchaseOrder").Rows(0)("CCity")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & Dspo.Tables("PurchaseOrder").Rows(0)("CCity")
                    End If
                    If Not IsDBNull(Dspo.Tables("PurchaseOrder").Rows(0)("CPincode")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & " - "
                        strCompAddress = strCompAddress & Dspo.Tables("PurchaseOrder").Rows(0)("CPincode")
                    End If

                    If Not IsDBNull(Dspo.Tables("PurchaseOrder").Rows(0)("CPhone1")) Then
                        strPhone = Dspo.Tables("PurchaseOrder").Rows(0)("CPhone1")
                    End If
                    If Not IsDBNull(Dspo.Tables("PurchaseOrder").Rows(0)("CPhone2")) Then
                        strPhone1 = Dspo.Tables("PurchaseOrder").Rows(0)("CPhone2")
                    End If


                    If Not IsDBNull(Dspo.Tables("PurchaseOrder").Rows(0)("CFax")) Then strFax = Dspo.Tables("PurchaseOrder").Rows(0)("CFax")
                    'If Not IsDBNull(Dspo.Tables("PurchaseOrder").Rows(0)("Email")) Then strEmail = Dspo.Tables("PurchaseOrder").Rows(0)("Email")
                    If Not IsDBNull(Dspo.Tables("PurchaseOrder").Rows(0)("CTIN")) Then strTIN = Dspo.Tables("PurchaseOrder").Rows(0)("CTIN")
                    If Not IsDBNull(Dspo.Tables("PurchaseOrder").Rows(0)("CCST")) Then strCST = Dspo.Tables("PurchaseOrder").Rows(0)("CCST")
                End If
            End If
            dblgrandtotal = CDbl(Dspo.Tables("PurchaseOrder").Rows(0)("GrandTotalAmount"))
            Try
                strgrandtotal = dbac.gWords(dblgrandtotal)
            Catch ex As Exception
                strgrandtotal = ""
            End Try

            crReportDocument.Load(ReportFileName)
            For index As Integer = 0 To Dspo.Tables("PurchaseOrder").Rows.Count - 1
                If Not String.IsNullOrEmpty(Dspo.Tables("PurchaseOrder").Rows(index).Item("ImageFile").ToString) Then
                    LoadImage(Dspo.Tables("PurchaseOrder").Rows(index), "Image", _
                    Dspo.Tables("PurchaseOrder").Rows(index).Item("ImageFile").ToString)
                End If
            Next
            crReportDocument.SetDataSource(Dspo)
            crReportDocument.Subreports("SR_Tax").SetDataSource(Dspotx)
            crReportDocument.Subreports("SR_OtherCharges").SetDataSource(DspoOther)
            crReportDocument.SetParameterValue("GrTotal", dblgrandtotal)
            crReportDocument.SetParameterValue("GrTotalwrd", strgrandtotal)
            crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
            crReportDocument.SetParameterValue("rpCompPhone", strPhone)
            crReportDocument.SetParameterValue("rpCompPhone1", strPhone1)
            crReportDocument.SetParameterValue("rpCompFax", strFax)
            crReportDocument.SetParameterValue("rpCompEmail", "")
            crReportDocument.SetParameterValue("rpCompTIN", strTIN)
            crReportDocument.SetParameterValue("rpCompCST", strCST)
            crReportDocument.SetParameterValue("rpExecName", IIf(Session("empname") = Nothing, "", Session("empname")))
            crReportDocument.SetParameterValue("rpDateTime", IIf(Session("offset") = Nothing, "", dbac.fn_LocalDtTime(Session("offset"))))
            PurchaseOrderReportViewer.ReportSource = crReportDocument
            PurchaseOrderReportViewer.DataBind()

            If Not IsDBNull(Dspo.Tables("PurchaseOrder").Rows(0)("CEmail")) Then
                shrEMailAdd = Dspo.Tables("PurchaseOrder").Rows(0)("CEmail")
            Else
                shrEMailAdd = ""
            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub dispPDF()
        Response.Buffer = False
        Response.ClearContent()
        Response.ClearHeaders()
        Try
            crReportDocument.PrintOptions.PaperSize = PaperSize.PaperFanfoldStdGerman
            crReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, "Purchase Order")
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub
    Private Sub AddImageColumn(ByVal objDataTable As DataTable, ByVal strFieldName As String)
        Try
            'create the column to hold the binary image
            Dim objDataColumn As DataColumn = New DataColumn(strFieldName, Type.GetType("System.Byte[]"))
            objDataTable.Columns.Add(objDataColumn)
        Catch ex As Exception
            Throw New Exception(ex.Message)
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
    Private Sub CreatePDF()
        Try
            Dim strReturnmsg As String = ""
            Dim strFromMailID As String = ""
            strFromMailID = ConfigurationManager.AppSettings("FromMailId")
            '            Dim strCompanyName As String = "MEHALA SALES CORPORATION"
            Dim strCompanyName As String = Session("companynm")

            sb_LoadReport()
            Dim PDFFileName As String = "Purchase Order" & "_" & Replace(Replace(Replace(DateTime.Now, "/", ""), " ", "_"), ":", "") & ".pdf"
            'Dim PDFFileName As String = "Purchase Order" & "_" & dbac.fn_LocalDt(Session("offset")) & "_" & String.Format("{0:T}", now.ToLocalTime ) & ".pdf"
            Session("POrderPDFName") = PDFFileName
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
                sentmail(strFromMailID, shrEMailAdd, "Purchase Order ::" & Dspo.Tables("PurchaseOrder").Rows(0)("No") & "/" & Format(Dspo.Tables("PurchaseOrder").Rows(0)("Date"), "dd-MMM-yyyy"), "Dear Sir/Mam <br> <br> Find enclosed our Purchase Order No. " & Dspo.Tables("PurchaseOrder").Rows(0)("No") & " Dated : " & Format(Dspo.Tables("PurchaseOrder").Rows(0)("Date"), "dd-MMM-yyyy") & "<br><br><br> Thanks & Regards,<br><br>" & strCompanyName)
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
    Public Function sentmail(ByVal strMailFrom As String, ByVal strMailTo As String, ByVal strMailSubject As String, ByVal strMailBody As String) As Integer
        Try
            Dim strCCToMailID As String = ""
            strCCToMailID = ConfigurationManager.AppSettings("CCToMailID")
            Dim strSSL As Boolean = ConfigurationManager.AppSettings("SSLEnable")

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

                If Not Session("POrderPDFName") Is Nothing Then MyMail.Attachments.Add(New Attachment(Server.MapPath(ConfigurationManager.AppSettings("PDFFilePath")) & "\" & Session("POrderPDFName")))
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
End Class
