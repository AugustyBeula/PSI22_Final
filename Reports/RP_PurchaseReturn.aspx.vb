Imports System.Data.SqlClient
Imports System.Data
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Partial Class Reports_RP_PurchaseReturn
    Inherits System.Web.UI.Page
    Dim Dspr As New DSPurchaseReturn
    Dim dbac As New DBAccess.DBAccess
    Dim dsprt As New DSPRTax
    Dim dsprOC As New DSPurchaseReturnsOCharge
    Dim dsprTOC As New DSPurchaseReturnTaxOCharge
    Dim strparam As String
    Dim strSQL, strsqltax As String
    Dim strdatime As String
    Dim uintPurReturnID As UInteger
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
            strSQL = "SP_00022_s_PurchaseReturn"
            strsqltax = "RP_00029_s_PurchaseReturntax"
            uintPurReturnID = Request.QueryString("PurReturnID")
            strparam = dbac.fn_concat("PurchaseReturnid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, uintPurReturnID, 1)
            strparam &= dbac.fn_concat("repdatetime", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strdatime, 1)
            If Session("companynm") = Nothing Then
                strparam &= dbac.fn_concat("Companyname", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            Else
                strparam &= dbac.fn_concat("Companyname", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Session("companynm"), 1)
            End If
            strparam &= dbac.fn_concat("Companyname", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 0)
            Dim ds As New System.Data.DataSet
            Dim ReportFileName As String
            Dim dblgrandtotal As Double
            Dim strgrandtotal As String
            dbac.fn_ReportDataSet(strSQL, strparam, Dspr, "PurchaseReturn")
            strparam = ""
            strparam = dbac.fn_concat("PurchaseReturnid", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, uintPurReturnID, 0)
            dbac.fn_ReportDataSet(strsqltax, strparam, dsprt, "RP_00029_s_PurchaseReturntax")
            strparam = dbac.fn_concat("PurchaseReturnid", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, uintPurReturnID, 0)
            dbac.fn_ReportDataSet("RP_00040_S_PurchaseReturnOCharge", strparam, dsprOC, "RP_00040_S_PurchaseReturnOCharge")
            strparam = dbac.fn_concat("PurchaseReturnid", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, uintPurReturnID, 0)
            dbac.fn_ReportDataSet("RP_00041_S_PurchaseReturnOChargeTax", strparam, dsprTOC, "DTPurchaseReturnOChargeTax")
            If Not Dspr Is Nothing Then
                If Dspr.Tables("PurchaseReturn").Rows.Count > 0 Then
                    If Not IsDBNull(Dspr.Tables("PurchaseReturn").Rows(0)("CAddress1")) Then strCompAddress = Dspr.Tables("PurchaseReturn").Rows(0)("CAddress1")
                    If Not IsDBNull(Dspr.Tables("PurchaseReturn").Rows(0)("CAddress2")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & Dspr.Tables("PurchaseReturn").Rows(0)("CAddress2")
                    End If
                    If Not IsDBNull(Dspr.Tables("PurchaseReturn").Rows(0)("CCity")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & Dspr.Tables("PurchaseReturn").Rows(0)("CCity")
                    End If
                    If Not IsDBNull(Dspr.Tables("PurchaseReturn").Rows(0)("CPincode")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & " - "
                        strCompAddress = strCompAddress & Dspr.Tables("PurchaseReturn").Rows(0)("CPincode")
                    End If

                    If Not IsDBNull(Dspr.Tables("PurchaseReturn").Rows(0)("CPhone1")) Then
                        strPhone = Dspr.Tables("PurchaseReturn").Rows(0)("CPhone1")
                    End If
                    If Not IsDBNull(Dspr.Tables("PurchaseReturn").Rows(0)("CPhone2")) Then
                        strPhone1 = Dspr.Tables("PurchaseReturn").Rows(0)("CPhone2")
                    End If


                    If Not IsDBNull(Dspr.Tables("PurchaseReturn").Rows(0)("CFax")) Then strFax = Dspr.Tables("PurchaseReturn").Rows(0)("CFax")
                    'If Not IsDBNull(Dspr.Tables("PurchaseReturn").Rows(0)("Email")) Then strEmail = Dspr.Tables("PurchaseReturn").Rows(0)("Email")
                    If Not IsDBNull(Dspr.Tables("PurchaseReturn").Rows(0)("CTIN")) Then strTIN = Dspr.Tables("PurchaseReturn").Rows(0)("CTIN")
                    If Not IsDBNull(Dspr.Tables("PurchaseReturn").Rows(0)("CCST")) Then strCST = Dspr.Tables("PurchaseReturn").Rows(0)("CCST")
                End If
            End If
            ReportFileName = Server.MapPath(".") & "\PurchaseReturn.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(Dspr)
            crReportDocument.Subreports("ReturnTax.rpt").SetDataSource(dsprt)
            crReportDocument.Subreports("PROtherCharges").SetDataSource(dsprOC)
            crReportDocument.Subreports("PRTaxablecharge").SetDataSource(dsprTOC)
            dblgrandtotal = CDbl(Dspr.Tables(0).Rows(0)("GrandTotalAmount"))
            Try
                strgrandtotal = dbac.gWords(dblgrandtotal)
            Catch ex As Exception
                strgrandtotal = "Conversion Error!"
            End Try
            crReportDocument.SetParameterValue("SGTotal", strgrandtotal)
            crReportDocument.SetParameterValue("GTotal", dblgrandtotal)
            crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
            crReportDocument.SetParameterValue("rpCompPhone", strPhone)
            crReportDocument.SetParameterValue("rpCompPhone1", strPhone1)
            crReportDocument.SetParameterValue("rpCompFax", strFax)

            crReportDocument.SetParameterValue("rpCompTIN", strTIN)
            crReportDocument.SetParameterValue("rpCompCST", strCST)
            crReportDocument.SetParameterValue("rpExecName", IIf(Session("empname") = Nothing, "", Session("empname")))
            crReportDocument.SetParameterValue("rpDateTime", dbac.fn_LocalDtTime(Session("offset"))) ''Selva-19-Dec-2011
            PurchaseReturnReportViewer.ReportSource = crReportDocument
            PurchaseReturnReportViewer.DataBind()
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
            crReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, "Purchase Return")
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
