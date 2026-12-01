Imports System.Data.SqlClient
Imports System.Data
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared

Partial Class Reports_RP_SalesOrder
    Inherits System.Web.UI.Page
    Dim DsSo As New DSSalesOrder
    Dim DSSOTax As New DSSalesOrderTax
    Dim DSSOOth As New DSSalesOrdersOther
    Dim dsSOOthTax As New DSSalesOrderOtherChargeTax
    Dim dbac As New DBAccess.DBAccess
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()
    Dim strparam As String
    Dim strSQL As String
    Dim strdatime As String
    Dim intSalesOrderID As Integer
    Dim strCompAddress As String = ""
    Dim strPhone As String = ""
    Dim strFax As String = ""
    Dim strEmail As String = ""
    Dim strTIN As String = ""
    Dim strCST As String = ""
    Dim strState As String = ""
    Dim strSQLSOTax As String = ""
    Dim strSQLSOOthers As String = ""
    Dim strSQLSOOthersTax As String = ""
    Dim strparamOthers As String = ""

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
            intSalesOrderID = Request.QueryString("SaleOrderID")
            Dim intGST As Integer
            intGST = Request.QueryString("isGST")

            strSQL = "RP_00039_SalesOrders"
            strSQLSOTax = "USP_50124_S_SalesOrderTax"
            strSQLSOOthers = "USP_50125_S_SalesOrderOther"
            strSQLSOOthersTax = "USP_50126_S_SaleOrderTaxableOC"
            strparam = dbac.fn_concat("@SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intSalesOrderID, 1)
            strparam &= dbac.fn_concat("@FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 0)
            strparamOthers = dbac.fn_concat("@SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intSalesOrderID, 0)
            Dim ds As New System.Data.DataSet
            Dim ReportFileName As String
            DsSo.Clear()
            dbac.fn_ReportDataSet(strSQL, strparam, DsSo, "SalesOrders")
            dbac.fn_ReportDataSet(strSQLSOTax, strparamOthers, DSSOTax, "SalesOrderTax")
            dbac.fn_ReportDataSet(strSQLSOOthers, strparamOthers, DSSOOth, "SalesOrdersOthers")
            dbac.fn_ReportDataSet(strSQLSOOthersTax, strparamOthers, dsSOOthTax, "SalesOrderOtherTax")

            If Request.QueryString("PrintFlag") = 1 Then
                If intGST = 1 Then
                    ReportFileName = Server.MapPath(".") & "\SalesOrderGST.rpt"
                Else
                    ReportFileName = Server.MapPath(".") & "\SalesOrder.rpt"
                End If
            ElseIf Request.QueryString("PrintFlag") = 2 Then
                    ReportFileName = Server.MapPath(".") & "\SalesOrderPrintnew.rpt"
            End If

            ' ReportFileName = Server.MapPath(".") & "\SalesOrder.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(DsSo)
            dblAmt = DsSo.Tables("SalesOrders").Rows(0)("GrandTotalAmount")
            Try
                strAmt = dbac.gWords(Math.Round(dblAmt, 2))
            Catch exx As Exception
                strAmt = ""
            End Try
            strAmt = "Rupees              : " & strAmt
            If Not DsSo Is Nothing Then
                If DsSo.Tables("SalesOrders").Rows.Count > 0 Then
                    If Not IsDBNull(DsSo.Tables("SalesOrders").Rows(0)("CAddress1")) Then
                        strCompAddress = DsSo.Tables("SalesOrders").Rows(0)("CAddress1")
                        If Not IsDBNull(DsSo.Tables("SalesOrders").Rows(0)("CAddress2")) Then
                            If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                            strCompAddress = strCompAddress & DsSo.Tables("SalesOrders").Rows(0)("CAddress2")
                        End If
                        If Not IsDBNull(DsSo.Tables("SalesOrders").Rows(0)("CCity")) Then
                            If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                            strCompAddress = strCompAddress & DsSo.Tables("SalesOrders").Rows(0)("CCity")
                        End If
                        If Not IsDBNull(DsSo.Tables("SalesOrders").Rows(0)("CPincode")) Then
                            If strCompAddress > "" Then strCompAddress = strCompAddress & " - "
                            strCompAddress = strCompAddress & DsSo.Tables("SalesOrders").Rows(0)("CPincode")
                        End If

                        If Not IsDBNull(DsSo.Tables("SalesOrders").Rows(0)("CPhone1")) Then strPhone = DsSo.Tables("SalesOrders").Rows(0)("CPhone1")
                        If Not IsDBNull(DsSo.Tables("SalesOrders").Rows(0)("CFax")) Then strFax = DsSo.Tables("SalesOrders").Rows(0)("CFax")

                        If Not IsDBNull(DsSo.Tables("SalesOrders").Rows(0)("CTIN")) Then strTIN = DsSo.Tables("SalesOrders").Rows(0)("CTIN")
                        If Not IsDBNull(DsSo.Tables("SalesOrders").Rows(0)("CCST")) Then strCST = DsSo.Tables("SalesOrders").Rows(0)("CCST")
                        If Not IsDBNull(DsSo.Tables("SalesOrders").Rows(0)("StateName")) Then strState = DsSo.Tables("SalesOrders").Rows(0)("StateName")
                    End If
                End If
            End If

            crReportDocument.Subreports("SupSODetails").SetDataSource(DsSo)
            Dim TaxOtherAmount As Double = 0
            If intGST = 1 And Request.QueryString("PrintFlag") = 1 Then
                crReportDocument.Subreports("SalesOrderTaxableOtherCharge").SetDataSource(dsSOOthTax.Tables("SalesOrderOtherTax"))
                crReportDocument.Subreports("SalesOrderTaxGST").SetDataSource(DSSOTax.Tables("SalesOrderTax"))
                crReportDocument.Subreports("SalesOrderOther").SetDataSource(DSSOOth.Tables("SalesOrdersOthers"))

                If dsSOOthTax.Tables("SalesOrderOtherTax").Rows.Count > 0 Then
                    For i As Integer = 0 To dsSOOthTax.Tables("SalesOrderOtherTax").Rows.Count - 1
                        TaxOtherAmount = TaxOtherAmount + dsSOOthTax.Tables("SalesOrderOtherTax").Rows(i)("Amount")
                    Next
                End If
            End If

            crReportDocument.SetParameterValue("AmtInword", strAmt)
            If intGST = 1 And Request.QueryString("PrintFlag") = 1 Then
                crReportDocument.SetParameterValue("TaxOtherAmount", TaxOtherAmount)
            End If
            crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("RepDateTime", strdatime)
            crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
            crReportDocument.SetParameterValue("rpCompPhone", strPhone)
            crReportDocument.SetParameterValue("rpCompFax", strFax)
            crReportDocument.SetParameterValue("rpCompTIN", strTIN)
            crReportDocument.SetParameterValue("rpCompCST", strCST)
            crReportDocument.SetParameterValue("rpCompState", strState)
            crReportDocument.SetParameterValue("rpExecName", IIf(Session("empname") = Nothing, "", Session("empname")))
            crReportDocument.SetParameterValue("rpDateTime", IIf(Session("offset") = Nothing, "", dbac.fn_LocalDtTime(Session("offset"))))

            crvSalesOrder.ReportSource = crReportDocument
            crvSalesOrder.DataBind()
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
            crReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, "Sale Order")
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
