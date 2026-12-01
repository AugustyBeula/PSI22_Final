Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Partial Class Reports_RP_Challan57
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim DS_AdhocStockOut As New DS_StockOutBranch
    Dim strParam As String = ""
    Dim strSQL As String
    Dim strSQL1 As String
    Dim intAdhocStockOutID As Integer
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
                intAdhocStockOutID = Request.QueryString("ID")
            Else
                intAdhocStockOutID = 0
            End If

            If Request.QueryString("SQL") = "SOB" Then
                strParam = dbac.fn_concat("StockOutBID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intAdhocStockOutID, 0)
                strSQL = "RP_10425_S_StockOutChallan57"
                strSQL1 = "RP_10426_S_StockOutChapterNo"
            ElseIf Request.QueryString("SQL") = "ASOB" Then
                strParam = dbac.fn_concat("AdhocStockOutID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intAdhocStockOutID, 0)
                strSQL = "RP_10403_S_AdhocStockOuts"
                'strSQL1 = "RP_10405_S_AdhocStockOutChapterNo"
            End If

            DS_AdhocStockOut.Clear()
            dbac.fn_ReportDataSet(strSQL, strParam, DS_AdhocStockOut, "DT_AdhocOut")
            'dbac.fn_ReportDataSet(strSQL1, strParam, DS_AdhocStockOut, "DT_STockChapterNo")
            
            Dim strChapterNo As String = ""

            'For Each dr As Data.DataRow In DS_AdhocStockOut.Tables("DT_STockChapterNo").Rows
            '    If Not IsDBNull(dr(0)) Then
            '        If strChapterNo = "" Then
            '            strChapterNo = dr(0)
            '        Else
            '            strChapterNo = strChapterNo + "," + dr(0)
            '        End If
            '    End If
            'Next
            Dim strReportFileName As String
            cryReportDocument = New ReportDocument
            strReportFileName = Server.MapPath("../Reports") & "\challan57.rpt"
            cryReportDocument.Load(strReportFileName)
            cryReportDocument.SetDataSource(DS_AdhocStockOut.Tables("DT_AdhocOut"))
            cryReportDocument.SetParameterValue("strChapterNo", strChapterNo)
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
            cryReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, False, "Adhoc Stock Out")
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
