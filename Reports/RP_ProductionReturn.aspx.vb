Imports System.Data.SqlClient
Imports System.Data
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.Configuration
Imports System.Net.Mail
Imports System.Net
Partial Class Reports_RP_ProductionReturn
    Inherits System.Web.UI.Page
    Dim DsPR As New DSProductionReturn
    Dim dbac As New DBAccess.DBAccess
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()
    Dim strparam As String
    Dim strSQL As String
    Dim strdatime As String
    Dim intProductionReturnID As Integer
    Dim strCompAddress As String = ""
    Dim strPhone As String = ""
    Dim strFax As String = ""
    Dim strEmail As String = ""
    Dim strTIN As String = ""
    Dim strCST As String = ""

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
        Try
            Dim strAmt As String = ""
            Dim dblAmt As Double = 0

            intProductionReturnID = Request.QueryString("ID")
            strSQL = "RP_S_ProductionReturn"
            strparam = dbac.fn_concat("@ProductionReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intProductionReturnID, 0)
            Dim ds As New System.Data.DataSet
            Dim ReportFileName As String
            DsPR.Clear()
            dbac.fn_ReportDataSet(strSQL, strparam, DsPR, "ProductionReturn")
            ReportFileName = Server.MapPath(".") & "\ProductionReturn.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(DsPR)
            'dblAmt = DsFG.Tables("FinishedGoodsReceipt").Rows(0)("TotalAmount")
            'Try
            '    strAmt = dbac.gWords(Math.Round(dblAmt, 2))
            'Catch exx As Exception
            '    strAmt = ""
            'End Try
            'strAmt = "Rupees   :" & " " & strAmt
            If Not DsPR Is Nothing Then
                If DsPR.Tables("ProductionReturn").Rows.Count > 0 Then
                    If Not IsDBNull(DsPR.Tables("ProductionReturn").Rows(0)("CAddress1")) Then
                        strCompAddress = DsPR.Tables("ProductionReturn").Rows(0)("CAddress1")
                        If Not IsDBNull(DsPR.Tables("ProductionReturn").Rows(0)("CAddress2")) Then
                            If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                            strCompAddress = strCompAddress & DsPR.Tables("ProductionReturn").Rows(0)("CAddress2")
                        End If
                        If Not IsDBNull(DsPR.Tables("ProductionReturn").Rows(0)("CCity")) Then
                            If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                            strCompAddress = strCompAddress & DsPR.Tables("ProductionReturn").Rows(0)("CCity")
                        End If
                        If Not IsDBNull(DsPR.Tables("ProductionReturn").Rows(0)("CPincode")) Then
                            If strCompAddress > "" Then strCompAddress = strCompAddress & " - "
                            strCompAddress = strCompAddress & DsPR.Tables("ProductionReturn").Rows(0)("CPincode")
                        End If

                        If Not IsDBNull(DsPR.Tables("ProductionReturn").Rows(0)("CPhone1")) Then strPhone = DsPR.Tables("ProductionReturn").Rows(0)("CPhone1")
                        If Not IsDBNull(DsPR.Tables("ProductionReturn").Rows(0)("CFax")) Then strFax = DsPR.Tables("ProductionReturn").Rows(0)("CFax")

                        If Not IsDBNull(DsPR.Tables("ProductionReturn").Rows(0)("CTIN")) Then strTIN = DsPR.Tables("ProductionReturn").Rows(0)("CTIN")
                        If Not IsDBNull(DsPR.Tables("ProductionReturn").Rows(0)("CCST")) Then strCST = DsPR.Tables("ProductionReturn").Rows(0)("CCST")
                    End If
                End If
            End If
            'crReportDocument.SetParameterValue("AmtInword", strAmt)
            crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            'crReportDocument.SetParameterValue("RepDateTime", strdatime)
            crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
            crReportDocument.SetParameterValue("rpCompPhone", strPhone)
            crReportDocument.SetParameterValue("rpCompFax", strFax)
            crReportDocument.SetParameterValue("rpCompTIN", strTIN)
            crReportDocument.SetParameterValue("rpCompCST", strCST)
            'crReportDocument.SetParameterValue("rpExecName", IIf(Session("empname") = Nothing, "", Session("empname")))
            crReportDocument.SetParameterValue("rpDateTime", IIf(Session("offset") = Nothing, "", dbac.fn_LocalDtTime(Session("offset"))))
            crvProductionReturn.ReportSource = crReportDocument
            crvProductionReturn.DataBind()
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
            crReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, "Production Return")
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
