Imports System.Data.SqlClient
Imports System.Data
Imports System.io
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Partial Class FA_Reports_RP_FA_JournalVoucher
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim strSQL As String
    Dim strdatime As String
    Dim intid As Integer
    Dim DSJV As New DSJournalVoucher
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

            intid = Request.QueryString("id")
            strSQL = "RP_FA_00026_JournalVoucher"
            strparam = dbac.fn_concat("FAVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intid, 1)
            strparam &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("Finyear"), 1)
            strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
            DSJV.Clear()
            dbac.fn_ReportDataSet(strSQL, strparam, DSJV, "JournalVoucher")
            If Not DSJV Is Nothing Then
                If DSJV.Tables("JournalVoucher").Rows.Count > 0 Then
                    If Not IsDBNull(DSJV.Tables("JournalVoucher").Rows(0)("Address1")) Then strCompAddress = DSJV.Tables("JournalVoucher").Rows(0)("Address1")
                    If Not IsDBNull(DSJV.Tables("JournalVoucher").Rows(0)("Address2")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & DSJV.Tables("JournalVoucher").Rows(0)("Address2")
                    End If
                    If Not IsDBNull(DSJV.Tables("JournalVoucher").Rows(0)("City")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & DSJV.Tables("JournalVoucher").Rows(0)("City")
                    End If
                    If Not IsDBNull(DSJV.Tables("JournalVoucher").Rows(0)("Pincode")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & " - "
                        strCompAddress = strCompAddress & DSJV.Tables("JournalVoucher").Rows(0)("Pincode")
                    End If

                    If Not IsDBNull(DSJV.Tables("JournalVoucher").Rows(0)("Phone1")) Then strPhone = DSJV.Tables("JournalVoucher").Rows(0)("Phone1")
                    If Not IsDBNull(DSJV.Tables("JournalVoucher").Rows(0)("Fax")) Then strFax = DSJV.Tables("JournalVoucher").Rows(0)("Fax")

                    If Not IsDBNull(DSJV.Tables("JournalVoucher").Rows(0)("TIN")) Then strTIN = DSJV.Tables("JournalVoucher").Rows(0)("TIN")
                    If Not IsDBNull(DSJV.Tables("JournalVoucher").Rows(0)("CST")) Then strCST = DSJV.Tables("JournalVoucher").Rows(0)("CST")
                End If

            End If
            If Not IsDBNull(DSJV.Tables("JournalVoucher").Rows(0)("Amount")) Then
                dblAmt = DSJV.Tables("JournalVoucher").Rows(0)("Amount")
                Try
                    strAmt = dbac.gWords(Math.Round(dblAmt, 2))
                Catch exx As Exception
                    strAmt = ""
                End Try
            End If
            Dim intcount As Integer
            Dim dblDebitTot As Double = 0
            Dim dblCreditTot As Double = 0
            Dim strtitle As String = ""
            Dim intType As Integer


            If Not DSJV Is Nothing Then
                If DSJV.Tables("JournalVoucher").Rows.Count > 0 Then
                    For intcount = 0 To DSJV.Tables("JournalVoucher").Rows.Count - 1
                        If DSJV.Tables("JournalVoucher").Rows(intcount)("Amount") > 0 Then
                            dblDebitTot += DSJV.Tables("JournalVoucher").Rows(intcount)("Amount")
                        End If
                        If DSJV.Tables("JournalVoucher").Rows(intcount)("Amount") < 0 Then
                            dblCreditTot += Math.Abs(DSJV.Tables("JournalVoucher").Rows(intcount)("Amount"))
                        End If
                    Next
                End If
            End If
            intcount = 0
            If Not DSJV Is Nothing Then
                If DSJV.Tables("JournalVoucher").Rows.Count > 0 Then
                    If DSJV.Tables("JournalVoucher").Rows(intcount)("Title") = "Contra" Then
                        intType = 1
                        If DSJV.Tables("JournalVoucher").Rows.Count > 2 Then
                            strtitle = "Contra Voucher"
                            intType = 0
                        ElseIf DSJV.Tables("JournalVoucher").Rows(intcount)("Basic_FA_LedgerTypeID") = 1 And DSJV.Tables("JournalVoucher").Rows(intcount + 1)("Basic_FA_LedgerTypeID") = 1 Then
                            strtitle = "Cash Transfer"
                            intType = 0
                        ElseIf DSJV.Tables("JournalVoucher").Rows(intcount)("Basic_FA_LedgerTypeID") = 2 And DSJV.Tables("JournalVoucher").Rows(intcount + 1)("Basic_FA_LedgerTypeID") = 2 Then
                            strtitle = "Bank Transfer"
                            intType = 0
                        ElseIf DSJV.Tables("JournalVoucher").Rows(intcount)("Basic_FA_LedgerTypeID") = 1 And DSJV.Tables("JournalVoucher").Rows(intcount)("Amount") < 0 Then
                            strtitle = "Cash Deposit"
                        ElseIf DSJV.Tables("JournalVoucher").Rows(intcount + 1)("Basic_FA_LedgerTypeID") = 1 And DSJV.Tables("JournalVoucher").Rows(intcount + 1)("Amount") < 0 Then
                            strtitle = "Cash Deposit"
                        ElseIf DSJV.Tables("JournalVoucher").Rows(intcount)("Basic_FA_LedgerTypeID") = 1 And DSJV.Tables("JournalVoucher").Rows(intcount)("Amount") > 0 Then
                            strtitle = "Cash Withdrawl"
                        ElseIf DSJV.Tables("JournalVoucher").Rows(intcount + 1)("Basic_FA_LedgerTypeID") = 1 And DSJV.Tables("JournalVoucher").Rows(intcount + 1)("Amount") > 0 Then
                            strtitle = "Cash Withdrawl"
                        End If
                    Else
                        intType = 2
                    End If
               
                End If
            End If




            ReportFileName = Server.MapPath(".") & "\FAJournalVoucher.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(DSJV.Tables("JournalVoucher"))
            crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
            crReportDocument.SetParameterValue("rpCompPhone", strPhone)
            crReportDocument.SetParameterValue("rpCompFax", strFax)
            crReportDocument.SetParameterValue("rpCompTIN", strTIN)
            crReportDocument.SetParameterValue("rpCompCST", strCST)
            crReportDocument.SetParameterValue("rpTitle", strtitle)
            crReportDocument.SetParameterValue("rpDebitTot", dblDebitTot)
            crReportDocument.SetParameterValue("rpCreditTot", dblCreditTot)
            crReportDocument.SetParameterValue("rpType", intType)
            crReportDocument.SetParameterValue("rpExecName", IIf(Session("empname") = Nothing, "", Session("empname"))) ''Selva-28-Dec-2011
            crReportDocument.SetParameterValue("rpDateTime", dbac.fn_LocalDtTime(Session("offset")))



            JournalVoucher.ReportSource = crReportDocument
            JournalVoucher.DataBind()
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
            crReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, "JournalVoucher")
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub
End Class
