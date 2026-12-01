Imports System.Data.SqlClient
Imports System.Data
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Partial Class Reports_RP_ItemConvertion
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim dsICS As New DSItemConvSource
    Dim dsICD As New DSItemConvDestination
    Dim dsICDc As New DSItemConvDetach
    Dim dsICA As New DSItemConvAttach
    Dim strparam As String
    Dim strdatime As String
    Dim strSQLS, strSQLD, strSQLDc, strSQLA As String
    Dim uintItmConvID As UInteger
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
    Public Sub sb_LoadReport()
        Try
            Dim ReportFileName As String
            strparam = ""
            strSQLS = "RP_000164_IC_SourceItem"
            strSQLD = "RP_000165_IC_DestinationItem"
            strSQLDc = "RP_000166_IC_DetachItem"
            strSQLA = "RP_000167_IC_AttachItem"
            uintItmConvID = Request.QueryString("ItemConvID")
            If Session("companynm") = Nothing Then
                strparam = dbac.fn_concat("Companyname", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            Else
                strparam = dbac.fn_concat("Companyname", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Session("companynm"), 1)
            End If
            strparam &= dbac.fn_concat("ItemConvertionID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, uintItmConvID, 0)
            dbac.fn_ReportDataSet(strSQLS, strparam, dsICS, "DTItemConvSource")
            strparam = ""
            strparam = dbac.fn_concat("ItemConvertionID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, uintItmConvID, 0)
            dbac.fn_ReportDataSet(strSQLD, strparam, dsICD, "DT_ItemConvDest")
            dbac.fn_ReportDataSet(strSQLDc, strparam, dsICDc, "DT_ItemConvDetach")
            dbac.fn_ReportDataSet(strSQLA, strparam, dsICA, "DT_ItemConvAttach")
            If Not dsICS Is Nothing Then
                If dsICS.Tables("DTItemConvSource").Rows.Count > 0 Then
                    If Not IsDBNull(dsICS.Tables("DTItemConvSource").Rows(0)("CAddress1")) Then strCompAddress = dsICS.Tables("DTItemConvSource").Rows(0)("CAddress1")
                    If Not IsDBNull(dsICS.Tables("DTItemConvSource").Rows(0)("CAddress2")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & dsICS.Tables("DTItemConvSource").Rows(0)("CAddress2")
                    End If
                    If Not IsDBNull(dsICS.Tables("DTItemConvSource").Rows(0)("CCity")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & dsICS.Tables("DTItemConvSource").Rows(0)("CCity")
                    End If
                    If Not IsDBNull(dsICS.Tables("DTItemConvSource").Rows(0)("CPincode")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & " - "
                        strCompAddress = strCompAddress & dsICS.Tables("DTItemConvSource").Rows(0)("CPincode")
                    End If

                    If Not IsDBNull(dsICS.Tables("DTItemConvSource").Rows(0)("CPhone1")) Then
                        strPhone = dsICS.Tables("DTItemConvSource").Rows(0)("CPhone1")
                    End If
                    If Not IsDBNull(dsICS.Tables("DTItemConvSource").Rows(0)("CPhone2")) Then
                        strPhone1 = dsICS.Tables("DTItemConvSource").Rows(0)("CPhone2")
                    End If


                    If Not IsDBNull(dsICS.Tables("DTItemConvSource").Rows(0)("CFax")) Then strFax = dsICS.Tables("DTItemConvSource").Rows(0)("CFax")
                    If Not IsDBNull(dsICS.Tables("DTItemConvSource").Rows(0)("CTIN")) Then strTIN = dsICS.Tables("DTItemConvSource").Rows(0)("CTIN")
                    If Not IsDBNull(dsICS.Tables("DTItemConvSource").Rows(0)("CCST")) Then strCST = dsICS.Tables("DTItemConvSource").Rows(0)("CCST")
                End If
            End If
            ReportFileName = Server.MapPath(".") & "\ItemConvertion.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(dsICS)
            crReportDocument.Subreports("Destination").SetDataSource(dsICD)
            crReportDocument.Subreports("Detach").SetDataSource(dsICDc)
            crReportDocument.Subreports("Attach").SetDataSource(dsICA)
            'Set Parameters to rpt
            crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
            crReportDocument.SetParameterValue("rpCompPhone", strPhone)
            crReportDocument.SetParameterValue("rpCompPhone1", strPhone1)
            crReportDocument.SetParameterValue("rpCompFax", strFax)
            crReportDocument.SetParameterValue("rpCompTIN", strTIN)
            crReportDocument.SetParameterValue("rpCompCST", strCST)
            crReportDocument.SetParameterValue("rpExecName", IIf(Session("empname") = Nothing, "", Session("empname")))
            crReportDocument.SetParameterValue("rpDateTime", dbac.fn_LocalDtTime(Session("offset")))
            ItemConvertionReportViewer.ReportSource = crReportDocument
            ItemConvertionReportViewer.DataBind()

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
            crReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, "Item Conversion")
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
