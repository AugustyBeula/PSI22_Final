Imports System.Data.SqlClient
Imports System.Data
Imports System.io
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Partial Class FA_Reports_RP_FA_ReceiptVoucher
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim strSQL As String
    Dim strdatime As String
    Dim intRV As Integer
    Dim DSReceiptVoucher As New DSFAReceiptVoucher
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()
    Dim ReportFileName As String
    Dim strfinyear As String
    Dim GstrParam As String
    Dim strCompAddress As String = ""
    Dim strPhone As String = ""
    Dim strFax As String = ""
    Dim strEmail As String = ""
    Dim strTIN As String = ""
    Dim strCST As String = ""
    Dim ds As New DataSet
    Dim dblAmt As Double
    Dim strAmt As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            strdatime = dbac.fn_LocalDt(Session("offset"))
            strfinyear = Session("Finyear")
            sb_LoadReport()
            dispPDF()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub sb_LoadReport()

        Try

            intRV = Request.QueryString("id")
            strSQL = "RP_FA_00011_S_ReceiptVoucher"
            strparam = dbac.fn_concat("FAVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intRV, 1)
            strparam &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("Finyear"), 0)

            DSReceiptVoucher.Clear()
            dbac.fn_ReportDataSet(strSQL, strparam, DSReceiptVoucher, "ReceiptVoucher")
            If Not DSReceiptVoucher Is Nothing Then
                If DSReceiptVoucher.Tables("ReceiptVoucher").Rows.Count > 0 Then
                    If Not IsDBNull(DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("Address1")) Then strCompAddress = DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("Address1")
                    If Not IsDBNull(DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("Address2")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("Address2")
                    End If
                    If Not IsDBNull(DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("City")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("City")
                    End If
                    If Not IsDBNull(DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("Pincode")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & " - "
                        strCompAddress = strCompAddress & DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("Pincode")
                    End If

                    If Not IsDBNull(DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("Phone1")) Then strPhone = DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("Phone1")
                    If Not IsDBNull(DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("Fax")) Then strFax = DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("Fax")

                    If Not IsDBNull(DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("TIN")) Then strTIN = DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("TIN")
                    If Not IsDBNull(DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("CST")) Then strCST = DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("CST")
                End If
            End If
            If Not IsDBNull(DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("Amount")) Then
                dblAmt = DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("Amount")

                Try
                    strAmt = dbac.gWords(Math.Round(dblAmt, 2))
                Catch exx As Exception
                    strAmt = ""
                End Try
            End If

            ReportFileName = Server.MapPath(".") & "\FAReceiptVoucher.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(DSReceiptVoucher.Tables("ReceiptVoucher"))
            crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
            crReportDocument.SetParameterValue("rpCompPhone", strPhone)
            crReportDocument.SetParameterValue("rpCompFax", strFax)
            crReportDocument.SetParameterValue("rpCompTIN", strTIN)
            crReportDocument.SetParameterValue("rpCompCST", strCST)
            crReportDocument.SetParameterValue("Amount", strAmt)
            ReceiptVoucher.ReportSource = crReportDocument
            ReceiptVoucher.DataBind()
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
    Public Sub dispPDF()
        Response.Buffer = False
        Response.ClearContent()
        Response.ClearHeaders()
        Try
            crReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, "ReceiptVoucher")
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub
End Class
