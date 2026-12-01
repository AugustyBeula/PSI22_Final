Imports System.Data.SqlClient
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.Data
Imports System.IO

Partial Class Reports_RP_AdhocStockIn
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim strSQLASI As String
    Dim strdatime As String
    Dim intAsoId As Integer
    Dim DSASI As New DSAdhocStockIn
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()
    Dim ReportFileName As String
    Dim strfinyear As String
    Dim ds As New System.Data.DataSet
    Dim dblAmt As Double
    Dim strAmt As String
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
            'strdatime = dbac.fn_LocalDt(Session("offset"))
            strfinyear = Session("Finyear")
            sb_LoadReport()
            dispPDF()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub sb_LoadReport()

        Try
            intAsoId = Request.QueryString("id")
            strSQLASI = "RP_00121_S_AdhocStockIn"
            strparam = dbac.fn_concat("AStockID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intAsoId, 1)
            strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strfinyear, 0)
            DSASI.Clear()
            dbac.fn_ReportDataSet(strSQLASI, strparam, DSASI, "AdhocStockIn")
            Try
                If Not DSASI Is Nothing Then
                    If DSASI.Tables("AdhocStockIn").Rows.Count > 0 Then
                        If Not IsDBNull(DSASI.Tables("AdhocStockIn").Rows(0)("CAdd1")) Then strCompAddress = DSASI.Tables("AdhocStockIn").Rows(0)("CAdd1")
                        If Not IsDBNull(DSASI.Tables("AdhocStockIn").Rows(0)("CAdd2")) Then
                            If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                            strCompAddress = strCompAddress & DSASI.Tables("AdhocStockIn").Rows(0)("CAdd2")
                        End If
                        If Not IsDBNull(DSASI.Tables("AdhocStockIn").Rows(0)("CCity")) Then
                            If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                            strCompAddress = strCompAddress & DSASI.Tables("AdhocStockIn").Rows(0)("CCity")
                        End If
                        If Not IsDBNull(DSASI.Tables("AdhocStockIn").Rows(0)("CPincode")) Then
                            If strCompAddress > "" Then strCompAddress = strCompAddress & " - "
                            strCompAddress = strCompAddress & DSASI.Tables("AdhocStockIn").Rows(0)("CPincode")
                        End If

                        If Not IsDBNull(DSASI.Tables("AdhocStockIn").Rows(0)("CPhone1")) Then
                            strPhone = DSASI.Tables("AdhocStockIn").Rows(0)("CPhone1")
                        End If
                        If Not IsDBNull(DSASI.Tables("AdhocStockIn").Rows(0)("CPhone2")) Then
                            strPhone1 = DSASI.Tables("AdhocStockIn").Rows(0)("CPhone2")
                        End If


                        If Not IsDBNull(DSASI.Tables("AdhocStockIn").Rows(0)("CFax")) Then strFax = DSASI.Tables("AdhocStockIn").Rows(0)("CFax")
                        'If Not IsDBNull(DSASI.Tables("AdhocStockIn").Rows(0)("Email")) Then strEmail = DSASI.Tables("AdhocStockIn").Rows(0)("Email")
                        If Not IsDBNull(DSASI.Tables("AdhocStockIn").Rows(0)("CTIN")) Then strTIN = DSASI.Tables("AdhocStockIn").Rows(0)("CTIN")
                        If Not IsDBNull(DSASI.Tables("AdhocStockIn").Rows(0)("CCST")) Then strCST = DSASI.Tables("AdhocStockIn").Rows(0)("CCST")
                    End If
                End If
            Catch ex As Exception
                lblerrmsg.Text = ex.Message
            End Try
            Try
                dblAmt = DSASI.Tables("AdhocStockIn").Rows(0)("TotalAmount")
                strAmt = dbac.gWords(Math.Round(dblAmt, 2))
            Catch exx As Exception
                strAmt = ""
            End Try

            ReportFileName = Server.MapPath(".") & "\AdhocStockIn.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(DSASI.Tables("AdhocStockIn"))
            crReportDocument.SetParameterValue("compname", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
            crReportDocument.SetParameterValue("rpCompPhone", strPhone)
            crReportDocument.SetParameterValue("rpCompPhone1", strPhone1)
            crReportDocument.SetParameterValue("rpCompFax", strFax)
            crReportDocument.SetParameterValue("rpCompTIN", strTIN)
            crReportDocument.SetParameterValue("rpCompCST", strCST)
            crReportDocument.SetParameterValue("Amount", strAmt)
            crReportDocument.SetParameterValue("rpExecName", IIf(Session("empname") = Nothing, "", Session("empname")))
            crReportDocument.SetParameterValue("rpDateTime", IIf(Session("offset") = Nothing, "", dbac.fn_LocalDtTime(Session("offset"))))
            crvAdhocStockIn.ReportSource = crReportDocument
            crvAdhocStockIn.DataBind()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub dispPDF()
        Response.Buffer = False
        Response.ClearContent()
        Response.ClearHeaders()
        Try
            crReportDocument.PrintOptions.PaperSize = PaperSize.PaperA4
            crReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, "Adhoc Stock In")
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
