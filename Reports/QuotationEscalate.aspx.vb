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
Imports DevExpress.Web.ASPxEditors
Imports DevExpress.Web.ASPxGridView
Imports DevExpress.Web
Imports System.Reflection

Partial Class Reports_QuotationEscalate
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
        If Not Page.IsPostBack Then

            hidCurrdate.Value = dbac.fn_LocalDt(Session("timeoffset"))            
            Gridfill()
        End If
    End Sub
    Protected Sub Gridfill()
        Try

            hidQuotationID.Value = Request.QueryString("QuotationID")
            hidQuotationDate.Value = Request.QueryString("QDate")
            hidQuotationDate.Value = Convert.ToDateTime(hidQuotationDate.Value).ToString("dd-MMM-yyyy")
            strParam = dbac.fn_concat("QuotationID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidQuotationID.Value, 0)
            astrData.Add(strParam)
            astrSql.Add("USP_00081_S_QuotationEscalate")
            astrNme.Add("QSelPI")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

            If Not ds Is Nothing Then
                If ds.Tables.Count > 0 Then
                    gv_QEscalate.DataSource = ds.Tables("QSelPI")
                    gv_QEscalate.DataBind()
                    Session("dtQuotationEscalate") = ds.Tables("QSelPI")
                End If
            End If

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub gv_QEscalate_AfterPerformCallback(sender As Object, e As ASPxGridViewAfterPerformCallbackEventArgs) Handles gv_QEscalate.AfterPerformCallback
        Dim grid As ASPxGridView = CType(sender, ASPxGridView)
        If Not grid.JSProperties.ContainsKey("cpIsEditing") Then grid.JSProperties.Add("cpIsEditing", Nothing)
        grid.JSProperties("cpIsEditing") = grid.IsEditing

    End Sub

    Protected Sub gv_QEscalate_HtmlRowCreated(sender As Object, e As ASPxGridViewTableRowEventArgs) Handles gv_QEscalate.HtmlRowCreated
        Try
            Dim dtEscalateDate As ASPxDateEdit = TryCast(gv_QEscalate.FindEditFormTemplateControl("dtEscalateDate"), ASPxDateEdit)
            Dim cboEscalateReason As ASPxComboBox = TryCast(gv_QEscalate.FindEditFormTemplateControl("cboEscalateReason"), ASPxComboBox)
            Dim cboEscalateTo As ASPxComboBox = TryCast(gv_QEscalate.FindEditFormTemplateControl("cboEscalateTo"), ASPxComboBox)

            If Not gv_QEscalate.IsNewRowEditing Then
                StatusFill()
                ExecutiveFill()
            End If
        Catch ex As Exception
        End Try
    End Sub

    Protected Sub gv_QEscalate_RowInserting(sender As Object, e As DevExpress.Web.Data.ASPxDataInsertingEventArgs) Handles gv_QEscalate.RowInserting
        Try
            Dim dtEscalateDate As ASPxDateEdit = TryCast(gv_QEscalate.FindEditFormTemplateControl("dtEscalateDate"), ASPxDateEdit)
            Dim cboEscalateReason As ASPxComboBox = TryCast(gv_QEscalate.FindEditFormTemplateControl("cboEscalateReason"), ASPxComboBox)
            Dim cboEscalateTo As ASPxComboBox = TryCast(gv_QEscalate.FindEditFormTemplateControl("cboEscalateTo"), ASPxComboBox)

            dbac.OpenDatabase()
            dbac.BeginDBTransaction()

            strParam = dbac.fn_concat("QuotationID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidQuotationID.Value, 1)
            strParam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dtEscalateDate.Text, 1)
            strParam &= dbac.fn_concat("EscalateToID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, cboEscalateTo.SelectedItem.Value, 1)
            strParam &= dbac.fn_concat("EscalateReasonID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, cboEscalateReason.SelectedItem.Value, 1)
            strParam &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Session("Empid"), 0)
            Dim Res = dbac.fn_sp_ExecuteScalar("USP_00082_I_txQuotations_Escalation", strParam)

            dbac.CommitDBTransaction()
            gv_QEscalate.CancelEdit()
            e.Cancel = True
            Gridfill()
        Catch ex As Exception
            dbac.RollbackDBTransaction()
        End Try
    End Sub

    Protected Sub gv_QEscalate_RowUpdating(sender As Object, e As DevExpress.Web.Data.ASPxDataUpdatingEventArgs) Handles gv_QEscalate.RowUpdating
        Try
            Dim str As String = e.Keys("QuotationEscalationID")
            Dim dtEscalateDate As ASPxDateEdit = TryCast(gv_QEscalate.FindEditFormTemplateControl("dtEscalateDate"), ASPxDateEdit)
            Dim cboEscalateReason As ASPxComboBox = TryCast(gv_QEscalate.FindEditFormTemplateControl("cboEscalateReason"), ASPxComboBox)
            Dim cboEscalateTo As ASPxComboBox = TryCast(gv_QEscalate.FindEditFormTemplateControl("cboEscalateTo"), ASPxComboBox)

            dbac.OpenDatabase()
            dbac.BeginDBTransaction()

            strParam = dbac.fn_concat("QuotationEscalationID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, str, 1)
            strParam &= dbac.fn_concat("QuotationID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidQuotationID.Value, 1)
            strParam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dtEscalateDate.Text, 1)
            strParam &= dbac.fn_concat("EscalateToID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, cboEscalateTo.SelectedItem.Value, 1)
            strParam &= dbac.fn_concat("EscalateReasonID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, cboEscalateReason.SelectedItem.Value, 1)
            strParam &= dbac.fn_concat("Updated_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Session("Empid"), 0)
            Dim Res = dbac.fn_sp_ExecuteScalar("USP_00083_U_txQuotations_Escalation", strParam)


            dbac.CommitDBTransaction()
            gv_QEscalate.CancelEdit()
            e.Cancel = True
            Gridfill()

        Catch ex As Exception
            dbac.RollbackDBTransaction()
        End Try
    End Sub

    Protected Sub gv_QEscalate_RowDeleting(ByVal sender As Object, ByVal e As DevExpress.Web.Data.ASPxDataDeletingEventArgs) Handles gv_QEscalate.RowDeleting
        Try
            Dim del As String = e.Keys("QuotationEscalationID")
            Dim strDBResult As String = ""

            dbac.OpenDatabase()
            dbac.BeginDBTransaction()

            strParam = ""
            strParam &= dbac.fn_concat("QuotationEscalationID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, del, 0)
            strDBResult = dbac.fn_sp_ExecuteScalar("USP_00086_D_txQuotations_Escalate", strParam)

            dbac.CommitDBTransaction()
            gv_QEscalate.CancelEdit()
            e.Cancel = True
            Gridfill()

        Catch ex As Exception
            dbac.RollbackDBTransaction()
        End Try
    End Sub

    Protected Sub cboExecutive_Init(ByVal sender As Object, ByVal e As EventArgs)
        Try
            Dim cboEscalateTo As ASPxComboBox = CType(sender, ASPxComboBox)
            Dim container As GridViewEditFormTemplateContainer = TryCast(cboEscalateTo.NamingContainer, GridViewEditFormTemplateContainer)
            If Not (container.Grid.IsNewRowEditing) Then
                cboEscalateTo.Value = (DataBinder.Eval(container.DataItem, "EscalateToID"))
                cboEscalateTo.Text = (DataBinder.Eval(container.DataItem, "EscalateTo"))
            End If


            If (container.Grid.IsNewRowEditing) Then
                cboEscalateTo.DataSource = Session("cboEscalateTo")
                cboEscalateTo.TextField = "EscalateTo"
                cboEscalateTo.ValueField = "EscalateToID"
                cboEscalateTo.DataBind()
                cboEscalateTo.SelectedIndex = -1
            Else
                cboEscalateTo.DataSource = Session("cboEscalateTo")
                cboEscalateTo.TextField = "EscalateTo"
                cboEscalateTo.ValueField = "EscalateToID"
                cboEscalateTo.DataBind()
                cboEscalateTo.Value = (DataBinder.Eval(container.DataItem, "EscalateToID"))
                cboEscalateTo.Text = (DataBinder.Eval(container.DataItem, "EscalateTo"))
            End If

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub cboEscalateReason_Init(ByVal sender As Object, ByVal e As EventArgs)
        Try
            Dim cboEscalateReason As ASPxComboBox = CType(sender, ASPxComboBox)
            Dim container As GridViewEditFormTemplateContainer = TryCast(cboEscalateReason.NamingContainer, GridViewEditFormTemplateContainer)

            If Not (container.Grid.IsNewRowEditing) Then
                cboEscalateReason.Value = (DataBinder.Eval(container.DataItem, "EscalateReasonID"))
                cboEscalateReason.Text = (DataBinder.Eval(container.DataItem, "EscalateReason"))
            End If

            If (container.Grid.IsNewRowEditing) Then
                cboEscalateReason.DataSource = Session("cboEscalateReason")
                cboEscalateReason.TextField = "EscalateReason"
                cboEscalateReason.ValueField = "EscalateReasonID"
                cboEscalateReason.DataBind()
                cboEscalateReason.SelectedIndex = -1
            Else
                cboEscalateReason.DataSource = Session("cboEscalateReason")
                cboEscalateReason.TextField = "EscalateReason"
                cboEscalateReason.ValueField = "EscalateReasonID"
                cboEscalateReason.DataBind()
                cboEscalateReason.Value = (DataBinder.Eval(container.DataItem, "EscalateReasonID"))
                cboEscalateReason.Text = (DataBinder.Eval(container.DataItem, "EscalateReason"))
            End If
        Catch ex As Exception
        End Try
    End Sub
    Protected Sub StatusFill()
        Try
            dtEscalateSales()
            Dim dtEscalate As New DataTable
            dtEscalate = Session("cboEscalateReason")
            Dim ds As New DataSet
            Dim strparam = ""
            ds = dbac.fn_sp_DataSet("USP_00084_S_QuotationEscalateStatus", strparam)
            dtEscalate = ds.Tables(0)
            dtEscalate.AcceptChanges()
            Session("cboEscalateReason") = dtEscalate

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub dtEscalateSales()
        Dim dtEscalate As New DataTable
        dtEscalate.Columns.Add("EscalateReasonID", GetType(Integer))
        dtEscalate.Columns.Add("EscalateReason", GetType(String))
        dtEscalate.AcceptChanges()
        Session("cboEscalateReason") = dtEscalate
    End Sub

    Protected Sub Date_Init(ByVal sender As Object, ByVal e As EventArgs)
        Dim dtEscalateDate As ASPxDateEdit = CType(sender, ASPxDateEdit)
        Dim container As GridViewEditFormTemplateContainer = TryCast(dtEscalateDate.NamingContainer, GridViewEditFormTemplateContainer)
        If container.Grid.IsNewRowEditing = False Then
            dtEscalateDate.Text = (DataBinder.Eval(container.DataItem, "EscalateDate"))
        End If

    End Sub

    Protected Sub ExecutiveFill()
        Try
            dtExecutives()
            Dim dtExe As New DataTable
            dtExe = Session("cboEscalateTo")
            'If Session("isSupervisor") = True Then
            Dim ds As New DataSet
            Dim strparam = ""
            ds = dbac.fn_sp_DataSet("SP_00505_S_ExecutivesBranchSales", strparam)
            dtExe = ds.Tables(0)
            dtExe.AcceptChanges()
            Session("cboEscalateTo") = dtExe
        Catch ex As Exception
        End Try
    End Sub
    Protected Sub dtExecutives()
        Dim dtContact As New DataTable
        dtContact.Columns.Add("EscalateToID", GetType(Integer))
        dtContact.Columns.Add("EscalateTo", GetType(String))
        dtContact.AcceptChanges()
        Session("cboEscalateTo") = dtContact
    End Sub

End Class
