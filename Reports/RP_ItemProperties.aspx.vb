Imports System.Data.SqlClient
Imports System.Data

Partial Class Reports_RP_ItemProperties
    Inherits System.Web.UI.Page
    Dim DsIPMain As New DSItemPropertiesMain
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim alstrSQL As String
    Dim strdatime As String

    Private Sub sb_LoadReport()
        alstrSQL = "RP_00024_S_ItemProperties"
        'Session("companynm") = "GKTEX"
        strparam = "@test$200$1"
        strparam = dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.txtPropertyGroup.Text, 1)
        strparam &= dbac.fn_concat("PropertyName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.txtPropertyName.Text, 0)
        Dim ds As New System.Data.DataSet
        Dim ReportFileName As String
        Try
            dbac.fn_ReportDataSet(alstrSQL, strparam, DsIPMain, "aItemProperties")
            Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()
            ReportFileName = Server.MapPath(".") & "\ItemProperties.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(DsIPMain)
            CRVItemProperties.ReportSource = crReportDocument
            crReportDocument.VerifyDatabase()
            CRVItemProperties.DataBind()
            'CRVItemProperties.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
            'CRVItemProperties.SeparatePages = False
            Dim strFilter As String
            strFilter = ""
            If Me.txtPropertyGroup.Text.Trim.Length > 0 Then
                strFilter = "Property Group: " + Me.txtPropertyGroup.Text.Trim + "*"
            End If
            If Me.txtPropertyName.Text.Trim.Length > 0 Then
                strFilter += "  Property Name: " + Me.txtPropertyName.Text.Trim + "*"
            End If
            crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("ReportDateTime", strdatime)
            crReportDocument.SetParameterValue("rpFilter", strFilter)

        Catch Ex As Exception            
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            strdatime = dbac.fn_LocalDt(Session("offset"))
            If Not Page.IsPostBack Then
            End If
            sb_LoadReport()
        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub
End Class
