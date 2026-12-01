Imports System.Data
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Partial Class Reports_RP_DcPurchase
    Inherits System.Web.UI.Page
    Dim DsDCP As New DSDcPurchase
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim strSQL As String
    Dim strdatime As String
    Dim intDcPurchaseID As Integer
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
            strSQL = "RP_00041_S_DcPurchase"
            intDcPurchaseID = Request.QueryString("DcPurchaseID")
            strparam = dbac.fn_concat("DcPurchaseID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intDcPurchaseID, 1)            
            If Session("companynm") = Nothing Then
                strparam &= dbac.fn_concat("Companyname", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            Else
                strparam &= dbac.fn_concat("Companyname", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Session("companynm"), 1)
            End If
            strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 0)

            Dim ds As New System.Data.DataSet
            Dim ReportFileName As String
            Dim dblgrandtotal As Double
            Dim strgrandtotal As String
            dbac.fn_ReportDataSet(strSQL, strparam, DsDCP, "RP_00041_S_DcPurchase")


            ReportFileName = Server.MapPath(".") & "\DCPurchase.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(DsDCP)
            dblgrandtotal = CDbl(DsDCP.Tables(0).Rows(0)("TotalAmount"))
            Try
                strgrandtotal = dbac.gWords(dblgrandtotal)
            Catch ex As Exception
                strgrandtotal = ""
            End Try
            If Not DsDCP Is Nothing Then
                If DsDCP.Tables("RP_00041_S_DcPurchase").Rows.Count > 0 Then
                    If Not IsDBNull(DsDCP.Tables("RP_00041_S_DcPurchase").Rows(0)("CAddress1")) Then strCompAddress = DsDCP.Tables("RP_00041_S_DcPurchase").Rows(0)("CAddress1")
                    If Not IsDBNull(DsDCP.Tables("RP_00041_S_DcPurchase").Rows(0)("CAddress2")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & DsDCP.Tables("RP_00041_S_DcPurchase").Rows(0)("CAddress2")
                    End If
                    If Not IsDBNull(DsDCP.Tables("RP_00041_S_DcPurchase").Rows(0)("CCity")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & DsDCP.Tables("RP_00041_S_DcPurchase").Rows(0)("CCity")
                    End If
                    If Not IsDBNull(DsDCP.Tables("RP_00041_S_DcPurchase").Rows(0)("CPincode")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & " - "
                        strCompAddress = strCompAddress & DsDCP.Tables("RP_00041_S_DcPurchase").Rows(0)("CPincode")
                    End If

                    If Not IsDBNull(DsDCP.Tables("RP_00041_S_DcPurchase").Rows(0)("CPhone1")) Then
                        strPhone = DsDCP.Tables("RP_00041_S_DcPurchase").Rows(0)("CPhone1")
                    End If
                    If Not IsDBNull(DsDCP.Tables("RP_00041_S_DcPurchase").Rows(0)("CPhone2")) Then
                        strPhone1 = DsDCP.Tables("RP_00041_S_DcPurchase").Rows(0)("CPhone2")
                    End If


                    If Not IsDBNull(DsDCP.Tables("RP_00041_S_DcPurchase").Rows(0)("CFax")) Then strFax = DsDCP.Tables("RP_00041_S_DcPurchase").Rows(0)("CFax")
                    'If Not IsDBNull(DsDCP.Tables("RP_00041_S_DcPurchase").Rows(0)("Email")) Then strEmail = DsDCP.Tables("RP_00041_S_DcPurchase").Rows(0)("Email")
                    If Not IsDBNull(DsDCP.Tables("RP_00041_S_DcPurchase").Rows(0)("CTIN")) Then strTIN = DsDCP.Tables("RP_00041_S_DcPurchase").Rows(0)("CTIN")
                    If Not IsDBNull(DsDCP.Tables("RP_00041_S_DcPurchase").Rows(0)("CCST")) Then strCST = DsDCP.Tables("RP_00041_S_DcPurchase").Rows(0)("CCST")
                End If
            End If

            crReportDocument.SetParameterValue("AmountInWords", strgrandtotal)
            crReportDocument.SetParameterValue("GrTotal", dblgrandtotal)
            If Session("Companynm") = Nothing Then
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
            crReportDocument.SetParameterValue("rpDateTime", dbac.fn_LocalDtTime(Session("offset")))
            DCPurchaseReportViewer.ReportSource = crReportDocument
            DCPurchaseReportViewer.DataBind()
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
            crReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, "DC Purchase")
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