Imports System.Data.SqlClient
Imports System.Data
Imports System.io
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Partial Class Reports_RP_ReceiptVoucher
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim strSQL As String
    Dim strdatime As String
    Dim intRV As Integer
    Dim DSReceiptVoucher As New DSReceiptSalesVoucher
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
    Dim dblAmt As Double
    Dim strAmt As String
    Dim strSQLBranch As String
    Dim strSQLBill As String
    Dim strSQLJournal As String
    Dim strSQLCN As String
    Dim strPrepareby As String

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

            intRV = Request.QueryString("id")
            strSQL = "RP_00158_S_ReceiptVoucher"
            strSQLBranch = "RP_00167_S_ReceiptBranch"
            strSQLBill = "RP_00168_S_ReceiptBill"
            strSQLCN = "RP_10450_S_ReceiptVoucherCNote" '23-feb-2011-Selvakumar

            strparam = dbac.fn_concat("ReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intRV, 1)
            strparam &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("Finyear"), 1)
            strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
            DSReceiptVoucher.Clear()
            dbac.fn_ReportDataSet(strSQL, strparam, DSReceiptVoucher, "ReceiptVoucher")
            dbac.fn_ReportDataSet(strSQLBranch, strparam, DSReceiptVoucher, "ReceiptBranch")
            dbac.fn_ReportDataSet(strSQLBill, strparam, DSReceiptVoucher, "ReceiptBill")
            dbac.fn_ReportDataSet(strSQLCN, strparam, DSReceiptVoucher, "ReceiptCNote") '23-feb-2011-Selvakumar

            If Not DSReceiptVoucher Is Nothing Then
                If DSReceiptVoucher.Tables("ReceiptVoucher").Rows.Count > 0 Then
                    If Not IsDBNull(DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("Address1")) Then strCompAddress = DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("Address1")
                    If Not IsDBNull(DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("Address2")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("Address2")
                    End If
                    If Not IsDBNull(DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("City")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("City")
                    End If
                    If Not IsDBNull(DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("Pincode")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & " - "
                        strCompAddress = strCompAddress & DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("Pincode")
                    End If

                    If Not IsDBNull(DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("Phone1")) Then strPhone = DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("Phone1")
                    If Not IsDBNull(DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("Fax")) Then strFax = DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("Fax")

                    If Not IsDBNull(DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("TIN")) Then strTIN = DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("TIN")
                    If Not IsDBNull(DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("CST")) Then strCST = DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("CST")
                End If
            End If
            If Not IsDBNull(DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("Amount")) Then
                dblAmt = DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("Amount")
                Try
                    strAmt = dbac.gWords(Math.Round(dblAmt, 2))
                Catch exx As Exception
                    strAmt = ""
                End Try
            End If

            If Not IsDBNull(DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("PreParedby")) Then
                strPrepareby = DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("PreParedByName")
            Else
                strPrepareby = ""
            End If

            'If Not IsDBNull(DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("ReceiptType")) Then
            '    If DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("ReceiptType") = 3 Then
            '        ReportFileName = Server.MapPath(".") & "\JournalVoucher.rpt"
            '        crReportDocument.Load(ReportFileName)
            '        crReportDocument.SetDataSource(DSReceiptVoucher.Tables("ReceiptVoucher"))
            '        crReportDocument.Subreports("AgainstBill").SetDataSource(DSReceiptVoucher.Tables("ReceiptBill"))
            '        '23-feb-2011-Selvakumar

            '    ElseIf Not IsDBNull(DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("ReceiptType")) And Not IsDBNull(DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("AdjustmentTypeID")) Then
            '        If DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("ReceiptType") = 2 And DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("AdjustmentTypeID") = 1 Then
            '            ReportFileName = Server.MapPath(".") & "\AdjusmentVoucher.rpt"
            '            crReportDocument.Load(ReportFileName)
            '            crReportDocument.SetDataSource(DSReceiptVoucher.Tables("ReceiptCNote"))
            '            crReportDocument.Subreports("AgainstBill").SetDataSource(DSReceiptVoucher.Tables("ReceiptBill"))
            '            'crReportDocument.Subreports("OnBehalf").SetDataSource(DSReceiptVoucher.Tables("ReceiptBranch"))
            '        Else
            '            'ReportFileName = Server.MapPath(".") & "\ReceiptVoucher.rpt"
            '            ReportFileName = Server.MapPath(".") & "\JournalVoucher.rpt"
            '            crReportDocument.Load(ReportFileName)
            '            crReportDocument.SetDataSource(DSReceiptVoucher.Tables("ReceiptVoucher"))
            '            'crReportDocument.Subreports("OnBehalf").SetDataSource(DSReceiptVoucher.Tables("ReceiptBranch"))
            '            crReportDocument.Subreports("AgainstBill").SetDataSource(DSReceiptVoucher.Tables("ReceiptBill"))
            '        End If
            '    ElseIf DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("ReceiptType") = 1 Then
            '        ReportFileName = Server.MapPath(".") & "\ReceiptVoucher.rpt"
            '        crReportDocument.Load(ReportFileName)
            '        crReportDocument.SetDataSource(DSReceiptVoucher.Tables("ReceiptVoucher"))
            '        crReportDocument.Subreports("OnBehalf").SetDataSource(DSReceiptVoucher.Tables("ReceiptBranch"))
            '        crReportDocument.Subreports("AgainstBill").SetDataSource(DSReceiptVoucher.Tables("ReceiptBill"))

            '    End If
            'End If

            If Not IsDBNull(DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("ReceiptType")) Then
                If DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("ReceiptType") = 3 Then
                    ReportFileName = Server.MapPath(".") & "\JournalVoucher.rpt"
                    crReportDocument.Load(ReportFileName)
                    crReportDocument.SetDataSource(DSReceiptVoucher.Tables("ReceiptVoucher"))
                    crReportDocument.Subreports("AgainstBill").SetDataSource(DSReceiptVoucher.Tables("ReceiptBill"))

                ElseIf DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("ReceiptType") = 2 Then
                    ReportFileName = Server.MapPath(".") & "\AdjusmentVoucher.rpt"
                    crReportDocument.Load(ReportFileName)
                    crReportDocument.SetDataSource(DSReceiptVoucher.Tables("ReceiptCNote"))
                    crReportDocument.Subreports("AgainstBill").SetDataSource(DSReceiptVoucher.Tables("ReceiptBill"))
                Else
                    ReportFileName = Server.MapPath(".") & "\ReceiptVoucher.rpt"
                    crReportDocument.Load(ReportFileName)
                    crReportDocument.SetDataSource(DSReceiptVoucher.Tables("ReceiptVoucher"))
                    crReportDocument.Subreports("OnBehalf").SetDataSource(DSReceiptVoucher.Tables("ReceiptBranch"))
                    crReportDocument.Subreports("AgainstBill").SetDataSource(DSReceiptVoucher.Tables("ReceiptBill"))
                End If
            End If


            crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
            crReportDocument.SetParameterValue("rpCompPhone", strPhone)
            crReportDocument.SetParameterValue("rpCompFax", strFax)
            crReportDocument.SetParameterValue("rpCompTIN", strTIN)
            crReportDocument.SetParameterValue("rpCompCST", strCST)
            crReportDocument.SetParameterValue("Amount", strAmt)
            crReportDocument.SetParameterValue("PreparebyName", strPrepareby)
            '//23-feb-2011-Selvakumar
            If Not IsDBNull(DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("ReceiptType")) Then
                If DSReceiptVoucher.Tables("ReceiptVoucher").Rows(0)("ReceiptType") = 2 Then
                    Dim intcount As Integer
                    Dim dblDebitTot As Double = 0
                    Dim dblCreditTot As Double = 0
                    Dim strtitle As String = ""
                    If DSReceiptVoucher.Tables("ReceiptCNote").Rows.Count > 0 Then
                        For intcount = 0 To DSReceiptVoucher.Tables("ReceiptCNote").Rows.Count - 1
                            If DSReceiptVoucher.Tables("ReceiptCNote").Rows(intcount)("Amount") > 0 Then
                                dblDebitTot += DSReceiptVoucher.Tables("ReceiptCNote").Rows(intcount)("Amount")
                            End If
                            If DSReceiptVoucher.Tables("ReceiptCNote").Rows(intcount)("Amount") < 0 Then
                                dblCreditTot += Math.Abs(DSReceiptVoucher.Tables("ReceiptCNote").Rows(intcount)("Amount"))
                            End If
                        Next
                    End If
                    'intcount = 0
                    crReportDocument.SetParameterValue("rpDebitTot", dblDebitTot)
                    crReportDocument.SetParameterValue("rpCreditTot", dblCreditTot)
                End If
            End If
            '//23-feb-2011-Selvakumar
            crReportDocument.SetParameterValue("rpDateTime", dbac.fn_LocalDtTime(Session("offset")))
            ReceiptVoucher.ReportSource = crReportDocument
            ReceiptVoucher.DataBind()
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
            crReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, "ReceiptVoucher")
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub

End Class
