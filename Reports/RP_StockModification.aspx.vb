Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Partial Class Reports_RP_StockModification
    Inherits System.Web.UI.Page

    Dim dbac As New DBAccess.DBAccess
    Dim DS_StockModification As New DS_StockModification
    Dim strParam As String
    Dim strSQL As String
    Dim intStockModificationID As Integer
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
                intStockModificationID = Request.QueryString("ID")
            Else
                intStockModificationID = 0
            End If
            strParam = dbac.fn_concat("StockModificationID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intStockModificationID, 0)
            DS_StockModification.Clear()
            strSQL = "RP_00203_S_StockModification"
            dbac.fn_ReportDataSet(strSQL, strParam, DS_StockModification, "DT_StockModification")
            Dim strReportFileName As String
            cryReportDocument = New ReportDocument
            strReportFileName = Server.MapPath("../Reports") & "\RptStockModification.rpt"
            cryReportDocument.Load(strReportFileName)
          
            cryReportDocument.SetDataSource(DS_StockModification.Tables("DT_StockModification"))
            cryReportDocument.SetParameterValue("rpDateTime", IIf(Session("offset") = Nothing, "", dbac.fn_LocalDtTime(Session("offset"))))
            If Session("companynm") = Nothing Then
                cryReportDocument.SetParameterValue("CompName", "")
            Else
                cryReportDocument.SetParameterValue("CompName", Session("Companynm"))
            End If
            crvStockModification.ReportSource = cryReportDocument
            crvStockModification.DataBind()
        Catch ex As Exception
            lblErr.Text = ex.Message
        End Try
    End Sub
    Public Sub dispPDF()
        Response.Buffer = False
        Response.ClearContent()
        Response.ClearHeaders()
        Try
            cryReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, "Stock Modification")
        Catch ex As Exception
            lblErr.Text = ex.Message
        End Try
    End Sub
    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Try
            crvStockModification.Dispose()
            GC.Collect()
        Catch ex As Exception
            lblErr.Text = ex.Message
        End Try
    End Sub
End Class
