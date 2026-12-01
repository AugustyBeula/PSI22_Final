Imports System.Data.SqlClient
Imports System.Data
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Partial Class Reports_RP_PostCostingPrint
    Inherits System.Web.UI.Page
    Dim dsID As New DS_PCItemDtl
    Dim dsRM As New DS_RMDtl
    Dim dsDtlRg As New DS_PCdtl
    Dim dsDtlLf As New DS_PCItmDtlLf
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim strSQL As String
    Dim strCompAddress As String = ""
    Dim strPhone As String = ""
    Dim strFax As String = ""
    Dim strEmail As String = ""
    Dim strPhone1 As String = ""
    Dim strTIN As String = ""
    Dim strCST As String = ""
    Dim strAdd1 As String = ""
    Dim strAdd2 As String = ""
    Dim strCity As String = ""
    Dim strPin As String = ""
    Dim strMob As String = ""
    Dim ds As New System.Data.DataSet
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()
    Dim ReportFileName As String
    Dim strJobID As String
    Dim dtParam() As String
    Dim intItemID As Integer

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            strJobID = Request.QueryString("flag")
            intItemID = Request.QueryString("ItemId")
            If strJobID > 1 Then
                sb_LoadReport()
                dispPDF()
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_LoadReport()

        Try
            strparam = ""
            dsID.Clear()
            dsRM.Clear()
            dsDtlRg.Clear()
            dsDtlLf.Clear()

            Dim OpandCldt As String
            OpandCldt = DateTime.Now
            strSQL = "sp_00014_postCostingItemDtl"
            strparam = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strJobID, 1)
            If Session("companynm") = Nothing Then
                strparam &= dbac.fn_concat("Companyname", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            Else
                strparam &= dbac.fn_concat("Companyname", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Session("companynm"), 1)
            End If
            strparam &= dbac.fn_concat("ItemId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intItemID, 0)
            dbac.fn_ReportDataSet(strSQL, strparam, dsID, "DT_PCItemDtl")

            strSQL = "sp_00015_postCostingRMDtl"
            strparam = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strJobID, 1)
            strparam &= dbac.fn_concat("ItemId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intItemID, 0)
            dbac.fn_ReportDataSet(strSQL, strparam, dsRM, "DT_RMDtl")

            strSQL = "sp_00016_PostCastingItemdtlRight"
            strparam = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strJobID, 1)
            strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, OpandCldt, 1)
            strparam &= dbac.fn_concat("ItemId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intItemID, 0)
            dbac.fn_ReportDataSet(strSQL, strparam, dsDtlRg, "DT_PCdtl")

            strSQL = "sp_00017_PostCastingItemDtlLeft"
            strparam = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strJobID, 1)
            strparam &= dbac.fn_concat("ItemId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intItemID, 0)
            dbac.fn_ReportDataSet(strSQL, strparam, dsDtlLf, "DT_PCItmDtlLf")



            If Not dsID Is Nothing Then
                If dsID.Tables(0).Rows.Count > 0 Then
                    If Not IsDBNull(dsID.Tables(0).Rows(0)("CAddress1")) Then
                        strCompAddress = dsID.Tables(0).Rows(0)("CAddress1")
                        strAdd1 = dsID.Tables(0).Rows(0)("CAddress1")
                    End If

                    If Not IsDBNull(dsID.Tables(0).Rows(0)("CAddress2")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & dsID.Tables(0).Rows(0)("CAddress2")
                        strAdd2 = dsID.Tables(0).Rows(0)("CAddress2")
                    End If
                    If Not IsDBNull(dsID.Tables(0).Rows(0)("CCity")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & dsID.Tables(0).Rows(0)("CCity")
                        strCity = dsID.Tables(0).Rows(0)("CCity")
                    End If
                    If Not IsDBNull(dsID.Tables(0).Rows(0)("CPincode")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & " - "
                        strCompAddress = strCompAddress & dsID.Tables(0).Rows(0)("CPincode")
                        strPin = dsID.Tables(0).Rows(0)("CPincode")
                    End If
                    If Not IsDBNull(dsID.Tables(0).Rows(0)("CMobile")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & " - "
                        strCompAddress = strCompAddress & dsID.Tables(0).Rows(0)("CMobile")
                        strMob = dsID.Tables(0).Rows(0)("CMobile")
                    End If

                    If Not IsDBNull(dsID.Tables(0).Rows(0)("CPhone1")) Then
                        strPhone = dsID.Tables(0).Rows(0)("CPhone1")
                    End If
                    If Not IsDBNull(dsID.Tables(0).Rows(0)("CPhone2")) Then
                        strPhone1 = dsID.Tables(0).Rows(0)("CPhone2")
                    End If
                    If Not IsDBNull(dsID.Tables(0).Rows(0)("CFax")) Then strFax = dsID.Tables(0).Rows(0)("CFax")
                    If Not IsDBNull(dsID.Tables(0).Rows(0)("CTIN")) Then strTIN = dsID.Tables(0).Rows(0)("CTIN")
                    If Not IsDBNull(dsID.Tables(0).Rows(0)("CCST")) Then strCST = dsID.Tables(0).Rows(0)("CCST")
                End If
            End If



            ReportFileName = Server.MapPath(".") & "\RP_PostCastingReport.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(dsID)
            crReportDocument.Subreports("RMDetail").SetDataSource(dsRM)
            crReportDocument.Subreports("ItemDtlLf").SetDataSource(dsDtlLf)
            crReportDocument.Subreports("ItemDtlRt").SetDataSource(dsDtlRg)
            crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
            crReportDocument.SetParameterValue("rpCompPhone", strPhone)
            crReportDocument.SetParameterValue("rpCompPhone1", strPhone1)
            crReportDocument.SetParameterValue("rpCompFax", strFax)
            crReportDocument.SetParameterValue("rpCompMob", strMob)
            crReportDocument.SetParameterValue("rpCompTIN", strTIN)
            crReportDocument.SetParameterValue("rpCompCST", strCST)
            crReportDocument.SetParameterValue("rpCity", strCity)
            crReportDocument.SetParameterValue("rpPin", strPin)
            crReportDocument.SetParameterValue("rpAdd1", strAdd1)
            crReportDocument.SetParameterValue("rpAdd2", strAdd2)
            crReportDocument.SetParameterValue("rpDateTime", IIf(Session("offset") = Nothing, "", dbac.fn_LocalDtTime(Session("offset"))))
            PostCastingReportViewer.ReportSource = crReportDocument
            PostCastingReportViewer.DataBind()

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
            crReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, "Post Costing")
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
