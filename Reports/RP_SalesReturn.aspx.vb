Imports System.Data.SqlClient
Imports System.Data
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.Net

Partial Class Reports_RP_SalesReturn
    Inherits System.Web.UI.Page
    Dim dsSR As New DSSalesReturn
    Dim dsSRT As New RP_SalesReturnOC
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim strSQLSR As String
    Dim strSQLSRTax As String
    Dim strSQLSROther As String
    Dim strdatime As String
    Dim intSalesReturnID As Integer
    Dim strCompAddress As String = ""
    Dim strPhone As String = ""
    Dim strFax As String = ""
    Dim strEmail As String = ""
    Dim strTIN As String = ""
    Dim strCST As String = ""
    Dim strsqlparam As String
    Dim StrSQLTaxOC As String = ""
    Dim isGST As Integer
    Dim strSQLSROthercharges As String = ""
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
            Dim strAmt As String = ""
            Dim dblAmt As Double = 0

            intSalesReturnID = Request.QueryString("SaleReturnID")
            isGST = Request.QueryString("IsGst")

            strSQLSR = "RP_00043_S_SalesReturn"
            strSQLSRTax = "RP_00044_S_SalesReturnTax"
            strSQLSROther = "USP_S_10067_SalesReturnOther"
            strSQLSROthercharges = "RP_00045_S_SalesReturnOther"
            StrSQLTaxOC = "USP_S_10066_SalesReturnOC"

            strsqlparam = dbac.fn_concat("SaleReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intSalesReturnID, 1)
            strsqlparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 0)

            strparam = dbac.fn_concat("SaleReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intSalesReturnID, 0)

            'Dim dsSR As New System.Data.DataSet
            Dim ReportFileName As String
            dsSR.Clear()
            dbac.fn_ReportDataSet(strSQLSR, strsqlparam, dsSR, "SalesReturn")
            dbac.fn_ReportDataSet(strSQLSRTax, strparam, dsSR, "SalesReturnTax")
            If isGST = 1 Then
                dbac.fn_ReportDataSet(strSQLSROther, strparam, dsSR, "SalesReturnOther")
                dbac.fn_ReportDataSet(StrSQLTaxOC, strparam, dsSRT, "SalesReturnTaxOC")
            Else
                dbac.fn_ReportDataSet(strSQLSROthercharges, strparam, dsSR, "SalesReturnOther")
            End If

            If isGST = 1 Then
                ReportFileName = Server.MapPath(".") & "\SalesReturnGST.rpt"
            Else
                ReportFileName = Server.MapPath(".") & "\SalesReturn.rpt"
            End If

            Dim dsoption As New System.Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList

            astrData.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleEnum.GSTR.QRCodeGeneration, 0))
            astrSql.Add("SP_00502_S_GetKeyOptions")
            astrNme.Add("QRCode")

            dsoption = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
            Dim strQRGenerateLink As String = ""
            If Not dsoption Is Nothing Then
                If dsoption.Tables.Count > 0 Then
                    If dsoption.Tables("QRCode").Rows.Count > 0 Then
                        strQRGenerateLink = dsoption.Tables("QRCode").Rows(0)("Value")
                    End If
                End If
            End If

            Dim wc As New WebClient
            If Not IsDBNull(dsSR.Tables("SalesReturn").Rows(0)("SignedQRCode")) Then
                If dsSR.Tables("SalesReturn").Rows(0)("SignedQRCode") > "" Then
                    Dim strFileName As String = Server.MapPath("~\QRCodeFiles\SRQRCode_" & dsSR.Tables("SalesReturn").Rows(0)("SaleReturnID") & "_" & dsSR.Tables("SalesReturn").Rows(0)("CusGST") & ".png")

                    wc.DownloadFile(strQRGenerateLink & "?QRCode=" & dsSR.Tables("SalesReturn").Rows(0)("SignedQRCode"), strFileName)

                    For index As Integer = 0 To dsSR.Tables("SalesReturn").Rows.Count - 1
                        LoadImage(dsSR.Tables("SalesReturn").Rows(index), "Image", strFileName)
                    Next
                End If
            End If


            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(dsSR.Tables("SalesReturn"))
            crReportDocument.Subreports("SalesReturnTax.rpt").SetDataSource(dsSR.Tables("SalesReturnTax"))
            crReportDocument.Subreports("SalesReturnOthers.rpt").SetDataSource(dsSR.Tables("SalesReturnOther"))
            If isGST = 1 Then
                crReportDocument.Subreports("SalesReturnTaxable").SetDataSource(dsSRT.Tables("SalesReturnTaxOC"))
            End If

            dblAmt = dsSR.Tables("SalesReturn").Rows(0)("GrandTotalAmount")

            Try
                strAmt = dbac.gWords(Math.Round(dblAmt, 2))
            Catch exx As Exception
                strAmt = ""
            End Try
            strAmt = "Rupees    :" & " " & strAmt
            If Not dsSR Is Nothing Then
                If dsSR.Tables("SalesReturn").Rows.Count > 0 Then
                    If Not IsDBNull(dsSR.Tables("SalesReturn").Rows(0)("CAddress1")) Then
                        strCompAddress = dsSR.Tables("SalesReturn").Rows(0)("CAddress1")
                        If Not IsDBNull(dsSR.Tables("SalesReturn").Rows(0)("CAddress2")) Then
                            If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                            strCompAddress = strCompAddress & dsSR.Tables("SalesReturn").Rows(0)("CAddress2")
                        End If
                        If Not IsDBNull(dsSR.Tables("SalesReturn").Rows(0)("CCity")) Then
                            If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                            strCompAddress = strCompAddress & dsSR.Tables("SalesReturn").Rows(0)("CCity")
                        End If
                        If Not IsDBNull(dsSR.Tables("SalesReturn").Rows(0)("CPincode")) Then
                            If strCompAddress > "" Then strCompAddress = strCompAddress & " - "
                            strCompAddress = strCompAddress & dsSR.Tables("SalesReturn").Rows(0)("CPincode")
                        End If

                        If Not IsDBNull(dsSR.Tables("SalesReturn").Rows(0)("CPhone1")) Then strPhone = dsSR.Tables("SalesReturn").Rows(0)("CPhone1")
                        If Not IsDBNull(dsSR.Tables("SalesReturn").Rows(0)("CFax")) Then strFax = dsSR.Tables("SalesReturn").Rows(0)("CFax")

                        If Not IsDBNull(dsSR.Tables("SalesReturn").Rows(0)("CTIN")) Then strTIN = dsSR.Tables("SalesReturn").Rows(0)("CTIN")
                        If Not IsDBNull(dsSR.Tables("SalesReturn").Rows(0)("CCST")) Then strCST = dsSR.Tables("SalesReturn").Rows(0)("CCST")
                    End If
                End If
            End If
            crReportDocument.SetParameterValue("AmtInword", strAmt)

            If isGST = 1 Then
                Dim TaxOtherAmount As Double = 0
                If dsSRT.Tables("SalesReturnTaxOC").Rows.Count > 0 Then
                    For i As Integer = 0 To dsSRT.Tables("SalesReturnTaxOC").Rows.Count - 1
                        TaxOtherAmount = TaxOtherAmount + dsSRT.Tables("SalesReturnTaxOC").Rows(i)("Amount")
                    Next
                End If
                crReportDocument.SetParameterValue("TaxOtherAmount", TaxOtherAmount)
            End If

            crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("RepDateTime", strdatime)
            crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
            crReportDocument.SetParameterValue("rpCompPhone", strPhone)
            crReportDocument.SetParameterValue("rpCompFax", strFax)
            crReportDocument.SetParameterValue("rpCompTIN", strTIN)
            crReportDocument.SetParameterValue("rpCompCST", strCST)
            crReportDocument.SetParameterValue("rpExecName", IIf(Session("empname") = Nothing, "", Session("empname")))
            crReportDocument.SetParameterValue("rpDateTime", dbac.fn_LocalDtTime(Session("offset"))) ''Selva-19-Dec-2011
            crvSalesReturn.ReportSource = crReportDocument
            crvSalesReturn.DataBind()

            Dim directory As New DirectoryInfo(Server.MapPath("~\QRCodeFiles\"))
            For Each file As FileInfo In directory.GetFiles()
                If file.Extension.ToLower().Equals(".png") Then
                    file.Delete()
                End If
            Next

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub crvSalesReturn_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles crvSalesReturn.Init

    End Sub
    Public Sub dispPDF()
        Response.Buffer = False
        Response.ClearContent()
        Response.ClearHeaders()
        Try
            crReportDocument.PrintOptions.PaperSize = PaperSize.PaperFanfoldStdGerman
            crReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, "Sales Return")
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

    Private Sub LoadImage(ByVal objDataRow As DataRow, ByVal strImageField As String, ByVal FilePath As String)
        Try
            Dim fs As System.IO.FileStream = New System.IO.FileStream(FilePath, System.IO.FileMode.Open, System.IO.FileAccess.Read)
            Dim Image() As Byte = New Byte(fs.Length) {}
            fs.Read(Image, 0, CType(fs.Length, Integer))
            fs.Close()
            objDataRow(strImageField) = Image
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

End Class
