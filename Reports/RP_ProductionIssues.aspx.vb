Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Partial Class Reports_RP_ProductionIssues
    Inherits System.Web.UI.Page
    Dim intProdIssueID As Integer
    Dim cryReportDocument As ReportDocument
    Dim strParam As String
    Dim strSQL As String
    Dim dbac As New DBAccess.DBAccess
    Dim dsProductionIss As New DS_ProdIssue

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            sb_LoadReport()
            dispPDF()
        Catch ex As Exception
            lblErr.Text = ex.Message
        End Try
    End Sub

#Region "Custom"
    Public Sub sb_LoadReport()
        Try
            If Not Request.QueryString("ID") Is Nothing Then
                intProdIssueID = Request.QueryString("ID")
            Else
                intProdIssueID = 0
            End If

            strParam = dbac.fn_concat("ProdIssId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intProdIssueID, 0)
            strSQL = "RP_S_ProductionIssuePrint"
            dsProductionIss.Clear()
            dbac.fn_ReportDataSet(strSQL, strParam, dsProductionIss, "DT_ProdIssue")
            Dim strReportFile As String
            cryReportDocument = New ReportDocument
            strReportFile = Server.MapPath("../Reports") & "\ProductionIssue.rpt"
            cryReportDocument.Load(strReportFile)
            cryReportDocument.SetDataSource(dsProductionIss.Tables("DT_ProdIssue"))
            cryReportDocument.SetParameterValue("rpDateTime", IIf(Session("offset") = Nothing, "", dbac.fn_LocalDtTime(Session("offset"))))
            'cryReportDocument.SetParameterValue("CompName", Session("companynm"))
            crvProductionIssues.ReportSource = cryReportDocument
            crvProductionIssues.DataBind()
        Catch ex As Exception
            lblErr.Text = ex.Message
        End Try
    End Sub
    Public Sub dispPDF()
        Response.Buffer = False
        Response.ClearContent()
        Response.ClearHeaders()
        Try
            cryReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, "Production Issue")
        Catch ex As Exception
            lblErr.Text = ex.Message
        End Try
    End Sub
#End Region

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Try
            crvProductionIssues.Dispose()
            GC.Collect()
        Catch ex As Exception
            lblErr.Text = ex.Message
        End Try
    End Sub
End Class
