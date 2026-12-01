Imports System.Data.SqlClient
Imports System.Data
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Partial Class Reports_RP_SalesDelivery
    Inherits System.Web.UI.Page
    Dim Dspo As New DSSalesDelivery
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim strSQL As String
    Dim strdatime As String
    Dim intSalesDeliveryId As Integer
    Dim strCompAddress As String = ""
    Dim strPhone As String = ""
    Dim strFax As String = ""
    Dim strEmail As String = ""
    Dim strTIN As String = ""
    Dim strCST As String = ""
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
            intSalesDeliveryId = Request.QueryString("DCSaleID")

            strSQL = "RP_00042_S_SalesDelivery"
          
            strparam = dbac.fn_concat("@DCSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intSalesDeliveryId, 0)
            Dim ds As New System.Data.DataSet
            Dim ReportFileName As String
            'Dspo.Clear()

            dbac.fn_ReportDataSet(strSQL, strparam, Dspo, "SalesDelivery")
            If Dspo.Tables("SalesDelivery").Rows(0)("GSTFlag") = 1 Then
                ReportFileName = Server.MapPath(".") & "\SalesDeliveryGSTNewPrint.rpt"
            Else
                ReportFileName = Server.MapPath(".") & "\SalesDelivery.rpt"
            End If

            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(Dspo)
            dblAmt = Dspo.Tables("SalesDelivery").Rows(0)("TotalAmount")
            Try
                strAmt = dbac.gWords(dblAmt)
            Catch exx As Exception
                strAmt = ""
            End Try
            strAmt = "Rupees   :" & " " & strAmt
            If Not Dspo Is Nothing Then
                If Dspo.Tables("SalesDelivery").Rows.Count > 0 Then
                    If Not IsDBNull(Dspo.Tables("SalesDelivery").Rows(0)("CAddress1")) Then
                        strCompAddress = Dspo.Tables("SalesDelivery").Rows(0)("CAddress1")
                        If Not IsDBNull(Dspo.Tables("SalesDelivery").Rows(0)("CAddress2")) Then
                            If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                            strCompAddress = strCompAddress & Dspo.Tables("SalesDelivery").Rows(0)("CAddress2")
                        End If
                        If Not IsDBNull(Dspo.Tables("SalesDelivery").Rows(0)("CCity")) Then
                            If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                            strCompAddress = strCompAddress & Dspo.Tables("SalesDelivery").Rows(0)("CCity")
                        End If
                        If Not IsDBNull(Dspo.Tables("SalesDelivery").Rows(0)("CPincode")) Then
                            If strCompAddress > "" Then strCompAddress = strCompAddress & " - "
                            strCompAddress = strCompAddress & Dspo.Tables("SalesDelivery").Rows(0)("CPincode")
                        End If

                        If Not IsDBNull(Dspo.Tables("SalesDelivery").Rows(0)("CPhone1")) Then strPhone = Dspo.Tables("SalesDelivery").Rows(0)("CPhone1")
                        If Not IsDBNull(Dspo.Tables("SalesDelivery").Rows(0)("CFax")) Then strFax = Dspo.Tables("SalesDelivery").Rows(0)("CFax")

                        If Not IsDBNull(Dspo.Tables("SalesDelivery").Rows(0)("CTIN")) Then strTIN = Dspo.Tables("SalesDelivery").Rows(0)("CTIN")
                        If Not IsDBNull(Dspo.Tables("SalesDelivery").Rows(0)("CCST")) Then strCST = Dspo.Tables("SalesDelivery").Rows(0)("CCST")
                    End If
                End If
            End If

            crReportDocument.SetParameterValue("AmtInword", strAmt)
            crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("RepDateTime", strdatime)
            crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
            crReportDocument.SetParameterValue("rpCompPhone", strPhone)
            crReportDocument.SetParameterValue("rpCompFax", strFax)
            crReportDocument.SetParameterValue("rpCompTIN", strTIN)
            crReportDocument.SetParameterValue("rpCompCST", strCST)
            crReportDocument.SetParameterValue("rpExecName", IIf(Session("empname") = Nothing, "", Session("empname")))
            crReportDocument.SetParameterValue("rpDateTime", dbac.fn_LocalDtTime(Session("offset")))

            crvSalesDelivery.ReportSource = crReportDocument
            crvSalesDelivery.DataBind()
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
            crReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, "Sales Delivery")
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