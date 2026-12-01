Imports System.Data
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared

Partial Class Reports_RP_SalesInvoice
    Inherits System.Web.UI.Page
    Dim DsSalInv As New DSSalesInvoice
    Dim DsSalInvTax As New DSSalesInvoiceTax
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
    Dim strPrepareby As String = ""
    Dim crReportDocument As New ReportDocument()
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
            strSQL = "RP_00064_S_SalesInvoice"
            strSQLTax = "RP_00065_S_SalesInvoiceTax"
            strSQLOC = "RP_00066_S_SalesInvoiceOC"
            strparam = dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intSaleID, 0)
            DsSalInv.Clear()
            dbac.fn_ReportDataSet(strSQL, strparam, DsSalInv, "SalesInvoice")
            dbac.fn_ReportDataSet(strSQLTax, strparam, DsSalInvTax, "SalesInvoiceTax")
            dbac.fn_ReportDataSet(strSQLOC, strparam, DsSalInvOC, "SalesInvoiceOC")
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
                    End If
                End If
            End If

            ReportFileName = Server.MapPath(".") & "\SalesInvoice.rpt"
            crReportDocument.Load(ReportFileName)
            For index As Integer = 0 To DsSalInv.Tables("SalesInvoice").Rows.Count - 1
                If Not String.IsNullOrEmpty(DsSalInv.Tables("SalesInvoice").Rows(index).Item("ImageFile").ToString) Then
                    LoadImage(DsSalInv.Tables("SalesInvoice").Rows(index), "Image", _
                    DsSalInv.Tables("SalesInvoice").Rows(index).Item("ImageFile").ToString)
                End If
            Next
            crReportDocument.SetDataSource(DsSalInv)

            crReportDocument.Subreports("SalesInvoiceTax").SetDataSource(DsSalInvTax)
            crReportDocument.Subreports("SalesInvoiceOC").SetDataSource(DsSalInvOC)
            dblAmt = DsSalInv.Tables("SalesInvoice").Rows(0)("GrandTotalAmount")
            Try
                strAmt = dbac.gWords(Math.Round(dblAmt, 2))
            Catch exx As Exception
                strAmt = ""
            End Try
            strAmt = "Rupees " & strAmt

            If Not IsDBNull(DsSalInv.Tables("SalesInvoice").Rows(0)("PreParedby")) Then
                strPrepareby = DsSalInv.Tables("SalesInvoice").Rows(0)("PreParedByName")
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
            crReportDocument.SetParameterValue("PreaprebyName", strPrepareby)
            crReportDocument.SetParameterValue("rpExecName", IIf(Session("empname") = Nothing, "", Session("empname")))
            crReportDocument.SetParameterValue("DigiBid", 2)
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
        Try
            crReportDocument.PrintOptions.PaperSize = PaperSize.PaperFanfoldStdGerman
            crReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, "Invoice")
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
            Dim fs As System.IO.FileStream = New System.IO.FileStream(Server.MapPath("../images/") & FilePath, System.IO.FileMode.Open, System.IO.FileAccess.Read)
            Dim Image() As Byte = New Byte(fs.Length) {}
            fs.Read(Image, 0, CType(fs.Length, Integer))
            fs.Close()
            objDataRow(strImageField) = Image
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub


End Class
