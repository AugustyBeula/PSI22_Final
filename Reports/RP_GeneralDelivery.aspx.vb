Imports System.Data.SqlClient
Imports System.Data
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared

Partial Class Reports_RP_GeneralDelivery
    Inherits System.Web.UI.Page

    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim strSQLGenOut As String
    Dim strdatime As String
    Dim intGenOutID As Integer
    Dim DSGenOut As New DSGeneralInward
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()
    Dim ReportFileName As String
    Dim strfinyear As String
    Dim strCompAddress As String = ""
    Dim strPhone As String = ""
    Dim strFax As String = ""
    Dim strEmail As String = ""
    Dim strTIN As String = ""
    Dim strCST As String = ""
    Dim ds As New DataSet
    Dim GstrParam As String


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
            
            intGenOutID = Request.QueryString("id")
            strSQLGenOut = "RP_00117_S_GenOut"
            strparam = dbac.fn_concat("GenInID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intGenOutID, 1)
            strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strfinyear, 0)
            DSGenOut.Clear()
            dbac.fn_ReportDataSet(strSQLGenOut, strparam, DSGenOut, "GeneralDelivery")
            If Not DSGenOut Is Nothing Then
                If DSGenOut.Tables("GeneralDelivery").Rows.Count > 0 Then
                    If Not IsDBNull(DSGenOut.Tables("GeneralDelivery").Rows(0)("CAdd1")) Then strCompAddress = DSGenOut.Tables("GeneralDelivery").Rows(0)("CAdd1")
                    If Not IsDBNull(DSGenOut.Tables("GeneralDelivery").Rows(0)("CAdd2")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & DSGenOut.Tables("GeneralDelivery").Rows(0)("CAdd2")
                    End If
                    If Not IsDBNull(DSGenOut.Tables("GeneralDelivery").Rows(0)("CCity")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & DSGenOut.Tables("GeneralDelivery").Rows(0)("CCity")
                    End If
                    If Not IsDBNull(DSGenOut.Tables("GeneralDelivery").Rows(0)("CPincode")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & " - "
                        strCompAddress = strCompAddress & DSGenOut.Tables("GeneralDelivery").Rows(0)("CPincode")
                    End If

                    If Not IsDBNull(DSGenOut.Tables("GeneralDelivery").Rows(0)("CPhone1")) Then strPhone = DSGenOut.Tables("GeneralDelivery").Rows(0)("CPhone1")
                    If Not IsDBNull(DSGenOut.Tables("GeneralDelivery").Rows(0)("CFax")) Then strFax = DSGenOut.Tables("GeneralDelivery").Rows(0)("CFax")
                    If Not IsDBNull(DSGenOut.Tables("GeneralDelivery").Rows(0)("CTIN")) Then strTIN = DSGenOut.Tables("GeneralDelivery").Rows(0)("CTIN")
                    If Not IsDBNull(DSGenOut.Tables("GeneralDelivery").Rows(0)("CCST")) Then strCST = DSGenOut.Tables("GeneralDelivery").Rows(0)("CCST")
                End If
            End If
            ReportFileName = Server.MapPath(".") & "\GeneralDelivery.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(DSGenOut.Tables("GeneralDelivery"))
            crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
            crReportDocument.SetParameterValue("rpCompPhone", strPhone)
            crReportDocument.SetParameterValue("rpCompFax", strFax)
            crReportDocument.SetParameterValue("rpCompTIN", strTIN)
            crReportDocument.SetParameterValue("rpCompCST", strCST)
            crReportDocument.SetParameterValue("rpExecName", IIf(Session("empname") = Nothing, "", Session("empname")))
            crReportDocument.SetParameterValue("rpDateTime", dbac.fn_LocalDtTime(Session("offset")))
            crvGenDelivery.ReportSource = crReportDocument
            crvGenDelivery.DataBind()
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
            crReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, "General Delivery")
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
