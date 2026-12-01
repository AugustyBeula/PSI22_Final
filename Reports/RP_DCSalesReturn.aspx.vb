Imports System.Data.SqlClient
Imports System.Data
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Partial Class Reports_RP_DCSalesReturn
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim strSQLSR As String
    Dim strdatime As String
    Dim dsSR As New DSDCSalesReturn
    Dim intDCSalesReturnID As Integer
    Dim strCompAddress As String = ""
    Dim strPhone As String = ""
    Dim strFax As String = ""
    Dim strEmail As String = ""
    Dim strTIN As String = ""
    Dim strCST As String = ""
    Dim strPhone1 As String = ""
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()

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
            intDCSalesReturnID = Request.QueryString("DCSaleReturnID")
            strSQLSR = "RP_00054_S_DCSalesReturn"
            strparam = dbac.fn_concat("DCSaleReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intDCSalesReturnID, 1)
            strparam &= dbac.fn_concat("Finyear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("Finyear"), 0)
            Dim dsSR As New System.Data.DataSet
            Dim ReportFileName As String
            dsSR.Clear()
            dbac.fn_ReportDataSet(strSQLSR, strparam, dsSR, "DCSalesReturn")
            ReportFileName = Server.MapPath(".") & "\DCSalesReturn.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(dsSR)
            dblAmt = dsSR.Tables("DCSalesReturn").Rows(0)("TotalAmount")
            Try
                strAmt = dbac.gWords(dblAmt)
            Catch ex As Exception
                strAmt = ""
            End Try
            strAmt = "Rupees   :" & " " & strAmt
            If Not dsSR Is Nothing Then
                If dsSR.Tables("DCSalesReturn").Rows.Count > 0 Then
                    If Not IsDBNull(dsSR.Tables("DCSalesReturn").Rows(0)("CAddress1")) Then strCompAddress = dsSR.Tables("DCSalesReturn").Rows(0)("CAddress1")
                    If Not IsDBNull(dsSR.Tables("DCSalesReturn").Rows(0)("CAddress2")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & dsSR.Tables("DCSalesReturn").Rows(0)("CAddress2")
                    End If
                    If Not IsDBNull(dsSR.Tables("DCSalesReturn").Rows(0)("CCity")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & dsSR.Tables("DCSalesReturn").Rows(0)("CCity")
                    End If
                    If Not IsDBNull(dsSR.Tables("DCSalesReturn").Rows(0)("CPincode")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & " - "
                        strCompAddress = strCompAddress & dsSR.Tables("DCSalesReturn").Rows(0)("CPincode")
                    End If

                    If Not IsDBNull(dsSR.Tables("DCSalesReturn").Rows(0)("CPhone1")) Then strPhone = dsSR.Tables("DCSalesReturn").Rows(0)("CPhone1")
                    If Not IsDBNull(dsSR.Tables("DCSalesReturn").Rows(0)("CFax")) Then strFax = dsSR.Tables("DCSalesReturn").Rows(0)("CFax")
                    If Not IsDBNull(dsSR.Tables("DCSalesReturn").Rows(0)("CTIN")) Then strTIN = dsSR.Tables("DCSalesReturn").Rows(0)("CTIN")
                    If Not IsDBNull(dsSR.Tables("DCSalesReturn").Rows(0)("CCST")) Then strCST = dsSR.Tables("DCSalesReturn").Rows(0)("CCST")
                End If
            End If
            crReportDocument.SetParameterValue("AmtInword", strAmt)
            crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("RepDateTime", strdatime)
            crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
            crReportDocument.SetParameterValue("rpCompPhone", strPhone)
            crReportDocument.SetParameterValue("rpCompPhone1", strPhone1)
            crReportDocument.SetParameterValue("rpCompFax", strFax)
            crReportDocument.SetParameterValue("rpCompTIN", strTIN)
            crReportDocument.SetParameterValue("rpCompCST", strCST)
            crReportDocument.SetParameterValue("rpExecName", IIf(Session("empname") = Nothing, "", Session("empname")))
            crReportDocument.SetParameterValue("rpDateTime", IIf(Session("offset") = Nothing, "", dbac.fn_LocalDtTime(Session("offset"))))
            crvDCSalesReturn.ReportSource = crReportDocument
            crvDCSalesReturn.DataBind()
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
            crReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, "DC Sales Return")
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
