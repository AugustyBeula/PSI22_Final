Imports System.Data
Imports System.Data.SqlClient
Imports CrystalDecisions.CrystalReports.Engine
Imports System.Xml
Imports CrystalDecisions.Shared
Imports System.Drawing.Printing
Imports System.IO
Partial Class Reports_RP_QuotationPDF
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim strSQLQuo As String
    Dim strdatime As String
    Dim intQuoID As Integer
    Dim DSQuo As New DSQuotations
    Dim DSQuoTax As New DSQuotTaxGST
    Dim DSQuoTaxableOC As New DSQuotationTaxableOthercharges
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()
    Dim ReportFileName As String
    Dim strfinyear As String
    Dim ds As New System.Data.DataSet
    Dim strSQLQuoOthers As String
    Dim strSQLQuoTableOthers As String
    Dim strSQLQuoTax As String
    Dim dblAmt As Double
    Dim strAmt As String
    Dim strparamOthers As String
    Dim strCompAddress As String = ""
    Dim strPhone As String = ""
    Dim strFax As String = ""
    Dim strEmail As String = ""
    Dim strTIN As String = ""
    Dim strCST As String = ""
    Dim strPhone1 As String = ""
    Dim rpFBAdd1 As String
    Dim rpFBAdd2 As String
    Dim rpFBAdd3 As String
    Dim rpFBAdd4 As String
    Dim rpFBPh As String
    Dim rpFBFax As String
    Dim rpFBEmail As String
    Dim rpSBAdd1 As String
    Dim rpSBAdd2 As String
    Dim rpSBAdd3 As String
    Dim rpSBAdd4 As String
    Dim rpSBPh As String
    Dim rpSBFax As String
    Dim rpSBEmail As String
    Dim intGst As Integer
    Dim strNo As String = ""
    Dim strShortName As String = ""

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            strdatime = dbac.fn_LocalDt(Session("offset"))
            strfinyear = Session("Finyear")
       

            'For OtherBranch1 Address And Other Branch2 Address From XML 
            Dim m_xmld As XmlDocument
            Dim m_nodelist As XmlNodeList
            m_xmld = New XmlDocument
            m_xmld.Load(Server.MapPath(ConfigurationManager.AppSettings("ReportFooterXMLFILENM").ToString()))
            rpFBAdd1 = m_xmld.SelectSingleNode("/ReportFooterAddress/Address/FirstBranch/Address1").InnerText
            rpFBAdd2 = m_xmld.SelectSingleNode("/ReportFooterAddress/Address/FirstBranch/Address2").InnerText
            rpFBAdd3 = m_xmld.SelectSingleNode("/ReportFooterAddress/Address/FirstBranch/Address3").InnerText
            rpFBAdd4 = m_xmld.SelectSingleNode("/ReportFooterAddress/Address/FirstBranch/Address4").InnerText
            rpFBPh = m_xmld.SelectSingleNode("/ReportFooterAddress/Address/FirstBranch/Phone").InnerText
            rpFBFax = m_xmld.SelectSingleNode("/ReportFooterAddress/Address/FirstBranch/Fax").InnerText
            rpFBEmail = m_xmld.SelectSingleNode("/ReportFooterAddress/Address/FirstBranch/Email").InnerText
            rpSBAdd1 = m_xmld.SelectSingleNode("/ReportFooterAddress/Address/SecondBranch/Address1").InnerText
            rpSBAdd2 = m_xmld.SelectSingleNode("/ReportFooterAddress/Address/SecondBranch/Address2").InnerText
            rpSBAdd3 = m_xmld.SelectSingleNode("/ReportFooterAddress/Address/SecondBranch/Address3").InnerText
            rpSBAdd4 = m_xmld.SelectSingleNode("/ReportFooterAddress/Address/SecondBranch/Address4").InnerText
            rpSBPh = m_xmld.SelectSingleNode("/ReportFooterAddress/Address/SecondBranch/Phone").InnerText
            rpSBFax = m_xmld.SelectSingleNode("/ReportFooterAddress/Address/SecondBranch/Fax").InnerText
            rpSBEmail = m_xmld.SelectSingleNode("/ReportFooterAddress/Address/SecondBranch/Email").InnerText

            sb_LoadReport()
            dispPDF()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub sb_LoadReport()
        Try
            intQuoID = Request.QueryString("id")
            intGst = Request.QueryString("isGST")
            strSQLQuo = "RP_00118_S_Quotations"
            strSQLQuoTax = "RP_00119_S_QuotationTax"
            strSQLQuoOthers = "RP_00119_S_QuotationOthers"
            strSQLQuoTableOthers = "RP_00121_S_QuotationTaxableOC"
            strparam = dbac.fn_concat("QuaID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intQuoID, 1)
            strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strfinyear, 0)
            strparamOthers = dbac.fn_concat("QuaID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intQuoID, 0)
            DSQuo.Clear()
            dbac.fn_ReportDataSet(strSQLQuo, strparam, DSQuo, "Quotations")
            dbac.fn_ReportDataSet(strSQLQuoTax, strparamOthers, DSQuoTax, "QuotationTax")
            dbac.fn_ReportDataSet(strSQLQuoOthers, strparamOthers, DSQuo, "QuotationOthers")
            dbac.fn_ReportDataSet(strSQLQuoTableOthers, strparamOthers, DSQuoTaxableOC, "QuotationTaxableOthers")
            If intGst = 1 Then
                ReportFileName = Server.MapPath(".") & "\QuotationPrintGST.rpt"
            Else
                ReportFileName = Server.MapPath(".") & "\Quotation.rpt"
            End If
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(DSQuo.Tables("Quotations"))
            crReportDocument.Subreports("QuotationOthers").SetDataSource(DSQuo.Tables("QuotationOthers"))
            crReportDocument.Subreports("QuotationDetails").SetDataSource(DSQuo.Tables("Quotations"))
            crReportDocument.Subreports("Quotation").SetDataSource(DSQuo.Tables("Quotations"))
            crReportDocument.Subreports("KindAttn").SetDataSource(DSQuo.Tables("Quotations"))
            crReportDocument.Subreports("ComAddress").SetDataSource(DSQuo.Tables("Quotations"))
            crReportDocument.Subreports("TermsCondition").SetDataSource(DSQuo.Tables("Quotations"))
            If intGst = 1 Then
                crReportDocument.Subreports("QuotationTaxGST").SetDataSource(DSQuoTax.Tables("QuotationTax"))
                crReportDocument.Subreports("QuotationTaxableOthercharges").SetDataSource(DSQuoTaxableOC.Tables("QuotationTaxableOthers"))
            End If

            dblAmt = DSQuo.Tables("Quotations").Rows(0)("GrandTotalAmount")

            Try
                strAmt = dbac.gWords(Math.Round(dblAmt, 2))

            Catch exx As Exception
                strAmt = ""
            End Try

            Dim QOc As Integer
            If DSQuo.Tables("QuotationOthers").Rows.Count > 0 Then
                QOc = 1
            End If

            Dim QTax As Integer
            If DSQuoTax.Tables("QuotationTax").Rows.Count > 0 Then
                QTax = 1
            End If

            If Not DSQuo Is Nothing Then
                If DSQuo.Tables("Quotations").Rows.Count > 0 Then
                    If Not IsDBNull(DSQuo.Tables("Quotations").Rows(0)("CAddress1")) Then strCompAddress = DSQuo.Tables("Quotations").Rows(0)("CAddress1")
                    If Not IsDBNull(DSQuo.Tables("Quotations").Rows(0)("CAddress2")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & DSQuo.Tables("Quotations").Rows(0)("CAddress2")
                    End If
                    If Not IsDBNull(DSQuo.Tables("Quotations").Rows(0)("CCity")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & DSQuo.Tables("Quotations").Rows(0)("CCity")
                    End If
                    If Not IsDBNull(DSQuo.Tables("Quotations").Rows(0)("CPincode")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & " - "
                        strCompAddress = strCompAddress & DSQuo.Tables("Quotations").Rows(0)("CPincode")
                    End If
                    If Not IsDBNull(DSQuo.Tables("Quotations").Rows(0)("CPhone1")) Then
                        strPhone = DSQuo.Tables("Quotations").Rows(0)("CPhone1")
                    End If
                    If Not IsDBNull(DSQuo.Tables("Quotations").Rows(0)("CPhone2")) Then
                        strPhone1 = DSQuo.Tables("Quotations").Rows(0)("CPhone2")
                    End If
                    If Not IsDBNull(DSQuo.Tables("Quotations").Rows(0)("CFax")) Then strFax = DSQuo.Tables("Quotations").Rows(0)("CFax")
                    'If Not IsDBNull(DSQuo.Tables("Quotations").Rows(0)("Email")) Then strEmail = DSQuo.Tables("Quotations").Rows(0)("Email")
                    If Not IsDBNull(DSQuo.Tables("Quotations").Rows(0)("CTIN")) Then strTIN = DSQuo.Tables("Quotations").Rows(0)("CTIN")
                    If Not IsDBNull(DSQuo.Tables("Quotations").Rows(0)("CCST")) Then strCST = DSQuo.Tables("Quotations").Rows(0)("CCST")
                End If
                If Not IsDBNull(DSQuo.Tables("Quotations").Rows(0)("No")) Then strNo = DSQuo.Tables("Quotations").Rows(0)("No")
                If Not IsDBNull(DSQuo.Tables("Quotations").Rows(0)("ShortName")) Then strShortName = DSQuo.Tables("Quotations").Rows(0)("ShortName")
            End If
            strAmt = "Rupees     :" & " " & strAmt
           
            Dim TaxOtherAmount As Double = 0
            If DSQuoTaxableOC.Tables("QuotationTaxableOthers").Rows.Count > 0 Then
                For i As Integer = 0 To DSQuoTaxableOC.Tables("QuotationTaxableOthers").Rows.Count - 1
                    TaxOtherAmount = TaxOtherAmount + DSQuoTaxableOC.Tables("QuotationTaxableOthers").Rows(i)("Amount")
                Next
            End If

            crReportDocument.SetParameterValue("AmtInword", strAmt)
            crReportDocument.SetParameterValue("compname", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("ExecName", IIf(Session("empname") = Nothing, "", Session("empname")))
            crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
            crReportDocument.SetParameterValue("rpCompPhone", strPhone)
            crReportDocument.SetParameterValue("rpCompPhone1", strPhone1)
            crReportDocument.SetParameterValue("rpCompFax", strFax)
            crReportDocument.SetParameterValue("rpCompTIN", strTIN)
            crReportDocument.SetParameterValue("rpCompCST", strCST)
            crReportDocument.SetParameterValue("rpDateTime", IIf(Session("offset") = Nothing, "", dbac.fn_LocalDtTime(Session("offset"))))
            crReportDocument.SetParameterValue("QOc", QOc)
            If intGst = 1 Then
                crReportDocument.SetParameterValue("TaxOtherAmount", TaxOtherAmount)
                crReportDocument.SetParameterValue("QTax", QTax)
            End If
            crReportDocument.SetParameterValue("ComName", IIf(Session("companynm") = Nothing, "", Session("companynm")), "ComAddress")
            crReportDocument.SetParameterValue("rpFBAdd1", rpFBAdd1, "ComAddress")
            crReportDocument.SetParameterValue("rpFBAdd2", rpFBAdd2, "ComAddress")
            crReportDocument.SetParameterValue("rpFBAdd3", rpFBAdd3, "ComAddress")
            crReportDocument.SetParameterValue("rpFBAdd4", rpFBAdd4, "ComAddress")
            crReportDocument.SetParameterValue("rpFBPh", rpFBPh, "ComAddress")
            crReportDocument.SetParameterValue("rpFBFax", rpFBFax, "ComAddress")
            crReportDocument.SetParameterValue("rpFBEmail", rpFBEmail, "ComAddress")

            crReportDocument.SetParameterValue("rpSBAdd1", rpSBAdd1, "ComAddress")
            crReportDocument.SetParameterValue("rpSBAdd2", rpSBAdd2, "ComAddress")
            crReportDocument.SetParameterValue("rpSBAdd3", rpSBAdd3, "ComAddress")
            crReportDocument.SetParameterValue("rpSBAdd4", rpSBAdd4, "ComAddress")
            crReportDocument.SetParameterValue("rpSBPh", rpSBPh, "ComAddress")
            crReportDocument.SetParameterValue("rpSBFax", rpSBFax, "ComAddress")
            crReportDocument.SetParameterValue("rpSBEmail", rpSBEmail, "ComAddress")

            crvQuotation.ReportSource = crReportDocument
            crvQuotation.DataBind()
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
        Dim fileName As String = "Quotation_" & strShortName & "_" & Session("FinYear").ToString.Substring(2) & "-" & (Session("FinYear") + 1).ToString.Substring(2) & "_" & strNo
        Try
            'crReportDocument.PrintOptions.PaperSize = PaperSize.PaperFanfoldStdGerman
            crReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, False, fileName)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub
End Class

