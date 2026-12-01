Imports System.Data.SqlClient
Imports System.Data
Imports System.io
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Partial Class Reports_RP_GeneralInward
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim strSQLGenIN As String
    Dim strdatime As String
    Dim intGenInwID As Integer
    Dim DSGenIN As New DSGeneralInward
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()
    Dim ReportFileName As String
    Dim strfinyear As String
    Dim GstrParam As String
    Dim strCompAddress As String = ""
    Dim strPhone As String = ""
    Dim strFax As String = ""
    Dim strEmail As String = ""
    Dim strTIN As String = ""
    Dim strCST As String = ""
    Dim ds As New DataSet


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            strdatime = dbac.fn_LocalDt(Session("offset"))
            strfinyear = Session("Finyear")
            GstrParam = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("CompanyID"), 0)
            ds = dbac.fn_sp_DataSet("SP_00001_s_Company", GstrParam)
            sb_LoadReport()
            dispPDF()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub sb_LoadReport()

        Try
           
            intGenInwID = Request.QueryString("id")
            strSQLGenIN = "RP_00116_S_GenIn"
            strparam = dbac.fn_concat("GenInID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intGenInwID, 1)
            strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strfinyear, 0)
            DSGenIN.Clear()
            dbac.fn_ReportDataSet(strSQLGenIN, strparam, DSGenIN, "GeneralInward")
            If Not DSGenIN Is Nothing Then
                If DSGenIN.Tables("GeneralInward").Rows.Count > 0 Then
                    If Not IsDBNull(DSGenIN.Tables("GeneralInward").Rows(0)("CAdd1")) Then strCompAddress = DSGenIN.Tables("GeneralInward").Rows(0)("CAdd1")
                    If Not IsDBNull(DSGenIN.Tables("GeneralInward").Rows(0)("CAdd2")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & DSGenIN.Tables("GeneralInward").Rows(0)("CAdd2")
                    End If
                    If Not IsDBNull(DSGenIN.Tables("GeneralInward").Rows(0)("CCity")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & DSGenIN.Tables("GeneralInward").Rows(0)("CCity")
                    End If
                    If Not IsDBNull(DSGenIN.Tables("GeneralInward").Rows(0)("CPincode")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & " - "
                        strCompAddress = strCompAddress & DSGenIN.Tables("GeneralInward").Rows(0)("CPincode")
                    End If

                    If Not IsDBNull(DSGenIN.Tables("GeneralInward").Rows(0)("CPhone1")) Then strPhone = DSGenIN.Tables("GeneralInward").Rows(0)("CPhone1")
                    If Not IsDBNull(DSGenIN.Tables("GeneralInward").Rows(0)("CFax")) Then strFax = DSGenIN.Tables("GeneralInward").Rows(0)("CFax")

                    If Not IsDBNull(DSGenIN.Tables("GeneralInward").Rows(0)("CTIN")) Then strTIN = DSGenIN.Tables("GeneralInward").Rows(0)("CTIN")
                    If Not IsDBNull(DSGenIN.Tables("GeneralInward").Rows(0)("CCST")) Then strCST = DSGenIN.Tables("GeneralInward").Rows(0)("CCST")
                End If
            End If
            ReportFileName = Server.MapPath(".") & "\GeneralInward.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(DSGenIN.Tables("GeneralInward"))
            crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
            crReportDocument.SetParameterValue("rpCompPhone", strPhone)
            crReportDocument.SetParameterValue("rpCompFax", strFax)

            crReportDocument.SetParameterValue("rpCompTIN", strTIN)
            crReportDocument.SetParameterValue("rpCompCST", strCST)
            crReportDocument.SetParameterValue("rpExecName", IIf(Session("empname") = Nothing, "", Session("empname")))
            crReportDocument.SetParameterValue("rpDateTime", dbac.fn_LocalDtTime(Session("offset")))
            crvGenInWard.ReportSource = crReportDocument
            crvGenInWard.DataBind()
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
            crReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, "General Inward")
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub

End Class
