Imports System.Data.SqlClient
Imports System.Data
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Partial Class Reports_RP_AdhocStockOutRated
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim strSQLAso As String
    Dim strSQLR As String
    Dim dt As New DataTable
    Dim intAsoId As Integer
    Dim DSAso As New DSAdhocStockOutsRated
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
    Dim Dset As DataSet

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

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
            'strSQLAso = "RP_00120_S_AdhocStockOutRated"
            strSQLAso = "RP_00121_S_AdhocStockOutRatedrpt"
            strparam = dbac.fn_concat("AStockID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intAsoId, 1)
            strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strfinyear, 0)
            DSAso.Clear()

            dbac.fn_ReportDataSet(strSQLAso, strparam, DSAso, "AdhocStockOutRated")

            Try

                If Not DSAso Is Nothing Then
                    If DSAso.Tables("AdhocStockOutRated").Rows.Count > 0 Then
                        If Not IsDBNull(DSAso.Tables("AdhocStockOutRated").Rows(0)("CAdd1")) Then strCompAddress = DSAso.Tables("AdhocStockOutRated").Rows(0)("CAdd1")
                        If Not IsDBNull(DSAso.Tables("AdhocStockOutRated").Rows(0)("CAdd2")) Then
                            If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                            strCompAddress = strCompAddress & DSAso.Tables("AdhocStockOutRated").Rows(0)("CAdd2")
                        End If
                        If Not IsDBNull(DSAso.Tables("AdhocStockOutRated").Rows(0)("CCity")) Then
                            If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                            strCompAddress = strCompAddress & DSAso.Tables("AdhocStockOutRated").Rows(0)("CCity")
                        End If
                        If Not IsDBNull(DSAso.Tables("AdhocStockOutRated").Rows(0)("CPincode")) Then
                            If strCompAddress > "" Then strCompAddress = strCompAddress & " - "
                            strCompAddress = strCompAddress & DSAso.Tables("AdhocStockOutRated").Rows(0)("CPincode")
                        End If

                        If Not IsDBNull(DSAso.Tables("AdhocStockOutRated").Rows(0)("CPhone1")) Then
                            strPhone = DSAso.Tables("AdhocStockOutRated").Rows(0)("CPhone1")
                        End If
                        If Not IsDBNull(DSAso.Tables("AdhocStockOutRated").Rows(0)("CPhone2")) Then
                            strPhone1 = DSAso.Tables("AdhocStockOutRated").Rows(0)("CPhone2")
                        End If


                        If Not IsDBNull(DSAso.Tables("AdhocStockOutRated").Rows(0)("CFax")) Then strFax = DSAso.Tables("AdhocStockOutRated").Rows(0)("CFax")
                        'If Not IsDBNull(DSAso.Tables("AdhocStockOutRated").Rows(0)("Email")) Then strEmail = DSAso.Tables("AdhocStockOutRated").Rows(0)("Email")
                        If Not IsDBNull(DSAso.Tables("AdhocStockOutRated").Rows(0)("CTIN")) Then strTIN = DSAso.Tables("AdhocStockOutRated").Rows(0)("CTIN")
                        If Not IsDBNull(DSAso.Tables("AdhocStockOutRated").Rows(0)("CCST")) Then strCST = DSAso.Tables("AdhocStockOutRated").Rows(0)("CCST")
                    End If
                End If

            Catch ex As Exception
                lblerrmsg.Text = ex.Message
            End Try

            Try
                If DSAso.Tables("AdhocStockOutRated").Rows(0)("TotalAmount") > 0 Then
                    dblAmt = DSAso.Tables("AdhocStockOutRated").Rows(0)("TotalAmount")
                    strAmt = "Rupees " & dbac.gWords(Math.Round(dblAmt, 2))
                End If
            Catch exx As Exception
                strAmt = ""
            End Try

         
            If DSAso.Tables("AdhocStockOutRated").Rows(0)("GSTFlag") > 0 Then
                ReportFileName = Server.MapPath(".") & "\AdhocStockOutNotRated.rpt"
            Else
                ReportFileName = Server.MapPath(".") & "\AdhocStockOutRated.rpt"
            End If

            'If DSAso.Tables("AdhocStockOutRated").Rows(0)("TotalAmount") > 0 Then
            '    ReportFileName = Server.MapPath(".") & "\AdhocStockOutRated.rpt"
            'Else
            '    ReportFileName = Server.MapPath(".") & "\AdhocStockOutNotRated.rpt"
            'End If



            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(DSAso.Tables("AdhocStockOutRated"))
            crReportDocument.Subreports("DeliveryChallan").SetDataSource(DSAso.Tables("AdhocStockOutRated"))
            crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            'crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
            'crReportDocument.SetParameterValue("rpCompPhone", strPhone)
            'crReportDocument.SetParameterValue("rpCompPhone1", strPhone1)
            'crReportDocument.SetParameterValue("rpCompFax", strFax)
            'crReportDocument.SetParameterValue("rpCompTIN", strTIN)
            'crReportDocument.SetParameterValue("rpCompCST", strCST)
            crReportDocument.SetParameterValue("AmtInword", strAmt)
            'crReportDocument.SetParameterValue("rpExecName", IIf(Session("empname") = Nothing, "", Session("empname")))
            'crReportDocument.SetParameterValue("rpDateTime", IIf(Session("offset") = Nothing, "", dbac.fn_LocalDtTime(Session("offset"))))
            crvAdnocStockOutRated.ReportSource = crReportDocument
            crvAdnocStockOutRated.DataBind()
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
            crReportDocument.PrintOptions.PaperSize = PaperSize.PaperFanfoldStdGerman
            crReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, "Adhoc Stock out")
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub
End Class
