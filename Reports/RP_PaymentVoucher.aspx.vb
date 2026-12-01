Imports System.Data.SqlClient
Imports System.Data
Imports System.io
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Partial Class Reports_RP_PaymentVoucher
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim strSQL As String
    Dim strdatime As String
    Dim intRV As Integer
    Dim DSPaymentVoucher As New DSPaymentVoucher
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
    Dim strSQLDN As String
    Dim strSQLPB As String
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
            strSQL = "RP_00159_S_PaymentVoucher"
            '//24-feb-2011-Selvakumar 
            strSQLDN = "RP_10451_S_PamentVoucherDNote"
            strSQLPB = "RP_10452_S_PaymentBill"
            '24-feb-2011-Selvakumar//

            strparam = dbac.fn_concat("PaymentID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intRV, 1)
            strparam &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("Finyear"), 1)
            strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
            DSPaymentVoucher.Clear()
            dbac.fn_ReportDataSet(strSQL, strparam, DSPaymentVoucher, "PaymentVoucher")
            '//24-Feb-2011 - Selvakumar
            dbac.fn_ReportDataSet(strSQLDN, strparam, DSPaymentVoucher, "PaymentVoucherDNote")
            dbac.fn_ReportDataSet(strSQLPB, strparam, DSPaymentVoucher, "PaymentBill")
            '24-Feb-2011 - Selvakumar//

            If Not DSPaymentVoucher Is Nothing Then
                If DSPaymentVoucher.Tables("PaymentVoucher").Rows.Count > 0 Then
                    If Not IsDBNull(DSPaymentVoucher.Tables("PaymentVoucher").Rows(0)("Address1")) Then strCompAddress = DSPaymentVoucher.Tables("PaymentVoucher").Rows(0)("Address1")
                    If Not IsDBNull(DSPaymentVoucher.Tables("PaymentVoucher").Rows(0)("Address2")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & DSPaymentVoucher.Tables("PaymentVoucher").Rows(0)("Address2")
                    End If
                    If Not IsDBNull(DSPaymentVoucher.Tables("PaymentVoucher").Rows(0)("City")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & DSPaymentVoucher.Tables("PaymentVoucher").Rows(0)("City")
                    End If
                    If Not IsDBNull(DSPaymentVoucher.Tables("PaymentVoucher").Rows(0)("Pincode")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & " - "
                        strCompAddress = strCompAddress & DSPaymentVoucher.Tables("PaymentVoucher").Rows(0)("Pincode")
                    End If

                    If Not IsDBNull(DSPaymentVoucher.Tables("PaymentVoucher").Rows(0)("Phone1")) Then strPhone = DSPaymentVoucher.Tables("PaymentVoucher").Rows(0)("Phone1")
                    If Not IsDBNull(DSPaymentVoucher.Tables("PaymentVoucher").Rows(0)("Fax")) Then strFax = DSPaymentVoucher.Tables("PaymentVoucher").Rows(0)("Fax")

                    If Not IsDBNull(DSPaymentVoucher.Tables("PaymentVoucher").Rows(0)("TIN")) Then strTIN = DSPaymentVoucher.Tables("PaymentVoucher").Rows(0)("TIN")
                    If Not IsDBNull(DSPaymentVoucher.Tables("PaymentVoucher").Rows(0)("CST")) Then strCST = DSPaymentVoucher.Tables("PaymentVoucher").Rows(0)("CST")
                End If
            End If
            Dim intcount As Integer
            Dim straddress As String = ""
            If Not DSPaymentVoucher Is Nothing Then
                If DSPaymentVoucher.Tables("PaymentVoucher").Rows.Count > 0 Then


                    If Not IsDBNull(DSPaymentVoucher.Tables("PaymentVoucher").Rows(intcount)("SupAdd1")) Then
                        straddress &= DSPaymentVoucher.Tables("PaymentVoucher").Rows(intcount)("SupAdd1")
                    End If
                    If Not IsDBNull(DSPaymentVoucher.Tables("PaymentVoucher").Rows(intcount)("SupAdd2")) Then
                        straddress &= Chr(13) & DSPaymentVoucher.Tables("PaymentVoucher").Rows(intcount)("SupAdd2")
                    End If
                    If Not IsDBNull(DSPaymentVoucher.Tables("PaymentVoucher").Rows(intcount)("SupCity")) Then
                        straddress &= Chr(13) & DSPaymentVoucher.Tables("PaymentVoucher").Rows(intcount)("SupCity")
                    End If
                    If Not IsDBNull(DSPaymentVoucher.Tables("PaymentVoucher").Rows(intcount)("SupPincode")) Then
                        straddress &= " - " & DSPaymentVoucher.Tables("PaymentVoucher").Rows(intcount)("SupPincode")
                    End If
                   
                End If
            End If
            If Not IsDBNull(DSPaymentVoucher.Tables("PaymentVoucher").Rows(0)("Amount")) Then
                dblAmt = DSPaymentVoucher.Tables("PaymentVoucher").Rows(0)("Amount")
                Try
                    strAmt = dbac.gWords(Math.Round(dblAmt, 2))
                Catch exx As Exception
                    strAmt = ""
                End Try
            End If
            '//24-Feb-2011 -Selvakumar
            'If Not IsDBNull(DSPaymentVoucher.Tables("PaymentVoucher").Rows(0)("PaymentType")) And Not IsDBNull(DSPaymentVoucher.Tables("PaymentVoucher").Rows(0)("AdjustmentTypeID")) Then
            '    If DSPaymentVoucher.Tables("PaymentVoucher").Rows(0)("PaymentType") = 2 And DSPaymentVoucher.Tables("PaymentVoucher").Rows(0)("AdjustmentTypeID") = 4 Then
            '        ReportFileName = Server.MapPath(".") & "\AdjustmentPayDNote.rpt"
            '        crReportDocument.Load(ReportFileName)
            '        crReportDocument.SetDataSource(DSPaymentVoucher.Tables("PaymentVoucherDNote"))
            '        crReportDocument.Subreports("AgainstBill").SetDataSource(DSPaymentVoucher.Tables("PaymentBill"))
            '    Else
            '        ReportFileName = Server.MapPath(".") & "\PaymentVoucher.rpt"
            '        crReportDocument.Load(ReportFileName)
            '        crReportDocument.SetDataSource(DSPaymentVoucher.Tables("PaymentVoucher"))
            '    End If
            'End If
            If Not IsDBNull(DSPaymentVoucher.Tables("PaymentVoucher").Rows(0)("PaymentType")) Then
                If DSPaymentVoucher.Tables("PaymentVoucher").Rows(0)("PaymentType") = 1 Then
                    ReportFileName = Server.MapPath(".") & "\PaymentVoucher.rpt"
                    crReportDocument.Load(ReportFileName)
                    crReportDocument.SetDataSource(DSPaymentVoucher.Tables("PaymentVoucher"))
                Else
                    ReportFileName = Server.MapPath(".") & "\AdjustmentPayDNote.rpt"
                    crReportDocument.Load(ReportFileName)
                    crReportDocument.SetDataSource(DSPaymentVoucher.Tables("PaymentVoucherDNote"))
                    crReportDocument.Subreports("AgainstBill").SetDataSource(DSPaymentVoucher.Tables("PaymentBill"))
                End If
            End If
            '24-Feb-2011 -Selvakumar//

            crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
            crReportDocument.SetParameterValue("rpCompPhone", strPhone)
            crReportDocument.SetParameterValue("rpCompFax", strFax)
            crReportDocument.SetParameterValue("rpCompTIN", strTIN)
            crReportDocument.SetParameterValue("rpCompCST", strCST)
            crReportDocument.SetParameterValue("Amount", strAmt)
            crReportDocument.SetParameterValue("rpAddress", straddress)
            '//24-Feb-2011 -Selvakumar.
            If Not IsDBNull(DSPaymentVoucher.Tables("PaymentVoucher").Rows(0)("PaymentType")) Then
                If DSPaymentVoucher.Tables("PaymentVoucher").Rows(0)("PaymentType") = 2 Then
                    Dim dblDebitTot As Double = 0
                    Dim dblCreditTot As Double = 0
                    Dim strtitle As String = ""
                    If DSPaymentVoucher.Tables("PaymentVoucherDNote").Rows.Count > 0 Then
                        For inti As Integer = 0 To DSPaymentVoucher.Tables("PaymentVoucherDNote").Rows.Count - 1
                            If DSPaymentVoucher.Tables("PaymentVoucherDNote").Rows(inti)("Amount") > 0 Then
                                dblDebitTot += DSPaymentVoucher.Tables("PaymentVoucherDNote").Rows(inti)("Amount")
                            End If
                            If DSPaymentVoucher.Tables("PaymentVoucherDNote").Rows(inti)("Amount") < 0 Then
                                dblCreditTot += Math.Abs(DSPaymentVoucher.Tables("PaymentVoucherDNote").Rows(inti)("Amount"))
                            End If
                        Next
                    End If
                    crReportDocument.SetParameterValue("rpDebitTot", dblDebitTot)
                    crReportDocument.SetParameterValue("rpCreditTot", dblCreditTot)
                End If
            End If
            crReportDocument.SetParameterValue("rpDateTime", IIf(Session("offset") = Nothing, "", dbac.fn_LocalDtTime(Session("offset"))))
            '24-Feb-2011 -Selvakumar//
            PaymentVoucher.ReportSource = crReportDocument
            PaymentVoucher.DataBind()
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
            crReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, "PaymentVoucher")
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub

End Class
