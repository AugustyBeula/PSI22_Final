Imports System
Imports System.Data
Imports System.Configuration
Imports System.Collections
Imports System.Web
Imports System.Web.Security
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.Web.UI.WebControls.WebParts
Imports System.Web.UI.HtmlControls
Imports System.Xml
Imports System.Data.SqlClient
Imports System.IO
Imports DevExpress.Web.ASPxGridView
Imports DevExpress.Web
Imports System.Reflection
Partial Class FA_LedgerList
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim dtEscalateReason As New DataTable
    Dim strcon As String = ConfigurationManager.AppSettings("sqlConnection")
    Dim strParam As String = ""
    Dim astrData As New ArrayList
    Dim astrSql As New ArrayList
    Dim astrNme As New ArrayList
    Dim ds As New DataSet

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        'If Not Page.IsPostBack Then
        If Session("TGCheck") = "1" Then
            hidListDark.Value = Session("TGCheck")
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript>fnLedgerListPage();</script>")
        ElseIf Session("TGCheckF") = "2" Then
            hidListDark.Value = Session("TGCheckF")
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript>fnLedgerListPage();</script>")
        End If

        Me.Title = "Ledger List"
        Gridfill()
        'End If
    End Sub
    Protected Sub Gridfill()
        Try
            hidLedgerTypeID.Value = Request.QueryString("LedgerTypeID")
            strParam = dbac.fn_concat("LedgerTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidLedgerTypeID.Value, 0)
            astrData.Add(strParam)
            astrSql.Add("USP_00071_S_LedgerList")
            astrNme.Add("LedList")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

            If Not ds Is Nothing Then
                If ds.Tables.Count > 0 Then
                    gvLedgerList.DataSource = ds.Tables("LedList")
                    gvLedgerList.DataBind()
                    'Session("dtSaleEscalate") = ds.Tables("SelPI")
                End If
            End If

        Catch ex As Exception

        End Try
    End Sub
End Class
