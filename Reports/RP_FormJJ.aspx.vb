Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Partial Class Reports_RP_FormJJ
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim DS_AdhocOutDelivery As New DS_StockOutDelivery
    Dim strParam As String
    Dim strSQL As String
    Dim intAdhocOutID As Integer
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
                intAdhocOutID = Request.QueryString("ID")
            Else
                intAdhocOutID = 0
            End If

            If Request.QueryString("SQL") = "SOB" Then
                strParam = dbac.fn_concat("StockOutBID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intAdhocOutID, 0)
                strSQL = "RP_10427_S_StockOutFormJJ"
            ElseIf Request.QueryString("SQL") = "ASOB" Then
                strParam = dbac.fn_concat("AdhocOutID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intAdhocOutID, 0)
                strSQL = "RP_00209_S_AdhocOutDelivery"
            ElseIf Request.QueryString("SQL") = "PRODISS" Then
                strParam = dbac.fn_concat("ProdIssId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intAdhocOutID, 0)
                strSQL = "RP_S_ProducIssFormJJ"
            End If
   
            DS_AdhocOutDelivery.Clear()
            dbac.fn_ReportDataSet(strSQL, strParam, DS_AdhocOutDelivery, "DT_AdhocOutDelivery")
            Dim strReportFileName As String
            cryReportDocument = New ReportDocument
            strReportFileName = Server.MapPath("../Reports") & "\formJJ.rpt"
            cryReportDocument.Load(strReportFileName)
            cryReportDocument.SetDataSource(DS_AdhocOutDelivery.Tables("DT_AdhocOutDelivery"))
            If Request.QueryString("SQL") = "PRODISS" Then
                cryReportDocument.SetParameterValue("ParamIss", 1)
            Else
                cryReportDocument.SetParameterValue("ParamIss", 2)

            End If

            crvAdhocOutDelivery.ReportSource = cryReportDocument
            crvAdhocOutDelivery.DataBind()
        Catch ex As Exception
            lblErr.Text = ex.Message
        End Try
    End Sub
    Public Sub dispPDF()
        Try
            Response.Buffer = False
            Response.ClearContent()
            Response.ClearHeaders()
            cryReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, False, "Adhoc Out Delivery Note")
        Catch ex As Exception
            lblErr.Text = ex.Message
        End Try
    End Sub

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Try
            crvAdhocOutDelivery.Dispose()
            GC.Collect()
        Catch ex As Exception
            lblErr.Text = ex.Message
        End Try
    End Sub
End Class
