Imports System.Data
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Partial Class Reports_RP_MachineDelivery
    Inherits System.Web.UI.Page
    Dim DsMDel As New DSMachineDelivery
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim strSQL As String
    Dim strdatime As String
    Dim intMDelID As Integer
    Dim strCompAddress As String = ""
    Dim strPhone As String = ""
    Dim strFax As String = ""
    Dim strEmail As String = ""
    Dim strTIN As String = ""
    Dim strCST As String = ""
    Dim strPhone1 As String = ""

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
        Dim ds As New System.Data.DataSet
        Dim strAmt As String = ""
        Dim dblAmt As Double = 0
        Dim ReportFileName As String
        Try
            intMDelID = Request.QueryString("MachineDeliveryID")
            strSQL = "RP_00071_S_MachineDelivery"
            strparam = dbac.fn_concat("MachineDeliveryID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intMDelID, 0)
            DsMDel.Clear()
            dbac.fn_ReportDataSet(strSQL, strparam, DsMDel, "MachineDelivery")
            If Not DsMDel Is Nothing Then
                If DsMDel.Tables("MachineDelivery").Rows.Count > 0 Then
                    If Not IsDBNull(DsMDel.Tables("MachineDelivery").Rows(0)("CAddress1")) Then strCompAddress = DsMDel.Tables("MachineDelivery").Rows(0)("CAddress1")
                    If Not IsDBNull(DsMDel.Tables("MachineDelivery").Rows(0)("CAddress2")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & DsMDel.Tables("MachineDelivery").Rows(0)("CAddress2")
                    End If
                    If Not IsDBNull(DsMDel.Tables("MachineDelivery").Rows(0)("CCity")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & DsMDel.Tables("MachineDelivery").Rows(0)("CCity")
                    End If
                    If Not IsDBNull(DsMDel.Tables("MachineDelivery").Rows(0)("CPincode")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & " - "
                        strCompAddress = strCompAddress & DsMDel.Tables("MachineDelivery").Rows(0)("CPincode")
                    End If

                    If Not IsDBNull(DsMDel.Tables("MachineDelivery").Rows(0)("CPhone1")) Then
                        strPhone = DsMDel.Tables("MachineDelivery").Rows(0)("CPhone1")
                    End If
                    If Not IsDBNull(DsMDel.Tables("MachineDelivery").Rows(0)("CPhone2")) Then
                        strPhone1 = DsMDel.Tables("MachineDelivery").Rows(0)("CPhone2")
                    End If


                    If Not IsDBNull(DsMDel.Tables("MachineDelivery").Rows(0)("CFax")) Then strFax = DsMDel.Tables("MachineDelivery").Rows(0)("CFax")
                    'If Not IsDBNull(DsMDel.Tables("MachineDelivery").Rows(0)("Email")) Then strEmail = DsMDel.Tables("MachineDelivery").Rows(0)("Email")
                    If Not IsDBNull(DsMDel.Tables("MachineDelivery").Rows(0)("CTIN")) Then strTIN = DsMDel.Tables("MachineDelivery").Rows(0)("CTIN")
                    If Not IsDBNull(DsMDel.Tables("MachineDelivery").Rows(0)("CCST")) Then strCST = DsMDel.Tables("MachineDelivery").Rows(0)("CCST")
                End If
            End If

            ReportFileName = Server.MapPath(".") & "\MachineDelivery.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(DsMDel)
            crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
            crReportDocument.SetParameterValue("rpCompPhone", strPhone)
            crReportDocument.SetParameterValue("rpCompPhone1", strPhone1)
            crReportDocument.SetParameterValue("rpCompFax", strFax)
            crReportDocument.SetParameterValue("rpCompTIN", strTIN)
            crReportDocument.SetParameterValue("rpCompCST", strCST)
            crReportDocument.SetParameterValue("rpExecName", IIf(Session("empname") = Nothing, "", Session("empname")))
            crReportDocument.SetParameterValue("rpDateTime", IIf(Session("offset") = Nothing, "", dbac.fn_LocalDtTime(Session("offset"))))
            crvMachineDelivery.ReportSource = crReportDocument
            crvMachineDelivery.DataBind()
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
            crReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, "Machine Delivery")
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
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

End Class
