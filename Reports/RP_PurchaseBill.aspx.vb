Option Explicit On
Imports System.Data
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Partial Class Reports_RP_PurchaseBill
    Inherits System.Web.UI.Page
    Dim DsDCPB As New DSDCPurchaseBill
    Dim DsDCPBTax As New DSPurchaseBillsTax
    Dim DsDCPBTaxGST As New DSPurchaseBillTax
    Dim DsDCPBOC As New DSDcPurchaseBillsOC
    Dim DsDCPBOCTax As New DSDcPurchaseBillOCTax
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim strSQL As String
    Dim strSQLTax As String
    Dim strSQLTaxGST As String
    Dim strdatime As String
    Dim purno As Integer
    Dim intDcPurchaseBillID As UInteger
    Dim strCompAddress As String = ""
    Dim strPhone As String = ""
    Dim strFax As String = ""
    Dim strEmail As String = ""
    Dim strTIN As String = ""
    Dim strCST As String = ""
    Dim strPhone1 As String = ""
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()
    Private Sub sb_LoadReport()
        Try
            Dim strParamMain As String = ""
            strparam = ""
            strSQL = "RP_00046_S_DCPurchaseBill"
            strSQLTax = "RP_00047_S_PurchaseBillTax"
            strSQLTaxGST = "RP_00037_S_PurchaseBillTaxGST "
            intDcPurchaseBillID = Request.QueryString("DcPurchaseBillID")
            strparam = dbac.fn_concat("DcPurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intDcPurchaseBillID, 1)
            If Session("companynm") = Nothing Then
                strparam &= dbac.fn_concat("Companyname", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 0)
            Else
                strparam &= dbac.fn_concat("Companyname", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Session("companynm"), 0)
            End If
            strParamMain = dbac.fn_concat("DcPurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intDcPurchaseBillID, 1)
            strParamMain &= dbac.fn_concat("Companyname", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Session("companynm"), 1)
            strParamMain &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Session("FinYear"), 0)
            Dim ds As New System.Data.DataSet
            Dim ReportFileName As String
            Dim dblgrandtotal As Double
            Dim strgrandtotal As String
            dbac.fn_ReportDataSet(strSQL, strParamMain, DsDCPB, "RP_00046_S_DCPurchaseBill")
            strparam = dbac.fn_concat("DcPurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intDcPurchaseBillID, 0)
            dbac.fn_ReportDataSet(strSQLTax, strparam, DsDCPBTax, "RP_00047_S_PurchaseBillTax")
            strparam = dbac.fn_concat("PurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intDcPurchaseBillID, 0)
            dbac.fn_ReportDataSet(strSQLTaxGST, strparam, DsDCPBTaxGST, "PurchaseBillTax")
            strparam = dbac.fn_concat("PurRcptID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intDcPurchaseBillID, 0)
            dbac.fn_ReportDataSet("RP_00048_S_PurchaseBillOCharge", strparam, DsDCPBOC, "RP_00048_S_PurchaseBillOCharge")
            strparam = dbac.fn_concat("DcPurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intDcPurchaseBillID, 0)
            dbac.fn_ReportDataSet("RP_00048_S_PurchaseBillOchargeTax", strparam, DsDCPBOCTax, "RP_00048_S_PurchaseBillOchargeTax")

            ReportFileName = Server.MapPath(".") & "\DcPurchaseBill.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(DsDCPB)
            'crReportDocument.SetDataSource(DsPITax)
            crReportDocument.Subreports("PurchaseBillTax").SetDataSource(DsDCPBTax)
            crReportDocument.Subreports("PurchaseBillOC").SetDataSource(DsDCPBOC)
            crReportDocument.Subreports("PurchaseBillTaxGST").SetDataSource(DsDCPBTaxGST)
            crReportDocument.Subreports("PurchaseBillOCTax").SetDataSource(DsDCPBOCTax)
            dblgrandtotal = CDbl(DsDCPB.Tables(0).Rows(0)("GrandTotalAmount"))
            Try
                strgrandtotal = dbac.gWords(dblgrandtotal)
            Catch ex As Exception
                strgrandtotal = ""
            End Try
            If Not DsDCPB Is Nothing Then
                If DsDCPB.Tables(0).Rows.Count > 0 Then
                    If Not IsDBNull(DsDCPB.Tables(0).Rows(0)("CAddress1")) Then strCompAddress = DsDCPB.Tables(0).Rows(0)("CAddress1")
                    If Not IsDBNull(DsDCPB.Tables(0).Rows(0)("CAddress2")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & DsDCPB.Tables(0).Rows(0)("CAddress2")
                    End If
                    If Not IsDBNull(DsDCPB.Tables(0).Rows(0)("CCity")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & DsDCPB.Tables(0).Rows(0)("CCity")
                    End If
                    If Not IsDBNull(DsDCPB.Tables(0).Rows(0)("CPincode")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & " - "
                        strCompAddress = strCompAddress & DsDCPB.Tables(0).Rows(0)("CPincode")
                    End If

                    If Not IsDBNull(DsDCPB.Tables(0).Rows(0)("CPhone1")) Then
                        strPhone = DsDCPB.Tables(0).Rows(0)("CPhone1")
                    End If
                    If Not IsDBNull(DsDCPB.Tables(0).Rows(0)("CPhone2")) Then
                        strPhone1 = DsDCPB.Tables(0).Rows(0)("CPhone2")
                    End If


                    If Not IsDBNull(DsDCPB.Tables(0).Rows(0)("CFax")) Then strFax = DsDCPB.Tables(0).Rows(0)("CFax")
                    'If Not IsDBNull(DsDCPB.Tables(0).Rows(0)("Email")) Then strEmail = DsDCPB.Tables(0).Rows(0)("Email")
                    If Not IsDBNull(DsDCPB.Tables(0).Rows(0)("CTIN")) Then strTIN = DsDCPB.Tables(0).Rows(0)("CTIN")
                    If Not IsDBNull(DsDCPB.Tables(0).Rows(0)("CCST")) Then strCST = DsDCPB.Tables(0).Rows(0)("CCST")
                End If
            End If

            crReportDocument.SetParameterValue("AmountInWords", strgrandtotal)
            crReportDocument.SetParameterValue("GrTotal", dblgrandtotal)
            If Session("companynm") = Nothing Then
                crReportDocument.SetParameterValue("CompName", "")
            Else
                crReportDocument.SetParameterValue("CompName", Session("Companynm"))
            End If
            crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
            crReportDocument.SetParameterValue("rpCompPhone", strPhone)
            crReportDocument.SetParameterValue("rpCompPhone1", strPhone1)
            crReportDocument.SetParameterValue("rpCompFax", strFax)
            crReportDocument.SetParameterValue("rpCompTIN", strTIN)
            crReportDocument.SetParameterValue("rpCompCST", strCST)
            crReportDocument.SetParameterValue("rpExecName", IIf(Session("empname") = Nothing, "", Session("empname")))
            crReportDocument.SetParameterValue("rpDateTime", IIf(Session("offset") = Nothing, "", dbac.fn_LocalDtTime(Session("offset"))))
            PurchaseBillReportViewer.ReportSource = crReportDocument
            PurchaseBillReportViewer.DataBind()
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
    Public Sub dispPDF()
        Response.Buffer = False
        Response.ClearContent()
        Response.ClearHeaders()
        Try
            crReportDocument.PrintOptions.PaperSize = PaperSize.PaperFanfoldStdGerman
            crReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, "Purchase Bill")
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
End Class
