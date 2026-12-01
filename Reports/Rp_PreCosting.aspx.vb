Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Partial Class Reports_Rp_PreCosting
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim DS_PreCosting As New DS_PreCosting
    Dim strParam As String = ""
    Dim strSQL As String
    Dim strSQL1 As String
    Dim intPreCostingId As Integer
    Dim cryReportDocument As ReportDocument
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            sb_LoadReport()
            dispPDF()
        Catch ex As Exception
            lblErr.Text = ex.Message
        End Try
    End Sub
    Public Sub sb_LoadReport()
        Try
            If Not Request.QueryString("ID") Is Nothing Then
                intPreCostingId = Request.QueryString("ID")
            Else
                intPreCostingId = 0
            End If

            'If Request.QueryString("SQL") = "SOB" Then
            strParam = dbac.fn_concat("PreCostingId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intPreCostingId, 0)
            strSQL = "Rp_S_PrecostingPrint"
            'End If
            DS_PreCosting.Clear()
            dbac.fn_ReportDataSet(strSQL, strParam, DS_PreCosting, "PreCosting")
            Dim strReportFileName As String
            cryReportDocument = New ReportDocument
            strReportFileName = Server.MapPath("../Reports") & "\PreCosting.rpt"
            cryReportDocument.Load(strReportFileName)
            cryReportDocument.SetDataSource(DS_PreCosting.Tables("PreCosting"))
            cryReportDocument.SetParameterValue("rpDateTime", dbac.fn_LocalDtTime(Session("offset")))
            crvAdhocOut.ReportSource = cryReportDocument
            crvAdhocOut.DataBind()
        Catch ex As Exception
            lblErr.Text = ex.Message
        End Try
    End Sub
    Public Sub dispPDF()
        Try
            Response.Buffer = False
            Response.ClearContent()
            Response.ClearHeaders()
            cryReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, "Pre Costing")
        Catch ex As Exception
            lblErr.Text = ex.Message
        End Try
    End Sub

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Try
            crvAdhocOut.Dispose()
            GC.Collect()
        Catch ex As Exception
            lblErr.Text = ex.Message
        End Try
    End Sub
End Class
