Imports System.Data
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared

Partial Class Reports_RP_PurInward_Print
    Inherits System.Web.UI.Page
    Dim DsPI As New DSPurInwardPrint
    Dim DsPITax As New DSPurInwardTaxPrint
    Dim DsPIOC As New DSPurInwardOCPrint

    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim strSQL As String
    Dim strSQLTax As String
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
            strSQL = "RP_00036_S_PurchaseInward"
            strSQLTax = "RP_00037_S_PurchaseInwardTax"

            uintPurInID = Request.QueryString("PurInID")
            strflag = Request.QueryString("flag")
            strparam = dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, uintPurInID, 1)
            strparam &= dbac.fn_concat("Companyname", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Session("companynm"), 0)
            'strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Session("FinYear"), 0)
            strSQLTax = dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, uintPurInID, 0)

            Dim ds As New System.Data.DataSet
            Dim ReportFileName As String
            Dim dblgrandtotal As Double
            Dim strgrandtotal As String
            dbac.fn_ReportDataSet(strSQL, strparam, DsPI, "DTPurInwardPrint")
            strparam = dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, uintPurInID, 0)
            dbac.fn_ReportDataSet("RP_00037_S_PurchaseInwardTax", strSQLTax, DsPITax, "DTPurInwardTaxPrint")
            strparam = dbac.fn_concat("PurRcptID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, uintPurInID, 0)
            dbac.fn_ReportDataSet("RP_00038_S_PurchaseInwardOC", strSQLTax, DsPIOC, "DTPurInwardOCPrint")

            If strflag = "1" Then
                ReportFileName = Server.MapPath(".") & "\PurchaseInwardA4.rpt"
            Else
                'ReportFileName = Server.MapPath(".") & "\PurchaseInwardPrint.rpt"
                ReportFileName = Server.MapPath(".") & "\PurchaseInwardImport.rpt"

            End If
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(DsPI)
            'crReportDocument.SetDataSource(DsPITax)


            crReportDocument.Subreports(0).SetDataSource(DsPITax)
            'crReportDocument.Subreports(1).SetDataSource(DsPIOC)



            dblgrandtotal = CDbl(DsPI.Tables(0).Rows(0)("GrandTotalAmount"))
            Try
                strgrandtotal = dbac.gWords(dblgrandtotal)
            Catch
                strgrandtotal = ""
            End Try
            If Not DsPI Is Nothing Then
                If DsPI.Tables(0).Rows.Count > 0 Then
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
                End If
            End If
            crReportDocument.SetParameterValue("AmountInWords", strgrandtotal)
            crReportDocument.SetParameterValue("GrTotal", dblgrandtotal)
            If Session("companynm") = Nothing Then
                crReportDocument.SetParameterValue("CompName", "")
            Else
                crReportDocument.SetParameterValue("CompName", Session("Companynm"))
            End If
            crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
            crReportDocument.SetParameterValue("rpCompPhone", strPhone)
            crReportDocument.SetParameterValue("rpCompPhone1", strPhone1)
            crReportDocument.SetParameterValue("rpCompFax", strFax)
            crReportDocument.SetParameterValue("rpCompTIN", strTIN)
            crReportDocument.SetParameterValue("rpCompCST", strCST)
            crReportDocument.SetParameterValue("rpExecName", IIf(Session("empname") = Nothing, "", Session("empname")))

            crvPurchaseInwardPrint.ReportSource = crReportDocument
            crvPurchaseInwardPrint.DataBind()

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
