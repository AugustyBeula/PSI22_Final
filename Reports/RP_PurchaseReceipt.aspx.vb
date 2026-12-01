Imports System.Data.SqlClient
Imports CrystalDecisions.CrystalReports.Engine
Imports System.Data
Imports System.IO
Imports CrystalDecisions.Shared

Partial Class Reports_RP_PurchaseReceipt
    Inherits System.Web.UI.Page
    Dim Dsb As New DSpurchasereceipt
    Dim Dsbtax As New DSpurchasereceipttax
    Dim DsbOcharges As New DSpurchasereceiptOCharge
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim strSQL As String
    Dim strsqltax As String
    Dim strsqlocharges As String
    Dim strdatime As String
    Dim strdata As Int16
    Dim dblamount As Double
    Dim dblgrandtotal As String
    Dim strgrandtotal As String
    Dim inti As Int16
    Dim crReportDocument As New ReportDocument()
    Private Sub sb_LoadReport()
        Try
            strdata = Request.QueryString("PurReID")
            strSQL = "RP_00023_s_PurchaseReceipt"
            strsqltax = "RP_00026_s_PurchaseReceipttax"
            strsqlocharges = "RP_00027_s_PurchaseReceiptOcharge"
            'Session("companynm") = "MEHALA SALES CORPORATION"
            'strparam = dbac.fn_concat("Companyname", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Session("companynm"), 1)
            'strparam &= dbac.fn_concat("repdatetime", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strdatime, 1)
            strparam = dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strdata, 0)
            Dim ds As New System.Data.DataSet
            Dim ReportFileName As String

            Dsb.Clear()
            Dsbtax.Clear()
            DsbOcharges.Clear()

            dbac.fn_ReportDataSet(strSQL, strparam, Dsb, "PURReceipt")
            dbac.fn_ReportDataSet(strsqltax, strparam, Dsbtax, "PURReceipttax")
            dbac.fn_ReportDataSet(strsqlocharges, strparam, DsbOcharges, "PURReceiptoCharges")


            ReportFileName = Server.MapPath(".") & "\PurchaseReceipt.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(Dsb)
            crReportDocument.Subreports("PurchaseReceiptOCharges.rpt").SetDataSource(DsbOcharges)
            crReportDocument.Subreports("PurchaseReceipttax.rpt").SetDataSource(Dsbtax)
            crReportDocument.SetParameterValue("rephead", Session("companynm"))
            If Not IsPostBack Then
                If Dsb.Tables("PURReceipt").Rows.Count > 0 Then
                    For inti = 0 To Dsb.Tables("PURReceipt").Rows.Count - 1
                        dblamount += CDbl(Dsb.Tables("PURReceipt").Rows(inti)("Amount"))
                    Next
                End If
            End If
            dblgrandtotal = CDbl(dblamount) + CDbl(Dsb.Tables("PURReceipt").Rows(0)("TotalTaxAmount")) + CDbl(Dsb.Tables("PURReceipt").Rows(0)("TotalOtherAmount"))
            strgrandtotal = dbac.gWords(dblgrandtotal)
            crReportDocument.SetParameterValue("GTotal", dblgrandtotal)
            crReportDocument.SetParameterValue("SGTotal", strgrandtotal)
            PurchaseReceiptReportViewer.ReportSource = crReportDocument
            PurchaseReceiptReportViewer.DataBind()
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
            crReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, "Purchase Receipt")
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub

   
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
