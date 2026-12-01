Imports System.Data
Imports System.Data.SqlClient
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared

Partial Class Reports_RP_SalesInvoicePrePrint
    Inherits System.Web.UI.Page
    Dim crReportDocument As New ReportDocument()
    Dim ds As New System.Data.DataSet
    Dim dsSalesInvoicePrePrint As New DSSalesInvoicePrePrint
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim alstrSQL As String
    Dim alstrSQLMaster As String
    Dim strdatime As String
    Dim ReportFileName As String
    Dim strCurdate As String
    Dim strfinyear As String
    Dim intInvID As Integer
    Dim intPrintflag As Integer
    Dim strSQLSalInv As String
    Dim strSQLSalOthers As String
    Dim strparamOthers As String
    Dim dblAmt As Double
    Dim strAmt As String
    Dim strSQLSalTax As String
    Dim strNo As String = ""
    Dim GSTFlag As Integer

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            strdatime = dbac.fn_LocalDt(Session("offset"))
            strfinyear = Session("Finyear")

            sb_LoadReport()
            dispPDF()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub sb_LoadReport()

        Try


            Dim strJobNo As String = ""
            Dim strJobNoYear As String = ""
            Dim inti As Integer
            intInvID = Request.QueryString("id")
            intPrintflag = Request.QueryString("PrintFlag")
            GSTFlag = Request.QueryString("GST")
            If GSTFlag = 1 Then
                strSQLSalInv = "RP_10529_S_SalesInvoicePrePrintGST"
                If CInt(Session("BranchID")) = 10 Then
                    ReportFileName = Server.MapPath(".") & "\SalesInvoicePrePrint_BranchGST.rpt"
                Else
                    ReportFileName = Server.MapPath(".") & "\SalesInvoicePrePrintGSTLabour.rpt"
                End If
            Else
                strSQLSalInv = "RP_00136_S_SalesInvoicePrePrint"
                If CInt(Session("BranchID")) = 10 Then
                    ReportFileName = Server.MapPath(".") & "\SalesInvoicePrePrint_Branch.rpt"
                Else
                    ReportFileName = Server.MapPath(".") & "\SalesInvoicePrePrint.rpt"
                End If
            End If


            strSQLSalOthers = "RP_00137_S_SInvPrePrintOthers"
            strSQLSalTax = "RP_00138_S_SInvPrePrintTax"
            strparam = dbac.fn_concat("InvId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intInvID, 1)
            strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strfinyear, 1)
            strparam &= dbac.fn_concat("PrintFlag", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intPrintflag, 0)

            strparamOthers = dbac.fn_concat("InvId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intInvID, 0)
            dsSalesInvoicePrePrint.Clear()
            dbac.fn_ReportDataSet(strSQLSalInv, strparam, dsSalesInvoicePrePrint, "SalesInvoicePrePrint")
            dbac.fn_ReportDataSet(strSQLSalOthers, strparamOthers, dsSalesInvoicePrePrint, "SInvPrePrintOthers")
            dbac.fn_ReportDataSet(strSQLSalTax, strparamOthers, dsSalesInvoicePrePrint, "SInvPrePrintTax")
            If Not dsSalesInvoicePrePrint Is Nothing Then
                Dim dt As New DataTable
                With dsSalesInvoicePrePrint.Tables(3).DefaultView
                    .Sort = "JobNo"
                    If .Count > 0 Then
                        For inti = 0 To .Count - 1
                            If Not IsDBNull(.Item(inti)("JNoYear")) Then
                                If strJobNo <> .Item(inti)("JNoYear") Then
                                    strJobNo = .Item(inti)("JNoYear")
                                    strJobNoYear &= .Item(inti)("JNoYear") & ","
                                End If
                            End If
                        Next
                    End If
                End With
                If Not IsDBNull(dsSalesInvoicePrePrint.Tables("SalesInvoicePrePrint").Rows(0)("InvNo")) Then strNo = dsSalesInvoicePrePrint.Tables("SalesInvoicePrePrint").Rows(0)("InvNo")
            End If
            If strJobNoYear <> "" Then
                strJobNoYear = "Job Nos : " & Left(strJobNoYear, strJobNoYear.Length - 1)
            End If
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(dsSalesInvoicePrePrint.Tables("SalesInvoicePrePrint"))
            crReportDocument.Subreports("InvoiceOthers").SetDataSource(dsSalesInvoicePrePrint.Tables("SInvPrePrintOthers"))
            crReportDocument.Subreports("InvoiceTax").SetDataSource(dsSalesInvoicePrePrint.Tables("SInvPrePrintTax"))
            'If GSTFlag = 1 Then
            '    crReportDocument.Subreports("InvoiceCGST").SetDataSource(dsSalesInvoicePrePrint.Tables("SInvPrePrintTax"))
            'End If


            dblAmt = dsSalesInvoicePrePrint.Tables("SalesInvoicePrePrint").Rows(0)("GrandTotalAmount")
            Try
                strAmt = dbac.gWords(Math.Ceiling(dblAmt))
            Catch exx As Exception
                strAmt = ""
            End Try

            crReportDocument.SetParameterValue("AmtInword", strAmt)
            crReportDocument.SetParameterValue("JobNo", strJobNoYear)
            Me.crvSalesInvoicePrePrint.ReportSource = crReportDocument
            crvSalesInvoicePrePrint.DataBind()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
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
        Dim fileName As String = "Invoice_" & Session("branchnm") & "_" & Session("FinYear") & "-" & Session("FinYear") + 1 & "_" & strNo
        Try

            crReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, fileName)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub
End Class


