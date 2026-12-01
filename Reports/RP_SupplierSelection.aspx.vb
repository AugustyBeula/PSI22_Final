Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared

Partial Class Reports_RP_SupplierSelection
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim dsSupSelect As New DSSupplierRegister
    Dim ds As DataSet
    Dim strParam As String = ""
    Dim strSupplier As String = ""
    Dim cryReportDocument As New ReportDocument
    Dim strReportFilePath As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            'If Not Request.QueryString("ID") Is Nothing Then
            '    strSupplier = Request.QueryString("ID")
            'Else
            '    strSupplier = ""
            'End If
            strSupplier = CType(Session("Supid"), String)
            sb_LoadReport()
            dispPDF()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_LoadReport()
        Try
            If strSupplier <> "" Then
                strParam = dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strSupplier, 0)
                dsSupSelect.Clear()
                ds = dbac.fn_ReportDataSet("SP_00328_s_SuppliersSelection_Evaluation", strParam, dsSupSelect, "DT_Suppliers")
            End If
            strReportFilePath = Server.MapPath(".") & "\SupplierSelection.rpt"
            cryReportDocument = New ReportDocument
            cryReportDocument.Load(strReportFilePath)
            cryReportDocument.SetDataSource(dsSupSelect.Tables("DT_Suppliers"))
            cryReportDocument.Subreports("Contact").SetDataSource(dsSupSelect.Tables("DT_Suppliers1"))


            Dim strContact As String = ""
            If dsSupSelect.Tables("DT_Suppliers1").Rows.Count <> 0 Then
                If Not (dsSupSelect.Tables("DT_Suppliers1").Rows(0)("ContactName") = "" Or dsSupSelect.Tables("DT_Suppliers1").Rows(0)("ContactName") Is Nothing) Then
                    strContact = dsSupSelect.Tables("DT_Suppliers1").Rows(0)("ContactName")
                Else
                    strContact = ""
                End If
            End If



            'For index As Integer = 0 To dsSupSelect.Tables("DT_Suppliers1").Rows.Count - 1
            '    If Not String.IsNullOrEmpty(dsSupSelect.Tables("DT_Suppliers1").Rows(index)("ContactName").ToString) Then
            '        If strContact = "" Then
            '            strContact = dsSupSelect.Tables("DT_Suppliers1").Rows(index)("ContactName")
            '        Else
            '            strContact = strContact + "," + dsSupSelect.Tables("DT_Suppliers1").Rows(index)("ContactName")
            '        End If
            '    End If
            'Next

            cryReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", UCase(Session("companynm"))))
            cryReportDocument.SetParameterValue("ContName", strContact)

            crvSupplierSelection.ReportSource = cryReportDocument
            crvSupplierSelection.DataBind()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Try
            cryReportDocument.Close()
            cryReportDocument.Dispose()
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
            cryReportDocument.PrintOptions.PaperSize = PaperSize.PaperFanfoldStdGerman
            cryReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, "SupplierSelection")
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub
End Class
