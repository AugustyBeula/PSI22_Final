Imports System.Data
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Partial Class Reports_RP_MachineReceipt
    Inherits System.Web.UI.Page
    Dim DsMR As New DSMachineReceipt
    Dim DsMRComplaints As New DSMRComplaints
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim strSQL As String
    Dim strSQLMRComplaints As String
    Dim strdatime As String
    Dim intMRID As Integer
    Dim strCompAddress As String = ""
    Dim strPhone As String = ""
    Dim strFax As String = ""
    Dim strEmail As String = ""
    Dim strTIN As String = ""
    Dim strCST As String = ""
    Dim totqty As Integer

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
            intMRID = Request.QueryString("MachineReceiptID")
            strSQL = "RP_00067_S_MachineReceipt"
            strSQLMRComplaints = "RP_00068_S_MRComplaints"
            strparam = dbac.fn_concat("MachineReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intMRID, 0)
            DsMR.Clear()
            dbac.fn_ReportDataSet(strSQL, strparam, DsMR, "MachineReceipt")
            dbac.fn_ReportDataSet(strSQLMRComplaints, strparam, DsMRComplaints, "MRComplaints")
            If Not DsMR Is Nothing Then
                If DsMR.Tables("MachineReceipt").Rows.Count > 0 Then
                    If Not IsDBNull(DsMR.Tables("MachineReceipt").Rows(0)("CAddress1")) Then strCompAddress = DsMR.Tables("MachineReceipt").Rows(0)("CAddress1")
                    If Not IsDBNull(DsMR.Tables("MachineReceipt").Rows(0)("CAddress2")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & DsMR.Tables("MachineReceipt").Rows(0)("CAddress2")
                    End If
                    If Not IsDBNull(DsMR.Tables("MachineReceipt").Rows(0)("CCity")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & DsMR.Tables("MachineReceipt").Rows(0)("CCity")
                    End If
                    If Not IsDBNull(DsMR.Tables("MachineReceipt").Rows(0)("CPincode")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & " - "
                        strCompAddress = strCompAddress & DsMR.Tables("MachineReceipt").Rows(0)("CPincode")
                    End If

                    If Not IsDBNull(DsMR.Tables("MachineReceipt").Rows(0)("CPhone1")) Then strPhone = DsMR.Tables("MachineReceipt").Rows(0)("CPhone1")
                    If Not IsDBNull(DsMR.Tables("MachineReceipt").Rows(0)("CFax")) Then strFax = DsMR.Tables("MachineReceipt").Rows(0)("CFax")

                    If Not IsDBNull(DsMR.Tables("MachineReceipt").Rows(0)("CTIN")) Then strTIN = DsMR.Tables("MachineReceipt").Rows(0)("CTIN")
                    If Not IsDBNull(DsMR.Tables("MachineReceipt").Rows(0)("CCST")) Then strCST = DsMR.Tables("MachineReceipt").Rows(0)("CCST")
                End If
            End If
            totqty = 0
            If Not DsMR Is Nothing Then
                totqty = DsMR.Tables("MachineReceipt").Rows.Count
            End If


            ReportFileName = Server.MapPath(".") & "\MachineReceipt.rpt"
            crReportDocument.Load(ReportFileName)
            For index As Integer = 0 To DsMR.Tables("MachineReceipt").Rows.Count - 1
                If Not String.IsNullOrEmpty(DsMR.Tables("MachineReceipt").Rows(index).Item("ImageFile").ToString) Then
                    LoadImage(DsMR.Tables("MachineReceipt").Rows(index), "Image", _
                    DsMR.Tables("MachineReceipt").Rows(index).Item("ImageFile").ToString)
                End If
            Next
            crReportDocument.SetDataSource(DsMR)
            crReportDocument.Subreports("MRComplaints").SetDataSource(DsMRComplaints)
            crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
            crReportDocument.SetParameterValue("rpCompPhone", strPhone)
            crReportDocument.SetParameterValue("rpCompFax", strFax)
            crReportDocument.SetParameterValue("rpCompTIN", strTIN)
            crReportDocument.SetParameterValue("rpCompCST", strCST)
            crReportDocument.SetParameterValue("Qty", totqty)
            crReportDocument.SetParameterValue("rpExecName", IIf(Session("empname") = Nothing, "", Session("empname")))
            crReportDocument.SetParameterValue("rpDateTime", IIf(Session("offset") = Nothing, "", dbac.fn_LocalDtTime(Session("offset"))))
            crvMachineReceipt.ReportSource = crReportDocument
            crvMachineReceipt.DataBind()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub dispPDF()
        Response.Buffer = False
        Response.ClearContent()
        Response.ClearHeaders()
        Try
            'crReportDocument.PrintOptions.PaperSize = PaperSize.PaperFanfoldStdGerman
            crReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, "MRN")
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub
    Private Sub AddImageColumn(ByVal objDataTable As DataTable, ByVal strFieldName As String)
        Try
            'create the column to hold the binary image
            Dim objDataColumn As DataColumn = New DataColumn(strFieldName, Type.GetType("System.Byte[]"))
            objDataTable.Columns.Add(objDataColumn)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub
    Private Sub LoadImage(ByVal objDataRow As DataRow, ByVal strImageField As String, ByVal FilePath As String)
        Try
            Dim fs As System.IO.FileStream = New System.IO.FileStream(Server.MapPath("../images/") & FilePath, System.IO.FileMode.Open, System.IO.FileAccess.Read)
            Dim Image() As Byte = New Byte(fs.Length) {}
            fs.Read(Image, 0, CType(fs.Length, Integer))
            fs.Close()
            objDataRow(strImageField) = Image
        Catch ex As Exception
            Throw New Exception(ex.Message)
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
