Imports System.Data
Imports System.Data.SqlClient
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Partial Class Reports_RP_JobCardNewPrint
    Inherits System.Web.UI.Page
    Dim JobID As Integer
    Dim strparam As String
    Dim strSQL As String
    Dim DS_JobCard As New DS_JobCardPrint
    Dim crReportDocument As New ReportDocument
    Dim ReportFileName As String
    Dim dbac As New DBAccess.DBAccess
    Dim StageID As Int32
    Dim DS_Stage As New DataSet

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            If Not Request.QueryString("ID") Is Nothing Then
                JobID = Request.QueryString("ID")
            End If
            If Not Request.QueryString("StageID") Is Nothing Then
                StageID = Request.QueryString("StageID")
            End If
           

            If Not IsPostBack Then
                FillDataSet()
                sb_LoadReport()
                dispPDF()

            End If
        Catch ex As Exception


            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Private Sub FillDataSet()
        Dim Ds As New DataSet
        

        strparam = ""
        strparam &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, JobID, 1)
        If Not Request.QueryString("StageID") Is Nothing Then
            strparam &= dbac.fn_concat("StageID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, StageID, 0)
        Else
            strparam &= dbac.fn_concat("StageID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)
        End If

        strSQL = "RP_10479_S_JobCardMaster"
        dbac.fn_ReportDataSet(strSQL, strparam, DS_JobCard, "DT_JobCardMaster")

        strparam = ""
        strparam &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, JobID, 1)
        If Not Request.QueryString("StageID") Is Nothing Then
            strparam &= dbac.fn_concat("StageID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, StageID, 1)
        Else
            strparam &= dbac.fn_concat("StageID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        End If

        strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("Finyear"), 0)
        strSQL = "RP_10484_S_JobCardDetail"
        dbac.fn_ReportDataSet(strSQL, strparam, DS_JobCard, "DT_JobCard")

        strparam = ""
        strparam &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, JobID, 0)
        strSQL = "RP_10485_S_JobCardItemDetail"
        dbac.fn_ReportDataSet(strSQL, strparam, DS_JobCard, "DT_JobCardItemDetail")


    End Sub
    Private Sub sb_LoadReport()
        Try
            ReportFileName = Server.MapPath(".") & "\RP_JobCardPrint.rpt"
            crReportDocument = New ReportDocument
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(DS_JobCard)
            crReportDocument.Subreports("Item").SetDataSource(DS_JobCard.Tables("DT_JobCardItemDetail"))
            crReportDocument.Subreports("JobCardItempDetail").SetDataSource(DS_JobCard.Tables("DT_JobCardItemDetail"))
            crReportDocument.Subreports("Production@").SetDataSource(DS_JobCard.Tables("DT_JobCardMaster"))
            crReportDocument.Subreports("JobCardStage").SetDataSource(DS_JobCard.Tables("DT_JobCardMaster"))
            crReportDocument.Subreports("JobCardUWTotalQty").SetDataSource(DS_JobCard.Tables("DT_JobCard1"))
            crReportDocument.SetParameterValue("rpCompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("rpExecName", IIf(Session("empname") = Nothing, "", Session("empname")))
            crReportDocument.SetParameterValue("rpDateTime", dbac.fn_LocalDtTime(Session("offset")))
            crvJobCard.ReportSource = crReportDocument
            crvJobCard.DataBind()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Public Sub dispPDF()
        Response.Buffer = False
        Response.ClearContent()
        Response.ClearHeaders()
        Try

            'crReportDocument.PrintOptions.PaperSize = PaperSize.PaperFanfoldStdGerman
            crReportDocument.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, "Job Card")

        Catch ex As Exception

            lblErrMsg.Text = ex.Message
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
