Imports System.Data
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Partial Class Reports_RP_StockInBranches
    Inherits System.Web.UI.Page
    Dim DsSIBr As New DSStockInBranch
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim strSQL As String
    Dim strDateTime As String
    Dim intStockInBID As Integer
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
            strDateTime = dbac.fn_LocalDt(Session("offset"))
            sb_LoadReport()
            dispPDF()

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_LoadReport()
        Try
            intStockInBID = Request.QueryString("StockInBID")
            strSQL = "RP_00063_S_StockInBranch"
            strparam = dbac.fn_concat("StockInBID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intStockInBID, 0)

            Dim ds As New System.Data.DataSet
            Dim ReportFileName As String
            DsSIBr.Clear()
            dbac.fn_ReportDataSet(strSQL, strparam, DsSIBr, "StockInBranch")

            ReportFileName = Server.MapPath(".") & "\StockInBranch.rpt"
            crReportDocument.Load(ReportFileName)

            Dim dblTotAmt As Double
            Dim strAmtInWords As String
            dblTotAmt = Convert.ToDouble(DsSIBr.Tables(0).Rows(0)("TotalAmount"))
            Try
                strAmtInWords = "Rupees    : " & "" & dbac.gWords(dblTotAmt)
            Catch ex As Exception
                strAmtInWords = ""
            End Try
            If Not DsSIBr Is Nothing Then
                If DsSIBr.Tables(0).Rows.Count > 0 Then
                    If Not IsDBNull(DsSIBr.Tables(0).Rows(0)("CAddress1")) Then strCompAddress = DsSIBr.Tables(0).Rows(0)("CAddress1")
                    If Not IsDBNull(DsSIBr.Tables(0).Rows(0)("CAddress2")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & DsSIBr.Tables(0).Rows(0)("CAddress2")
                    End If
                    If Not IsDBNull(DsSIBr.Tables(0).Rows(0)("CCity")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & DsSIBr.Tables(0).Rows(0)("CCity")
                    End If
                    If Not IsDBNull(DsSIBr.Tables(0).Rows(0)("CPincode")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & " - "
                        strCompAddress = strCompAddress & DsSIBr.Tables(0).Rows(0)("CPincode")
                    End If

                    If Not IsDBNull(DsSIBr.Tables(0).Rows(0)("CPhone1")) Then
                        strPhone = DsSIBr.Tables(0).Rows(0)("CPhone1")
                    End If
                    If Not IsDBNull(DsSIBr.Tables(0).Rows(0)("CPhone2")) Then
                        strPhone1 = DsSIBr.Tables(0).Rows(0)("CPhone2")
                    End If


                    If Not IsDBNull(DsSIBr.Tables(0).Rows(0)("CFax")) Then strFax = DsSIBr.Tables(0).Rows(0)("CFax")
                    'If Not IsDBNull(DsSIBr.Tables(0).Rows(0)("Email")) Then strEmail = DsSIBr.Tables(0).Rows(0)("Email")
                    If Not IsDBNull(DsSIBr.Tables(0).Rows(0)("CTIN")) Then strTIN = DsSIBr.Tables(0).Rows(0)("CTIN")
                    If Not IsDBNull(DsSIBr.Tables(0).Rows(0)("CCST")) Then strCST = DsSIBr.Tables(0).Rows(0)("CCST")
                End If
            End If
            crReportDocument.SetDataSource(DsSIBr)
            crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("AmountInWords", strAmtInWords)
            crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
            crReportDocument.SetParameterValue("rpCompPhone", strPhone)
            crReportDocument.SetParameterValue("rpCompPhone1", strPhone1)
            crReportDocument.SetParameterValue("rpCompFax", strFax)
            crReportDocument.SetParameterValue("rpCompTIN", strTIN)
            crReportDocument.SetParameterValue("rpCompCST", strCST)
            crReportDocument.SetParameterValue("rpExecName", IIf(Session("empname") = Nothing, "", Session("empname")))
            crReportDocument.SetParameterValue("rpDateTime", dbac.fn_LocalDtTime(Session("offset")))
            crvStockInBranch.ReportSource = crReportDocument
            crvStockInBranch.DataBind()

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
            crReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, "Stock In Branch")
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
