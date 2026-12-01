Imports System.Data
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Partial Class Reports_RP_Purchase_Inward
    Inherits System.Web.UI.Page
    Dim DsPI As New DSPurchaseInward
    Dim DsPITax As New DSPurchaseInwardTax
    Dim DsPIOC As New DSPurchaseInwardOC
    Dim DsPITOC As New DSPurchaseInwardTaxOC
    Dim DsPIOE As New DSPurchaseInwardOE
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim strSQL As String
    Dim strSQLTax As String
    Dim strSQLTaxOC As String
    Dim strGST As String = ""
    Dim strState As String = ""
    Dim strdatime As String
    Dim purno As Integer
    Dim uintPurInID As UInteger
    Dim strflag As String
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
            strparam = ""
            Dim strparamTax As String = ""
            Dim totoc As Double
            Dim total As Double
            Dim GrandTotal As Double
            Dim intSerialNo As Integer
            If Request.QueryString("isGST") = 1 Then
                strSQL = "RP_00036_S_PurchaseInwardGST"
                strSQLTax = "RP_00037_S_PurchaseInwardTaxGST"
                strSQLTaxOC = "RP_00038_S_PurchaseInwardTaxOCGST"
            Else
                strSQL = "RP_00036_S_PurchaseInward"
                strSQLTax = "RP_00037_S_PurchaseInwardTax"
            End If

            uintPurInID = Request.QueryString("PurInID")
            strflag = Request.QueryString("flag")
            intSerialNo = Request.QueryString("IntSerialNo")
            strparam = dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, uintPurInID, 1)
            strparam &= dbac.fn_concat("Companyname", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Session("companynm"), 1)
            strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 0)

            'strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Session("FinYear"), 0)
            strSQLTax = dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, uintPurInID, 0)
            strSQLTaxOC = dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, uintPurInID, 0)

            Dim ds As New System.Data.DataSet
            Dim ReportFileName As String
            Dim dblgrandtotal As Double
            Dim strgrandtotal As String
            Dim strgtotalCP As String = ""
            Dim totAmt As Double
            Dim dblgrandtot As Double = 0
            Dim i As Integer

            dbac.fn_ReportDataSet(strSQL, strparam, DsPI, "RP_00036_S_PurchaseInward")
            strparam = dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, uintPurInID, 0)
            dbac.fn_ReportDataSet("RP_00037_S_PurchaseInwardTax", strSQLTax, DsPITax, "RP_00037_S_PurchaseInwardTax")
            strparam = dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, uintPurInID, 0)
            If Request.QueryString("isGST") = 1 Then
                dbac.fn_ReportDataSet("RP_00038_S_PurchaseInwardOCGST", strSQLTax, DsPIOC, "RP_00038_S_PurchaseInwardOC")
                dbac.fn_ReportDataSet("RP_00038_S_PurchaseInwardTaxOCGST", strSQLTaxOC, DsPITOC, "PurchaseInwardTaxOC")
            Else
                dbac.fn_ReportDataSet("RP_00038_S_PurchaseInwardOC", strSQLTax, DsPIOC, "RP_00038_S_PurchaseInwardOC")
            End If
            strparam = dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, uintPurInID, 0)
            ' dbac.fn_ReportDataSet("", )
            dbac.fn_ReportDataSet("RP_00037_S_PurchaseInwardOE", strSQLTax, DsPIOE, "RP_00037_S_PurchaseInwardOE")
            'strparam = dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, uintPurInID, 0)
            If Request.QueryString("printflg") <> 1 Then
                If strflag = "1" Then

                    ReportFileName = Server.MapPath(".") & "\PurchaseInwardA4.rpt"
                Else
                    If Request.QueryString("isGST") = 1 Then
                        ReportFileName = Server.MapPath(".") & "\PurchaseInwardGST.rpt"
                    Else
                        ReportFileName = Server.MapPath(".") & "\PurchaseInward.rpt"
                    End If
                End If
            Else
                If Request.QueryString("isGST") = 1 Then
                    ReportFileName = Server.MapPath(".") & "\PurInwardCostPriceGST.rpt"
                Else
                    ReportFileName = Server.MapPath(".") & "\PurInwardCostPrice.rpt"
                End If
            End If
            'ReportFileName = Server.MapPath(".") & "\PurInwardCostPrice.rpt"

            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(DsPI)
            'crReportDocument.Subreports(2).SetDataSource(DsPI)
            'crReportDocument.SetDataSource(DsPITax)
            If Request.QueryString("printflg") <> 1 Then
                crReportDocument.Subreports("PurchaseInwardSub").SetDataSource(DsPITax)
                If Request.QueryString("isGST") = 1 Then
                    crReportDocument.Subreports("PurchaseInwardSGST").SetDataSource(DsPITax)
                    crReportDocument.Subreports("PurchaseInwardTaxOC").SetDataSource(DsPITOC)
                End If
                crReportDocument.Subreports("PurchaseInwardSubOC").SetDataSource(DsPIOC)
                ' crReportDocument.Subreports(1).SetDataSource(DsPIOC)

            Else
                crReportDocument.Subreports(0).SetDataSource(DsPI)
                crReportDocument.Subreports("PurInwardTax").SetDataSource(DsPITax)
                If Request.QueryString("isGST") = 1 Then
                    crReportDocument.Subreports("PurInwardSGST").SetDataSource(DsPITax)
                    crReportDocument.Subreports("PurchaseInwardTaxOC").SetDataSource(DsPITOC)
                End If
                crReportDocument.Subreports("PurInwardOtherCharge").SetDataSource(DsPIOC)
                crReportDocument.Subreports("PurInwardOtherExpenses").SetDataSource(DsPIOE)
            End If

            dblgrandtotal = CDbl(DsPI.Tables(0).Rows(0)("GrandTotalAmount"))
            ' dblgrandtotal = Math.Round(CDbl(dblgrandtotal), 2)
            ' Dim dblvalue As Double
            ' dblvalue = CDbl(dblgrandtotal)
            Try
                strgrandtotal = dbac.gWords(dblgrandtotal)

                ' strgrandtotal = dbac.gWords(CDbl())
                ' ((Double.Parse(TotalBox.Text) * .175)).ToString()

                ' String.Format("{0:F1}'", Math.Round(2 * ValueToRound) / 2)
                ' strgrandtotal = dbac.gWords()

                ' String.Format("{0: 0}", _decimal_value);
                ' strgrandtotal = dbac.gWords(CDec(dblgrandtotal))
                '  return (int)Math.Floor(val + .49)
                '  Math.Round(before, 1, MidpointRounding.AwayFromZero)
                ' strgrandtotal = dbac.gWords(dblvalue)

            Catch

                strgrandtotal = dbac.gWords(Math.Round(dblgrandtotal))
            End Try
            If Not DsPI Is Nothing Then
                If DsPI.Tables(0).Rows.Count > 0 Then

                    For i = 0 To DsPI.Tables(0).Rows.Count - 1
                        dblgrandtot += CDbl(DsPI.Tables(0).Rows(i)("UntitCostAmt"))
                    Next
                    Try
                        dblgrandtot = Math.Round(CDbl(dblgrandtot), 2)
                        strgtotalCP = dbac.gWords(dblgrandtot)
                    Catch
                        strgtotalCP = ""
                    End Try


                    If Not IsDBNull(DsPI.Tables(0).Rows(0)("CAddress1")) Then strCompAddress = DsPI.Tables(0).Rows(0)("CAddress1")
                    If Not IsDBNull(DsPI.Tables(0).Rows(0)("CAddress2")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & DsPI.Tables(0).Rows(0)("CAddress2")
                    End If
                    If Not IsDBNull(DsPI.Tables(0).Rows(0)("CCity")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & DsPI.Tables(0).Rows(0)("CCity")
                    End If
                    If Not IsDBNull(DsPI.Tables(0).Rows(0)("CPincode")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & " - "
                        strCompAddress = strCompAddress & DsPI.Tables(0).Rows(0)("CPincode")
                    End If

                    If Not IsDBNull(DsPI.Tables(0).Rows(0)("CPhone1")) Then
                        strPhone = DsPI.Tables(0).Rows(0)("CPhone1")
                    End If
                    If Not IsDBNull(DsPI.Tables(0).Rows(0)("CPhone2")) Then
                        strPhone1 = DsPI.Tables(0).Rows(0)("CPhone2")
                    End If


                    If Not IsDBNull(DsPI.Tables(0).Rows(0)("CFax")) Then strFax = DsPI.Tables(0).Rows(0)("CFax")
                    'If Not IsDBNull(DsPI.Tables(0).Rows(0)("Email")) Then strEmail = DsPI.Tables(0).Rows(0)("Email")
                    If Not IsDBNull(DsPI.Tables(0).Rows(0)("CTIN")) Then strTIN = DsPI.Tables(0).Rows(0)("CTIN")
                    If Not IsDBNull(DsPI.Tables(0).Rows(0)("CCST")) Then strCST = DsPI.Tables(0).Rows(0)("CCST")
                    If Request.QueryString("isGST") = 1 Then
                        If Not IsDBNull(DsPI.Tables(0).Rows(0)("CGSTNo")) Then strGST = DsPI.Tables(0).Rows(0)("CGSTNo")
                        If Not IsDBNull(DsPI.Tables(0).Rows(0)("CState")) Then strState = DsPI.Tables(0).Rows(0)("CState")
                    End If
                    If Not IsDBNull(DsPI.Tables(0).Rows(0)("Amount")) Then totAmt = DsPI.Tables(0).Compute("Sum(Amount)", "")
                End If
            End If

            'If Not DsPITOC Is Nothing Then
            '    If DsPITOC.Tables("").Rows.Count > 0 Then
            '        If Not IsDBNull(DsPITOC.Tables("RP_00038_S_PurchaseInwardTaxOCGST").Rows(0)("Amount")) Then
            '            totoc = DsPITOC.Tables("RP_00038_S_PurchaseInwardTaxOCGST").Compute("Sum(Amount)", "")
            '            total = totAmt + totoc
            '        End If
            '    End If
            'End If

            If Not DsPITax Is Nothing Then
                If DsPITax.Tables("RP_00037_S_PurchaseInwardTax").Rows.Count > 0 Then
                    If Not IsDBNull(DsPITax.Tables("RP_00037_S_PurchaseInwardTax").Rows(0)("AmountWithTax")) Then
                        totoc = DsPITax.Tables("RP_00037_S_PurchaseInwardTax").Compute("Sum(AmountWithTax)", "")
                    End If
                End If
            End If


            If Not DsPIOC Is Nothing Then
                If DsPIOC.Tables("RP_00038_S_PurchaseInwardOC").Rows.Count > 0 Then
                    If Not IsDBNull(DsPIOC.Tables("RP_00038_S_PurchaseInwardOC").Rows(0)("Amount")) Then
                        totoc = totoc + DsPIOC.Tables("RP_00038_S_PurchaseInwardOC").Compute("Sum(Amount)", "")
                        total = totAmt + totoc
                    End If
                Else
                    total = totAmt + totoc
                End If
            End If

            'Dim totalamount As Decimal
            'totalamount = DsPI.Tables("RP_00036_S_PurchaseInwardGST").Rows(0)("GrandtotalAmount")
            If Not DsPIOE Is Nothing Then
                If DsPIOE.Tables("RP_00037_S_PurchaseInwardOE").Rows.Count > 0 Then
                    If Not IsDBNull(DsPIOE.Tables("RP_00037_S_PurchaseInwardOE").Rows(0)("Amount")) Then
                        GrandTotal = dblgrandtotal + DsPIOE.Tables("RP_00037_S_PurchaseInwardOE").Compute("Sum(Amount)", "")
                    End If
                Else
                    GrandTotal = dblgrandtotal
                End If
            End If



            If Request.QueryString("printflg") <> 1 Then
                crReportDocument.SetParameterValue("AmountInWords", strgrandtotal)
            Else
                crReportDocument.SetParameterValue("AmountInWords", strgtotalCP)
            End If

            'crReportDocument.SetParameterValue("GrTotal", dblgrandtotal)

            If Request.QueryString("printflg") <> 1 Then
                crReportDocument.SetParameterValue("GrTotal", dblgrandtotal)
            Else
                dblgrandtot = Math.Round(CDbl(dblgrandtot), 2)
                crReportDocument.SetParameterValue("GrTotal", CDec(dblgrandtot))


            End If


            If Session("companynm") = Nothing Then
                crReportDocument.SetParameterValue("CompName", "")
            Else
                crReportDocument.SetParameterValue("CompName", Session("Companynm"))
            End If
            crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
            crReportDocument.SetParameterValue("rpCompPhone", strPhone)
            crReportDocument.SetParameterValue("rpCompPhone1", strPhone1)
            crReportDocument.SetParameterValue("rpCompFax", strFax)

            If Request.QueryString("isGST") = 1 Then
                crReportDocument.SetParameterValue("rpCompGST", strGST)
                crReportDocument.SetParameterValue("rpCompState", strState)
                crReportDocument.SetParameterValue("rpCompTIN", "")
                crReportDocument.SetParameterValue("rpCompCST", "")
            Else
                crReportDocument.SetParameterValue("rpCompTIN", strTIN)
                crReportDocument.SetParameterValue("rpCompCST", strCST)
            End If
            crReportDocument.SetParameterValue("rpstrflag", intSerialNo)
            crReportDocument.SetParameterValue("rpExecName", IIf(Session("empname") = Nothing, "", Session("empname")))
            crReportDocument.SetParameterValue("rpDateTime", IIf(Session("offset") = Nothing, "", dbac.fn_LocalDtTime(Session("offset"))))
            If Request.QueryString("printflg") = 1 Then
                'crReportDocument.SetParameterValue("rptotal", total)
                crReportDocument.SetParameterValue("GrandTotal", GrandTotal)
            End If
            PurchaseInwardReportViewer.ReportSource = crReportDocument
            PurchaseInwardReportViewer.DataBind()

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub
    Public Sub dispPDF()
        Response.Buffer = False
        Response.ClearContent()
        Response.ClearHeaders()
        Try
            ' crReportDocument.PrintOptions.PaperSize = PaperSize.PaperFanfoldStdGerman
            crReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, "Purchase Inward")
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
