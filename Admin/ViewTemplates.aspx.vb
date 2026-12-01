Imports System.Data.SqlClient
Imports System.Configuration
Imports System.Data
Imports iTextSharp.text.pdf.AcroFields
Imports System.IO
Imports DevExpress.Web

Partial Class Admin_ViewTemplates
    Inherits System.Web.UI.Page
    Dim CurrentDate As String
    Dim dbac As New DBAccess.DBAccess
    Dim ds As New DataSet
    Dim strcon As String = ConfigurationManager.AppSettings("sqlConnection")
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If Not IsPostBack Then
            LoadFiles()       
        End If
    End Sub

    Private Sub LoadFiles()
        Dim strparam As String = ""
        Dim strSQL As String = ""
        '    strSQL = "USP_S_CreateTempVoucherList"
        ds = dbac.fn_sp_DataSet("USP_S_CreateTempVoucherList", strparam)
        '   dbac.fn_ReportDataSet(strSQL, strparam, ds, "Template")

        If Not ds Is Nothing Then
            gv_Templates.DataSource = ds.Tables(0)
            gv_Templates.DataBind()
        End If
      
        If gv_Templates.VisibleRowCount = 0 Then
            lblerrmsg.Text = "No file to Display !!!!!"
            lblerrmsg.Style.Add("color", "Black")
            lblerrmsg.CssClass = "lbl"
        End If
    End Sub

    Protected Sub gv_Templates_CustomButtonCallback(sender As Object, e As ASPxGridViewCustomButtonCallbackEventArgs)
        Try
            Dim grid As DevExpress.Web.ASPxGridView = CType(sender, DevExpress.Web.ASPxGridView)
            If e.ButtonID = "btnapply" Then
                Dim TemplateId As Integer = Convert.ToInt32(grid.GetRowValues(e.VisibleIndex, "TemplateId"))
                Dim strparam As String = ""
                strparam = dbac.fn_concat("TemplateId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, TemplateId, 0)
                ds = dbac.fn_sp_DataSet("USP_S_CreateTemplate", strparam)
                Session("Template") = ds
                grid.JSProperties("cpClosePopup") = True
            End If
        Catch ex As Exception
        End Try
    End Sub
End Class
