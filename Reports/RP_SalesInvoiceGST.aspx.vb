Imports System.Data
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.Net

Partial Class Reports_RP_SalesInvoiceGST
    Inherits System.Web.UI.Page
    Dim DsSalInv As New DSSalesInvoiceGST
    Dim DsSalInvTax As New DSSalesInvoiceTaxGST
    Dim DsSalInvOC As New DSSalesInvoiceOC
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim strSQL As String
    Dim strSQLTax As String
    Dim strSQLOC As String
    Dim strdatime As String
    Dim intSaleID As Integer
    Dim strCompAddress As String = ""
    Dim strPhone As String = ""
    Dim strFax As String = ""
    Dim strEmail As String = ""
    Dim strTIN As String = ""
    Dim strCST As String = ""
    Dim strGST As String = ""
    Dim strNo As String = ""
    Dim strPrepareby As String = ""
    Dim crReportDocument As New ReportDocument()
    Dim StrSQLTaxOC As String
    Dim strShortName As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'Me.RegisterStartupScript("load", "<script language='javascript'>fnwindowhidden();</script>")
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            strdatime = dbac.fn_LocalDt(Session("offset"))
            sb_LoadReport()
            dispPDF()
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
            intSaleID = Request.QueryString("SaleID")
            strSQL = "RP_00064_S_SalesInvoiceGST1"
            strSQLTax = "RP_00065_S_SalesInvoiceTaxGST"
            strSQLOC = "RP_00066_S_SalesInvoiceOCGST"
            StrSQLTaxOC = "RP_00066_S_SalesInvoiceTaxableOCGST"

            strparam = dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intSaleID, 0)
            DsSalInv.Clear()
            dbac.fn_ReportDataSet(strSQL, strparam, DsSalInv, "SalesInvoice")
            dbac.fn_ReportDataSet(strSQLTax, strparam, DsSalInvTax, "SalesInvoiceTax")
            dbac.fn_ReportDataSet(strSQLOC, strparam, DsSalInvOC, "SalesInvoiceOC")
            dbac.fn_ReportDataSet(StrSQLTaxOC, strparam, DsSalInvOC, "SalesInvoiceTaxOC")
            If Not DsSalInv Is Nothing Then
                If DsSalInv.Tables("SalesInvoice").Rows.Count > 0 Then
                    If Not IsDBNull(DsSalInv.Tables("SalesInvoice").Rows(0)("CAddress1")) Then
                        strCompAddress = DsSalInv.Tables("SalesInvoice").Rows(0)("CAddress1")
                        If Not IsDBNull(DsSalInv.Tables("SalesInvoice").Rows(0)("CAddress2")) Then
                            If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                            strCompAddress = strCompAddress & DsSalInv.Tables("SalesInvoice").Rows(0)("CAddress2")
                        End If
                        If Not IsDBNull(DsSalInv.Tables("SalesInvoice").Rows(0)("CCity")) Then
                            If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                            strCompAddress = strCompAddress & DsSalInv.Tables("SalesInvoice").Rows(0)("CCity")
                        End If
                        If Not IsDBNull(DsSalInv.Tables("SalesInvoice").Rows(0)("CPincode")) Then
                            If strCompAddress > "" Then strCompAddress = strCompAddress & " - "
                            strCompAddress = strCompAddress & DsSalInv.Tables("SalesInvoice").Rows(0)("CPincode")
                        End If

                        If Not IsDBNull(DsSalInv.Tables("SalesInvoice").Rows(0)("CPhone1")) Then strPhone = DsSalInv.Tables("SalesInvoice").Rows(0)("CPhone1")
                        If Not IsDBNull(DsSalInv.Tables("SalesInvoice").Rows(0)("CFax")) Then strFax = DsSalInv.Tables("SalesInvoice").Rows(0)("CFax")

                        If Not IsDBNull(DsSalInv.Tables("SalesInvoice").Rows(0)("CTIN")) Then strTIN = DsSalInv.Tables("SalesInvoice").Rows(0)("CTIN")
                        If Not IsDBNull(DsSalInv.Tables("SalesInvoice").Rows(0)("CCST")) Then strCST = DsSalInv.Tables("SalesInvoice").Rows(0)("CCST")
                        If Not IsDBNull(DsSalInv.Tables("SalesInvoice").Rows(0)("GST")) Then strGST = DsSalInv.Tables("SalesInvoice").Rows(0)("GST")
                    End If
                    If Not IsDBNull(DsSalInv.Tables("SalesInvoice").Rows(0)("No")) Then strNo = DsSalInv.Tables("SalesInvoice").Rows(0)("No")
                    If Not IsDBNull(DsSalInv.Tables("SalesInvoice").Rows(0)("ShortName")) Then strShortName = DsSalInv.Tables("SalesInvoice").Rows(0)("ShortName")
                End If
            End If

            If Request.QueryString("PrintFlag") = 1 Then
                ReportFileName = Server.MapPath(".") & "\SalesInvoiceGST.rpt"
            ElseIf Request.QueryString("PrintFlag") = 2 Then
                'ReportFileName = Server.MapPath(".") & "\SalesInvoiceGSTNew.rpt"
                ReportFileName = Server.MapPath(".") & "\SalesInvoiceGSTNewPrint.rpt"
            End If
            crReportDocument.Load(ReportFileName)

            Dim dsoption As New System.Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList

            astrData.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleEnum.GSTR.QRCodeGeneration, 0))
            astrSql.Add("SP_00502_S_GetKeyOptions")
            astrNme.Add("QRCode")

            dsoption = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
            Dim strQRGenerateLink As String = ""
            If Not dsoption Is Nothing Then
                If dsoption.Tables.Count > 0 Then
                    If dsoption.Tables("QRCode").Rows.Count > 0 Then
                        strQRGenerateLink = dsoption.Tables("QRCode").Rows(0)("Value")
                    End If
                End If
            End If

            Dim wc As New WebClient
            If Not IsDBNull(DsSalInv.Tables("SalesInvoice").Rows(0)("SignedQRCode")) Then
                If DsSalInv.Tables("SalesInvoice").Rows(0)("SignedQRCode") > "" Then
                    Dim strFileName As String = Server.MapPath("~\QRCodeFiles\InvQRCode_" & DsSalInv.Tables("SalesInvoice").Rows(0)("SaleID") & "_" & DsSalInv.Tables("SalesInvoice").Rows(0)("CusGST") & ".png")

                    wc.DownloadFile(strQRGenerateLink & "?QRCode=" & DsSalInv.Tables("SalesInvoice").Rows(0)("SignedQRCode"), strFileName)

                    For index As Integer = 0 To DsSalInv.Tables("SalesInvoice").Rows.Count - 1
                        LoadImage(DsSalInv.Tables("SalesInvoice").Rows(index), "Image", strFileName)
                    Next
                End If
            End If




            'For index As Integer = 0 To DsSalInv.Tables("SalesInvoice").Rows.Count - 1
            '    If Not String.IsNullOrEmpty(DsSalInv.Tables("SalesInvoice").Rows(index).Item("ImageFile").ToString) Then
            '        LoadImage(DsSalInv.Tables("SalesInvoice").Rows(index), "Image", _
            '        DsSalInv.Tables("SalesInvoice").Rows(index).Item("ImageFile").ToString)
            '    End If
            'Next
            crReportDocument.SetDataSource(DsSalInv)

            crReportDocument.Subreports("GST").SetDataSource(DsSalInvTax)
            crReportDocument.Subreports("GSTOtherState").SetDataSource(DsSalInvTax.Tables(1))
            crReportDocument.Subreports("GSTTax").SetDataSource(DsSalInvTax.Tables(0))
            crReportDocument.Subreports("TaxableOtherCharge").SetDataSource(DsSalInvOC.Tables("SalesInvoiceTaxOC"))
            crReportDocument.Subreports("OtherCharge").SetDataSource(DsSalInvOC.Tables("SalesInvoiceOC"))
            dblAmt = DsSalInv.Tables("SalesInvoice").Rows(0)("GrandTotalAmount")
            Try
                strAmt = dbac.gWords(Math.Round(dblAmt, 2))
            Catch exx As Exception
                strAmt = ""
            End Try
            strAmt = "INR " & strAmt

            'If Not IsDBNull(DsSalInv.Tables("SalesInvoice").Rows(0)("PreParedby")) Then
            '    strPrepareby = DsSalInv.Tables("SalesInvoice").Rows(0)("PreParedByName")
            'Else
            '    strPrepareby = ""
            'End If

            Dim TaxOtherAmount As Double = 0
            If DsSalInvOC.Tables("SalesInvoiceTaxOC").Rows.Count > 0 Then
                For i As Integer = 0 To DsSalInvOC.Tables("SalesInvoiceTaxOC").Rows.Count - 1
                    TaxOtherAmount = TaxOtherAmount + DsSalInvOC.Tables("SalesInvoiceTaxOC").Rows(i)("Amount")
                Next
            End If

            Dim StrDelAdd As String
            StrDelAdd = DsSalInv.Tables("SalesInvoice").Rows(0)("DeliveryAddress")
            StrDelAdd = StrDelAdd.Replace(Environment.NewLine, "<br />")

            crReportDocument.SetParameterValue("TaxOtherAmount", TaxOtherAmount)

            crReportDocument.SetParameterValue("AmountInWords", strAmt)

            crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))

            crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
            crReportDocument.SetParameterValue("rpCompPhone", strPhone)
            crReportDocument.SetParameterValue("rpCompFax", strFax)
            crReportDocument.SetParameterValue("rpCompTIN", strTIN)
            crReportDocument.SetParameterValue("rpCompCST", strCST)
            crReportDocument.SetParameterValue("rpCompGST", strGST)
            crReportDocument.SetParameterValue("rpDelAdd", StrDelAdd)
            crReportDocument.SetParameterValue("rpCompISO", ConfigurationManager.AppSettings("CompanyISO"))
            'crReportDocument.SetParameterValue("PreaprebyName", strPrepareby)
            'crReportDocument.SetParameterValue("rpExecName", IIf(Session("empname") = Nothing, "", Session("empname")))
            'crReportDocument.SetParameterValue("DigiBid", 2)
            crvSalesInvoice.ReportSource = crReportDocument
            crvSalesInvoice.DataBind()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub crvSalesInvoice_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles crvSalesInvoice.Unload

    End Sub

    Public Sub dispPDF()
        Response.Buffer = False
        Response.ClearContent()
        Response.ClearHeaders()
        'Dim exportFormat As ExportFormatType = ExportFormatType.PortableDocFormat
        Dim fileName As String = "Invoice_" & strShortName & "_" & Session("FinYear").ToString.Substring(2) & "-" & (Session("FinYear") + 1).ToString.Substring(2) & "_" & strNo
        Try
            'crReportDocument.PrintOptions.PaperSize = PaperSize.PaperFanfoldStdGerman
            'crReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, fileName, True)
            crReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, fileName)

            

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Try
            crReportDocument.Close()
            crReportDocument.Dispose()
            GC.Collect()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub LoadImage(ByVal objDataRow As DataRow, ByVal strImageField As String, ByVal FilePath As String)
        Try
            Dim fs As System.IO.FileStream = New System.IO.FileStream(FilePath, System.IO.FileMode.Open, System.IO.FileAccess.Read)
            Dim Image() As Byte = New Byte(fs.Length) {}
            fs.Read(Image, 0, CType(fs.Length, Integer))
            fs.Close()
            objDataRow(strImageField) = Image
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub


End Class
