Imports System.Data.SqlClient
Imports System.Data
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Partial Class Reports_RP_ProformaInvoices_OLD
    Inherits System.Web.UI.Page
    Dim Dspo As New DSProformaInvoices_OLD
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim strSQLPI As String
    Dim strSQLPIOthers As String
    Dim strdatime As String
    Dim intProformaInvoiceID As Integer
    Dim strCompAddress As String = ""
    Dim strPhone As String = ""
    Dim strFax As String = ""
    Dim strEmail As String = ""
    Dim strTIN As String = ""
    Dim strCST As String = ""
    Dim strPhone1 As String = ""
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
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
            intProformaInvoiceID = Request.QueryString("ProformaInvoiceID")
            'strSQLPI = "RP_00055_S_ProformaInvoice"
            strSQLPI = "RP_00055_S_ProformaInvoice_Old"
            'strSQLPIOthers = "RP_00060_S_ProformaInvoicesOthers"
            strSQLPIOthers = "RP_00060_S_ProformaInvoicesOthers_Old"
            strparam = dbac.fn_concat("@ProformaInvoiceID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intProformaInvoiceID, 0)
            Dspo.Clear()
            dbac.fn_ReportDataSet(strSQLPI, strparam, Dspo, "ProformaInvoices")
            dbac.fn_ReportDataSet(strSQLPIOthers, strparam, Dspo, "ProformaInvoicesOthers")
            ReportFileName = Server.MapPath(".") & "\ProformaInvoices_Old.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(Dspo.Tables("ProformaInvoices"))
            crReportDocument.Subreports("ProformaInvoicesOthers").SetDataSource(Dspo.Tables("ProformaInvoicesOthers"))
            dblAmt = Dspo.Tables("ProformaInvoices").Rows(0)("GrandTotalAmount")
            Try
                strAmt = dbac.gWords(Math.Round(dblAmt, 2))
            Catch exx As Exception
                strAmt = ""
            End Try
            strAmt = "Rupees " & strAmt
            If Not Dspo Is Nothing Then
                If Dspo.Tables("ProformaInvoices").Rows.Count > 0 Then
                    If Not IsDBNull(Dspo.Tables("ProformaInvoices").Rows(0)("CAddress1")) Then strCompAddress = Dspo.Tables("ProformaInvoices").Rows(0)("CAddress1")
                    If Not IsDBNull(Dspo.Tables("ProformaInvoices").Rows(0)("CAddress2")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & Dspo.Tables("ProformaInvoices").Rows(0)("CAddress2")
                    End If
                    If Not IsDBNull(Dspo.Tables("ProformaInvoices").Rows(0)("CCity")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & Dspo.Tables("ProformaInvoices").Rows(0)("CCity")
                    End If
                    If Not IsDBNull(Dspo.Tables("ProformaInvoices").Rows(0)("CPincode")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & " - "
                        strCompAddress = strCompAddress & Dspo.Tables("ProformaInvoices").Rows(0)("CPincode")
                    End If

                    If Not IsDBNull(Dspo.Tables("ProformaInvoices").Rows(0)("CPhone1")) Then
                        strPhone = Dspo.Tables("ProformaInvoices").Rows(0)("CPhone1")
                    End If
                    If Not IsDBNull(Dspo.Tables("ProformaInvoices").Rows(0)("CPhone2")) Then
                        strPhone1 = Dspo.Tables("ProformaInvoices").Rows(0)("CPhone2")
                    End If


                    If Not IsDBNull(Dspo.Tables("ProformaInvoices").Rows(0)("CFax")) Then strFax = Dspo.Tables("ProformaInvoices").Rows(0)("CFax")
                    'If Not IsDBNull(Dspo.Tables("ProformaInvoices").Rows(0)("Email")) Then strEmail = Dspo.Tables("ProformaInvoices").Rows(0)("Email")
                    If Not IsDBNull(Dspo.Tables("ProformaInvoices").Rows(0)("CTIN")) Then strTIN = Dspo.Tables("ProformaInvoices").Rows(0)("CTIN")
                    If Not IsDBNull(Dspo.Tables("ProformaInvoices").Rows(0)("CCST")) Then strCST = Dspo.Tables("ProformaInvoices").Rows(0)("CCST")
                End If
            End If
            crReportDocument.SetParameterValue("AmtInword", strAmt)
            crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("RepDateTime", strdatime)
            crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
            crReportDocument.SetParameterValue("rpCompPhone", strPhone)
            crReportDocument.SetParameterValue("rpCompPhone1", strPhone1)
            crReportDocument.SetParameterValue("rpCompFax", strFax)

            crReportDocument.SetParameterValue("rpCompTIN", strTIN)
            crReportDocument.SetParameterValue("rpCompCST", strCST)
            crReportDocument.SetParameterValue("rpExecName", IIf(Session("empname") = Nothing, "", Session("empname")))
            crReportDocument.SetParameterValue("rpDateTime", IIf(Session("offset") = Nothing, "", dbac.fn_LocalDtTime(Session("offset"))))
            crvPInvoice.ReportSource = crReportDocument
            crvPInvoice.DataBind()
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
            crReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, "Proforma Invoice")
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
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
End Class
