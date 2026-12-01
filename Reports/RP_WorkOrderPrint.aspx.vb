Imports System.Data.SqlClient
Imports System.Data
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.Configuration
Imports System.Net.Mail
Imports System.Net
Partial Class Reports_RP_WorkOrderPrint
    Inherits System.Web.UI.Page
    Dim DsWO As New DSWorkOrder
    Dim dbac As New DBAccess.DBAccess
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()
    Dim strparam As String
    Dim strSQL As String
    Dim strdatime As String
    Dim intWorkOrderID As Integer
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

            intWorkOrderID = Request.QueryString("ID")
            strSQL = "RP_S_WorkOrder"
            strparam = dbac.fn_concat("@WorkOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intWorkOrderID, 0)
            Dim ds As New System.Data.DataSet
            Dim ReportFileName As String
            DsWO.Clear()
            dbac.fn_ReportDataSet(strSQL, strparam, DsWO, "WorkOrder")
            ReportFileName = Server.MapPath(".") & "\WorkOrder.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(DsWO)
            'dblAmt = DsFG.Tables("FinishedGoodsReceipt").Rows(0)("TotalAmount")
            'Try
            '    strAmt = dbac.gWords(Math.Round(dblAmt, 2))
            'Catch exx As Exception
            '    strAmt = ""
            'End Try
            'strAmt = "Rupees   :" & " " & strAmt
            If Not DsWO Is Nothing Then
                If DsWO.Tables("WorkOrder").Rows.Count > 0 Then
                    If Not IsDBNull(DsWO.Tables("WorkOrder").Rows(0)("CAddress1")) Then
                        strCompAddress = DsWO.Tables("WorkOrder").Rows(0)("CAddress1")
                        If Not IsDBNull(DsWO.Tables("WorkOrder").Rows(0)("CAddress2")) Then
                            If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                            strCompAddress = strCompAddress & DsWO.Tables("WorkOrder").Rows(0)("CAddress2")
                        End If
                        If Not IsDBNull(DsWO.Tables("WorkOrder").Rows(0)("CCity")) Then
                            If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                            strCompAddress = strCompAddress & DsWO.Tables("WorkOrder").Rows(0)("CCity")
                        End If
                        If Not IsDBNull(DsWO.Tables("WorkOrder").Rows(0)("CPincode")) Then
                            If strCompAddress > "" Then strCompAddress = strCompAddress & " - "
                            strCompAddress = strCompAddress & DsWO.Tables("WorkOrder").Rows(0)("CPincode")
                        End If

                        If Not IsDBNull(DsWO.Tables("WorkOrder").Rows(0)("CPhone1")) Then strPhone = DsWO.Tables("WorkOrder").Rows(0)("CPhone1")
                        If Not IsDBNull(DsWO.Tables("WorkOrder").Rows(0)("CFax")) Then strFax = DsWO.Tables("WorkOrder").Rows(0)("CFax")

                        If Not IsDBNull(DsWO.Tables("WorkOrder").Rows(0)("CTIN")) Then strTIN = DsWO.Tables("WorkOrder").Rows(0)("CTIN")
                        If Not IsDBNull(DsWO.Tables("WorkOrder").Rows(0)("CCST")) Then strCST = DsWO.Tables("WorkOrder").Rows(0)("CCST")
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
            crvWorkOrder.ReportSource = crReportDocument
            crvWorkOrder.DataBind()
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
            crReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, "Work Order")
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
