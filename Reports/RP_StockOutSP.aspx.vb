Imports System.Data
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared

Partial Class Reports_RP_StockOutSP
    Inherits System.Web.UI.Page
    Dim DsSOSP As New DSStockOutSP
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim strSQL As String
    Dim strDateTime As String
    Dim intStockOutSPID As Integer
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()
    Dim ds As New System.Data.DataSet
    Dim ReportFileName As String
    Dim strCompAddress As String = ""
    Dim strPhone As String = ""
    Dim strFax As String = ""
    Dim strEmail As String = ""
    Dim strTIN As String = ""
    Dim strCST As String = ""
    Dim strPhone1 As String = ""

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
            intStockOutSPID = Request.QueryString("StockOutSPID")
            strSQL = "RP_00099_S_StockOutStockPoint"
            strparam = dbac.fn_concat("StockOutSPID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intStockOutSPID, 0)
           
            DsSOSP.Clear()
            dbac.fn_ReportDataSet(strSQL, strparam, DsSOSP, "StockOutStockPoint")
            If Not DsSOSP Is Nothing Then
                If DsSOSP.Tables("StockOutStockPoint").Rows.Count > 0 Then
                    If Not IsDBNull(DsSOSP.Tables("StockOutStockPoint").Rows(0)("CAddress1")) Then strCompAddress = DsSOSP.Tables("StockOutStockPoint").Rows(0)("CAddress1")
                    If Not IsDBNull(DsSOSP.Tables("StockOutStockPoint").Rows(0)("CAddress2")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & DsSOSP.Tables("StockOutStockPoint").Rows(0)("CAddress2")
                    End If
                    If Not IsDBNull(DsSOSP.Tables("StockOutStockPoint").Rows(0)("CCity")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & DsSOSP.Tables("StockOutStockPoint").Rows(0)("CCity")
                    End If
                    If Not IsDBNull(DsSOSP.Tables("StockOutStockPoint").Rows(0)("CPincode")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & " - "
                        strCompAddress = strCompAddress & DsSOSP.Tables("StockOutStockPoint").Rows(0)("CPincode")
                    End If

                    If Not IsDBNull(DsSOSP.Tables("StockOutStockPoint").Rows(0)("CPhone1")) Then
                        strPhone = DsSOSP.Tables("StockOutStockPoint").Rows(0)("CPhone1")
                    End If
                    If Not IsDBNull(DsSOSP.Tables("StockOutStockPoint").Rows(0)("CPhone2")) Then
                        strPhone1 = DsSOSP.Tables("StockOutStockPoint").Rows(0)("CPhone2")
                    End If


                    If Not IsDBNull(DsSOSP.Tables("StockOutStockPoint").Rows(0)("CFax")) Then strFax = DsSOSP.Tables("StockOutStockPoint").Rows(0)("CFax")
                    'If Not IsDBNull(DsSOSP.Tables("StockOutStockPoint").Rows(0)("Email")) Then strEmail = DsSOSP.Tables("StockOutStockPoint").Rows(0)("Email")
                    If Not IsDBNull(DsSOSP.Tables("StockOutStockPoint").Rows(0)("CTIN")) Then strTIN = DsSOSP.Tables("StockOutStockPoint").Rows(0)("CTIN")
                    If Not IsDBNull(DsSOSP.Tables("StockOutStockPoint").Rows(0)("CCST")) Then strCST = DsSOSP.Tables("StockOutStockPoint").Rows(0)("CCST")
                End If
            End If

            ReportFileName = Server.MapPath(".") & "\StockOutStockPoint.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(DsSOSP)
            crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
            crReportDocument.SetParameterValue("rpCompPhone", strPhone)
            crReportDocument.SetParameterValue("rpCompPhone1", strPhone1)
            crReportDocument.SetParameterValue("rpCompFax", strFax)
            crReportDocument.SetParameterValue("rpCompTIN", strTIN)
            crReportDocument.SetParameterValue("rpCompCST", strCST)
            crReportDocument.SetParameterValue("rpExecName", IIf(Session("empname") = Nothing, "", Session("empname")))
            crReportDocument.SetParameterValue("rpDateTime", IIf(Session("offset") = Nothing, "", dbac.fn_LocalDtTime(Session("offset"))))
            crvStockOutBranch.ReportSource = crReportDocument
            crvStockOutBranch.DataBind()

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
            crReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, "Stock Out Stock Point")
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
