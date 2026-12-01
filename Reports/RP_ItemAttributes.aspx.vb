Imports System.Data.SqlClient
Imports System.Data
Partial Class Reports_RP_ItemAttributes
    Inherits System.Web.UI.Page

    Dim DsItemAttrib As New DSItemAttributesReg
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim alstrSQL As String
    Dim strdatime As String
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()

    Private Sub sb_LoadReport()
        alstrSQL = "RP_00108_s_ItemAttributesReg"
        'Session("companynm") = "GKTEX"        
        strparam = dbac.fn_concat("AttributeGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.txtAttributeGroup.Text, 1)
        strparam &= dbac.fn_concat("AttributeName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.txtAttributeName.Text, 0)
        Dim ds As New System.Data.DataSet
        Dim ReportFileName As String
        Try
            dbac.fn_ReportDataSet(alstrSQL, strparam, DsItemAttrib, "ItemAttributes")

            ReportFileName = Server.MapPath(".") & "\ItemAttributes.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(DsItemAttrib)
            CRVItemAttributes.ReportSource = crReportDocument

            CRVItemAttributes.DataBind()
            Dim strFilter As String
            strFilter = ""
            If Me.txtAttributeGroup.Text.Trim.Length > 0 Then
                strFilter = "Attribute Group: " + Me.txtAttributeGroup.Text.Trim + "*"
            End If
            If Me.txtAttributeName.Text.Trim.Length > 0 Then
                strFilter += "  Attribute Name: " + Me.txtAttributeName.Text.Trim + "*"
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
