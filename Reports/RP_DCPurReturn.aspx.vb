Option Explicit On
Imports System.Data
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Partial Class Reports_RP_DCPurReturn
    Inherits System.Web.UI.Page
    Dim DsDcPurRet As New DSDCPurchaseReturn
    Dim dbac As New DBAccess.DBAccess
    Dim strParam As String
    Dim strSQL As String
    Dim strData As Int16
    Dim dblAmount As Double
    Dim dblGrandTotal As String
    Dim strGrandTotal As String
    Dim intDcPurchaseReturnID As Integer
    Dim strCompAddress As String = ""
    Dim strPhone As String = ""
    Dim strFax As String = ""
    Dim strEmail As String = ""
    Dim strTIN As String = ""
    Dim strCST As String = ""
    Dim strPhone1 As String = ""
    Dim crReportDocument As New ReportDocument()
    Private Sub sb_LoadReport()
        Try
            intDcPurchaseReturnID = Request.QueryString("DcPurchaseReturnID")
            strSQL = "RP_00049_S_DcPurchaseReturn"
            strparam = dbac.fn_concat("DcPurchaseReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intDcPurchaseReturnID, 1)
            If Session("companynm") = Nothing Then
                strParam &= dbac.fn_concat("Companyname", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            Else
                strParam &= dbac.fn_concat("Companyname", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Session("companynm"), 1)

            End If
            strParam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Session("FinYear"), 0)
            Dim ds As New System.Data.DataSet
            Dim ReportFileName As String
            DsDcPurRet.Clear()
            dbac.fn_ReportDataSet(strSQL, strparam, DsDcPurRet, "RP_00049_S_DcPurchaseReturn")

            ReportFileName = Server.MapPath(".") & "\DcPurchaseReturn.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(DsDcPurRet)
           
            If Session("companynm") = Nothing Then
                crReportDocument.SetParameterValue("CompName", "")
            Else
                crReportDocument.SetParameterValue("CompName", Session("companynm"))
            End If
            dblGrandTotal = 0
            strGrandTotal = ""
            If DsDcPurRet.Tables(0).Rows.Count > 0 Then
                dblgrandtotal = DsDcPurRet.Tables(0).Rows(0)("TotalAmount")
            End If
            Try
                strGrandTotal = dbac.gWords(dblGrandTotal)
            Catch
            End Try
            If Not DsDcPurRet Is Nothing Then
                If DsDcPurRet.Tables(0).Rows.Count > 0 Then
                    If Not IsDBNull(DsDcPurRet.Tables(0).Rows(0)("CAddress1")) Then strCompAddress = DsDcPurRet.Tables(0).Rows(0)("CAddress1")
                    If Not IsDBNull(DsDcPurRet.Tables(0).Rows(0)("CAddress2")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & DsDcPurRet.Tables(0).Rows(0)("CAddress2")
                    End If
                    If Not IsDBNull(DsDcPurRet.Tables(0).Rows(0)("CCity")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & DsDcPurRet.Tables(0).Rows(0)("CCity")
                    End If
                    If Not IsDBNull(DsDcPurRet.Tables(0).Rows(0)("CPincode")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & " - "
                        strCompAddress = strCompAddress & DsDcPurRet.Tables(0).Rows(0)("CPincode")
                    End If

                    If Not IsDBNull(DsDcPurRet.Tables(0).Rows(0)("CPhone1")) Then
                        strPhone = DsDcPurRet.Tables(0).Rows(0)("CPhone1")
                    End If
                    If Not IsDBNull(DsDcPurRet.Tables(0).Rows(0)("CPhone2")) Then
                        strPhone1 = DsDcPurRet.Tables(0).Rows(0)("CPhone2")
                    End If


                    If Not IsDBNull(DsDcPurRet.Tables(0).Rows(0)("CFax")) Then strFax = DsDcPurRet.Tables(0).Rows(0)("CFax")
                    'If Not IsDBNull(DsDcPurRet.Tables(0).Rows(0)("Email")) Then strEmail = DsDcPurRet.Tables(0).Rows(0)("Email")
                    If Not IsDBNull(DsDcPurRet.Tables(0).Rows(0)("CTIN")) Then strTIN = DsDcPurRet.Tables(0).Rows(0)("CTIN")
                    If Not IsDBNull(DsDcPurRet.Tables(0).Rows(0)("CCST")) Then strCST = DsDcPurRet.Tables(0).Rows(0)("CCST")
                End If
            End If
            crReportDocument.SetParameterValue("GrTotal", dblGrandTotal)
            crReportDocument.SetParameterValue("AmountInWords", strGrandTotal)
            crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
            crReportDocument.SetParameterValue("rpCompPhone", strPhone)
            crReportDocument.SetParameterValue("rpCompPhone1", strPhone1)
            crReportDocument.SetParameterValue("rpCompFax", strFax)
            crReportDocument.SetParameterValue("rpCompTIN", strTIN)
            crReportDocument.SetParameterValue("rpCompCST", strCST)
            crReportDocument.SetParameterValue("rpExecName", IIf(Session("empname") = Nothing, "", Session("empname")))
            crReportDocument.SetParameterValue("rpDateTime", dbac.fn_LocalDtTime(Session("offset")))
            DCPurchaseReturnReportViewer.ReportSource = crReportDocument
            DCPurchaseReturnReportViewer.DataBind()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub


  
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            sb_LoadReport()
            dispPDF()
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
            crReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, "DC Purchase Return")
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub
End Class
